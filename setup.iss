; Inno Setup Script for IstanbulMapProjesi
; Bu scripti derlemek için Inno Setup Compiler gereklidir
; İndirme: https://jrsoftware.org/isdl.php

#define MyAppName "İstanbul Ulaşım Asistanı"
#define MyAppVersion "1.0"
#define MyAppPublisher "İstanbulMapProjesi"
#define MyAppExeName "IstanbulMapProjesi.exe"

[Setup]
; Uygulama bilgileri
AppId={{59DBD2A3-310A-4212-8A8D-29E6C98C988B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
LicenseFile=
OutputDir=Setup
OutputBaseFilename=IstanbulUlasimAsistani_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1

[Files]
; Ana uygulama dosyası
Source: "bin\Release\IstanbulMapProjesi.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\IstanbulMapProjesi.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\IstanbulMapProjesi.pdb"; DestDir: "{app}"; Flags: ignoreversion

; DLL dosyaları
Source: "bin\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\*.xml"; DestDir: "{app}"; Flags: ignoreversion

; Kaynak dosyalar
Source: "istanbul.jpg"; DestDir: "{app}"; Flags: ignoreversion
Source: "Resources\istanbul.jpg"; DestDir: "{app}\Resources"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
begin
  // .NET Framework 4.8 kontrolü
  if not IsDotNetInstalled(net48, 0) then
  begin
    MsgBox('Bu uygulama .NET Framework 4.8 gerektirir.' + #13#10 +
           'Lütfen önce .NET Framework 4.8''i yükleyin.', mbError, MB_OK);
    Result := False;
  end
  else
    Result := True;
end;


