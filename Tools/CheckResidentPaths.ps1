param()
$ErrorActionPreference='Stop'
$pathRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$pathMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($pathMemory.AvailableMBytes -lt 4096 -or $pathMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: no test launched.'}
$pathCore='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll'
Add-Type -Path $pathCore
$pathRefs=@(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll'|ForEach-Object FullName)+@($pathCore)
$pathSources=@('Assets/Scripts/ResidentGridPathfinder.cs','Assets/Editor/V090ResidentPathProbe.cs')
$pathCode=($pathSources|ForEach-Object {Get-Content -LiteralPath (Join-Path $pathRoot $_) -Raw}) -join "`n"
$pathCode=[regex]::Replace($pathCode,'(?m)^using .*;\r?\n','')
Add-Type -TypeDefinition ("using System;using System.Collections.Generic;using System.Diagnostics;using UnityEngine;`n"+$pathCode) -ReferencedAssemblies $pathRefs
$pathResult=[V090ResidentPathProbe]::Run()
$pathFolder=Join-Path $pathRoot ('Docs/0.90.0/LightChecks/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $pathFolder -Force|Out-Null
[pscustomobject]@{Status='PASS';Scope='50 path requests, exact original BFS comparison over 1000 cases. NOT full game, renderer, GC/frame or GPU';Utc=[DateTime]::UtcNow.ToString('o');Result=$pathResult;
    Sources=@($pathSources|ForEach-Object {[pscustomobject]@{Path=$_;Sha256=(Get-FileHash -LiteralPath (Join-Path $pathRoot $_)).Hash}})}|
    ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $pathFolder 'resident-paths.json') -Encoding utf8
$pathResult|Format-List
