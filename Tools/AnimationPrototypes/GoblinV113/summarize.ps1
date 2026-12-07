param([string]$Output='Docs/0.113.0/validation-summary-final.json')
$ErrorActionPreference='Stop'
if(Test-Path -LiteralPath $Output){throw 'Never overwrite a validation summary'}
$taskPrevious=Get-Content Docs/0.111.0/regression-20261014-211705.json -Raw | ConvertFrom-Json
$taskSeriesFile=Get-ChildItem Docs/0.113.0 -Filter 'regression-*.json' | Sort-Object Name | Select-Object -Last 1
$taskSeries=Get-Content $taskSeriesFile.FullName -Raw | ConvertFrom-Json
$taskRuns=@(Get-ChildItem Docs/0.113.0/HostChecks -Directory | Sort-Object Name | ForEach-Object {
    $taskPath=Join-Path $_.FullName 'result.json'
    if(Test-Path -LiteralPath $taskPath){Get-Content -LiteralPath $taskPath -Raw | ConvertFrom-Json}
})
$taskLatest=@($taskRuns | Group-Object Method | ForEach-Object {$_.Group | Select-Object -Last 1})
$taskFailures=@(foreach($taskFailure in $taskSeries.Methods | Where-Object {-not $_.Passed}){
    $taskNow=$taskLatest | Where-Object Method -eq $taskFailure.Method | Select-Object -Last 1
    $taskOld=$taskPrevious.Methods | Where-Object Method -eq $taskFailure.Method | Select-Object -First 1
    $taskMessage=if($taskNow -and (Test-Path -LiteralPath $taskNow.Log)){
        (Select-String -LiteralPath $taskNow.Log -Pattern '^[A-Za-z0-9_.]*Exception: .+' | Select-Object -First 1).Line
    }else{$null}
    [pscustomobject]@{Method=$taskFailure.Method;CurrentMessage=$taskMessage;FailedInPreviousSeries=($null -ne $taskOld -and -not $taskOld.Passed);PreviousReason=$taskOld.Reason;CurrentLog=$taskNow.Log}
})
$taskAudit=if(Test-Path Docs/0.113.0/preservation-after.json){Get-Content Docs/0.113.0/preservation-after.json -Raw | ConvertFrom-Json}else{@()}
$taskVideo='Docs/0.113.0/Video-r04/Goblin-integrado-Unity.mp4'
$taskSummary=[pscustomobject]@{
    Branch=(git branch --show-current);Version='0.113.0';CreatedUtc=[DateTime]::UtcNow.ToString('o')
    Scope='Approved goblin/Sword only. Individual fixture assertions are not independent scenarios. No mobile certification.'
    Series=[pscustomobject]@{Report=$taskSeriesFile.FullName;Expected=$taskSeries.Expected;Covered=$taskSeries.Covered;Passed=@($taskSeries.Methods|Where-Object Passed).Count;Failed=@($taskFailures).Count;RestorationCertified=$taskSeries.RestorationCertified;Failures=$taskFailures}
    LatestNative=$taskLatest;InterruptedAttempts=@($taskRuns|Where-Object StopReason)
    Preservation=[pscustomobject]@{Count=@($taskAudit).Count;Equal=@($taskAudit|Where-Object Equal).Count;Different=@($taskAudit|Where-Object {-not $_.Equal})}
    FinalVideo=if(Test-Path -LiteralPath $taskVideo){[pscustomobject]@{Path=[IO.Path]::GetFullPath($taskVideo);SHA256=(Get-FileHash -LiteralPath $taskVideo).Hash;Bytes=(Get-Item -LiteralPath $taskVideo).Length}}else{$null}
}
$taskSummary | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $Output -Encoding utf8
Write-Output "Validation summary: $Output"
