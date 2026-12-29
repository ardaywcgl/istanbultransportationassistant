# Sunum notları

## Önce hazırla

- [ ] Projeyi sunum yapacağın bilgisayarda bir kez aç, derle ve çalıştır.
- [ ] DevExpress lisans anahtarını yerleştir; deneme uyarısı çıkıyor mu bak.
- [ ] Demo hesabının bakiyesini 0 bırak: yetersiz bakiye uyarısını göstereceksin. Sıfırlamak için
      `%LocalAppData%\IstanbulUlasim\ulasim.db` dosyasını sil.
- [ ] AI Asistan’ı göstereceksen anahtarı tanımla ve internetle bir kez dene.

## Gösterim akışı (yaklaşık 5 dakika)

1. **Giriş:** “Demo hesabıyla gir”.
2. **Rota Bul:** Kadıköy → Cevizlibağ. Önce “En hızlı”, sonra “En az aktarma”; rota ve ücret anında değişir.
   *Söyle:* “Ekran aynı metodu çağırıyor, değişen yalnızca strateji nesnesi.”
3. **Öde:** Bakiye 0 olduğu için reddedilir. *Söyle:* “Bakiyeyi dışarıdan kimse değiştiremez, kural kartın içinde.”
4. **Kartım:** 200 ₺ yükle, rotaya dön, öde. Sonra öğrenci karta geç; aynı rotanın ücreti düşer.
   *Söyle:* “Aynı metot, kart türüne göre farklı sonuç: çok biçimlilik.”
5. **Gece:** Saati 03:00 yap, Taksim → Hacıosman ara: “Sefer yok”. Beylikdüzü → Söğütlüçeşme çalışır, çünkü metrobüs 24 saat.
6. **PDF raporu:** Rota Bul veya Kartım sayfasından bir PDF kaydet ve aç.
7. **Hatlar, İstatistik, koyu tema:** kısaca göster.
8. **AI Asistan:** “Üsküdar’dan Taksim’e öğrenci kartıyla kaç lira?”

## NTP kavramları kodda nerede?

| Kavram | Yer | Tek cümlelik açıklama |
|---|---|---|
| Soyutlama | `Hat`, `Kart`, `RotaAdimi`, `Rapor` | Ortak kavram bir kez tanımlandı, nesnesi doğrudan oluşturulamaz. |
| Kalıtım | `MetroHatti : Hat`, `EkspresMetroHatti : MetroHatti` | Sefer saati ve güzergâh kodu atadan gelir. |
| Çok biçimlilik | `Hat.SureDakika`, `Kart.BinisUcreti` | Otobüs yoğun saatte yavaşlar, metro yavaşlamaz; çağıran kod bunu bilmez. |
| Kapsülleme | `Kart.Bakiye` (`private set`) | Bakiye yalnızca `Yukle` ve `Ode` ile değişir. |
| Arayüz ve strateji deseni | `IRotaStratejisi` | “En ucuz rota” eklemek için motora dokunmadan bir sınıf yazılır. |
| Fabrika deseni | `HatFabrikasi` | Veritabanındaki tür adından doğru sınıf üretilir. |
| Repository deseni | `KartDeposu`, `AgDeposu` | SQL ekranlarda değil, tek yerde. |

## Sınıf diyagramı

```mermaid
classDiagram
    class Hat {
        <<abstract>>
        +Kod
        +Duraklar
        +SureDakika(km, saat)*
        +HizmetteMi(saat)
        +SeferSaatleri()
    }
    Hat <|-- MetroHatti
    MetroHatti <|-- EkspresMetroHatti
    Hat <|-- MarmarayHatti
    Hat <|-- TramvayHatti
    Hat <|-- FunikulerHatti
    Hat <|-- MetrobusHatti
    Hat <|-- VapurHatti
    Hat <|-- OtobusHatti
    Hat o-- Durak

    class Kart {
        <<abstract>>
        +Bakiye
        +BinisUcreti(sira)*
        +Yukle(tutar)
        +Ode(tutar)
    }
    Kart <|-- TamKart
    Kart <|-- OgrenciKart

    class IRotaStratejisi {
        <<interface>>
        +Maliyet(dakika, binis)
    }
    IRotaStratejisi <|.. EnHizliStrateji
    IRotaStratejisi <|.. EnAzAktarmaStratejisi

    class RotaAdimi { <<abstract>> }
    RotaAdimi <|-- BinisAdimi
    RotaAdimi <|-- YuruyusAdimi
    Rota *-- RotaAdimi

    RotaMotoru --> UlasimAgi
    RotaMotoru ..> IRotaStratejisi
    RotaMotoru ..> Rota
    UlasimAgi o-- Hat
```

## Sorulabilecek sorular

- **Rota nasıl bulunuyor?** Dijkstra ile. Düğüm yalnızca durak değil, “durak + içinde bulunulan hat” çiftidir. Böylece hat
  değiştirmek ayrı bir adım olur ve bekleme süresi hesaba katılır.
- **Veriler gerçek mi?** Hatlar gerçektir. Konum, süre ve sefer aralıkları yaklaşıktır; canlı veri kullanılmıyor.
- **Neden SQLite?** Tek dosyadır, sunucu kurmadan her bilgisayarda çalışır.
- **Şifreler nasıl saklanıyor?** Kullanıcıya özel tuzla PBKDF2-SHA256 özeti olarak; şifrenin kendisi yazılmaz.
- **Aynı anda iki ödeme olursa?** Bakiye ve geçmiş tek veritabanı işleminde değişir; veritabanı eksi bakiyeyi ayrıca engeller.
