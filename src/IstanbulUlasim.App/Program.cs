using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using IstanbulUlasim.App.Ortak;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.App
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var turkce = CultureInfo.GetCultureInfo("tr-TR");
            Thread.CurrentThread.CurrentCulture = Thread.CurrentThread.CurrentUICulture = turkce;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = turkce;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => HataGoster(e.Exception);
            TurkceMetinler.Uygula();
            Tema.Uygula(koyu: false);

            Veritabani vt;
            try
            {
                vt = new Veritabani(Veritabani.VarsayilanYol);
                new KullaniciDeposu(vt).DemoHesabiHazirla();
            }
            catch (Exception e)
            {
                XtraMessageBox.Show(
                    "Veritabanı açılamadı.\n\nDosya: " + Veritabani.VarsayilanYol + "\n\n" + e.Message,
                    "İstanbul Ulaşım Asistanı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var ag = new AgDeposu(vt).Yukle();

            // Oturum kapatılınca giriş ekranına dönülür, pencere kapatılınca program biter.
            while (true)
            {
                Kullanici kullanici;
                using (var giris = new FrmGiris(new KullaniciDeposu(vt)))
                {
                    if (giris.ShowDialog() != DialogResult.OK) return;
                    kullanici = giris.Kullanici;
                }

                using (var ana = new FrmAna(new Oturum(ag, new KartDeposu(vt), kullanici)))
                {
                    Application.Run(ana);
                    if (!ana.OturumKapatildi) return;
                }
            }
        }

        private static void HataGoster(Exception e) =>
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + e.Message, "İstanbul Ulaşım Asistanı",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
