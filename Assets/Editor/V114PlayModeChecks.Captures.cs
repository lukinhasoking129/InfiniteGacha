using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class V114PlayModeChecks
{
    static Bounds VisibleBounds(GameObject avatar)
    {
        var visible = avatar.GetComponentsInChildren<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
        var bounds = visible[0].bounds; foreach (var r in visible) bounds.Encapsulate(r.bounds); return bounds;
    }
    static void CaptureWeapon(GameObject avatar, HeroWeapon weapon, bool female, string action)
    {
        var root = new GameObject("V114GalleryCamera");
        var camera = root.AddComponent<Camera>(); camera.enabled = false; camera.cullingMask = 1 << 29;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.045f, .063f, .095f);
        camera.nearClipPlane = .01f; camera.farClipPlane = 40; camera.orthographic = true;
        GameRenderPipeline.ConfigureWorldCamera(camera, true); GameLightingRig.Attach(camera, root.transform, WorldLightPreset.Preview);
        var view = avatar.GetComponent<ModularCharacterView>(); GameObject previous = null;
        try
        {
            view.Sample("Idle", .2f); var union = VisibleBounds(avatar);
            foreach (float phase in new[] { .12f, .3f, .5f, .7f }) { view.Sample(action, phase); union.Encapsulate(VisibleBounds(avatar)); }
            camera.transform.position = union.center + new Vector3(4.5f, .6f, -6);
            camera.transform.LookAt(union.center); camera.orthographicSize = Mathf.Max(1.2f, union.size.magnitude * .56f);
            string name = weapon + (female ? "-Female" : "-Male");
            view.Sample("Idle", .2f); Capture(camera, name + "-Idle", 1280, 720);
            view.Sample(action, .3f); Capture(camera, name + "-Action", 1280, 720);
            // Controlled comparison preserves the prior family renderer, not a different light/camera.
            MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = true;
            previous = Avatar(weapon, female, avatar.transform.parent); previous.GetComponent<ModularCharacterView>().Sample("Idle", .2f);
            avatar.SetActive(false); Capture(camera, name + "-Before", 1280, 720);
            MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false;
            previous.SetActive(false); avatar.SetActive(true);
            view.Sample("Idle", .2f);
            // Detailed material/grip view from the side, framed around the whole weapon.
            var exact = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
            var weaponBounds = exact.GetComponentsInChildren<MeshRenderer>().First().bounds;
            camera.transform.position = weaponBounds.center + new Vector3(4, .5f, -.7f);
            camera.transform.LookAt(weaponBounds.center); camera.orthographicSize = Mathf.Max(.5f, weaponBounds.size.magnitude * .6f);
            Capture(camera, name + "-Grip", 1280, 720);
        }
        finally
        {
            MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false; avatar.SetActive(true);
            if (previous != null) UnityEngine.Object.DestroyImmediate(previous);
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
    static void Capture(Camera camera, string label, int width, int height)
    {
        var target = WorldRenderTarget.Create(width, height, "V114Capture"); var previous = camera.targetTexture;
        var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
        try
        {
            camera.targetTexture = target; camera.aspect = (float)width / height; camera.Render(); WorldTextureReadback.Into(target, image);
            var pixels = image.GetPixels32(); Check(pixels.Max(p => p.r) - pixels.Min(p => p.r) > 40, "Empty capture " + label);
            Check(pixels.Count(p => p.r > 235 && p.b > 235 && p.g < 30) < pixels.Length / 1000, "Missing shader " + label);
            File.WriteAllBytes(Folder + "/" + label + "-" + width + "x" + height + ".png", image.EncodeToPNG());
        }
        finally { camera.targetTexture = previous; target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); }
    }
}

