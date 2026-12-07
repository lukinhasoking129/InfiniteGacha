using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusWorldView
{
    readonly Dictionary<Color, Material> staticColorMaterials = new Dictionary<Color, Material>();
    readonly Dictionary<Color, Material> buildingColorMaterials = new Dictionary<Color, Material>();

    void BuildResidentShadow(Transform parent)
    {
        var shadow = Primitive("Shadow", parent, PrimitiveType.Cylinder, new Vector3(0, 0.025f, 0),
            new Vector3(0.5f, 0.018f, 0.5f), new Color(0.025f, 0.035f, 0.04f));
        if (!WorldRenderTarget.BaselineComparison && GameRenderPipeline.IsUrp) shadow.GetComponent<Renderer>().sharedMaterial = ContactShadowMaterial();
    }

    TextMesh BuildLabel(Transform parent, string heroName, string activity)
    {
        GameObject labelObject = new GameObject("ResidentLabel");
        labelObject.layer = worldLayer;
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = new Vector3(0, 2.25f, 0);
        labelObject.transform.localRotation = Quaternion.Euler(35f, 0, 0);
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = heroName + "\n" + activity;
        label.anchor = TextAnchor.LowerCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = 48;
        label.characterSize = 0.032f;
        label.color = new Color(0.90f, 0.97f, 1f);
        label.GetComponent<Renderer>().enabled = false; // Screen-space HUD owns label presentation.
        return label;
    }

    GameObject Primitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale,
        Color color, bool shareMaterial = true)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = objectName;
        obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.sharedMaterial = Material(color, null, Vector2.one, parent, shareMaterial);
        renderer.shadowCastingMode = !WorldRenderTarget.BaselineComparison && scale.y > .15f ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = !WorldRenderTarget.BaselineComparison;
        Collider collider = obj.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return obj;
    }

    GameObject MeshPrimitive(string objectName, Transform parent, Mesh mesh, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = new GameObject(objectName, typeof(MeshFilter), typeof(MeshRenderer));
        obj.layer = worldLayer;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = Material(color, null, Vector2.one, parent, true);
        renderer.shadowCastingMode = WorldRenderTarget.BaselineComparison ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On;
        renderer.receiveShadows = !WorldRenderTarget.BaselineComparison;
        return obj;
    }

    Mesh GetHipRoofMesh()
    {
        if (hipRoofMesh != null) return hipRoofMesh;
        var vertices = new List<Vector3>
        {
            new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 1), new Vector3(-1, 0, 1),
            new Vector3(0, 1, 0)
        };
        var triangles = new List<int>
        {
            0, 4, 1, 1, 4, 2, 2, 4, 3, 3, 4, 0,
            0, 1, 2, 0, 2, 3
        };
        hipRoofMesh = new Mesh { name = "AnimeHipRoofMesh" };
        hipRoofMesh.SetVertices(vertices);
        hipRoofMesh.SetTriangles(triangles, 0);
        hipRoofMesh.RecalculateNormals();
        hipRoofMesh.RecalculateBounds();
        return hipRoofMesh;
    }

    GameObject GlowPrimitive(string objectName, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale,
        Color color, float intensity)
    {
        // Emission and rim are modified below: this material must not be shared.
        GameObject obj = Primitive(objectName, parent, type, position, scale, color, false);
        Renderer renderer = obj.GetComponent<Renderer>();
        Material material = renderer == null ? null : renderer.sharedMaterial;
        if (material != null)
        {
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color);
            if (material.HasProperty("_Emission")) material.SetFloat("_Emission", intensity);
            if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.55f);
        }
        bool floating = objectName.Contains("Orb") || objectName.Contains("Crystal") || objectName.Contains("Rune") || objectName.Contains("Sigil");
        if (floating)
            obj.AddComponent<AnimeWorldMotion>().Configure(0.035f, 0.035f, 14f, StableHash(objectName) * 0.0007f);
        return obj;
    }

    Material Material(Color color, Texture texture, Vector2 textureScale,
        Transform owner = null, bool share = false)
    {
        Dictionary<Color, Material> pool = null;
        if (share && texture == null && textureScale == Vector2.one)
        {
            bool building = buildingRoot != null && owner != null &&
                (owner == buildingRoot || owner.IsChildOf(buildingRoot));
            pool = building ? buildingColorMaterials : staticColorMaterials;
            if (pool.TryGetValue(color, out Material existing) && existing != null) return existing;
        }
        Material material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.18f, 0.22f, 0.34f, 1f));
        if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.Lerp(color, new Color(0.30f, 0.82f, 1f), 0.42f));
        if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", 0.22f);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.012f, 0.020f, 0.045f, 1f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", texture != null ? 0f : 0.011f);
        if (material.HasProperty("_MainTex"))
        {
            material.SetTexture("_MainTex", texture != null ? texture : Texture2D.whiteTexture);
            material.SetTextureScale("_MainTex", textureScale);
            if (texture != null)
            {
                if (material.HasProperty("_Brightness")) material.SetFloat("_Brightness", 1.48f);
                if (material.HasProperty("_TextureLift")) material.SetFloat("_TextureLift", 0.12f);
            }
        }
        materials.Add(material);
        if (pool != null) pool[color] = material;
        return material;
    }

    static Mesh DodecagonMesh(float radius, float depth)
    {
        var vertices = new List<Vector3> { Vector3.zero, Vector3.down * depth };
        var uv = new List<Vector2> { new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f) };
        for (int i = 0; i < 12; i++)
        {
            Vector3 point = RingPoint(radius, i);
            vertices.Add(point);
            uv.Add(new Vector2(point.x / radius * 0.5f + 0.5f, point.z / radius * 0.5f + 0.5f));
        }
        for (int i = 0; i < 12; i++)
        {
            Vector3 point = RingPoint(radius, i) + Vector3.down * depth;
            vertices.Add(point);
            uv.Add(new Vector2((float)i / 12f, 0f));
        }
        var triangles = new List<int>();
        for (int i = 0; i < 12; i++)
        {
            int next = (i + 1) % 12;
            // Top faces must point upward toward the elevated camera; the
            // previous winding generated downward normals and could cull them.
            triangles.Add(0); triangles.Add(2 + next); triangles.Add(2 + i);
            triangles.Add(1); triangles.Add(14 + i); triangles.Add(14 + next);
            triangles.Add(2 + i); triangles.Add(14 + i); triangles.Add(2 + next);
            triangles.Add(2 + next); triangles.Add(14 + i); triangles.Add(14 + next);
        }
        var mesh = new Mesh { name = "NexusDodecagonMesh" };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Vector3 RingPoint(float radius, int index)
    {
        float angle = (index * 30f + 15f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
    }

    static int StableHash(string value)
    {
        unchecked
        {
            int hash = 23;
            if (!string.IsNullOrEmpty(value)) foreach (char character in value) hash = hash * 31 + character;
            return hash;
        }
    }

    static int Positive(int value) => value == int.MinValue ? int.MaxValue : Math.Abs(value);

    void ClearResidents()
    {
        foreach (Resident resident in residents)
            if (resident.root != null) Destroy(resident.root);
        residents.Clear();
    }

    void OnDestroy()
    {
        ReleaseLivingEnvironment();
        if (screenLabelRoot != null) Destroy(screenLabelRoot.gameObject);
        screenLabels.Clear(); labelNames.Clear();
        ClearResidents();
        if (target != null && target.texture == renderTexture) target.texture = null;
        if (worldCamera != null) worldCamera.targetTexture = null;
        if (renderTexture != null) { renderTexture.Release(); Destroy(renderTexture); }
        if (world != null) Destroy(world);
        if (hipRoofMesh != null) Destroy(hipRoofMesh);
        if (memorialStoneMesh != null) Destroy(memorialStoneMesh);
        if (memorialArchMesh != null) Destroy(memorialArchMesh);
        foreach (var mesh in settlementMeshes.Values) if (mesh != null) Destroy(mesh);
        settlementMeshes.Clear();
        foreach (Material material in materials) if (material != null) Destroy(material);
        materials.Clear();
        staticColorMaterials.Clear();
        buildingColorMaterials.Clear();
        lightingMaterials.Clear();
    }
}
