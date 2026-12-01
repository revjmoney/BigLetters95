param([Parameter(Mandatory=$true)][string]$icoPath)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
$size = 32
$bmp = New-Object System.Drawing.Bitmap($size, $size)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$g.Clear([System.Drawing.Color]::Transparent)

$winGray  = [System.Drawing.Color]::FromArgb(255, 192, 192, 192)
$winLight = [System.Drawing.Color]::FromArgb(255, 255, 255, 255)
$winDark  = [System.Drawing.Color]::FromArgb(255, 128, 128, 128)
$winBlack = [System.Drawing.Color]::FromArgb(255, 0, 0, 0)
$ledRed   = [System.Drawing.Color]::FromArgb(255, 255, 0, 0)
$ledGlow  = [System.Drawing.Color]::FromArgb(255, 255, 180, 180)

$bGray  = New-Object System.Drawing.SolidBrush($winGray)
$bLight = New-Object System.Drawing.SolidBrush($winLight)
$bDark  = New-Object System.Drawing.SolidBrush($winDark)
$bBlack = New-Object System.Drawing.SolidBrush($winBlack)
$bRed   = New-Object System.Drawing.SolidBrush($ledRed)
$bGlow  = New-Object System.Drawing.SolidBrush($ledGlow)

# Beveled 3D keycap
$g.FillRectangle($bBlack, 1, 1, 30, 30)
$g.FillRectangle($bLight, 2, 2, 28, 28)
$g.FillRectangle($bDark,  4, 4, 26, 26)
$g.FillRectangle($bGray,  4, 4, 24, 24)

# Glowing red Caps Lock indicator LED
$g.FillRectangle($bBlack, 21, 5, 6, 4)
$g.FillRectangle($bRed,   22, 6, 4, 2)
$g.FillRectangle($bGlow,  22, 6, 1, 1)

# Pixel-art bold "A"
$pixels = @(
    @(13,9), @(14,9), @(15,9), @(16,9),
    @(12,10), @(13,10), @(16,10), @(17,10),
    @(11,11), @(12,11), @(17,11), @(18,11),
    @(11,12), @(12,12), @(17,12), @(18,12),
    @(10,13), @(11,13), @(18,13), @(19,13),
    @(10,14), @(11,14), @(12,14), @(13,14), @(14,14), @(15,14), @(16,14), @(17,14), @(18,14), @(19,14),
    @(10,15), @(11,15), @(12,15), @(13,15), @(14,15), @(15,15), @(16,15), @(17,15), @(18,15), @(19,15),
    @(10,16), @(11,16), @(18,16), @(19,16),
    @(10,17), @(11,17), @(18,17), @(19,17),
    @(10,18), @(11,18), @(18,18), @(19,18),
    @(10,19), @(11,19), @(18,19), @(19,19)
)
foreach ($p in $pixels) { $bmp.SetPixel($p[0], $p[1], $winBlack) }

$pngStream = New-Object System.IO.MemoryStream
$bmp.Save($pngStream, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $pngStream.ToArray()

$fs = New-Object System.IO.FileStream($icoPath, [System.IO.FileMode]::Create)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]1)
$bw.Write([byte]32); $bw.Write([byte]32); $bw.Write([byte]0); $bw.Write([byte]0)
$bw.Write([uint16]1); $bw.Write([uint16]32)
$bw.Write([uint32]$pngBytes.Length); $bw.Write([uint32]22)
$bw.Write($pngBytes)
$bw.Close(); $fs.Close(); $g.Dispose(); $bmp.Dispose()

