using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatHudView
{
    RectTransform quickInspection;Text quickName,quickState,quickWarning;Button quickDetails,quickClose;
    string inspectedId;
    static string OrderLabel(SquadOrder order)=>T("order."+order);
    void DecorateOrders()
    {
        for(int i=0;i<8;i++)AddOrderGraphic(orderButtons[i],i);
        if(touch)for(int i=0;i<4;i++)AddOrderGraphic(quickButtons[i],preferences.shortcuts[i]);
    }
    void AddOrderGraphic(Button button,int order)
    {
        var icon=RosterUiElements.Rect("OrderIcon",button.transform);var graphic=icon.gameObject.AddComponent<CombatOrderIcon>();graphic.raycastTarget=false;graphic.color=Accent;graphic.Bind(order,false);
        var marker=Plate("CurrentMarker",button.transform);marker.GetComponent<Image>().color=Accent;marker.GetComponent<Image>().raycastTarget=false;
        marker.gameObject.SetActive(false);
    }
    void StyleOrder(Button button,int order,bool unavailable,bool current)
    {
        button.transform.Find("OrderIcon").GetComponent<CombatOrderIcon>().Bind(order,unavailable);
        button.transform.Find("OrderIcon").GetComponent<CombatOrderIcon>().color=unavailable?new Color(.64f,.68f,.72f):Accent;
        button.transform.Find("CurrentMarker").gameObject.SetActive(current);
        button.GetComponentInChildren<Text>().color=unavailable?new Color(.69f,.73f,.77f):new Color(.94f,.96f,.98f);
    }
    void LayoutOrderGraphics(Button button,float scale)
    {
        var rect=button.transform as RectTransform;float iconSize=22*scale;
        Place(rect.Find("OrderIcon") as RectTransform,10,(rect.rect.height-iconSize)/2,iconSize,iconSize);
        Place(rect.Find("CurrentMarker") as RectTransform,0,0,3,rect.rect.height);
        Place(button.GetComponentInChildren<Text>(),iconSize+18,3,rect.rect.width-iconSize-24,rect.rect.height-6);
    }
    public void SetTacticalVisible(bool visible)
    {
        if(commands.gameObject.activeSelf!=visible){commands.gameObject.SetActive(visible);actions.gameObject.SetActive(visible);targetPlate.gameObject.SetActive(visible);objectivePlate.gameObject.SetActive(visible);modePlate.gameObject.SetActive(visible);critical.gameObject.SetActive(visible);
            CloseQuickPanels();if(!visible&&touch)GameInput.Touch.Reset();}
    }
    void BuildQuickInspection()
    {
        quickInspection=Plate("QuickParticipant",root);quickName=Caption("Name",quickInspection,22);quickName.fontStyle=FontStyle.Bold;
        quickState=Caption("Condition",quickInspection,18);quickWarning=Caption("ModalWarning",quickInspection,15);
        quickDetails=Control("Details",quickInspection,T("combatDetails"),()=>inspect(inspectedId));
        quickClose=Control("Close",quickInspection,T("close"),()=>CloseQuickPanels());quickInspection.gameObject.SetActive(false);
    }
    void ShowQuickParticipant(string id){inspectedId=id;quickInspection.gameObject.SetActive(true);palette.gameObject.SetActive(false);formations.gameObject.SetActive(false);RefreshQuickInspection();Layout();}
    void RefreshQuickInspection()
    {
        if(!quickInspection.gameObject.activeSelf)return;var unit=run?.heroes.Find(u=>u.id==inspectedId);
        if(unit==null){quickInspection.gameObject.SetActive(false);return;}
        Set(quickName,unit.name);Set(quickState,"HP "+unit.hp+" / "+unit.maxHp+"\nMP "+Mathf.FloorToInt(unit.mana)+" / "+Mathf.FloorToInt(unit.maxMana)+" · "+T("energy")+" "+Mathf.FloorToInt(unit.energy)+
            (CombatHudState.Condition(unit)==null?"":"\n"+T(CombatHudState.Condition(unit))+(unit.nearDeath?" · "+Mathf.CeilToInt(unit.bleedOutTime)+"s":"")));
        Set(quickWarning,T("quickReadOnly"));Set(quickDetails.GetComponentInChildren<Text>(),T("combatDetails"));Set(quickClose.GetComponentInChildren<Text>(),T("close"));
    }
    void LayoutQuickInspection(float w,float h,float scale,float top,float left)
    {
        float density=Screen.dpi>0?Mathf.Max(1,Screen.dpi/160f):1;
        float target=Mathf.Max(48*scale,48*density/root.GetComponentInParent<Canvas>().rootCanvas.scaleFactor);
        float width=Mathf.Min(390*scale,w*.44f),height=245*scale+Mathf.Max(0,target-48*scale);
        Place(quickInspection,Mathf.Min(left+24,w-width-12),Mathf.Min(top+24,h-height-12),width,height);
        Place(quickName,14,10,width-28,32*scale);Place(quickState,14,45*scale,width-28,85*scale);
        Place(quickWarning,14,134*scale,width-28,42*scale);
        Place(quickDetails,14,height-target-10*scale,(width-34)/2,target);Place(quickClose,20+(width-34)/2,height-target-10*scale,(width-34)/2,target);
        quickInspection.SetAsLastSibling();
    }
}
