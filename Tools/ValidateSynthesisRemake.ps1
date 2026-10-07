param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$synthesisRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'TestSynthesisSources.ps1')
& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version '0.95.0'
$synthesisJobs=@('V095DomainChecks.RunBatch','V095PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
if($FullSuite){
    $synthesisPrevious=Get-Content -LiteralPath (Join-Path $synthesisRoot 'Docs/0.93.0/regression-final.json') -Raw|ConvertFrom-Json
    $synthesisJobs+=@($synthesisPrevious.Methods|Where-Object {$_.Method -notin @('V056DomainChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch')})
    $synthesisJobs+=@('V094DomainChecks.RunBatch','V0941DomainChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $synthesisJobs+=[pscustomobject]@{Method='V054PlayModeChecks.RunBatch';NoGraphics=$false}
}
foreach($synthesisJob in ($synthesisJobs|Group-Object Method|ForEach-Object {$_.Group[0]})){
    $synthesisMethod=$synthesisJob.Method
    $synthesisStress=$synthesisMethod -match '^V0(83|89)PlayModeChecks\.Run(Headless|Baseline)?Batch$'
    & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisRoot -Method $synthesisMethod -Version '0.95.0' -NoGraphics:$synthesisJob.NoGraphics -ResidentTrafficStress:$synthesisStress -TimeoutSeconds 600
}
if($CaptureUI){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisRoot -Method 'V095PlayModeChecks.RunBatch' -Version '0.95.0' -TimeoutSeconds 600}
if($FullSuite -or $BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisRoot -Method 'V056DomainChecks.RunBatch' -Version '0.95.0' -NoGraphics -TimeoutSeconds 600}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $synthesisRoot -Method 'InfiniteGachaBuild.BuildWindowsBatch' -Version '0.95.0' -TimeoutSeconds 900}
