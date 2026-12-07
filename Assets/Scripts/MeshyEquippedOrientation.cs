using UnityEngine;

/// <summary>Source-specific roll in the held frame only. Never rotates the hand or changes the grip/tip axis.</summary>
public static class MeshyEquippedOrientation
{
    public static Quaternion Rotation(HeroWeapon weapon, bool mainHand = true)
    {
        // V115 sources: +Z runs along the grip. These five single-edged blades
        // have their cutting edge on the opposite side of the kit's held frame.
        // The shield also exposes its reverse face in that frame. A Z roll
        // keeps its top up, unlike a flip around X/Y. Falcata already cuts down;
        // Jian/Rapier are double edged and must not be blindly flipped.
        // The kit mirrors the cross-palm socket on the left hand. Those blades
        // already cut down there; applying the right-hand roll would invert them.
        if (!mainHand && weapon != HeroWeapon.Shield) return Quaternion.identity;
        switch (weapon)
        {
            case HeroWeapon.Shield:
            case HeroWeapon.Katana: case HeroWeapon.Wakizashi: case HeroWeapon.Dao:
            case HeroWeapon.Nodachi: case HeroWeapon.Scimitar:
                return Quaternion.AngleAxis(180, Vector3.forward);
            default: return Quaternion.identity;
        }
    }

    public static void Apply(GameObject visual, HeroWeapon weapon, bool mainHand = true)
    {
        // A family fallback has a different authoring basis; do not apply the
        // correction when the exact V115 model is unavailable/disabled.
        if (MeshyTenWeaponsPresentation.Weapon(weapon) == null) return;
        var correction = Rotation(weapon, mainHand);
        if (correction == Quaternion.identity) return;
        foreach (var mesh in visual.GetComponentsInChildren<MeshFilter>(true))
            mesh.transform.localRotation = correction;
        // Recenter the LOD envelope after the geometry roll, not around the old face.
        var group = visual.GetComponent<LODGroup>();
        if (group != null) group.RecalculateBounds();
    }
}
