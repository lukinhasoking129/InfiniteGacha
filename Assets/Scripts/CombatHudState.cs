using System;
using System.Collections.Generic;
using UnityEngine;

/// Presentation queries only: no normalization, simulation, RNG or save writes.
public static class CombatHudState
{
    static readonly string[] ObjectiveTokens={"objectiveHeader","threats","integrity","cargoPortal","awaitReading"};
    public static string OrderBlock(GameSaveData save, MissionRun run, bool replay, SquadOrder order)
    {
        if(run==null||run.phase!=MissionPhase.Active||run.choosingRoute||run.awaitingRoomChoice)return "inactive";
        if(replay)return "replayBlock";
        if(!Enum.IsDefined(typeof(SquadOrder),order))return "inactive";
        if(!TacticsResearchRules.IsOrderUnlocked(save,order))return "researchBlock";
        if(order==SquadOrder.Retreat&&!DailyDungeonRules.AllowsVoluntaryExit(run))return "retreatBlock";
        return null;
    }
    public static string FormationBlock(GameSaveData save,MissionRun run,bool replay,SquadFormation formation)
    {
        if(run==null||run.phase!=MissionPhase.Active||run.choosingRoute||run.awaitingRoomChoice)return "inactive";
        if(replay)return "replayBlock";
        return TacticsResearchRules.IsFormationUnlocked(save,formation)?null:"researchBlock";
    }
    public static string Condition(CombatUnit u)
    {
        if(u.dead)return "dead";
        if(u.nearDeath)return "nearDeath";
        if(u.hp<=0)return "down";
        if(u.bleeding)return "bleeding";
        if(u.refusalTime>0)return "refusing";
        if(u.combatInjury!=CombatInjury.None)return "injury";
        return null;
    }
    public static string T(string key,params TextArgument[] args)=>GameText.Get("combat102."+key,args);
    public static string ObjectiveStatus(MissionRun run)
    {
        // Translate the official result, including its numbers, rather than
        // calculating progress/percentages again in the HUD.
        string source=MissionObjectiveRules.Status(run),result=GameText.LocalizeLiteral(source);
        if(result!=source||GameText.Locale==GameText.SourceLocale)return result;
        if(run!=null)result=result.Replace(MissionObjectiveRules.Name(run.objectiveType),GameText.LocalizeLiteral(MissionObjectiveRules.Name(run.objectiveType)));
        foreach(string key in ObjectiveTokens)
            result=result.Replace(GameText.GetSource("combat102."+key),T(key));
        return result;
    }
}

[Serializable]
public sealed class CombatHudPreferences
{
    public bool expanded,details=true;
    public int size=100;
    public int[] shortcuts={0,1,2,7};
    public void Sanitize()
    {
        size=Mathf.Clamp(size,100,130);
        var unique=new List<int>();
        if(shortcuts!=null)foreach(int id in shortcuts)if(id>=0&&id<8&&!unique.Contains(id)&&unique.Count<4)unique.Add(id);
        foreach(int id in new[]{0,1,2,7,4,3,5,6})if(unique.Count<4&&!unique.Contains(id))unique.Add(id);
        shortcuts=unique.ToArray();
    }
    static string Key(bool touch)=>"InfiniteGacha.CombatHud102."+(touch?"Touch":"PC")+(GameSaveService.IsValidationSession?".Validation":"");
    public static CombatHudPreferences Load(bool touch)
    {
        CombatHudPreferences p=null;
        try{p=JsonUtility.FromJson<CombatHudPreferences>(PlayerPrefs.GetString(Key(touch),""));}catch(ArgumentException){}
        if(p==null)p=new CombatHudPreferences();p.Sanitize();return p;
    }
    public void Save(bool touch){Sanitize();PlayerPrefs.SetString(Key(touch),JsonUtility.ToJson(this));PlayerPrefs.Save();}
}
