using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Original metallic card engraving. A custom graphic keeps rarity accents independent of the UI skin.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SummonCardFrameGraphic : MaskableGraphic
{
    public bool Compact, Plain;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();Rect r=rectTransform.rect;
        Fill(vh,r,new Color(.014f,.019f,.030f,1));
        Border(vh,r,3,color);
        Border(vh,new Rect(r.x+7,r.y+7,r.width-14,r.height-14),1,Color.Lerp(color,Color.white,.30f));
        Color soft=color;soft.a=.32f;
        Border(vh,new Rect(r.x+12,r.y+12,r.width-24,r.height-24),1,soft);
        if(Compact||Plain)return;
        Vector2 center=new Vector2(r.center.x,r.y+r.height*.69f);
        for(int ring=0;ring<3;ring++)
        {
            float rx=r.width*(.44f-ring*.045f),ry=r.height*(.26f-ring*.03f);
            for(int i=0;i<80;i++)
            {
                float a=i*Mathf.PI*2/80,b=(i+1)*Mathf.PI*2/80;
                Line(vh,center+new Vector2(Mathf.Cos(a)*rx,Mathf.Sin(a)*ry),
                    center+new Vector2(Mathf.Cos(b)*rx,Mathf.Sin(b)*ry),.8f,soft);
            }
        }
        for(int side=0;side<2;side++)
        {
            float x=side==0?r.x+10:r.xMax-10,sign=side==0?1:-1;
            for(int corner=0;corner<2;corner++)
            {
                float y=corner==0?r.y+10:r.yMax-10,vertical=corner==0?1:-1;
                Vector2 p=new Vector2(x,y);
                Line(vh,p,p+new Vector2(sign*r.width*.17f,vertical*r.height*.035f),2,color);
                Line(vh,p,p+new Vector2(sign*r.width*.045f,vertical*r.height*.12f),2,color);
                Diamond(vh,p+new Vector2(sign*8,vertical*8),4,color);
            }
        }
    }
    static void Border(VertexHelper vh,Rect r,float w,Color c)
    {
        Fill(vh,new Rect(r.x,r.y,r.width,w),c);Fill(vh,new Rect(r.x,r.yMax-w,r.width,w),c);
        Fill(vh,new Rect(r.x,r.y,w,r.height),c);Fill(vh,new Rect(r.xMax-w,r.y,w,r.height),c);
    }
    static void Fill(VertexHelper vh,Rect r,Color c)=>Quad(vh,new Vector2(r.x,r.y),new Vector2(r.xMax,r.y),new Vector2(r.xMax,r.yMax),new Vector2(r.x,r.yMax),c);
    static void Line(VertexHelper vh,Vector2 a,Vector2 b,float w,Color c)
    {Vector2 n=new Vector2(-(b-a).y,(b-a).x).normalized*w*.5f;Quad(vh,a-n,a+n,b+n,b-n,c);}
    static void Diamond(VertexHelper vh,Vector2 p,float s,Color c)=>Quad(vh,p+Vector2.up*s,p+Vector2.right*s,p+Vector2.down*s,p+Vector2.left*s,c);
    static void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color col)
    {int i=vh.currentVertCount;vh.AddVert(a,col,Vector2.zero);vh.AddVert(b,col,Vector2.zero);vh.AddVert(c,col,Vector2.zero);vh.AddVert(d,col,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);}
}

public sealed class SummonCardPortraitClick : MonoBehaviour,IPointerClickHandler
{
    public SummonHeroCard owner;
    public void OnPointerClick(PointerEventData data)
    {if(data.button==PointerEventData.InputButton.Left)owner?.Flip();}
}
