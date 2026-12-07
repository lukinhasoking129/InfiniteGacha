using UnityEngine;

/// <summary>Isolated visual authoring scene only. No person/save lookup or campaign simulation.</summary>
public sealed class ModularAttachmentsDemo : MonoBehaviour
{
    public bool female;
    [Range(0,2)] public int bodyShape;
    [Range(0,10)] public int hairStyle=10;
    public GameObject topPrefab;
    public bool externalTop=true;
    public string motion="Idle";
    ModularCharacterView view;
    bool lastTop;GameObject lastPrefab;
    void Start()
    {
        var p=CharacterVisualProfile.Create(female?10832:10831,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);
        p.hair=hairStyle;p.bodyShape=bodyShape;p.top=0;p.bottom=0;p.boots=0;p.cloth=new Color(.18f,.43f,.52f);
        view=gameObject.AddComponent<ModularCharacterView>();view.Initialize(ModularCharacterFactory.Definition,p,gameObject.layer);
        view.enabled=false;view.Model.GetComponent<LODGroup>().ForceLOD(0);RefreshTop();
    }
    void RefreshTop()
    {
        if(externalTop&&topPrefab!=null)
        {
            if(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,topPrefab,out var reason))Debug.LogError(reason,this);
        }
        else view.DetachSkinnedPiece(ModularAttachmentSlot.Top);
        lastTop=externalTop;lastPrefab=topPrefab;
    }
    void Update()
    {
        if(view==null)return;
        view.SetHairStyle(hairStyle);
        if(externalTop!=lastTop||topPrefab!=lastPrefab)RefreshTop();
        view.Sample(motion,Time.time);
    }
}
