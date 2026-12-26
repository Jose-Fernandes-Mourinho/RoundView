$ErrorActionPreference='Stop'
if($PSVersionTable.PSEdition -ne 'Desktop'){throw 'Usa Windows PowerShell 5.1'}
Set-Location $PSScriptRoot
$v=(Get-Content VERSION -Raw).Trim()
if($v -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}$'){throw 'Versao invalida'}
$vs=& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products '*' -requires Microsoft.Component.MSBuild -property installationPath
$csc=Join-Path $vs 'MSBuild\Current\Bin\Roslyn\csc.exe'
$refs="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
$meta=(Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata\*\Windows.winmd" | Where-Object {$_.Directory.Name -match '^10\.0\.\d+\.\d+ | Select-Object -First 1).FullName
Write-Host $meta
if(!$meta){throw 'Windows SDK em falta'}
$runtime="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETCore\v4.5\System.Runtime.WindowsRuntime.dll"
if(!(Test-Path $runtime)){$runtime=(Get-ChildItem "$env:windir\Microsoft.NET\assembly\GAC_MSIL\System.Runtime.WindowsRuntime\*\System.Runtime.WindowsRuntime.dll" | Select-Object -First 1).FullName}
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
& $csc @flags /out:bin\RoundViewLauncher.exe bin\Version.cs src\Memory.cs src\Launcher.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do gestor'}
& $csc @flags /out:dist\RoundView.exe /resource:bin\RoundViewLauncher.exe,Launcher /r:System.Web.Extensions.dll /r:Microsoft.CSharp.dll "/r:$runtime" "/r:$meta" "/r:$refs\Facades\System.Runtime.dll" "/r:$refs\Facades\System.Runtime.InteropServices.WindowsRuntime.dll" "/r:$refs\Facades\System.Collections.dll" bin\Version.cs src\Memory.cs src\Catalog.cs src\Selection.cs src\Setup.cs src\RoundView.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do painel'}
foreach($file in 'dist\RoundView.exe','bin\RoundViewLauncher.exe'){
 $full=(Resolve-Path $file).Path
 if([Diagnostics.FileVersionInfo]::GetVersionInfo($full).ProductVersion -ne $v){throw "Versao incorreta em $file"}
 $result=Start-Process -FilePath $full -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
 if($result.ExitCode -ne 0){throw "Teste falhou $file"}
 Write-Host "Testes OK $file"
}
Copy-Item VERSION dist\VERSION -Force
$result=Start-Process -FilePath (Resolve-Path dist\RoundView.exe).Path -ArgumentList '--setup-test' -WindowStyle Hidden -Wait -PassThru
if($result.ExitCode -ne 0){throw 'Teste de instalacao falhou'}
Write-Host 'Teste de instalacao e reinstalacao OK'
Compress-Archive -LiteralPath 'dist\RoundView.exe','README.md' -DestinationPath dist\RoundView.zip -Force
$hashes=foreach($name in 'RoundView.exe','RoundView.zip'){
 (Get-FileHash "dist\$name" -Algorithm SHA256).Hash+'  '+$name
}
Set-Content dist\SHA256SUMS.txt $hashes -Encoding ASCII
} | Sort-Object {[version]$_.Directory.Name} -Descending | Select-Object -First 1).FullName
if(!$meta){throw 'Windows SDK em falta'}
$runtime="${env:ProgramFiles(x86)}\Reference Assemblies\Microsoft\Framework\.NETCore\v4.5\System.Runtime.WindowsRuntime.dll"
if(!(Test-Path $runtime)){$runtime=(Get-ChildItem "$env:windir\Microsoft.NET\assembly\GAC_MSIL\System.Runtime.WindowsRuntime\*\System.Runtime.WindowsRuntime.dll" | Select-Object -First 1).FullName}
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
& $csc @flags /out:bin\RoundViewLauncher.exe bin\Version.cs src\Memory.cs src\Launcher.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do gestor'}
& $csc @flags /out:dist\RoundView.exe /resource:bin\RoundViewLauncher.exe,Launcher /r:System.Web.Extensions.dll /r:Microsoft.CSharp.dll "/r:$runtime" "/r:$meta" "/r:$refs\Facades\System.Runtime.dll" "/r:$refs\Facades\System.Runtime.InteropServices.WindowsRuntime.dll" "/r:$refs\Facades\System.Collections.dll" bin\Version.cs src\Memory.cs src\Catalog.cs src\Selection.cs src\Setup.cs src\RoundView.cs
if($LASTEXITCODE){throw 'Falhou a compilacao do painel'}
foreach($file in 'dist\RoundView.exe','bin\RoundViewLauncher.exe'){
 $full=(Resolve-Path $file).Path
 if([Diagnostics.FileVersionInfo]::GetVersionInfo($full).ProductVersion -ne $v){throw "Versao incorreta em $file"}
 $result=Start-Process -FilePath $full -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
 if($result.ExitCode -ne 0){throw "Teste falhou $file"}
 Write-Host "Testes OK $file"
}
Copy-Item VERSION dist\VERSION -Force
$result=Start-Process -FilePath (Resolve-Path dist\RoundView.exe).Path -ArgumentList '--setup-test' -WindowStyle Hidden -Wait -PassThru
if($result.ExitCode -ne 0){throw 'Teste de instalacao falhou'}
Write-Host 'Teste de instalacao e reinstalacao OK'
Compress-Archive -LiteralPath 'dist\RoundView.exe','README.md' -DestinationPath dist\RoundView.zip -Force
$hashes=foreach($name in 'RoundView.exe','RoundView.zip'){
 (Get-FileHash "dist\$name" -Algorithm SHA256).Hash+'  '+$name
}
Set-Content dist\SHA256SUMS.txt $hashes -Encoding ASCII
