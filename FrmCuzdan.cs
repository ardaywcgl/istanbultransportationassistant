using DevExpress.XtraEditors;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class FrmCuzdan : BaseForm
    {
        // Tek yerde tut: istersen Db.ConnectionString'e bağlarız
        private readonly string connectionString =
            "Server=localhost;Database=IstanbulTransportDB;Uid=root;Pwd=;Charset=utf8mb4;";

        public FrmCuzdan()
        {
            InitializeComponent();
            SetPageTitle("İstanbulKartım");
        }

        private void FrmCuzdan_Load(object sender, EventArgs e)
        {
            // panelMain'i BaseForm kartına taşı
            panelMain.Parent = ContentHost;
            panelMain.Dock = DockStyle.Fill;

            // Tile'ları kur
            BuildCuzdanTiles();

            // Verileri yükle
            BakiyeyiGuncelle();
            GecmisiGetir();
        }

        private void BuildCuzdanTiles()
        {
            tileAction.Groups.Clear();

            var group = new TileGroup();
            tileAction.Groups.Add(group);

            group.Items.Add(MakeActionTile("Para Yükle", "+50 TL", (s, e) =>
            {
                IslemYap("Yükleme", 50, "Kredi Kartı Yükleme");
            }));

            group.Items.Add(MakeActionTile("Harcama Yap", "-15 TL", (s, e) =>
            {
                IslemYap("Harcama", -15, "Otobüs Geçişi");
            }));

            tileAction.RowCount = 1;
            tileAction.Padding = new Padding(12);
            tileAction.IndentBetweenItems = 12;
        }

        private TileItem MakeActionTile(string title, string desc, EventHandler click)
        {
            var item = new TileItem
            {
                ItemSize = TileItemSize.Wide
            };

            // Normal görünüm
            item.AppearanceItem.Normal.BackColor = Color.FromArgb(60, 130, 246);
            item.AppearanceItem.Normal.ForeColor = Color.White;
            item.AppearanceItem.Normal.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            item.AppearanceItem.Normal.Options.UseBackColor = true;
            item.AppearanceItem.Normal.Options.UseForeColor = true;
            item.AppearanceItem.Normal.Options.UseFont = true;

            // Hover/Pressed (daha "buton" hissi verir)
            item.AppearanceItem.Hovered.BackColor = Color.FromArgb(40, 110, 226);
            item.AppearanceItem.Hovered.Options.UseBackColor = true;

            item.AppearanceItem.Pressed.BackColor = Color.FromArgb(30, 90, 200);
            item.AppearanceItem.Pressed.Options.UseBackColor = true;

            // Elementler
            item.Elements.Clear();

            item.Elements.Add(new TileItemElement
            {
                Text = title,
                TextAlignment = TileItemContentAlignment.TopLeft
            });

            item.Elements.Add(new TileItemElement
            {
                Text = desc,
                TextAlignment = TileItemContentAlignment.BottomLeft
            });

            // Click
            item.ItemClick += (s, e) => click?.Invoke(s, EventArgs.Empty);

            return item;
        }

        private void BakiyeyiGuncelle()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    const string sql = "SELECT Balance FROM UserCards WHERE CardID = 1";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        var sonuc = cmd.ExecuteScalar();

                        if (sonuc == null || sonuc == DBNull.Value)
                        {
                            lblBakiye.Text = "0,00 ₺";
                            return;
                        }

                        var bakiye = Convert.ToDouble(sonuc);
                        lblBakiye.Text = bakiye.ToString("N2") + " ₺";
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Bakiye okunamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IslemYap(string islemTuru, double miktar, string aciklama)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 1) Bakiye güncelle
                    const string sqlUpdate = "UPDATE UserCards SET Balance = Balance + @miktar WHERE CardID = 1";
                    using (var cmdUpdate = new MySqlCommand(sqlUpdate, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@miktar", miktar);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    // 2) Geçmişe yaz
                    const string sqlHistory =
                        @"INSERT INTO TransactionHistory (CardID, IslemTuru, Tutar, Aciklama)
                          VALUES (1, @tur, @miktar, @aciklama)";

                    using (var cmdHist = new MySqlCommand(sqlHistory, conn))
                    {
                        cmdHist.Parameters.AddWithValue("@tur", islemTuru);
                        cmdHist.Parameters.AddWithValue("@miktar", miktar);
                        cmdHist.Parameters.AddWithValue("@aciklama", aciklama);
                        cmdHist.ExecuteNonQuery();
                    }
                }

                // UI yenile (bağlantı kapanınca)
                BakiyeyiGuncelle();
                GecmisiGetir();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("İşlem hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GecmisiGetir()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    const string sql =
                        "SELECT Tarih, IslemTuru, Tutar, Aciklama FROM TransactionHistory WHERE CardID=1 ORDER BY Tarih DESC";

                    var dt = new DataTable();
                    using (var da = new MySqlDataAdapter(sql, conn))
                    {
                        da.Fill(dt);
                    }

                    gridControl1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                // İstersen aç:
                // XtraMessageBox.Show("Geçmiş yüklenemedi: " + ex.Message);
            }
        }
    }
}
