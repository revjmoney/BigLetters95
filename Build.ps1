param([string]$OutExe = "$PSScriptRoot\BigLetters95SP2.exe", [switch]$Test)
$ErrorActionPreference = 'Stop'
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$ico = "$PSScriptRoot\assets\caps95.ico"
if (-not (Test-Path $ico)) { & "$PSScriptRoot\assets\make_icon.ps1" -icoPath $ico }
$src = @(Get-ChildItem "$PSScriptRoot\src" -Recurse -Filter *.cs | ForEach-Object { $_.FullName })
$opt = @('/nologo', '/warn:4', '/optimize+', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll', "/r:$fw\WPF\System.Speech.dll", "/out:$OutExe")
$opt += "/resource:$ico,icon.ico"
if ($Test) { $opt += '/target:exe', '/main:Tests'; $src += "$PSScriptRoot\tests\Tests.cs" }
else { $opt += '/target:winexe', '/main:Program', "/win32icon:$ico" }
& "$fw\csc.exe" $opt $src
if ($LASTEXITCODE -ne 0) { throw "csc failed ($LASTEXITCODE)" }
"Built $OutExe"
