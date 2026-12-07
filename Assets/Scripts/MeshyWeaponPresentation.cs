using UnityEngine;

/// <summary>Shared meshes/materials; no save, campaign RNG, colliders or extra cameras.</summary>
public static class MeshyWeaponPresentation
{
    static MeshyWeaponSet cached;
    static bool loaded;
    public static bool UseLegacyForComparison;
    public static MeshyWeaponSet Set
    {
        get { if (!loaded) { cached = Resources.Load<MeshyWeaponSet>(MeshyWeaponSet.Resource); loaded = true; } return cached; }
    }
    public static bool IsExact(HeroWeapon weapon) => MeshyTenWeaponsPresentation.Weapon(weapon) != null || MeshyWeaponsSwampCityPresentation.Weapon(weapon) != null || MeshyEquipmentRuinsPresentation.Weapon(weapon) != null;
    public static bool Supports(HeroWeapon weapon) => IsExact(weapon) ||
        Set != null && MeshyWeaponFamilyProfile.TryResolve(weapon, out var family) && Set.Find(family.model) != null;
    public static bool TryCreate(Transform parent, HeroWeapon weapon, int layer, out GameObject visual)
    {
        visual = null;
        if (UseLegacyForComparison) return false;
        var model = MeshyTenWeaponsPresentation.Weapon(weapon) ?? MeshyWeaponsSwampCityPresentation.Weapon(weapon) ?? MeshyEquipmentRuinsPresentation.Weapon(weapon);
        bool exact = model != null;
        Vector3 scale = Vector3.one;
        if (model == null)
        {
            if (!MeshyWeaponFamilyProfile.TryResolve(weapon, out var profile) || Set == null) return false;
            model = Set.Find(profile.model); scale = profile.scale;
        }
        if (model == null) return false;
        visual = new GameObject("Meshy." + weapon); visual.layer = layer;
        visual.transform.SetParent(parent, false);
        visual.transform.localScale = scale;
        var lods = new LOD[3];
        for (int i = 0; i < 3; i++)
        {
            var node = new GameObject("MeshyLOD" + i, typeof(MeshFilter), typeof(MeshRenderer)); node.layer = layer;
            node.transform.SetParent(visual.transform, false); node.GetComponent<MeshFilter>().sharedMesh = model.lods[i];
            // Existing Firearm/Crossbow aim keeps the socket upright; equipped
            // prefabs still carry -90X. Compensate on geometry only, not the rig.
            if (exact && (weapon == HeroWeapon.Musket || weapon == HeroWeapon.Crossbow || weapon == HeroWeapon.Pistol)) node.transform.localRotation = Quaternion.Euler(90, 0, 0);
            // Hold the ring below its rim contact in the existing palm pose,
            // not extending it upward through the forearm. Origin stays on the hand.
            else if (exact && weapon == HeroWeapon.Chakram) node.transform.localRotation = Quaternion.Euler(180, 0, 0);
            var renderer = node.GetComponent<MeshRenderer>(); renderer.sharedMaterial = model.surface;
            lods[i] = new LOD(i == 0 ? .25f : i == 1 ? .075f : .004f, new[] { renderer });
        }
        var group = visual.AddComponent<LODGroup>();
        group.fadeMode = WorldRenderTarget.BaselineComparison ? LODFadeMode.None : LODFadeMode.CrossFade;
        for (int i=0;i<lods.Length;i++) lods[i].fadeTransitionWidth=.08f;
        group.SetLODs(lods); group.RecalculateBounds();
        return true;
    }
    public static GameObject Attach(GameObject avatar, HeroInstance hero, CombatUnit unit)
    {
        if (avatar == null || UseLegacyForComparison || Set == null && MeshyEquipmentRuinsPresentation.Set == null && MeshyWeaponsSwampCityPresentation.Set == null) return avatar;
        var view = avatar.GetComponent<ModularCharacterView>(); if (view == null) return avatar;
        // One lookup at avatar creation. Subsequent work is driven by socket child changes.
        foreach (var node in view.Model.GetComponentsInChildren<Transform>(true))
            if (node.name == "Socket.Hand.R" || node.name == "Socket.Hand.L")
            {
                var binding = node.gameObject.AddComponent<MeshyWeaponSocket>();
                binding.Initialize(view, hero, unit, node.name == "Socket.Hand.R");
            }
        return avatar;
    }
    public static bool TryCreateLegacy(Transform arm, HeroWeapon weapon, bool rusty, int layer)
    {
        if (rusty || !TryCreate(arm, weapon, layer, out var visual)) return false;
        visual.transform.localPosition = new Vector3(.17f, -.60f, -.16f);
        visual.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        return true;
    }
}
