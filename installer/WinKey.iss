; WinKey – Inno Setup installer script
;
; Bygg: "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" /DAppVersion=1.1.0 /DSourceDir=..\publish installer\WinKey.iss

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\publish"
#endif

#define AppName "WinKey"
#define AppExe "WinKey.exe"

[Setup]
AppId={{B3E7A2C4-5D19-4F6B-8E2A-9C4D1F7E6A35}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=Rolf Torgersen
AppPublisherURL=https://rolfit.se/program/winkey/
AppSupportURL=https://rolfit.se/program/winkey/
AppUpdatesURL=https://rolfit.se/program/winkey/
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; Installera för aktuell användare utan administratörsbehörighet, eller för alla (valbart).
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\release
OutputBaseFilename=WinKey-Setup-{#AppVersion}
SetupIconFile=icon.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; Stäng WinKey (även i systemfältet) innan installation/avinstallation
AppMutex=RolfIT.WinKey.SingleInstance
CloseApplications=yes
MinVersion=10.0.17763

[Languages]
#if FileExists(AddBackslash(CompilerPath) + "Languages\Swedish.isl")
Name: "sv"; MessagesFile: "compiler:Languages\Swedish.isl"; LicenseFile: "license_sv.txt"
#else
Name: "sv"; MessagesFile: "compiler:Default.isl"; LicenseFile: "license_sv.txt"
#endif

[Tasks]
Name: "startup"; Description: "Starta WinKey med Windows (dolt i systemfältet, Win+Shift+K tar fram det)"; GroupDescription: "Vad vill du att installationen ska göra?"
Name: "desktopicon"; Description: "Skapa en genväg på skrivbordet"; GroupDescription: "Vad vill du att installationen ska göra?"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
; Samma värde som WinKey själv använder (Inställningar & om → Starta WinKey med Windows).
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "WinKey"; ValueData: """{app}\{#AppExe}"" --tray"; Tasks: startup; Flags: uninsdeletevalue
; Om autostart slogs på inifrån programmet ska den också bort vid avinstallation.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "WinKey"; Flags: uninsdeletevalue dontcreatekey; Tasks: not startup

[Run]
Filename: "{app}\{#AppExe}"; Description: "Starta WinKey"; Flags: nowait postinstall skipifsilent
