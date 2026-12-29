# Draws every image of the package into AnimationToggleExtension/Assets, replacing what is there.
# The drawing is defined once, below, so change it here rather than editing the PNG files.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore, WindowsBase

$assets = Join-Path $PSScriptRoot '..\AnimationToggleExtension\Assets'
New-Item -ItemType Directory -Force $assets | Out-Null
Get-ChildItem $assets -Filter *.png | Remove-Item

function New-Color([string]$hex) { [System.Windows.Media.ColorConverter]::ConvertFromString($hex) }

$white = [System.Windows.Media.Brushes]::White
$knob = [System.Windows.Media.SolidColorBrush]::new((New-Color '#E8364F'))
$background = [System.Windows.Media.LinearGradientBrush]::new((New-Color '#FF8A3D'), (New-Color '#E11D5B'), 45)
$trail = [System.Windows.Media.Pen]::new($white, 13)
$trail.StartLineCap = $trail.EndLineCap = 'Round'

# A switch in motion, on a 256 x 256 grid. The motion lines would blur at small sizes, so those
# get a larger switch instead.
function Add-Icon($context, [bool]$small) {
    $context.DrawRoundedRectangle($background, $null, [System.Windows.Rect]::new(8, 8, 240, 240), 56, 56)
    if ($small) {
        $context.DrawRoundedRectangle($white, $null, [System.Windows.Rect]::new(40, 76, 176, 104), 52, 52)
        $context.DrawEllipse($knob, $null, [System.Windows.Point]::new(164, 128), 34, 34)
        return
    }
    $context.DrawRoundedRectangle($white, $null, [System.Windows.Rect]::new(90, 87, 130, 82), 41, 41)
    $context.DrawEllipse($knob, $null, [System.Windows.Point]::new(179, 128), 27, 27)
    foreach ($line in @(50, 74, 101), @(36, 74, 128), @(50, 74, 155)) {
        $context.DrawLine($trail, [System.Windows.Point]::new($line[0], $line[2]), [System.Windows.Point]::new($line[1], $line[2]))
    }
}

# Writes a transparent image with the icon in the middle, at the given fraction of the height.
function Save-Image([string]$name, [int]$width, [int]$height, [double]$fraction) {
    $size = $height * $fraction
    $visual = [System.Windows.Media.DrawingVisual]::new()
    $context = $visual.RenderOpen()
    $context.PushTransform([System.Windows.Media.TranslateTransform]::new(($width - $size) / 2, ($height - $size) / 2))
    $context.PushTransform([System.Windows.Media.ScaleTransform]::new($size / 256, $size / 256))
    Add-Icon $context ($size -le 32)
    $context.Close()

    $bitmap = [System.Windows.Media.Imaging.RenderTargetBitmap]::new($width, $height, 96, 96, [System.Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [System.Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([System.Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $file = [IO.File]::Create((Join-Path $assets "$name.png"))
    try { $encoder.Save($file) } finally { $file.Dispose() }
}

# Shown by Command Palette, which reads the file directly and does not pick a scale.
Save-Image 'Icon' 256 256 1

foreach ($scale in 100, 200, 400) {
    $factor = $scale / 100
    Save-Image "Square44x44Logo.scale-$scale" (44 * $factor) (44 * $factor) 1
    Save-Image "StoreLogo.scale-$scale" (50 * $factor) (50 * $factor) 1
    Save-Image "SmallTile.scale-$scale" (71 * $factor) (71 * $factor) 0.66
    Save-Image "Square150x150Logo.scale-$scale" (150 * $factor) (150 * $factor) 0.5
    Save-Image "LargeTile.scale-$scale" (310 * $factor) (310 * $factor) 0.5
    Save-Image "Wide310x150Logo.scale-$scale" (310 * $factor) (150 * $factor) 0.5
    Save-Image "SplashScreen.scale-$scale" (620 * $factor) (300 * $factor) 0.5
}

# Taskbar, Start and search, without a plate behind the icon in either theme.
foreach ($size in 16, 24, 32, 48, 256) {
    foreach ($form in '', '_altform-unplated', '_altform-lightunplated') {
        Save-Image "Square44x44Logo.targetsize-$size$form" $size $size 1
    }
}

"$((Get-ChildItem $assets -Filter *.png).Count) images written to $((Resolve-Path $assets).Path)"
