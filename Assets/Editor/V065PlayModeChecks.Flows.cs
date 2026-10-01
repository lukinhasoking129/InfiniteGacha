using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public static partial class V065PlayModeChecks
{
    static IEnumerator RepeatFlows(GachaUI ui,EquipmentSummonUI equipment)
    {
        var save=GameSaveService.Current;ui.SetAltarMode(false);
        ui.OnPullAdvanced();Check(ui.Ceremony.Busy,"Actual advanced summon missing");ui.Ceremony.SkipAll();yield return null;
        for(int i=0;i<3;i++)
        {
            string before=Digest(save);int gems=save.gems,pulls=save.totalPulls;
            Click("SummonAgain",i%2==0?0:-1);yield return null;
            Check(before==Digest(save),"Opening confirmation spent resources");
            if(i==0){yield return Capture("Hero-Repeat-Confirm");Click("CancelSummon");Check(before==Digest(save),"Cancel spent resources");Click("SummonAgain");yield return null;}
            Button confirm=null;foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())if(b.name=="ConfirmSummon")confirm=b;
            Click("ConfirmSummon",0);confirm.onClick.Invoke();yield return null;
            Check(save.gems==gems-GachaUI.AdvancedCost&&save.totalPulls==pulls+1,"Repeat altered cost/count");
            Check(ui.LastHeroSummonTier==SummonTier.Advanced&&ui.LastHeroSummonCount==1&&ui.Ceremony.Busy,"Repeat changed altar or missing scene");
            ui.Ceremony.SkipAll();yield return null;
        }
        yield return Capture("Hero-Repeat-3");
        // Currency and housing are rechecked at confirmation time, not only when opened.
        Click("SummonAgain");yield return null;int reserve=save.gems;save.gems=0;int oldPulls=save.totalPulls;
        Click("ConfirmSummon");Check(save.totalPulls==oldPulls&&save.gems==0,"TOCTOU balance protection failed");
        Click("CancelSummon");save.gems=reserve;ui.currency.RefreshFromSave();
        ui.Ceremony.Close();ui.OnPullPremium();Check(ui.LastHeroSummonTier==SummonTier.Premium,"Premium descriptor wrong");ui.Ceremony.SkipAll();yield return null;
        int premiumBefore=save.gems;Click("SummonAgain");yield return null;Click("ConfirmSummon");
        Check(save.gems==premiumBefore-1000&&ui.LastHeroSummonTier==SummonTier.Premium,"Premium repeat changed altar/cost");ui.Ceremony.Close();
        ui.OnPullTen();Check(ui.Ceremony.Busy&&ui.LastHeroSummonCount==10&&ui.LastHeroSummonTier==SummonTier.Standard,"Common x10 missing");
        ui.Ceremony.SkipAll();yield return null;yield return Capture("Hero-x10");
        int countBefore=save.totalPulls,goldBefore=save.gold;Click("SummonAgain");yield return null;Click("ConfirmSummon");
        Check(save.totalPulls==countBefore+10&&save.gold==goldBefore-ui.costPerPull*10,"Common x10 repeat changed cost/quantity");ui.Ceremony.Close();
        ui.SetAltarMode(true);yield return null;yield return Capture("Equipment-Altar");
        Click("PullEquipmentTen",0);Check(equipment.Ceremony.Busy,"Paid equipment did not start ceremony");equipment.Ceremony.SkipAll();yield return null;
        for(int i=0;i<3;i++)
        {
            string before=Digest(save);int gold=save.gold,total=save.totalEquipmentPulls;
            Click("SummonAgain",i%2==0?0:-1);yield return null;Check(before==Digest(save),"Item confirm opening changed save");
            if(i==0){yield return Capture("Item-Repeat-Confirm");Click("CancelSummon");Check(before==Digest(save),"Item cancel spent resources");Click("SummonAgain");yield return null;}
            Button confirmItem=null;foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())if(b.name=="ConfirmSummon")confirmItem=b;
            Click("ConfirmSummon",0);confirmItem.onClick.Invoke();yield return null;
            Check(save.gold==gold-EquipmentGachaRules.CostPerPull*10&&save.totalEquipmentPulls==total+10&&equipment.LastPullCount==10,"Equipment x10 repeat wrong");
            equipment.Ceremony.SkipAll();yield return null;
        }
        yield return Capture("Item-Repeat-3");int balance=save.gold;save.gold=0;int totalBefore=save.totalEquipmentPulls;
        Click("SummonAgain");yield return null;
        Button disabled=null;foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())if(b.name=="ConfirmSummon")disabled=b;
        Check(disabled!=null&&!disabled.interactable&&save.totalEquipmentPulls==totalBefore,"Insufficient item balance not disabled");
        Click("CancelSummon");save.gold=balance;equipment.Ceremony.Close();
        // Paid results are compared to a direct roll from an identical RNG snapshot.
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        Check(EquipmentGachaRules.Pull(clone,1,out var expected,out _),"Comparison roll failed");
        Click("PullEquipmentOnce");equipment.Ceremony.Evaluate(1);equipment.Ceremony.SkipAll();yield return null;
        Check(save.equipmentRandomState==clone.equipmentRandomState&&save.gold==clone.gold&&save.totalEquipmentPulls==clone.totalEquipmentPulls&&
            JsonUtility.ToJson(save.equipmentInventory[save.equipmentInventory.Count-1])==JsonUtility.ToJson(expected[0]),"Scene changed item roll/RNG");
        equipment.Ceremony.Close();ui.NavigationUI.Show(NexusPage.Nexus);
        Check(!equipment.Ceremony.Busy&&!ui.Ceremony.Busy,"Leaving altar leaked ceremony");
    }
}
