using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V111PlayModeChecks
{
    const string Flag="V111.EquipmentDetails";
    static bool started,done;static int checks;static double deadline;
    static string Folder=>"Docs/"+GachaUI.UiVersion+"/Captures/"+SessionState.GetString(Flag+".Stamp","");
    static V111PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {SessionState.SetBool(Flag+".Baseline",false);SessionState.SetBool(Flag+".Integration",false);Begin();}
    public static void RunBaselineBatch()
    {SessionState.SetBool(Flag+".Baseline",true);SessionState.SetBool(Flag+".Integration",false);Begin();}
    public static void RunIntegrationBatch()
    {SessionState.SetBool(Flag+".Baseline",false);SessionState.SetBool(Flag+".Integration",true);Begin();}
    static void Begin()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Flag+".Done",false);SessionState.SetString(Flag+".Stamp",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        if(SessionState.GetBool(Flag+".Integration",false))EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){started=false;done=SessionState.GetBool(Flag+".Done",false);deadline=EditorApplication.timeSinceStartup+400;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string text,string trace,LogType type){if(!done&&(type==LogType.Error||type==LogType.Exception))Finish(false,text+"\n"+trace);}
    static void Tick()
    {
        if(done&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(SessionState.GetInt(Flag+".Exit",1));return;}
        if(done)return;if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        bool integration=SessionState.GetBool(Flag+".Integration",false);
        if(integration&&UnityEngine.Object.FindObjectOfType<GachaUI>()?.NavigationUI==null)return;
        started=true;
        new GameObject("EquipmentDetailsTestRunner").AddComponent<V111CoroutineRunner>().StartCoroutine(Safe(integration?RunIntegration():Run()));
    }
    static IEnumerator Safe(IEnumerator sequence)
    {while(!done){object next=null;bool more;try{more=sequence.MoveNext();if(more)next=sequence.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}if(!more){Finish(true,"Native isolated equipment sheet; event callbacks, purity, permissions, quotes, preview lifecycle and captures. Not hardware input or complete origin integration.");yield break;}yield return next;}}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static Button Button(EquipmentDetailsView view,string name)=>view.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name==name);
    static void Click(Button b,int pointer=-1){Check(b!=null&&b.interactable,"Missing/disabled button");ExecuteEvents.Execute(b.gameObject,new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);}
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);GameText.Initialize(GameSaveService.Current);EquipmentDetailsPreferences.Restore();
        var fixture=V111DomainChecks.Fixture();var save=GameSaveService.Current;
        save.heroes=fixture.heroes;save.equipmentInventory=fixture.equipmentInventory;save.partyPresets=fixture.partyPresets;
        save.partyHeroIds=fixture.partyHeroIds;save.activePartyIndex=fixture.activePartyIndex;save.nexusBuildings=fixture.nexusBuildings;
        save.rankedMaterials=fixture.rankedMaterials;save.gold=fixture.gold;save.nexusMaterials=fixture.nexusMaterials;save.activeMission=null;
        var go=new GameObject("EquipmentEvidenceCanvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;go.layer=5;
        var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));new GameObject("PreviewRenderer",typeof(PreviewRenderer));
        var record=go.AddComponent<EquipmentDetailsUI>();record.Initialize(canvas,Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        var benchmark=OpeningMetrics(record,canvas,save.equipmentInventory.Last());while(benchmark.MoveNext())yield return benchmark.Current;
        if(SessionState.GetBool(Flag+".Baseline",false))yield break;
        var item=save.equipmentInventory.Last();int returns=0;record.Show(item,new EquipmentDetailsContext{origin="isolated-fixture",heroId=save.heroes[2].instanceId,onReturn=()=>returns++});yield return null;
        var view=record.DetailsView;string before=JsonUtility.ToJson(save);
        Check(view!=null&&!view.ModelVisible,"Automatic model allocation");
        foreach(EquipmentDetailsSection section in Enum.GetValues(typeof(EquipmentDetailsSection)))
        {view.SelectSection(section);yield return null;Capture(canvas,view,section.ToString(),1280,720);Check(JsonUtility.ToJson(save)==before,"Section mutated save");}
        view.SelectSection(EquipmentDetailsSection.Condition);yield return null;
        foreach(var operation in new[]{EquipmentOperation.Improve,EquipmentOperation.RankUp})
        {view.ReviewOperation(operation);yield return null;Capture(canvas,view,operation+"Review",1920,1080);view.CloseDialog();Check(JsonUtility.ToJson(save)==before,"Operation review mutated save");}
        Click(Button(view,"MaintainEquipment"));yield return null;Capture(canvas,view,"MaintenanceReview",1920,1080);
        Check(JsonUtility.ToJson(save)==before,"Review spent resources");Click(Button(view,"EquipmentDialogBack"));yield return null;Check(JsonUtility.ToJson(save)==before,"Cancel mutated save");
        Click(Button(view,"MaintainEquipment"));yield return null;var confirm=Button(view,"EquipmentConfirmOperation");var duplicateCallback=confirm.onClick;save.gold++;int gold=save.gold;Click(confirm);duplicateCallback.Invoke();yield return null;
        Check(save.gold<gold&&item.durability==item.maxDurability,"Maintenance not applied");int afterGold=save.gold;duplicateCallback.Invoke();Check(save.gold==afterGold,"Gesture duplicated charge");view.CloseDialog();
        before=JsonUtility.ToJson(save);view.ShowComparison(save.heroes[2],EquipmentSlot.MainHand);yield return null;Capture(canvas,view,"ComparisonReview",1920,1080);view.CloseDialog();Check(JsonUtility.ToJson(save)==before,"Comparison mutated save");
        record.ShowReadOnly(item);view=record.DetailsView;view.SelectSection(EquipmentDetailsSection.Condition);yield return null;
        Check(!Button(view,"MaintainEquipment").interactable&&!Button(view,"ImproveEquipment").interactable,"Read-only edits exposed");Capture(canvas,view,"ReadOnly",1280,720);
        before=JsonUtility.ToJson(save);view.SelectSection(EquipmentDetailsSection.Overview);Click(Button(view,"EquipmentVisualization"),0);yield return null;Capture(canvas,view,"Preferences",1920,1080);view.CloseDialog();Check(JsonUtility.ToJson(save)==before,"Preferences mutated campaign");
        view.ToggleModel();yield return null;Check(view.ModelVisible,"Model unavailable");var modelRect=view.GetComponentsInChildren<RawImage>().First(r=>r.name=="EquipmentLiveModel").rectTransform.rect;Check(Mathf.Abs(modelRect.width-modelRect.height)<1,"Square model target distorted by UI");view.RotateModel(30);view.ResetModel();Capture(canvas,view,"Model3D",1920,1080);view.ReleaseModel();yield return null;
        var dragNode=new GameObject("EquipmentDragFixture").AddComponent<EquipmentModelDrag>();float rotation=0;dragNode.Rotate=d=>rotation+=d;
        var pointer=new PointerEventData(EventSystem.current){pointerId=0,button=PointerEventData.InputButton.Left,delta=new Vector2(100,0)};dragNode.OnPointerDown(pointer);dragNode.OnDrag(pointer);Check(Mathf.Abs(rotation-35)<.01f,"Touch orbit unavailable");
        dragNode.OnPointerUp(pointer);dragNode.OnDrag(pointer);Check(Mathf.Abs(rotation-35)<.01f,"Released orbit stuck");UnityEngine.Object.Destroy(dragNode.gameObject);
        int cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        for(int i=0;i<12;i++){record.ShowReadOnly(item);view.ToggleModel();yield return null;record.Hide();yield return null;Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras,"Preview camera leak");}
        record.Show(item);view=record.DetailsView;before=JsonUtility.ToJson(save);
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
        {view.SelectSection(EquipmentDetailsSection.Overview);yield return null;Capture(canvas,view,"Overview",size.x,size.y);}
        foreach(string locale in new[]{"en",GameText.PseudoLocale})foreach(int font in new[]{80,150})
        {save.accessibilityFontPercent=font;GameText.SetLocale(locale,false);view.Layout();yield return null;Capture(canvas,view,locale+"-font"+font,1366,768);}
        save.accessibilityFontPercent=100;GameText.SetLocale("pt-BR",false);GameInput.ForceTouchForTests=true;record.ShowReadOnly(item);yield return null;
        Click(Button(view,"EquipmentSectionPicker"),0);yield return null;Click(Button(view,"EquipmentDirectSectionAttributes"),0);yield return null;Capture(canvas,view,"TouchAttributes",2556,1179);
        GameInput.ForceTouchForTests=false;record.Hide();Check(returns==0,"Replaced origin callback invoked");
        var states=CaptureStates(record,canvas,save,item);while(states.MoveNext())yield return states.Current;
        record.Show(item,new EquipmentDetailsContext{onReturn=()=>returns++});yield return null;record.Hide();record.Hide();Check(returns==1,"Origin callback must be invoked once on explicit close");
        Check(GameSaveData.LatestVersion==46,"Save format changed");
    }
    static void Capture(Canvas canvas,EquipmentDetailsView view,string label,int width,int height)
    {
        var camera=new GameObject("EquipmentCaptureCamera",typeof(Camera)).GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.009f,.014f,.026f);camera.cullingMask=1<<5;
        var target=new RenderTexture(width,height,24);target.Create();camera.targetTexture=target;
        var image=new Texture2D(width,height,TextureFormat.RGB24,false);var active=RenderTexture.active;var scaler=canvas.GetComponent<CanvasScaler>();
        try
        {
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;scaler.enabled=false;
            canvas.scaleFactor=Mathf.Pow(width/1920f,.5f)*Mathf.Pow(height/1080f,.5f);
            Canvas.ForceUpdateCanvases();view.Layout();Canvas.ForceUpdateCanvases();view.Layout();Canvas.ForceUpdateCanvases();
            checks+=V1111PlayModeChecks.Verify(view);
            foreach(var text in view.GetComponentsInChildren<Text>())
            {Check(!text.text.Contains("items70.slot.")&&!text.text.Contains("gear111."),"Unresolved localization key");float needed=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,text.rectTransform.rect.width),10000)))/text.pixelsPerUnit;Check(needed<=text.rectTransform.rect.height+3,"Text clipped: "+text.name+" needs="+needed+" actual="+text.rectTransform.rect.height+" ["+text.text+"]");}
            camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Folder+"/"+label+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally{canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.worldCamera=null;scaler.enabled=true;RenderTexture.active=active;camera.targetTexture=null;target.Release();UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(camera.gameObject);}
    }
    static void Finish(bool pass,string detail)
    {if(done)return;done=true;SessionState.SetBool(Flag+".Done",true);SessionState.SetInt(Flag+".Exit",pass?0:1);Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/result.txt",(pass?"PASS ":"FAIL ")+checks+"\n"+detail);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
}
public sealed class V111CoroutineRunner : MonoBehaviour { }
