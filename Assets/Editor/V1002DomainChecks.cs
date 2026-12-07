using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

public static class V1002DomainChecks
{
    public static int CheckLayout()
    {
        int count=0;var shown=new List<int>();int[] order={4,0,1,3,2,5,6,7};
        float[] widths={132,120,108,140,104,144,116,228};
        for(int width=320;width<=3840;width+=32)for(int required=-1;required<8;required++)
        {
            int[] before=(int[])order.Clone();
            NexusNavigationLayoutRules.Select(order,widths,width,180,5,required,shown);
            Assert(shown.Contains(4),"Base missing");count++;
            Assert(required<0 || shown.Contains(required),"FTUE missing");count++;
            Assert(new HashSet<int>(shown).Count==shown.Count,"Duplicates");count++;
            Assert(string.Join(",",order)==string.Join(",",before),"Order mutated");count++;
            var desired=new float[shown.Count+1];for(int i=0;i<shown.Count;i++)desired[i]=widths[shown[i]];desired[shown.Count]=180;
            var fitted=NexusNavigationLayoutRules.Fit(desired,width,50);float total=8*(fitted.Length-1);
            foreach(float w in fitted){Assert(w>=50,"Touch width");total+=w;count++;}
            Assert(total<=width+.01f,"Overflow");count++;
        }
        return count;
    }
    static void Assert(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation required");
        int checks=CheckLayout();Directory.CreateDirectory("Docs/0.100.2");
        File.WriteAllText("Docs/0.100.2/domain-result.txt","PASS "+checks+" pure geometry checks. No UI rendering certification.");EditorApplication.Exit(0);
    }
}
