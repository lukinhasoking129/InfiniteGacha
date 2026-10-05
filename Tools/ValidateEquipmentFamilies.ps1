param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$NoGraphicsBuild)
$ErrorActionPreference='Stop'
$familyRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$familyGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
$familyMethods=@('V088DomainChecks.RunBatch','V088PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $familyBaseline=Get-Content -LiteralPath (Join-Path $familyRoot 'Docs/0.87.0/regression-final.json') -Raw | ConvertFrom-Json
    $familyMethods+=@($familyBaseline.methods | Where-Object noGraphics | ForEach-Object method)

}
$familyPlan=@($familyMethods | Select-Object -Unique)
$familyResults=[Collections.Generic.List[object]]::new()
$familyReport=Join-Path $familyRoot ('Docs/0.88.0/Regression-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $familyReport -Force | Out-Null
function Invoke-FamilyCheck([string]$Method,[bool]$NoGraphics){
    $familyStarted=[DateTime]::UtcNow;$familyError=$null
    try{
        $familyExtra=@{};if($Method.StartsWith('V083PlayModeChecks')){$familyExtra.ResidentTrafficStress=$true}
        & $familyGuard -Project $familyRoot -Method $Method -Version '0.88.0' -NoGraphics:$NoGraphics -TimeoutSeconds 600 @familyExtra
    }catch{$familyError=$_.Exception.Message}
    $familyEvidence=Get-ChildItem -LiteralPath (Join-Path $familyRoot 'Docs/0.88.0/HostChecks') -Filter result.json -Recurse |
        Where-Object {$_.LastWriteTimeUtc -ge $familyStarted.AddSeconds(-1)} | Sort-Object LastWriteTimeUtc | Select-Object -Last 1
    $familyNative=if($familyEvidence){Get-Content -LiteralPath $familyEvidence.FullName -Raw | ConvertFrom-Json}else{$null}
    $familyResults.Add([pscustomobject]@{Method=$Method;NoGraphics=$NoGraphics;Status=$(if($familyError){'FAIL_OR_BLOCKED'}else{'PASS'});
        Error=$familyError;Evidence=$(if($familyEvidence){$familyEvidence.FullName}else{$null});Native=$familyNative})
    [pscustomobject]@{Version='0.88.0';FullSuite=[bool]$FullSuite;PlannedMethods=$familyPlan;Methods=$familyResults.ToArray()} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $familyReport 'result.json') -Encoding utf8
    if($familyError -and (!$familyNative -or $familyNative.StopReason)){throw $familyError}
}
# Capture only the equipment-family filters; never restarts the global graphics suite.
if($CaptureUI){Invoke-FamilyCheck 'V088PlayModeChecks.RunBatch' $false}
if($BuildWindows){
    # The existing build gate requires fresh economy evidence for this version.
    Invoke-FamilyCheck 'V056DomainChecks.RunBatch' $true
    Invoke-FamilyCheck 'InfiniteGachaBuild.BuildWindowsBatch' ([bool]$NoGraphicsBuild)
}
$familyIndex=0
foreach($familyMethod in $familyPlan){
    $familyIndex++
    if($familyResults.Exists([Predicate[object]]{param($entry) $entry.Method -eq $familyMethod -and $entry.Status -eq 'PASS'})){continue}
    Write-Output ("[{0}/{1}] {2}" -f $familyIndex,$familyPlan.Count,$familyMethod)
    Invoke-FamilyCheck $familyMethod $true
}
if(@($familyResults | Where-Object Status -ne 'PASS').Count){throw "Validation has failures; see $familyReport"}
Write-Output "Equipment family validation passed: $familyReport"
