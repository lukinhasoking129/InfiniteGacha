param()
$ErrorActionPreference='Stop'
$trafficRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$trafficMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($trafficMemory.AvailableMBytes -lt 4096 -or $trafficMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: no test launched.'}
$trafficCore='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll'
Add-Type -Path $trafficCore
$trafficReferences=@(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll' | ForEach-Object FullName)+@($trafficCore)
$trafficSources=@('Assets/Scripts/ResidentLocalAvoidance.cs','Assets/Editor/V083TrafficChecks.cs')
$trafficCode=($trafficSources | ForEach-Object {Get-Content -LiteralPath (Join-Path $trafficRoot $_) -Raw}) -join "`n"
# Join compilation units without moving their original using directives.
$trafficCode=[regex]::Replace($trafficCode,'(?m)^using .*;\r?\n','')
Add-Type -TypeDefinition ("using System; using System.Diagnostics; using UnityEngine;`n"+$trafficCode) -ReferencedAssemblies $trafficReferences
$trafficResult=[V083TrafficChecks]::Run()
$trafficFolder=Join-Path $trafficRoot 'Docs/0.83.0'
New-Item -ItemType Directory -Path $trafficFolder -Force|Out-Null
$trafficEvidence=[pscustomobject]@{Status='PASS';Utc=[DateTime]::UtcNow.ToString('o');Scope='Exact solver source + real UnityEngine vector math in .NET/PowerShell. NOT Unity PlayMode, renderer or Windows player.';
    Cpu=(Get-CimInstance Win32_Processor | Select-Object -First 1 -ExpandProperty Name);
    Sources=@($trafficSources | ForEach-Object {[pscustomobject]@{Path=$_;Sha256=(Get-FileHash -LiteralPath (Join-Path $trafficRoot $_)).Hash}});
    Host=[pscustomobject]@{AvailableMB=$trafficMemory.AvailableMBytes;CommitPercent=$trafficMemory.PercentCommittedBytesInUse};
    Result=$trafficResult}
$trafficRunFolder=Join-Path $trafficFolder ('LightChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $trafficRunFolder -Force|Out-Null
$trafficEvidence | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $trafficRunFolder 'result.json') -Encoding utf8
$trafficEvidence | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $trafficFolder 'lightweight-result.json') -Encoding utf8
[pscustomobject]@{Population=50;Samples=300;StepsPerSample=10;BaselineMathMedianMs=$trafficResult.baselineMedianMs;
    ControllerMedianMs=$trafficResult.medianMs;ControllerP95Ms=$trafficResult.p95Ms;WarmAllocatedBytes=$trafficResult.warmAllocatedBytes;
    Scope='Math/controller only, no Transform, terrain callback, animation, renderer or GPU'} |
    Export-Csv -LiteralPath (Join-Path $trafficRunFolder 'perf.csv') -NoTypeInformation -Encoding utf8
$trafficResult | Format-List
