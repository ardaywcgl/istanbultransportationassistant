using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IstanbulUlasim.Alan;
using IstanbulUlasim.Motor;

namespace IstanbulUlasim.Veri
{
    /// <summary>Ulaşım ağını veritabanından nesnelere dönüştürür.</summary>
    public sealed class AgDeposu
    {
        private readonly Veritabani _vt;

        public AgDeposu(Veritabani vt)
        {
            _vt = vt;
        }

        public UlasimAgi Yukle()
        {
            using (var b = _vt.Ac())
            {
                var duraklar = new Dictionary<long, Durak>();
                using (var k = b.Komut(null, "SELECT Id, Ad, Enlem, Boylam FROM Durak"))
                using (var o = k.ExecuteReader())
                    while (o.Read())
                        duraklar[o.GetInt64(0)] = new Durak(o.GetInt32(0), o.GetString(1), new Konum(o.GetDouble(2), o.GetDouble(3)));

                var bilgiler = new Dictionary<string, HatBilgisi>();
                using (var k = b.Komut(null, "SELECT Kod, Ad, Tur, Renk, IlkSefer, SonSefer, AralikDk FROM Hat ORDER BY Sira"))
                using (var o = k.ExecuteReader())
                    while (o.Read())
                        bilgiler[o.GetString(0)] = new HatBilgisi
                        {
                            Kod = o.GetString(0),
                            Ad = o.GetString(1),
                            Tur = o.GetString(2),
                            RenkKodu = o.GetString(3),
                            IlkSefer = Saat(o.GetString(4)),
                            SonSefer = Saat(o.GetString(5)),
                            SeferAraligiDk = o.GetInt32(6)
                        };
                var hatSirasi = bilgiler.Values.ToList();

                using (var k = b.Komut(null, "SELECT HatKod, DurakId, Enlem, Boylam FROM Guzergah ORDER BY HatKod, Sira"))
                using (var o = k.ExecuteReader())
                    while (o.Read())
                        bilgiler[o.GetString(0)].Guzergah.Add(o.IsDBNull(1)
                            ? new GuzergahNoktasi(new Konum(o.GetDouble(2), o.GetDouble(3)))
                            : new GuzergahNoktasi(duraklar[o.GetInt64(1)]));

                var yuruyusler = new List<YuruyusBaglantisi>();
                using (var k = b.Komut(null, "SELECT DurakA, DurakB, Dakika FROM Yuruyus"))
                using (var o = k.ExecuteReader())
                    while (o.Read())
                        yuruyusler.Add(new YuruyusBaglantisi(duraklar[o.GetInt64(0)], duraklar[o.GetInt64(1)], o.GetDouble(2)));

                return new UlasimAgi(duraklar.Values, hatSirasi.Select(HatFabrikasi.Olustur), yuruyusler);
            }
        }

        private static TimeSpan Saat(string metin) => TimeSpan.ParseExact(metin, @"hh\:mm", CultureInfo.InvariantCulture);
    }
}
