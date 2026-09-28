using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class V058ContentBuildGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 580;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var data = TowerChallengeContent.Data;
        TowerChallengeContent.Validate(data);
        CheckIds(data.forms, new[] { "carapace", "winged", "horned", "serpentine" });
        CheckIds(data.skills, new[] { "venom_brood", "storm_brood", "stone_brood", "flame_brood" });
        CheckIds(data.weaknesses, new[] { "physical", "flame", "lightning", "frost" });
    }
    static void CheckIds(string[] entries, string[] implemented)
    {
        foreach (var id in entries)
            if (System.Array.IndexOf(implemented, id) < 0)
                throw new BuildFailedException("Unimplemented guardian content id: " + id);
    }
}
