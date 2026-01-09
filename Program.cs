using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;

namespace IstanbulMapProjesi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            
            Application.SetCompatibleTextRenderingDefault(false);
            // DevExpress Skin'leri aç
            
            SkinManager.EnableFormSkins();

            // Modern bir tema seç (çok iyi duranlar)
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetDefaultStyle();
            UserLookAndFeel.Default.SetSkinStyle("The Bezier");
            Application.Run(new FrmLogin());
        }
    }
}
