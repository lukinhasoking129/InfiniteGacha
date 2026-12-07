using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// PreviewRenderer: cria uma câmera dedicada + RenderTexture + instancia o prefab3D em layer isolada
/// agora com opção de adicionar um rotator suave ao preview para girar horizontalmente.
public partial class PreviewRenderer : MonoBehaviour
{
    public static PreviewRenderer Instance { get; private set; }

    [Header("Layer")]
    [Tooltip("Nome da layer que será usada para isolar os objetos de preview. Crie essa layer em Edit > Project Settings > Tags and Layers.")]
    public string previewLayerName = "PreviewUI";

    [Header("World placement")]
    [Tooltip("Distância (em unidades mundo) entre previews posicionados para evitar que câmeras capturem outros modelos.")]
    public float worldSpacing = 8f;

    [Header("Camera framing")]
    [Tooltip("Fator vertical: 0 = olhar exatamente para o centro dos bounds; >0 eleva o look target.")]
    public float verticalOffsetFactor = 0f;

    [Header("Rotation")]
    [Tooltip("Velocidade de rotação do modelo de preview em graus por segundo. 0 = sem rotação.")]
    public float rotationSpeed = 15f;

    // lista de handles ativos (permite posicionar cada preview em offset único)
    readonly List<PreviewHandle> activeHandles = new List<PreviewHandle>();
    readonly Stack<int> freeSlots = new Stack<int>();
    int nextSlotIndex;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public class PreviewHandle
    {
        public RenderTexture rt;
        public Camera cam;
        public GameObject instance;
        public RawImage targetRaw;
        public Vector3 worldOffset;
        public int slotIndex;
    }

    public PreviewHandle CreatePreview(GameObject prefab3D, RawImage targetRaw, int size = 256, float modelScale = 1f, Color? bg = null)
    {
        if (prefab3D == null || targetRaw == null)
        {
            Debug.LogWarning("PreviewRenderer.CreatePreview: prefab3D ou targetRaw é null.");
            return null;
        }

        int previewLayer = LayerMask.NameToLayer(previewLayerName);
        if (previewLayer == -1)
        {
            Debug.LogWarning($"PreviewRenderer: layer '{previewLayerName}' não existe. Crie-a em Edit > Project Settings > Tags and Layers.");
            return null;
        }

        // Criar RenderTexture
        var rt = WorldRenderTarget.Create(size,size,"RT_preview_"+prefab3D.name,true);
        rt.name = $"RT_preview_{prefab3D.name}";
        // WorldRenderTarget configures mipmaps in its descriptor BEFORE Create.
        // Reassigning useMipMap on the created target logs an error on URP.

        // Criar camera dedicada como filho deste PreviewRenderer (organiza a cena)
        GameObject camGO = new GameObject($"PreviewCam_{prefab3D.name}_{activeHandles.Count}");
        camGO.transform.SetParent(transform, false);
        camGO.hideFlags = HideFlags.HideInHierarchy;
        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg ?? new Color(0,0,0,0);
        cam.targetTexture = rt;
        cam.cullingMask = 1 << previewLayer;
        cam.allowHDR = WorldRenderTarget.Hdr;
        cam.allowMSAA = true;
        cam.orthographic = false;
        cam.fieldOfView = 30f;
        cam.nearClipPlane = 0.01f;
        cam.farClipPlane = 100f;

        // Instanciar prefab (sem parent para evitar heranças)
        GameObject inst = Instantiate(prefab3D);
        inst.name = $"preview_{prefab3D.name}_{activeHandles.Count}";
        inst.transform.SetParent(null, true);

        // Aplica layer recursivamente
        SetLayerRecursively(inst, previewLayer);

        // Remove scripts se necessário (placeholder)
        RemoveRuntimeScripts(inst);

        // Desativa sombras
        var renderers = inst.GetComponentsInChildren<Renderer>(true);
        foreach (var r in renderers)
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        float safeScale = Mathf.Max(0.01f, modelScale);
        inst.transform.localScale *= safeScale;

        int slotIndex = freeSlots.Count > 0 ? freeSlots.Pop() : nextSlotIndex++;
        Vector3 offset = Vector3.right * (slotIndex * worldSpacing);

        // Centraliza os bounds reais do modelo no slot reservado.
        Bounds bounds = CalculateWorldBounds(inst);
        inst.transform.position += offset - bounds.center;
        bounds = CalculateWorldBounds(inst);

        FitCameraToBounds(cam, bounds);

        // Adiciona rotator se rotationSpeed != 0
        if (Mathf.Abs(rotationSpeed) > 0.0001f)
        {
            var rot = inst.AddComponent<PreviewRotator>();
            rot.speed = rotationSpeed;
            rot.axis = Vector3.up; // rotação horizontal
        }

        // Aplica RenderTexture ao RawImage do slot
        targetRaw.texture = rt;
        targetRaw.color = Color.white;
        targetRaw.material = null;

        var handle = new PreviewHandle
        {
            rt = rt,
            cam = cam,
            instance = inst,
            targetRaw = targetRaw,
            worldOffset = offset,
            slotIndex = slotIndex
        };

        activeHandles.Add(handle);

        GameRenderPipeline.ConfigureWorldCamera(cam,bg.HasValue && bg.Value.a>=.99f);
        GameLightingRig.Attach(cam,inst.transform,WorldLightPreset.Preview);
        Debug.Log($"PreviewRenderer: criado preview '{inst.name}' com offset {offset} (count={activeHandles.Count}).");

        return handle;
    }

    public PreviewHandle CreateHeroPreview(HeroInstance hero, RawImage targetRaw, int size = 256, float modelScale = 1f, Color? bg = null)
    {
        if (hero == null || targetRaw == null)
        {
            Debug.LogWarning("PreviewRenderer.CreateHeroPreview: herói ou RawImage é null.");
            return null;
        }
        int previewLayer = LayerMask.NameToLayer(previewLayerName);
        if (previewLayer == -1)
        {
            Debug.LogWarning($"PreviewRenderer: layer '{previewLayerName}' não existe.");
            return null;
        }
        var rt = WorldRenderTarget.Create(size,size,"RT_hero_"+hero.instanceId,true);
        GameObject camGO = new GameObject("PreviewCam_hero_" + activeHandles.Count);
        camGO.transform.SetParent(transform, false);
        camGO.hideFlags = HideFlags.HideInHierarchy;
        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bg ?? new Color(0, 0, 0, 0);
        cam.targetTexture = rt;
        cam.cullingMask = 1 << previewLayer;
        cam.allowHDR = WorldRenderTarget.Hdr; cam.allowMSAA = true; cam.fieldOfView = 30f;
        cam.nearClipPlane = 0.01f; cam.farClipPlane = 100f;

        Shader avatarShader = GameRenderPipeline.Toon;
        if (avatarShader == null) avatarShader = Resources.Load<Shader>("ArenaFlat");
        if (avatarShader == null) avatarShader = Shader.Find("Unlit/Color");
        int slotIndex = freeSlots.Count > 0 ? freeSlots.Pop() : nextSlotIndex++;
        Vector3 offset = Vector3.right * (slotIndex * worldSpacing);
        GameObject inst = new GameObject("preview_hero_" + hero.instanceId);
        inst.layer = previewLayer;
        GameObject avatar = ProceduralAvatarFactory.Build(hero, inst.transform, previewLayer, avatarShader);
        avatar.transform.localScale *= Mathf.Max(0.01f, modelScale);
        Bounds avatarBounds = CalculateWorldBounds(avatar);
        avatar.transform.localPosition -= avatarBounds.center;
        inst.transform.position = offset;
        ProceduralAvatarMotion motion = avatar.GetComponent<ProceduralAvatarMotion>();
        if (motion != null) motion.CaptureRestTransform();
        Bounds bounds = CalculateWorldBounds(inst);
        FitHeroCamera(cam, bounds);
        if (Mathf.Abs(rotationSpeed) > 0.0001f)
        {
            PreviewRotator rotator = inst.AddComponent<PreviewRotator>();
            rotator.speed = rotationSpeed; rotator.axis = Vector3.up;
        }
        targetRaw.texture = rt; targetRaw.color = Color.white; targetRaw.material = null;
        var handle = new PreviewHandle { rt = rt, cam = cam, instance = inst, targetRaw = targetRaw,
            worldOffset = offset, slotIndex = slotIndex };
        activeHandles.Add(handle);
        GameRenderPipeline.ConfigureWorldCamera(cam,bg.HasValue && bg.Value.a>=.99f);
        GameLightingRig.Attach(cam,inst.transform,WorldLightPreset.Preview);
        return handle;
    }

    public PreviewHandle CreateIselPreview(RawImage targetRaw, int size = 320)
    {
        if (targetRaw == null) return null;
        int previewLayer = LayerMask.NameToLayer(previewLayerName);
        if (previewLayer == -1) return null;
        var rt = WorldRenderTarget.Create(size,size,"RT_Isel",true);
        GameObject camGO = new GameObject("PreviewCam_Isel_" + activeHandles.Count);
        camGO.transform.SetParent(transform, false); camGO.hideFlags = HideFlags.HideInHierarchy;
        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.015f, 0.04f, 0.07f, 1);
        cam.targetTexture = rt; cam.cullingMask = 1 << previewLayer;
        cam.allowHDR = WorldRenderTarget.Hdr; cam.allowMSAA = true; cam.nearClipPlane = 0.01f; cam.farClipPlane = 100f;
        int slotIndex = freeSlots.Count > 0 ? freeSlots.Pop() : nextSlotIndex++;
        Vector3 offset = Vector3.right * (slotIndex * worldSpacing);
        GameObject inst = new GameObject("preview_Isel"); inst.layer = previewLayer;
        ProceduralFairyFactory.BuildIsel(inst.transform, previewLayer);
        Bounds initial = CalculateWorldBounds(inst);
        inst.transform.position += offset - initial.center;
        Bounds bounds = CalculateWorldBounds(inst);
        FitHeroCamera(cam, bounds);
        targetRaw.texture = rt; targetRaw.color = Color.white; targetRaw.material = null;
        var handle = new PreviewHandle { rt = rt, cam = cam, instance = inst, targetRaw = targetRaw,
            worldOffset = offset, slotIndex = slotIndex };
        activeHandles.Add(handle);
        GameRenderPipeline.ConfigureWorldCamera(cam,true);
        GameLightingRig.Attach(cam,inst.transform,WorldLightPreset.Preview);
        return handle;
    }

    public void ReleasePreview(PreviewHandle handle)
    {
        if (handle == null) return;

        if (handle.targetRaw != null && handle.targetRaw.texture == handle.rt)
            handle.targetRaw.texture = null;

        if (handle.cam != null) { handle.cam.enabled = false; Destroy(handle.cam.gameObject); }
        if (handle.instance != null) { handle.instance.SetActive(false); Destroy(handle.instance); }
        if (handle.rt != null)
        {
            handle.rt.Release();
            Destroy(handle.rt);
        }

        if (activeHandles.Contains(handle))
        {
            activeHandles.Remove(handle);
            freeSlots.Push(handle.slotIndex);
        }

        Debug.Log($"PreviewRenderer: liberado preview, remaining handles: {activeHandles.Count}");
    }

    public bool IsFullyFramed(PreviewHandle handle, float padding = 0.015f)
    {
        if (handle == null || handle.cam == null || handle.instance == null) return false;
        Bounds bounds = CalculateWorldBounds(handle.instance);
        Vector3 min = bounds.min, max = bounds.max;
        for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++) for (int z = 0; z < 2; z++)
        {
            Vector3 point = new Vector3(x == 0 ? min.x : max.x, y == 0 ? min.y : max.y, z == 0 ? min.z : max.z);
            Vector3 viewport = handle.cam.WorldToViewportPoint(point);
            if (viewport.z <= 0 || viewport.x < padding || viewport.x > 1f - padding || viewport.y < padding || viewport.y > 1f - padding)
                return false;
        }
        return true;
    }

    public static Bounds CalculateWorldBounds(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>(true);
        Bounds total = new Bounds();
        bool inited = false;
        foreach (var r in rends)
        {
            if (!r.gameObject.activeInHierarchy || !r.enabled) continue;
            if (!inited)
            {
                total = r.bounds;
                inited = true;
            }
            else total.Encapsulate(r.bounds);
        }
        return inited ? total : new Bounds(go.transform.position, Vector3.zero);
    }

    void FitCameraToBounds(Camera cam, Bounds bounds)
    {
        if (cam == null) return;

        if (bounds.size.sqrMagnitude < 0.0001f)
        {
            cam.transform.position = bounds.center + new Vector3(0, 0, -2f);
            cam.transform.rotation = Quaternion.identity;
            return;
        }

        float maxSize = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        float fov = cam.fieldOfView;
        float distance = maxSize / (2f * Mathf.Tan(Mathf.Deg2Rad * fov * 0.5f));
        distance *= 1.2f;

        Vector3 lookTarget = bounds.center + Vector3.up * (bounds.size.y * verticalOffsetFactor);

        cam.transform.position = lookTarget + Vector3.back * distance;
        cam.transform.LookAt(lookTarget);
    }

    void FitHeroCamera(Camera cam, Bounds bounds)
    {
        if (cam == null) return;
        Vector3 lookTarget = bounds.center + Vector3.up * bounds.size.y * 0.025f;
        cam.orthographic = true;
        cam.orthographicSize = Mathf.Max(bounds.extents.y, bounds.extents.x / Mathf.Max(0.1f, cam.aspect)) * 1.28f;
        cam.transform.position = lookTarget + Vector3.back * (bounds.extents.z + 6f);
        cam.transform.LookAt(lookTarget);
    }

    void SetLayerRecursively(GameObject obj, int layer)
    {
        if (obj == null) return;
        obj.layer = layer;
        foreach (Transform t in obj.transform)
            SetLayerRecursively(t.gameObject, layer);
    }

    void RemoveRuntimeScripts(GameObject go)
    {
        // Intencionalmente vazio por segurança.
    }

    void OnDestroy()
    {
        // Copia a lista porque ReleasePreview a modifica.
        var handles = new List<PreviewHandle>(activeHandles);
        foreach (PreviewHandle handle in handles)
            ReleasePreview(handle);

        if (Instance == this)
            Instance = null;
    }
}
