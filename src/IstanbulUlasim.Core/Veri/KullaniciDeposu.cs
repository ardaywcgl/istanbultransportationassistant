using System;
using System.Security.Cryptography;
using IstanbulUlasim.Motor;

namespace IstanbulUlasim.Veri
{
    public sealed class Kullanici
    {
        public Kullanici(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }

        public int Id { get; }
        public string Ad { get; }
    }

    /// <summary>Kayıt ve giriş. Şifreler PBKDF2-SHA256 özeti olarak saklanır.</summary>
    public sealed class KullaniciDeposu
    {
        public const string DemoAd = "demo";
        public const string DemoSifre = "demo123";
        public const int EnKisaSifre = 6;
        private const int Iterasyon = 100_000;

        private readonly Veritabani _vt;

        public KullaniciDeposu(Veritabani vt)
        {
            _vt = vt;
        }

        /// <summary>Sunum için hazır hesap; yoksa oluşturur.</summary>
        public void DemoHesabiHazirla()
        {
            using (var b = _vt.Ac())
                if (b.Tek(null, "SELECT 1 FROM Kullanici WHERE AdAnahtar = @a", ("@a", DemoAd)) != null) return;
            Kaydet(DemoAd, DemoSifre);
        }

        /// <summary>Kullanıcıyı bir Tam ve bir Öğrenci kartla birlikte oluşturur.</summary>
        public Kullanici Kaydet(string ad, string sifre)
        {
            ad = (ad ?? "").Trim();
            if (ad.Length < 3) throw new ArgumentException("Kullanıcı adı en az 3 karakter olmalı.");
            if ((sifre ?? "").Length < EnKisaSifre) throw new ArgumentException($"Şifre en az {EnKisaSifre} karakter olmalı.");

            byte[] tuz = RastgeleBayt(16);
            using (var b = _vt.Ac())
            using (var islem = b.BeginTransaction())
            {
                int eklenen = b.Calistir(islem,
                    "INSERT INTO Kullanici (AdAnahtar, Ad, SifreOzeti, Tuz) VALUES (@anahtar, @ad, @ozet, @tuz) ON CONFLICT (AdAnahtar) DO NOTHING",
                    ("@anahtar", UlasimAgi.Sadelestir(ad)), ("@ad", ad), ("@ozet", Ozet(sifre, tuz)), ("@tuz", tuz));
                if (eklenen == 0) throw new ArgumentException("Bu kullanıcı adı alınmış.");

                int id = Convert.ToInt32(b.Tek(islem, "SELECT last_insert_rowid()"));
                foreach (string tur in new[] { "Tam", "Öğrenci" })
                    b.Calistir(islem, "INSERT INTO Kart (KullaniciId, Tur, Numara, BakiyeKurus) VALUES (@k, @tur, @no, 0)",
                        ("@k", id), ("@tur", tur), ("@no", KartNumarasi()));
                islem.Commit();
                return new Kullanici(id, ad);
            }
        }

        /// <returns>Kullanıcı; ad veya şifre yanlışsa null.</returns>
        public Kullanici Giris(string ad, string sifre)
        {
            using (var b = _vt.Ac())
            using (var k = b.Komut(null, "SELECT Id, Ad, SifreOzeti, Tuz FROM Kullanici WHERE AdAnahtar = @a", ("@a", UlasimAgi.Sadelestir(ad))))
            using (var o = k.ExecuteReader())
            {
                if (!o.Read()) return null;
                byte[] beklenen = (byte[])o.GetValue(2);
                byte[] gelen = Ozet(sifre ?? "", (byte[])o.GetValue(3));
                return SabitZamanliEsit(beklenen, gelen) ? new Kullanici(o.GetInt32(0), o.GetString(1)) : null;
            }
        }

        private static byte[] Ozet(string sifre, byte[] tuz)
        {
            using (var turetici = new Rfc2898DeriveBytes(sifre, tuz, Iterasyon, HashAlgorithmName.SHA256))
                return turetici.GetBytes(32);
        }

        private static bool SabitZamanliEsit(byte[] a, byte[] b)
        {
            int fark = a.Length ^ b.Length;
            for (int i = 0; i < Math.Min(a.Length, b.Length); i++) fark |= a[i] ^ b[i];
            return fark == 0;
        }

        private static string KartNumarasi()
        {
            ulong sayi = BitConverter.ToUInt64(RastgeleBayt(8), 0) % 1_000_000_000_000UL;
            return "3400" + sayi.ToString("D12");
        }

        private static byte[] RastgeleBayt(int uzunluk)
        {
            var dizi = new byte[uzunluk];
            using (var uretec = RandomNumberGenerator.Create()) uretec.GetBytes(dizi);
            return dizi;
        }
    }
}
