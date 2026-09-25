param(
    [Parameter(Mandatory=$true)][string]$Player,
    [Parameter(Mandatory=$true)][string]$Output,
    [string]$Budget='Docs/Perf/BUDGET.json',
    [string]$BaselineCsv='',
    [switch]$Quick,
    [switch]$EnforceBudget
)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$playerPath=[IO.Path]::GetFullPath($Player)
$outputPath=[IO.Path]::GetFullPath($Output)
$budgetPath=[IO.Path]::GetFullPath((Join-Path $root $Budget))
if(-not (Test-Path -LiteralPath $playerPath)){throw "Player not found: $playerPath"}
if($BaselineCsv -and -not (Test-Path -LiteralPath ([IO.Path]::GetFullPath($BaselineCsv)))){
    throw "Baseline CSV not found: $BaselineCsv"
}
if(Test-Path -LiteralPath $outputPath){throw "Output already exists; benchmark evidence must be immutable: $outputPath"}
New-Item -ItemType Directory -Path $outputPath | Out-Null
$log=Join-Path $outputPath 'player.log'
$arguments="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -v0452-performance -performanceP21 -performanceOutput `"$outputPath`" -logFile `"$log`""
if($Quick){$arguments+=' -performanceQuick'}
$process=Start-Process -FilePath $playerPath -WorkingDirectory $root -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(-not $process.WaitForExit(900000)){
    Stop-Process -Id $process.Id -ErrorAction SilentlyContinue
    throw "Benchmark timed out. See $log"
}
if($process.ExitCode -ne 0){throw "Player exited $($process.ExitCode). See $log"}
if(-not (Select-String -LiteralPath $log -Pattern 'V0452_PERFORMANCE_PASS')){throw "Probe did not complete: $log"}
$reports=@(Get-ChildItem -LiteralPath $outputPath -Filter '*-optimized.json' -File)
if($reports.Count -ne 1){throw "Expected one optimized report; found $($reports.Count)"}
$report=Get-Content -LiteralPath $reports[0].FullName -Raw | ConvertFrom-Json
if($report.error){throw "Probe error: $($report.error)"}
$scenarios=@($report.scenarios)
if($scenarios.Count -lt 4){throw "Incomplete stress scenarios: $($scenarios.Count)"}
$images=@(Get-ChildItem -LiteralPath $outputPath -Filter '*.png' -File)
if($images.Count -lt $scenarios.Count -or @($images | Where-Object Length -lt 10000).Count -gt 0){
    throw 'Missing or empty rendered capture.'
}
$reference=@{}
if($BaselineCsv){
    foreach($row in (Import-Csv -LiteralPath ([IO.Path]::GetFullPath($BaselineCsv)))){$reference[$row.scenario]=$row}
}
$comparison=@()
foreach($s in $scenarios){
    $baseline=$reference[$s.scenario]
    $drawDelta=if($baseline -and [double]$baseline.meanDraws -gt 0){100*([double]$s.meanDraws/[double]$baseline.meanDraws-1)}else{$null}
    $passDelta=if($baseline -and [double]$baseline.meanSetPass -gt 0){100*([double]$s.meanSetPass/[double]$baseline.meanSetPass-1)}else{$null}
    $comparison+=[pscustomobject]@{
        Scenario=$s.scenario; MedianMs=$s.medianMs; P95Ms=$s.p95Ms
        DrawCalls=$s.meanDraws; SetPass=$s.meanSetPass; CpuMs=$s.meanCpuMs; GpuMs=$s.meanGpuMs
        DrawChangePercent=$drawDelta; SetPassChangePercent=$passDelta
    }
}
$comparison | Export-Csv -LiteralPath (Join-Path $outputPath 'comparison.csv') -NoTypeInformation -Encoding UTF8
$comparison | Format-Table -AutoSize | Out-String | Write-Output
if($EnforceBudget){
    $budgetData=Get-Content -LiteralPath $budgetPath -Raw | ConvertFrom-Json
    $failures=@()
    foreach($limit in $budgetData.scenarios){
        $measured=$scenarios | Where-Object scenario -eq $limit.id | Select-Object -First 1
        if($null -eq $measured){$failures+="missing $($limit.id)";continue}
        if([double]$measured.medianMs -gt [double]$limit.maxMedianMs){$failures+="$($limit.id) median $($measured.medianMs) > $($limit.maxMedianMs)"}
        if([double]$measured.p95Ms -gt [double]$limit.maxP95Ms){$failures+="$($limit.id) p95 $($measured.p95Ms) > $($limit.maxP95Ms)"}
    }
    if($failures.Count -gt 0){throw "Performance budget failed: $($failures -join '; ')"}
}
