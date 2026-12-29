using System;
using System.Collections.Generic;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>Sayfaların paylaştığı durum: ağ, giriş yapan kullanıcı ve seçili kart.</summary>
    public sealed class Oturum
    {
        private Kart _aktifKart;

        public Oturum(UlasimAgi ag, KartDeposu kartDeposu, Kullanici kullanici)
        {
            Ag = ag;
            Motor = new RotaMotoru(ag);
            KartDeposu = kartDeposu;
            Kullanici = kullanici;
            Kartlar = kartDeposu.Kartlar(kullanici);
            _aktifKart = Kartlar[0];
        }

        /// <summary>Kart seçimi veya bakiyesi değiştiğinde tetiklenir.</summary>
        public event EventHandler KartDegisti;

        public UlasimAgi Ag { get; }
        public RotaMotoru Motor { get; }
        public KartDeposu KartDeposu { get; }
        public Kullanici Kullanici { get; }
        public IReadOnlyList<Kart> Kartlar { get; }

        public Kart AktifKart
        {
            get => _aktifKart;
            set
            {
                if (_aktifKart == value) return;
                _aktifKart = value;
                KartDegisti?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Yukle(decimal tutar)
        {
            KartDeposu.Yukle(_aktifKart, tutar);
            KartDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Ode(decimal tutar, string aciklama)
        {
            KartDeposu.Ode(_aktifKart, tutar, aciklama);
            KartDegisti?.Invoke(this, EventArgs.Empty);
        }
    }
}
