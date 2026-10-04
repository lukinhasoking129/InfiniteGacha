param([switch]$FullSuite,[switch]$IncludeGraphics,[switch]$BuildWindows)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V073DomainChecks.RunBatch','V073PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch','V059DomainChecks.RunBatch','V047LocalizationChecks.RunBatch')
if($FullSuite){$methods+=@('V072DomainChecks.RunBatch','V072PlayModeChecks.RunHeadlessBatch','V071DomainChecks.RunBatch','V070DomainChecks.RunBatch','V069DomainChecks.RunBatch','V0452DomainChecks.RunBatch','V0453RepositoryChecks.RunBatch')}
$report=Join-Path $projectRoot ('Docs/0.73.0/guarded-fusion-'+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version '0.73.0' -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results | ConvertTo-Json | Set-Content -LiteralPath $report -Encoding utf8}
}
foreach($method in $methods){Run-Check $method $true}
if($FullSuite){& (Join-Path $PSScriptRoot 'ValidateHeroRoster.ps1') -Version '0.73.0'}
# Respect the owner's graphics suspension. Capture only after explicit opt-in.
if($IncludeGraphics){Run-Check 'V073PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $true}
Write-Output "Fusion placement checks: $($results.Count) methods. $report"
