using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V0951DomainChecks
{
    static int checks;
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                V095DomainChecks.RunAssertions("Docs/0.95.1");
                checks = 0;
                for (int seed = 1; seed <= 100; seed++)
                {
                    var save = V095DomainChecks.Fixture(seed);
                    string snapshot = JsonUtility.ToJson(save);
                    var preview = SynthesisProjection.Create(save, save.heroes[0], save.heroes[1]);
                    var changed = SynthesisDisplaySummary.PreviewChanges(preview);
                    var all = SynthesisDisplaySummary.PreviewChanges(preview, true);
                    Check(changed.All(c => c.before != c.after), "Zero deltas pollute summary");
                    Check(all.Count == 5 && changed.Count <= all.Count, "Complete comparison loses attributes");
                    Check(changed.All(c => all.Any(a => a.key == c.key && a.before == c.before && a.after == c.after)), "Compact comparison changes a value");
                    Check(snapshot == JsonUtility.ToJson(save), "Display summary mutates campaign/RNG");
                    preview.receiver.potentialRevealed = false;
                    Check(!SynthesisDisplaySummary.PreviewChanges(preview, true).Any(c => c.key == "potential"), "Hidden potential exposed");
                }
                var fixture = V095DomainChecks.Fixture();
                var empty = SynthesisProjection.Create(fixture, fixture.heroes[0], fixture.heroes[1]);
                empty.transfer = new SynthesisTransfer();
                Check(SynthesisDisplaySummary.PreviewChanges(empty).Count == 0, "Empty summary invents a gain");
                empty.receiver.potential = 100; empty.transfer.potential = 2;
                Check(SynthesisDisplaySummary.PreviewChanges(empty).Count == 0, "Potential cap displayed as a gain");
                foreach (int font in new[] { 17, 21, 32 }) foreach (float width in new[] { 900f, 1180f, 1920f, 2520f })
                {
                    Check(!SynthesisDisplaySummary.UseColumns(width, font, true), "Touch review becomes squeezed desktop columns");
                    Check(!SynthesisDisplaySummary.UseColumns(900, font, false), "Narrow columns squeeze portraits");
                    float height = SynthesisDisplaySummary.PortraitHeight(width / 1.8f, font);
                    Check(height >= 250 && height <= 370, "Portrait budget out of range");
                }
                foreach (string key in new[] { "stress", "trauma", "trust", "approval", "mentalState" }) Check(SynthesisDisplaySummary.IsConsequence(key), "Consequence hidden in gains");
                Check(!SynthesisDisplaySummary.IsConsequence("strength"), "Attribute misclassified");
                Check(SynthesisDisplaySummary.IsAdverse(new SynthesisChange { key = "stress", before = 0, after = 5 }), "Stress increase shown as favorable");
                Check(!SynthesisDisplaySummary.IsAdverse(new SynthesisChange { key = "trust", before = 10, after = 12 }), "Trust increase shown as adverse");
                var oldPreferences = JsonUtility.FromJson<SynthesisPresentationPreferences>("{\"quick\":true,\"detailed\":true}");
                Check(oldPreferences.quick && oldPreferences.detailed, "Existing explicit detailed preference reset");
                Check(!new SynthesisPresentationPreferences().detailed && GameSaveData.LatestVersion == 46, "Compact default alters save schema");
            }
            Directory.CreateDirectory("Docs/0.95.1"); File.WriteAllText("Docs/0.95.1/polish-domain-result.txt", "PASS " + checks + "\nPlus V095 original transaction suite, isolated disk migration and 60-seed equality.\n");
            Debug.Log("V0951_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
