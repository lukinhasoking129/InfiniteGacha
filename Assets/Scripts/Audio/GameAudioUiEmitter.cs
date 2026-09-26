using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Installed once when themed buttons are created; no polling hierarchy or hover dependency.
public sealed class GameAudioUiEmitter : MonoBehaviour, IPointerClickHandler, ISubmitHandler
{
    Button button;
    void Awake() { button = GetComponent<Button>(); }
    void Click()
    {
        if (button == null || !button.isActiveAndEnabled) return;
        // Existing builders own UiClick facts. Request presentation only; shared cue cooldown
        // prevents a builder and this fallback from playing two sounds for the same gesture.
        if (button.interactable) GameEventBus.Publish(new AudioCueRequested(GameAudioMappings.UiCue(gameObject.name)));
        else GameEventBus.Publish(new AudioCueRequested("ui.deny"));
    }
    public void OnPointerClick(PointerEventData data) { if (data.button == PointerEventData.InputButton.Left) Click(); }
    public void OnSubmit(BaseEventData data) { Click(); }
}
