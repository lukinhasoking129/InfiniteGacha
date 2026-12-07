using UnityEngine;

public sealed partial class CombatPresentationController
{
    sealed class WeaponTrack
    {
        public string id,motion;public HeroWeapon weapon;public ModularCharacterView view;public WeaponMotionAnchor anchor;
        public Vector3 tip,heel,position,factPoint;public float lastClock,pendingUntil,recentUntil,nextBind;public bool sampled,pending;
        public HeroWeapon factWeapon;
    }
    readonly WeaponTrack[] weaponTracks=new WeaponTrack[128];int weaponTrackCount;
    public int WeaponBindings {get;private set;}
    public int WeaponTrailSamples {get;private set;}
    public int MuzzleFlashes {get;private set;}
    public int VisibleBolts {get;private set;}
    public int RejectedAimReconstructions {get;private set;}
    public int DroppedWeaponSamples {get;private set;}
    public int ExpiredWeaponFacts {get;private set;}
    public int ReleasedWeaponFacts {get;private set;}
    // Editor-only A/B: true uses the actual unchanged previous runtime paths.
#if UNITY_EDITOR
    public static bool UsePreviousWeaponMotionForValidation;
#endif
    bool WeaponMotionVisible
    {
        get
        {
#if UNITY_EDITOR
            if(UsePreviousWeaponMotionForValidation)return false;
#endif
            return EffectsEnabled;
        }
    }
    bool WeaponMotionEnabled=>WeaponMotionVisible&&!presentationPaused;
    static bool FiniteWeaponPoint(Vector3 p)=>!float.IsNaN(p.x)&&!float.IsNaN(p.y)&&!float.IsNaN(p.z)&&!float.IsInfinity(p.x)&&!float.IsInfinity(p.y)&&!float.IsInfinity(p.z);
    WeaponTrack Track(string id,bool create=false)
    {
        for(int i=0;i<weaponTrackCount;i++)if(weaponTracks[i].id==id)return weaponTracks[i];
        if(!create)return null;
        if(weaponTrackCount>=Mathf.Min(weaponTracks.Length,MobileBudget?48:128)){DroppedWeaponSamples++;return null;}
        var track=new WeaponTrack{id=id};weaponTracks[weaponTrackCount++]=track;return track;
    }
    public void SampleWeaponMotion(ModularCharacterView view,CombatUnit unit,float clock)
    {
        if(presentationPaused&&unit!=null){var pausedTrack=Track(unit.id);if(pausedTrack!=null){pausedTrack.pending=false;pausedTrack.sampled=false;pausedTrack.recentUntil=0;}}
        if(!WeaponMotionEnabled||TimeSource.Delta<=0||view==null||unit==null||unit.hp<=0||unit.fightingUnarmed||unit.weaponBroken||unit.usingRustyWeapon)return;
        var profile=WeaponMotionProfile.For(unit.weapon);if(!profile.enabled)return;
        var record=Track(unit.id,true);if(record==null)return;
        if(record.pending&&clock>record.pendingUntil){record.pending=false;ExpiredWeaponFacts++;}
        bool changed=record.view!=view||record.weapon!=view.VisibleWeapon;
        if(changed){record.nextBind=0;record.anchor=null;record.sampled=false;}
        if(changed||record.anchor==null||!record.anchor.Ready)
        {
            record.view=view;record.weapon=view.VisibleWeapon;
            if(clock<record.nextBind)return;record.nextBind=clock+.25f;
            record.anchor=WeaponMotionAnchor.Bind(view,unit.weapon);record.sampled=false;record.motion=null;WeaponBindings++;
        }
        if(record.anchor==null||!record.anchor.Ready)return;
        string motion=view.CurrentMotion;
        if(motion!=record.motion)
        {
            record.motion=motion;record.sampled=false;
        }
        var tip=record.anchor.Tip;var heel=record.anchor.Heel;
        if(record.sampled&&clock<=record.lastClock)return;
        // Recent official contact + observed pose, NOT an inferred normalized clip phase.
        bool valid=record.factWeapon==unit.weapon&&record.weapon==unit.weapon&&motion==profile.motion&&clock<=record.recentUntil;
        Vector3 root=Position(unit);float step=Vector3.Distance(tip,record.tip);
        if(!FiniteWeaponPoint(tip)||!FiniteWeaponPoint(heel)||!FiniteWeaponPoint(root)){record.sampled=record.pending=false;DroppedWeaponSamples++;return;}
        bool continuous=record.sampled&&(root-record.position).sqrMagnitude<1&&step<2.5f;
        float relativeStep=((tip-root)-(record.tip-record.position)).magnitude;
        float dt=Mathf.Max(.001f,clock-record.lastClock);
        if(valid&&continuous&&profile.Trail&&!PlayerAccessibility.ReduceMotion&&relativeStep/dt>1.1f)
        {
            Color color=profile.style==WeaponMotionStyle.Blunt?new Color(.72f,.65f,.48f,.18f):new Color(.76f,.9f,1,.24f);
            if(profile.style==WeaponMotionStyle.Blunt)
            {
                Vector3 width=(cameraView==null?Vector3.right:cameraView.transform.right)*.045f;
                Stroke(record.tip-width,record.tip+width,tip+width,tip-width,color,profile.life);
            }
            else Stroke(record.heel,record.tip,tip,heel,color,profile.life);
            WeaponTrailSamples++;
        }
        // The first post-IK sample acknowledges the fact immediately, never wait for a guessed phase.
        if(record.pending&&record.weapon==record.factWeapon)
        {ReleaseWeaponFact(record,profile,tip);record.pending=false;ReleasedWeaponFacts++;}
        record.tip=tip;record.heel=heel;record.position=root;record.lastClock=clock;record.sampled=true;
    }
    void WeaponFact(CombatUnit source,CombatUnit victim)
    {
        if(source==null||!WeaponMotionEnabled)return;
        var profile=WeaponMotionProfile.For(source.weapon);if(!profile.enabled)return;
        var record=Track(source.id,true);if(record==null)return;
        // Upper bound only. Motion speed, not normalized phase, selects observed fast samples.
        record.recentUntil=TimeSource.Clock+.65f;record.factWeapon=source.weapon;
        record.pending=!profile.Trail;record.pendingUntil=TimeSource.Clock+.10f;
        record.factPoint=victim==null?Vector3.zero:ContactPoint(victim,Position(victim)-Position(source));
    }
    void ReleaseWeaponFact(WeaponTrack record,WeaponMotionProfile profile,Vector3 tip)
    {
        Vector3 forward=record.anchor.Forward;
        if(profile.style==WeaponMotionStyle.Firearm)
        {
            if(!ReducedFlashes)
            {
                Emit(tip+forward*.045f,Vector3.zero,new Color(1,.78f,.32f,.8f),.065f,.045f,new Vector2(1.3f,.65f),0);MuzzleFlashes++;
            }
            // Black-powder hint, not a shell, magazine, reload or new mechanism.
            Emit(tip+forward*.06f,forward*.4f+Vector3.up*.16f,new Color(.58f,.59f,.6f,.22f),.035f,.16f);
        }
        else if(profile.style==WeaponMotionStyle.Bolt)
        {
            Vector3 delta=record.factPoint-tip;
            // Never bend a projectile toward a victim that the model is not aiming at.
            if(delta.sqrMagnitude>.04f&&Vector3.Dot(forward,delta.normalized)>.94f){if(LaunchBolt(tip,record.factPoint))VisibleBolts++;}
            else RejectedAimReconstructions++;
        }
        else if(profile.style==WeaponMotionStyle.Magic)
        {
            // Staff focus, not a universal laser/explosion or an invented elemental attack.
            for(int i=0;i<3;i++)Emit(tip+Vector3.up*(i*.025f),Vector3.up*.18f,new Color(.44f,.78f,1,.45f),.025f,.16f);
        }
    }
    void ClearWeaponMotion()
    {for(int i=0;i<weaponTrackCount;i++)weaponTracks[i]=null;weaponTrackCount=0;ClearStrokes();}
}
