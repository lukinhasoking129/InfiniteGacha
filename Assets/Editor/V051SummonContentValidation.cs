using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// Runs for Windows, Android and iOS exports, without launching or exiting tests.
public sealed class V051SummonContentValidation : IPreprocessBuildWithReport
{
    public int callbackOrder=>51;
    public void OnPreprocessBuild(BuildReport report)=>Validate();
    public static void Validate()
    {
        var ids=new HashSet<string>(StringComparer.Ordinal);
        var definitions=SummonBannerRules.Definitions;
        if(definitions==null||definitions.Length==0)throw new BuildFailedException("Empty summon banner catalog");
        foreach(var banner in definitions)
            if(banner==null||string.IsNullOrWhiteSpace(banner.id)||!ids.Add(banner.id)||
                string.IsNullOrWhiteSpace(banner.name)||string.IsNullOrWhiteSpace(banner.origin)||
                banner.stars<2||banner.stars>5||banner.percentWithinRarity<1||banner.percentWithinRarity>100||
                !Enum.IsDefined(typeof(HeroGender),banner.gender))
                throw new BuildFailedException("Invalid summon banner/identity: "+banner?.id);
        GachaPool pool=AssetDatabase.LoadAssetAtPath<GachaPool>("Assets/Data/GachaPool.asset");
        for(int rarity=0;rarity<5;rarity++)
        {
            int target=rarity;
            if(pool==null||pool.entries==null||!pool.entries.Exists(entry=>entry.character!=null&&
                (int)entry.character.rarity==target&&entry.weight>0))
                throw new BuildFailedException("Summon pool lacks rarity "+(rarity+1)+"; displayed odds would be misleading");
        }
    }
}
