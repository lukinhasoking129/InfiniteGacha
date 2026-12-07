using UnityEngine;

/// <summary>Supplemental presentation data; uses the official weapon identifiers, never item rules.</summary>
public sealed class MeshyEquipmentRuinsSet : ScriptableObject
{
    public const string Resource = "EquipmentRuinsMeshyV110/MeshyEquipmentRuinsSet";
    public MeshyWeaponSet.Model[] weapons;
    public GameObject ruinsPillar;
    public Bounds pillarBounds;
    public MeshyWeaponSet.Model Find(HeroWeapon weapon)
    {
        if (weapons != null) foreach (var model in weapons)
            if (model != null && model.weapon == weapon && model.Ready) return model;
        return null;
    }
}
