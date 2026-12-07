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
    void InitializeBodyMaterial(Renderer renderer)
    {
        if(PreserveBodyMaterials)return;
        renderer.sharedMaterial=kit.surface;renderer.SetPropertyBlock(palette);
    }
    void RefreshBodyPalette()
    {
        if(!PreserveBodyMaterials)foreach(var renderer in modules)renderer.SetPropertyBlock(palette);
    }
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
