param([switch]$FullSuite,[switch]$CaptureNexus,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$trafficRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$trafficGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
& $trafficGuard -Project $trafficRoot -Method V083DomainChecks.RunBatch -Version '0.83.0' -NoGraphics -TimeoutSeconds 600
& $trafficGuard -Project $trafficRoot -Method V083PlayModeChecks.RunHeadlessBatch -Version '0.83.0' -NoGraphics -ResidentTrafficStress -TimeoutSeconds 600
$trafficMethods=@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    # v082 was partial: reconstruct the COMPLETE expected suite, not its 20 passes.
    $trafficBaseline=Get-Content -LiteralPath (Join-Path $trafficRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $trafficMethods=@($trafficBaseline.methods | Where-Object noGraphics | ForEach-Object method)+@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch')
}
foreach($trafficMethod in @($trafficMethods | Select-Object -Unique)){
    & $trafficGuard -Project $trafficRoot -Method $trafficMethod -Version '0.83.0' -NoGraphics -TimeoutSeconds 600
}
if($CaptureNexus){& $trafficGuard -Project $trafficRoot -Method V083PlayModeChecks.RunBatch -Version '0.83.0' -ResidentTrafficStress -TimeoutSeconds 600}
if($BuildWindows){& $trafficGuard -Project $trafficRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version '0.83.0' -TimeoutSeconds 600}
