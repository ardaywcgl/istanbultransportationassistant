@echo off
chcp 65001 >nul
echo ========================================
echo İstanbul Ulaşım Asistanı - Setup Oluşturucu
echo ========================================
echo.

REM Release modunda derle
echo [1/3] Proje Release modunda derleniyor...
msbuild IstanbulMapProjesi.sln /p:Configuration=Release /p:Platform="Any CPU" /t:Rebuild
if %errorlevel% neq 0 (
    echo HATA: Proje derlenemedi!
    pause
    exit /b 1
)

echo.
echo [2/3] Release derlemesi tamamlandı.
echo.

REM Inno Setup kontrolü
set INNO_PATH="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if not exist %INNO_PATH% (
    set INNO_PATH="C:\Program Files\Inno Setup 6\ISCC.exe"
)

if exist %INNO_PATH% (
    echo [3/3] Inno Setup ile installer oluşturuluyor...
    %INNO_PATH% setup.iss
    if %errorlevel% equ 0 (
        echo.
        echo ========================================
        echo Setup.exe başarıyla oluşturuldu!
        echo Konum: Setup\IstanbulUlasimAsistani_Setup.exe
        echo ========================================
    ) else (
        echo HATA: Inno Setup derlemesi başarısız!
    )
) else (
    echo.
    echo UYARI: Inno Setup Compiler bulunamadı!
    echo.
    echo İki seçeneğiniz var:
    echo 1. Inno Setup'ı yükleyin: https://jrsoftware.org/isdl.php
    echo 2. Manuel olarak bin\Release klasöründeki dosyaları kopyalayın
    echo.
    echo Release dosyaları hazır: bin\Release\
    echo.
)

pause


