using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static partial class V064DomainChecks
{
    const string Folder = "Docs/0.64.0";
    static int checks;
    [Serializable] public sealed class Golden { public string reason; public List<GoldenCase> cases = new List<GoldenCase>(); }
    [Serializable] public sealed class GoldenCase { public int floor, version, traceHash, finalHash, replayHash; }
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    static CombatUnit Unit() => new CombatUnit { attack = 10, defense = 10, focus = 10, speed = 2,
        morale = 50, energy = 50, maxEnergy = 50 };

    static GameSaveData Fixture(int version, int count = 5, bool earned = true)
    {
        var save = new GameSaveData { featRulesVersion = version, worldSeed = 64123, randomState = 76543,
            worldDifficulty = WorldDifficulty.Standard, worldEnemyArchetype = WorldEnemyArchetype.Goblins,
            tutorialCompleted = true, gems = 731, gold = 935, highestTowerFloor = 19 };
        NexusBaseRules.InitializeNewLayout(save);
        foreach (FeatDefinition title in FeatRules.All)
            if (earned && title.scope == "account") save.accountFeats.Add(new FeatProgress { id = title.id, count = title.target, unlocked = true });
        for (int i = 0; i < count; i++)
        {
            var h = new HeroInstance { instanceId = "permanent-" + i, displayName = "Veterano " + i,
                visualSeed = 64000 + i, isAlive = true, starGrade = 2, level = 15,
                profession = "Guarda", role = HeroRole.Vanguard, temperament = HeroTemperament.Cautious,
                strength = 35, resistance = 32, intelligence = 10, agility = 30, willpower = 20,
                attack = 20, defense = 14, focus = 7, maxHealth = 140, currentHealth = 140,
                masterApproval = 80, leaderTrust = 90, courage = 90, teamwork = 90, trust = 90,
                weapon = HeroWeapon.Sword, skillGenerationVersion = HeroSkillRules.CurrentVersion };
            if (earned) foreach (FeatDefinition title in FeatRules.All)
                if (title.scope == "hero") h.feats.Add(new FeatProgress { id = title.id, count = title.target, unlocked = true });
            if (earned) h.equippedTitleIds.Add("goblin_hunter"); // Old ★2 capacity: one title.
            save.heroes.Add(h);
        }
        return save;
    }

    public static void RunBatch()
    {
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolation flag required");
            checks = 0; Stacking(); Migration(); DiskMigration(); CategoriesAndBounds(); HitAllocations(); MeasureBalance();
            CompareGolden(CaptureGolden());
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Folder + "/domain-checks.txt", "PASS " + checks + "\nAll unlocked passives; stable stacking; legacy saves/missions; bounds; permanent golden/replays.\n");
            Debug.Log("V064_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    public static void MeasureBalanceBatch()
    {
        try { Check(GameSaveService.IsValidationSession, "Isolation flag required"); MeasureBalance(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    public static void RecordGoldenBatch()
    {
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolation flag required"); Directory.CreateDirectory(Folder);
            string path = Folder + "/permanent-feats-golden-final.json";
            if (File.Exists(path)) throw new InvalidOperationException("Golden already exists; cannot overwrite checkpoint.");
            File.WriteAllText(path, JsonUtility.ToJson(CaptureGolden(), true));
            Debug.Log("V064_GOLDEN_RECORDED"); EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void Stacking()
    {
        var save = Fixture(2); var h = save.heroes[0]; h.equippedTitleIds.Clear();
        var first = Unit(); first.mounted = true; FeatRules.PrepareUnit(save, h, first);
        Check(FeatRules.ActiveTitleCount(save, h) == 30, "Not all 30 titles active without selection");
        Check(first.feat.modifiers.Count == 14, "Category/conditional passives duplicated or missing");
        h.feats.Reverse(); save.accountFeats.Reverse();
        h.feats.Add(new FeatProgress { id = "dragon_slayer", count = 0 });
        h.feats.Add(new FeatProgress { id = "dragon_slayer", count = 100, unlocked = true });
        h.equippedTitleIds.Add("dragon_slayer"); h.equippedTitleIds.Add("dragon_slayer");
        var second = Unit(); second.mounted = true; FeatRules.PrepareUnit(save, h, second);
        Check(JsonUtility.ToJson(first) == JsonUtility.ToJson(second), "Save order/duplicates changed stacking");
        for (int grade = 1; grade <= 7; grade++)
        { h.starGrade = grade; Check(FeatRules.ActiveTitleCount(save, h) == 30, "Star-based passive limit remains"); }
        int attack = 10, defense = 10, focus = 10, morale = 50, energy = 50;
        float speed = 2;
        foreach (FeatDefinition title in FeatRules.All)
        {
            int value = FeatRules.PermanentValue(title);
            if (title.effect == "attack") attack += value;
            if (title.effect == "defense") defense += value;
            if (title.effect == "focus") focus += value;
            if (title.effect == "morale") morale = Math.Min(100, morale + value);
            if (title.effect == "maxEnergy") energy += value;
            if (title.effect == "speed") speed *= 1f + value / 100f;
        }
        Check(first.attack == attack && first.defense == defense && first.focus == focus && first.morale == morale &&
            first.maxEnergy == energy && Math.Abs(FeatRules.MovementSpeed(first) - speed) < .0001f, "Incorrect cumulative global passives");
        int approval = h.masterApproval;
        FeatRules.SettleHero(save, h, first, new MissionRun { featRulesVersion = 2, seed = 3 }, false);
        Check(h.masterApproval > approval, "Social passive still requires equipping");
        Check(save.randomState == 76543, "Passives consumed campaign RNG");
    }

    static void Migration()
    {
        var old = Fixture(1); var h = old.heroes[0];
        h.feats.Add(new FeatProgress { id = "unknown-future-feat", count = 729, unlocked = true });
        var run = MissionSimulation.Create(old.heroes, 64333, 3, old);
        old.activeMission = run; old.missionInProgress = true;
        string oldModifiers = JsonUtility.ToJson(run.heroes[0].feat);
        var migrated = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(old)); migrated.Upgrade();
        Check(migrated.featRulesVersion == 2 && migrated.saveVersion == 46, "Permanent rules migration failed/schema changed unnecessarily");
        Check(migrated.gems == 731 && migrated.gold == 935 && migrated.randomState == 76543 &&
            migrated.heroes.Count == 5 && migrated.highestTowerFloor == 19, "Migration lost campaign progress");
        Check(migrated.heroes[0].feats.Count == h.feats.Count && migrated.heroes[0].feats.Exists(f => f.id == "unknown-future-feat" && f.count == 729), "Feat progress lost");
        Check(migrated.heroes[0].equippedTitleIds.Contains("goblin_hunter"), "Historical selections lost");
        Check(migrated.activeMission.featRulesVersion == 1 && JsonUtility.ToJson(migrated.activeMission.heroes[0].feat) == oldModifiers,
            "Historical in-flight snapshot changed");
        var next = Unit(); FeatRules.PrepareUnit(migrated, migrated.heroes[0], next);
        Check(next.feat.modifiers.Count == 14, "Unequipped unlocks did not activate after migration");
        var unversioned = Fixture(0); unversioned.Upgrade();
        Check(unversioned.featRulesVersion == 2 && FeatRules.ActiveTitleCount(unversioned, unversioned.heroes[0]) == 30,
            "Unversioned saved progress failed to activate");
        string once = JsonUtility.ToJson(migrated); migrated.Upgrade();
        Check(once == JsonUtility.ToJson(migrated), "Migration is not idempotent");
    }

    static void CategoriesAndBounds()
    {
        var save = Fixture(2); var unit = Unit(); FeatRules.PrepareUnit(save, save.heroes[0], unit);
        var target = new CombatUnit { race = HeroRace.Draconid, enemyArchetype = WorldEnemyArchetype.Goblins };
        Check(FeatRules.OutgoingPower(unit, target, 100) == 140, "Compatible target passives must stack in catalog order");
        Check(FeatRules.OutgoingPower(unit, target, int.MaxValue) == int.MaxValue, "Stack overflow wrapped damage");
        target.race = HeroRace.Human;
        Check(FeatRules.OutgoingPower(unit, target, 100) == 112, "Dragon bonus applied to unrelated race");
        var empty = Unit(); empty.feat = new CombatFeatSnapshot();
        Check(FeatRules.OutgoingPower(empty, target, 100) == 100, "Locked titles applied");
        var mounted = Unit(); mounted.mounted = true; FeatRules.PrepareUnit(save, save.heroes[0], mounted);
        Check(FeatRules.MovementSpeed(mounted) > FeatRules.MovementSpeed(unit), "Mounted-title gate is not mechanical");
        float onFoot = FeatRules.MovementSpeed(unit);
        unit.mounted = true;
        Check(FeatRules.MovementSpeed(unit) > onFoot, "Mounted passive did not activate after pickup");
        unit.mounted = false;
        Check(FeatRules.MovementSpeed(unit) == onFoot, "Mounted passive remained active on foot");
        var bounded = Unit(); bounded.attack = bounded.defense = bounded.focus = int.MaxValue;
        FeatRules.PrepareUnit(save, save.heroes[0], bounded);
        Check(bounded.attack == int.MaxValue && bounded.defense == int.MaxValue && bounded.focus == int.MaxValue,
            "Additive passives overflowed base attributes");
        for (int i = 0; i < 30; i++) empty.feat.modifiers.Add(new CombatFeatModifier { effect = "guardCategory", category = "Goblins", value = 99 });
        Check(FeatRules.IncomingDamage(empty, target, int.MaxValue) >= 1, "Resistance overflow/immunity from stacking");
    }

    static void HitAllocations()
    {
        var save = Fixture(2); var unit = Unit(); FeatRules.PrepareUnit(save, save.heroes[0], unit);
        var target = new CombatUnit { race = HeroRace.Draconid, enemyArchetype = WorldEnemyArchetype.Goblins };
        unit.mounted = true;
        FeatRules.OutgoingPower(unit, target, 100); FeatRules.IncomingDamage(unit, target, 100); FeatRules.MovementSpeed(unit);
        long start = GC.GetAllocatedBytesForCurrentThread(); int result = 0;
        for (int i = 0; i < 10000; i++)
            result += FeatRules.OutgoingPower(unit, target, 100) + FeatRules.IncomingDamage(unit, target, 100) + (int)FeatRules.MovementSpeed(unit);
        long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
        Check(bytes == 0 && result > 0, "Passive hit evaluation allocated after warmup");
        File.WriteAllText(Folder + "/passive-hit-allocations.txt", "10000 outgoing + 10000 incoming + 10000 mounted movement evaluations\nManaged bytes after warmup: " + bytes +
            "\nEditor thread counter only; not total gameplay GC/frame or device performance.\n");
    }

    static void MeasureBalance()
    {
        Directory.CreateDirectory(Folder);
        var csv = new StringBuilder("floor,rules,earned,attack,defense,focus,hero_hp_after_30s,enemy_hp_after_30s,phase\n");
        foreach (int floor in new[] { 1, 5, 10 }) foreach (int mode in new[] { 0, 1, 2 })
        {
            var save = Fixture(mode == 0 ? 2 : mode, floor == 10 ? 10 : 5, mode != 0);
            var run = MissionSimulation.Create(save.heroes, 64300 + floor, floor, save); run.briefingAcknowledged = true;
            var u = run.heroes[0]; int attack = u.attack, defense = u.defense, focus = u.focus;
            MissionSimulation.BeginBattle(run);
            for (int t = 0; t < 600 && run.phase == MissionPhase.Active; t++) MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
            double hp = 0, enemyHp = 0; foreach (var hero in run.heroes) hp += hero.hp; foreach (var enemy in run.enemies) enemyHp += enemy.hp;
            csv.AppendLine(floor + "," + save.featRulesVersion + "," + (mode != 0) + "," + attack + "," + defense + "," + focus + "," +
                hp.ToString("F2", CultureInfo.InvariantCulture) + "," + enemyHp.ToString("F2", CultureInfo.InvariantCulture) + "," + run.phase);
        }
        File.WriteAllText(Folder + "/title-balance.csv", csv.ToString());
    }

    static Golden CaptureGolden()
    {
        var golden = new Golden { reason = "v0.64: all earned titles are permanent passives, with live mounted conditions; v1 represents historical equipped titles." };
        foreach (int floor in new[] { 1, 5, 10 }) foreach (int version in new[] { 1, 2 })
        {
            var save = Fixture(version, floor == 10 ? 10 : 5);
            var run = MissionSimulation.Create(save.heroes, 64400 + floor, floor, save); run.briefingAcknowledged = true;
            MissionSimulation.BeginBattle(run); MissionReplayRules.Begin(save, run);
            uint trace = 2166136261;
            for (int t = 0; t < 120 && run.phase == MissionPhase.Active; t++)
            {
                MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true);
                MissionSimulation.Step(run, MissionReplayRules.FixedDelta, 0, 0, false, false, true);
                unchecked { trace = (trace ^ (uint)MissionReplayRules.Checksum(run)) * 16777619; }
            }
            if (run.phase == MissionPhase.Active) { MissionReplayRules.RecordRetreat(save, run, true); MissionSimulation.Retreat(run, true); }
            var record = MissionReplayRules.Complete(save, run);
            var playback = MissionReplayRules.CreatePlayback(record, out MissionReplayPlaybackCursor cursor, out string error);
            Check(playback != null, "Replay missing: " + error);
            int guard = 0; while (MissionReplayRules.StepPlayback(playback, cursor) && guard++ < 250) { }
            int finalHash = MissionReplayRules.Checksum(run), replayHash = MissionReplayRules.Checksum(playback);
            if (!cursor.finished || !cursor.checksumMatches || finalHash != replayHash)
            {
                File.WriteAllText(Folder + "/replay-diagnostic-live.json", JsonUtility.ToJson(run, true));
                File.WriteAllText(Folder + "/replay-diagnostic-playback.json", JsonUtility.ToJson(playback, true));
                throw new InvalidOperationException("Replay diverged on floor " + floor + ", feat rules " + version);
            }
            Check(true, "Permanent/historical replay matches");
            golden.cases.Add(new GoldenCase { floor = floor, version = version, traceHash = unchecked((int)trace), finalHash = finalHash, replayHash = replayHash });
        }
        return golden;
    }

    static void CompareGolden(Golden actual)
    {
        string path = Folder + "/permanent-feats-golden-final.json";
        Check(File.Exists(path), "Reviewed permanent-title golden missing");
        var expected = JsonUtility.FromJson<Golden>(File.ReadAllText(path));
        Check(JsonUtility.ToJson(expected) == JsonUtility.ToJson(actual), "Permanent-title golden changed");
        Check(actual.cases[0].traceHash != actual.cases[1].traceHash, "New golden does not exercise the changed rules");
    }
}
