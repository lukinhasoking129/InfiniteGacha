using System;
using System.IO;
using UnityEngine;

public static partial class V104PlayModeChecks
{
    static void CaptureWeapons(GameObject root, GameObject[] avatars)
    {
        var positions = new Vector3[avatars.Length];
        for (int i = 0; i < avatars.Length; i++) positions[i] = avatars[i].transform.localPosition;
        var cameraNode = new GameObject("V104GalleryCamera"); var camera = cameraNode.AddComponent<Camera>();
        var lightNode = new GameObject("V104GalleryLight"); var light = lightNode.AddComponent<Light>();
        var priorAmbient = RenderSettings.ambientLight; var priorMode = RenderSettings.ambientMode;
        try
        {
            light.type = LightType.Directional; light.intensity = 1.2f; light.cullingMask = 1 << 29;
            lightNode.transform.rotation = Quaternion.Euler(35, -25, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.36f, .39f, .43f);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.10f, .14f, .20f);
            camera.cullingMask = 1 << 29; camera.orthographic = true; camera.nearClipPlane = .01f; camera.farClipPlane = 40;
            camera.orthographicSize = 3.3f; camera.transform.position = new Vector3(.3f, 2.8f, -13);
            camera.transform.LookAt(new Vector3(0, 1.1f, 0));
            foreach (var size in new[] { new Vector2Int(1366, 768), new Vector2Int(1920, 1080), new Vector2Int(2520, 1080), new Vector2Int(2556, 1179), new Vector2Int(2360, 1640) })
                Capture(camera, size, "six-weapons-" + size.x + "x" + size.y);
            for (int i = 0; i < 6; i++)
            {
                foreach (var avatar in avatars) avatar.SetActive(avatar == avatars[i]);
                avatars[i].transform.localPosition = Vector3.zero;
                camera.orthographicSize = 1.6f; camera.transform.position = new Vector3(-2.0f, 1.5f, -4.5f);
                camera.transform.LookAt(new Vector3(0, 1.1f, 0));
                var view = avatars[i].GetComponent<ModularCharacterView>();
                string motion = ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(MeshyWeaponsBuilder.Weapons[i]));
                FitSamples(camera, avatars[i], view, motion);
                view.Sample("Idle", .2f);
                Capture(camera, new Vector2Int(1024, 1024), MeshyWeaponsBuilder.Names[i] + "-idle");
                foreach (float phase in new[] { .15f, .45f, .70f })
                { view.Sample(motion, phase); Capture(camera, new Vector2Int(1024, 1024), MeshyWeaponsBuilder.Names[i] + "-action-" + phase.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); }
                view.Sample("Idle", .2f);
                // Same person, pose, camera and light. Only the visual replacement is disabled.
                var unit = V104DomainChecks.Sample(MeshyWeaponsBuilder.Weapons[i]);
                MeshyWeaponPresentation.UseLegacyForComparison = true;
                var old = ProceduralAvatarFactory.Build(unit, root.transform, 29);
                try
                {
                    avatars[i].SetActive(false); old.GetComponent<ModularCharacterView>().enabled = false;
                    old.GetComponent<ProceduralAvatarMotion>().enabled = false; old.GetComponent<ModularCharacterView>().Sample("Idle", .2f);
                    foreach (var group in old.GetComponentsInChildren<LODGroup>(true)) if (group.enabled) group.ForceLOD(0);
                    Capture(camera, new Vector2Int(1024, 1024), MeshyWeaponsBuilder.Names[i] + "-before");
                }
                finally { UnityEngine.Object.DestroyImmediate(old); MeshyWeaponPresentation.UseLegacyForComparison = false; avatars[i].SetActive(true); }
            }
            foreach (var avatar in avatars) avatar.SetActive(false);
            foreach (var race in new[] { HeroRace.Dwarf, HeroRace.Draconid })
            {
                var unit = V104DomainChecks.Sample(HeroWeapon.Spear, race);
                var avatar = ProceduralAvatarFactory.Build(unit, root.transform, 29);
                try { avatar.GetComponent<ModularCharacterView>().enabled = false; avatar.GetComponent<ProceduralAvatarMotion>().enabled = false;
                    avatar.GetComponent<ModularCharacterView>().Sample("Idle", .2f); Capture(camera, new Vector2Int(1024, 1024), "race-" + race); }
                finally { UnityEngine.Object.DestroyImmediate(avatar); }
            }
            var rider = ProceduralAvatarFactory.Build(V104DomainChecks.Sample(HeroWeapon.Spear, HeroRace.Human, true), root.transform, 29);
            try { camera.orthographicSize = 2.0f; camera.transform.LookAt(new Vector3(0, 1.5f, 0));
                rider.GetComponent<ModularCharacterView>().enabled = false; rider.GetComponent<ProceduralAvatarMotion>().enabled = false;
                rider.GetComponent<ModularCharacterView>().Sample("Idle", .2f); Capture(camera, new Vector2Int(1024, 1024), "mounted-spear"); }
            finally { UnityEngine.Object.DestroyImmediate(rider); }
        }
        finally
        { for (int i = 0; i < avatars.Length; i++) { avatars[i].transform.localPosition = positions[i]; avatars[i].SetActive(true); }
            RenderSettings.ambientLight = priorAmbient; RenderSettings.ambientMode = priorMode;
            UnityEngine.Object.DestroyImmediate(cameraNode); UnityEngine.Object.DestroyImmediate(lightNode); }
    }
    // A single comparable camera for idle, all action samples and the old visual.
    // This is a capture fixture adjustment, not a change to gameplay/preview cameras.
    static void FitSamples(Camera camera, GameObject avatar, ModularCharacterView view, string motion)
    {
        Bounds bounds = new Bounds(avatar.transform.position + Vector3.up, Vector3.zero);
        foreach (float phase in new[] { -.1f, .15f, .45f, .70f })
        {
            view.Sample(phase < 0 ? "Idle" : motion, phase < 0 ? .2f : phase);
            foreach (var renderer in avatar.GetComponentsInChildren<Renderer>())
                if (renderer.enabled) bounds.Encapsulate(renderer.bounds);
        }
        camera.transform.position = bounds.center + new Vector3(-2, .4f, -4.5f);
        camera.transform.LookAt(bounds.center);
        float extent = 1.6f;
        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = bounds.center + Vector3.Scale(bounds.extents,
                new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
            Vector3 local = camera.transform.InverseTransformPoint(corner);
            extent = Mathf.Max(extent, Mathf.Abs(local.x) * 1.12f, Mathf.Abs(local.y) * 1.12f);
        }
        camera.orthographicSize = extent;
    }
    static void Capture(Camera camera, Vector2Int size, string name)
    {
        var target = new RenderTexture(size.x, size.y, 24) { name = "V104CaptureTarget" }; var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        var previous = RenderTexture.active;
        try
        {
            target.Create(); camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0, false); image.Apply();
            var pixels = image.GetPixels32(); var background = pixels[0]; int visible = 0, magenta = 0;
            foreach (var pixel in pixels)
            { if (Math.Abs(pixel.r - background.r) + Math.Abs(pixel.g - background.g) + Math.Abs(pixel.b - background.b) > 40) visible++;
                if (pixel.r > 220 && pixel.b > 220 && pixel.g < 30) magenta++; }
            Check(visible > pixels.Length / 300, "Capture is empty " + name);
            Check(magenta < pixels.Length / 1000, "Possible missing shader " + name);
            File.WriteAllBytes(Folder + "/" + name + ".png", image.EncodeToPNG());
        }
        finally { camera.targetTexture = null; RenderTexture.active = previous; target.Release();
            UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); }
    }
}
