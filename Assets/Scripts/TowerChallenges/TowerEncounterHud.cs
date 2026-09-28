using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Pure presentation. All gestures become replayable logical commands.
public sealed class TowerEncounterHud : MonoBehaviour
{
    ExpeditionController owner;
    GameObject root, ritual;
    RectTransform grid;
    Text heading, cause, points, patternText;
    Button second, third, blessing;
    Font font;
    float nextRefresh;
    public void Initialize(ExpeditionController controller, Canvas canvas, Font uiFont)
    {
        owner = controller; font = uiFont;
        var safe = new GameObject("Tower20SafeArea", typeof(RectTransform), typeof(SafeAreaInset));
        safe.layer = canvas.gameObject.layer; safe.transform.SetParent(canvas.transform, false);
        root = Panel("Tower20Commands", safe.transform, .025f, .655f, .76f, .865f);
        var commandRect = (RectTransform)root.transform;
        commandRect.anchorMin = new Vector2(.025f, .865f); commandRect.anchorMax = new Vector2(.76f, .865f);
        commandRect.offsetMin = new Vector2(0, -224); commandRect.offsetMax = Vector2.zero;
        heading = Label(root.transform, "GuardianName", .04f, .74f, .96f, .98f, 22);
        cause = Label(root.transform, "ImmunityCause", .04f, .47f, .96f, .73f, 17);
        points = Label(root.transform, "SealProgress", .04f, .29f, .96f, .46f, 17);
        second = Button(root.transform, "DeploySecondTeam", .02f, .03f, .34f, .27f, () => owner.DeployTeam(1));
        third = Button(root.transform, "DeployThirdTeam", .35f, .03f, .66f, .27f, () => owner.DeployTeam(2));
        blessing = Button(root.transform, "DivinePattern", .67f, .03f, .98f, .27f, () => ritual.SetActive(true));
        ritual = Panel("DivinePatternModal", safe.transform, .21f, .22f, .70f, .76f);
        ritual.GetComponent<Canvas>().sortingOrder = 700;
        patternText = Label(ritual.transform, "PatternInstructions", .05f, .81f, .95f, .98f, 20);
        var gridObject = new GameObject("BlessingGestureGrid", typeof(RectTransform), typeof(Image), typeof(BlessingGestureGrid));
        gridObject.layer = root.layer; gridObject.transform.SetParent(ritual.transform, false);
        grid = (RectTransform)gridObject.transform;
        Stretch(grid, .26f, .24f, .74f, .79f);
        gridObject.GetComponent<Image>().color = new Color(.015f, .025f, .07f, 1);
        gridObject.GetComponent<BlessingGestureGrid>().Initialize(owner, grid);
        for (int index = 0; index < 9; index++)
        {
            int row = index / 3, column = index % 3;
            var label = Label(grid, "PatternNode" + index, column / 3f, (2 - row) / 3f,
                (column + 1) / 3f, (3 - row) / 3f, 28);
            label.text = (index + 1).ToString(); label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(.64f, .91f, 1); label.raycastTarget = false;
        }
        Label(ritual.transform, "PatternHelp", .05f, .11f, .95f, .23f, 16).text = GameText.Get("tower58.patternHelp");
        var close = Button(ritual.transform, "CloseDivinePattern", .28f, .015f, .72f, .105f, () => ritual.SetActive(false));
        var closeRect = (RectTransform)close.transform;
        closeRect.anchorMin = new Vector2(.28f, 0); closeRect.anchorMax = new Vector2(.72f, 0);
        closeRect.offsetMin = new Vector2(0, 8); closeRect.offsetMax = new Vector2(0, 64);
        close.GetComponentInChildren<Text>().text = GameText.Get("tower58.close");
        root.SetActive(false); ritual.SetActive(false);
    }
    void LateUpdate()
    {
        MissionRun run = owner == null ? null : owner.Run;
        bool visible = owner != null && owner.ArenaOpen && TowerChallengeRules.IsFloor20(run) && run.briefingAcknowledged && run.phase == MissionPhase.Active;
        root.SetActive(visible && !ritual.activeSelf);
        if (!visible) { ritual.SetActive(false); return; }
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + .15f;
        var boss = run.enemies.Find(e => e.id == run.encounter.bossId);
        heading.text = GameText.Get("tower58.hud", GameText.Arg("name", boss.name), GameText.Arg("phase", run.encounter.phase),
            GameText.Arg("hp", boss.hp), GameText.Arg("max", boss.maxHp));
        cause.text = TowerChallengeRules.ImmunityCause(run, boss.id);
        if (cause.text.Length == 0) cause.text = GameText.Get("tower58.vulnerable");
        cause.color = TowerChallengeRules.ImmunityCause(run, boss.id).Length > 0 ? new Color(1, .73f, .36f) : new Color(.5f, 1, .73f);
        points.text = GameText.Get("tower58.points", GameText.Arg("left", (int)TowerChallengeRules.Point(run, "immunity").progress),
            GameText.Arg("right", (int)TowerChallengeRules.Point(run, "ward").progress), GameText.Arg("divine", (int)TowerChallengeRules.Point(run, "divine").progress));
        second.GetComponentInChildren<Text>().text = TowerChallengeRules.DeploymentText(run, 1);
        third.GetComponentInChildren<Text>().text = TowerChallengeRules.DeploymentText(run, 2);
        second.interactable = !owner.IsReplayPlayback && TowerChallengeRules.CanDeploy(run, 1);
        third.interactable = !owner.IsReplayPlayback && TowerChallengeRules.CanDeploy(run, 2);
        blessing.interactable = !owner.IsReplayPlayback && TowerChallengeRules.BlessingAvailable(run);
        blessing.GetComponentInChildren<Text>().text = run.encounter.blessingRemaining > 0 ?
            GameText.Get("tower58.buff", GameText.Arg("seconds", (int)Math.Ceiling(run.encounter.blessingRemaining))) :
            GameText.Get(TowerChallengeRules.BlessingAvailable(run) ? "tower58.bless" : "tower58.blessWait");
        string sequence = "";
        for (int n = 0; n < run.encounter.blessingPattern.Count; n++)
            sequence += (n == 0 ? "" : " → ") + (n < run.encounter.patternIndex ? "✓" : (run.encounter.blessingPattern[n] + 1).ToString());
        patternText.text = GameText.Get("tower58.pattern", GameText.Arg("pattern", sequence));
        if (!TowerChallengeRules.BlessingAvailable(run)) ritual.SetActive(false);
    }
    GameObject Panel(string name, Transform parent, float x0, float y0, float x1, float y1)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(Image));
        go.layer = parent.gameObject.layer; go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, x0, y0, x1, y1);
        var canvas = go.GetComponent<Canvas>(); canvas.overrideSorting = true; canvas.sortingOrder = 340;
        go.GetComponent<Image>().color = new Color(.015f, .025f, .055f, .96f);
        AnimeUiPolish.AddVisibleFrame((RectTransform)go.transform, new Color(.3f, .77f, .95f));
        return go;
    }
    Text Label(Transform parent, string name, float x0, float y0, float x1, float y1, int size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text)); go.layer = root.layer; go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, x0, y0, x1, y1);
        var text = go.GetComponent<Text>(); text.font = font; text.fontSize = size; text.color = Color.white;
        text.resizeTextForBestFit = true; text.resizeTextMinSize = 14; text.resizeTextMaxSize = size;
        text.alignment = TextAnchor.MiddleLeft; text.raycastTarget = false; return text;
    }
    Button Button(Transform parent, string name, float x0, float y0, float x1, float y1, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button)); go.layer = root.layer; go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, x0, y0, x1, y1);
        var image = go.GetComponent<Image>(); image.color = new Color(.045f, .17f, .24f, 1);
        var button = go.GetComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
        Label(go.transform, "Caption", .035f, .04f, .965f, .96f, 18).alignment = TextAnchor.MiddleCenter;
        AnimeUiPolish.AddVisibleFrame((RectTransform)go.transform, new Color(.32f, .75f, .89f)); return button;
    }
    static void Stretch(RectTransform rect, float x0, float y0, float x1, float y1)
    { rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1); rect.offsetMin = rect.offsetMax = Vector2.zero; }
    void OnDestroy() { if (root != null) Destroy(root.transform.parent.gameObject); }
}

public sealed class BlessingGestureGrid : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    ExpeditionController owner; RectTransform rect; int lastNode = -1;
    public void Initialize(ExpeditionController controller, RectTransform grid) { owner = controller; rect = grid; }
    public void OnPointerDown(PointerEventData e) { lastNode = -1; Visit(e); }
    public void OnBeginDrag(PointerEventData e) { Visit(e); }
    public void OnDrag(PointerEventData e) { Visit(e); }
    public void OnEndDrag(PointerEventData e) { lastNode = -1; }
    void Visit(PointerEventData e)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out var point)) return;
        Vector2 normalized = new Vector2((point.x - rect.rect.xMin) / rect.rect.width, (point.y - rect.rect.yMin) / rect.rect.height);
        if (normalized.x < 0 || normalized.x >= 1 || normalized.y < 0 || normalized.y >= 1) return;
        int column = Mathf.FloorToInt(normalized.x * 3), row = 2 - Mathf.FloorToInt(normalized.y * 3);
        int node = row * 3 + column;
        if (node == lastNode) return;
        lastNode = node; owner.TraceBlessingNode(node);
    }
}
