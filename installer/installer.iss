; v2rayN (v2 Tun UI) - full offline installer
; Compile with Inno Setup 7 (ISCC.exe). Personal config/database/log files
; are intentionally excluded from the payload; the installed app stores its
; data in %LOCALAPPDATA%\v2rayN via the NotStoreConfigHere.txt marker.

#define MyAppName "v2rayN (v2 Tun UI)"
#define MyAppVersion "7.25.4"
#define MyAppPublisher "v2rayN (v2 Tun UI)"
#define MyAppExeName "v2rayN.exe"
#define MyAppDirName "v2rayN-v2Tun"

#ifdef TestBuild
  #define MyAppId "{{A2AF62CC-8439-4140-9910-19F1924AA8EF}-TEST}"
  #define MyPrivileges "lowest"
  #define MyOutputBase "v2rayN-v2Tun-Setup-7.25.4-TEST"
#else
  #define MyAppId "{{A2AF62CC-8439-4140-9910-19F1924AA8EF}"
  #define MyPrivileges "admin"
  #define MyOutputBase "v2rayN-v2Tun-Setup-7.25.4"
#endif

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
VersionInfoVersion=7.25.4.0
VersionInfoProductVersion={#MyAppVersion}
VersionInfoProductName={#MyAppName}
VersionInfoDescription={#MyAppName} Setup
VersionInfoTextVersion={#MyAppVersion}
DefaultDirName={autopf}\{#MyAppDirName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
AllowNoIcons=yes
PrivilegesRequired={#MyPrivileges}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=.
OutputBaseFilename={#MyOutputBase}
SetupIconFile=v2rayN.ico
LicenseFile=LICENSE.txt
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes
CloseApplications=yes
RestartApplications=no
UsePreviousAppDir=yes
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName} {#MyAppVersion}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce

[Files]
Source: "payload\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent runasoriginaluser
