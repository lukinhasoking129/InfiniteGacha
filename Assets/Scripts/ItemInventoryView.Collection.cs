using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    sealed class Token {public ItemCollectionRow row;public string group;public Rect rect;}
    readonly List<Token> tokens=new List<Token>();
    readonly List<ItemCollectionCell> pool=new List<ItemCollectionCell>();
    readonly List<Text> headers=new List<Text>();
    bool pooledCompact;
    void Reflow()
    {
        if(pooledCompact!=Current.compact)
        {foreach(var cell in pool){cell.gameObject.SetActive(false);Destroy(cell.gameObject);}pool.Clear();pooledCompact=Current.compact;}
        tokens.Clear();float available=Mathf.Max(100,scroll.viewport.rect.width-20);
        int columns=ItemCollectionLayout.Columns(available,Current.size,ui.FontSize,Current.compact);
        float cellWidth=(available-(columns-1)*12)/columns;
        float cellHeight=ItemCollectionLayout.CellHeight(ui.FontSize,Current.compact,Current.showLocation,Current.showState);
        // Budget title space for actual translated names instead of clipping long names.
        empty.fontSize=ui.FontSize;
        foreach(var row in query.Results)
        {
            float nameHeight=TextHeight(row.name,Current.compact?cellWidth*.5f:cellWidth-24,ui.FontSize);
            cellHeight=Mathf.Max(cellHeight,nameHeight/(Current.compact ? .5f : .25f));
            if(Current.showLocation)
                cellHeight=Mathf.Max(cellHeight,TextHeight(Location(row),cellWidth*(Current.compact ? .76f : .88f),ui.FontSize-3)/(Current.compact ? .42f : .13f));
            if(Current.showState)
            {
                string state=GameText.Get("items92."+(row.broken?"broken":row.missionLocked?"mission":row.retained?"escrow":row.bonded?"personal":"blank"));
                cellHeight=Mathf.Max(cellHeight,TextHeight(state,cellWidth*(Current.compact ? .24f : .39f),ui.FontSize-3)/(Current.compact ? .45f : .15f));
            }
        }
        float y=10;int column=0;string previous=null;
        foreach(var row in query.Results)
        {
            string group=ItemCollectionQuery.Group(row,Current.grouping);
            if(group!=previous)
            {
                if(column>0){y+=cellHeight+12;column=0;}
                if(group.Length>0){tokens.Add(new Token{group=GroupLabel(row),rect=new Rect(10,y,available,ui.FontSize*1.8f)});y+=ui.FontSize*1.8f+10;}
                previous=group;
            }
            tokens.Add(new Token{row=row,rect=new Rect(10+column*(cellWidth+12),y,cellWidth,cellHeight)});
            if(++column==columns){column=0;y+=cellHeight+12;}
        }
        if(column>0)y+=cellHeight+12;
        content.sizeDelta=new Vector2(0,y+10);
        content.anchoredPosition=new Vector2(0,Mathf.Clamp(content.anchoredPosition.y,0,Mathf.Max(0,y-scroll.viewport.rect.height)));
    }
    float TextHeight(string text,float textWidth,int fontSize)
    {
        if(string.IsNullOrEmpty(text))return 0;var settings=empty.GetGenerationSettings(new Vector2(Mathf.Max(24,textWidth),0));settings.fontSize=fontSize;
        return empty.cachedTextGeneratorForLayout.GetPreferredHeight(text,settings)/empty.pixelsPerUnit;
    }
    string GroupLabel(ItemCollectionRow row)
    {
        if(Current.grouping==ItemCollectionGrouping.Rank)return row.rank<0?T("unranked"):T("rank",GameText.Arg("value",((EquipmentRank)row.rank).ToString()));
        if(Current.grouping==ItemCollectionGrouping.Availability)return row.retained?T("scope.Retained"):row.equipped?T("scope.Equipped"):row.Available?T("scope.Available"):T("unavailable");
        return T("category."+row.kind);
    }
    void BindVisible()
    {
        if(!initialized)return;
        float top=Mathf.Max(0,content.anchoredPosition.y),bottom=top+scroll.viewport.rect.height;
        int cells=0,headings=0;
        foreach(var token in tokens)
        {
            if(token.rect.yMax<top-80||token.rect.yMin>bottom+80)continue;
            if(token.row!=null)
            {
                if(cells==pool.Count)pool.Add(ItemCollectionCell.Create(content,ui,Current.compact,Select));
                var cell=pool[cells++];cell.gameObject.SetActive(true);Place((RectTransform)cell.transform,token.rect);
                cell.Bind(token.row,selected?.id==token.row.id,Current,ui,Location(token.row));
            }
            else
            {
                if(headings==headers.Count)headers.Add(ui.Text("ItemGroup",content,"",ui.FontSize,true));
                var label=headers[headings++];label.gameObject.SetActive(true);label.text=token.group;label.color=new Color(.67f,.82f,.89f);Place(label.rectTransform,token.rect);
            }
        }
        for(int i=cells;i<pool.Count;i++)pool[i].gameObject.SetActive(false);
        for(int i=headings;i<headers.Count;i++)headers[i].gameObject.SetActive(false);
    }
    static void Place(RectTransform rect,Rect box)
    {rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(box.x,-box.y);rect.sizeDelta=box.size;}
    string Location(ItemCollectionRow row)
    {return row.LocationLabel??(row.LocationLabel=BuildLocation(row));}
    string BuildLocation(ItemCollectionRow row)
    {
        if(row.kind==ItemCollectionKind.Material)return GameText.Get("items70.type."+(MaterialStockType)row.type);
        if(row.retained)return T("retained",GameText.Arg("hero",row.ownerName??""));
        if(row.equipped)return T("owner",GameText.Arg("hero",row.ownerName),GameText.Arg("slot",T("slot."+row.slotLabel)));
        if(row.bonded)return T("bonded",GameText.Arg("hero",row.ownerName??""));
        return T(row.Available?"available":"unavailable");
    }
}
