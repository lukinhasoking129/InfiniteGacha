using System;

// Pure presentation geometry: never reads heroes, campaign RNG or simulation time.
public static class HeroRosterLayout
{
    public static bool UseDrawer(float width,int fontSize,bool touch) => touch || width<Math.Max(1080,fontSize*52);
    public static float SummaryWidth(float width) => Math.Max(290,Math.Min(420,width*.27f));
    public static bool IsDefaultTeamName(string name,int number)
    {
        string value=(name ?? "").Trim();
        return value.Length==0 || string.Equals(value,"Equipe "+number,StringComparison.OrdinalIgnoreCase) ||
            string.Equals(value,"Team "+number,StringComparison.OrdinalIgnoreCase);
    }
    public static float MetadataHeight(int fontSize,bool showClass,bool showDuty,bool showTeam) =>
        24+fontSize*(3.9f+(showClass ? 1.35f : 0)+(showDuty ? 1.35f : 0)+(showTeam ? 1.35f : 0));
    public static int Columns(float width,int size,int fontSize,bool compact)
    {
        if(compact)return 1;
        float desired=Math.Max(size==0 ? 190 : size==1 ? 225 : 290,fontSize*9.5f);
        return Math.Max(1,(int)Math.Floor((width+14)/(desired+14)));
    }
    public static float CardHeight(float width,float viewportHeight,float headerHeight,int fontSize,HeroRosterPreferences p,float measuredMetadata=-1)
    {
        if(p.compact)return Math.Max(114,fontSize*5.6f);
        float minimum=Math.Max(measuredMetadata,MetadataHeight(fontSize,p.showClass,p.showDuty,p.showTeam))+Math.Max(108,fontSize*5);
        float desired=Math.Max(minimum,width*1.6f);
        // The first complete row fits whenever the viewport can hold its readable minimum.
        float available=viewportHeight-headerHeight-24;
        return available>=minimum ? Math.Min(desired,available) : minimum;
    }
}
