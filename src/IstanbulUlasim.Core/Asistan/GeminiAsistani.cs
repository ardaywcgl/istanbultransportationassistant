using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IstanbulUlasim.Asistan
{
    /// <summary>Mesajı doğrudan kullanıcıya gösterilebilecek asistan hatası.</summary>
    public sealed class AsistanException : Exception
    {
        public AsistanException(string mesaj, Exception ic = null) : base(mesaj, ic) { }
    }

    /// <summary>Gemini API ile konuşur; model araç istediğinde <see cref="AsistanAraclari"/> çalıştırılır.</summary>
    public sealed class GeminiAsistani
    {
        public const string VarsayilanModel = "gemini-3.8-flash";
        private const int EnFazlaTur = 6;
        private const string Talimat =
            "Sen İstanbul Ulaşım Asistanı uygulamasının yardımcısısın. Türkçe, kısa ve düz metin cevap ver; Markdown kullanma. " +
            "Rota, süre, ücret ve hat bilgisi için her zaman araçları kullan, tahmin etme. " +
            "Araç hata döndürürse bunu kullanıcıya açıkça söyle. Süreler yaklaşık demo verisidir. " +
            "Ulaşım dışındaki konularda kibarca konuya dön.";

        private readonly HttpClient _http;
        private readonly string _anahtar;
        private readonly string _model;
        private readonly AsistanAraclari _araclar;
        private JArray _gecmis = new JArray();

        public GeminiAsistani(HttpClient http, string anahtar, string model, AsistanAraclari araclar)
        {
            _http = http;
            _anahtar = anahtar;
            _model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
            _araclar = araclar;
        }

        public void Temizle() => _gecmis = new JArray();

        /// <summary>Soruyu gönderir. Hata olursa sohbet geçmişi sorudan önceki haline döner.</summary>
        public async Task<string> SorAsync(string soru)
        {
            var sohbet = (JArray)_gecmis.DeepClone();
            sohbet.Add(new JObject { ["role"] = "user", ["parts"] = new JArray(new JObject { ["text"] = soru }) });

            for (int tur = 0; tur < EnFazlaTur; tur++)
            {
                JObject icerik = await GonderAsync(sohbet).ConfigureAwait(false);
                sohbet.Add(icerik); // olduğu gibi eklenir: model imzaları (thoughtSignature) korunmalı

                var parcalar = icerik["parts"] as JArray ?? new JArray();
                var cagrilar = parcalar.Select(p => p["functionCall"]).OfType<JObject>().ToList();
                if (cagrilar.Count == 0)
                {
                    string metin = string.Concat(parcalar
                        .Where(p => (bool?)p["thought"] != true)
                        .Select(p => (string)p["text"])).Trim();
                    if (metin.Length == 0) throw new AsistanException("Asistan boş cevap verdi. Soruyu farklı biçimde deneyin.");
                    _gecmis = sohbet;
                    return metin;
                }

                sohbet.Add(new JObject
                {
                    ["role"] = "user",
                    ["parts"] = new JArray(cagrilar.Select(CagriyiCalistir))
                });
            }

            throw new AsistanException("Asistan cevabı tamamlayamadı. Soruyu daha kısa sorun.");
        }

        private JObject CagriyiCalistir(JObject cagri)
        {
            string ad = (string)cagri["name"];
            var cevap = new JObject
            {
                ["name"] = ad,
                ["response"] = _araclar.Calistir(ad, cagri["args"] as JObject ?? new JObject())
            };
            if (cagri["id"] != null) cevap["id"] = cagri["id"];
            return new JObject { ["functionResponse"] = cevap };
        }

        private async Task<JObject> GonderAsync(JArray sohbet)
        {
            var govde = new JObject
            {
                ["systemInstruction"] = new JObject { ["parts"] = new JArray(new JObject { ["text"] = Talimat }) },
                ["contents"] = sohbet,
                ["tools"] = new JArray(new JObject { ["functionDeclarations"] = AsistanAraclari.Bildirimler })
            };

            try
            {
                using (var istek = new HttpRequestMessage(HttpMethod.Post,
                    $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(_model)}:generateContent"))
                {
                    istek.Headers.Add("x-goog-api-key", _anahtar);
                    istek.Content = new StringContent(govde.ToString(Formatting.None), Encoding.UTF8, "application/json");
                    using (var cevap = await _http.SendAsync(istek).ConfigureAwait(false))
                    {
                        string metin = await cevap.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!cevap.IsSuccessStatusCode) throw new AsistanException(HataMesaji(cevap.StatusCode, metin));
                        return JObject.Parse(metin)["candidates"]?.FirstOrDefault()?["content"] as JObject
                            ?? throw new AsistanException("Asistan bu soruya cevap vermedi.");
                    }
                }
            }
            catch (HttpRequestException e)
            {
                throw new AsistanException("İnternete bağlanılamadı. Diğer sayfalar internetsiz çalışmaya devam eder.", e);
            }
            catch (TaskCanceledException e)
            {
                throw new AsistanException("Asistan zamanında cevap vermedi. Tekrar deneyin.", e);
            }
            catch (JsonException e)
            {
                throw new AsistanException("Asistandan anlaşılmayan bir cevap geldi. Tekrar deneyin.", e);
            }
        }

        private string HataMesaji(HttpStatusCode kod, string govde)
        {
            if (kod == HttpStatusCode.Unauthorized || kod == HttpStatusCode.Forbidden || govde.Contains("API_KEY_INVALID"))
                return "API anahtarı geçersiz. GEMINI_API_KEY değerini kontrol edin.";
            if (kod == HttpStatusCode.NotFound)
                return $"'{_model}' modeli bulunamadı. GEMINI_MODEL değişkeniyle güncel bir model adı verin.";
            if ((int)kod == 429)
                return "Kullanım sınırı doldu. Biraz bekleyip tekrar deneyin.";
            return $"Asistan hatası (HTTP {(int)kod}). Biraz sonra tekrar deneyin.";
        }
    }
}
