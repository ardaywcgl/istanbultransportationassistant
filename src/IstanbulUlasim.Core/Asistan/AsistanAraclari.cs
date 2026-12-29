using System;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;
using Newtonsoft.Json.Linq;

namespace IstanbulUlasim.Asistan
{
    /// <summary>Yapay zekânın çağırabildiği işlevler. Cevaplar uygulamanın kendi verisinden gelir.</summary>
    public sealed class AsistanAraclari
    {
        private readonly UlasimAgi _ag;
        private readonly RotaMotoru _motor;
        private readonly Func<TimeSpan> _saat;

        public AsistanAraclari(UlasimAgi ag, RotaMotoru motor, Func<TimeSpan> saat)
        {
            _ag = ag;
            _motor = motor;
            _saat = saat;
        }

        public static JArray Bildirimler => JArray.Parse(@"[
  { ""name"": ""rota_bul"",
    ""description"": ""İki durak arasındaki rotayı, süreyi ve ücreti uygulamanın rota motorundan alır."",
    ""parameters"": { ""type"": ""object"", ""required"": [""nereden"", ""nereye""], ""properties"": {
      ""nereden"": { ""type"": ""string"", ""description"": ""Başlangıç durağı"" },
      ""nereye"": { ""type"": ""string"", ""description"": ""Varış durağı"" },
      ""tercih"": { ""type"": ""string"", ""enum"": [""en_hizli"", ""en_az_aktarma""] } } } },
  { ""name"": ""hat_bilgisi"",
    ""description"": ""Bir hattın duraklarını, sefer aralığını ve çalışma saatlerini verir. Kod örnekleri: M2, T1, 500T."",
    ""parameters"": { ""type"": ""object"", ""required"": [""kod""], ""properties"": {
      ""kod"": { ""type"": ""string"" } } } }
]");

        public JObject Calistir(string ad, JObject girdi)
        {
            switch (ad)
            {
                case "rota_bul": return RotaBul(girdi);
                case "hat_bilgisi": return HatBilgisi(girdi);
                default: return Hata("Bilinmeyen araç: " + ad);
            }
        }

        private JObject RotaBul(JObject girdi)
        {
            string nereden = (string)girdi["nereden"], nereye = (string)girdi["nereye"];
            Durak bas = _ag.DurakBul(nereden), son = _ag.DurakBul(nereye);
            if (bas == null) return Hata($"'{nereden}' adında bir durak yok.");
            if (son == null) return Hata($"'{nereye}' adında bir durak yok.");
            if (bas == son) return Hata("Başlangıç ve varış aynı durak.");

            IRotaStratejisi strateji = (string)girdi["tercih"] == "en_az_aktarma"
                ? (IRotaStratejisi)new EnAzAktarmaStratejisi()
                : new EnHizliStrateji();
            Rota rota = _motor.Bul(bas, son, strateji, _saat());
            if (rota == null) return Hata("Bu saatte iki durak arasında sefer yok.");

            return new JObject
            {
                ["nereden"] = bas.Ad,
                ["nereye"] = son.Ad,
                ["toplam_dakika"] = rota.ToplamDakika,
                ["aktarma"] = rota.AktarmaSayisi,
                ["ucret_tam_tl"] = new TamKart(0, "", 0).RotaUcreti(rota.BinisSayisi),
                ["ucret_ogrenci_tl"] = new OgrenciKart(0, "", 0).RotaUcreti(rota.BinisSayisi),
                ["adimlar"] = new JArray(rota.Adimlar.Select(a => $"{a.Baslik}: {a.Aciklama}"))
            };
        }

        private JObject HatBilgisi(JObject girdi)
        {
            Hat hat = _ag.HatBul((string)girdi["kod"]);
            if (hat == null) return Hata("Bu kodda bir hat yok. Hatlar: " + string.Join(", ", _ag.Hatlar.Select(h => h.Kod)));
            return new JObject
            {
                ["kod"] = hat.Kod,
                ["ad"] = hat.Ad,
                ["tur"] = hat.TurAdi,
                ["sefer_araligi_dk"] = hat.SeferAraligiDk,
                ["calisma_saatleri"] = hat.YirmiDortSaat ? "24 saat" : $"{hat.IlkSefer:hh\\:mm} - {hat.SonSefer:hh\\:mm}",
                ["duraklar"] = new JArray(hat.Duraklar.Select(d => d.Ad))
            };
        }

        private static JObject Hata(string mesaj) => new JObject { ["hata"] = mesaj };
    }
}
