param([switch]$IncludeUI,[switch]$BuildWindows,[switch]$CoreOnly)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V066DomainChecks.RunBatch','V065DomainChecks.RunBatch','V064DomainChecks.RunBatch',
    'V062DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if(-not $CoreOnly){
    $methods+=@('GachaDomainChecks.RunBatch','V032DomainChecks.RunBatch','V033DomainChecks.RunBatch',
        'V036DomainChecks.RunBatch','V0454EventBusChecks.RunBatch','V0460DomainChecks.RunBatch',
        'V0461DomainChecks.RunBatch','V0462DomainChecks.RunBatch','V0463DomainChecks.RunBatch',
        'V047LocalizationChecks.RunBatch','V048MobileChecks.RunBatch','V049DomainChecks.RunBatch',
        'V051DomainChecks.RunBatch','V052DomainChecks.RunBatch','V053DomainChecks.RunBatch',
        'V054DomainChecks.RunBatch','V054HeadlessChecks.RunBatch','V055DomainChecks.RunBatch',
        'V057DomainChecks.RunBatch','V058DomainChecks.RunBatch','V059DomainChecks.RunBatch',
        'V060DomainChecks.RunBatch','V061DomainChecks.RunBatch','V054HeadlessChecks.RunSettlementBatch',
        'V054HeadlessChecks.RunProgressionBatch')
}
$methods+='V056DomainChecks.RunBatch'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$report=Join-Path $projectRoot "Docs/0.66.0/guarded-suite-$stamp.json"
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless) {
    $passed=$false
    try {
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $projectRoot -Method $Method -Version 0.66.0 -NoGraphics:$Headless -TimeoutSeconds 900
        $passed=$true
    } finally {
        $results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless})
        $results | ConvertTo-Json | Set-Content -LiteralPath $report -Encoding utf8
    }
}
# One Unity process at a time. No automatic retry or relaxed host limits.
foreach($method in $methods){Run-Check $method $true}
if($IncludeUI){Run-Check 'V066PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $false}
Write-Output "Demand/text suite complete: $($results.Count) methods. Report: $report"
