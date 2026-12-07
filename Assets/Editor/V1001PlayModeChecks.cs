using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Native RectTransform regression in an empty scene, not a graphical game load.
[InitializeOnLoad]
public static class V1001PlayModeChecks
{
    const string Flag="V1001.RegionRegression";
    static bool started,finished;
    static int checks,exit;
    static double deadline;
    static V1001PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Flag+".Done",false);SessionState.SetInt(Flag+".Exit",0);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=false;finished=SessionState.GetBool(Flag+".Done",false);checks=0;
        exit=SessionState.GetInt(Flag+".Exit",0);deadline=EditorApplication.timeSinceStartup+120;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type)
    {if(!finished && (type==LogType.Error || type==LogType.Exception))Finish(false,message+"\n"+trace);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag);SessionState.EraseBool(Flag+".Done");SessionState.EraseInt(Flag+".Exit");EditorApplication.update-=Tick;
            Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;
        }
        if(finished)return;
        if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;started=true;
        Run();
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static bool Near(Vector2 a,Vector2 b)=>(a-b).sqrMagnitude<.001f;
    static void Run()
    {
        GameObject root=null,orphan=null,unparentedSafe=null;
        float oldTop=NexusPageRegion.Top,oldBottom=NexusPageRegion.Bottom;
        try
        {
            root=new GameObject("IsolatedRegionCanvas",typeof(RectTransform),typeof(Canvas));
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var rect=RosterUiElements.Rect("Content",root.transform);
            var probe=rect.gameObject.AddComponent<V1001RegionDimensionsProbe>();
            NexusPageRegion.Bind(rect);var region=rect.GetComponent<NexusPageRegion>();
            Check(Near(rect.anchorMin,Vector2.zero) && Near(rect.anchorMax,Vector2.one),"Binding does not stretch content");
            Check(probe.changes>0,"Native dimension callbacks not exercised");
            int unchanged=probe.changes;var timer=Stopwatch.StartNew();
            for(int i=0;i<1000;i++)region.Apply();
            Check(probe.changes==unchanged,"Identical layout still writes RectTransform");
            for(int i=0;i<500;i++)
            {
                int before=probe.changes;
                NexusPageRegion.SetInsets(78+i%2,84+i%3);
                Check(probe.changes-before<=8,"Recursive native layout notifications");
                var expectedMin=new Vector2(16+Screen.safeArea.xMin/canvas.scaleFactor,
                    NexusPageRegion.Bottom+Screen.safeArea.yMin/canvas.scaleFactor);
                var expectedMax=new Vector2(-16-(Screen.width-Screen.safeArea.xMax)/canvas.scaleFactor,
                    -NexusPageRegion.Top-(Screen.height-Screen.safeArea.yMax)/canvas.scaleFactor);
                Check(Near(rect.offsetMin,expectedMin) && Near(rect.offsetMax,expectedMax),"Insets changed their intended geometry");
                before=probe.changes;region.Apply();Check(probe.changes==before,"Reapply after an inset change dirties layout");
            }
            Check(timer.Elapsed.TotalSeconds<5,"Isolated layout loop exceeded five seconds");
            rect.gameObject.SetActive(false);var inactiveMin=rect.offsetMin;
            NexusPageRegion.SetInsets(101,99);Check(Near(rect.offsetMin,inactiveMin),"Disabled component remains subscribed");
            rect.gameObject.SetActive(true);Check(Mathf.Abs(rect.offsetMin.y-99-Screen.safeArea.yMin/canvas.scaleFactor)<.02f,"Reactivation lost current insets");
            for(int i=0;i<100;i++){rect.gameObject.SetActive(false);rect.gameObject.SetActive(true);}
            unchanged=probe.changes;region.Apply();Check(probe.changes==unchanged,"Enable/disable cycles create a layout loop");
            var safe=RosterUiElements.Rect("SafeParent",root.transform);safe.gameObject.AddComponent<SafeAreaInset>();
            rect.SetParent(safe,false);region.Apply();
            Check(Near(rect.offsetMin,new Vector2(16,NexusPageRegion.Bottom)) && Near(rect.offsetMax,new Vector2(-16,-NexusPageRegion.Top)),"Safe area applied twice");
            orphan=new GameObject("CanvasAbsent",typeof(RectTransform));
            NexusPageRegion.Bind((RectTransform)orphan.transform);orphan.GetComponent<NexusPageRegion>().Apply();
            Check(orphan.GetComponent<NexusPageRegion>()!=null,"Missing Canvas must be safe");
            // Mirrors MortalityHud/TowerEncounterHud/HeroAudioReactionView:
            // OnEnable happens before the newly constructed object is parented.
            unparentedSafe=new GameObject("UnparentedSafeArea",typeof(RectTransform),typeof(SafeAreaInset));
            var safeRect=(RectTransform)unparentedSafe.transform;
            unparentedSafe.GetComponent<SafeAreaInset>().Apply();
            Check(Near(safeRect.anchorMin,new Vector2(Screen.safeArea.xMin/Screen.width,Screen.safeArea.yMin/Screen.height)),"Unparented safe area failed");
            safeRect.SetParent(rect,false);
            Check(Near(safeRect.anchorMin,Vector2.zero) && Near(safeRect.anchorMax,Vector2.one),"Parent change did not update safe area ownership");
            Finish(true,"Native RectTransform callbacks: recursion guarded, unchanged writes suppressed, inset/enable/safe-area checks. Empty scene; not full game startup timing. Loop milliseconds="+timer.Elapsed.TotalMilliseconds.ToString("F2",System.Globalization.CultureInfo.InvariantCulture));
        }
        catch(Exception e){Finish(false,e.ToString());}
        finally
        {
            if(root!=null){root.SetActive(false);UnityEngine.Object.Destroy(root);}
            if(orphan!=null){orphan.SetActive(false);UnityEngine.Object.Destroy(orphan);}
            if(unparentedSafe!=null){unparentedSafe.SetActive(false);UnityEngine.Object.Destroy(unparentedSafe);}
            NexusPageRegion.SetInsets(oldTop,oldBottom);
        }
    }
    static void Finish(bool passed,string detail)
    {
        if(finished)return;finished=true;exit=passed?0:1;
        SessionState.SetBool(Flag+".Done",true);SessionState.SetInt(Flag+".Exit",exit);
        Directory.CreateDirectory("Docs/0.100.1");
        File.WriteAllText("Docs/0.100.1/playmode-region-result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+detail);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}

public sealed class V1001RegionDimensionsProbe : MonoBehaviour
{
    public int changes;
    void OnRectTransformDimensionsChange(){changes++;}
}
