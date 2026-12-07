using UnityEngine;

/// <summary>Isolated authoring/review scene. No hero/campaign lookup or simulation.</summary>
public sealed class ModularWardrobeDemo : MonoBehaviour
{
    public bool female;
    [Range(0,7)] public int faceStyle=6;
    [Range(0,10)] public int hairStyle=10;
    [Range(0,13)] public int topStyle=12;
    [Range(0,7)] public int bottomStyle=6;
    [Range(0,4)] public int bootsStyle=3;
    public string motion="Idle";
    ModularCharacterView view;
    void Start()
    {
        var p=CharacterVisualProfile.Create(10931,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);
        p.face=faceStyle;p.hair=hairStyle;p.top=topStyle;p.bottom=bottomStyle;p.boots=bootsStyle;p.bodyShape=0;p.width=p.height=1;
        p.cloth=new Color(.18f,.43f,.52f);p.hairColor=new Color(.72f,.4f,.15f);
        view=gameObject.AddComponent<ModularCharacterView>();view.Initialize(ModularCharacterFactory.Definition,p,gameObject.layer);
        view.enabled=false;view.Model.GetComponent<LODGroup>().ForceLOD(0);
    }
    void Update()
    {
        if(view==null)return;
        view.SetFaceStyle(faceStyle);view.SetHairStyle(hairStyle);
        view.SetWardrobeStyle(ModularAttachmentSlot.Top,topStyle);view.SetWardrobeStyle(ModularAttachmentSlot.Bottom,bottomStyle);view.SetWardrobeStyle(ModularAttachmentSlot.Boots,bootsStyle);
        view.Sample(motion,Time.time);
    }
}
