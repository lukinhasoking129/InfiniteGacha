using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    sealed class ContactRenderers {public Actor actor;public GameObject avatar;public Renderer[] renderers;public WeaponMotionAnchor weapon;public HeroWeapon type;public float nextBind;}
    readonly ContactRenderers[] contactCaches=new ContactRenderers[128];int contactCursor;
    ContactRenderers ContactCacheFor(Actor actor)
    {
        foreach(var cache in contactCaches)if(cache!=null&&cache.actor==actor&&cache.avatar==actor.avatar)return cache;
        var value=actor.avatar==null?new Renderer[0]:actor.avatar.GetComponentsInChildren<Renderer>(true);
        var entry=new ContactRenderers{actor=actor,avatar=actor.avatar,renderers=value};contactCaches[contactCursor]=entry;contactCursor=(contactCursor+1)%contactCaches.Length;
        return entry;
    }
    public bool TryPresentationWeaponOrigin(string id,HeroWeapon weapon,out Vector3 point)
    {
        point=Vector3.zero;if(id==null||!actors.TryGetValue(id,out Actor actor)||actor.modular==null||actor.modular.VisibleWeapon!=weapon)return false;
        var cache=ContactCacheFor(actor);
        if(cache.type!=weapon){cache.weapon=null;cache.nextBind=0;cache.type=weapon;}
        if(cache.weapon==null||!cache.weapon.Ready)
        {
            if(Time.unscaledTime<cache.nextBind)return false;cache.nextBind=Time.unscaledTime+.25f;
            cache.weapon=WeaponMotionAnchor.Bind(actor.modular,weapon);
        }
        if(cache.weapon==null||!cache.weapon.Ready)return false;
        point=cache.weapon.Tip;return true;
    }
    // Renderer volume, not a hit bone/collider or evidence of an actual surface.
    public bool TryPresentationContact(string id, Vector3 incoming, out Vector3 point)
    {
        point=Vector3.zero;
        if(id==null||!actors.TryGetValue(id,out Actor actor)||actor.root==null)return false;
        Renderer largest=null;float volume=0;
        foreach(var renderer in ContactCacheFor(actor).renderers)
        {
            if(renderer==null||!renderer.enabled||!renderer.gameObject.activeInHierarchy||!(renderer is SkinnedMeshRenderer))continue;
            var size=renderer.bounds.size;float candidate=size.x*size.y*size.z;
            if(candidate>volume){largest=renderer;volume=candidate;}
        }
        if(largest==null)return false;
        var bounds=largest.bounds;Vector3 direction=new Vector3(incoming.x,0,incoming.z).normalized;
        point=bounds.center-direction*Mathf.Min(bounds.extents.x,bounds.extents.z)*.65f;
        return !float.IsNaN(point.y)&&bounds.size.sqrMagnitude>.01f;
    }
}
