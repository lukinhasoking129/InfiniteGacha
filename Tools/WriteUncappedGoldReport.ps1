param([string]$Project=(Join-Path $PSScriptRoot '..'),[switch]$AllowIncompleteGraphics,[switch]$AllowIncompleteBuild)
$ErrorActionPreference='Stop'
$goldRoot=[IO.Path]::GetFullPath($Project)
$goldFolder=Join-Path $goldRoot 'Docs/0.81.0'
$goldOld=Get-Content -LiteralPath (Join-Path $goldRoot 'Docs/0.80.0/regression-final.json') -Raw | ConvertFrom-Json
$goldExpected=@($goldOld.methods | Where-Object noGraphics | ForEach-Object {"$($_.method)|True"})
$goldExpected+=@('V081DomainChecks.RunBatch|True','V081EconomyChecks.RunBatch|True','V081PlayModeChecks.RunHeadlessBatch|True')
if(-not $AllowIncompleteBuild){$goldExpected+='InfiniteGachaBuild.BuildWindowsBatch|False'}
if(-not $AllowIncompleteGraphics){$goldExpected+='V081PlayModeChecks.RunBatch|False'}
$goldAttempts=@(Get-ChildItem -LiteralPath (Join-Path $goldFolder 'HostChecks') -Filter result.json -Recurse | Sort-Object FullName | ForEach-Object {
    $goldResult=Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
    [pscustomobject]@{method=$goldResult.Method;exitCode=$goldResult.ExitCode;noGraphics=$goldResult.NoGraphics;stopReason=$goldResult.StopReason;seconds=$goldResult.ElapsedSeconds;folder=$_.Directory.FullName.Substring($goldRoot.Length+1).Replace('\','/')}
})
$goldLatest=@($goldAttempts | Group-Object method,noGraphics | ForEach-Object {$_.Group[-1]} | Sort-Object method,noGraphics)
foreach($goldKey in $goldExpected){
    $goldEntry=@($goldLatest | Where-Object {"$($_.method)|$($_.noGraphics)" -eq $goldKey})
    if($goldEntry.Count -ne 1 -or $goldEntry[0].exitCode -ne 0 -or $goldEntry[0].stopReason){throw "Incomplete or failed validation: $goldKey"}
}
$goldHost=@($goldLatest | ForEach-Object {Import-Csv -LiteralPath (Join-Path (Join-Path $goldRoot $_.folder) 'host.csv')})
$goldEconomyComparison=@(foreach($goldName in @('softlocks.csv','time-to-floor.csv','gem-summary.csv','gem-rhythm.csv','transactions.csv','resource-ledger.csv')){
    $goldBefore=(Get-FileHash -LiteralPath (Join-Path $goldRoot "Docs/Economy/v0.80.0/$goldName") -Algorithm SHA256).Hash
    $goldAfter=(Get-FileHash -LiteralPath (Join-Path $goldRoot "Docs/Economy/v0.81.0/$goldName") -Algorithm SHA256).Hash
    if($goldBefore -ne $goldAfter){throw "Unexpected P21/P29 change: $goldName"}
    [pscustomobject]@{file=$goldName;beforeSha256=$goldBefore;afterSha256=$goldAfter;identical=$true}
})
$goldReport=[ordered]@{
    version='0.81.0';methods=$goldLatest;headlessMethods=@($goldLatest | Where-Object noGraphics).Count
    graphicsIncomplete=[bool]$AllowIncompleteGraphics
    buildIncomplete=[bool]$AllowIncompleteBuild
    previousFailedAttempts=@($goldAttempts | Where-Object {$_.exitCode -ne 0 -or $_.stopReason})
    hostSampleIntervalSeconds=5;minimumAvailableMB=($goldHost | Measure-Object AvailableMB -Minimum).Minimum
    maximumCommitPercent=($goldHost | Measure-Object CommitPercent -Maximum).Maximum
    maximumUnityPrivateMB=($goldHost | Measure-Object UnityPrivateMB -Maximum).Maximum
    captures=@(Get-ChildItem -LiteralPath (Join-Path $goldFolder 'Captures') -Filter '*.png' | ForEach-Object Name)
    p02BaselineSha256=(Get-FileHash -LiteralPath (Join-Path $goldRoot 'Docs/0.45.4/golden-baseline.json') -Algorithm SHA256).Hash
    p21=Get-Content -LiteralPath (Join-Path $goldRoot 'Docs/Economy/v0.81.0/result.json') -Raw | ConvertFrom-Json
    economyComparisons=$goldEconomyComparison
    limits='Windows Editor validation; no mobile device certification, P03 benchmark or soak. Host samples are not instantaneous peaks.'
}
$goldReport | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $goldFolder 'regression-final.json') -Encoding utf8
Write-Output "Report complete: $($goldLatest.Count) methods; $($goldReport.captures.Count) captures."
