using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    GameObject mobileControls;
    GameObject mobileJoystick;
    GameObject mobileIntelPanel;
    Text mobileIntelText;
    RectTransform mobileHeroCards;
    MissionRun mobileCardRun;
    readonly List<Button> mobileCardButtons = new List<Button>();

    void BuildMobileControls(RectTransform root)
    {
        if (!GameInput.TouchMode) return;
        string[] desktopOnly = { "TacticalIntelPanel", "SquadStatusPanel", "SquadHeading", "Team",
            "ObjectiveIntelPanel", "Result", "CommandDockPanel", "CombatControlsPanel", "Controls",
            "Attack", "Skill", "SkillHint", "PreviousOrder", "Formation", "NextOrder",
            "CameraMode", "RotateCamera", "PreviousCameraFocus", "CameraFocus", "NextCameraFocus",
            "ControlMode", "EnemyIdentity", "IntelToggle" };
        foreach (string name in desktopOnly)
        {
            Transform element = root.Find(name);
            if (element != null) element.gameObject.SetActive(false);
        }
        RectTransform pauseRect = pauseButton.transform as RectTransform;
        pauseRect.anchorMin = new Vector2(0.82f, 0.91f);
        pauseRect.anchorMax = new Vector2(0.98f, 0.99f);
        RectTransform controls = Rect("MobileControls", root, 0f, 0f, 1f, 1f);
        mobileControls = controls.gameObject;
        RectTransform stick = Rect("MoveJoystick", controls, 0.025f, 0.23f, 0.18f, 0.51f);
        stick.gameObject.AddComponent<Image>().color = new Color(0.06f, 0.17f, 0.25f, 0.68f);
        stick.gameObject.AddComponent<TouchJoystick>();
        Text stickLabel = Label(stick, "Caption", GameText.Get("combat.mobile.move"), 0.05f, 0.35f, 0.95f, 0.65f, 12);
        stickLabel.raycastTarget = false;
        mobileJoystick = stick.gameObject;
        MobileButton(controls, "MobileAttack", GameText.Get("combat.mobile.attack"), 0.86f, 0.24f, 0.98f, 0.32f, GameAction.Attack);
        MobileButton(controls, "MobileSkill", GameText.Get("combat.mobile.skill"), 0.86f, 0.34f, 0.98f, 0.42f, GameAction.Skill1);
        MobileButton(controls, "MobileFocus", GameText.Get("combat.mobile.focus"), 0.86f, 0.44f, 0.98f, 0.52f, GameAction.FocusNext);
        MobileButton(controls, "MobileMode", GameText.Get("combat.mobile.mode"), 0.86f, 0.54f, 0.98f, 0.62f, GameAction.ControlMode);
        Button(controls, "MobileCamera", GameText.Get("combat.mobile.camera"), 0.48f, 0.82f, 0.63f, 0.91f,
            controller.ToggleCameraMode);
        Button(controls, "MobileInfo", GameText.Get("combat.mobile.info"), 0.65f, 0.82f, 0.80f, 0.91f,
            () => mobileIntelPanel.SetActive(true));
        mobileHeroCards = Rect("MobileHeroCards", controls, 0.02f, 0.805f, 0.46f, 0.905f);
        BuildMobileCardStripP22();
        Button(controls, "MobileOrderPrevious", GameText.Get("combat.mobile.orderPrevious"),
            0.02f, 0.018f, 0.32f, 0.115f, () => controller.CycleOrder(-1));
        Button(controls, "MobileFormation", GameText.Get("combat.mobile.formation"),
            0.34f, 0.018f, 0.65f, 0.115f, controller.CycleFormation);
        Button(controls, "MobileOrderNext", GameText.Get("combat.mobile.orderNext"),
            0.67f, 0.018f, 0.98f, 0.115f, () => controller.CycleOrder(1));
        RectTransform intel = Rect("MobileIntelPopup", controls, 0.35f, 0.19f, 0.985f, 0.815f);
        mobileIntelPanel = intel.gameObject;
        intel.gameObject.AddComponent<Image>().color = new Color(0.008f, 0.026f, 0.045f, 0.97f);
        mobileIntelText = Label(intel, "IntelText", "", 0.055f, 0.12f, 0.945f, 0.85f, 16);
        mobileIntelText.alignment = TextAnchor.UpperLeft;
        mobileIntelText.resizeTextForBestFit = true;
        mobileIntelText.resizeTextMinSize = 11;
        Button(intel, "Close", GameText.Get("ui.close"), 0.70f, 0.87f, 0.95f, 0.985f,
            () => mobileIntelPanel.SetActive(false));
        mobileIntelPanel.SetActive(false);
        controls.SetAsLastSibling();
    }

    void MobileButton(Transform parent, string name, string caption,
        float x0, float y0, float x1, float y1, GameAction action)
    {
        RectTransform rect = Rect(name, parent, x0, y0, x1, y1);
        rect.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.13f, 0.20f, 0.93f);
        rect.gameObject.AddComponent<TouchActionButton>().action = action;
        AnimeUiPolish.AddVisibleFrame(rect, new Color(0.24f, 0.64f, 0.79f, 0.64f));
        rect.gameObject.AddComponent<AnimeButtonMotion>();
        Text label = Label(rect, "Caption", caption, 0.03f, 0.08f, 0.97f, 0.92f, 13);
        label.raycastTarget = false;
        label.alignment = TextAnchor.MiddleCenter;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 12;
        label.resizeTextMaxSize = 17;
    }

    void RefreshMobileControls()
    {
        RefreshMobileHeroCards();
        if (mobileJoystick != null && current != null)
            mobileJoystick.SetActive(!controller.AutomaticControl);
        if (mobileIntelPanel != null && mobileIntelPanel.activeSelf && mobileIntelText != null)
            mobileIntelText.text = (team == null ? "" : team.text) + "\n\n" + (resultText == null ? "" : resultText.text);
    }

    void RefreshMobileHeroCards()
    {
        if (mobileHeroCards == null || current == null) return;
        if (mobileCardRun != current)
        {
            foreach (Transform child in mobileHeroCards)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
            mobileCardButtons.Clear();
            mobileVitalsP22.Clear();
            mobileCardRun = current;
            int count = current.heroes.Count;
            for (int i = 0; i < count; i++)
            {
                CombatUnit unit = current.heroes[i];
                HeroInstance hero = GameSaveService.Current.heroes.Find(item => item.instanceId == unit.id);
                RectTransform card = Rect("MobileHeroCard" + i, mobileHeroCards, 0f, 0f, 1f, 1f);
                LayoutElement size = card.gameObject.AddComponent<LayoutElement>();
                size.minWidth = size.preferredWidth = 84;
                size.minHeight = 72;
                card.gameObject.AddComponent<Image>().color = hero == null ? new Color(0.14f, 0.24f, 0.32f) :
                    Color.Lerp(new Color(0.025f, 0.075f, 0.11f), ResultSlot.RarityColor(hero.starGrade), 0.5f);
                Button button = card.gameObject.AddComponent<Button>();
                string heroId = unit.id;
                button.onClick.AddListener(() => SetCameraFocus(heroId));
                mobileCardButtons.Add(button);
                string displayName = unit.name ?? string.Empty;
                string[] words = displayName.Split(' ');
                string initials = words.Length > 1 && words[0].Length > 0 && words[1].Length > 0 ?
                    "" + words[0][0] + words[1][0] : displayName.Length > 0 ? displayName.Substring(0, 1) : "?";
                Text monogram = Label(card, "Monogram", initials, 0.04f, 0.25f, 0.96f, 0.94f, 24);
                monogram.raycastTarget = false;
                monogram.color = new Color(0.68f, 0.91f, 1f);
                if (hero != null)
                {
                    Texture2D portrait = HeroCardPortraitService.LoadCurrent(hero);
                    if (portrait != null)
                    {
                        RawImage image = Rect("Portrait", card, 0.04f, 0.30f, 0.96f, 0.96f).gameObject.AddComponent<RawImage>();
                        image.texture = portrait;
                        image.raycastTarget = false;
                    }
                }
                RectTransform namePlate = Rect("NamePlate", card, 0f, 0.12f, 1f, 0.30f);
                namePlate.gameObject.AddComponent<Image>().color = new Color(0.005f, 0.02f, 0.04f, 0.94f);
                Text caption = Label(namePlate, "HeroName", displayName, 0.02f, 0f, 0.98f, 1f, 10);
                caption.raycastTarget = false;
                caption.resizeTextForBestFit = true;
                caption.resizeTextMinSize = 8;
                caption.resizeTextMaxSize = 10;
                AddMobileVitalsP22(card);
                card.gameObject.AddComponent<Outline>().effectColor = new Color(0.24f, 0.85f, 1f);
            }
        }
        for (int i = 0; i < mobileCardButtons.Count && i < current.heroes.Count; i++)
        {
            mobileCardButtons[i].interactable = current.heroes[i].hp > 0;
            mobileCardButtons[i].GetComponent<Outline>().enabled = current.heroes[i].id == cameraFocusHeroId;
            UpdateMobileVitalsP22(i, current.heroes[i]);
        }
    }
}
