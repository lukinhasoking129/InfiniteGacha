param([switch]$PreflightOnly)
$ErrorActionPreference='Stop'
$weaponProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$weaponPlayer=Join-Path $weaponProject 'Builds/InfiniteGacha-v0.104.0-Windows/InfiniteGacha.exe'
if(-not (Test-Path -LiteralPath $weaponPlayer)){throw 'The official 0.104.0 Windows build is required.'}
if(@(Get-Process Unity,InfiniteGacha,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'Existing user/validation process active; no process was stopped.'}
function Read-SmokeBudget([int]$OwnedPid=0){
    $weaponMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
    $weaponPrivate=0
    if($OwnedPid -gt 0){$weaponActive=Get-Process -Id $OwnedPid -ErrorAction SilentlyContinue;if($weaponActive){$weaponPrivate=[math]::Round($weaponActive.PrivateMemorySize64/1MB)}}
    [pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$weaponMemory.AvailableMBytes;CommitPercent=$weaponMemory.PercentCommittedBytesInUse;PrivateMB=$weaponPrivate;FreeGiB=(Get-PSDrive C).Free/1GB}
}
function Smoke-Violation($Sample){
    if($Sample.AvailableMB -lt 4096){return 'Free RAM below 4096 MiB.'}
    if($Sample.CommitPercent -gt 80){return 'Host committed memory above 80%.'}
    if($Sample.PrivateMB -gt 5120){return 'Owned player private memory above 5120 MiB.'}
    if($Sample.FreeGiB -lt 10){return 'Disk reserve below 10 GiB.'}
    return $null
}
$weaponInitial=Read-SmokeBudget
$weaponViolation=Smoke-Violation $weaponInitial
if($weaponViolation){throw $weaponViolation}
if($PreflightOnly){$weaponInitial;return}
$weaponOutput=Join-Path $weaponProject ('Docs/0.104.0/PlayerSmoke/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $weaponOutput){throw 'Existing smoke evidence is immutable.'}
New-Item -ItemType Directory -Path $weaponOutput | Out-Null
$weaponLog=Join-Path $weaponOutput 'player.log'
# Existing probe uses disposable campaign fixtures and offscreen rendering.
# No P21 stress flag: twelve residents, not a new 48-resident capacity.
$weaponArguments="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -v0452-performance -performanceQuick -performanceOutput `"$weaponOutput`" -logFile `"$weaponLog`""
$weaponSamples=[Collections.Generic.List[object]]::new();$weaponSamples.Add($weaponInitial)
$weaponProcess=$null;$weaponExit=125;$weaponStop=$null;$weaponComplete=$false
$weaponClock=[Diagnostics.Stopwatch]::StartNew()
try {
    $weaponProcess=Start-Process -FilePath $weaponPlayer -WorkingDirectory $weaponProject -ArgumentList $weaponArguments -WindowStyle Hidden -PassThru
    while(-not $weaponProcess.WaitForExit(5000)){
        $weaponSample=Read-SmokeBudget $weaponProcess.Id;$weaponSamples.Add($weaponSample)
        $weaponStop=Smoke-Violation $weaponSample
        if(-not $weaponStop -and $weaponClock.Elapsed.TotalSeconds -gt 600){$weaponStop='Bounded player smoke timeout.'}
        if($weaponStop){Stop-Process -Id $weaponProcess.Id -ErrorAction SilentlyContinue;$weaponProcess.WaitForExit(10000)|Out-Null;break}
    }
    if(-not $weaponStop){$weaponExit=$weaponProcess.ExitCode}
    $weaponComplete=($weaponExit -eq 0 -and (Test-Path -LiteralPath $weaponLog) -and (Select-String -LiteralPath $weaponLog -Pattern 'V0452_PERFORMANCE_PASS' -Quiet))
} finally {
    if($weaponProcess -and -not $weaponProcess.HasExited){Stop-Process -Id $weaponProcess.Id -ErrorAction SilentlyContinue}
    $weaponClock.Stop();$weaponSamples.Add((Read-SmokeBudget))
    $weaponSamples|Export-Csv -LiteralPath (Join-Path $weaponOutput 'host.csv') -NoTypeInformation -Encoding utf8
    [pscustomobject]@{Passed=$weaponComplete;ExitCode=$weaponExit;StopReason=$weaponStop;ElapsedSeconds=$weaponClock.Elapsed.TotalSeconds;Scope='Existing isolated twelve-resident player probe; offscreen Base/missions/summon render, NOT interactive input or all-six-weapon certification';Log=$weaponLog}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $weaponOutput 'smoke-result.json') -Encoding utf8
}
Write-Output "Player smoke: exit $weaponExit; evidence=$weaponOutput"
if($weaponStop){throw $weaponStop}
if(-not $weaponComplete){throw 'Player smoke failed or did not complete; retain its report, do not retry automatically.'}
