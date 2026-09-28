using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Modal archive built from persistent snapshots; opening/closing never mutates the campaign simulation.
public sealed partial class MemorialHallView : MonoBehaviour
{
    public static MemorialHallView OpenView { get; private set; }
    readonly List<HeroMemorialRecord> filtered = new List<HeroMemorialRecord>();
    readonly Dictionary<Button,string> captions = new Dictionary<Button,string>();
    GameSaveData save;
    HeroMemorialRecord selected;
    PreviewRenderer.PreviewHandle preview;
    int filter, page;
    const int PageSize=8;
    bool model;
    public bool Visible => gameObject.activeInHierarchy;
    public HeroMemorialRecord Selected => selected;

    public static MemorialHallView Create(Transform canvas, Font font)
    {
        var root = new GameObject("MemorialHall", typeof(RectTransform)); root.transform.SetParent(canvas,false);
        root.layer=canvas.gameObject.layer;
        var view = root.AddComponent<MemorialHallView>(); view.font = font; view.Build(canvas);
        root.SetActive(false); return view;
    }
    public void Show(GameSaveData data)
    {
        save = data; gameObject.SetActive(true); OpenView = this; transform.SetAsLastSibling();
        GameText.Changed -= Localized; GameText.Changed += Localized; Localized();
        GameEventBus.Publish(new MusicStateRequested(GameMusicState.Mourning));
    }
    public void Hide()
    {
        ReleasePreview(); GameText.Changed -= Localized; tributePanel.SetActive(false); gameObject.SetActive(false);
        if (OpenView == this) OpenView = null;
        GameEventBus.Publish(new MusicStateRequested(GameMusicState.NexusDay));
    }
    void OnDestroy() { ReleasePreview(); GameText.Changed -= Localized; if(OpenView==this)OpenView=null; }
    void OnDisable() { ReleasePreview(); GameText.Changed -= Localized; if(OpenView==this)OpenView=null; }
    void ReleasePreview() { if (preview != null && PreviewRenderer.Instance != null) PreviewRenderer.Instance.ReleasePreview(preview); preview = null; }
    void Localized()
    {
        foreach(var caption in captions)if(caption.Key!=null)caption.Key.GetComponentInChildren<Text>().text=GameText.Get(caption.Value);
        if(search?.placeholder is Text hint)hint.text=GameText.Get("memorial.filter.search");
        RefreshList();
    }
    public void Filter(int value) { filter = value; page=0; RefreshList(); }
    public void TurnPage(int delta) { page=Mathf.Clamp(page+delta,0,Mathf.Max(0,(filtered.Count-1)/PageSize)); RefreshList(); }
    public void Select(string recordId)
    {
        selected = MemorialRules.Find(save,recordId); model=false; RefreshSelection();
    }
    void RefreshList()
    {
        heading.text = GameText.Get("memorial.title"); subtitle.text = GameText.Get("memorial.subtitle");
        foreach (Transform child in rowRoot) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        filtered.Clear();
        string query = search == null ? "" : search.text.Trim();
        if (save?.heroMemorials != null) for (int i=save.heroMemorials.Count-1;i>=0;i--)
        {
            HeroMemorialRecord r=save.heroMemorials[i]; if(r==null)continue;
            if (filter==1 && r.equipmentState!=MemorialEquipmentState.AwaitingCollection || filter==2 && r.equipmentState!=MemorialEquipmentState.Lost)continue;
            if(query.Length>0 && (r.name??"").IndexOf(query,StringComparison.OrdinalIgnoreCase)<0 && (r.teamName??"").IndexOf(query,StringComparison.OrdinalIgnoreCase)<0)continue;
            filtered.Add(r);
        }
        page=Mathf.Clamp(page,0,Mathf.Max(0,(filtered.Count-1)/PageSize));
        for(int i=page*PageSize;i<Mathf.Min(filtered.Count,(page+1)*PageSize);i++)
        {
            HeroMemorialRecord r=filtered[i];
            string id=r.id;
            var b=Action("Memory-"+id,rowRoot,()=>Select(id),"memorial.empty",80);
            b.GetComponentInChildren<Text>().text=r.name+"\n"+new string('★',Mathf.Clamp(r.stars,1,7))+" • "+GameText.LocalizeLiteral(r.heroClass);
            b.GetComponentInChildren<Text>().resizeTextMinSize=14;
        }
        if(selected==null || !filtered.Contains(selected))selected=filtered.Count==0?null:filtered[0];
        RefreshSelection();
    }
    void RefreshSelection()
    {
        ReleasePreview();
        collect.interactable=selected!=null && selected.equipmentState==MemorialEquipmentState.AwaitingCollection;
        tribute.interactable=selected!=null && MemorialRules.HasHall(save);
        flip.interactable=selected!=null;
        if(selected==null){details.text=GameText.Get("memorial.empty");status.text="";portrait.texture=null;return;}
        string date=selected.deathUtcTicks>0 && selected.deathUtcTicks<=DateTime.MaxValue.Ticks?new DateTime(selected.deathUtcTicks,DateTimeKind.Utc).ToLocalTime().ToString("yyyy-MM-dd HH:mm"):GameText.Get("memorial.date.unknown");
        details.text=selected.name+"\n\n"+GameText.Get("memorial.metadata",GameText.Arg("stars",selected.stars),
            GameText.Arg("class",GameText.LocalizeLiteral(selected.heroClass)),GameText.Arg("floor",selected.floor),GameText.Arg("day",selected.campaignDay>0?selected.campaignDay.ToString():"—"),
            GameText.Arg("team",selected.teamName),GameText.Arg("date",date))+"\n\n"+
            (selected.legacyRecord?selected.causeText:GameText.Get(MortalityRules.CauseKey(selected.cause)))+"\n\n"+
            GameText.Get("memorial.relic."+selected.relicId+".name")+"\n"+
            GameText.Get("memorial.relic."+selected.relicId+".description",GameText.Arg("name",selected.name));
        int itemCount=(selected.equipment?.Count??0)+(selected.cargo?.Count??0);
        if(selected.consumables!=null)foreach(var dose in selected.consumables)if(dose!=null)itemCount+=dose.quantity;
        if(itemCount>0)
        {
            details.text+="\n\n"+GameText.Get("memorial.items",GameText.Arg("count",itemCount));
            if(selected.equipment!=null)foreach(var item in selected.equipment)if(item!=null)details.text+="\n"+GameText.LocalizeLiteral(item.displayName)+" ("+item.RankLabel+")";
            if(selected.cargo!=null)foreach(var item in selected.cargo)if(item!=null)details.text+="\n"+GameText.LocalizeLiteral(item.displayName);
            if(selected.consumables!=null)foreach(var dose in selected.consumables)if(dose!=null)details.text+="\n"+GameText.LocalizeLiteral(dose.displayName)+" ×"+dose.quantity;
        }
        details.rectTransform.anchoredPosition=new Vector2(details.rectTransform.anchoredPosition.x,0);
        string state=selected.equipmentState==MemorialEquipmentState.Lost?"lost":selected.equipmentState==MemorialEquipmentState.Collected?"collected":
            selected.equipmentState==MemorialEquipmentState.LegacyRetained?"legacy":"pending";
        status.text=GameText.Get("memorial.state."+state);
        if(!MemorialRules.HasHall(save) && state=="pending")status.text=GameText.Get("memorial.hallPending");
        collect.GetComponentInChildren<Text>().text=GameText.Get(MemorialRules.HasHall(save)?"memorial.collect":"memorial.collect.carrier");
        flip.GetComponentInChildren<Text>().text=GameText.Get(model?"memorial.portrait":"memorial.model");
        Texture2D image=model?null:HeroCardPortraitService.LoadCurrent(selected.appearanceSnapshot);
        if(!model && image==null)image=HeroCardPortraitService.GetOrCapture(selected.appearanceSnapshot,portrait,512,1f);
        if(image!=null)portrait.texture=image;
        else if(PreviewRenderer.Instance!=null && selected.appearanceSnapshot!=null)
            preview=PreviewRenderer.Instance.CreateHeroPreview(selected.appearanceSnapshot,portrait,512,1f,new Color(.03f,.02f,.065f));
    }
    public void Flip() { model=!model; RefreshSelection(); }
    public void Collect()
    {
        if(selected==null)return;
        bool changed=MemorialRules.Collect(save,selected.id,!MemorialRules.HasHall(save),out string message);
        if(changed)GameSaveService.Save();RefreshSelection();status.text=message;
    }
    public void Tribute()
    {
        if(selected==null || !MemorialRules.HasHall(save))return;
        MemorialRules.Tribute(save,selected.id);
        tributeText.text=GameText.Get("memorial.tributeText",GameText.Arg("name",selected.name),
            GameText.Arg("relic",GameText.Get("memorial.relic."+selected.relicId+".name")))+"\n\n"+
            GameText.Get("memorial.relic."+selected.relicId+".description",GameText.Arg("name",selected.name));
        tributePanel.SetActive(true);tributePanel.transform.SetAsLastSibling();GameSaveService.Save();
        GameEventBus.Publish(new MemorialTributeStarted(selected.heroId,selected.relicId));
    }
}
