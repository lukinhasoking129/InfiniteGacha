using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class V078DomainChecks
{
    static void Weapons()
    {
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
        {
            if (weapon == HeroWeapon.None) continue;
            for (int seed = 0; seed < 8; seed++)
            {
                var h = V078TrainingAudit.Hero("weapon-" + (int)weapon, seed * 7919 + 78);
                h.weapon = weapon; h.offHandWeapon = HeroWeapon.None; h.weaponPractice.Clear();
                h.abilities.Clear(); h.skills.Clear(); h.primarySkillName = null;
                for (int session = 1; session <= 12; session++)
                {
                    h.trainingSessions = session;
                    HeroDevelopmentRules.ApplyTraining(h, TrainingFocus.WeaponUse, 10, seed * 3571 + session);
                    Check(h.weaponPractice.All(p => p.weapon == EquipmentTaxonomyRules.MasteryRepresentative(weapon)), "Other weapon family learned " + weapon);
                    foreach (var skill in h.abilities)
                        Check(TrainingEffectRules.CanRefine(h, TrainingFocus.WeaponUse, skill), "Incoherent proficiency for " + weapon + "/" + skill.displayName);
                }
                Check(h.weaponPractice.Count == 1 && h.weaponPractice[0].practice == 144, "Practice missing for " + weapon);
                Check(h.abilities.Count > 0, "No proficiency from repeated equipped-weapon practice " + weapon);
                WeaponFamily family = EquipmentTaxonomyRules.Family(weapon);
                string expected = family == WeaponFamily.Sword ? "Proficiência com espada básica" :
                    family == WeaponFamily.Dagger ? "Proficiência com adaga básica" :
                    family == WeaponFamily.Axe ? "Proficiência com machado básica" :
                    family == WeaponFamily.Polearm ? "Proficiência com lança básica" :
                    family == WeaponFamily.Impact ? "Proficiência com armas de impacto básica" :
                    family == WeaponFamily.Staff ? "Proficiência com cajado básica" :
                    family == WeaponFamily.Shield ? "Proficiência com escudo básica" :
                    family == WeaponFamily.Firearm ? "Proficiência com armas de fogo básica" :
                    family == WeaponFamily.Thrown ? "Proficiência com armas de arremesso básica" : "Proficiência com armas de disparo básica";
                Check(h.abilities.Count == 1 && h.abilities[0].displayName == expected, "Wrong developed skill for " + weapon);
                int[] expectedBias = family == WeaponFamily.Staff ? new[] { 0, 40, 0, 12 } :
                    family == WeaponFamily.Shield ? new[] { 40, 0, 40, 0 } :
                    family == WeaponFamily.Bow || family == WeaponFamily.Crossbow || family == WeaponFamily.Dagger ||
                    family == WeaponFamily.Firearm || family == WeaponFamily.Thrown ? new[] { 36, 0, 0, 40 } : new[] { 40, 0, 0, 36 };
                Check(new[] { h.growthBiasStrength, h.growthBiasIntelligence, h.growthBiasResistance, h.growthBiasAgility }.SequenceEqual(expectedBias), "Wrong weapon attribute preparation " + weapon);
            }
        }
        var none = V078TrainingAudit.Pair(783, TrainingFocus.WeaponUse, true);
        none.heroes[0].weapon = none.heroes[0].offHandWeapon = HeroWeapon.None;
        int cost = none.trainingSupplies;
        Check(!NexusTrainingRules.TrainAssigned(none, none.heroes[0].instanceId, out string message) &&
            none.trainingSupplies == cost && message.Contains("Equipe"), "Unarmed session spent resources or borrowed mission sword");
        Check(!NexusTrainingRules.CanTrainAssigned(none, none.heroes[0], out _), "Roster enables unequipped weapon practice");
        Check(!CampaignRules.Train(none, none.heroes[0].instanceId, TrainingFocus.WeaponUse, out _) && none.trainingSupplies == cost, "Legacy entry borrows sword/charges supply");
        none.heroes[0].weapon = HeroWeapon.Bow;
        var sword = new HeroSkillInstance { displayName = "Proficiência com espada básica" };
        Check(!TrainingEffectRules.CanRefine(none.heroes[0], TrainingFocus.WeaponUse, sword), "Bow refines sword");
        none.heroes[0].weapon = HeroWeapon.Katana;
        Check(TrainingEffectRules.CanRefine(none.heroes[0], TrainingFocus.WeaponUse, sword), "Katana does not share sword mastery");
        var magic = new HeroSkillInstance { displayName = "Proficiência com cajado básica" };
        Check(!TrainingEffectRules.CanRefine(none.heroes[0], TrainingFocus.WeaponUse, magic), "Sword refines staff");
        none.heroes[0].weapon = HeroWeapon.Staff;
        Check(TrainingEffectRules.CanRefine(none.heroes[0], TrainingFocus.WeaponUse, magic), "Staff proficiency rejected");
        var pair = V078TrainingAudit.Pair(784, TrainingFocus.WeaponUse, true);
        pair.heroes[0].weapon = pair.heroes[1].weapon = HeroWeapon.Sword;
        pair.heroes[0].offHandWeapon = pair.heroes[1].offHandWeapon = HeroWeapon.Dagger;
        Check(NexusTrainingRules.TrainAssigned(pair, pair.heroes[0].instanceId, out _) &&
            pair.heroes.All(h => h.weaponPractice.Any(p => p.weapon == HeroWeapon.Dagger)), "Equipped offhand ignored");
        var combined = new HeroSkillInstance { displayName = "Passos", assimilatedAbilityNames =
            new System.Collections.Generic.List<string> { "Mobilidade básica", "Proficiência com adaga básica" } };
        Check(!TrainingEffectRules.CanRefine(pair.heroes[0], TrainingFocus.Agility, combined), "Hidden ancestry advanced by mobility");
        foreach (var discipline in new[] { (HeroWeapon.Pistol, "Proficiência com armas de fogo básica", "Mira controlada"),
            (HeroWeapon.Chakram, "Proficiência com armas de arremesso básica", "Arremesso de precisão") })
        {
            var h = V078TrainingAudit.Hero("fusion-family", 790);
            h.weapon = discipline.Item1; h.offHandWeapon = HeroWeapon.None; h.compositionVersion = 1;
            h.abilities.Clear(); h.skills.Clear(); h.primarySkillName = null;
            HeroSkillRules.AddDevelopedAbility(h, discipline.Item2, "Técnica", "Aprendiz arcano", "Auditoria");
            HeroSkillRules.AddDevelopedAbility(h, discipline.Item3, "Técnica", "Aprendiz arcano", "Auditoria");
            Check(TrainingEffectRules.TryCombine(h, TrainingFocus.WeaponUse, out _) && h.abilities.Count == 1, "Compatible weapon fusion blocked");
            var result = h.abilities[0];
            Check(!result.displayName.Contains("compose74.") && !result.composition.tags.Contains("arcane"), "Fusion label missing or profession leaked into discipline");
            Check(TrainingEffectRules.CanRefine(h, TrainingFocus.WeaponUse, result), "Own weapon fusion cannot be refined");
            Check(ComposedSkillRules.Requirements(result.composition, discipline.Item1, HeroWeapon.None) &&
                !ComposedSkillRules.Requirements(result.composition, HeroWeapon.Sword, HeroWeapon.None), "Composed weapon effects apply to unrelated equipment");
        }
        var elemental = new HeroSkillInstance { displayName = "Passos", assimilatedAbilityNames =
            new System.Collections.Generic.List<string> { "Manto de Fogo", "Proficiência com armas de fogo básica" } };
        Check(TrainingEffectRules.DisciplineTags(elemental).Contains("fire"), "Firearm alias erased another parent's fire discipline");
    }

    static void PhysicalAndSave()
    {
        var s = V078TrainingAudit.Pair(785, TrainingFocus.Attack, true);
        NexusTrainingRules.Unassign(s, s.heroes[1].instanceId, out _);
        var h = s.heroes[0]; string skills = JsonUtility.ToJson(new SkillBox { skills = h.abilities });
        long now = new DateTime(2026, 10, 4, 12, 0, 0, DateTimeKind.Utc).Ticks;
        Check(TrainingFacilityRules.StartPhysical(s, h, now, out _), "Physical start failed");
        var saved = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s)); saved.Upgrade();
        saved.activeMission = null;
        int xp = saved.heroes[0].experience;
        Check(!TrainingFacilityRules.CompletePhysical(saved, now + TimeSpan.TicksPerSecond * 119, out _), "Physical effect early");
        Check(TrainingFacilityRules.CompletePhysical(saved, now + TimeSpan.TicksPerSecond * 120, out _), "Existing saved job lost");
        Check(saved.heroes[0].experience == xp && skills == JsonUtility.ToJson(new SkillBox { skills = saved.heroes[0].abilities }), "Physical job refines unrelated skills");
        Check(GameSaveData.LatestVersion == 46, "Unnecessary schema migration");
        var legacy = V078TrainingAudit.Pair(786, TrainingFocus.Agility, false);
        legacy.heroes[0].weaponPractice.Add(new HeroWeaponPractice { weapon = HeroWeapon.Sword, practice = 49 });
        string old = JsonUtility.ToJson(legacy); var restored = JsonUtility.FromJson<GameSaveData>(old); restored.Upgrade();
        Check(restored.heroes[0].weaponPractice.Exists(p => p.practice == 49), "Previously earned practice removed");
        Check(restored.heroes[0].abilities.Count == legacy.heroes[0].abilities.Count && restored.gold == legacy.gold &&
            restored.gems == legacy.gems && restored.randomState == legacy.randomState, "Migration lost progress");
        int intelligence = h.intelligence;
        for (int i = 0; i < 6; i++) HeroDevelopmentRules.PreparePhysical(h, 3);
        Check(h.intelligence == intelligence - 1, "Excessive physical drawback changed");
        var field = V078TrainingAudit.Hero("field", 787); field.weapon = field.offHandWeapon = HeroWeapon.None; field.weaponPractice.Clear();
        HeroDevelopmentRules.RecordMissionUse(field, HeroWeapon.Sword, HeroWeapon.None, 30, 787);
        Check(field.weaponPractice.Any(p => p.weapon == HeroWeapon.Sword && p.missionActions > 0), "Mission weapon practice changed");
        var solo = V078TrainingAudit.Pair(788, TrainingFocus.Agility, true);
        NexusTrainingRules.Unassign(solo, solo.heroes[1].instanceId, out _);
        var movement = solo.heroes[0].abilities.Find(a => a.displayName == "Mobilidade básica"); movement.level = 4;
        for (int i = 0; i < 16; i++) { solo.heroes[0].fatigue = 0; NexusTrainingRules.TrainAssigned(solo, solo.heroes[0].instanceId, out _); }
        Check(movement.level == 4, "Solo bypasses level-4 cooperative requirement");
        var uneven = V078TrainingAudit.Pair(789, TrainingFocus.Agility, true);
        uneven.heroes[0].level = 90; uneven.heroes[1].level = 1;
        movement = uneven.heroes[0].abilities.Find(a => a.displayName == "Mobilidade básica");
        for (int i = 0; i < 16; i++) { foreach (var person in uneven.heroes) person.fatigue = 0; NexusTrainingRules.TrainAssigned(uneven, uneven.heroes[0].instanceId, out _); }
        Check(movement.level == 2, "Inferior partner advances stronger trainee");
        foreach (string key in new[] { "training78.equipFirst", "training78.noCompatible" })
            Check(GameText.HasKey(key, "pt-BR") && GameText.HasKey(key, "en"), "Missing localized training feedback");
    }
    [Serializable] sealed class SkillBox { public System.Collections.Generic.List<HeroSkillInstance> skills; }
    static void ContentEdges()
    {
        foreach (string kind in new[] { "duplicate", "orphanTag", "orphanFamily", "missingFocus" })
        {
            var d = JsonUtility.FromJson<TrainingEffectDocument>(JsonUtility.ToJson(TrainingEffectRules.Data));
            if (kind == "duplicate") d.focuses[1].focus = d.focuses[0].focus;
            if (kind == "orphanTag") d.focuses[1].allowedTags[0] = "missing-tag";
            if (kind == "orphanFamily") d.weaponTags[0].families[0] = 999;
            if (kind == "missingFocus") d.focuses = d.focuses.Take(3).ToArray();
            bool rejected = false; try { V078TrainingContentGate.Validate(d); } catch (InvalidOperationException) { rejected = true; }
            Check(rejected, "Invalid curriculum accepted " + kind);
        }
    }
}
