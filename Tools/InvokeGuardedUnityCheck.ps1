param(
    [Parameter(Mandatory=$true)][string]$Method,
    [string]$Project=(Join-Path $PSScriptRoot '..'),
    [string]$Unity='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Unity.exe',
    [string]$Version='0.63.0',
    [switch]$NoGraphics,
    [switch]$PreflightOnly,
    [switch]$ResidentTrafficStress,
    [int]$MinimumFreeMemoryMB=4096,
    [int]$MaximumCommitPercent=80,
    [int]$MaximumUnityPrivateMB=5120,
    [int]$TimeoutSeconds=300
)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath($Project)
if($Method -notmatch '^[A-Za-z0-9_]+\.[A-Za-z0-9_]+$'){throw 'Invalid Editor method.'}
if($TimeoutSeconds -lt 30 -or $TimeoutSeconds -gt 900){throw 'Timeout must be between 30 and 900 seconds.'}
if($MinimumFreeMemoryMB -lt 3072 -or $MaximumCommitPercent -gt 85 -or $MaximumUnityPrivateMB -gt 6144){throw 'Host safety limits cannot be relaxed beyond the documented reserve.'}
if(-not (Test-Path -LiteralPath (Join-Path $projectRoot 'ProjectSettings/ProjectVersion.txt'))){throw 'Unity project not found.'}
$samples=[Collections.Generic.List[object]]::new()
function Read-HostBudget([int]$UnityPid=0) {
    $memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
    $privateMB=0
    if($UnityPid -gt 0){$active=Get-Process -Id $UnityPid -ErrorAction SilentlyContinue; if($active){$privateMB=[math]::Round($active.PrivateMemorySize64/1MB)}}
    $sample=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$memory.AvailableMBytes;CommitPercent=$memory.PercentCommittedBytesInUse;UnityPrivateMB=$privateMB}
    $samples.Add($sample)
    return $sample
}
function Get-BudgetViolation($Sample) {
    if($Sample.AvailableMB -lt $MinimumFreeMemoryMB){return 'Insufficient free RAM reserve.'}
    if($Sample.CommitPercent -gt $MaximumCommitPercent){return 'Host committed-memory limit exceeded.'}
    if($Sample.UnityPrivateMB -gt $MaximumUnityPrivateMB){return 'Unity private-memory limit exceeded.'}
    return $null
}
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'Close existing Unity/Blender jobs before a guarded check.'}
$disk=Get-PSDrive -Name ([IO.Path]::GetPathRoot($projectRoot).Substring(0,1))
if($disk.Free -lt 10GB){throw 'Less than 10 GiB of free disk space.'}
$initial=Read-HostBudget
$violation=Get-BudgetViolation $initial
if($violation){throw $violation}
if($PreflightOnly){$initial | Format-List; Write-Output 'Preflight passed; Unity was not launched.'; return}
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$output=Join-Path $projectRoot "Docs/$Version/HostChecks/$stamp-$($Method.Replace('.','-'))"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$log=Join-Path $output 'unity.log'
$arguments="-batchmode -projectPath `"$projectRoot`" -infiniteGachaValidation -job-worker-count 2 -executeMethod $Method -logFile `"$log`""
if($NoGraphics){$arguments+=' -nographics'}
if($ResidentTrafficStress){
    if($Method -notmatch '^V0(83|89|96)PlayModeChecks\.Run(Polish)?(Headless|Baseline)?Batch$'){throw 'Resident stress flag is restricted to the isolated resident scene checks.'}
    $arguments+=' -residentTrafficStress'
}
$process=$null
$exitCode=125
$stopReason=$null
$timer=[Diagnostics.Stopwatch]::StartNew()
try {
    $process=Start-Process -FilePath $Unity -ArgumentList $arguments -WindowStyle Hidden -PassThru
    try {$process.PriorityClass='BelowNormal'} catch {Write-Output 'Process priority could not be lowered.'}
    while(-not $process.WaitForExit(5000)) {
        $sample=Read-HostBudget $process.Id
        $stopReason=Get-BudgetViolation $sample
        if(-not $stopReason -and $timer.Elapsed.TotalSeconds -gt $TimeoutSeconds){$stopReason='Bounded check timeout.'}
        if($stopReason){Stop-Process -Id $process.Id -ErrorAction SilentlyContinue; $process.WaitForExit(10000) | Out-Null; break}
    }
    if(-not $stopReason){$exitCode=$process.ExitCode}
} finally {
    if($process -and -not $process.HasExited){Stop-Process -Id $process.Id -ErrorAction SilentlyContinue}
    $timer.Stop()
    Read-HostBudget | Out-Null
    $samples | Export-Csv -LiteralPath (Join-Path $output 'host.csv') -NoTypeInformation -Encoding utf8
    [pscustomobject]@{Method=$Method;ExitCode=$exitCode;StopReason=$stopReason;ElapsedSeconds=[math]::Round($timer.Elapsed.TotalSeconds,2);NoGraphics=[bool]$NoGraphics;Workers=2;MinimumFreeMemoryMB=$MinimumFreeMemoryMB;MaximumCommitPercent=$MaximumCommitPercent;MaximumUnityPrivateMB=$MaximumUnityPrivateMB;Log=$log} | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $output 'result.json') -Encoding utf8
}
Write-Output "$Method : exit $exitCode; result=$output"
if($stopReason){throw $stopReason}
if($exitCode -ne 0){throw "Unity check failed with exit $exitCode. See $log"}
