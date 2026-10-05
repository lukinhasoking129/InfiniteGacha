param([string]$Project=(Join-Path $PSScriptRoot '..'),[switch]$AllowIncomplete)
$ErrorActionPreference='Stop'
$lifecycleRoot=[IO.Path]::GetFullPath($Project)
$lifecycleFolder=Join-Path $lifecycleRoot 'Docs/0.82.0'
$lifecycleBaseline=Get-Content -LiteralPath (Join-Path $lifecycleRoot 'Docs/0.81.0/regression-final.json') -Raw | ConvertFrom-Json
$lifecycleExpected=@($lifecycleBaseline.methods | Where-Object noGraphics | ForEach-Object method)
$lifecycleExpected+=@('V082DomainChecks.RunBatch','V082PlayModeChecks.RunHeadlessBatch')
$lifecycleAttempts=@(Get-ChildItem -LiteralPath (Join-Path $lifecycleFolder 'HostChecks') -Filter result.json -Recurse | Sort-Object FullName | ForEach-Object {
    $lifecycleResult=Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
    [pscustomobject]@{method=$lifecycleResult.Method;exitCode=$lifecycleResult.ExitCode;noGraphics=$lifecycleResult.NoGraphics;stopReason=$lifecycleResult.StopReason;seconds=$lifecycleResult.ElapsedSeconds;folder=$_.Directory.FullName.Substring($lifecycleRoot.Length+1).Replace('\','/')}
})
$lifecycleLatest=@($lifecycleAttempts | Group-Object method,noGraphics | ForEach-Object {$_.Group[-1]} | Sort-Object method,noGraphics)
$lifecycleOutstanding=@(foreach($lifecycleMethod in @($lifecycleExpected | Select-Object -Unique)){
    $lifecycleEntry=@($lifecycleLatest | Where-Object {$_.method -eq $lifecycleMethod -and $_.noGraphics})
    if($lifecycleEntry.Count -ne 1){[pscustomobject]@{method=$lifecycleMethod;status='Not run'}}
    elseif($lifecycleEntry[0].exitCode -ne 0 -or $lifecycleEntry[0].stopReason){[pscustomobject]@{method=$lifecycleMethod;status=$lifecycleEntry[0].stopReason;exitCode=$lifecycleEntry[0].exitCode}}
})
if($lifecycleOutstanding.Count -gt 0 -and -not $AllowIncomplete){throw "Incomplete regression: $($lifecycleOutstanding.Count) methods outstanding"}
$lifecycleHost=@($lifecycleLatest | ForEach-Object {Import-Csv -LiteralPath (Join-Path (Join-Path $lifecycleRoot $_.folder) 'host.csv')})
$lifecycleP21Path=Join-Path $lifecycleRoot 'Docs/Economy/v0.82.0/result.json'
$lifecycleP21=$null
if(Test-Path -LiteralPath $lifecycleP21Path){$lifecycleP21=Get-Content -LiteralPath $lifecycleP21Path -Raw | ConvertFrom-Json}
$lifecycleP21Before=Get-Content -LiteralPath (Join-Path $lifecycleRoot 'Docs/Economy/v0.81.0/result.json') -Raw | ConvertFrom-Json
if($lifecycleP21 -and (-not $lifecycleP21.passed -or $lifecycleP21.deterministicHash -ne $lifecycleP21Before.deterministicHash)){throw 'P21 regression / golden changed'}
if(-not $lifecycleP21 -and -not $AllowIncomplete){throw 'P21 not run'}
$lifecycleEconomy=@(if($lifecycleP21){foreach($lifecycleFile in @('softlocks.csv','time-to-floor.csv','gem-summary.csv','gem-rhythm.csv','transactions.csv','resource-ledger.csv')){
    $lifecycleBefore=(Get-FileHash -LiteralPath (Join-Path $lifecycleRoot "Docs/Economy/v0.81.0/$lifecycleFile")).Hash
    $lifecycleAfter=(Get-FileHash -LiteralPath (Join-Path $lifecycleRoot "Docs/Economy/v0.82.0/$lifecycleFile")).Hash
    if($lifecycleBefore -ne $lifecycleAfter){throw "Economy changed: $lifecycleFile"}
    [pscustomobject]@{file=$lifecycleFile;identical=$true;sha256=$lifecycleAfter}
}})
$lifecyclePersonal=Join-Path $env:USERPROFILE 'AppData/LocalLow/DefaultCompany/InfiniteGacha'
$lifecycleBefore=Get-Content -LiteralPath (Join-Path $lifecycleFolder 'personal-save-baseline.json') -Raw | ConvertFrom-Json
$lifecycleSaveHashes=@(foreach($lifecycleFile in @('infinite_gacha_save.json','infinite_gacha_save.backup.json')){
    $lifecyclePath=Join-Path $lifecyclePersonal $lifecycleFile
    $lifecycleHash=$(if(Test-Path -LiteralPath $lifecyclePath){(Get-FileHash -LiteralPath $lifecyclePath).Hash}else{$null})
    $lifecycleExpectedHash=($lifecycleBefore | Where-Object file -eq $lifecycleFile).sha256
    if($lifecycleHash -ne $lifecycleExpectedHash){throw 'Personal campaign/backup changed'}
    [pscustomobject]@{file=$lifecycleFile;sha256=$lifecycleHash;unchanged=$true}
})
$lifecycleReport=[ordered]@{
    version='0.82.0';methods=$lifecycleLatest;headlessMethods=@($lifecycleLatest | Where-Object noGraphics).Count
    passedHeadlessMethods=@($lifecycleLatest | Where-Object {$_.noGraphics -and $_.exitCode -eq 0 -and -not $_.stopReason}).Count
    expectedHeadlessMethods=@($lifecycleExpected | Select-Object -Unique).Count
    validationComplete=($lifecycleOutstanding.Count -eq 0);outstanding=$lifecycleOutstanding
    previousFailedAttempts=@($lifecycleAttempts | Where-Object {$_.exitCode -ne 0 -or $_.stopReason})
    hostSampleIntervalSeconds=5;minimumAvailableMB=($lifecycleHost | Measure-Object AvailableMB -Minimum).Minimum
    maximumCommitPercent=($lifecycleHost | Measure-Object CommitPercent -Maximum).Maximum
    maximumUnityPrivateMB=($lifecycleHost | Measure-Object UnityPrivateMB -Maximum).Maximum
    p02BaselineSha256=(Get-FileHash -LiteralPath (Join-Path $lifecycleRoot 'Docs/0.45.4/golden-baseline.json')).Hash
    p21=$lifecycleP21;p21Status=$(if($lifecycleP21){'Passed'}else{'Not run in v082; suite stopped before P21'})
    economyComparisons=$lifecycleEconomy;personalSaves=$lifecycleSaveHashes
    graphics='Not run: user requested suspension; opt-in runner available'
    windowsBuild='Not certified in this validation; prior v081 build stopped by host memory guard'
    mobile='Android/iOS not validated on device';limits='No P03 or soak. Five-second host samples are not instantaneous peaks.'
}
$lifecycleReport | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $lifecycleFolder 'regression-final.json') -Encoding utf8
Write-Output "Lifecycle report: $($lifecycleReport.passedHeadlessMethods)/$($lifecycleReport.expectedHeadlessMethods) passed; $($lifecycleOutstanding.Count) outstanding."
