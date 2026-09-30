using System;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V062ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 620;
    public void OnPreprocessBuild(BuildReport report) => Validate();

    public static void Validate()
    {
        var asset = Resources.Load<TextAsset>("Content/v1/feats");
        if (asset == null) throw new BuildFailedException("Catálogo de feitos ausente.");
        var data = JsonUtility.FromJson<FeatCatalogDocument>(asset.text);
        if (data == null || data.schemaVersion != 1 || data.feats?.Length < 30 || data.awakenings?.Length < 15)
            throw new BuildFailedException("Catálogo de feitos incompleto ou com esquema incorreto.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (FeatDefinition feat in data.feats)
        {
            if (feat == null || string.IsNullOrWhiteSpace(feat.id) || !ids.Add(feat.id) ||
                string.IsNullOrWhiteSpace(feat.name) || string.IsNullOrWhiteSpace(feat.eventKey) ||
                feat.target <= 0 || feat.value <= 0 || feat.value > 100 || feat.permanentValue < 0 || feat.permanentValue > 100 ||
                feat.scope != "hero" && feat.scope != "account" ||
                !string.IsNullOrEmpty(feat.condition) && feat.condition != "mounted" ||
                feat.condition == "mounted" && feat.effect != "speed" ||
                !EffectValid(feat.effect) || !EventKeyValid(feat.eventKey) ||
                (feat.effect == "attackCategory" || feat.effect == "guardCategory") && !CategoryValid(feat.category))
                throw new BuildFailedException("Feito inválido ou repetido: " + feat?.id);
        }
        foreach (AwakeningDefinition skill in data.awakenings)
        {
            if (skill == null || string.IsNullOrWhiteSpace(skill.id) || !ids.Add(skill.id) ||
                string.IsNullOrWhiteSpace(skill.name) || string.IsNullOrWhiteSpace(skill.description) ||
                string.IsNullOrWhiteSpace(skill.trigger) || !EffectValid(skill.effect) || skill.value <= 0 ||
                skill.chance < 1 || skill.chance > 1000 || skill.rarity != "common" && skill.rarity != "uncommon" &&
                skill.rarity != "rare" && skill.rarity != "legendary" ||
                !string.IsNullOrEmpty(skill.weaponFamily) && !EnumValue<WeaponFamily>(skill.weaponFamily) ||
                (skill.effect == "attackCategory" || skill.effect == "guardCategory") && !CategoryValid(skill.category) ||
                !skill.trigger.StartsWith("feat:", StringComparison.Ordinal) && !EventKeyValid(skill.trigger) ||
                skill.trigger.StartsWith("feat:", StringComparison.Ordinal) &&
                !ids.Contains(skill.trigger.Substring(5)))
                throw new BuildFailedException("Despertar inválido ou repetido: " + skill?.id);
        }
    }

    static bool EffectValid(string effect) => effect == "attack" || effect == "defense" || effect == "focus" ||
        effect == "speed" || effect == "morale" || effect == "maxEnergy" || effect == "social" ||
        effect == "attackCategory" || effect == "guardCategory";

    static bool CategoryValid(string category) => category == "Draconid" || EnumValue<WorldEnemyArchetype>(category);
    static bool EnumValue<T>(string value) where T : struct
    { return Enum.TryParse(value, out T parsed) && Enum.IsDefined(typeof(T), parsed); }

    static bool EventKeyValid(string key)
    {
        if (key.StartsWith("kill:", StringComparison.Ordinal)) return CategoryValid(key.Substring(5));
        if (key.StartsWith("mission:", StringComparison.Ordinal)) return EnumValue<MissionObjectiveType>(key.Substring(8));
        return key == "situation:nearDeath" || key == "situation:bleeding" ||
            key == "situation:critical" || key == "situation:mounted" ||
            key == "account:firstClear" || key == "account:floorClear";
    }
}
