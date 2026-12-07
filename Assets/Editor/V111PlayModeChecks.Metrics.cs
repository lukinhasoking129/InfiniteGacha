using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public static partial class V111PlayModeChecks
{
    static IEnumerator OpeningMetrics(EquipmentDetailsUI record,Canvas canvas,EquipmentInstance item)
    {
        for(int i=0;i<5;i++){record.Show(item);Canvas.ForceUpdateCanvases();yield return null;record.Hide();yield return null;}
        var samples=new double[30];long allocated=0;int peakObjects=0;
        for(int i=0;i<samples.Length;i++)
        {
            long start=GC.GetAllocatedBytesForCurrentThread();var clock=System.Diagnostics.Stopwatch.StartNew();
            record.Show(item);Canvas.ForceUpdateCanvases();clock.Stop();
            samples[i]=clock.Elapsed.TotalMilliseconds;allocated+=GC.GetAllocatedBytesForCurrentThread()-start;
            peakObjects=Math.Max(peakObjects,canvas.GetComponentsInChildren<Transform>(true).Length);
            yield return null;record.Hide();yield return null;
        }
        Array.Sort(samples);
        long calibrationStart=GC.GetAllocatedBytesForCurrentThread();var probe=new byte[1024];System.GC.KeepAlive(probe);bool allocationCounterAvailable=GC.GetAllocatedBytesForCurrentThread()>calibrationStart;
        string mode=SessionState.GetBool(Flag+".Baseline",false)?"baseline":"candidate";
        File.WriteAllText(Folder+"/opening-metrics-"+mode+".txt",
            "Scope: isolated PlayMode, same V111 fixture and canvas; 5 warmups, 30 Show+ForceUpdateCanvases, close/frame between samples. CPU main-thread synchronous work only; not input-to-photon, frame time, GPU or devices.\n"+
            "Unity="+Application.unityVersion+"; CPU="+SystemInfo.processorType+"; RAM MiB="+SystemInfo.systemMemorySize+"; GPU="+SystemInfo.graphicsDeviceName+"; screen="+Screen.width+"x"+Screen.height+"; scale="+canvas.scaleFactor+"\n"+
            "p50 ms="+samples[15].ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+"; p95 ms="+samples[28].ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+"; mean allocated bytes="+(allocationCounterAvailable?(allocated/30).ToString():"unavailable: counter failed allocation probe")+"; peak hierarchy transforms="+peakObjects+"; live cameras="+UnityEngine.Object.FindObjectsOfType<Camera>().Length+"\n"+
            "Native/GPU allocations and peak memory not measured. No automatic preview is requested. Comparison/effect/update/3D/close metrics remain separate and not measured by this counter.");
    }
}
