using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// A pointer owns its hold; disabled actions cannot queue commands through touch.
public sealed class CombatHudHoldAction : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    Button button;GameAction action;int pointer=int.MinValue;
    public void Initialize(Button value,GameAction command){button=value;action=command;}
    public void OnPointerDown(PointerEventData e)
    {if(pointer!=int.MinValue||button==null||!button.IsInteractable()||TowerChoicePopup.BlocksInput||NexusCompanionUI.BlocksWorldInput)return;
        pointer=e.pointerId;GameInput.Touch.ButtonDown(action);}
    public void OnPointerUp(PointerEventData e){if(e.pointerId!=pointer)return;Release();}
    void Release(){pointer=int.MinValue;GameInput.Touch.ButtonUp(action);}
    void OnDisable(){Release();}
    void OnApplicationFocus(bool focus){if(!focus)Release();}
}
