#define AppName "番茄钟"
#define AppVersion "1.0.0"
#define AppPublisher "PomodoroGlobal"
#define AppExeName "PomodoroGlobal.exe"

[Setup]
AppId={{BE8312CF-C71C-450B-96E8-0290F6271868}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\PomodoroGlobal
DefaultGroupName=番茄钟
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=PomodoroGlobal-Setup-v{#AppVersion}
SetupIconFile=..\Pomodoro.ico
UninstallDisplayIcon={app}\{#AppExeName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
MinVersion=10.0
LanguageDetectionMethod=uilanguage

[Languages]
Name: "chinesetrad"; MessagesFile: "ChineseTraditional.isl"
Name: "chinesesimp"; MessagesFile: "ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\PomodoroGlobal.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dist\使用說明.txt"; DestDir: "{app}"; Flags: ignoreversion isreadme
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[Icons]
Name: "{group}\番茄钟"; Filename: "{app}\{#AppExeName}"
Name: "{group}\使用說明"; Filename: "{app}\使用說明.txt"
Name: "{group}\解除安裝 番茄钟"; Filename: "{uninstallexe}"
Name: "{autodesktop}\番茄钟"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,番茄钟}"; Flags: nowait postinstall skipifsilent
