using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Isolated, pre-change evidence. Never opens the personal campaign.
[InitializeOnLoad]
public static class V100NavigationBaseline
{
    const string Flag = "V100.NavigationBaseline";
    static bool started, finished;
    static V100NavigationBaseline() { if (SessionState.GetBool(Flag,false)) EditorApplication.update += Tick; }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation session required");
        if(File.ReadAllText("Assets/Scripts/NexusNavigationUI.cs").Contains("InitializeSharedNavigation(canvas)"))
            throw new InvalidOperationException("Pre-change baseline is closed. Do not label the integrated UI as Before.");
        SessionState.SetBool(Flag,true); SessionState.SetString("V100.Stamp",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); EditorApplication.update -= Tick; EditorApplication.update += Tick;
        EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(0); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.NavigationUI==null || ui.StartupUI==null) return;
        started=true; ui.StartCoroutine(CapturePages(ui));
    }
    static IEnumerator CapturePages(GachaUI owner)
    {
        var s=GameSaveService.Current; var fixture=V069DomainChecks.Fixture();
        s.tutorialCompleted=true; s.ftue=null; s.activeMission=null; s.heroes=fixture.heroes;
        s.partyPresets=fixture.partyPresets; s.partyHeroIds=fixture.partyHeroIds; s.highestTowerFloor=9;
        owner.StartupUI.DismissForAutomatedTest(); owner.Party.Initialize(owner.inventory);
        foreach (NexusPage page in Enum.GetValues(typeof(NexusPage)))
        {
            owner.NavigationUI.Show(page); yield return null; yield return null;
            Capture(owner,"Before-"+page,1366,768);
        }
        finished=true; EditorApplication.ExitPlaymode();
    }
    public static void Capture(GachaUI owner,string name,int width,int height,Action reflow=null)
    {
        var canvas=owner.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var mode=canvas.renderMode; var prior=canvas.worldCamera; float distance=canvas.planeDistance;
        var scaler=canvas.GetComponent<CanvasScaler>(); bool enabled=scaler.enabled; float scale=canvas.scaleFactor;
        var active=RenderTexture.active; var node=new GameObject("NavigationEvidenceCamera"); var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24); var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Color.black; camera.cullingMask=1<<canvas.gameObject.layer;
            target.Create(); camera.targetTexture=target; canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=1;
            scaler.enabled=false; canvas.scaleFactor=Mathf.Pow(width/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(height/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases(); reflow?.Invoke(); Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply();
            string path="Docs/0.100.0/Captures/"+SessionState.GetString("V100.Stamp",""); Directory.CreateDirectory(path);
            File.WriteAllBytes(path+"/"+name+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode; canvas.worldCamera=prior; canvas.planeDistance=distance; canvas.scaleFactor=scale; scaler.enabled=enabled;
            RenderTexture.active=active; camera.targetTexture=null; target.Release();
            UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); UnityEngine.Object.DestroyImmediate(node);
        }
    }
}
