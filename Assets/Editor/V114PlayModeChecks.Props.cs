using UnityEngine;

public static partial class V114PlayModeChecks
{
    static void CaptureProps(GameObject parent)
    {
        var set = MeshyWeaponsSwampCityPresentation.Set;
        var prefabs = new[] { set.swampTree, set.lilyPads, set.cityLampWall };
        for (int i = 0; i < prefabs.Length; i++)
        {
            var prop = Object.Instantiate(prefabs[i], parent.transform, false);
            var rig = new GameObject("V114PropCapture"); var camera = rig.AddComponent<Camera>();
            camera.enabled = false; camera.orthographic = true; camera.cullingMask = 1 << 29;
            camera.nearClipPlane = .01f; camera.farClipPlane = 50; camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.08f, .10f, .13f);
            GameRenderPipeline.ConfigureWorldCamera(camera, true); GameLightingRig.Attach(camera, rig.transform, WorldLightPreset.Preview);
            try
            {
                foreach (var t in prop.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 29;
                var group = prop.GetComponent<LODGroup>();
                for (int lod = 0; lod < 3; lod++)
                {
                    group.ForceLOD(lod); var bounds = VisibleBounds(prop);
                    camera.transform.position = bounds.center + new Vector3(4, i == 1 ? 6 : 1.6f, -7);
                    camera.transform.LookAt(bounds.center); camera.orthographicSize = Mathf.Max(.5f, bounds.size.magnitude * .55f);
                    Capture(camera, prefabs[i].name + "-LOD" + lod, 1280, 720);
                }
            }
            finally { Object.DestroyImmediate(prop); Object.DestroyImmediate(rig); }
        }
    }
}
