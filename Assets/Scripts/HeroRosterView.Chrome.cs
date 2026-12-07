using UnityEngine;
using UnityEngine.UI;

public sealed partial class HeroRosterView
{
    RectTransform toolbar,quickViews,body,headingRow,tagArea;
    Button summaryToggle,previousTags,nextTags;
    void BuildChrome(RectTransform safe)
    {
        layout=ui.Stack("HeroCollectionLayout",safe,false,18);
        layout.anchorMin=new Vector2(.025f,.055f);layout.anchorMax=new Vector2(.975f,.815f);
        layout.offsetMin=layout.offsetMax=Vector2.zero;
        NexusPageRegion.Bind(layout);
        layout.GetComponent<VerticalLayoutGroup>().spacing=8;
        ui.Plate(layout,new Color(.024f,.035f,.058f,.97f));
        var heading=ui.Stack("CollectionHeading",layout,true);ui.RowSize(heading);
        headingRow=heading;
        heading.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        count=ui.Text("CollectionCount",heading,"",ui.FontSize+3,true);RosterUiElements.Size(count.transform,-1,0,1);
        count.alignment=TextAnchor.MiddleLeft;
        summaryToggle=ui.Button("ToggleRosterSummary",heading,T("hideSummary"),ToggleSummary,180);
        // Paging remains accessible to touch and keyboard without occupying a collection row.
        var up=LocalButton("RosterScrollUp",heading,"pageUp",()=>MovePage(-1),ui.Target);
        var down=LocalButton("RosterScrollDown",heading,"pageDown",()=>MovePage(1),ui.Target);
        up.GetComponent<Image>().color=down.GetComponent<Image>().color=new Color(.075f,.10f,.15f);
        toolbar=ui.Stack("Tools",layout,true);ui.RowSize(toolbar);
        toolbar.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        search=ui.Input("Search",toolbar,T("search"),value=>{if(applying)return;preferences.filter.search=value;ChangeQuery();});
        LocalButton("RosterFilters",toolbar,"filters",OpenFilters,150);
        sortButton=ui.Button("RosterOrder",toolbar,T("sort"),OpenOrder,180);
        LocalButton("RosterViewOptions",toolbar,"view",OpenVisualization,180);
        quickViews=ui.Stack("QuickViews",layout,true);ui.RowSize(quickViews);
        quickViews.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        for(int i=0;i<4;i++)
        {
            int value=i;var tab=ui.Button("RosterScope"+i,quickViews,T("scope."+(RosterScope)i),()=>{preferences.filter.scope=(RosterScope)value;ChangeQuery();},165);scopes.Add(tab);
            var indicator=RosterUiElements.Rect("ActiveTab",tab.transform);indicator.anchorMin=Vector2.zero;indicator.anchorMax=new Vector2(1,0);
            indicator.offsetMin=new Vector2(10,0);indicator.offsetMax=new Vector2(-10,3);ui.Plate(indicator,ui.Accent).raycastTarget=false;
        }
        var quickSpacer=RosterUiElements.Rect("QuickSpacer",quickViews);RosterUiElements.Size(quickSpacer,-1,0,1);
        LocalButton("ClearRosterFilters",quickViews,"clear",()=>{preferences.filter.Clear();ChangeQuery();},180);
        tagsRow=ui.Stack("FilterTags",layout,true);ui.RowSize(tagsRow);
        tagsRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        previousTags=ui.Button("PreviousFilterTags",tagsRow,"‹",()=>MoveTags(-1),ui.Target);
        tagArea=RosterUiElements.Rect("TagViewport",tagsRow);RosterUiElements.Size(tagArea,ui.Target,0,1);
        tagArea.gameObject.AddComponent<RectMask2D>();
        tagsScroll=tagArea.gameObject.AddComponent<ScrollRect>();tagsScroll.horizontal=true;tagsScroll.vertical=false;
        tagsScroll.viewport=tagArea;tagsScroll.movementType=ScrollRect.MovementType.Clamped;
        tokensRoot=ui.Stack("TagContent",tagArea,true);tokensRoot.anchorMin=Vector2.zero;tokensRoot.anchorMax=new Vector2(0,1);
        tokensRoot.pivot=new Vector2(0,.5f);tokensRoot.offsetMin=tokensRoot.offsetMax=Vector2.zero;
        tokensRoot.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        tokensRoot.gameObject.AddComponent<ContentSizeFitter>().horizontalFit=ContentSizeFitter.FitMode.PreferredSize;tagsScroll.content=tokensRoot;
        nextTags=ui.Button("NextFilterTags",tagsRow,"›",()=>MoveTags(1),ui.Target);
        body=ui.Stack("CollectionBody",layout,true);RosterUiElements.Size(body,-1,0,1).flexibleHeight=1;
        var bodyGroup=body.GetComponent<HorizontalLayoutGroup>();bodyGroup.childForceExpandWidth=false;bodyGroup.spacing=18;
        collection=ui.Stack("Collection",body);RosterUiElements.Size(collection,-1,0,1).flexibleHeight=1;
        scroll=ui.Scroll("HeroRows",collection,out content,false);
        scroll.GetComponent<LayoutElement>().minWidth=0;
        scroll.onValueChanged.AddListener(_=>{if(!refreshGeometry)Reconcile();});
        empty=ui.Text("EmptyCollection",collection,"");empty.gameObject.SetActive(false);
        summary=ui.Stack("SelectedHeroPanel",body,false,14);RosterUiElements.Size(summary,-1,330).flexibleHeight=1;
        ui.Plate(summary,new Color(.044f,.057f,.083f,.96f));
        var summaryScroll=ui.Scroll("SelectedHeroScroll",summary,out summaryRows);
        summaryScroll.GetComponent<LayoutElement>().minWidth=0;
        summaryRows.GetComponent<VerticalLayoutGroup>().spacing=8;
        message=ui.Text("RosterMessage",layout,"",ui.FontSize-2);message.color=new Color(.62f,.71f,.81f);
        RosterUiElements.Size(message.transform,Mathf.Max(28,ui.FontSize*1.4f));
    }
    void ToggleSummary()
    {
        if(HeroRosterLayout.UseDrawer(layout.rect.width,ui.FontSize,GameInput.TouchMode))
        {if(selected!=null)OpenDrawer();else SetMessage(T("selectHint"));return;}
        preferences.collapseSummary=!preferences.collapseSummary;saveAt=Time.unscaledTime+1;
        RebuildLayoutNow();
    }
    void UpdateChrome()
    {
        if(summaryToggle==null)return;
        summaryToggle.GetComponentInChildren<Text>().text=T(drawer ? "showSummary" : "hideSummary");
        RosterUiElements.Size(summary,-1,HeroRosterLayout.SummaryWidth(layout.rect.width)).flexibleHeight=1;
        // Text-aware button widths respect localization and accessibility, not uniform giant cells.
        foreach(var row in new[]{toolbar,quickViews})
            foreach(var button in row.GetComponentsInChildren<Button>())
            {
                var text=button.GetComponentInChildren<Text>();
                float width=Mathf.Max(ui.Target,text.preferredWidth+32);
                RosterUiElements.Size(button.transform,ui.Target,width);
            }
        bool overflow=tokensRoot!=null && tokensRoot.rect.width>tagsRow.rect.width+1;
        previousTags.gameObject.SetActive(overflow);nextTags.gameObject.SetActive(overflow);
        if(tagsRow.gameObject.activeSelf)RosterUiElements.Size(tagArea,Mathf.Max(ui.Target,LayoutUtility.GetPreferredHeight(tokensRoot)),0,1);
        var inputSize=search.GetComponent<LayoutElement>();inputSize.minHeight=inputSize.preferredHeight=Mathf.Max(ui.Target,ui.FontSize*1.5f+24);
    }
    void UpdateInputSizing()
    {
        var canvas=GetComponentInParent<Canvas>();
        if(lastTouch==GameInput.TouchMode && Mathf.Abs(lastCanvasScale-canvas.scaleFactor)<.001f)return;
        lastTouch=GameInput.TouchMode;lastCanvasScale=canvas.scaleFactor;ui=new RosterUiElements(ui.Font,canvas);
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var element=button.GetComponent<LayoutElement>();if(element!=null)element.minHeight=element.preferredHeight=ui.Target;}
        foreach(var row in new[]{headingRow,toolbar,quickViews,tagsRow})ui.RowSize(row);
        foreach(var scroller in GetComponentsInChildren<ScrollRect>(true))
        {
            if(scroller.verticalScrollbar==null)continue;
            float gutter=GameInput.TouchMode ? ui.Target : 22;
            scroller.viewport.offsetMax=new Vector2(-gutter,scroller.viewport.offsetMax.y);
            ((RectTransform)scroller.verticalScrollbar.transform).offsetMin=new Vector2(-gutter,0);
        }
        refreshGeometry=true;
    }
}
