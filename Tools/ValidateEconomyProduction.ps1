param([switch]$FullSuite,[switch]$BuildWindows,[switch]$RecordReviewedGolden)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V071DomainChecks.RunBatch','GemIncomeSimulation.RunBatch')
$methods+=if($RecordReviewedGolden){'V056DomainChecks.RecordReviewedBalanceBatch'}else{'V056DomainChecks.RunBatch'}
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$report=Join-Path $projectRoot "Docs/0.71.0/suite-$stamp.json"
$results=[Collections.Generic.List[object]]::new()
foreach($method in $methods){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method $method -Version 0.71.0 -NoGraphics -TimeoutSeconds 300;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$method;Passed=$passed});$results|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding utf8}
}
if($FullSuite){
    foreach($method in @('V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method $method -Version 0.71.0 -NoGraphics -TimeoutSeconds 180}
    & (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version 0.71.0
}
if($BuildWindows){& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method InfiniteGachaBuild.BuildWindowsBatch -Version 0.71.0 -NoGraphics -TimeoutSeconds 600}
# Index the latest result per method; earlier failed attempts remain in HostChecks.
$latest=Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Docs/0.71.0/HostChecks') -Directory | Sort-Object Name | ForEach-Object {
    $path=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $path){Get-Content -LiteralPath $path -Raw|ConvertFrom-Json}
} | Group-Object Method | ForEach-Object {$_.Group|Select-Object -Last 1}
$latest|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $projectRoot 'Docs/0.71.0/headless-latest-results.json') -Encoding utf8
Write-Output "v071 validation: $report. No graphics requested."
