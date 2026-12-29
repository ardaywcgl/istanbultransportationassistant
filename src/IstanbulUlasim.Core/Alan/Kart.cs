using System;

namespace IstanbulUlasim.Alan
{
    /// <summary>
    /// İstanbulkart. Bakiye dışarıdan doğrudan değiştirilemez; yalnızca <see cref="Yukle"/> ve <see cref="Ode"/>
    /// ile değişir (kapsülleme). Ücret, kartın türüne göre belirlenir (çok biçimlilik).
    /// </summary>
    public abstract class Kart
    {
        public const decimal EnFazlaYukleme = 5000m;

        protected Kart(int id, string numara, decimal bakiye)
        {
            if (bakiye < 0) throw new ArgumentOutOfRangeException(nameof(bakiye));
            Id = id;
            Numara = numara;
            Bakiye = bakiye;
        }

        public int Id { get; }
        public string Numara { get; }
        public decimal Bakiye { get; private set; }
        public abstract string TurAdi { get; }

        /// <summary>Yolculuktaki kaçıncı biniş olduğuna göre ücret. İlk biniş 1'dir, sonrakiler aktarmadır.</summary>
        public abstract decimal BinisUcreti(int binisSirasi);

        public decimal RotaUcreti(int binisSayisi)
        {
            decimal toplam = 0;
            for (int i = 1; i <= binisSayisi; i++) toplam += BinisUcreti(i);
            return toplam;
        }

        public void Yukle(decimal tutar)
        {
            YuklemeKontrol(tutar);
            Bakiye += tutar;
        }

        public void Ode(decimal tutar)
        {
            OdemeKontrol(tutar);
            Bakiye -= tutar;
        }

        public static void YuklemeKontrol(decimal tutar)
        {
            if (tutar <= 0 || tutar > EnFazlaYukleme)
                throw new ArgumentOutOfRangeException(nameof(tutar), $"Yükleme tutarı 0 ile {EnFazlaYukleme:N0} ₺ arasında olmalı.");
        }

        public void OdemeKontrol(decimal tutar)
        {
            if (tutar <= 0) throw new ArgumentOutOfRangeException(nameof(tutar));
            if (tutar > Bakiye) throw new YetersizBakiyeException(Bakiye, tutar);
        }

        /// <summary>Tarife dizisinden ücret seçer; dizi biterse son aktarma ücreti geçerlidir.</summary>
        protected static decimal TarifedenSec(decimal[] tarife, int binisSirasi)
        {
            if (binisSirasi < 1) throw new ArgumentOutOfRangeException(nameof(binisSirasi));
            return tarife[Math.Min(binisSirasi, tarife.Length) - 1];
        }

        public static Kart Olustur(string tur, int id, string numara, decimal bakiye)
        {
            switch (tur)
            {
                case "Tam": return new TamKart(id, numara, bakiye);
                case "Öğrenci": return new OgrenciKart(id, numara, bakiye);
                default: throw new ArgumentException($"Bilinmeyen kart türü: {tur}");
            }
        }
    }

    public sealed class TamKart : Kart
    {
        private static readonly decimal[] Tarife = { 46.20m, 34.40m, 26.42m, 17.18m };

        public TamKart(int id, string numara, decimal bakiye) : base(id, numara, bakiye) { }
        public override string TurAdi => "Tam";
        public override decimal BinisUcreti(int binisSirasi) => TarifedenSec(Tarife, binisSirasi);
    }

    public sealed class OgrenciKart : Kart
    {
        private static readonly decimal[] Tarife = { 22.55m, 11.21m };

        public OgrenciKart(int id, string numara, decimal bakiye) : base(id, numara, bakiye) { }
        public override string TurAdi => "Öğrenci";
        public override decimal BinisUcreti(int binisSirasi) => TarifedenSec(Tarife, binisSirasi);
    }

    public sealed class YetersizBakiyeException : Exception
    {
        public YetersizBakiyeException(decimal bakiye, decimal gereken)
            : base($"Bakiye yetersiz. Bakiye: {bakiye:N2} ₺, gereken: {gereken:N2} ₺.")
        {
            Bakiye = bakiye;
            Gereken = gereken;
        }

        public decimal Bakiye { get; }
        public decimal Gereken { get; }
    }
}
