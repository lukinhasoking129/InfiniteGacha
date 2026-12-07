using UnityEngine;

public static partial class V104PlayModeChecks
{
    static void CheckLegacyBatching(Transform parent)
    {
        var avatar = new GameObject("V104LegacyBatchFixture", typeof(ProceduralAvatarMaterials));
        avatar.transform.SetParent(parent, false);
        try
        {
            foreach (var weapon in MeshyWeaponsBuilder.Weapons)
            {
                var arm = new GameObject("LegacyArm").transform; arm.SetParent(avatar.transform, false);
                Check(MeshyWeaponPresentation.TryCreateLegacy(arm, weapon, false, 29), "Legacy native visual missing");
            }
            AvatarMeshBatcher.TryBatch(avatar);
            Check(avatar.GetComponent<AvatarMeshBatcher>() != null, "Legacy batch fixture did not run");
            Check(avatar.GetComponent<AvatarMeshBatcher>().SavedRenderers == 0, "Batcher merged LOD alternatives");
            Check(avatar.GetComponentsInChildren<LODGroup>().Length == 6, "Batcher lost native LOD ownership");
            foreach (var renderer in avatar.GetComponentsInChildren<MeshRenderer>())
                Check(renderer.enabled && renderer.name.StartsWith("MeshyLOD"), "Batcher disabled native LOD renderer");
        }
        finally { Object.DestroyImmediate(avatar); }
    }
}
