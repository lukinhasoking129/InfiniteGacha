param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$farmRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$farmGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
& $farmGuard -Project $farmRoot -Method V084DomainChecks.RunBatch -Version '0.84.0' -NoGraphics -TimeoutSeconds 600
& $farmGuard -Project $farmRoot -Method V084PlayModeChecks.RunHeadlessBatch -Version '0.84.0' -NoGraphics -TimeoutSeconds 600
$farmMethods=@('V061DomainChecks.RunBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $farmBaseline=Get-Content -LiteralPath (Join-Path $farmRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $farmMethods=@($farmBaseline.methods | Where-Object noGraphics | ForEach-Object method)+@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','V083DomainChecks.RunBatch','V083PlayModeChecks.RunHeadlessBatch')
}
foreach($farmMethod in @($farmMethods | Select-Object -Unique)){
    $stress=@{};if($farmMethod.StartsWith('V083PlayModeChecks')){$stress.ResidentTrafficStress=$true}
    & $farmGuard -Project $farmRoot -Method $farmMethod -Version '0.84.0' -NoGraphics -TimeoutSeconds 600 @stress
}
if($CaptureUI){& $farmGuard -Project $farmRoot -Method V084PlayModeChecks.RunBatch -Version '0.84.0' -TimeoutSeconds 600}
if($BuildWindows){& $farmGuard -Project $farmRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version '0.84.0' -TimeoutSeconds 600}
