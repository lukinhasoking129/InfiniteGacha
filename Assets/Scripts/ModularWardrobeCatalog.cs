using UnityEngine;

/// <summary>Presentation-only catalog; selection never changes hero/campaign appearance seeds.</summary>
public sealed class ModularWardrobeCatalog
{
    sealed class Selection
    {
        public bool seen,manual;
        public int index;
        public GameObject prefab;
    }
    readonly Selection[] selections={new Selection(),new Selection(),new Selection(),new Selection()};
    readonly ModularSkinnedAttachments attachments;
    public ModularWardrobeCatalog(ModularSkinnedAttachments attachments){this.attachments=attachments;}
    static int Slot(ModularAttachmentSlot slot)=>(int)slot-1;
    public void Override(ModularAttachmentSlot slot,bool manual)
    {
        int s=Slot(slot);if(s<0||s>=selections.Length)return;
        selections[s].manual=manual;if(!manual)selections[s].seen=false;
    }
    public bool IsOverridden(ModularAttachmentSlot slot)
    {int s=Slot(slot);return s>=0&&s<selections.Length&&selections[s].manual;}
    public void Refresh(ModularCharacterDefinition kit,CharacterVisualProfile profile,string armorSlot=null,ModularBodyVariant body=null)
    {
        Refresh(ModularAttachmentSlot.Top,kit.topPrefabs,profile.top);
        Refresh(ModularAttachmentSlot.Bottom,kit.bottomPrefabs,profile.bottom);
        Refresh(ModularAttachmentSlot.Boots,kit.bootsPrefabs,profile.boots);
        int armor=armorSlot=="ArmorLight"?0:armorSlot=="ArmorMedium"?1:armorSlot=="ArmorHeavy"?2:-1;
        var prefab=armor==0?(body?.armorLightPrefab!=null?body.armorLightPrefab:kit.armorLightPrefab):armor==1?kit.armorMediumPrefab:armor==2?kit.armorHeavyPrefab:null;
        RefreshPrefab(ModularAttachmentSlot.Armor,prefab,armor,armorSlot);
    }
    void Refresh(ModularAttachmentSlot slot,GameObject[] catalog,int index,string armorSlot=null)
        =>RefreshPrefab(slot,ModularSocketPiece.Resolve(catalog,index),index,armorSlot);
    void RefreshPrefab(ModularAttachmentSlot slot,GameObject prefab,int index,string armorSlot=null)
    {
        var state=selections[Slot(slot)];if(state.manual)return;
        if(state.seen&&state.index==index&&state.prefab==prefab)return;
        state.seen=true;state.index=index;state.prefab=prefab;
        if(prefab==null){attachments.Detach(slot);return;}
        if(!attachments.TryAttach(slot,prefab,out var reason,armorSlot))
        {
            // Never display an old catalog selection under a newly selected invalid index.
            // The explicit attach API, by contrast, preserves the previous valid attachment.
            attachments.Detach(slot);Debug.LogWarning("Roupa externa indisponível ("+slot+" "+index+"): "+reason);
        }
    }
}
