using DevExpress.XtraEditors;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class FrmYolTarifi : BaseForm
    {
        public FrmYolTarifi()
        {
            InitializeComponent();
            SetPageTitle("Nereden Nereye?");
        }

        private void FrmYolTarifi_Load(object sender, EventArgs e)
        {
            panelMain.Parent = ContentHost;
            panelMain.Dock = DockStyle.Fill;
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            string nereden = txtNereden.Text.Trim();
            string nereye = txtNereye.Text.Trim();

            if (string.IsNullOrWhiteSpace(nereden) || string.IsNullOrWhiteSpace(nereye))
            {
                XtraMessageBox.Show("Nereden ve Nereye boş olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(nereden, nereye, StringComparison.OrdinalIgnoreCase))
            {
                XtraMessageBox.Show("Nereden ve Nereye aynı olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(Db.ConnectionString))
                {
                    conn.Open();

                    var kalkisHatlar = GetHatlar(conn, nereden);
                    var varisHatlar = GetHatlar(conn, nereye);

                    // DEBUG: önce gerçekten veri geliyor mu?
                    if (kalkisHatlar.Count == 0 || varisHatlar.Count == 0)
                    {
                        XtraMessageBox.Show(
                            $"Veri gelmedi.\n\n" +
                            $"📍 Nereden hat sayısı: {kalkisHatlar.Count}\n" +
                            $"🏁 Nereye hat sayısı: {varisHatlar.Count}\n\n" +
                            $"Not: Durak adı DB’de farklı yazılmış olabilir (İ/ı, ş/Ş, boşluk vs.)",
                            "Teşhis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var ortakHat = kalkisHatlar
                        .Intersect(varisHatlar, StringComparer.OrdinalIgnoreCase)
                        .FirstOrDefault();

                    if (!string.IsNullOrEmpty(ortakHat))
                    {
                        XtraMessageBox.Show(
                            $"✅ Rota bulundu!\n\n📍 {nereden} → 🏁 {nereye}\n🚌 Hat: {ortakHat}",
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // DEBUG: hangi hatlar bulunduğunu göster
                        var n1 = string.Join(", ", kalkisHatlar.Take(20));
                        var n2 = string.Join(", ", varisHatlar.Take(20));

                        XtraMessageBox.Show(
                            "❌ Direkt ortak hat bulunamadı.\n\n" +
                            $"📍 Nereden hatlar (ilk 20): {n1}\n" +
                            $"🏁 Nereye hatlar (ilk 20): {n2}\n\n" +
                            "(Şimdilik sadece tek hat üzerinden arıyoruz.)",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (MySqlException mex)
            {
                XtraMessageBox.Show("MySQL Hatası:\n" + mex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Genel Hata:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private List<string> GetHatlar(MySqlConnection conn, string durak)
        {
            var list = new List<string>();

            const string sql = @"
SELECT DISTINCT TRIM(LineCode) AS LineCode
FROM RouteConnections
WHERE LOWER(TRIM(StationName)) LIKE LOWER(@s);";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@s", "%" + durak.Trim() + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var hat = dr.IsDBNull(0) ? null : dr.GetString(0)?.Trim();
                        if (!string.IsNullOrEmpty(hat))
                            list.Add(hat);
                    }
                }
            }

            return list;
        }
    }
}
