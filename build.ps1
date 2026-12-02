$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw 'csc.exe (.NET Framework 4.8) not found'
}

& $csc /nologo /target:winexe `
    /out:"$root\PomodoroGlobal.exe" `
    /win32icon:"$root\Pomodoro.ico" `
    /reference:System.Windows.Forms.dll `
    /reference:System.Drawing.dll `
    /reference:System.Core.dll `
    "$root\Program.cs" `
    "$root\PomodoroEngine.cs" `
    "$root\SettingsStore.cs" `
    "$root\Localization.cs" `
    "$root\Chime.cs" `
    "$root\PomodoroUI.cs" `
    "$root\AssemblyInfo.cs"

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}
Write-Host "Built $root\PomodoroGlobal.exe"
