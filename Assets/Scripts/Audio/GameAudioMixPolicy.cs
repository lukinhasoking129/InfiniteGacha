using UnityEngine;

public enum GameAudioRole { Auto, Contact, Movement, Resonance, Critical, Footstep, Essential, Voice, Interface, Discharge }

/// Read-only mix policy. These values shape provisional sounds, never combat timings or damage.
public static class GameAudioMixPolicy
{
    public static GameAudioRole Role(GameAudioCue cue, GameAudioRole requested)
    {
        if (requested != GameAudioRole.Auto) return requested;
        if(cue.group==GameAudioGroup.UI)return GameAudioRole.Interface;
        if (cue.id.StartsWith("mission.") ||
            cue.id == "combat.death" || cue.id == "combat.near-death" || cue.id == "skill.awakened" ||
            cue.id == "divine.blessing" || cue.id.StartsWith("tutorial.")) return GameAudioRole.Essential;
        if (cue.group == GameAudioGroup.Voice) return GameAudioRole.Voice;
        if (cue.id.StartsWith("step.")) return GameAudioRole.Footstep;
        if (cue.id.StartsWith("impact.")) return GameAudioRole.Resonance;
        return GameAudioRole.Contact;
    }
    public static bool Essential(GameAudioRole role) => role == GameAudioRole.Essential || role == GameAudioRole.Voice;
    public static bool DuringPause(GameAudioRole role)=>Essential(role)||role==GameAudioRole.Interface;
    public static int Priority(GameAudioCue cue, GameAudioRole role) => Essential(role) ? Mathf.Min(48, cue.priority) :
        role == GameAudioRole.Critical ? 72 : role==GameAudioRole.Interface?96: role == GameAudioRole.Footstep ? 230 :
        role == GameAudioRole.Movement ? 210 : role == GameAudioRole.Resonance ? 190 : cue.priority;
    public static int Reserve(int limit) => limit < 4 ? 0 : limit >= 12 ? 2 : 1;
    public static int Cap(GameAudioRole role, int limit)
    {
        bool mobile = limit <= 12;
        return role==GameAudioRole.Interface?2:role == GameAudioRole.Footstep || role == GameAudioRole.Movement ? (mobile ? 2 : 4) :
            role == GameAudioRole.Resonance ? (mobile ? 1 : 3) : role == GameAudioRole.Contact ? (mobile ? 6 : 12) : limit;
    }
    public static float Duration(GameAudioRole role) => role == GameAudioRole.Movement ? .10f :
        role == GameAudioRole.Resonance ? .18f : role == GameAudioRole.Critical ? .15f :
        role == GameAudioRole.Footstep ? .10f : 0;
    public static float Gain(GameAudioRole role) => role == GameAudioRole.Movement ? .20f :
        role == GameAudioRole.Resonance ? .20f : role == GameAudioRole.Critical ? .75f :
        role == GameAudioRole.Footstep ? .42f : 1;
    public static float WeaponPitch(HeroWeapon weapon)
    {
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Dagger: return 1.12f;
            case WeaponFamily.Impact: return .78f;
            case WeaponFamily.Polearm: return .92f;
            case WeaponFamily.Axe: return .85f;
            case WeaponFamily.Crossbow: return 1.05f;
            case WeaponFamily.Firearm: return .92f;
            case WeaponFamily.Staff: return .88f;
            default: return 1;
        }
    }
    public static float ContactDuration(HeroWeapon weapon)
    {
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Dagger: return .11f;
            case WeaponFamily.Impact: return .22f;
            case WeaponFamily.Firearm: return .15f;
            case WeaponFamily.Staff: return .24f;
            default: return .16f;
        }
    }
    // Biome is only a fallback surface, not a measured foot contact. No human steps on slimes/insects/mounts.
    public static bool BipedSteps(CombatUnit unit)
    {
        if (unit.mounted) return false;
        if (!unit.enemy) return true;
        switch (unit.enemyArchetype)
        {
            case WorldEnemyArchetype.Goblins: case WorldEnemyArchetype.Bandits:
            case WorldEnemyArchetype.Undead: case WorldEnemyArchetype.Kobolds:
            case WorldEnemyArchetype.Orcs: case WorldEnemyArchetype.Cultists: return true;
            default: return false;
        }
    }
}
