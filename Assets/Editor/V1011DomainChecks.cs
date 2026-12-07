using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V1011DomainChecks
{
    public static void RunBatch()
    {
        try
        {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation isolation required");
        int count = 0;
        Action<bool, string> check = (pass, reason) => { count++; if (!pass) throw new InvalidOperationException(reason); };
        for (int maximum = -1; maximum <= 200; maximum++)
            for (int current = -1; current <= 210; current++)
            {
                float value = HeroDetailsView.ProgressFraction(current, maximum);
                check(value >= 0 && value <= 1, "Invalid meter fraction");
                check(maximum <= 0 ? value == 0 : Math.Abs(value - Math.Max(0, Math.Min(1, (float)current / maximum))) < .0001, "Meter uses invented denominator");
            }
        var save = V101DomainChecks.Fixture(); string before = JsonUtility.ToJson(save);
        foreach (MentalState state in Enum.GetValues(typeof(MentalState)))
        {
            check(GameText.HasKey("synthesis95.state." + state, "pt-BR"), "Missing official PT mental label");
            check(GameText.HasKey("synthesis95.state." + state, "en"), "Missing official EN mental label");
        }
        GameText.SetLocale("en", false); check(HeroDetailsView.MentalStateLabel(MentalState.Stable) == "Stable", "Mental label not localized in EN");
        GameText.SetLocale("pt-BR", false); check(HeroDetailsView.MentalStateLabel(MentalState.Stable) == "Estável", "Mental label not localized in PT");
        var projection = new HeroDetailsProjection(save, save.heroes[0], false);
        check(projection.Hero.instanceId == save.heroes[0].instanceId && before == JsonUtility.ToJson(save), "Presentation projection mutates save");
        var clone = JsonUtility.FromJson<GameSaveData>(before);
        check(clone.heroes[0].instanceId == save.heroes[0].instanceId && clone.gold == save.gold && clone.gems == save.gems, "Same-format prior save loses values");
        Directory.CreateDirectory("Docs/0.101.1"); File.WriteAllText("Docs/0.101.1/polish-domain-result.txt", "PASS " + count + "\nOfficial-denominator meters, pure projection and same-format round trip. No gameplay formula changed.");
        Debug.Log("V1011_DOMAIN_PASS " + count); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
