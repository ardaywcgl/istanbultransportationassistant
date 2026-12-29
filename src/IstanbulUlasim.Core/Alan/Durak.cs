namespace IstanbulUlasim.Alan
{
    public sealed class Durak
    {
        public Durak(int id, string ad, Konum konum)
        {
            Id = id;
            Ad = ad;
            Konum = konum;
        }

        public int Id { get; }
        public string Ad { get; }
        public Konum Konum { get; }

        public override string ToString() => Ad;
    }
}
