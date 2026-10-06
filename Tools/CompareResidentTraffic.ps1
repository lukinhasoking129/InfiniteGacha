param()
$ErrorActionPreference='Stop'
$residentCompareRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$residentCompareMemory=Get-CimInstance Win32_PerfFormattedData_PerfOS_Memory
if($residentCompareMemory.AvailableMBytes -lt 4096 -or $residentCompareMemory.PercentCommittedBytesInUse -gt 80){throw 'Memory guard: comparison not started.'}
$residentCompareCore='C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed/UnityEngine/UnityEngine.CoreModule.dll'
Add-Type -Path $residentCompareCore
$residentCompareRefs=@(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll' | ForEach-Object FullName)+@($residentCompareCore)
$residentCompareOld=(& git -C $residentCompareRoot show 'checkpoint-pre-v0890-resident-destinations:Assets/Scripts/ResidentLocalAvoidance.cs') -join "`n"
if($LASTEXITCODE -ne 0){throw 'Recoverable baseline source missing.'}
$residentCompareOld=$residentCompareOld.Replace('ResidentLocalAvoidance','ResidentAvoidanceBaseline089')
$residentCompareNew=Get-Content -LiteralPath (Join-Path $residentCompareRoot 'Assets/Scripts/ResidentLocalAvoidance.cs') -Raw
$residentCompareProbe=@'
public static class ResidentPaired089
{
    public static double[] Run()
    {
        var old = new ResidentAvoidanceBaseline089(); var candidate = new ResidentLocalAvoidance();
        var p = new Vector3[50]; var g = new Vector3[50];
        for(int i=0;i<50;i++){int lane=i/10,offset=i%5;bool right=i%10>=5;p[i]=new Vector3((right?1:-1)*(2+offset*1.7f),0,(lane-2)*2.4f);g[i]=new Vector3(-p[i].x,0,p[i].z);}
        var a=new double[300];var b=new double[300];var timer=new Stopwatch();
        for(int pass=-100;pass<300;pass++)for(int order=0;order<2;order++)
        {
            bool useOld=((pass&1)==order);timer.Restart();
            for(int rep=0;rep<10;rep++)
            {
                if(useOld){old.Begin(50);for(int i=0;i<50;i++)old.Set(i,p[i],g[i],true,true);for(int i=0;i<50;i++)old.TryStep(i,.0167f,true,null,out _);}
                else{candidate.Begin(50);for(int i=0;i<50;i++)candidate.Set(i,p[i],g[i],true,true);for(int i=0;i<50;i++)candidate.TryStep(i,.0167f,true,null,out _);}
            }
            timer.Stop();if(pass>=0){if(useOld)a[pass]=timer.Elapsed.TotalMilliseconds/10;else b[pass]=timer.Elapsed.TotalMilliseconds/10;}
        }
        long before=GC.GetAllocatedBytesForCurrentThread();
        for(int pass=0;pass<1000;pass++){candidate.Begin(50);for(int i=0;i<50;i++)candidate.Set(i,p[i],g[i],true,true);for(int i=0;i<50;i++)candidate.TryStep(i,.0167f,true,null,out _);}
        long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
        Array.Sort(a);Array.Sort(b);return new double[]{a[150],a[285],b[150],b[285],bytes};
    }
}
'@
$residentCompareCode=[regex]::Replace(($residentCompareOld+"`n"+$residentCompareNew+"`n"+$residentCompareProbe),'(?m)^using .*;\r?\n','')
# Tool-only compilation; no dynamic code is added to the game/IL2CPP runtime.
Add-Type -TypeDefinition ("using System;using System.Diagnostics;using UnityEngine;`n"+$residentCompareCode) -ReferencedAssemblies $residentCompareRefs
$residentCompareValues=[ResidentPaired089]::Run()
$residentCompareResult=[pscustomobject]@{Utc=[DateTime]::UtcNow.ToString('o');Cpu=(Get-CimInstance Win32_Processor | Select-Object -First 1 -ExpandProperty Name);
    Scope='Paired exact old/current solver sources in one .NET process using real UnityEngine vectors; alternating order, 50 agents, 100 warmups/300 samples/10 iterations. NOT Unity renderer/player FPS.';
    BaselineCommit='0f56f3c7ef14f8a80db1aa99acd3dbe5e74a56b1';CandidateSha256=(Get-FileHash -LiteralPath (Join-Path $residentCompareRoot 'Assets/Scripts/ResidentLocalAvoidance.cs')).Hash;
    BeforeMedianMs=$residentCompareValues[0];BeforeP95Ms=$residentCompareValues[1];AfterMedianMs=$residentCompareValues[2];AfterP95Ms=$residentCompareValues[3];WarmAllocatedBytes=$residentCompareValues[4];
    Gate='P95 <= old P95 * 1.15 + 0.02ms AND < 1ms; warm allocations = 0';
    Passed=($residentCompareValues[3] -le $residentCompareValues[1]*1.15+.02 -and $residentCompareValues[3] -lt 1 -and $residentCompareValues[4] -eq 0)}
$residentCompareFolder=Join-Path $residentCompareRoot ('Docs/0.89.0/PairedPerf-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $residentCompareFolder -Force | Out-Null
$residentCompareResult | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $residentCompareFolder 'result.json') -Encoding utf8
$residentCompareResult | ConvertTo-Json
if(!$residentCompareResult.Passed){throw 'Local controller regression gate failed.'}
