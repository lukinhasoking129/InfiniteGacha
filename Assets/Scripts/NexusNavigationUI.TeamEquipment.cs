using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class NexusNavigationUI
{
    RosterUiElements gearUi; InputField gearSearch; int gearFamily;
    readonly List<EquipmentInstance> gearItems = new List<EquipmentInstance>();
    readonly List<TeamEquipmentRow> gearRows = new List<TeamEquipmentRow>();
    float gearRowHeight; GameObject gearFamilyModal; string gearLocale;
    void EnsureModernEquipmentStyle()
    {
        if(gearUi==null || gearUi.FontSize==Mathf.RoundToInt(21*Mathf.Clamp(GameSaveService.Current.accessibilityFontPercent,80,150)/100f) && gearLocale==GameText.Locale)return;
        var parent=equipmentSelectionPanel.transform.parent;
        HideEquipmentSelection(); equipmentSelectionPanel.SetActive(false); Destroy(equipmentSelectionPanel);
        gearRows.Clear(); gearRowHeight=0; BuildModernEquipmentPicker(parent);
    }
    bool BuildModernEquipmentPicker(Transform parent)
    {
        gearUi = new RosterUiElements(font,parent.GetComponent<Canvas>());
        gearLocale=GameText.Locale;
        var root=RosterUiElements.Rect("EquipmentSelection",parent); RosterUiElements.Stretch(root); root.gameObject.AddComponent<SummonUiScope>();
        gearUi.Plate(root,new Color(.008f,.016f,.032f,.99f)); equipmentSelectionPanel=root.gameObject;
        var safe=RosterUiElements.Rect("GearSafeArea",root); RosterUiElements.Stretch(safe,24); safe.gameObject.AddComponent<SafeAreaInset>();
        var content=gearUi.Stack("GearLayout",safe,false,16); RosterUiElements.Stretch(content);
        var header=gearUi.Stack("GearHeader",content,true); gearUi.RowSize(header); header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        equipmentSelectionTitle=gearUi.Text("Title",header,"",gearUi.FontSize+5,true); RosterUiElements.Size(equipmentSelectionTitle.transform,-1,0,1);
        gearUi.Button("Close",header,TeamPreparationView.T("cancel"),HideEquipmentSelection,190);
        equipmentCurrent=gearUi.Text("Current",content,"",gearUi.FontSize,true);
        gearUi.Text("Guide",content,TeamPreparationView.T("gearHint"),gearUi.FontSize-3);
        var tools=gearUi.Stack("GearTools",content,true);gearUi.RowSize(tools);
        gearSearch=gearUi.Input("GearSearch",tools,TeamPreparationView.T("gearSearch"),_=>RefreshModernEquipmentPicker());
        gearUi.Button("GearFamilies",tools,TeamPreparationView.T("family"),OpenGearFamilies,200);
        equipmentSelectionScroll=gearUi.Scroll("EquipmentRows",content,out equipmentSelectionRows,false);
        equipmentSelectionScroll.onValueChanged.AddListener(_=>ReconcileGearRows());
        var commands=gearUi.Stack("GearCommands",content,true);gearUi.RowSize(commands);
        unequipSelectionButton=gearUi.Button("Unequip",commands,TeamPreparationView.T("unequip"),UnequipSelectedSlot);
        gearUi.Button("Keep",commands,TeamPreparationView.T("cancel"),HideEquipmentSelection);
        equipmentSelectionMessage=gearUi.Text("Message",content,"",gearUi.FontSize-3);
        BuildEquipmentConfirmation(root); root.gameObject.SetActive(false); return true;
    }
    void RefreshModernEquipmentPicker()
    {
        var s=GameSaveService.Current; var hero=ui.inventory.FindByInstanceId(equipmentSelectionHeroId);
        if (hero==null || !CanSelectEquipment(hero.instanceId)) {HideEquipmentSelection();return;}
        gearItems.Clear(); string search=HeroRosterQuery.Fold(gearSearch.text);
        foreach(var item in EquipmentGachaRules.AvailableFor(s,hero,equipmentSelectionSlot))
            if(EquipmentInventoryFilter.Matches(item,equipmentSelectionSlot==EquipmentSlot.Armor?2:1,gearFamily) && HeroRosterQuery.Fold(item.displayName).Contains(search))gearItems.Add(item);
        equipmentSelectionTitle.text=TeamPreparationView.T("gearTitle",GameText.Arg("slot",TeamPreparationView.T("slot."+equipmentSelectionSlot)),GameText.Arg("hero",hero.displayName));
        var current=EquipmentGachaRules.Find(s,TeamPreparationProjection.EquipmentId(hero,equipmentSelectionSlot));
        equipmentCurrent.text=TeamPreparationView.T("currentGear",GameText.Arg("item",current==null?TeamPreparationView.T("emptySlot"):current.displayName+" · "+current.RankLabel));
        unequipSelectionButton.interactable=current!=null && !GameSaveService.WriteProtected;
        equipmentSelectionMessage.text=gearItems.Count==0?TeamPreparationView.T("noGear"):TeamPreparationView.T("gearCount",GameText.Arg("count",gearItems.Count));
        Canvas.ForceUpdateCanvases(); gearRowHeight=Mathf.Max(155,gearUi.FontSize*5+60,gearUi.Target+28);
        equipmentSelectionRows.sizeDelta=new Vector2(0,gearItems.Count*(gearRowHeight+10)+8); ReconcileGearRows();
    }
    void ReconcileGearRows()
    {
        if(gearRowHeight<=0 || equipmentSelectionRows==null)return;
        int first=Mathf.Max(0,(int)(equipmentSelectionRows.anchoredPosition.y/(gearRowHeight+10))-1),n=0;
        int end=Mathf.Min(gearItems.Count,first+Mathf.CeilToInt(equipmentSelectionScroll.viewport.rect.height/(gearRowHeight+10))+3);
        var hero=ui.inventory.FindByInstanceId(equipmentSelectionHeroId); if(hero==null)return;
        for(int i=first;i<end;i++)
        {
            if(n==gearRows.Count){var root=RosterUiElements.Rect("PooledTeamEquipment",equipmentSelectionRows);var row=root.gameObject.AddComponent<TeamEquipmentRow>();row.Initialize(gearUi,id=>PreviewEquipmentChange(equipmentSelectionHeroId,id),id=>TogglePersonalEquipment(equipmentSelectionHeroId,id),OpenSelectionEquipmentRecord);gearRows.Add(row);}
            var rowView=gearRows[n++];rowView.gameObject.SetActive(true);rowView.Bind(gearItems[i],hero,equipmentSelectionSlot);
            // Width follows the final viewport, including the first delayed
            // layout pass. Sampling its initial zero width froze rows at 200.
            var rect=(RectTransform)rowView.transform;rect.anchorMin=new Vector2(0,1);rect.anchorMax=new Vector2(1,1);rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-8-i*(gearRowHeight+10));rect.sizeDelta=new Vector2(-16,gearRowHeight);
        }
        for(int i=n;i<gearRows.Count;i++)gearRows[i].gameObject.SetActive(false);
    }
    void OpenGearFamilies()
    {
        if(gearFamilyModal!=null)Destroy(gearFamilyModal);
        var root=RosterUiElements.Rect("GearFamilyFilter",equipmentSelectionPanel.transform);RosterUiElements.Stretch(root);gearFamilyModal=root.gameObject;
        root.gameObject.AddComponent<SummonUiScope>();gearUi.Plate(root,new Color(.01f,.02f,.04f));
        var layout=gearUi.Stack("Families",root,false,26);RosterUiElements.Stretch(layout);gearUi.Text("FamilyHeading",layout,TeamPreparationView.T("family"),gearUi.FontSize+4,true);
        gearUi.Button("CloseGearFamilies",layout,TeamPreparationView.T("cancel"),()=>{gearFamilyModal.SetActive(false);Destroy(gearFamilyModal);});
        gearUi.Scroll("FamilyChoices",layout,out var rows);
        Array choices=Enum.GetValues(equipmentSelectionSlot==EquipmentSlot.Armor?typeof(ArmorFamily):typeof(WeaponFamily));
        foreach(var value in choices){int family=(int)value;gearUi.Button("GearFamily"+family,rows,EquipmentInventoryFilter.Caption(equipmentSelectionSlot==EquipmentSlot.Armor?2:1,family),()=>{gearFamily=family;gearFamilyModal.SetActive(false);Destroy(gearFamilyModal);equipmentSelectionScroll.verticalNormalizedPosition=1;RefreshModernEquipmentPicker();});}
        UiPopupLayer.Show(gearFamilyModal);
    }
    void BuildModernEquipmentConfirmation(Transform parent)
    {
        var root=RosterUiElements.Rect("EquipmentChangeConfirm",parent);RosterUiElements.Stretch(root);root.gameObject.AddComponent<SummonUiScope>();gearUi.Plate(root,new Color(.01f,.02f,.04f,.86f));equipmentConfirmation=root.gameObject;
        // SafeAreaInset owns its anchors on every opening. Keep it on a wrapper,
        // not the comparison card, or OnEnable expands the card to full screen.
        var safe=RosterUiElements.Rect("ComparisonSafeArea",root);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var layout=gearUi.Stack("Comparison",safe,false,26);RosterUiElements.Stretch(layout);
        if(!GameInput.TouchMode)
        {layout.anchorMin=new Vector2(.20f,gearUi.FontSize>28?.08f:.18f);layout.anchorMax=new Vector2(.80f,gearUi.FontSize>28?.92f:.82f);gearUi.Plate(layout,new Color(.035f,.056f,.085f));}
        equipmentChangeTitle=gearUi.Text("ChangeHeading",layout,"",gearUi.FontSize+4,true);
        gearUi.Scroll("EquipmentComparisonScroll",layout,out var rows);
        BuildComparisonIdentities(rows);
        equipmentComparison=gearUi.Text("AttributeComparison",rows,"",gearUi.FontSize+2);equipmentComparison.supportRichText=true;
        equipmentChangeWarning=gearUi.Text("ChangeWarning",rows,"",gearUi.FontSize);
        var commands=gearUi.Stack("ComparisonActions",layout,true);gearUi.RowSize(commands);
        var cancel=gearUi.Button("CancelEquipmentChange",commands,GameText.Get("items70.cancel"),HideEquipmentConfirmation);
        gearUi.Button("ConfirmEquipmentChange",commands,GameText.Get("items70.confirm"),ConfirmEquipmentChange);EventSystem.current?.SetSelectedGameObject(cancel.gameObject);
        root.gameObject.SetActive(false);
    }
}

public sealed class TeamEquipmentRow:MonoBehaviour
{
    EquipmentInstance item; Text title,stats;Button choose,personal;ItemIconGraphic icon;
    public void Initialize(RosterUiElements ui,Action<string>compare,Action<string>bind,Action<string>details=null)
    {
        var row=ui.Stack("Gear",transform,true,14);RosterUiElements.Stretch(row);ui.Plate(row,new Color(.035f,.056f,.085f));row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var image=RosterUiElements.Rect("Icon",row);RosterUiElements.Size(image,80,80);icon=image.gameObject.AddComponent<ItemIconGraphic>();icon.raycastTarget=false;
        var identity=ui.Stack("Item",row);RosterUiElements.Size(identity,-1,0,1);title=ui.Text("ItemName",identity,"",ui.FontSize+2,true);stats=ui.Text("ItemAttributes",identity,"",ui.FontSize-2);
        var actions=ui.Stack("Actions",row,true);ui.RowSize(actions);RosterUiElements.Size(actions,-1,Mathf.Max(380,ui.FontSize*18));choose=ui.Button("Choose",actions,"",()=>compare(item.instanceId));personal=ui.Button("Personal",actions,"",()=>bind(item.instanceId));
        if(details!=null)ui.Button("EquipmentPickerDetails",actions,GameText.Get("items92.details"),()=>details(item.instanceId));
    }
    public void Bind(EquipmentInstance value,HeroInstance hero,EquipmentSlot slot)
    {
        name="SelectEquipment_"+value.instanceId;
        item=value;bool equipped=TeamPreparationProjection.EquipmentId(hero,slot)==value.instanceId;
        title.text=value.displayName+" · "+value.RankLabel+(value.enhancementLevel>0?" +"+value.enhancementLevel:"");stats.text=GameText.LocalizeLiteral(EquipmentGachaRules.BonusText(value));
        choose.GetComponentInChildren<Text>().text=TeamPreparationView.T(equipped?"equipped":"compare");choose.interactable=!equipped&&!GameSaveService.WriteProtected;
        personal.GetComponentInChildren<Text>().text=TeamPreparationView.T(value.personalHeroId==hero.instanceId?"unbind":"personal");personal.interactable=!GameSaveService.WriteProtected;
        icon.Configure(new ItemCollectionRow{kind=value.kind==EquipmentKind.Weapon?ItemCollectionKind.Weapon:ItemCollectionKind.Armor,source=value,family=(int)EquipmentTaxonomyRules.Family(value.weapon),armorFamily=(int)EquipmentTaxonomyRules.Family(value.armor)},EquipmentAppearanceView.RankColor(value.rank));
    }
}
