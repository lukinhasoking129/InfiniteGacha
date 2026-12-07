using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;

public static partial class V115PlayModeChecks
{
    static Bounds VisibleBounds(GameObject avatar)
    {
        var visible = avatar.GetComponentsInChildren<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
        var bounds = visible[0].bounds; foreach (var r in visible) bounds.Encapsulate(r.bounds); return bounds;
    }
    static IEnumerator CaptureWeapon(GameObject avatar, HeroWeapon weapon, bool female, string action)
    {
        var root = new GameObject("V115GalleryCamera");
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
            string name = (weapon == HeroWeapon.Falchion ? "Falcata" : weapon.ToString()) + (female ? "-Female" : "-Male");
            if(SessionState.GetInt(Part,0)==3)
            {
                foreach(var size in new[] {new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
                    yield return CaptureFrame(camera,name+"-Aspect",size.x,size.y);
                yield break;
            }
            if(SessionState.GetInt(Part,0)==2)
            {
                view.Sample(action,.3f);
                yield return CaptureFrame(camera,name+"-High",2560,1440); yield return CaptureFrame(camera,name+"-High",3840,2160);
                yield break;
            }
            view.Sample("Idle", .2f); yield return CaptureFrame(camera, name + "-Idle", 1280, 720);
            view.Sample(action, .3f); yield return CaptureFrame(camera, name + "-Action", 1280, 720);
            // Controlled comparison preserves the prior family renderer, not a different light/camera.
            MeshyTenWeaponsPresentation.UsePreviousForComparison = true;
            previous = Avatar(weapon, female, avatar.transform.parent); previous.GetComponent<ModularCharacterView>().Sample("Idle", .2f);
            avatar.SetActive(false); yield return CaptureFrame(camera, name + "-Before", 1280, 720);
            MeshyTenWeaponsPresentation.UsePreviousForComparison = false;
            previous.SetActive(false); avatar.SetActive(true);
            view.Sample("Idle", .2f);
            // Detailed material/grip view from the side, framed around the whole weapon.
            var exact = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
            var weaponBounds = exact.GetComponentsInChildren<MeshRenderer>().First().bounds;
            camera.transform.position = weaponBounds.center + new Vector3(4, .5f, -.7f);
            camera.transform.LookAt(weaponBounds.center); camera.orthographicSize = Mathf.Max(.5f, weaponBounds.size.magnitude * .6f);
            yield return CaptureFrame(camera, name + "-Grip", 1280, 720);
            if(!female)
            {
                var group=exact.GetComponent<LODGroup>();
                for(int lod=1;lod<3;lod++) {group.ForceLOD(lod);yield return CaptureFrame(camera,name+"-LOD"+lod,1280,720);}
                group.ForceLOD(0);
            }
        }
        finally
        {
            MeshyTenWeaponsPresentation.UsePreviousForComparison = false; avatar.SetActive(true);
            if (previous != null) UnityEngine.Object.DestroyImmediate(previous);
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
    static IEnumerator CaptureFrame(Camera camera,string label,int width,int height)
    {
        Capture(camera,label,width,height);
        yield return Frame();
        GC.Collect();
        var unload=Resources.UnloadUnusedAssets();
        while(!unload.isDone) yield return null;
    }
    static void Capture(Camera camera, string label, int width, int height)
    {
        var target = WorldRenderTarget.Create(width, height, "V115Capture"); var previous = camera.targetTexture;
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
