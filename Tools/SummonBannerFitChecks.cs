using System;
using UnityEngine;

// Executes the actual presentation UV method without starting the Unity Editor.
public static class SummonBannerFitChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new Exception(reason);}
    public static int Main()
    {
        try
        {
            foreach(int tier in new[]{-1,0,1,2,3})
                foreach(int width in new[]{0,300,800,1366,1920,2520,3840})
                    foreach(int height in new[]{0,100,350,768,1080,1640})
                    {
                        var uv=SummonBannerArt.Crop(tier,width,height);
                        int clamped=Math.Max(0,Math.Min(2,tier));
                        Check(Math.Abs(uv.x)<.0001f&&Math.Abs(uv.width-1)<.0001f,"Painting loses horizontal pixels");
                        Check(Math.Abs(uv.y-(2-clamped)/3f)<.0001f&&Math.Abs(uv.height-1f/3)<.0001f,"Painting loses vertical pixels or wrong band");
                        Check(uv.yMin>=-.0001f&&uv.yMax<=1.0001f,"Band outside atlas");
                    }
            Console.WriteLine("PASS "+checks+" actual-source UV checks; 3 full altar bands, clamping and aspect-independent sampling.");
            Console.WriteLine("Scope: managed UV sampling only. Native AspectRatioFitter/rendering is NOT validated by this harness.");
            return 0;
        }
        catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
