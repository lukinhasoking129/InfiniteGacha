using System;
public static class ItemCollectionLayout
{
    public static int Columns(float width,int size,int fontSize,bool compact)=>compact?1:
        Math.Max(1,(int)Math.Floor((width+12)/(Math.Max(size==0?144:size==1?172:218,fontSize*7f)+12)));
    public static float CellHeight(int fontSize,bool compact,bool location,bool state)=>compact?
        Math.Max(94,fontSize*4.6f):Math.Max(170,fontSize*8.1f);
    public static float GridHeight(float width,int fontSize)=>Math.Max(width*1.08f,fontSize*8.1f);
    public static float SummaryWidth(float width)=>Math.Max(300,Math.Min(370,width*.25f));
    public static int PoolLimit(float viewportHeight,float cellHeight,int columns)=>Math.Max(1,columns)*(int)(Math.Ceiling(Math.Max(0,viewportHeight)/Math.Max(1,cellHeight))+3);
    public static bool Drawer(float width,int fontSize,bool touch)=>touch||width<Math.Max(1060,fontSize*50);
}
