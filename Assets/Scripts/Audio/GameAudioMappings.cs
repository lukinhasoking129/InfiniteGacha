public static class GameAudioMappings
{
    public static readonly string[] EventNames = { "HeroHit", "HeroDamaged", "HeroDied", "HeroNearDeath", "SkillCast", "SkillAwakened", "CriticalHit", "ObjectiveProgress", "FloorEntered", "FloorCleared", "FloorFailed", "SummonStarted", "SummonRevealed", "ItemCrafted", "BuildingUpgraded", "UiClick", "UiConfirm", "HeroFavoriteChanged", "TutorialStepCompleted", "AchievementUnlocked" };
    public static readonly string[] EventCues = { "weapon.sword", "combat.damage", "combat.death", "combat.near-death", "skill.neutral", "skill.awakened", "combat.critical", "mission.progress", "mission.enter", "mission.victory", "mission.defeat", "summon.portal", "summon.bronze", "craft.success", "building.upgrade", "ui.click", "ui.confirm", "ui.favorite", "tutorial.complete", "achievement.unlock" };
    public static string RarityCue(int rarity) => rarity <= 2 ? "summon.bronze" : rarity <= 4 ? "summon.silver" : rarity <= 6 ? "summon.gold" : "summon.diamond";
    public static string UiCue(string controlId) => controlId != null && controlId.StartsWith("Tab", System.StringComparison.Ordinal) ? "ui.tab" :
        controlId != null && controlId.IndexOf("Confirm", System.StringComparison.OrdinalIgnoreCase) >= 0 ? "ui.confirm" : "ui.click";
    public static string WeaponCue(HeroWeapon weapon)
    {
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Dagger: return "weapon.dagger"; case WeaponFamily.Axe: return "weapon.axe";
            case WeaponFamily.Polearm: return "weapon.polearm"; case WeaponFamily.Bow: return "weapon.bow";
            case WeaponFamily.Crossbow: return "weapon.crossbow"; case WeaponFamily.Impact: return "weapon.impact";
            case WeaponFamily.Staff: return "weapon.staff"; case WeaponFamily.Firearm: return "weapon.firearm";
            case WeaponFamily.Shield: return "weapon.shield"; case WeaponFamily.Thrown: return "weapon.thrown";
            case WeaponFamily.None: return "weapon.unarmed"; default: return "weapon.sword";
        }
    }
    public static string MaterialCue(HeroArmor armor)
    {
        switch (EquipmentTaxonomyRules.Family(armor))
        { case ArmorFamily.Leather: return "impact.leather"; case ArmorFamily.None: case ArmorFamily.Cloth: case ArmorFamily.Padded: return "impact.cloth"; default: return "impact.metal"; }
    }
    public static string KnownMaterialCue(HeroArmor armor)
    {
        switch (EquipmentTaxonomyRules.Family(armor))
        {
            case ArmorFamily.Cloth: case ArmorFamily.Padded: return "impact.cloth";
            case ArmorFamily.Leather: return "impact.leather";
            case ArmorFamily.Mail: case ArmorFamily.Scale: case ArmorFamily.Lamellar:
            case ArmorFamily.Brigandine: case ArmorFamily.Plate: case ArmorFamily.Samurai: return "impact.metal";
            // Unarmoured, arcane or modern is not proof of cloth/metal contact.
            default: return null;
        }
    }
    public static string ElementCue(MagicAffinity element)
    {
        switch (element)
        { case MagicAffinity.Fire: return "skill.fire"; case MagicAffinity.Water: return "skill.water";
            case MagicAffinity.Wind: return "skill.wind"; case MagicAffinity.Earth: return "skill.earth";
            case MagicAffinity.Light: case MagicAffinity.Support: return "skill.light";
            case MagicAffinity.Shadow: return "skill.shadow"; case MagicAffinity.Space: case MagicAffinity.Telekinesis: return "skill.space"; default: return "skill.neutral"; }
    }
    public static string FootstepCue(BattlefieldType surface)
    { switch (surface) { case BattlefieldType.Cavern: case BattlefieldType.Ruins: return "step.stone";
            case BattlefieldType.Swamp: return "step.mud"; case BattlefieldType.FrozenPass: return "step.snow"; default: return "step.grass"; } }
}
