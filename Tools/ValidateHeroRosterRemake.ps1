param([switch]$FullSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$NoGraphicsBuild)
$ErrorActionPreference='Stop'
$rosterRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$rosterGuard=Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1'
$rosterMethods=@('V091DomainChecks.RunBatch','V091PlayModeChecks.RunHeadlessBatch','V068DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch','GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
if($FullSuite){
    $rosterPrevious=Get-Content -LiteralPath (Join-Path $rosterRoot 'Docs/0.89.0/regression-final.json') -Raw | ConvertFrom-Json
    $rosterMethods+=@($rosterPrevious.methods | Where-Object noGraphics | ForEach-Object method)
    $rosterMethods+=@('V090DomainChecks.RunBatch','V0901DomainChecks.RunBatch')
}
$rosterPlan=@($rosterMethods | Select-Object -Unique)
$rosterReport=Join-Path $rosterRoot ('Docs/0.91.0/Regression-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $rosterReport -Force | Out-Null
$rosterResults=[Collections.Generic.List[object]]::new()
function Invoke-RosterCheck([string]$Method,[bool]$NoGraphics){
    $rosterStarted=[DateTime]::UtcNow;$rosterFailure=$null
    try{ & $rosterGuard -Project $rosterRoot -Method $Method -Version '0.91.0' -NoGraphics:$NoGraphics -TimeoutSeconds 600 }
    catch{$rosterFailure=$_.Exception.Message}
    $rosterEvidence=Get-ChildItem -LiteralPath (Join-Path $rosterRoot 'Docs/0.91.0/HostChecks') -Filter result.json -Recurse -ErrorAction SilentlyContinue |
        Where-Object {$_.LastWriteTimeUtc -ge $rosterStarted.AddSeconds(-1)} | Sort-Object LastWriteTimeUtc | Select-Object -Last 1
    $rosterNative=if($rosterEvidence){Get-Content -LiteralPath $rosterEvidence.FullName -Raw | ConvertFrom-Json}else{$null}
    $rosterResults.Add([pscustomobject]@{Method=$Method;NoGraphics=$NoGraphics;Status=$(if($rosterFailure){'FAIL_OR_BLOCKED'}else{'PASS'});Error=$rosterFailure;Native=$rosterNative})
    [pscustomobject]@{Version='0.91.0';FullSuite=[bool]$FullSuite;Plan=$rosterPlan;Methods=$rosterResults.ToArray()} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $rosterReport 'result.json') -Encoding utf8
    if($rosterFailure){throw $rosterFailure} # no retry, never relax the guard
}
foreach($rosterMethod in $rosterPlan){Invoke-RosterCheck $rosterMethod $true}
if($CaptureUI){Invoke-RosterCheck 'V091PlayModeChecks.RunBatch' $false}
if($BuildWindows){
    Invoke-RosterCheck 'V056DomainChecks.RunBatch' $true
    Invoke-RosterCheck 'InfiniteGachaBuild.BuildWindowsBatch' ([bool]$NoGraphicsBuild)
}
Write-Output "Hero roster validation complete: $rosterReport"
