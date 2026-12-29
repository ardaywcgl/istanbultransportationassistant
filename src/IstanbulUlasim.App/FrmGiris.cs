using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.App
{
    [DesignerCategory("Code")]
    public sealed class FrmGiris : XtraForm
    {
        private readonly KullaniciDeposu _depo;
        private readonly TextEdit _ad = new TextEdit { Dock = DockStyle.Fill };
        private readonly TextEdit _sifre = new TextEdit { Dock = DockStyle.Fill };
        private readonly LabelControl _hata = Tema.Etiket("", 9f);

        public FrmGiris(KullaniciDeposu depo)
        {
            _depo = depo;
            Text = "İstanbul Ulaşım Asistanı";
            ClientSize = new Size(900, 520);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            _ad.Properties.NullValuePrompt = "Kullanıcı adı";
            _sifre.Properties.NullValuePrompt = "Şifre";
            _sifre.Properties.UseSystemPasswordChar = true;
            _ad.Font = _sifre.Font = new Font(Tema.YaziTipi, 10.5f);
            _hata.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;

            var giris = Tema.Dugme("Giriş yap", birincil: true);
            var kayit = Tema.Dugme("Yeni hesap oluştur");
            var demo = Tema.Dugme("Demo hesabıyla gir");
            giris.Click += (s, e) => Dene(() => _depo.Giris(_ad.Text, _sifre.Text), "Kullanıcı adı veya şifre yanlış.");
            kayit.Click += (s, e) => Dene(() => _depo.Kaydet(_ad.Text, _sifre.Text), "");
            demo.Click += (s, e) => Dene(() => _depo.Giris(KullaniciDeposu.DemoAd, KullaniciDeposu.DemoSifre), "Demo hesabı bulunamadı.");
            AcceptButton = giris;

            var form = Tema.Dikey(-1, 40, 52, 44, 44, 44, 46, 46, 46, -1);
            form.Padding = new Padding(44, 0, 44, 0);
            form.Controls.Add(Tema.Etiket("Hoş geldiniz", 18f, kalin: true), 0, 1);
            form.Controls.Add(Tema.Etiket("Rotanızı bulmak için giriş yapın ya da yeni bir ad ve şifreyle hesap oluşturun.", 9.75f, ikincil: true), 0, 2);
            form.Controls.Add(_ad, 0, 3);
            form.Controls.Add(_sifre, 0, 4);
            form.Controls.Add(_hata, 0, 5);
            form.Controls.Add(giris, 0, 6);
            form.Controls.Add(kayit, 0, 7);
            form.Controls.Add(demo, 0, 8);

            var foto = new PictureEdit { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder, Margin = Padding.Empty };
            foto.Properties.SizeMode = PictureSizeMode.Clip;
            foto.Properties.ShowMenu = false;
            foto.Properties.AllowFocused = false;
            foto.Image = Foto(new Size(500, 520));

            var ana = Tema.Yatay(500, -100);
            ana.Controls.Add(foto, 0, 0);
            ana.Controls.Add(form, 1, 0);
            Controls.Add(ana);
        }

        public Kullanici Kullanici { get; private set; }

        private void Dene(Func<Kullanici> islem, string bulunamadi)
        {
            try
            {
                Kullanici = islem();
                if (Kullanici != null) DialogResult = DialogResult.OK;
                else _hata.Text = bulunamadi;
            }
            catch (ArgumentException e)
            {
                _hata.Text = e.Message;
            }
        }

        /// <summary>Fotoğrafı alanı tam dolduracak biçimde kırpar.</summary>
        private static Image Foto(Size alan)
        {
            using (var akis = typeof(FrmGiris).Assembly.GetManifestResourceStream("istanbul.jpg"))
            using (var kaynak = Image.FromStream(akis))
            {
                double olcek = Math.Max((double)alan.Width / kaynak.Width, (double)alan.Height / kaynak.Height);
                int g = (int)Math.Ceiling(kaynak.Width * olcek), y = (int)Math.Ceiling(kaynak.Height * olcek);
                var sonuc = new Bitmap(alan.Width, alan.Height);
                using (var c = Graphics.FromImage(sonuc))
                {
                    c.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    c.DrawImage(kaynak, alan.Width - g, (alan.Height - y) / 2, g, y); // köprü ayağı sağda kalsın
                }
                return sonuc;
            }
        }
    }
}
