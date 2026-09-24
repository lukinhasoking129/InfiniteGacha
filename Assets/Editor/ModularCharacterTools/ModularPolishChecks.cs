using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Geometry/animation evidence for 0.45.1. Never touches a real campaign.
public static class ModularPolishChecks
{
    const string Folder="Docs/Visual-v044/Polish";
    public static void Baseline(){Execute(false);}
    public static void Batch(){Execute(true);}
    static void Execute(bool validate)
    {
        try{if(validate)ModularCharacterBuild.Build();Run(validate);EditorApplication.Exit(0);}
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Run(bool validate)
    {
        Require(GameSaveService.IsValidationSession,"Isolated save required");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Directory.CreateDirectory(Folder);
        var report=new StringBuilder();
        if(validate)Validate(report);
        var camera=new GameObject("PolishCamera").AddComponent<Camera>();
        camera.orthographic=true;camera.nearClipPlane=.01f;camera.farClipPlane=50;
        camera.backgroundColor=new Color(.037f,.048f,.075f);camera.clearFlags=CameraClearFlags.SolidColor;
        foreach(bool female in new[]{false,true}){
            var hero=CharacterSliceStage.Sample(female);hero.weapon=HeroWeapon.Axe;hero.offHandWeapon=HeroWeapon.None;
            hero.armor=female?HeroArmor.Chainmail:HeroArmor.None;
            var go=ProceduralAvatarFactory.Build(hero,null,0);var view=go.GetComponent<ModularCharacterView>();view.enabled=false;
            go.GetComponentInChildren<LODGroup>().ForceLOD(0);
            string label=female?"Female":"Male";
            foreach(string pose in new[]{"Idle","Chop"})for(int n=0;n<5;n++){
                float t=pose=="Idle"?.35f:.12f+n*.20f;view.Sample(pose,t);
                var mesh=view.MainGrip.GetComponentInChildren<MeshFilter>().transform;
                Vector3 point=mesh.TransformPoint(.30f,0,.35f),edge=mesh.TransformDirection(Vector3.right);
                view.Sample(pose,t+.01f);Vector3 velocity=mesh.TransformPoint(.30f,0,.35f)-point;
                report.AppendLine(label+" "+pose+" "+t+" edge="+view.Model.InverseTransformDirection(edge)+" travel="+view.Model.InverseTransformDirection(velocity.normalized)+" dot="+Vector3.Dot(edge.normalized,velocity.normalized));
                view.Sample(pose,t);
                camera.orthographicSize=1.55f;camera.transform.position=new Vector3(2.3f,1.7f,-5);camera.transform.LookAt(new Vector3(0,1.12f,0));
                Save(camera,label+"-"+pose+"-"+n+(validate?"-after":"-before"),800,1000);
            }
            view.Sample("Idle",.35f);
            var head=go.GetComponentsInChildren<Transform>(true).First(b=>b.name=="Head");
            camera.orthographicSize=.285f;camera.transform.position=head.position+new Vector3(.055f,.09f,-3);camera.transform.LookAt(head.position+Vector3.up*.13f);
            Save(camera,label+"-face"+(validate?"-after":"-before"),800,800);
            if(validate){
                foreach(string side in new[]{"Right","Left"}){
                    // Main hand holds the axe; other hand provides a relaxed
                    // anatomical reference. No cropped-out weapon connection.
                    var hand=go.GetComponentsInChildren<Transform>(true).First(b=>b.name==side+"Hand");
                    camera.orthographicSize=.22f;camera.transform.position=hand.position+new Vector3(side=="Right"?.9f:-.9f,.2f,-2);
                    camera.transform.LookAt(hand.position);
                    Save(camera,label+"-hand-"+side,800,800);
                }
                camera.orthographicSize=1.55f;camera.transform.position=new Vector3(5,1.4f,0);camera.transform.LookAt(new Vector3(0,1.12f,0));
                view.Sample("Chop",.55f);Save(camera,label+"-axe-profile",800,1000);
            }
            UnityEngine.Object.DestroyImmediate(go);
        }
        UnityEngine.Object.DestroyImmediate(camera.gameObject);
        File.WriteAllText(Folder+(validate?"/checks.txt":"/baseline.txt"),report.ToString());
        Debug.Log(validate?"V0451_POLISH_PASS":"V0451_BASELINE_CAPTURED");
    }
    static void Validate(StringBuilder report)
    {
        int poses=0;float weakestCut=1;
        foreach(bool female in new[]{false,true})foreach(int body in new[]{0,1,2}){
            var hero=CharacterSliceStage.Sample(female);hero.weapon=hero.offHandWeapon=HeroWeapon.Axe;hero.armor=HeroArmor.Plate;
            var profile=CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade);profile.bodyShape=body;
            var go=ModularCharacterFactory.Create(profile,null,0);var view=go.GetComponent<ModularCharacterView>();view.enabled=false;view.Bind(hero,null);
            var bones=go.GetComponentsInChildren<Transform>(true);var root=go.transform.position;
            Require(go.GetComponentsInChildren<Renderer>().Any(r=>r.name=="TopLining_LOD0"),"Armor must use fitted lining");
            Require(!go.GetComponentsInChildren<Renderer>().Any(r=>r.name=="Bottom2_LOD0"||r.name=="Bottom5_LOD0"),"No knee patches under plate");
            foreach(string motion in new[]{"Idle","Walk","Run","Chop","Guard"})for(int frame=0;frame<24;frame++){
                float duration=ModularCharacterFactory.Definition.motions.First(c=>c.name==motion).length;
                float phase=frame/24f,t=phase*duration;view.Sample(motion,t);
                foreach(string side in new[]{"Right","Left"}){
                    var grip=bones.First(b=>b.name=="Socket.Hand."+(side=="Right"?"R":"L"));
                    var mesh=grip.GetComponentInChildren<MeshFilter>().transform;
                    var shaft=mesh.TransformDirection(Vector3.forward).normalized;var edge=mesh.TransformDirection(Vector3.right).normalized;
                    var knuckles=(bones.First(b=>b.name==side+"IndexProximal").position-bones.First(b=>b.name==side+"LittleProximal").position).normalized;
                    Require(Vector3.Dot(shaft,knuckles)>.94f,"Tool head exits on thumb/index side: "+side);
                    Require(Vector3.Distance(mesh.TransformPoint(Vector3.zero),grip.position)<.0002f,"Physical tool handle in palm");
                    if(motion!="Chop"||side=="Left")Require(Vector3.Dot(edge,view.Model.forward)>.9f,"Resting cutting edge must face forwards");
                    if(motion=="Chop"&&side=="Right"&&phase>.43f&&phase<.54f){
                        var before=mesh.TransformPoint(.30f,0,.35f);view.Sample(motion,t+.004f);
                        float alignment=Vector3.Dot(edge,(mesh.TransformPoint(.30f,0,.35f)-before).normalized);weakestCut=Mathf.Min(weakestCut,alignment);
                        Require(alignment>.65f,"Axe cutting edge must lead actual impact travel: "+alignment);view.Sample(motion,t);
                    }
                    Require(!float.IsNaN(grip.position.x),"Finite two-bone pose");poses++;
                }
                Require(go.transform.position==root,"Presentation cannot move simulation root");
            }
            // Imported locomotion must close the loop rather than dropping its endpoint.
            foreach(string motion in new[]{"Idle","Walk","Run"}){
                var clip=ModularCharacterFactory.Definition.motions.First(c=>c.name==motion);
                view.Sample(motion,0);var joint=bones.First(b=>b.name=="RightUpperLeg");var rest=joint.localRotation;
                view.Sample(motion,clip.length-.0001f);Require(Quaternion.Angle(rest,joint.localRotation)<.5f,"Loop endpoint: "+motion);
            }
            UnityEngine.Object.DestroyImmediate(go);
        }
        report.AppendLine("PASS: "+poses+" asymmetric axe grip poses; two anatomies, three body profiles, both hands, five movements. Minimum cutting-edge/travel dot: "+weakestCut);
        report.AppendLine("PASS: fitted armor lining; idle/walk/run loop closure; simulation root unchanged. Does not certify zero mesh clipping in all combinations.");
    }
    static void Save(Camera camera,string name,int width,int height)
    {
        var prior=RenderTexture.active;var rt=new RenderTexture(width,height,24){antiAliasing=4};rt.Create();camera.targetTexture=rt;
        camera.Render();RenderTexture.active=rt;var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Folder+"/"+name+".png",image.EncodeToPNG());
        camera.targetTexture=null;RenderTexture.active=prior;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);
    }
    static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
}
