using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Layout contracts for the deliberate 0.98.1 presentation revision.
/// The existing runner still exercises commands, save purity and devices.
public static class V0981PlayModeChecks
{
    public static void RunBatch() => V098PlayModeChecks.RunPreviewBatch();
    public static void RunHeadlessBatch()
    { SessionState.SetBool("V0981.Headless",true); V098PlayModeChecks.RunHeadlessBatch(); }
    public static IEnumerator ExerciseHeadless(GachaUI owner)
    {
        var nav=owner.NavigationUI; var save=GameSaveService.Current;
        nav.Show(NexusPage.Party); yield return null; yield return null;
        var teams=nav.TeamsView; teams.OpenCandidates(); yield return null; yield return null;
        Canvas.ForceUpdateCanvases();
        foreach(var row in teams.GetComponentsInChildren<TeamCandidateRow>(true)) CheckButtonsFit(row.transform);
        // Candidate dialogs live on the root canvas, not underneath the view.
        foreach(var row in UnityEngine.Object.FindObjectsOfType<TeamCandidateRow>()) CheckButtonsFit(row.transform);
        teams.CloseDialog(); nav.Show(NexusPage.Preparation); yield return null;
        var prep=nav.PreparationView; Require(prep.SelectedId!=null,"Headless fixture has no prepared hero");
        UnityEngine.Object.FindObjectsOfType<Button>().First(b=>b.name=="MainHand").onClick.Invoke(); yield return null; yield return null;
        Canvas.ForceUpdateCanvases();
        foreach(var row in UnityEngine.Object.FindObjectsOfType<TeamEquipmentRow>())
        {
            var viewport=row.GetComponentInParent<ScrollRect>().viewport;
            Require(((RectTransform)row.transform).rect.width>=viewport.rect.width-18,"Equipment row froze at initial viewport width");
            CheckButtonsFit(row.transform);
        }
        UnityEngine.Object.FindObjectsOfType<Button>().First(b=>b.name=="Keep").onClick.Invoke(); yield return null;
        string snapshot=JsonUtility.ToJson(save); int team=save.activePartyIndex;
        bool previousTouch=GameInput.ForceTouchForTests;
        try
        {
            GameInput.ForceTouchForTests=true; prep.ReflowForCapture(); yield return null;
            var rail=prep.GetComponentsInChildren<ScrollRect>().First(s=>s.name=="PreparationTeamRows");
            Require(rail.horizontal && !rail.vertical,"Touch still uses compressed desktop roster");
            string first=prep.SelectedId;
            var next=UnityEngine.Object.FindObjectsOfType<Button>().First(b=>b.name=="NextTeamMember");
            var canvas=next.GetComponentInParent<Canvas>().rootCanvas;
            var pointer=new PointerEventData(EventSystem.current){position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,next.transform.TransformPoint(((RectTransform)next.transform).rect.center)),button=PointerEventData.InputButton.Left,pointerId=1};
            var hits=new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer,hits);
            Require(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==next.gameObject,"Touch strip scroll background occludes navigation");
            ExecuteEvents.Execute(next.gameObject,pointer,ExecuteEvents.pointerClickHandler);
            Require(prep.Members.Count<2 || first!=prep.SelectedId,"Touch next-member button does not select");
            Require(save.activePartyIndex==team && snapshot==JsonUtility.ToJson(save),"Touch navigation changed campaign");
        }
        finally {GameInput.ForceTouchForTests=previousTouch; prep.ReflowForCapture();}
        yield return null;
        int objects=prep.GetComponentsInChildren<Transform>(true).Length;
        int textures=Resources.FindObjectsOfTypeAll<RenderTexture>().Length;
        for(int i=0;i<50;i++)prep.RefreshData(); yield return null;
        Require(objects==prep.GetComponentsInChildren<Transform>(true).Length,"Unchanged refresh reconstructs presentation");
        Require(textures==Resources.FindObjectsOfTypeAll<RenderTexture>().Length,"Refresh adds RenderTextures");
        Directory.CreateDirectory("Docs/"+GachaUI.UiVersion);
        File.WriteAllText("Docs/"+GachaUI.UiVersion+"/polish-headless-result.txt","PASS\nFinal viewport widths; candidate/equipment buttons contained; explicit touch strip/next without mutation; 50 unchanged refreshes keep object and RenderTexture counts. Headless geometry, NOT a rendered/mobile capture.\n");
    }
    static void CheckButtonsFit(Transform row)
    {
        Canvas.ForceUpdateCanvases(); var rect=(RectTransform)row;
        foreach(var button in row.GetComponentsInChildren<Button>())
        {
            var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(row,button.transform);
            Require(bounds.min.y>=rect.rect.yMin-2 && bounds.max.y<=rect.rect.yMax+2,"Action escapes recycled row: "+button.name);
            Require(bounds.min.x>=rect.rect.xMin-2 && bounds.max.x<=rect.rect.xMax+2,"Action escapes row width: "+button.name);
        }
    }
    public static void VerifyPresentation(TeamPreparationView view)
    {
        var texts=view.GetComponentsInChildren<Text>();
        Require(!texts.Any(t=>t.name=="Injury" && t.text.Contains("0 ")),"Zero-day injury is shown as a problem");
        var summary=texts.FirstOrDefault(t=>t.name=="TeamReadiness");
        if(summary!=null && summary.text==TeamPreparationView.T("noDemands"))
            Require(summary.color!=new Color(.98f,.76f,.55f),"No demands still uses warning colour");
        Require(view.transform.Find("TeamSafeArea/TeamLayout/TeamFooter")==null,"Duplicated footer returned");
        foreach(var graphic in view.GetComponentsInChildren<MaskableGraphic>())
            Require(graphic.GetComponent<CanvasRenderer>()!=null,"Custom graphic has no CanvasRenderer");
        if(!view.Preparation)
        {
            foreach(var card in view.GetComponentsInChildren<TeamMemberCard>())
            {
                var rect=(RectTransform)card.transform;
                if(card.name.StartsWith("TeamVacancy"))Require(rect.rect.height<150,"Vacancy competes with hero portrait");
                else if(rect.rect.height>400)
                {
                    var portrait=card.transform.Find("PortraitSlot") as RectTransform;
                    Require(portrait!=null && portrait.rect.height>=rect.rect.height*.48f,"Portrait remains small in tall card");
                }
            }
        }
        else if(!GameInput.TouchMode && GameSaveService.Current.accessibilityFontPercent==100 && ((RectTransform)view.transform).rect.width>1600 && view.SelectedId!=null)
        {
            var scroll=view.GetComponentsInChildren<ScrollRect>().First(s=>s.name=="ParticipantDetails");
            if(scroll.verticalNormalizedPosition<.98f)return; // A deliberately remembered scroll must not be reset for this check.
            foreach(string slot in new[]{"MainHand","OffHand","StoredSecondary","Armor"})
            {
                var rect=view.GetComponentsInChildren<RectTransform>().FirstOrDefault(r=>r.name=="Slot_"+slot);
                Require(rect!=null,"Equipment slot missing: "+slot);
                var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,rect);
                Require(bounds.min.y>=scroll.viewport.rect.yMin-2 && bounds.max.y<=scroll.viewport.rect.yMax+2,"Basic equipment grid requires scrolling: "+slot);
            }
        }
    }
    static void Require(bool value,string message)
    {if(!value)throw new InvalidOperationException("V0981 presentation: "+message);}
}
