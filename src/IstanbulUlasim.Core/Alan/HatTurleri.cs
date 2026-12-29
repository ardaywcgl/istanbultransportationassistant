using System;
using System.Collections.Generic;

namespace IstanbulUlasim.Alan
{
    public class MetroHatti : Hat
    {
        public MetroHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Metro";
        protected override double OrtalamaHizKmSaat => 36;
    }

    /// <summary>Havalimanı metrosu gibi az duraklı hızlı hatlar.</summary>
    public sealed class EkspresMetroHatti : MetroHatti
    {
        public EkspresMetroHatti(HatBilgisi bilgi) : base(bilgi) { }
        protected override double OrtalamaHizKmSaat => 75;
    }

    public sealed class MarmarayHatti : Hat
    {
        public MarmarayHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Marmaray";
        protected override double OrtalamaHizKmSaat => 40;
    }

    public sealed class TramvayHatti : Hat
    {
        public TramvayHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Tramvay";
        protected override double OrtalamaHizKmSaat => 16;
    }

    public sealed class FunikulerHatti : Hat
    {
        public FunikulerHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Füniküler";
        protected override double OrtalamaHizKmSaat => 15;
    }

    /// <summary>Kendi yolundan gider, trafikten etkilenmez.</summary>
    public sealed class MetrobusHatti : Hat
    {
        public MetrobusHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Metrobüs";
        protected override double OrtalamaHizKmSaat => 34;
    }

    public sealed class VapurHatti : Hat
    {
        public VapurHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Vapur";
        protected override double OrtalamaHizKmSaat => 20;
    }

    /// <summary>Trafiğe girer: yoğun saatlerde aynı mesafe daha uzun sürer.</summary>
    public sealed class OtobusHatti : Hat
    {
        private const double YogunSaatKatsayisi = 1.5;

        public OtobusHatti(HatBilgisi bilgi) : base(bilgi) { }
        public override string TurAdi => "Otobüs";
        protected override double OrtalamaHizKmSaat => 21;

        public override double SureDakika(double km, TimeSpan saat)
        {
            double sure = base.SureDakika(km, saat);
            return YogunMu(saat) ? sure * YogunSaatKatsayisi : sure;
        }

        private static bool YogunMu(TimeSpan saat) =>
            (saat >= TimeSpan.FromHours(7) && saat < TimeSpan.FromHours(10)) ||
            (saat >= TimeSpan.FromHours(17) && saat < TimeSpan.FromHours(20));
    }

    /// <summary>Veritabanındaki tür adından doğru alt sınıfı üretir (factory).</summary>
    public static class HatFabrikasi
    {
        private static readonly Dictionary<string, Func<HatBilgisi, Hat>> Ureticiler =
            new Dictionary<string, Func<HatBilgisi, Hat>>
            {
                ["Metro"] = b => new MetroHatti(b),
                ["EkspresMetro"] = b => new EkspresMetroHatti(b),
                ["Marmaray"] = b => new MarmarayHatti(b),
                ["Tramvay"] = b => new TramvayHatti(b),
                ["Funikuler"] = b => new FunikulerHatti(b),
                ["Metrobus"] = b => new MetrobusHatti(b),
                ["Vapur"] = b => new VapurHatti(b),
                ["Otobus"] = b => new OtobusHatti(b)
            };

        public static Hat Olustur(HatBilgisi bilgi)
        {
            if (!Ureticiler.TryGetValue(bilgi.Tur, out var uretici))
                throw new ArgumentException($"Bilinmeyen hat türü: {bilgi.Tur}");
            return uretici(bilgi);
        }
    }
}
