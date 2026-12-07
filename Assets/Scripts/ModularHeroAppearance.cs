using UnityEngine;

/// Current 3D description only. Saved biographies and card portraits stay intact.
public static class ModularHeroAppearance
{
    public static bool TryCurrent(HeroInstance hero,out CharacterVisualProfile profile)
    {
        profile=default;
        if(hero==null||!ModularCharacterFactory.Supports(hero.race,hero.weapon,hero.offHandWeapon))return false;
        var kit=ModularCharacterFactory.Definition;if(kit==null)return false;
        profile=CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade);
        // The provided anatomies are human/unmounted only; other species retain
        // their approved legacy presentation and previously recorded prose.
        if(hero.race!=HeroRace.Human)return false;
        if(!ModularHeroContractRules.TryBody(kit,profile.female?kit.female:kit.male,profile,hero.race,false,out var body,out _))return false;
        if(body.appearance==null)return false;profile=body.appearance.Apply(profile,body.id);return true;
    }
    public static string Describe(HeroInstance hero,bool preserveLegacyProse=false)
    {
        if(TryCurrent(hero,out var current))return current.Describe(hero.armor);
        if(preserveLegacyProse||hero==null)return hero?.appearance??string.Empty;
        return ModularCharacterFactory.Supports(hero.race,hero.weapon,hero.offHandWeapon)&&ModularCharacterFactory.Definition!=null?
            CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade).Describe(hero.armor):hero.appearance;
    }
}
