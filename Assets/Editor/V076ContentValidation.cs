using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class V076ContentValidation : IPreprocessBuildWithReport
{
    public int callbackOrder => 97;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var d = ReturnRules.Data;
        if (d.schemaVersion != 1 || d.login == null || d.login.Length != 7 || d.daily == null || d.weekly == null || d.events == null || d.codex == null ||
            d.dailyCount < 1 || d.dailyCount > d.daily.Length || d.weeklyCount < 1 || d.weeklyCount > d.weekly.Length)
            throw new InvalidOperationException("ReturnLoop: schema/cardinality");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var t in d.daily.Concat(d.weekly))
        {
            Id(ids,t.id); Key(t.nameKey); Trigger(t.trigger); Reward(t.reward);
            if (t.target < 1 || t.target > 100 || t.minFloor < 5 || t.minFloor > 100) throw new InvalidOperationException("ReturnLoop: task range " + t.id);
        }
        foreach (var e in d.events)
        {
            Id(ids,e.id); Key(e.nameKey); Key(e.bodyKey); Trigger(e.trigger); Reward(e.reward);
            if (e.startFloor < 5 || e.endFloor > 100 || e.endFloor < e.startFloor || e.target < 1 || e.target > 100)
                throw new InvalidOperationException("ReturnLoop: arc range " + e.id);
        }
        foreach (var m in d.codex)
        { Id(ids,m.id); Reward(m.reward); if (!ReturnCodex.Categories.Contains(m.category) || m.target < 1) throw new InvalidOperationException("ReturnLoop: codex " + m.id); }
        foreach (var r in d.login) Reward(r);
        if (d.daily.Count(t => t.minFloor == 5) < d.dailyCount || d.weekly.Count(t => t.minFloor == 5) < d.weeklyCount)
            throw new InvalidOperationException("ReturnLoop: insufficient unlocked task bank");
    }
    static void Id(HashSet<string> ids,string id) { if (string.IsNullOrWhiteSpace(id) || !ids.Add(id)) throw new InvalidOperationException("ReturnLoop: duplicate/orphan ID " + id); }
    static void Key(string key) { if (!GameText.HasKey(key,"pt-BR") || !GameText.HasKey(key,"en")) throw new InvalidOperationException("ReturnLoop: localization " + key); }
    static void Trigger(string trigger) { if (trigger != "tower" && trigger != "gather" && trigger != "contract") throw new InvalidOperationException("ReturnLoop: trigger " + trigger); }
    static void Reward(ReturnReward r) { if (r == null || r.gems < 0 || r.gems > 100 || r.gold < 0 || r.materials < 0) throw new InvalidOperationException("ReturnLoop: reward range"); }
}
