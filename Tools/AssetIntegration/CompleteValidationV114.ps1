param([Parameter(Mandatory=$true)][string]$InitialRegression)
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskInitial=Get-Content -LiteralPath $InitialRegression -Raw | ConvertFrom-Json
if($taskInitial.Covered -ne $taskInitial.Expected){throw 'Initial suite incomplete; do not automatically repeat a safety-interrupted load.'}
if(@($taskInitial.Methods | Where-Object {-not $_.Passed -and $_.Reason -notmatch '^Unity check failed with exit 1[.]'}).Count){throw 'Safety/preflight/compiler interruptions require separate diagnosis, not retry.'}
$taskInputs=Get-Content -LiteralPath "$taskRoot/Docs/0.114.0/validation-inputs-restored.json" -Raw | ConvertFrom-Json
foreach($taskInput in $taskInputs.Inputs){if((Get-FileHash -LiteralPath $taskInput.Destination).Hash -ne $taskInput.SHA256){throw 'Restored baseline changed.'}}
$taskGolden='Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082/Docs/0.45.4/golden-baseline.json'
$taskMethods=@('V051DomainChecks.RunBatch','V052DomainChecks.RunBatch','V053DomainChecks.RunBatch','V056DomainChecks.RunBatch','V078DomainChecks.RunBatch')
$taskInitialBuild=$taskInitial.Methods | Where-Object Method -eq 'InfiniteGachaBuild.BuildWindowsBatch' | Select-Object -First 1
if(-not $taskInitialBuild){throw 'Initial build entry absent.'}
if(-not $taskInitialBuild.Passed){
    $taskLastBuild=Get-ChildItem -LiteralPath "$taskRoot/Docs/0.114.0/HostChecks" -Directory -Filter '*-InfiniteGachaBuild-BuildWindowsBatch' | Sort-Object Name -Descending | Select-Object -First 1
    if(-not $taskLastBuild -or -not (Select-String -LiteralPath (Join-Path $taskLastBuild.FullName 'unity.log') -Pattern 'Economy gate failed or stale|economy evidence missing' -Quiet)){throw 'Build failure needs separate diagnosis; not the corrected missing-economy-input condition.'}
    # Target was absent at 2026-10-20T14:29:09Z, before this owned initial build.
    $taskFailedTarget=[IO.Path]::GetFullPath("$taskRoot/Builds/InfiniteGacha-v0.114.0-Windows")
    if(-not $taskFailedTarget.StartsWith([IO.Path]::GetFullPath("$taskRoot/Builds")+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe attempt path.'}
    $taskAttempt=Join-Path $taskRoot 'Docs/0.114.0/Attempts/Build-r01'
    if(Test-Path -LiteralPath $taskAttempt){throw 'Never overwrite build attempt.'}
    New-Item -ItemType Directory -Path $taskAttempt | Out-Null
    if(Test-Path -LiteralPath $taskFailedTarget){Move-Item -LiteralPath $taskFailedTarget -Destination (Join-Path $taskAttempt 'Output')}
    if(Test-Path -LiteralPath "$taskRoot/Docs/0.114.0/build-result.txt"){Move-Item -LiteralPath "$taskRoot/Docs/0.114.0/build-result.txt" -Destination (Join-Path $taskAttempt 'build-result.txt')}
    $taskMethods+='InfiniteGachaBuild.BuildWindowsBatch'
}
$taskStart=Get-Date
& "$taskRoot/Tools/InvokeGuardedUnityCheck.ps1" -Method V114DomainChecks.RunBatch -Version 0.114.0 -PreflightOnly
& "$taskRoot/Tools/ValidateTeamPreparationRemake.ps1" -Version 0.114.0 -FullSuite -CaptureUI -BuildWindows -ContinueFunctionalFailures -HistoricalRegistry 'Docs/0.114.0/suite-plan-r02.json' -GoldenBaseline $taskGolden -ResumeLegacyBackup "$taskRoot/Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082" -MinimumFreeDiskGiB 10 -OnlyMethods $taskMethods
$taskRetestFile=Get-ChildItem -LiteralPath "$taskRoot/Docs/0.114.0" -Filter 'regression-*.json' | Where-Object {$_.LastWriteTime -ge $taskStart} | Sort-Object LastWriteTime -Descending | Select-Object -First 1
if(-not $taskRetestFile){throw 'Missing retest report.'}
$taskRetest=Get-Content -LiteralPath $taskRetestFile.FullName -Raw | ConvertFrom-Json
if($taskRetest.Covered -ne $taskMethods.Count -or @($taskRetest.Methods | Where-Object {-not $_.Passed}).Count){throw 'Restored-input/output-folder retest/build not approved.'}
$taskRows=@(foreach($taskRow in $taskInitial.Methods){
    $taskReplacement=$taskRetest.Methods | Where-Object Method -eq $taskRow.Method | Select-Object -First 1
    [pscustomobject]@{Method=$taskRow.Method;Passed=if($taskReplacement){$taskReplacement.Passed}else{$taskRow.Passed};Reason=if($taskReplacement){$taskReplacement.Reason}else{$taskRow.Reason};RetestedAfterRestoredInputs=[bool]$taskReplacement;InitialPassed=$taskRow.Passed}
})
$taskConsolidated="$taskRoot/Docs/0.114.0/regression-consolidated-$([DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss')).json"
[pscustomobject]@{Version='0.114.0';Expected=$taskInitial.Expected;Covered=$taskRows.Count;Methods=$taskRows;InitialRegression=[IO.Path]::GetFullPath($InitialRegression);Retest=$taskRetestFile.FullName;RestorationCertified=($taskInitial.RestorationCertified -and $taskRetest.RestorationCertified);PreservedPresentFiles=$taskRetest.PreservedPresentFiles;Scope='Latest result per method after four verified baselines restored by explicit owner approval; initial failures preserved, not a new all-green round.'} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $taskConsolidated -Encoding utf8
& "$taskRoot/Tools/InvokeRenderingPlayerSmoke.ps1" -Version 0.114.0 -MinimumFreeDiskGiB 10
& "$taskRoot/Tools/AssetIntegration/AuditSwampCityV114.ps1"
& "$taskRoot/Tools/AssetIntegration/SummarizeSwampCityV114.ps1" -Regression $taskConsolidated
Write-Output "Consolidated report: $taskConsolidated"
