using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraMap;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>İnternetsiz çalışan İstanbul haritası: kıyı çizgisi, hatlar, duraklar ve seçilen rota.</summary>
    [DesignerCategory("Code")]
    public sealed class Harita : XtraUserControl
    {
        private readonly UlasimAgi _ag;
        private readonly MapControl _harita = new MapControl { Dock = DockStyle.Fill };
        private readonly MapItemStorage _zemin = new MapItemStorage();
        private readonly MapItemStorage _hatlar = new MapItemStorage();
        private readonly MapItemStorage _duraklar = new MapItemStorage();
        private readonly MapItemStorage _rota = new MapItemStorage();
        private Rota _gosterilen;

        public Harita(UlasimAgi ag)
        {
            _ag = ag;
            foreach (var depo in new[] { _zemin, _hatlar, _duraklar, _rota })
                _harita.Layers.Add(new VectorItemsLayer { Data = depo, EnableHighlighting = false, EnableSelection = false });

            _harita.NavigationPanelOptions.Visible = false;
            _harita.ShowToolTips = true;
            _harita.MinZoomLevel = 8;
            _harita.MaxZoomLevel = 16;
            Sifirla();

            var kaynak = new LabelControl
            {
                Dock = DockStyle.Bottom,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 24,
                Text = "Yaklaşık demo verisi · Kıyı çizgisi: GSHHG (LGPL)"
            };
            kaynak.Appearance.Font = new Font(Tema.YaziTipi, 8f);
            Tema.IkincilYap(kaynak);

            Controls.Add(_harita);
            Controls.Add(kaynak);
            Ciz();
        }

        public void Ciz()
        {
            _harita.BackColor = Tema.Deniz;
            ZeminiCiz();
            AgiCiz();
            RotayiCiz();
        }

        public void Goster(Rota rota)
        {
            _gosterilen = rota;
            AgiCiz();
            RotayiCiz();
            if (rota == null) Sifirla();
            else _harita.ZoomToFit(_rota.Items.OfType<MapPolyline>().Cast<MapItem>(), 0.4);
        }

        /// <summary>Haritanın ekrandaki hâlinin resmi (PDF raporu için).</summary>
        public Image Goruntu()
        {
            var resim = new Bitmap(_harita.Width, _harita.Height);
            _harita.DrawToBitmap(resim, new Rectangle(Point.Empty, _harita.Size));
            return resim;
        }

        private void Sifirla()
        {
            _harita.CenterPoint = new GeoPoint(41.03, 29.0);
            _harita.ZoomLevel = 11;
        }

        private void ZeminiCiz()
        {
            _zemin.Items.Clear();
            CokgenEkle("kara.txt", Tema.Kara);
            CokgenEkle("gol.txt", Tema.Deniz);
        }

        private void CokgenEkle(string dosya, Color dolgu)
        {
            foreach (var noktalar in GomuluVeri.Cokgenler(dosya))
            {
                var c = new MapPolygon { Fill = dolgu, Stroke = Tema.KaraSiniri, StrokeWidth = 1 };
                c.Points.AddRange(noktalar.Select(Nokta).ToArray());
                _zemin.Items.Add(c);
            }
        }

        /// <summary>Rota seçiliyken bütün hatlar soluk çizilir ki rota öne çıksın.</summary>
        private void AgiCiz()
        {
            bool soluk = _gosterilen != null;
            _hatlar.Items.Clear();
            foreach (Hat hat in _ag.Hatlar)
                _hatlar.Items.Add(Cizgi(hat.Yol(hat.Duraklar[0], hat.Duraklar[hat.Duraklar.Count - 1]),
                    soluk ? Tema.SoluHat : Tema.Renk(hat.RenkKodu), soluk ? 2 : 3, hat.ToString()));

            _duraklar.Items.Clear();
            foreach (Durak d in _ag.Duraklar)
                _duraklar.Items.Add(new MapDot
                {
                    Location = Nokta(d.Konum),
                    Size = soluk ? 5 : 7,
                    Fill = Tema.Kara,
                    Stroke = soluk ? Tema.SoluHat : Tema.IkincilMetin,
                    StrokeWidth = 1,
                    ToolTipPattern = d.Ad + "\n" + string.Join(", ", _ag.DuraktanGecenHatlar(d).Select(h => h.Kod))
                });
        }

        private void RotayiCiz()
        {
            _rota.Items.Clear();
            if (_gosterilen == null) return;

            foreach (RotaAdimi adim in _gosterilen.Adimlar)
                _rota.Items.Add(Cizgi(adim.Yol, Tema.Renk(adim.RenkKodu), 6, adim.Baslik + "\n" + adim.Aciklama));

            foreach (RotaAdimi adim in _gosterilen.Adimlar.Skip(1)) DurakIsareti(adim.Bas, false);
            DurakIsareti(_gosterilen.Bas, true);
            DurakIsareti(_gosterilen.Son, true);
        }

        private void DurakIsareti(Durak durak, bool uc)
        {
            _rota.Items.Add(new MapDot
            {
                Location = Nokta(durak.Konum),
                Size = uc ? 16 : 12,
                Fill = uc ? Tema.Vurgu : Color.White,
                Stroke = uc ? Color.White : Color.FromArgb(28, 32, 38),
                StrokeWidth = 2,
                ToolTipPattern = durak.Ad
            });
            _rota.Items.Add(new MapCallout
            {
                Location = Nokta(durak.Konum),
                Text = durak.Ad,
                Font = new Font(Tema.YaziTipi, 9f, uc ? FontStyle.Bold : FontStyle.Regular)
            });
        }

        private static MapPolyline Cizgi(IEnumerable<Konum> noktalar, Color renk, int kalinlik, string ipucu)
        {
            var c = new MapPolyline { Stroke = renk, StrokeWidth = kalinlik, ToolTipPattern = ipucu };
            c.Points.AddRange(noktalar.Select(Nokta).ToArray());
            return c;
        }

        private static DevExpress.Map.CoordPoint Nokta(Konum k) => new GeoPoint(k.Enlem, k.Boylam);
    }
}
