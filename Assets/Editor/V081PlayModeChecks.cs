using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Limited gold/material UI acceptance, never the global graphics benchmark.
[InitializeOnLoad]
public static class V081PlayModeChecks
{
    const string Flag="V081.Active", Graphics="V081.Graphics";
    static bool started,finished; static int checks,code; static double deadline; static string failure;
    static V081PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+180;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    static void Observe(string message,string trace,LogType type){if(!finished && (type==LogType.Error||type==LogType.Exception))failure=message;}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying)
        {SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null || EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.StartupUI==null||ui.NavigationUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}
            catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Currency without denominator/limit button; collection refresh; material-only storage and upgrade benefits.");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s=GameSaveService.Current;s.tutorialCompleted=true;s.ftue=null;s.story=null;s.activeMission=null;s.testMode=false;
        s.gold=500000;s.gems=25;ui.StartupUI.DismissForAutomatedTest();ui.currency.RefreshFromSave();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        ui.NavigationUI.Show(NexusPage.Nexus);GameText.SetLocale("pt-BR",false);yield return null;
        Header(ui,500000);Capture(ui,"Nexus-ouro-sem-teto");
        var b=new NexusBuildingState {instanceId="capture-deposit",type=NexusBuildingType.Forge,level=1,storedGold=7500};s.nexusBuildings.Add(b);
        Check(NexusEconomyRules.TryCollect(s,b.instanceId,out _),"Collection blocked");ui.currency.RefreshFromSave();yield return null;
        Header(ui,507500);Check(b.storedGold==0,"UI collection leaves overflow");Capture(ui,"Coleta-integral");
        ui.NavigationUI.Show(NexusPage.Equipment);yield return null;
        foreach(string locale in new[]{"pt-BR","en"})
        {
            GameText.SetLocale(locale,false);ui.currency.RefreshFromSave();yield return null;Header(ui,507500);
            ui.NavigationUI.ShowResourceCapacity();yield return null;
            var text=GameObject.Find("CapacityExplanation")?.GetComponent<Text>();Check(text!=null,"Storage panel missing");
            Check(text.text.Contains(locale=="pt-BR"?"Materiais":"Materials") && !text.text.Contains("507500"),"Gold presented as material capacity");
            Check(GameObject.Find("CapacityHeading").GetComponent<Text>().text==GameText.Get("items70.capacityTitle"),"Wrong storage title");
            Capture(ui,"Armazenamento-materiais-"+locale);
            GameObject.Find("CloseCapacity").GetComponent<Button>().onClick.Invoke();yield return null;
        }
        GameText.SetLocale("pt-BR",false);ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        Check(!NexusBuildingCatalog.Get(NexusBuildingType.Forge).BenefitAt(1).Contains("ouro"),"Arsenal gold bonus still shown");
    }
    static void Header(GachaUI ui,int amount)
    {
        Check(ui.gemsText.text.Contains(amount.ToString())&&!ui.gemsText.text.Contains("/"),"Currency capped/stale");
        Check(!ui.gemsText.raycastTarget && ui.gemsText.GetComponent<Button>()==null,"Obsolete gold capacity link");
    }
    static void Capture(GachaUI ui,string name)
    {
        if(!SessionState.GetBool(Graphics,false))return;Directory.CreateDirectory("Docs/0.81.0/Captures");
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179)})
        {
            var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;
            var previousTarget=RenderTexture.active;var obj=new GameObject("GoldAcceptanceCamera");var camera=obj.AddComponent<Camera>();
            var target=new RenderTexture(size.x,size.y,24);var frame=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
                camera.targetTexture=target;target.Create();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                Canvas.ForceUpdateCanvases();camera.Render();
                var panel=GameObject.Find("ResourceCapacityModal");var texts=panel!=null?panel.GetComponentsInChildren<Text>():new[]{ui.gemsText};
                foreach(var text in texts)Check(text.cachedTextGenerator.characterCountVisible+1>=text.text.Length,"Truncated "+text.name+" at "+size);
                RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,size.x,size.y),0,0);frame.Apply();
                File.WriteAllBytes("Docs/0.81.0/Captures/"+name+"-"+size.x+"x"+size.y+".png",frame.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode=mode;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();RenderTexture.active=previousTarget;
                target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(frame);UnityEngine.Object.Destroy(obj);
            }
        }
    }
    static void Finish(bool ok,string reason)
    {
        if(finished)return;finished=true;code=ok?0:1;Directory.CreateDirectory("Docs/0.81.0");
        File.WriteAllText("Docs/0.81.0/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+reason);
        Debug.Log("V081_PLAY_"+(ok?"PASS ":"FAIL ")+checks+" "+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
