using System;
using UnityEngine;

/// All random generation is seed-local. Presentation does not participate.
public static class TowerChallengeRules
{
    public static bool Enabled(GameSaveData save) => save?.towerChallenges != null && save.towerChallenges.rulesVersion >= 1;
    public static bool HasEncounter(MissionRun run) => run?.encounter != null && run.encounter.version > 0;
    public static bool IsFloor20(MissionRun run) => HasEncounter(run) && run.encounter.floor20;
    public static bool IsDeployed(MissionRun run, CombatUnit unit)
    {
        if (!IsFloor20(run) || unit == null || unit.enemy) return true;
        int index = run.heroes.IndexOf(unit);
        foreach (var team in run.encounter.teams)
            if (index >= team.firstHero && index < team.firstHero + team.count) return team.deployed;
        return false;
    }
    public static void Upgrade(GameSaveData save)
    {
        if (save == null) return;
        if (save.towerChallenges == null || save.saveVersion < 43 && save.towerChallenges.rulesVersion <= 0) save.towerChallenges = new TowerChallengeSave
        { rulesVersion = 1, regenerationStones = save.highestTowerFloor >= 5 ? Math.Max(1, save.highestTowerFloor / 10) : 0 };
        var state = save.towerChallenges;
        // JsonUtility materializes an inline null class as an empty object.
        // A not-yet-discovered boss must not become a zero-HP saved guardian.
        if (state.floor20Boss != null && (state.floor20Boss.health <= 0 || string.IsNullOrEmpty(state.floor20Boss.formId)))
            state.floor20Boss = null;
        state.regenerationStones = Math.Max(0, state.regenerationStones);
        state.regenerationStonesSpent = Math.Max(0, state.regenerationStonesSpent);
        if (state.requests == null) state.requests = new System.Collections.Generic.List<RegenerationRequest>();
        // No rewriting active runs or old floor/replay snapshots during migration.
    }
    public static UniqueBossDefinition Boss(GameSaveData save)
    {
        Upgrade(save);
        if (save.towerChallenges.floor20Boss == null)
            save.towerChallenges.floor20Boss = GenerateBoss(save.worldSeed,save.worldIdentity?.generatorVersion>=2);
        return save.towerChallenges.floor20Boss;
    }
    public static UniqueBossDefinition GenerateBoss(int worldSeed,bool compose=false)
    {
        var data = TowerChallengeContent.Data;
        int seed = unchecked(worldSeed ^ 0x2058B055);
        var random = new DeterministicRandom(seed);
        var boss=new UniqueBossDefinition
        {
            seed = seed,
            name = data.bossPrefixes[random.Range(0, data.bossPrefixes.Length)] + ", " + data.bossEpithets[random.Range(0, data.bossEpithets.Length)],
            formId = data.forms[random.Range(0, data.forms.Length)],
            skillId = data.skills[random.Range(0, data.skills.Length)],
            weaknessId = data.weaknesses[random.Range(0, data.weaknesses.Length)],
            health = random.Range(data.bossHealthMin, data.bossHealthMax + 1),
            attack = random.Range(data.bossAttackMin, data.bossAttackMax + 1), defense = data.bossDefense,
            visualSeed = random.Range(1, int.MaxValue), level = 25
        };
        if(compose)boss.name=ComposedIdentityRules.BossName(seed,boss.name.Substring(boss.name.IndexOf(", ",StringComparison.Ordinal)+2));
        return boss;
    }
    public static string AccountGrade(int floor) => GameText.Get(floor < 20 ? "tower58.grade.beginner" : "tower58.grade.intermediate");
    public static bool CanDeploy(MissionRun run, int teamIndex)
    {
        if (!IsFloor20(run) || run.phase != MissionPhase.Active || teamIndex < 1 || teamIndex >= run.encounter.teams.Count ||
            run.encounter.teams[teamIndex].deployed) return false;
        return teamIndex == 1 ? run.elapsed >= TowerChallengeContent.Data.secondTeamSeconds || BlockedHits(run) >= 15 :
            run.elapsed >= TowerChallengeContent.Data.thirdTeamSeconds || Point(run, "immunity").captured;
    }
    public static string DeploymentText(MissionRun run, int index)
    {
        if (!IsFloor20(run) || index >= run.encounter.teams.Count) return "";
        if (run.encounter.teams[index].deployed) return GameText.Get("tower58.deployed", GameText.Arg("team", index + 1));
        if (CanDeploy(run, index)) return GameText.Get("tower58.send", GameText.Arg("team", index + 1));
        float seconds = index == 1 ? TowerChallengeContent.Data.secondTeamSeconds : TowerChallengeContent.Data.thirdTeamSeconds;
        return GameText.Get("tower58.locked", GameText.Arg("team", index + 1), GameText.Arg("seconds", Math.Max(0, (int)Math.Ceiling(seconds - run.elapsed))));
    }
    public static bool Deploy(MissionRun run, int index)
    {
        if (!CanDeploy(run, index)) return false;
        EncounterTeamState team = run.encounter.teams[index]; team.deployed = true; team.deployedAt = run.elapsed;
        for (int n = 0; n < team.count; n++)
        {
            CombatUnit unit = run.heroes[team.firstHero + n];
            unit.x = index == 1 ? -15 + (n - 2) * 1.5f : 15 + (n - 2) * 1.5f;
            unit.z = -5 - n % 2 * 1.4f;
        }
        run.lastEvent = GameText.GetSource("tower58.deployed", GameText.Arg("team", index + 1));
        return true;
    }
    public static EncounterCapturePoint Point(MissionRun run, string id)
    {
        if (run?.encounter?.points == null) return null;
        foreach (var point in run.encounter.points) if (point.id == id) return point;
        return null;
    }
    public static int BlockedHits(MissionRun run) => run?.encounter == null ? 0 : run.encounter.immunities.Count == 0 ? 0 : run.encounter.immunities[0].blockedHits;
    public static bool BlessingAvailable(MissionRun run) => IsFloor20(run) && run.phase == MissionPhase.Active &&
        Point(run, "divine").captured && run.encounter.blessingRemaining <= 0 &&
        run.elapsed >= run.encounter.nextBlessingAt;
    public static bool TraceNode(MissionRun run, int node)
    {
        if (!BlessingAvailable(run) || node < 0 || node > 8) return false;
        var state = run.encounter;
        if (state.blessingPattern[state.patternIndex] != node)
        { state.patternIndex = 0; state.wrongPatterns++; return false; }
        state.patternIndex++;
        if (state.patternIndex == state.blessingPattern.Count)
        {
            state.patternIndex = 0; state.blessingsUsed++;
            state.blessingRemaining = TowerChallengeContent.Data.blessingSeconds;
            state.nextBlessingAt = run.elapsed + TowerChallengeContent.Data.blessingCooldown;
            run.lastEvent = GameText.GetSource("tower58.blessed");
            GameEventBus.Publish(new SkillCast(run.floor, run.controlledId, "divine_weapon_blessing"));
        }
        return true;
    }
    public static int Damage(MissionRun run, CombatUnit attacker, CombatUnit victim, int damage)
    {
        if (!HasEncounter(run)) return damage;
        int mask = DamageMask(run, attacker);
        foreach (var immunity in run.encounter.immunities)
        {
            if (immunity.targetId != victim.id || (immunity.damageMask & mask) == 0) continue;
            foreach (string id in immunity.requiredPointIds)
                if (Point(run, id) == null || !Point(run, id).captured)
                { immunity.blockedHits++; return 0; }
        }
        if (!attacker.enemy && run.encounter.blessingRemaining > 0)
            damage = Math.Max(1, damage * TowerChallengeContent.Data.blessingDamagePercent / 100);
        if (IsFloor20(run) && victim.id == run.encounter.bossId)
        {
            string weakness = run.encounter.boss.weaknessId;
            if (weakness == "physical" && mask == 1 || weakness == attacker.specialEffectId)
                damage = Math.Max(1, damage * 125 / 100);
        }
        return damage;
    }
    public static int DamageMask(MissionRun run, CombatUnit attacker) =>
        HasEncounter(run) && !attacker.enemy && run.encounter.blessingRemaining > 0 ? 4 :
        attacker.role == HeroRole.Arcanist || attacker.specialEffectId == "flame" || attacker.specialEffectId == "lightning" || attacker.specialEffectId == "frost" ? 2 : 1;
    public static string ImmunityCause(MissionRun run, string targetId)
    {
        if (!HasEncounter(run)) return "";
        foreach (var immunity in run.encounter.immunities)
            if (immunity.targetId == targetId)
                foreach (string id in immunity.requiredPointIds)
                    if (Point(run, id) == null || !Point(run, id).captured) return GameText.Get(immunity.causeKey);
        return "";
    }
    public static bool IsImmune(MissionRun run, string targetId, int mask)
    {
        if (!HasEncounter(run)) return false;
        foreach (var immunity in run.encounter.immunities)
            if (immunity.targetId == targetId && (immunity.damageMask & mask) != 0)
                foreach (string id in immunity.requiredPointIds)
                    if (Point(run, id) == null || !Point(run, id).captured) return true;
        return false;
    }
    public static void OnSettled(GameSaveData save, MissionRun run, bool won, bool firstClear)
    {
        if (!Enabled(save)) return;
        if (IsFloor20(run) && run.encounter.phase >= 2) save.towerChallenges.guardianIdentified = true;
        if (!won || run.isDailyDungeon || run.isDailyMission || run.isTutorial || run.isTutorialFirstFloor) return;
        if (run.isExplorationDungeon) { save.towerChallenges.regenerationStones++; return; }
        if (firstClear && Array.IndexOf(TowerChallengeContent.Data.stoneFirstClearFloors, run.floor) >= 0)
        { save.towerChallenges.regenerationStones += run.floor >= 20 ? 2 : 1; RequestReplay(save, run.floor); }
    }
    static void RequestReplay(GameSaveData save, int floor)
    {
        HeroInstance hero = save.heroes.Find(h => h != null && h.isAlive && h.missionsCompleted > 0);
        if (hero == null) return;
        save.towerChallenges.requests.Add(new RegenerationRequest { heroId = hero.instanceId, floor = floor,
            watch = hero.fatigue >= 30 || hero.trauma >= 20 || hero.stress >= 35 });
        while (save.towerChallenges.requests.Count > 20) save.towerChallenges.requests.RemoveAt(0);
    }
    public static bool NeedsStone(GameSaveData save, int floor) => Enabled(save) && floor <= save.highestTowerFloor &&
        (floor == 5 || TowerRules.IsSpecialMissionFloor(save, floor));
    public static bool CanReplay(GameSaveData save, int floor) => !NeedsStone(save, floor) || save.towerChallenges.regenerationStones > 0;
    public static bool ConsumeReplayStone(GameSaveData save, int floor)
    {
        if (!NeedsStone(save, floor)) return true;
        if (!CanReplay(save, floor)) return false;
        save.towerChallenges.regenerationStones--; save.towerChallenges.regenerationStonesSpent++;
        return true;
    }
    public static void AdmitRequestedHeroes(GameSaveData save, MissionRun run)
    {
        if (!Enabled(save) || !run.replayingFloor) return;
        foreach (var request in save.towerChallenges.requests)
            if (!request.fulfilled && !request.watch && request.floor == run.floor &&
                run.heroes.Exists(h => h.id == request.heroId)) request.fulfilled = true;
    }
    public static string LegacyReplayJson(string json)
    {
        // encounter is intentionally the final MissionRun field. JsonUtility
        // can serialize null inline classes as empty version-zero objects.
        int index = json.LastIndexOf(",\"encounter\":", StringComparison.Ordinal);
        return index < 0 ? json : json.Substring(0, index) + "}";
    }
    public static string KnownGuardian(GameSaveData save)
    {
        if (!Enabled(save) || !save.towerChallenges.guardianIdentified || save.towerChallenges.floor20Boss == null) return "";
        var boss = save.towerChallenges.floor20Boss;
        return GameText.Get("tower58.knownBoss", GameText.Arg("name", boss.name), GameText.Arg("level", boss.level),
            GameText.Arg("skill", GameText.Get("tower58.skill." + boss.skillId)),
            GameText.Arg("weakness", GameText.Get("tower58.weakness." + boss.weaknessId)));
    }
}
