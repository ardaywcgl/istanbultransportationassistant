using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Asistan;

namespace IstanbulUlasim.App.Sayfalar
{
    [DesignerCategory("Code")]
    public sealed class AsistanSayfasi : Sayfa
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        private readonly GeminiAsistani _asistan;
        private readonly XtraScrollableControl _sohbet = new XtraScrollableControl { Dock = DockStyle.Fill };
        private readonly TextEdit _soru = new TextEdit { Dock = DockStyle.Fill };
        private readonly SimpleButton _gonder = Tema.Dugme("Gönder", birincil: true);
        private readonly SimpleButton _temizle = Tema.Dugme("Temizle");

        public AsistanSayfasi(Oturum oturum) : base(oturum)
        {
            string anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(anahtar))
            {
                var kapali = Tema.Dikey(40, 0, -1);
                kapali.Controls.Add(Tema.Etiket("AI Asistan kapalı", 16f, kalin: true), 0, 0);
                kapali.Controls.Add(Tema.Etiket(
                    "Açmak için GEMINI_API_KEY ortam değişkenine bir Gemini API anahtarı yazıp uygulamayı yeniden başlatın.\n" +
                    "Diğer bütün sayfalar anahtarsız ve internetsiz çalışır."), 0, 1);
                Controls.Add(kapali);
                return;
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            _asistan = new GeminiAsistani(Http, anahtar.Trim(), Environment.GetEnvironmentVariable("GEMINI_MODEL"),
                new AsistanAraclari(oturum.Ag, oturum.Motor, () => DateTime.Now.TimeOfDay));

            _soru.Properties.NullValuePrompt = "Örneğin: Kadıköy’den Taksim’e nasıl giderim?";
            _soru.Font = new Font(Tema.YaziTipi, 10.5f);
            _soru.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Gonder();
            };
            _gonder.Click += (s, e) => Gonder();
            _temizle.Click += (s, e) =>
            {
                _asistan.Temizle();
                _sohbet.Controls.Clear();
                Karsila();
            };
            _sohbet.Resize += (s, e) => Yerlestir();

            var alt = Tema.Yatay(-100, 100, 100);
            alt.Controls.Add(_soru, 0, 0);
            alt.Controls.Add(_gonder, 1, 0);
            alt.Controls.Add(_temizle, 2, 0);
            var ana = Tema.Dikey(-1, 46);
            ana.Controls.Add(_sohbet, 0, 0);
            ana.Controls.Add(alt, 0, 1);
            Controls.Add(ana);
            Karsila();
        }

        public override string Baslik => "AI Asistan";

        public override void Gosterildi() => _soru.Focus();

        private void Karsila() =>
            Ekle("Merhaba! Rota, süre, ücret ve hat bilgisi sorabilirsiniz. Cevapları uygulamanın rota motorundan alırım.", false);

        private async void Gonder()
        {
            string soru = _soru.Text.Trim();
            if (soru.Length == 0 || !_gonder.Enabled) return;

            _soru.Text = "";
            Ekle(soru, true);
            LabelControl cevap = Ekle("Yazıyor…", false);
            _gonder.Enabled = _temizle.Enabled = false;
            try
            {
                cevap.Text = await _asistan.SorAsync(soru);
            }
            catch (AsistanException e)
            {
                cevap.Text = e.Message;
                cevap.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
                if (_soru.Text.Length == 0) _soru.Text = soru;
            }
            finally
            {
                if (!IsDisposed)
                {
                    _gonder.Enabled = _temizle.Enabled = true;
                    Yerlestir();
                    _soru.Focus();
                }
            }
        }

        private LabelControl Ekle(string metin, bool kullanici)
        {
            var balon = new LabelControl
            {
                Text = metin,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(12, 8, 12, 8),
                Tag = kullanici
            };
            balon.Appearance.Font = new Font(Tema.YaziTipi, 10f);
            balon.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            if (kullanici)
            {
                balon.Appearance.BackColor = Color.FromArgb(31, 95, 168); // iki temada da beyaz yazıyla okunur
                balon.Appearance.ForeColor = Color.White;
            }
            _sohbet.Controls.Add(balon);
            Yerlestir();
            return balon;
        }

        /// <summary>Balonları alt alta dizer; kullanıcınınkiler sağa yaslanır.</summary>
        private void Yerlestir()
        {
            int genislik = _sohbet.ClientSize.Width - 24;
            if (genislik < 100) return;
            _sohbet.SuspendLayout();
            _sohbet.AutoScrollPosition = Point.Empty;
            int y = 4;
            foreach (Control balon in _sohbet.Controls)
            {
                balon.Width = genislik * 2 / 3;
                balon.Location = new Point((bool)balon.Tag ? genislik - balon.Width : 0, y);
                y += balon.Height + 10;
            }
            _sohbet.ResumeLayout();
            if (_sohbet.Controls.Count > 0) _sohbet.ScrollControlIntoView(_sohbet.Controls[_sohbet.Controls.Count - 1]);
        }
    }
}
