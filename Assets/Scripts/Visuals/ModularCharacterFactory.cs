using UnityEngine;

public static class ModularCharacterFactory
{
    static ModularCharacterDefinition cached;
    public static bool UseLegacyForComparison;
    public static ModularCharacterDefinition Definition => cached != null ? cached : cached=Resources.Load<ModularCharacterDefinition>("VisualDefinitions/ManhwaSlice");
    public static bool Supports(HeroRace race,HeroWeapon weapon,HeroWeapon offhand)
    {
        return Supports(race,weapon,offhand,false);
    }
    public static bool Supports(HeroRace race,HeroWeapon weapon,HeroWeapon offhand,bool mounted)
    {
        if(!SupportedWeapon(weapon)||!SupportedWeapon(offhand))return false;
        var kit=Definition;
        if(kit==null)return false;
        if(!HasWeaponModel(kit,weapon)||!HasWeaponModel(kit,offhand))return false;
        if(mounted && kit.mountHorse==null)return false;
        if(mounted && race==HeroRace.Human)return kit.riderMale!=null && kit.riderFemale!=null;
        return race==HeroRace.Human ||
            race==HeroRace.Dwarf && kit.dwarfMale!=null && kit.dwarfFemale!=null ||
            race==HeroRace.Fae && kit.faeMale!=null && kit.faeFemale!=null ||
            race==HeroRace.Sylvan && kit.sylvanMale!=null && kit.sylvanFemale!=null ||
            race==HeroRace.Beastkin && kit.beastkinMale!=null && kit.beastkinFemale!=null ||
            race==HeroRace.Draconid && kit.draconidMale!=null && kit.draconidFemale!=null ||
            race==HeroRace.Revenant && kit.revenantMale!=null && kit.revenantFemale!=null ||
            race==HeroRace.Demonkin && kit.demonkinMale!=null && kit.demonkinFemale!=null;
    }
    static bool SupportedWeapon(HeroWeapon weapon)
    {
        var f=EquipmentTaxonomyRules.Family(weapon);
        return weapon==HeroWeapon.None||f==WeaponFamily.Sword||f==WeaponFamily.Dagger||f==WeaponFamily.Bow||f==WeaponFamily.Crossbow||f==WeaponFamily.Staff||f==WeaponFamily.Shield||f==WeaponFamily.Polearm||f==WeaponFamily.Axe||f==WeaponFamily.Impact||f==WeaponFamily.Firearm||f==WeaponFamily.Thrown;
    }
    static bool HasWeaponModel(ModularCharacterDefinition kit,HeroWeapon weapon)
    {
        if(EquipmentTaxonomyRules.Family(weapon)==WeaponFamily.Firearm)
            return weapon==HeroWeapon.Pistol?kit.pistol!=null:
                weapon==HeroWeapon.Musket?kit.musket!=null:
                weapon==HeroWeapon.Rifle&&kit.rifle!=null;
        if(EquipmentTaxonomyRules.Family(weapon)==WeaponFamily.Thrown)
            return weapon==HeroWeapon.Chakram&&kit.chakram!=null;
        return true;
    }
    public static bool TryBuild(HeroInstance hero,Transform parent,int layer,out GameObject result)
    {
        result=null;
        if(UseLegacyForComparison||hero==null||!Supports(hero.race,hero.weapon,hero.offHandWeapon)||Definition==null)return false;
        result=Create(Profile(hero.visualSeed,hero.gender,hero.role,hero.starGrade,hero.race),parent,layer,hero.race,false);
        result.GetComponent<ModularCharacterView>().Bind(hero,null);return true;
    }
    public static bool TryBuild(CombatUnit unit,Transform parent,int layer,out GameObject result)
    {
        result=null;
        if(UseLegacyForComparison||unit==null||unit.enemy||!Supports(unit.race,unit.weapon,unit.offHandWeapon,unit.mounted)||Definition==null)return false;
        result=Create(Profile(unit.visualSeed,unit.gender,unit.role,unit.starGrade,unit.race),parent,layer,unit.race,unit.mounted);
        if(unit.mounted)ModularMountVisual.Attach(result,unit,layer);
        result.GetComponent<ModularCharacterView>().Bind(null,unit);return true;
    }
    static CharacterVisualProfile Profile(int seed,HeroGender gender,HeroRole role,int stars,HeroRace race)
    {
        var profile=CharacterVisualProfile.Create(seed,gender,role,stars);
        if(race==HeroRace.Dwarf){profile.height*=.82f;profile.width*=1.12f;}
        if(race==HeroRace.Fae){profile.height*=.93f;profile.width*=.90f;}
        if(race==HeroRace.Sylvan){profile.height*=1.05f;profile.width*=.96f;}
        if(race==HeroRace.Beastkin)profile.width*=1.04f;
        if(race==HeroRace.Draconid){profile.height*=1.09f;profile.width*=1.08f;}
        if(race==HeroRace.Draconid)profile.skin=Color.Lerp(profile.skin,new Color(.31f,.48f,.37f),.55f);
        if(race==HeroRace.Revenant)
        {
            profile.height*=1.04f;
            profile.skin=Color.Lerp(profile.skin,new Color(.57f,.61f,.65f),.8f);
            profile.eyes=Color.Lerp(profile.eyes,new Color(.48f,.86f,.96f),.6f);
        }
        if(race==HeroRace.Demonkin)
        {
            profile.height*=1.07f;profile.width*=1.03f;
            profile.skin=Color.Lerp(profile.skin,new Color(.47f,.18f,.22f),.72f);
            profile.eyes=Color.Lerp(profile.eyes,new Color(.98f,.44f,.18f),.75f);
        }
        return profile;
    }
    public static GameObject Create(CharacterVisualProfile profile,Transform parent,int layer)
    {
        return Create(profile,parent,layer,HeroRace.Human,false);
    }
    public static GameObject Create(CharacterVisualProfile profile,Transform parent,int layer,HeroRace race,bool mounted)
    {
        var root=new GameObject("ManhwaHero_"+profile.seed);root.transform.SetParent(parent,false);root.layer=layer;
        var view=root.AddComponent<ModularCharacterView>();view.Initialize(Definition,profile,layer,race,mounted);
        root.AddComponent<ProceduralAvatarMotion>().BindModular(view);
        return root;
    }
}
