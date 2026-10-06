using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class HeroRosterView
{
    struct Choice { public int id;public string label;public Choice(int value,string text){id=value;label=text;} }
    RectTransform CreateModal(string name,string heading,out GameObject root)
    {
        var holder=RosterUiElements.Rect(name,transform);RosterUiElements.Stretch(holder);ui.Plate(holder,new Color(.008f,.013f,.024f,.94f));root=holder.gameObject;
        var safe=RosterUiElements.Rect("SafeArea",holder);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var panel=ui.Stack("DialogPanel",safe,false,18);panel.anchorMin=new Vector2(.13f,.09f);panel.anchorMax=new Vector2(.87f,.80f);panel.offsetMin=panel.offsetMax=Vector2.zero;ui.Plate(panel);
        var titleRow=ui.Stack("TitleRow",panel,true);ui.RowSize(titleRow);
        titleRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var titleLabel=ui.Text("Heading",titleRow,heading,ui.FontSize+4,true);RosterUiElements.Size(titleLabel.transform,-1,-1,1);
        ui.Button("CloseRosterDialog",titleRow,T("close"),()=>{if(holder.gameObject==drawerRoot)CloseDrawer();else CloseOptions();},180);
        ui.Scroll("DialogScroll",panel,out var rows);UiPopupLayer.Show(root);return rows;
    }
    void CloseOptions()
    { if(optionsRoot!=null){optionsRoot.SetActive(false);Destroy(optionsRoot);optionsRoot=null;} }
    void OpenChoice(string heading,List<Choice> choices,Action<int> select,UnityAction back)
    {
        CloseOptions();var rows=CreateModal("RosterChoiceDialog",heading,out optionsRoot);
        rebuildDialog=()=>{CloseOptions();back?.Invoke();};
        foreach(var entry in choices){int id=entry.id;ui.Button("Choice_"+id,rows,entry.label,()=>{CloseOptions();select(id);if(back!=null)back();});}
    }
    List<Choice> DutyOptions(bool includeAll=true)
    {
        var values=new List<Choice>();if(includeAll)values.Add(new Choice(-1,T("all")));
        foreach(HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty)))values.Add(new Choice((int)duty,GameText.Get("roster68.duty."+duty)));
        return values;
    }
    void FilterButton(Transform rows,string id,string label,List<Choice> choices,int current,Action<int> assign)
    {
        string text=T("all");foreach(var entry in choices)if(entry.id==current)text=entry.label;
        ui.Button(id,rows,label+": "+text,()=>OpenChoice(label,choices,value=>{assign(value);ChangeQuery();},OpenFilters));
    }
    void OpenFilters()
    {
        CloseOptions();var rows=CreateModal("RosterFilterDialog",T("filters"),out optionsRoot);var f=preferences.filter;
        rebuildDialog=OpenFilters;
        var teams=new List<Choice>{new Choice(-1,T("all"))};for(int i=0;i<PartyManager.TeamCount;i++)teams.Add(new Choice(i,TeamLabel(i)));
        FilterButton(rows,"FilterTeam",T("teamFilter"),teams,f.team,value=>f.team=value);
        var stars=new List<Choice>{new Choice(-1,T("all"))};for(int i=1;i<=7;i++)stars.Add(new Choice(i,i+"★"));
        FilterButton(rows,"FilterStars",T("stars"),stars,f.stars,value=>f.stars=value);
        FilterButton(rows,"FilterRole",T("duty"),DutyOptions(),f.duty,value=>f.duty=value);
        var races=new List<Choice>{new Choice(-1,T("all"))};foreach(HeroRace race in Enum.GetValues(typeof(HeroRace)))races.Add(new Choice((int)race,GameText.Get("roster68.race."+race)));
        FilterButton(rows,"FilterRace",T("race"),races,f.race,value=>f.race=value);
        var classes=new List<string>();foreach(var hero in inventory.Heroes)if(hero!=null && hero.isAlive && !classes.Contains(HeroRosterQuery.Class(hero)))classes.Add(HeroRosterQuery.Class(hero));
        classes.Sort(StringComparer.Ordinal);var classOptions=new List<Choice>{new Choice(-1,T("all"))};for(int i=0;i<classes.Count;i++)classOptions.Add(new Choice(i,GameText.LocalizeLiteral(classes[i])));
        FilterButton(rows,"FilterClass",T("class"),classOptions,classes.IndexOf(f.heroClass),value=>f.heroClass=value<0 ? "" : classes[value]);
        var families=new List<Choice>{new Choice(-1,T("all"))};foreach(WeaponFamily family in Enum.GetValues(typeof(WeaponFamily)))families.Add(new Choice((int)family,T("family."+family)));
        FilterButton(rows,"FilterWeaponFamily",T("weapon"),families,f.family,value=>f.family=value);
        var conditions=new List<Choice>{new Choice(-1,T("all"))};for(int i=0;i<3;i++)conditions.Add(new Choice(i,T("condition."+i)));
        FilterButton(rows,"FilterCondition",T("condition"),conditions,f.condition,value=>f.condition=value);
        SummaryText(rows,"ConditionHint",T("conditionHint"));
        ui.Button("ClearAllFilters",rows,T("clear"),()=>{f.Clear();ChangeQuery();OpenFilters();});
    }
    void OpenOrder()
    {
        CloseOptions();var rows=CreateModal("RosterOrderDialog",T("sort"),out optionsRoot);
        rebuildDialog=OpenOrder;
        var directions=ui.Stack("Directions",rows,true);ui.RowSize(directions);
        ui.Button("OrderAscending",directions,T("ascending"),()=>{preferences.descending=false;ChangeQuery();CloseOptions();});
        ui.Button("OrderDescending",directions,T("descending"),()=>{preferences.descending=true;ChangeQuery();CloseOptions();});
        foreach(RosterOrder order in Enum.GetValues(typeof(RosterOrder)))
        {var value=order;ui.Button("Order_"+order,rows,T("order."+order),()=>{preferences.order=value;ChangeQuery();CloseOptions();});}
        SummaryText(rows,"AttributeSortHint",T("attributeSortHint"));
        SummaryText(rows,"InvocationOrderHint",T("invocationOrderHint"));
    }
    void Option(Transform rows,string name,string key,bool enabled,UnityAction change)
    {ui.Button(name,rows,T(key)+": "+T(enabled ? "on" : "off"),()=>{change();ChangeQuery();OpenVisualization();});}
    void OpenVisualization()
    {
        CloseOptions();var rows=CreateModal("RosterVisualizationDialog",T("view"),out optionsRoot);
        rebuildDialog=OpenVisualization;
        var mode=ui.Stack("Mode",rows,true);ui.RowSize(mode);
        ui.Button("ViewCards",mode,T("cards"),()=>{preferences.compact=false;ChangeQuery();OpenVisualization();});
        ui.Button("ViewList",mode,T("list"),()=>{preferences.compact=true;ChangeQuery();OpenVisualization();});
        var sizes=new List<Choice>();for(int i=0;i<3;i++)sizes.Add(new Choice(i,T("size."+i)));
        ui.Button("ChooseCardSize",rows,T("cardSize")+": "+T("size."+preferences.size),()=>OpenChoice(T("cardSize"),sizes,value=>{preferences.size=value;ChangeQuery();},OpenVisualization));
        var groups=new List<Choice>();foreach(RosterGrouping g in Enum.GetValues(typeof(RosterGrouping)))groups.Add(new Choice((int)g,T("group."+g)));
        ui.Button("ChooseGrouping",rows,T("grouping")+": "+T("group."+preferences.grouping),()=>OpenChoice(T("grouping"),groups,value=>{preferences.grouping=(RosterGrouping)value;ChangeQuery();},OpenVisualization));
        Option(rows,"ShowClass","showClass",preferences.showClass,()=>preferences.showClass=!preferences.showClass);
        Option(rows,"ShowDuty","showDuty",preferences.showDuty,()=>preferences.showDuty=!preferences.showDuty);
        Option(rows,"ShowTeam","showTeam",preferences.showTeam,()=>preferences.showTeam=!preferences.showTeam);
        var viewName=ui.Input("SavedViewName",rows,T("viewName"),_=>{});
        ui.Button("SaveRosterView",rows,T("saveView"),()=>{SetMessage(T(preferences.SaveView(viewName.text) ? "viewSaved" : "viewSaveFailed"));Persist();OpenVisualization();});
        foreach(var saved in preferences.savedViews)
        {
            if(saved==null)continue;var value=saved;var row=ui.Stack("NamedView",rows,true);RosterUiElements.Size(row,ui.Target);
            ui.Button("LoadRosterView",row,value.name,()=>{preferences.LoadView(value);ChangeQuery();CloseOptions();});
            ui.Button("DeleteRosterView",row,T("deleteView"),()=>{preferences.savedViews.Remove(value);Persist();OpenVisualization();},160);
        }
        ui.Button("RestoreRosterDefault",rows,T("restore"),()=>{preferences.RestoreDefault();ChangeQuery();CloseOptions();});
    }
}
