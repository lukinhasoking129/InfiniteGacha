using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    int raceFilter = -1;
    Text raceLabel;

    void BuildRosterFilters(Transform panel)
    {
        RectTransform root = Rect("RosterFilters", panel, .03f, .77f, .97f, .87f);
        var layout = root.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 12; layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;
        var role = Button(root, "FilterRole", "", 0, 0, 1, 1, () =>
        {
            roleFilter = HeroRosterProjection.NextFilter(roleFilter, HeroRosterProjection.Duties.Length);
            page = 0; RefreshHeroes();
        });
        var race = Button(root, "FilterRace", "", 0, 0, 1, 1, () =>
        {
            raceFilter = HeroRosterProjection.NextFilter(raceFilter, HeroRosterProjection.Races.Length);
            page = 0; RefreshHeroes();
        });
        var sort = Button(root, "SortHeroes", "", 0, 0, 1, 1, () => { sortMode = (sortMode + 1) % 3; page = 0; RefreshHeroes(); });
        foreach (var button in new[] { role, race, sort })
        {
            var element = button.gameObject.AddComponent<LayoutElement>();
            element.minHeight = 48; element.flexibleWidth = 1;
        }
        roleLabel = role.GetComponentInChildren<Text>(); raceLabel = race.GetComponentInChildren<Text>();
        sortLabel = sort.GetComponentInChildren<Text>();
        RefreshRosterFilterLabels();
    }

    void RefreshRosterFilterLabels()
    {
        roleLabel.text = GameText.Get("roster68.dutyFilter", GameText.Arg("duty", roleFilter < 0 ? GameText.Get("roster68.all") :
            GameText.Get("roster68.duty." + HeroRosterProjection.Duties[roleFilter])));
        raceLabel.text = GameText.Get("roster68.raceFilter", GameText.Arg("race", raceFilter < 0 ? GameText.Get("roster68.all") :
            GameText.Get("roster68.race." + HeroRosterProjection.Races[raceFilter])));
        sortLabel.text = GameText.Get("roster68.sort", GameText.Arg("order", GameText.Get("roster68.order." + sortMode)));
    }

    void AddRosterSection(int team, int count)
    {
        var row = Row(rosterRows, team < 0 ? "FreeSection" : "TeamSection_" + (team + 1));
        var size = row.GetComponent<LayoutElement>(); size.minHeight = size.preferredHeight = 54;
        row.GetComponent<Image>().color = team < 0 ? new Color(.06f,.085f,.13f,1) : new Color(.055f,.19f,.25f,1);
        var save = GameSaveService.Current;
        string name = team < 0 ? "" : save.partyPresets[team].name;
        string caption = team < 0 ? GameText.Get("roster68.free", GameText.Arg("count", count)) :
            GameText.Get("roster68.team", GameText.Arg("team", team + 1), GameText.Arg("name", name), GameText.Arg("count", count));
        var text = Label(row, "SectionHeading", caption, .025f, .06f, .975f, .94f, 16);
        text.fontStyle = FontStyle.Bold; text.resizeTextForBestFit = true; text.resizeTextMinSize = 12; text.resizeTextMaxSize = 16;
    }
}
