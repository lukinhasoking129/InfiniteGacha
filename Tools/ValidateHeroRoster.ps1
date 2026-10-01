param([switch]$IncludeUI,[switch]$BuildWindows,[switch]$CoreOnly,[string]$Version='0.68.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V068DomainChecks.RunBatch','V067DomainChecks.RunBatch','V066DomainChecks.RunBatch',
    'V065DomainChecks.RunBatch','V064DomainChecks.RunBatch','V062DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if(-not $CoreOnly){
    $methods+=@('GachaDomainChecks.RunBatch','V032DomainChecks.RunBatch','V033DomainChecks.RunBatch',
        'V036DomainChecks.RunBatch','V0454EventBusChecks.RunBatch','V0460DomainChecks.RunBatch',
        'V0461DomainChecks.RunBatch','V0462DomainChecks.RunBatch','V0463DomainChecks.RunBatch',
        'V047LocalizationChecks.RunBatch','V048MobileChecks.RunBatch','V049DomainChecks.RunBatch',
        'V051DomainChecks.RunBatch','V052DomainChecks.RunBatch','V053DomainChecks.RunBatch',
        'V054DomainChecks.RunBatch','V054HeadlessChecks.RunBatch','V055DomainChecks.RunBatch',
        'V057DomainChecks.RunBatch','V058DomainChecks.RunBatch','V059DomainChecks.RunBatch',
        'V060DomainChecks.RunBatch','V061DomainChecks.RunBatch','V054HeadlessChecks.RunSettlementBatch',
        'V054HeadlessChecks.RunProgressionBatch','V054HeadlessChecks.RunFreshBatch','V056DomainChecks.RunBatch')
}
$report=Join-Path $projectRoot ("Docs/$Version/guarded-suite-"+(Get-Date -Format 'yyyyMMdd-HHmmss')+'.json')
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless){
    $passed=$false
    try{& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version $Version -NoGraphics:$Headless -TimeoutSeconds 600;$passed=$true}
    finally{$results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless});$results | ConvertTo-Json | Set-Content -LiteralPath $report -Encoding utf8}
}
# Sequential, fail-fast on a safety stop, no retries or loosened memory limits.
foreach($method in $methods){Run-Check $method $true}
if($IncludeUI){Run-Check 'V068PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $true}
Write-Output "Hero roster checks complete: $($results.Count) methods. $report"
