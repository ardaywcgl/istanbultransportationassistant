
# 🚍 İstanbul Ulaşım Asistanı

İstanbul için geliştirilmiş masaüstü tabanlı bir ulaşım asistanıdır.  
DevExpress ve MySQL kullanılarak geliştirilmiştir.

## ✨ Özellikler

- 🚌 **Hat & Durak Listeleme**
- ⏱️ **Sefer Saatleri Görüntüleme**
- 🔎 **Nereden – Nereye Rota Bulma**
  - Direkt ortak hat analizi
- 💳 **İstanbulkart (Cüzdan) Simülasyonu**
  - Bakiye görüntüleme
  - Harcama / Yükleme işlemleri
  - İşlem geçmişi
- 🔐 **Kullanıcı Girişi**
  - SHA256 + Salt ile şifreleme

## 🛠️ Kullanılan Teknolojiler

- C# (WinForms)
- DevExpress UI
- MySQL
- ADO.NET

## 🗄️ Veritabanı

Veritabanı scripti:
İçerikler:
- RouteConnections (Hat – Durak)
- TripSchedules (Sefer Saatleri)
- UserCards (İstanbulkart)
- TransactionHistory (İşlemler)
- Users (Login)

## ▶️ Kurulum

1. MySQL’de `IstanbulTransportDB.sql` çalıştır
2. Bağlantı bilgisini `ISTANBUL_DB_CONNECTION` ortam değişkeniyle verin (örnek: `Server=localhost;Database=IstanbulTransportDB;Uid=root;Pwd=...;Charset=utf8mb4;`)
3. Yapay zekâ asistanı için `GEMINI_API_KEY` ortam değişkenini tanımlayın (isteğe bağlı)
4. Projeyi Visual Studio ile aç
5. Çalıştır 🚀

**Demo Login**

## 📌 Notlar

- Proje eğitim ve demo amaçlıdır.
- Gerçek zamanlı İETT/Metro API entegrasyonu ileride eklenebilir.

## 👨‍💻 Geliştirici

Yasir Arda Ayvacıoğlu

