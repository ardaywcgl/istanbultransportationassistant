using System;
using System.Linq;
using IstanbulUlasim.Alan;
using Xunit;

namespace IstanbulUlasim.Tests
{
    public class AlanTests
    {
        private static Hat HatYap(string tur, string ilk = "06:00", string son = "00:00", int aralik = 10) =>
            HatFabrikasi.Olustur(new HatBilgisi
            {
                Kod = "X", Ad = "Deneme", Tur = tur, RenkKodu = "#000000",
                IlkSefer = TimeSpan.Parse(ilk), SonSefer = TimeSpan.Parse(son), SeferAraligiDk = aralik,
                Guzergah =
                {
                    new GuzergahNoktasi(new Durak(1, "A", new Konum(41.00, 29.00))),
                    new GuzergahNoktasi(new Konum(41.01, 29.05)),
                    new GuzergahNoktasi(new Durak(2, "B", new Konum(41.00, 29.10)))
                }
            });

        [Theory]
        [InlineData("23:59", true)]
        [InlineData("00:00", true)]
        [InlineData("00:01", false)]
        [InlineData("05:59", false)]
        [InlineData("06:00", true)]
        public void Gece_yarisinda_biten_hattin_hizmet_saati(string saat, bool beklenen) =>
            Assert.Equal(beklenen, HatYap("Metro").HizmetteMi(TimeSpan.Parse(saat)));

        [Fact]
        public void Yirmi_dort_saat_hat_her_zaman_hizmette_ve_seferi_tekrarlamaz()
        {
            var hat = HatYap("Metrobus", "00:00", "00:00", 60);
            Assert.True(hat.HizmetteMi(TimeSpan.FromHours(3)));
            Assert.Equal(24, hat.SeferSaatleri().Distinct().Count());
            Assert.Equal(24, hat.SeferSaatleri().Count());
        }

        [Fact]
        public void Sefer_saatleri_ilk_ve_son_seferi_icerir()
        {
            var saatler = HatYap("Metro").SeferSaatleri().ToList();
            Assert.Equal(TimeSpan.FromHours(6), saatler.First());
            Assert.Equal(TimeSpan.Zero, saatler.Last());
            Assert.Equal(109, saatler.Count);
        }

        [Fact]
        public void Yogun_saat_otobusu_yavaslatir_metroyu_etkilemez()
        {
            TimeSpan sabah = TimeSpan.FromHours(8), ogle = TimeSpan.FromHours(13);
            Hat otobus = HatYap("Otobus"), metro = HatYap("Metro");
            Assert.Equal(otobus.SureDakika(10, ogle) * 1.5, otobus.SureDakika(10, sabah), 6);
            Assert.Equal(metro.SureDakika(10, ogle), metro.SureDakika(10, sabah), 6);
        }

        [Fact]
        public void Yol_ters_yonde_ayni_noktalari_tersten_verir()
        {
            var hat = HatYap("Vapur");
            Durak a = hat.Duraklar[0], b = hat.Duraklar[1];
            Assert.Equal(3, hat.Yol(a, b).Count);
            Assert.Equal(hat.Yol(a, b).Reverse(), hat.Yol(b, a));
            Assert.True(hat.MesafeKm(a, b) > a.Konum.MesafeKm(b.Konum));
        }

        [Fact]
        public void Bilinmeyen_hat_turu_reddedilir() => Assert.Throws<ArgumentException>(() => HatYap("Teleferik"));

        [Fact]
        public void Tarife_kart_turune_ve_binis_sirasina_gore_degisir()
        {
            Assert.Equal(46.20m + 34.40m + 26.42m + 17.18m + 17.18m, new TamKart(1, "", 0).RotaUcreti(5));
            Assert.Equal(22.55m + 11.21m + 11.21m, new OgrenciKart(1, "", 0).RotaUcreti(3));
            Assert.Equal(0m, new TamKart(1, "", 0).RotaUcreti(0));
        }

        [Fact]
        public void Bakiye_eksiye_dusmez()
        {
            var kart = new TamKart(1, "", 40m);
            var hata = Assert.Throws<YetersizBakiyeException>(() => kart.Ode(46.20m));
            Assert.Equal(46.20m, hata.Gereken);
            Assert.Equal(40m, kart.Bakiye);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(5001)]
        public void Gecersiz_yukleme_reddedilir(int tutar)
        {
            var kart = new TamKart(1, "", 10m);
            Assert.Throws<ArgumentOutOfRangeException>(() => kart.Yukle(tutar));
            Assert.Equal(10m, kart.Bakiye);
        }
    }
}
