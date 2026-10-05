using System;
using UnityEngine;

public readonly struct StoryLinePresented
{
    public readonly string roleId, voiceSlot, textKey, heroId;
    public StoryLinePresented(string roleId, string voiceSlot, string textKey, string heroId)
    { this.roleId = roleId; this.voiceSlot = voiceSlot; this.textKey = textKey; this.heroId = heroId; }
}

/// Dialogue choices are explicit domain commands, never event-listener side effects.
public static class WorldStoryRules
{
    static readonly System.Collections.Generic.Dictionary<string,WorldIdentity> MissionWorlds = new System.Collections.Generic.Dictionary<string,WorldIdentity>();
    static string WorldKey(WorldIdentity world) => (world.encounterVersion == 1 ? world.generatorVersion >= 2 ? "world-v3/" : "world-v4/" : world.generatorVersion >= 2 ? "world-v2/" : "world-v1/")+world.seed.ToString(System.Globalization.CultureInfo.InvariantCulture);
    public static void BindMission(GameSaveData save,MissionRun run)
    {
        if (!WorldIdentityRules.IsGenerated(save)) return;
        MissionWorlds[WorldKey(save.worldIdentity)]=save.worldIdentity;
        // Existing serialized field carries version/seed; no replay schema change.
        run.specialMissionId=WorldKey(save.worldIdentity)+"/"+run.specialMissionId;
    }
    public static WorldIdentity MissionIdentity(string id)
    {
        if (id==null || !(id.StartsWith("world-v1/",StringComparison.Ordinal)||id.StartsWith("world-v2/",StringComparison.Ordinal)||id.StartsWith("world-v3/",StringComparison.Ordinal)||id.StartsWith("world-v4/",StringComparison.Ordinal))) return null;
        int end=id.IndexOf('/',9);
        if (end<0 || !int.TryParse(id.Substring(9,end-9),System.Globalization.NumberStyles.Integer,System.Globalization.CultureInfo.InvariantCulture,out int seed)) return null;
        string key=id.Substring(0,end);
        if (!MissionWorlds.TryGetValue(key,out var world)) { bool coherent=id.StartsWith("world-v3/",StringComparison.Ordinal)||id.StartsWith("world-v4/",StringComparison.Ordinal); world=WorldIdentityRules.Generate(seed,id.StartsWith("world-v3/",StringComparison.Ordinal)||id.StartsWith("world-v2/",StringComparison.Ordinal),coherent); MissionWorlds.Add(key,world); }
        return world;
    }
    public static void Upgrade(GameSaveData save)
    {
        if (!WorldIdentityRules.IsGenerated(save) || save.story == null || save.story.schemaVersion != 1) return;
        MissionWorlds[WorldKey(save.worldIdentity)]=save.worldIdentity;
        var state = save.story;
        if (state.completed == null) state.completed = new System.Collections.Generic.List<string>();
        if (state.log == null) state.log = new System.Collections.Generic.List<StoryLogEntry>();
        if (state.memorials == null) state.memorials = new System.Collections.Generic.List<WorldMemorial>();
        state.charactersPerSecond = Mathf.Clamp(state.charactersPerSecond,20,120);
        var scene = WorldContent.Scene(state.activeScene);
        state.line = scene == null ? 0 : Math.Max(0,Math.Min(scene.lineKeys.Length-1,state.line));
    }
    public static void ApplyFloor(GameSaveData save, TowerFloorRecord record)
    {
        var world = save.worldIdentity;
        var rng = new DeterministicRandom(unchecked(record.seed ^ 0x175101));
        record.battlefield = (BattlefieldType)Enum.Parse(typeof(BattlefieldType),world.biomeKeys[rng.Range(0,world.biomeKeys.Length)]);
        var entry = Array.Find(WorldContent.Story.floors, f => f.floor == record.floor);
        if (entry == null) return;
        record.narrativeArcId = "broken-beacons";
        record.narrativeTitle = WorldIdentityRules.SourceText(save, entry.titleKey);
        record.narrativeSummary = WorldIdentityRules.SourceText(save, entry.summaryKey);
        record.storyClue = WorldIdentityRules.SourceText(save, entry.clueKey);
    }
    public static HeroInstance Hero(GameSaveData save, string id) => save.heroes.Find(h => h != null && h.instanceId == id);
    public static HeroInstance Leader(GameSaveData save)
    {
        foreach (string id in save.partyHeroIds) { var hero = Hero(save, id); if (hero != null && hero.isAlive) return hero; }
        return save.heroes.Find(h => h != null && h.isAlive);
    }
    public static string CompletionKey(StorySceneDefinition scene, HeroInstance hero) => scene.id +
        (scene.trigger == "first_named" || scene.trigger == "named_death" ? ":" + hero.instanceId : "");
    public static bool Eligible(GameSaveData save, StorySceneDefinition scene, HeroInstance hero, int floor)
    {
        if (!WorldIdentityRules.IsGenerated(save) || save.story == null || save.story.schemaVersion != 1 || scene == null || hero == null) return false;
        if (floor < scene.minFloor || floor > scene.maxFloor || scene.floor > 0 && floor != scene.floor) return false;
        if (scene.trigger == "named_death" ? hero.isAlive || string.IsNullOrEmpty(hero.namedRoleId) : !hero.isAlive) return false;
        if (scene.trigger == "first_named" && string.IsNullOrEmpty(hero.namedRoleId)) return false;
        if (!string.IsNullOrEmpty(scene.roleId) && scene.roleId != hero.namedRoleId) return false;
        if (!string.IsNullOrEmpty(scene.requiresScene) && !save.story.completed.Contains(scene.requiresScene)) return false;
        return !save.story.completed.Contains(CompletionKey(scene, hero));
    }
    public static bool Queue(GameSaveData save, string trigger, int floor, HeroInstance hero)
    {
        if (!WorldIdentityRules.IsGenerated(save) || save.story == null || !string.IsNullOrEmpty(save.story.pendingScene) ||
            !string.IsNullOrEmpty(save.story.activeScene)) return false;
        foreach (var scene in WorldContent.Story.scenes)
            if (scene.trigger == trigger && Eligible(save, scene, hero, floor))
            { save.story.pendingScene = scene.id; save.story.pendingHero = hero.instanceId; return true; }
        return false;
    }
    public static bool BeginPending(GameSaveData save)
    {
        if (!WorldIdentityRules.IsGenerated(save) || save.story == null || save.story.schemaVersion != 1 || save.activeMission != null || string.IsNullOrEmpty(save.story.pendingScene)) return false;
        var state = save.story; var scene = WorldContent.Scene(state.pendingScene);
        var hero = Hero(save, state.pendingHero);
        if (scene == null || hero == null) { state.pendingScene = state.pendingHero = null; return false; }
        state.activeScene = state.pendingScene; state.activeHero = state.pendingHero;
        state.pendingScene = state.pendingHero = null; state.line = 0;
        RecordLine(save); return true;
    }
    public static string CurrentText(GameSaveData save)
    {
        var scene = WorldContent.Scene(save.story.activeScene);
        return scene == null ? "" : WorldIdentityRules.Text(save, scene.lineKeys[Math.Max(0,Math.Min(scene.lineKeys.Length - 1, save.story.line))], Hero(save, save.story.activeHero));
    }
    public static bool Next(GameSaveData save)
    {
        var scene = WorldContent.Scene(save.story.activeScene);
        if (scene == null || save.story.line >= scene.lineKeys.Length - 1) return false;
        save.story.line++; RecordLine(save); return true;
    }
    static void RecordLine(GameSaveData save)
    {
        var state = save.story; var scene = WorldContent.Scene(state.activeScene);
        state.log.Add(new StoryLogEntry { sceneId = scene.id, textKey = scene.lineKeys[state.line], heroId = state.activeHero, floor = save.highestTowerFloor });
        if (state.log.Count > 200) state.log.RemoveAt(0);
    }
    public static bool Complete(GameSaveData save, string choiceId = null)
    {
        if (save == null || save.story == null || string.IsNullOrEmpty(save.story.activeScene) || save.activeMission != null) return false;
        var state = save.story; var scene = WorldContent.Scene(state.activeScene); var hero = Hero(save, state.activeHero);
        if (scene == null || hero == null) return false;
        string key = CompletionKey(scene, hero);
        if (state.completed.Contains(key)) return false;
        var choice = string.IsNullOrEmpty(choiceId) ? null : Array.Find(scene.choices, c => c.id == choiceId);
        if (!string.IsNullOrEmpty(choiceId) && (choice == null || state.line < scene.lineKeys.Length - 1)) return false;
        HeroInstance recipient = hero.isAlive ? hero : Leader(save);
        if (choice != null && recipient != null) {
            recipient.trust = Math.Max(0, Math.Min(100, recipient.trust + choice.trustDelta));
            recipient.masterApproval = Math.Max(0, Math.Min(100, recipient.masterApproval + choice.approvalDelta));
            state.log.Add(new StoryLogEntry { sceneId = scene.id, textKey = choice.textKey, heroId = hero.instanceId, choiceId = choice.id });
            if (state.log.Count > 200) state.log.RemoveAt(0);
        }
        if (scene.trigger == "named_death" && !state.memorials.Exists(m => m.heroId == hero.instanceId))
            state.memorials.Add(new WorldMemorial { heroId = hero.instanceId, roleId = hero.namedRoleId, name = hero.displayName,
                appearance = hero.appearance, visualSeed = hero.visualSeed, floor = hero.deathFloor,
                campaignDay = save.campaignDay, causeKey = "story.memorial.cause" });
        state.completed.Add(key); state.activeScene = state.activeHero = null; state.line = 0;
        return true;
    }
}
