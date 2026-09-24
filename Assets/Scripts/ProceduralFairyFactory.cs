using UnityEngine;

/// <summary>Visual procedural exclusivo de Isel, a administradora do Nexus.</summary>
public static class ProceduralFairyFactory
{
    public static GameObject BuildIsel(Transform parent, int layer, Shader requestedShader = null)
    {
        Shader shader = requestedShader != null ? requestedShader : Resources.Load<Shader>("AnimeToon") ?? Resources.Load<Shader>("ArenaFlat");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        GameObject root = new GameObject("Isel_FadaAdministradora");
        root.layer = layer; root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        Material skin = owner.Make(shader, new Color(0.98f, 0.80f, 0.70f));
        Material hair = owner.Make(shader, new Color(0.72f, 0.92f, 1f));
        Material dress = owner.Make(shader, new Color(0.16f, 0.52f, 0.78f));
        Material light = owner.Make(shader, new Color(0.45f, 0.95f, 1f));
        Material dark = owner.Make(shader, new Color(0.06f, 0.12f, 0.24f));

        Part("Body", root.transform, PrimitiveType.Capsule, new Vector3(0, 0.86f, 0), new Vector3(0.32f, 0.43f, 0.25f), dress, layer);
        Transform head = Part("Head", root.transform, PrimitiveType.Sphere, new Vector3(0, 1.53f, 0), new Vector3(0.52f, 0.54f, 0.48f), skin, layer).transform;
        Part("Hair", head, PrimitiveType.Sphere, new Vector3(0, 0.18f, 0.04f), new Vector3(0.55f, 0.30f, 0.50f), hair, layer);
        Part("EyeL", head, PrimitiveType.Sphere, new Vector3(-0.13f, 0.02f, -0.235f), new Vector3(0.085f, 0.10f, 0.05f), dark, layer);
        Part("EyeR", head, PrimitiveType.Sphere, new Vector3(0.13f, 0.02f, -0.235f), new Vector3(0.085f, 0.10f, 0.05f), dark, layer);
        Part("CrownCrystal", head, PrimitiveType.Cube, new Vector3(0, 0.42f, 0), new Vector3(0.12f, 0.28f, 0.12f), light, layer).transform.localRotation = Quaternion.Euler(0, 0, 45);
        Part("ArmL", root.transform, PrimitiveType.Capsule, new Vector3(-0.29f, 0.98f, 0), new Vector3(0.10f, 0.28f, 0.10f), skin, layer).transform.localRotation = Quaternion.Euler(0, 0, -24);
        Part("ArmR", root.transform, PrimitiveType.Capsule, new Vector3(0.29f, 0.98f, 0), new Vector3(0.10f, 0.28f, 0.10f), skin, layer).transform.localRotation = Quaternion.Euler(0, 0, 24);

        Transform wingL = new GameObject("WingLJoint").transform;
        wingL.gameObject.layer = layer; wingL.SetParent(root.transform, false); wingL.localPosition = new Vector3(-0.23f, 1.05f, 0.18f);
        Transform wingR = new GameObject("WingRJoint").transform;
        wingR.gameObject.layer = layer; wingR.SetParent(root.transform, false); wingR.localPosition = new Vector3(0.23f, 1.05f, 0.18f);
        Part("WingL", wingL, PrimitiveType.Sphere, new Vector3(-0.28f, 0.18f, 0), new Vector3(0.16f, 0.48f, 0.06f), light, layer);
        Part("WingR", wingR, PrimitiveType.Sphere, new Vector3(0.28f, 0.18f, 0), new Vector3(0.16f, 0.48f, 0.06f), light, layer);
        wingL.localRotation = Quaternion.Euler(0, 0, 28); wingR.localRotation = Quaternion.Euler(0, 0, -28);
        GameObject halo = Part("NexusHalo", root.transform, PrimitiveType.Cylinder, new Vector3(0, 0.30f, 0), new Vector3(0.52f, 0.018f, 0.52f), light, layer);
        halo.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        FairyHoverMotion motion = root.AddComponent<FairyHoverMotion>();
        motion.Initialize(wingL, wingR);
        return root;
    }

    static GameObject Part(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material, int layer)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name; part.layer = layer; part.transform.SetParent(parent, false);
        part.transform.localPosition = position; part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>(); if (collider != null) Object.Destroy(collider);
        return part;
    }
}

public sealed class FairyHoverMotion : MonoBehaviour
{
    Transform leftWing, rightWing;
    Vector3 restPosition;
    Quaternion leftRest, rightRest;

    public void Initialize(Transform left, Transform right)
    {
        leftWing = left; rightWing = right; restPosition = transform.localPosition;
        leftRest = left.localRotation; rightRest = right.localRotation;
    }

    void Update()
    {
        float clock = Time.unscaledTime;
        transform.localPosition = restPosition + Vector3.up * (0.04f + Mathf.Sin(clock * 2.2f) * 0.04f);
        transform.localRotation = Quaternion.Euler(0, Mathf.Sin(clock * 0.7f) * 6f, Mathf.Sin(clock * 1.3f) * 1.5f);
        float flap = Mathf.Sin(clock * 11f) * 22f;
        if (leftWing != null) leftWing.localRotation = leftRest * Quaternion.Euler(0, flap, 0);
        if (rightWing != null) rightWing.localRotation = rightRest * Quaternion.Euler(0, -flap, 0);
    }
}
