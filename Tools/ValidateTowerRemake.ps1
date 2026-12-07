param([switch]$SourceOnly,[switch]$FullSuite,[switch]$AffectedSuite,[switch]$CaptureUI,[switch]$BuildWindows,[switch]$HeadlessOnly,[string]$Version='0.99.1')
$ErrorActionPreference='Stop'
$towerProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
& (Join-Path $PSScriptRoot 'TestTowerRemakeSource.ps1') -Version $Version
if($SourceOnly){return}
# Delegation to the existing sequential registry preserves older report files.
# No retry or higher guard budget after any memory/disk/compiler interruption.
if($FullSuite -or $AffectedSuite){
    & (Join-Path $PSScriptRoot 'ValidateTeamPreparationRemake.ps1') -Version $Version -FullSuite:$FullSuite -AffectedSuite:$AffectedSuite -CaptureUI:$CaptureUI -HeadlessOnly:$HeadlessOnly
}else{& (Join-Path $PSScriptRoot 'CompileHeroRosterManaged.ps1') -Version $Version}
$towerJobs=@([pscustomobject]@{Method='V099DomainChecks.RunPolishBatch';NoGraphics=$true},[pscustomobject]@{Method='V0991DomainChecks.RunBatch';NoGraphics=$true},[pscustomobject]@{Method='V099PlayModeChecks.RunPolishHeadlessBatch';NoGraphics=$true})
if($CaptureUI -and -not $HeadlessOnly){$towerJobs+=[pscustomobject]@{Method='V099PlayModeChecks.RunPolishBatch';NoGraphics=$false}}
if($BuildWindows -and -not $HeadlessOnly){$towerJobs+=[pscustomobject]@{Method='InfiniteGachaBuild.BuildWindowsBatch';NoGraphics=$false}}
$towerResults=[Collections.Generic.List[object]]::new();$towerStamp=Get-Date -Format 'yyyyMMdd-HHmmss'
try{
    foreach($towerJob in $towerJobs){
        try{
            & (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Project $towerProject -Method $towerJob.Method -Version $Version -NoGraphics:$towerJob.NoGraphics -TimeoutSeconds 900
            $towerResults.Add([pscustomobject]@{Method=$towerJob.Method;Passed=$true})
        }catch{$towerResults.Add([pscustomobject]@{Method=$towerJob.Method;Passed=$false;Reason=$_.Exception.Message});throw}
    }
}finally{
    [pscustomobject]@{Version=$Version;Utc=[DateTime]::UtcNow.ToString('o');Expected=$towerJobs.Count;Covered=$towerResults.Count;HeadlessOnly=[bool]$HeadlessOnly;Scope='New Tower checks; historical coverage is reported separately by the registered team runner. Never a device certification.';Methods=@($towerResults)}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $towerProject "Docs/$Version/tower-regression-$towerStamp.json") -Encoding UTF8
}
