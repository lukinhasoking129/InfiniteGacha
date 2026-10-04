using System;

public static class ComposedKeepsakeRules
{
    public static void Install(HeroMemorialRecord record,HeroInstance hero)
    {
        if(hero.compositionVersion<=0||record.relicCompositionVersion>0)return;
        var rng=ComposedIdentityRules.Channel(record.relicSeed,"relic");var d=CompositionContent.Data;
        record.relicCompositionVersion=1;record.relicWord=ComposedIdentityRules.Word(rng,hero.race);
        record.relicMark=rng.Pick(d.relicMarks);record.relicMemory=rng.Pick(d.relicMemories);record.relicPromise=rng.Pick(d.relicPromises);
        record.relicName=Name(record,true);record.relicDescription=Description(record,true);
    }
    public static string Name(HeroMemorialRecord r,bool source=false)
    {
        string baseName=source?GameText.GetSource("memorial.relic."+r.relicId+".name"):GameText.Get("memorial.relic."+r.relicId+".name");
        if(r.relicCompositionVersion<=0)return baseName;
        return CompositionContent.Text("relic.name",source,GameText.Arg("base",baseName),GameText.Arg("word",r.relicWord),GameText.Arg("mark",CompositionContent.Text("mark."+r.relicMark,source)));
    }
    public static string Description(HeroMemorialRecord r,bool source=false)
    {
        string original=source?GameText.GetSource("memorial.relic."+r.relicId+".description",GameText.Arg("name",r.name)):GameText.Get("memorial.relic."+r.relicId+".description",GameText.Arg("name",r.name));
        if(r.relicCompositionVersion<=0)return original;
        return CompositionContent.Text("relic.description",source,GameText.Arg("base",original),GameText.Arg("word",r.relicWord),
            GameText.Arg("mark",CompositionContent.Text("mark."+r.relicMark,source)),GameText.Arg("memory",CompositionContent.Text("memory."+r.relicMemory,source)),GameText.Arg("promise",CompositionContent.Text("promise."+r.relicPromise,source)));
    }
    public static void InstallEquipment(EquipmentInstance item,GameSaveData save)
    {
        if(item==null||item.compositionVersion>0)return;
        var rng=ComposedIdentityRules.Channel(item.appearanceSeed,"item-name");item.compositionVersion=1;
        string word=ComposedIdentityRules.Word(rng,HeroRace.Human)+" "+ComposedIdentityRules.Word(rng,HeroRace.Human);
        item.displayName=CompositionContent.Text("item.name",true,GameText.Arg("base",item.displayName),GameText.Arg("word",word));
        // No invented material/shape: renderer descriptors and special effects remain unchanged.
        item.description=CompositionContent.Text("item.memory",true,GameText.Arg("place",save?.worldIdentity?.kingdom??save?.worldName??""),
            GameText.Arg("word",word),GameText.Arg("memory",CompositionContent.Text("memory."+rng.Pick(CompositionContent.Data.relicMemories))),GameText.Arg("effect",item.description??item.specialEffectDescription??""));
    }
    public static void InstallCraftResult(EquipmentCraftingResult result,GameSaveData save)
    {
        if(result?.item==null)return;string previous=result.item.displayName;
        InstallEquipment(result.item,save);
        if(!string.IsNullOrEmpty(previous)&&result.message!=null)result.message=result.message.Replace(previous,result.item.displayName);
    }
}
