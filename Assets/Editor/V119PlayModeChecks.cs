using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Real arena/native audio mixer, explicit controlled facts. Not a live battle/FPS benchmark.
[InitializeOnLoad]
public static partial class V119PlayModeChecks
{
    const string Key="V119.Active",Mode="V119.Candidate",Output="V119.Output";
    static IEnumerator work;static IDisposable isolated;static bool ended;static int checks,exit;static string error;static double deadline;
    static string Folder=>SessionState.GetString(Output,"");
    static bool Candidate=>SessionState.GetBool(Mode,false);
    static bool Lifecycle=>SessionState.GetBool("V119.Lifecycle",false);
    static bool Gallery=>SessionState.GetBool("V119.Gallery",false);
    static V119PlayModeChecks(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBaselineBatch()=>throw new InvalidOperationException("Reference captured before runtime edits; frozen, cannot regenerate BEFORE from candidate.");
    public static void RunBatch()=>Begin(true);
    public static void RunLifecycleBatch()=>Begin(true,true);
    public static void RunGalleryBatch()=>Begin(true,false,true);
    static void Begin(bool candidate,bool lifecycle=false,bool gallery=false)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Key,true);SessionState.SetBool(Mode,candidate);SessionState.SetBool("V119.Lifecycle",lifecycle);SessionState.SetBool("V119.Gallery",gallery);SessionState.SetString(Output,"Docs/0.119.0/Comparison/"+(lifecycle?"Lifecycle":gallery?"Gallery":candidate?"Candidate":"Baseline")+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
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
        try{if(work==null){isolated=GameSaveService.OpenIsolatedValidationStore();work=Sequence(Lifecycle?RunLifecycle():Run());}if(!work.MoveNext())Finish(true,Lifecycle?"Native Unity lifecycle/queue/pause/pool checks. Not audible/device/FPS certification.":"Native mixer/arena, controlled facts, 240frames at20fps. No live battle/device/FPS certification.");}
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
