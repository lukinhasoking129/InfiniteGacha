using System;
using UnityEngine;

/// <summary>Maps existing participants to approved visuals without changing the mission.</summary>
public static class MeshyCreaturePresentation
{
    static MeshyCreatureSet cached;
    public static bool UseLegacyForComparison;
    public static MeshyCreatureSet Set => cached!=null?cached:cached=Resources.Load<MeshyCreatureSet>(MeshyCreatureSet.Resource);
    public static bool CanAttachMount => !UseLegacyForComparison&&Set!=null&&Set.Find(MeshyCreatureKind.Horse)!=null;
    public static bool IsHorse(string type)=>string.IsNullOrWhiteSpace(type)||type.IndexOf("Cavalo",StringComparison.OrdinalIgnoreCase)>=0||type.IndexOf("Corcel",StringComparison.OrdinalIgnoreCase)>=0;
    public static MeshyCreatureSet.Model MountModel(string type)
    {
        if(UseLegacyForComparison)return null;
        if(IsHorse(type))return Set==null?null:Set.Find(MeshyCreatureKind.Horse);
        return MeshyBiomePresentation.IsWolfMount(type)?MeshyBiomePresentation.WolfMount:null;
    }
    public static bool CanAttachMountFor(CombatUnit unit)=>unit!=null&&MountModel(unit.mountType)!=null;
    public static bool TryResolve(CombatUnit unit,out MeshyCreatureKind kind)
    {
        kind=default;
        if(unit==null||!unit.enemy)return false;
        if(unit.enemyVariant==EnemyVariant.Ogre){kind=MeshyCreatureKind.Ogre;return true;}
        if(unit.enemyArchetype==WorldEnemyArchetype.Goblins){kind=MeshyCreatureKind.Goblin;return true;}
        // The supplied wolf is bipedal. Ordinary quadrupeds retain their prior visual.
        if(unit.enemyArchetype==WorldEnemyArchetype.Wolves&&unit.enemyVariant==EnemyVariant.PackAlpha)
        {kind=MeshyCreatureKind.Werewolf;return true;}
        if(unit.enemyArchetype!=WorldEnemyArchetype.GiantInsects)return false;
        // The current domain has no insect subtype field. Use only its explicit
        // existing species name, never re-roll or infer from display-list order.
        string name=unit.name??"";
        if(name.IndexOf("Besouro",StringComparison.OrdinalIgnoreCase)>=0){kind=MeshyCreatureKind.Beetle;return true;}
        if(name.IndexOf("Louva-a-deus",StringComparison.OrdinalIgnoreCase)>=0){kind=MeshyCreatureKind.Mantis;return true;}
        return false;
    }
    public static bool TryBuild(CombatUnit unit,Transform parent,int layer,out GameObject avatar)
    {
        avatar=null;
        if(UseLegacyForComparison||!TryResolve(unit,out var kind)||Set==null)return false;
        if(unit.mounted&&!CanAttachMountFor(unit))return false; // Unsupported mounts retain the prior fallback.
        var model=Set.Find(kind);if(model==null)return false;
        if((kind==MeshyCreatureKind.Goblin||kind==MeshyCreatureKind.Ogre)&&!unit.fightingUnarmed&&
            unit.weapon!=HeroWeapon.None&&!MeshyWeaponPresentation.Supports(unit.weapon)&&MeshyCreatureEquipment.Fallback(unit.weapon)==null)return false;
        avatar=new GameObject("Avatar_"+unit.name);avatar.layer=layer;avatar.transform.SetParent(parent,false);
        if(kind==MeshyCreatureKind.Goblin)avatar.transform.localScale=new Vector3(.78f,.72f,.78f);
        var view=Create(model,avatar.transform,layer);
        view.BindEquipment(unit);
        var motion=avatar.AddComponent<ProceduralAvatarMotion>();motion.BindMeshy(view);
        if(unit.mounted)AttachMount(avatar,unit,layer);
        return true;
    }
    static MeshyCreatureView Create(MeshyCreatureSet.Model model,Transform parent,int layer)
    {
        var visual=UnityEngine.Object.Instantiate(model.prefab,parent,false);visual.name="MeshyCreature."+model.kind;
        foreach(var node in visual.GetComponentsInChildren<Transform>(true))node.gameObject.layer=layer;
        var view=visual.AddComponent<MeshyCreatureView>();view.Initialize(model,parent);
        return view;
    }
    public static GameObject AttachMount(GameObject avatar,CombatUnit unit,int layer)
    {
        if(avatar==null||unit==null||!unit.mounted||!CanAttachMountFor(unit))return avatar;
        var model=MountModel(unit.mountType);if(model==null)return avatar;
        var existing=avatar.GetComponentInChildren<ModularMountVisual>(true);
        if(existing!=null){existing.gameObject.SetActive(false);if(Application.isPlaying)UnityEngine.Object.Destroy(existing.gameObject);else UnityEngine.Object.DestroyImmediate(existing.gameObject);}
        // The modular rider is already lifted by its official kit. Do not lift twice.
        if(avatar.GetComponent<ModularCharacterView>()==null)
        {for(int i=0;i<avatar.transform.childCount;i++)avatar.transform.GetChild(i).localPosition+=Vector3.up*1.05f;}
        var view=Create(model,avatar.transform,layer);
        if(model.kind==MeshyCreatureKind.WolfMount)
            foreach(var rider in avatar.GetComponentsInChildren<MeshyCreatureView>(true))rider.SeatOnWolf();
        view.gameObject.AddComponent<ModularMountVisual>(); // Existing visibility marker, not a second mount system.
        var motion=avatar.GetComponent<ProceduralAvatarMotion>();if(motion!=null)motion.BindMeshyMount(view);
        return avatar;
    }
    public static bool TryCreateMountPickup(string type,string name,Transform parent,Vector3 position,int layer,out GameObject root)
    {
        root=null;var model=MountModel(type);if(model==null)return false;
        root=new GameObject(name);root.layer=layer;root.transform.SetParent(parent,false);root.transform.localPosition=position;
        Create(model,root.transform,layer);return true;
    }
}
