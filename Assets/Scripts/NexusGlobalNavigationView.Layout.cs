using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusGlobalNavigationView
{
    RectTransform parking;
    readonly List<int> shown=new List<int>(8);
    readonly float[] destinationWidths=new float[8];
    public void Layout()
    {
        if(!initialized)return;
        if(observedTouch!=GameInput.TouchMode)LoadPreferences();
        observedSize=safe.rect.size;observedScale=canvas.scaleFactor;observedFont=PlayerAccessibility.FontPercent;
        observedTouchPercent=PlayerAccessibility.TouchButtonPercent;ui=new RosterUiElements(owner.gemsText.font,canvas);
        if(parking==null){parking=RosterUiElements.Rect("UnpinnedDestinations",safe);parking.gameObject.SetActive(false);}
        float width=Mathf.Max(1,safe.rect.width-24),target=ui.Target;
        RefreshDestinations();LayoutStatus(width,target);
        // Status must reflow while a modal is open; only dock reparenting waits.
        if(ModalVisible){NexusPageRegion.SetInsets(HeaderHeight+24,DockHeight+28);return;}
        float cap=(prefs.expanded?1360:1080)*Mathf.Max(1,ui.FontSize/21f);
        float available=Mathf.Min(width,cap)-24;
        for(int i=0;i<8;i++){captions[i].fontSize=ui.FontSize;destinationWidths[i]=Mathf.Max(target,captions[i].preferredWidth+60);}
        var moreLabel=more.GetComponentInChildren<Text>();moreLabel.fontSize=ui.FontSize;
        moreLabel.text=T("moreCurrent",GameText.Arg("page",GameText.Get(Keys[(int)page])));
        float moreWidth=Mathf.Max(target,moreLabel.preferredWidth+60);
        int required=TutorialNavigationRules.Pending(GameSaveService.Current)?(int)TutorialNavigationRules.RecommendedPage(GameSaveService.Current):-1;
        NexusNavigationLayoutRules.Select(prefs.shortcuts,destinationWidths,available,moreWidth,prefs.expanded?8:GameInput.TouchMode?4:5,required,shown);
        VisibleShortcuts=shown.Count;
        for(int i=0;i<8;i++)
        {
            var parent=shown.Contains(i)?dock:parking;
            if(destinations[i].transform.parent!=parent)destinations[i].transform.SetParent(parent,false);
        }
        for(int i=0;i<shown.Count;i++)destinations[shown[i]].transform.SetSiblingIndex(i);
        more.transform.SetAsLastSibling();SetPage(page);
        var desired=new float[shown.Count+1];
        for(int i=0;i<shown.Count;i++)desired[i]=destinationWidths[shown[i]];
        desired[shown.Count]=Mathf.Max(target,moreLabel.preferredWidth+60);
        var fitted=NexusNavigationLayoutRules.Fit(desired,available,target);
        float dockWidth=24+8*shown.Count;DockHeight=target+16;
        for(int i=0;i<fitted.Length;i++)
        {
            var button=i==shown.Count?more:destinations[shown[i]];
            float h=Mathf.Max(target,Height(button.GetComponentInChildren<Text>(),fitted[i]-56)+16);
            RosterUiElements.Size(button.transform,h,fitted[i],0);
            DockHeight=Mathf.Max(DockHeight,h+16);dockWidth+=fitted[i];
        }
        var group=dock.GetComponent<HorizontalLayoutGroup>();
        group.spacing=8;group.padding=new RectOffset(12,12,8,8);group.childAlignment=TextAnchor.MiddleCenter;
        group.childForceExpandWidth=false;group.childForceExpandHeight=false;
        dock.anchorMin=dock.anchorMax=new Vector2(.5f,0);
        dock.offsetMin=new Vector2(-dockWidth/2,12);dock.offsetMax=new Vector2(dockWidth/2,DockHeight+12);
        NexusPageRegion.SetInsets(HeaderHeight+24,DockHeight+28);
        navigation.BaseHud?.UseSharedChrome(HeaderHeight+24,DockHeight+28);
    }
    void LayoutStatus(float width,float target)
    {
        float[] desired=new float[4];var buttons=new[]{gold,gems,help,settings};
        for(int i=0;i<buttons.Length;i++)
        {
            var label=buttons[i].GetComponentInChildren<Text>();label.fontSize=ui.FontSize;
            desired[i]=Mathf.Max(target,label.preferredWidth+(i<2?60:28));
        }
        identity.fontSize=ui.FontSize;identity.gameObject.SetActive(prefs.identity);
        float total=desired[0]+desired[1]+desired[2]+desired[3]+40;
        bool twoRows=width-total<ui.FontSize*9;
        float nameWidth=twoRows?width-desired[2]-desired[3]-40:width-total-24;
        float nameHeight=prefs.identity?Mathf.Max(ui.FontSize*1.5f,Height(identity,Mathf.Max(1,nameWidth))):0;
        float topHeight=Mathf.Max(target,nameHeight);
        for(int i=twoRows?2:0;i<4;i++)topHeight=Mathf.Max(topHeight,Height(buttons[i].GetComponentInChildren<Text>(),desired[i]-(i<2?56:24))+16);
        HeaderHeight=topHeight+16;
        var rowWidths=NexusNavigationLayoutRules.Fit(twoRows?new[]{desired[2],desired[3]}:desired,width-24-nameWidth,target);
        Box(identityBox,12,8,Mathf.Max(1,nameWidth),topHeight);RosterUiElements.Stretch(identity.rectTransform);
        if(wallet.parent!=header)wallet.SetParent(header,false);
        wallet.GetComponent<HorizontalLayoutGroup>().enabled=false;
        if(twoRows)
        {
            float x=width-rowWidths[0]-rowWidths[1]-20;
            Box((RectTransform)help.transform,x,8,rowWidths[0],topHeight);
            Box((RectTransform)settings.transform,x+rowWidths[0]+8,8,rowWidths[1],topHeight);
            var resourceWidths=NexusNavigationLayoutRules.Fit(new[]{desired[0],desired[1]},width-24,target);
            float h=target;
            for(int i=0;i<2;i++)h=Mathf.Max(h,Height(buttons[i].GetComponentInChildren<Text>(),resourceWidths[i]-56)+16);
            Box(wallet,12,topHeight+16,resourceWidths[0]+resourceWidths[1]+8,h);
            Box((RectTransform)gold.transform,0,0,resourceWidths[0],h);
            Box((RectTransform)gems.transform,resourceWidths[0]+8,0,resourceWidths[1],h);
            HeaderHeight+=h+8;
        }
        else
        {
            float x=width-rowWidths[0]-rowWidths[1]-rowWidths[2]-rowWidths[3]-36;
            Box(wallet,x,8,rowWidths[0]+rowWidths[1]+8,topHeight);
            Box((RectTransform)gold.transform,0,0,rowWidths[0],topHeight);
            Box((RectTransform)gems.transform,rowWidths[0]+8,0,rowWidths[1],topHeight);
            Box((RectTransform)help.transform,x+rowWidths[0]+rowWidths[1]+16,8,rowWidths[2],topHeight);
            Box((RectTransform)settings.transform,width-rowWidths[3]-12,8,rowWidths[3],topHeight);
        }
        header.anchorMin=new Vector2(0,1);header.anchorMax=Vector2.one;
        header.offsetMin=new Vector2(12,-HeaderHeight-12);header.offsetMax=new Vector2(-12,-12);
        foreach(var button in buttons)button.GetComponent<NexusNavigationButtonContent>().Apply();
    }
    static void Box(RectTransform rect,float x,float y,float width,float height)
    {
        rect.anchorMin=rect.anchorMax=new Vector2(0,1);
        rect.offsetMin=new Vector2(x,-y-height);rect.offsetMax=new Vector2(x+width,-y);
    }
    static float Height(Text text,float width)=>text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width),10000)))/text.pixelsPerUnit;
}
