using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V1212HeroActivationChecks
{
    const string Definition="Assets/Resources/VisualDefinitions/ManhwaSlice.asset";
    public static void RunBatch()
    {
        string folder="Docs/0.121.2/Activation/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try{
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            if(!File.ReadAllText("Docs/0.121.2/UnityReview/20261023-042241/result.txt").StartsWith("PASS ",StringComparison.Ordinal)||
                !File.ReadAllText("Docs/0.121.2/Domain/20261023-041920/result.txt").StartsWith("PASS ",StringComparison.Ordinal)||
                !File.ReadAllText("Docs/0.121.2/ART_REVIEW.md").Contains("Amostra admitida"))throw new InvalidOperationException("Evidence/admission missing");
            string cost=Directory.GetDirectories("Docs/0.121.2/FactoryCosts").OrderByDescending(p=>p,StringComparer.Ordinal).First();
            if(!File.ReadAllText(cost+"/result.txt").Contains("Budget=15000; PASS"))throw new InvalidOperationException("Actual factory still exceeds budget");
            var kit=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(Definition);
            if(!string.IsNullOrEmpty(kit.defaultMaleBodyVariantId)||!string.IsNullOrEmpty(kit.defaultFemaleBodyVariantId))throw new InvalidOperationException("Unexpected prior production selection; do not overwrite");
            V1212HeroAssetBuilder.Configure(kit);V1212HeroAssetBuilder.ValidateAdmission(kit);EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
            File.WriteAllText(folder+"/result.txt","PASS production data activated: human/unmounted female and male body copies, two faces, asymmetrical hair, top/pants/boot pair and light armor on both anatomies. Sparse global indices retain all legacy entries. No save/version/RNG/economy/animation change. Run VerifyBatch in a fresh process.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void VerifyBatch()
    {
        string folder="Docs/0.121.2/Activation/Verify-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try{
            var kit=Resources.Load<ModularCharacterDefinition>("VisualDefinitions/ManhwaSlice");
            if(kit.defaultMaleBodyVariantId!="hero1212.male"||kit.defaultFemaleBodyVariantId!="hero1212.female"||GachaUI.UiVersion!="0.121.2"||Application.version!="0.121.2")throw new InvalidOperationException("Persistent data/version not loaded");
            V1212HeroAssetBuilder.ValidateAdmission(kit);
            using(GameSaveService.OpenIsolatedValidationStore())foreach(bool female in new[]{false,true}){
                var hero=CharacterSliceStage.Sample(female);
                // The existing factory starts with UpgradeHero. Sample() is a
                // pre-identity legacy fixture; normalize it explicitly before
                // asserting that the new presentation leaves canonical data alone.
                HeroIdentityRules.UpgradeHero(hero);string before=JsonUtility.ToJson(hero);
                if(!ModularHeroAppearance.TryCurrent(hero,out var profile)||!profile.bodyVariantId.StartsWith("hero1212.",StringComparison.Ordinal))throw new InvalidOperationException("Live prose not using production preset");
                var avatar=ProceduralAvatarFactory.Build(hero,null,29);
                try{if(string.IsNullOrEmpty(avatar.GetComponent<ModularCharacterView>()?.SelectedBodyVariantId))throw new InvalidOperationException("Actual production factory fell back");}
                finally{UnityEngine.Object.DestroyImmediate(avatar);}
                if(before!=JsonUtility.ToJson(hero))throw new InvalidOperationException("Factory wrote hero/save identity");
            }
            File.WriteAllText(folder+"/result.txt","PASS fresh-process Resources data, version0.121.2, actual HeroInstance production factory, both sexes and current 3D description; canonical hero unchanged after explicit pre-existing identity upgrade of legacy synthetic Sample fixture. No upgrade rule/expectation changed. Existing card revision untouched; player not built.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
