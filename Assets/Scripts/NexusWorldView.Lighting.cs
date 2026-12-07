using System.Collections.Generic;
using UnityEngine;

public sealed partial class NexusWorldView
{
    readonly Dictionary<Material,Material> lightingMaterials = new Dictionary<Material,Material>();
    Material contactShadowMaterial;
    Material ContactShadowMaterial()
    {
        if (contactShadowMaterial == null)
        { contactShadowMaterial = new Material(GameRenderPipeline.ContactShadow); materials.Add(contactShadowMaterial); }
        return contactShadowMaterial;
    }
    Material[] LightingSurfaces(Material[] sources)
    {
        if (WorldRenderTarget.BaselineComparison) return sources;
        var result = new Material[sources.Length];
        for (int i=0;i<sources.Length;i++)
        {
            var source = sources[i]; result[i] = source;
            if (source == null || source.shader.name != "Universal Render Pipeline/Lit") continue;
            if (!lightingMaterials.TryGetValue(source,out var adjusted))
            {
                adjusted = new Material(source) { name = source.name+"_WorldLighting", hideFlags = HideFlags.DontSave };
                adjusted.SetColor("_EmissionColor",new Color(.025f,.025f,.025f));
                lightingMaterials.Add(source,adjusted); materials.Add(adjusted);
            }
            result[i] = adjusted;
        }
        return result;
    }
}
