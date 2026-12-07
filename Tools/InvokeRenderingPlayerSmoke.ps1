param([string]$Version='0.105.0',[ValidateRange(2,20)][int]$MinimumFreeDiskGiB=4)
$ErrorActionPreference='Stop'
$renderProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$renderPlayer=Join-Path $renderProject "Builds/InfiniteGacha-v$Version-Windows/InfiniteGacha.exe"
if(-not (Test-Path -LiteralPath $renderPlayer)){throw 'Official versioned Windows build required.'}
if(@(Get-Process Unity,InfiniteGacha,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'Existing process active; no user process was stopped.'}
function Read-RenderBudget([int]$OwnedPid=0){
    $renderMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
    $renderPrivate=0
    if($OwnedPid -gt 0){$renderActive=Get-Process -Id $OwnedPid -ErrorAction SilentlyContinue;if($renderActive){$renderPrivate=[math]::Round($renderActive.PrivateMemorySize64/1MB)}}
    [pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$renderMemory.AvailableMBytes;CommitPercent=$renderMemory.PercentCommittedBytesInUse;PrivateMB=$renderPrivate;FreeGiB=(Get-PSDrive C).Free/1GB}
}
function Render-Violation($Sample){
    if($Sample.AvailableMB -lt 4096){return 'Free RAM below 4096 MiB.'}
    if($Sample.CommitPercent -gt 80){return 'Host committed memory above 80%.'}
    if($Sample.PrivateMB -gt 5120){return 'Owned player private memory above 5120 MiB.'}
    if($Sample.FreeGiB -lt $MinimumFreeDiskGiB){return 'Authorized disk reserve exceeded.'}
    return $null
}
$renderInitial=Read-RenderBudget;$renderStop=Render-Violation $renderInitial
if($renderStop){throw $renderStop}
$renderOutput=Join-Path $renderProject ('Docs/'+$Version+'/PlayerSmoke/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(Test-Path -LiteralPath $renderOutput){throw 'Existing smoke evidence is immutable.'}
New-Item -ItemType Directory -Path $renderOutput | Out-Null
$renderLog=Join-Path $renderOutput 'player.log'
$renderArgs="-screen-width 1920 -screen-height 1080 -screen-fullscreen 0 -infiniteGachaValidation -v0452-performance -performanceQuick -performanceOutput `"$renderOutput`" -logFile `"$renderLog`""
$renderSamples=[Collections.Generic.List[object]]::new();$renderSamples.Add($renderInitial)
$renderProcess=$null;$renderExit=125;$renderPass=$false;$renderTimer=[Diagnostics.Stopwatch]::StartNew()
try {
    $renderProcess=Start-Process -FilePath $renderPlayer -WorkingDirectory $renderProject -ArgumentList $renderArgs -WindowStyle Hidden -PassThru
    while(-not $renderProcess.WaitForExit(5000)){
        $renderSample=Read-RenderBudget $renderProcess.Id;$renderSamples.Add($renderSample);$renderStop=Render-Violation $renderSample
        if(-not $renderStop -and $renderTimer.Elapsed.TotalSeconds -gt 600){$renderStop='Bounded player timeout.'}
        if($renderStop){Stop-Process -Id $renderProcess.Id -ErrorAction SilentlyContinue;$renderProcess.WaitForExit(10000)|Out-Null;break}
    }
    if(-not $renderStop){$renderExit=$renderProcess.ExitCode}
    $renderPass=($renderExit -eq 0 -and (Test-Path -LiteralPath $renderLog) -and (Select-String -LiteralPath $renderLog -Pattern 'V0452_PERFORMANCE_PASS' -Quiet))
} finally {
    if($renderProcess -and -not $renderProcess.HasExited){Stop-Process -Id $renderProcess.Id -ErrorAction SilentlyContinue}
    $renderTimer.Stop();$renderSamples.Add((Read-RenderBudget))
    $renderSamples|Export-Csv -LiteralPath (Join-Path $renderOutput 'host.csv') -NoTypeInformation -Encoding utf8
    [pscustomobject]@{Passed=$renderPass;ExitCode=$renderExit;StopReason=$renderStop;MinimumFreeDiskGiB=$MinimumFreeDiskGiB;ElapsedSeconds=$renderTimer.Elapsed.TotalSeconds;Scope='Disposable twelve-resident Base, three arenas, return and actual summon summary; explicit offscreen GPU rendering. Not interactive input, all poses or mobile certification.';Log=$renderLog}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $renderOutput 'result.json') -Encoding utf8
}
Write-Output "Player smoke: exit $renderExit; evidence=$renderOutput"
if($renderStop){throw $renderStop}
if(-not $renderPass){throw 'Player smoke failed; retain evidence, no automatic retry.'}
