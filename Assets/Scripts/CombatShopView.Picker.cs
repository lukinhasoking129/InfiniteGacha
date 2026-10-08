using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatShopView
{
    readonly HeroRosterQuery pickerQuery = new HeroRosterQuery();
    readonly HeroRosterPreferences pickerPrefs = new HeroRosterPreferences { compact = true, grouping = RosterGrouping.None };
    readonly List<CombatShopRecipientRow> pickerCards = new List<CombatShopRecipientRow>();
    ScrollRect pickerScroll; RectTransform pickerContent; Text pickerCount;
    bool pickerOpen; float pickerPosition, pickerWidth, pickerHeight;
    public int ActiveRecipientViews { get { int count = 0; foreach (var c in pickerCards) if (c.gameObject.activeSelf) count++; return count; } }
    public void OpenHeroPicker()
    {
        session.Cancel(); var rows = Dialog("ShopHeroPicker", T("chooseRecipient"));
        modalRebuild = OpenHeroPicker;
        var old = rows.parent.parent.gameObject; old.SetActive(false); Destroy(old);
        var input = ui.Input("SearchShopHero", dialogFrame, GameText.Get("roster91.search"), text => { pickerPrefs.filter.search = text; pickerPosition = 0; RefreshPicker(); }); input.SetTextWithoutNotify(pickerPrefs.filter.search);
        var tools = Row("RecipientTools", dialogFrame);
        ui.Button("RecipientFilters", tools, T("filters"), OpenRecipientFilters);
        ui.Button("RecipientClear", tools, T("clear"), () => { pickerPrefs.filter.Clear(); pickerPosition = 0; OpenHeroPicker(); });
        pickerCount = ui.Text("RecipientCount", dialogFrame, "", ui.FontSize - 2);
        pickerScroll = ui.Scroll("ShopRecipients", dialogFrame, out pickerContent, false);
        pickerScroll.onValueChanged.AddListener(_ => { pickerPosition = pickerContent.anchoredPosition.y; ReconcilePicker(); });
        pickerOpen = true; RefreshPicker();
    }
    void RefreshPicker()
    { pickerQuery.Fill(Save.heroes, Save, pickerPrefs); pickerCount.text = T("recipientCount", GameText.Arg("count", pickerQuery.Results.Count)); Canvas.ForceUpdateCanvases(); ReflowPicker(); }
    void ReflowPicker()
    {
        if (!pickerOpen || pickerScroll == null) return;
        pickerWidth = pickerScroll.viewport.rect.width; pickerHeight = Mathf.Max(160, ui.FontSize * 5.5f + 42);
        pickerContent.sizeDelta = new Vector2(0, pickerQuery.Results.Count * (pickerHeight + 10) + 8);
        pickerPosition = Mathf.Clamp(pickerPosition, 0, Mathf.Max(0, pickerContent.rect.height - pickerScroll.viewport.rect.height));
        pickerContent.anchoredPosition = new Vector2(0, pickerPosition); ReconcilePicker();
    }
    void ReconcilePicker()
    {
        if (!pickerOpen || pickerScroll == null || pickerHeight <= 0) return;
        int start = Mathf.Max(0, (int)(pickerContent.anchoredPosition.y / (pickerHeight + 10)) - 1);
        int end = Mathf.Min(pickerQuery.Results.Count, start + Mathf.CeilToInt(pickerScroll.viewport.rect.height / (pickerHeight + 10)) + 3);
        int count = 0;
        for (int i = start; i < end; i++)
        {
            if (count == pickerCards.Count)
            {
                var root = RosterUiElements.Rect("PooledShopRecipient", pickerContent); var card = root.gameObject.AddComponent<CombatShopRecipientRow>();
                card.Initialize(ui, h => SelectHero(h.instanceId), ShowHeroDetails); pickerCards.Add(card);
            }
            var item = pickerCards[count++]; item.gameObject.SetActive(true);
            Place((RectTransform)item.transform, 8, 8 + i * (pickerHeight + 10), Mathf.Max(240, pickerWidth - 16), pickerHeight);
            var hero = pickerQuery.Results[i]; int team = pickerQuery.Team(hero);
            item.Bind(hero, TeamLabel(team) + (team >= 0 ? " · " + GameText.Get("roster68.duty." + hero.squadDuty) : ""));
        }
        for (int i = count; i < pickerCards.Count; i++) pickerCards[i].gameObject.SetActive(false);
    }
    void OpenRecipientFilters()
    {
        var rows = Dialog("ShopRecipientFilters", T("filters")); var f = pickerPrefs.filter;
        modalRebuild = OpenRecipientFilters;
        ui.Button("RecipientStars", rows, GameText.Get("roster91.stars"), () => Choice(GameText.Get("roster91.stars"), new[] { T("all"), "★1", "★2", "★3", "★4", "★5", "★6", "★7" }, i => { f.stars = i == 0 ? -1 : i; pickerPosition = 0; OpenHeroPicker(); }));
        var duties = new List<int> { -1 }; var dutyNames = new List<string> { T("all") };
        foreach (HeroSquadDuty d in Enum.GetValues(typeof(HeroSquadDuty))) { duties.Add((int)d); dutyNames.Add(GameText.Get("roster68.duty." + d)); }
        ui.Button("RecipientDuty", rows, GameText.Get("roster91.duty"), () => Choice(GameText.Get("roster91.duty"), dutyNames.ToArray(), i => { f.duty = duties[i]; pickerPosition = 0; OpenHeroPicker(); }));
        var teams = new List<int> { -1, -2 }; var teamNames = new List<string> { T("all"), GameText.Get("roster91.free") };
        if (Save.partyPresets != null) for (int i = 0; i < Save.partyPresets.Count; i++) { teams.Add(i); teamNames.Add(TeamLabel(i)); }
        ui.Button("RecipientTeam", rows, GameText.Get("roster91.teamFilter"), () => Choice(GameText.Get("roster91.teamFilter"), teamNames.ToArray(), i => { f.team = teams[i] < 0 ? -1 : teams[i]; f.scope = teams[i] == -2 ? RosterScope.Free : RosterScope.All; pickerPosition = 0; OpenHeroPicker(); }));
        var classes = new List<string> { "" }; var names = new List<string> { T("all") };
        foreach (var h in Save.heroes) if (h != null && h.isAlive && !classes.Contains(HeroRosterQuery.Class(h))) { classes.Add(HeroRosterQuery.Class(h)); names.Add(GameText.LocalizeLiteral(HeroRosterQuery.Class(h))); }
        ui.Button("RecipientClass", rows, GameText.Get("roster91.class"), () => Choice(GameText.Get("roster91.class"), names.ToArray(), i => { f.heroClass = classes[i]; pickerPosition = 0; OpenHeroPicker(); }));
        ui.Button("RecipientOrder", rows, T("sort"), () => Choice(T("sort"), new[] { GameText.Get("roster91.order.Name"), GameText.Get("roster91.order.Level"), GameText.Get("roster91.order.Stars") }, i => { pickerPrefs.order = new[] { RosterOrder.Name, RosterOrder.Level, RosterOrder.Stars }[i]; pickerPosition = 0; OpenHeroPicker(); }));
        ui.Button("ReturnRecipients", dialogFrame, T("apply"), OpenHeroPicker);
    }
}

public sealed class CombatShopRecipientRow : MonoBehaviour
{
    HeroInstance hero; Text identity; RawImage portrait;
    public void Initialize(RosterUiElements ui, Action<HeroInstance> select, Action<HeroInstance> details)
    {
        ui.Plate((RectTransform)transform, new Color(.035f, .056f, .088f));
        var row = ui.Stack("RecipientRow", transform, true, 14); RosterUiElements.Stretch(row);
        row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var icon = RosterUiElements.Rect("Portrait", row); RosterUiElements.Size(icon, 100, 80);
        var image = RosterUiElements.Rect("PortraitImage", icon); RosterUiElements.Stretch(image);
        portrait = image.gameObject.AddComponent<RawImage>(); portrait.raycastTarget = false;
        var fit = image.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = .8f;
        identity = ui.Text("Identity", row, "", ui.FontSize, true); RosterUiElements.Size(identity.transform, -1, 0, 1);
        var actions = ui.Stack("Actions", row); RosterUiElements.Size(actions, -1, Mathf.Max(170, ui.FontSize * 8));
        ui.Button("SelectRecipient", actions, CombatShopView.T("select"), () => select(hero));
        ui.Button("RecipientDetails", actions, CombatShopView.T("heroDetails"), () => details(hero));
    }
    public void Bind(HeroInstance value, string team)
    {
        if (hero != value) { portrait.texture = HeroCardPortraitService.LoadCurrent(value); portrait.color = portrait.texture == null ? Color.clear : Color.white; }
        hero = value; identity.text = hero.displayName + " " + hero.Stars + " · " + CombatShopView.T("level", GameText.Arg("level", hero.level)) + "\n" + GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)) + "\n" + team;
    }
}
