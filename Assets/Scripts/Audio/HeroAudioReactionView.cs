using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Text reactions with optional future voice clips. Per-hero cooldown and three bounded UI slots.
public sealed class HeroAudioReactionView : MonoBehaviour
{
    readonly Dictionary<string, float> cooldown = new Dictionary<string, float>();
    readonly Text[] captions = new Text[3];
    readonly float[] until = new float[3];
    int next;
    GachaUI owner;
    Canvas reactionCanvas;
    public int ShownReactions { get; private set; }
    public void Initialize(GachaUI ui)
    {
        owner = ui;
        var canvas = ui.gemsText.GetComponentInParent<Canvas>();
        var root = new GameObject("HeroReactions", typeof(RectTransform), typeof(SafeAreaInset));
        root.layer = canvas.gameObject.layer;
        root.transform.SetParent(canvas.transform, false);
        reactionCanvas = root.AddComponent<Canvas>(); reactionCanvas.overrideSorting = true; reactionCanvas.sortingOrder = 90;
        for (int i = 0; i < 3; i++)
        {
            var go = new GameObject("Reaction-" + i, typeof(RectTransform), typeof(Image)); go.transform.SetParent(root.transform, false);
            go.layer = root.layer;
            var rect = (RectTransform)go.transform; rect.anchorMin = new Vector2(.28f, .24f + i * .055f); rect.anchorMax = new Vector2(.68f, .29f + i * .055f); rect.offsetMin = rect.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>(); image.color = new Color(.015f, .025f, .05f, .92f); image.raycastTarget = false;
            var label = new GameObject("Caption", typeof(RectTransform), typeof(Text)); label.transform.SetParent(go.transform, false);
            label.layer = root.layer;
            var text = label.GetComponent<Text>(); text.font = ui.gemsText.font; text.fontSize = 19; text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false; text.resizeTextForBestFit = true; text.resizeTextMinSize = 13; text.resizeTextMaxSize = 19;
            var labelRect = (RectTransform)label.transform; labelRect.anchorMin = Vector2.zero; labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(12, 2); labelRect.offsetMax = new Vector2(-12, -2);
            captions[i] = text; go.SetActive(false);
        }
        reactionRoot = root;
    }
    GameObject reactionRoot;
    void OnEnable() { GameEventBus.Subscribe<HeroReactionRequested>(React); }
    void OnDisable() { GameEventBus.Unsubscribe<HeroReactionRequested>(React); }
    void React(HeroReactionRequested request)
    {
        if (captions[0] == null || request.heroId == null) return;
        float now = Time.unscaledTime;
        bool important = request.kind == HeroReactionKind.Death || request.kind == HeroReactionKind.Victory;
        if (!important && cooldown.TryGetValue(request.heroId, out float deadline) && now < deadline) return;
        HeroInstance hero = null; foreach (var candidate in GameSaveService.Current.heroes) if (candidate.instanceId == request.heroId) { hero = candidate; break; }
        if (hero == null) return;
        cooldown[request.heroId] = now + (request.kind == HeroReactionKind.Effort ? 12 : 6);
        string key = Key(hero.temperament, request.kind);
        if (PlayerAccessibility.Subtitles)
        {
            captions[next].text = hero.displayName + ": " + GameText.Get(key); captions[next].transform.parent.gameObject.SetActive(true);
            reactionRoot.transform.SetAsLastSibling(); until[next] = now + 3; next = (next + 1) % 3; ShownReactions++;
        }
        GameEventBus.Publish(new AudioCueRequested(VoiceCue(request.kind))); // Empty until original voice assets are commissioned.
        // Captions are not recorded speech. The manager ducks only when a voice clip actually plays.
    }
    public static string Key(HeroTemperament temperament, HeroReactionKind kind)
    {
        string style = temperament == HeroTemperament.Rebellious || temperament == HeroTemperament.Ruthless ? "defiant" :
            temperament == HeroTemperament.Cautious || temperament == HeroTemperament.Compassionate ? "careful" : "steady";
        return "audio.reaction." + style + "." + kind.ToString().ToLowerInvariant();
    }
    static string VoiceCue(HeroReactionKind kind)
    { switch (kind) { case HeroReactionKind.Pain: return "voice.pain"; case HeroReactionKind.Effort: return "voice.effort";
            case HeroReactionKind.Death: return "voice.death"; case HeroReactionKind.Victory: return "voice.victory"; default: return "voice.refusal"; } }
    void Update() { for (int i = 0; i < 3; i++) if (captions[i] != null && captions[i].transform.parent.gameObject.activeSelf && (!PlayerAccessibility.Subtitles || Time.unscaledTime > until[i])) captions[i].transform.parent.gameObject.SetActive(false); }
    void LateUpdate()
    {
        if (reactionCanvas != null) reactionCanvas.sortingOrder = owner != null && owner.Expedition != null && owner.Expedition.ArenaOpen ? 310 : 90;
    }
    void OnDestroy() { if (reactionRoot != null) Destroy(reactionRoot); }
}
