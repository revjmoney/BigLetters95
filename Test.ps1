# Fake keyboard, sound and clipboard, windows off-screen. -Shots folder: save pictures of every window instead.
param([string]$Shots)
$exe = Join-Path $env:TEMP "BigLetters95_tests_$PID.exe"
& "$PSScriptRoot\Build.ps1" -Test -OutExe $exe
if ($Shots) { & $exe /shots $Shots } else { & $exe }
$code = $LASTEXITCODE
Remove-Item $exe
exit $code
