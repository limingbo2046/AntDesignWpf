param(
    [string]$SourceDir = "",
    [string]$OutputDir = "src/AntDesign.Wpf/Theme/Icons"
)

# 从 @ant-design/icons-svg 的 inline-svg 目录生成 WPF 可直接用的 PathGeometry 资源字典。
# 用法：
#   powershell -File tools/GenerateIcons.ps1 -SourceDir <解包后的 inline-svg 目录>
# 源：https://www.npmjs.com/package/@ant-design/icons-svg （MIT）

$ErrorActionPreference = "Stop"
if (-not $SourceDir) { throw "请通过 -SourceDir 指定 inline-svg 目录（包含 outlined / filled 两个子目录）" }

function Convert-Name([string]$fileBase, [string]$suffix) {
    $parts = $fileBase -split '-'
    $name = ""
    foreach ($p in $parts) {
        if ($p.Length -eq 0) { continue }
        $name += $p.Substring(0, 1).ToUpperInvariant() + $p.Substring(1)
    }
    return "AntIcon.$name$suffix"
}

function Convert-Transform([string]$raw) {
    # antd 的 SVG 里极少数图标把 path 包在 <g transform="translate(x y)"> 里（如 filled/twitch）。
    # 目前 antd 只出现 translate；其他变换暂不处理（返回空，保留原始图形）。
    $m = [regex]::Match($raw, '<(?:g|path)[^>]*transform="([^"]+)"')
    if (-not $m.Success) { return "" }
    $t = $m.Groups[1].Value.Trim()
    $tr = [regex]::Match($t, '^translate\(\s*([-0-9.]+)(?:[ ,]+([-0-9.]+))?\s*\)$')
    if (-not $tr.Success) { return "" }
    $x = [double]$tr.Groups[1].Value
    $y = if ($tr.Groups[2].Success) { [double]$tr.Groups[2].Value } else { 0 }
    return "1,0,0,1,$($x.ToString([System.Globalization.CultureInfo]::InvariantCulture)),$($y.ToString([System.Globalization.CultureInfo]::InvariantCulture))"
}

function Build-Dictionary([string]$styleDir, [string]$suffix, [string]$title) {
    $sb = [System.Text.StringBuilder]::new()
    [void]$sb.AppendLine('<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"')
    [void]$sb.AppendLine('                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">')
    [void]$sb.AppendLine("    <!-- 由 tools/GenerateIcons.ps1 生成，来源 @ant-design/icons-svg（MIT），不要手改 -->")
    [void]$sb.AppendLine("    <!-- $title -->")
    $files = Get-ChildItem $styleDir -Filter *.svg | Sort-Object Name
    foreach ($f in $files) {
        $raw = Get-Content $f.FullName -Raw -Encoding utf8
        $figures = @()
        foreach ($m in [regex]::Matches($raw, '<path[^>]*\sd="([^"]+)"')) {
            $figures += $m.Groups[1].Value.Trim()
        }
        if ($figures.Count -eq 0) { continue }
        $fillRule = if ($raw -match 'fill-rule="evenodd"') { "EvenOdd" } else { "NonZero" }
        $d = ($figures -join " ") -replace '&', '&amp;' -replace '<', '&lt;'
        $key = Convert-Name $f.BaseName $suffix
        $matrix = Convert-Transform $raw
        if ($matrix) {
            [void]$sb.AppendLine("    <PathGeometry x:Key=`"$key`" FillRule=`"$fillRule`" Figures=`"$d`">")
            [void]$sb.AppendLine("        <PathGeometry.Transform><MatrixTransform Matrix=`"$matrix`" /></PathGeometry.Transform>")
            [void]$sb.AppendLine('    </PathGeometry>')
        }
        else {
            [void]$sb.AppendLine("    <PathGeometry x:Key=`"$key`" FillRule=`"$fillRule`" Figures=`"$d`" />")
        }
    }
    [void]$sb.AppendLine('</ResourceDictionary>')
    return $sb.ToString()
}

function Build-TwoTone([string]$styleDir) {
    $sb = [System.Text.StringBuilder]::new()
    [void]$sb.AppendLine('<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"')
    [void]$sb.AppendLine('                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">')
    [void]$sb.AppendLine("    <!-- 由 tools/GenerateIcons.ps1 生成，来源 @ant-design/icons-svg（MIT），不要手改 -->")
    [void]$sb.AppendLine("    <!-- antd TwoTone 图标：主色层 .Primary（原 fill=#333），副色层 .Secondary（原 fill=#E6E6E6） -->")
    $files = Get-ChildItem $styleDir -Filter *.svg | Sort-Object Name
    foreach ($f in $files) {
        $raw = Get-Content $f.FullName -Raw -Encoding utf8
        $primary = @()
        $secondary = @()
        $rule = if ($raw -match 'fill-rule="evenodd"') { "EvenOdd" } else { "NonZero" }
        foreach ($m in [regex]::Matches($raw, '<path[^>]*>')) {
            $tag = $m.Value
            $d = [regex]::Match($tag, '\sd="([^"]+)"')
            if (-not $d.Success) { continue }
            $fill = [regex]::Match($tag, 'fill="([^"]+)"')
            $fig = $d.Groups[1].Value.Trim()
            if ($fill.Success -and $fill.Groups[1].Value -eq '#E6E6E6') { $secondary += $fig } else { $primary += $fig }
        }
        if ($primary.Count -eq 0 -and $secondary.Count -eq 0) { continue }
        $key = Convert-Name $f.BaseName "TwoTone"
        if ($primary.Count -gt 0) {
            $d = ($primary -join " ") -replace '&', '&amp;' -replace '<', '&lt;'
            [void]$sb.AppendLine("    <PathGeometry x:Key=`"$key.Primary`" FillRule=`"$rule`" Figures=`"$d`" />")
        }
        if ($secondary.Count -gt 0) {
            $d = ($secondary -join " ") -replace '&', '&amp;' -replace '<', '&lt;'
            [void]$sb.AppendLine("    <PathGeometry x:Key=`"$key.Secondary`" FillRule=`"$rule`" Figures=`"$d`" />")
        }
    }
    [void]$sb.AppendLine('</ResourceDictionary>')
    return $sb.ToString()
}
New-Item -ItemType Directory -Force $OutputDir | Out-Null
$outlined = Build-Dictionary (Join-Path $SourceDir "outlined") "Outlined" "antd Outlined 图标"
$filled = Build-Dictionary (Join-Path $SourceDir "filled") "Filled" "antd Filled 图标"
$twotone = Build-TwoTone (Join-Path $SourceDir "twotone")
Set-Content (Join-Path $OutputDir "AntIcons.Outlined.xaml") $outlined -Encoding utf8
Set-Content (Join-Path $OutputDir "AntIcons.Filled.xaml") $filled -Encoding utf8
Set-Content (Join-Path $OutputDir "AntIcons.TwoTone.xaml") $twotone -Encoding utf8
"outlined: $([regex]::Matches($outlined,'PathGeometry x:Key').Count) 个"
"filled:   $([regex]::Matches($filled,'PathGeometry x:Key').Count) 个"
    "twotone:  $([regex]::Matches($twotone,'TwoTone\.Primary').Count) 个图标 / $([regex]::Matches($twotone,'PathGeometry x:Key').Count) 条几何"
