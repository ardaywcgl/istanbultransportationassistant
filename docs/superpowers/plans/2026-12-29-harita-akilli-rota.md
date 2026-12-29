# İstanbul Ulaşım Asistanı 2.0 Uygulama Planı

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:executing-plans (Native).

**Goal:** Harita üzerinde aktarmalı rota bulan, nesne tabanlı DevExpress uygulaması.
**Architecture:** Arayüzden bağımsız Core kütüphanesi + ince WinForms katmanı. SQLite ilk açılışta gömülü veriyle dolar.
**Tech Stack:** C#, .NET Framework 4.8, DevExpress WinForms 25.1.7, Microsoft.Data.Sqlite 8, Newtonsoft.Json 13, xUnit.
**Spec:** `docs/superpowers/specs/2026-12-29-harita-akilli-rota-design.md`

## Global Constraints
- Core `net48;net8.0` (PBKDF2-SHA256 netstandard2.0'da yok), App `net48`, Tests `net8.0`. Paket sürümleri sabit; DevExpress hep 25.1.7.
- Kullanıcıya görünen metinler Türkçe; para `46,20 ₺` biçiminde. Anahtar veya şifre koda yazılmaz.

## Review Focus
1. Aynı durak seçimi ve seçilmemiş durak → açık mesaj, çökme yok.
2. Gece saatinde hiçbir hat çalışmıyor → "bu saatte sefer yok", boş ekran değil.
3. Bakiye yetersiz → ne bakiye ne geçmiş değişir.
4. Türkçe büyük/küçük harf (İ/ı) → "istiklal", "KADIKÖY" aramaları durağı bulur.
5. AI ağ hatası / geçersiz anahtar → sohbet içinde anlaşılır mesaj, uygulama çalışmaya devam eder.

### Task 1: Alan sınıfları
Files: `Core/Alan/{Durak,Hat,HatTurleri,Kart,Rota}.cs`, `Tests/{HatTests,KartTests}.cs`
Produces: `Hat.SureDakika(double km, TimeSpan saat)`, `Hat.HizmetteMi(TimeSpan)`, `Hat.SeferSaatleri()`,
`Kart.BinisUcreti(int sira)`, `Kart.RotaUcreti(int binis)`, `Kart.Yukle(decimal)`, `Kart.Ode(decimal)`, `YetersizBakiyeException`.
- [ ] Testler: gece yarısını aşan hizmet saati, otobüs yoğun saatte yavaş, metro değil; tarife değerleri; eksiye düşmeme; ≤0 yükleme reddi
- [ ] Uygula, testler geçsin, commit

### Task 2: Ağ verisi ve rota motoru
Files: `Core/Veri/Gomulu/{duraklar,hatlar,yuruyus,kara,gol}.txt`, `Core/Veri/AgOkuyucu.cs`, `Core/Rota/{UlasimAgi,IRotaStratejisi,RotaMotoru}.cs`, testler
Produces: `UlasimAgi.DurakBul(string)`, `RotaMotoru.Bul(Durak, Durak, IRotaStratejisi, TimeSpan) : Rota` (yoksa `null`).
- [ ] Testler: direkt hat, aktarma, yürüme aktarması, gece `null`, az aktarma ≤ hızlı aktarma, bütün durak çiftleri bağlı, komşu durak mesafeleri makul
- [ ] Uygula, testler geçsin, commit

### Task 3: SQLite ve giriş
Files: `Core/Veri/{Veritabani,KullaniciDeposu,KartDeposu,AgDeposu}.cs`, testler
- [ ] Testler: ilk açılış tohumlar ve ikinci açılış tekrarlamaz; doğru/yanlış şifre; ödeme atomik; yetersiz bakiye hiçbir şeyi değiştirmez
- [ ] Uygula, testler geçsin, commit

### Task 4: AI asistan
Files: `Core/Asistan/{GeminiIstemcisi,AsistanAraclari}.cs`, testler (sahte `HttpMessageHandler`)
- [ ] Testler: araç çağrısı rota motorundan cevap alır; 403 ve ağ hatası anlaşılır mesaj verir; anahtar URL'ye yazılmaz
- [ ] Uygula, testler geçsin, commit

### Task 5: Arayüz
Files: `App/{Program,FrmGiris,FrmAna}.cs`, `App/Sayfalar/*.cs`; eski formlar silinir; `IstanbulMapProjesi.sln`, `setup.iss`, `*.bat`, `README*`
- [ ] net48 derlemesi 0 hata
- [ ] Wine'da (net8.0-windows test derlemesi) her sayfayı aç, ekran görüntüsüyle kontrol et, düzelt
- [ ] README ve sunum notları, commit

### Task 6: Son inceleme
- [ ] Bütün dalı gözden geçir, düzelt, bütün testler, push
