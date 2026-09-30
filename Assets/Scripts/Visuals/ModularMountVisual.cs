using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Original authored horse visual. No simulation or campaign RNG access.</summary>
public sealed class ModularMountVisual : MonoBehaviour
{
    static Material builtInSurface;
    static readonly int ColorId=Shader.PropertyToID("_Color");
    static readonly int EmissionColorId=Shader.PropertyToID("_EmissionColor");
    static readonly int EmissionId=Shader.PropertyToID("_Emission");

    static Material Surface
    {
        get
        {
            if(GameRenderPipeline.IsUrp)return Resources.Load<Material>("Rendering/AnimeToonURP");
            if(builtInSurface==null)
            {
                var shader=GameRenderPipeline.Toon;
                if(shader==null)shader=Shader.Find("Unlit/Color");
                builtInSurface=new Material(shader){name="ModularHorse_Shared",hideFlags=HideFlags.DontSave};
            }
            return builtInSurface;
        }
    }

    public static void Attach(GameObject avatar,CombatUnit unit,int layer)
    {
        var prefab=ModularCharacterFactory.Definition.mountHorse;
        var mount=Instantiate(prefab,avatar.transform,false);
        mount.name="ModularMount";mount.layer=layer;
        mount.transform.localRotation=Quaternion.Euler(0,180,0);
        mount.AddComponent<ModularMountVisual>();
        var random=new DeterministicRandom(unchecked(unit.visualSeed^0x4D0A7));
        Color hideColor=Color.Lerp(new Color(.15f,.11f,.09f),new Color(.42f,.27f,.17f),random.Value01());
        if(unit.mountType!=null&&unit.mountType.IndexOf("Sombrio",System.StringComparison.OrdinalIgnoreCase)>=0)
            hideColor=Color.Lerp(hideColor,new Color(.10f,.12f,.22f),.62f);
        var surface=Surface;
        var tint=new MaterialPropertyBlock();
        var levels=new List<Renderer>[] {new List<Renderer>(),new List<Renderer>(),new List<Renderer>()};
        foreach(var renderer in mount.GetComponentsInChildren<Renderer>(true))
        {
            string name=renderer.name;
            renderer.gameObject.layer=layer;
            bool eyes=name.StartsWith("MountEyes");
            Color color=name.StartsWith("MountHide")?hideColor:name.StartsWith("MountTack")?
                new Color(.12f,.07f,.035f):new Color(1f,.28f,.06f);
            renderer.sharedMaterial=surface;
            tint.Clear();tint.SetColor(ColorId,color);
            tint.SetColor(EmissionColorId,eyes?color:Color.black);
            tint.SetFloat(EmissionId,eyes?.32f:0f);
            renderer.SetPropertyBlock(tint);
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            int lod=name.EndsWith("LOD1")?1:name.EndsWith("LOD2")?2:0;
            levels[lod].Add(renderer);
        }
        var group=mount.GetComponent<LODGroup>();if(group==null)group=mount.AddComponent<LODGroup>();
        group.SetLODs(new[]{new LOD(.24f,levels[0].ToArray()),new LOD(.10f,levels[1].ToArray()),new LOD(.025f,levels[2].ToArray())});
        group.RecalculateBounds();
    }
}
