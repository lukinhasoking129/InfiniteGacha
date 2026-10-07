param([string]$Version='0.92.1')
$ErrorActionPreference='Stop'
$inventoryReportRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$inventoryReportFolder=Join-Path $inventoryReportRoot "Docs/$Version"
$inventoryOldReport=Get-Content -LiteralPath (Join-Path $inventoryReportRoot 'Docs/0.89.0/regression-final.json') -Raw|ConvertFrom-Json
$inventoryExpected=@('V0921DomainChecks.RunBatch','V092DomainChecks.RunPolishBatch','V092PlayModeChecks.RunPolishHeadlessBatch','V0454GoldenMasterChecks.RunBatch')
$inventoryExpected+=@($inventoryOldReport.methods|Where-Object noGraphics|ForEach-Object method)
$inventoryExpected+=@('V090DomainChecks.RunBatch','V0901DomainChecks.RunBatch','V091DomainChecks.RunBatch','V0911DomainChecks.RunBatch','V0912DomainChecks.RunBatch','V091PlayModeChecks.RunHeadlessBatch','V091PlayModeChecks.RunPolishHeadlessBatch','V0912PlayModeChecks.RunHeadlessBatch','V092PlayModeChecks.RunPolishBatch','InfiniteGachaBuild.BuildWindowsBatch')
$inventoryAttempts=@(Get-ChildItem -LiteralPath (Join-Path $inventoryReportFolder 'HostChecks') -Filter result.json -Recurse|ForEach-Object {
    $inventoryResult=Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json
    [pscustomobject]@{Method=$inventoryResult.Method;Stamp=$_.Directory.Name;ExitCode=$inventoryResult.ExitCode;StopReason=$inventoryResult.StopReason;NoGraphics=$inventoryResult.NoGraphics;ElapsedSeconds=$inventoryResult.ElapsedSeconds;Evidence="HostChecks/$($_.Directory.Name)/result.json"}
})
$inventoryLatest=@($inventoryAttempts|Group-Object Method|ForEach-Object {$_.Group|Sort-Object Stamp -Descending|Select-Object -First 1}|Sort-Object Method)
$inventoryMissing=@($inventoryExpected|Select-Object -Unique|Where-Object {$_ -notin $inventoryLatest.Method})
$inventoryFailures=@($inventoryLatest|Where-Object {$_.ExitCode -ne 0 -or $_.StopReason})
$inventorySamples=@(Get-ChildItem -LiteralPath (Join-Path $inventoryReportFolder 'HostChecks') -Filter host.csv -Recurse|ForEach-Object {Import-Csv -LiteralPath $_.FullName})
$inventoryReport=[ordered]@{Version=$Version;CreatedUtc=[DateTime]::UtcNow.ToString('o');Scope='Historical headless suite + inventory graphical fixtures + Windows build; not device certification';ExpectedCount=@($inventoryExpected|Select-Object -Unique).Count;LatestCount=$inventoryLatest.Count;Missing=$inventoryMissing;Failures=$inventoryFailures;Methods=$inventoryLatest;EarlierFailedAttempts=@($inventoryAttempts|Where-Object {$_.ExitCode -ne 0});HostSamples=$inventorySamples.Count}
if($inventorySamples.Count){
    $inventoryReport.HostMinAvailableMB=($inventorySamples|Measure-Object AvailableMB -Minimum).Minimum
    $inventoryReport.HostMaxCommitPercent=($inventorySamples|Measure-Object CommitPercent -Maximum).Maximum
    $inventoryReport.HostMaxUnityPrivateMB=($inventorySamples|Measure-Object UnityPrivateMB -Maximum).Maximum
}
$inventoryReport|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $inventoryReportFolder 'regression-final.json') -Encoding utf8
$inventoryLatest|Export-Csv -LiteralPath (Join-Path $inventoryReportFolder 'regression-final.csv') -NoTypeInformation -Encoding utf8
$inventoryBuildJob=$inventoryLatest|Where-Object {$_.Method -eq 'InfiniteGachaBuild.BuildWindowsBatch'}|Select-Object -First 1
if($inventoryBuildJob){
    $inventoryBuildResult=Get-Content -LiteralPath (Join-Path $inventoryReportFolder $inventoryBuildJob.Evidence) -Raw|ConvertFrom-Json
    $inventoryBuildLine=Select-String -LiteralPath $inventoryBuildResult.Log -SimpleMatch "[Build v$Version]"|Select-Object -Last 1
    @($inventoryBuildLine.Line,"Native command exit: $($inventoryBuildJob.ExitCode)","Evidence: $($inventoryBuildJob.Evidence)",'Compilation only: player FPS/device validation not measured.')|Set-Content -LiteralPath (Join-Path $inventoryReportFolder 'build-result.txt') -Encoding utf8
}
$inventoryPerformance=@(Import-Csv -LiteralPath (Join-Path $inventoryReportFolder 'ui-benchmark.csv'))
$inventoryPerfSummary=@($inventoryPerformance|Group-Object equipment_instances,operation|ForEach-Object {
    $inventoryMeasurements=$_.Group|Measure-Object elapsed_ms -Minimum -Maximum -Average
    [pscustomobject]@{Instances=$_.Group[0].equipment_instances;Operation=$_.Group[0].operation;Samples=$_.Count;MinMs=$inventoryMeasurements.Minimum;MaxMs=$inventoryMeasurements.Maximum;AverageMs=$inventoryMeasurements.Average;MaxActiveCells=($_.Group|Measure-Object active_cells -Maximum).Maximum;AllocationMeasured=$false;Scope='Editor UI call, not frame or player'}
})
$inventoryPerfSummary|Export-Csv -LiteralPath (Join-Path $inventoryReportFolder 'performance-summary.csv') -NoTypeInformation -Encoding utf8
$inventorySavePaths=@('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',(Join-Path $inventoryReportRoot 'Docs/0.45.4/golden-baseline.json'),(Join-Path $inventoryReportRoot 'Docs/Source/Mecanicas_a_gerar.docx'))
$inventorySavePaths|ForEach-Object {Get-FileHash -LiteralPath $_ -Algorithm SHA256|Select-Object Path,Hash}|Export-Csv -LiteralPath (Join-Path $inventoryReportFolder 'preservation-final.csv') -NoTypeInformation -Encoding utf8
Write-Output "Expected $($inventoryReport.ExpectedCount); latest $($inventoryReport.LatestCount); missing $($inventoryMissing.Count); failed $($inventoryFailures.Count)."
if($inventoryMissing.Count -or $inventoryFailures.Count){throw 'Incomplete validation; inspect regression-final.json. Earlier failed attempts remain recorded.'}
