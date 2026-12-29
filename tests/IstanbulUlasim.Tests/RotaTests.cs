using System;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;
using Xunit;

namespace IstanbulUlasim.Tests
{
    public class RotaTests : IClassFixture<GeciciVeritabani>
    {
        private static readonly TimeSpan Ogle = TimeSpan.FromHours(13);
        private readonly GeciciVeritabani _g;

        public RotaTests(GeciciVeritabani g) => _g = g;

        private Durak D(string ad) => _g.Ag.DurakBul(ad) ?? throw new Exception("durak yok: " + ad);
        private Rota Hizli(string a, string b) => _g.Motor.Bul(D(a), D(b), new EnHizliStrateji(), Ogle);

        [Fact]
        public void Direkt_hat_aktarmasiz_bulunur()
        {
            var rota = Hizli("Taksim", "Hacıosman");
            var adim = Assert.IsType<BinisAdimi>(Assert.Single(rota.Adimlar));
            Assert.Equal("M2", adim.Hat.Kod);
            Assert.Equal(10, adim.DurakSayisi);
            Assert.Equal(0, rota.AktarmaSayisi);
        }

        [Fact]
        public void Kadikoy_Taksim_aktarmali_ve_makul_surede()
        {
            var rota = Hizli("Kadıköy", "Taksim");
            Assert.True(rota.AktarmaSayisi >= 1);
            Assert.InRange(rota.ToplamDakika, 25, 60);
            Assert.Equal("Kadıköy", rota.Bas.Ad);
            Assert.Equal("Taksim", rota.Son.Ad);
        }

        [Fact]
        public void Yakin_duraklar_yuruyusle_baglanir()
        {
            var rota = Hizli("Mecidiyeköy", "Şişli-Mecidiyeköy");
            Assert.IsType<YuruyusAdimi>(Assert.Single(rota.Adimlar));
            Assert.Equal(0, rota.BinisSayisi);
        }

        [Fact]
        public void Adimlar_birbirine_kesintisiz_baglanir()
        {
            var rota = Hizli("Sabiha Gökçen Havalimanı", "İstanbul Havalimanı");
            for (int i = 1; i < rota.Adimlar.Count; i++)
                Assert.Same(rota.Adimlar[i - 1].Son, rota.Adimlar[i].Bas);
        }

        [Fact]
        public void Hat_calismiyorsa_rota_yoktur() =>
            Assert.Null(_g.Motor.Bul(D("Taksim"), D("Hacıosman"), new EnHizliStrateji(), TimeSpan.FromHours(3)));

        [Fact]
        public void Metrobus_gece_de_calisir() =>
            Assert.NotNull(_g.Motor.Bul(D("Beylikdüzü"), D("Söğütlüçeşme"), new EnHizliStrateji(), TimeSpan.FromHours(3)));

        [Fact]
        public void Aktarma_aninda_kapanmis_hatta_binilmez()
        {
            // 23:55'te metrobüse binen yolcu Mecidiyeköy'e vardığında M2 kapanmıştır.
            Assert.Null(_g.Motor.Bul(D("Beylikdüzü"), D("Hacıosman"), new EnHizliStrateji(), new TimeSpan(23, 55, 0)));
        }

        [Fact]
        public void Yogun_saat_hatta_binilen_ana_gore_hesaplanir()
        {
            // 25E'ye 16:55'te binen yolcunun yolunun çoğu 17:00 sonrası yoğun saate denk gelir.
            var ogle = _g.Motor.Bul(D("Sarıyer"), D("Bebek"), new EnAzAktarmaStratejisi(), Ogle);
            var aksam = _g.Motor.Bul(D("Sarıyer"), D("Bebek"), new EnAzAktarmaStratejisi(), new TimeSpan(16, 55, 0));
            Assert.True(aksam.ToplamDakika > ogle.ToplamDakika);
        }

        [Fact]
        public void Ayni_durak_reddedilir() => Assert.Throws<ArgumentException>(() => Hizli("Taksim", "Taksim"));

        [Fact]
        public void Butun_durak_ciftleri_bagli_ve_stratejiler_tutarli()
        {
            var ornek = _g.Ag.Duraklar.Where((d, i) => i % 6 == 0).ToList();
            foreach (var a in ornek)
            foreach (var b in ornek.Where(x => x != a))
            {
                var hizli = _g.Motor.Bul(a, b, new EnHizliStrateji(), Ogle);
                var az = _g.Motor.Bul(a, b, new EnAzAktarmaStratejisi(), Ogle);
                Assert.True(hizli != null && az != null, $"{a} → {b}");
                Assert.True(az.BinisSayisi <= hizli.BinisSayisi, $"{a} → {b}");
                Assert.True(hizli.ToplamDakika <= az.ToplamDakika, $"{a} → {b}");
            }
        }

        [Fact]
        public void Stratejiler_en_az_bir_ciftte_farkli_rota_verir()
        {
            var hizli = Hizli("Kadıköy", "Cevizlibağ");
            var az = _g.Motor.Bul(D("Kadıköy"), D("Cevizlibağ"), new EnAzAktarmaStratejisi(), Ogle);
            Assert.True(az.BinisSayisi < hizli.BinisSayisi, $"hızlı {hizli.BinisSayisi}, az {az.BinisSayisi}");
        }

        [Theory]
        [InlineData("KADIKÖY", "Kadıköy")]
        [InlineData("kadikoy", "Kadıköy")]
        [InlineData("ISTINYE", "İstinye")]
        [InlineData("istinye", "İstinye")]
        [InlineData("  üsküdar ", "Üsküdar")]
        [InlineData("sabiha", "Sabiha Gökçen Havalimanı")]
        public void Durak_aramasi_turkce_harflere_takilmaz(string aranan, string beklenen) =>
            Assert.Equal(beklenen, _g.Ag.DurakBul(aranan)?.Ad);

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("Ankara Kızılay")]
        public void Olmayan_durak_null_doner(string aranan) => Assert.Null(_g.Ag.DurakBul(aranan));

        [Fact]
        public void Komsu_duraklar_arasi_mesafe_makul()
        {
            foreach (var hat in _g.Ag.Hatlar)
                for (int i = 1; i < hat.Duraklar.Count; i++)
                {
                    double km = hat.MesafeKm(hat.Duraklar[i - 1], hat.Duraklar[i]);
                    Assert.True(km > 0.15 && km < 26, $"{hat.Kod}: {hat.Duraklar[i - 1]} – {hat.Duraklar[i]} {km:0.00} km");
                }
        }
    }
}
