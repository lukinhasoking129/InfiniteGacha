using UnityEngine;
using UnityEngine.UI;

public sealed partial class SynthesisView
{
    void BuildResult()
    {
        var columns = ui.Stack("ResultComposition", bodyRows, WideReview);
        var identity = ui.Stack("ResultIdentity", columns); FlexiblePanel(identity, 38);
        Participant(identity, SynthesisProjection.Find(Save, receipt.receiverId), false, false);
        donorSlot = ConsumedRecord(identity); donorSlot.gameObject.AddComponent<CanvasGroup>();
        var changes = ui.Stack("ResultChanges", columns, false, 22); FlexiblePanel(changes, 62); ui.Plate(changes, Panel);
        LossWarning(changes, receipt.donorName, true);
        if (presenting)
        {
            Section(changes, "transfer");
            var track = RosterUiElements.Rect("TransferTrack", changes); RosterUiElements.Size(track, 10);
            ui.Plate(track, new Color(.08f, .13f, .19f));
            var energy = RosterUiElements.Rect("TransferEnergy", track); RosterUiElements.Stretch(energy);
            transferGauge = ui.Plate(energy, new Color(.5f, .75f, .86f)); transferGauge.type = Image.Type.Filled;
            transferGauge.fillMethod = Image.FillMethod.Horizontal; transferGauge.fillAmount = 0; transferGauge.raycastTarget = false;
            ui.Text("TransferDescription", changes, T("transferHint")); return;
        }
        Section(changes, "actualChanges");
        ui.Text("ActualExperience", changes, T("xpGain", GameText.Arg("xp", receipt.experienceTransferred)), ui.FontSize + 2, true).color = ui.Accent;
        foreach (var change in receipt.changes)
            if (!SynthesisDisplaySummary.IsConsequence(change.key)) StatRow(changes, change);
        Divider(changes); Section(changes, "skills");
        if (receipt.skills.Count == 0) ui.Text("NoSkillInherited", changes, T("noSkillsShort"), ui.FontSize - 1).color = Muted;
        int index = 0;
        foreach (var skillChange in receipt.skills)
        {
            var skill = ui.Stack("Skill_" + skillChange.key, changes, false, 12); ui.Plate(skill, new Color(.05f, .10f, .14f));
            ui.Text("SkillName", skill, GameText.LocalizeLiteral(skillChange.name), ui.FontSize + 1, true);
            ui.Text("SkillKind", skill, T(skillChange.key) + " · " + T("levelValue", GameText.Arg("level", skillChange.after)), ui.FontSize - 1).color = ui.Accent;
            var detail = Foldout(skill, "SkillEffect_" + index++, T("skillEffect"), prefs.detailed);
            ui.Text("SkillEffect", detail, GameText.LocalizeLiteral(skillChange.detail));
        }
        foreach (var trait in receipt.traits)
        {
            ui.Text("InheritedTrait", changes, T("trait") + " · " + GameText.LocalizeLiteral(trait.name));
            var traitDetails = Foldout(changes, "TraitEffect_" + index++, T("skillEffect"), prefs.detailed);
            ui.Text("TraitDescription", traitDetails, GameText.LocalizeLiteral(trait.detail), ui.FontSize - 1);
        }
        Divider(changes); Section(changes, "consequences");
        bool mental = false;
        foreach (var change in receipt.changes)
        {
            if (!SynthesisDisplaySummary.IsConsequence(change.key)) continue;
            mental = true;
            if (change.key == "mentalState") ui.Text("ActualMentalState", changes, T("mentalChange",
                GameText.Arg("before", T("state." + (MentalState)change.before)), GameText.Arg("after", T("state." + (MentalState)change.after))));
            else StatRow(changes, change);
        }
        if (!mental) ui.Text("NoMentalChange", changes, T("noMentalChange"), ui.FontSize - 1).color = Muted;
        if (receipt.social.Count > 0)
        {
            var reactions = Foldout(changes, "CompanionReactions", T("companionReactions"), false);
            foreach (var change in receipt.social) ui.Text("SocialChange", reactions, change.name + " · " + T(change.key) + " " + change.before + " → " + change.after);
        }
        ui.Text("NoRepetition", changes, T("newHint"), ui.FontSize - 2).color = Muted;
    }
    RectTransform ConsumedRecord(Transform parent)
    {
        var row = ui.Stack("ConsumedHero", parent, true, 12); ui.Plate(row, new Color(.08f, .046f, .055f));
        var portraitSlot = RosterUiElements.Rect("ConsumedPortrait", row); RosterUiElements.Size(portraitSlot, 104, 80);
        var portrait = RosterUiElements.Rect("StoredConsumedPortrait", portraitSlot).gameObject.AddComponent<RawImage>();
        portrait.raycastTarget = false; RosterUiElements.Stretch(portrait.rectTransform);
        portrait.texture = receipt.donorAppearance == null ? null : HeroCardPortraitService.LoadCurrent(receipt.donorAppearance);
        portrait.color = portrait.texture == null ? Color.clear : Color.white;
        var fit = portrait.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fit.aspectRatio = portrait.texture == null ? .8f : (float)portrait.texture.width / portrait.texture.height;
        var text = ui.Stack("ConsumedIdentity", row); FlexiblePanel(text, 1);
        ui.Text("Consumed", text, T("consumedShort"), ui.FontSize - 2, true).color = Warning;
        ui.Text("DonorName", text, receipt.donorName, ui.FontSize, true);
        ui.Text("DonorRank", text, new string('★', Mathf.Clamp(receipt.donorStars, 1, 7)) + " · " + T("levelValue", GameText.Arg("level", receipt.donorLevel)), ui.FontSize - 2).color = Muted;
        return row;
    }
}
