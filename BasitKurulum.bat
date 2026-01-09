@echo off
chcp 65001 >nul
setlocal enabledelayedexpansion

echo ========================================
echo İstanbul Ulaşım Asistanı - Basit Kurulum
echo ========================================
echo.

REM Kurulum dizini
set INSTALL_DIR=%ProgramFiles%\İstanbulUlasimAsistani

echo Kurulum dizini: %INSTALL_DIR%
echo.

REM Klasör oluştur
if not exist "%INSTALL_DIR%" (
    echo Klasör oluşturuluyor...
    mkdir "%INSTALL_DIR%"
    mkdir "%INSTALL_DIR%\Resources"
)

REM Dosyaları kopyala
echo Dosyalar kopyalanıyor...
xcopy /Y /I "bin\Release\*.*" "%INSTALL_DIR%\" >nul
if exist "istanbul.jpg" copy /Y "istanbul.jpg" "%INSTALL_DIR%\" >nul
if exist "Resources\istanbul.jpg" copy /Y "Resources\istanbul.jpg" "%INSTALL_DIR%\Resources\" >nul

REM Masaüstü kısayolu oluştur
echo Masaüstü kısayolu oluşturuluyor...
set DESKTOP=%USERPROFILE%\Desktop
set SHORTCUT=%DESKTOP%\İstanbul Ulaşım Asistanı.lnk

REM PowerShell ile kısayol oluştur
powershell -Command "$WshShell = New-Object -ComObject WScript.Shell; $Shortcut = $WshShell.CreateShortcut('%SHORTCUT%'); $Shortcut.TargetPath = '%INSTALL_DIR%\IstanbulMapProjesi.exe'; $Shortcut.WorkingDirectory = '%INSTALL_DIR%'; $Shortcut.Save()"

echo.
echo ========================================
echo Kurulum tamamlandı!
echo ========================================
echo.
echo Uygulama şu konuma kuruldu: %INSTALL_DIR%
echo Masaüstünde kısayol oluşturuldu.
echo.
pause


