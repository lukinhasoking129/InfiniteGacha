param()
$ErrorActionPreference='Stop'
$residentFinalRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$residentFinalFolder=Join-Path $residentFinalRoot 'Docs/0.89.0'
if(@(Get-Process Unity -ErrorAction SilentlyContinue).Count){throw 'Wait for guarded Unity checks to finish.'}
$residentFinalExecutions=@(foreach($f in Get-ChildItem (Join-Path $residentFinalFolder 'HostChecks') -Filter result.json -Recurse){
    $r=Get-Content -LiteralPath $f.FullName -Raw | ConvertFrom-Json
    [pscustomobject]@{Method=$r.Method;Stamp=$f.Directory.Name;ExitCode=$r.ExitCode;StopReason=$r.StopReason;
        NoGraphics=$r.NoGraphics;ElapsedSeconds=$r.ElapsedSeconds;Evidence='HostChecks/'+$f.Directory.Name+'/result.json'}
})
$residentFinalDiagnostic=@('V089TrafficProbe.RunBaselineBatch','V089PlayModeChecks.RunBaselineBatch')
$residentFinalMethods=@($residentFinalExecutions | Where-Object {$_.Method -notin $residentFinalDiagnostic} |
    Group-Object Method | ForEach-Object {$_.Group | Sort-Object Stamp | Select-Object -Last 1} | Sort-Object Method)
$residentFinalPrior=Get-Content (Join-Path $residentFinalRoot 'Docs/0.88.0/regression-final.json') -Raw | ConvertFrom-Json
$residentFinalExpected=@(@($residentFinalPrior.Methods | Where-Object NoGraphics | ForEach-Object Method)+
    @('V089DomainChecks.RunBatch','V089PlayModeChecks.RunHeadlessBatch','V089PlayModeChecks.RunBatch','InfiniteGachaBuild.BuildWindowsBatch') | Select-Object -Unique)
$residentFinalMissing=@($residentFinalExpected | Where-Object {$_ -notin $residentFinalMethods.Method})
$residentFinalFailures=@($residentFinalMethods | Where-Object {$_.ExitCode -ne 0 -or $_.StopReason})
$residentFinalMemory=@(Get-ChildItem (Join-Path $residentFinalFolder 'HostChecks') -Filter host.csv -Recurse |
    ForEach-Object {Import-Csv -LiteralPath $_.FullName})
$residentFinalHashes=@(foreach($p in @('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json',
    'C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',
    (Join-Path $residentFinalRoot 'Docs/0.45.4/golden-baseline.json'))){
    [pscustomobject]@{File=[IO.Path]::GetFileName($p);Sha256=(Get-FileHash -LiteralPath $p).Hash}
})
$residentFinalReport=[pscustomobject]@{Version='0.89.0';DateUtc=[DateTime]::UtcNow.ToString('o');
    TotalExecutions=$residentFinalExecutions.Count;UniqueMethods=$residentFinalMethods.Count;
    HeadlessMethods=@($residentFinalMethods | Where-Object NoGraphics).Count;
    LatestFailures=$residentFinalFailures.Count;MissingMethods=$residentFinalMissing;
    FullGraphicRegressionRun=$false;
    Memory=[pscustomobject]@{MinimumFreeMB=($residentFinalMemory | ForEach-Object {[int]$_.AvailableMB} | Measure-Object -Minimum).Minimum;
        MaximumCommitPercent=($residentFinalMemory | ForEach-Object {[int]$_.CommitPercent} | Measure-Object -Maximum).Maximum;
        MaximumUnityPrivateMB=($residentFinalMemory | ForEach-Object {[int]$_.UnityPrivateMB} | Measure-Object -Maximum).Maximum;
        SampleCount=$residentFinalMemory.Count;Scope='Samples include interrupted attempts; sampling is not a continuous hardware peak measurement.'};
    PreservedHashes=$residentFinalHashes;Methods=$residentFinalMethods;
    InterruptedOrFailedAttempts=@($residentFinalExecutions | Where-Object {$_.ExitCode -ne 0 -or $_.StopReason});
    DiagnosticBaseline=@($residentFinalExecutions | Where-Object {$_.Method -in $residentFinalDiagnostic})}
$residentFinalReport | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $residentFinalFolder 'regression-final.json') -Encoding utf8
if($residentFinalFailures.Count -or $residentFinalMissing.Count){throw 'Final validation has failures/missing methods; inspect regression-final.json.'}
$residentFinalReport | Select-Object Version,TotalExecutions,UniqueMethods,HeadlessMethods,LatestFailures,MissingMethods,Memory | ConvertTo-Json -Depth 4
