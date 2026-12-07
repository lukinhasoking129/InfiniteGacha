using System;
using UnityEngine;
using UnityEngine.UI;

/// A floor is a decision, not an oversized text button. Ten instances are reused.
public sealed class TowerFloorCardView : MonoBehaviour,ILayoutElement
{
    RosterUiElements ui; Image plate, marker; Text number, state, kind, selectedLabel;
    RectTransform content; Button button; int floor; bool? compact;
    float measured;
    public void Initialize(RosterUiElements theme, Action<int> select)
    {
        ui=theme; plate=gameObject.AddComponent<Image>();button=gameObject.AddComponent<Button>();button.targetGraphic=plate;
        button.onClick.AddListener(()=>{GameEventBus.Publish(new UiClick());select(floor);});
        content=ui.Stack("CardContent",transform,false,16);RosterUiElements.Stretch(content);
        number=ui.Text("FloorNumeral",content,"",ui.FontSize+17,true);
        state=ui.Text("FloorState",content,"",ui.FontSize-1,true);
        kind=ui.Text("FloorKind",content,"",ui.FontSize-3);
        selectedLabel=ui.Text("Selection",content,"",ui.FontSize-3,true);selectedLabel.color=ui.Accent;
        var edge=RosterUiElements.Rect("SelectionEdge",transform);edge.anchorMin=Vector2.zero;edge.anchorMax=new Vector2(0,1);edge.offsetMin=Vector2.zero;edge.offsetMax=new Vector2(3,0);
        marker=edge.gameObject.AddComponent<Image>();marker.raycastTarget=false;
        RosterUiElements.Size(transform,190);
    }
    public void Bind(GameSaveData save,int value,bool selected,bool list)
    {
        floor=value;bool special=TowerRules.IsSpecialMissionFloor(save,value);
        number.text=list?TowerMissionView.T("floor",GameText.Arg("floor",value)):value.ToString("00");
        state.text=TowerMissionView.T(TowerPresentationProjection.Visibility(save,value).ToString());
        if(list)state.text+=" · "+TowerMissionView.T(special?"special":"regularFloor")+(selected?" · "+TowerMissionView.T("selected"):"");
        kind.text=TowerMissionView.T(special?"special":"regularFloor");
        kind.color=special?new Color(.96f,.78f,.44f):new Color(.65f,.73f,.82f);
        selectedLabel.text=selected?TowerMissionView.T("selected"):"";selectedLabel.gameObject.SetActive(selected&&!list);
        kind.gameObject.SetActive(!list);
        marker.color=selected?ui.Accent:special?new Color(.68f,.47f,.24f):new Color(.17f,.23f,.31f);
        plate.color=selected?new Color(.075f,.18f,.23f):new Color(.027f,.044f,.07f);
        if(compact==list)return;compact=list;
        number.fontSize=list?ui.FontSize+3:ui.FontSize+17;
        RosterUiElements.Size(transform,list?Mathf.Max(ui.Target,ui.FontSize*4+32):ui.FontSize*8+64);
    }
    public void CalculateLayoutInputHorizontal(){}
    public void CalculateLayoutInputVertical(){measured=ui==null?190:Mathf.Max(compact==true?ui.Target:ui.FontSize*8+64,LayoutUtility.GetPreferredHeight(content)+12);}
    public float minWidth=>0;public float preferredWidth=>-1;public float flexibleWidth=>1;
    public float minHeight=>measured;public float preferredHeight=>measured;public float flexibleHeight=>0;public int layoutPriority=>3;
}
