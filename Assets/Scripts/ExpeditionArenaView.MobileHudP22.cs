using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    readonly List<Image[]> mobileVitalsP22 = new List<Image[]>();

    void BuildMobileCardStripP22()
    {
        RectTransform viewport = mobileHeroCards;
        viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = new Color(.012f, .035f, .06f, .5f);
        mobileHeroCards = Rect("FocusCardsContent", viewport, 0, 0, 0, 1);
        mobileHeroCards.pivot = new Vector2(0, .5f);
        HorizontalLayoutGroup layout = mobileHeroCards.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 8;
        layout.padding = new RectOffset(4, 4, 4, 4);
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;
        mobileHeroCards.gameObject.AddComponent<ContentSizeFitter>().horizontalFit =
            ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.content = mobileHeroCards;
        scroll.viewport = viewport;
        scroll.horizontal = true;
        scroll.vertical = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
    }

    void AddMobileVitalsP22(RectTransform card)
    {
        AnimeUiTheme theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        mobileVitalsP22.Add(new[] {
            NewBar(card, "Health", .04f, .085f, .96f, .115f,
                theme == null ? Color.red : theme.health),
            NewBar(card, "Mana", .04f, .047f, .72f, .077f,
                theme == null ? Color.cyan : theme.mana),
            NewBar(card, "Energy", .76f, .047f, .96f, .077f,
                theme == null ? Color.yellow : theme.energy) });
    }

    void UpdateMobileVitalsP22(int index, CombatUnit hero)
    {
        if (index >= mobileVitalsP22.Count) return;
        Image[] bars = mobileVitalsP22[index];
        SetBar(bars[0], hero.hp, hero.maxHp);
        SetBar(bars[1], hero.mana, hero.maxMana);
        SetBar(bars[2], hero.energy, hero.maxEnergy);
    }
}
