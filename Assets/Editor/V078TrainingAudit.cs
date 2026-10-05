using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Same deterministic probes before/after the training fix; no player save access.</summary>
public static class V078TrainingAudit
{
    public static HeroInstance Hero(string id, int seed)
    {
        var h = V060DomainChecks.Reference(id);
        h.visualSeed = seed; h.starGrade = 3; h.level = 21;
        h.weapon = HeroWeapon.Sword; h.offHandWeapon = HeroWeapon.Shield;
        h.abilities.Clear(); h.skills.Clear(); h.primarySkillName = null;
        h.skillGenerationVersion = HeroSkillRules.CurrentVersion;
        foreach (string name in new[] { "Proficiência com espada básica", "Mobilidade básica",
            "Guarda de equipe básica", "Compostura", "Proficiência com cajado básica", "Proficiência com armas de impacto básica" })
        {
            HeroSkillRules.AddDevelopedAbility(h, name, "Técnica", "Auditoria", "Auditoria");
            h.abilities.Find(s => s.displayName == name).level = 2;
        }
        HeroSkillRules.Ensure(h);
        return h;
    }

    public static GameSaveData Pair(int seed, TrainingFocus focus, bool modern)
    {
        var s = V060DomainChecks.Fixture(2);
        s.worldSeed = seed; s.nexusTrainingFocus = focus; s.trainingSupplies = 100;
        NexusBaseRules.FindFirst(s, NexusBuildingType.TrainingGround).level = 10;
        s.nexusTrainingHeroIds.Clear(); s.nexusTrainingHeroId = null;
        s.heroes.Clear();
        for (int i = 0; i < 2; i++)
        {
            var h = Hero("probe-" + i, seed + i * 7919);
            s.heroes.Add(h); s.nexusTrainingHeroIds.Add(h.instanceId);
        }
        s.nexusTrainingHeroId = s.heroes[0].instanceId;
        if (!modern) s.progressionRulesVersion = 0;
        return s;
    }

    public static void RunBaselineBatch() => Run("before");
    public static void RunAfterBatch() => Run("after");
    static void Run(string stage)
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            Directory.CreateDirectory("Docs/0.78.0");
            var report = new List<string> { "stage,focus,cohort,sessions,heroes,weaponPracticeHeroes,weaponSkillsAdvanced,mentalSkillsAdvanced,mobilitySkillsAdvanced,guardSkillsAdvanced,fusions" };
            foreach (TrainingFocus focus in Enum.GetValues(typeof(TrainingFocus)))
            foreach (bool modern in new[] { false, true })
            {
                int weapons = 0, refinedWeapons = 0, mental = 0, mobility = 0, guard = 0, fusions = 0, completed = 0;
                for (int seed = 0; seed < 256; seed++)
                {
                    var s = Pair(seed * 3571 + 78, focus, modern);
                    if (modern && focus == TrainingFocus.Attack)
                    {
                        NexusTrainingRules.Unassign(s, s.heroes[1].instanceId, out _);
                        long start = new DateTime(2026, 10, 4, 12, 0, 0, DateTimeKind.Utc).Ticks;
                        if (!TrainingFacilityRules.StartPhysical(s, s.heroes[0], start, out _) ||
                            !TrainingFacilityRules.CompletePhysical(s, start + TimeSpan.TicksPerSecond * 120, out _))
                            throw new InvalidOperationException("Physical probe failed");
                    }
                    else if (!NexusTrainingRules.TrainAssigned(s, s.heroes[0].instanceId, out string error))
                        throw new InvalidOperationException(error);
                    completed++;
                    foreach (var h in s.heroes)
                    {
                        if (h.weaponPractice.Any(p => p.practice > 0)) weapons++;
                        foreach (var skill in h.abilities)
                        {
                            if (skill.fusionDepth > 0) fusions++;
                            if (skill.level <= 2) continue;
                            if (skill.displayName.StartsWith("Proficiência")) refinedWeapons++;
                            if (skill.displayName == "Compostura") mental++;
                            if (skill.displayName == "Mobilidade básica") mobility++;
                            if (skill.displayName == "Guarda de equipe básica") guard++;
                        }
                    }
                }
                report.Add(string.Join(",", stage, focus, modern ? "current" : "legacy", completed, 512, weapons, refinedWeapons, mental, mobility, guard, fusions));
            }
            string path = "Docs/0.78.0/training-" + stage + "-pair.csv";
            if (stage == "before" && File.Exists(path)) throw new InvalidOperationException("Baseline is immutable");
            File.WriteAllLines(path, report);
            Debug.Log("V078_TRAINING_AUDIT_PASS " + stage); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
