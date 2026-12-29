using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace IstanbulUlasim.Veri
{
    /// <summary>SQLite dosyasını açar; ilk açılışta tabloları kurar ve ulaşım ağını gömülü veriyle doldurur.</summary>
    public sealed class Veritabani
    {
        /// <summary>Gömülü hat/durak verisi değiştiğinde artırılır; ağ tabloları yeniden doldurulur.</summary>
        private const int AgSurumu = 1;

        private readonly string _baglanti;

        public Veritabani(string dosyaYolu)
        {
            string klasor = Path.GetDirectoryName(Path.GetFullPath(dosyaYolu));
            Directory.CreateDirectory(klasor);
            _baglanti = new SqliteConnectionStringBuilder { DataSource = dosyaYolu, ForeignKeys = true, Pooling = false }.ToString();
            Kur();
        }

        public static string VarsayilanYol => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IstanbulUlasim", "ulasim.db");

        public SqliteConnection Ac()
        {
            var baglanti = new SqliteConnection(_baglanti);
            baglanti.Open();
            return baglanti;
        }

        private void Kur()
        {
            using (var b = Ac())
            using (var islem = b.BeginTransaction())
            {
                b.Calistir(islem, Sema);
                long surum = (long)b.Tek(islem, "PRAGMA user_version");
                if (surum != AgSurumu)
                {
                    AgiDoldur(b, islem);
                    b.Calistir(islem, "PRAGMA user_version = " + AgSurumu);
                }
                islem.Commit();
            }
        }

        private static void AgiDoldur(SqliteConnection b, SqliteTransaction islem)
        {
            b.Calistir(islem, "DELETE FROM Yuruyus; DELETE FROM Guzergah; DELETE FROM Hat; DELETE FROM Durak;");

            foreach (string[] s in GomuluVeri.Satirlar("duraklar.txt"))
                b.Calistir(islem, "INSERT INTO Durak (Ad, Enlem, Boylam) VALUES (@ad, @enlem, @boylam)",
                    ("@ad", s[0]), ("@enlem", GomuluVeri.Sayi(s[1])), ("@boylam", GomuluVeri.Sayi(s[2])));

            int hatSirasi = 0;
            foreach (string[] s in GomuluVeri.Satirlar("hatlar.txt"))
            {
                b.Calistir(islem,
                    "INSERT INTO Hat (Kod, Ad, Tur, Renk, IlkSefer, SonSefer, AralikDk, Sira) VALUES (@kod, @ad, @tur, @renk, @ilk, @son, @aralik, @sira)",
                    ("@kod", s[0]), ("@ad", s[1]), ("@tur", s[2]), ("@renk", s[3]),
                    ("@ilk", s[4]), ("@son", s[5]), ("@aralik", int.Parse(s[6])), ("@sira", hatSirasi++));

                int sira = 0;
                foreach (string nokta in s[7].Split('|'))
                {
                    if (nokta[0] == '~')
                    {
                        var k = GomuluVeri.KonumOku(nokta.Substring(1));
                        b.Calistir(islem, "INSERT INTO Guzergah (HatKod, Sira, Enlem, Boylam) VALUES (@kod, @sira, @enlem, @boylam)",
                            ("@kod", s[0]), ("@sira", sira++), ("@enlem", k.Enlem), ("@boylam", k.Boylam));
                    }
                    else
                    {
                        b.Calistir(islem, "INSERT INTO Guzergah (HatKod, Sira, DurakId) VALUES (@kod, @sira, (SELECT Id FROM Durak WHERE Ad = @durak))",
                            ("@kod", s[0]), ("@sira", sira++), ("@durak", nokta));
                    }
                }
            }

            foreach (string[] s in GomuluVeri.Satirlar("yuruyus.txt"))
                b.Calistir(islem,
                    "INSERT INTO Yuruyus (DurakA, DurakB, Dakika) VALUES ((SELECT Id FROM Durak WHERE Ad = @a), (SELECT Id FROM Durak WHERE Ad = @b), @dk)",
                    ("@a", s[0]), ("@b", s[1]), ("@dk", GomuluVeri.Sayi(s[2])));
        }

        private const string Sema = @"
CREATE TABLE IF NOT EXISTS Durak (
    Id INTEGER PRIMARY KEY, Ad TEXT NOT NULL UNIQUE, Enlem REAL NOT NULL, Boylam REAL NOT NULL);
CREATE TABLE IF NOT EXISTS Hat (
    Kod TEXT PRIMARY KEY, Ad TEXT NOT NULL, Tur TEXT NOT NULL, Renk TEXT NOT NULL,
    IlkSefer TEXT NOT NULL, SonSefer TEXT NOT NULL, AralikDk INTEGER NOT NULL, Sira INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS Guzergah (
    HatKod TEXT NOT NULL REFERENCES Hat(Kod), Sira INTEGER NOT NULL,
    DurakId INTEGER REFERENCES Durak(Id), Enlem REAL, Boylam REAL,
    PRIMARY KEY (HatKod, Sira), CHECK (DurakId IS NOT NULL OR (Enlem IS NOT NULL AND Boylam IS NOT NULL)));
CREATE TABLE IF NOT EXISTS Yuruyus (
    DurakA INTEGER NOT NULL REFERENCES Durak(Id), DurakB INTEGER NOT NULL REFERENCES Durak(Id), Dakika REAL NOT NULL,
    PRIMARY KEY (DurakA, DurakB));
CREATE TABLE IF NOT EXISTS Kullanici (
    Id INTEGER PRIMARY KEY, AdAnahtar TEXT NOT NULL UNIQUE, Ad TEXT NOT NULL, SifreOzeti BLOB NOT NULL, Tuz BLOB NOT NULL);
CREATE TABLE IF NOT EXISTS Kart (
    Id INTEGER PRIMARY KEY, KullaniciId INTEGER NOT NULL REFERENCES Kullanici(Id), Tur TEXT NOT NULL,
    Numara TEXT NOT NULL UNIQUE, BakiyeKurus INTEGER NOT NULL CHECK (BakiyeKurus >= 0));
CREATE TABLE IF NOT EXISTS Islem (
    Id INTEGER PRIMARY KEY, KartId INTEGER NOT NULL REFERENCES Kart(Id), Tarih TEXT NOT NULL,
    Tur TEXT NOT NULL, TutarKurus INTEGER NOT NULL, Aciklama TEXT NOT NULL);";
    }

    internal static class SqliteUzantilari
    {
        public static int Calistir(this SqliteConnection b, SqliteTransaction islem, string sql, params (string Ad, object Deger)[] parametreler)
        {
            using (var k = Komut(b, islem, sql, parametreler)) return k.ExecuteNonQuery();
        }

        public static object Tek(this SqliteConnection b, SqliteTransaction islem, string sql, params (string Ad, object Deger)[] parametreler)
        {
            using (var k = Komut(b, islem, sql, parametreler)) return k.ExecuteScalar();
        }

        public static SqliteCommand Komut(this SqliteConnection b, SqliteTransaction islem, string sql, params (string Ad, object Deger)[] parametreler)
        {
            var k = b.CreateCommand();
            k.Transaction = islem;
            k.CommandText = sql;
            foreach (var p in parametreler) k.Parameters.AddWithValue(p.Ad, p.Deger);
            return k;
        }
    }
}
