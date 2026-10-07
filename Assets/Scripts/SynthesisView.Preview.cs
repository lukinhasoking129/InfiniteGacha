using UnityEngine;

public sealed partial class SynthesisView
{
    void BuildPreview(Transform rows)
    {
        var preview = SynthesisProjection.Create(Save, SynthesisProjection.Find(Save, session.ReceiverId), SynthesisProjection.Find(Save, session.DonorId));
        if (preview == null)
        {
            Section(rows, "start"); ui.Text("EmptyHint", rows, T("emptyHint")).color = Muted;
            Divider(rows); ui.Text("EmptySafety", rows, T("reviewSafety"), ui.FontSize - 1); return;
        }
        Section(rows, "guaranteed");
        var changed = SynthesisDisplaySummary.PreviewChanges(preview);
        if (changed.Count == 0) ui.Text("NoAttributeGain", rows, T("noAttributeGain")).color = Muted;
        foreach (var change in changed) StatRow(rows, change);
        var experience = ui.Stack("ExperienceGain", rows, true, 12); ui.Plate(experience, new Color(.06f, .13f, .17f));
        var xpLabel = ui.Text("ExperienceLabel", experience, T("residualXp"), ui.FontSize - 1); FlexiblePanel(xpLabel.rectTransform, 1);
        ui.Text("TransferredExperience", experience, "+" + preview.experience, ui.FontSize + 5, true).color = ui.Accent;
        var all = Foldout(rows, "CompareAllAttributes", T("fullComparison"), comparisonExpanded);
        foreach (var change in SynthesisDisplaySummary.PreviewChanges(preview, true)) StatRow(all, change);
        ui.Text("LevelVariation", all, T("growthHint"), ui.FontSize - 2).color = Muted;
        Divider(rows); Section(rows, "possibilitiesShort");
        ui.Text("SkillChance", rows, T("chance", GameText.Arg("skill", preview.skillChance), GameText.Arg("trait", preview.traitChance)), ui.FontSize, true);
        ui.Text("Compatibility", rows, T("chanceShort"), ui.FontSize - 2).color = Muted;
        Divider(rows); Section(rows, "consequences");
        LossWarning(rows, preview.donor.displayName, false);
        ui.Text("Mental", rows, T("mentalShort", GameText.Arg("stress", preview.stress), GameText.Arg("trauma", preview.trauma)), ui.FontSize - 1).color = Warning;
        ui.Text("ApprovalMayChange", rows, T("approvalHint"), ui.FontSize - 2).color = Muted;
        var more = ui.Button("ReviewMore", rows, T("moreShort"), OpenConsequences); Style(more, false);
    }
}
