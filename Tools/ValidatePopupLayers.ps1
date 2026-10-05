param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$popupRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$popupGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
& $popupGuard -Project $popupRoot -Method V085DomainChecks.RunBatch -Version '0.85.0' -NoGraphics -TimeoutSeconds 600
& $popupGuard -Project $popupRoot -Method V085PlayModeChecks.RunHeadlessBatch -Version '0.85.0' -NoGraphics -TimeoutSeconds 600
$popupMethods=@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch','V065DomainChecks.RunBatch','V070DomainChecks.RunBatch','V080DomainChecks.RunBatch')
if($FullSuite){
    $popupBaseline=Get-Content -LiteralPath (Join-Path $popupRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $popupMethods=@($popupBaseline.methods | Where-Object noGraphics | ForEach-Object method)+@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','V083DomainChecks.RunBatch','V083PlayModeChecks.RunHeadlessBatch','V084DomainChecks.RunBatch','V084PlayModeChecks.RunHeadlessBatch')
}
foreach($popupMethod in @($popupMethods | Select-Object -Unique)){
    $stress=@{};if($popupMethod.StartsWith('V083PlayModeChecks')){$stress.ResidentTrafficStress=$true}
    & $popupGuard -Project $popupRoot -Method $popupMethod -Version '0.85.0' -NoGraphics -TimeoutSeconds 600 @stress
}
if($CaptureUI){& $popupGuard -Project $popupRoot -Method V085PlayModeChecks.RunBatch -Version '0.85.0' -TimeoutSeconds 600}
if($BuildWindows){& $popupGuard -Project $popupRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version '0.85.0' -TimeoutSeconds 600}
