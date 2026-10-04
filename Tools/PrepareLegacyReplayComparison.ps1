param([string]$BaselineRef='checkpoint-pre-v074-compositional-depth')
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if(@(Get-Process Unity,blender -ErrorAction SilentlyContinue).Count -gt 0){throw 'Finish existing Unity/Blender work first.'}
$memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard.'}
$stamp=Get-Date -Format 'yyyyMMdd-HHmmss'
$scratch=Join-Path $projectRoot "Temp/LegacyReplay-$stamp"
$folder=Join-Path $projectRoot "Docs/0.74.0/LegacyComparison/$stamp"
New-Item -ItemType Directory -Path $scratch,$folder -Force|Out-Null
$archive=Join-Path $scratch 'baseline-sources.zip'
& git -C $projectRoot archive --format=zip "--output=$archive" $BaselineRef Assets/Scripts
if($LASTEXITCODE -ne 0){throw 'Cannot read checkpoint.'}
Expand-Archive -LiteralPath $archive -DestinationPath $scratch
# Mechanical adapter only: Unity does not register JsonUtility DTOs from a DLL
# dynamically loaded after domain startup. The test bridges DTOs by public fields.
foreach($source in Get-ChildItem -LiteralPath (Join-Path $scratch 'Assets/Scripts') -Filter '*.cs' -Recurse){
    $text=Get-Content -LiteralPath $source.FullName -Raw
    $text=$text.Replace('UnityEngine.JsonUtility.FromJson<','LegacyJsonBridge.FromJson<').Replace('JsonUtility.FromJson<','LegacyJsonBridge.FromJson<')
    $text=$text.Replace('UnityEngine.JsonUtility.ToJson(','LegacyJsonBridge.ToJson(').Replace('JsonUtility.ToJson(','LegacyJsonBridge.ToJson(')
    [IO.File]::WriteAllText($source.FullName,$text)
}
$bridge='public static class LegacyJsonBridge { public static System.Func<System.Type,string,object> Decode; public static System.Func<object,bool,string> Encode; public static T FromJson<T>(string json) { return (T)Decode(typeof(T),json); } public static string ToJson(object value,bool pretty=false) { return Encode(value,pretty); } }'
[IO.File]::WriteAllText((Join-Path $scratch 'Assets/Scripts/LegacyJsonBridge.cs'),$bridge)
$lines=[Collections.Generic.List[string]]::new()
foreach($line in Get-Content -LiteralPath (Join-Path $projectRoot 'Library/Bee/artifacts/1900b0aE.dag/Assembly-CSharp.rsp')){
    if($line -match '^-(out|refout):' -or $line -match '^"Assets/.*\.cs"$'){continue}
    $lines.Add($line)
}
$assembly=Join-Path $folder 'LegacySnapshot.dll'
$lines.Add('-out:"'+$assembly+'"')
foreach($source in Get-ChildItem -LiteralPath (Join-Path $scratch 'Assets/Scripts') -Filter '*.cs' -Recurse){$lines.Add('"'+$source.FullName+'"')}
$rsp=Join-Path $scratch 'legacy.rsp';$lines|Set-Content -LiteralPath $rsp -Encoding utf8
$unityData='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data'
$process=Start-Process -FilePath (Join-Path $unityData 'Tools/netcorerun/netcorerun.exe') -ArgumentList ('"'+(Join-Path $unityData 'DotNetSdkRoslyn/csc.dll')+'" @"'+$rsp+'"') -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $folder 'compile.log') -RedirectStandardError (Join-Path $folder 'compile.stderr.log')
$compilerHandle=$process.Handle;$process.PriorityClass='BelowNormal';$timer=[Diagnostics.Stopwatch]::StartNew()
try{
    while(-not $process.WaitForExit(1000)){
        $memory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
        if($memory.AvailableMBytes -lt 4096 -or $memory.PercentCommittedBytesInUse -gt 80 -or $process.PrivateMemorySize64 -gt 1GB -or $timer.Elapsed.TotalSeconds -gt 120){throw 'Compiler safety stop.'}
    }
    if($process.ExitCode -ne 0){Get-Content -LiteralPath (Join-Path $folder 'compile.log');throw 'Legacy snapshot failed to compile.'}
}finally{if(-not $process.HasExited){Stop-Process -Id $process.Id}}
$assembly|Set-Content -LiteralPath (Join-Path $projectRoot 'Docs/0.74.0/legacy-comparison-assembly-path.txt') -Encoding utf8
Write-Output "Read-only baseline compiled: $BaselineRef -> $assembly. No player save or workspace source changed."
