$ErrorActionPreference='Stop'
if($PSVersionTable.PSEdition -ne 'Desktop'){throw 'Abre o Windows PowerShell 5.1.'}
if(Get-Process -Name 'VALORANT','VALORANT-Win64-Shipping','RoundViewLauncher' -ErrorAction SilentlyContinue){throw 'Fecha o Valorant e o RoundView para instalar.'}
if(!(Get-Command gh.exe -ErrorAction SilentlyContinue)){
 if(!(Get-Command winget.exe -ErrorAction SilentlyContinue)){throw 'Instala o GitHub CLI em https://cli.github.com/ e volta a executar.'}
 & winget.exe install --id GitHub.cli --exact --source winget
 if($LASTEXITCODE){throw 'Instala o GitHub CLI e volta a executar.'}
 $env:Path+=';'+[Environment]::GetEnvironmentVariable('Path','Machine')+';'+[Environment]::GetEnvironmentVariable('Path','User')
}
$cli=(Get-Command gh.exe -CommandType Application -ErrorAction Stop).Source
$repo='Jose-Fernandes-Mourinho/RoundView'
$loggedIn=Start-Process -FilePath $cli -ArgumentList 'auth status --hostname github.com' -WindowStyle Hidden -Wait -PassThru
if($loggedIn.ExitCode){
 & $cli auth login --hostname github.com --web --git-protocol https
 if($LASTEXITCODE){throw 'Inicio de sessao incompleto.'}
}
$id=& $cli api --hostname github.com "repos/$repo" --jq .id
if($LASTEXITCODE -or "$id" -ne '1513068888'){throw 'Confirma o acesso ao RoundView.'}
Push-Location -LiteralPath $PSScriptRoot
try{
 & .\Build.ps1 -Install
}finally{Pop-Location}
