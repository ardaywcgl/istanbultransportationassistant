using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using IstanbulUlasim.Alan;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Rapor;

namespace IstanbulUlasim.App.Sayfalar
{
    [DesignerCategory("Code")]
    public sealed class KartSayfasi : Sayfa
    {
        private readonly KartGorseli _gorsel = new KartGorseli { Dock = DockStyle.Fill };
        private readonly RadioGroup _secim = new RadioGroup { Dock = DockStyle.Fill };
        private readonly SpinEdit _tutar = new SpinEdit { Dock = DockStyle.Fill };
        private readonly GridControl _gecmis = new GridControl { Dock = DockStyle.Fill };

        public KartSayfasi(Oturum oturum) : base(oturum)
        {
            foreach (Kart k in oturum.Kartlar) _secim.Properties.Items.Add(new RadioGroupItem(k, k.TurAdi + " kart"));
            _secim.Properties.Columns = oturum.Kartlar.Count;
            _secim.Properties.BorderStyle = BorderStyles.NoBorder;
            _secim.EditValue = oturum.AktifKart;
            _secim.EditValueChanged += (s, e) => Oturum.AktifKart = (Kart)_secim.EditValue;

            _tutar.Properties.MinValue = 1;
            _tutar.Properties.MaxValue = Kart.EnFazlaYukleme;
            _tutar.Properties.Increment = 10;
            _tutar.Properties.Mask.EditMask = "n2";
            _tutar.Properties.Mask.UseMaskAsDisplayFormat = true;
            _tutar.EditValue = 100m;
            _tutar.Font = new Font(Tema.YaziTipi, 10.5f);

            var hizli = Tema.Yatay(-33, -33, -34);
            int sutun = 0;
            foreach (decimal t in new[] { 50m, 100m, 200m })
            {
                var d = Tema.Dugme($"{t:N0} ₺");
                d.Click += (s, e) => _tutar.EditValue = t;
                hizli.Controls.Add(d, sutun++, 0);
            }

            var yukle = Tema.Dugme("Bakiye yükle", birincil: true);
            yukle.Click += (s, e) => Yukle();

            var gorunum = new GridView(_gecmis) { OptionsBehavior = { AutoPopulateColumns = false } };
            _gecmis.MainView = gorunum;
            Tema.TabloyuSadelestir(gorunum);
            var tarih = gorunum.Columns.AddVisible("Tarih", "Tarih");
            tarih.Width = 130;
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            gorunum.Columns.AddVisible("Tur", "İşlem").Width = 90;
            gorunum.Columns.AddVisible("Aciklama", "Açıklama").Width = 260;
            var tutar = gorunum.Columns.AddVisible("Tutar", "Tutar (₺)");
            tutar.Width = 90;
            tutar.DisplayFormat.FormatType = FormatType.Numeric;
            tutar.DisplayFormat.FormatString = "+#,##0.00;-#,##0.00";
            tutar.AppearanceCell.TextOptions.HAlignment = tutar.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
            gorunum.CustomDrawEmptyForeground += (s, e) =>
                e.Appearance.DrawString(e.Cache, "Bu kartla henüz işlem yapılmadı.", new Rectangle(e.Bounds.X + 12, e.Bounds.Y + 12, e.Bounds.Width - 24, 30));

            var sol = Tema.Dikey(214, 44, 26, 40, 46, 46, -1);
            sol.Padding = new Padding(0, 0, 16, 0);
            sol.Controls.Add(_gorsel, 0, 0);
            sol.Controls.Add(_secim, 0, 1);
            sol.Controls.Add(Tema.Etiket("Yüklenecek tutar (₺)", 9f, ikincil: true), 0, 2);
            sol.Controls.Add(_tutar, 0, 3);
            sol.Controls.Add(hizli, 0, 4);
            sol.Controls.Add(yukle, 0, 5);

            var pdf = Tema.Dugme("PDF raporu");
            pdf.Click += (s, e) => PdfRapor.Kaydet(FindForm(),
                new KartRaporu(Oturum.AktifKart, Oturum.KartDeposu.Gecmis(Oturum.AktifKart), Oturum.Kullanici.Ad, DateTime.Now));
            var baslik = Tema.Yatay(-100, 130);
            baslik.Controls.Add(Tema.Etiket("İşlem geçmişi", 14f, kalin: true), 0, 0);
            baslik.Controls.Add(pdf, 1, 0);

            var sag = Tema.Dikey(46, -1);
            sag.Controls.Add(baslik, 0, 0);
            sag.Controls.Add(_gecmis, 0, 1);

            var ana = Tema.Yatay(376, -100);
            ana.Controls.Add(sol, 0, 0);
            ana.Controls.Add(sag, 1, 0);
            Controls.Add(ana);

            oturum.KartDegisti += (s, e) => Yenile();
            Yenile();
        }

        public override string Baslik => "Kartım";

        private void Yukle()
        {
            try
            {
                Oturum.Yukle(_tutar.Value);
            }
            catch (ArgumentOutOfRangeException)
            {
                Uyar($"Yükleme tutarı 1 ile {Kart.EnFazlaYukleme:N0} ₺ arasında olmalı.");
            }
        }

        private void Yenile()
        {
            _secim.EditValue = Oturum.AktifKart;
            _gorsel.Kart = Oturum.AktifKart;
            _gorsel.Invalidate();
            _gecmis.DataSource = Oturum.KartDeposu.Gecmis(Oturum.AktifKart).ToList();
        }

        /// <summary>Kartın ekrandaki çizimi.</summary>
        private sealed class KartGorseli : Control
        {
            public KartGorseli()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                         ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
                BackColor = Color.Transparent;
            }

            public Kart Kart { get; set; }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (Kart == null) return;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var alan = new Rectangle(0, 0, Width - 1, Height - 1);
                Color renk = Kart is OgrenciKart ? Color.FromArgb(0, 110, 92) : Color.FromArgb(24, 74, 132);
                using (GraphicsPath yol = Yuvarlak(alan, 18))
                using (var firca = new SolidBrush(renk))
                    g.FillPath(firca, yol);

                using (var baslik = new Font(Tema.YaziTipi, 11f, FontStyle.Bold))
                using (var bakiye = new Font(Tema.YaziTipi, 26f, FontStyle.Bold))
                using (var kucuk = new Font(Tema.YaziTipi, 9.5f))
                using (var soluk = new SolidBrush(Color.FromArgb(215, 255, 255, 255)))
                {
                    g.DrawString("Ulaşım Kartı (demo)", baslik, Brushes.White, 20, 18);
                    g.DrawString(Kart.TurAdi, kucuk, soluk, 21, 42);
                    g.DrawString("Bakiye", kucuk, soluk, 21, 88);
                    g.DrawString($"{Kart.Bakiye:N2} ₺", bakiye, Brushes.White, 16, 104);
                    string no = string.Join(" ", Enumerable.Range(0, Kart.Numara.Length / 4).Select(i => Kart.Numara.Substring(i * 4, 4)));
                    g.DrawString(no, kucuk, soluk, 21, Height - 36);
                }
            }

            private static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
            {
                int c = yaricap * 2;
                var yol = new GraphicsPath();
                yol.AddArc(r.X, r.Y, c, c, 180, 90);
                yol.AddArc(r.Right - c, r.Y, c, c, 270, 90);
                yol.AddArc(r.Right - c, r.Bottom - c, c, c, 0, 90);
                yol.AddArc(r.X, r.Bottom - c, c, c, 90, 90);
                yol.CloseFigure();
                return yol;
            }
        }
    }
}
