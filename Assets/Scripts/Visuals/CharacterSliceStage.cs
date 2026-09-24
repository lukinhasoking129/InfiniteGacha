using UnityEngine;

/// Isolated visual review scene; never reads or writes a campaign.
public sealed class CharacterSliceStage : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void LaunchReview()
    {
        if(GameSaveService.IsValidationSession && System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-v044-visual-review"))
            UnityEngine.SceneManagement.SceneManager.LoadScene("CharacterVisualSlice");
    }
    ModularCharacterView first,second;
    Camera reviewCamera;
    float yaw;int choice;
    string motion="Idle";
    readonly HeroWeapon[] weapons={HeroWeapon.LongSword,HeroWeapon.Bow,HeroWeapon.Crossbow,HeroWeapon.Staff,HeroWeapon.Shield,HeroWeapon.Spear,HeroWeapon.Axe,HeroWeapon.Warhammer};
    HeroInstance veteran;
    void Start()
    {
        var civil=Sample(false);veteran=Sample(true);
        first=Create(civil,-.8f);second=Create(veteran,.8f);
        reviewCamera=new GameObject("SliceCamera").AddComponent<Camera>();reviewCamera.clearFlags=CameraClearFlags.SolidColor;reviewCamera.backgroundColor=new Color(.026f,.037f,.061f);
        reviewCamera.orthographic=true;reviewCamera.orthographicSize=1.6f;reviewCamera.nearClipPlane=.02f;reviewCamera.farClipPlane=30;
        PoseCamera();
        if(GameSaveService.IsValidationSession && System.Array.Exists(System.Environment.GetCommandLineArgs(),s=>s=="-v044-player-probe"))StartCoroutine(PlayerProbe());
    }
    ModularCharacterView Create(HeroInstance person,float x)
    {
        var go=ModularCharacterFactory.Create(CharacterVisualProfile.Create(person.visualSeed,person.gender,person.role,person.starGrade),transform,0);
        go.transform.localPosition=Vector3.right*x;var view=go.GetComponent<ModularCharacterView>();view.Bind(person,null);view.enabled=false;return view;
    }
    public static HeroInstance Sample(bool female)
    {
        var hero=new HeroInstance {instanceId=female?"v044-review-knight":"v044-review-civilian",displayName=female?"Iria Valen":"Tomas Vale",visualSeed=female?79319:43821,
            gender=female?HeroGender.Feminino:HeroGender.Masculino,race=HeroRace.Human,role=female?HeroRole.Guardian:HeroRole.Support,profession=female?"Sentinela":"Carpinteiro",
            starGrade=female?4:1,level=1,isAlive=true,maxHealth=80,currentHealth=80,strength=9,resistance=8,intelligence=6,agility=8,
            weapon=female?HeroWeapon.LongSword:HeroWeapon.None,offHandWeapon=female?HeroWeapon.Shield:HeroWeapon.None,armor=female?HeroArmor.Plate:HeroArmor.None,
            equippedCargoId="review-pouch",equippedConsumableId="review-flask",identityVersion=10,personProfileVersion=3};
        for(int i=0;i<1000;i++,hero.visualSeed++)
        {var p=CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade);if(female?p.hair==1&&p.hairIndex==0:p.hair==0&&p.hairIndex==1&&p.outfit==0)break;}
        return hero;
    }
    void Update()
    {
        if(first==null)return;
        if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*4;PoseCamera();}
        if(Input.GetKeyDown(KeyCode.Space)){choice=(choice+1)%weapons.Length;veteran.weapon=weapons[choice];veteran.offHandWeapon=HeroWeapon.None;second.RefreshEquipment(true);}
        if(Input.GetKeyDown(KeyCode.Alpha1))motion="Idle";if(Input.GetKeyDown(KeyCode.Alpha2))motion="Walk";
        if(Input.GetKeyDown(KeyCode.Alpha3))motion=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(veteran.weapon));
        if(Input.GetKeyDown(KeyCode.Alpha4))motion="Hit";if(Input.GetKeyDown(KeyCode.Alpha5))motion="Death";
        first.Sample(motion,Time.unscaledTime%2);second.Sample(motion,Time.unscaledTime%2);
    }
    void PoseCamera(){reviewCamera.transform.position=Quaternion.Euler(0,yaw,0)*new Vector3(0,0,-7)+Vector3.up*1.2f;reviewCamera.transform.LookAt(new Vector3(0,1.2f,0));}
    void OnGUI()
    {
        GUI.color=Color.white;GUI.Box(new Rect(16,16,590,76),"v"+GachaUI.UiVersion+" — FATIA VISUAL PARA REVISÃO\nDireito: girar  •  Espaço: arma\n1: Idle  2: Caminhada  3: Ataque  4: Dano  5: Queda");
    }
    System.Collections.IEnumerator PlayerProbe()
    {
        var weaponMesh=second.MainGrip.GetComponentInChildren<MeshFilter>().sharedMesh;
        if(weaponMesh.colors.Length!=weaponMesh.vertexCount){Debug.LogError("V044_PLAYER_PROBE_FAIL: equipment palette stripped from shipped mesh");Application.Quit(1);yield break;}
        QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
        // Batch players do not present a window. Explicit rendering makes the
        // probe exercise the shipped meshes/shader rather than time an empty loop.
        var target=new RenderTexture(1920,1080,24){antiAliasing=4};target.Create();
        reviewCamera.targetTexture=target;
        yield return new WaitForSecondsRealtime(2);
        var frames=new System.Collections.Generic.List<float>();float end=Time.realtimeSinceStartup+5;
        var gc=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory,"GC Allocated In Frame",1);
        var draws=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"Draw Calls Count",1);
        var passes=Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render,"SetPass Calls Count",1);
        long maxGC=0,maxDraw=0,maxPass=0;
        while(Time.realtimeSinceStartup<end){reviewCamera.Render();yield return null;frames.Add(Time.unscaledDeltaTime*1000);maxGC=System.Math.Max(maxGC,gc.LastValue);maxDraw=System.Math.Max(maxDraw,draws.LastValue);maxPass=System.Math.Max(maxPass,passes.LastValue);}
        gc.Dispose();draws.Dispose();passes.Dispose();frames.Sort();
        string folder=System.IO.Path.Combine(Application.temporaryCachePath,"V044Validation");System.IO.Directory.CreateDirectory(folder);
        reviewCamera.Render();var previous=RenderTexture.active;RenderTexture.active=target;
        var capture=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);capture.ReadPixels(new Rect(0,0,target.width,target.height),0,0);capture.Apply();
        var pixels=capture.GetPixels32();var background=pixels[0];int nonBackground=0;
        foreach(var pixel in pixels)if(System.Math.Abs(pixel.r-background.r)+System.Math.Abs(pixel.g-background.g)+System.Math.Abs(pixel.b-background.b)>40)nonBackground++;
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,"Windows-review.png"),capture.EncodeToPNG());
        RenderTexture.active=previous;reviewCamera.targetTexture=null;target.Release();Destroy(target);Destroy(capture);
        if(nonBackground<pixels.Length/100){Debug.LogError("V044_PLAYER_PROBE_FAIL: rendered image is empty");Application.Quit(1);yield break;}
        string report="Two-character review scene ONLY, explicit offscreen Camera.Render. Not presentation FPS or full battle benchmark.\nGPU: "+SystemInfo.graphicsDeviceName+"\nRenderTexture: 1920x1080\nNon-background pixels: "+nonBackground+"\nMedian loop ms: "+frames[frames.Count/2]+"\nP95 loop ms: "+frames[(int)(frames.Count*.95f)]+"\nPeak GC: "+(maxGC>0?maxGC.ToString():"unavailable")+"\nPeak draw calls: "+(maxDraw>0?maxDraw.ToString():"unavailable")+"\nPeak SetPass: "+(maxPass>0?maxPass.ToString():"unavailable");
        System.IO.File.WriteAllText(System.IO.Path.Combine(folder,"player-profile.txt"),report);
        yield return new WaitForSecondsRealtime(.8f);Debug.Log("V044_PLAYER_PROBE_PASS "+folder+"\n"+report);Application.Quit();
    }
}
