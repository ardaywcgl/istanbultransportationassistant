using DevExpress.XtraEditors;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class Form1 : Form
    {
        // Tek yerde dursun
        private readonly string connectionString =
            "Server=localhost;Database=IstanbulTransportDB;Uid=root;Pwd=;Charset=utf8mb4;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            HatlariListele();
        }

        // --- 1) HAT LİSTESİ (KALKIŞ/VARIŞ ÖZETLİ) ---
        private void HatlariListele(string aramaKelimesi = "")
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // NOT: Senin önceki SQL'inde WHERE StationName LIKE @ara vardı ama
                    // ana sorguda StationName yoktu (main içinde RouteConnections var ama alias şart).
                    // Ayrıca DISTINCT + GROUP BY gereksizdi.

                    string sql = @"
SELECT 
    main.LineCode AS HAT_NO,
    (SELECT rc1.StationName 
        FROM RouteConnections rc1 
        WHERE rc1.LineCode = main.LineCode 
        ORDER BY rc1.StopOrder ASC 
        LIMIT 1) AS KALKIS,
    (SELECT rc2.StationName 
        FROM RouteConnections rc2 
        WHERE rc2.LineCode = main.LineCode 
        ORDER BY rc2.StopOrder DESC 
        LIMIT 1) AS VARIS
FROM RouteConnections main
";

                    if (!string.IsNullOrWhiteSpace(aramaKelimesi))
                    {
                        sql += @" WHERE main.LineCode LIKE @ara OR main.StationName LIKE @ara ";
                    }

                    sql += @" GROUP BY main.LineCode ORDER BY main.LineCode;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(aramaKelimesi))
                            cmd.Parameters.AddWithValue("@ara", "%" + aramaKelimesi.Trim() + "%");

                        var dt = new DataTable();
                        using (var da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        gridControl2.DataSource = dt;

                        // GridView'ı yeniden oluştur
                        gridView2.PopulateColumns();

                        // Caption'lar
                        if (gridView2.Columns["HAT_NO"] != null) gridView2.Columns["HAT_NO"].Caption = "HAT NO";
                        if (gridView2.Columns["KALKIS"] != null) gridView2.Columns["KALKIS"].Caption = "KALKIŞ DURAĞI";
                        if (gridView2.Columns["VARIS"] != null) gridView2.Columns["VARIS"].Caption = "VARIŞ DURAĞI";

                        gridView2.BestFitColumns();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Liste Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- 2) ARAMA (TextEdit / TextBox hangisiyse event'i bağla) ---
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            // Eğer DevExpress TextEdit ise: ((TextEdit)sender).Text
            // Normal TextBox ise: ((TextBox)sender).Text
            var text = "";

            if (sender is TextEdit te) text = te.Text;
            else if (sender is TextBox tb) text = tb.Text;

            HatlariListele(text);
        }

        // --- 3) İSTANBULKARTIM ---
        private void btnKartim_Click(object sender, EventArgs e)
        {
            using (var kartSayfasi = new FrmCuzdan())
            {
                kartSayfasi.ShowDialog();
            }
        }

        // --- 4) NEREDEN NEREYE (ORTAK HAT BULMA) ---
        private void btnYolTarifi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNereden.Text) || string.IsNullOrWhiteSpace(txtNereye.Text))
            {
                XtraMessageBox.Show("Lütfen durak isimlerini yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nereden = txtNereden.Text.Trim();
            string nereye = txtNereye.Text.Trim();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Reader işleri için en sağlıklısı: iki sorguyu ayrı ayrı listeye almak
                    var kalkisHatlar = HatlariGetir(conn, nereden);
                    var varisHatlar = HatlariGetir(conn, nereye);

                    // Kesişim
                    string ortakHat = kalkisHatlar
                        .Intersect(varisHatlar, StringComparer.OrdinalIgnoreCase)
                        .FirstOrDefault();

                    if (!string.IsNullOrEmpty(ortakHat))
                    {
                        XtraMessageBox.Show(
                            $"✅ ROTA BULUNDU!\n\n" +
                            $"📍 Kalkış: {nereden}\n" +
                            $"🏁 Varış: {nereye}\n" +
                            $"🚌 Kullanılacak Hat: {ortakHat}",
                            "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Detay rapor
                        string rapor = $"❌ ROTA BULUNAMADI.\n\n";

                        rapor += $"1) '{nereden}' durağından geçen hatlar:\n";
                        rapor += kalkisHatlar.Count > 0
                            ? string.Join(", ", kalkisHatlar) + "\n\n"
                            : "(HİÇBİR HAT BULUNAMADI. Durak adı yanlış olabilir.)\n\n";

                        rapor += $"2) '{nereye}' durağından geçen hatlar:\n";
                        rapor += varisHatlar.Count > 0
                            ? string.Join(", ", varisHatlar)
                            : "(HİÇBİR HAT BULUNAMADI. Durak adı yanlış olabilir.)";

                        XtraMessageBox.Show(rapor, "Detaylı Hata Raporu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Sistem Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> HatlariGetir(MySqlConnection conn, string durakAdi)
        {
            var result = new List<string>();

            const string sql = "SELECT DISTINCT LineCode FROM RouteConnections WHERE StationName LIKE @durak";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@durak", "%" + durakAdi + "%");

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var hat = dr["LineCode"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(hat))
                            result.Add(hat);
                    }
                }
            }

            return result;
        }

        // --- 5) SEFER SAATLERİ ---
        private void btnSeferSaatleri_Click(object sender, EventArgs e)
        {
            string hatKodu = Microsoft.VisualBasic.Interaction.InputBox(
                "Hangi hattın saatlerini görmek istiyorsunuz?",
                "Hat Seçimi",
                "15F");

            if (string.IsNullOrWhiteSpace(hatKodu))
                return;

            hatKodu = hatKodu.Trim();

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    const string sql =
                        @"SELECT Direction, TIME_FORMAT(DepartureTime, '%H:%i') AS Saat
                          FROM TripSchedules
                          WHERE LineCode = @hat
                          ORDER BY DepartureTime ASC;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@hat", hatKodu);

                        using (var dr = cmd.ExecuteReader())
                        {
                            string mesaj = $"🕒 {hatKodu} SEFER SAATLERİ\n-----------------------\n";
                            bool veriVar = false;

                            while (dr.Read())
                            {
                                mesaj += $"{dr["Direction"]} Yönü: {dr["Saat"]}\n";
                                veriVar = true;
                            }

                            if (veriVar)
                            {
                                XtraMessageBox.Show(mesaj, "Sefer Saatleri",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                XtraMessageBox.Show("Bu hat için kayıtlı sefer saati bulunamadı.", "Uyarı",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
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
