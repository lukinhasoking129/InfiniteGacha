using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V073DomainChecks
{
    static int checks;
    static readonly List<string> layout = new List<string> { "scenario,step,id,x,z,rotation,plans" };
    static void Check(bool condition, string message) { checks++; if (!condition) throw new InvalidOperationException(message); }
    public static GameSaveData Fixture()
    {
        var save = V059DomainChecks.Fixture(); save.nexusBuildings.Clear();
        V059DomainChecks.Add(save, NexusBuildingType.NexusCore, 0, 0, 3);
        V059DomainChecks.Add(save, NexusBuildingType.TowerGate, 0, 9);
        save.facilityPerformanceResearchLevel = 2; save.settlement.accountLevel = 1;
        save.settlement.minimumBuildRadius = 7; save.tutorialCompleted = true;
        if (save.ftue != null) save.ftue.skipped = true;
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated session required");
            checks = 0; var watch = Stopwatch.StartNew();
            Adjacency(); Sequences(); FailureAndManual(); DeterminismAndMigration();
            watch.Stop(); Directory.CreateDirectory("Docs/0.73.0");
            File.WriteAllLines("Docs/0.73.0/automatic-layouts.csv", layout);
            File.WriteAllText("Docs/0.73.0/fusion-domain-checks.txt", "PASS " + checks + "\nElapsed total domain ms: " + watch.ElapsedMilliseconds + "\nGeometry only; not a GPU/FPS measurement.\n");
            UnityEngine.Debug.Log("V073_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Adjacency()
    {
        for (int rotation = 0; rotation < 4; rotation++)
        {
            var s = Fixture(); var root = V059DomainChecks.Add(s, NexusBuildingType.Forge, -3, -3, 2);
            var smith = V059DomainChecks.Add(s, NexusBuildingType.Smithy, -2, -3);
            var carp = V059DomainChecks.Add(s, NexusBuildingType.Carpentry, -1, -3);
            var reinforce = V059DomainChecks.Add(s, NexusBuildingType.ReinforcementFacility, -1, -2);
            root.rotationQuarterTurns = smith.rotationQuarterTurns = carp.rotationQuarterTurns = reinforce.rotationQuarterTurns = rotation;
            Check(NexusBaseRules.FacilitiesDirectlyLinked(root, smith), "central-annex edge");
            Check(NexusBaseRules.FacilitiesDirectlyLinked(smith, carp), "annex-annex edge");
            Check(!NexusBaseRules.FacilitiesDirectlyLinked(root, carp) && NexusBaseRules.AnnexConnected(s, carp), "central-annex-annex chain");
            Check(NexusBaseRules.CanFuseEquipmentWorkshop(s, root.instanceId, out _), "complete chain cannot fuse");
            Check(NexusBaseRules.TryFuseEquipmentWorkshop(s, root.instanceId, out _), "chain fusion rejected");
            Check(s.nexusBuildings.Count == 3 && NexusBaseRules.FindFirst(s, NexusBuildingType.EquipmentWorkshop) != null, "fusion did not consume parts");
        }
        var corner = Fixture(); var a = V059DomainChecks.Add(corner, NexusBuildingType.Forge, -3, -3, 2);
        var b = V059DomainChecks.Add(corner, NexusBuildingType.Smithy, -2, -2);
        Check(!NexusBaseRules.FacilitiesDirectlyLinked(a, b) && !NexusBaseRules.AnnexConnected(corner,b), "diagonal counted as edge");
        b.gridZ = -3; b.type = NexusBuildingType.Inn;
        Check(!NexusBaseRules.FacilitiesDirectlyLinked(a, b), "unrelated facility used as bridge");
        b.type = NexusBuildingType.AlchemyLaboratory;
        Check(!NexusBaseRules.FacilitiesDirectlyLinked(a, b), "magic/equipment networks mixed");
        b.type = NexusBuildingType.Smithy;
        Check(!NexusBaseRules.CanFuseEquipmentWorkshop(corner, a.instanceId, out _), "incomplete recipe fused");
        var isolated = V059DomainChecks.Add(corner,NexusBuildingType.Carpentry,3,-3);
        Check(!NexusBaseRules.AnnexConnected(corner, isolated), "remote annex counted as connected");
        var magic = Fixture(); var research = V059DomainChecks.Add(magic,NexusBuildingType.MagicResearchLaboratory,-3,-3,2);
        var alchemy = V059DomainChecks.Add(magic,NexusBuildingType.AlchemyLaboratory,-3,-4);
        var library = V059DomainChecks.Add(magic,NexusBuildingType.Library,-3,-5);
        Check(NexusBaseRules.FacilitiesDirectlyLinked(research,alchemy) && NexusBaseRules.FacilitiesDirectlyLinked(alchemy,library), "even footprint chain");
        Check(!NexusBaseRules.FacilitiesDirectlyLinked(research,library) && NexusBaseRules.CanFuseMagicHall(magic,research.instanceId,out _), "magic chain cannot fuse");
        Check(NexusBaseRules.TryFuseMagicHall(magic,research.instanceId,out _), "magic fusion failed");
    }
    static void Sequences()
    {
        string[] others = {"Inn","Altar","Temple","TrainingGround","TacticsRoom","MemoryHall","route-observatory"};
        string[] parts = {"Smithy","Carpentry","ReinforcementFacility"};
        for (int order=0;order<12;order++)
        {
            var s=Fixture(); var root=V059DomainChecks.Add(s,NexusBuildingType.Forge,-3,-3,1);
            Check(NexusBaseRules.FusionReservations(s).Count==1,"level1 root not reserved"); root.level=2;
            for(int step=0;step<others.Length;step++)
            {
                string id=others[(step+order)%others.Length];
                Check(NexusBaseRules.TryPlaceAutomatically(s,id,out var b,out string reason),"automatic "+id+": "+reason);
                var plans=NexusBaseRules.FusionReservations(s);
                Check(plans.Exists(p=>p.rootId==root.instanceId),"unrelated construction blocked future equipment fusion");
                layout.Add(order+","+step+","+id+","+b.gridX+","+b.gridZ+","+b.rotationQuarterTurns+","+plans.Count);
            }
            Check(NexusBaseRules.TryPlaceAutomatically(s,"MagicResearchLaboratory",out var research,out _),"new magic root with full reserve"); research.level=2;
            Check(NexusBaseRules.FusionReservations(s).Count==2,"overlapping reservations for both complexes");
            for(int step=0;step<parts.Length;step++)
            {
                string id=parts[(step+order)%parts.Length];
                Check(NexusBaseRules.TryPlaceAutomatically(s,id,out var b,out string reason),"reserved annex "+id+": "+reason);
                Check(NexusBaseRules.AnnexConnected(s,b)&&NexusBaseRules.FusionReservations(s).Count==2,"annex breaks reserved future");
            }
            Check(NexusBaseRules.TryPlaceAutomatically(s,"Library",out var lib,out _),"library reserved slot");
            Check(NexusBaseRules.TryPlaceAutomatically(s,"AlchemyLaboratory",out var alc,out _),"alchemy reserved slot");
            Check(NexusBaseRules.AnnexConnected(s,lib)&&NexusBaseRules.AnnexConnected(s,alc),"magic annexes disconnected");
            Check(NexusBaseRules.CanFuseEquipmentWorkshop(s,root.instanceId,out _)&&NexusBaseRules.CanFuseMagicHall(s,research.instanceId,out _),"geometric viability not enough to actually fuse");
            Check(NexusBaseRules.TryFuseEquipmentWorkshop(s,root.instanceId,out _)&&NexusBaseRules.TryFuseMagicHall(s,research.instanceId,out _),"automatic complexes do not fuse");
            Check(NexusBaseRules.FusionReservations(s).Count==0,"ghost reserve remained after fusion");
        }
        // Multiple unlocked sections and larger rotated parts are checked by placing their full footprints.
        var multi=Fixture();multi.settlement.accountLevel=4;
        var first=V059DomainChecks.Add(multi,NexusBuildingType.Forge,0,20,2);
        var second=V059DomainChecks.Add(multi,NexusBuildingType.MagicResearchLaboratory,20,0,2);second.rotationQuarterTurns=1;
        Check(NexusBaseRules.FusionReservations(multi).Count==2,"extra sections ignored");
        foreach(string id in new[]{"Inn","Altar","Temple","TacticsRoom","MemoryHall"})
            Check(NexusBaseRules.TryPlaceAutomatically(multi,id,out _,out _),"multi-section automatic placement");
        Check(NexusBaseRules.FusionReservations(multi).Exists(p=>p.rootId==first.instanceId)&&NexusBaseRules.FusionReservations(multi).Exists(p=>p.rootId==second.instanceId),"multi-section reserve lost");
        foreach(string id in new[]{"ReinforcementFacility","Carpentry","Smithy","AlchemyLaboratory","Library"})
            Check(NexusBaseRules.TryPlaceAutomatically(multi,id,out var annex,out _)&&NexusBaseRules.AnnexConnected(multi,annex),"multi-section annex cannot be built: "+id);
        Check(NexusBaseRules.TryFuseEquipmentWorkshop(multi,first.instanceId,out _)&&NexusBaseRules.TryFuseMagicHall(multi,second.instanceId,out _),"multi-section promised fusion not executable");
    }
    static void FailureAndManual()
    {
        var s=Fixture();var root=V059DomainChecks.Add(s,NexusBuildingType.Forge,-3,-3,2);
        string before=JsonUtility.ToJson(s);
        for(int i=0;i<3;i++)NexusBaseRules.FusionReservations(s);
        Check(before==JsonUtility.ToJson(s),"planning mutates save");
        // Manual placement remains the player's decision; do not retrofit reservations into old layouts.
        Check(NexusBaseRules.TryPlace(s,"Inn",-2,-2,0,out _,out _),"manual placement changed");
        Check(!NexusBaseRules.FusionReservations(s).Exists(p=>p.rootId==root.instanceId),"blocked existing footprint claimed viable");
        Check(NexusBaseRules.TryPlaceAutomatically(s,"Altar",out _,out _),"legacy blocked root prevents all construction");
        Check(!NexusBaseRules.TryAutomaticPosition(null,"Inn",out _,out _,out _)&&!NexusBaseRules.TryAutomaticPosition(s,"missing",out _,out _,out _),"invalid input throws/succeeds");
        var full=Fixture();
        for(int z=-7;z<=7;z++)for(int x=-7;x<=7;x++)
            if(SettlementRules.SectionAt(full,x,z)>=0&&!full.nexusBuildings.Any(b=>NexusBaseRules.OccupiesCell(b,x,z)))
                V059DomainChecks.Add(full,NexusBuildingType.Garden,x,z);
        before=JsonUtility.ToJson(full);
        Check(!NexusBaseRules.TryPlaceAutomatically(full,"Altar",out _,out string reason)&&reason==GameText.Get("settlement.noFusionSafeSpace"),"full base placement did not fail clearly");
        Check(before==JsonUtility.ToJson(full),"failed position spent resources/sequence");
        var locked=Fixture();locked.facilityPerformanceResearchLevel=0;
        root=V059DomainChecks.Add(locked,NexusBuildingType.Forge,-3,-3,2);
        Check(NexusBaseRules.TryPlace(locked,"Inn",99,99,3,out var auto,out _)&&auto.gridX!=99,"locked customizer bypasses automatic planner");
        Check(NexusBaseRules.FusionReservations(locked).Count==1,"locked auto loses reserve");
        var unknown=Fixture();V059DomainChecks.Add(unknown,NexusBuildingType.Forge,-3,-3,2);
        var orphan=V059DomainChecks.Add(unknown,NexusBuildingType.Custom,5,0);orphan.contentId="future-definition";
        Check(NexusBaseRules.FusionReservations(unknown).Count==1,"orphan data crashed planner");
    }
    static void DeterminismAndMigration()
    {
        var s=Fixture(); V059DomainChecks.Add(s,NexusBuildingType.Forge,-3,-3,2);
        string before=JsonUtility.ToJson(s); int rng=s.randomState;
        NexusBaseRules.TryAutomaticPosition(s,"Inn",out int x,out int z,out int r);
        var copy=JsonUtility.FromJson<GameSaveData>(before);copy.Upgrade();
        Check(NexusBaseRules.TryAutomaticPosition(copy,"Inn",out int xx,out int zz,out int rr)&&x==xx&&z==zz&&r==rr,"reload changed automatic plan");
        Check(JsonUtility.ToJson(s)==before&&s.randomState==rng&&GameSaveData.LatestVersion==46,"planner/schema changed campaign");
        string rootPath=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low/DefaultCompany/InfiniteGacha/";
        foreach(string name in new[]{"infinite_gacha_save.json","infinite_gacha_save.backup.json"})
        {
            string path=Path.Combine(rootPath,name);if(!File.Exists(path))continue;
            var personal=JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));personal.Upgrade();before=JsonUtility.ToJson(personal);
            NexusBaseRules.FusionReservations(personal);NexusBaseRules.TryAutomaticPosition(personal,"Inn",out _,out _,out _);
            Check(before==JsonUtility.ToJson(personal),"personal clone lost buildings/progress");
        }
    }
}
