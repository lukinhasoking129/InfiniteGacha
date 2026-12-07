using UnityEngine;

/// <summary>Exact supplemental visuals and collider-free columns. No campaign/time/RNG writes.</summary>
public static class MeshyEquipmentRuinsPresentation
{
    static MeshyEquipmentRuinsSet cached;
    static bool loaded;
    public static bool UsePreviousForComparison;
    public static MeshyEquipmentRuinsSet Set
    {
        get { if (!loaded) { cached = Resources.Load<MeshyEquipmentRuinsSet>(MeshyEquipmentRuinsSet.Resource); loaded = true; } return cached; }
    }
    public static MeshyWeaponSet.Model Weapon(HeroWeapon weapon) => UsePreviousForComparison || Set == null ? null : Set.Find(weapon);
    public static bool TryPillar(Transform parent, int layer, Vector3 basePosition, Quaternion rotation, Vector3 availableSize)
    {
        if (UsePreviousForComparison || MeshyBiomePresentation.UseLegacyForComparison || Set == null || Set.ruinsPillar == null) return false;
        Vector3 bounds = Set.pillarBounds.size;
        if (bounds.x <= 0 || bounds.y <= 0 || bounds.z <= 0 || availableSize.x <= 0 || availableSize.y <= 0 || availableSize.z <= 0) return false;
        float scale = Mathf.Min(availableSize.x / bounds.x, availableSize.y / bounds.y, availableSize.z / bounds.z);
        var prop = Object.Instantiate(Set.ruinsPillar, parent, false);
        prop.name = "MeshyBiome.RuinsPillar";
        prop.transform.localPosition = basePosition;
        prop.transform.localRotation = rotation;
        prop.transform.localScale = Vector3.one * scale;
        foreach (var node in prop.GetComponentsInChildren<Transform>(true)) node.gameObject.layer = layer;
        prop.AddComponent<MeshyRuinsPillar>();
        return true;
    }
    public static void BuildOutskirts(MissionRun run, Transform parent, int layer)
    {
        if (run == null || run.battlefield != BattlefieldType.Ruins || MeshyBiomePresentation.UseLegacyForComparison) return;
        // Decoration outside the existing playable rectangle; never a new navmesh source/blocker.
        float x = MissionSimulation.MapHalfWidth(run) + 2.4f;
        float z = Mathf.Clamp(run.extractionZ + 5, -MissionSimulation.MapHalfDepth(run) + 3, MissionSimulation.MapHalfDepth(run) - 3);
        TryPillar(parent, layer, new Vector3(-x, 0, z), Quaternion.Euler(0, 25, 0), new Vector3(1.4f, 3.2f, 1.4f));
        TryPillar(parent, layer, new Vector3(x, 0, z - 3), Quaternion.Euler(0, -30, 0), new Vector3(1.4f, 2.6f, 1.4f));
    }
}
