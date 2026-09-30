using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class V063ModularVisualChecks
{
    const string Folder="Docs/0.63.0/Captures";
    const int Size=1024;
    [MenuItem("Infinite Gacha/Visual v063/Capture dwarf and rider")]
    public static void CaptureSamples()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        Directory.CreateDirectory(Folder);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cameraRoot=new GameObject("V063CaptureCamera");
        var camera=cameraRoot.AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.75f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.12f,.17f,.24f);
        var lightRoot=new GameObject("V063KeyLight");var light=lightRoot.AddComponent<Light>();
        light.type=LightType.Directional;light.intensity=1.3f;lightRoot.transform.rotation=Quaternion.Euler(42,-25,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.52f,.59f,.68f);
        var definition=ModularCharacterFactory.Definition;
        var originalSurface=definition.surface;
        Material urpSurface=null;
        if(GameRenderPipeline.IsUrp)
        {
            var urpSource=Resources.Load<Material>("Rendering/ManhwaCharacterURP");
            if(urpSource==null||urpSource.shader==null)throw new InvalidOperationException("URP character shader missing");
            urpSurface=new Material(originalSurface){shader=urpSource.shader};
            definition.surface=urpSurface;
        }
        var floor=GameObject.CreatePrimitive(PrimitiveType.Plane);floor.name="ReviewFloor";
        floor.transform.localScale=Vector3.one*.45f;
        floor.GetComponent<Renderer>().sharedMaterial=new Material(GameRenderPipeline.Flat){color=new Color(.25f,.28f,.30f)};
        CaptureDwarf(camera,false,6300101);
        CaptureDwarf(camera,true,6300102);
        CaptureRider(camera,false,6300201);
        CaptureRider(camera,true,6300202);
        CaptureRace(camera,HeroRace.Fae,false,6300301);
        CaptureRace(camera,HeroRace.Fae,true,6300302);
        CaptureRace(camera,HeroRace.Sylvan,false,6300401);
        CaptureRace(camera,HeroRace.Sylvan,true,6300402);
        CaptureRace(camera,HeroRace.Beastkin,false,6300501);
        CaptureRace(camera,HeroRace.Beastkin,true,6300502);
        CaptureRace(camera,HeroRace.Draconid,false,6300601);
        CaptureRace(camera,HeroRace.Draconid,true,6300602);
        CaptureRace(camera,HeroRace.Revenant,false,6300701);
        CaptureRace(camera,HeroRace.Revenant,true,6300702);
        CaptureRace(camera,HeroRace.Demonkin,false,6300801);
        CaptureRace(camera,HeroRace.Demonkin,true,6300802);
        HeroRace[] mountedRaces={HeroRace.Dwarf,HeroRace.Fae,HeroRace.Sylvan,
            HeroRace.Beastkin,HeroRace.Draconid,HeroRace.Revenant,HeroRace.Demonkin};
        for(int index=0;index<mountedRaces.Length;index++)
        {
            CaptureMountedRace(camera,mountedRaces[index],false,6310001+index*10);
            CaptureMountedRace(camera,mountedRaces[index],true,6310002+index*10);
        }
        CaptureWeapon(camera,HeroWeapon.Pistol,6300901);
        CaptureWeapon(camera,HeroWeapon.Musket,6300902);
        CaptureWeapon(camera,HeroWeapon.Rifle,6300903);
        CaptureWeapon(camera,HeroWeapon.Chakram,6300904);
        File.WriteAllText(Folder+"/visual-index.txt",
            "Unity 2022.3.62f3 Editor; RenderTexture "+Size+"x"+Size+"; orthographic camera size 1.75.\n"+
            "Seeds: dwarf 6300101/02, rider 6300201/02, fae 6300301/02, sylvan 6300401/02, beastkin 6300501/02, draconid 6300601/02, revenant 6300701/02, demonkin 6300801/02 (male/female).\n"+
            "Weapon review seeds: Pistol 6300901, Musket 6300902, Rifle 6300903, Chakram 6300904; idle and attack.\n"+
            "Mounted non-human review: Dwarf through Demonkin order, seeds 6310001/02 + 10 per race (male/female).\n"+
            "Angles: front (0,1.45,-6), profile (6,1.45,0), back (0,1.45,6); aim (0,1.24,0).\n"+
            "Runtime mesh/prefab path via ModularCharacterFactory.TryBuild; isolated validation scene.\n");
        UnityEngine.Object.DestroyImmediate(floor.GetComponent<Renderer>().sharedMaterial);
        UnityEngine.Object.DestroyImmediate(floor);UnityEngine.Object.DestroyImmediate(lightRoot);UnityEngine.Object.DestroyImmediate(cameraRoot);
        definition.surface=originalSurface;
        if(urpSurface!=null)UnityEngine.Object.DestroyImmediate(urpSurface);
        Debug.Log("V063_VISUAL_CAPTURE_OK "+Folder);
    }
    static void CaptureDwarf(Camera camera,bool female,int seed)
    {
        var hero=new HeroInstance {visualSeed=seed,gender=female?HeroGender.Feminino:HeroGender.Masculino,
            race=HeroRace.Dwarf,role=HeroRole.Vanguard,starGrade=3,weapon=HeroWeapon.Sword};
        if(!ModularCharacterFactory.TryBuild(hero,null,0,out var avatar))throw new InvalidOperationException("Dwarf kit not ready");
        ShootAngles(camera,avatar,female?"Dwarf-Female":"Dwarf-Male");
        UnityEngine.Object.DestroyImmediate(avatar);
    }
    static void CaptureRider(Camera camera,bool female,int seed)
    {
        var unit=new CombatUnit {visualSeed=seed,gender=female?HeroGender.Feminino:HeroGender.Masculino,
            race=HeroRace.Human,role=HeroRole.Vanguard,starGrade=3,weapon=HeroWeapon.Sword,
            mounted=true,mountType="Cavalo de Campanha"};
        if(!ModularCharacterFactory.TryBuild(unit,null,0,out var avatar))throw new InvalidOperationException("Rider kit not ready");
        ShootAngles(camera,avatar,female?"Rider-Female":"Rider-Male");
        UnityEngine.Object.DestroyImmediate(avatar);
    }
    static void CaptureRace(Camera camera,HeroRace race,bool female,int seed)
    {
        var hero=new HeroInstance {visualSeed=seed,gender=female?HeroGender.Feminino:HeroGender.Masculino,
            race=race,role=HeroRole.Vanguard,starGrade=3,weapon=HeroWeapon.Sword};
        if(!ModularCharacterFactory.TryBuild(hero,null,0,out var avatar))
            throw new InvalidOperationException(race+" kit not ready");
        ShootAngles(camera,avatar,race+(female?"-Female":"-Male"));
        UnityEngine.Object.DestroyImmediate(avatar);
    }
    static void CaptureMountedRace(Camera camera,HeroRace race,bool female,int seed)
    {
        var unit=new CombatUnit {visualSeed=seed,gender=female?HeroGender.Feminino:HeroGender.Masculino,
            race=race,role=HeroRole.Vanguard,starGrade=3,weapon=HeroWeapon.Sword,
            mounted=true,mountType="Cavalo de Campanha"};
        if(!ModularCharacterFactory.TryBuild(unit,null,0,out var avatar))
            throw new InvalidOperationException(race+" mounted kit not ready");
        var view=avatar.GetComponent<ModularCharacterView>();
        if(view==null||!view.IsMounted||avatar.GetComponentInChildren<ModularMountVisual>()==null)
            throw new InvalidOperationException(race+" mounted visual missing");
        string required=race==HeroRace.Dwarf?"DwarfHeadDetail":race==HeroRace.Fae?"FaeWings":
            race==HeroRace.Sylvan?"SylvanEars":race+"Traits";
        bool hasTrait=false;
        foreach(var renderer in view.Model.GetComponentsInChildren<Renderer>())
            if(renderer.name.StartsWith(required)){hasTrait=true;break;}
        if(!hasTrait)throw new InvalidOperationException(race+" mounted trait inactive");
        ShootAngles(camera,avatar,"Mounted-"+race+(female?"-Female":"-Male"));
        UnityEngine.Object.DestroyImmediate(avatar);
    }
    static void CaptureWeapon(Camera camera,HeroWeapon weapon,int seed)
    {
        var hero=new HeroInstance {visualSeed=seed,gender=HeroGender.Masculino,
            race=HeroRace.Human,role=HeroRole.Vanguard,starGrade=3,weapon=weapon};
        if(!ModularCharacterFactory.TryBuild(hero,null,0,out var avatar))
            throw new InvalidOperationException(weapon+" kit not ready");
        var view=avatar.GetComponent<ModularCharacterView>();
        ShootAngles(camera,avatar,weapon.ToString());
        string motion=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));
        view.Sample(motion,.25f);
        camera.transform.position=new Vector3(0,1.45f,-6);camera.transform.LookAt(new Vector3(0,1.24f,0));
        Capture(camera,Folder+"/"+weapon+"-attack-front.png");
        camera.transform.position=new Vector3(6,1.45f,0);camera.transform.LookAt(new Vector3(0,1.24f,0));
        Capture(camera,Folder+"/"+weapon+"-attack-profile.png");
        UnityEngine.Object.DestroyImmediate(avatar);
    }
    static void ShootAngles(Camera camera,GameObject avatar,string name)
    {
        var view=avatar.GetComponent<ModularCharacterView>();view.Sample("Idle",0);
        var positions=new[]{new Vector3(0,1.45f,-6),new Vector3(6,1.45f,0),new Vector3(0,1.45f,6)};
        var labels=new[]{"front","profile","back"};
        for(int index=0;index<3;index++)
        {
            camera.transform.position=positions[index];camera.transform.LookAt(new Vector3(0,1.24f,0));
            Capture(camera,Folder+"/"+name+"-"+labels[index]+".png");
        }
    }
    static void Capture(Camera camera,string path)
    {
        var prior=RenderTexture.active;var previousTarget=camera.targetTexture;
        var target=new RenderTexture(Size,Size,24){antiAliasing=4};target.Create();
        camera.targetTexture=target;camera.Render();RenderTexture.active=target;
        var raster=new Texture2D(Size,Size,TextureFormat.RGB24,false);
        raster.ReadPixels(new Rect(0,0,Size,Size),0,0);raster.Apply();
        File.WriteAllBytes(path,raster.EncodeToPNG());
        camera.targetTexture=previousTarget;RenderTexture.active=prior;
        target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(raster);
    }
}
