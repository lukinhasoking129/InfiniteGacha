param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$NoGraphicsBuild)
$ErrorActionPreference='Stop'
$summaryRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$summaryGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
$summaryMethods=@('V087DomainChecks.RunBatch','V087PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $summaryBaseline=Get-Content -LiteralPath (Join-Path $summaryRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $summaryMethods+=@($summaryBaseline.methods | Where-Object noGraphics | ForEach-Object method)
    $summaryMethods+=@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','V083DomainChecks.RunBatch',
        'V083PlayModeChecks.RunHeadlessBatch','V084DomainChecks.RunBatch','V084PlayModeChecks.RunHeadlessBatch',
        'V085DomainChecks.RunBatch','V0861DomainChecks.RunBatch','V0861PlayModeChecks.RunHeadlessBatch',
        'V086DomainChecks.RunBatch','V086PlayModeChecks.RunHeadlessBatch')
}
$summaryPlan=@($summaryMethods | Select-Object -Unique)
$summaryResults=[Collections.Generic.List[object]]::new()
$summaryReport=Join-Path $summaryRoot ('Docs/0.87.0/Regression-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $summaryReport -Force | Out-Null
function Invoke-SummaryCheck([string]$Method,[bool]$NoGraphics){
    $summaryStarted=[DateTime]::UtcNow;$summaryError=$null
    try{
        $summaryExtra=@{};if($Method.StartsWith('V083PlayModeChecks')){$summaryExtra.ResidentTrafficStress=$true}
        & $summaryGuard -Project $summaryRoot -Method $Method -Version '0.87.0' -NoGraphics:$NoGraphics -TimeoutSeconds 600 @summaryExtra
    }catch{$summaryError=$_.Exception.Message}
    $summaryEvidence=Get-ChildItem -LiteralPath (Join-Path $summaryRoot 'Docs/0.87.0/HostChecks') -Filter result.json -Recurse |
        Where-Object {$_.LastWriteTimeUtc -ge $summaryStarted.AddSeconds(-1)} | Sort-Object LastWriteTimeUtc | Select-Object -Last 1
    $summaryNative=if($summaryEvidence){Get-Content -LiteralPath $summaryEvidence.FullName -Raw | ConvertFrom-Json}else{$null}
    $summaryResults.Add([pscustomobject]@{Method=$Method;NoGraphics=$NoGraphics;Status=$(if($summaryError){'FAIL_OR_BLOCKED'}else{'PASS'});
        Error=$summaryError;Evidence=$(if($summaryEvidence){$summaryEvidence.FullName}else{$null});Native=$summaryNative})
    [pscustomobject]@{Version='0.87.0';FullSuite=[bool]$FullSuite;PlannedMethods=$summaryPlan;Methods=$summaryResults.ToArray()} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $summaryReport 'result.json') -Encoding utf8
    if($summaryError -and (!$summaryNative -or $summaryNative.StopReason)){throw $summaryError}
}
# Capture only the new receipt screens; never restarts the global graphics suite.
if($CaptureUI){Invoke-SummaryCheck 'V087PlayModeChecks.RunBatch' $false}
if($BuildWindows){
    # The existing build gate requires fresh economy evidence for this version.
    Invoke-SummaryCheck 'V056DomainChecks.RunBatch' $true
    Invoke-SummaryCheck 'InfiniteGachaBuild.BuildWindowsBatch' ([bool]$NoGraphicsBuild)
}
$summaryIndex=0
foreach($summaryMethod in $summaryPlan){
    $summaryIndex++
    if($summaryResults.Exists([Predicate[object]]{param($entry) $entry.Method -eq $summaryMethod -and $entry.Status -eq 'PASS'})){continue}
    Write-Output ("[{0}/{1}] {2}" -f $summaryIndex,$summaryPlan.Count,$summaryMethod)
    Invoke-SummaryCheck $summaryMethod $true
}
if(@($summaryResults | Where-Object Status -ne 'PASS').Count){throw "Validation has failures; see $summaryReport"}
Write-Output "Mission summary validation passed: $summaryReport"
