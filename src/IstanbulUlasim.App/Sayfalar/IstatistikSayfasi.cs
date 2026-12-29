using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using IstanbulUlasim.Alan;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.App.Sayfalar
{
    [DesignerCategory("Code")]
    public sealed class IstatistikSayfasi : Sayfa
    {
        private readonly ChartControl _aktarma;
        private readonly ChartControl _uzunluk;
        private readonly ChartControl _harcama;
        private readonly LabelControl _harcamaBasligi = Tema.Etiket("", 11f, kalin: true);

        public IstatistikSayfasi(Oturum oturum) : base(oturum)
        {
            var ag = oturum.Ag;
            double km = ag.Hatlar.Sum(Uzunluk);

            var sayilar = Tema.Yatay(-25, -25, -25, -25);
            sayilar.Controls.Add(Sayi(ag.Hatlar.Count.ToString(), "hat"), 0, 0);
            sayilar.Controls.Add(Sayi(ag.Duraklar.Count.ToString(), "durak"), 1, 0);
            sayilar.Controls.Add(Sayi(ag.Duraklar.Count(d => ag.DuraktanGecenHatlar(d).Count() > 1).ToString(), "aktarma durağı"), 2, 0);
            sayilar.Controls.Add(Sayi($"{km:N0} km", "toplam hat uzunluğu (yaklaşık)"), 3, 0);

            _aktarma = Cubuk(ag.Duraklar
                .Select(d => new Olcum(d.Ad, ag.DuraktanGecenHatlar(d).Count()))
                .OrderByDescending(v => v.Deger).ThenBy(v => v.Ad, StringComparer.CurrentCulture).Take(10), yatay: true, "{V:0}");
            _uzunluk = Cubuk(ag.Hatlar.GroupBy(h => h.TurAdi)
                .Select(g => new Olcum(g.Key, g.Sum(Uzunluk)))
                .OrderByDescending(v => v.Deger), yatay: true, "{V:N0} km");
            _harcama = Cubuk(Enumerable.Empty<Olcum>(), yatay: false, "{V:N2} ₺");

            var sag = Tema.Dikey(30, -1, 30, -1);
            sag.RowStyles[1].Height = sag.RowStyles[3].Height = 50;
            sag.Controls.Add(Tema.Etiket("Türe göre hat uzunluğu", 11f, kalin: true), 0, 0);
            sag.Controls.Add(_uzunluk, 0, 1);
            sag.Controls.Add(_harcamaBasligi, 0, 2);
            sag.Controls.Add(_harcama, 0, 3);

            var sol = Tema.Dikey(30, -1);
            sol.Controls.Add(Tema.Etiket("En çok hattın geçtiği 10 durak", 11f, kalin: true), 0, 0);
            sol.Controls.Add(_aktarma, 0, 1);

            var grafikler = Tema.Yatay(-50, -50);
            grafikler.Controls.Add(sol, 0, 0);
            grafikler.Controls.Add(sag, 1, 0);

            var ana = Tema.Dikey(84, -1);
            ana.Controls.Add(sayilar, 0, 0);
            ana.Controls.Add(grafikler, 0, 1);
            Controls.Add(ana);
            TemaDegisti();
        }

        public override string Baslik => "İstatistik";

        public override void Gosterildi()
        {
            var harcamalar = Oturum.KartDeposu.Gecmis(Oturum.AktifKart).Where(i => i.Tutar < 0).ToList();
            var gunler = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(i - 6)).Select(g =>
                new Olcum(g.ToString("d MMM"), GunToplami(harcamalar, g))).ToList();
            _harcama.Series[0].DataSource = gunler;
            _harcama.Visible = gunler.Any(g => g.Deger.HasValue);
            _harcamaBasligi.Text = _harcama.Visible
                ? $"{Oturum.AktifKart.TurAdi} kart: son 7 günün yolculuk harcaması"
                : $"{Oturum.AktifKart.TurAdi} kartla son 7 günde yolculuk yapılmadı";
        }

        public override void TemaDegisti()
        {
            foreach (ChartControl g in new[] { _aktarma, _uzunluk, _harcama })
                ((BarSeriesView)g.Series[0].View).Color = Tema.Vurgu;
        }

        /// <summary>Harcama olmayan gün null döner; grafikte boş bırakılır.</summary>
        private static double? GunToplami(IEnumerable<KartIslemi> harcamalar, DateTime gun)
        {
            decimal toplam = -harcamalar.Where(i => i.Tarih.Date == gun).Sum(i => i.Tutar);
            return toplam > 0 ? (double?)toplam : null;
        }

        private static double Uzunluk(Hat h) => h.MesafeKm(h.Duraklar[0], h.Duraklar[h.Duraklar.Count - 1]);

        private static Control Sayi(string deger, string aciklama)
        {
            var t = Tema.Dikey(46, 26);
            t.Controls.Add(Tema.Etiket(deger, 22f, kalin: true), 0, 0);
            t.Controls.Add(Tema.Etiket(aciklama, 9.75f, ikincil: true), 0, 1);
            return t;
        }

        /// <summary>Tek serili, tek renkli çubuk grafik. Değerler etikette yazdığı için eksen ve ızgara gizlidir.</summary>
        private static ChartControl Cubuk(IEnumerable<Olcum> veriler, bool yatay, string etiketBicimi)
        {
            var seri = new Series("Değer", ViewType.Bar)
            {
                DataSource = veriler.ToList(),
                ArgumentDataMember = nameof(Olcum.Ad),
                LabelsVisibility = DefaultBoolean.True,
                ArgumentScaleType = ScaleType.Qualitative,
                CrosshairLabelPattern = "{A}: " + etiketBicimi
            };
            seri.ValueDataMembers.AddRange(nameof(Olcum.Deger));
            seri.Label.TextPattern = etiketBicimi;
            ((BarSeriesLabel)seri.Label).Position = BarSeriesLabelPosition.Top;
            seri.Label.LineVisibility = DefaultBoolean.False;
            seri.Label.LineLength = 4;
            seri.Label.Border.Visibility = DefaultBoolean.False;
            seri.Label.BackColor = Color.Transparent;
            var gorunum = (BarSeriesView)seri.View;
            gorunum.BarWidth = 0.55;
            gorunum.FillStyle.FillMode = FillMode.Solid;
            gorunum.Border.Visibility = DefaultBoolean.False;

            var grafik = new ChartControl { Dock = DockStyle.Fill, BorderOptions = { Visibility = DefaultBoolean.False } };
            grafik.Series.Add(seri);
            grafik.Legend.Visibility = DefaultBoolean.False;
            var cizim = (XYDiagram)grafik.Diagram;
            cizim.Rotated = yatay;
            cizim.DefaultPane.BorderVisible = false;
            cizim.AxisX.Reverse = yatay;
            cizim.AxisX.Tickmarks.Visible = cizim.AxisX.Tickmarks.MinorVisible = false;
            cizim.AxisY.Visibility = DefaultBoolean.False;
            cizim.AxisY.GridLines.Visible = false;
            cizim.AxisY.WholeRange.AlwaysShowZeroLevel = true;
            cizim.AxisY.WholeRange.SideMarginsValue = 0;
            return grafik;
        }

        private sealed class Olcum
        {
            public Olcum(string ad, double? deger)
            {
                Ad = ad;
                Deger = deger;
            }

            public string Ad { get; }
            public double? Deger { get; }
        }
    }
}
