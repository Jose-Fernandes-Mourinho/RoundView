param([switch]$Install)
$ErrorActionPreference='Stop'
if($PSVersionTable.PSEdition -ne 'Desktop'){throw 'Usa Windows PowerShell 5.1'}
Set-Location $PSScriptRoot
$v=(Get-Content VERSION -Raw).Trim()
if($v -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}$'){throw 'Versao invalida'}
$csc=Join-Path ([Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory()) 'csc.exe'
$psdll=[System.Management.Automation.PSObject].Assembly.Location
New-Item -ItemType Directory -Force -Path bin,dist | Out-Null
Set-Content bin\Version.cs ('[assembly:System.Reflection.AssemblyInformationalVersion("'+$v+'")]') -Encoding ASCII
Add-Type -AssemblyName System.Drawing
$bmp=[Drawing.Bitmap]::new(256,256)
$g=[Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode='AntiAlias'
$g.Clear([Drawing.Color]::FromArgb(9,19,32))
function Draw-Emblem($color,$coords){
 $b=[Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($color))
 $pts=for($i=0;$i -lt $coords.Count;$i+=2){[Drawing.Point]::new($coords[$i],$coords[$i+1])}
 $g.FillPolygon($b,[Drawing.Point[]]$pts)
 $b.Dispose()
}
Draw-Emblem '#F1EDE4' @(55,65,151,65,168,85,144,131,99,131,134,185,104,185,69,137,54,168,13,189,59,94,42,94)
Draw-Emblem '#091320' @(87,91,135,91,123,115,75,115)
Draw-Emblem '#FF4655' @(112,138,144,138,153,155,208,60,241,60,155,205)
$ico=[Drawing.Icon]::FromHandle($bmp.GetHicon())
$stream=[IO.File]::Create((Join-Path $PSScriptRoot 'bin\RoundView.ico'))
try{$ico.Save($stream)}finally{$stream.Dispose();$g.Dispose();$bmp.Dispose();$ico.Dispose()}
$flags=@('/nologo','/target:winexe','/optimize+','/codepage:65001','/nowarn:0649','/win32icon:bin\RoundView.ico','/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Core.dll')
& $csc @flags /out:dist\RoundView.exe /r:System.Web.Extensions.dll "/r:$psdll" bin\Version.cs src\Memory.cs src\Catalog.cs src\Selection.cs src\RoundView.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do painel'}
& $csc @flags /out:bin\RoundViewLauncher.exe bin\Version.cs src\Memory.cs src\Launcher.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do gestor'}
foreach($file in 'dist\RoundView.exe','bin\RoundViewLauncher.exe'){
 $full=(Resolve-Path $file).Path
 if([Diagnostics.FileVersionInfo]::GetVersionInfo($full).ProductVersion -ne $v){throw "Versao incorreta em $file"}
 $result=Start-Process -FilePath $full -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
 if($result.ExitCode -ne 0){throw "Teste falhou $file"}
 Write-Host "Testes OK $file"
}
Copy-Item VERSION dist\VERSION -Force
Compress-Archive -LiteralPath 'dist\RoundView.exe','bin\RoundViewLauncher.exe','Install.ps1','VERSION','README.md' -DestinationPath dist\RoundView.zip -Force
$hashes=foreach($name in 'RoundView.exe','RoundView.zip'){
 (Get-FileHash "dist\$name" -Algorithm SHA256).Hash+'  '+$name
}
Set-Content dist\SHA256SUMS.txt $hashes -Encoding ASCII
$stage=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString('N')))
Expand-Archive dist\RoundView.zip -DestinationPath $stage.FullName
& (Join-Path $stage.FullName 'Install.ps1') -TestOnly
if($Install){ & (Join-Path $stage.FullName 'Install.ps1') }
