using System;
public static class ItemCollectionLayout
{
    public static int Columns(float width,int size,int fontSize,bool compact)=>compact?1:
        Math.Max(1,(int)Math.Floor((width+12)/(Math.Max(size==0?156:size==1?194:242,fontSize*8.5f)+12)));
    public static float CellHeight(int fontSize,bool compact,bool location,bool state)=>compact?
        Math.Max(100,fontSize*4.8f):Math.Max(176,fontSize*(6.5f+(location?1.25f:0)+(state?1.25f:0)));
    public static int PoolLimit(float viewportHeight,float cellHeight,int columns)=>Math.Max(1,columns)*(int)(Math.Ceiling(Math.Max(0,viewportHeight)/Math.Max(1,cellHeight))+3);
    public static bool Drawer(float width,int fontSize,bool touch)=>touch||width<Math.Max(1060,fontSize*50);
}
