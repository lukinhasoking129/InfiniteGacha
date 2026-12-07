using UnityEngine;

// Part of the existing view. No independent Update, clocks, rig, LOD or save state.
public sealed partial class ModularCharacterView
{
    ModularBodyVariant selectedBodyVariant;
    bool facePreservesMaterials;
    public string SelectedBodyVariantId=>selectedBodyVariant==null?string.Empty:selectedBodyVariant.id;
    public string BodyVariantFallbackReason { get; private set; }

    GameObject ResolveBodyPrefab(GameObject fallback,CharacterVisualProfile profile)
    {
        bool valid=ModularHeroContractRules.TryBody(kit,fallback,profile,race,IsMounted,out selectedBodyVariant,out var reason);
        BodyVariantFallbackReason=reason;
        return valid?selectedBodyVariant.prefab:fallback;
    }
    bool PreserveBodyMaterials=>selectedBodyVariant!=null&&selectedBodyVariant.preserveAuthoredMaterials;
    CharacterVisualProfile ApplyAuthoredAppearance(CharacterVisualProfile profile)
        =>selectedBodyVariant?.appearance==null?profile:selectedBodyVariant.appearance.Apply(profile,selectedBodyVariant.id);
    void InitializeBodyMaterial(Renderer renderer)
    {
        if(PreserveBodyMaterials&&renderer.sharedMaterial!=kit.surface){ModularAuthoredPalette.Apply(renderer,palette);return;}
        renderer.sharedMaterial=kit.surface;renderer.SetPropertyBlock(palette);
    }
    void RefreshBodyPalette()
    {
        foreach(var renderer in modules)
            if(!PreserveBodyMaterials||renderer.sharedMaterial==kit.surface)renderer.SetPropertyBlock(palette);
            else ModularAuthoredPalette.Apply(renderer,palette);
    }
    bool TrySkinnedCatalogFace(GameObject prefab)
    {
        if(prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==0)return false;
        if(!attachments.TryAttach(ModularAttachmentSlot.Face,prefab,out var reason))Debug.LogWarning("Rosto externo indisponível: "+reason);
        return true;
    }
    bool HideAuthoredOverlap(string module,string armorSlot)
    {
        if(selectedBodyVariant?.appearance==null)return false;
        bool armor=attachments.Uses(ModularAttachmentSlot.Armor,armorSlot)&&selectedBodyVariant.armorLightIncludesLining;
        return armor&&module.StartsWith("TopLining_")||module.StartsWith("Belt_")&&(armor||attachments.Uses(ModularAttachmentSlot.Top,armorSlot));
    }
    void ConfigureAuthoredCoverage(Renderer renderer,string armorSlot)
        =>ModularAuthoredPalette.CoverForearms(renderer,selectedBodyVariant?.armorLightIncludesLining==true&&
            (attachments.Uses(ModularAttachmentSlot.Armor,armorSlot)||armorSlot=="ArmorMedium"||armorSlot=="ArmorHeavy"));
    bool CanUseSocketMaterials(GameObject prefab)
    {
        return ModularHeroContractRules.TryMaterials(kit,prefab,Profile.female,Profile.bodyShape,race,IsMounted,out _,out _);
    }
    bool SocketPreservesMaterials(GameObject prefab,string instanceName)
    {
        // Weapon presentation keeps its original material/pose contract.
        if(instanceName!="Attached.Hair"&&instanceName!="Attached.Face")return false;
        if(!ModularHeroContractRules.TryMaterials(kit,prefab,Profile.female,Profile.bodyShape,race,IsMounted,out bool preserve,out var reason))
            throw new System.InvalidOperationException(reason);
        if(instanceName=="Attached.Face")facePreservesMaterials=preserve;
        return preserve;
    }
}
