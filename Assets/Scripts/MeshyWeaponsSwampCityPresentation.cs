using UnityEngine;

/// <summary>Presentation-only exact replacements. All placement uses local fixed values.</summary>
public static class MeshyWeaponsSwampCityPresentation
{
    static MeshyWeaponsSwampCitySet cached;
    public static bool UsePreviousForComparison;
    public static MeshyWeaponsSwampCitySet Set => cached != null ? cached : cached = Resources.Load<MeshyWeaponsSwampCitySet>(MeshyWeaponsSwampCitySet.Resource);
    public static MeshyWeaponSet.Model Weapon(HeroWeapon weapon) => UsePreviousForComparison || Set == null ? null : Set.Find(weapon);
    static GameObject Spawn(GameObject prefab, string kind, Transform parent, int layer, Vector3 position, float yaw, float scale)
    {
        if (prefab == null || scale <= 0 || float.IsNaN(scale) || float.IsInfinity(scale)) return null;
        var prop = Object.Instantiate(prefab, parent, false); prop.name = "MeshyBiome." + kind;
        prop.transform.localPosition = position; prop.transform.localRotation = Quaternion.Euler(0, yaw, 0); prop.transform.localScale = Vector3.one * scale;
        foreach (var node in prop.GetComponentsInChildren<Transform>(true)) node.gameObject.layer = layer;
        prop.AddComponent<MeshySwampCityProp>().Initialize(kind); return prop;
    }
    public static bool TryTree(BattlefieldType field, TacticalObstacleState obstacle, Transform parent, int layer)
    {
        if (field != BattlefieldType.Swamp || obstacle == null || obstacle.kind != 1 || UsePreviousForComparison || MeshyBiomePresentation.UseLegacyForComparison || Set == null) return false;
        Vector3 size = Set.treeBounds.size;
        if (size.x <= 0 || size.y <= 0 || size.z <= 0) return false;
        float scale = Mathf.Min(obstacle.width / size.x, obstacle.depth / size.z, obstacle.height / size.y);
        return Spawn(Set.swampTree, "SwampTree", parent, layer, new Vector3(obstacle.x, 0, obstacle.z), obstacle.rotation, scale) != null;
    }
    public static void BuildAmbient(MissionRun run, Transform parent, int layer)
    {
        if (run == null || Set == null || UsePreviousForComparison || MeshyBiomePresentation.UseLegacyForComparison) return;
        float halfWidth = MissionSimulation.MapHalfWidth(run), halfDepth = MissionSimulation.MapHalfDepth(run);
        float z = Mathf.Clamp(run.extractionZ + 5, -halfDepth + 3, halfDepth - 3);
        if (run.battlefield == BattlefieldType.Swamp)
        {
            // Tall crowns stay beyond the playable rectangle. No new collider/AI obstacle.
            Spawn(Set.swampTree, "SwampTree", parent, layer, new Vector3(-halfWidth - 2.4f, 0, z), 25, 1);
            Spawn(Set.swampTree, "SwampTree", parent, layer, new Vector3(halfWidth + 2.4f, 0, z + 2), -35, .85f);
            // Low clusters stay by the visible sector, not the distant map edge.
            // Legacy ponds already exist at (+/-7, +/-2); no new physics/water rule.
            for (int side = -1; side <= 1; side += 2)
            {
                float px = run.openWorld ? Mathf.Clamp(run.stageCenterX + side * 4.2f, -halfWidth + 1.5f, halfWidth - 1.5f) : side * 7f;
                float pz = run.openWorld ? Mathf.Clamp(run.stageCenterZ + side * 1.8f, -halfDepth + 1.5f, halfDepth - 1.5f) : side * 2f;
                Spawn(Set.lilyPads, "LilyPads", parent, layer, new Vector3(px, .015f, pz), side * 25, .45f);
            }
        }
        else if (run.battlefield == BattlefieldType.BurningVillage || MissionSimulation.IsValemuralDefense(run))
        {
            // Supplied wall/base are part of the mesh. Do not place a fake wall in a walkable lane.
            if (!run.openWorld)
                for (int side = -1; side <= 1; side += 2)
                    Spawn(Set.cityLampWall, "CityLampWall", parent, layer, new Vector3(side * 7.5f, 0, 2.4f), 0, .85f);
            else
            {
                Spawn(Set.cityLampWall, "CityLampWall", parent, layer, new Vector3(-halfWidth - 2, 0, z), 35, 1);
                Spawn(Set.cityLampWall, "CityLampWall", parent, layer, new Vector3(halfWidth + 2, 0, z + 2), -35, 1);
            }
        }
    }
}
