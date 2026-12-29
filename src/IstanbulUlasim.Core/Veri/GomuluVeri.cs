using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using IstanbulUlasim.Alan;

namespace IstanbulUlasim.Veri
{
    /// <summary>Uygulamanın içine gömülü metin dosyalarını okur.</summary>
    public static class GomuluVeri
    {
        public static IEnumerable<string[]> Satirlar(string dosya) =>
            HamSatirlar(dosya).Select(s => s.Split(';'));

        /// <summary>Çevrimdışı haritanın çokgenleri ("kara.txt", "gol.txt").</summary>
        public static IReadOnlyList<IReadOnlyList<Konum>> Cokgenler(string dosya) =>
            HamSatirlar(dosya)
                .Select(s => (IReadOnlyList<Konum>)s.Split(' ').Select(KonumOku).ToList())
                .ToList();

        public static Konum KonumOku(string metin)
        {
            string[] p = metin.Split(',');
            return new Konum(Sayi(p[0]), Sayi(p[1]));
        }

        public static double Sayi(string metin) => double.Parse(metin, CultureInfo.InvariantCulture);

        private static IEnumerable<string> HamSatirlar(string dosya)
        {
            using (Stream akis = typeof(GomuluVeri).GetTypeInfo().Assembly.GetManifestResourceStream(dosya))
            {
                if (akis == null) throw new FileNotFoundException("Gömülü veri bulunamadı", dosya);
                using (var okuyucu = new StreamReader(akis, Encoding.UTF8))
                {
                    string satir;
                    while ((satir = okuyucu.ReadLine()) != null)
                        if (satir.Length > 0 && satir[0] != '#') yield return satir;
                }
            }
        }
    }
}
