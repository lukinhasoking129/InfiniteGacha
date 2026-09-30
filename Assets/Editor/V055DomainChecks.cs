using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class V055DomainChecks
{
    static int checks;
    public static readonly int[] Seeds={55001,95007,210011};
    static void Check(bool value,string reason) { checks++; if(!value) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture(int seed)
    {
        var save=new GameSaveData{worldSeed=seed,randomState=seed,gold=1000,gems=0};
        WorldGenerationRules.UpgradeSave(save); WorldIdentityRules.InitializeNew(save);
        NexusBaseRules.InitializeNewLayout(save); TutorialRules.InitializeNewSave(save);
        WorldIdentityRules.ResolveProcedural(save,TutorialRules.Hero(save));
        FtueRules.InitializeNew(save); save.ftue.skipped=true;
        TutorialRules.Hero(save).appearance=HeroIdentityRules.AppearanceFor(TutorialRules.Hero(save));
        return save;
    }
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
        try {
            WorldContentValidator.ValidateAll(); Generation(); Roles(); Scenes(); MissionContext(); Migration();
            Directory.CreateDirectory("Docs/0.55.0");
            File.WriteAllText("Docs/0.55.0/domain-checks.txt","PASS "+checks+"\nWorld schema 1 / campaign format 41. Local seed channel.\n");
            Debug.Log("V055_DOMAIN_PASS "+checks); EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Generation()
    {
        var tiers=new HashSet<WorldDifficulty>(); var themes=new HashSet<string>();
        for(int seed=1;seed<=200;seed++) {
            var save=Fixture(seed); int rng=save.randomState;
            string identity=JsonUtility.ToJson(save.worldIdentity);
            Check(identity==JsonUtility.ToJson(WorldIdentityRules.Generate(seed)),"World not seed-deterministic");
            Check(save.randomState==rng,"World consumed campaign RNG");
            Check(save.worldIdentity.factions.Select(f=>f.name).Distinct().Count()==3,"Duplicate factions");
            Check(new[]{save.worldIdentity.city,save.worldIdentity.bridge,save.worldIdentity.kingdom,save.worldIdentity.plaza}.Distinct().Count()==4,"Duplicate places");
            tiers.Add(save.worldDifficulty); themes.Add(save.worldIdentity.themeId);
            var copy=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); copy.Upgrade();
            Check(JsonUtility.ToJson(copy.worldIdentity)==identity,"Save re-rolled identity");
            Check(TowerRules.IsSpecialMissionFloor(save,5)==(save.worldIdentity.specialCadence==5) && TowerRules.IsSpecialMissionFloor(save,10),"Wrong world cadence");
            Check(WorldGenerationRules.EnemyHealthPercent(save)==save.worldIdentity.healthPercent && WorldGenerationRules.EnemyAttackPercent(save)==save.worldIdentity.attackPercent && WorldGenerationRules.EnemyCountBonus(save)==save.worldIdentity.countBonus && WorldGenerationRules.DeathRiskModifier(save)==save.worldIdentity.deathModifier,"Difficulty not integrated");
            var floor=TowerRules.Record(save,8,true); string json=JsonUtility.ToJson(floor);
            Check(save.worldIdentity.biomeKeys.Contains(floor.battlefield.ToString()),"Floor biome incoherent");
            TowerRules.EnsureDefinition(save,floor); Check(json==JsonUtility.ToJson(floor),"Replay floor mutated");
            Check(save.randomState==rng,"Floor generation consumed campaign RNG");
        }
        Check(tiers.Count==4 && themes.Count==3,"World sampling missed difficulty/theme");
    }
    static void Roles()
    {
        var encountered=new HashSet<HeroRace>();
        var evidence=new RoleEvidence();
        foreach(var role in WorldContent.Named.roles) {
            var names=new HashSet<string>(); var instanceIds=new HashSet<string>();
            foreach(int seed in Seeds) {
                var save=Fixture(seed); var hero=WorldNamedHeroRules.Resolve(save,role); names.Add(hero.displayName); encountered.Add(hero.race);
                instanceIds.Add(hero.instanceId);
                evidence.values.Add(new RoleSample{seed=seed,world=save.worldName,theme=save.worldIdentity.themeId,role=role.id,name=hero.displayName,culture=hero.worldCultureId,race=hero.race,stars=hero.starGrade,heroClass=hero.heroClassName,biography=hero.background,visualSlot=role.visualSlot,voiceSlot=role.voiceSlot});
                Check(hero.namedRoleId==role.id && hero.role==role.role && hero.starGrade==role.stars && hero.gender==role.gender,"Role signature lost");
                Check(hero.strength==role.strength && hero.intelligence==role.intelligence && hero.resistance==role.resistance && hero.agility==role.agility,"Role stats changed by world");
                Check(hero.heroClassName==GameText.Get(role.classKey) && hero.background==WorldIdentityRules.Text(save,role.storyKey,hero),"Class/story not resolved");
                Check(save.worldIdentity.races.Contains(hero.race) && !hero.background.Contains("{") && !hero.appearance.Contains("{"),"Incoherent or unresolved role");
                Check(JsonUtility.ToJson(hero)==JsonUtility.ToJson(WorldNamedHeroRules.Resolve(save,role)),"Named identity not deterministic");
                Check(!string.IsNullOrEmpty(role.visualSlot) && role.visualSlot==role.voiceSlot,"Slots not stable");
            }
            Check(names.Count==3,"Named hero did not vary by world");
            Check(instanceIds.Count==3,"Portrait/instance ids collide across worlds");
        }
        Check(encountered.Count>=3,"No racial variation across sample worlds");
        Directory.CreateDirectory("Docs/0.55.0"); File.WriteAllText("Docs/0.55.0/roles-three-worlds.json",JsonUtility.ToJson(evidence,true));
        foreach(int seed in Seeds) {
            var save=Fixture(seed); int rng=save.randomState;
            var banner=WorldNamedHeroRules.Featured(save);
            Check(banner.stars<=5,"Banner advertises unavailable rarity");
            bool found=false;
            for(int i=0;i<100 && !found;i++) {
                var hero=new HeroInstance{instanceId="pull"+i,visualSeed=i+50,starGrade=banner.stars,role=banner.role};
                WorldIdentityRules.ResolveProcedural(save,hero); WorldNamedHeroRules.Apply(save,hero,i);
                found=!string.IsNullOrEmpty(hero.namedRoleId);
                Check(save.randomState==rng,"Named selection consumed campaign RNG");
            }
            Check(found,"Featured role unreachable");
        }
    }
    public static void PrepareScene(GameSaveData save,StorySceneDefinition scene,HeroInstance hero)
    {
        save.highestTowerFloor=scene.floor>0 ? scene.floor : Math.Max(8,scene.minFloor);
        if(!string.IsNullOrEmpty(scene.requiresScene) && !save.story.completed.Contains(scene.requiresScene)) save.story.completed.Add(scene.requiresScene);
        hero.isAlive=scene.trigger!="named_death"; if(!hero.isAlive) hero.deathFloor=8;
    }
    static void Scenes()
    {
        foreach(int seed in Seeds) {
            var save=Fixture(seed); var hero=WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[0]); save.heroes.Add(hero);
            foreach(var scene in WorldContent.Story.scenes) {
                PrepareScene(save,scene,hero); int rng=save.randomState;
                Check(WorldStoryRules.Queue(save,scene.trigger,save.highestTowerFloor,hero),"Scene not queueable: "+scene.id);
                Check(WorldStoryRules.BeginPending(save),"Pending scene not playable");
                Check(!WorldStoryRules.CurrentText(save).Contains("{"),"Scene unresolved names");
                string world=JsonUtility.ToJson(save.worldIdentity);
                var roundtrip=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); roundtrip.Upgrade();
                Check(roundtrip.story.activeScene==scene.id && WorldStoryRules.CurrentText(roundtrip)==WorldStoryRules.CurrentText(save),"Scene resume broken");
                Check(WorldStoryRules.Next(save),"Second line missing");
                var recipient=hero.isAlive?hero:WorldStoryRules.Leader(save); int trust=recipient.trust,approval=recipient.masterApproval;
                Check(WorldStoryRules.Complete(save,"listen"),"Choice rejected");
                Check(recipient.trust==Math.Min(100,trust+3) && recipient.masterApproval==Math.Min(100,approval+2),"Choice has no real social effect");
                Check(!WorldStoryRules.Complete(save,"listen") && !WorldStoryRules.Queue(save,scene.trigger,save.highestTowerFloor,hero),"Scene/choice applied twice");
                Check(save.randomState==rng && JsonUtility.ToJson(save.worldIdentity)==world,"Dialogue rerolled campaign/world");
                if(scene.trigger=="named_death") Check(save.story.memorials.Count==1 && save.story.memorials[0].name==hero.displayName && !hero.isAlive,"Memorial resurrected/lost role");
            }
        }
        var skipped=Fixture(1000); var person=WorldNamedHeroRules.Resolve(skipped,WorldContent.Named.roles[0]); skipped.heroes.Add(person);
        int before=person.trust; WorldStoryRules.Queue(skipped,"first_named",0,person); WorldStoryRules.BeginPending(skipped);
        Check(WorldStoryRules.Complete(skipped) && person.trust==before,"Skip changes favorability");
        var future=Fixture(1001); string original=JsonUtility.ToJson(future.worldIdentity); future.worldIdentityVersion=99;
        WorldIdentityRules.Upgrade(future); Check(JsonUtility.ToJson(future.worldIdentity)==original && !WorldIdentityRules.IsGenerated(future),"Unknown schema discarded");
    }
    static void Migration()
    {
        Check(GameSaveData.LatestVersion==GameSaveService.CurrentSaveVersion,"Save version contract mismatch");
        // The account on disk may already be a generated world. A historical
        // migration test must use a historical fixture, never infer its schema
        // from the player's current save.
        var fixture=Fixture(550055); fixture.Upgrade();
        fixture.worldIdentityVersion=0; fixture.worldIdentity=null;
        fixture.worldName="Mundo legado de teste"; fixture.story=null;
        string bytes=JsonUtility.ToJson(fixture);
        var prior=JsonUtility.FromJson<GameSaveData>(bytes);
        string heroes=JsonUtility.ToJson(new Heroes{values=prior.heroes}),items=JsonUtility.ToJson(new Items{values=prior.equipmentInventory});
        string floors=JsonUtility.ToJson(new Floors{values=prior.towerFloorRecords}),replays=JsonUtility.ToJson(new Replays{values=prior.missionReplays});
        int gold=prior.gold,gems=prior.gems,pity=prior.advancedPullsSinceLegendary,rng=prior.randomState,highest=prior.highestTowerFloor;
        string name=prior.worldName; prior.Upgrade();
        Check(!WorldIdentityRules.IsGenerated(prior) && prior.worldIdentity.legacy && prior.worldName==name,"Previous campaign renamed");
        Check(prior.gold==gold && prior.gems==gems && prior.advancedPullsSinceLegendary==pity && prior.randomState==rng && prior.highestTowerFloor==highest,"Previous balances/progression/RNG changed");
        Check(JsonUtility.ToJson(new Heroes{values=prior.heroes})==heroes && JsonUtility.ToJson(new Items{values=prior.equipmentInventory})==items,"Previous characters/items changed");
        Check(JsonUtility.ToJson(new Floors{values=prior.towerFloorRecords})==floors && JsonUtility.ToJson(new Replays{values=prior.missionReplays})==replays,"Previous floors/replays changed");
        Check(bytes==JsonUtility.ToJson(fixture),"Migration mutated source fixture");
    }
    static void MissionContext()
    {
        foreach(int seed in Seeds) {
            var save=Fixture(seed); var hero=WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[0]);
            var run=MissionSimulation.Create(new[]{hero},seed,10,save);
            Check(run.enemyFactionName==save.worldIdentity.factions[0].name && run.primaryObjectiveText.Contains(save.worldIdentity.pantheon),"World names not linked to mission");
            Check(!run.primaryObjectiveText.Contains("Deusas Gêmeas") && !MissionSimulation.IsValemuralDefense(run),"Original world entered legacy story/IP");
            string json=JsonUtility.ToJson(run); var copy=JsonUtility.FromJson<MissionRun>(json);
            Check(WorldStoryRules.MissionIdentity(copy.specialMissionId).worldName==save.worldName && MissionReplayRules.Checksum(copy)==MissionReplayRules.Checksum(run),"World mission snapshot not preserved");
            string person=JsonUtility.ToJson(WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[0])),world=JsonUtility.ToJson(save.worldIdentity),floor=JsonUtility.ToJson(TowerRules.Record(save,8,true));
            GameText.SetLocale("en",false);
            Check(JsonUtility.ToJson(WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[0]))==person,"Locale changes persisted person");
            var english=Fixture(seed);
            Check(JsonUtility.ToJson(english.worldIdentity)==world && JsonUtility.ToJson(TowerRules.Record(english,8,true))==floor,"Locale changes seed/world/floor");
            GameText.SetLocale("pt-BR",false);
            Check(save.randomState==seed,"Names consumed campaign RNG");
        }
    }
    [Serializable] sealed class Heroes { public List<HeroInstance> values; }
    [Serializable] sealed class Items { public List<EquipmentInstance> values; }
    [Serializable] sealed class Floors { public List<TowerFloorRecord> values; }
    [Serializable] sealed class Replays { public List<MissionReplayRecord> values; }
    [Serializable] sealed class RoleEvidence { public List<RoleSample> values=new List<RoleSample>(); }
    [Serializable] sealed class RoleSample { public int seed,stars; public HeroRace race; public string world,theme,role,name,culture,heroClass,biography,visualSlot,voiceSlot; }
}
