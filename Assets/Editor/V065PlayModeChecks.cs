using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Actual altar flow under the validation save, bounded to small presentation scenes.
[InitializeOnLoad]
public static partial class V065PlayModeChecks
{
    const string Flag="V065.Play.Active";
    static bool started,finished;
    static int code,checks;
    static double deadline;
    static string failure,folder;
    static Canvas canvas;
    static V065PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation isolation required");
        SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+330;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType kind){if(!finished&&(kind==LogType.Error||kind==LogType.Exception))failure=message;}
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.StartupUI==null||ui.NavigationUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Hero/item refinements and actual repeat flows");yield break;}yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder=Path.GetFullPath("Docs/0.65.0/Captures-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.ftue=null;save.gold=100000;save.gems=30000;
        NexusBaseRules.FindFirst(save,NexusBuildingType.Inn).level=10;
        ui.currency.RefreshFromSave();ui.StartupUI.DismissForAutomatedTest();ui.NavigationUI.Show(NexusPage.Altar);
        canvas=ui.gemsText.GetComponentInParent<Canvas>();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        ui.Ceremony.ManualClock=true;
        var equipment=UnityEngine.Object.FindObjectOfType<EquipmentSummonUI>();equipment.Ceremony.ManualClock=true;
        yield return null;yield return null;
        yield return CaptureBackground();
        string initial=Digest(save);
        foreach(int stars in new[]{1,5})
        {
            var hero=ModularCharacterChecks.ReviewHero(stars==5);hero.instanceId="v065-review-"+stars;hero.starGrade=stars;
            if(stars==5)hero.race=HeroRace.Sylvan;
            ui.Ceremony.Begin(new[]{hero});yield return null;
            Check(UnityEngine.Object.FindObjectOfType<ModularCharacterView>()!=null,"Reveal not using modular kit");
            foreach(float point in new[]{.25f,.7f,1f})
            {ui.Ceremony.Evaluate(point);yield return null;yield return Capture("Hero-"+stars+"-"+point.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture));}
            ui.Ceremony.SkipAll();yield return null;yield return Capture("Hero-"+stars+"-Summary");
            var card=UnityEngine.Object.FindObjectOfType<SummonHeroCard>();card.ShowDetails();yield return null;
            Check(HeroPreviewPanel.Instance.Visible,"Hero details did not open");
            Check(HeroPreviewPanel.Instance.panelRoot.GetComponent<Canvas>().sortingOrder>250,"Hero details hidden behind ceremony");
            yield return Capture("Hero-"+stars+"-Details");HeroPreviewPanel.Instance.Hide();
            Check(ui.Ceremony.Busy&&ui.Ceremony.Summary,"Returning details destroyed result");
            card.Flip();yield return null;Check(card.ShowingModel,"Live card back missing");card.Flip();ui.Ceremony.Close();
        }
        Check(initial==Digest(save),"Hero presentation changed campaign RNG/resources/pulls");
        ui.SetAltarMode(true);
        foreach(EquipmentRank rank in new[]{EquipmentRank.F,EquipmentRank.S})
        {
            var item=new EquipmentInstance{instanceId="v065-item-"+rank,displayName=rank==EquipmentRank.F?"Adaga do Aprendiz":"Lâmina do Retorno Celeste",kind=EquipmentKind.Weapon,weapon=HeroWeapon.Dagger,
                rank=rank,rankVersion=1,material="Aço",origin="Amostra de apresentação",appearance="Lâmina curta com guarda trabalhada.",description="Amostra visual; não foi entregue ao inventário.",appearanceSeed=6511,strengthBonus=rank==EquipmentRank.F?1:40,condition="Intacto",durability=100,maxDurability=100};
            equipment.Ceremony.Begin(new[]{item});
            foreach(float point in new[]{.25f,.7f,1f})
            {equipment.Ceremony.Evaluate(point);yield return null;yield return Capture("Item-"+rank+"-"+point.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture));}
            equipment.Ceremony.SkipAll();yield return null;yield return Capture("Item-"+rank+"-Summary");
            Click("ItemDetails",0);yield return null;
            EquipmentDetailsUI details=null;foreach(var view in UnityEngine.Object.FindObjectsOfType<EquipmentDetailsUI>())if(view.Visible)details=view;
            Check(details!=null,"Item details missing");
            yield return Capture("Item-"+rank+"-Details");details.Hide();Check(equipment.Ceremony.Busy,"Item result lost after details");equipment.Ceremony.Close();
        }
        Check(initial==Digest(save),"Item presentation changed campaign RNG/resources/pulls");
        yield return RepeatFlows(ui,equipment);
    }
    static string Digest(GameSaveData s)=>s.randomState+"/"+s.equipmentRandomState+"/"+s.gold+"/"+s.gems+"/"+s.totalPulls+"/"+s.totalEquipmentPulls+"/"+s.advancedPullsSinceLegendary+"/"+s.equipmentPullsSinceEpic+"/"+s.heroes.Count+"/"+s.equipmentInventory.Count;
    static void Click(string name,int pointer=-1)
    {
        Button found=null;
        foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())if(b.name==name&&b.gameObject.activeInHierarchy)found=b;
        Check(found!=null,"Missing active button "+name);Check(found.interactable,"Disabled button "+name);
        Canvas.ForceUpdateCanvases();var c=found.GetComponentInParent<Canvas>().rootCanvas;
        var camera=c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera;
        Vector2 point=RectTransformUtility.WorldToScreenPoint(camera,found.transform.TransformPoint(((RectTransform)found.transform).rect.center));
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,position=point,button=PointerEventData.InputButton.Left};
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
        Check(hits.Count>0&&hits[0].gameObject.transform.IsChildOf(found.transform),"Button occluded "+name+" by "+(hits.Count>0?hits[0].gameObject.name:"no hit")+" at "+point);
        ExecuteEvents.Execute(found.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.65.0");
        File.WriteAllText("Docs/0.65.0/ui-checks.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason+"\nCaptures: "+folder);
        Debug.Log("V065_UI_"+(success?"PASS ":"FAIL ")+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
