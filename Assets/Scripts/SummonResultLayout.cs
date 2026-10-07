using System;
using UnityEngine;
using UnityEngine.UI;

/// One responsive summary layout shared by both pre-existing ceremonies.
public sealed class SummonResultLayout : MonoBehaviour
{
    public ScrollRect Scroll;
    public bool Single;
    float width;
    int count=-1;
    public static int[] Order(int count,Func<int,int> rarity)
    {
        var indices=new int[count];for(int i=0;i<count;i++)indices[i]=i;
        if(SummonPresentationPreferences.Read(GameSaveService.Current).rarityOrder)
            Array.Sort(indices,(a,b)=>{int result=rarity(b).CompareTo(rarity(a));return result==0?a.CompareTo(b):result;});
        return indices;
    }
    void LateUpdate(){if(Scroll!=null&&(Mathf.Abs(width-Scroll.viewport.rect.width)>1||count!=Scroll.content.childCount))Reflow();}
    public void Reflow()
    {
        width=Scroll.viewport.rect.width;var content=Scroll.content;count=content.childCount;var p=SummonPresentationPreferences.Read(GameSaveService.Current);
        var grid=content.GetComponent<GridLayoutGroup>();if(grid==null)return;
        float factor=PlayerAccessibility.FontPercent/100f;
        int columns=Single?1:p.list?1:Mathf.Clamp(Mathf.FloorToInt(width/(250+p.size*45)/Mathf.Max(1,factor)),1,5);
        grid.constraintCount=columns;float cellWidth=Single?Mathf.Min(520,width-32):(width-32-(columns-1)*16)/columns;
        grid.cellSize=new Vector2(cellWidth,p.list&&!Single?Mathf.Max(180,180*factor):Mathf.Max(390,390*factor+p.size*30));
        grid.childAlignment=Single?TextAnchor.UpperCenter:TextAnchor.UpperLeft;
        content.sizeDelta=new Vector2(0,Mathf.Ceil(content.childCount/(float)columns)*(grid.cellSize.y+16)+16);
        if(p.list&&!Single)foreach(Transform child in content)ApplyList(child);
    }
    static void ApplyList(Transform card)
    {
        var decoration=card.GetComponent<SummonCardFrameGraphic>();if(decoration!=null)decoration.Compact=true;
        var body=card.Find("CardContents");
        if(body!=null)
        {
            Place(body,"PortraitArea",.015f,.06f,.20f,.94f);Place(body,"ClassEmblem",.21f,.64f,.26f,.95f);
            Place(body,"Identity",.28f,.43f,.66f,.95f);Place(body,"Stars",.28f,.08f,.40f,.40f);
            Place(body,"Best",.42f,.08f,.66f,.40f);Place(body,"Flip",.68f,.54f,.83f,.96f);Place(body,"HeroDetails",.84f,.54f,.99f,.96f);
        }
        else
        {
            Place(card,"EquipmentIcon",.015f,.10f,.20f,.90f);Place(card,"ItemName",.22f,.40f,.70f,.94f);
            Place(card,"Rank",.22f,.08f,.30f,.38f);Place(card,"Kind",.32f,.08f,.70f,.38f);
            Place(card,"IllustrationNotice",.72f,.12f,.98f,.45f);Place(card,"ItemDetails",.72f,.50f,.98f,.94f);
        }
    }
    static void Place(Transform parent,string name,float x,float y,float x2,float y2)
    {var r=parent.Find(name) as RectTransform;if(r==null)return;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x2,y2);r.offsetMin=r.offsetMax=Vector2.zero;}
}
