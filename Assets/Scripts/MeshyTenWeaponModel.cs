using UnityEngine;

/// <summary>One exact-type record. Loading it does not reference the other nine weapons.</summary>
public sealed class MeshyTenWeaponModel : ScriptableObject
{
    public const string Root = "TenWeaponsMeshyV115";
    public MeshyWeaponSet.Model model;
}
