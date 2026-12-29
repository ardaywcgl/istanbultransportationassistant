using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.App.Sayfalar;

namespace IstanbulUlasim.App
{
    /// <summary>Tek pencere: solda menü, sağda seçilen sayfa.</summary>
    [DesignerCategory("Code")]
    public sealed class FrmAna : FluentDesignForm
    {
        private readonly FluentDesignFormContainer _icerik = new FluentDesignFormContainer { Dock = DockStyle.Fill };
        private readonly AccordionControl _menu = new AccordionControl
        {
            Dock = DockStyle.Left,
            Width = 220,
            ViewType = AccordionControlViewType.HamburgerMenu,
            AllowItemSelection = true,
            ScrollBarMode = ScrollBarMode.Hidden
        };
        private readonly List<Sayfa> _sayfalar = new List<Sayfa>();

        public FrmAna(Oturum oturum)
        {
            Text = "İstanbul Ulaşım Asistanı – " + oturum.Kullanici.Ad;
            ClientSize = new Size(1240, 760);
            MinimumSize = new Size(1060, 680);
            StartPosition = FormStartPosition.CenterScreen;

            var baslik = new FluentDesignFormControl { FluentDesignForm = this, Dock = DockStyle.Top };
            Controls.Add(_icerik);
            Controls.Add(_menu);
            Controls.Add(baslik);
            ControlContainer = _icerik;
            NavigationControl = _menu;
            FluentDesignFormControl = baslik;

            var ilk = SayfaEkle(new RotaSayfasi(oturum), Ikonlar.Rota);
            SayfaEkle(new HatlarSayfasi(oturum), Ikonlar.Hat);
            SayfaEkle(new KartSayfasi(oturum), Ikonlar.Kart);
            SayfaEkle(new IstatistikSayfasi(oturum), Ikonlar.Istatistik);
            SayfaEkle(new AsistanSayfasi(oturum), Ikonlar.Asistan);
            _menu.Elements.Add(new AccordionControlSeparator());

            AccordionControlElement tema = MenuOgesi("Koyu tema", Ikonlar.Ay);
            tema.Click += (s, e) =>
            {
                Tema.Uygula(!Tema.Koyu);
                tema.Text = Tema.Koyu ? "Açık tema" : "Koyu tema";
                foreach (Sayfa sayfa in _sayfalar) sayfa.TemaDegisti();
            };
            tema.Text = Tema.Koyu ? "Açık tema" : "Koyu tema";

            MenuOgesi("Oturumu kapat", Ikonlar.Cikis).Click += (s, e) =>
            {
                OturumKapatildi = true;
                Close();
            };

            _menu.SelectedElement = ilk;
            Ac(_sayfalar[0]);
        }

        public bool OturumKapatildi { get; private set; }

        private AccordionControlElement SayfaEkle(Sayfa sayfa, string ikon)
        {
            sayfa.Visible = false;
            _sayfalar.Add(sayfa);
            _icerik.Controls.Add(sayfa);
            AccordionControlElement oge = MenuOgesi(sayfa.Baslik, ikon);
            oge.Click += (s, e) => Ac(sayfa);
            return oge;
        }

        private AccordionControlElement MenuOgesi(string metin, string ikon)
        {
            var oge = new AccordionControlElement(ElementStyle.Item) { Text = metin };
            oge.ImageOptions.SvgImage = Tema.Ikon(ikon);
            oge.ImageOptions.SvgImageSize = new Size(20, 20);
            _menu.Elements.Add(oge);
            return oge;
        }

        private void Ac(Sayfa acilacak)
        {
            foreach (Sayfa s in _sayfalar) s.Visible = s == acilacak;
            acilacak.Gosterildi();
        }
    }
}
