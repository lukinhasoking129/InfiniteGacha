using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static partial class V093PlayModeChecks
{
    static IEnumerator PresentationPreferences(GachaUI ui)
    {
        var view=ui.SummonHub;var save=GameSaveService.Current;string before=Digest(save);
        view.Select(false,SummonTier.Premium);view.Select(true,SummonTier.Standard);yield return null;
        Check(view.Equipment&&view.Tier==SummonTier.Premium,"Arsenal erased the last hero altar");
        Check(GameObject.Find("SummonResolveCapacity").GetComponentInChildren<Text>().text==SummonHubView.T("inventory"),"Arsenal shortcut has housing caption");
        Submit("SummonHeroesTab");yield return null;
        Check(!view.Equipment&&view.Tier==SummonTier.Premium,"Keyboard submit lost last hero altar");
        Measure("open_history",view.OpenHistory);yield return null;Click("SummonHistoryScope");yield return null;
        GameText.SetLocale("en",false);yield return null;
        Check(GameObject.Find("SummonHistoryScope").GetComponentInChildren<Text>().text==SummonHubView.T("historyAll"),"Language change reset history scope");
        GameText.SetLocale("pt-BR",false);yield return null;Click("CloseSummonDialog");yield return null;
        view.Select(true,SummonTier.Standard);Measure("open_presentation",view.OpenPresentation);yield return null;
        Click("QuickSummon");yield return null;Check(view.Preferences.quick,"Quick preference not applied");
        Click("RestoreSummonPresentation");yield return null;
        Check(!view.Equipment&&!view.Preferences.quick&&view.Tier==SummonTier.Standard,"Restore left owner/selection in equipment mode");
        Click("CloseSummonDialog");yield return null;
        Submit("SummonProbabilities");yield return null;
        Check(GameObject.Find("SummonRatesDialog")!=null,"Keyboard cannot open probabilities");
        Check(GameObject.Find("SummonInformation").GetComponent<Text>().text==SummonHubView.AltarName(SummonTier.Standard),"Restored modal shows wrong mode");
        Click("CloseSummonDialog");yield return null;
        Check(before==Digest(save),"Presentation preferences consumed RNG/resources");
    }
    static void Submit(string name)
    {
        var button=GameObject.Find(name)?.GetComponent<Button>();Check(button!=null&&button.interactable,"Missing keyboard target "+name);
        EventSystem.current.SetSelectedGameObject(button.gameObject);
        ExecuteEvents.Execute(button.gameObject,new BaseEventData(EventSystem.current),ExecuteEvents.submitHandler);
    }
    static IEnumerator SummaryContext(GachaUI ui,bool equipment)
    {
        var scroll=Object.FindObjectsOfType<ScrollRect>().First(s=>s.name=="ResultsRow");
        scroll.verticalNormalizedPosition=.45f;yield return null;float position=scroll.content.anchoredPosition.y;
        string before=Digest(GameSaveService.Current);
        if(equipment)
        {
            Measure("item_details",()=>Object.FindObjectsOfType<EquipmentDetailsUI>().First().Show(GameSaveService.Current.equipmentInventory[0]));
            yield return null;foreach(var details in Object.FindObjectsOfType<EquipmentDetailsUI>())details.Hide();
        }
        else
        {
            Measure("hero_details",()=>Object.FindObjectsOfType<SummonHeroCard>().First().ShowDetails());
            yield return null;HeroPreviewPanel.Instance.HideSummonDetails();
        }
        yield return null;
        Check(equipment?ui.EquipmentSummons.Ceremony.Summary:ui.Ceremony.Summary,"Details abandoned result");
        Check(Mathf.Abs(position-scroll.content.anchoredPosition.y)<2,"Details lost result scroll");
        Check(before==Digest(GameSaveService.Current),"Details changed awards/RNG");
    }
}
