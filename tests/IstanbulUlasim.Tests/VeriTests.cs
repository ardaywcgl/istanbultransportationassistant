using System;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Veri;
using Xunit;

namespace IstanbulUlasim.Tests
{
    public class VeriTests : IDisposable
    {
        private readonly GeciciVeritabani _g = new GeciciVeritabani();
        public void Dispose() => _g.Dispose();

        private Kart YeniKart(string tur = "Tam")
        {
            var k = new KullaniciDeposu(_g.Vt).Kaydet("yolcu", "gizli123");
            return new KartDeposu(_g.Vt).Kartlar(k).Single(x => x.TurAdi == tur);
        }

        [Fact]
        public void Ikinci_acilis_veriyi_tekrarlamaz_ve_kullaniciyi_korur()
        {
            new KullaniciDeposu(_g.Vt).Kaydet("yolcu", "gizli123");
            var vt = new Veritabani(_g.Yol);
            var ag = new AgDeposu(vt).Yukle();
            Assert.Equal(_g.Ag.Duraklar.Count, ag.Duraklar.Count);
            Assert.Equal(_g.Ag.Hatlar.Count, ag.Hatlar.Count);
            Assert.NotNull(new KullaniciDeposu(vt).Giris("yolcu", "gizli123"));
        }

        [Fact]
        public void Giris_dogru_sifreyi_kabul_yanlisi_reddeder()
        {
            var depo = new KullaniciDeposu(_g.Vt);
            depo.Kaydet("İpek", "gizli123");
            Assert.Equal("İpek", depo.Giris("ipek", "gizli123").Ad);
            Assert.Null(depo.Giris("İpek", "Gizli123"));
            Assert.Null(depo.Giris("baska", "gizli123"));
        }

        [Fact]
        public void Ayni_ad_kisa_ad_ve_kisa_sifre_reddedilir()
        {
            var depo = new KullaniciDeposu(_g.Vt);
            depo.Kaydet("yolcu", "gizli123");
            Assert.Throws<ArgumentException>(() => depo.Kaydet("YOLCU", "gizli123"));
            Assert.Throws<ArgumentException>(() => depo.Kaydet("ab", "gizli123"));
            Assert.Throws<ArgumentException>(() => depo.Kaydet("yeni", "123"));
        }

        [Fact]
        public void Demo_hesabi_iki_kez_hazirlanabilir()
        {
            var depo = new KullaniciDeposu(_g.Vt);
            depo.DemoHesabiHazirla();
            depo.DemoHesabiHazirla();
            Assert.NotNull(depo.Giris(KullaniciDeposu.DemoAd, KullaniciDeposu.DemoSifre));
        }

        [Fact]
        public void Yukleme_ve_odeme_kalici_ve_gecmise_yazilir()
        {
            var depo = new KartDeposu(_g.Vt);
            Kart kart = YeniKart();
            depo.Yukle(kart, 100m);
            depo.Ode(kart, 46.20m, "Kadıköy → Taksim");
            Assert.Equal(53.80m, kart.Bakiye);

            var tekrar = depo.Kartlar(new KullaniciDeposu(_g.Vt).Giris("yolcu", "gizli123")).Single(k => k.Id == kart.Id);
            Assert.Equal(53.80m, tekrar.Bakiye);
            Assert.Equal(new[] { -46.20m, 100m }, depo.Gecmis(kart).Select(i => i.Tutar));
        }

        [Fact]
        public void Yetersiz_bakiye_hicbir_seyi_degistirmez()
        {
            var depo = new KartDeposu(_g.Vt);
            Kart kart = YeniKart("Öğrenci");
            depo.Yukle(kart, 20m);
            Assert.Throws<YetersizBakiyeException>(() => depo.Ode(kart, 22.55m, "x"));
            Assert.Equal(20m, kart.Bakiye);
            Assert.Single(depo.Gecmis(kart));
        }

        [Fact]
        public void Eski_nesneyle_cift_odeme_veritabaninda_engellenir()
        {
            var depo = new KartDeposu(_g.Vt);
            Kart kart = YeniKart();
            depo.Yukle(kart, 50m);
            Kart kopya = Kart.Olustur("Tam", kart.Id, kart.Numara, kart.Bakiye);
            depo.Ode(kart, 46.20m, "ilk");
            Assert.Throws<YetersizBakiyeException>(() => depo.Ode(kopya, 46.20m, "ikinci"));
            Assert.Equal(2, depo.Gecmis(kart).Count);
        }

        [Fact]
        public void Harita_cokgenleri_okunur()
        {
            Assert.True(GomuluVeri.Cokgenler("kara.txt").Count >= 6);
            Assert.All(GomuluVeri.Cokgenler("gol.txt"), c => Assert.True(c.Count >= 4));
        }
    }
}
