using UnityEngine;

public enum WeaponMotionStyle { None, ShortBlade, LongBlade, Thrust, Blunt, Arrow, Bolt, Firearm, Magic, Thrown }

/// Read-only display policy, not a weapon/damage catalog or animation controller.
public readonly struct WeaponMotionProfile
{
    public readonly WeaponMotionStyle style;
    public readonly string motion;
    public readonly float from,to,life,heel;
    public readonly bool enabled;
    WeaponMotionProfile(WeaponMotionStyle style,string motion,float from,float to,float life,float heel,bool enabled=true)
    {this.style=style;this.motion=motion;this.from=from;this.to=to;this.life=life;this.heel=heel;this.enabled=enabled;}
    public bool Trail=>style==WeaponMotionStyle.ShortBlade||style==WeaponMotionStyle.LongBlade||style==WeaponMotionStyle.Thrust||style==WeaponMotionStyle.Blunt;
    public bool Active(float phase)=>enabled&&phase>=from&&phase<=to;
    public static WeaponMotionProfile For(HeroWeapon weapon)
    {
        // Initial sample and geometry-compatible native +Z blade variants only.
        // No family-wide activation for unaudited guns, flexible weapons or thrown poses.
        switch(weapon)
        {
            case HeroWeapon.ShortSword:case HeroWeapon.Dagger:return new WeaponMotionProfile(WeaponMotionStyle.ShortBlade,"Slash",.3f,.64f,.065f,.36f);
            case HeroWeapon.Sword:case HeroWeapon.LongSword:return new WeaponMotionProfile(WeaponMotionStyle.LongBlade,"Slash",.3f,.64f,.09f,.25f);
            case HeroWeapon.Spear:return new WeaponMotionProfile(WeaponMotionStyle.Thrust,"Thrust",.32f,.68f,.055f,.88f);
            case HeroWeapon.Mace:return new WeaponMotionProfile(WeaponMotionStyle.Blunt,"Smash",.32f,.74f,.075f,.93f);
            case HeroWeapon.Crossbow:return new WeaponMotionProfile(WeaponMotionStyle.Bolt,"Crossbow",.27f,.65f,.14f,.95f);
            case HeroWeapon.Pistol:return new WeaponMotionProfile(WeaponMotionStyle.Firearm,"Crossbow",.27f,.65f,.08f,.95f);
            case HeroWeapon.Staff:return new WeaponMotionProfile(WeaponMotionStyle.Magic,"Cast",.3f,.7f,.16f,.95f);
            case HeroWeapon.Bow:return new WeaponMotionProfile(WeaponMotionStyle.Arrow,"Bow",.3f,.65f,.16f,.95f,false);
            case HeroWeapon.Chakram:return new WeaponMotionProfile(WeaponMotionStyle.Thrown,"Slash",.3f,.6f,.08f,.95f,false);
            default:return default;
        }
    }
}

/// Geometry already transformed by sockets, corrected rolls and model-specific basis.
public sealed class WeaponMotionAnchor
{
    public readonly MeshFilter mesh;
    public readonly Vector3 localTip,localHeel;
    public readonly WeaponMotionProfile profile;
    public bool Ready=>mesh!=null&&mesh.gameObject.activeInHierarchy;
    public Vector3 Tip=>mesh.transform.TransformPoint(localTip);
    public Vector3 Heel=>mesh.transform.TransformPoint(localHeel);
    public Vector3 Forward=>mesh.transform.TransformDirection(Vector3.forward).normalized;
    WeaponMotionAnchor(MeshFilter mesh,Vector3 tip,Vector3 heel,WeaponMotionProfile profile)
    {this.mesh=mesh;localTip=tip;localHeel=heel;this.profile=profile;}
    public static WeaponMotionAnchor Bind(ModularCharacterView view,HeroWeapon weapon)
    {
        var profile=WeaponMotionProfile.For(weapon);if(!profile.enabled||view==null||view.MainGrip==null)return null;
        // One bind lookup, never an entire character hierarchy scan per frame.
        foreach(var filter in view.MainGrip.GetComponentsInChildren<MeshFilter>(true))
        {
            if(filter.name!="MeshyLOD0"||!filter.gameObject.activeInHierarchy||filter.sharedMesh==null)continue;
            var bounds=filter.sharedMesh.bounds;if(bounds.max.z<=.08f||!filter.sharedMesh.isReadable)return null;
            // Last native +Z vertices identify the physical tip/muzzle plane, not socket.forward.
            var vertices=filter.sharedMesh.vertices;Vector3 tip=Vector3.zero;int count=0;
            float plane=bounds.max.z-Mathf.Max(.002f,bounds.size.z*.01f);
            foreach(var vertex in vertices)if(vertex.z>=plane){tip+=vertex;count++;}
            if(count==0)return null;tip/=count;
            Vector3 heel=new Vector3(tip.x,tip.y,bounds.max.z*profile.heel);
            return new WeaponMotionAnchor(filter,tip,heel,profile);
        }
        return null;
    }
}
