using UnityEngine;

/// <summary>Existing weapon representatives on the supplied humanoid wrist; no inventory writes.</summary>
public sealed class MeshyCreatureEquipment : MonoBehaviour
{
    MeshyCreatureView view;Transform socket;GameObject current;HeroWeapon shown=(HeroWeapon)(-1);
    Vector3 provisionalPosition;Quaternion provisionalRotation;bool approvedGrip;
    public void Initialize(MeshyCreatureView owner,CombatUnit unit)
    {
        view=owner;var wrist=view.Bone(view.RightGripBone);
        if(wrist==null)return;
        socket=new GameObject("CreatureWeaponGrip").transform;socket.gameObject.layer=gameObject.layer;socket.SetParent(wrist,false);
        socket.localPosition=view.RightGripOffset;
        socket.rotation=view.transform.rotation*Quaternion.Euler(-90,0,0);
        provisionalPosition=socket.localPosition;provisionalRotation=socket.localRotation;Refresh(unit);
    }
    public static GameObject Fallback(HeroWeapon weapon)
    {
        var kit=ModularCharacterFactory.Definition;if(kit==null)return null;
        var family=EquipmentTaxonomyRules.Family(weapon);
        return family==WeaponFamily.Bow?kit.bow:family==WeaponFamily.Crossbow?kit.crossbow:
            family==WeaponFamily.Shield?kit.shield:weapon==HeroWeapon.Pistol?kit.pistol:
            weapon==HeroWeapon.Musket?kit.musket:weapon==HeroWeapon.Rifle?kit.rifle:weapon==HeroWeapon.Chakram?kit.chakram:null;
    }
    public void Refresh(CombatUnit unit)
    {
        if(unit==null||socket==null)return;
        bool useApproved=view.UsesApprovedAnimation;
        if(useApproved!=approvedGrip)
        {
            approvedGrip=useApproved;
            socket.localPosition=useApproved?view.ApprovedSet.gripPosition:provisionalPosition;
            socket.localRotation=useApproved?view.ApprovedSet.gripRotation:provisionalRotation;
        }
        var weapon=unit.fightingUnarmed?HeroWeapon.None:unit.weaponBroken?HeroWeapon.Dagger:
            unit.usingRustyWeapon||unit.weapon==HeroWeapon.None?HeroWeapon.Sword:unit.weapon;
        if(weapon==shown)return;shown=weapon;
        if(current!=null){current.SetActive(false);if(Application.isPlaying)Destroy(current);else DestroyImmediate(current);current=null;}
        if(weapon==HeroWeapon.None)return;
        if(!MeshyWeaponPresentation.TryCreate(socket,weapon,gameObject.layer,out current))
        {
            var prefab=Fallback(weapon);if(prefab==null)return;current=Instantiate(prefab,socket,false);
            var surface=Resources.Load<Material>("Rendering/AnimeToonURP");
            foreach(var r in current.GetComponentsInChildren<Renderer>(true))if(surface!=null)r.sharedMaterial=surface;
        }
        foreach(var node in current.GetComponentsInChildren<Transform>(true))node.gameObject.layer=gameObject.layer;
    }
}
