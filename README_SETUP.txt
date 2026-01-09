========================================
İSTANBUL ULAŞIM ASİSTANI - KURULUM KILAVUZU
========================================

KURULUM SEÇENEKLERİ:
====================

1. PROFESYONEL SETUP (ÖNERİLEN):
   ------------------------------
   - Inno Setup Compiler yükleyin: https://jrsoftware.org/isdl.php
   - CreateSetup.bat dosyasını çalıştırın
   - Setup klasöründe setup.exe oluşacak

2. BASIT KURULUM:
   ---------------
   - BasitKurulum.bat dosyasını YÖNETİCİ OLARAK çalıştırın
   - Dosyalar Program Files'a kopyalanacak
   - Masaüstünde kısayol oluşturulacak

3. MANUEL KURULUM:
   ----------------
   - bin\Release klasöründeki tüm dosyaları bir klasöre kopyalayın
   - IstanbulMapProjesi.exe'yi çalıştırın

GEREKSİNİMLER:
==============
- Windows 7 veya üzeri
- .NET Framework 4.8 (otomatik kontrol edilir)

NOTLAR:
=======
- Release modunda derleme yapmak için: 
  Visual Studio > Build > Configuration Manager > Release seçin
- Tüm bağımlılıklar (DLL'ler) bin\Release klasöründe olmalıdır

SORUN GİDERME:
==============
- "DLL bulunamadı" hatası: Tüm DLL dosyalarının exe ile aynı klasörde olduğundan emin olun
- ".NET Framework" hatası: .NET Framework 4.8 yükleyin
- DevExpress hataları: DevExpress lisansını kontrol edin

========================================


