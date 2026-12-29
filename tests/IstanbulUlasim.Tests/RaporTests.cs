using System;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;
using IstanbulUlasim.Rapor;
using IstanbulUlasim.Veri;
using Xunit;

namespace IstanbulUlasim.Tests
{
    public sealed class RaporTests : IDisposable
    {
        private readonly GeciciVeritabani _g = new GeciciVeritabani();
        private static readonly DateTime Tarih = new DateTime(2026, 12, 29, 14, 5, 0);

        public void Dispose() => _g.Dispose();

        [Fact]
        public void Rota_raporu_sure_ucret_ve_adimlari_icerir()
        {
            var rota = _g.Motor.Bul(_g.Ag.DurakBul("Taksim"), _g.Ag.DurakBul("Hacıosman"), new EnHizliStrateji(), TimeSpan.FromHours(13));
            var rapor = new RotaRaporu(rota, new OgrenciKart(1, "1", 0), TimeSpan.FromHours(13), "demo", Tarih);

            Assert.Equal("Rota Raporu: Taksim – Hacıosman", rapor.Baslik);
            Assert.Equal("Kullanıcı: demo · Oluşturma: 29.12.2026 14:05", rapor.AltBaslik);
            Assert.Equal(new[] { "13:00", $"{rota.ToplamDakika} dakika (yaklaşık)", "Aktarmasız", "22,55 TL (Öğrenci kart)" }, rapor.Ozet.Select(o => o[1]));
            Assert.Equal("Metro M2", Assert.Single(rapor.Satirlar)[1]);
        }

        [Fact]
        public void Kart_raporu_toplamlari_dogru_hesaplar()
        {
            var kullanici = new KullaniciDeposu(_g.Vt).Kaydet("deneme", "sifre123");
            var depo = new KartDeposu(_g.Vt);
            Kart kart = depo.Kartlar(kullanici)[0];
            depo.Yukle(kart, 200);
            depo.Ode(kart, 46.20m, "Taksim → Hacıosman");
            var rapor = new KartRaporu(kart, depo.Gecmis(kart), "deneme", Tarih);

            Assert.Equal(new[] { "200,00 TL", "46,20 TL", "153,80 TL" }, rapor.Ozet.Skip(1).Select(o => o[1]));
            Assert.Equal(new[] { "-46,20", "+200,00" }, rapor.Satirlar.Select(s => s[3]));
        }

        [Fact]
        public void Sutun_yuzdeleri_sayfayi_tam_doldurur()
        {
            var kart = new KartRaporu(new TamKart(1, "1", 0), new KartIslemi[0], "x", Tarih);
            Assert.Equal(100, kart.SutunYuzdeleri.Sum());
            Assert.Equal(kart.Sutunlar.Length, kart.SutunYuzdeleri.Length);
            Assert.Empty(kart.Satirlar);
        }
    }
}
