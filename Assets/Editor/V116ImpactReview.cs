using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Real arena A/B. Baseline records logical states/events once; candidate plays that exact tape.</summary>
[InitializeOnLoad]
public static partial class V116ImpactReview
{
    const string Key="V116.Review", Mode="V116.Review.Mode", Output="V116.Review.Output";
    const string TapePath="Docs/0.116.0/Comparison/sequence.json.gz";
    [Serializable] public sealed class Cue { public string actor,target; public int amount; public bool critical; }
    [Serializable] public sealed class Sample { public MissionRun run; public Cue[] cues; public int segment; }
    [Serializable] public sealed class Tape { public int fps=20; public Sample[] frames; }
    static IEnumerator work; static bool finished,started; static int exit,checks; static string error; static double deadline;
    static string Folder=>SessionState.GetString(Output,"");
    static bool Candidate=>SessionState.GetBool(Mode,false);
    static V116ImpactReview(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBaselineBatch()=>Begin(false);
    public static void RunCandidateBatch()=>Begin(true);
    public static void RunBaselineCleanBatch()=>throw new InvalidOperationException("Clean framing attempt rejected after visual inspection; preserve its failed evidence. Runtime is now candidate.");
    static void Begin(bool candidate,string label=null)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        if(!candidate&&File.Exists(TapePath))throw new InvalidOperationException("Baseline tape is immutable");
        if(candidate&&!File.Exists(TapePath))throw new InvalidOperationException("Actual baseline tape required; never synthesize one");
        SessionState.SetBool(Key,true);SessionState.SetBool(Mode,candidate);
        SessionState.SetString(Output,"Docs/0.116.0/Comparison/"+(label??(candidate?"Candidate":"Baseline"))+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(Folder);Subscribe();EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){work=null;finished=started=false;checks=exit=0;error=null;deadline=EditorApplication.timeSinceStartup+360;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string text,string stack,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))error=text;}
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(finished)return;
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Review deadline");return;}
        if(!EditorApplication.isPlaying)return;
        try
        {
            if(!started){var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.StartupUI==null||CombatPresentationController.Instance==null)return;started=true;work=Sequence(Run(ui));}
            if(!work.MoveNext())Finish(true,"Actual Unity arena frames at 20 fps, fixed 50 ms logical step, 1x; exact same logical tape/events. Video has no recorded audio; not a real-time FPS benchmark or device test.");
        }catch(Exception e){Finish(false,e.ToString());}
    }
    static IEnumerator Sequence(IEnumerator source)
    {
        try{while(source.MoveNext()){if(source.Current is IEnumerator child){var nested=Sequence(child);try{while(nested.MoveNext())yield return nested.Current;}finally{(nested as IDisposable)?.Dispose();}}else yield return source.Current;}}
        finally{(source as IDisposable)?.Dispose();}
    }
    static IEnumerator Frame(){int frame=Time.frameCount;while(Time.frameCount==frame)yield return null;}
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;exit=success?0:1;
        (work as IDisposable)?.Dispose();work=null;
        File.WriteAllText(Folder+"/result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static Tape ReadTape(){using(var file=File.OpenRead(TapePath))using(var zip=new GZipStream(file,CompressionMode.Decompress))using(var reader=new StreamReader(zip))return JsonUtility.FromJson<Tape>(reader.ReadToEnd());}
    static void WriteTape(Tape tape){Directory.CreateDirectory(Path.GetDirectoryName(TapePath));using(var file=new FileStream(TapePath,FileMode.CreateNew))using(var zip=new GZipStream(file,CompressionMode.Compress))using(var writer=new StreamWriter(zip))writer.Write(JsonUtility.ToJson(tape));}
}
