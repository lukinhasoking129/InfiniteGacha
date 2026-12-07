param([switch]$PlanOnly,[string]$ResumeFromStamp,[string[]]$OnlyMethods,[ValidateRange(6,20)][int]$MinimumFreeDiskGiB=10,[string[]]$AdditionalReportBackups)
$ErrorActionPreference='Stop'
$taskPlan='Docs/0.115.0/suite-plan-r02.json'
$taskGolden='Docs/0.45.4/golden-baseline.json'
if((Get-FileHash -LiteralPath $taskGolden).Hash -ne '27BF797A31A987089DB2EF2975A75E809BCE7C6D2978CB12963DB337C2CECF11'){throw 'Frozen golden mismatch.'}
if(-not (Test-Path -LiteralPath $taskPlan)){
    $taskJobs=@((Get-Content Docs/0.114.0/suite-plan-r02.json -Raw | ConvertFrom-Json).Methods)
    $taskJobs+=@('V115DomainChecks.RunBatch','V115SaveCompatibilityChecks.RunBatch' | ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$true}})
    $taskJobs+=@('V115PlayModeChecks.RunBatch','V115PlayModeChecks.RunBladesBatch','V115PlayModeChecks.RunHighResolutionBatch','V115PlayModeChecks.RunAspectsBatch' | ForEach-Object {[pscustomobject]@{Method=$_;NoGraphics=$false}})
    $taskSeen=[Collections.Generic.HashSet[string]]::new()
    $taskJobs=@($taskJobs | Where-Object {$taskSeen.Add($_.Method)})
    [pscustomobject]@{Version='0.115.0';Scope='Previous registered suite plus six new checks; no inherited PASS from v114';Methods=$taskJobs} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $taskPlan -Encoding utf8
}
if($PlanOnly){Write-Output 'Plan ready; no validation launched.';return}
if($ResumeFromStamp -or $OnlyMethods){
    $taskFrozen=& "$PSScriptRoot/GetTenWeaponsSourceHashV115.ps1"
    if($taskFrozen -ne '601A3123DBF20A94A14EA8BCCBCEB378D9812AAC090FE66232C680DA5C01EF7F'){throw 'Runtime/content changed; do not reuse the interrupted run.'}
}
& Tools/ValidateTeamPreparationRemake.ps1 -Version 0.115.0 -FullSuite -CaptureUI -BuildWindows -ContinueFunctionalFailures -HistoricalRegistry $taskPlan -GoldenBaseline $taskGolden -ResumeLegacyBackup 'C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/InfiniteGacha/Docs/0.113.0/ReportBackups/b6cbb51fcea1406baf16536553490082' -AdditionalReportBackups $AdditionalReportBackups -MinimumFreeDiskGiB $MinimumFreeDiskGiB -ResumeFromStamp $ResumeFromStamp -OnlyMethods $OnlyMethods
