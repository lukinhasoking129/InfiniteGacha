using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class ExpeditionArenaView
{
    RectTransform combatEnding; Text endingTitle,endingActivity,endingHint;
    void BuildCombatEnding(RectTransform parent)
    {
        combatEnding=RosterUiElements.Rect("CombatEnding",parent);
        combatEnding.gameObject.AddComponent<SummonUiScope>();
        combatEnding.gameObject.AddComponent<Image>().color=new Color(.018f,.03f,.055f,.97f);
        endingTitle=SummonUiElements.Label("EndingTitle",combatEnding,Vector2.zero,Vector2.one,"",34);
        endingActivity=SummonUiElements.Label("EndingActivity",combatEnding,Vector2.zero,Vector2.one,"",20);
        endingHint=SummonUiElements.Label("EndingHint",combatEnding,Vector2.zero,Vector2.one,"",18);
        foreach(var text in new[]{endingTitle,endingActivity,endingHint}){text.resizeTextForBestFit=false;text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;}
        endingTitle.color=new Color(.49f,.84f,.91f);returnButton.transform.SetParent(combatEnding,false);
        combatEnding.gameObject.SetActive(false);
    }
    void RefreshCombatEnding(MissionRun run)
    {
        bool terminal=run.phase!=MissionPhase.Active;bool first=terminal&&!combatEnding.gameObject.activeSelf;combatEnding.gameObject.SetActive(terminal);returnButton.gameObject.SetActive(terminal);
        if(!terminal)return;
        if(first&&EventSystem.current!=null&&!TowerChoicePopup.BlocksInput&&!NexusCompanionUI.BlocksWorldInput)
        {
            var selected=EventSystem.current.currentSelectedGameObject;
            if(selected==null||selected.GetComponentInParent<UiPopupLayer>()==null)EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
        }
        float scale=PlayerAccessibility.FontPercent/100f;
        float target=Mathf.Max(52*scale,48*Mathf.Max(1,Screen.dpi/160f)/combatEnding.GetComponentInParent<Canvas>().rootCanvas.scaleFactor);
        combatEnding.anchorMin=new Vector2(.5f,.34f);combatEnding.anchorMax=new Vector2(.5f,.34f);combatEnding.pivot=new Vector2(.5f,.5f);
        combatEnding.sizeDelta=new Vector2(Mathf.Min(640*scale,((RectTransform)combatEnding.parent).rect.width*.66f),Mathf.Max(230*scale,target/.23f));
        combatEnding.anchoredPosition=Vector2.zero;
        SummonResultsView.Stretch(endingTitle.rectTransform,new Vector2(.04f,.72f),new Vector2(.96f,.96f));
        SummonResultsView.Stretch(endingActivity.rectTransform,new Vector2(.04f,.54f),new Vector2(.96f,.72f));
        SummonResultsView.Stretch(endingHint.rectTransform,new Vector2(.04f,.30f),new Vector2(.96f,.53f));
        SummonResultsView.Stretch(returnButton.transform as RectTransform,new Vector2(.04f,.05f),new Vector2(.96f,.28f));
        endingTitle.fontSize=Mathf.RoundToInt(34*scale);endingActivity.fontSize=Mathf.RoundToInt(20*scale);endingHint.fontSize=Mathf.RoundToInt(18*scale);returnCaption.fontSize=Mathf.RoundToInt(20*scale);
        endingTitle.text=CombatHudView.T(run.phase==MissionPhase.Victory?"endVictory":run.phase==MissionPhase.Defeat?"endDefeat":"endRetreated");
        endingActivity.text=GameText.Get("missionReturn."+MissionReturnSummaryRules.Activity(run),GameText.Arg("floor",run.floor));
        endingHint.text=CombatHudView.T(controller.IsReplayPlayback?"endReplayHint":"endHint");
        returnCaption.text=CombatHudView.T(controller.IsReplayPlayback?"endReplay":"endContinue");combatEnding.SetAsLastSibling();
    }
}
