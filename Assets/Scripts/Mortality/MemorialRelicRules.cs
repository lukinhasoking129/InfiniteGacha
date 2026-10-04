using System;

public static class MemorialRelicRules
{
    public static void Generate(HeroMemorialRecord record, HeroInstance hero)
    {
        int seed = unchecked(hero.visualSeed ^ 0x570C31 ^ (int)hero.temperament * 7919);
        var random = new DeterministicRandom(seed);
        string id;
        if (Has(hero, HeroAptitudeType.Smithing)) id = "hammer";
        else if (Has(hero, HeroAptitudeType.Carpentry)) id = "carving";
        else if (Has(hero, HeroAptitudeType.Cooking)) id = "cup";
        else if (Has(hero, HeroAptitudeType.Farming)) id = "seedPouch";
        else if (hero.weapon != HeroWeapon.None) id = "weapon";
        else id = random.Range(0, 3) == 0 ? "doll" : hero.temperament == HeroTemperament.Curious ? "notebook" : "pendant";
        record.relicSeed = seed; record.relicId = id;
        record.relicName = GameText.GetSource("memorial.relic." + id + ".name");
        record.relicDescription = GameText.GetSource("memorial.relic." + id + ".description", GameText.Arg("name", hero.displayName));
        ComposedKeepsakeRules.Install(record,hero);
    }
    static bool Has(HeroInstance hero, HeroAptitudeType type) => hero.aptitudes != null && hero.aptitudes.Exists(a => a != null && a.type == type);
}
