using System;

/// Read-only suggestions from existing progression; does not grant progress or install records.
public static class ReturnGoals
{
    public static string Special(GameSaveData s)
    {
        int target = s.highestTowerFloor + 1;
        while (target <= TowerRules.MaxFloor && !TowerRules.IsSpecialMissionFloor(s, target)) target++;
        return GameText.Get(target > TowerRules.MaxFloor ? "return.goal.complete" : "return.goal.special",
            GameText.Arg("floor", target), GameText.Arg("remaining", Math.Max(0, target - s.highestTowerFloor)));
    }
    public static string Building(GameSaveData s)
    {
        foreach (var d in NexusBuildingCatalog.All)
            if (!d.catalogHidden && !d.mandatory && NexusBaseRules.FindFirst(s, d.type) == null && d.requiredCoreLevel <= NexusBaseRules.CoreLevel(s) && SettlementRules.CanBuild(s,d.id,out _))
                return GameText.Get("return.goal.building", GameText.Arg("name", GameText.LocalizeLiteral(d.name)),
                    GameText.Arg("gems", d.buildGemCost), GameText.Arg("materials", d.buildCost));
        return GameText.Get("return.goal.upgrade");
    }
    public static string Advance(GameSaveData s)
    {
        HeroInstance closest = null; float progress = -1;
        foreach (var h in s.heroes)
            if (h != null && h.isAlive && h.starGrade < 7)
            {
                float p = (float)h.level / Math.Max(1, NexusRules.LevelCap(h));
                if (p > progress) { closest = h; progress = p; }
            }
        return closest == null ? GameText.Get("return.goal.summon") : GameText.Get("return.goal.advance",
            GameText.Arg("name", closest.displayName), GameText.Arg("level", closest.level), GameText.Arg("cap", NexusRules.LevelCap(closest)),
            GameText.Arg("stars", closest.starGrade + 1));
    }
}
