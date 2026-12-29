using System;
using System.Collections.Generic;
using System.Globalization;
using IstanbulUlasim.Alan;

namespace IstanbulUlasim.Veri
{
    public sealed class KartIslemi
    {
        public KartIslemi(DateTime tarih, string tur, decimal tutar, string aciklama)
        {
            Tarih = tarih;
            Tur = tur;
            Tutar = tutar;
            Aciklama = aciklama;
        }

        public DateTime Tarih { get; }
        public string Tur { get; }
        public decimal Tutar { get; }
        public string Aciklama { get; }
    }

    /// <summary>Kartları ve işlem geçmişini saklar. Bakiye ile geçmiş aynı işlemde (transaction) değişir.</summary>
    public sealed class KartDeposu
    {
        private const string TarihBicimi = "yyyy-MM-dd HH:mm:ss";
        private readonly Veritabani _vt;

        public KartDeposu(Veritabani vt)
        {
            _vt = vt;
        }

        public IReadOnlyList<Kart> Kartlar(Kullanici kullanici)
        {
            var liste = new List<Kart>();
            using (var b = _vt.Ac())
            using (var k = b.Komut(null, "SELECT Tur, Id, Numara, BakiyeKurus FROM Kart WHERE KullaniciId = @k ORDER BY Id", ("@k", kullanici.Id)))
            using (var o = k.ExecuteReader())
                while (o.Read())
                    liste.Add(Kart.Olustur(o.GetString(0), o.GetInt32(1), o.GetString(2), o.GetInt64(3) / 100m));
            return liste;
        }

        public void Yukle(Kart kart, decimal tutar)
        {
            Kart.YuklemeKontrol(tutar);
            Isle(kart, tutar, "Yükleme", "Bakiye yükleme");
            kart.Yukle(tutar);
        }

        public void Ode(Kart kart, decimal tutar, string aciklama)
        {
            kart.OdemeKontrol(tutar);
            Isle(kart, -tutar, "Yolculuk", aciklama);
            kart.Ode(tutar);
        }

        public IReadOnlyList<KartIslemi> Gecmis(Kart kart)
        {
            var liste = new List<KartIslemi>();
            using (var b = _vt.Ac())
            using (var k = b.Komut(null, "SELECT Tarih, Tur, TutarKurus, Aciklama FROM Islem WHERE KartId = @k ORDER BY Id DESC", ("@k", kart.Id)))
            using (var o = k.ExecuteReader())
                while (o.Read())
                    liste.Add(new KartIslemi(
                        DateTime.ParseExact(o.GetString(0), TarihBicimi, CultureInfo.InvariantCulture),
                        o.GetString(1), o.GetInt64(2) / 100m, o.GetString(3)));
            return liste;
        }

        private void Isle(Kart kart, decimal degisim, string tur, string aciklama)
        {
            long kurus = (long)decimal.Round(degisim * 100m, MidpointRounding.AwayFromZero);
            using (var b = _vt.Ac())
            using (var islem = b.BeginTransaction())
            {
                int etkilenen = b.Calistir(islem,
                    "UPDATE Kart SET BakiyeKurus = BakiyeKurus + @d WHERE Id = @id AND BakiyeKurus + @d >= 0",
                    ("@d", kurus), ("@id", kart.Id));
                if (etkilenen == 0) throw new YetersizBakiyeException(kart.Bakiye, -degisim);

                b.Calistir(islem, "INSERT INTO Islem (KartId, Tarih, Tur, TutarKurus, Aciklama) VALUES (@k, @t, @tur, @tutar, @a)",
                    ("@k", kart.Id), ("@t", DateTime.Now.ToString(TarihBicimi, CultureInfo.InvariantCulture)),
                    ("@tur", tur), ("@tutar", kurus), ("@a", aciklama));
                islem.Commit();
            }
        }
    }
}
