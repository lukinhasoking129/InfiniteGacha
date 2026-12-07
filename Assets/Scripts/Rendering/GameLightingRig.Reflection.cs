using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class GameLightingRig
{
    void BuildReflection(Transform world)
    {
        // Small analytic environment, no capture camera or realtime probe updates.
        var format = SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf) ? TextureFormat.RGBAHalf : TextureFormat.RGBA32;
        reflection = new Cubemap(32,format,true) { name = "WorldLightingEnvironment", hideFlags = HideFlags.DontSave,
            filterMode = FilterMode.Trilinear };
        for (int face = 0; face < 6; face++)
        {
            var pixels = new Color[32*32];
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            {
                float height = face == (int)CubemapFace.PositiveY ? 1 : face == (int)CubemapFace.NegativeY ? 0 : y/31f;
                Color color = Color.Lerp(preset.ground,preset.sky*1.5f,height);
                if (face == (int)CubemapFace.PositiveZ) color += preset.key * Mathf.Pow(Mathf.Clamp01(1-Vector2.Distance(new Vector2(x/31f,y/31f),new Vector2(.65f,.65f))*2),8)*.7f;
                pixels[y*32+x] = color;
            }
            reflection.SetPixels(pixels,(CubemapFace)face);
        }
        reflection.Apply(true,true);
        probe = new GameObject("WorldReflectionEnvironment").AddComponent<ReflectionProbe>();
        probe.transform.SetParent(world,false); probe.transform.localPosition = Vector3.up * 2;
        probe.mode = ReflectionProbeMode.Custom; probe.customBakedTexture = reflection; probe.size = new Vector3(200,120,200);
        probe.importance = 20; probe.boxProjection = false; probe.blendDistance = 1;
    }
}
