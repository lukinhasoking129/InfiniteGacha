param([ValidatePattern('^[A-Za-z0-9-]+$')][string]$Attempt='Preparation',[ValidatePattern('^[A-Za-z0-9-]+$')][string]$Prepared='Prepared',[ValidateSet('Prepare','Derive')][string]$Mode='Prepare')
$ErrorActionPreference='Stop'
$creatureSource='C:/Users/Usuario/Documents/Projetos/Unity/Infinite Gacha/AssetSources/Meshy-v0.106.0'
$creatureProject=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$creatureOut=Join-Path $creatureSource $Attempt
if(Test-Path -LiteralPath $creatureOut){throw 'Never overwrite preparation evidence.'}
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count){throw 'Close Unity/Blender before this bounded local job.'}
$creatureHost=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($creatureHost.AvailableMBytes -lt 4096 -or $creatureHost.PercentCommittedBytesInUse -gt 80 -or (Get-PSDrive C).Free -lt 10GB){throw 'Host safety reserve unavailable.'}
New-Item -ItemType Directory -Path $creatureOut | Out-Null
$creatureScript=if($Mode -eq 'Derive'){'DeriveUnityCreaturesV106.py'}else{'PrepareMeshyCreaturesV106.py'}
$creatureInput=if($Mode -eq 'Derive'){$creatureProject+'/Vendor/MeshyCreaturesV106'}else{$creatureSource}
$creatureDestination=if($Mode -eq 'Derive'){$creatureProject+'/Assets/Resources/CreaturesMeshyV106'}else{$creatureSource+'/'+$Prepared}
$creatureArgs='--background --factory-startup --threads 2 --python-exit-code 1 --python "'+$creatureProject+'/Tools/AssetIntegration/'+$creatureScript+'" -- "'+$creatureInput+'" "'+$creatureDestination+'"'
$creatureProcess=Start-Process -FilePath 'C:/Program Files/Blender Foundation/Blender 4.4/blender.exe' -ArgumentList $creatureArgs -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $creatureOut 'blender.log') -RedirectStandardError (Join-Path $creatureOut 'blender-error.log')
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
    if($null -eq $creatureProcess.ExitCode -or $creatureProcess.ExitCode -ne 0){throw "Blender preparation exit $($creatureProcess.ExitCode)"}
} finally {
    if(-not $creatureProcess.HasExited){Stop-Process -Id $creatureProcess.Id}
    $creatureClock.Stop()
    $creatureSamples|Export-Csv -LiteralPath (Join-Path $creatureOut 'host.csv') -NoTypeInformation
    [pscustomobject]@{ExitCode=$creatureProcess.ExitCode;StopReason=$creatureStop;ElapsedSeconds=$creatureClock.Elapsed.TotalSeconds;Workers=2;Scope='Local skinned GLB preparation; no GPU or Unity admission'}|ConvertTo-Json|Set-Content -LiteralPath (Join-Path $creatureOut 'result.json') -Encoding utf8
}
Get-Content -LiteralPath (Join-Path $creatureOut 'blender.log') | Select-String 'CREATURE_PREPARED='
