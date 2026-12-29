using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using IstanbulUlasim.Alan;

namespace IstanbulUlasim.Motor
{
    public sealed class YuruyusBaglantisi
    {
        public YuruyusBaglantisi(Durak a, Durak b, double dakika)
        {
            A = a;
            B = b;
            Dakika = dakika;
        }

        public Durak A { get; }
        public Durak B { get; }
        public double Dakika { get; }
    }

    /// <summary>Duraklar, hatlar ve yürüyüş bağlantılarından oluşan ulaşım ağı.</summary>
    public sealed class UlasimAgi
    {
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
        private readonly ILookup<Durak, Hat> _duraktanGecenler;

        public UlasimAgi(IEnumerable<Durak> duraklar, IEnumerable<Hat> hatlar, IEnumerable<YuruyusBaglantisi> yuruyusler)
        {
            Duraklar = duraklar.OrderBy(d => d.Ad, StringComparer.Create(Turkce, true)).ToList();
            Hatlar = hatlar.ToList();
            Yuruyusler = yuruyusler.ToList();
            _duraktanGecenler = Hatlar.SelectMany(h => h.Duraklar.Select(d => new { d, h })).ToLookup(x => x.d, x => x.h);
        }

        public IReadOnlyList<Durak> Duraklar { get; }
        public IReadOnlyList<Hat> Hatlar { get; }
        public IReadOnlyList<YuruyusBaglantisi> Yuruyusler { get; }

        public IEnumerable<Hat> DuraktanGecenHatlar(Durak durak) => _duraktanGecenler[durak];

        public Hat HatBul(string kod) =>
            string.IsNullOrWhiteSpace(kod) ? null : Hatlar.FirstOrDefault(h => Sadelestir(h.Kod) == Sadelestir(kod));

        /// <summary>
        /// Durağı ada göre bulur; büyük/küçük harf ve Türkçe karakter farkını yok sayar.
        /// Önce tam eşleşme, sonra "ile başlayan", sonra "içeren" denenir.
        /// </summary>
        public Durak DurakBul(string ad)
        {
            string aranan = Sadelestir(ad);
            if (aranan.Length == 0) return null;
            return Duraklar.FirstOrDefault(d => Sadelestir(d.Ad) == aranan)
                ?? Duraklar.FirstOrDefault(d => Sadelestir(d.Ad).StartsWith(aranan, StringComparison.Ordinal))
                ?? Duraklar.FirstOrDefault(d => Sadelestir(d.Ad).Contains(aranan));
        }

        public static string Sadelestir(string metin)
        {
            if (metin == null) return "";
            var sonuc = new StringBuilder();
            foreach (char c in metin.Trim().ToLower(Turkce).Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                sonuc.Append(c == 'ı' ? 'i' : c);
            }
            return sonuc.ToString();
        }
    }
}
