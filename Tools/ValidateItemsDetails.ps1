param([switch]$IncludeUI,[switch]$BuildWindows,[switch]$CoreOnly)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$folder=Join-Path $projectRoot 'Docs/0.70.0';New-Item -ItemType Directory -Path $folder -Force | Out-Null
$report=Join-Path $folder ('guarded-suite-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version 0.70.0 -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results | ConvertTo-Json | Set-Content -LiteralPath $report -Encoding utf8}
}
# Sequential, fail-fast, no retry and no relaxed memory guard. UI is opt-in.
foreach($method in @('V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')){Run-Check $method $true}
if(-not $CoreOnly){& (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version 0.70.0}
if($IncludeUI){Run-Check 'V070PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $true}
Write-Output "Items validation complete: $report"
