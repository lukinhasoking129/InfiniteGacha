param([switch]$RequireComplete)
$ErrorActionPreference='Stop'
$polishReportRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$polishFolder=Join-Path $polishReportRoot 'Docs/0.94.0'
$polishOld=Get-Content -LiteralPath (Join-Path $polishReportRoot 'Docs/0.93.0/regression-final.json') -Raw|ConvertFrom-Json
$polishExpected=@('V094DomainChecks.RunBatch','V093DomainChecks.RunPolishBatch','V094PlayModeChecks.RunHeadlessBatch','V094PlayModeChecks.RunBatch')
$polishExpected+=@($polishOld.Methods|ForEach-Object Method|Where-Object {$_ -notmatch '^V093'})
$polishAttempts=@(Get-ChildItem -LiteralPath (Join-Path $polishFolder 'HostChecks') -Filter result.json -Recurse|ForEach-Object {
    $polishResult=Get-Content -LiteralPath $_.FullName -Raw|ConvertFrom-Json
    [pscustomobject]@{Method=$polishResult.Method;Stamp=$_.Directory.Name;ExitCode=$polishResult.ExitCode;StopReason=$polishResult.StopReason;NoGraphics=$polishResult.NoGraphics;ElapsedSeconds=$polishResult.ElapsedSeconds;Evidence="HostChecks/$($_.Directory.Name)/result.json"}
})
$polishLatest=@($polishAttempts|Group-Object Method|ForEach-Object {$_.Group|Sort-Object Stamp -Descending|Select-Object -First 1}|Sort-Object Method)
$polishMissing=@($polishExpected|Select-Object -Unique|Where-Object {$_ -notin $polishLatest.Method})
$polishFailures=@($polishLatest|Where-Object {$_.ExitCode -ne 0 -or $_.StopReason})
$polishSamples=@(Get-ChildItem -LiteralPath (Join-Path $polishFolder 'HostChecks') -Filter host.csv -Recurse|ForEach-Object {Import-Csv -LiteralPath $_.FullName})
$polishCompile=Get-ChildItem -LiteralPath (Join-Path $polishFolder 'ManagedCompile') -Directory|Sort-Object Name -Descending|Select-Object -First 1
$polishReport=[ordered]@{Version='0.94.0';CreatedUtc=[DateTime]::UtcNow.ToString('o');Status='PARTIAL_OWNER_APPROVED';Scope='Initial golden + atlas/domain + headless summoning flows; final compilation after layout correction. Final UI, full regression and Windows build NOT validated.';ExpectedCount=@($polishExpected|Select-Object -Unique).Count;LatestCount=$polishLatest.Count;Missing=$polishMissing;Failures=$polishFailures;Methods=$polishLatest;EarlierFailedAttempts=@($polishAttempts|Where-Object {$_.ExitCode -ne 0});FinalManagedCompilation="ManagedCompile/$($polishCompile.Name)/result.json";FinalGraphicsAfterLayoutFix='NOT_RUN';WindowsBuild='NOT_RUN';HostSamples=$polishSamples.Count}
if($polishSamples.Count){
    $polishReport.HostMinAvailableMB=($polishSamples|Measure-Object AvailableMB -Minimum).Minimum
    $polishReport.HostMaxCommitPercent=($polishSamples|Measure-Object CommitPercent -Maximum).Maximum
    $polishReport.HostMaxUnityPrivateMB=($polishSamples|Measure-Object UnityPrivateMB -Maximum).Maximum
}
$polishReport|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $polishFolder 'regression-partial.json') -Encoding utf8
$polishLatest|Export-Csv -LiteralPath (Join-Path $polishFolder 'regression-partial.csv') -NoTypeInformation -Encoding utf8
$polishSavePaths=@('C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.json','C:/Users/Usuario/AppData/LocalLow/DefaultCompany/InfiniteGacha/infinite_gacha_save.backup.json',(Join-Path $polishReportRoot 'Docs/0.45.4/golden-baseline.json'),(Join-Path $polishReportRoot 'Docs/Source/Mecanicas_a_gerar.docx'))
$polishSavePaths|ForEach-Object {Get-FileHash -LiteralPath $_ -Algorithm SHA256|Select-Object Path,Hash}|Export-Csv -LiteralPath (Join-Path $polishFolder 'preservation-final.csv') -NoTypeInformation -Encoding utf8
Write-Output "Expected $($polishReport.ExpectedCount); latest $($polishReport.LatestCount); missing $($polishMissing.Count); failed/interrupted $($polishFailures.Count). PARTIAL."
if($RequireComplete -and ($polishMissing.Count -or $polishFailures.Count)){throw 'Incomplete validation; inspect regression-partial.json. Do not bypass host guards.'}
