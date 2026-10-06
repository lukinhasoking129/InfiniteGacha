using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tiny empty-scene fixture: actual pooled card creation and RectMask2D lifecycle.
[InitializeOnLoad]
public static class V0912PlayModeChecks
{
    const string Flag="V0912.RendererActive";
    static GameObject root;
    static RectMask2D mask;
    static HeroRosterCardView[] cards;
    static bool finished;
    static int frames,checks,exit;
    static string before,failure;
    static double deadline;
    static V0912PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()
    {
        try
        {
            V0912DomainChecks.RunChecks();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            SessionState.SetBool(Flag,true);Subscribe();EditorApplication.EnterPlaymode();
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Subscribe()
    {
        finished=false;frames=checks=exit=0;failure=null;root=null;
        deadline=EditorApplication.timeSinceStartup+120;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type)
    {if(!finished && (type==LogType.Error || type==LogType.Exception))failure=message;}
    static void Check(bool ok,string reason)
    {checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished)
        {
            if(EditorApplication.isPlaying)return;
            SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;
            EditorApplication.Exit(exit);return;
        }
        try
        {
            if(failure!=null)throw new InvalidOperationException(failure);
            if(EditorApplication.timeSinceStartup>deadline)throw new TimeoutException("Masked-card fixture timed out");
            if(!EditorApplication.isPlaying)return;
            if(root==null)CreateFixture();
            if(frames<200)
            {
                foreach(var card in cards)
                {
                    card.gameObject.SetActive(false);
                    card.transform.SetParent(frames%2==0 ? root.transform : mask.transform,false);
                    ((RectTransform)card.transform).anchoredPosition=new Vector2(frames%3==0 ? 1000 : 0,0);
                    card.gameObject.SetActive(true);
                }
                Canvas.ForceUpdateCanvases();mask.PerformClipping();
                foreach(var card in cards)
                {
                    Check(card.GetComponent<CanvasRenderer>()!=null,"PooledHero has no renderer");
                    Check(card.GetComponent<Button>().targetGraphic==card.GetComponent<RosterCardFrameGraphic>(),"Card target changed");
                    foreach(var graphic in card.GetComponentsInChildren<MaskableGraphic>(true))
                        Check(graphic.GetComponent<CanvasRenderer>()!=null,"Child graphic has no renderer: "+graphic.name);
                    V0912DomainChecks.ValidateClip(card.GetComponent<RosterCardFrameGraphic>());
                    V0912DomainChecks.ValidateClip(card.GetComponentInChildren<RosterMedallionGraphic>());
                }
                frames++;return;
            }
            Check(JsonUtility.ToJson(GameSaveService.Current)==before,"Clipping mutated save/RNG");
            // Destroy while masked and force a subsequent registry update too.
            UnityEngine.Object.DestroyImmediate(root);root=null;Canvas.ForceUpdateCanvases();
            Finish(true,"200 cycles x two actual cards (cards/list), reparent, enable/disable, out-of-view clipping and teardown. Not visual/player certification.");
        }
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void CreateFixture()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated save required");
        before=JsonUtility.ToJson(GameSaveService.Current);
        root=new GameObject("V0912MaskedCards",typeof(RectTransform),typeof(Canvas));
        var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var viewport=V0912DomainChecks.Child("Viewport",root.transform);mask=viewport.AddComponent<RectMask2D>();
        ((RectTransform)viewport.transform).sizeDelta=new Vector2(420,500);
        var ui=new RosterUiElements(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),canvas);
        cards=new HeroRosterCardView[2];
        for(int i=0;i<cards.Length;i++)
        {
            var node=V0912DomainChecks.Child("PooledHero",viewport.transform);
            cards[i]=node.AddComponent<HeroRosterCardView>();cards[i].Initialize(null,ui,i==1);
            // No hero binding/capture or gameplay event is needed to reproduce this exception.
        }
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;exit=success ? 0 : 1;
        if(root!=null){UnityEngine.Object.DestroyImmediate(root);root=null;}
        Directory.CreateDirectory("Docs/0.91.2");File.WriteAllText("Docs/0.91.2/renderer-playmode.txt",
            (success ? "PASS " : "FAIL ")+checks+"; direct clipping checks "+V0912DomainChecks.Checks+"\n"+reason);
        Debug.Log("V0912_PLAY_"+(success ? "PASS " : "FAIL ")+checks);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
