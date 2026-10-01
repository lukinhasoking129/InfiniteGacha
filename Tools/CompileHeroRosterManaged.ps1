param([string]$Version='0.68.0')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$unityData='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data'
$runtime=Join-Path $unityData 'Tools/netcorerun/netcorerun.exe'
$compiler=Join-Path $unityData 'DotNetSdkRoslyn/csc.dll'
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'An existing Unity/Blender job is active.'}
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$folder=Join-Path $projectRoot "Docs/$Version/ManagedCompile/$stamp"
$scratch=Join-Path $projectRoot "Temp/RosterCompile-$stamp"
New-Item -ItemType Directory -Path $folder,$scratch -Force | Out-Null
$results=[Collections.Generic.List[object]]::new()
foreach($assembly in @('Assembly-CSharp','Assembly-CSharp-Editor')){
    $memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
    if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: compiler not launched.'}
    $input=Join-Path $projectRoot "Library/Bee/artifacts/1900b0aE.dag/$assembly.rsp"
    if(-not (Test-Path -LiteralPath $input)){throw 'Unity-generated compiler response file required.'}
    $lines=[Collections.Generic.List[string]]::new()
    foreach($line in (Get-Content -LiteralPath $input)){
        if($line -match '^-(out|refout):'){continue}
        # Source list is regenerated; Library/Bee artifacts are NEVER replaced.
        if($line -match '^"Assets/.*\.cs"$'){continue}
        if($line -match '^-r:.*Assembly-CSharp\.ref\.dll"$'){
            $lines.Add('-r:"'+(Join-Path $scratch 'Assembly-CSharp.ref.dll')+'"');continue
        }
        $lines.Add($line)
    }
    $lines.Add('-out:"'+(Join-Path $scratch "$assembly.dll")+'"')
    $lines.Add('-refout:"'+(Join-Path $scratch "$assembly.ref.dll")+'"')
    $sourceRoot=if($assembly -eq 'Assembly-CSharp'){'Assets/Scripts'}else{'Assets/Editor'}
    foreach($source in (Get-ChildItem -LiteralPath (Join-Path $projectRoot $sourceRoot) -Recurse -Filter '*.cs')){
        $lines.Add('"'+$source.FullName+'"')
    }
    $rsp=Join-Path $scratch "$assembly.rsp"
    $lines | Set-Content -LiteralPath $rsp -Encoding utf8
    $log=Join-Path $folder "$assembly.log";$err=Join-Path $folder "$assembly.stderr.log"
    $process=Start-Process -FilePath $runtime -ArgumentList ('"'+$compiler+'" @"'+$rsp+'"') -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $log -RedirectStandardError $err
    # Keep the process handle alive before a short compiler can exit. Windows
    # PowerShell otherwise sometimes reports a null ExitCode after WaitForExit.
    $compilerHandle=$process.Handle
    try{$process.PriorityClass='BelowNormal'}catch{}
    $stop=$null;$samples=[Collections.Generic.List[object]]::new();$timer=[Diagnostics.Stopwatch]::StartNew()
    try{
        while(-not $process.WaitForExit(1000)){
            $memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
            $current=Get-Process -Id $process.Id -ErrorAction SilentlyContinue
            $private=if($current){[math]::Round($current.PrivateMemorySize64/1MB)}else{0}
            $samples.Add([pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');AvailableMB=$memory.AvailableMBytes;Commit=$memory.PercentCommittedBytesInUse;CompilerPrivateMB=$private})
            if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80 -or $private -gt 1024){$stop='Memory guard exceeded.'}
            if($timer.Elapsed.TotalSeconds -gt 120){$stop='Compiler timeout.'}
            if($stop){Stop-Process -Id $process.Id -ErrorAction SilentlyContinue;$process.WaitForExit(5000)|Out-Null;break}
        }
        $exit=if($stop){125}else{$process.ExitCode}
        if($null -eq $exit){$stop='Compiler exit code unavailable; compilation not certified.';$exit=126}
    }finally{if(-not $process.HasExited){Stop-Process -Id $process.Id -ErrorAction SilentlyContinue}}
    $samples | Export-Csv -LiteralPath (Join-Path $folder "$assembly-host.csv") -NoTypeInformation -Encoding utf8
    $results.Add([pscustomobject]@{Assembly=$assembly;ExitCode=$exit;StopReason=$stop;Seconds=[math]::Round($timer.Elapsed.TotalSeconds,2);Log=$log;Scope='Managed compilation only; not Unity tests/player build.'})
    $results | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $folder 'result.json') -Encoding utf8
    Get-Content -LiteralPath $log,$err
    if($exit -ne 0){throw "Managed compiler failed/stopped: $assembly ($exit). No automatic retry."}
}
Write-Output "Managed-only compilation complete: $folder"
