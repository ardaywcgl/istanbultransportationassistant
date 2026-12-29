using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using IstanbulUlasim.Alan;
using IstanbulUlasim.App.Ortak;

namespace IstanbulUlasim.App.Sayfalar
{
    [DesignerCategory("Code")]
    public sealed class HatlarSayfasi : Sayfa
    {
        private readonly LabelControl _ad = Tema.Etiket("", 14f, kalin: true);
        private readonly LabelControl _bilgi = Tema.Etiket("", 9.75f, ikincil: true);
        private readonly GridControl _hatTablosu;
        private readonly GridControl _durakTablosu;
        private readonly GridControl _saatTablosu;

        public HatlarSayfasi(Oturum oturum) : base(oturum)
        {
            _hatTablosu = Tablo(out GridView hatlar, ("Kod", "Hat", 60), ("Ad", "Güzergâh", 230), ("TurAdi", "Tür", 80));
            hatlar.OptionsFind.AlwaysVisible = true;
            hatlar.OptionsFind.FindNullPrompt = "Hat veya güzergâh ara";
            hatlar.CustomDrawCell += (s, e) =>
            {
                if (e.Column.FieldName != "Kod" || !(hatlar.GetRow(e.RowHandle) is Hat h)) return;
                e.DefaultDraw();
                using (var firca = new SolidBrush(Tema.Renk(h.RenkKodu)))
                    e.Cache.FillRectangle(firca, new Rectangle(e.Bounds.X, e.Bounds.Y + 4, 4, e.Bounds.Height - 8));
                e.Handled = true;
            };
            hatlar.FocusedRowObjectChanged += (s, e) => Goster(e.Row as Hat);

            _durakTablosu = Tablo(out _, ("Sira", "Sıra", 60), ("Ad", "Durak", 175), ("Aktarma", "Aktarma", 110));
            _saatTablosu = Tablo(out _, ("Saat", "Saat", 55), ("Dakikalar", "Kalkış dakikaları (yaklaşık)", 260));

            var alt = Tema.Yatay(-50, -50);
            alt.Controls.Add(_durakTablosu, 0, 0);
            alt.Controls.Add(_saatTablosu, 1, 0);
            var sag = Tema.Dikey(36, 28, -1);
            sag.Padding = new Padding(12, 0, 0, 0);
            sag.Controls.Add(_ad, 0, 0);
            sag.Controls.Add(_bilgi, 0, 1);
            sag.Controls.Add(alt, 0, 2);

            var ana = Tema.Yatay(-40, -60);
            ana.Controls.Add(_hatTablosu, 0, 0);
            ana.Controls.Add(sag, 1, 0);
            Controls.Add(ana);

            _hatTablosu.DataSource = oturum.Ag.Hatlar;
            Goster(oturum.Ag.Hatlar[0]);
        }

        public override string Baslik => "Hatlar";

        private void Goster(Hat hat)
        {
            if (hat == null) return;
            string saatler = hat.YirmiDortSaat ? "24 saat" : $"{hat.IlkSefer:hh\\:mm} – {hat.SonSefer:hh\\:mm}";
            _ad.Text = hat.ToString();
            _bilgi.Text = $"{hat.TurAdi} · {hat.Duraklar.Count} durak · yaklaşık {hat.SeferAraligiDk} dakikada bir · {saatler}";

            _durakTablosu.DataSource = hat.Duraklar.Select((d, i) => new
            {
                Sira = i + 1,
                d.Ad,
                Aktarma = string.Join(", ", Oturum.Ag.DuraktanGecenHatlar(d).Where(h => h != hat).Select(h => h.Kod))
            }).ToList();

            _saatTablosu.DataSource = hat.SeferSaatleri().GroupBy(t => t.Hours).Select(g => new
            {
                Saat = g.Key.ToString("00"),
                Dakikalar = string.Join("  ", g.Select(t => t.Minutes.ToString("00")))
            }).ToList();
        }

        private static GridControl Tablo(out GridView gorunum, params (string Alan, string Baslik, int Genislik)[] sutunlar)
        {
            var tablo = new GridControl { Dock = DockStyle.Fill };
            gorunum = new GridView(tablo) { OptionsBehavior = { AutoPopulateColumns = false } };
            tablo.MainView = gorunum;
            Tema.TabloyuSadelestir(gorunum);
            foreach (var s in sutunlar)
                gorunum.Columns.AddVisible(s.Alan, s.Baslik).Width = s.Genislik;
            return tablo;
        }
    }
}
