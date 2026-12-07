using System;
using System.IO;
using UnityEngine;

public static partial class V1041PlayModeChecks
{
    static void CaptureFamilies(GameObject root, GameObject[] avatars)
    {
        var cameraNode = new GameObject("V1041Camera"); var camera = cameraNode.AddComponent<Camera>();
        var lightNode = new GameObject("V1041Light"); var light = lightNode.AddComponent<Light>();
        var priorAmbient = RenderSettings.ambientLight; var priorMode = RenderSettings.ambientMode;
        var legacyRoot = new GameObject("V1041LegacyComparison"); legacyRoot.transform.SetParent(root.transform, false);
        try
        {
            light.type = LightType.Directional; light.intensity = 1.2f; light.cullingMask = 1 << 29;
            lightNode.transform.rotation = Quaternion.Euler(35, -25, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.36f, .39f, .43f);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.1f, .14f, .2f);
            camera.cullingMask = 1 << 29; camera.orthographic = true; camera.nearClipPlane = .01f; camera.farClipPlane = 40;
            camera.orthographicSize = 3.5f; camera.transform.position = new Vector3(.3f, 2.8f, -13);
            camera.transform.LookAt(new Vector3(0, 1.1f, 0));
            Capture(camera, new Vector2Int(1920, 1080), "families-after");
            MeshyWeaponPresentation.UseLegacyForComparison = true;
            for (int i = 0; i < 6; i++) { Build(Sample(i), legacyRoot.transform, i); avatars[i].SetActive(false); }
            Capture(camera, new Vector2Int(1920, 1080), "families-before");
            MeshyWeaponPresentation.UseLegacyForComparison = false; legacyRoot.SetActive(false);
            // Same gallery pose/light/camera above. Closeups are separate fixtures,
            // framed for the union of idle and action bounds, not gameplay cameras.
            foreach (int index in new[] { 2, 3 })
            {
                var avatar = avatars[index]; avatar.SetActive(true); var position = avatar.transform.localPosition;
                avatar.transform.localPosition = Vector3.zero;
                var view = avatar.GetComponent<ModularCharacterView>();
                string motion = ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(Weapons[index]));
                Bounds bounds = new Bounds(Vector3.up, Vector3.zero);
                foreach (float phase in new[] { -.1f, .15f, .45f, .7f })
                {
                    view.Sample(phase < 0 ? "Idle" : motion, phase < 0 ? .2f : phase);
                    foreach (var renderer in avatar.GetComponentsInChildren<Renderer>()) if (renderer.enabled) bounds.Encapsulate(renderer.bounds);
                }
                // Polearms point toward the gallery camera: inspect their shaft
                // from the side instead of mistaking foreshortening for truncation.
                camera.transform.position = bounds.center + (index == 2 ? new Vector3(4.5f, .6f, -1.2f) : new Vector3(-2, .4f, -4.5f));
                camera.transform.LookAt(bounds.center);
                camera.orthographicSize = Mathf.Max(1.6f, bounds.size.magnitude * .6f);
                view.Sample("Idle", .2f); Capture(camera, new Vector2Int(1024, 1024), Weapons[index] + "-grip");
                if (index == 2) { view.Sample(motion, .45f); Capture(camera, new Vector2Int(1024, 1024), "Javelin-action"); }
                view.Sample("Idle", .2f); avatar.transform.localPosition = position; avatar.SetActive(false);
            }
        }
        finally
        {
            MeshyWeaponPresentation.UseLegacyForComparison = false;
            foreach (var avatar in avatars) avatar.SetActive(true);
            RenderSettings.ambientLight = priorAmbient; RenderSettings.ambientMode = priorMode;
            UnityEngine.Object.DestroyImmediate(legacyRoot); UnityEngine.Object.DestroyImmediate(cameraNode); UnityEngine.Object.DestroyImmediate(lightNode);
        }
    }
    static void Capture(Camera camera, Vector2Int size, string name)
    {
        var target = new RenderTexture(size.x, size.y, 24) { name = "V1041CaptureTarget" };
        var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false); var previous = RenderTexture.active;
        try
        {
            target.Create(); camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0, false); image.Apply();
            var pixels = image.GetPixels32(); var background = pixels[0]; int visible = 0, magenta = 0;
            foreach (var pixel in pixels)
            { if (Math.Abs(pixel.r - background.r) + Math.Abs(pixel.g - background.g) + Math.Abs(pixel.b - background.b) > 40) visible++;
                if (pixel.r > 220 && pixel.b > 220 && pixel.g < 30) magenta++; }
            Check(visible > pixels.Length / 300, "Empty capture " + name);
            Check(magenta < pixels.Length / 1000, "Missing shader " + name);
            File.WriteAllBytes(Folder + "/" + name + ".png", image.EncodeToPNG());
        }
        finally
        { camera.targetTexture = null; RenderTexture.active = previous; target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); }
    }
}
