param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$itemValidationRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'CheckItemInventoryRemake.ps1')
& (Join-Path $PSScriptRoot 'TestItemCollectionSources.ps1')
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.92.0'
$itemValidationMethods=@('V092DomainChecks.RunBatch','V092PlayModeChecks.RunHeadlessBatch','V070DomainChecks.RunBatch','V088DomainChecks.RunBatch','V088PlayModeChecks.RunHeadlessBatch','V082DomainChecks.RunBatch','V0912DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $itemValidationPrevious=Get-Content -LiteralPath (Join-Path $itemValidationRoot 'Docs/0.89.0/regression-final.json') -Raw|ConvertFrom-Json
    $itemValidationMethods+=@($itemValidationPrevious.methods|Where-Object noGraphics|ForEach-Object method)
    $itemValidationMethods+=@('V090DomainChecks.RunBatch','V0901DomainChecks.RunBatch','V091DomainChecks.RunBatch','V091PlayModeChecks.RunHeadlessBatch','V091PlayModeChecks.RunPolishHeadlessBatch','V0911DomainChecks.RunBatch','V0912PlayModeChecks.RunHeadlessBatch')
}
foreach($itemValidationMethod in ($itemValidationMethods|Select-Object -Unique)){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemValidationRoot -Method $itemValidationMethod -Version '0.92.0' -NoGraphics -TimeoutSeconds 600
}
if($CaptureUI){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemValidationRoot -Method 'V092PlayModeChecks.RunBatch' -Version '0.92.0' -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemValidationRoot -Method 'V070PlayModeChecks.RunBatch' -Version '0.92.0' -TimeoutSeconds 600
}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $itemValidationRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.92.0' -NoGraphics -TimeoutSeconds 900}
