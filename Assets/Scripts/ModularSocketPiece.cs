using System.Collections.Generic;
using UnityEngine;

/// <summary>Cached rigid-piece renderers; no Update, campaign state or private animation clock.</summary>
public sealed class ModularSocketPiece
{
    readonly Renderer[][] renderers=new Renderer[3][];
    public static GameObject Resolve(GameObject[] prefabs,int index)=>prefabs!=null&&index>=0&&index<prefabs.Length?prefabs[index]:null;
    public static bool IsRigid(GameObject prefab)
    {
        if(prefab.GetComponentsInChildren<MeshRenderer>(true).Length==0)return false;
        foreach(var component in prefab.GetComponentsInChildren<Component>(true))
            if(!(component is Transform)&&!(component is MeshFilter)&&!(component is MeshRenderer)&&!(component is LODGroup))return false;
        return true; // No embedded scripts, colliders, Animator, cameras or second skeleton.
    }
    public ModularSocketPiece(GameObject root)
    {
        var group=root.GetComponentInChildren<LODGroup>(true);
        if(group!=null&&group.GetLODs().Length>0)
        {
            var source=group.GetLODs();
            for(int i=0;i<3;i++)renderers[i]=source[Mathf.Min(i,source.Length-1)].renderers;
            foreach(var nested in root.GetComponentsInChildren<LODGroup>(true))nested.enabled=false;
        }
        else
        {
            var all=root.GetComponentsInChildren<Renderer>(true);
            for(int i=0;i<3;i++)renderers[i]=all;
        }
    }
    public void AppendLods(List<Renderer>[] levels)
    {for(int i=0;i<3;i++)foreach(var renderer in renderers[i])if(renderer!=null)levels[i].Add(renderer);}
}
