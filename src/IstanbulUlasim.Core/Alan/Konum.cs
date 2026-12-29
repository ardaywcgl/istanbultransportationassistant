using System;

namespace IstanbulUlasim.Alan
{
    /// <summary>Enlem/boylam çifti. Değişmezdir (immutable).</summary>
    public struct Konum
    {
        private const double DunyaYaricapiKm = 6371.0;

        public Konum(double enlem, double boylam)
        {
            Enlem = enlem;
            Boylam = boylam;
        }

        public double Enlem { get; }
        public double Boylam { get; }

        /// <summary>İki nokta arasındaki kuş uçuşu mesafe (haversine), km.</summary>
        public double MesafeKm(Konum diger)
        {
            double dEnlem = Radyan(diger.Enlem - Enlem);
            double dBoylam = Radyan(diger.Boylam - Boylam);
            double a = Math.Pow(Math.Sin(dEnlem / 2), 2)
                     + Math.Cos(Radyan(Enlem)) * Math.Cos(Radyan(diger.Enlem)) * Math.Pow(Math.Sin(dBoylam / 2), 2);
            return 2 * DunyaYaricapiKm * Math.Asin(Math.Sqrt(a));
        }

        private static double Radyan(double derece) => derece * Math.PI / 180.0;
    }
}
