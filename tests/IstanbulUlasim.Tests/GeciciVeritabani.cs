using System;
using System.IO;
using IstanbulUlasim.Motor;
using IstanbulUlasim.Veri;

namespace IstanbulUlasim.Tests
{
    public sealed class GeciciVeritabani : IDisposable
    {
        public GeciciVeritabani()
        {
            Yol = Path.Combine(Path.GetTempPath(), "ulasim-test-" + Guid.NewGuid().ToString("N"), "test.db");
            Vt = new Veritabani(Yol);
            Ag = new AgDeposu(Vt).Yukle();
            Motor = new RotaMotoru(Ag);
        }

        public string Yol { get; }
        public Veritabani Vt { get; }
        public UlasimAgi Ag { get; }
        public RotaMotoru Motor { get; }

        public void Dispose() => Directory.Delete(Path.GetDirectoryName(Yol), true);
    }
}
