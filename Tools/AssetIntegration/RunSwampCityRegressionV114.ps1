param([switch]$PlanOnly,[string]$ResumeFromStamp)
$ErrorActionPreference='Stop'
$taskPlan='Docs/0.114.0/suite-plan-r02.json'
$taskGolden='Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082/Docs/0.45.4/golden-baseline.json'
if((Get-FileHash -LiteralPath $taskGolden).Hash -ne '27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'){throw 'Golden frozen baseline changed.'}
if(-not (Test-Path -LiteralPath $taskPlan)){
    $taskRegistry=Get-Content Docs/0.113.0/suite-plan.json -Raw | ConvertFrom-Json
    $taskJobs=@($taskRegistry.Methods)
    $taskJobs+=@('V113DomainChecks.RunBatch','V113SaveCompatibilityChecks.RunBatch','V114DomainChecks.RunBatch','V114SaveCompatibilityChecks.RunBatch' | ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $taskJobs+=@('V113PlayModeChecks.RunBatch','V113PlayModeChecks.RunArenaBatch','V114PlayModeChecks.RunBatch','V114PlayModeChecks.RunSwampArenaBatch','V114PlayModeChecks.RunCityArenaBatch','V114PlayModeChecks.RunSwampHighResolutionBatch','V114PlayModeChecks.RunCityHighResolutionBatch' | ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
    $taskSeen=[Collections.Generic.HashSet[string]]::new()
    $taskJobs=@($taskJobs | Where-Object {$taskSeen.Add($_.Method)})
    [pscustomobject]@{Version='0.114.0';Source='Docs/0.113.0/suite-plan.json';Scope='Full registered regression, previous plus V113/V114; no inherited PASS.';Methods=$taskJobs} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskPlan -Encoding utf8
    Write-Output "Registered $($taskJobs.Count) methods before Windows build."
}
if($PlanOnly){return}
& Tools/ValidateTeamPreparationRemake.ps1 -Version 0.114.0 -FullSuite -CaptureUI -BuildWindows -ContinueFunctionalFailures -HistoricalRegistry $taskPlan -GoldenBaseline $taskGolden -ResumeLegacyBackup 'C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha/Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082' -MinimumFreeDiskGiB 10 -ResumeFromStamp $ResumeFromStamp
