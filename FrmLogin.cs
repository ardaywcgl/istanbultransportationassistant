using DevExpress.XtraEditors;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace IstanbulMapProjesi
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            txtPassword.Properties.UseSystemPasswordChar = true;

            // UX: Enter ile giriş
            this.AcceptButton = btnLogin;
        }
        private void FrmLogin_Load(object sender, EventArgs e)
        {
            ApplyModernLoginUi();
            CenterCard();
        }

        private void ApplyModernLoginUi()
        {
            // Form arka plan
            this.BackColor = Color.FromArgb(15, 23, 42); // #0F172A
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Panel "kart"
            panelCard.Appearance.BackColor = Color.White;
            panelCard.Appearance.Options.UseBackColor = true;
            panelCard.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

            // Başlık
            lblTitle.Appearance.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = Color.FromArgb(17, 24, 39);

            // TextEdit ortak stil
            StyleTextEdit(txtUsername, "Kullanıcı adı");
            StyleTextEdit(txtPassword, "Şifre");
            txtPassword.Properties.UseSystemPasswordChar = true;

            // Button modern
            btnLogin.Text = "Giriş Yap";
            btnLogin.Appearance.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.Appearance.BackColor = Color.FromArgb(59, 130, 246); // mavi
            btnLogin.Appearance.ForeColor = Color.White;
            btnLogin.Appearance.Options.UseBackColor = true;
            btnLogin.Appearance.Options.UseForeColor = true;
            btnLogin.Appearance.Options.UseFont = true;

            btnLogin.LookAndFeel.UseDefaultLookAndFeel = false;
            btnLogin.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            // Hover efekti (çok tatlı durur)
            btnLogin.MouseEnter += (s, e) => btnLogin.Appearance.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.MouseLeave += (s, e) => btnLogin.Appearance.BackColor = Color.FromArgb(59, 130, 246);
        }

        private void StyleTextEdit(DevExpress.XtraEditors.TextEdit te, string placeholder)
        {
            te.Properties.NullValuePrompt = placeholder;
            te.Properties.NullValuePromptShowForEmptyValue = true;

            te.Properties.Appearance.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            te.Properties.Appearance.Options.UseFont = true;

            // Modern input: alt çizgi hissi için border'ı basit tut
            te.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            te.Height = 38;

            // İç boşluk
            te.Properties.Padding = new Padding(10, 6, 10, 6);

            // (Opsiyonel) Focus rengi
            te.Enter += (s, e) => te.BackColor = Color.FromArgb(249, 250, 251);
            te.Leave += (s, e) => te.BackColor = Color.White;
        }

        private void CenterCard()
        {
            // panelCard'ı formun ortasına al
            panelCard.Left = (this.ClientSize.Width - panelCard.Width) / 2;
            panelCard.Top = (this.ClientSize.Height - panelCard.Height) / 2;
        }

        // Form resize olursa da ortada kalsın
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (panelCard != null) CenterCard();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            var u = txtUsername.Text.Trim();
            var p = txtPassword.Text; // şifre trimlenmez

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                XtraMessageBox.Show("Kullanıcı adı ve şifre boş olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(Db.ConnectionString))
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand(
                        "SELECT PasswordHash, Salt FROM Users WHERE Username=@u LIMIT 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", u);

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                XtraMessageBox.Show("Kullanıcı bulunamadı.", "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            var dbHash = dr.GetString("PasswordHash");
                            var salt = dr.GetString("Salt");

                            var inputHash = HashPassword(p, salt);

                            if (SecureEquals(dbHash, inputHash))
                            {
                                // Başarılı → Main
                                var main = new FrmMain();

                                // Main kapanınca uygulama kapansın (Login’i kapattığımız için garanti)
                                main.FormClosed += (s, args) => Application.Exit();

                                main.Show();
                                this.Hide();  // istersen Close() da yapabilirsin; Hide daha yumuşak geçiş
                            }
                            else
                            {
                                XtraMessageBox.Show("Şifre yanlış.", "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Login Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // İlk kurulum için admin/admin123 oluşturur
        private void btnSeedAdmin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new MySqlConnection(Db.ConnectionString))
                {
                    conn.Open();

                    const string username = "admin";
                    const string password = "admin123";

                    string salt = Guid.NewGuid().ToString("N");
                    string hash = HashPassword(password, salt);

                    using (var cmd = new MySqlCommand(@"
INSERT INTO Users (Username, PasswordHash, Salt)
VALUES (@u, @h, @s)
ON DUPLICATE KEY UPDATE PasswordHash=@h, Salt=@s;", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@h", hash);
                        cmd.Parameters.AddWithValue("@s", salt);

                        cmd.ExecuteNonQuery();
                    }

                    XtraMessageBox.Show("Admin hazır: admin / admin123", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Seed Hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SHA256 + salt (demo için OK). Gerçekte PBKDF2/BCrypt/Argon2 önerilir.
        private static string HashPassword(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password + "|" + salt);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // Timing attack'e karşı sabit zamanlı karşılaştırma
        private static bool SecureEquals(string a, string b)
        {
            if (a == null || b == null) return false;

            var ba = Encoding.UTF8.GetBytes(a);
            var bb = Encoding.UTF8.GetBytes(b);

            // uzunluk farklıysa bile sabit zamanlı check için yine de karşılaştır
            int diff = ba.Length ^ bb.Length;
            int len = Math.Min(ba.Length, bb.Length);

            for (int i = 0; i < len; i++)
                diff |= ba[i] ^ bb[i];

            return diff == 0;
        }
    }
}
