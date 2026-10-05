using UnityEngine;
using UnityEngine.UI;

public enum GatedFeature
{
    Daily, Weekly, Exploration, Farm, Crafting, Cargo, Reinforcement,
    Alchemy, Study, Staffing, Customizer, ResearchReaction, ResearchPerformance,
    ResearchDepth, Duel, Instructor, Advancement, Conversion, Memorial, Synthesis, Lounge
}

/// Read-only projection of existing prerequisites. Never grants an unlock.
public readonly struct FeatureAvailability
{
    public readonly bool available;
    public readonly string requirement;
    public FeatureAvailability(bool ready, string condition = "") { available=ready; requirement=condition; }
    public string Caption(string action) => available ? action : action+"\n"+GameText.Get("access84.blocked", GameText.Arg("condition",requirement));
}

public static class FeatureAvailabilityRules
{
    static FeatureAvailability Need(bool ready,string key,params TextArgument[] args) =>
        new FeatureAvailability(ready,ready?"":GameText.Get("access84."+key,args));
    static bool Has(GameSaveData s,NexusBuildingType type)=>NexusBaseRules.FindFirst(s,type)!=null;
    static FeatureAvailability Building(GameSaveData s,NexusBuildingType type,string key,bool workshop=false)=>
        Need(Has(s,type) || workshop && Has(s,NexusBuildingType.EquipmentWorkshop),key);
    public static FeatureAvailability For(GameSaveData s,GatedFeature feature,NexusBuildingState building=null)
    {
        if(s==null)return Need(false,"save");
        switch(feature)
        {
            case GatedFeature.Daily: case GatedFeature.Weekly: case GatedFeature.Exploration: case GatedFeature.Farm:
                if(!s.tutorialCompleted)return Need(false,"tutorial");
                int floor=feature==GatedFeature.Weekly?20:feature==GatedFeature.Exploration?10:5;
                return Need(s.highestTowerFloor>=floor,"floor",GameText.Arg("floor",floor));
            case GatedFeature.Crafting:return Need(Has(s,NexusBuildingType.Smithy) || Has(s,NexusBuildingType.Carpentry) || Has(s,NexusBuildingType.EquipmentWorkshop),"crafting");
            case GatedFeature.Cargo:return Building(s,NexusBuildingType.Carpentry,"carpentry",true);
            case GatedFeature.Reinforcement:return Building(s,NexusBuildingType.ReinforcementFacility,"reinforcement",true);
            case GatedFeature.Alchemy:return Need(MagicFacilityRules.AlchemyFacility(s)!=null,"alchemy");
            case GatedFeature.Study:return Need(building!=null && (building.type==NexusBuildingType.Library || building.type==NexusBuildingType.MagicHall),"library");
            case GatedFeature.Staffing:return Need(NexusStaffingRules.UnlockedFor(s,building),"workshop");
            case GatedFeature.Customizer:return Need(SettlementRules.CustomizerUnlocked(s),"customizer");
            case GatedFeature.ResearchReaction: case GatedFeature.ResearchPerformance: case GatedFeature.ResearchDepth:
                var track=(NexusResearchTrack)((int)feature-(int)GatedFeature.ResearchReaction);
                return Need(NexusResearchRules.IsUnlocked(s,track),"research",GameText.Arg("level",1+(int)track));
            case GatedFeature.Duel: case GatedFeature.Instructor:
                return Need(TrainingFacilityRules.HasDuelGround(s),"training3",GameText.Arg("level",ProgressionContent.Data.instructorLevel));
            case GatedFeature.Advancement:
                var hall=AdvancementRules.Hall(s);
                return Need(hall!=null && (!HeroProgressionRules.Enabled(s) || NexusBaseRules.AnnexConnected(s,hall)),"advancement");
            case GatedFeature.Conversion:
                var chamber=NexusBaseRules.FindFirst(s,NexusBuildingType.ConversionChamber);
                return Need(chamber!=null && NexusBaseRules.AnnexConnected(s,chamber),"conversion");
            case GatedFeature.Memorial:return Need(MemorialRules.HasHall(s),"memorial");
            case GatedFeature.Synthesis:return Building(s,NexusBuildingType.Temple,"synthesis");
            case GatedFeature.Lounge:return Building(s,NexusBuildingType.Lounge,"lounge");
            default:return new FeatureAvailability(true);
        }
    }
}

/// Apply only at creation/refresh: no scanning loop, hover or new input dependency.
public static class FeatureAvailabilityUI
{
    public static void Apply(Button button,string action,FeatureAvailability state,bool usable=true,bool allowContinuation=false)
    {
        if(button==null)return;
        button.interactable=(state.available || allowContinuation) && usable;
        var label=button.GetComponentInChildren<Text>(true);
        if(label!=null)
        {
            label.text=state.Caption(action);
            if(!state.available)
            {
                label.horizontalOverflow=HorizontalWrapMode.Wrap;
                label.resizeTextForBestFit=true;
                label.resizeTextMinSize=10;
                label.resizeTextMaxSize=Mathf.Max(14,label.fontSize);
            }
        }
        var marker=button.GetComponent<FeatureLockMarker>() ?? button.gameObject.AddComponent<FeatureLockMarker>();
        marker.Locked=!state.available;marker.Requirement=state.requirement;
    }
}
