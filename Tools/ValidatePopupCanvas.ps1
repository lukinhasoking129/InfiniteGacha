param([switch]$FullSuite,[switch]$BuildWindows,[switch]$NoGraphicsBuild,[switch]$CaptureUI)
$ErrorActionPreference='Stop'
$popupRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$popupGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
$popupMethods=@('V0861DomainChecks.RunBatch','V085DomainChecks.RunBatch','V0861PlayModeChecks.RunHeadlessBatch',
    'GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $popupBaseline=Get-Content -LiteralPath (Join-Path $popupRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
    $popupMethods+=@($popupBaseline.methods | Where-Object noGraphics | ForEach-Object method)
    $popupMethods+=@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch',
        'V083DomainChecks.RunBatch','V083PlayModeChecks.RunHeadlessBatch','V084DomainChecks.RunBatch',
        'V084PlayModeChecks.RunHeadlessBatch','V086DomainChecks.RunBatch','V086PlayModeChecks.RunHeadlessBatch')
}
$popupPlan=@($popupMethods | Select-Object -Unique)
$popupResults=[Collections.Generic.List[object]]::new()
$popupReport=Join-Path $popupRoot ('Docs/0.86.1/Regression-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $popupReport -Force | Out-Null
function Invoke-PopupCheck([string]$Method,[bool]$NoGraphics){
    $popupStarted=[DateTime]::UtcNow
    $popupError=$null
    try{
        $popupExtra=@{}; if($Method.StartsWith('V083PlayModeChecks')){$popupExtra.ResidentTrafficStress=$true}
        & $popupGuard -Project $popupRoot -Method $Method -Version '0.86.1' -NoGraphics:$NoGraphics -TimeoutSeconds 600 @popupExtra
    }catch{$popupError=$_.Exception.Message}
    $popupEvidence=Get-ChildItem -LiteralPath (Join-Path $popupRoot 'Docs/0.86.1/HostChecks') -Filter result.json -Recurse |
        Where-Object {$_.LastWriteTimeUtc -ge $popupStarted.AddSeconds(-1)} | Sort-Object LastWriteTimeUtc | Select-Object -Last 1
    $popupNative=if($popupEvidence){Get-Content -LiteralPath $popupEvidence.FullName -Raw | ConvertFrom-Json}else{$null}
    $popupResults.Add([pscustomobject]@{Method=$Method;NoGraphics=$NoGraphics;Status=$(if($popupError){'FAIL_OR_BLOCKED'}else{'PASS'});
        Error=$popupError;Evidence=$(if($popupEvidence){$popupEvidence.FullName}else{$null});Native=$popupNative})
    [pscustomobject]@{Version='0.86.1';FullSuite=[bool]$FullSuite;PlannedMethods=$popupPlan;Methods=$popupResults.ToArray()} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $popupReport 'result.json') -Encoding utf8
    # Functional failures are recorded, then remaining checks continue. A host
    # safety/preflight stop ends the suite; never raise limits or kill user apps.
    if($popupError -and (!$popupNative -or $popupNative.StopReason)){throw $popupError}
}
foreach($popupMethod in $popupPlan){
    Write-Output ("[{0}/{1}] {2}" -f ($popupResults.Count+1),$popupPlan.Count,$popupMethod)
    Invoke-PopupCheck $popupMethod $true
}
if($CaptureUI){Invoke-PopupCheck 'V085PlayModeChecks.RunBatch' $false}
if($BuildWindows){Invoke-PopupCheck 'InfiniteGachaBuild.BuildWindowsBatch' ([bool]$NoGraphicsBuild)}
if(@($popupResults | Where-Object Status -ne 'PASS').Count){throw "Validation has failures; see $popupReport"}
Write-Output "Popup Canvas validation passed: $popupReport"
