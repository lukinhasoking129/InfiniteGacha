using UnityEngine;

public partial class GachaUI
{
    public SummonCeremony Ceremony { get; private set; }
    SummonArchiveUI summonArchive;
    Canvas summonCanvas;
    SummonSpendConfirmation heroSpendConfirmation;
    public SummonHubView SummonHub { get; private set; }
    public EquipmentSummonUI EquipmentSummons=>equipmentSummonUI;
    void InitializeSummonHub(Canvas canvas)
    {
        var root=RosterUiElements.Rect("SummonHub",canvas.transform);root.anchorMin=new Vector2(.05f,.055f);root.anchorMax=new Vector2(.95f,.79f);root.offsetMin=root.offsetMax=Vector2.zero;
        NexusPageRegion.Bind(root);
        SummonHub=root.gameObject.AddComponent<SummonHubView>();SummonHub.Initialize(this,canvas);SummonHub.SetVisible(false);
        equipmentMode=SummonHub.Preferences.equipment;
    }
    public void PullFromSelection(int count,SummonTier tier)
    {if(SummonSelectionProjection.Unavailable(GameSaveService.Current,gacha,false,tier,count)==null)TryPullTier(count,tier);}
    public void OpenSummonAlbum()=>summonArchive.ShowAlbum();
    public void HideLegacySummonControls()
    {
        foreach(var b in pullButtons)b.gameObject.SetActive(false);
        resultsView.gameObject.SetActive(false);summonArchive.SetVisible(false);equipmentSummonUI.HideLegacyControls();
    }
    public SummonTier LastHeroSummonTier { get; private set; }
    public int LastHeroSummonCount { get; private set; }
    public bool SummonPresentationBusy => (Ceremony?.Busy ?? false) ||
        (equipmentSummonUI?.Ceremony?.Busy ?? false) || (heroSpendConfirmation?.Busy ?? false) || (equipmentSummonUI?.ConfirmationBusy ?? false);
    void InitializeSummonExperience(Canvas canvas)
    {
        if(canvas==null)return;
        summonCanvas=canvas;
        heroSpendConfirmation=gameObject.AddComponent<SummonSpendConfirmation>();
        // Reserve a distinct utility row below the existing hero/equipment selector.
        if(resultsView!=null)SetRect(resultsView.transform as RectTransform,new Vector2(.055f,.19f),new Vector2(.945f,.62f));
        Ceremony=gameObject.AddComponent<SummonCeremony>();Ceremony.Initialize(canvas);
        summonArchive=gameObject.AddComponent<SummonArchiveUI>();summonArchive.Initialize(canvas,gacha);
    }
    void RefreshSummonExperience(bool visible)
    {
        if(SummonHub!=null){HideLegacySummonControls();SummonHub.SetVisible(altarVisible);return;}
        if(summonArchive!=null)summonArchive.SetVisible(visible);
        if(!visible&&Ceremony!=null)Ceremony.Close();
        if(!visible&&heroSpendConfirmation!=null)heroSpendConfirmation.Close();
    }
    public void RequestRepeatHeroSummon()
    {
        if(LastHeroSummonCount<=0||heroSpendConfirmation==null)return;
        int count=LastHeroSummonCount;SummonTier tier=LastHeroSummonTier;
        int cost=tier==SummonTier.Standard?costPerPull*count:tier==SummonTier.Premium?PremiumCost:AdvancedCost;
        string request=GameText.Get("summon.repeat.heroes",GameText.Arg("count",count),GameText.Arg("altar",GameText.Get("summon.repeat.altar."+(int)tier)));
        heroSpendConfirmation.Request(summonCanvas,request,cost,tier!=SummonTier.Standard,()=>RepeatHeroUnavailable(count,tier,cost),()=>
        {Ceremony.Close();currency.RefreshFromSave();TryPullTier(count,tier);},message=>Ceremony.ReportRepeatUnavailable(message));
    }
    string RepeatHeroUnavailable(int count,SummonTier tier,int cost)
    {
        var save=GameSaveService.Current;
        if(save.activeMission!=null)return SummonHubView.T("mission");
        if(!TutorialNavigationRules.AllowsAction(save,"HeroSummon"))return GameText.LocalizeLiteral(TutorialRules.Guidance(save));
        if((tier==SummonTier.Standard?save.gold:save.gems)<cost)return GameText.Get("summon.repeat.insufficient");
        if(!NexusEconomyRules.CanReceiveHeroes(save,count,out string message))return GameText.LocalizeLiteral(message);
        if(tier==SummonTier.Standard?!TutorialRules.CanUseStandardSummon(save):!TutorialRules.CanUseAdvancedSummon(save))return GameText.LocalizeLiteral(TutorialRules.Guidance(save));
        return gacha!=null&&gacha.CanPull(count)?null:GameText.Get("summon.repeat.unavailable");
    }
}
