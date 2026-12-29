using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>Raporu kullanıcının seçtiği yere PDF olarak kaydeder.</summary>
    internal static class PdfRapor
    {
        public static void Kaydet(Form sahip, IstanbulUlasim.Rapor.Rapor rapor, Image harita = null)
        {
            string yol;
            using (var pencere = new SaveFileDialog
            {
                Title = "PDF raporunu kaydet",
                Filter = "PDF dosyası (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                FileName = string.Concat(rapor.DosyaAdi.Split(Path.GetInvalidFileNameChars()))
            })
            {
                if (pencere.ShowDialog(sahip) != DialogResult.OK) return;
                yol = pencere.FileName;
            }

            try
            {
                Yaz(yol, rapor, harita);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                XtraMessageBox.Show(sahip, "PDF kaydedilemedi. Dosya başka bir programda açık olabilir.\n\n" + e.Message,
                    "PDF raporu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (XtraMessageBox.Show(sahip, "PDF kaydedildi. Şimdi açılsın mı?\n\n" + yol, "PDF raporu",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                XtraMessageBox.Show(sahip, "Bu bilgisayarda PDF açacak bir program bulunamadı.", "PDF raporu",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        internal static void Yaz(string yol, IstanbulUlasim.Rapor.Rapor rapor, Image harita)
        {
            using (var sistem = new PrintingSystem())
            using (var link = new Link(sistem))
            {
                link.PaperKind = DXPaperKind.A4;
                link.Margins = new DevExpress.Drawing.DXMargins(70, 70, 60, 60);
                link.CreateDetailArea += (s, e) => new Cizici(e.Graph).Ciz(rapor, harita);
                link.CreateDocument();
                using (var akis = File.Create(yol)) sistem.ExportToPdf(akis);
            }
        }

        /// <summary>Raporu yukarıdan aşağı çizer; bir sonraki boş satırın yerini kendi tutar.</summary>
        private sealed class Cizici
        {
            private const float Bosluk = 6;
            private static readonly Color Mavi = Color.FromArgb(31, 95, 168);
            private static readonly Color Koyu = Color.FromArgb(28, 32, 38);
            private static readonly Color Gri = Color.FromArgb(95, 103, 113);
            private readonly BrickGraphics _g;
            private readonly float _genislik;
            private float _y;

            public Cizici(BrickGraphics g)
            {
                _g = g;
                _genislik = g.ClientPageSize.Width - 2;
                g.BorderColor = Color.FromArgb(197, 203, 211);
            }

            public void Ciz(IstanbulUlasim.Rapor.Rapor rapor, Image harita)
            {
                Yazi("İstanbul Ulaşım Asistanı", 10, Gri);
                Yazi(rapor.Baslik, 18, Koyu, kalin: true);
                Yazi(rapor.AltBaslik, 9.5f, Gri);
                _y += 10;
                var ozetSutunlari = new[] { 32, 68 };
                Satir(new[] { "Bilgi", "Değer" }, ozetSutunlari, baslik: true);
                foreach (string[] satir in rapor.Ozet) Satir(satir, ozetSutunlari);
                _y += 16;

                if (harita != null)
                {
                    float g = _genislik * 0.62f, y = g * harita.Height / harita.Width;
                    var resim = _g.DrawImage(harita, new RectangleF(0, _y, g, y), BorderSide.None, Color.Transparent);
                    resim.SizeMode = ImageSizeMode.Squeeze;
                    _y += y + 16;
                }

                Satir(rapor.Sutunlar, rapor.SutunYuzdeleri, baslik: true);
                foreach (string[] satir in rapor.Satirlar) Satir(satir, rapor.SutunYuzdeleri);
                if (rapor.Satirlar.Count == 0) Satir(new[] { rapor.BosMesaj }, new[] { 100 });
                _y += 8;
                Yazi("Süre, konum ve ücretler yaklaşık demo verisidir.", 8, Gri);
            }

            private void Yazi(string metin, float boyut, Color renk, bool kalin = false)
            {
                _g.Font = new Font(Tema.YaziTipi, boyut, kalin ? FontStyle.Bold : FontStyle.Regular);
                float yukseklik = _g.MeasureString(metin, (int)_genislik).Height + Bosluk;
                _g.BackColor = Color.Transparent;
                _g.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
                _g.DrawString(metin, renk, new RectangleF(0, _y, _genislik, yukseklik), BorderSide.None);
                _y += yukseklik;
            }

            private void Satir(string[] hucreler, int[] yuzdeler, bool baslik = false)
            {
                _g.Font = new Font(Tema.YaziTipi, 9.5f, baslik ? FontStyle.Bold : FontStyle.Regular);
                float yukseklik = hucreler.Select((h, i) => _g.MeasureString(h, (int)(_genislik * yuzdeler[i] / 100 - 14)).Height).Max() + 2 * Bosluk;
                _g.BackColor = baslik ? Mavi : Color.White;
                _g.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
                float x = 0;
                for (int i = 0; i < hucreler.Length; i++)
                {
                    float g = _genislik * yuzdeler[i] / 100;
                    TextBrick hucre = _g.DrawString(hucreler[i], baslik ? Color.White : Koyu, new RectangleF(x, _y, g, yukseklik), BorderSide.All);
                    hucre.Padding = new PaddingInfo(6, 6, 0, 0);
                    x += g;
                }
                _y += yukseklik;
            }
        }
    }
}
