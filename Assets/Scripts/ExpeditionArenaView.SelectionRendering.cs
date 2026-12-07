using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class ExpeditionArenaView
{
    Material focusRingMaterial,selectionRingMaterial;
    GameObject SelectionRing(string name,Transform parent,float size,Color color,bool focus)
    {
        if(WorldRenderTarget.BaselineComparison || !GameRenderPipeline.IsUrp)
            return Primitive(name,parent,PrimitiveType.Cylinder,new Vector3(0,.035f,0),new Vector3(size,.018f,size),color);
        var material=focus?focusRingMaterial:selectionRingMaterial;
        if(material==null)
        {
            material=new Material(GameRenderPipeline.SelectionRing) { name=name+" Shared Ring" };
            material.SetColor("_Color",color); materials.Add(material);
            if(focus) focusRingMaterial=material; else selectionRingMaterial=material;
        }
        var ring=GameObject.CreatePrimitive(PrimitiveType.Quad); ring.name=name; ring.layer=worldLayer;
        ring.transform.SetParent(parent,false); ring.transform.localPosition=new Vector3(0,.035f,0);
        ring.transform.localRotation=Quaternion.Euler(90,0,0); ring.transform.localScale=Vector3.one*size;
        var renderer=ring.GetComponent<Renderer>(); renderer.sharedMaterial=material;
        renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=false;
        var collider=ring.GetComponent<Collider>(); collider.enabled=false; Destroy(collider);
        return ring;
    }
}
