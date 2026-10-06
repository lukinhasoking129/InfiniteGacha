param([switch]$FullSuite,[switch]$CaptureNexus,[switch]$BuildWindows,[string]$ResumeReport)
$ErrorActionPreference='Stop'
$residentRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$residentGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
$residentMethods=@('V089DomainChecks.RunBatch','V089PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $residentBaseline=Get-Content -LiteralPath (Join-Path $residentRoot 'Docs/0.88.0/regression-final.json') -Raw | ConvertFrom-Json
    $residentMethods+=@($residentBaseline.methods | Where-Object noGraphics | ForEach-Object method)
}
$residentPlan=@($residentMethods | Select-Object -Unique)
$residentResults=[Collections.Generic.List[object]]::new()
if($ResumeReport){
    $residentPrevious=Get-Content -LiteralPath $ResumeReport -Raw | ConvertFrom-Json
    if($residentPrevious.Version -ne '0.89.0'){throw 'Resume report version mismatch.'}
    foreach($residentEntry in @($residentPrevious.Methods | Where-Object Status -eq 'PASS')){$residentResults.Add($residentEntry)}
}
$residentReport=Join-Path $residentRoot ('Docs/0.89.0/Regression-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $residentReport -Force | Out-Null
function Invoke-ResidentCheck([string]$Method,[bool]$NoGraphics){
    $residentStarted=[DateTime]::UtcNow;$residentError=$null
    try{
        $residentExtra=@{};if($Method -match '^V0(83|89)PlayModeChecks'){$residentExtra.ResidentTrafficStress=$true}
        & $residentGuard -Project $residentRoot -Method $Method -Version '0.89.0' -NoGraphics:$NoGraphics -TimeoutSeconds 600 @residentExtra
    }catch{$residentError=$_.Exception.Message}
    $residentEvidence=Get-ChildItem -LiteralPath (Join-Path $residentRoot 'Docs/0.89.0/HostChecks') -Filter result.json -Recurse |
        Where-Object {$_.LastWriteTimeUtc -ge $residentStarted.AddSeconds(-1)} | Sort-Object LastWriteTimeUtc | Select-Object -Last 1
    $residentNative=if($residentEvidence){Get-Content -LiteralPath $residentEvidence.FullName -Raw | ConvertFrom-Json}else{$null}
    $residentResults.Add([pscustomobject]@{Method=$Method;NoGraphics=$NoGraphics;Status=$(if($residentError){'FAIL_OR_BLOCKED'}else{'PASS'});
        Error=$residentError;Evidence=$(if($residentEvidence){$residentEvidence.FullName}else{$null});Native=$residentNative})
    [pscustomobject]@{Version='0.89.0';FullSuite=[bool]$FullSuite;ResumedFrom=$ResumeReport;PlannedMethods=$residentPlan;Methods=$residentResults.ToArray()} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $residentReport 'result.json') -Encoding utf8
    if($residentError -and (!$residentNative -or $residentNative.StopReason)){throw $residentError}
}
if($CaptureNexus){Invoke-ResidentCheck 'V089PlayModeChecks.RunBatch' $false}
if($BuildWindows){
    Invoke-ResidentCheck 'V056DomainChecks.RunBatch' $true
    Invoke-ResidentCheck 'InfiniteGachaBuild.BuildWindowsBatch' $false
}
$residentIndex=0
foreach($residentMethod in $residentPlan){
    $residentIndex++
    if($residentResults.Exists([Predicate[object]]{param($entry) $entry.Method -eq $residentMethod -and $entry.Status -eq 'PASS'})){continue}
    Write-Output ("[{0}/{1}] {2}" -f $residentIndex,$residentPlan.Count,$residentMethod)
    Invoke-ResidentCheck $residentMethod $true
}
if(@($residentResults | Where-Object Status -ne 'PASS').Count){throw "Validation has failures; see $residentReport"}
Write-Output "Resident destination validation passed: $residentReport"
