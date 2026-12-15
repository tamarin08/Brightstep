# Regenerate native icon containers from the original Brightstep vector on Windows.
using namespace System.Windows.Media
using namespace System.Windows.Media.Imaging
using namespace System.Windows
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
Add-Type -AssemblyName PresentationCore
$runner = [Geometry]::Parse(([xml](Get-Content desktop/brightstep.svg -Raw)).svg.path.d)
function Render-Runner([int]$size, [bool]$mac) {
    $px = [Math]::Max(512,$size)
    $visual = [DrawingVisual]::new()
    $draw = $visual.RenderOpen()
    $draw.PushTransform([ScaleTransform]::new($px/512,$px/512))
    if ($mac) { $draw.PushTransform([ScaleTransform]::new(.81,.81,256,256)) }
    $shape = [RectangleGeometry]::new([Rect]::new(4,4,504,504),105,105)
    $draw.DrawGeometry([Brushes]::White,[Pen]::new([Brushes]::LightGray,5),$shape)
    $draw.PushClip($shape)
    $colors = '#D40074','#F26522','#8CBF26','#00AEEF','#7B2E9E'
    for ($i=0;$i -lt 5;$i++) {
        $brush = [SolidColorBrush]::new([ColorConverter]::ConvertFromString($colors[$i]))
        $draw.DrawRectangle($brush,$null,[Rect]::new((4+101*$i),4,102,48))
    }
    $draw.Pop()
    $magenta = [SolidColorBrush]::new([ColorConverter]::ConvertFromString('#D40074'))
    $draw.PushTransform([TranslateTransform]::new(57,60))
    if ($size -le 32) {
        $draw.PushTransform([ScaleTransform]::new(1.02,1.02,199,216))
        $stroke = [Pen]::new($magenta,8)
        $stroke.LineJoin = [PenLineJoin]::Round
    } else { $stroke = $null }
    $draw.DrawGeometry($magenta,$stroke,$runner)
    $draw.Close()
    $bmp = [RenderTargetBitmap]::new($px,$px,96,96,[PixelFormats]::Pbgra32)
    $bmp.Render($visual)
    $image = [TransformedBitmap]::new($bmp,[ScaleTransform]::new($size/$px,$size/$px))
    $encoder = [PngBitmapEncoder]::new()
    $encoder.Frames.Add([BitmapFrame]::Create($image))
    $stream = [IO.MemoryStream]::new()
    $encoder.Save($stream)
    return ,$stream.ToArray()
}
$ico = [IO.BinaryWriter]::new([IO.File]::Create("$PWD/desktop/brightstep.ico"))
$sizes = 16,20,24,32,40,48,64,96,128,256
$ico.Write([int]65536)
$ico.Write([uint16]$sizes.Count)
$offset = 6+16*$sizes.Count
$frames = foreach ($size in $sizes) {
    $data = Render-Runner $size $false
    $ico.Write([int](($size%256)*257))
    $ico.Write([uint16]1)
    $ico.Write([uint16]32)
    $ico.Write($data.Length)
    $ico.Write($offset)
    $offset += $data.Length
    ,$data
}
foreach ($frame in $frames) { $ico.Write($frame) }
$ico.Dispose()
[IO.File]::WriteAllBytes("$PWD/desktop/brightstep.png",(Render-Runner 512 $false))
$mac = [IO.BinaryWriter]::new([IO.File]::Create("$PWD/desktop/brightstep.icns"))
$mac.Write([Text.Encoding]::ASCII.GetBytes('icns'))
$mac.Write(0)
foreach ($entry in ([ordered]@{icp4=16;icp5=32;icp6=64;ic07=128;ic08=256;ic09=512;ic10=1024;ic11=32;ic12=64;ic13=256;ic14=512}).GetEnumerator()) {
    $data = Render-Runner $entry.Value $true
    $mac.Write([Text.Encoding]::ASCII.GetBytes($entry.Key))
    $mac.Write([Net.IPAddress]::HostToNetworkOrder([int]($data.Length+8)))
    $mac.Write($data)
}
$mac.BaseStream.Position = 4
$mac.Write([Net.IPAddress]::HostToNetworkOrder([int]$mac.BaseStream.Length))
$mac.Dispose()
