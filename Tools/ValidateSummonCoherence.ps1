param([switch]$FullSuite,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V075DomainChecks.RunBatch','V075PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch','V047LocalizationChecks.RunBatch')
if($FullSuite){$methods+=@('V074DomainChecks.RunBatch','V074PlayModeChecks.RunHeadlessBatch','V073DomainChecks.RunBatch','V073PlayModeChecks.RunHeadlessBatch','V072DomainChecks.RunBatch','V072PlayModeChecks.RunHeadlessBatch','V071DomainChecks.RunBatch','V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')}
$report=Join-Path $projectRoot ('Docs/0.75.0/guarded-coherence-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version '0.75.0' -NoGraphics -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$true});$results|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding utf8}
}
foreach($method in $methods){Run-Check $method}
if($FullSuite){& (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version '0.75.0'}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch'}
Write-Output "Coherence checks complete: $report"
