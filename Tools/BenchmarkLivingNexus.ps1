param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$BaselineCsv,
    [string]$Output='',
    [double]$MaximumRegressionPercent=5
)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$playerPath=[IO.Path]::GetFullPath($Player)
$baselinePath=[IO.Path]::GetFullPath($BaselineCsv)
if(-not (Test-Path -LiteralPath $playerPath) -or -not (Test-Path -LiteralPath $baselinePath)){throw 'Player and equivalent-hardware baseline CSV are required.'}
if(@(Get-Process InfiniteGacha -ErrorAction SilentlyContinue).Count -gt 0){throw 'Close the running player before this isolated graphical benchmark.'}
& (Join-Path $PSScriptRoot 'InvokeGuardedUnityCheck.ps1') -Method V072DomainChecks.RunBatch -Version '0.72.0' -PreflightOnly
if(-not $Output){$Output=Join-Path $projectRoot ('Docs/Perf/Nexus-v072-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))}
$outputPath=[IO.Path]::GetFullPath($Output)
if(Test-Path -LiteralPath $outputPath){throw 'Never overwrite earlier benchmark evidence.'}
$helper=$null;$playerPid=0;$stopReason=$null
$watch=[Diagnostics.Stopwatch]::StartNew()
$samples=[Collections.Generic.List[object]]::new()
try{
    # Reuse P03/P21 unchanged. The child owns only this player; no other apps are stopped.
    $arguments="-NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot/BenchmarkP21.ps1`" -Player `"$playerPath`" -Output `"$outputPath`" -BaselineCsv `"$baselinePath`" -Quick -EnforceBudget"
    $helper=Start-Process -FilePath (Get-Command powershell.exe -ErrorAction Stop).Source -ArgumentList $arguments -WindowStyle Hidden -PassThru
    while(-not $helper.WaitForExit(5000)){
        if(-not $playerPid){$child=Get-CimInstance Win32_Process -Filter "ParentProcessId=$($helper.Id)" | Where-Object Name -eq 'InfiniteGacha.exe' | Select-Object -First 1;if($child){$playerPid=[int]$child.ProcessId}}
        $memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
        $active=if($playerPid){Get-Process -Id $playerPid -ErrorAction SilentlyContinue}else{$null}
        $privateMB=if($active){[math]::Round($active.PrivateMemorySize64/1MB)}else{0}
        $samples.Add([pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$memory.AvailableMBytes;CommitPercent=$memory.PercentCommittedBytesInUse;PlayerPrivateMB=$privateMB})
        if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80 -or $privateMB -gt 5120){$stopReason='Host memory safety limit reached.'}
        if($watch.Elapsed.TotalSeconds -gt 600){$stopReason='Bounded graphical benchmark timeout.'}
        if($stopReason){throw $stopReason}
    }
    if($helper.ExitCode -ne 0){throw 'P03 runner/budget failed; preserve logs and inspect comparison.csv.'}
    $rows=Import-Csv -LiteralPath (Join-Path $outputPath 'comparison.csv')
    $nexus=$rows | Where-Object Scenario -match 'nexus' | Select-Object -First 1
    if(-not $nexus -or [string]::IsNullOrWhiteSpace($nexus.DrawChangePercent) -or [string]::IsNullOrWhiteSpace($nexus.SetPassChangePercent)){throw 'No comparable Nexus baseline; performance is not certified.'}
    $baseline=Import-Csv -LiteralPath $baselinePath | Where-Object scenario -eq $nexus.Scenario | Select-Object -First 1
    if(-not $baseline -or [double]$baseline.p95Ms -le 0){throw 'Missing p95 baseline.'}
    $p95Delta=100*([double]$nexus.P95Ms/[double]$baseline.p95Ms-1)
    if([double]$nexus.DrawChangePercent -gt $MaximumRegressionPercent -or [double]$nexus.SetPassChangePercent -gt $MaximumRegressionPercent -or $p95Delta -gt $MaximumRegressionPercent){throw "Nexus regression exceeds $MaximumRegressionPercent percent; do not certify."}
    Write-Output "P03 and Nexus comparison passed; repeat three times on equivalent hardware. $outputPath"
}finally{
    if($helper -and -not $helper.HasExited){
        if($playerPid){Stop-Process -Id $playerPid -ErrorAction SilentlyContinue}
        Stop-Process -Id $helper.Id -ErrorAction SilentlyContinue
    }
    if(Test-Path -LiteralPath $outputPath){$samples | Export-Csv -LiteralPath (Join-Path $outputPath 'host-safety.csv') -NoTypeInformation -Encoding utf8}
    $watch.Stop()
}
