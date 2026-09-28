using System.Collections.Generic;
using UnityEngine;

// Base-only meshes and navigation; the protected character/art pipeline is untouched.
public sealed partial class NexusWorldView
{
    readonly Dictionary<string, Mesh> settlementMeshes = new Dictionary<string, Mesh>();
    Transform complexPreview;
    Mesh SettlementMesh(string key, System.Action<List<Vector3>, List<int>> generate)
    {
        if (settlementMeshes.TryGetValue(key, out var mesh)) return mesh;
        var vertices = new List<Vector3>(); var faces = new List<int>(); generate(vertices, faces);
        mesh = MemorialMesh(key, vertices, faces); settlementMeshes.Add(key, mesh); return mesh;
    }
    static void SettlementRing(List<Vector3> vertices, List<int> faces, float inner, float outer, float y, float thickness, int segments = 48)
    {
        for (int i = 0; i < segments; i++)
        {
            int first = vertices.Count;
            for (int height = 0; height < 2; height++)
                foreach (float radius in new[] { inner, outer })
                    for (int side = 0; side < 2; side++)
                    { float a = (i + side) * Mathf.PI * 2 / segments; vertices.Add(new Vector3(Mathf.Cos(a) * radius, y + height * thickness, Mathf.Sin(a) * radius)); }
            foreach (int n in new[] { 4, 5, 7, 4, 7, 6, 0, 2, 3, 0, 3, 1, 0, 1, 5, 0, 5, 4, 2, 6, 7, 2, 7, 3 }) faces.Add(first + n);
        }
    }
    void BuildSettlementArchitecture(Transform parent, NexusBuildingState building)
    {
        Color stone = new Color(.80f, .84f, .81f), slate = new Color(.19f, .32f, .37f), gold = new Color(.77f, .61f, .35f);
        int level = Mathf.Clamp(building.level, 1, 10);
        if (building.type == NexusBuildingType.NexusCore)
        {
            var paving = SettlementMesh("PlazaPaving", (v, f) => { SettlementRing(v, f, 0, 1.75f, .01f, .04f); SettlementRing(v, f, .64f, .73f, .06f, .015f); });
            MeshPrimitive("PlazaPaving", parent, paving, Vector3.zero, Vector3.one, stone);
            var edging = SettlementMesh("PlazaInlay", (v, f) => { SettlementRing(v, f, 1.53f, 1.63f, .065f, .01f); SettlementRing(v, f, .97f, 1.03f, .065f, .01f); });
            MeshPrimitive("PlazaInlay", parent, edging, Vector3.zero, Vector3.one, gold);
            var monument = SettlementMesh("PlazaMonument-" + level, (v, f) =>
            {
                SettlementRing(v, f, 0, .40f, .08f, .17f);
                for (int i = 0; i < level; i++)
                { float a = i * Mathf.PI * 2 / level; MemorialBlock(v, f, new Vector3(Mathf.Cos(a) * .48f, .35f + i * .025f, Mathf.Sin(a) * .48f), new Vector3(.08f, .35f, .08f)); }
            });
            MeshPrimitive("PlazaLevelMonument", parent, monument, Vector3.zero, Vector3.one, new Color(.36f, .73f, .79f));
            return;
        }
        float top = level >= 3 ? 2.35f : 1.32f;
        var walls = SettlementMesh("HouseholdWalls-" + level, (v, f) =>
        {
            MemorialBlock(v, f, new Vector3(-.74f, top / 2, 0), new Vector3(.12f, top, 1.50f));
            MemorialBlock(v, f, new Vector3(.74f, top / 2, 0), new Vector3(.12f, top, 1.50f));
            MemorialBlock(v, f, new Vector3(0, top / 2, .70f), new Vector3(1.5f, top, .13f));
            for (int side = -1; side <= 1; side += 2)
                MemorialBlock(v, f, new Vector3(side * .57f, .51f, -.70f), new Vector3(.35f, 1.02f, .13f));
            MemorialBlock(v, f, new Vector3(0, 1.15f, -.70f), new Vector3(1.5f, .30f, .13f));
            if (level >= 3) MemorialBlock(v, f, new Vector3(0, 1.83f, -.70f), new Vector3(1.5f, .92f, .13f));
            if (level >= 2) MemorialBlock(v, f, new Vector3(0, .06f, -.81f), new Vector3(1.70f, .10f, .25f));
        });
        MeshPrimitive("HouseholdStonework", parent, walls, Vector3.zero, Vector3.one, stone);
        MeshPrimitive("HouseholdRoof", parent, GetHipRoofMesh(), new Vector3(0, top, 0), new Vector3(.88f, .35f, .90f), slate);
        var detail = SettlementMesh("HouseholdDetails-" + level, (v, f) =>
        {
            for (int side = -1; side <= 1; side += 2)
            {
                MemorialBlock(v, f, new Vector3(side * .34f, .63f, -.80f), new Vector3(.07f, 1.14f, .08f));
                if (level >= 3) MemorialBlock(v, f, new Vector3(side * .43f, 1.95f, -.79f), new Vector3(.23f, .32f, .04f));
            }
            for (int i = 3; i <= level; i++) MemorialBlock(v, f, new Vector3(-.66f + i * .12f, top + .03f, -.77f), new Vector3(.04f, .12f, .06f));
        });
        MeshPrimitive("HouseholdDoorAndWindows", parent, detail, Vector3.zero, Vector3.one, gold);
        var sign = SettlementMesh(building.type + "Sign", (v, f) =>
        {
            if (building.type == NexusBuildingType.BathHouse) SettlementRing(v, f, .08f, .16f, 0, .04f, 20);
            else { MemorialBlock(v, f, new Vector3(-.08f, 0, 0), new Vector3(.13f, .04f, .25f)); MemorialBlock(v, f, new Vector3(.08f, 0, 0), new Vector3(.13f, .04f, .25f)); }
        });
        var emblem = MeshPrimitive("HouseholdEmblem", parent, sign, new Vector3(0, 1.17f, -.81f), Vector3.one, new Color(.41f, .81f, .83f));
        emblem.transform.localRotation = Quaternion.Euler(90, 0, 0);
    }
    void BuildSettlementSections()
    {
        bool enabled = SettlementRules.Enabled(currentSave);
        foreach (Transform child in world.transform)
            if (child.name.StartsWith("CentralPlaza") || child.name == "PlazaRune") child.gameObject.SetActive(!enabled);
        foreach (var wall in wallRenderers)
            if (wall != null) wall.gameObject.SetActive(!(enabled && ((SettlementRules.SectionCount(currentSave) > 1 && wall.transform.localPosition.z > 18) ||
                (SettlementRules.SectionCount(currentSave) > 2 && wall.transform.localPosition.x > 18))));
        if (!enabled) return;
        var data = SettlementContent.Data;
        for (int section = 1; section < SettlementRules.SectionCount(currentSave); section++)
        {
            var root = new GameObject("SettlementSection-" + section).transform; root.SetParent(buildingRoot, false);
            root.gameObject.layer = worldLayer;
            root.localPosition = new Vector3(data.sectionX[section] * 2.05f, 0, data.sectionZ[section] * 2.05f);
            string key = "SettlementTerrace";
            if (!settlementMeshes.ContainsKey(key)) settlementMeshes.Add(key, DodecagonMesh((data.sectionRadius + .6f) * 2.05f, 1.1f));
            MeshPrimitive("SectionTerrace", root, settlementMeshes[key], Vector3.zero, Vector3.one, new Color(.74f, .79f, .77f));
            var rim = SettlementMesh("SectionRim", (v, f) => SettlementRing(v, f, 14.5f, 14.8f, .06f, .22f));
            MeshPrimitive("TerraceRim", root, rim, Vector3.zero, Vector3.one, new Color(.31f, .43f, .47f));
            var bridge = SettlementMesh("SectionBridge", (v, f) => MemorialBlock(v, f, Vector3.zero, new Vector3(6.5f, .22f, 11)));
            var link = MeshPrimitive("SectionWalkway", buildingRoot, bridge,
                section == 1 ? new Vector3(0, -.13f, 23.4f) : new Vector3(23.4f, -.13f, 0), Vector3.one, new Color(.70f, .74f, .72f));
            if (section == 2) link.transform.localRotation = Quaternion.Euler(0, 90, 0);
            var arch = SettlementMesh("SealedDimensionalGate", (v, f) =>
            {
                for (int side = -1; side <= 1; side += 2) MemorialBlock(v, f, new Vector3(side * 1.1f, 1.45f, 0), new Vector3(.34f, 2.9f, .55f));
                MemorialBlock(v, f, new Vector3(0, 2.85f, 0), new Vector3(2.5f, .34f, .65f));
                for (int i = 0; i < 5; i++) MemorialBlock(v, f, new Vector3(-.8f + i * .4f, 1.4f, 0), new Vector3(.08f, 2.5f, .10f));
            });
            MeshPrimitive("DimensionalGate-Sealed", root, arch, new Vector3(0, 0, 13), Vector3.one, new Color(.28f, .34f, .42f));
        }
    }
    public void FocusSettlementSection(int section)
    {
        if (!SettlementRules.Enabled(currentSave) || section < 0 || section >= SettlementRules.SectionCount(currentSave)) return;
        cameraFocus = new Vector3(SettlementContent.Data.sectionX[section] * 2.05f, 0, SettlementContent.Data.sectionZ[section] * 2.05f);
        ApplyCameraPose(); MarkCameraDirty();
    }
    bool CanResidentEnterSection(Resident resident, Vector2Int cell)
    {
        if (!SettlementRules.Enabled(currentSave)) return true;
        int section = SettlementRules.SectionAt(currentSave, cell.x, cell.y);
        var policy = currentSave.settlement.sections.Find(x => x != null && x.section == section);
        return policy == null || DormitoryRules.Allows(policy.access, DormitoryRules.Resident(currentSave, resident.hero.instanceId)?.noble ?? false);
    }
    void UpdateComplexPreview()
    {
        if (!moving || !SettlementRules.Enabled(currentSave) || previewState == null) return;
        var root = NexusBaseRules.Find(currentSave, previewState.instanceId);
        var projected = NexusBaseRules.ProjectComplex(currentSave, root, previewState.gridX, previewState.gridZ, previewState.rotationQuarterTurns);
        if (complexPreview == null)
        {
            complexPreview = new GameObject("AnnexComplexPreview").transform; complexPreview.SetParent(buildingRoot, false);
            for (int i = 1; i < projected.Count; i++)
            {
                var child = new GameObject(projected[i].instanceId).transform; child.SetParent(complexPreview, false); child.gameObject.layer = worldLayer;
                BuildBuilding(child, projected[i]);
                if (buildingObjects.TryGetValue(projected[i].instanceId, out var live)) live.SetActive(false);
            }
        }
        for (int i = 1; i < projected.Count; i++)
        {
            var child = complexPreview.GetChild(i - 1); var p = projected[i];
            child.localPosition = new Vector3(p.gridX * 2.05f, .13f, p.gridZ * 2.05f); child.localRotation = Quaternion.Euler(0, p.rotationQuarterTurns * 90, 0);
        }
        foreach (var renderer in complexPreview.GetComponentsInChildren<Renderer>())
        { renderer.sharedMaterial = PreviewMaterial(previewValid); renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
    }
    void FinishComplexPreview(bool restore)
    {
        if (complexPreview == null) return;
        if (restore) foreach (Transform child in complexPreview)
            if (buildingObjects.TryGetValue(child.name, out var live) && live != null) live.SetActive(true);
        Destroy(complexPreview.gameObject); complexPreview = null;
    }
}
