$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $here 'AracKiralamaTasarim.exe'
$out = [IO.Path]::GetFullPath((Join-Path $here '..\..\01 - Görsel Tasarım.png'))
$hata = [IO.Path]::ChangeExtension($out, '.hata.txt')
if (Test-Path -LiteralPath $hata) { Remove-Item -LiteralPath $hata -Force }
$argLine = '--export "' + $out + '" --scale 2'
$p = Start-Process -FilePath $exe -ArgumentList $argLine -PassThru -Wait
if ($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $out)) {
    Write-Host "Görsel üretilemedi (çıkış kodu $($p.ExitCode))."
    if (Test-Path -LiteralPath $hata) { Get-Content -LiteralPath $hata -Encoding UTF8 }
    exit 1
}
Add-Type -AssemblyName System.Drawing
$img = [System.Drawing.Image]::FromFile($out)
$kb = [math]::Round((Get-Item -LiteralPath $out).Length / 1KB)
Write-Host "Görsel kaydedildi: $out ($($img.Width)x$($img.Height), $kb KB)"
$img.Dispose()