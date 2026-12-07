param(
    [Parameter(Mandatory=$true)][string]$Script,
    [Parameter(Mandatory=$true)][string[]]$ScriptArguments,
    [Parameter(Mandatory=$true)][string]$Output,
    [int]$TimeoutSeconds=600
)
$ErrorActionPreference='Stop'
if (@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0) { throw 'Existing Unity/Blender job; do not interfere.' }
if ((Get-PSDrive C).Free -lt 10GB) { throw 'Less than 10 GiB free.' }
$taskBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if ($taskBudget.AvailableMBytes -lt 4096 -or $taskBudget.PercentCommittedBytesInUse -gt 80) { throw 'Host memory guard.' }
$taskScript=(Resolve-Path -LiteralPath $Script).Path
$taskOutput=[IO.Path]::GetFullPath($Output)
if (Test-Path -LiteralPath $taskOutput) { throw 'Receipt/log destination exists; do not overwrite.' }
New-Item -ItemType Directory -Path $taskOutput | Out-Null
$taskArgs='--background --factory-startup --threads 2 --python-exit-code 1 --python "'+$taskScript+'" --'
foreach($taskArg in $ScriptArguments) {
    if($taskArg.Contains('"')) { throw 'Unsafe process argument.' }
    $taskArgs+=' "'+$taskArg+'"'
}
$taskWatch=[Diagnostics.Stopwatch]::StartNew()
$taskProcess=$null
$taskSamples=[Collections.Generic.List[object]]::new()
$taskStop=$null
try {
    $taskProcess=Start-Process -FilePath 'C:/Program Files/Blender Foundation/Blender 4.4/blender.exe' -ArgumentList $taskArgs -WindowStyle Hidden -PassThru -RedirectStandardOutput "$taskOutput/stdout.log" -RedirectStandardError "$taskOutput/stderr.log"
    while(-not $taskProcess.WaitForExit(2000)) {
        $taskBudget=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
        $taskActive=Get-Process -Id $taskProcess.Id -ErrorAction SilentlyContinue
        $taskPrivate=if($taskActive){[math]::Round($taskActive.PrivateMemorySize64/1MB)}else{0}
        $taskSamples.Add([pscustomobject]@{AvailableMB=$taskBudget.AvailableMBytes;CommitPercent=$taskBudget.PercentCommittedBytesInUse;PrivateMB=$taskPrivate;Seconds=$taskWatch.Elapsed.TotalSeconds})
        if($taskBudget.AvailableMBytes -lt 4096 -or $taskBudget.PercentCommittedBytesInUse -gt 80 -or $taskPrivate -gt 5120) { $taskStop='Memory guard'; break }
        if($taskWatch.Elapsed.TotalSeconds -gt $TimeoutSeconds) { $taskStop='Timeout'; break }
    }
    if($taskStop) { Stop-Process -Id $taskProcess.Id; $taskProcess.WaitForExit(); throw $taskStop }
    if($taskProcess.ExitCode -ne 0) { throw "Blender exit $($taskProcess.ExitCode)" }
} finally {
    if($taskProcess -and -not $taskProcess.HasExited) { Stop-Process -Id $taskProcess.Id }
    $taskWatch.Stop()
    $taskSamples | Export-Csv -LiteralPath "$taskOutput/host.csv" -NoTypeInformation -Encoding utf8
    [pscustomobject]@{Script=$taskScript;Arguments=$ScriptArguments;StopReason=$taskStop;Seconds=$taskWatch.Elapsed.TotalSeconds;ExitCode=if($taskProcess -and $taskProcess.HasExited){$taskProcess.ExitCode}else{125}} | ConvertTo-Json | Set-Content -LiteralPath "$taskOutput/result.json" -Encoding utf8
}
Get-Content -LiteralPath "$taskOutput/stdout.log" | Select-Object -Last 15
