param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$encounterRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$encounterGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
& $encounterGuard -Project $encounterRoot -Method V086DomainChecks.RunBatch -Version '0.86.0' -NoGraphics -TimeoutSeconds 600
& $encounterGuard -Project $encounterRoot -Method V086PlayModeChecks.RunHeadlessBatch -Version '0.86.0' -NoGraphics -TimeoutSeconds 600
$encounterMethods=@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch','V055DomainChecks.RunBatch','V058DomainChecks.RunBatch','V061DomainChecks.RunBatch','V074DomainChecks.RunBatch','V075DomainChecks.RunBatch')
if($FullSuite){
    $encounterBaseline=Get-Content -LiteralPath (Join-Path $encounterRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $encounterMethods=@($encounterBaseline.methods | Where-Object noGraphics | ForEach-Object method)+@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','V083DomainChecks.RunBatch','V083PlayModeChecks.RunHeadlessBatch','V084DomainChecks.RunBatch','V084PlayModeChecks.RunHeadlessBatch','V085DomainChecks.RunBatch','V085PlayModeChecks.RunHeadlessBatch')
}
foreach($encounterMethod in @($encounterMethods | Select-Object -Unique)){
    $stress=@{};if($encounterMethod.StartsWith('V083PlayModeChecks')){$stress.ResidentTrafficStress=$true}
    & $encounterGuard -Project $encounterRoot -Method $encounterMethod -Version '0.86.0' -NoGraphics -TimeoutSeconds 600 @stress
}
if($CaptureUI){& $encounterGuard -Project $encounterRoot -Method V086PlayModeChecks.RunBatch -Version '0.86.0' -TimeoutSeconds 600}
if($BuildWindows){& $encounterGuard -Project $encounterRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version '0.86.0' -TimeoutSeconds 600}
