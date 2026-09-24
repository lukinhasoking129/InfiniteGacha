using UnityEngine;
using UnityEngine.UI;

/// ResultSlot finalizado:
/// - tenta encontrar ViewButton se não estiver atribuído,
/// - adiciona listener em runtime sem remover listeners já configurados no prefab,
/// - OnViewClicked agora é público para poder ser ligado pelo Inspector se preferir.
[RequireComponent(typeof(RectTransform))]
public class ResultSlot : MonoBehaviour
{
    [Header("UI refs (assign in prefab)")]
    public Image icon;
    public Text nameText;
    public RawImage previewRaw; // miniatura pequena dentro do slot (opcional)
    public Button viewButton;   // vira a carta: retrato fixo <-> modelo 3D
    public Button detailsButton;

    [Header("Preview settings (mini)")]
    public int previewSize = 256;
    public float modelPreviewScale = 1f;

    PreviewRenderer.PreviewHandle previewHandle;
    public PreviewRenderer.PreviewHandle ActivePreview => previewHandle;
    public Texture FixedPortrait => fixedPortrait;
    HeroInstance currentData;
    Texture2D fixedPortrait;
    bool showingLiveModel;

    bool listenerAdded = false;
    Outline rarityOutline;

    void Awake()
    {
        if (previewRaw != null)
            previewRaw.rectTransform.localScale = Vector3.one;

        // tenta encontrar ViewButton automaticamente se não estiver atribuído
        if (viewButton == null)
        {
            var t = transform.Find("ViewButton");
            if (t != null)
                viewButton = t.GetComponent<Button>();
            else
                viewButton = GetComponentInChildren<Button>(true);

            if (viewButton != null)
                Debug.Log($"ResultSlot ({name}): viewButton atribuído automaticamente: {viewButton.name}");
            else
                Debug.LogWarning($"ResultSlot ({name}): viewButton não encontrado. Arraste o ViewButton no Inspector do prefab.");
        }

        ConfigureStyle();

        // adiciona listener sem remover listeners existentes (preserva comportamento do prefab)
        if (viewButton != null && !listenerAdded)
        {
            viewButton.onClick.AddListener(OnViewClicked);
            listenerAdded = true;
        }
        if (detailsButton != null)
            detailsButton.onClick.AddListener(OnDetailsClicked);
    }

    public void SetData(HeroInstance data)
    {
        // libera preview anterior ao trocar de dados
        if (previewHandle != null)
        {
            PreviewRenderer.Instance?.ReleasePreview(previewHandle);
            previewHandle = null;
        }

        currentData = data;
        showingLiveModel = false;

        if (rarityOutline != null)
            rarityOutline.effectColor = RarityColor(data != null ? data.starGrade : 1);
        Color rarity = RarityColor(data != null ? data.starGrade : 1);
        foreach (Image image in GetComponentsInChildren<Image>(true))
            if (image.name == "InnerFrame")
            {
                image.color = new Color(rarity.r, rarity.g, rarity.b, 0.12f);
                Outline innerOutline = image.GetComponent<Outline>();
                if (innerOutline != null) innerOutline.effectColor = rarity;
            }
            else if (image.name == "TopSigil" || image.name == "NamePlate" || image.name.StartsWith("CardCorner"))
                image.color = rarity;
        Transform visibleFrame = transform.Find("__VisibleFrame");
        if (visibleFrame != null)
            foreach (Image border in visibleFrame.GetComponentsInChildren<Image>(true)) border.color = rarity;
        HeroClassBadgeUI.Build(transform, data, nameText == null ? null : nameText.font,
            new Vector2(0.425f, 0.90f), new Vector2(0.575f, 1.035f), rarity);

        if (nameText != null)
            nameText.text = ImmediateRevealText(data);

        CharacterData definition = data?.definition;

        if (icon != null)
        {
            if (definition != null && definition.sprite != null)
            {
                icon.sprite = definition.sprite;
                icon.color = Color.white;
                icon.preserveAspect = true;
            }
            else
            {
                icon.sprite = null;
                icon.color = new Color(1,1,1,0);
            }
        }

        fixedPortrait = null;
        if (data != null && previewRaw != null && PreviewRenderer.Instance != null)
        {
            try
            {
                fixedPortrait = HeroCardPortraitService.GetOrCapture(data, previewRaw, previewSize, modelPreviewScale);
                previewRaw.texture = fixedPortrait;
                previewRaw.color = fixedPortrait == null ? new Color(1, 1, 1, 0.2f) : Color.white;
            }
            catch (System.Exception exception)
            {
                // A visual failure must not abort creating the remaining cards.
                Debug.LogError($"ResultSlot: falha no preview de '{data.displayName}': {exception}");
            }
        }
        if (previewHandle == null && previewRaw != null)
        {
            previewRaw.texture = fixedPortrait;
            if (fixedPortrait == null) previewRaw.color = new Color(1,1,1,0.2f);
        }
        UpdateButtonLabels();
    }

    /// Name, combat class and numeric rarity are public information at the
    /// instant a person is summoned. Origin, traits and potential remain in
    /// Details and may still be incomplete or hidden.
    public static string ImmediateRevealText(HeroInstance data)
    {
        if (data == null) return "(vazio)";
        int stars = Mathf.Max(1, data.starGrade);
        return data.displayName + "\nCLASSE " + HeroClassRules.DisplayClass(data).ToUpperInvariant() + " • " +
            stars + (stars == 1 ? " ESTRELA " : " ESTRELAS ") + data.Stars;
    }

    static string RoleName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Vanguard: return "Vanguarda";
            case HeroRole.Guardian: return "Guardião";
            case HeroRole.Duelist: return "Duelista";
            case HeroRole.Ranger: return "Atirador";
            case HeroRole.Arcanist: return "Arcanista";
            case HeroRole.Support: return "Suporte";
            default: return role.ToString();
        }
    }

    void ConfigureStyle()
    {
        ConfigureCardLayout();
        Image background = GetComponent<Image>();
        if (background != null)
            background.color = new Color(0.055f, 0.075f, 0.115f, 0.98f);

        AnimeUiPolish.AddVisibleFrame(transform, new Color(0.70f, 0.52f, 0.30f, 1f));
        AddCardOrnament("NamePlate", new Vector2(0.06f, 0.745f), new Vector2(0.94f, 0.79f), 0f);
        AddCardOrnament("InnerFrame", new Vector2(0.035f, 0.205f), new Vector2(0.965f, 0.94f), 0f, true);
        AddCardOrnament("CardCornerTL", new Vector2(0.025f, 0.90f), new Vector2(0.12f, 0.985f), 45f);
        AddCardOrnament("CardCornerTR", new Vector2(0.88f, 0.90f), new Vector2(0.975f, 0.985f), 45f);
        AddCardOrnament("CardCornerBL", new Vector2(0.025f, 0.19f), new Vector2(0.12f, 0.275f), 45f);
        AddCardOrnament("CardCornerBR", new Vector2(0.88f, 0.19f), new Vector2(0.975f, 0.275f), 45f);

        rarityOutline = GetComponent<Outline>();
        if (rarityOutline == null)
            rarityOutline = gameObject.AddComponent<Outline>();
        rarityOutline.effectDistance = new Vector2(2f, -2f);

        if (nameText != null)
        {
            nameText.color = new Color(0.92f, 0.94f, 0.98f, 1f);
            nameText.fontSize = 16;
            nameText.fontStyle = FontStyle.Bold;
            nameText.alignment = TextAnchor.MiddleCenter;
            nameText.horizontalOverflow = HorizontalWrapMode.Wrap;
            nameText.verticalOverflow = VerticalWrapMode.Truncate;
            nameText.resizeTextForBestFit = true;
            nameText.resizeTextMinSize = 10;
            nameText.resizeTextMaxSize = 16;
            nameText.raycastTarget = false;
        }

        if (viewButton != null)
        {
            Image buttonImage = viewButton.GetComponent<Image>();
            if (buttonImage != null)
                buttonImage.color = new Color(0.10f, 0.34f, 0.46f, 1f);

            Text buttonText = viewButton.GetComponentInChildren<Text>(true);
            if (buttonText != null)
            {
                buttonText.text = "VIRAR • MODELO 3D";
                buttonText.color = Color.white;
                buttonText.fontStyle = FontStyle.Bold;
                buttonText.fontSize = 14;
                buttonText.alignment = TextAnchor.MiddleCenter;
                buttonText.raycastTarget = false;
            }
        }
        if (detailsButton != null)
        {
            Image image = detailsButton.GetComponent<Image>();
            if (image != null) image.color = new Color(0.20f, 0.14f, 0.31f, 1f);
            Text label = detailsButton.GetComponentInChildren<Text>(true);
            if (label != null) { label.text = "FICHA"; label.color = Color.white; label.fontStyle = FontStyle.Bold; label.fontSize = 13; }
        }
    }

    void AddCardOrnament(string objectName, Vector2 min, Vector2 max, float angle, bool hollow = false)
    {
        if (transform.Find(objectName) != null) return;
        GameObject obj = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        obj.layer = gameObject.layer;
        obj.transform.SetParent(transform, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        SummonResultsView.Stretch(rect, min, max);
        rect.localEulerAngles = new Vector3(0, 0, angle);
        Image image = obj.GetComponent<Image>();
        image.color = hollow ? new Color(0.72f, 0.50f, 0.24f, 0.13f) : new Color(0.72f, 0.50f, 0.24f, 0.92f);
        image.raycastTarget = false;
        if (hollow)
        {
            Outline frame = obj.AddComponent<Outline>();
            frame.effectColor = new Color(0.72f, 0.50f, 0.24f, 0.95f);
            frame.effectDistance = new Vector2(2f, -2f);
        }
        rect.SetAsFirstSibling();
    }

    void ConfigureCardLayout()
    {
        // The old vertical layout placed a 256px preview in a 200px grid cell,
        // and the title lived in a 50x20 TopRow. Anchor all three regions explicitly.
        foreach (LayoutGroup layout in GetComponentsInChildren<LayoutGroup>(true))
            layout.enabled = false;
        foreach (ContentSizeFitter fitter in GetComponentsInChildren<ContentSizeFitter>(true))
            fitter.enabled = false;
        foreach (RectTransform rect in GetComponentsInChildren<RectTransform>(true))
        {
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
            Vector3 pos = rect.anchoredPosition3D;
            pos.z = 0f;
            rect.anchoredPosition3D = pos;
        }

        if (nameText != null)
        {
            nameText.transform.SetParent(transform, false);
            SummonResultsView.Stretch(nameText.rectTransform, new Vector2(0.04f, 0.77f), new Vector2(0.96f, 0.91f));
            nameText.gameObject.SetActive(true);
        }
        Transform oldRow = transform.Find("TopRow");
        if (oldRow != null && oldRow.childCount == 0)
            oldRow.gameObject.SetActive(false);
        if (previewRaw != null)
        {
            previewRaw.transform.SetParent(transform, false);
            SummonResultsView.Stretch(previewRaw.rectTransform, new Vector2(0.20f, 0.22f), new Vector2(0.80f, 0.76f));
            previewRaw.gameObject.SetActive(true);
            previewRaw.raycastTarget = false;
        }
        if (viewButton != null)
        {
            viewButton.transform.SetParent(transform, false);
            SummonResultsView.Stretch(viewButton.transform as RectTransform, new Vector2(0.05f, 0.035f), new Vector2(0.66f, 0.185f));
            viewButton.gameObject.SetActive(true);
            viewButton.navigation = new Navigation { mode = Navigation.Mode.None };
            Text label = viewButton.GetComponentInChildren<Text>(true);
            if (label != null)
                SummonResultsView.Stretch(label.rectTransform, Vector2.zero, Vector2.one);
        }
        EnsureDetailsButton();
        if (detailsButton != null)
        {
            SummonResultsView.Stretch(detailsButton.transform as RectTransform, new Vector2(0.68f, 0.035f), new Vector2(0.95f, 0.185f));
            detailsButton.gameObject.SetActive(true);
            detailsButton.navigation = new Navigation { mode = Navigation.Mode.None };
        }
    }

    void EnsureDetailsButton()
    {
        if (detailsButton != null) return;
        Transform existing = transform.Find("DetailsButton");
        if (existing != null) detailsButton = existing.GetComponent<Button>();
        if (detailsButton != null) return;
        GameObject obj = new GameObject("DetailsButton", typeof(RectTransform), typeof(Image), typeof(Button));
        obj.layer = gameObject.layer;
        obj.transform.SetParent(transform, false);
        detailsButton = obj.GetComponent<Button>();
        detailsButton.targetGraphic = obj.GetComponent<Image>();
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(Text));
        textObject.layer = gameObject.layer;
        textObject.transform.SetParent(obj.transform, false);
        Text label = textObject.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.alignment = TextAnchor.MiddleCenter;
        SummonResultsView.Stretch(label.rectTransform, Vector2.zero, Vector2.one);
    }

    public static Color RarityColor(int stars)
    {
        if (stars <= 2) return new Color(0.66f, 0.36f, 0.16f, 1f); // bronze
        if (stars <= 4) return new Color(0.73f, 0.79f, 0.86f, 1f); // prata
        if (stars <= 6) return new Color(1f, 0.72f, 0.20f, 1f);    // ouro
        return new Color(0.34f, 0.90f, 1f, 1f);                    // diamante
    }

    // Agora público — pode ser ligado manualmente em Button.OnClick no Inspector
    public void OnViewClicked()
    {
        Debug.Log($"ResultSlot ({name}): OnViewClicked chamado. currentData is {(currentData == null ? "NULL" : currentData.displayName)}");

        if (currentData == null)
        {
            Debug.LogWarning($"ResultSlot ({name}): currentData é null — verifique se SetData foi chamado antes do clique.");
            return;
        }

        if (!showingLiveModel)
        {
            if (PreviewRenderer.Instance != null && previewRaw != null)
                previewHandle = PreviewRenderer.Instance.CreateHeroPreview(currentData, previewRaw, previewSize, modelPreviewScale,
                    new Color(0.018f, 0.026f, 0.055f, 1f));
            showingLiveModel = previewHandle != null;
        }
        else
        {
            ReleaseLivePreview();
            showingLiveModel = false;
            if (previewRaw != null)
            {
                if (fixedPortrait == null) fixedPortrait = HeroCardPortraitService.LoadCurrent(currentData);
                previewRaw.texture = fixedPortrait;
                previewRaw.color = fixedPortrait == null ? new Color(1, 1, 1, 0.2f) : Color.white;
            }
        }
        UpdateButtonLabels();
    }

    public void OnDetailsClicked()
    {
        if (currentData == null) return;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Show(currentData);
        else Debug.LogError("ResultSlot: HeroPreviewPanel.Instance não encontrado na cena.");
    }

    void UpdateButtonLabels()
    {
        Text label = viewButton == null ? null : viewButton.GetComponentInChildren<Text>(true);
        if (label != null) label.text = showingLiveModel ? "VOLTAR • CARTA" : "VIRAR • MODELO 3D";
    }

    void ReleaseLivePreview()
    {
        if (previewHandle == null) return;
        PreviewRenderer.Instance?.ReleasePreview(previewHandle);
        previewHandle = null;
    }

    void OnDisable()
    {
        ReleaseLivePreview();
        showingLiveModel = false;
        if (previewRaw != null) previewRaw.texture = fixedPortrait;
        UpdateButtonLabels();
    }

    void OnDestroy()
    {
        ReleaseLivePreview();
    }
}
