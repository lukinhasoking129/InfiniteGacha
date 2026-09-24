using UnityEngine;
using UnityEditor;

public sealed class ModularCharacterWindow : EditorWindow
{
    int seed=43828,stars=1;HeroGender gender=HeroGender.Masculino;HeroRole role=HeroRole.Support;
    HeroWeapon weapon=HeroWeapon.None;HeroArmor armor=HeroArmor.None;
    PreviewRenderUtility preview;GameObject model;float yaw;string motion="Idle";
    int faceOverride=-1,hairOverride=-1,bodyOverride=-1;
    int topOverride=-1,bottomOverride=-1,bootsOverride=-1;
    [MenuItem("Infinite Gacha/Visual v044/Character laboratory")]
    static void Open()=>GetWindow<ModularCharacterWindow>("Personagens v044");
    void OnGUI()
    {
        EditorGUILayout.LabelField("KIT MODULAR — FATIA PARA REVISÃO",EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Teste visual isolado: não altera heróis nem o save. -1 usa a seed; demais valores inspecionam módulos específicos.",MessageType.Info);
        EditorGUI.BeginChangeCheck();
        seed=EditorGUILayout.IntField("Seed",seed);gender=(HeroGender)EditorGUILayout.EnumPopup("Corpo",gender);role=(HeroRole)EditorGUILayout.EnumPopup("Paleta",role);
        stars=EditorGUILayout.IntSlider("Estrelas",stars,1,7);weapon=(HeroWeapon)EditorGUILayout.EnumPopup("Arma",weapon);armor=(HeroArmor)EditorGUILayout.EnumPopup("Armadura",armor);
        faceOverride=EditorGUILayout.IntSlider("Rosto (-1: seed)",faceOverride,-1,5);
        hairOverride=EditorGUILayout.IntSlider("Cabelo (-1: seed)",hairOverride,-1,9);
        bodyOverride=EditorGUILayout.IntSlider("Porte (-1: seed)",bodyOverride,-1,2);
        topOverride=EditorGUILayout.IntSlider("Torso (-1: seed)",topOverride,-1,11);
        bottomOverride=EditorGUILayout.IntSlider("Calças (-1: seed)",bottomOverride,-1,5);
        bootsOverride=EditorGUILayout.IntSlider("Botas (-1: seed)",bootsOverride,-1,2);
        if(EditorGUI.EndChangeCheck())Generate();
        if(GUILayout.Button("Gerar outra seed de teste")){seed=unchecked(seed*1664525+1013904223);Generate();}
        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("Frente"))yaw=0;if(GUILayout.Button("Perfil"))yaw=90;if(GUILayout.Button("Costas"))yaw=180;
        EditorGUILayout.EndHorizontal();yaw=EditorGUILayout.Slider("Girar",yaw,-180,180);
        EditorGUILayout.BeginHorizontal();foreach(var s in new[]{"Idle","Walk","Slash","Thrust","Chop","Smash","Hit","Death"})if(GUILayout.Button(s))motion=s;EditorGUILayout.EndHorizontal();
        if(model==null)Generate();
        if(model==null)return;
        Rect rect=GUILayoutUtility.GetRect(200,1000,280,1000,GUILayout.ExpandHeight(true));
        preview.BeginPreview(rect,GUIStyle.none);model.transform.rotation=Quaternion.Euler(0,yaw,0);
        model.GetComponent<ModularCharacterView>().Sample(motion,(float)EditorApplication.timeSinceStartup);
        preview.camera.transform.position=new Vector3(0,1.2f,-5);preview.camera.transform.LookAt(new Vector3(0,1.18f,0));
        preview.camera.orthographic=true;preview.camera.orthographicSize=1.4f;preview.camera.nearClipPlane=.01f;preview.camera.farClipPlane=20;
        preview.camera.backgroundColor=new Color(.035f,.045f,.075f);preview.camera.clearFlags=CameraClearFlags.SolidColor;
        preview.camera.Render();GUI.DrawTexture(rect,preview.EndPreview(),ScaleMode.ScaleToFit);Repaint();
    }
    void Generate()
    {
        if(model!=null)DestroyImmediate(model);
        if(preview==null)preview=new PreviewRenderUtility();
        if(ModularCharacterFactory.Definition==null)return;
        if(!ModularCharacterFactory.Supports(HeroRace.Human,weapon,HeroWeapon.None))weapon=HeroWeapon.None;
        var hero=ModularCharacterChecks.ReviewHero(gender==HeroGender.Feminino);hero.gender=gender;hero.role=role;hero.starGrade=stars;hero.visualSeed=seed;hero.weapon=weapon;hero.offHandWeapon=HeroWeapon.None;hero.armor=armor;
        var profile=CharacterVisualProfile.Create(seed,gender,role,stars);
        if(faceOverride>=0)profile.face=faceOverride;if(hairOverride>=0)profile.hair=hairOverride;if(bodyOverride>=0)profile.bodyShape=bodyOverride;
        if(topOverride>=0)profile.top=topOverride;if(bottomOverride>=0)profile.bottom=bottomOverride;if(bootsOverride>=0)profile.boots=bootsOverride;
        model=ModularCharacterFactory.Create(profile,null,0);model.GetComponent<ModularCharacterView>().Bind(hero,null);
        preview.AddSingleGO(model);model.GetComponentInChildren<LODGroup>().ForceLOD(0);
    }
    void OnDisable(){if(model!=null)DestroyImmediate(model);preview?.Cleanup();preview=null;}
}
