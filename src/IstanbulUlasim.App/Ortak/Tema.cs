using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>Renkler, yazı tipleri ve sık kullanılan kontrol ayarları tek yerde.</summary>
    internal static class Tema
    {
        public const string YaziTipi = "Segoe UI";

        public static bool Koyu { get; private set; }

        public static Color Deniz => Koyu ? Color.FromArgb(24, 34, 45) : Color.FromArgb(203, 222, 235);
        public static Color Kara => Koyu ? Color.FromArgb(43, 47, 53) : Color.FromArgb(246, 244, 239);
        public static Color KaraSiniri => Koyu ? Color.FromArgb(70, 78, 88) : Color.FromArgb(166, 190, 206);
        public static Color SoluHat => Koyu ? Color.FromArgb(92, 98, 107) : Color.FromArgb(188, 190, 194);
        public static Color Metin => Koyu ? Color.FromArgb(236, 238, 240) : Color.FromArgb(28, 32, 38);
        public static Color IkincilMetin => Koyu ? Color.FromArgb(168, 175, 184) : Color.FromArgb(95, 103, 113);
        public static Color Vurgu => Koyu ? Color.FromArgb(72, 145, 226) : Color.FromArgb(31, 95, 168);

        public static void Uygula(bool koyu)
        {
            Koyu = koyu;
            if (koyu) UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness);
            else UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        }

        public static Color Renk(string kod) => ColorTranslator.FromHtml(kod);

        public static LabelControl Etiket(string metin, float boyut = 9.75f, bool kalin = false, bool ikincil = false)
        {
            var e = new LabelControl { Text = metin, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.Vertical };
            e.Appearance.Font = new Font(YaziTipi, boyut, kalin ? FontStyle.Bold : FontStyle.Regular);
            e.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            if (ikincil) IkincilYap(e);
            return e;
        }

        /// <summary>Etiketi ikincil renge boyar ve tema değiştikçe günceller.</summary>
        public static void IkincilYap(LabelControl e)
        {
            EventHandler guncelle = (s, a) => e.Appearance.ForeColor = IkincilMetin;
            guncelle(null, EventArgs.Empty);
            UserLookAndFeel.Default.StyleChanged += guncelle;
            e.Disposed += (s, a) => UserLookAndFeel.Default.StyleChanged -= guncelle;
        }

        public static SimpleButton Dugme(string metin, bool birincil = false)
        {
            var d = new SimpleButton { Text = metin, Dock = DockStyle.Fill, Height = 38 };
            d.Appearance.Font = new Font(YaziTipi, 9.75f, birincil ? FontStyle.Bold : FontStyle.Regular);
            if (birincil)
            {
                d.Appearance.BackColor = DXSkinColors.FillColors.Primary;
                d.Appearance.Options.UseBackColor = true;
            }
            return d;
        }

        public static void TabloyuSadelestir(GridView v)
        {
            v.OptionsBehavior.Editable = false;
            v.OptionsView.ShowGroupPanel = false;
            v.OptionsView.ShowIndicator = false;
            v.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            v.OptionsSelection.EnableAppearanceFocusedCell = false;
            v.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            v.OptionsCustomization.AllowGroup = false;
            v.OptionsCustomization.AllowFilter = false;
            v.OptionsFind.ShowFindButton = false;
            v.OptionsFind.ShowCloseButton = false;
            v.OptionsFind.ShowClearButton = false;
            v.OptionsMenu.EnableColumnMenu = false;
            v.RowHeight = 28;
            v.Appearance.Row.Font = new Font(YaziTipi, 9.5f);
            v.Appearance.HeaderPanel.Font = new Font(YaziTipi, 9f, FontStyle.Bold);
        }

        /// <summary>Verilen satır yükseklikleriyle tek sütunlu yerleşim. 0 = içeriğe göre, -1 = kalan alan.</summary>
        public static TableLayoutPanel Dikey(params int[] yukseklikler)
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = yukseklikler.Length, Margin = Padding.Empty, BackColor = Color.Transparent };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (int y in yukseklikler)
                t.RowStyles.Add(y == 0 ? new RowStyle(SizeType.AutoSize) : y < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, y));
            return t;
        }

        /// <summary>Tek satırlı yerleşim. Pozitif = piksel, negatif = yüzde.</summary>
        public static TableLayoutPanel Yatay(params int[] genislikler)
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 1, ColumnCount = genislikler.Length, Margin = Padding.Empty, BackColor = Color.Transparent };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            foreach (int g in genislikler)
                t.ColumnStyles.Add(g < 0 ? new ColumnStyle(SizeType.Percent, -g) : new ColumnStyle(SizeType.Absolute, g));
            return t;
        }

        /// <summary>32×32 çizim alanında tek renkli ikon; renk temaya uyar.</summary>
        public static SvgImage Ikon(string yol)
        {
            string svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 32 32\">" +
                         "<style type=\"text/css\">.Black{fill:#727272;}</style>" +
                         "<path class=\"Black\" d=\"" + yol + "\"/></svg>";
            using (var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg))) return SvgImage.FromStream(akis);
        }
    }

    internal static class Ikonlar
    {
        public const string Rota = "M8,4C5.2,4,3,6.2,3,9c0,3.8,5,9,5,9s5-5.2,5-9C13,6.2,10.8,4,8,4z M8,11c-1.1,0-2-0.9-2-2s0.9-2,2-2s2,0.9,2,2S9.100,11,8,11z M24,14c-2.800,0-5,2.200-5,5c0,3.800,5,9,5,9s5-5.200,5-9C29,16.200,26.800,14,24,14z M24,21c-1.100,0-2-0.900-2-2s0.900-2,2-2s2,0.900,2,2S25.100,21,24,21z M8,20h2v6h9v2H8z";
        public const string Hat = "M9,3h14c2.200,0,4,1.800,4,4v14c0,2.200-1.800,4-4,4l2,4h-3l-2-4h-8l-2,4H7l2-4c-2.200,0-4-1.800-4-4V7C5,4.800,6.800,3,9,3z M8,7v7h16V7H8z M10,18v3h3v-3H10z M19,18v3h3v-3H19z";
        public const string Kart = "M4,6h24c1.100,0,2,0.900,2,2v16c0,1.100-0.900,2-2,2H4c-1.100,0-2-0.900-2-2V8C2,6.900,2.900,6,4,6z M4,11v3h24v-3H4z M6,19v2h8v-2H6z";
        public const string Istatistik = "M4,18h5v10H4V18z M13,4h5v24h-5V4z M22,11h5v17h-5V11z";
        public const string Asistan = "M6,4h20c1.700,0,3,1.300,3,3v13c0,1.700-1.300,3-3,3H15l-7,6v-6H6c-1.700,0-3-1.300-3-3V7C3,5.300,4.300,4,6,4z M9,12v3h3v-3H9z M15,12v3h3v-3H15z M21,12v3h3v-3H21z";
        public const string Ay = "M20,4C11,4,5,10,5,17c0,6.600,5.400,11,11,11c5,0,9-3,11-7C18,23,13,13,20,4z";
        public const string Cikis = "M4,4h14v4h-3V7H7v18h8v-1h3v4H4V4z M22,9l7,7l-7,7v-5H12v-4h10V9z";
    }
}
