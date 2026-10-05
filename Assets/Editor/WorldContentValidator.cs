using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Same validation gate on Windows/Android/iOS; never generates or writes a campaign.
public sealed class WorldContentValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 55;
    public void OnPreprocessBuild(BuildReport report) => ValidateAll();
    static void Require(bool value,string reason) { if(!value) throw new BuildFailedException("P17: "+reason); }
    static void Key(string key) => Require(GameText.HasKey(key,"pt-BR") && GameText.HasKey(key,"en"),"missing text: "+key);
    static void Bank(string[] bank,string label)
    {
        Require(bank != null && bank.Length>0,"empty bank "+label);
        var unique=new HashSet<string>(StringComparer.Ordinal);
        foreach(string name in bank) Require(!string.IsNullOrWhiteSpace(name) && unique.Add(name),"duplicate/empty "+label);
    }
    [MenuItem("Infinite Gacha/Worlds/Validate content")]
    public static void ValidateAll()
    {
        WorldContent.Reload();
        for(int i=0;i<3;i++) Key("world.statue."+i);
        var data=WorldContent.Generation;
        WorldEncounterContentValidator.Validate();
        Require(data.schemaVersion==1 && data.generatorVersion==1 && data.activeTrack=="B","unsupported schema / IP track (license required for A)");
        Bank(data.worldPrefixes,"world prefixes"); Bank(data.worldSuffixes,"world suffixes");
        Bank(data.placePrefixes,"places"); Bank(data.placeSuffixes,"place suffixes");
        Bank(data.factionPrefixes,"factions"); Bank(data.factionSuffixes,"faction suffixes");
        Bank(data.pantheons,"pantheons"); Bank(data.nobleTitles,"nobility");
        Bank(data.cityArchetypes,"city archetypes"); Bank(data.kingdomArchetypes,"kingdom archetypes");
        Require(data.placePrefixes.Length*data.placeSuffixes.Length>=4 && data.factionPrefixes.Length*data.factionSuffixes.Length>=3,"insufficient unique names");
        var ids=new HashSet<string>(); var races=new HashSet<HeroRace>();
        Require(data.cultures != null && data.cultures.Length==8,"cultures missing");
        foreach(var culture in data.cultures) {
            Require(ids.Add(culture.id) && !string.IsNullOrEmpty(culture.id) && races.Add(culture.race) && Enum.IsDefined(typeof(HeroRace),culture.race) && culture.weight>0,"culture id/race/weight");
            Bank(culture.givenNames,culture.id); Bank(culture.familyNames,culture.id);
            Require(culture.givenNames.Length*culture.familyNames.Length>=12,"insufficient role names"); Key(culture.raceNameKey);
        }
        ids.Clear(); Require(data.themes != null && data.themes.Length>=3,"themes missing");
        foreach(var theme in data.themes) {
            Require(ids.Add(theme.id) && !string.IsNullOrEmpty(theme.id) && theme.weight>0 && ColorUtility.TryParseHtmlString("#"+theme.accentHex.TrimStart('#'),out _),"theme id/color/weight");
            Require(theme.races != null && theme.races.Length>0 && Array.IndexOf(theme.races,HeroRace.Human)>=0,"tutorial race incompatible");
            var seen=new HashSet<HeroRace>(); foreach(var race in theme.races) Require(seen.Add(race) && races.Contains(race),"orphan/duplicate race");
            Bank(theme.biomeKeys,"biomes"); foreach(var biome in theme.biomeKeys) Require(Enum.TryParse<BattlefieldType>(biome,out _),"unknown biome "+biome);
        }
        ids.Clear(); var tiers=new HashSet<WorldDifficulty>();
        Require(data.difficulties != null && data.difficulties.Length==4,"difficulty tiers missing");
        foreach(var tier in data.difficulties) {
            Require(ids.Add(tier.id) && tiers.Add(tier.tier) && Enum.IsDefined(typeof(WorldDifficulty),tier.tier) && tier.weight>0,"difficulty id/weight");
            Require((tier.specialCadence==5 || tier.specialCadence==10) && tier.healthPercent>0 && tier.attackPercent>0 && tier.countBonus>=0 && Math.Abs(tier.deathModifier)<=100,"difficulty range"); Key(tier.nameKey);
        }
        var named=WorldContent.Named; ids.Clear(); int[] byStars=new int[7];
        Require(named.schemaVersion==1 && named.roles != null && named.roles.Length==12 && named.percentWithinRarity>0 && named.percentWithinRarity<=100,"named role schema/count/odds");
        foreach(var role in named.roles) {
            Require(ids.Add(role.id) && !string.IsNullOrWhiteSpace(role.id) && role.stars>=3 && role.stars<=6 && role.strength>0 && role.intelligence>0 && role.resistance>0 && role.agility>0,"role id/stats/rarity");
            Require(Enum.IsDefined(typeof(HeroRole),role.role) && Enum.IsDefined(typeof(HeroGender),role.gender) && Enum.IsDefined(typeof(HeroTemperament),role.personality),"role enum");
            Require(role.visualSlot=="role/"+role.id && role.voiceSlot=="role/"+role.id && role.arcId=="broken-beacons","orphan visual/voice/arc slot");
            Key(role.classKey); Key(role.storyKey); byStars[role.stars]++;
        }
        for(int i=3;i<=6;i++) Require(byStars[i]==3,"three roles per rarity required");
        var story=WorldContent.Story; var scenes=new HashSet<string>();
        var triggers=new HashSet<string>{"first_named","floor_cleared","pre_mission","nexus","refusal","named_death"};
        Require(story.schemaVersion==1 && story.scenes != null && story.scenes.Length==8,"story schema/count");
        foreach(var scene in story.scenes) Require(!string.IsNullOrEmpty(scene.id) && scenes.Add(scene.id),"scene id duplicate");
        foreach(var scene in story.scenes) {
            Require(triggers.Contains(scene.trigger) && scene.floor>=0 && scene.floor<=100 && scene.minFloor>=0 && scene.maxFloor<=100 && scene.minFloor<=scene.maxFloor && (scene.floor==0 || scene.floor>=scene.minFloor && scene.floor<=scene.maxFloor),"impossible trigger/floor");
            Require(string.IsNullOrEmpty(scene.roleId) || ids.Contains(scene.roleId),"orphan scene role");
            Require(scene.lineKeys != null && scene.lineKeys.Length>0 && scene.choices != null && scene.choices.Length>0,"empty scene");
            foreach(var key in scene.lineKeys) Key(key);
            var choices=new HashSet<string>(); foreach(var choice in scene.choices) {
                Require(choices.Add(choice.id) && !string.IsNullOrEmpty(choice.id) && Math.Abs(choice.trustDelta)<=100 && Math.Abs(choice.approvalDelta)<=100,"choice id/range"); Key(choice.textKey);
            }
            var visited=new HashSet<string>{scene.id}; string parent=scene.requiresScene;
            while(!string.IsNullOrEmpty(parent)) {
                Require(scenes.Contains(parent) && visited.Add(parent),"orphan/cyclic scene prerequisite");
                var prerequisite=WorldContent.Scene(parent);
                Require(prerequisite.trigger!="first_named" && prerequisite.trigger!="named_death","hero-specific prerequisite cannot be addressed as scene id");
                parent=prerequisite.requiresScene;
            }
        }
        var floors=new HashSet<int>(); Require(story.floors != null && story.floors.Length==10,"ten narrative floors required");
        foreach(var floor in story.floors) {
            Require(floor.floor>=1 && floor.floor<=10 && floors.Add(floor.floor),"floor id"); Key(floor.titleKey); Key(floor.summaryKey); Key(floor.clueKey);
        }
    }
}
