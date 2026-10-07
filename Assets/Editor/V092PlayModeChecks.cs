using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V092PlayModeChecks
{
    const string Flag="V092.Active",Graphics="V092.Graphics";
    static bool started,finished;static int checks,code;static double deadline;static string failure;
    static V092PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation save isolation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {started=finished=false;checks=code=0;failure=null;deadline=EditorApplication.timeSinceStartup+300;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string text,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.NavigationUI==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Integrated collection/filter/details/comparison/pooling checks. Device certification excluded.");yield break;}yield return next;
        }
    }
    static void Fixture(GachaUI ui,int count)
    {
        var save=GameSaveService.Current;var fixture=V092DomainChecks.Fixture(count);save.heroes.Clear();save.heroes.AddRange(fixture.heroes);save.partyPresets=fixture.partyPresets;save.partyHeroIds=fixture.partyHeroIds;
        save.equipmentInventory=fixture.equipmentInventory;save.rankedMaterials=fixture.rankedMaterials;save.cargoItems=fixture.cargoItems;save.potions=fixture.potions;save.heroMemorials=fixture.heroMemorials;
        save.activeMission=null;save.tutorialCompleted=true;save.ftue=null;save.story=null;save.returnLoop=null;save.missionReturnSummaries=null;
        ui.Party.Initialize(ui.inventory);ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        ui.NavigationUI.Show(NexusPage.Equipment);
    }
    static IEnumerator Run(GachaUI ui)
    {
        Fixture(ui,50);yield return null;yield return null;
        var view=ui.NavigationUI.ItemCollection;Check(view!=null,"New items view not integrated");var save=GameSaveService.Current;
        int rng=save.randomState,equipmentRng=save.equipmentRandomState;
        if(view==null)yield break;view.Preferences.equipment.RestoreDefault();view.SetMaterials(false);view.RefreshData();view.RebuildLayoutNow();
        if(IsPolish)ValidatePolish(view);
        Capture(ui,"Equipment");
        if(IsPolish&&SessionState.GetBool(Graphics,false))
        {
            int originalFont=save.accessibilityFontPercent;PlayerAccessibility.SetFontPercent(150);
            try{CaptureAt(ui,"EquipmentFont150","pt-BR",new Vector2Int(1920,1080));CaptureAt(ui,"EquipmentFont150",GameText.PseudoLocale,new Vector2Int(2340,1080));}
            finally{PlayerAccessibility.SetFontPercent(originalFont);view.RebuildLayoutNow();}
        }
        foreach(bool touch in new[]{false,true})
        {
            GameInput.ForceTouchForTests=touch;view.RebuildLayoutNow();
            Click("ItemFilters",touch?1:-1);yield return null;
            Click("CategoryFilter",touch?1:-1);yield return null;Click("ItemChoice_0",touch?1:-1);yield return null;
            Click("TypeFilter",touch?1:-1);yield return null;Click("ItemChoice_1",touch?1:-1);yield return null;
            Check(view.Results.All(r=>r.kind==ItemCollectionKind.Weapon&&r.family==(int)WeaponFamily.Sword),"Sword family filter includes wrong rows");
            Capture(ui,"Filters");Click("CloseItemDialog",touch?1:-1);yield return null;
            Click("ClearItemFilters",touch?1:-1);yield return null;
        }
        GameInput.ForceTouchForTests=false;view.RebuildLayoutNow();
        view.SelectId("equipment:items92_1");Capture(ui,"Equipped");
        float beforeScroll=view.CollectionScroll.verticalNormalizedPosition;view.OpenView();yield return null;Capture(ui,"Personalization");Click("CloseItemDialog",-1);yield return null;
        Check(view.Selected?.id=="equipment:items92_1"&&Mathf.Abs(view.CollectionScroll.verticalNormalizedPosition-beforeScroll)<.02f,"Details reset selection/scroll");
        view.Preview(save.heroes[0],save.equipmentInventory[3],EquipmentSlot.MainHand);yield return null;Capture(ui,"Comparison");
        string weapon=save.heroes[0].equippedMainHandId;Click("CancelItemComparison",-1);yield return null;Check(save.heroes[0].equippedMainHandId==weapon,"Cancel equipped candidate");
        view.SetMaterials(true);yield return null;view.RebuildLayoutNow();Capture(ui,"Materials");
        if(IsPolish)
        {
            Check(ItemIconGraphic.MaterialAtlas!=null&&ItemIconGraphic.MaterialAtlas.format!=TextureFormat.Alpha8,"Material atlas lacks painted RGB");
            Check(view.GetComponentsInChildren<ItemIconGraphic>().All(g=>g.mainTexture==ItemIconGraphic.MaterialAtlas||g.mainTexture==ItemIconGraphic.Atlas),"Material pool uses unrelated texture");
        }
        view.SelectId("material:Wood");yield return null;view.OpenMaterialUses((MaterialStockEntry)view.Selected.source);yield return null;Capture(ui,"MaterialUses");Click("CloseItemDialog",-1);yield return null;
        var csv=new List<string>{"equipment_instances,operation,elapsed_ms,allocation_bytes,active_cells,pooled_cells,total_memory_bytes,scope"};
        foreach(int n in new[]{10,50,200,500})
        {
            Fixture(ui,n);view.SetMaterials(false);view.Preferences.equipment.RestoreDefault();
            Measure(csv,n,"open",view,()=>{view.RefreshData();view.RebuildLayoutNow();});
            Check(view.ActiveCellCount<70&&view.PooledCellCount<100,"Pool grew with full stock");
            for(int i=0;i<20;i++)
            {
                float position=i/19f;
                Measure(csv,n,"scroll_dispatch",view,()=>{view.CollectionScroll.verticalNormalizedPosition=position;Canvas.ForceUpdateCanvases();});yield return null;
            }
            view.Preferences.equipment.filter.search="Equipamento";
            Measure(csv,n,"filter",view,()=>{view.RefreshData();view.RebuildLayoutNow();});
            view.Preferences.equipment.filter.Clear();
            Measure(csv,n,"materials_tab",view,()=>{view.SetMaterials(true);view.RebuildLayoutNow();});
            Measure(csv,n,"equipment_tab",view,()=>{view.SetMaterials(false);view.RebuildLayoutNow();});
            Check(view.GetComponentsInChildren<Graphic>().All(g=>g.GetComponent<CanvasRenderer>()!=null),"Missing CanvasRenderer in recycled cell");
            Check(view.GetComponentsInChildren<RawImage>(true).Length==0&&view.GetComponentsInChildren<Camera>(true).Length==0,"Per-cell 3D preview");
        }
        Check(save.randomState==rng&&save.equipmentRandomState==equipmentRng,"Presentation consumed campaign RNG");
        Directory.CreateDirectory(OutputFolder);File.WriteAllLines(OutputFolder+"/ui-benchmark.csv",csv);
    }
    static void Measure(List<string> csv,int n,string operation,ItemInventoryView view,Action action)
    {
        bool available=V092AllocationCounter.Available;
        long start=GC.GetAllocatedBytesForCurrentThread();var timer=Stopwatch.StartNew();action();timer.Stop();
        csv.Add(n+","+operation+","+timer.Elapsed.TotalMilliseconds.ToString("F4",CultureInfo.InvariantCulture)+","+V092AllocationCounter.Delta(start)+","+view.ActiveCellCount+","+view.PooledCellCount+","+GC.GetTotalMemory(false)+",editor_UI_call_not_frame_or_player"+(available?"":"_allocation_counter_unavailable"));
    }
    static void Click(string name,int pointer)
    {
        var b=GameObject.Find(name)?.GetComponent<Button>();Check(b!=null&&b.interactable,"Missing/disabled "+name);Canvas.ForceUpdateCanvases();
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left};ExecuteEvents.Execute(b.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool ok,string reason)
    {
        if(finished)return;finished=true;code=ok?0:1;Directory.CreateDirectory(OutputFolder);
        File.WriteAllText(OutputFolder+"/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+reason);
        UnityEngine.Debug.Log("V092_PLAY_"+(ok?"PASS ":"FAIL ")+checks+" "+reason);GameInput.ForceTouchForTests=false;if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
