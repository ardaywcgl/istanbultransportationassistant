using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IstanbulUlasim.Asistan;
using Newtonsoft.Json.Linq;
using Xunit;

namespace IstanbulUlasim.Tests
{
    public class AsistanTests : IClassFixture<GeciciVeritabani>
    {
        private readonly AsistanAraclari _araclar;

        public AsistanTests(GeciciVeritabani g) =>
            _araclar = new AsistanAraclari(g.Ag, g.Motor, () => TimeSpan.FromHours(13));

        private sealed class SahteSunucu : HttpMessageHandler
        {
            private readonly Queue<Func<HttpResponseMessage>> _cevaplar;
            public List<string> Govdeler { get; } = new List<string>();
            public List<HttpRequestMessage> Istekler { get; } = new List<HttpRequestMessage>();

            public SahteSunucu(params Func<HttpResponseMessage>[] cevaplar) =>
                _cevaplar = new Queue<Func<HttpResponseMessage>>(cevaplar);

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
            {
                Istekler.Add(istek);
                Govdeler.Add(await istek.Content.ReadAsStringAsync());
                return _cevaplar.Dequeue()();
            }
        }

        private static Func<HttpResponseMessage> Cevap(string parca, HttpStatusCode kod = HttpStatusCode.OK) => () =>
            new HttpResponseMessage(kod)
            {
                Content = new StringContent(kod == HttpStatusCode.OK
                    ? "{\"candidates\":[{\"content\":{\"role\":\"model\",\"parts\":[" + parca + "]}}]}"
                    : parca)
            };

        private GeminiAsistani Asistan(SahteSunucu s) => new GeminiAsistani(new HttpClient(s), "gizli-anahtar", null, _araclar);

        [Fact]
        public async Task Arac_cagrisi_rota_motorundan_cevaplanir()
        {
            var s = new SahteSunucu(
                Cevap("{\"functionCall\":{\"name\":\"rota_bul\",\"id\":\"c1\",\"args\":{\"nereden\":\"taksim\",\"nereye\":\"hacıosman\"}},\"thoughtSignature\":\"imza\"}"),
                Cevap("{\"text\":\"M2 ile gidin.\"}"));
            Assert.Equal("M2 ile gidin.", await Asistan(s).SorAsync("Taksim'den Hacıosman'a?"));

            var sohbet = (JArray)JObject.Parse(s.Govdeler[1])["contents"];
            Assert.Equal("imza", (string)sohbet[1]["parts"][0]["thoughtSignature"]);
            var arac = sohbet[2]["parts"][0]["functionResponse"];
            Assert.Equal("c1", (string)arac["id"]);
            Assert.Contains("M2", (string)arac["response"]["adimlar"][0]);
            Assert.Equal(46.20m, (decimal)arac["response"]["ucret_tam_tl"]);
        }

        [Fact]
        public async Task Anahtar_adrese_degil_basliga_yazilir()
        {
            var s = new SahteSunucu(Cevap("{\"text\":\"Merhaba\"}"));
            await Asistan(s).SorAsync("Merhaba");
            Assert.DoesNotContain("gizli-anahtar", s.Istekler[0].RequestUri.ToString());
            Assert.Equal("gizli-anahtar", s.Istekler[0].Headers.GetValues("x-goog-api-key").Single());
        }

        [Fact]
        public async Task Hatalar_anlasilir_mesaja_donusur_ve_sohbet_devam_eder()
        {
            var s = new SahteSunucu(
                Cevap("{}", HttpStatusCode.Forbidden),
                () => throw new HttpRequestException("ağ yok"),
                () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<html>") },
                Cevap("{\"text\":\"Tamam\"}"));
            var a = Asistan(s);
            Assert.Contains("anahtarı", (await Assert.ThrowsAsync<AsistanException>(() => a.SorAsync("1"))).Message);
            Assert.Contains("İnternete", (await Assert.ThrowsAsync<AsistanException>(() => a.SorAsync("2"))).Message);
            await Assert.ThrowsAsync<AsistanException>(() => a.SorAsync("3"));
            Assert.Equal("Tamam", await a.SorAsync("4"));
            Assert.Single((JArray)JObject.Parse(s.Govdeler[3])["contents"]); // başarısız sorular geçmişte kalmaz
        }

        [Fact]
        public void Araclar_hatali_girdide_aciklama_doner()
        {
            Assert.Contains("Ankara", (string)_araclar.Calistir("rota_bul", JObject.Parse("{\"nereden\":\"Ankara\",\"nereye\":\"Taksim\"}"))["hata"]);
            Assert.NotNull(_araclar.Calistir("rota_bul", new JObject())["hata"]);
            Assert.NotNull(_araclar.Calistir("hat_bilgisi", JObject.Parse("{\"kod\":\"Z9\"}"))["hata"]);
            Assert.NotNull(_araclar.Calistir("yok", new JObject())["hata"]);
            Assert.Equal("Tramvay", (string)_araclar.Calistir("hat_bilgisi", JObject.Parse("{\"kod\":\"t1\"}"))["tur"]);
        }
    }
}
