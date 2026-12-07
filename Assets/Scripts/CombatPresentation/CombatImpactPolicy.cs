using UnityEngine;

// Presentation taxonomy only: this does not define damage types or combat rules.
public enum CombatImpactStyle { Neutral, Cut, Pierce, Blunt, Projectile, Magic }

public readonly struct CombatImpactSpec
{
    public readonly CombatImpactStyle style;
    public readonly int sparks;
    public readonly float size, lifetime, weight;
    public CombatImpactSpec(CombatImpactStyle style,int sparks,float size,float lifetime,float weight)
    {this.style=style;this.sparks=sparks;this.size=size;this.lifetime=lifetime;this.weight=weight;}
}

/// <summary>Pure display classification. Never infers immunity, block or miss from a zero.</summary>
public static class CombatImpactPolicy
{
    public static CombatImpactSpec For(HeroWeapon weapon,bool known=true,bool unarmed=false)
    {
        if(!known)return Spec(CombatImpactStyle.Neutral);
        if(unarmed)return Spec(CombatImpactStyle.Blunt);
        switch(weapon)
        {
            case HeroWeapon.Rapier:case HeroWeapon.Spear:case HeroWeapon.ShortSpear:
            case HeroWeapon.Pike:case HeroWeapon.Trident:return Spec(CombatImpactStyle.Pierce);
        }
        switch(EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Sword:case WeaponFamily.Dagger:case WeaponFamily.Axe:return Spec(CombatImpactStyle.Cut);
            case WeaponFamily.Polearm:return Spec(CombatImpactStyle.Cut);
            case WeaponFamily.Impact:case WeaponFamily.Shield:return Spec(CombatImpactStyle.Blunt);
            case WeaponFamily.Bow:case WeaponFamily.Crossbow:case WeaponFamily.Firearm:case WeaponFamily.Thrown:return Spec(CombatImpactStyle.Projectile);
            case WeaponFamily.Staff:return Spec(CombatImpactStyle.Magic);
            default:return Spec(CombatImpactStyle.Neutral);
        }
    }
    public static CombatImpactSpec Spec(CombatImpactStyle style)
    {
        switch(style)
        {
            case CombatImpactStyle.Cut:return new CombatImpactSpec(style,6,.055f,.14f,.65f);
            case CombatImpactStyle.Pierce:return new CombatImpactSpec(style,4,.045f,.12f,.5f);
            case CombatImpactStyle.Blunt:return new CombatImpactSpec(style,8,.075f,.21f,1);
            case CombatImpactStyle.Projectile:return new CombatImpactSpec(style,4,.035f,.11f,.35f);
            case CombatImpactStyle.Magic:return new CombatImpactSpec(style,7,.055f,.23f,.65f);
            default:return new CombatImpactSpec(CombatImpactStyle.Neutral,3,.04f,.12f,.3f);
        }
    }
    public static int Priority(bool critical,bool vital,bool killed,bool bossFinal)
    {return bossFinal?4:critical?(vital?3:2):killed?1:0;}
    public static bool Replaces(int current,float currentWeight,int next,float nextWeight)
    {return next>current || next==current&&nextWeight>currentWeight;}
}
