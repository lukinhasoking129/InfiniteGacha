using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class CombatPresentationController
{
    struct Particle { public bool active; public Vector3 position,velocity; public float size,life,total,angle; public Vector2 stretch; public Color color; }
    Particle[] particles;
    Mesh particleMesh;
    GameObject particleObject;
    int distanceCandidate;
    MeshRenderer particleRenderer;
    Vector3[] vertices; Color[] colors; Vector2[] uvs; int[] indices;
    void BuildParticlePool()
    {
        particles=new Particle[ParticleLimit]; vertices=new Vector3[particles.Length*4];colors=new Color[vertices.Length];
        uvs=new Vector2[vertices.Length];indices=new int[particles.Length*6];
        for(int i=0;i<particles.Length;i++)
        {
            int v=i*4,t=i*6;uvs[v]=Vector2.zero;uvs[v+1]=Vector2.right;uvs[v+2]=Vector2.one;uvs[v+3]=Vector2.up;
            indices[t]=v;indices[t+1]=v+1;indices[t+2]=v+2;indices[t+3]=v;indices[t+4]=v+2;indices[t+5]=v+3;
        }
        particleMesh=new Mesh { name="P13 pooled diamond/ribbon particles" }; particleMesh.MarkDynamic();
        particleMesh.vertices=vertices;particleMesh.colors=colors;particleMesh.uv=uvs;particleMesh.triangles=indices;
        particleObject=new GameObject("CombatFxBatchedParticles",typeof(MeshFilter),typeof(MeshRenderer));particleObject.transform.SetParent(transform,false);
        particleObject.GetComponent<MeshFilter>().sharedMesh=particleMesh;particleRenderer=particleObject.GetComponent<MeshRenderer>();
        particleRenderer.sharedMaterial=Profile.particleMaterial;particleRenderer.shadowCastingMode=ShadowCastingMode.Off;particleRenderer.receiveShadows=false;
        particleRenderer.enabled=false;
    }
    bool Emit(Vector3 position,Vector3 velocity,Color color,float size,float seconds)
    {return Emit(position,velocity,color,size,seconds,Vector2.one,0);}
    bool Emit(Vector3 position,Vector3 velocity,Color color,float size,float seconds,Vector2 stretch,float angle)
    {
        if(SpawnedThisFrame>=FrameSpawnLimit){DroppedParticles++;return false;}
        if(cameraView!=null)
        {
            float distance=Vector3.Distance(cameraView.transform.position,position);
            Vector3 projected=cameraView.WorldToViewportPoint(position);
            if(projected.z<=0 || projected.x<-.1f || projected.x>1.1f || projected.y<-.1f || projected.y>1.1f || distance>Profile.farDistance)
            {DroppedParticles++;return false;}
            if(distance>Profile.nearDistance && ++distanceCandidate%3!=0){DroppedParticles++;return false;}
        }
        for(int i=0;i<particles.Length;i++) if(!particles[i].active)
        {
            particles[i]=new Particle {active=true,position=position,velocity=velocity,color=color,size=size,life=seconds,total=seconds,stretch=stretch,angle=angle};
            SpawnedThisFrame++;ActiveParticles++;PeakParticles=Mathf.Max(PeakParticles,ActiveParticles);return true;
        }
        DroppedParticles++;return false;
    }
    void Burst(Vector3 point,Color color,int count,float size,float speed,float life=.28f)
    {
        for(int i=0;i<count;i++)
        {
            float a=Random01()*Mathf.PI*2;Vector3 velocity=new Vector3(Mathf.Cos(a),.3f+Random01(),Mathf.Sin(a))*speed;
            Emit(point,velocity,color,size*(.6f+Random01()),life);
        }
    }
    void Ring(Vector3 point,float radius,Color color,int count,float life)
    {
        for(int i=0;i<count;i++)
        { float a=i*Mathf.PI*2/count;Emit(point+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*radius,Vector3.up*.05f,color,.075f,life); }
    }
    void Slash(CombatUnit attacker,CombatUnit victim,Color color)
    {
        if(attacker==null || victim==null)return;
        Vector3 start=Position(attacker)+Vector3.up*1.1f,end=Position(victim)+Vector3.up*1.1f;
        WeaponFamily family=EquipmentTaxonomyRules.Family(attacker.weapon);
        bool ranged=family==WeaponFamily.Bow || family==WeaponFamily.Crossbow || family==WeaponFamily.Staff;
        int count=ranged?6:12;
        for(int i=0;i<count;i++)
        {
            float t=i/(float)(count-1);
            Vector3 point=Vector3.Lerp(start,end,t);
            if(!ranged)point+=Vector3.up*Mathf.Sin(t*Mathf.PI)*.5f;
            Emit(point,Vector3.up*.15f,color,ranged?.075f:.12f,.18f);
        }
    }
    void UpdateParticles(float dt)
    {
        if(particleMesh==null)return;
        if(arena!=null)particleObject.layer=arena.PresentationLayer;
        Vector3 right=cameraView==null?Vector3.right:cameraView.transform.right,up=cameraView==null?Vector3.up:cameraView.transform.up;
        int alive=0;
        for(int i=0;i<particles.Length;i++)
        {
            ref Particle p=ref particles[i];int v=i*4;
            if(p.active)
            {
                p.life-=dt;if(p.life<=0)p.active=false;
                else
                {
                    p.position+=p.velocity*dt;p.velocity+=Vector3.down*(1.2f*dt);alive++;
                    float cosine=Mathf.Cos(p.angle),sine=Mathf.Sin(p.angle);
                    Vector3 x=(right*cosine+up*sine)*p.size*p.stretch.x,y=(up*cosine-right*sine)*p.size*p.stretch.y;
                    vertices[v]=p.position-x-y;vertices[v+1]=p.position+x-y;vertices[v+2]=p.position+x+y;vertices[v+3]=p.position-x+y;
                    Color color=p.color;color.a*=Mathf.Clamp01(p.life/p.total);
                    colors[v]=colors[v+1]=colors[v+2]=colors[v+3]=color;continue;
                }
            }
            vertices[v]=vertices[v+1]=vertices[v+2]=vertices[v+3]=Vector3.zero;
            colors[v]=colors[v+1]=colors[v+2]=colors[v+3]=Color.clear;
        }
        ActiveParticles=alive;particleRenderer.enabled=alive>0;
        if(alive>0){particleMesh.vertices=vertices;particleMesh.colors=colors;particleMesh.RecalculateBounds();}
    }
    public void StressParticlesForValidation(int requests)
    {
        SpawnedThisFrame=0;
        for(int i=0;i<requests;i++) Emit(Vector3.zero,Vector3.up,Color.white,.05f,.5f);
        PeakSpawnedPerFrame=Mathf.Max(PeakSpawnedPerFrame,SpawnedThisFrame);
    }
}
