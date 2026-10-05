param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$storedRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$storedVersion='0.79.0'
foreach($method in @('V079DomainChecks.RunBatch','V079PlayModeChecks.RunHeadlessBatch','V078DomainChecks.RunBatch','V078TrainingAudit.RunAfterBatch')){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method $method -Version $storedVersion -NoGraphics -TimeoutSeconds 600
}
if($FullSuite){
    & (Join-Path $PSScriptRoot 'ValidatePrologueFlow.ps1') -Version $storedVersion -FullSuite
    foreach($method in @('V034DomainChecks.RunBatch','V035DomainChecks.RunBatch','V037DomainChecks.RunBatch','V038DomainChecks.RunBatch','V039DomainChecks.RunBatch')){
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method $method -Version $storedVersion -NoGraphics -TimeoutSeconds 600
    }
}else{
    foreach($method in @('GachaDomainChecks.RunBatch','V0461DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')){
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method $method -Version $storedVersion -NoGraphics -TimeoutSeconds 600
    }
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method V079PlayModeChecks.RunBatch -Version $storedVersion -TimeoutSeconds 600}
# The economy gate is run immediately before building; renderer stays enabled
# to avoid the two known light-probe warnings in a headless Windows build.
if($BuildWindows){
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method V056DomainChecks.RunBatch -Version $storedVersion -NoGraphics -TimeoutSeconds 600
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $storedRoot -Method InfiniteGachaBuild.BuildWindowsBatch -Version $storedVersion -TimeoutSeconds 600
}
