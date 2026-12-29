# İstanbul Ulaşım Asistanı 2.0 – Tasarım

**Durum:** Onaylandı (29.12.2026)

## Amaç
NTP (Nesne Tabanlı Programlama) dersinde geçen yıl yarım kalan projeyi, sunumda baştan sona çalışan ve
nesne tabanlı yapısı savunulabilir bir uygulama olarak yeniden sunmak. DevExpress zorunlu.

## Hedefler
- Tek pencere, yan menü: Rota Bul, Hatlar, Kartım, İstatistik, AI Asistan. Açık/koyu tema.
- Rota Bul: listeden durak seçimi; en hızlı / en az aktarma; haritada çizim; süre, aktarma, ücret.
- Hatlar: hat listesi, durakları ve sefer saatleri.
- Kartım: Tam ve Öğrenci kart; yükleme, geçmiş; bakiye yetmezse geçiş reddedilir.
- AI Asistan: rota ve hat bilgisini uygulamanın kendi motorundan alır. Anahtar yoksa yalnızca bu sayfa kapalıdır.
- Kullanıcı girişi (eski sürümdeki özellik korunur), PBKDF2 ile.
- AI dışında her şey internetsiz çalışır.

## Hedef dışı
Canlı İETT/Metro verisi, gerçek ödeme, bütün İstanbul ağı, mobil/web sürümü.

## Kısıtlar
- .NET Framework 4.8, DevExpress 25.1.7 (NuGet'ten; kurulum gerekmez).
- Sunum bilgisayarında veritabanı sunucusu gerekmez: SQLite, `%LocalAppData%\IstanbulUlasim\ulasim.db`.
- Süreler, sefer aralıkları ve ücretler yaklaşıktır; arayüzde "Demo verisi" olarak belirtilir.
- Kıyı verisi OpenStreetMap türevidir (ODbL); haritada "© OpenStreetMap katkıcıları" yazar.

## Yaklaşımlar
1. **Harita ve akıllı rota (seçilen):** projenin adına ve OOP hedefine en uygun.
2. Operasyon merkezi: etkileyici ama verinin çoğu simülasyon olurdu.
3. AI merkezli asistan: sunumda internete bağımlı olurdu. Küçük bir parçası 1'e eklendi.

## Yapı
- `src/IstanbulUlasim.Core` (net48 ve testler için net8.0): alan sınıfları, rota motoru, veri erişimi, asistan. Arayüz bilmez.
- `src/IstanbulUlasim.App` (net48, WinForms + DevExpress): yalnızca ekranlar.
- `tests/IstanbulUlasim.Tests` (net8.0, xUnit).

OOP karşılıkları: soyutlama ve kalıtım `Hat` → metro, Marmaray, tramvay, füniküler, metrobüs, otobüs, vapur;
çok biçimlilik `Hat.SureDakika`, `Kart.BinisUcreti`, `IRotaStratejisi.Maliyet`; kapsülleme `Kart.Bakiye`
(yalnızca `Yukle` ve `Ode` ile değişir); strateji deseni rota seçiminde; repository deseni veri erişiminde.

Rota motoru Dijkstra kullanır. Düğüm = (durak, üzerinde bulunulan hat veya yaya). Kenarlar: binme (bekleme süresi),
yolculuk, inme, yakın duraklar arası yürüme. Seçilen saatte çalışmayan hatlar kullanılmaz.

## Ücret (demo, Temmuz 2026 tarifesine göre)
Tam: 46,20 / 34,40 / 26,42 / sonraki 17,18 TL. Öğrenci: 22,55 / sonraki 11,21 TL. Bakiye kuruş olarak saklanır.

## Uygulayanın kararları
Çevrimiçi harita karosu kullanılmaz (OSM sunucu politikası ve internet bağımlılığı nedeniyle); harita vektördür.
Eski formlar kaldırılır; git geçmişinde ve `main` dalında durur.
