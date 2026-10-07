using System;
using UnityEngine;
using UnityEngine.UI;

/// A pooled consultation card. Bind never captures a portrait or creates a model.
[RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
public sealed class SynthesisCandidateCard : MonoBehaviour
{
    HeroInstance hero;
    RawImage portrait;
    RectTransform imageSlot;
    Text caption, info, reason;
    Button select;
    RosterCardFrameGraphic frame;
    string shownName, shownTeam, shownClass, shownReason, shownLocale;
    int shownStars, shownLevel;
    HeroSquadDuty shownDuty;
    bool shownFavorite, shownAssigned, bound;
    public void Initialize(RosterUiElements ui, Action<HeroInstance> choose, Action<HeroInstance> details)
    {
        frame = gameObject.AddComponent<RosterCardFrameGraphic>(); frame.raycastTarget = false;
        var stack = ui.Stack("CandidateLayout", transform, false, 16); RosterUiElements.Stretch(stack, 5);
        imageSlot = RosterUiElements.Rect("PortraitSlot", stack); RosterUiElements.Size(imageSlot, 145);
        portrait = RosterUiElements.Rect("StoredPortrait", imageSlot).gameObject.AddComponent<RawImage>();
        portrait.raycastTarget = false; RosterUiElements.Stretch(portrait.rectTransform);
        var fit = portrait.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        caption = ui.Text("Name", stack, "", ui.FontSize, true); info = ui.Text("Identity", stack, "", ui.FontSize - 2);
        reason = ui.Text("UnavailableReason", stack, "", ui.FontSize - 2); reason.color = new Color(.97f, .76f, .57f);
        var actions = ui.Stack("CandidateActions", stack, true); ui.RowSize(actions);
        select = ui.Button("SelectSynthesisCandidate", actions, SynthesisView.T("select"), () => { if (select.interactable && hero != null) choose(hero); });
        ui.Button("SynthesisCandidateDetails", actions, SynthesisView.T("details"), () => { if (hero != null) details(hero); });
    }
    public void Bind(HeroInstance value, string team, bool assigned, string blocked, bool compact, RosterUiElements ui)
    {
        bool differentHero = hero != value;
        if (differentHero)
        {
            hero = value; portrait.texture = HeroCardPortraitService.LoadCurrent(value);
            portrait.color = portrait.texture == null ? new Color(.1f, .15f, .23f) : Color.white;
            portrait.GetComponent<AspectRatioFitter>().aspectRatio = portrait.texture == null ? .8f : (float)portrait.texture.width / portrait.texture.height;
        }
        imageSlot.gameObject.SetActive(!compact); frame.color = ui.Rarity(value.starGrade);
        string heroClass = HeroRosterQuery.Class(value);
        if (bound && !differentHero && shownName == value.displayName && shownTeam == team && shownClass == heroClass &&
            shownReason == blocked && shownLocale == GameText.Locale && shownStars == value.starGrade && shownLevel == value.level &&
            shownDuty == value.squadDuty && shownFavorite == value.isFavorite && shownAssigned == assigned) return;
        bound = true; shownName = value.displayName; shownTeam = team; shownClass = heroClass; shownReason = blocked;
        shownLocale = GameText.Locale; shownStars = value.starGrade; shownLevel = value.level; shownDuty = value.squadDuty;
        shownFavorite = value.isFavorite; shownAssigned = assigned;
        caption.text = (value.isFavorite ? "♥ " : "") + value.displayName;
        info.text = value.Stars + " · " + SynthesisView.T("levelValue", GameText.Arg("level", value.level)) + "\n" +
            GameText.LocalizeLiteral(heroClass) + "\n" + team + (assigned ? " · " + GameText.Get("roster68.duty." + value.squadDuty) : "");
        reason.text = blocked == null ? "" : SynthesisView.T(blocked); reason.gameObject.SetActive(blocked != null); select.interactable = blocked == null;
    }
}
