using System;

// Runs the ACTUAL presentation sources, not a copy of their algorithms or a Unity mock.
// Does not exercise Unity serialization, raycasts, rendering or gameplay.
public static class HeroRosterLayoutChecks
{
    static int checks;
    static void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
    public static int Main()
    {
        try
        {
            foreach(float width in new[]{640f,960f,1080f,1280f,1366f,1920f,2340f,2556f,2520f,3840f})
            foreach(int font in new[]{17,21,25,28,32})foreach(int size in new[]{0,1,2})
            foreach(float viewport in new[]{120f,260f,400f,700f,1000f})
            {
                var p=new HeroRosterPreferences{size=size};
                bool drawer=HeroRosterLayout.UseDrawer(width,font,false);
                if(!drawer)Check(HeroRosterLayout.SummaryWidth(width)<=width*.30f,"Summary ratio");
                float available=width-(drawer ? 0 : HeroRosterLayout.SummaryWidth(width))-40;
                int columns=HeroRosterLayout.Columns(available,size,font,false);
                float card=(available-14*(columns-1))/columns;
                float minimum=HeroRosterLayout.MetadataHeight(font,true,true,true)+Math.Max(108,font*5);
                float height=HeroRosterLayout.CardHeight(card,viewport,50,font,p);
                Check(columns>=1 && card>0 && height>=minimum,"Invalid/readability geometry");
                if(viewport>=minimum+74)Check(height+74<=viewport+.01f,"First complete row cut despite space");
                p.compact=true;Check(HeroRosterLayout.Columns(available,size,font,true)==1,"List columns");
                Check(HeroRosterLayout.CardHeight(card,viewport,50,font,p)>=114,"List height");
                Check(HeroRosterLayout.UseDrawer(width,font,true),"Touch summary must be adaptive");
            }
            for(int team=1;team<=5;team++)
            {
                Check(HeroRosterLayout.IsDefaultTeamName("Equipe "+team,team),"PT duplicate");
                Check(HeroRosterLayout.IsDefaultTeamName("Team "+team,team),"EN duplicate");
                Check(!HeroRosterLayout.IsDefaultTeamName("Aurora "+team,team),"Custom label removed");
            }
            var preferences=new HeroRosterPreferences{size=2,collapseSummary=true};
            preferences.filter.search="Álvaro";
            Check(preferences.SaveView("Minha vista"),"Save view");preferences.RestoreDefault();
            Check(!preferences.collapseSummary && preferences.savedViews.Count==1,"Default reset");
            preferences.LoadView(preferences.savedViews[0]);
            Check(preferences.collapseSummary && preferences.size==2 && preferences.filter.search=="Álvaro","Saved view roundtrip");
            preferences.filter.search="Changed";Check(preferences.savedViews[0].filter.search=="Álvaro","Saved query shares mutable reference");
            preferences.Normalize();Check(preferences.schemaVersion==1,"Presentation schema unexpectedly changed");
            Console.WriteLine("PASS "+checks+" checks of actual layout/preferences sources. Not Unity, capture, gameplay or FPS validation.");
            return 0;
        }
        catch(Exception e){Console.WriteLine("FAIL "+e);return 1;}
    }
}
