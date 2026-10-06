using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    // Automated scene dependency test, not artistic approval or a human playtest.
    public static void SceneNavigationBatch()
    {
        GameObject scene=null;
        try
        {
            Require(GameSaveService.IsValidationSession,"Validation session required");checks=0;
            var save=SimulationContext.Fresh(90900);save.navigationRulesVersion=1;
            var party=CampaignSimulation.MakeParty(save,5,2,8);
            var a=MissionSimulation.Create(party,90901,1,save);a.briefingAcknowledged=true;MissionSimulation.BeginBattle(a);
            string initial=JsonUtility.ToJson(a);
            for(int i=0;i<120&&a.phase==MissionPhase.Active;i++)MissionSimulation.Step(a,.05f,0,0,false,false,true);
            int noSceneHash=MissionReplayRules.Checksum(a);
            var b=JsonUtility.FromJson<MissionRun>(initial);
            scene=new GameObject("V090NavigationDiagnostic");scene.layer=28;
            var ground=new GameObject("GroundCollider");ground.layer=28;ground.transform.SetParent(scene.transform);
            ground.transform.localPosition=new Vector3(0,-.1f,0);
            ground.AddComponent<BoxCollider>().size=new Vector3(60,.2f,48);
            foreach(var obstacle in b.tacticalObstacles)
            {
                if(obstacle.kind==4)continue;var obj=new GameObject("ObstacleCollider");obj.layer=28;obj.transform.SetParent(scene.transform);
                obj.transform.localPosition=new Vector3(obstacle.x,obstacle.height*.5f,obstacle.z);
                obj.transform.localRotation=Quaternion.Euler(0,obstacle.rotation,0);
                obj.AddComponent<BoxCollider>().size=new Vector3(obstacle.width,obstacle.height,obstacle.depth);
            }
            var native=scene.AddComponent<TacticalNavMeshRuntime>();native.Build(b,28);
            Require(native.Ready,"Native diagnostic did not bake; scene comparison would be inconclusive");
            for(int i=0;i<120&&b.phase==MissionPhase.Active;i++)MissionSimulation.Step(b,.05f,0,0,false,false,true);
            Require(noSceneHash==MissionReplayRules.Checksum(b),"Active native surface changed logical trajectory");
            UnityEngine.Object.DestroyImmediate(scene);scene=null;
            Directory.CreateDirectory("Docs/0.90.0");File.WriteAllText("Docs/0.90.0/scene-navigation-result.txt","PASS "+checks+"; identical 120-tick hash with/without an active baked surface: "+noSceneHash+". Not cross-platform IL2CPP or an entire campaign.\n");
            Debug.Log("V090_SCENE_NAVIGATION_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
        finally{if(scene!=null)UnityEngine.Object.DestroyImmediate(scene);}
    }
}
