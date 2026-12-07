using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Shared, single-use presentation modal. Opening never executes the command.
public sealed class TowerChoicePopup : MonoBehaviour
{
    GameObject modal; Canvas canvas; RosterUiElements ui; Button cancel;
    bool consumed; float opened;
    static int openCount; bool registered;
    public bool ResponsiveTargets { get; set; }
    readonly System.Collections.Generic.List<Button> viewportButtons=new System.Collections.Generic.List<Button>();
    float observedScale;int observedFont;
    public static bool BlocksInput => openCount > 0 || TowerModalInputShield.BlocksInput || TowerEncounterHud.PatternVisible || HeroPreviewPanel.Instance!=null && HeroPreviewPanel.Instance.Visible;
    public bool Visible => modal != null && modal.activeInHierarchy;
    public Transform Content { get; private set; }
    public void Initialize(Canvas owner, Font font) { canvas = owner; ui = new RosterUiElements(font, owner); }
    public void Open(string title)
    {
        Close(); consumed = false; opened = Time.unscaledTime;
        modal = SummonUiElements.Modal("TowerChoicePopup", canvas); modal.AddComponent<SummonUiScope>();
        registered = true; openCount++;
        var safe = RosterUiElements.Rect("SafeArea", modal.transform); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        var plate = ui.Stack("Dialog", safe, false, 20); plate.gameObject.AddComponent<Image>().color = new Color(.025f,.04f,.07f,1);
        RosterUiElements.Stretch(plate, 20); plate.anchorMin = new Vector2(.12f,.08f); plate.anchorMax = new Vector2(.88f,.92f);
        ui.Text("Heading", plate, title, ui.FontSize + 5, true);
        ui.Scroll("Choices", plate, out var content); Content = content;
        cancel = ui.Button("Cancel", plate, TowerMissionView.T("cancel"), Close);
        viewportButtons.Add(cancel);
        UiPopupLayer.Show(modal);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cancel.gameObject);
    }
    public void Message(string value) { var text = ui.Text("Explanation", Content, value); text.verticalOverflow = VerticalWrapMode.Overflow; }
    public InputField Input(string id,string placeholder) => ui.Input(id,Content,placeholder,_=>{});
    public void Choice(string id, string caption, Action action, bool enabled = true)
    {
        var button=ui.Button(id, Content, caption, () =>
        {
            if (consumed || !Visible || Time.unscaledTime <= opened) return;
            consumed = true; Close(); action?.Invoke();
        });button.interactable=enabled;viewportButtons.Add(button);
    }
    public void Confirm(string title, string detail, string actionName, Func<string> validate, Action command, Action<string> rejected)
    {
        Open(title); Message(detail);
        Choice("Confirm", actionName, () =>
        {
            string reason = validate?.Invoke();
            if (!string.IsNullOrEmpty(reason)) { rejected?.Invoke(reason); return; }
            GameEventBus.Publish(new UiConfirm("tower.entry")); command?.Invoke();
        });
    }
    public void Close() { if (registered) { registered = false; openCount = Mathf.Max(0,openCount-1); } if (modal != null) { modal.SetActive(false); Destroy(modal); modal = null; } Content = null; viewportButtons.Clear();observedScale=0; }
    void LateUpdate(){if(ResponsiveTargets&&Visible&&(observedScale!=canvas.scaleFactor||observedFont!=PlayerAccessibility.FontPercent))ReflowForViewport();}
    public void ReflowForViewport()
    {
        if(!ResponsiveTargets||!Visible)return;
        observedScale=canvas.scaleFactor;observedFont=PlayerAccessibility.FontPercent;
        float density=Screen.dpi>0?Screen.dpi/160f:1;
        float target=Mathf.Max(50,48*density/Mathf.Max(.1f,observedScale))*Mathf.Max(1,PlayerAccessibility.TouchButtonPercent/100f);
        foreach(var button in viewportButtons)
        {
            if(button==null)continue;
            var label=button.GetComponentInChildren<Text>();label.fontSize=Mathf.RoundToInt(21*observedFont/100f);
            var size=button.GetComponent<LayoutElement>();size.minHeight=target;size.preferredHeight=Mathf.Max(target,label.preferredHeight+18);
        }
    }
    void OnDisable() => Close();
    void OnDestroy() => Close();
}
