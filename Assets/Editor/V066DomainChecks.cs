using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V066DomainChecks
{
    static int checks;
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    public static HeroInstance Hero(string id, string name, string demand)
    {
        var hero = new HeroInstance { instanceId=id, displayName=name, profession="Carpinteiro", visualSeed=66001,
            starGrade=1, level=5, isAlive=true, weapon=HeroWeapon.Sword, maxHealth=80, currentHealth=80, attack=10, defense=8, focus=5,
            strength=10, resistance=8, intelligence=5, agility=9, trust=50, leaderTrust=20, masterApproval=31 };
        HeroIdentityRules.UpgradeHero(hero);
        hero.masterApproval=31;hero.deploymentRefusalActive=true;hero.deploymentDemandType=demand;hero.deploymentDemandTarget=53;
        return hero;
    }
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Save isolation required");
            var save=new GameSaveData{worldSeed=66001,tutorialCompleted=true};
            var trust=Hero("trust","Lia","Trust");save.heroes.Add(trust);
            string original=JsonUtility.ToJson(save),before=HeroDemandText.Full(save,trust);
            Check(before.Contains("31/53")&&before.Contains("presente")&&!before.Contains("completar missões"),"Trust progress/action incorrect");
            Check(original==JsonUtility.ToJson(save),"Reading demand changed campaign");
            trust.masterApproval=44;Check(HeroDemandText.Progress(save,trust).Contains("44/53"),"Stale trust cache");
            trust.deploymentDemandText="exige confiança";
            var preset=new PartyPresetState{name="Aurora",heroIds=new List<string>{trust.instanceId},outOfControl=true,
                outOfControlHeroIds=new List<string>{trust.instanceId},outOfControlReason="Atenda às exigências registradas."};
            save.partyPresets.Add(preset);
            Check(HeroDeploymentRules.IsTeamLocked(save,0,out var locked)&&locked.Contains("44/53")&&!locked.Contains("exigências registradas"),"Generic out-of-control with specific demand");
            Check(!HeroDeploymentRules.PrepareTeam(save,0,5,new[]{trust},out _,out var message)&&message.Contains("44/53"),"Prepare lost demand");
            preset.outOfControlHeroIds.Clear();
            Check(HeroDeploymentRules.IsTeamLocked(save,0,out locked)&&locked.Contains("44/53"),"Legacy missing rebel-id list lost demand");
            preset.outOfControlHeroIds.Add(trust.instanceId);
            trust.masterApproval=53;HeroDeploymentRules.ResolveAllTeamControl(save);
            Check(!trust.deploymentRefusalActive&&!preset.outOfControl,"Trust target not resolving as before");
            var rest=Hero("rest","Davi","Rest");rest.fatigue=56;rest.stress=55;rest.trauma=21;rest.deploymentDemandTarget=45;save.heroes.Add(rest);
            Check(HeroDemandText.Full(save,rest).Contains("56/25")&&HeroDemandText.Full(save,rest).Contains("65/45"),"Rest predicate not exact");
            rest.fatigue=25;rest.stress=40;rest.trauma=12;HeroDeploymentRules.ResolveAllTeamControl(save);
            Check(rest.deploymentRefusalActive,"Rest cleared above mental-pressure target");
            rest.stress=39;HeroDeploymentRules.ResolveAllTeamControl(save);Check(!rest.deploymentRefusalActive,"Rest target no longer resolves");
            var train=Hero("train","Nilo","Training");train.trainingSessions=2;train.deploymentDemandTarget=5;save.heroes.Add(train);
            Check(HeroDemandText.Full(save,train).Contains("2/5")&&HeroDemandText.Full(save,train).Contains("Faltam 3"),"Training progress wrong");
            train.trainingSessions=4;HeroDeploymentRules.ResolveAllTeamControl(save);Check(train.deploymentRefusalActive,"Training cleared too soon");
            train.trainingSessions=5;HeroDeploymentRules.ResolveAllTeamControl(save);Check(!train.deploymentRefusalActive,"Training target no longer resolves");
            var rival=Hero("rival","Ivo","Rival");rival.deploymentDemandHeroId=trust.instanceId;save.heroes.Add(rival);
            save.partyHeroIds.Add(rival.instanceId);save.partyHeroIds.Add(trust.instanceId);
            Check(HeroDemandText.Full(save,rival).Contains("Ivo")&&HeroDemandText.Full(save,rival).Contains("Lia")&&HeroDemandText.Full(save,rival).Contains("equipes diferentes"),"Rival separation guidance missing");
            HeroDeploymentRules.ResolveAllTeamControl(save);Check(rival.deploymentRefusalActive,"Rival predicate changed");
            save.partyHeroIds.Remove(rival.instanceId);HeroDeploymentRules.ResolveAllTeamControl(save);Check(!rival.deploymentRefusalActive,"Separated rival still refuses");
            rival.deploymentRefusalActive=true;rival.deploymentDemandType="Rival";rival.deploymentDemandHeroId=trust.instanceId;
            trust.isAlive=false;HeroDeploymentRules.ResolveAllTeamControl(save);Check(!rival.deploymentRefusalActive,"Missing/dead rival no longer resolves");
            var pt=GameText.ReadDocument("pt-BR");var en=GameText.ReadDocument("en");
            foreach(var entry in pt.entries.Where(e=>e.key.StartsWith("campaign66.")||e.key.StartsWith("demand66.")))
            {Check(en.entries.Any(e=>e.key==entry.key),"Missing EN "+entry.key);Check(pt.entries.Count(e=>e.key==entry.key)==1,"Duplicate key "+entry.key);}
            Check(!pt.entries.Any(e=>e.key.StartsWith("campaign66.")&&System.Text.RegularExpressions.Regex.IsMatch(e.text,@"\{context\d+\}")),"Non-semantic template argument");
            Check(CampaignEventText.Present(save,null,"Aline usou Tempestade Celeste.").StartsWith("AÇÃO"),"Ambiguous old action wrongly labelled as a potion/skill");
            trust.deathFloor=12;
            Check(CampaignEventText.Present(save,null,"O memorial de Lia foi registrado no Centro da Cidade.").Contains("12"),"Memorial floor taken from account progress instead of deceased hero");
            Check(CampaignEventText.Present(save,null,"Mestre, relatório sobre Davi: está exausto e precisa descansar antes de outra expedição.").Contains("use Descansar"),"Nested need remained disconnected prose");
            var all=save.heroes.FindAll(h=>h!=null);foreach(var hero in all){hero.deploymentRefusalActive=true;hero.deploymentDemandType="Trust";hero.masterApproval=31;hero.deploymentDemandTarget=53;}
            preset.heroIds=all.ConvertAll(h=>h.instanceId);preset.outOfControlHeroIds=new List<string>(preset.heroIds);preset.outOfControl=true;
            Check(HeroDeploymentRules.IsTeamLocked(save,0,out locked)&&all.TrueForAll(h=>locked.Contains(h.displayName))&&!locked.Contains("exigências registradas"),"Multi-hero control summary omitted known demands");
            var examples=new List<string>{"id,antes,depois"};
            foreach(var item in new[]{
                new[]{"found","Lia encontrou 2 material(is) nos depósitos antigos."},
                new[]{"meal","Lia fez uma boa refeição: moral +4 e estresse reduzido."},
                new[]{"bond","Lia e Ivo compartilharam histórias nas estalagens e ficaram mais próximos."},
                new[]{"argument","Lia e Ivo discutiram durante o treino."},
                new[]{"specialFailure","A missão especial falhou. O vínculo da Estátua das Deusas Gêmeas consumiu todos os integrantes enviados."},
                new[]{"memorial","O memorial de Lia foi registrado no Centro da Cidade."}})
            {
                var run=new MissionRun{floor=5,lastEvent=item[1]};int hash=MissionReplayRules.Checksum(run);
                string after=CampaignEventText.Present(save,run,item[1]);
                Check(after!=item[1]&&!after.Contains("{floor}")&&!after.Contains("{hero}"),"Unresolved contextual event "+item[0]);
                Check(hash==MissionReplayRules.Checksum(run),"Presentation changed replay checksum");
                examples.Add(item[0]+",\""+item[1]+"\",\""+after+"\"");
            }
            string locale=GameText.Locale;
            try
            {
                GameText.SetLocale("en",false);
                Check(HeroDemandText.Progress(save,Hero("en","Lia","Trust")).Contains("Approval"),"Demand hot switch failed");
                string src=CampaignEventText.Source("found",save,null,GameText.Arg("hero","Lia"),GameText.Arg("count",2));
                Check(src=="Lia encontrou 2 material(is) nos depósitos antigos.","Locale changed persisted source");
                Check(CampaignEventText.Present(save,null,src).StartsWith("FIND"),"Event hot switch failed");
                GameText.SetLocale(GameText.PseudoLocale,false);Check(HeroDemandText.Progress(save,Hero("pseudo","Lia","Trust")).StartsWith("[["),"Pseudo-loc missing");
            }
            finally{GameText.SetLocale(locale,false);}
            string personal=Path.Combine(Application.persistentDataPath,"infinite_gacha_save.json");
            if(File.Exists(personal))
            {
                var old=JsonUtility.FromJson<GameSaveData>(File.ReadAllText(personal));
                int gems=old.gems,gold=old.gold,heroes=old.heroes.Count,replays=old.missionReplays.Count;
                old.Upgrade();Check(gems==old.gems&&gold==old.gold&&heroes==old.heroes.Count&&replays==old.missionReplays.Count,"Previous save migration reset progress");
            }
            Check(GameSaveData.LatestVersion==46,"Text raised save schema");
            Directory.CreateDirectory("Docs/0.66.0");File.WriteAllLines("Docs/0.66.0/EVENTOS-ANTES-DEPOIS.csv",examples);
            File.WriteAllText("Docs/0.66.0/domain-checks.txt","PASS "+checks+"\nLive progress, exact predicates, specific out-of-control, source/display templates, locale, replay bytes and old save.\n");
            Debug.Log("V066_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
