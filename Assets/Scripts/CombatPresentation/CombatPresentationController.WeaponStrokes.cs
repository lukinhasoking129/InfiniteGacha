using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class CombatPresentationController
{
    struct StrokeSlot {public Vector3 a,b,c,d;public Color color;public float end,life;}
    struct BoltSlot {public Vector3 start,end;public float born;public bool active;}
    StrokeSlot[] strokes;readonly BoltSlot[] bolts=new BoltSlot[12];Mesh strokeMesh;GameObject strokeObject;MeshRenderer strokeRenderer;
    Vector3[] strokeVertices;Color[] strokeColors;int[] strokeIndices;Vector2[] strokeUvs;int strokeCursor;
    public int ActiveWeaponStrokes {get;private set;}
    public int PeakWeaponStrokes {get;private set;}
    void BuildWeaponStrokes()
    {
        strokes=new StrokeSlot[MobileBudget?48:128];int n=strokes.Length;strokeVertices=new Vector3[n*4];strokeColors=new Color[n*4];strokeIndices=new int[n*6];strokeUvs=new Vector2[n*4];
        for(int i=0;i<n;i++){int v=i*4,t=i*6;strokeIndices[t]=v;strokeIndices[t+1]=v+1;strokeIndices[t+2]=v+2;strokeIndices[t+3]=v;strokeIndices[t+4]=v+2;strokeIndices[t+5]=v+3;strokeUvs[v]=Vector2.zero;strokeUvs[v+1]=Vector2.right;strokeUvs[v+2]=Vector2.one;strokeUvs[v+3]=Vector2.up;}
        strokeMesh=new Mesh{name="Weapon motion bounded past samples"};strokeMesh.MarkDynamic();strokeMesh.vertices=strokeVertices;strokeMesh.colors=strokeColors;strokeMesh.uv=strokeUvs;strokeMesh.triangles=strokeIndices;
        strokeObject=new GameObject("CombatWeaponStrokes",typeof(MeshFilter),typeof(MeshRenderer));strokeObject.transform.SetParent(transform,false);strokeObject.GetComponent<MeshFilter>().sharedMesh=strokeMesh;
        strokeRenderer=strokeObject.GetComponent<MeshRenderer>();strokeRenderer.sharedMaterial=Profile.particleMaterial;strokeRenderer.shadowCastingMode=ShadowCastingMode.Off;strokeRenderer.receiveShadows=false;strokeRenderer.enabled=false;
    }
    void Stroke(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color,float life)
    {
        if(strokes==null||SpawnedThisFrame>=FrameSpawnLimit||!FiniteWeaponPoint(a)||!FiniteWeaponPoint(b)||!FiniteWeaponPoint(c)||!FiniteWeaponPoint(d)){DroppedWeaponSamples++;return;}
        Vector3 center=(a+b+c+d)*.25f;
        if(cameraView!=null){var p=cameraView.WorldToViewportPoint(center);if(p.z<=0||p.x<-.1f||p.x>1.1f||p.y<-.1f||p.y>1.1f||Vector3.Distance(center,cameraView.transform.position)>Profile.farDistance){DroppedWeaponSamples++;return;}}
        for(int offset=0;offset<strokes.Length;offset++)
        {
            int i=(strokeCursor+offset)%strokes.Length;if(strokes[i].end>TimeSource.Clock)continue;
            strokes[i]=new StrokeSlot{a=a,b=b,c=c,d=d,color=color,end=TimeSource.Clock+life,life=life};strokeCursor=(i+1)%strokes.Length;SpawnedThisFrame++;return;
        }
        DroppedWeaponSamples++;
    }
    bool LaunchBolt(Vector3 start,Vector3 end)
    {
        if(!FiniteWeaponPoint(start)||!FiniteWeaponPoint(end)){DroppedWeaponSamples++;return false;}
        for(int i=0;i<bolts.Length;i++)if(!bolts[i].active){bolts[i]=new BoltSlot{start=start,end=end,born=TimeSource.Clock,active=true};return true;}
        DroppedWeaponSamples++;return false;
    }
    void UpdateWeaponStrokes()
    {
        if(strokeMesh==null)return;
        if(arena!=null)strokeObject.layer=arena.PresentationLayer;
        float clock=TimeSource.Clock;
        for(int i=0;i<bolts.Length;i++)if(bolts[i].active)
        {
            float t=(clock-bolts[i].born)/.14f;if(t>=1){bolts[i].active=false;continue;}
            if(TimeSource.Delta<=0)continue;
            Vector3 direction=(bolts[i].end-bolts[i].start).normalized,point=Vector3.Lerp(bolts[i].start,bolts[i].end,Mathf.Clamp01(t));
            Vector3 right=Vector3.Cross(direction,cameraView==null?Vector3.up:cameraView.transform.forward).normalized*.014f;
            // Only the currently displayed bolt; no line into its untravelled path and no collision callback.
            Stroke(point-right,point+right,point-direction*.2f+right,point-direction*.2f-right,new Color(.88f,.83f,.64f,.8f),.055f);
        }
        int alive=0;
        for(int i=0;i<strokes.Length;i++)
        {
            var s=strokes[i];int v=i*4;
            if(s.end>clock&&WeaponMotionVisible)
            {
                strokeVertices[v]=strokeObject.transform.InverseTransformPoint(s.a);strokeVertices[v+1]=strokeObject.transform.InverseTransformPoint(s.b);strokeVertices[v+2]=strokeObject.transform.InverseTransformPoint(s.c);strokeVertices[v+3]=strokeObject.transform.InverseTransformPoint(s.d);
                var color=s.color;color.a*=Mathf.Clamp01((s.end-clock)/s.life);strokeColors[v]=strokeColors[v+1]=strokeColors[v+2]=strokeColors[v+3]=color;alive++;
            }
            else{strokeVertices[v]=strokeVertices[v+1]=strokeVertices[v+2]=strokeVertices[v+3]=Vector3.zero;strokeColors[v]=strokeColors[v+1]=strokeColors[v+2]=strokeColors[v+3]=Color.clear;}
        }
        ActiveWeaponStrokes=alive;PeakWeaponStrokes=Mathf.Max(PeakWeaponStrokes,alive);strokeRenderer.enabled=alive>0;
        if(alive>0){strokeMesh.vertices=strokeVertices;strokeMesh.colors=strokeColors;strokeMesh.RecalculateBounds();}
        PeakSpawnedPerFrame=Mathf.Max(PeakSpawnedPerFrame,SpawnedThisFrame);
    }
    void ClearStrokes(){if(strokes!=null)System.Array.Clear(strokes,0,strokes.Length);System.Array.Clear(bolts,0,bolts.Length);ActiveWeaponStrokes=0;if(strokeRenderer!=null)strokeRenderer.enabled=false;}
    void DisposeWeaponStrokes(){if(strokeMesh!=null)Destroy(strokeMesh);}
}
