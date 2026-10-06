using System;
using System.Collections.Generic;

// Compiles the real production query/preferences/layout sources without Unity.
// These are view snapshots, not replacement gameplay rules or a mock Unity engine.
public static class ItemCollectionSourceChecks
{
    static int checks;
    static void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
    public static int Main()
    {
        try
        {
            Check(ItemCollectionQuery.Fold("  ÁÇão  ")=="ACAO","Accents/case/trim");
            var shared=new ItemCollectionRow{kind=ItemCollectionKind.Consumable,ownerId="first",team=0,
                carriers=new[]{new ItemCollectionCarrier{heroId="second",team=1,quantity=2}}};
            Check(ItemCollectionQuery.Matches(shared,new ItemCollectionFilter{owner="second",team=1}),"Shared potion carrier filter");
            Check(!ItemCollectionQuery.Matches(shared,new ItemCollectionFilter{owner="missing"}),"Non-carrier included");
            var invalid=new ItemCollectionPreferences();invalid.filter.use=99;invalid.filter.state=99;invalid.Normalize();
            Check(invalid.filter.use==-1&&invalid.filter.state==-1,"Invalid stored preference range");
            foreach(int n in new[]{10,50,200,500})
            {
                var rows=new List<ItemCollectionRow>();
                for(int i=0;i<n;i++)rows.Add(new ItemCollectionRow{id="item"+i.ToString("D4"),name="Lâmina "+i,rank=i%8,modifier=i%4-1,
                    family=i%11+1,kind=ItemCollectionKind.Weapon,quantity=i+1,equipped=i%3==0,retained=i%17==0});
                var p=new ItemCollectionPreferences{grouping=ItemCollectionGrouping.None,order=ItemCollectionOrder.Rank};var q=new ItemCollectionQuery();q.Fill(rows,p);
                Check(q.Results.Count==n,"Dropped unique instances");
                for(int i=1;i<n;i++)Check(q.Results[i-1].rank*4+q.Results[i-1].modifier<=q.Results[i].rank*4+q.Results[i].modifier,"Official rank order");
                foreach(int family in new[]{1,2,5,11}){p.filter.family=family;q.Fill(rows,p);foreach(var r in q.Results)Check(r.family==family,"Combined family filter");}
                p.filter.Clear();p.filter.scope=ItemCollectionScope.Available;q.Fill(rows,p);foreach(var r in q.Results)Check(!r.retained&&!r.equipped,"Unavailable stock");
                p.filter.Clear();Check(p.SaveView("Test"),"Save view");p.filter.rank=5;p.LoadView(p.views[0]);Check(p.filter.rank==-1,"Saved filter alias");
                Check(rows.Count==n,"Source mutated");
            }
            foreach(float width in new[]{640f,960f,1080f,1366f,1920f,2340f,2556f,2520f,3840f})
            foreach(int font in new[]{17,21,25,32})foreach(int size in new[]{0,1,2})
            {
                int columns=ItemCollectionLayout.Columns(width,size,font,false);Check(columns>0,"No columns");
                float cell=(width-12*(columns-1))/columns;Check(cell>0,"Negative cell width");
                float height=ItemCollectionLayout.CellHeight(font,false,true,true);
                Check(height>=font*6.5f,"Metadata budget");Check(ItemCollectionLayout.PoolLimit(600,height,columns)<=columns*8,"Unbounded pool formula");
                Check(ItemCollectionLayout.Columns(width,size,font,true)==1,"Compact columns");
            }
            Console.WriteLine("PASS "+checks+" actual-source query/preferences/layout checks; no Unity serialization/raycast/render/player validation.");return 0;
        }
        catch(Exception e){Console.WriteLine("FAIL "+checks+" "+e);return 1;}
    }
}
