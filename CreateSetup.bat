@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo [1/2] Release derlemesi yapiliyor...
dotnet build src\IstanbulUlasim.App -c Release
if errorlevel 1 (echo HATA: Derleme basarisiz. & pause & exit /b 1)

set "INNO=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%INNO%" set "INNO=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%INNO%" (
  echo Inno Setup bulunamadi: https://jrsoftware.org/isdl.php
  echo Kurulumsuz calistirmak icin: src\IstanbulUlasim.App\bin\Release\net48\IstanbulUlasimAsistani.exe
  pause
  exit /b 0
)
echo [2/2] Kurulum dosyasi olusturuluyor...
"%INNO%" setup.iss
pause
