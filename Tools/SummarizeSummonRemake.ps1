param([string]$Version='0.93.0')
$ErrorActionPreference='Stop'
$summonReportRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$summonReportFolder=Join-Path $summonReportRoot "Docs/$Version"
$summonOldReport=Get-Content -LiteralPath (Join-Path $summonReportRoot 'Docs/0.92.1/regression-final.json') -Raw|ConvertFrom-Json
$summonExpected=@('V093DomainChecks.RunBatch','V093PlayModeChecks.RunHeadlessBatch','V0454GoldenMasterChecks.RunBatch')
$summonExpected+=@($summonOldReport.Methods|Where-Object NoGraphics|ForEach-Object Method)
$summonExpected+=@('V065PlayModeChecks.RunBatch','V093PlayModeChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch')
$summonAttempts=@(Get-ChildItem -LiteralPath (Join-Path $summonReportFolder 'HostChecks') -Filter result.json -Recurse|ForEach-Object {
    $summonResult=Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json
    [pscustomobject]@{Method=$summonResult.Method;Stamp=$_.Directory.Name;ExitCode=$summonResult.ExitCode;StopReason=$summonResult.StopReason;NoGraphics=$summonResult.NoGraphics;ElapsedSeconds=$summonResult.ElapsedSeconds;Evidence="HostChecks/$($_.Directory.Name)/result.json"}
})
$summonLatest=@($summonAttempts|Group-Object Method|ForEach-Object {$_.Group|Sort-Object Stamp -Descending|Select-Object -First 1}|Sort-Object Method)
$summonMissing=@($summonExpected|Select-Object -Unique|Where-Object {$_ -notin $summonLatest.Method})
$summonFailures=@($summonLatest|Where-Object {$_.ExitCode -ne 0 -or $_.StopReason})
$summonSamples=@(Get-ChildItem -LiteralPath (Join-Path $summonReportFolder 'HostChecks') -Filter host.csv -Recurse|ForEach-Object {Import-Csv -LiteralPath $_.FullName})
$summonReport=[ordered]@{Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Scope='Historical headless suite + V065 and V093 summoning graphical fixtures + Windows build; not all historical graphical tests or device certification';ExpectedCount=@($summonExpected|Select-Object -Unique).Count;LatestCount=$summonLatest.Count;Missing=$summonMissing;Failures=$summonFailures;Methods=$summonLatest;EarlierFailedAttempts=@($summonAttempts|Where-Object {$_.ExitCode -ne 0});HostSamples=$summonSamples.Count}
if($summonSamples.Count){
    $summonReport.HostMinAvailableMB=($summonSamples|Measure-Object AvailableMB -Minimum).Minimum
    $summonReport.HostMaxCommitPercent=($summonSamples|Measure-Object CommitPercent -Maximum).Maximum
    $summonReport.HostMaxUnityPrivateMB=($summonSamples|Measure-Object UnityPrivateMB -Maximum).Maximum
}
$summonReport|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $summonReportFolder 'regression-final.json') -Encoding utf8
$summonLatest|Export-Csv -LiteralPath (Join-Path $summonReportFolder 'regression-final.csv') -NoTypeInformation -Encoding utf8
$summonBuildJob=$summonLatest|Where-Object {$_.Method -eq 'InfiniteGachaBuild.BuildWindowsBatch'}|Select-Object -First 1
if($summonBuildJob){
    $summonBuildResult=Get-Content -LiteralPath (Join-Path $summonReportFolder $summonBuildJob.Evidence) -Raw|ConvertFrom-Json
    $summonBuildLine=Select-String -LiteralPath $summonBuildResult.Log -SimpleMatch "[Build v$Version]"|Select-Object -Last 1
    @($summonBuildLine.Line,"Native command exit: $($summonBuildJob.ExitCode)","Evidence: $($summonBuildJob.Evidence)",'Compilation only: player FPS/device validation not measured.')|Set-Content -LiteralPath (Join-Path $summonReportFolder 'build-result.txt') -Encoding utf8
}
$summonSavePaths=@('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',(Join-Path $summonReportRoot 'Docs/0.45.4/golden-baseline.json'),(Join-Path $summonReportRoot 'Docs/Source/Mecanicas_a_gerar.docx'))
$summonSavePaths|ForEach-Object {Get-FileHash -LiteralPath $_ -Algorithm SHA256|Select-Object Path,Hash}|Export-Csv -LiteralPath (Join-Path $summonReportFolder 'preservation-final.csv') -NoTypeInformation -Encoding utf8
Write-Output "Expected $($summonReport.ExpectedCount); latest $($summonReport.LatestCount); missing $($summonMissing.Count); failed $($summonFailures.Count)."
if($summonMissing.Count -or $summonFailures.Count){throw 'Incomplete validation; inspect regression-final.json. Earlier failed attempts remain recorded.'}
