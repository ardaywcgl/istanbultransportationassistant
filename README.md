# 🚍 İstanbul Ulaşım Asistanı 2.0

İstanbul’da iki durak arasındaki en iyi rotayı bulan, haritada çizen ve ücretini hesaplayan masaüstü uygulaması.
C#, DevExpress WinForms ve SQLite ile yazıldı. Nesne Tabanlı Programlama dersi projesidir.

![Rota bulma ekranı](docs/gorseller/rota.png)

## Özellikler

- **Rota Bul:** 192 durak ve 21 hat üzerinde en hızlı ya da en az aktarmalı rota. Süre, adımlar ve ücret haritayla birlikte gösterilir.
- **Hatlar:** Her hattın durakları, aktarmaları ve sefer saatleri.
- **Kartım:** Tam ve öğrenci kart, bakiye yükleme, rota ücretini ödeme, işlem geçmişi.
- **İstatistik:** Ağın özeti ve kişisel harcama grafiği.
- **AI Asistan (isteğe bağlı):** Türkçe soruları, uygulamanın kendi rota motorunu kullanarak cevaplar.
- **PDF raporu:** Rota ve kart hesap özeti PDF olarak kaydedilir.
- Açık ve koyu tema. AI Asistan dışında her şey internetsiz çalışır.

## Çalıştırma

Gerekenler: Windows 10/11 ve “.NET masaüstü geliştirme” iş yükü kurulu Visual Studio 2022 (17.8 veya üstü).

1. `IstanbulUlasimAsistani.sln` dosyasını açın.
2. `IstanbulUlasim.App` projesini başlangıç projesi yapın.
3. F5’e basın. DevExpress dahil bütün paketler NuGet’ten kendiliğinden iner.

Veritabanı kurmak gerekmez; ilk açılışta `%LocalAppData%\IstanbulUlasim\ulasim.db` oluşur.
Hızlı giriş için **Demo hesabıyla gir** düğmesini kullanın (`demo` / `demo123`).

### DevExpress lisansı

Lisans anahtarı yoksa DevExpress deneme uyarısı gösterir ve kısa bir deneme süresi tanır. Sunumdan önce
[devexpress.com](https://www.devexpress.com) hesabınızdan lisans anahtarını indirip
[belgedeki](https://docs.devexpress.com/GeneralInformation/405494/trial-register/set-up-your-devexpress-license-key) yere koyun.

### AI Asistan

`GEMINI_API_KEY` ortam değişkenine bir Gemini API anahtarı yazıp uygulamayı yeniden başlatın.
Başka bir model için `GEMINI_MODEL` kullanılabilir. Anahtarı koda veya depoya yazmayın.

## Yapı

| Klasör | Görevi |
|---|---|
| `src/IstanbulUlasim.Core` | Alan sınıfları, rota motoru, SQLite erişimi, asistan. Arayüzden habersizdir. |
| `src/IstanbulUlasim.App` | DevExpress ekranları |
| `tests/IstanbulUlasim.Tests` | Birim testleri: `dotnet test tests/IstanbulUlasim.Tests` |

Yeni hat eklemek için `Core/Veri/Gomulu/hatlar.txt` dosyasına bir satır ekleyin ve `Veritabani.AgSurumu` değerini artırın.

Kurulum dosyası için `CreateSetup.bat` çalıştırılır (Inno Setup 6 gerekir).

Proje raporu: [docs/rapor](docs/rapor) · Sınıf diyagramı ve sunum akışı: [docs/SUNUM.md](docs/SUNUM.md)

## Veri hakkında

Durak konumları, süreler ve sefer aralıkları yaklaşıktır; bazı hatların yalnızca seçilmiş durakları vardır.
Ücretler Temmuz 2026 tarifesine göre girilmiş demo değerleridir. Gerçek yolculuk planlamak için kullanmayın.
Kıyı çizgisi [GSHHG](https://www.soest.hawaii.edu/pwessel/gshhg/) verisidir (Wessel ve Smith, LGPL).

## Geliştirici

Yasir Arda Ayvacıoğlu
