using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V061ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder=>610;
    public void OnPreprocessBuild(BuildReport report)=>Validate();
    public static void Validate()
    {
        var asset=Resources.Load<TextAsset>("Content/v1/dungeons");
        DungeonContent.Validate(asset==null?null:JsonUtility.FromJson<DungeonContentDocument>(asset.text));
        if(!GameText.HasKey("material.AdventStone.name","en"))throw new BuildFailedException("Missing Advent Stone localisation");
    }
}
