param([ValidateSet('Headless','Remaining','FinalCore','RetryIO','RetryTimedIO','Build')][string]$Stage='Headless')
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Set-Location -LiteralPath $taskRoot
$taskGolden='Docs/0.45.4/golden-baseline.json'
if((Get-FileHash -LiteralPath $taskGolden).Hash -ne '27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'){throw 'Frozen golden mismatch.'}
if($Stage -eq 'Build'){
    & Tools/InvokeGuardedUnityCheck.ps1 -Method InfiniteGachaBuild.BuildWindowsBatch -Version 0.115.1 -TimeoutSeconds 900
    return
}
$taskPlan='Docs/0.115.1/suite-plan.json'
if(-not(Test-Path -LiteralPath $taskPlan)){
    $taskJobs=@((Get-Content -LiteralPath 'Docs/0.115.0/suite-plan-r02.json' -Raw|ConvertFrom-Json).Methods)
    $taskJobs+=@('V1151DomainChecks.RunBatch','V1151SaveCompatibilityChecks.RunBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $taskJobs+=@('V1151PlayModeChecks.RunBatch','V1151PlayModeChecks.RunBladesBatch'|ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
    [pscustomobject]@{Version='0.115.1';Scope='Preserved V115 registry plus orientation checks. No inherited test PASS.';Methods=$taskJobs}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath $taskPlan -Encoding utf8
}
$taskBackups=@('Docs/0.115.0/ReportBackups/d8786fb5746e41d0a844d13693150a14','Docs/0.115.0/ReportBackups/736a2d10d6cf492995b9a05911e3c717','Docs/0.115.1/ReportBackups/a94a5a2199dd4bfc9411f88c3e705e0c')
foreach($taskReceipt in Get-ChildItem -LiteralPath 'Docs/0.115.1' -Filter 'regression-*.json'){
    $taskBackup=(Get-Content -LiteralPath $taskReceipt.FullName -Raw|ConvertFrom-Json).SupplementalReportBackup
    if($taskBackup -and $taskBackup -notin $taskBackups){$taskBackups+=@($taskBackup)}
}
if($Stage -in @('Remaining','FinalCore','RetryIO','RetryTimedIO')){
    if((& "$PSScriptRoot/GetTenWeaponsSourceHashV115.ps1") -ne '27873B9D7295759785E841CE64A734F366572657FE64C4A7E59B354DA980E578'){throw 'Runtime/content changed; do not reuse the interrupted run.'}
    if($Stage -eq 'Remaining'){
        $taskPrior=Get-Content -LiteralPath 'Docs/0.115.1/regression-20261020-220855.json' -Raw|ConvertFrom-Json
        $taskPending=@((Get-Content -LiteralPath $taskPlan -Raw|ConvertFrom-Json).Methods|Where-Object {$_.NoGraphics -and $_.Method -notin $taskPrior.Methods.Method}|ForEach-Object {$_.Method})
    }elseif($Stage -eq 'FinalCore'){
        $taskPending=@('GachaDomainChecks.RunBatch','V0454GoldenMasterChecks.RunBatch')
    }elseif($Stage -eq 'RetryTimedIO'){
        # Only after the report-write blockage is demonstrated to have changed.
        # Not a retry after a memory/disk interruption and no timeout is raised.
        $taskPending=@('V080PlayModeChecks.RunHeadlessBatch')
    }else{
        # One explicit retest after the next-day file-write state changed;
        # keep original failed logs and report current mechanics separately.
        $taskPending=@('V054HeadlessChecks.RunBatch','V059DomainChecks.RunBatch','V060DomainChecks.RunBatch','V061DomainChecks.RunBatch','V073DomainChecks.RunBatch','V074DomainChecks.RunBatch','V077PlayModeChecks.RunTouchBatch','V078DomainChecks.RunBatch','V080DomainChecks.RunBatch')
    }
    & Tools/ValidateTeamPreparationRemake.ps1 -Version 0.115.1 -FullSuite -HeadlessOnly -ContinueFunctionalFailures -HistoricalRegistry $taskPlan -GoldenBaseline $taskGolden -ResumeLegacyBackup (Join-Path $taskRoot 'Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082') -AdditionalReportBackups $taskBackups -MinimumFreeDiskGiB 10 -OnlyMethods $taskPending
}else{
    & Tools/ValidateTeamPreparationRemake.ps1 -Version 0.115.1 -FullSuite -HeadlessOnly -ContinueFunctionalFailures -HistoricalRegistry $taskPlan -GoldenBaseline $taskGolden -ResumeLegacyBackup (Join-Path $taskRoot 'Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082') -AdditionalReportBackups $taskBackups -MinimumFreeDiskGiB 10
}
