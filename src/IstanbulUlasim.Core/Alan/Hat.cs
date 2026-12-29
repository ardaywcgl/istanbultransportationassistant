using System;
using System.Collections.Generic;
using System.Linq;

namespace IstanbulUlasim.Alan
{
    /// <summary>
    /// Bütün hat türlerinin ortak atası. Ortak davranış (sefer saatleri, bekleme, güzergâh) burada;
    /// türe göre değişen davranış (hız, trafik etkisi) alt sınıflardadır.
    /// </summary>
    public abstract class Hat
    {
        private static readonly TimeSpan BirGun = TimeSpan.FromHours(24);
        private readonly List<GuzergahNoktasi> _guzergah;

        protected Hat(HatBilgisi bilgi)
        {
            Kod = bilgi.Kod;
            Ad = bilgi.Ad;
            RenkKodu = bilgi.RenkKodu;
            IlkSefer = bilgi.IlkSefer;
            SonSefer = bilgi.SonSefer;
            SeferAraligiDk = bilgi.SeferAraligiDk;
            _guzergah = bilgi.Guzergah.ToList();
            Duraklar = _guzergah.Where(n => n.Durak != null).Select(n => n.Durak).ToList();

            if (Duraklar.Count < 2)
                throw new ArgumentException($"{Kod} hattında en az iki durak olmalı.");
            if (SeferAraligiDk <= 0)
                throw new ArgumentException($"{Kod} hattının sefer aralığı pozitif olmalı.");
        }

        public string Kod { get; }
        public string Ad { get; }
        public string RenkKodu { get; }
        public TimeSpan IlkSefer { get; }
        public TimeSpan SonSefer { get; }
        public int SeferAraligiDk { get; }
        public IReadOnlyList<Durak> Duraklar { get; }

        /// <summary>Kullanıcıya gösterilen tür adı: Metro, Vapur...</summary>
        public abstract string TurAdi { get; }

        /// <summary>Durak beklemeleri dahil ortalama hız.</summary>
        protected abstract double OrtalamaHizKmSaat { get; }

        public bool YirmiDortSaat => IlkSefer == SonSefer;

        public double OrtalamaBeklemeDk => SeferAraligiDk / 2.0;

        /// <summary>Verilen mesafenin süresi. Trafikten etkilenen türler bu metodu ezer (override).</summary>
        public virtual double SureDakika(double km, TimeSpan saat) => km / OrtalamaHizKmSaat * 60.0;

        /// <summary>Hat bu saatte çalışıyor mu? Son sefer gece yarısını geçebilir.</summary>
        public bool HizmetteMi(TimeSpan saat)
        {
            if (YirmiDortSaat) return true;
            return IlkSefer < SonSefer
                ? saat >= IlkSefer && saat <= SonSefer
                : saat >= IlkSefer || saat <= SonSefer;
        }

        /// <summary>İlk duraktan kalkış saatleri.</summary>
        public IEnumerable<TimeSpan> SeferSaatleri()
        {
            TimeSpan bitis = SonSefer > IlkSefer ? SonSefer : SonSefer + BirGun;
            TimeSpan aralik = TimeSpan.FromMinutes(SeferAraligiDk);
            for (TimeSpan t = IlkSefer; t <= bitis; t += aralik)
            {
                if (YirmiDortSaat && t == bitis) yield break;
                yield return t >= BirGun ? t - BirGun : t;
            }
        }

        /// <summary>İki durak arasındaki güzergâh noktaları (ters yön de olabilir).</summary>
        public IReadOnlyList<Konum> Yol(Durak bas, Durak son)
        {
            int i = _guzergah.FindIndex(n => n.Durak == bas);
            int j = _guzergah.FindIndex(n => n.Durak == son);
            if (i < 0 || j < 0)
                throw new ArgumentException($"Durak {Kod} hattında değil.");

            var parca = _guzergah.Skip(Math.Min(i, j)).Take(Math.Abs(i - j) + 1).Select(n => n.Konum).ToList();
            if (i > j) parca.Reverse();
            return parca;
        }

        public double MesafeKm(Durak bas, Durak son)
        {
            var yol = Yol(bas, son);
            double toplam = 0;
            for (int i = 1; i < yol.Count; i++) toplam += yol[i - 1].MesafeKm(yol[i]);
            return toplam;
        }

        public override string ToString() => $"{Kod} {Ad}";
    }

    /// <summary>Güzergâh üzerindeki nokta: ya bir durak ya da yalnızca çizgiye şekil veren ara nokta.</summary>
    public sealed class GuzergahNoktasi
    {
        public GuzergahNoktasi(Durak durak)
        {
            Durak = durak;
            Konum = durak.Konum;
        }

        public GuzergahNoktasi(Konum konum)
        {
            Konum = konum;
        }

        public Durak Durak { get; }
        public Konum Konum { get; }
    }

    /// <summary>Hat oluşturmak için gereken veriler.</summary>
    public sealed class HatBilgisi
    {
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string Tur { get; set; }
        public string RenkKodu { get; set; }
        public TimeSpan IlkSefer { get; set; }
        public TimeSpan SonSefer { get; set; }
        public int SeferAraligiDk { get; set; }
        public IList<GuzergahNoktasi> Guzergah { get; set; } = new List<GuzergahNoktasi>();
    }
}
