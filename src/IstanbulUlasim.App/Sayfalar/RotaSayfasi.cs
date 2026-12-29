using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using IstanbulUlasim.Alan;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Motor;
using IstanbulUlasim.Rapor;

namespace IstanbulUlasim.App.Sayfalar
{
    [DesignerCategory("Code")]
    public sealed class RotaSayfasi : Sayfa
    {
        private readonly IRotaStratejisi[] _stratejiler = { new EnHizliStrateji(), new EnAzAktarmaStratejisi() };
        private readonly SearchLookUpEdit _nereden;
        private readonly SearchLookUpEdit _nereye;
        private readonly TimeEdit _saat = new TimeEdit { Dock = DockStyle.Fill };
        private readonly RadioGroup _tercih = new RadioGroup { Dock = DockStyle.Fill };
        private readonly LabelControl _ozet = Tema.Etiket("", 20f, kalin: true);
        private readonly LabelControl _ayrinti = Tema.Etiket("", 9.75f);
        private readonly LabelControl _adimlar = Tema.Etiket("", 9.75f);
        private readonly SimpleButton _ode = Tema.Dugme("");
        private readonly SimpleButton _pdf = Tema.Dugme("PDF raporu");
        private readonly Harita _harita;
        private Rota _rota;

        public RotaSayfasi(Oturum oturum) : base(oturum)
        {
            var secenekler = oturum.Ag.Duraklar
                .Select(d => new DurakSecenegi(d, string.Join(", ", oturum.Ag.DuraktanGecenHatlar(d).Select(h => h.Kod))))
                .ToList();
            _nereden = DurakKutusu(secenekler, "Durak seçin");
            _nereye = DurakKutusu(secenekler, "Durak seçin");
            _harita = new Harita(oturum.Ag) { Dock = DockStyle.Fill };

            _saat.Properties.Mask.EditMask = "HH:mm";
            _saat.Properties.Mask.UseMaskAsDisplayFormat = true;
            _saat.EditValue = DateTime.Now;

            foreach (IRotaStratejisi s in _stratejiler) _tercih.Properties.Items.Add(new RadioGroupItem(s, s.Ad));
            _tercih.Properties.Columns = 2;
            _tercih.Properties.BorderStyle = BorderStyles.NoBorder;
            _tercih.SelectedIndex = 0;
            _tercih.SelectedIndexChanged += (s, e) => { if (_rota != null) Bul(); };

            var degistir = Tema.Dugme("Yer değiştir");
            degistir.Click += (s, e) =>
            {
                bool rotaVardi = _rota != null;
                object gecici = _nereden.EditValue;
                _nereden.EditValue = _nereye.EditValue;
                _nereye.EditValue = gecici;
                if (rotaVardi) Bul();
            };
            var bul = Tema.Dugme("Rota bul", birincil: true);
            bul.Click += (s, e) => Bul();
            _ode.Click += (s, e) => Ode();
            _pdf.Click += (s, e) => PdfKaydet();

            _adimlar.AllowHtmlString = true;
            _adimlar.Dock = DockStyle.Top;
            var adimAlani = new XtraScrollableControl { Dock = DockStyle.Fill };
            adimAlani.Controls.Add(_adimlar);

            var dugmeler = Tema.Yatay(-40, -60);
            dugmeler.Controls.Add(degistir, 0, 0);
            dugmeler.Controls.Add(bul, 1, 0);

            var altSatir = Tema.Yatay(-65, -35);
            altSatir.Controls.Add(_ode, 0, 0);
            altSatir.Controls.Add(_pdf, 1, 0);

            var saatSatiri = Tema.Yatay(100, -100);
            saatSatiri.Controls.Add(_saat, 0, 0);
            saatSatiri.Controls.Add(_tercih, 1, 0);

            var sol = Tema.Dikey(22, 38, 22, 38, 22, 38, 48, 44, 30, -1, 46);
            sol.Controls.Add(Tema.Etiket("Nereden", 9f, ikincil: true), 0, 0);
            sol.Controls.Add(_nereden, 0, 1);
            sol.Controls.Add(Tema.Etiket("Nereye", 9f, ikincil: true), 0, 2);
            sol.Controls.Add(_nereye, 0, 3);
            sol.Controls.Add(Tema.Etiket("Kalkış saati ve tercih", 9f, ikincil: true), 0, 4);
            sol.Controls.Add(saatSatiri, 0, 5);
            sol.Controls.Add(dugmeler, 0, 6);
            sol.Controls.Add(_ozet, 0, 7);
            sol.Controls.Add(_ayrinti, 0, 8);
            sol.Controls.Add(adimAlani, 0, 9);
            sol.Controls.Add(altSatir, 0, 10);
            sol.Padding = new Padding(0, 0, 12, 0);

            var ana = Tema.Yatay(360, -100);
            ana.Controls.Add(sol, 0, 0);
            ana.Controls.Add(_harita, 1, 0);
            Controls.Add(ana);

            _nereden.EditValueChanged += (s, e) => SonucuTemizle();
            _nereye.EditValueChanged += (s, e) => SonucuTemizle();
            _saat.EditValueChanged += (s, e) => SonucuTemizle();
            oturum.KartDegisti += (s, e) => SonucuYaz();
            SonucuYaz();
        }

        public override string Baslik => "Rota Bul";

        public override void TemaDegisti() => _harita.Ciz();

        private SearchLookUpEdit DurakKutusu(List<DurakSecenegi> secenekler, string ipucu)
        {
            var kutu = new SearchLookUpEdit { Dock = DockStyle.Fill };
            kutu.Font = new Font(Tema.YaziTipi, 10.5f);
            kutu.Properties.DataSource = secenekler;
            kutu.Properties.DisplayMember = nameof(DurakSecenegi.Ad);
            kutu.Properties.ValueMember = nameof(DurakSecenegi.Durak);
            kutu.Properties.NullText = "";
            kutu.Properties.NullValuePrompt = ipucu;
            kutu.Properties.PopupFormSize = new Size(420, 380);
            var tablo = kutu.Properties.View;
            tablo.Columns.AddVisible(nameof(DurakSecenegi.Ad), "Durak");
            tablo.Columns.AddVisible(nameof(DurakSecenegi.Hatlar), "Hatlar");
            tablo.OptionsView.ShowIndicator = false;
            tablo.OptionsCustomization.AllowFilter = false;
            tablo.OptionsFind.ShowFindButton = false;
            tablo.OptionsFind.FindNullPrompt = "Durak veya hat ara";
            kutu.Properties.ShowClearButton = false;
            kutu.Properties.ShowFooter = false;
            return kutu;
        }

        private void Bul()
        {
            var bas = _nereden.EditValue as Durak;
            var son = _nereye.EditValue as Durak;
            if (bas == null || son == null)
            {
                Uyar("Başlangıç ve varış durağını listeden seçin.");
                return;
            }
            if (bas == son)
            {
                Uyar("Başlangıç ve varış aynı durak olamaz.");
                return;
            }

            TimeSpan saat = _saat.Time.TimeOfDay;
            _rota = Oturum.Motor.Bul(bas, son, (IRotaStratejisi)_tercih.EditValue, saat);
            _harita.Goster(_rota);
            SonucuYaz();
            if (_rota == null)
            {
                _ozet.Text = "Sefer yok";
                _ayrinti.Text = $"{saat:hh\\:mm} saatinde bu duraklar arasında ulaşım yok.";
                _adimlar.Text = "Metro ve tramvay 06.00’da başlar. Metrobüs 24 saat çalışır.";
            }
        }

        /// <summary>Durak veya saat değişince eski rota silinir; böylece ekrandakinden farklı bir yolculuk ödenemez.</summary>
        private void SonucuTemizle()
        {
            if (_rota != null) _harita.Goster(null);
            _rota = null;
            SonucuYaz();
        }

        private void SonucuYaz()
        {
            if (_rota == null)
            {
                _ozet.Text = "";
                _ayrinti.Text = "";
                _adimlar.Text = "İki durak seçip “Rota bul”a basın; süreyi, aktarmaları ve ücreti gösterelim.";
                _ode.Visible = _pdf.Visible = false;
                return;
            }

            decimal ucret = Oturum.AktifKart.RotaUcreti(_rota.BinisSayisi);
            _ozet.Text = $"{_rota.ToplamDakika} dakika";
            _ayrinti.Text = (_rota.AktarmaSayisi == 0 ? "Aktarmasız" : $"{_rota.AktarmaSayisi} aktarma")
                + $" · {ucret:N2} ₺ ({Oturum.AktifKart.TurAdi} kart)";
            _adimlar.Text = AdimMetni(_rota);
            _ode.Visible = ucret > 0;
            _pdf.Visible = true;
            _ode.Text = $"{Oturum.AktifKart.TurAdi} kartla öde ({ucret:N2} ₺)";
        }

        private static string AdimMetni(Rota rota)
        {
            var m = new StringBuilder();
            foreach (RotaAdimi a in rota.Adimlar)
                m.Append($"<color={a.RenkKodu}><size=+3>●</size></color>  <b>{a.Baslik}</b>  {Math.Ceiling(a.Dakika):0} dk<br>{a.Aciklama}<br><br>");
            return m.ToString();
        }

        private void PdfKaydet()
        {
            var rapor = new RotaRaporu(_rota, Oturum.AktifKart, _saat.Time.TimeOfDay, Oturum.Kullanici.Ad, DateTime.Now);
            using (Image harita = _harita.Goruntu())
                PdfRapor.Kaydet(FindForm(), rapor, harita);
        }

        private void Ode()
        {
            decimal ucret = Oturum.AktifKart.RotaUcreti(_rota.BinisSayisi);
            try
            {
                Oturum.Ode(ucret, $"{_rota.Bas.Ad} → {_rota.Son.Ad}");
                XtraMessageBox.Show(FindForm(), $"{ucret:N2} ₺ ödendi. Kalan bakiye: {Oturum.AktifKart.Bakiye:N2} ₺", Baslik,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (YetersizBakiyeException e)
            {
                Uyar(e.Message + "\n\nKartım sayfasından bakiye yükleyebilirsiniz.");
            }
        }

        private sealed class DurakSecenegi
        {
            public DurakSecenegi(Durak durak, string hatlar)
            {
                Durak = durak;
                Hatlar = hatlar;
            }

            public Durak Durak { get; }
            public string Ad => Durak.Ad;
            public string Hatlar { get; }
        }
    }
}
