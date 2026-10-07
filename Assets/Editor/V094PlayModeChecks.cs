using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static class V094PlayModeChecks
{
    public static void RunBatch()=>V093PlayModeChecks.RunPolishBatch();
    public static void RunHeadlessBatch()=>V093PlayModeChecks.RunPolishHeadlessBatch();
    static void Check(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
    public static IEnumerator Selection(GachaUI ui)
    {
        var save=GameSaveService.Current;var view=ui.SummonHub;string before=JsonUtility.ToJson(save);
        view.Select(false,SummonTier.Standard);yield return null;
        Check(GameObject.Find("HeroAltarIllustration").GetComponent<RawImage>().texture!=null,"Representative painting not bound");
        Check(GameObject.Find("AltarPortal")==null&&GameObject.Find("AltarInsignia")==null,"Old giant portal/placeholder remains");
        view.OpenAltarDetails();yield return null;V093PlayModeChecks.CapturePolish(ui,"AltarDetails");GameObject.Find("CloseSummonDialog").GetComponent<Button>().onClick.Invoke();yield return null;
        int living=NexusHousingRules.LivingCount(save),max=NexusEconomyRules.HeroCapacity(save),original=save.heroes.Count;
        for(int i=living;i<max;i++)save.heroes.Add(new HeroInstance{instanceId="v094_capacity_"+i,isAlive=true});
        view.Refresh();yield return null;
        Check(!GameObject.Find("SummonPullOne").GetComponent<Button>().interactable&&!GameObject.Find("SummonPullTen").GetComponent<Button>().interactable,"Full dormitory allowed spending");
        Check(GameObject.Find("PullOneStatus").GetComponent<Text>().text.Contains("1")&&GameObject.Find("PullTenStatus").GetComponent<Text>().text.Contains("10"),"Quantity-specific slot explanations missing");
        V093PlayModeChecks.CapturePolish(ui,"HeroCapacityBlocked");save.heroes.RemoveRange(original,save.heroes.Count-original);
        view.Select(true,SummonTier.Standard);yield return null;
        Check(GameObject.Find("AltarSelector")==null,"Single equipment altar wastes selector column/row");
        int counter=save.equipmentPullsSinceEpic;save.equipmentPullsSinceEpic=40;view.Refresh();yield return null;
        Check(GameObject.Find("AltarPity").GetComponent<Text>().text=="40 / "+EquipmentGachaRules.HighRankPity,"Pity label differs from rules");
        Check(Mathf.Abs(GameObject.Find("GuaranteeProgress").GetComponent<RectTransform>().anchorMax.x-40f/EquipmentGachaRules.HighRankPity)<.0001f,"Pity bar differs from label");
        Check(GameObject.Find("EquipmentAltarShowcase").GetComponentsInChildren<ItemIconGraphic>().Length==4,"Family showcase missing");
        V093PlayModeChecks.CapturePolish(ui,"EquipmentGuarantee");save.equipmentPullsSinceEpic=counter;
        view.Select(false,SummonTier.Standard);view.Refresh();yield return null;
        // Presentation preferences may persist, but not campaign data; exclude the unchanged default preferences.
        Check(before==JsonUtility.ToJson(save),"Selection changed gameplay, balances, counters or appearance");
        Debug.Log("V094_SELECTION_PASS painting, compact selector, capacity x1/x10, bar, read-only navigation");
    }
}
