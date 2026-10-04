param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$version='0.76.0'
$methods=@('V076DomainChecks.RunBatch','V076PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){$methods+=@('V0751PlayModeChecks.RunHeadlessBatch','V075DomainChecks.RunBatch','V075PlayModeChecks.RunHeadlessBatch','V074DomainChecks.RunBatch','V074PlayModeChecks.RunHeadlessBatch','V073DomainChecks.RunBatch','V073PlayModeChecks.RunHeadlessBatch','V072DomainChecks.RunBatch','V072PlayModeChecks.RunHeadlessBatch','V071DomainChecks.RunBatch','V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')}
$report=Join-Path $projectRoot ("Docs/$version/return-suite-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless=$true){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version $version -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding utf8}
}
foreach($method in $methods){Run-Check $method}
if($FullSuite){& (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version $version}
# Bounded graphics exception: only requested Agenda/Codex screens, not the whole suite.
if($CaptureUI){Run-Check 'V076PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $false}
Write-Output "Return loop checks complete: $report"
