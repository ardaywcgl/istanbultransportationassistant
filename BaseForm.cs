using DevExpress.Utils;
using DevExpress.XtraEditors;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class BaseForm : XtraForm
    {
        protected LabelControl lblTitle;
        protected PanelControl header;
        protected PanelControl contentCard;

        public BaseForm()
        {
            InitializeComponent();
            BuildBaseUi();
        }

        private void BuildBaseUi()
        {
            // Genel form ayarları
            StartPosition = FormStartPosition.CenterScreen;

            // Arka plan (Resource adını kendi projenle eşleştir!)
            // Örn: Properties.Resources.istanbul_bg
            try
            {
                BackgroundImage = Properties.Resources.istanbul;
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch
            {
                // resource adı tutmazsa uygulama çökmesin
                BackgroundImage = null;
            }

            // Üst başlık paneli (cam gibi)
            header = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 64,
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            header.Appearance.BackColor = Color.FromArgb(190, Color.White);
            header.Appearance.Options.UseBackColor = true;
            Controls.Add(header);

            lblTitle = new LabelControl
            {
                Dock = DockStyle.Fill,
                Text = "Başlık",
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            lblTitle.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            header.Controls.Add(lblTitle);

            // İçerik kartı (bütün sayfaların “beyaz alanı”)
            contentCard = new PanelControl
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            };
            contentCard.Appearance.BackColor = Color.FromArgb(230, Color.White);
            contentCard.Appearance.Options.UseBackColor = true;
            Controls.Add(contentCard);

            // Başlık paneli üstte kalsın
            header.BringToFront();
            contentCard.BringToFront();
        }

        /// <summary>Sayfaya göre başlığı set etmek için.</summary>
        protected void SetPageTitle(string title)
        {
            lblTitle.Text = title;
        }

        /// <summary>Her form kendi kontrollerini bu kartın içine koyacak.</summary>
        protected Control ContentHost => contentCard;
    }
}