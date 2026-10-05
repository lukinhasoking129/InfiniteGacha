param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$lifecycleRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$lifecyclePersonal=Join-Path $env:USERPROFILE 'AppData/LocalLow/DefaultCompany/InfiniteGacha'
$lifecycleSaveBefore=@(foreach($lifecycleFile in @('infinite_gacha_save.json','infinite_gacha_save.backup.json')){
    $lifecyclePath=Join-Path $lifecyclePersonal $lifecycleFile
    [pscustomobject]@{file=$lifecycleFile;sha256=$(if(Test-Path -LiteralPath $lifecyclePath){(Get-FileHash -LiteralPath $lifecyclePath).Hash}else{$null})}
})
New-Item -ItemType Directory -Path (Join-Path $lifecycleRoot 'Docs/0.82.0') -Force | Out-Null
$lifecycleSaveBefore | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $lifecycleRoot 'Docs/0.82.0/personal-save-baseline.json') -Encoding utf8
$lifecycleMethods=@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch')
if($FullSuite){
    $lifecycleBaseline=Get-Content -LiteralPath (Join-Path $lifecycleRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $lifecycleMethods+=@($lifecycleBaseline.methods | Where-Object {$_.noGraphics -and $_.method -ne 'V056DomainChecks.RunBatch'} | ForEach-Object method)
}else{$lifecycleMethods+=@('GachaDomainChecks.RunBatch','V057DomainChecks.RunBatch','V068DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')}
foreach($lifecycleMethod in @($lifecycleMethods | Select-Object -Unique)){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $lifecycleRoot -Method $lifecycleMethod -Version '0.82.0' -NoGraphics -TimeoutSeconds 600
}
& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $lifecycleRoot -Method V056DomainChecks.RunBatch -Version '0.82.0' -NoGraphics -TimeoutSeconds 600
if($FullSuite){& (Join-Path $PSScriptRoot 'WriteHeroLifecycleReport.ps1') -Project $lifecycleRoot}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $lifecycleRoot -Method V082PlayModeChecks.RunBatch -Version '0.82.0' -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $lifecycleRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version '0.82.0' -TimeoutSeconds 600}
