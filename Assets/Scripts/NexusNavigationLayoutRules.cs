using System;
using System.Collections.Generic;

/// Presentation geometry only. No save, platform APIs, normalization or RNG.
public static class NexusNavigationLayoutRules
{
    public static void Select(int[] order,float[] widths,float available,float moreWidth,int limit,int required,List<int> shown)
    {
        shown.Clear();
        float used=moreWidth;
        // Reserve compulsory destinations before considering optional shortcuts.
        used+=widths[4]+8;
        if(required>=0 && required!=4)used+=widths[required]+8;
        foreach(int id in order)
        {
            if(id<0 || id>=widths.Length || shown.Contains(id))continue;
            bool compulsory=id==4 || id==required;
            if(!compulsory && (shown.Count>=limit-(shown.Contains(4)?0:1)-(required>=0 && required!=4 && !shown.Contains(required)?1:0) || used+widths[id]+8>available))continue;
            shown.Add(id);if(!compulsory)used+=widths[id]+8;
        }
        if(!shown.Contains(4))shown.Insert(0,4);
        if(required>=0 && !shown.Contains(required))shown.Add(required);
    }
    public static float[] Fit(float[] desired,float available,float minimum)
    {
        var result=(float[])desired.Clone();
        float usable=Math.Max(1,available-8*(result.Length-1)),sum=0;
        foreach(float w in result)sum+=w;
        if(sum<=usable)return result;
        // Narrow layouts wrap labels, but never sacrifice touch target width.
        float floor=Math.Min(minimum,usable/result.Length),flex=0;
        foreach(float w in result)flex+=Math.Max(0,w-floor);
        float room=Math.Max(0,usable-floor*result.Length);
        for(int i=0;i<result.Length;i++)result[i]=floor+(flex>0?Math.Max(0,result[i]-floor)*room/flex:0);
        return result;
    }
}
