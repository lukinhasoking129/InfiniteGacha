using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V100NavigationMetrics
{
    [Serializable] public sealed class Sample
    {
        public string operation;
        public double milliseconds;
        public long managedHeapDelta;
        public int buttons;
        public float headerHeight,dockHeight;
    }
    [Serializable] sealed class Report { public string scope="One synchronous UI operation plus Canvas layout; managed heap delta is not a GC allocation counter; no baseline/GPU/device claim"; public Sample[] samples; }
    static readonly List<Sample> samples=new List<Sample>();
    public static void Reset()=>samples.Clear();
    public static void Measure(NexusGlobalNavigationView view,string name,Action action)
    {
        long before=GC.GetTotalMemory(false);var timer=System.Diagnostics.Stopwatch.StartNew();
        action();Canvas.ForceUpdateCanvases();timer.Stop();
        samples.Add(new Sample { operation=name,milliseconds=timer.Elapsed.TotalMilliseconds,managedHeapDelta=GC.GetTotalMemory(false)-before,
            buttons=view.GetComponentsInChildren<Button>(true).Length,headerHeight=view.HeaderHeight,dockHeight=view.DockHeight });
    }
    public static void Save()
    {
        Directory.CreateDirectory("Docs/0.100.0");File.WriteAllText("Docs/0.100.0/navigation-metrics.json",JsonUtility.ToJson(new Report{samples=samples.ToArray()},true));
    }
}
