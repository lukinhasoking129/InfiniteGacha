using UnityEngine;
using TMPro;

public enum CombatFxKind { Normal, Critical, Vital, Poison, Bleeding, Heal, Immune, NoDamage }
public enum CombatFxElement { Neutral, Fire, Water, Wind, Earth, Space, Support, Divine, Poison }

[CreateAssetMenu(menuName = "Infinite Gacha/Combat presentation profile")]
public sealed class CombatFxProfile : ScriptableObject
{
    public int schema = 1;
    public int pcParticles = 768, mobileParticles = 256, pcSpawnPerFrame = 96, mobileSpawnPerFrame = 32;
    public int pcNumbers = 32, mobileNumbers = 16, queueCapacity = 128;
    public int pcImpactBursts = 12, mobileImpactBursts = 6;
    public float impactStopCooldown = .55f;
    public float nearDistance = 22, farDistance = 45, numberSeconds = .85f, dramaCooldown = 3, hitStopCooldown = .12f;
    public float bladeStop = .035f, heavyStop = .06f, rangedStop = .02f, criticalShake = .095f, normalShake = .025f;
    public Material particleMaterial;
    public TMP_FontAsset numberFont;
    public Color normal = new Color(1,.96f,.82f), critical = new Color(1,.73f,.18f), vital = new Color(1,.43f,.73f);
    public Color poison = new Color(.77f,.69f,1), bleeding = new Color(1,.52f,.3f), heal = new Color(.3f,.95f,1), immune = new Color(.78f,.85f,.94f);
    public Color ColorFor(CombatFxKind kind)
    {
        switch (kind) { case CombatFxKind.Critical:return critical; case CombatFxKind.Vital:return vital;
            case CombatFxKind.Poison:return poison; case CombatFxKind.Bleeding:return bleeding;
            case CombatFxKind.Heal:return heal; case CombatFxKind.Immune:case CombatFxKind.NoDamage:return immune; default:return normal; }
    }
    public float StopFor(HeroWeapon weapon)
    {
        WeaponFamily family = EquipmentTaxonomyRules.Family(weapon);
        return family == WeaponFamily.Axe || family == WeaponFamily.Impact ? heavyStop :
            family == WeaponFamily.Bow || family == WeaponFamily.Crossbow || family == WeaponFamily.Staff ? rangedStop : bladeStop;
    }
    public static Color ElementColor(CombatFxElement tag)
    {
        switch (tag) { case CombatFxElement.Fire:return new Color(1,.37f,.12f); case CombatFxElement.Water:return new Color(.24f,.67f,1);
            case CombatFxElement.Wind:return new Color(.49f,1,.79f); case CombatFxElement.Earth:return new Color(.9f,.69f,.35f);
            case CombatFxElement.Space:return new Color(.72f,.46f,1); case CombatFxElement.Support:return new Color(.32f,1,.84f);
            case CombatFxElement.Divine:return new Color(1,.9f,.51f); case CombatFxElement.Poison:return new Color(.78f,.51f,1);
            default:return new Color(.58f,.88f,1); }
    }
}
