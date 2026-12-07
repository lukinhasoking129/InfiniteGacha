using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class EquipmentDetailsView
{
    RectTransform dialogArea,dialogPanel,dialogStack,dialogActions,dialogHead;
    bool compactDialog;
    RectTransform OpenDialog(string heading,bool compact=false)
    {
        CloseDialog();compactDialog=compact;
        var root=RosterUiElements.Rect("EquipmentDetailsDialog",transform);RosterUiElements.Stretch(root);
        ui.Plate(root,new Color(.002f,.005f,.012f,.78f));dialog=root.gameObject;
        dialogArea=RosterUiElements.Rect("SafeArea",root);RosterUiElements.Stretch(dialogArea);dialogArea.gameObject.AddComponent<SafeAreaInset>();
        dialogPanel=RosterUiElements.Rect("EquipmentDialogInset",dialogArea);ui.Plate(dialogPanel,new Color(.018f,.027f,.045f,1));
        dialogStack=ui.Stack("EquipmentDialogLayout",dialogPanel);RosterUiElements.Stretch(dialogStack,20);
        dialogHead=ActionRow(dialogStack,"EquipmentDialogHeader");ui.RowSize(dialogHead);
        RosterUiElements.Size(Line(dialogHead,"DialogTitle",heading,true).transform,-1,-1,1);
        var back=ui.Button("EquipmentDialogBack",dialogHead,T("back"),CloseDialog,230);
        ui.Scroll("EquipmentDialogScroll",dialogStack,out var content);
        UiPopupLayer.Show(root.gameObject);LayoutDialog();EventSystem.current?.SetSelectedGameObject(back.gameObject);return content;
    }
    void LayoutDialog()
    {
        if(dialog==null||dialogPanel==null)return;
        var size=dialogArea.rect.size;
        float width=Mathf.Max(1,Mathf.Min(size.x-40,compactDialog?880:1480));
        float height=Mathf.Max(1,Mathf.Min(size.y-40,compactDialog?700:10000));
        Place(dialogPanel,(size.x-width)*.5f,(size.y-height)*.5f,width,height);
        foreach(var text in dialog.GetComponentsInChildren<Text>(true)){text.fontSize=ui.FontSize;text.resizeTextForBestFit=false;}
        foreach(var button in dialog.GetComponentsInChildren<Button>(true))
        {var e=button.GetComponent<LayoutElement>();if(e!=null){e.minHeight=Mathf.Max(ui.Target,ui.FontSize*1.5f+22);e.preferredHeight=-1;}}
        // The vertical stack owns these heights. Do not cache a preferred height
        // measured before text received its final width (it cannot shrink later).
        if(dialogHead!=null)ui.RowSize(dialogHead);
        if(dialogActions!=null)RosterUiElements.Size(dialogActions);
        LayoutRebuilder.ForceRebuildLayoutImmediate(dialogStack);
    }
    Button DialogAction(string name,string label,string summary,UnityEngine.Events.UnityAction action)
    {
        dialogActions=ui.Stack("EquipmentStickyReviewActions",dialogStack,false,12);ui.Plate(dialogActions,new Color(.055f,.10f,.14f));
        var row=ActionRow(dialogActions,"EquipmentReviewActionRow");
        RosterUiElements.Size(Line(row,"EquipmentReviewSummary",summary,true).transform,-1,-1,1);
        var button=ui.Button(name,row,label,action,330);LayoutDialog();return button;
    }
    public void CloseDialog()
    {
        dialogRevision++;if(dialog==null)return;dialog.SetActive(false);Destroy(dialog);dialog=null;
        dialogArea=dialogPanel=dialogStack=dialogActions=dialogHead=null;EventSystem.current?.SetSelectedGameObject(close?.gameObject);
    }
    void OpenSections()
    {
        var rows=OpenDialog(T("sections"),true);
        foreach(EquipmentDetailsSection s in Enum.GetValues(typeof(EquipmentDetailsSection)))
        {var section=s;ui.Button("EquipmentDirectSection"+s,rows,T("section."+s),()=>{CloseDialog();SelectSection(section);});}
        LayoutDialog();
    }
    void OpenPreferences()
    {
        var rows=OpenDialog(T("view"),true);
        Preference(rows,"compactOverview",prefs.compactOverview,()=>prefs.compactOverview=!prefs.compactOverview);
        Preference(rows,"showSecondary",prefs.showSecondary,()=>prefs.showSecondary=!prefs.showSecondary);
        Preference(rows,"detailedComparison",prefs.detailedComparison,()=>prefs.detailedComparison=!prefs.detailedComparison);
        Line(rows,"VisualSize",T("visualSize"),true);var sizes=ui.Stack("EquipmentVisualSizes",rows,true);
        for(int i=0;i<3;i++){int size=i;ui.Button("EquipmentVisualSize"+i,sizes,(prefs.visualSize==i?"✓ ":"")+T("size."+i),()=>{prefs.visualSize=size;PrefsChanged();});}
        ui.Button("EquipmentRestoreDefault",rows,T("restore"),()=>{EquipmentDetailsPreferences.Restore();prefs=EquipmentDetailsPreferences.Read();PrefsChanged();});LayoutDialog();
    }
    void Preference(Transform rows,string key,bool on,Action change)
    {
        var row=ActionRow(rows,"EquipmentPreferenceRow"+key);RosterUiElements.Size(Line(row,"PreferenceName",T(key)).transform,-1,-1,1);
        ui.Button("EquipmentPreference"+key,row,T(on?"enabled":"disabled"),()=>{change();PrefsChanged();},200);
    }
    void PrefsChanged(){prefs.Save();foreach(var p in pages)Fill(p.Key,p.Value.content);Layout();OpenPreferences();}
}
