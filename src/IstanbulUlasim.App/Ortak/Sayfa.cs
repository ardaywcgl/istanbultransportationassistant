using System;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace IstanbulUlasim.App.Ortak
{
    /// <summary>Ana penceredeki bütün sayfaların atası.</summary>
    [DesignerCategory("Code")]
    public abstract class Sayfa : XtraUserControl
    {
        protected Sayfa(Oturum oturum)
        {
            Oturum = oturum;
            Dock = DockStyle.Fill;
            Padding = new Padding(16);
        }

        protected Oturum Oturum { get; }

        public abstract string Baslik { get; }

        /// <summary>Sayfa her açıldığında çağrılır.</summary>
        public virtual void Gosterildi() { }

        /// <summary>Açık/koyu tema değiştiğinde çağrılır.</summary>
        public virtual void TemaDegisti() { }

        protected void Uyar(string mesaj) =>
            XtraMessageBox.Show(FindForm(), mesaj, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
