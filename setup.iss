[Setup]
AppId=Brightstep
AppName=Brightstep
AppVersion=0.6.3
SetupIconFile=desktop\brightstep.ico
AppPublisher=Brightstep
AppPublisherURL=https://tamarin08.github.io/Brightstep/
DefaultDirName={localappdata}\Programs\Brightstep
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Brightstep.exe
OutputBaseFilename=Brightstep-Setup
Compression=lzma2
WizardStyle=modern
MinVersion=10.0
[Tasks]
Name: desktopicon; Description: "Create a desktop shortcut"; Flags: unchecked
[Files]
Source: Brightstep.exe.config; DestDir: "{app}"; Flags: ignoreversion
Source: Microsoft.Web.WebView2.Core.dll; DestDir: "{app}"; Flags: ignoreversion
Source: Microsoft.Web.WebView2.Wpf.dll; DestDir: "{app}"; Flags: ignoreversion
Source: WebView2Loader.dll; DestDir: "{app}"; Flags: ignoreversion
Source: build-webview\*.txt; DestDir: "{app}\WebView2"
Source: Brightstep.exe; DestDir: "{app}"; Flags: ignoreversion
Source: bright.exe; DestDir: "{app}"; Flags: ignoreversion
Source: AGENTS.md; DestDir: "{app}"
Source: course.schema.json; DestDir: "{app}"
Source: example.json; DestDir: "{app}"
Source: LICENSE; DestDir: "{app}"
Source: NOTICE; DestDir: "{app}"
Source: desktop\album\CREDITS.txt; DestDir: "{app}\album"
[Icons]
Name: "{userprograms}\Brightstep"; Filename: "{app}\Brightstep.exe"
Name: "{userdesktop}\Brightstep"; Filename: "{app}\Brightstep.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\Brightstep.exe"; Description: "Launch Brightstep"; Flags: nowait postinstall skipifsilent
