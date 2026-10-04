param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$GraphicsBuild)
$ErrorActionPreference='Stop'
if($GraphicsBuild -and -not $BuildWindows){throw '-GraphicsBuild requer -BuildWindows.'}
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$version='0.75.1'
$methods=@('V0751PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){$methods+=@('V075DomainChecks.RunBatch','V075PlayModeChecks.RunHeadlessBatch','V074DomainChecks.RunBatch','V074PlayModeChecks.RunHeadlessBatch','V073DomainChecks.RunBatch','V073PlayModeChecks.RunHeadlessBatch','V072DomainChecks.RunBatch','V072PlayModeChecks.RunHeadlessBatch','V071DomainChecks.RunBatch','V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')}
$report=Join-Path $projectRoot ("Docs/$version/research-suite-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless=$true){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version $version -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding utf8}
}
foreach($method in $methods){Run-Check $method}
if($FullSuite){& (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version $version}
# Explicit, bounded UI-only exception. No full graphical/performance suite.
if($CaptureUI){Run-Check 'V0751PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' (-not $GraphicsBuild)}
Write-Output "Research checks complete: $report"
