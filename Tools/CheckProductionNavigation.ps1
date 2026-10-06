param()
$ErrorActionPreference='Stop'
$navRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$navMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($navMemory.AvailableMBytes -lt 4096 -or $navMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: no test launched.'}
$navCore='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll'
Add-Type -Path $navCore
$navRefs=@(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll' | ForEach-Object FullName)+@($navCore)
$navSources=@('Assets/Scripts/DeterministicNavigation.cs','Assets/Editor/V090NavigationProbe.cs')
$navCode=($navSources | ForEach-Object {Get-Content -LiteralPath (Join-Path $navRoot $_) -Raw}) -join "`n"
$navCode=[regex]::Replace($navCode,'(?m)^using .*;\r?\n','')
# These DTOs expose precisely the fields read by the real solver. No simulation, renderer, native NavMesh or JsonUtility is mocked as certified.
$navDtos=@'
public class TacticalObstacleState {public int kind;public float x,z,width,depth,height,rotation;}
public class MissionRun {public int navigationRulesVersion;public bool openWorld,isFtuePrologue;public float mapHalfWidth,mapHalfDepth;public List<TacticalObstacleState> tacticalObstacles=new List<TacticalObstacleState>();}
public static class TowerChallengeRules {public static bool IsFloor20(MissionRun r)=>false;}
public static class MissionSimulation {public static float MapHalfWidth(MissionRun r)=>r.openWorld&&r.mapHalfWidth>0?r.mapHalfWidth:10;public static float MapHalfDepth(MissionRun r)=>r.openWorld&&r.mapHalfDepth>0?r.mapHalfDepth:7;}
'@
Add-Type -TypeDefinition ("using System;using System.Collections.Generic;using System.Runtime.CompilerServices;using System.Diagnostics;using UnityEngine;`n"+$navCode+$navDtos) -ReferencedAssemblies $navRefs
$navResult=[V090NavigationProbe]::Run()
$navFolder=Join-Path $navRoot ('Docs/0.90.0/LightChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $navFolder -Force|Out-Null
[pscustomobject]@{Status='PASS';Scope='Exact geometry solver + actual Unity vector math under .NET; NOT Unity/IL2CPP/scene or complete-game FPS';
    Utc=[DateTime]::UtcNow.ToString('o');Cpu=(Get-CimInstance Win32_Processor|Select-Object -First 1 -ExpandProperty Name);Result=$navResult;
    Sources=@($navSources|ForEach-Object {[pscustomobject]@{Path=$_;Sha256=(Get-FileHash -LiteralPath (Join-Path $navRoot $_)).Hash}})} |
    ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $navFolder 'navigation.json') -Encoding utf8
$navResult|Format-List
