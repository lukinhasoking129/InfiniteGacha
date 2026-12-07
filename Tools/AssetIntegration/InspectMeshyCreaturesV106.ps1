param([ValidatePattern('^[A-Za-z0-9-]+$')][string]$Attempt='Inspection')
$ErrorActionPreference='Stop'
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureBlender='C:/Program Files/Blender Foundation/Blender 4.4/blender.exe'
$creatureOut=Join-Path $creatureSource $Attempt
if(Test-Path -LiteralPath $creatureOut){throw 'Never overwrite inspection evidence.'}
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count){throw 'Close Unity/Blender before this bounded local job.'}
$creatureHost=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($creatureHost.AvailableMBytes -lt 4096 -or $creatureHost.PercentCommittedBytesInUse -gt 80 -or (Get-PSDrive C).Free -lt 10GB){throw 'Host safety reserve unavailable.'}
New-Item -ItemType Directory -Path $creatureOut | Out-Null
$creatureArgs='--background --factory-startup --threads 2 --python-exit-code 1 --python "'+$creatureProject+'/Tools/AssetIntegration/InspectMeshyCreaturesV106.py" -- "'+$creatureSource+'" "'+$creatureOut+'/fbx-inspection.json"'
$creatureProcess=Start-Process -FilePath $creatureBlender -ArgumentList $creatureArgs -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $creatureOut 'blender.log') -RedirectStandardError (Join-Path $creatureOut 'blender-error.log')
$creatureHandle=$creatureProcess.Handle
$creatureSamples=[Collections.Generic.List[object]]::new()
$creatureClock=[Diagnostics.Stopwatch]::StartNew()
$creatureStop=$null
try {
    while(-not $creatureProcess.WaitForExit(5000)){
        $creatureHost=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
        $creatureProcess.Refresh()
        $creatureSamples.Add([pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$creatureHost.AvailableMBytes;CommitPercent=$creatureHost.PercentCommittedBytesInUse;PrivateMB=[math]::Round($creatureProcess.PrivateMemorySize64/1MB)})
        if($creatureHost.AvailableMBytes -lt 4096 -or $creatureHost.PercentCommittedBytesInUse -gt 80 -or $creatureProcess.PrivateMemorySize64 -gt 5120MB){$creatureStop='Memory guard';break}
        if((Get-PSDrive C).Free -lt 10GB){$creatureStop='Disk guard';break}
        if($creatureClock.Elapsed.TotalSeconds -gt 300){$creatureStop='Bounded timeout';break}
    }
    if($creatureStop){Stop-Process -Id $creatureProcess.Id; $creatureProcess.WaitForExit();throw $creatureStop}
    $creatureProcess.WaitForExit()
    if($null -eq $creatureProcess.ExitCode -or $creatureProcess.ExitCode -ne 0){throw "Blender inspection exit $($creatureProcess.ExitCode)"}
} finally {
    if(-not $creatureProcess.HasExited){Stop-Process -Id $creatureProcess.Id}
    $creatureClock.Stop()
    $creatureSamples|Export-Csv -LiteralPath (Join-Path $creatureOut 'host.csv') -NoTypeInformation
    [pscustomobject]@{ExitCode=$creatureProcess.ExitCode;StopReason=$creatureStop;ElapsedSeconds=$creatureClock.Elapsed.TotalSeconds;Workers=2;Scope='Copied FBX inspection; no GPU or Unity admission'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $creatureOut 'result.json') -Encoding utf8
}
Get-Content -LiteralPath (Join-Path $creatureOut 'blender.log') | Select-String 'CREATURE_SOURCE='
