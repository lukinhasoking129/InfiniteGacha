using System;
using System.Text.RegularExpressions;
using UnityEngine;

public static partial class MissionSimulation
{
    static void UseSkill(MissionRun run,CombatUnit caster,CombatUnit target)
    {
        var e=caster.composedAbility;
        if(e==null||e.version==0) { ExecuteSkill(run,caster,target);return; }
        if(!ComposedSkillRules.Requirements(e,caster.weapon,caster.offHandWeapon,false))
        {
            // No range/guard modifier may survive a failed weapon requirement.
            // None here means emergency unarmed; the mission loan is already Sword.
            caster.composedAbility=null;
            try { ExecuteSkill(run,caster,target); } finally { caster.composedAbility=e; }
            return;
        }
        int attack=caster.attack,defense=caster.defense,focus=caster.focus;
        float range=caster.range,speed=caster.speed,interval=caster.attackInterval;
        var stats=new HeroCombatStats{attack=attack,defense=defense,focus=focus,range=range,speed=speed,attackInterval=interval};
        ComposedSkillRules.Apply(e,caster.composedAbilityLevel,ref stats);
        caster.attack=stats.attack;caster.defense=stats.defense;caster.focus=stats.focus;caster.range=stats.range;
        try { ExecuteSkill(run,caster,target); }
        finally { caster.attack=attack;caster.defense=defense;caster.focus=focus;caster.range=range;caster.speed=speed;caster.attackInterval=interval; }
    }
    // JsonUtility materializes missing inline classes during load. Strip only version-zero
    // fields so historical checksum bytes stay identical; version-one effects remain covered.
    public static string LegacyCompositionJson(string json)
    {
        json=Regex.Replace(json,",\"composedAbility\":(null|\\{[^{}]*\\})",m=>m.Value.Contains("\"version\":1")?m.Value:"");
        return json.Replace(",\"composedAbilityLevel\":0","");
    }
}
