param([switch]$IncludeUI,[switch]$BuildWindows,[switch]$CoreOnly)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$methods=@('V064DomainChecks.RunBatch','V062DomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if(-not $CoreOnly){
    $methods+=@('GachaDomainChecks.RunBatch','V032DomainChecks.RunBatch','V033DomainChecks.RunBatch','V036DomainChecks.RunBatch',
        'V0454EventBusChecks.RunBatch','V0460DomainChecks.RunBatch','V0461DomainChecks.RunBatch',
        'V0462DomainChecks.RunBatch','V0463DomainChecks.RunBatch','V047LocalizationChecks.RunBatch',
        'V048MobileChecks.RunBatch','V049DomainChecks.RunBatch','V051DomainChecks.RunBatch',
        'V052DomainChecks.RunBatch','V053DomainChecks.RunBatch','V054DomainChecks.RunBatch',
        'V054HeadlessChecks.RunBatch','V055DomainChecks.RunBatch','V057DomainChecks.RunBatch',
        'V058DomainChecks.RunBatch','V059DomainChecks.RunBatch','V060DomainChecks.RunBatch',
        'V061DomainChecks.RunBatch','V054HeadlessChecks.RunSettlementBatch','V054HeadlessChecks.RunProgressionBatch')
}
$methods+='V056DomainChecks.RunBatch'
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$report=Join-Path $projectRoot "Docs/0.64.0/guarded-suite-$stamp.json"
$results=[Collections.Generic.List[object]]::new()
function Run-Check([string]$Method,[bool]$Headless) {
    $passed=$false
    try {
        & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method $Method -Version 0.64.0 -NoGraphics:$Headless -TimeoutSeconds 900
        $passed=$true
    } finally {
        $results.Add([pscustomobject]@{Method=$Method;Passed=$passed;NoGraphics=$Headless})
        $results | ConvertTo-Json | Set-Content -LiteralPath $report -Encoding utf8
    }
}
# One process at a time, no automatic retry, stop on any failure or host budget.
foreach($method in $methods){Run-Check $method $true}
if($IncludeUI){Run-Check 'V064PlayModeChecks.RunBatch' $false}
if($BuildWindows){Run-Check 'InfiniteGachaBuild.BuildWindowsBatch' $false}
Write-Output "Guarded domain suite complete: $($results.Count) methods. Full graphics suite and devices are separate, not certified by this runner. Report: $report"
