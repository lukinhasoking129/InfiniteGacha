using System;

public static class ConversionRules
{
    public static RankedMaterialKind Catalyst(GameSaveData s, int stars) => HeroProgressionRules.Enabled(s) && stars == 2 ? RankedMaterialKind.EvolutionStoneIntermediate : AdvancementRules.CatalystFor(stars);
    public static string Requirement(GameSaveData s, int stars) => RankedMaterialRules.MaterialLabel(Catalyst(s,stars)) + " x1";
    public static bool HasPromotionCatalyst(GameSaveData s,int stars) => RankedMaterialRules.Count(s,Catalyst(s,stars),RankedMaterialRules.FixedRank(Catalyst(s,stars))) > 0;
    public static bool ConsumePromotionCatalyst(GameSaveData s,int stars,out string m) => RankedMaterialRules.TryConsume(s,Catalyst(s,stars),RankedMaterialRules.FixedRank(Catalyst(s,stars)),1,out m);
    public static bool CanConvert(GameSaveData s, HeroInstance h, out string message)
    {
        message = ProgressionText.Get("unavailable");
        if (!HeroProgressionRules.Enabled(s) || s.activeMission != null || h == null || !h.isAlive || !s.heroes.Contains(h)) return false;
        var chamber = NexusBaseRules.FindFirst(s,NexusBuildingType.ConversionChamber);
        if (chamber == null || !NexusBaseRules.AnnexConnected(s,chamber)) { message=ProgressionText.Get("conversionRequired"); return false; }
        if(h.isFavorite){message=ProgressionText.Get("favoriteProtected");return false;}
        if(s.partyHeroIds != null && s.partyHeroIds.Contains(h.instanceId)){message=ProgressionText.Get("teamProtected");return false;}
        if(s.partyPresets != null) foreach(var team in s.partyPresets)
            if(team?.heroIds != null && team.heroIds.Contains(h.instanceId)){message=ProgressionText.Get("teamProtected");return false;}
        if(!string.IsNullOrEmpty(h.equippedMainHandId) || !string.IsNullOrEmpty(h.equippedOffHandId) ||
            !string.IsNullOrEmpty(h.equippedArmorId) || !string.IsNullOrEmpty(h.storedSecondaryWeaponId) ||
            !string.IsNullOrEmpty(h.equippedCargoId) || !string.IsNullOrEmpty(h.equippedConsumableId) ||
            h.carriedGeneralItemIds?.Count > 0 || h.carriedConsumableIds?.Count > 0)
        {message=ProgressionText.Get("unequipFirst");return false;}
        message=ProgressionText.Get("conversionWarning");return true;
    }
    public static bool Convert(GameSaveData s, HeroInstance h, bool confirmed, out string message)
    {
        if(!CanConvert(s,h,out message)) return false;
        if(!confirmed){message=ProgressionText.Get("confirmRequired");return false;}
        int yield=1+Math.Max(0,h.starGrade-1)/3;
        foreach(var b in s.nexusBuildings)
        {
            if(b==null)continue;
            if(b.chiefWorkerId==h.instanceId)b.chiefWorkerId=null;
            b.assistantWorkerIds?.Remove(h.instanceId);
            if(b.staffDepartments!=null)foreach(var d in b.staffDepartments)
            {if(d==null)continue;if(d.chiefWorkerId==h.instanceId)d.chiefWorkerId=null;d.assistantWorkerIds?.Remove(h.instanceId);}
        }
        if(s.progression.instructorId==h.instanceId)s.progression.instructorId=null;
        s.progression.physicalSessions.RemoveAll(x=>x.heroId==h.instanceId);
        s.nexusTrainingHeroIds?.Remove(h.instanceId);
        if(s.nexusTrainingHeroId==h.instanceId)s.nexusTrainingHeroId=null;
        s.heroes.Remove(h); s.progression.convertedHeroes++;s.progression.lastSynthesisDay=s.campaignDay;
        RankedMaterialRules.Add(s,RankedMaterialKind.SpiritStoneBasic,RankedMaterialRules.FixedRank(RankedMaterialKind.SpiritStoneBasic),yield,"ConversionChamber");
        message=ProgressionText.Format("converted",GameText.Arg("hero",h.displayName),GameText.Arg("count",yield));return true;
    }
    public static bool SynthesizeIntermediate(GameSaveData s,out string message)
    {
        message=ProgressionText.Get("unavailable");
        if(!HeroProgressionRules.Enabled(s) || s.activeMission!=null)return false;
        var hall=AdvancementRules.Hall(s);
        if(hall==null || !NexusBaseRules.AnnexConnected(s,hall)){message=ProgressionText.Get("hallRequired");return false;}
        var a=RankedMaterialKind.AdvancementStoneLow;var b=RankedMaterialKind.SpiritStoneBasic;
        if(RankedMaterialRules.Count(s,a,RankedMaterialRules.FixedRank(a))<1 || RankedMaterialRules.Count(s,b,RankedMaterialRules.FixedRank(b))<1)
        {message=ProgressionText.Get("intermediateRecipe");return false;}
        RankedMaterialRules.TryConsume(s,a,RankedMaterialRules.FixedRank(a),1,out _);
        RankedMaterialRules.TryConsume(s,b,RankedMaterialRules.FixedRank(b),1,out _);
        RankedMaterialRules.Add(s,RankedMaterialKind.EvolutionStoneIntermediate,RankedMaterialRules.FixedRank(RankedMaterialKind.EvolutionStoneIntermediate),1,"AdvancementHall");
        message=ProgressionText.Get("intermediateCreated");return true;
    }
}
