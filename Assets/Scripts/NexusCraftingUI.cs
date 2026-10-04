using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Interactive automatic/manual equipment fabrication screen.</summary>
public sealed partial class NexusNavigationUI
{
    GameObject craftingPanel, craftingConfirmPanel, craftingMinigamePanel;
    Text craftingPreviewText, craftingMessage, craftingConfirmText, craftingGameTitle, craftingGameState, craftingTimer;
    Button craftingKindButton, craftingTypeButton, craftingRankButton, craftingModeButton, craftingDifficultyButton;
    Button craftingPrimaryMaterialButton, craftingSecondaryMaterialButton, craftingSecondaryRankButton, craftingAlloyToggle;
    Button[] craftingSymbolButtons;
    readonly EquipmentCraftingRequest craftingRequest = new EquipmentCraftingRequest();
    CraftingManualSession craftingSession;
    int craftingProgress, craftingLives, craftingMistakes;
    float craftingDeadline, craftingRevealUntil;
    float craftingNextBeat, craftingBeatInterval;
    bool craftingGameRunning;

    void BuildCraftingUI(Transform canvas)
    {
        RectTransform panel = Panel("EquipmentCrafting", canvas);
        craftingPanel = panel.gameObject;
        panel.GetComponent<Image>().color = new Color(0.012f, 0.026f, 0.046f, 1f);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.80f, 0.42f, 0.16f, 0.9f);
        outline.effectDistance = new Vector2(3f, -3f);
        Text titleLabel = Label(panel, "Title", "OFICINA • FABRICAÇÃO DE EQUIPAMENTOS", 0.03f, 0.895f, 0.72f, 0.975f, 22);
        titleLabel.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "VOLTAR", 0.79f, 0.90f, 0.97f, 0.965f, HideCrafting);

        Label(panel, "ProjectCaption", "PROJETO", 0.04f, 0.80f, 0.22f, 0.87f, 15);
        craftingKindButton = Button(panel, "Kind", "ARMA", 0.04f, 0.70f, 0.22f, 0.79f, CycleCraftingKind);
        craftingTypeButton = Button(panel, "Type", "ESPADA", 0.24f, 0.70f, 0.45f, 0.79f, CycleCraftingType);
        craftingModeButton = Button(panel, "Mode", "AUTOMÁTICO", 0.65f, 0.70f, 0.82f, 0.79f, CycleCraftingMode);
        craftingDifficultyButton = Button(panel, "Difficulty", "NORMAL", 0.84f, 0.70f, 0.96f, 0.79f, CycleCraftingDifficulty);

        Label(panel, "MaterialsCaption", "MATERIAIS E LIGA", 0.04f, 0.625f, 0.20f, 0.69f, 14);
        craftingPrimaryMaterialButton = Button(panel, "PrimaryMaterial", "FERRO", 0.19f, 0.615f, 0.38f, 0.69f, CyclePrimaryMaterial);
        craftingRankButton = Button(panel, "PrimaryRank", "PRIMÁRIO F", 0.39f, 0.615f, 0.53f, 0.69f, CycleCraftingRank);
        craftingSecondaryMaterialButton = Button(panel, "SecondaryMaterial", "COURO", 0.54f, 0.615f, 0.72f, 0.69f, CycleSecondaryMaterial);
        craftingSecondaryRankButton = Button(panel, "SecondaryRank", "SEC. F", 0.73f, 0.615f, 0.84f, 0.69f, CycleSecondaryRank);
        craftingAlloyToggle = Button(panel, "AlloyToggle", "LIGA: SIM", 0.85f, 0.615f, 0.96f, 0.69f, ToggleSecondaryMaterial);

        craftingPreviewText = Label(panel, "Preview", "", 0.04f, 0.25f, 0.62f, 0.60f, 14, TextAnchor.UpperLeft);
        craftingPreviewText.resizeTextForBestFit = true;
        craftingPreviewText.resizeTextMinSize = 10;
        craftingPreviewText.resizeTextMaxSize = 14;
        RectTransform help = Rect("Help", panel, 0.65f, 0.25f, 0.96f, 0.60f);
        help.gameObject.AddComponent<Image>().color = new Color(0.04f, 0.07f, 0.10f, 0.94f);
        Label(help, "Text",
            "AUTOMÁTICO\nResolve usando a porcentagem calculada.\n\nMANUAL\nSubstitui o sorteio por um minigame. Penalidades reduzem tempo, vidas e ampliam a meta.\n\nUma conclusão perfeita gera SUPER SUCESSO e equipamento acima do previsto.",
            0.06f, 0.06f, 0.94f, 0.94f, 13, TextAnchor.UpperLeft);
        Button(panel, "Prepare", "REVISAR E CONFIRMAR", 0.32f, 0.135f, 0.68f, 0.225f, RequestCraftingConfirmation);
        craftingMessage = Label(panel, "Message", "Escolha o projeto. Nenhum recurso é gasto antes da confirmação.",
            0.04f, 0.035f, 0.96f, 0.12f, 13, TextAnchor.MiddleCenter);

        BuildCraftingConfirmation(panel);
        BuildCraftingMinigame(panel);
        craftingPanel.SetActive(false);
    }

    void BuildCraftingConfirmation(Transform parent)
    {
        RectTransform confirm = Rect("CraftingConfirmation", parent, 0.18f, 0.18f, 0.82f, 0.82f);
        craftingConfirmPanel = confirm.gameObject;
        Image image = confirm.gameObject.AddComponent<Image>();
        image.color = new Color(0.018f, 0.035f, 0.058f, 0.995f);
        Outline outline = confirm.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.92f, 0.55f, 0.19f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);
        Text title = Label(confirm, "Title", "CONFIRMAR FABRICAÇÃO?", 0.05f, 0.84f, 0.95f, 0.96f, 21, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold;
        craftingConfirmText = Label(confirm, "Details", "", 0.07f, 0.25f, 0.93f, 0.82f, 14, TextAnchor.UpperLeft);
        craftingConfirmText.resizeTextForBestFit = true;
        craftingConfirmText.resizeTextMinSize = 10;
        craftingConfirmText.resizeTextMaxSize = 14;
        Button(confirm, "Cancel", "CANCELAR", 0.10f, 0.07f, 0.45f, 0.20f, () => craftingConfirmPanel.SetActive(false));
        Button(confirm, "Confirm", "CONFIRMAR", 0.55f, 0.07f, 0.90f, 0.20f, ConfirmCrafting);
        craftingConfirmPanel.SetActive(false);
    }

    void BuildCraftingMinigame(Transform parent)
    {
        RectTransform game = Rect("CraftingMinigame", parent, 0.08f, 0.08f, 0.92f, 0.90f);
        craftingMinigamePanel = game.gameObject;
        Image image = game.gameObject.AddComponent<Image>();
        image.color = new Color(0.008f, 0.020f, 0.035f, 0.998f);
        Outline outline = game.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.24f, 0.74f, 0.92f, 1f);
        outline.effectDistance = new Vector2(4f, -4f);
        craftingGameTitle = Label(game, "Title", "MINIGAME", 0.04f, 0.86f, 0.72f, 0.96f, 23);
        craftingGameTitle.fontStyle = FontStyle.Bold;
        craftingTimer = Label(game, "Timer", "", 0.74f, 0.86f, 0.96f, 0.96f, 20, TextAnchor.MiddleRight);
        craftingGameState = Label(game, "State", "", 0.06f, 0.52f, 0.94f, 0.83f, 18, TextAnchor.MiddleCenter);
        craftingGameState.resizeTextForBestFit = true;
        craftingGameState.resizeTextMinSize = 13;
        craftingGameState.resizeTextMaxSize = 22;
        craftingSymbolButtons = new Button[6];
        string[] symbols = { "◆", "●", "▲", "■", "✦", "⬟" };
        for (int i = 0; i < craftingSymbolButtons.Length; i++)
        {
            int captured = i;
            float x = 0.08f + i * 0.145f;
            craftingSymbolButtons[i] = Button(game, "Symbol" + i, symbols[i], x, 0.28f, x + 0.12f, 0.47f,
                () => SubmitCraftingSymbol(captured));
            craftingSymbolButtons[i].GetComponentInChildren<Text>().fontSize = 24;
        }
        Button(game, "Abandon", "ABANDONAR TENTATIVA", 0.32f, 0.08f, 0.68f, 0.18f, AbandonCraftingMinigame);
        craftingMinigamePanel.SetActive(false);
    }

    void OpenCrafting()
    {
        if (!RequireTutorialPage(NexusPage.Equipment)) return;
        if (craftingPanel == null) return;
        GameSaveData save = GameSaveService.Current;
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) == null &&
            NexusBaseRules.FindFirst(save, NexusBuildingType.Smithy) == null)
        {
            if (equipmentInventoryCount != null)
                equipmentInventoryCount.text = "FABRICAÇÃO BLOQUEADA • construa a Forja. Projetos com madeira também exigem Carpintaria.";
            return;
        }
        craftingPanel.SetActive(true);
        craftingPanel.transform.SetAsLastSibling();
        RefreshCraftingPreview();
    }

    void HideCrafting()
    {
        if (craftingGameRunning) return;
        if (craftingConfirmPanel != null) craftingConfirmPanel.SetActive(false);
        if (craftingMinigamePanel != null) craftingMinigamePanel.SetActive(false);
        if (craftingPanel != null) craftingPanel.SetActive(false);
    }

    void CycleCraftingKind()
    {
        craftingRequest.kind = craftingRequest.kind == EquipmentKind.Weapon ? EquipmentKind.Armor : EquipmentKind.Weapon;
        RefreshCraftingPreview();
    }

    void CycleCraftingType()
    {
        if (craftingRequest.kind == EquipmentKind.Weapon)
        {
            int count = Enum.GetValues(typeof(HeroWeapon)).Length;
            int next = (int)craftingRequest.weapon + 1;
            if (next <= 0 || next >= count) next = 1;
            craftingRequest.weapon = (HeroWeapon)next;
        }
        else
        {
            int count = Enum.GetValues(typeof(HeroArmor)).Length;
            int next = (int)craftingRequest.armor + 1;
            if (next <= 0 || next >= count) next = 1;
            craftingRequest.armor = (HeroArmor)next;
        }
        RefreshCraftingPreview();
    }

    void CycleCraftingRank()
    {
        craftingRequest.primaryMaterialRank = RankedMaterialRules.FixedRank(craftingRequest.primaryMaterialKind);
        RefreshCraftingPreview();
    }

    void CycleSecondaryRank()
    {
        craftingRequest.secondaryMaterialRank = RankedMaterialRules.FixedRank(craftingRequest.secondaryMaterialKind);
        RefreshCraftingPreview();
    }

    void CyclePrimaryMaterial()
    {
        craftingRequest.primaryMaterialKind = (RankedMaterialKind)(((int)craftingRequest.primaryMaterialKind + 1) % Enum.GetValues(typeof(RankedMaterialKind)).Length);
        RefreshCraftingPreview();
    }

    void CycleSecondaryMaterial()
    {
        craftingRequest.secondaryMaterialKind = (RankedMaterialKind)(((int)craftingRequest.secondaryMaterialKind + 1) % Enum.GetValues(typeof(RankedMaterialKind)).Length);
        RefreshCraftingPreview();
    }

    void ToggleSecondaryMaterial()
    {
        craftingRequest.useSecondaryMaterial = !craftingRequest.useSecondaryMaterial;
        RefreshCraftingPreview();
    }

    void CycleCraftingMode()
    {
        craftingRequest.mode = craftingRequest.mode == CraftingMode.Automatic ? CraftingMode.Manual : CraftingMode.Automatic;
        RefreshCraftingPreview();
    }

    void CycleCraftingDifficulty()
    {
        craftingRequest.difficulty = (CraftingDifficulty)(((int)craftingRequest.difficulty + 1) % 5);
        RefreshCraftingPreview();
    }

    void RefreshCraftingPreview()
    {
        if (craftingPreviewText == null) return;
        craftingRequest.primaryMaterialRank = RankedMaterialRules.FixedRank(craftingRequest.primaryMaterialKind);
        craftingRequest.secondaryMaterialRank = RankedMaterialRules.FixedRank(craftingRequest.secondaryMaterialKind);
        craftingKindButton.GetComponentInChildren<Text>().text = craftingRequest.kind == EquipmentKind.Weapon ? "ARMA" : "ARMADURA";
        craftingTypeButton.GetComponentInChildren<Text>().text = craftingRequest.kind == EquipmentKind.Weapon ?
            CampaignRules.WeaponName(craftingRequest.weapon).ToUpperInvariant() : CampaignRules.ArmorName(craftingRequest.armor).ToUpperInvariant();
        craftingPrimaryMaterialButton.GetComponentInChildren<Text>().text = RankedMaterialRules.DisplayName(craftingRequest.primaryMaterialKind).ToUpperInvariant();
        craftingRankButton.GetComponentInChildren<Text>().text = "RANK FIXO " + RankedMaterialRules.RankLabel(craftingRequest.primaryMaterialKind);
        craftingSecondaryMaterialButton.GetComponentInChildren<Text>().text = RankedMaterialRules.DisplayName(craftingRequest.secondaryMaterialKind).ToUpperInvariant();
        craftingSecondaryRankButton.GetComponentInChildren<Text>().text = "RANK FIXO " + RankedMaterialRules.RankLabel(craftingRequest.secondaryMaterialKind);
        craftingAlloyToggle.GetComponentInChildren<Text>().text = craftingRequest.useSecondaryMaterial ? "LIGA: SIM" : "LIGA: NÃO";
        craftingSecondaryMaterialButton.interactable = craftingRequest.useSecondaryMaterial;
        craftingRankButton.interactable = false;
        craftingSecondaryRankButton.interactable = false;
        craftingModeButton.GetComponentInChildren<Text>().text = craftingRequest.mode == CraftingMode.Automatic ? "AUTOMÁTICO" : "MANUAL";
        craftingDifficultyButton.gameObject.SetActive(craftingRequest.mode == CraftingMode.Manual);
        craftingDifficultyButton.GetComponentInChildren<Text>().text = DifficultyName(craftingRequest.difficulty).ToUpperInvariant();
        EquipmentCraftingPreview preview = EquipmentCraftingRules.Preview(GameSaveService.Current, craftingRequest);
        craftingPreviewText.text = preview.Summary() + "\n\nMATERIAIS DISPONÍVEIS\n" +
            RankedMaterialRules.InventorySummary(GameSaveService.Current, 5);
    }

    void RequestCraftingConfirmation()
    {
        if (!EquipmentCraftingRules.CanBegin(GameSaveService.Current, craftingRequest, out EquipmentCraftingPreview preview, out string message))
        {
            craftingMessage.text = message;
            RefreshCraftingPreview();
            return;
        }
        string manual = craftingRequest.mode == CraftingMode.Manual ?
            "\n\nMODO MANUAL • " + DifficultyName(craftingRequest.difficulty) +
            "\nA chance acima não será sorteada: as penalidades serão convertidas em menos tempo/vidas e uma meta maior." :
            "\n\nMODO AUTOMÁTICO • o resultado usará exatamente a chance exibida.";
        craftingConfirmText.text = preview.Summary() + manual + "\n\nOs materiais e o ouro serão consumidos ao confirmar.";
        craftingConfirmPanel.SetActive(true);
        craftingConfirmPanel.transform.SetAsLastSibling();
    }

    void ConfirmCrafting()
    {
        craftingConfirmPanel.SetActive(false);
        GameEventBus.Publish(new UiConfirm("craft_equipment"));
        if (craftingRequest.mode == CraftingMode.Automatic)
        {
            EquipmentCraftingRules.TryAutomatic(GameSaveService.Current, craftingRequest, out EquipmentCraftingResult result);
            ComposedKeepsakeRules.InstallCraftResult(result,GameSaveService.Current);
            GameSaveService.Save();
            craftingMessage.text = result == null ? "A tentativa não pôde ser resolvida." : result.message;
            RefreshCraftingAfterResult();
            return;
        }
        if (!EquipmentCraftingRules.TryBeginManual(GameSaveService.Current, craftingRequest, out craftingSession, out string message))
        {
            craftingMessage.text = message;
            return;
        }
        GameSaveService.Save();
        BeginCraftingMinigame();
    }

    void BeginCraftingMinigame()
    {
        craftingProgress = 0;
        craftingMistakes = 0;
        craftingLives = craftingSession.lives;
        craftingDeadline = Time.unscaledTime + craftingSession.timeLimit;
        craftingRevealUntil = craftingSession.minigame == CraftingMinigameType.RuneMemory ? Time.unscaledTime + 3f : 0f;
        craftingBeatInterval = Mathf.Max(0.52f, 1.02f - (int)craftingSession.request.difficulty * 0.10f);
        craftingNextBeat = Time.unscaledTime + 1.25f;
        craftingGameRunning = true;
        craftingGameTitle.text = EquipmentCraftingRules.MinigameName(craftingSession.minigame).ToUpperInvariant() +
            " • " + DifficultyName(craftingSession.request.difficulty).ToUpperInvariant();
        for (int i = 0; i < craftingSymbolButtons.Length; i++)
        {
            craftingSymbolButtons[i].gameObject.SetActive(i < craftingSession.inputSymbols);
            string[] rune = { "◆", "●", "▲", "■", "✦", "⬟" };
            string[] gear = { "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ", "Ⅵ" };
            string[] stack = { "▁", "▂", "▃", "▄", "▅", "▆" };
            string[] rhythm = { "♩", "♪", "♫", "♬", "●", "◆" };
            craftingSymbolButtons[i].GetComponentInChildren<Text>().text = craftingSession.minigame == CraftingMinigameType.GearPuzzle ?
                gear[i] : craftingSession.minigame == CraftingMinigameType.ArcaneStacking ? stack[i] :
                craftingSession.minigame == CraftingMinigameType.RhythmTrial ? rhythm[i] : rune[i];
            craftingSymbolButtons[i].GetComponent<Image>().color = craftingSession.minigame == CraftingMinigameType.GearPuzzle ?
                new Color(0.42f, 0.25f, 0.08f) : craftingSession.minigame == CraftingMinigameType.ArcaneStacking ?
                new Color(0.18f, 0.12f + i * 0.035f, 0.42f) : craftingSession.minigame == CraftingMinigameType.RhythmTrial ?
                new Color(0.42f, 0.10f + i * 0.035f, 0.30f) : new Color(0.08f, 0.30f, 0.42f);
        }
        craftingMinigamePanel.SetActive(true);
        craftingMinigamePanel.transform.SetAsLastSibling();
        RefreshCraftingGameState();
    }

    void SubmitCraftingSymbol(int symbol)
    {
        if (!craftingGameRunning || craftingSession == null || Time.unscaledTime < craftingRevealUntil) return;
        bool rhythmWindow = craftingSession.minigame != CraftingMinigameType.RhythmTrial ||
            Mathf.Abs(Time.unscaledTime - craftingNextBeat) <= 0.34f;
        GameEventBus.Publish(new CraftingAudioFeedback(craftingProgress < craftingSession.solution.Length &&
            ExpectedCraftingSymbol(craftingProgress) == symbol && rhythmWindow, craftingSession.minigame == CraftingMinigameType.RhythmTrial));
        if (craftingProgress < craftingSession.solution.Length && ExpectedCraftingSymbol(craftingProgress) == symbol && rhythmWindow)
        {
            craftingProgress++;
            if (craftingSession.minigame == CraftingMinigameType.RhythmTrial) craftingNextBeat += craftingBeatInterval;
        }
        else
        {
            craftingLives--;
            craftingMistakes++;
            if (craftingSession.minigame == CraftingMinigameType.RuneMemory) craftingProgress = Math.Max(0, craftingProgress - 1);
        }
        if (craftingProgress >= craftingSession.targetSteps)
        {
            FinishCraftingMinigame(true);
            return;
        }
        if (craftingLives <= 0)
        {
            FinishCraftingMinigame(false);
            return;
        }
        RefreshCraftingGameState();
    }

    int ExpectedCraftingSymbol(int progress)
    {
        if (craftingSession == null || craftingSession.solution == null || craftingSession.solution.Length == 0) return -1;
        if (craftingSession.minigame == CraftingMinigameType.GearPuzzle)
            return craftingSession.solution[craftingSession.solution.Length - 1 - Mathf.Clamp(progress, 0, craftingSession.solution.Length - 1)];
        return craftingSession.solution[Mathf.Clamp(progress, 0, craftingSession.solution.Length - 1)];
    }

    void UpdateCraftingMinigame()
    {
        ObserveCraftingAudio();
        if (!craftingGameRunning || craftingSession == null) return;
        float remaining = craftingDeadline - Time.unscaledTime;
        craftingTimer.text = "TEMPO " + Mathf.Max(0, remaining).ToString("0.0") + "s";
        bool revealing = Time.unscaledTime < craftingRevealUntil;
        foreach (Button button in craftingSymbolButtons) if (button != null) button.interactable = !revealing;
        if (craftingSession.minigame == CraftingMinigameType.RhythmTrial && Time.unscaledTime > craftingNextBeat + 0.35f)
        {
            craftingLives--;
            craftingMistakes++;
            craftingNextBeat += craftingBeatInterval;
            if (craftingLives <= 0) { FinishCraftingMinigame(false); return; }
        }
        if (revealing || craftingSession.minigame == CraftingMinigameType.RhythmTrial) RefreshCraftingGameState();
        else if (remaining <= 0f) FinishCraftingMinigame(false);
    }

    void RefreshCraftingGameState()
    {
        if (craftingSession == null) return;
        string[] runes = { "◆", "●", "▲", "■", "✦", "⬟" };
        string[] gears = { "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ", "Ⅵ" };
        string[] stacks = { "▁", "▂", "▃", "▄", "▅", "▆" };
        string[] rhythms = { "♩", "♪", "♫", "♬", "●", "◆" };
        string[] symbols = craftingSession.minigame == CraftingMinigameType.GearPuzzle ? gears :
            craftingSession.minigame == CraftingMinigameType.ArcaneStacking ? stacks :
            craftingSession.minigame == CraftingMinigameType.RhythmTrial ? rhythms : runes;
        bool revealAll = craftingSession.minigame != CraftingMinigameType.RuneMemory || Time.unscaledTime < craftingRevealUntil;
        string sequence = "";
        if (revealAll)
        {
            if (craftingSession.minigame == CraftingMinigameType.GearPuzzle)
                for (int i = craftingSession.solution.Length - 1; i >= 0; i--) sequence += symbols[craftingSession.solution[i]] + " ";
            else
                for (int i = 0; i < craftingSession.solution.Length; i++) sequence += symbols[craftingSession.solution[i]] + " ";
        }
        else sequence = "A sequência foi ocultada. Reproduza-a de memória.";
        string instruction = craftingSession.minigame == CraftingMinigameType.GearPuzzle ? "DESMONTE O MECANISMO: resolva a sequência da direita para a esquerda." :
            craftingSession.minigame == CraftingMinigameType.ArcaneStacking ? "ESTABILIZE A TORRE: empilhe as alturas arcanas na ordem mostrada." :
            craftingSession.minigame == CraftingMinigameType.RhythmTrial ? "RITMO DE INFUSÃO: pressione o símbolo indicado quando o pulso chegar a zero (janela ±0,34s).\nPRÓXIMO PULSO " + Mathf.Max(0f, craftingNextBeat - Time.unscaledTime).ToString("0.00") + "s" :
            Time.unscaledTime < craftingRevealUntil ? "MEMORIZE A SEQUÊNCIA" : "REPRODUZA A SEQUÊNCIA";
        craftingGameState.text = instruction + "\n\n" + sequence.Trim() + "\n\nPROGRESSO " + craftingProgress + "/" +
            craftingSession.targetSteps + "  •  VIDAS " + craftingLives + "  •  ERROS " + craftingMistakes;
    }

    void AbandonCraftingMinigame()
    {
        if (!craftingGameRunning) return;
        FinishCraftingMinigame(false);
    }

    void FinishCraftingMinigame(bool completed)
    {
        if (!craftingGameRunning) return;
        craftingGameRunning = false;
        bool perfect = completed && craftingMistakes == 0 && Time.unscaledTime < craftingDeadline;
        if (potionManualSession != null)
        {
            craftingSession = null;
            CompletePotionMinigame(completed, perfect);
            return;
        }
        float performance = craftingSession.timeLimit <= 0 ? 0f : Mathf.Clamp01((craftingDeadline - Time.unscaledTime) / craftingSession.timeLimit);
        EquipmentCraftingResult result = EquipmentCraftingRules.CompleteManual(GameSaveService.Current, craftingSession,
            craftingProgress, completed, perfect, performance);
        ComposedKeepsakeRules.InstallCraftResult(result,GameSaveService.Current);
        GameSaveService.Save();
        craftingMinigamePanel.SetActive(false);
        craftingMessage.text = result.message;
        craftingSession = null;
        RefreshCraftingAfterResult();
    }

    void RefreshCraftingAfterResult()
    {
        RefreshCraftingPreview();
        RefreshEquipmentInventory();
        if (ui != null && ui.inventory != null) ui.inventory.NotifyProgressChanged();
    }

    static string DifficultyName(CraftingDifficulty difficulty)
    {
        switch (difficulty)
        {
            case CraftingDifficulty.Easy: return "Fácil";
            case CraftingDifficulty.Normal: return "Normal";
            case CraftingDifficulty.Hard: return "Difícil";
            case CraftingDifficulty.Inferno: return "Inferno";
            default: return "Ultra Inferno";
        }
    }
}
