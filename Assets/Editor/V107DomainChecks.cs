using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V107DomainChecks
{
    static int checks;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        string folder="Docs/0.107.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);checks=0;
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string untouched=JsonUtility.ToJson(GameSaveService.Current);
            var set=Resources.Load<MeshyBiomeSet>(MeshyBiomeSet.Resource);Check(set!=null&&set.models.Length==8,"Missing eight native models");
            foreach(MeshyBiomeKind kind in Enum.GetValues(typeof(MeshyBiomeKind)))
            {
                var model=set.Find(kind);Check(model!=null,"Missing model "+kind);
                Check(model.geometryBounds.size.y>.1f&&Mathf.Abs(model.geometryBounds.min.y)<.002f,"Grounding differs "+kind);
                var renderers=model.prefab.GetComponentsInChildren<Renderer>(true);Check(renderers.Length==3,"Three LODs required");
                Check(model.prefab.GetComponentsInChildren<Collider>(true).Length==0,"Visual collider added");
                Check(model.prefab.GetComponentsInChildren<Camera>(true).Length==0,"Visual camera added");
                Check(model.prefab.GetComponentsInChildren<Animator>(true).Length==0,"Reference action treated as animation");
                var groups=model.prefab.GetComponentsInChildren<LODGroup>(true);Check(groups.Length==1&&groups[0].lodCount==3,"Duplicate/missing LOD owner");
                int previous=int.MaxValue;
                foreach(var level in groups[0].GetLODs())
                {
                    Check(level.renderers.Length==1,"Unexpected per-level renderer count");var r=level.renderers[0];var mesh=MeshyBiomesBuilder.Mesh(r);
                    Check(mesh!=null&&mesh.uv.Length==mesh.vertexCount,"UV missing "+kind);
                    Check(mesh.normals.Length==mesh.vertexCount&&mesh.tangents.Length==mesh.vertexCount,"Normals/tangents missing");
                    Check(mesh.triangles.Length/3<previous,"LOD does not reduce geometry");previous=mesh.triangles.Length/3;
                    Check(r.sharedMaterial==model.surface,"Shared surface not reused");
                    if(kind==MeshyBiomeKind.WolfMount)
                    {
                        var skin=r as SkinnedMeshRenderer;Check(skin!=null&&skin.bones.Length==51&&mesh.bindposes.Length==51,"Wolf joints lost");
                        Check(mesh.boneWeights.All(w=>w.weight0+w.weight1+w.weight2+w.weight3>.99f),"Unweighted wolf vertex");
                    }
                    else Check(r is MeshRenderer&&mesh.bindposes.Length==0,"Static prop became skin");
                }
                foreach(string map in new[]{"_BaseMap","_BumpMap","_MetallicGlossMap"})
                {
                    var texture=model.surface.GetTexture(map);Check(texture!=null&&texture.width==2048&&texture.height==2048,"Missing 2K PBR "+kind+map);
                    var importer=AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) as TextureImporter;
                    Check(importer!=null&&importer.sRGBTexture==(map=="_BaseMap"),"PBR colorspace differs");
                }
            }
            var parent=new GameObject("Biome107DomainFixture");
            try
            {
                foreach(MeshyBiomeKind kind in Enum.GetValues(typeof(MeshyBiomeKind)))
                {
                    if(kind==MeshyBiomeKind.WolfMount)continue;
                    var prop=MeshyBiomePresentation.Spawn(kind,parent.transform,29,new Vector3(1,0,2),30);
                    Check(prop!=null&&prop.GetComponent<MeshyBiomeProp>().Kind==kind,"Prop mapping differs");
                    Check(prop.GetComponentsInChildren<Collider>(true).Length==0,"Decoration changes navmesh/raycasts");
                }
                var obstacle=new TacticalObstacleState{kind=3,x=2,z=4,width=2,depth=2,height=2,rotation=30};
                string before=JsonUtility.ToJson(obstacle);
                Check(MeshyBiomePresentation.TryObstacle(BattlefieldType.Cavern,obstacle,parent.transform,29),"Cavern crystal missing");
                Check(before==JsonUtility.ToJson(obstacle),"Visual changes logical obstacle");
                obstacle.kind=4;Check(!MeshyBiomePresentation.TryObstacle(BattlefieldType.Cavern,obstacle,parent.transform,29),"Climbable platform replaced");
                obstacle.kind=3;Check(!MeshyBiomePresentation.TryObstacle(BattlefieldType.FrozenPass,obstacle,parent.transform,29),"Ice biome replaced");
                var run=new MissionRun{battlefield=BattlefieldType.Cavern,openWorld=true,mapHalfWidth=30,mapHalfDepth=22,extractionZ=-18};
                before=JsonUtility.ToJson(run);MeshyBiomePresentation.BuildOutskirts(run,parent.transform,29);
                Check(before==JsonUtility.ToJson(run),"Decoration changes mission");
                var unit=V106DomainChecks.Sample(MeshyCreatureKind.Goblin,true);unit.mountType="Lobo de Guerra Goblin";
                before=JsonUtility.ToJson(unit);var avatar=ProceduralAvatarFactory.Build(unit,parent.transform,29);
                var views=avatar.GetComponentsInChildren<MeshyCreatureView>(true);
                Check(views.Any(v=>v.Kind==MeshyCreatureKind.WolfMount)&&!views.Any(v=>v.Kind==MeshyCreatureKind.Horse),"Wolf silently becomes horse");
                Check(views.Any(v=>v.Kind==MeshyCreatureKind.Goblin),"Mounted goblin loses supplied rider");
                var rider=views.Single(v=>v.Kind==MeshyCreatureKind.Goblin);
                float pelvis=avatar.transform.InverseTransformPoint(rider.Bone("Bone_000").position).y;
                Check(pelvis>.85f&&pelvis<1.3f,"Goblin pelvis not seated in wolf saddle");
                Check(Mathf.Abs(avatar.transform.InverseTransformPoint(rider.Bone("Bone_000").position).z)<.25f,"Goblin seated behind saddle instead of on it");
                var motion=avatar.GetComponent<ProceduralAvatarMotion>();motion.CaptureRestTransform();int nodes=avatar.GetComponentsInChildren<Transform>(true).Length;
                for(int i=0;i<100;i++){parent.transform.position=Vector3.right*i*.01f;motion.Apply(unit,i*.05f);}
                Check(before==JsonUtility.ToJson(unit),"Gait changes combat unit");
                Check(nodes==avatar.GetComponentsInChildren<Transform>(true).Length,"Gait creates objects");
                var mount=views.Single(v=>v.Kind==MeshyCreatureKind.WolfMount);
                foreach(string bone in set.Find(MeshyBiomeKind.WolfMount).gaitBones)Check(mount.Bone(bone)!=null,"Missing wolf leg root");
                var position=new Vector3(3,0,7);
                Check(MeshyCreaturePresentation.TryCreateMountPickup(unit.mountType,"Wolf107Pickup",parent.transform,position,29,out var pickup),"Wolf pickup missing");
                Check(pickup.transform.localPosition==position&&pickup.GetComponentInChildren<MeshyCreatureView>().Kind==MeshyCreatureKind.WolfMount,"Pickup identity/position differs");
                Check(pickup.GetComponentsInChildren<Collider>(true).Length==0,"Pickup visual adds collision");
                Check(MeshyCreaturePresentation.MountModel("Javali de Guerra")==null,"Boar becomes wolf");
                Check(MeshyCreaturePresentation.MountModel("Corcel Sombrio").kind==MeshyCreatureKind.Horse,"Horse mapping regressed");
                MeshyBiomePresentation.UseLegacyForComparison=true;
                Check(MeshyCreaturePresentation.MountModel(unit.mountType)==null,"Legacy comparison does not isolate new visuals");
            }
            finally{MeshyBiomePresentation.UseLegacyForComparison=false;UnityEngine.Object.DestroyImmediate(parent);}
            Check(untouched==JsonUtility.ToJson(GameSaveService.Current),"Presentation changes isolated save/RNG");
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nNative UV/PBR/LOD, wolf skin, official mapping, presentation purity. No GPU/device claim.");EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
