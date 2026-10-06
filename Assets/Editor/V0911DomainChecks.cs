using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V0911DomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunChecks()
    {
        checks=0;
        foreach(var width in new[]{1366f,1920f,2520f,3840f})
        {
            float available=width*.95f-36;
            Check(HeroRosterLayout.SummaryWidth(available)<=available*.30f,"Summary steals collection width "+width);
            foreach(int font in new[]{17,21,32})foreach(int size in new[]{0,1,2})
            {
                var p=new HeroRosterPreferences{size=size};
                float collection=available-HeroRosterLayout.SummaryWidth(available)-56;
                int columns=HeroRosterLayout.Columns(collection,size,font,false);
                float card=(collection-14*(columns-1))/columns;
                float minimum=HeroRosterLayout.MetadataHeight(font,true,true,true)+Mathf.Max(108,font*5);
                float height=HeroRosterLayout.CardHeight(card,700,50,font,p);
                Check(columns>=1 && card>0,"Invalid grid");
                Check(height>=minimum && height+50+24<=700,"First complete row cannot fit when space exists");
                Check(HeroRosterLayout.CardHeight(card,120,50,font,p)>=minimum,"Small viewport silently clips metadata");
            }
        }
        Check(HeroRosterLayout.Columns(1200,1,21,false)>=5,"Medium collection should show five columns at 1200 units");
        Check(HeroRosterLayout.UseDrawer(1000,21,false) && HeroRosterLayout.UseDrawer(1800,21,true),"Adaptive drawer missing");
        Check(!HeroRosterLayout.UseDrawer(1600,21,false),"Desktop summary unnecessarily hidden");
        foreach(int number in new[]{1,2,3,4,5})
        {
            Check(HeroRosterLayout.IsDefaultTeamName("Equipe "+number,number),"Duplicate PT default label");
            Check(HeroRosterLayout.IsDefaultTeamName("Team "+number,number),"Duplicate EN default label");
            Check(!HeroRosterLayout.IsDefaultTeamName("Aurora "+number,number),"Custom team name suppressed");
        }
        var legacy=JsonUtility.FromJson<HeroRosterPreferences>("{\"schemaVersion\":1,\"size\":2,\"showDuty\":true}");legacy.Normalize();
        Check(!legacy.collapseSummary && legacy.size==2,"Additive preferences reset old layout");
        legacy.collapseSummary=true;Check(legacy.SaveView("Compacta"),"Cannot save collapsed summary");legacy.RestoreDefault();legacy.LoadView(legacy.savedViews[0]);
        Check(legacy.collapseSummary && legacy.size==2,"Named view loses summary preference");
        var restored=JsonUtility.FromJson<HeroRosterPreferences>(JsonUtility.ToJson(legacy));restored.Normalize();
        Check(restored.collapseSummary && restored.savedViews.Count==1,"Preference persistence failed");
        legacy.RestoreDefault();Check(!legacy.collapseSummary,"Restore default leaves summary collapsed");
        var fixture=V091DomainChecks.Fixture(50);int rng=fixture.randomState;string before=JsonUtility.ToJson(fixture);
        var query=new HeroRosterQuery();query.Fill(fixture.heroes,fixture,legacy);
        foreach(var hero in fixture.heroes)
        {
            string photograph=HeroPortraitRevision.FileName(hero,true);
            legacy.size=(legacy.size+1)%3;legacy.collapseSummary=!legacy.collapseSummary;
            query.Fill(fixture.heroes,fixture,legacy);
            Check(HeroPortraitRevision.FileName(hero,true)==photograph,"Layout invalidates the fixed photograph");
        }
        Check(rng==fixture.randomState && before==JsonUtility.ToJson(fixture),"Presentation changed campaign or heroes");
        foreach(var entry in GameText.ReadDocument("pt-BR").entries)
            if(entry.key.StartsWith("roster91."))Check(GameText.HasKey(entry.key,"en"),"Missing EN "+entry.key);
        Directory.CreateDirectory("Docs/0.91.1");File.WriteAllText("Docs/0.91.1/domain-result.txt","PASS "+checks+"\nGeometry, additive preference roundtrip, immutable fixture/portrait revision. Not visual acceptance.");
        Debug.Log("V0911_DOMAIN_PASS "+checks);
    }
    public static void RunBatch()
    {try{RunChecks();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
}
