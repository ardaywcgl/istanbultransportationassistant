using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.Rapor
{
    /// <summary>
    /// PDF raporlarının ortak atası: başlık, özet ve bir tablo. Çizim arayüz katmanındadır;
    /// yeni bir rapor eklemek için bu sınıftan türetmek yeterlidir.
    /// </summary>
    public abstract class Rapor
    {
        protected static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

        protected Rapor(string kullanici, DateTime tarih)
        {
            AltBaslik = $"Kullanıcı: {kullanici} · Oluşturma: {tarih.ToString("dd.MM.yyyy HH:mm", Turkce)}";
        }

        public string AltBaslik { get; }
        public abstract string Baslik { get; }
        public abstract string DosyaAdi { get; }

        /// <summary>Ad ve değer çiftleri.</summary>
        public abstract IReadOnlyList<string[]> Ozet { get; }

        public abstract string[] Sutunlar { get; }

        /// <summary>Sütunların sayfa genişliğindeki yüzdesi.</summary>
        public abstract int[] SutunYuzdeleri { get; }

        public abstract IReadOnlyList<string[]> Satirlar { get; }

        /// <summary>Tabloda satır yoksa gösterilecek yazı.</summary>
        public virtual string BosMesaj => "Kayıt yok.";

        protected static string Para(decimal tutar) => tutar.ToString("N2", Turkce) + " TL";
    }

    public sealed class RotaRaporu : Rapor
    {
        private readonly Rota _rota;
        private readonly Kart _kart;
        private readonly TimeSpan _kalkis;

        public RotaRaporu(Rota rota, Kart kart, TimeSpan kalkis, string kullanici, DateTime tarih) : base(kullanici, tarih)
        {
            _rota = rota;
            _kart = kart;
            _kalkis = kalkis;
        }

        public override string Baslik => $"Rota Raporu: {_rota.Bas.Ad} – {_rota.Son.Ad}";
        public override string DosyaAdi => $"Rota {_rota.Bas.Ad} - {_rota.Son.Ad}.pdf";

        public override IReadOnlyList<string[]> Ozet => new[]
        {
            new[] { "Kalkış saati", _kalkis.ToString(@"hh\:mm") },
            new[] { "Toplam süre", $"{_rota.ToplamDakika} dakika (yaklaşık)" },
            new[] { "Aktarma", _rota.AktarmaSayisi == 0 ? "Aktarmasız" : _rota.AktarmaSayisi.ToString(Turkce) },
            new[] { "Ücret", $"{Para(_kart.RotaUcreti(_rota.BinisSayisi))} ({_kart.TurAdi} kart)" }
        };

        public override string[] Sutunlar => new[] { "Sıra", "Araç", "Güzergâh", "Süre" };
        public override int[] SutunYuzdeleri => new[] { 8, 20, 60, 12 };

        public override IReadOnlyList<string[]> Satirlar => _rota.Adimlar.Select((a, i) => new[]
        {
            (i + 1).ToString(Turkce), a.Baslik, a.Aciklama, Math.Ceiling(a.Dakika).ToString("0", Turkce) + " dk"
        }).ToList();
    }

    public sealed class KartRaporu : Rapor
    {
        private readonly Kart _kart;
        private readonly IReadOnlyList<KartIslemi> _islemler;

        public KartRaporu(Kart kart, IReadOnlyList<KartIslemi> islemler, string kullanici, DateTime tarih) : base(kullanici, tarih)
        {
            _kart = kart;
            _islemler = islemler;
        }

        public override string Baslik => "Kart Hesap Özeti";
        public override string DosyaAdi => $"Kart özeti {_kart.TurAdi}.pdf";

        public override IReadOnlyList<string[]> Ozet => new[]
        {
            new[] { "Kart", $"{_kart.TurAdi} – {_kart.Numara}" },
            new[] { "Toplam yükleme", Para(_islemler.Where(i => i.Tutar > 0).Sum(i => i.Tutar)) },
            new[] { "Toplam harcama", Para(-_islemler.Where(i => i.Tutar < 0).Sum(i => i.Tutar)) },
            new[] { "Güncel bakiye", Para(_kart.Bakiye) }
        };

        public override string[] Sutunlar => new[] { "Tarih", "İşlem", "Açıklama", "Tutar (TL)" };
        public override int[] SutunYuzdeleri => new[] { 22, 16, 44, 18 };
        public override string BosMesaj => "Bu kartla henüz işlem yapılmadı.";

        public override IReadOnlyList<string[]> Satirlar => _islemler.Select(i => new[]
        {
            i.Tarih.ToString("dd.MM.yyyy HH:mm", Turkce), i.Tur, i.Aciklama, i.Tutar.ToString("+#,##0.00;-#,##0.00", Turkce)
        }).ToList();
    }
}
