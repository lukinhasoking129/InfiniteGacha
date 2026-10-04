using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    sealed class CombatRosterRow
    {
        public GameObject root;
        public Text name;
        public Image hp, mana, energy;
    }

    readonly Dictionary<string, CombatRosterRow> compactRoster = new Dictionary<string, CombatRosterRow>();
    RectTransform compactRosterContent;
    RectTransform briefingRect;
    Button briefingMoreButton;
    bool briefingExpanded;

    void BuildCompactRoster(Image squadCard)
    {
        team.gameObject.SetActive(false);
        RectTransform panel = squadCard.rectTransform;
        SummonResultsView.Stretch(panel, new Vector2(0.782f, 0.375f), new Vector2(0.985f, 0.535f));
        panel.gameObject.AddComponent<RectMask2D>();
        RectTransform viewport = Rect("RosterViewport", panel, 0.035f, 0.025f, 0.965f, 0.96f);
        viewport.gameObject.AddComponent<RectMask2D>();
        compactRosterContent = Rect("RosterContent", viewport, 0, 1, 1, 1);
        compactRosterContent.pivot = new Vector2(0.5f, 1);
        compactRosterContent.sizeDelta = new Vector2(0, 0);
        VerticalLayoutGroup stack = compactRosterContent.gameObject.AddComponent<VerticalLayoutGroup>();
        stack.childControlHeight = true;
        stack.childControlWidth = true;
        stack.childForceExpandHeight = false;
        stack.spacing = 5;
        stack.padding = new RectOffset(0, 0, 0, 0);
        ScrollRect scroll = panel.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = compactRosterContent;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.scrollSensitivity = 18;
    }

    void RefreshCompactRoster(MissionRun run)
    {
        if (compactRosterContent == null || run == null || GameInput.TouchMode) return;
        for (int i = 0; i < run.heroes.Count; i++)
        {
            CombatUnit hero = run.heroes[i];
            if (!compactRoster.TryGetValue(hero.id, out CombatRosterRow row))
            {
                row = NewRosterRow(hero.id);
                compactRoster.Add(hero.id, row);
            }
            row.root.SetActive(true);
            row.name.text = (hero.id == cameraFocusHeroId ? "◆ " : "") +
                CompactLabel(hero.name, i, false) + (hero.dead ? "  •  " + GameText.Get("combat.vitals.dead") :
                    hero.bleeding ? "  •  " + GameText.Get("combat.vitals.bleeding") : "");
            row.name.color = hero.dead ? new Color(0.72f, 0.47f, 0.50f) : Color.white;
            SetBar(row.hp, hero.hp, hero.maxHp);
            SetBar(row.mana, hero.mana, hero.maxMana);
            SetBar(row.energy, hero.energy, hero.maxEnergy);
        }
        foreach (KeyValuePair<string, CombatRosterRow> pair in compactRoster)
        {
            bool found = false;
            for (int i = 0; i < run.heroes.Count; i++)
                if (run.heroes[i].id == pair.Key) { found = true; break; }
            if (!found) pair.Value.root.SetActive(false);
        }
        compactRosterContent.sizeDelta = new Vector2(0, run.heroes.Count * 55f);
    }

    CombatRosterRow NewRosterRow(string id)
    {
        GameObject template = Resources.Load<GameObject>("UI/Prefabs/VitalCardP22");
        RectTransform row = template != null ?
            Object.Instantiate(template, compactRosterContent).GetComponent<RectTransform>() :
            Rect("HeroVitalCard_" + id, compactRosterContent, 0, 0, 1, 1);
        if (template == null)
        {
            row.gameObject.AddComponent<Image>().color = new Color(0.035f, 0.075f, 0.115f, 0.87f);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 50;
        }
        row.name = "HeroVitalCard_" + id;
        CombatRosterRow result = new CombatRosterRow { root = row.gameObject };
        result.name = template != null ? row.Find("Name").GetComponent<Text>() :
            Label(row, "Name", "", 0.035f, 0.48f, 0.98f, 0.94f, 13);
        AnimeUiTheme uiTheme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        result.name.fontSize = uiTheme == null ? 15 : uiTheme.compactFontSize;
        result.hp = template != null ? row.Find("HealthTrack/HealthFill").GetComponent<Image>() :
            NewBar(row, "Health", 0.035f, 0.28f, 0.98f, 0.43f, new Color(0.93f, 0.30f, 0.39f));
        result.mana = template != null ? row.Find("ManaTrack/ManaFill").GetComponent<Image>() :
            NewBar(row, "Mana", 0.035f, 0.14f, 0.77f, 0.24f, new Color(0.25f, 0.67f, 0.98f));
        result.energy = template != null ? row.Find("EnergyTrack/EnergyFill").GetComponent<Image>() :
            NewBar(row, "Energy", 0.79f, 0.14f, 0.98f, 0.24f, new Color(0.96f, 0.78f, 0.37f));
        return result;
    }

    Image NewBar(RectTransform owner, string name, float x0, float y0, float x1, float y1, Color color)
    {
        RectTransform track = Rect(name + "Track", owner, x0, y0, x1, y1);
        track.gameObject.AddComponent<Image>().color = new Color(0.005f, 0.017f, 0.025f, 0.9f);
        Image fill = Rect(name + "Fill", track, 0, 0, 1, 1).gameObject.AddComponent<Image>();
        fill.color = color;
        fill.raycastTarget = false;
        return fill;
    }

    static void SetBar(Image fill, float value, float maximum)
    {
        if (fill == null) return;
        RectTransform rect = fill.rectTransform;
        rect.anchorMax = new Vector2(maximum <= 0 ? 0 : Mathf.Clamp01(value / maximum), 1);
    }

    void RefreshBriefing(MissionRun run)
    {
        if (run == null || briefingText == null) return;
        if (briefingRect == null) briefingRect = briefingPanel.transform as RectTransform;
        if (briefingRect != null)
            SummonResultsView.Stretch(briefingRect, briefingExpanded ? new Vector2(.16f, .14f) : new Vector2(.24f, .26f),
                briefingExpanded ? new Vector2(.84f, .86f) : new Vector2(.76f, .74f));
        string primary = string.IsNullOrWhiteSpace(run.primaryObjectiveText) ?
            MissionObjectiveRules.Briefing(run) : run.primaryObjectiveText;
        briefingText.text = GameText.Get("mission.briefing.summary",
            GameText.Arg("type", MissionObjectiveRules.Name(run.objectiveType)),
            GameText.Arg("objective", primary),
            GameText.Arg("optional", string.IsNullOrWhiteSpace(run.optionalObjectiveText) ?
                GameText.Get("mission.briefing.optional.none") : run.optionalObjectiveText),
            GameText.Arg("failure", string.IsNullOrWhiteSpace(run.failureConditionText) ?
                GameText.Get("mission.briefing.failure.default") : run.failureConditionText)) +
            (briefingExpanded ? GameText.Get("mission.briefing.details", GameText.Arg("details", run.knownInformation)) +
                (run.replayingFloor ? GameText.Get("mission.briefing.replay",
                    GameText.Arg("conditions", MissionObjectiveRules.ConditionIntel(run)),
                    GameText.Arg("enemies", MissionObjectiveRules.EnemyIntel(run))) : "") : "");
        if (briefingMoreButton != null)
            briefingMoreButton.GetComponentInChildren<Text>().text = GameText.Get(briefingExpanded ? "ui.less" : "ui.more");
        var enter = briefingPanel.transform.Find("Enter");
        if (enter != null) enter.GetComponentInChildren<Text>().text = GameText.Get(run.isFtuePrologue ? "prologue77.begin" : "mission.enter");
    }
}
