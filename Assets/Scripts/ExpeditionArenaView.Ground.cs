using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    Material Material(Color color)
    {
        if (PresentationPerformance.Enabled && surfaceMaterials.TryGetValue(color, out var cached)) return cached;
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        ConfigureToon(material, color, false);
        materials.Add(material);
        if (PresentationPerformance.Enabled) surfaceMaterials[color] = material;
        return material;
    }

    Material GlowMaterial(Color color, float intensity = 0.8f)
    {
        Vector4 key = new Vector4(color.r, color.g, color.b, intensity);
        if (PresentationPerformance.Enabled && color.a == 1 && glowMaterials.TryGetValue(key, out var cached)) return cached;
        var material = new Material(shader) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        ConfigureToon(material, color, true);
        if (material.HasProperty("_Emission")) material.SetFloat("_Emission", intensity);
        materials.Add(material);
        if (PresentationPerformance.Enabled && color.a == 1) glowMaterials[key] = material;
        return material;
    }

    Material FlatMaterial(Color color)
    {
        Shader flat = GameRenderPipeline.Flat;
        if (flat == null) flat = Resources.Load<Shader>("ArenaFlat");
        var material = new Material(flat) { color = color };
        if (material.HasProperty("_MainTex")) material.mainTexture = Texture2D.whiteTexture;
        if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.22f);
        if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0f);
        materials.Add(material);
        return material;
    }

    static void ConfigureToon(Material material, Color color, bool glowing)
    {
        if (material == null) return;
        if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.20f, 0.25f, 0.36f, 1f));
        if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.Lerp(color, new Color(0.35f, 0.88f, 1f), 0.48f));
        if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", glowing ? 0.64f : 0.20f);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.018f, 0.025f, 0.055f, 1f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", glowing ? 0.006f : 0.008f);
        if (glowing && material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color);
    }

    GameObject BuildFloorArtworkSurface(float halfWidth, float halfDepth, Texture2D floorTexture, Color tint)
    {
        // Continuous metre-scaled UVs preserve mip derivatives across adjacent
        // cells. Resetting 1 to 0 at every edge created filtering seams/bands.
        GameObject surface = new GameObject("BiomeArtworkSurface", typeof(MeshFilter), typeof(MeshRenderer));
        surface.name = "BiomeArtworkSurface";
        surface.layer = worldLayer;
        surface.transform.SetParent(world.transform, false);
        // Above the slab's top (-0.35), below roads and accents.
        surface.transform.localPosition = new Vector3(0, -0.020f, 0);
        surface.GetComponent<MeshFilter>().sharedMesh = BuildRepeatedFloorMesh(halfWidth, halfDepth, 3.5f);
        surface.AddComponent<PresentationMeshOwner>().OwnedMesh = surface.GetComponent<MeshFilter>().sharedMesh;
        MeshRenderer renderer = surface.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = TexturedMaterial(floorTexture, tint, 5f, 5f);
        if (renderer.sharedMaterial.HasProperty("_MainTex"))
            renderer.sharedMaterial.SetTextureScale("_MainTex", Vector2.one);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = !WorldRenderTarget.BaselineComparison;
        return surface;
    }

    static Mesh BuildRepeatedFloorMesh(float halfWidth, float halfDepth, float tileSize)
    {
        int columns = Mathf.Max(1, Mathf.CeilToInt(halfWidth * 2f / tileSize));
        int rows = Mathf.Max(1, Mathf.CeilToInt(halfDepth * 2f / tileSize));
        int cells = columns * rows;
        Vector3[] vertices = new Vector3[cells * 4];
        Vector2[] uv = new Vector2[cells * 4];
        Vector3[] normals = new Vector3[cells * 4];
        int[] triangles = new int[cells * 6];
        float cellWidth = halfWidth * 2f / columns;
        float cellDepth = halfDepth * 2f / rows;
        int v = 0, t = 0;
        for (int row = 0; row < rows; row++) for (int column = 0; column < columns; column++)
        {
            float x0 = -halfWidth + column * cellWidth, x1 = x0 + cellWidth;
            float z0 = -halfDepth + row * cellDepth, z1 = z0 + cellDepth;
            vertices[v] = new Vector3(x0, 0, z0); vertices[v + 1] = new Vector3(x1, 0, z0);
            vertices[v + 2] = new Vector3(x0, 0, z1); vertices[v + 3] = new Vector3(x1, 0, z1);
            uv[v] = new Vector2(x0 / tileSize, z0 / tileSize);
            uv[v + 1] = new Vector2(x1 / tileSize, z0 / tileSize);
            uv[v + 2] = new Vector2(x0 / tileSize, z1 / tileSize);
            uv[v + 3] = new Vector2(x1 / tileSize, z1 / tileSize);
            normals[v] = normals[v + 1] = normals[v + 2] = normals[v + 3] = Vector3.up;
            triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            v += 4; t += 6;
        }
        Mesh mesh = new Mesh { name = "RepeatedBiomeFloorGrid" };
        mesh.vertices = vertices; mesh.uv = uv; mesh.normals = normals; mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    Material TexturedMaterial(Texture2D floorTexture, Color tint, float halfWidth, float halfDepth)
    {
        // The terrain pass renders both winding directions and avoids the
        // character-only outline pass. UV repetition and filtering are kept
        // conservative above so dense painted detail remains readable.
        Shader textureShader = GameRenderPipeline.Ground;
        if (textureShader == null) textureShader = Resources.Load<Shader>("AnimeToon");
        if (textureShader == null) textureShader = Resources.Load<Shader>("ArenaFlat");
        if (textureShader == null) textureShader = Shader.Find("Unlit/Texture");
        Material material = new Material(textureShader) { color = tint };
        if (!material.HasProperty("_MainTex"))
        {
            Destroy(material);
            textureShader = Shader.Find("Unlit/Texture");
            if (textureShader == null) textureShader = Shader.Find("Sprites/Default");
            material = new Material(textureShader) { color = tint };
        }
        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", floorTexture != null ? floorTexture : Texture2D.whiteTexture);
            material.SetTextureScale("_MainTex", new Vector2(Mathf.Max(1f, halfWidth / 5f), Mathf.Max(1f, halfDepth / 5f)));
            if (material.HasProperty("_Tint")) material.SetColor("_Tint", tint);
            // Several source biome paintings (notably the burning village and
            // cavern) intentionally live in a very dark range. Lift them
            // before the anime post pass so its contrast curve cannot crush
            // the terrain into an apparently missing black floor.
            if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.18f);
            if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0.32f);
            if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.34f, 0.42f, 0.38f, 1f));
            if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", 0f);
            if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.04f);
            if (material.HasProperty("_MacroVariation")) material.SetFloat("_MacroVariation", 0.54f);
        }
        materials.Add(material);
        return material;
    }

    static Texture2D BuildFallbackTexture(Color fieldColor)
    {
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "ProceduralBattlefieldFallback",
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };
        Color light = Color.Lerp(fieldColor, Color.white, 0.32f);
        Color dark = Color.Lerp(fieldColor, Color.black, 0.28f);
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            int cell = (x / 8 + y / 8) & 1;
            float variation = ((x * 17 + y * 31) % 13) / 120f;
            pixels[y * size + x] = Color.Lerp(cell == 0 ? fieldColor : dark, light, variation);
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        return texture;
    }

    static Texture2D BuildSeamlessBiomeTile(BattlefieldType biome, Color fieldColor, int seed)
    {
        const int size = 256;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true)
        {
            name = "Seamless_" + biome,
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Trilinear,
            anisoLevel = 6
        };
        var pixels = new Color[size * size];
        Color light = Color.Lerp(fieldColor, Color.white, biome == BattlefieldType.FrozenPass ? 0.58f : 0.30f);
        Color dark = Color.Lerp(fieldColor, Color.black, 0.30f);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
        {
            float u = x / (float)size, v = y / (float)size;
            // Tileable value noise avoids the diagonal moiré produced by the
            // old sine bands. Every octave wraps at the texture boundary.
            float broad = PeriodicNoise(u, v, 4, seed) * 0.56f +
                PeriodicNoise(u, v, 8, seed ^ 0x51F2A) * 0.29f +
                PeriodicNoise(u, v, 16, seed ^ 0x173B1) * 0.15f;
            float detail = PeriodicNoise(u, v, 32, seed ^ 0x72A91);
            Color color = Color.Lerp(dark, light, Mathf.Clamp01(0.18f + broad * 0.72f + (detail - 0.5f) * 0.08f));
            if (biome == BattlefieldType.FrozenPass)
            {
                float crack = Mathf.Abs(PeriodicNoise(u, v, 12, seed ^ 0x28A11) - 0.50f);
                color = crack < 0.030f ? Color.Lerp(new Color(0.12f, 0.36f, 0.55f), new Color(0.54f, 0.82f, 0.96f), crack / 0.030f) :
                    Color.Lerp(color, new Color(0.76f, 0.91f, 1f), 0.34f);
            }
            else if (biome == BattlefieldType.BurningVillage && detail > 0.86f)
                color = Color.Lerp(color, new Color(0.72f, 0.22f, 0.05f), 0.55f);
            else if (biome == BattlefieldType.Cavern && detail > 0.88f)
                color = Color.Lerp(color, new Color(0.22f, 0.72f, 0.86f), 0.48f);
            pixels[y * size + x] = color;
        }
        texture.SetPixels(pixels);
        texture.Apply(true, false);
        return texture;
    }

    static float PeriodicNoise(float u, float v, int period, int seed)
    {
        float px = u * period, py = v * period;
        int x0 = Mathf.FloorToInt(px), y0 = Mathf.FloorToInt(py);
        float tx = px - x0, ty = py - y0;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float a = NoiseCorner(x0, y0, period, seed);
        float b = NoiseCorner(x0 + 1, y0, period, seed);
        float c = NoiseCorner(x0, y0 + 1, period, seed);
        float d = NoiseCorner(x0 + 1, y0 + 1, period, seed);
        return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
    }

    static float NoiseCorner(int x, int y, int period, int seed)
    {
        x = (x % period + period) % period;
        y = (y % period + period) % period;
        unchecked
        {
            uint hash = (uint)(seed ^ x * 374761393 ^ y * 668265263);
            hash = (hash ^ (hash >> 13)) * 1274126177u;
            hash ^= hash >> 16;
            return (hash & 0x00FFFFFFu) / 16777215f;
        }
    }

    void BuildGuaranteedGroundPattern(MissionRun run, Color fieldColor)
    {
        Color baseColor = Color.Lerp(fieldColor, Color.white, 0.20f);
        float halfWidth = MissionSimulation.MapHalfWidth(run);
        float halfDepth = MissionSimulation.MapHalfDepth(run);
        var random = new DeterministicRandom(unchecked((run == null ? 17 : run.seed) ^ 0x32A17F));
        int patchCount = run != null && run.openWorld ? 18 : 14;
        for (int i = 0; i < patchCount; i++)
        {
            float x = random.Range((int)(-halfWidth * 10f + 18), (int)(halfWidth * 10f - 18)) / 10f;
            float z = random.Range((int)(-halfDepth * 10f + 18), (int)(halfDepth * 10f - 18)) / 10f;
            float width = random.Range(20, 56) / 10f;
            float depth = random.Range(12, 39) / 10f;
            Color patch = Color.Lerp(baseColor, i % 3 == 0 ? new Color(0.12f, 0.25f, 0.18f) :
                new Color(0.30f, 0.25f, 0.18f), 0.24f);
            GameObject accent = Primitive("OrganicGroundAccent", world.transform, PrimitiveType.Cylinder,
                new Vector3(x, -0.012f, z), new Vector3(width, 0.010f, depth), patch);
            accent.GetComponent<Renderer>().sharedMaterial = FlatMaterial(patch);
            accent.transform.localRotation = Quaternion.Euler(0, random.Range(0, 180), 0);
            guaranteedGroundTileCount++;
        }
    }

    void BuildDistantWorld(MissionRun run, Color fieldColor, Texture2D floorTexture)
    {
        float halfWidth = MissionSimulation.MapHalfWidth(run);
        float halfDepth = MissionSimulation.MapHalfDepth(run);
        GameObject horizon = Primitive("LandscapeBeyondNavMesh", world.transform, PrimitiveType.Cube,
            new Vector3(0, -1.25f, 0), new Vector3(halfWidth * 3.2f, 1.25f, halfDepth * 3.4f),
            Color.Lerp(fieldColor, new Color(0.035f, 0.055f, 0.075f), 0.34f));
        Renderer horizonRenderer = horizon.GetComponent<Renderer>();
        if (horizonRenderer != null)
        {
            Material horizonMaterial = FlatMaterial(Color.Lerp(fieldColor, Color.white, 0.22f));
            horizonRenderer.sharedMaterial = horizonMaterial;
        }

        var random = new DeterministicRandom(unchecked(run.seed ^ 0x6E6A2D));
        Color rock = Color.Lerp(fieldColor, new Color(0.40f, 0.44f, 0.50f), 0.78f);
        Color foliage = Color.Lerp(fieldColor, new Color(0.18f, 0.37f, 0.23f), 0.72f);
        for (int i = 0; i < 28; i++)
        {
            float angle = i * Mathf.PI * 2f / 28f + random.Range(-8, 9) * Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * (halfWidth + random.Range(35, 90) / 10f);
            float z = Mathf.Sin(angle) * (halfDepth + random.Range(30, 75) / 10f);
            float height = random.Range(12, 37) / 10f;
            if (i % 3 == 0 || run.battlefield == BattlefieldType.Ruins || run.battlefield == BattlefieldType.Cavern)
            {
                GameObject ridge = Primitive("DistantCliff", world.transform, PrimitiveType.Cube,
                    new Vector3(x, height * 0.35f - 0.1f, z),
                    new Vector3(random.Range(18, 42) / 10f, height, random.Range(15, 35) / 10f), rock);
                ridge.transform.localRotation = Quaternion.Euler(random.Range(-8, 9), random.Range(0, 180), random.Range(-8, 9));
            }
            else
            {
                if (run.battlefield == BattlefieldType.Forest &&
                    MeshyBiomePresentation.Spawn(MeshyBiomeKind.ForestTree, world.transform, worldLayer,
                        new Vector3(x * 1.2f, 0, z * 1.2f), i * 47f, (height + 1f) / 4.8f) != null) continue;
                Primitive("DistantTrunk", world.transform, PrimitiveType.Cylinder,
                    new Vector3(x, height * 0.42f, z), new Vector3(0.42f, height * 0.48f, 0.42f),
                    new Color(0.18f, 0.11f, 0.08f));
                Primitive("DistantCanopy", world.transform, PrimitiveType.Sphere,
                    new Vector3(x, height + 0.4f, z), new Vector3(2.0f, 1.15f, 1.75f), foliage);
            }
        }
    }

}
