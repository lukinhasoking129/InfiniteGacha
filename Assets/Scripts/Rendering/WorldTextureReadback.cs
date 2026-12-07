using UnityEngine;

/// <summary>Display-referred PNG/readback without changing the live HDR target or portraits already saved.</summary>
public static class WorldTextureReadback
{
    public static void Into(RenderTexture source,Texture2D destination,bool keepReadable=true)
    {
        var previous=RenderTexture.active;
        try
        {
            RenderTexture.active=source;
            destination.ReadPixels(new Rect(0,0,source.width,source.height),0,0,false);
            // HDR buffers are linear; a PNG/standard UI texture stores sRGB bytes.
            if(!source.sRGB && QualitySettings.activeColorSpace==ColorSpace.Linear)
            {
                var pixels=destination.GetPixels();
                for(int i=0;i<pixels.Length;i++)pixels[i]=pixels[i].gamma;
                destination.SetPixels(pixels);
            }
            destination.Apply(false,!keepReadable);
        }
        finally { RenderTexture.active=previous; }
    }
}
