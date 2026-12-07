using UnityEngine;

public sealed partial class CombatPresentationController
{
    struct ImpactGate {public string id;public float until;public int priority;}
    readonly ImpactGate[] impactGates=new ImpactGate[192];int impactGateCount,frameImpactCount;
    public int NeutralZeroHits {get;private set;}
    public int CriticalUpgrades {get;private set;}
    public int ImpactBursts {get;private set;}
    public int SuppressedImpactBursts {get;private set;}
    public int GlobalHitStops {get;private set;}
    public int CameraImpulses {get;private set;}
    public int ContactFlashes {get;private set;}
    int Importance(DisplayEvent e)=>CombatImpactPolicy.Priority(e.critical,e.vital,e.killed,e.bossFinal);
    bool AdmitImpact(string id,int priority)
    {
        int limit=Mathf.Clamp(MobileBudget?Profile.mobileImpactBursts:Profile.pcImpactBursts,1,24);
        if(frameImpactCount>=limit){SuppressedImpactBursts++;return false;}
        int index=-1;for(int i=0;i<impactGateCount;i++)if(impactGates[i].id==id){index=i;break;}
        if(index<0)
        {
            if(impactGateCount<impactGates.Length)index=impactGateCount++;
            else for(int i=0;i<impactGates.Length;i++)if(realClock>=impactGates[i].until){index=i;break;}
            if(index<0){SuppressedImpactBursts++;return false;}
            impactGates[index]=new ImpactGate{id=id};
        }
        if(realClock<impactGates[index].until&&priority<=impactGates[index].priority){SuppressedImpactBursts++;return false;}
        impactGates[index].until=realClock+.075f;impactGates[index].priority=priority;frameImpactCount++;return true;
    }
    void PresentImpact(DisplayEvent e,CombatUnit victim)
    {
        int priority=Importance(e);Vector3 point=ContactPoint(victim,e.direction);
        if(VisibleImpact(point))ChooseCameraImpact(e,priority);else CulledCameraImpacts++;
        if(!AdmitImpact(e.target,priority))return;
        bool metal=e.metal;
        Color color=e.critical?Profile.critical:metal?new Color(.72f,.86f,.94f):Profile.normal;
        ImpactShape(point,e.impact,color,priority,ImpactAngle(e.direction));ImpactBursts++;
        // Local contact glint only. No material swaps, body-wide _Glow or invented hit bone.
        if(!ReducedFlashes)
        {
            Emit(point,Vector3.zero,new Color(1,.96f,.85f,.7f),priority>=2?.11f:.075f,.065f,new Vector2(1.8f,.17f),.55f);
            Emit(point,Vector3.zero,new Color(1,.96f,.85f,.55f),priority>=2?.085f:.055f,.055f,new Vector2(.15f,1.6f),.55f);
            ContactFlashes++;
        }
        if(!Preferences.noBlood&&!e.armored)Burst(point,new Color(.52f,.13f,.18f,.65f),4,.027f,1.1f,.18f);
    }
    void ImpactShape(Vector3 point,CombatImpactSpec spec,Color color,int priority,float incomingAngle)
    {
        int count=spec.sparks+(priority>=2?2:0);float boost=priority>=2?1.25f:1;
        for(int i=0;i<count;i++)
        {
            float t=i/(float)Mathf.Max(1,count-1),angle=t*Mathf.PI*2;
            Vector3 radial=new Vector3(Mathf.Cos(angle),.2f+Random01()*.5f,Mathf.Sin(angle));
            Vector3 position=point,velocity=radial;Vector2 shape=Vector2.one;float rotation=angle;
            switch(spec.style)
            {
                case CombatImpactStyle.Cut:
                    position+=Vector3.up*(t-.5f)*.18f;velocity=radial*1.9f;shape=new Vector2(2.4f,.3f);rotation=incomingAngle;break;
                case CombatImpactStyle.Pierce:
                    velocity=radial*.75f;shape=new Vector2(2.5f,.3f);rotation=incomingAngle;break;
                case CombatImpactStyle.Blunt:
                    position+=new Vector3(radial.x,0,radial.z)*.09f;velocity=radial*1.8f;shape=new Vector2(1.1f,.7f);break;
                case CombatImpactStyle.Projectile:
                    velocity=radial*2.4f;shape=new Vector2(2.6f,.22f);break;
                case CombatImpactStyle.Magic:
                    position+=new Vector3(radial.x,Mathf.Sin(angle),0)*.12f;velocity=radial*.65f;shape=new Vector2(.65f,1.3f);break;
            }
            Emit(position,velocity,color,spec.size*boost,spec.lifetime,shape,rotation);
        }
    }
    void ZeroContact(DisplayEvent e,CombatUnit victim)
    {
        if(!AdmitImpact(e.target,0))return;
        Emit(ContactPoint(victim,e.direction),Vector3.up*.15f,new Color(.65f,.72f,.78f,.5f),.035f,.12f);
    }
    void ResetImpacts(){impactGateCount=frameImpactCount=0;nextCameraImpact=nextSelectiveStop=realClock;chosenPriority=-1;}
}
