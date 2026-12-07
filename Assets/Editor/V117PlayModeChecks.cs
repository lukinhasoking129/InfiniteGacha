using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Arena renderer/avatars from the game; controlled actions, not a timing benchmark.
[InitializeOnLoad]
public static partial class V117PlayModeChecks
{
    const string Key="V117.Active",Mode="V117.Candidate",Output="V117.Output",First="V117.First",Count="V117.Count";
    static IEnumerator work;static IDisposable isolated;static bool ended;static int checks,exit;static string error;static double deadline;
    static string Folder=>SessionState.GetString(Output,"");
    static bool Candidate=>SessionState.GetBool(Mode,false);
    static V117PlayModeChecks(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBaselineBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    public static void RunBaselineBladesBatch()=>Begin(false,0,2);
    public static void RunBladesBatch()=>Begin(true,0,2);
    public static void RunBaselineSpearBoltBatch()=>Begin(false,2,2);
    public static void RunSpearBoltBatch()=>Begin(true,2,2);
    public static void RunBaselineGunMagicBatch()=>Begin(false,4,2);
    public static void RunGunMagicBatch()=>Begin(true,4,2);
    static void Begin(bool candidate,int first=0,int count=6)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Key,true);SessionState.SetBool(Mode,candidate);SessionState.SetInt(First,first);SessionState.SetInt(Count,count);SessionState.SetString(Output,"Docs/0.117.0/Comparison/"+(candidate?"Candidate":"Baseline")+"-"+first+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(Folder);Subscribe();EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){work=null;ended=false;checks=exit=0;error=null;deadline=EditorApplication.timeSinceStartup+420;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string message,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))error=message;}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(ended)return;
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Deadline");return;}
        if(!EditorApplication.isPlaying)return;
        try{if(work==null){isolated=GameSaveService.OpenIsolatedValidationStore();work=Sequence(Run());}if(!work.MoveNext())Finish(true,"Actual arena/avatars, controlled bounded weapon fixture. No simulation timing, audio, real-time FPS or device certification.");}
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Finish(bool ok,string reason)
    {
        if(ended)return;ended=true;exit=ok?0:1;(work as IDisposable)?.Dispose();work=null;isolated?.Dispose();isolated=null;
        File.WriteAllText(Folder+"/result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static IEnumerator Sequence(IEnumerator source)
    {try{while(source.MoveNext()){if(source.Current is IEnumerator child){var nested=Sequence(child);try{while(nested.MoveNext())yield return nested.Current;}finally{(nested as IDisposable)?.Dispose();}}else yield return source.Current;}}finally{(source as IDisposable)?.Dispose();}}
    static IEnumerator Frame(){int start=Time.frameCount;while(Time.frameCount==start)yield return null;}
}
