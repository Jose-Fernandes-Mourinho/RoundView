param([switch]$TestOnly)
$ErrorActionPreference='Stop'
$v=(Get-Content (Join-Path $PSScriptRoot 'VERSION') -Raw).Trim()
if($v -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}$'){throw 'Versao invalida'}
$homeRV=Join-Path $env:LOCALAPPDATA 'RoundView'
$legacy=Join-Path $env:LOCALAPPDATA 'RoundViewV7'
if($TestOnly){
 $testRoot=Join-Path $env:TEMP ('roundview-'+[guid]::NewGuid().ToString('N'))
 $homeRV=Join-Path $testRoot 'RoundView'
 $legacy=Join-Path $testRoot 'RoundViewV7'
 New-Item -ItemType Directory $legacy -Force | Out-Null
 $sample=[guid]::NewGuid().ToString()+'|BLOCKED'
 Set-Content (Join-Path $legacy 'memory.txt') $sample -Encoding ASCII
}else{
 $gh=(Get-Command gh.exe -CommandType Application -ErrorAction Stop).Source
 $id=& $gh api --hostname github.com repos/Jose-Fernandes-Mourinho/RoundView --jq .id
 if($LASTEXITCODE -ne 0 -or "$id" -ne '1513068888'){throw 'Confirma o acesso ao repositorio com gh auth login.'}
 if(Get-Process -Name 'VALORANT','VALORANT-Win64-Shipping','RoundViewLauncher' -ErrorAction SilentlyContinue){throw 'Fecha o Valorant e o RoundView antes da instalacao.'}
 $old=Join-Path $legacy 'RoundView.exe'
 foreach($p in @(Get-Process -Name RoundView -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $old})){
  $null=$p.CloseMainWindow()
  if(!$p.WaitForExit(10000)){throw 'Fecha a V7 e repete a instalacao.'}
 }
}
$active=Join-Path $homeRV 'active.txt'
if((Test-Path $active) -and ([version](Get-Content $active -Raw).Trim() -gt [version]$v)){throw 'Ja tens uma versao mais recente.'}
$build=Join-Path $homeRV "Versions\$v"
$data=Join-Path $homeRV 'Data'
$backups=Join-Path $homeRV 'Backups'
New-Item -ItemType Directory -Force -Path $build,$data,$backups | Out-Null
$memory=Join-Path $data 'memory.txt'
$oldMemory=Join-Path $legacy 'memory.txt'
function Import-RoundViewMemory {
 if(!(Test-Path $memory) -and (Test-Path "$memory.bak")){[IO.File]::Copy("$memory.bak",$memory)}
 if(!(Test-Path $memory) -and (Test-Path $oldMemory)){
  [IO.File]::Copy($oldMemory,(Join-Path $backups ("V7-"+[guid]::NewGuid()+'.txt')))
  [IO.File]::Copy($oldMemory,$memory)
 }
 if(Test-Path $memory){[IO.File]::Copy($memory,(Join-Path $backups ("install-"+[guid]::NewGuid()+'.txt')))}
}
Import-RoundViewMemory
$launcher=Join-Path $homeRV 'RoundViewLauncher.exe'
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'RoundView.exe') -Destination $build -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'RoundViewLauncher.exe') -Destination $launcher -Force
[IO.File]::WriteAllText($active,$v)
if($TestOnly){
 if((Get-Content $memory -Raw).Trim() -ne $sample){throw 'Erro ao importar V7'}
 Set-Content $memory ($sample+'-local') -Encoding ASCII
 Import-RoundViewMemory
 if((Get-Content $memory -Raw).Trim() -ne ($sample+'-local')){throw 'Ficheiro substituido indevidamente'}
 Write-Host 'Teste de instalacao e preservacao OK'
 return
}
[IO.File]::WriteAllText((Join-Path $homeRV 'gh.path'),$gh)
$sh=New-Object -ComObject WScript.Shell
foreach($dir in @('Startup','Desktop')){
 $link=Join-Path ([Environment]::GetFolderPath($dir)) 'RoundView Auto.lnk'
 $shortcut=$sh.CreateShortcut($link)
 $shortcut.TargetPath=$launcher
 $shortcut.WorkingDirectory=$homeRV
 $shortcut.Arguments=''
 $shortcut.IconLocation="$launcher,0"
 $shortcut.Save()
}
Start-Process -FilePath $launcher -WindowStyle Normal
Write-Host "RoundView $v instalado em $homeRV"
