using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class V078DomainChecks
{
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            V078TrainingContentGate.Validate(TrainingEffectRules.Data);
            Mapping(); GroupBatches(); Weapons(); PhysicalAndSave(); ContentEdges();
            Directory.CreateDirectory("Docs/0.78.0");
            File.WriteAllText("Docs/0.78.0/domain-result.txt", "PASS " + checks + "\nAll four focuses, old/new cohorts, legacy/composed skills, weapon taxonomy, save and deterministic batches.");
            Debug.Log("V078_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static void Mapping()
    {
        Check(Enum.GetValues(typeof(TrainingFocus)).Length == 4, "Training inventory changed unexpectedly");
        foreach (TrainingFocus focus in Enum.GetValues(typeof(TrainingFocus)))
        {
            var h = V078TrainingAudit.Hero("mapping", 780);
            h.growthBiasStrength = h.growthBiasIntelligence = h.growthBiasResistance = h.growthBiasAgility = 0;
            h.weaponPractice.Clear();
            int xp = h.experience, strength = h.strength, intelligence = h.intelligence, resistance = h.resistance, agility = h.agility;
            HeroDevelopmentRules.ApplyTraining(h, focus, 3, 780);
            Check(h.experience == xp && h.strength == strength && h.intelligence == intelligence && h.resistance == resistance && h.agility == agility,
                "Immediate XP/stats granted by " + focus);
            int[] expected = focus == TrainingFocus.Attack ? new[] { 5, 0, 1, 0 } :
                focus == TrainingFocus.Agility ? new[] { 0, 0, 1, 5 } : new[] { 1, 0, 5, 0 };
            Check(new[] { h.growthBiasStrength, h.growthBiasIntelligence, h.growthBiasResistance, h.growthBiasAgility }.SequenceEqual(expected), "Wrong attribute preparation " + focus);
            var practices = h.weaponPractice.Where(p => p.practice > 0).Select(p => p.weapon).ToArray();
            Check(focus == TrainingFocus.WeaponUse ? practices.Contains(HeroWeapon.Sword) && practices.Contains(HeroWeapon.Shield) && practices.Length == 2 :
                focus == TrainingFocus.Defense ? practices.SequenceEqual(new[] { HeroWeapon.Shield }) : practices.Length == 0, "Unrelated practice " + focus);
        }
        var hero = V078TrainingAudit.Hero("curriculum", 781);
        var misleading = new HeroSkillInstance { displayName = "Proficiência com espada básica", description = "mobilidade, esquiva, guarda, sanidade",
            lineage = "Aprendiz de mago", category = "Mobilidade" };
        Check(!TrainingEffectRules.CanRefine(hero, TrainingFocus.Agility, misleading), "Description/category disguises weapon as mobility");
        foreach (string name in new[] { "Esquiva básica", "Acrobacia básica", "Passos silenciosos", "Reflexos ágeis", "Movimentação furtiva" })
            Check(TrainingEffectRules.CanRefine(hero, TrainingFocus.Agility, new HeroSkillInstance { displayName = name }), "Mobility discipline rejected " + name);
        foreach (string name in new[] { "Compostura", "Berserk", "Instinto de caça básico", "Coleta criteriosa básica", "Fundamentos arcanos" })
            foreach (TrainingFocus focus in Enum.GetValues(typeof(TrainingFocus)))
                Check(!TrainingEffectRules.CanRefine(hero, focus, new HeroSkillInstance { displayName = name }), "Unrelated discipline accepted " + focus + "/" + name);
        var mixed = new HeroSkillInstance { displayName = "Mobilidade", composition = new ComposedSkillEffect { version = 1, tags = new[] { "mobility", "sword" } } };
        Check(!TrainingEffectRules.CanRefine(hero, TrainingFocus.Agility, mixed) && TrainingEffectRules.CanRefine(hero, TrainingFocus.WeaponUse, mixed), "Mixed skill ignores weapon curriculum");
        mixed.composition.tags = new[] { "mobility", "sanity" };
        Check(!TrainingEffectRules.CanRefine(hero, TrainingFocus.Agility, mixed), "Mixed mental skill advanced by running");
        mixed.composition.tags = new[] { "mobility" }; mixed.resourceType = SkillResourceType.Mana;
        Check(!TrainingEffectRules.CanRefine(hero, TrainingFocus.Agility, mixed), "Movement spell learned as physical mobility");
        Check(!TrainingEffectRules.CanRefine(hero, TrainingFocus.WeaponUse, new HeroSkillInstance { displayName = "Disciplina desconhecida" }), "Unknown skill accepted by default");
    }

    static bool Expected(HeroSkillInstance skill, TrainingFocus focus)
    {
        var names = focus == TrainingFocus.Agility ? new[] { "Mobilidade básica" } :
            focus == TrainingFocus.Defense ? new[] { "Guarda de equipe básica", "Proficiência com escudo básica" } :
            focus == TrainingFocus.WeaponUse ? new[] { "Proficiência com espada básica", "Proficiência com escudo básica" } : new string[0];
        if (names.Contains(skill.displayName)) return true;
        return skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Count > 0 &&
            skill.assimilatedAbilityNames.All(n => names.Contains(n));
    }
    static void GroupBatches()
    {
        var report = new List<string> { "focus,cohort,composition,sessions,refinements,fusions,violations" };
        foreach (TrainingFocus focus in Enum.GetValues(typeof(TrainingFocus)))
        foreach (bool modern in new[] { false, true })
        foreach (bool composed in new[] { false, true })
        {
            int refined = 0, fused = 0;
            for (int seed = 0; seed < 32; seed++)
            {
                var s = V078TrainingAudit.Pair(78000 + seed * 7919, focus, modern);
                foreach (var h in s.heroes) h.compositionVersion = composed ? 1 : 0;
                if (modern && focus == TrainingFocus.Attack) NexusTrainingRules.Unassign(s, s.heroes[1].instanceId, out _);
                for (int session = 0; session < 3; session++)
                {
                    foreach (var h in s.heroes) h.fatigue = 0;
                    var before = s.heroes.ToDictionary(h => h.instanceId, h => h.abilities.ToDictionary(a => a.skillId, a => JsonUtility.ToJson(a)));
                    int supplies = s.trainingSupplies, rng = s.randomState;
                    var clone = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));
                    // JsonUtility creates an empty inline MissionRun for a null
                    // field; this fixture is explicitly outside any mission.
                    clone.activeMission = null;
                    long now = new DateTime(2026, 10, 4, 12, session, 0, DateTimeKind.Utc).Ticks;
                    if (modern && focus == TrainingFocus.Attack)
                    {
                        Check(TrainingFacilityRules.StartPhysical(s, s.heroes[0], now, out _) && TrainingFacilityRules.StartPhysical(clone, clone.heroes[0], now, out _), "Physical start");
                        Check(TrainingFacilityRules.CompletePhysical(s, now + TimeSpan.TicksPerSecond * 120, out _) &&
                            TrainingFacilityRules.CompletePhysical(clone, now + TimeSpan.TicksPerSecond * 120, out _), "Physical finish");
                    }
                    else
                    {
                        Check(NexusTrainingRules.TrainAssigned(s, s.heroes[0].instanceId, out string message), "Batch session " + message);
                        Check(NexusTrainingRules.TrainAssigned(clone, clone.heroes[0].instanceId, out string cloneMessage),
                            "Deterministic clone session " + focus + "/" + modern + "/" + composed + "/" + seed + "/" + session + ": " + cloneMessage);
                    }
                    Check(s.randomState == rng && s.trainingSupplies == supplies - (modern && focus == TrainingFocus.Attack ? 1 : 2), "RNG/cost changed " + focus);
                    Check(Canonical(s) == Canonical(clone), "Training differs after reload " + focus);
                    foreach (var h in s.heroes)
                    {
                        foreach (var original in before[h.instanceId])
                        {
                            var old = JsonUtility.FromJson<HeroSkillInstance>(original.Value);
                            if (Expected(old, focus)) continue;
                            var after = h.abilities.Find(a => a.skillId == original.Key);
                            Check(after != null && JsonUtility.ToJson(after) == original.Value, "Unrelated skill changed/assimilated " + focus + "/" + old.displayName);
                        }
                        foreach (var a in h.abilities)
                        {
                            bool exists = before[h.instanceId].TryGetValue(a.skillId, out string old);
                            if (exists && JsonUtility.FromJson<HeroSkillInstance>(old).level == a.level) continue;
                            Check(Expected(a, focus), "Incoherent skill generated/refined " + focus + "/" + a.displayName);
                            if (exists) refined++; else fused++;
                        }
                        Check(h.experience == 0, "Training awarded XP");
                        if (focus == TrainingFocus.Agility || focus == TrainingFocus.Attack) Check(h.weaponPractice.Count == 0, "Physical/mobility practiced a weapon");
                        if (focus == TrainingFocus.Defense) Check(h.weaponPractice.All(p => p.weapon == HeroWeapon.Shield), "Guard practiced non-shield weapon");
                    }
                }
            }
            if (focus != TrainingFocus.Attack) Check(refined > 0 || fused > 0, "Curriculum blocks all legitimate refinement " + focus);
            report.Add(string.Join(",", focus, modern ? "current" : "legacy", composed, 96, refined, fused, 0));
        }
        File.WriteAllLines("Docs/0.78.0/training-batch.csv", report);
    }
    static string Canonical(GameSaveData s) => JsonUtility.ToJson(JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s)));
}
