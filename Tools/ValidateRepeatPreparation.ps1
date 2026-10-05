param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$repeatRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$repeatVersion='0.80.0'
foreach($method in @('V080DomainChecks.RunBatch','V080PlayModeChecks.RunHeadlessBatch')){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method $method -Version $repeatVersion -NoGraphics -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method V080PlayModeChecks.RunBatch -Version $repeatVersion -TimeoutSeconds 600}
if($FullSuite){
    & (Join-Path $PSScriptRoot 'ValidatePrologueFlow.ps1') -Version $repeatVersion -FullSuite
    foreach($method in @('V034DomainChecks.RunBatch','V035DomainChecks.RunBatch','V037DomainChecks.RunBatch','V038DomainChecks.RunBatch','V039DomainChecks.RunBatch','V078DomainChecks.RunBatch','V078TrainingAudit.RunAfterBatch','V079DomainChecks.RunBatch','V079PlayModeChecks.RunHeadlessBatch')){
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method $method -Version $repeatVersion -NoGraphics -TimeoutSeconds 600
    }
}else{
    foreach($method in @('GachaDomainChecks.RunBatch','V0461DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')){
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method $method -Version $repeatVersion -NoGraphics -TimeoutSeconds 600
    }
}
if($BuildWindows){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method V056DomainChecks.RunBatch -Version $repeatVersion -NoGraphics -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $repeatRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version $repeatVersion -TimeoutSeconds 600
}
