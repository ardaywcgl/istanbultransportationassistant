using System;
using System.Collections.Generic;
using System.Linq;

namespace IstanbulUlasim.Alan
{
    /// <summary>Rotanın bir parçası: ya bir araca biniş ya da yürüyüş.</summary>
    public abstract class RotaAdimi
    {
        protected RotaAdimi(Durak bas, Durak son)
        {
            Bas = bas;
            Son = son;
        }

        public Durak Bas { get; }
        public Durak Son { get; }
        public abstract double Dakika { get; }
        public abstract string Baslik { get; }
        public abstract string Aciklama { get; }
        public abstract string RenkKodu { get; }

        /// <summary>Haritada çizilecek noktalar.</summary>
        public abstract IReadOnlyList<Konum> Yol { get; }
    }

    public sealed class BinisAdimi : RotaAdimi
    {
        public BinisAdimi(Hat hat, Durak bas, Durak son, double beklemeDk, double yolculukDk) : base(bas, son)
        {
            Hat = hat;
            BeklemeDk = beklemeDk;
            YolculukDk = yolculukDk;
            var sira = hat.Duraklar.ToList();
            DurakSayisi = Math.Abs(sira.IndexOf(bas) - sira.IndexOf(son));
        }

        public Hat Hat { get; }
        public double BeklemeDk { get; }
        public double YolculukDk { get; }
        public int DurakSayisi { get; }

        public override double Dakika => BeklemeDk + YolculukDk;
        public override string Baslik => $"{Hat.TurAdi} {Hat.Kod}";
        public override string Aciklama =>
            $"{Bas.Ad} → {Son.Ad} · {DurakSayisi} durak · yaklaşık {Math.Ceiling(BeklemeDk):0} dk bekleme";
        public override string RenkKodu => Hat.RenkKodu;
        public override IReadOnlyList<Konum> Yol => Hat.Yol(Bas, Son);
    }

    public sealed class YuruyusAdimi : RotaAdimi
    {
        private readonly double _dakika;

        public YuruyusAdimi(Durak bas, Durak son, double dakika) : base(bas, son)
        {
            _dakika = dakika;
        }

        public override double Dakika => _dakika;
        public override string Baslik => "Yürüyüş";
        public override string Aciklama => $"{Bas.Ad} → {Son.Ad}";
        public override string RenkKodu => "#6B7280";
        public override IReadOnlyList<Konum> Yol => new[] { Bas.Konum, Son.Konum };
    }

    public sealed class Rota
    {
        public Rota(IEnumerable<RotaAdimi> adimlar)
        {
            Adimlar = adimlar.ToList();
            if (Adimlar.Count == 0) throw new ArgumentException("Rota en az bir adım içermeli.");
        }

        public IReadOnlyList<RotaAdimi> Adimlar { get; }
        public Durak Bas => Adimlar[0].Bas;
        public Durak Son => Adimlar[Adimlar.Count - 1].Son;
        public int ToplamDakika => (int)Math.Ceiling(Adimlar.Sum(a => a.Dakika));
        public int BinisSayisi => Adimlar.OfType<BinisAdimi>().Count();
        public int AktarmaSayisi => Math.Max(0, BinisSayisi - 1);
    }
}
