param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$synthesisPolishRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'TestSynthesisSources.ps1') -Version '0.95.1'
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.95.1'
$synthesisPolishJobs=@('V0951DomainChecks.RunBatch','V0951PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
if($FullSuite){
    $synthesisPrevious=Get-Content -LiteralPath (Join-Path $synthesisPolishRoot 'Docs/0.93.0/regression-final.json') -Raw|ConvertFrom-Json
    $synthesisPolishJobs+=@($synthesisPrevious.Methods|Where-Object {$_.Method -notin @('V056DomainChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch')})
    $synthesisPolishJobs+=@('V094DomainChecks.RunBatch','V0941DomainChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $synthesisPolishJobs+=[pscustomobject]@{Method='V054PlayModeChecks.RunBatch';NoGraphics=$false}
}
foreach($synthesisPolishJob in ($synthesisPolishJobs|Group-Object Method|ForEach-Object {$_.Group[0]})){
    $synthesisPolishMethod=$synthesisPolishJob.Method
    $synthesisPolishStress=$synthesisPolishMethod -match '^V0(83|89)PlayModeChecks\.Run(Headless|Baseline)?Batch$'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisPolishRoot -Method $synthesisPolishMethod -Version '0.95.1' -NoGraphics:$synthesisPolishJob.NoGraphics -ResidentTrafficStress:$synthesisPolishStress -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisPolishRoot -Method 'V0951PlayModeChecks.RunBatch' -Version '0.95.1' -TimeoutSeconds 600}
if($FullSuite -or $BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisPolishRoot -Method 'V056DomainChecks.RunBatch' -Version '0.95.1' -NoGraphics -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisPolishRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.95.1' -TimeoutSeconds 900}
