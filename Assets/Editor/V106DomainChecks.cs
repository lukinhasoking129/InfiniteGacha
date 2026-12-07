using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V106DomainChecks
{
    static int checks;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public static CombatUnit Sample(MeshyCreatureKind kind,bool mounted=false)
    {
        var unit=V104DomainChecks.Sample(HeroWeapon.Sword);unit.enemy=true;unit.mounted=mounted;
        unit.id="meshy106-"+kind;unit.name=kind.ToString();unit.enemyVariant=EnemyVariant.Standard;
        unit.enemyArchetype=WorldEnemyArchetype.Goblins;
        if(kind==MeshyCreatureKind.Ogre)unit.enemyVariant=EnemyVariant.Ogre;
        if(kind==MeshyCreatureKind.Werewolf){unit.enemyArchetype=WorldEnemyArchetype.Wolves;unit.enemyVariant=EnemyVariant.PackAlpha;}
        if(kind==MeshyCreatureKind.Mantis||kind==MeshyCreatureKind.Beetle)
        {unit.enemyArchetype=WorldEnemyArchetype.GiantInsects;unit.name=kind==MeshyCreatureKind.Mantis?"Louva-a-deus gigante":"Besouro couraçado";}
        if(kind==MeshyCreatureKind.Horse){unit.enemy=false;unit.mounted=true;}
        return unit;
    }
    public static void RunBatch()
    {
        string folder="Docs/0.106.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);checks=0;
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string untouched=JsonUtility.ToJson(GameSaveService.Current);
            var set=Resources.Load<MeshyCreatureSet>(MeshyCreatureSet.Resource);Check(set!=null&&set.models.Length==6,"Missing six native models");
            for(int i=0;i<6;i++)
            {
                var kind=(MeshyCreatureKind)i;var model=set.Find(kind);Check(model!=null,"Missing model "+kind);
                Check(model.sourceBoneCount==MeshyCreaturesBuilder.Bones[i],"Bone receipt differs");
                var renderers=model.prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);Check(renderers.Length==3,"Three skinned LODs required");
                Check(model.prefab.GetComponentsInChildren<Collider>(true).Length==0,"Visual collider added");
                Check(model.prefab.GetComponentsInChildren<Camera>(true).Length==0,"Visual camera added");
                Check(model.prefab.GetComponentsInChildren<Animator>(true).Length==0,"Reference action treated as animation");
                Check(model.prefab.GetComponentsInChildren<LODGroup>(true).Length==1,"Duplicate LOD owners");
                foreach(var r in renderers)
                {
                    var mesh=r.sharedMesh;Check(mesh!=null&&mesh.uv.Length==mesh.vertexCount,"UV missing");
                    Check(mesh.bindposes.Length==model.sourceBoneCount&&r.bones.Length==model.sourceBoneCount,"Skin joints lost");
                    Check(mesh.normals.Length==mesh.vertexCount&&mesh.tangents.Length==mesh.vertexCount,"Normals/tangents missing");
                    Check(mesh.boneWeights.All(w=>w.weight0+w.weight1+w.weight2+w.weight3>.99f),"Unweighted mesh vertex");
                    Check(r.sharedMaterial==model.surface,"Shared surface not reused");
                }
                var unit=Sample(kind);string before=JsonUtility.ToJson(unit);var parent=new GameObject("Creature106fixture");
                try
                {
                    var avatar=ProceduralAvatarFactory.Build(unit,parent.transform,29);
                    var views=avatar.GetComponentsInChildren<MeshyCreatureView>(true);
                    Check(views.Any(v=>v.Kind==kind),"Official factory bypasses new visual "+kind);
                    if(kind==MeshyCreatureKind.Goblin||kind==MeshyCreatureKind.Ogre)
                    {
                        string palm=kind==MeshyCreatureKind.Goblin?"Bone_017":"Bone_024";
                        Check(model.rightGripBone==palm,"Grip uses wrist/forearm instead of source palm");
                        var socket=avatar.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="CreatureWeaponGrip");
                        Check(socket.parent.name==palm,"Weapon detached from source palm");
                    }
                    var motion=avatar.GetComponent<ProceduralAvatarMotion>();Check(motion!=null,"Official motion adapter absent");
                    motion.CaptureRestTransform();int children=avatar.GetComponentsInChildren<Transform>(true).Length;
                    for(int n=0;n<100;n++){parent.transform.position=Vector3.right*n*.01f;motion.Apply(unit,n*.05f);}
                    Check(children==avatar.GetComponentsInChildren<Transform>(true).Length,"Pose rebuilds hierarchy");
                    Check(JsonUtility.ToJson(unit)==before,"Pose mutates combat unit");
                    Check(avatar.GetComponentsInChildren<Collider>(true).Length==0,"Runtime collider added");
                }
                finally{UnityEngine.Object.DestroyImmediate(parent);}
            }
            var ordinary=Sample(MeshyCreatureKind.Werewolf);ordinary.enemyVariant=EnemyVariant.Standard;
            Check(!MeshyCreaturePresentation.TryResolve(ordinary,out _),"Ordinary quadruped silently replaced");
            var wasp=Sample(MeshyCreatureKind.Mantis);wasp.name="Vespa da Torre";
            Check(!MeshyCreaturePresentation.TryResolve(wasp,out _),"Wasp silently becomes mantis");
            var human=Sample(MeshyCreatureKind.Goblin);human.enemy=false;
            Check(!MeshyCreaturePresentation.TryResolve(human,out _),"Hero becomes enemy model");
            var wolfMount=Sample(MeshyCreatureKind.Horse);wolfMount.mountType="Lobo de Guerra Goblin";
            var wolfModel=MeshyCreaturePresentation.MountModel(wolfMount.mountType);
            Check(wolfModel==null||wolfModel.kind==MeshyCreatureKind.WolfMount,"Wolf mount silently becomes horse");
            wolfMount.mountType="Javali de Guerra";Check(!MeshyCreaturePresentation.CanAttachMountFor(wolfMount),"Boar silently becomes horse");
            wolfMount.mountType="Corcel Sombrio";Check(MeshyCreaturePresentation.CanAttachMountFor(wolfMount),"Existing corcel excluded");
            var pickupParent=new GameObject("Creature106PickupFixture");
            try
            {
                Vector3 position=new Vector3(3,.2f,7);
                Check(MeshyCreaturePresentation.TryCreateMountPickup("Cavalo robusto","Mount106",pickupParent.transform,position,29,out var pickup),"Equine pickup bypasses native model");
                Check(pickup.name=="Mount106"&&pickup.transform.localPosition==position,"Pickup identity or logical placement changed");
                Check(pickup.GetComponentInChildren<MeshyCreatureView>().Kind==MeshyCreatureKind.Horse,"Pickup model differs");
                Check(pickup.GetComponentsInChildren<Collider>(true).Length==0,"Pickup visual adds collision");
                Check(!MeshyCreaturePresentation.TryCreateMountPickup("Javali de Guerra","Not106",pickupParent.transform,position,29,out var none)&&none==null,"Boar pickup silently becomes horse");
            }
            finally{UnityEngine.Object.DestroyImmediate(pickupParent);}
            Check(untouched==JsonUtility.ToJson(GameSaveService.Current),"Presentation changes validation save");
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nNative UV/skin/LOD/PBR, mapping and presentation purity; no GPU/device claim.");EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
