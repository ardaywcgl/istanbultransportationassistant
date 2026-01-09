using DevExpress.XtraEditors;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class FrmSeferSaatleri : BaseForm
    {
        public FrmSeferSaatleri()
        {
            InitializeComponent();
            SetPageTitle("Sefer Saatleri");

            // UX: Enter ile getir
            this.AcceptButton = btnGetir;

            // Eğer kontroller panelMain içinde değilse taşı
            MoveControlsToCard();
        }

        private void FrmSeferSaatleri_Load(object sender, EventArgs e)
        {
            panelMain.Parent = ContentHost;
            panelMain.Dock = DockStyle.Fill;
        }

        private void MoveControlsToCard()
        {
            // Eğer Designer'da zaten panelMain içine koyduysan, burada hiçbir şey yapmana gerek yok.
            // Ama grid/text/button formun üzerinde "dışarıda" kaldıysa, aşağıdaki gibi taşı:

            // ÖNEMLİ: Bu isimler sende farklıysa, kendi isimlerinle değiştir:
            // txtHat, btnGetir, gridControl1

            if (txtHat.Parent != panelMain) panelMain.Controls.Add(txtHat);
            if (btnGetir.Parent != panelMain) panelMain.Controls.Add(btnGetir);
            if (gridControl1.Parent != panelMain) panelMain.Controls.Add(gridControl1);

            // Layout bozulmasın diye (istersen designer'da konumlandırmaya devam edebilirsin)
            // Bu satırlar opsiyonel:
            gridControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            string hat = (txtHat.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(hat))
            {
                XtraMessageBox.Show("Hat kodu gir.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // DB'de LineCode genelde büyük oluyor, kullanıcı küçük yazsa da bulsun:
            hat = hat.ToUpperInvariant();

            try
            {
                using (var conn = new MySqlConnection(Db.ConnectionString))
                {
                    conn.Open();

                    const string sql = @"
SELECT 
    Direction AS `Yön`, 
    TIME_FORMAT(DepartureTime, '%H:%i') AS `Saat`
FROM TripSchedules
WHERE LineCode = @hat
ORDER BY DepartureTime ASC;";

                    var dt = new DataTable();

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@hat", hat);

                        using (var da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }

                    gridControl1.DataSource = dt;
                    gridView1.PopulateColumns();
                    gridView1.BestFitColumns();

                    if (dt.Rows.Count == 0)
                    {
                        XtraMessageBox.Show("Bu hat için sefer saati bulunamadı.", "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
