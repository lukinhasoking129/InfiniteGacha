param()
$ErrorActionPreference='Stop'
$taskRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskFrozen='29805242E03FBEAA78423F88CB2C98103F5A2352B366964BB8D0968B9CC00542'
if((Get-FileHash -LiteralPath "$taskRoot/Docs/0.71.0/Baseline/dungeons.json").Hash -ne $taskFrozen){throw 'Frozen dungeon baseline mismatch.'}
$taskAttempt="$taskRoot/Docs/0.114.0/Attempts/Economy-r02"
if(Test-Path -LiteralPath $taskAttempt){throw 'Never overwrite previous economy evidence.'}
New-Item -ItemType Directory -Path $taskAttempt | Out-Null
foreach($taskName in @('result.json','deterministic-trace.txt')){
    $taskExisting="$taskRoot/Docs/Economy/v0.114.0/$taskName"
    if(Test-Path -LiteralPath $taskExisting){[IO.File]::Copy($taskExisting,"$taskAttempt/$taskName",$false)}
}
$taskMethods=@(
    'V051DomainChecks.RunBatch','V056DomainChecks.RunBatch',
    'V054PlayModeChecks.RunFreshBatch','V054PlayModeChecks.RunFreshTouchBatch',
    'V113SaveCompatibilityChecks.RunBatch','V114DomainChecks.RunBatch',
    'V114SaveCompatibilityChecks.RunBatch','V113PlayModeChecks.RunBatch',
    'V113PlayModeChecks.RunArenaBatch','V114PlayModeChecks.RunBatch',
    'V114PlayModeChecks.RunSwampArenaBatch','V114PlayModeChecks.RunCityArenaBatch',
    'V114PlayModeChecks.RunSwampHighResolutionBatch','V114PlayModeChecks.RunCityHighResolutionBatch')
& "$taskRoot/Tools/ValidateTeamPreparationRemake.ps1" -Version 0.114.0 -FullSuite -CaptureUI -BuildWindows -ContinueFunctionalFailures -HistoricalRegistry 'Docs/0.114.0/suite-plan-r02.json' -GoldenBaseline 'Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082/Docs/0.45.4/golden-baseline.json' -ResumeLegacyBackup "$taskRoot/Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082" -MinimumFreeDiskGiB 10 -OnlyMethods $taskMethods
