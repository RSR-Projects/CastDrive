# Render the upstream Android adaptive icon without redrawing its geometry.
Add-Type -AssemblyName PresentationCore, WindowsBase
$repo = Split-Path $PSScriptRoot -Parent
$assetDir = Join-Path $repo 'desktop-client/Assets'
New-Item -ItemType Directory -Force $assetDir | Out-Null
$visual = [System.Windows.Media.DrawingVisual]::new()
$context = $visual.RenderOpen()
$context.PushTransform([System.Windows.Media.ScaleTransform]::new(256.0 / 108, 256.0 / 108))
foreach ($layer in @('ic_launcher_background.xml', 'ic_launcher_foreground.xml')) {
    [xml]$xml = Get-Content -LiteralPath (Join-Path $repo "app/src/main/res/drawable/$layer") -Raw
    foreach ($path in $xml.vector.path) {
        $geometry = [System.Windows.Media.Geometry]::Parse($path.GetAttribute('pathData', 'http://schemas.android.com/apk/res/android'))
        $brush = $null
        $gradient = $path.SelectSingleNode('.//*[local-name()="gradient"]')
        if ($gradient) {
            $brush = [System.Windows.Media.LinearGradientBrush]::new()
            $brush.StartPoint = [System.Windows.Point]::new(0, 0)
            $brush.EndPoint = [System.Windows.Point]::new(1, 1)
            foreach ($stop in $gradient.item) {
                $color = [System.Windows.Media.ColorConverter]::ConvertFromString($stop.GetAttribute('color', 'http://schemas.android.com/apk/res/android'))
                $offset = [double]::Parse($stop.GetAttribute('offset', 'http://schemas.android.com/apk/res/android'), [Globalization.CultureInfo]::InvariantCulture)
                $brush.GradientStops.Add([System.Windows.Media.GradientStop]::new($color, $offset))
            }
        } else {
            $fill = $path.GetAttribute('fillColor', 'http://schemas.android.com/apk/res/android')
            if ($fill) { $brush = [System.Windows.Media.BrushConverter]::new().ConvertFromString($fill) }
        }
        $pen = $null
        $stroke = $path.GetAttribute('strokeColor', 'http://schemas.android.com/apk/res/android')
        if ($stroke) {
            $width = [double]::Parse($path.GetAttribute('strokeWidth', 'http://schemas.android.com/apk/res/android'), [Globalization.CultureInfo]::InvariantCulture)
            $pen = [System.Windows.Media.Pen]::new([System.Windows.Media.BrushConverter]::new().ConvertFromString($stroke), $width)
            if ($path.GetAttribute('strokeLineCap', 'http://schemas.android.com/apk/res/android') -eq 'round') {
                $pen.StartLineCap = $pen.EndLineCap = [System.Windows.Media.PenLineCap]::Round
            }
        }
        $context.DrawGeometry($brush, $pen, $geometry)
    }
}
$context.Pop()
$context.Close()
$bitmap = [System.Windows.Media.Imaging.RenderTargetBitmap]::new(256, 256, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
$bitmap.Render($visual)
$encoder = [System.Windows.Media.Imaging.PngBitmapEncoder]::new()
$encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
$stream = [IO.File]::Create((Join-Path $assetDir 'CastDrive.png'))
try { $encoder.Save($stream) } finally { $stream.Dispose() }
Write-Output 'Rendered Android adaptive icon to desktop-client/Assets/CastDrive.png'
