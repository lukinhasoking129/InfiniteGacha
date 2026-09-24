using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// Combinatorial slot checks plus real renders, not concept illustrations.
public static class ModularWardrobeChecks
{
    const string Output="Docs/Visual-v044/Wardrobe";
    public static void Batch(){try{Run();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void Run()
    {
        Require(GameSaveService.IsValidationSession,"Isolated save required");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);Directory.CreateDirectory(Output);
        int count=0,maxTriangles=0;float minSole=0;
        foreach(bool female in new[]{false,true})for(int top=0;top<12;top++)for(int bottom=0;bottom<6;bottom++)for(int boots=0;boots<3;boots++){
            var h=CharacterSliceStage.Sample(female);h.weapon=HeroWeapon.Spear;h.offHandWeapon=HeroWeapon.None;
            h.armor=new[]{HeroArmor.None,HeroArmor.Leather,HeroArmor.Chainmail,HeroArmor.Plate}[(top+bottom+boots)%4];
            var p=CharacterVisualProfile.Create(h.visualSeed,h.gender,h.role,h.starGrade);p.top=top;p.bottom=bottom;p.boots=boots;p.bodyShape=(top+bottom)%3;
            var go=ModularCharacterFactory.Create(p,null,0);var v=go.GetComponent<ModularCharacterView>();v.enabled=false;v.Bind(h,null);
            var meshes=go.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r=>r.name.EndsWith("LOD0")).ToArray();
            foreach(var prefix in new[]{"Top","Bottom","Boots","Belt"})Require(meshes.Count(r=>r.name.StartsWith(prefix))==1,"Exactly one "+prefix);
            Require(meshes.Count(r=>r.name.StartsWith("Armor"))==(h.armor==HeroArmor.None?0:1),"Exclusive armor tier");
            int triangles=meshes.Sum(m=>m.sharedMesh.triangles.Length/3)+216;maxTriangles=Math.Max(maxTriangles,triangles);
            Require(triangles<=ModularCharacterFactory.Definition.maxLod0Triangles,"Wardrobe exceeds polygon budget: "+triangles);
            if(top==0&&bottom==0&&boots==0)minSole=Mathf.Min(minSole,CheckMotion(v,h));
            UnityEngine.Object.DestroyImmediate(go);count++;
        }
        Capture();CaptureMotion();
        File.WriteAllText(Output+"/checks.txt",count+" wardrobe combinations: two anatomies x 12 tops x 6 bottoms x 3 boots. Three body shapes/four armor states cycled.\nMax triangles with spear: "+maxTriangles+"\nMinimum baked boot sole relative to root (m): "+minSole+"\nSpear/axe/hammer: physical grip centers, attack selection and immutable navigation root.\nCloth collision and slopes are not physically simulated; captures require artistic review.\n");
        Debug.Log("V045_WARDROBE_PASS "+count);
    }
    static float CheckMotion(ModularCharacterView v,HeroInstance hero)
    {
        float minimum=0;var baked=new Mesh();var root=v.transform.position;
        foreach(var weapon in new[]{HeroWeapon.Spear,HeroWeapon.Axe,HeroWeapon.Warhammer}){
            hero.weapon=weapon;v.RefreshEquipment(true);
            string attack=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));
            Require(ModularCharacterFactory.Definition.motions.Any(c=>c.name==attack),"Distinct imported clip "+attack);
            foreach(string motion in new[]{"Idle","Walk","Run",attack})for(int i=0;i<20;i++){
                v.Sample(motion,i*.05f);Require(v.transform.position==root,"IK cannot move simulation root");
                var mesh=v.MainGrip.GetComponentInChildren<MeshFilter>();
                Require(Vector3.Distance(mesh.transform.TransformPoint(Vector3.zero),v.MainGrip.position)<.0002f,"Physical shaft center must stay in palm");
                if(weapon==HeroWeapon.Spear){
                    Require(Vector3.Dot(mesh.transform.TransformDirection(Vector3.forward).normalized,v.Model.forward)>.96f,"Spear must point forwards, not across the body");
                    var support=v.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Socket.Hand.L");
                    float gap=Vector3.Distance(mesh.transform.TransformPoint(0,0,.18f),support.position);
                    var joints=v.GetComponentsInChildren<Transform>(true);
                    var upper=joints.First(t=>t.name=="LeftUpperArm");var lower=joints.First(t=>t.name=="LeftLowerArm");var hand=joints.First(t=>t.name=="LeftHand");
                    Require(gap<.025f,"Support hand must meet shaft: "+motion+" sample "+i+" gap "+gap+" target="+mesh.transform.TransformPoint(0,0,.18f)+" palm="+support.position+" upper="+upper.position+" hand="+hand.position+" lengths="+Vector3.Distance(upper.position,lower.position)+"/"+Vector3.Distance(lower.position,hand.position));
                }
                Require(!float.IsNaN(v.MainGrip.position.x),"Finite pose");
                foreach(var boot in v.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r=>r.name.StartsWith("Boots")&&r.name.EndsWith("LOD0"))){
                    boot.BakeMesh(baked);foreach(var vertex in baked.vertices)minimum=Mathf.Min(minimum,boot.transform.TransformPoint(vertex).y-root.y);
                }
            }
        }
        UnityEngine.Object.DestroyImmediate(baked);Require(minimum>-.020f,"Foot penetration "+minimum);return minimum;
    }
    static void Capture()
    {
        var cam=new GameObject("WardrobeCamera").AddComponent<Camera>();cam.orthographic=true;cam.nearClipPlane=.01f;cam.farClipPlane=50;
        cam.backgroundColor=new Color(.037f,.048f,.075f);cam.clearFlags=CameraClearFlags.SolidColor;
        var root=new GameObject("WardrobeCatalog");
        for(int i=0;i<12;i++){
            var h=CharacterSliceStage.Sample(i%2==1);h.weapon=h.offHandWeapon=HeroWeapon.None;h.armor=HeroArmor.None;
            var p=CharacterVisualProfile.Create(h.visualSeed,h.gender,h.role,h.starGrade);p.top=i;p.bottom=i%6;p.boots=i%3;
            var go=ModularCharacterFactory.Create(p,root.transform,0);var v=go.GetComponent<ModularCharacterView>();v.enabled=false;v.Bind(h,null);v.Sample("Idle",.35f);go.GetComponentInChildren<LODGroup>().ForceLOD(0);
            go.transform.localPosition=new Vector3((i%6-2.5f)*1.20f,i<6?2.7f:0,0);
        }
        cam.orthographicSize=2.85f;cam.transform.position=new Vector3(0,2.55f,-12);cam.transform.LookAt(new Vector3(0,2.55f,0));Save(cam,"Tops",1800,1300);
        UnityEngine.Object.DestroyImmediate(root);
        for(int i=0;i<3;i++){
            var h=CharacterSliceStage.Sample(i==1);h.weapon=new[]{HeroWeapon.Spear,HeroWeapon.Axe,HeroWeapon.Warhammer}[i];h.offHandWeapon=HeroWeapon.None;h.armor=new[]{HeroArmor.Leather,HeroArmor.Chainmail,HeroArmor.Plate}[i];
            var go=ProceduralAvatarFactory.Build(h,null,0);var v=go.GetComponent<ModularCharacterView>();v.enabled=false;go.GetComponentInChildren<LODGroup>().ForceLOD(0);
            cam.orthographicSize=1.55f;cam.transform.position=new Vector3(2.2f,1.4f,-5);cam.transform.LookAt(new Vector3(0,1.12f,0));
            v.Sample("Idle",.35f);Save(cam,"Armor-"+i,900,1100);
            string attack=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(h.weapon));
            for(int frame=0;frame<4;frame++){v.Sample(attack,.15f+frame*.22f);Save(cam,attack+"-"+frame,900,1100);}
            UnityEngine.Object.DestroyImmediate(go);
        }
        UnityEngine.Object.DestroyImmediate(cam.gameObject);
    }
    static void Save(Camera camera,string name,int width,int height,string path=null)
    {
        var old=RenderTexture.active;var rt=new RenderTexture(width,height,24){antiAliasing=4};rt.Create();camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;
        var texture=new Texture2D(width,height,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,width,height),0,0);texture.Apply();File.WriteAllBytes(path??Output+"/"+name+".png",texture.EncodeToPNG());
        RenderTexture.active=old;camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(texture);
    }
    static void CaptureMotion()
    {
        Directory.CreateDirectory("ReviewWork/v045-weapons");
        var views=new ModularCharacterView[3];var objects=new GameObject[3];var motions=new[]{"Thrust","Chop","Smash"};
        for(int i=0;i<3;i++){
            var h=CharacterSliceStage.Sample(i==1);h.weapon=new[]{HeroWeapon.Spear,HeroWeapon.Axe,HeroWeapon.Warhammer}[i];h.offHandWeapon=HeroWeapon.None;h.armor=new[]{HeroArmor.Leather,HeroArmor.Chainmail,HeroArmor.Plate}[i];
            objects[i]=ProceduralAvatarFactory.Build(h,null,0);objects[i].transform.position=new Vector3((i-1)*1.65f,0,0);
            views[i]=objects[i].GetComponent<ModularCharacterView>();views[i].enabled=false;objects[i].GetComponentInChildren<LODGroup>().ForceLOD(0);
        }
        var cam=new GameObject("WeaponMotionCamera").AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=1.7f;cam.nearClipPlane=.01f;cam.farClipPlane=30;
        cam.transform.position=new Vector3(3.2f,2.3f,-7);cam.transform.LookAt(new Vector3(0,1.1f,0));cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.037f,.048f,.075f);
        for(int frame=0;frame<180;frame++){
            for(int i=0;i<3;i++)views[i].Sample(frame<30?"Idle":frame>=150?"Walk":motions[i],frame/30f);
            Save(cam,"Motion",1280,720,"ReviewWork/v045-weapons/frame-"+frame.ToString("D4")+".png");
        }
        foreach(var go in objects)UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(cam.gameObject);
    }
    static void Require(bool b,string message){if(!b)throw new InvalidOperationException(message);}
}
