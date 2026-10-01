using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Alchemy and potion crafting hosted by the connected magic facilities.</summary>
public sealed partial class NexusNavigationUI
{
    GameObject potionPanel, potionConfirmPanel;
    Text potionPreview, potionMessage, potionConfirmText;
    Button potionTypeButton, potionPrimaryButton, potionCatalystButton, potionModeButton, potionDifficultyButton;
    readonly PotionCraftingRequest potionRequest = new PotionCraftingRequest();
    PotionManualSession potionManualSession;

    void BuildPotionUI(Transform canvas)
    {
        RectTransform panel = Panel("PotionCrafting", canvas);
        potionPanel = panel.gameObject;
        panel.GetComponent<Image>().color = new Color(0.018f, 0.025f, 0.052f, 0.995f);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.58f, 0.30f, 0.88f, 1f); outline.effectDistance = new Vector2(3f, -3f);
        Text titleLabel = Label(panel, "Title", "ALQUIMIA • SÍNTESE DE POÇÕES", 0.03f, 0.895f, 0.73f, 0.975f, 22);
        titleLabel.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "VOLTAR AO NEXUS", 0.76f, 0.90f, 0.97f, 0.965f, ClosePotionCrafting);
        Label(panel, "Formula", "FÓRMULA E REAGENTES", 0.04f, 0.79f, 0.30f, 0.87f, 15);
        potionTypeButton = Button(panel, "PotionType", "POÇÃO DE CURA", 0.04f, 0.69f, 0.31f, 0.78f, () =>
        { potionRequest.type = (PotionType)(((int)potionRequest.type + 1) % Enum.GetValues(typeof(PotionType)).Length); RefreshPotionPreview(); });
        potionPrimaryButton = Button(panel, "Primary", "MATERIAL", 0.33f, 0.69f, 0.57f, 0.78f, () =>
        { potionRequest.primaryMaterial = NextMaterial(potionRequest.primaryMaterial); RefreshPotionPreview(); });
        potionCatalystButton = Button(panel, "Catalyst", "CATALISADOR", 0.59f, 0.69f, 0.82f, 0.78f, () =>
        { potionRequest.catalyst = NextMaterial(potionRequest.catalyst); RefreshPotionPreview(); });
        potionModeButton = Button(panel, "Mode", "AUTOMÁTICO", 0.04f, 0.58f, 0.25f, 0.67f, () =>
        { potionRequest.mode = potionRequest.mode == CraftingMode.Automatic ? CraftingMode.Manual : CraftingMode.Automatic; RefreshPotionPreview(); });
        potionDifficultyButton = Button(panel, "Difficulty", "NORMAL", 0.27f, 0.58f, 0.48f, 0.67f, () =>
        { potionRequest.difficulty = (CraftingDifficulty)(((int)potionRequest.difficulty + 1) % 5); RefreshPotionPreview(); });
        potionPreview = Label(panel, "Preview", "", 0.04f, 0.20f, 0.67f, 0.56f, 14, TextAnchor.UpperLeft);
        potionPreview.resizeTextForBestFit = true; potionPreview.resizeTextMinSize = 10; potionPreview.resizeTextMaxSize = 14;
        Label(panel, "Help", "AUTOMÁTICO\nUsa exatamente a chance mostrada.\n\nMANUAL\nConverte penalidades em tempo, vidas e meta. Pode sortear Memória, Engrenagens, Empilhamento ou Ritmo de Infusão.\n\nConsumíveis devem ser equipados antes de entrar no andar.",
            0.70f, 0.20f, 0.96f, 0.58f, 12, TextAnchor.UpperLeft);
        Button(panel, "Review", "REVISAR E CONFIRMAR", 0.30f, 0.10f, 0.70f, 0.19f, RequestPotionConfirmation);
        potionMessage = Label(panel, "Message", "Selecione a fórmula; nada será consumido antes da confirmação.", 0.04f, 0.02f, 0.96f, 0.09f, 12, TextAnchor.MiddleCenter);

        RectTransform confirm = Rect("PotionConfirmation", panel, 0.18f, 0.18f, 0.82f, 0.82f);
        potionConfirmPanel = confirm.gameObject;
        confirm.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.018f, 0.055f, 0.998f);
        Outline confirmOutline = confirm.gameObject.AddComponent<Outline>();
        confirmOutline.effectColor = new Color(0.74f, 0.38f, 0.95f, 1f); confirmOutline.effectDistance = new Vector2(3f, -3f);
        Label(confirm, "Title", "CONFIRMAR SÍNTESE ALQUÍMICA?", 0.05f, 0.84f, 0.95f, 0.96f, 20, TextAnchor.MiddleCenter);
        potionConfirmText = Label(confirm, "Details", "", 0.07f, 0.25f, 0.93f, 0.82f, 14, TextAnchor.UpperLeft);
        potionConfirmText.resizeTextForBestFit = true; potionConfirmText.resizeTextMinSize = 10;
        Button(confirm, "Cancel", "CANCELAR", 0.10f, 0.07f, 0.45f, 0.20f, () => potionConfirmPanel.SetActive(false));
        Button(confirm, "Confirm", "CONFIRMAR", 0.55f, 0.07f, 0.90f, 0.20f, ConfirmPotionCrafting);
        potionConfirmPanel.SetActive(false);
        potionPanel.SetActive(false);
    }

    void OpenPotionCrafting()
    {
        if (!RequireTutorialAction("Facilities")) return;
        if (potionPanel == null) return;
        if (MagicFacilityRules.AlchemyFacility(GameSaveService.Current) == null)
        { OnBaseFeedback("Construa o Laboratório de Alquimia ou o Salão Mágico."); return; }
        HideNexusBase();
        potionPanel.SetActive(true);
        potionPanel.transform.SetAsLastSibling();
        RefreshPotionPreview();
    }

    void ClosePotionCrafting()
    {
        if (craftingGameRunning) return;
        HidePotionCrafting();
        Show(NexusPage.Nexus);
    }

    void HidePotionCrafting()
    {
        if (potionConfirmPanel != null) potionConfirmPanel.SetActive(false);
        if (potionPanel != null) potionPanel.SetActive(false);
    }

    void RefreshPotionPreview()
    {
        if (potionPreview == null) return;
        potionTypeButton.GetComponentInChildren<Text>().text = MagicFacilityRules.PotionName(potionRequest.type).ToUpperInvariant();
        potionPrimaryButton.GetComponentInChildren<Text>().text = RankedMaterialRules.DisplayName(potionRequest.primaryMaterial).ToUpperInvariant();
        potionCatalystButton.GetComponentInChildren<Text>().text = RankedMaterialRules.DisplayName(potionRequest.catalyst).ToUpperInvariant();
        potionModeButton.GetComponentInChildren<Text>().text = potionRequest.mode == CraftingMode.Automatic ? "AUTOMÁTICO" : "MANUAL";
        potionDifficultyButton.gameObject.SetActive(potionRequest.mode == CraftingMode.Manual);
        potionDifficultyButton.GetComponentInChildren<Text>().text = DifficultyName(potionRequest.difficulty).ToUpperInvariant();
        PotionCraftingPreview preview = MagicFacilityRules.Preview(GameSaveService.Current, potionRequest);
        potionPreview.text = preview.Summary() + "\n\nESTOQUE\n" + RankedMaterialRules.InventorySummary(GameSaveService.Current, 6);
    }

    void RequestPotionConfirmation()
    {
        if (!MagicFacilityRules.CanBegin(GameSaveService.Current, potionRequest, out PotionCraftingPreview preview, out string message))
        { potionMessage.text = message; return; }
        potionConfirmText.text = preview.Summary() + "\n\n" + (potionRequest.mode == CraftingMode.Automatic ?
            "A chance será resolvida como uma roleta." : "Um dos quatro minijogos será iniciado. Falha pode destruir os reagentes.");
        potionConfirmPanel.SetActive(true); potionConfirmPanel.transform.SetAsLastSibling();
    }

    void ConfirmPotionCrafting()
    {
        potionConfirmPanel.SetActive(false);
        if (potionRequest.mode == CraftingMode.Automatic)
        {
            MagicFacilityRules.TryAutomatic(GameSaveService.Current, potionRequest, out string message);
            GameSaveService.Save(); potionMessage.text = message; RefreshPotionPreview(); return;
        }
        if (!MagicFacilityRules.TryBeginManual(GameSaveService.Current, potionRequest, out potionManualSession, out string startMessage))
        { potionMessage.text = startMessage; return; }
        craftingSession = new CraftingManualSession
        {
            seed = potionManualSession.seed,
            request = new EquipmentCraftingRequest { difficulty = potionManualSession.request.difficulty, mode = CraftingMode.Manual },
            minigame = potionManualSession.minigame, lives = potionManualSession.lives,
            timeLimit = potionManualSession.timeLimit, targetSteps = potionManualSession.targetSteps,
            inputSymbols = potionManualSession.inputSymbols, solution = potionManualSession.solution
        };
        GameSaveService.Save();
        potionPanel.SetActive(false);
        craftingPanel.SetActive(true);
        BeginCraftingMinigame();
    }

    void CompletePotionMinigame(bool completed, bool perfect)
    {
        string message = MagicFacilityRules.CompleteManual(GameSaveService.Current, potionManualSession,
            craftingProgress, completed, perfect);
        potionManualSession = null;
        GameSaveService.Save();
        craftingMinigamePanel.SetActive(false);
        craftingPanel.SetActive(false);
        potionPanel.SetActive(true);
        potionPanel.transform.SetAsLastSibling();
        potionMessage.text = message;
        RefreshPotionPreview();
    }

    static RankedMaterialKind NextMaterial(RankedMaterialKind value) =>
        (RankedMaterialKind)(((int)value + 1) % Enum.GetValues(typeof(RankedMaterialKind)).Length);
}
