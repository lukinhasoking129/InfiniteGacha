param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$NoGraphicsBuild)
$ErrorActionPreference='Stop'
$rosterPolishRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'TestHeroRosterLayout.ps1') -Version '0.91.1'
& (Join-Path $PSScriptRoot 'CheckHeroRosterRemake.ps1') -Version '0.91.1'
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.91.1'
$rosterPolishMethods=@('V0911DomainChecks.RunBatch','V091DomainChecks.RunPolishBatch','V091PlayModeChecks.RunPolishHeadlessBatch','V068DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $rosterPolishPrevious=Get-Content -LiteralPath (Join-Path $rosterPolishRoot 'Docs/0.89.0/regression-final.json') -Raw | ConvertFrom-Json
    $rosterPolishMethods+=@($rosterPolishPrevious.methods | Where-Object noGraphics | ForEach-Object method)
    $rosterPolishMethods+=@('V090DomainChecks.RunBatch','V0901DomainChecks.RunBatch')
}
foreach($rosterPolishMethod in ($rosterPolishMethods | Select-Object -Unique)){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $rosterPolishRoot -Method $rosterPolishMethod -Version '0.91.1' -NoGraphics -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $rosterPolishRoot -Method 'V091PlayModeChecks.RunPolishBatch' -Version '0.91.1' -TimeoutSeconds 600}
if($BuildWindows){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $rosterPolishRoot -Method 'V056DomainChecks.RunBatch' -Version '0.91.1' -NoGraphics -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $rosterPolishRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.91.1' -NoGraphics:$NoGraphicsBuild -TimeoutSeconds 900
}
