namespace IstanbulUlasim.Motor
{
    /// <summary>
    /// Neyin "iyi rota" sayılacağını belirler (strateji deseni). Yeni bir ölçüt eklemek için
    /// rota motoruna dokunmadan bu arayüzü uygulayan bir sınıf yazmak yeterlidir.
    /// </summary>
    public interface IRotaStratejisi
    {
        string Ad { get; }

        /// <param name="dakika">Hareketin süresi.</param>
        /// <param name="binis">Bu hareket yeni bir araca biniş mi?</param>
        double Maliyet(double dakika, bool binis);
    }

    public sealed class EnHizliStrateji : IRotaStratejisi
    {
        public string Ad => "En hızlı";
        public double Maliyet(double dakika, bool binis) => dakika;
    }

    /// <summary>Önce biniş sayısını, eşitlikte süreyi azaltır.</summary>
    public sealed class EnAzAktarmaStratejisi : IRotaStratejisi
    {
        private const double BinisCezasi = 100_000;

        public string Ad => "En az aktarma";
        public double Maliyet(double dakika, bool binis) => dakika + (binis ? BinisCezasi : 0);
    }
}
