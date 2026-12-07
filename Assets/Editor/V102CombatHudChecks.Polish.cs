using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public static partial class V102CombatHudChecks
{
    static void VerifyPolishRoster(GachaUI ui)
    {
        var root=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/CombatHud102");
        var viewport=(RectTransform)root.Find("Participants");int count=0;
        foreach(RectTransform row in viewport.Find("Content"))
        {
            if(!row.gameObject.activeInHierarchy)continue;count++;
            var corners=new Vector3[4];row.GetWorldCorners(corners);
            foreach(var corner in corners){var local=viewport.InverseTransformPoint(corner);if(local.y<viewport.rect.yMin-.5f||local.y>viewport.rect.yMax+.5f)throw new InvalidOperationException("Default participant clipped: "+row.name);}
        }
        if(count!=5)throw new InvalidOperationException("Expected five isolated participants");
        var canvas=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var button=root.Find(GameInput.TouchMode?"Commands/Quick0":"Commands/Order0") as RectTransform;
        float expected=48*Mathf.Max(1,Screen.dpi/160f);
        if(button.rect.height*canvas.scaleFactor<expected-.5f)throw new InvalidOperationException("Order touch height below target after scaling");
    }
    static IEnumerator PolishReview(GachaUI ui,ExpeditionArenaView arena)
    {
        var run=ui.Expedition.Run;var save=GameSaveService.Current;var hud=arena.CombatHud;
        arena.RenderState(run,false);yield return new WaitForSecondsRealtime(.12f);
        var root=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/CombatHud102");
        string before=JsonUtility.ToJson(save);int commands=save.activeMissionReplay.commands.Count;
        var row=root.Find("Participants/Content/Participant"+run.heroes[0].id).GetComponent<Button>();row.onClick.Invoke();
        if(TowerChoicePopup.BlocksInput||!root.Find("QuickParticipant").gameObject.activeInHierarchy)throw new InvalidOperationException("Quick inspection became modal or absent");
        V1002Capture.Save(ui,"QuickInspection",1366,768,()=>{arena.RenderState(run,false);hud.Layout();});
        hud.CloseQuickPanels();
        foreach(var icon in root.GetComponentsInChildren<CombatOrderIcon>(true))if(icon.GetComponent<CanvasRenderer>()==null)throw new InvalidOperationException("Icon missing CanvasRenderer");
        foreach(var phase in new[]{MissionPhase.Victory,MissionPhase.Defeat,MissionPhase.Retreated})
        {
            run.phase=phase;arena.RenderState(run,false);yield return null;
            if(root.Find("Commands").gameObject.activeInHierarchy||root.Find("Actions").gameObject.activeInHierarchy)throw new InvalidOperationException("Terminal state retained command panels");
            var end=root.parent.Find("CombatEnding");if(end==null||!end.gameObject.activeInHierarchy||end.Find("Return")==null)throw new InvalidOperationException("Official ending action missing");
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(1600,900)})
                V1002Capture.Save(ui,"End-"+phase,size.x,size.y,()=>arena.RenderState(run,false));
        }
        run.phase=MissionPhase.Active;arena.RenderState(run,false);
        if(before!=JsonUtility.ToJson(save)||commands!=save.activeMissionReplay.commands.Count)throw new InvalidOperationException("Rendering ending/quick inspection mutated campaign/replay");
        var receipt=new MissionReturnSummary{victory=true,floor=8,activityKey="daily",gold=500,gems=19,materials=7,supplies=5};
        for(int i=0;i<5;i++)receipt.heroes.Add(new MissionHeroChange{heroId=run.heroes[i].id,heroName=run.heroes[i].name,oldLevel=8,newLevel=i==0?9:8,
            conditionCaptured=true,oldHealth=100,newHealth=i==2?70:100,oldStress=19,newStress=20,oldTrauma=22,newTrauma=i==0?23:22});
        receipt.heroes[0].skills.Add(new MissionSkillChange{name="Fixture skill",description="Isolated presentation fixture. Does not create a campaign skill or promise a mechanical benefit.",oldLevel=0,newLevel=1});
        var canvas=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var view=MissionReturnSummaryView.Create(canvas,_=>{});view.Show(receipt);yield return null;
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(1600,900),new Vector2Int(2360,1640)})
            V1002Capture.Save(ui,"Receipt",size.x,size.y,()=>Canvas.ForceUpdateCanvases());
        var scroll=view.GetComponentInChildren<ScrollRect>();scroll.verticalNormalizedPosition=.25f;
        var toggle=view.GetComponentsInChildren<Button>().First(b=>b.name=="ToggleDescriptions");toggle.onClick.Invoke();yield return null;
        V1002Capture.Save(ui,"ReceiptExpanded",1366,768,()=>Canvas.ForceUpdateCanvases());
        foreach(string locale in new[]{"en",GameText.PseudoLocale})
        {GameText.SetLocale(locale,false);yield return null;V1002Capture.Save(ui,"Receipt-"+locale,1366,768,()=>Canvas.ForceUpdateCanvases());}
        GameText.SetLocale("pt-BR",false);PlayerAccessibility.SetFontPercent(150);yield return null;
        V1002Capture.Save(ui,"ReceiptFont150",1366,768,()=>Canvas.ForceUpdateCanvases());PlayerAccessibility.SetFontPercent(100);view.Hide();UnityEngine.Object.Destroy(view.gameObject);
        if(before!=JsonUtility.ToJson(save))
        {
            File.WriteAllText(EvidenceRoot+"/receipt-purity-before.json",before);
            File.WriteAllText(EvidenceRoot+"/receipt-purity-after.json",JsonUtility.ToJson(save));
            throw new InvalidOperationException("Receipt inspection modified campaign; isolated snapshot diff recorded");
        }
        File.WriteAllText(EvidenceRoot+"/polish-"+(GameInput.TouchMode?"touch":"pc")+".txt","PASS: ending phases preserve state/replay; tactical panels hidden; quick inspection nonmodal; original graphics have CanvasRenderer; receipt fixture leaves campaign untouched. Receipt values are isolated synthetic snapshots, not a personal mission. Device validation not performed.\n");
    }
}
