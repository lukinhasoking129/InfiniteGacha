using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// Checks the anatomical side of the grip, not just the socket's position.
public static class ModularGripChecks
{
    public static void Batch()
    {
        try { Run(); EditorApplication.Exit(0); }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void Run()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Directory.CreateDirectory("Docs/Visual-v044/Grip");
        int samples=0;
        foreach(bool female in new[]{false,true})
        foreach(var weapon in new[]{HeroWeapon.LongSword,HeroWeapon.ShortSword,HeroWeapon.Dagger})
        {
            var hero=CharacterSliceStage.Sample(female);hero.weapon=hero.offHandWeapon=weapon;
            var go=ProceduralAvatarFactory.Build(hero,null,0);var view=go.GetComponent<ModularCharacterView>();view.enabled=false;
            go.GetComponentInChildren<LODGroup>().ForceLOD(0);
            var transforms=go.GetComponentsInChildren<Transform>(true);
            foreach(string pose in new[]{"Idle","Walk","Slash","Guard"})for(int frame=0;frame<12;frame++)
            {
                view.Sample(pose,frame/12f);
                foreach(string side in new[]{"Right","Left"})
                {
                    var index=transforms.First(t=>t.name==side+"IndexProximal");
                    var little=transforms.First(t=>t.name==side+"LittleProximal");
                    var grip=transforms.First(t=>t.name=="Socket.Hand."+(side=="Right"?"R":"L"));
                    var blade=grip.GetComponentInChildren<MeshFilter>().transform;
                    var direction=(blade.TransformPoint(0,0,.82f)-blade.TransformPoint(0,0,.03f)).normalized;
                    float alignment=Vector3.Dot(direction,(index.position-little.position).normalized);
                    if(alignment<.95f)throw new InvalidOperationException("Blade must exit on index/thumb side: "+side+" "+pose+" "+alignment);
                    if(pose=="Idle")
                    {
                        var forward=view.Model.InverseTransformDirection(direction);
                        if(forward.z<.85f||Mathf.Abs(forward.x)>.15f)
                            throw new InvalidOperationException("Resting blade points inward/backwards: "+side+" "+forward);
                    }
                    samples++;
                }
            }
            if(female&&weapon==HeroWeapon.LongSword)Capture(view,transforms);
            UnityEngine.Object.DestroyImmediate(go);
        }
        File.WriteAllText("Docs/Visual-v044/Grip/checks.txt", "PASS: "+samples+" blade-direction samples; two anatomies, both hands, three blade sizes, four motions. Guard exits toward index/thumb, not little finger. Idle points forwards, not into torso.\nThis verifies orientation, not absence of every finger/weapon intersection.\n");
        Debug.Log("V0443_GRIP_PASS "+samples);
    }
    static void Capture(ModularCharacterView view,Transform[] bones)
    {
        var camera=new GameObject("GripCamera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=.24f;
        camera.backgroundColor=new Color(.037f,.048f,.075f);camera.clearFlags=CameraClearFlags.SolidColor;camera.nearClipPlane=.01f;camera.farClipPlane=20;
        foreach(string side in new[]{"Right","Left"})
        foreach(string angle in new[]{"front","back"})
        {
            view.Sample("Idle",.4f);var hand=bones.First(t=>t.name==side+"Hand");
            camera.transform.position=hand.position+new Vector3(side=="Right"?.8f:-.8f,.2f,angle=="front"?-2:2);
            camera.transform.LookAt(hand.position+Vector3.down*.07f);
            string capture="Grip-"+side+"-"+angle;
            ModularCharacterChecks.CaptureCamera(camera,capture,800,800);
            File.Copy("Docs/Visual-v044/Captures/"+capture+".png","Docs/Visual-v044/Grip/"+side+"-"+angle+".png",true);
        }
        UnityEngine.Object.DestroyImmediate(camera.gameObject);
    }
}
