Add-Type -AssemblyName System.Drawing
foreach ($n in @('100','150','200')) {
    $src = [System.Drawing.Image]::FromFile((Resolve-Path "probe$n.png"))
    $crop = New-Object System.Drawing.Bitmap(1076, 310)
    $g = [System.Drawing.Graphics]::FromImage($crop)
    $g.DrawImage($src, (New-Object System.Drawing.Rectangle(0,0,1076,310)), (New-Object System.Drawing.Rectangle(12,480,1076,310)), [System.Drawing.GraphicsUnit]::Pixel)
    $crop.Save("crop$n.png")
    $g.Dispose(); $crop.Dispose(); $src.Dispose()
}
Write-Output "done"
