using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class V059ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 590;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        SettlementContent.Validate(SettlementContent.Data);
        foreach (var definition in NexusBuildingCatalog.All)
            if (definition.type == NexusBuildingType.NexusCore && definition.goldPerHour != 0)
                throw new BuildFailedException("The Plaza cannot produce gold.");
    }
}
