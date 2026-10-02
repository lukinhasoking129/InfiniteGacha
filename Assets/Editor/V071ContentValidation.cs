using System;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V071ContentValidation : IPreprocessBuildWithReport
{
    public int callbackOrder => 90;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var d = JsonUtility.FromJson<ProductionLimitDocument>(UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Content/v1/production-limits.json").text);
        if (d.schemaVersion != 1 || d.workerSkillDivisor < 1 || d.workerSkillBase < 0 || d.materialHeadroom < 0 || d.foodQualityPerRank < 1)
            throw new InvalidOperationException("Invalid production schema/budget");
        var types = new HashSet<int>();
        foreach (int t in d.facilities) if (!types.Add(t) || !Enum.IsDefined(typeof(NexusBuildingType), t)) throw new InvalidOperationException("Duplicate/orphan production facility");
        foreach (var required in new[] {NexusBuildingType.Smithy,NexusBuildingType.Carpentry,NexusBuildingType.EquipmentWorkshop,NexusBuildingType.ReinforcementFacility,NexusBuildingType.AlchemyLaboratory,NexusBuildingType.MagicHall,NexusBuildingType.Refectory})
            if (!types.Contains((int)required)) throw new InvalidOperationException("Missing production facility " + required);
        Curve(d.withoutWorker,10); Curve(d.withWorker,10); Curve(d.manualWithoutWorker,5); Curve(d.manualWithWorker,5);
        for (int i=0;i<10;i++) if (d.withWorker[i]<d.withoutWorker[i]) throw new InvalidOperationException("Worker reduces the base ceiling");
        if (d.withoutWorker[0]+d.manualWithoutWorker[4]>(int)EquipmentRank.D) throw new InvalidOperationException("Level1 without artisan exceeds D");
        var gems=GemIncomeRules.Data;
        if(gems.schemaVersion!=1 || gems.dailyContractBase<0 || gems.dailyContractFloorDivisor<1 || gems.dailyContractMaxExtra<0 || gems.farmGemsPerCycle<1)
            throw new InvalidOperationException("Invalid gem income");
        var ids=new HashSet<string>();
        foreach(var r in gems.accountFeats) if(r.gems<0 || !ids.Add(r.id) || FeatRules.Find(r.id)?.scope!="account") throw new InvalidOperationException("Orphan/duplicate/non-account gem reward");
    }
    static void Curve(int[] values,int count)
    {
        if(values==null || values.Length!=count)throw new InvalidOperationException("Production curve length");
        int previous=-1;foreach(int v in values){if(v<previous || v<0 || v>(int)EquipmentRank.Z)throw new InvalidOperationException("Production curve range/order");previous=v;}
    }
}
