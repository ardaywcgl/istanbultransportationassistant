using System;
using System.Collections.Generic;
using System.Linq;
using IstanbulUlasim.Alan;

namespace IstanbulUlasim.Motor
{
    /// <summary>
    /// Dijkstra algoritmasıyla rota bulur. Düğüm yalnızca durak değil, (durak, içinde bulunulan hat) ikilisidir;
    /// böylece her hat değişimi ayrı bir "biniş" kenarı olur ve bekleme süresi doğru hesaplanır.
    /// Hat null ise yolcu durakta yayadır. Hattın açık olup olmadığına ve trafiğe, yolcunun o noktaya
    /// vardığı saate göre bakılır.
    /// </summary>
    public sealed class RotaMotoru
    {
        /// <summary>Perona/iskeleye ulaşma payı.</summary>
        public const double PeronDk = 2;

        private readonly UlasimAgi _ag;
        private readonly ILookup<Durak, KeyValuePair<Durak, double>> _yuruyus;

        public RotaMotoru(UlasimAgi ag)
        {
            _ag = ag ?? throw new ArgumentNullException(nameof(ag));
            _yuruyus = ag.Yuruyusler
                .SelectMany(y => new[] { new { Bas = y.A, Son = y.B, y.Dakika }, new { Bas = y.B, Son = y.A, y.Dakika } })
                .ToLookup(x => x.Bas, x => new KeyValuePair<Durak, double>(x.Son, x.Dakika));
        }

        /// <returns>En iyi rota; bu saatte ulaşım yoksa null.</returns>
        public Rota Bul(Durak bas, Durak son, IRotaStratejisi strateji, TimeSpan saat)
        {
            if (bas == null) throw new ArgumentNullException(nameof(bas));
            if (son == null) throw new ArgumentNullException(nameof(son));
            if (bas == son) throw new ArgumentException("Başlangıç ve varış aynı durak olamaz.");

            var baslangic = new Dugum(bas, null);
            var hedef = new Dugum(son, null);
            var maliyet = new Dictionary<Dugum, double> { [baslangic] = 0 };
            var gecen = new Dictionary<Dugum, double> { [baslangic] = 0 }; // yola çıkıştan beri geçen dakika
            var gelis = new Dictionary<Dugum, Hareket>();
            var kesin = new HashSet<Dugum>();
            var kuyruk = new OncelikKuyrugu();
            kuyruk.Ekle(baslangic, 0);

            while (kuyruk.Cikar(out Dugum simdiki))
            {
                if (!kesin.Add(simdiki)) continue;
                if (simdiki.Equals(hedef)) return RotayiKur(gelis, hedef);

                TimeSpan an = GunIcinde(saat + TimeSpan.FromMinutes(gecen[simdiki]));
                foreach (Hareket h in Hareketler(simdiki, an))
                {
                    double yeni = maliyet[simdiki] + strateji.Maliyet(h.Dakika, h.BinisMi);
                    if (maliyet.TryGetValue(h.Son, out double eski) && eski <= yeni) continue;
                    maliyet[h.Son] = yeni;
                    gecen[h.Son] = gecen[simdiki] + h.Dakika;
                    gelis[h.Son] = h;
                    kuyruk.Ekle(h.Son, yeni);
                }
            }

            return null;
        }

        private IEnumerable<Hareket> Hareketler(Dugum d, TimeSpan an)
        {
            if (d.Hat == null)
            {
                foreach (Hat hat in _ag.DuraktanGecenHatlar(d.Durak).Where(h => h.HizmetteMi(an)))
                    yield return new Hareket(d, new Dugum(d.Durak, hat), hat.OrtalamaBeklemeDk + PeronDk);

                foreach (var y in _yuruyus[d.Durak])
                    yield return new Hareket(d, new Dugum(y.Key, null), y.Value);
                yield break;
            }

            yield return new Hareket(d, new Dugum(d.Durak, null), 0); // iniş

            var duraklar = d.Hat.Duraklar;
            for (int i = 0; i < duraklar.Count; i++)
            {
                if (duraklar[i] != d.Durak) continue;
                foreach (int k in new[] { i - 1, i + 1 })
                {
                    if (k < 0 || k >= duraklar.Count) continue;
                    double km = d.Hat.MesafeKm(d.Durak, duraklar[k]);
                    yield return new Hareket(d, new Dugum(duraklar[k], d.Hat), d.Hat.SureDakika(km, an));
                }
            }
        }

        private static TimeSpan GunIcinde(TimeSpan t) => TimeSpan.FromTicks(t.Ticks % TimeSpan.TicksPerDay);

        private static Rota RotayiKur(Dictionary<Dugum, Hareket> gelis, Dugum hedef)
        {
            var hareketler = new List<Hareket>();
            for (Dugum d = hedef; gelis.TryGetValue(d, out Hareket h); d = h.Bas) hareketler.Add(h);
            hareketler.Reverse();

            var adimlar = new List<RotaAdimi>();
            Durak binis = null;
            double bekleme = 0, yolculuk = 0;

            foreach (Hareket h in hareketler)
            {
                if (h.BinisMi)
                {
                    binis = h.Bas.Durak;
                    bekleme = h.Dakika;
                    yolculuk = 0;
                }
                else if (h.InisMi)
                {
                    adimlar.Add(new BinisAdimi(h.Bas.Hat, binis, h.Bas.Durak, bekleme, yolculuk));
                }
                else if (h.Bas.Hat != null)
                {
                    yolculuk += h.Dakika;
                }
                else
                {
                    adimlar.Add(new YuruyusAdimi(h.Bas.Durak, h.Son.Durak, h.Dakika));
                }
            }

            return new Rota(adimlar);
        }

        private struct Dugum : IEquatable<Dugum>
        {
            public Dugum(Durak durak, Hat hat)
            {
                Durak = durak;
                Hat = hat;
            }

            public Durak Durak { get; }
            public Hat Hat { get; }

            public bool Equals(Dugum d) => ReferenceEquals(Durak, d.Durak) && ReferenceEquals(Hat, d.Hat);
            public override bool Equals(object obj) => obj is Dugum d && Equals(d);
            public override int GetHashCode() => Durak.GetHashCode() * 397 ^ (Hat?.GetHashCode() ?? 0);
        }

        private sealed class Hareket
        {
            public Hareket(Dugum bas, Dugum son, double dakika)
            {
                Bas = bas;
                Son = son;
                Dakika = dakika;
            }

            public Dugum Bas { get; }
            public Dugum Son { get; }
            public double Dakika { get; }
            public bool BinisMi => Bas.Hat == null && Son.Hat != null;
            public bool InisMi => Bas.Hat != null && Son.Hat == null;
        }

        /// <summary>.NET Framework'te hazır öncelik kuyruğu olmadığı için SortedDictionary üzerine kuruldu.</summary>
        private sealed class OncelikKuyrugu
        {
            private readonly SortedDictionary<double, Queue<Dugum>> _kova = new SortedDictionary<double, Queue<Dugum>>();

            public void Ekle(Dugum d, double oncelik)
            {
                if (!_kova.TryGetValue(oncelik, out var kuyruk)) _kova[oncelik] = kuyruk = new Queue<Dugum>();
                kuyruk.Enqueue(d);
            }

            public bool Cikar(out Dugum d)
            {
                d = default;
                if (_kova.Count == 0) return false;
                var ilk = _kova.First();
                d = ilk.Value.Dequeue();
                if (ilk.Value.Count == 0) _kova.Remove(ilk.Key);
                return true;
            }
        }
    }
}
