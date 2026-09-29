using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V060ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 600;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var source=Resources.Load<TextAsset>("Content/v1/progression");
        ProgressionContent.Validate(source==null?null:JsonUtility.FromJson<ProgressionContentDocument>(source.text));
        if (NexusBuildingCatalog.Get(NexusBuildingType.ConversionChamber) == null ||
            RankedMaterialRules.FixedRank(RankedMaterialKind.SpiritStoneBasic) != EquipmentRank.D)
            throw new BuildFailedException("Progression: missing conversion content.");
    }
}
