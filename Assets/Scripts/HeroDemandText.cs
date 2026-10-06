using System;
using System.Collections.Generic;

/// Read-only projection of the actual consent predicates; legacy text is not a progress cache.
public static class HeroDemandText
{
    public static string Progress(GameSaveData save, HeroInstance hero, bool source = false)
    {
        if (hero == null || !hero.deploymentRefusalActive) return "";
        switch (hero.deploymentDemandType)
        {
            case "Rest": return Text(save, "rest", hero, source, GameText.Arg("fatigue", hero.fatigue),
                GameText.Arg("pressure", hero.stress + hero.trauma / 2), GameText.Arg("target", hero.deploymentDemandTarget));
            case "Training": return Text(save, "training", hero, source, GameText.Arg("current", hero.trainingSessions),
                GameText.Arg("target", hero.deploymentDemandTarget), GameText.Arg("remaining", Math.Max(0, hero.deploymentDemandTarget - hero.trainingSessions)));
            case "Trust": return Text(save, "trust", hero, source, GameText.Arg("current", hero.masterApproval), GameText.Arg("target", Math.Min(100, hero.deploymentDemandTarget)));
            case "Rival":
                HeroInstance rival = Rival(save, hero);
                return Text(save, "rival", hero, source, GameText.Arg("rival", rival == null ?
                    Text(save, "rivalMissing", hero, source) : rival.displayName),
                    GameText.Arg("current", HeroDeploymentRules.RivalInTeam(save, hero) ? 1 : 0));
            default: return string.IsNullOrWhiteSpace(hero.deploymentDemandText) ? Text(save, "unknown", hero, source) : hero.deploymentDemandText;
        }
    }
    public static string Action(GameSaveData save, HeroInstance hero, bool source = false)
    {
        if (hero == null || !hero.deploymentRefusalActive) return "";
        string type = hero.deploymentDemandType;
        return Text(save, type == "Rest" ? "restAction" : type == "Training" ? "trainingAction" :
            type == "Trust" ? "trustAction" : type == "Rival" ? "rivalAction" : "unknownAction", hero, source);
    }
    public static string Full(GameSaveData save, HeroInstance hero, bool source = false)
    {
        string progress = Progress(save, hero, source);
        return string.IsNullOrEmpty(progress) ? "" : progress + "\n" + Action(save, hero, source);
    }
    public static string Summary(GameSaveData save, IReadOnlyList<HeroInstance> heroes, bool source = true)
    {
        var values = new List<string>();
        if (heroes != null) foreach (var hero in heroes)
            if (hero != null && hero.deploymentRefusalActive)
                values.Add(hero.displayName + ": " + Full(save, hero, source));
        return string.Join("\n", values.ToArray());
    }
    public static HeroInstance Rival(GameSaveData save, HeroInstance hero) => save == null || save.heroes == null || hero == null ? null :
        save.heroes.Find(value => value != null && value.instanceId == hero.deploymentDemandHeroId);
    static string Text(GameSaveData save, string id, HeroInstance hero, bool source, params TextArgument[] variables) =>
        source ? TemplateTextService.Source(save, "demand66." + id, hero, variables) : TemplateTextService.Get(save, "demand66." + id, hero, variables);
}
