using UnityEngine;

/// <summary>Approved presentation data; deliberately separate from creature/gameplay catalogs.</summary>
public sealed class GoblinAnimationSet : ScriptableObject
{
    public const string Resource = "GoblinAnimationsV113/ApprovedGoblin";
    public AnimationClip idle, walk, run, swordSlash, hit, collapse;
    public Vector3 gripPosition;
    public Quaternion gripRotation = Quaternion.identity;
    public float walkCycleDistance = .819f, runCycleDistance = 1.56f;
    public Bounds[] animatedBounds;
    public bool Ready => idle != null && walk != null && run != null && swordSlash != null && hit != null && collapse != null;
    public static bool Supports(CombatUnit unit) => unit != null && !unit.mounted &&
        !unit.fightingUnarmed && !unit.weaponBroken &&
        (unit.weapon == HeroWeapon.Sword || unit.usingRustyWeapon || unit.weapon == HeroWeapon.None);
}
