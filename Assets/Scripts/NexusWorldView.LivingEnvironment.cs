using System.Collections.Generic;
using UnityEngine;

public sealed partial class NexusWorldView
{
    Transform livingEnvironment;
    readonly List<Mesh> livingMeshes = new List<Mesh>();
    readonly List<Renderer> sectionPerimeters = new List<Renderer>();
    Material livingStone, livingGrass, livingWall, livingWood, livingLeaves, livingRock;
    int livingSignature = int.MinValue;
    public int LivingEnvironmentRevision { get; private set; }
    public int LivingPropCount { get; private set; }
    public int SectionPerimeterCount => sectionPerimeters.Count;
    public int LivingRendererCount => livingEnvironment == null ? 0 : livingEnvironment.GetComponentsInChildren<Renderer>().Length;
    public int LivingTriangleCount { get; private set; }
    public IReadOnlyList<Mesh> LivingMeshes => livingMeshes;
#if UNITY_EDITOR
    public void SetEnvironmentComparisonLayer(bool living)
    {
        if (livingEnvironment != null) livingEnvironment.gameObject.SetActive(living);
        foreach (var wall in wallRenderers) if (wall != null) wall.gameObject.SetActive(!living);
    }
#endif
    int EnvironmentSignature()
    {
        unchecked
        {
            int n = currentSave.worldSeed * 31 + SettlementRules.SectionCount(currentSave) * 17 + NexusBaseRules.BuildRadius(currentSave);
            n = n * 31 + (int)GameQualityProfile.Current;
            foreach (var b in currentSave.nexusBuildings) if (b != null)
                n = n * 31 + StableHash(b.instanceId) + b.gridX * 997 + b.gridZ * 499 + b.rotationQuarterTurns;
            return n;
        }
    }
    void RefreshLivingEnvironment()
    {
        if (currentSave == null || world == null) return;
        int signature = EnvironmentSignature();
        if (livingEnvironment != null && signature == livingSignature) { ApplyLivingStyles(); return; }
        ReleaseLivingEnvironment(); livingSignature = signature; LivingEnvironmentRevision++;
        livingEnvironment = new GameObject("LivingNexusEnvironment").transform;
        livingEnvironment.SetParent(world.transform, false); livingEnvironment.gameObject.layer = worldLayer;
        EnsureLivingMaterials(); LivingTriangleCount = LivingPropCount = 0;
        // Replace the entire original perimeter; don't merely remove its north/east fragments.
        foreach (var wall in wallRenderers) if (wall != null) wall.gameObject.SetActive(false);
        bool low = GameQualityProfile.Current == GameQualityTier.Low;
        bool meshy = UseMeshyEnvironment();
        for (int section = 0; section < SettlementRules.SectionCount(currentSave); section++)
        {
            Mesh terrain = NexusSceneryBatch.Terrain(currentSave, section);
            LivingObject("LivingTerrain-" + section, terrain, new[] { livingStone, livingGrass });
            if (meshy)
            {
                BuildMeshyPerimeter(section);
                var planned = NexusEnvironmentLayout.Props(currentSave, section, low); LivingPropCount += planned.Count;
                BuildMeshyGarden(section, planned); continue;
            }
            Mesh perimeter = NexusSceneryBatch.Wall(currentSave, section);
            sectionPerimeters.Add(LivingObject("SectionPerimeter-" + section, perimeter, new[] { livingWall }));
            var wood = new NexusSceneryBatch(); var leaves = new NexusSceneryBatch(); var rocks = new NexusSceneryBatch();
            var props = NexusEnvironmentLayout.Props(currentSave, section, low); LivingPropCount += props.Count;
            foreach (var prop in props)
            {
                Vector3 p = prop.point; float s = prop.scale;
                if (prop.kind == 0)
                {
                    wood.Add("Trunk", p + Vector3.up * 1.0f * s, new Vector3(.30f, 2.0f, .30f) * s, prop.yaw);
                    leaves.Add("Canopy", p + Vector3.up * 2.0f * s, new Vector3(1.8f, 1.5f, 1.8f) * s, prop.yaw);
                }
                else if (prop.kind == 1) leaves.Add("Canopy", p + Vector3.up * .28f, new Vector3(.95f, .58f, .85f) * s, prop.yaw);
                else if (prop.kind == 2) rocks.Add("Rock", p + Vector3.up * .30f, new Vector3(.85f,.65f,.72f) * s, prop.yaw);
                else leaves.Add("Grass", p + Vector3.up * .18f, new Vector3(.52f,.40f,.52f) * s, prop.yaw);
            }
            LivingObject("GardenTrunks-" + section, wood.Finish("P22Trunks"), new[] { livingWood });
            LivingObject("GardenFoliage-" + section, leaves.Finish("P22Foliage"), new[] { livingLeaves });
            LivingObject("GardenRocks-" + section, rocks.Finish("P22Rocks"), new[] { livingRock });
        }
        BuildLivingBenches(); ApplyLivingStyles();
    }
    Renderer LivingObject(string name, Mesh mesh, Material[] surfaces)
    {
        livingMeshes.Add(mesh); LivingTriangleCount += mesh.triangles.Length / 3;
        var obj = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)); obj.layer = worldLayer;
        obj.transform.SetParent(livingEnvironment, false); obj.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = obj.GetComponent<MeshRenderer>(); renderer.sharedMaterials = LightingSurfaces(surfaces);
        renderer.shadowCastingMode = !WorldRenderTarget.BaselineComparison && !name.Contains("Terrain") && !name.Contains("Foliage") ?
            UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = !WorldRenderTarget.BaselineComparison; return renderer;
    }
    void EnsureLivingMaterials()
    {
        if (livingStone != null) return;
        livingStone = GroundMaterial(nexusGroundTexture, new Color(.85f,.89f,.91f));
        var grass = Resources.Load<Texture2D>("Textures/Biomes/ForestPainterlyP22") ?? Resources.Load<Texture2D>("Textures/Battlefields/OpenPlains");
        livingGrass = GroundMaterial(grass, new Color(.67f,.78f,.59f));
        livingWall = Material(new Color(.65f,.73f,.76f), null, Vector2.one);
        livingWood = Material(new Color(.35f,.23f,.16f), null, Vector2.one);
        livingLeaves = Material(new Color(.30f,.51f,.37f), null, Vector2.one);
        livingRock = Material(new Color(.55f,.61f,.60f), null, Vector2.one);
        foreach (var mat in new[] {livingWall,livingWood,livingLeaves,livingRock})
        { if (GameRenderPipeline.ToonLite != null && !WorldRenderTarget.BaselineComparison) mat.shader = GameRenderPipeline.ToonLite;
          if (mat.HasProperty("_OutlineWidth")) mat.SetFloat("_OutlineWidth", 0); }
    }
    Material GroundMaterial(Texture2D texture, Color tint)
    {
        // Same P14/P22 shader as combat: stochastic UV blending + macro variation.
        var mat = new Material(GameRenderPipeline.Ground ?? shader) { name = "NexusP22Ground", color = tint };
        mat.mainTexture = texture != null ? texture : Texture2D.whiteTexture;
        mat.mainTextureScale = Vector2.one;
        if (mat.HasProperty("_Tint")) mat.SetColor("_Tint", Color.white);
        if (mat.HasProperty("_Brightness")) mat.SetFloat("_Brightness", 1.12f);
        if (mat.HasProperty("_TextureLift")) mat.SetFloat("_TextureLift", .16f);
        if (mat.HasProperty("_MacroVariation")) mat.SetFloat("_MacroVariation", .65f);
        if (mat.HasProperty("_StochasticTiling")) mat.SetFloat("_StochasticTiling", 1);
        materials.Add(mat); return mat;
    }
    void BuildLivingBenches()
    {
        var v = new List<Vector3>(); var f = new List<int>();
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = LivingBenchPosition(i);
            if (!WalkableCell(new Vector2Int(Mathf.RoundToInt(p.x / 2.05f), Mathf.RoundToInt(p.z / 2.05f)), NexusBaseRules.BuildRadius(currentSave))) continue;
            // Seats are beside the cell route; residents stop at the adjacent free cell.
            NexusSceneryBatch.Block(v, f, p + new Vector3(.78f,.29f,0), new Vector3(.32f,.14f,.95f));
            NexusSceneryBatch.Block(v, f, p + new Vector3(.99f,.58f,0), new Vector3(.10f,.58f,.95f));
            foreach (float z in new[] {-.34f,.34f}) NexusSceneryBatch.Block(v, f, p + new Vector3(.78f,.13f,z), new Vector3(.25f,.26f,.10f));
        }
        var mesh = new Mesh { name = "PlazaBenches" }; mesh.SetVertices(v); mesh.SetTriangles(f, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        LivingObject("PlazaBenches", mesh, new[] {livingWood});
    }
    static Vector3 LivingBenchPosition(int index) => new Vector3(index % 2 == 0 ? -4.1f : 4.1f, .12f, index < 2 ? -2.05f : 2.05f);
    void ApplyLivingStyles()
    {
        if (livingWall == null || currentSave == null) return;
        Color[] colors = {new Color(.65f,.73f,.76f),new Color(.54f,.72f,.76f),new Color(.73f,.65f,.52f),new Color(.65f,.60f,.76f)};
        livingWall.color = colors[Mathf.Clamp(currentSave.nexusWallStyle,0,3)];
        ApplyMeshyWallStyles(colors[Mathf.Clamp(currentSave.nexusWallStyle,0,3)]);
        livingStone.color = Color.Lerp(new Color(.85f,.89f,.91f),colors[Mathf.Clamp(currentSave.nexusGroundStyle,0,3)],.25f);
    }
    void ReleaseLivingEnvironment()
    {
        if (livingEnvironment != null) { livingEnvironment.gameObject.SetActive(false); Destroy(livingEnvironment.gameObject); }
        livingEnvironment = null; foreach (var mesh in livingMeshes) if (mesh != null) Destroy(mesh);
        livingMeshes.Clear(); sectionPerimeters.Clear();
        ResetMeshyEnvironment();
    }
}
