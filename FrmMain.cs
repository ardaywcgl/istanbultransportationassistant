using DevExpress.XtraEditors;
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
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            XtraMessageBox.Show("FrmMain_Load çalıştı");

            // Arka plan (Resources'a istanbul.jpg eklemen lazım)
            this.BackgroundImage = Properties.Resources.istanbul;
            this.BackgroundImageLayout = ImageLayout.Stretch;

            lblTitle.Text = "İstanbul Ulaşım Asistanı";
            lblTitle.Appearance.Font = new Font(lblTitle.Font.FontFamily, 18, FontStyle.Bold);

            BuildTiles();
        }

        private void BuildTiles()
        {
            tileControl1.Groups.Clear();

            var group = new TileGroup();
            tileControl1.Groups.Add(group);

            group.Items.Add(MakeTile("Seferler ve Duraklar", "Hatları ve durakları görüntüle", Tile_SeferDurak));
            group.Items.Add(MakeTile("Sefer Saatleri", "Hat seç → saatleri gör", Tile_SeferSaatleri));
            group.Items.Add(MakeTile("İstanbulKartım", "Bakiye ve işlem geçmişi", Tile_Kartim));
            group.Items.Add(MakeTile("Nereden Nereye?", "Duraklara göre rota bul", Tile_YolTarifi));
            group.Items.Add(MakeTile("🤖 AI Asistan", "İstanbul ulaşım hakkında soru sor", Tile_AIAssistant));

            tileControl1.RowCount = 2; // 2x2
        }

        private TileItem MakeTile(string title, string desc, EventHandler click)
        {
            var item = new TileItem
            {
                ItemSize = TileItemSize.Wide
            };

            var el1 = new TileItemElement
            {
                Text = title,
                TextAlignment = TileItemContentAlignment.TopLeft
            };

            var el2 = new TileItemElement
            {
                Text = desc,
                TextAlignment = TileItemContentAlignment.BottomLeft
            };

            item.Elements.Add(el1);
            item.Elements.Add(el2);

            item.ItemClick += (s, e) => click(s, EventArgs.Empty);

            return item;
        }

        // 1) Seferler ve Duraklar
        private void Tile_SeferDurak(object sender, EventArgs e)
        {
            // Şimdilik senin mevcut Form1'ini açıyoruz.
            // Sonra bunu FrmHatlarDuraklar diye ayırırız.
            var f = new Form1();
            f.ShowDialog();
        }

        // 2) Sefer Saatleri
        private void Tile_SeferSaatleri(object sender, EventArgs e)
        {
            var f = new FrmSeferSaatleri();
            f.ShowDialog();
        }

        // 3) İstanbulKartım
        private void Tile_Kartim(object sender, EventArgs e)
        {
            var f = new FrmCuzdan();
            f.ShowDialog();
        }

        // 4) Yol Tarifi
        private void Tile_YolTarifi(object sender, EventArgs e)
        {
            var f = new FrmYolTarifi();
            f.ShowDialog();
        }

        // 5) AI Asistan
        private void Tile_AIAssistant(object sender, EventArgs e)
        {
            var f = new FrmAIAssistant();
            f.ShowDialog();
        }

    }
}