using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class ItemCollectionCell : MonoBehaviour
{
    ItemIconGraphic icon;
    Image plate,accent;
    Text title,rank,location,state;
    Button button;
    string bound,lastWhere,lastLocale;
    bool selected,lastShowLocation,lastShowState;
    int lastFont;
    ItemCollectionRow row,rendered;
    public static ItemCollectionCell Create(Transform parent,RosterUiElements ui,bool compact,Action<ItemCollectionRow> pick)
    {
        var rect=RosterUiElements.Rect("PooledItem",parent);var cell=rect.gameObject.AddComponent<ItemCollectionCell>();
        cell.plate=ui.Plate(rect,new Color(.05f,.07f,.11f));cell.button=rect.gameObject.AddComponent<Button>();cell.button.targetGraphic=cell.plate;
        cell.button.colors=new ColorBlock{normalColor=Color.white,highlightedColor=new Color(.7f,.85f,1),pressedColor=new Color(.4f,.7f,.8f),selectedColor=Color.white,disabledColor=Color.gray,colorMultiplier=1,fadeDuration=.08f};
        cell.button.onClick.AddListener(()=>{if(cell.row!=null)pick(cell.row);});
        var mark=RosterUiElements.Rect("RankAccent",rect);mark.anchorMin=Vector2.zero;mark.anchorMax=new Vector2(1,0);
        mark.offsetMin=Vector2.zero;mark.offsetMax=new Vector2(0,3);cell.accent=ui.Plate(mark);cell.accent.raycastTarget=false;
        var image=RosterUiElements.Rect("ItemIcon",rect);image.anchorMin=compact?new Vector2(0,.1f):new Vector2(.12f,.52f);
        image.anchorMax=compact?new Vector2(.16f,.9f):new Vector2(.88f,.94f);image.offsetMin=image.offsetMax=Vector2.zero;
        // Explicit CanvasRenderer dependency on the Graphic; safe under RectMask2D/pooling.
        cell.icon=image.gameObject.AddComponent<ItemIconGraphic>();cell.icon.raycastTarget=false;
        cell.title=ui.Text("ItemName",rect,"",ui.FontSize,true);
        Area(cell.title,compact ? .18f : .06f,compact ? .44f : .27f,compact ? .68f : .94f,compact ? .94f : .52f);
        cell.rank=ui.Text("ItemRank",rect,"",ui.FontSize-2,true);Area(cell.rank,compact ? .70f : .06f,compact ? .55f : .15f,.94f,compact ? .92f : .25f);
        cell.location=ui.Text("ItemLocation",rect,"",ui.FontSize-3);Area(cell.location,compact ? .18f : .06f,.02f,.94f,compact ? .44f : .15f);
        cell.state=ui.Text("ItemState",rect,"",ui.FontSize-3);Area(cell.state,compact ? .70f : .55f,compact ? .1f : .83f,.94f,compact ? .55f : .98f);
        cell.state.alignment=TextAnchor.UpperRight;
        return cell;
    }
    static void Area(Text text,float x0,float y0,float x1,float y1)
    {text.rectTransform.anchorMin=new Vector2(x0,y0);text.rectTransform.anchorMax=new Vector2(x1,y1);text.rectTransform.offsetMin=text.rectTransform.offsetMax=Vector2.zero;}
    public void Bind(ItemCollectionRow value,bool isSelected,ItemCollectionPreferences p,RosterUiElements ui,string where)
    {
        row=value;
        if(rendered!=null&&rendered.id==value.id&&rendered.name==value.name&&rendered.rankLabel==value.rankLabel&&
            rendered.enhancement==value.enhancement&&rendered.quantity==value.quantity&&rendered.kind==value.kind&&
            rendered.family==value.family&&rendered.armorFamily==value.armorFamily&&rendered.type==value.type&&
            rendered.broken==value.broken&&rendered.missionLocked==value.missionLocked&&rendered.retained==value.retained&&rendered.bonded==value.bonded&&
            lastWhere==where&&lastLocale==GameText.Locale&&lastShowLocation==p.showLocation&&lastShowState==p.showState&&lastFont==ui.FontSize&&selected==isSelected)return;
        rendered=value;lastWhere=where;lastLocale=GameText.Locale;lastShowLocation=p.showLocation;lastShowState=p.showState;lastFont=ui.FontSize;
        if(bound!=value.id){bound=value.id;gameObject.name="ItemCell_"+bound;}selected=isSelected;
        plate.color=isSelected?new Color(.10f,.22f,.29f):new Color(.045f,.065f,.103f);
        Color color=value.rank<0?new Color(.56f,.70f,.73f):EquipmentAppearanceView.RankColor((EquipmentRank)value.rank);
        accent.color=color;icon.Configure(value,color);
        title.text=value.name;title.fontSize=ui.FontSize;
        rank.text=(value.rank<0?"":value.rankLabel)+(value.enhancement>0?" +"+value.enhancement:"")+
            (value.kind==ItemCollectionKind.Material||value.kind==ItemCollectionKind.Consumable?"  ×"+value.quantity:"");rank.color=color;rank.fontSize=ui.FontSize-2;
        location.text=p.showLocation?where:"";location.fontSize=ui.FontSize-3;
        state.text=!p.showState?"":GameText.Get("items92."+(value.broken?"broken":value.missionLocked?"mission":value.retained?"escrow":value.bonded?"personal":"blank"));
        state.color=value.broken||value.retained?new Color(1,.72f,.55f):new Color(.72f,.83f,.90f);state.fontSize=ui.FontSize-3;
    }
}
