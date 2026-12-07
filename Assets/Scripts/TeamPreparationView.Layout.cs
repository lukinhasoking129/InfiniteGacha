using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class TeamPreparationView
{
    static readonly Color Panel = new Color(.025f, .04f, .065f, .98f), Selection = new Color(.09f, .23f, .28f), Muted = new Color(.66f,.75f,.83f), Warning = new Color(.98f,.76f,.55f);
    bool Narrow => ((RectTransform)transform).rect.width < 1500 || GameInput.TouchMode || ui.FontSize > 28;
    bool TouchStrip => prepare && GameInput.TouchMode;
    string detailSignature;
    string detailHeroId;
    readonly System.Collections.Generic.Dictionary<string, float> detailPositions = new System.Collections.Generic.Dictionary<string, float>();
    RectTransform Row(string name, Transform parent)
    { var row = ui.Stack(name, parent, true); ui.RowSize(row); row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false; return row; }
    static void Flex(Transform node, float amount = 1) => RosterUiElements.Size(node, -1, 0, amount);
    static void Clear(Transform node)
    { for (int i = node.childCount - 1; i >= 0; i--) { var go = node.GetChild(i).gameObject; go.SetActive(false); Destroy(go); } }
    Button Action(string name, Transform parent, string label, UnityEngine.Events.UnityAction command, float width = 160) =>
        ui.Button(name, parent, label, command, Mathf.Max(width, ui.FontSize * 5));
    public void Rebuild()
    {
        if (!ready || building) return; building = true; CloseDialog();
        float scroll = memberScroll != null ? memberScroll.verticalNormalizedPosition : 1;
        if (details != null && detailHeroId != null) detailPositions[detailHeroId] = details.GetComponentInParent<ScrollRect>(true).verticalNormalizedPosition;
        if (safe != null) { safe.gameObject.SetActive(false); Destroy(safe.gameObject); }
        cards.Clear(); teamTabs.Clear(); detailSignature = null; ui = new RosterUiElements(ui.Font, canvas);
        safe = RosterUiElements.Rect("TeamSafeArea", transform); RosterUiElements.Stretch(safe, 16); safe.gameObject.AddComponent<SafeAreaInset>();
        var layout = ui.Stack("TeamLayout", safe, false, 12); RosterUiElements.Stretch(layout); ui.Plate(layout, Panel);
        BuildComposition(layout);
        // The parent may shrink preferred heights at short/ultrawide viewports.
        // Protect the measured label minimum, rather than shrinking the font.
        foreach (var sizer in layout.GetComponentsInChildren<RosterButtonLabelSizer>(true))
        { sizer.VerticalInset = 24; sizer.ProtectMinimumHeight = true; }
        lastWidth = ((RectTransform)transform).rect.width; lastScale = canvas.scaleFactor; lastTouch = GameInput.TouchMode; building = false;
        RefreshData(); Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(layout); Canvas.ForceUpdateCanvases();
        memberScroll.verticalNormalizedPosition = scroll;
        if (detailHeroId != null && detailPositions.TryGetValue(detailHeroId,out var rememberedPosition))
            details.GetComponentInParent<ScrollRect>(true).verticalNormalizedPosition = rememberedPosition;
    }
    void RefreshMembers()
    {
        Canvas.ForceUpdateCanvases(); float width = Mathf.Max(180, memberScroll.viewport.rect.width - 20);
        bool list = prepare || preferences.compact;
        int count = prepare ? members.Count : PartySelection.Capacity;
        while (cards.Count < count)
        { int slot = cards.Count; var root = RosterUiElements.Rect("MemberSlot" + (slot + 1), memberContent); var card = root.gameObject.AddComponent<TeamMemberCard>(); card.Initialize(ui, () => { if (slot < members.Count) SelectHero(members[slot].instanceId); else OpenCandidates(); }); cards.Add(card); }
        int columns = TouchStrip ? Mathf.Max(1, count) : list ? 1 : Mathf.Max(1, Mathf.Min(Math.Max(1,members.Count), Mathf.FloorToInt(width / (220 + preferences.size * 25))));
        float cardWidth = (width - (columns - 1) * 12) / columns;
        // Text's actual line generation needs more room than the rounded
        // preferred height at 150%; otherwise the duty can disappear entirely.
        float height = list ? Mathf.Max(178, ui.FontSize * 7 + preferences.size * 8) : Mathf.Max(470, ui.FontSize*18, memberScroll.viewport.rect.height - (members.Count < PartySelection.Capacity ? 100 : 20));
        if (TouchStrip) { cardWidth = Mathf.Max(320, width / Mathf.Min(Math.Max(1,count), 4)); height = Mathf.Max(178,ui.FontSize*7); }
        for (int i = 0; i < cards.Count; i++)
        {
            var c = cards[i]; c.gameObject.SetActive(i < count); if (i >= count) continue;
            var h = i < members.Count ? members[i] : null;
            c.Bind(h, h?.instanceId == SelectedId, i == 0, list, preferences.showCondition,
                h != null || TeamPreparationProjection.Editable(Save, viewedTeam));
            c.name = h == null ? "TeamVacancy" + (i + 1) : "PreparationHero_" + h.instanceId;
            if (!prepare && !list && h == null)
            {
                int free = PartySelection.Capacity - members.Count, vacancy = i - members.Count;
                float y = Mathf.CeilToInt(members.Count / (float)columns) * (height + 12) + 8;
                float w = (width - (free - 1) * 12) / free;
                Place((RectTransform)c.transform, 8 + vacancy * (w + 12), y, w, Mathf.Max(72,ui.FontSize*3));
            }
            else Place((RectTransform)c.transform, 8 + i % columns * (cardWidth + 12), 8 + i / columns * (height + 12), cardWidth, height);
        }
        float contentHeight = !prepare && !list ? 16 + Mathf.CeilToInt(members.Count/(float)columns)*(height+12) + (members.Count < PartySelection.Capacity ? Mathf.Max(72,ui.FontSize*3)+12 : 0) : 16 + Mathf.CeilToInt(count/(float)columns)*(height+12);
        memberContent.sizeDelta = new Vector2(TouchStrip ? 16 + count*(cardWidth+12) : 0, contentHeight);
    }
    static void Place(RectTransform rect, float x, float y, float width, float height)
    { rect.anchorMin = rect.anchorMax = new Vector2(0,1); rect.pivot = new Vector2(0,1); rect.anchoredPosition = new Vector2(x,-y); rect.sizeDelta = new Vector2(width,height); }
    void RefreshDetails()
    {
        var h = Selected; bool editAllowed = h != null && TeamPreparationProjection.Editable(Save, viewedTeam);
        if (detailSignature != null && detailHeroId != null) detailPositions[detailHeroId] = details.GetComponentInParent<ScrollRect>(true).verticalNormalizedPosition;
        float position = h != null && detailPositions.TryGetValue(h.instanceId, out var remembered) ? remembered : 1;
        duty.interactable = editAllowed; leader.interactable = editAllowed && members[0].instanceId != h.instanceId;
        suggestion.interactable = h != null && viewedTeam == party.ActiveTeamIndex; remove.interactable = editAllowed;
        restAction.interactable = prepare && h != null && Save.activeMission == null && !GameSaveService.WriteProtected;
        string signature = viewedTeam + ":" + editAllowed + ":" + JsonUtility.ToJson(h) + ":" + preferences.detailedCondition;
        if (prepare)
        {
            signature += ":" + (Save.equipmentInventory?.Count ?? 0) + ":" + (Save.cargoItems?.Count ?? 0) + ":" + (Save.potions?.Count ?? 0);
            foreach (EquipmentSlot slot in new[] { EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor })
                signature += ":" + JsonUtility.ToJson(EquipmentGachaRules.Find(Save, TeamPreparationProjection.EquipmentId(h, slot)));
        }
        if (signature == detailSignature) return;
        detailSignature = signature; detailHeroId = h?.instanceId; Clear(details);
        if (h == null) { ui.Text("NoSelection", details, T("selectHint")); return; }
        var copy = TeamPreparationProjection.Detached(h);
        BuildParticipantSummary(h, copy);
        if (h.deploymentRefusalActive)
        { ui.Text("DemandProgress", details, HeroDemandText.Full(Save, h), ui.FontSize - 2).color = Warning; ui.Button("ViewTeamDemand", details, GameText.Get("demand66.help"), () => OpenDemand()); }
        if (!prepare) ui.Text("MemberExplanation", details, T(viewedTeam == party.ActiveTeamIndex ? "compositionHint" : "activateHint"), ui.FontSize - 2).color = Muted;
        else
        {
            ui.Text("EquipmentHeading", details, T("equipment"), ui.FontSize, true).color = ui.Accent;
            BuildEquipmentGrid(h);
            var load = Row("LoadoutActions", details);
            ui.Button("Cargo", load, T("cargo"), () => cargo?.Invoke()).interactable = Save.activeMission == null && Save.cargoItems?.Count > 0;
            ui.Button("Consumable", load, T("consumable"), () => consumable?.Invoke()).interactable = Save.activeMission == null && Save.potions?.Count > 0;
            var cargoCopy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(new GameSaveData { cargoItems = Save.cargoItems, potions = Save.potions, heroes = new System.Collections.Generic.List<HeroInstance> { copy } }));
            ui.Text("CarriedLoadout", details, GameText.LocalizeLiteral(CargoItemRules.CargoDescription(cargoCopy, cargoCopy.heroes[0]) + "\n" + CargoItemRules.DescribeLoadout(cargoCopy, cargoCopy.heroes[0])), ui.FontSize - 3);
            var main = EquipmentGachaRules.Find(Save, h.equippedMainHandId);
            if (main != null && EquipmentGachaRules.Handedness(main.weapon) == WeaponHandedness.Versatile)
                ui.Button("Grip", details, T("grip", GameText.Arg("hands", h.weaponGripMode == WeaponGripMode.TwoHanded ? 2 : 1)), () => grip?.Invoke()).interactable = Save.activeMission == null;
        }
        Canvas.ForceUpdateCanvases(); details.GetComponentInParent<ScrollRect>(true).verticalNormalizedPosition = position;
    }
    void BuildSlot(Transform parent, HeroInstance hero, EquipmentSlot slot)
    {
        var row = ui.Stack("Slot_" + slot, parent, false, 10); Flex(row); ui.Plate(row,new Color(.045f,.071f,.095f));
        var top = Row("SlotHeading",row); Flex(ui.Text("SlotName",top,T("slot."+slot),ui.FontSize-3,true).transform);
        var item = EquipmentGachaRules.Find(Save, TeamPreparationProjection.EquipmentId(hero, slot));
        string name = slot == EquipmentSlot.MainHand ? "MainHand" : slot == EquipmentSlot.OffHand ? "OffHand" : slot == EquipmentSlot.StoredSecondary ? "StoredWeapon" : "Armor";
        Action(name, top, T("change"), () => equipment?.Invoke(slot), 100).interactable = Save.activeMission == null && !GameSaveService.WriteProtected;
        var itemRow = Row("SlotItem",row);
        var icon = RosterUiElements.Rect("ItemIcon", itemRow); RosterUiElements.Size(icon, 54, 54);
        var graphic = icon.gameObject.AddComponent<ItemIconGraphic>(); graphic.raycastTarget = false;
        if (item != null) graphic.Configure(new ItemCollectionRow { kind = item.kind == EquipmentKind.Weapon ? ItemCollectionKind.Weapon : ItemCollectionKind.Armor, source = item, family = (int)EquipmentTaxonomyRules.Family(item.weapon), armorFamily = (int)EquipmentTaxonomyRules.Family(item.armor) }, EquipmentAppearanceView.RankColor(item.rank));
        else graphic.gameObject.SetActive(false);
        Flex(ui.Text("ItemName", itemRow, item == null ? T(slot == EquipmentSlot.MainHand ? "borrowedWeapon" : "emptySlot") : item.displayName + " · " + item.RankLabel, ui.FontSize - 2, item != null).transform);
    }
}

public sealed class TeamMemberCard : MonoBehaviour
{
    RosterUiElements ui; Text nameText, meta, duty, condition, vacant, leaderBadge; RawImage portrait; Button button; RosterCardFrameGraphic frame; RectTransform imageRoot;
    HeroInstance bound; bool? priorList;
    public void Initialize(RosterUiElements theme, Action select)
    {
        ui = theme; frame = gameObject.AddComponent<RosterCardFrameGraphic>(); frame.raycastTarget = true;
        button = gameObject.AddComponent<Button>(); button.targetGraphic = frame; button.onClick.AddListener(() => select());
        var root = RosterUiElements.Rect("Portrait", transform); imageRoot = root; portrait = root.gameObject.AddComponent<RawImage>(); portrait.raycastTarget = false;
        var fit = root.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = .8f;
        // The fitter lives in a bounded parent, never on the entire card.
        var host = RosterUiElements.Rect("PortraitSlot", transform); root.SetParent(host, false); RosterUiElements.Stretch(root); imageRoot = host;
        nameText = ui.Text("Hero", transform, "", ui.FontSize + 1, true); meta = ui.Text("ClassAndLevel", transform, "", ui.FontSize - 3);
        duty = ui.Text("Duty", transform, "", ui.FontSize - 2, true); condition = ui.Text("Notice", transform, "", ui.FontSize - 3); condition.color = new Color(.98f,.76f,.55f);
        vacant = ui.Text("Vacant", transform, TeamPreparationView.T("vacancy"), ui.FontSize, true); vacant.alignment = TextAnchor.MiddleCenter;
        leaderBadge = ui.Text("LeaderBadge", transform, "★ " + TeamPreparationView.T("leader"), ui.FontSize - 3, true); leaderBadge.color = ui.Accent;
    }
    public void Bind(HeroInstance hero, bool selected, bool leader, bool list, bool showCondition, bool enabled)
    {
        if (bound != hero) { portrait.texture = hero == null ? null : HeroCardPortraitService.LoadCurrent(hero); portrait.color = portrait.texture == null ? Color.clear : Color.white; }
        bound = hero; frame.Selected = selected; frame.color = hero == null ? new Color(.15f,.21f,.25f) : ui.Rarity(hero.starGrade); button.interactable = enabled;
        imageRoot.gameObject.SetActive(hero != null); nameText.gameObject.SetActive(hero != null); meta.gameObject.SetActive(hero != null); duty.gameObject.SetActive(hero != null); vacant.gameObject.SetActive(hero == null);
        leaderBadge.gameObject.SetActive(hero != null && leader);
        condition.gameObject.SetActive(hero != null && (hero.deploymentRefusalActive || hero.wantsToLeaveParty || showCondition && hero.injuryDays > 0));
        if (hero != null)
        {
            nameText.text = hero.displayName; meta.text = hero.Stars + " · " + TeamPreparationView.T("level", GameText.Arg("level", hero.level)) + "\n" + GameText.LocalizeLiteral(HeroRosterQuery.Class(hero));
            duty.text = GameText.Get("roster68.duty." + hero.squadDuty); duty.color = selected ? ui.Accent : new Color(.78f,.87f,.94f);
            condition.text = TeamPreparationView.T(hero.deploymentRefusalActive ? "refusal" : hero.wantsToLeaveParty ? "wantsToLeave" : "injured");
        }
        if (priorList == list) return; priorList = list;
        var badge = leaderBadge.rectTransform;
        badge.anchorMin = new Vector2(list ? .25f : .06f, 1);
        badge.anchorMax = new Vector2(.94f, 1);
        badge.offsetMin = new Vector2(0, -ui.FontSize - 10);
        badge.offsetMax = new Vector2(0, -4);
        leaderBadge.alignment = TextAnchor.UpperLeft;
        Set(imageRoot, list ? .02f : .05f, list ? .06f : .44f, list ? .24f : .95f, .93f);
        Set(nameText.rectTransform, list ? .27f : .06f, list ? .55f : .30f, .94f, list ? .82f : .44f);
        Set(meta.rectTransform, list ? .27f : .06f, list ? .31f : .16f, .94f, list ? .55f : .30f);
        Set(duty.rectTransform, list ? .27f : .06f, list ? .14f : .08f, .94f, list ? .31f : .16f);
        Set(condition.rectTransform, list ? .27f : .06f, .015f, .94f, list ? .14f : .08f); Set(vacant.rectTransform, .06f,.08f,.94f,.92f);
    }
    static void Set(RectTransform r, float x0,float y0,float x1,float y1) { r.anchorMin = new Vector2(x0,y0); r.anchorMax = new Vector2(x1,y1); r.offsetMin = r.offsetMax = Vector2.zero; }
}
