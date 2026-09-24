using UnityEngine;

public static class ModularCharacterFactory
{
    static ModularCharacterDefinition cached;
    public static bool UseLegacyForComparison;
    public static ModularCharacterDefinition Definition => cached != null ? cached : cached=Resources.Load<ModularCharacterDefinition>("VisualDefinitions/ManhwaSlice");
    // The approval slice deliberately does not pretend that unsupported species,
    // mounts or weapon families have received final meshes yet.
    public static bool Supports(HeroRace race,HeroWeapon weapon,HeroWeapon offhand)
    {
        return race==HeroRace.Human && SupportedWeapon(weapon) && SupportedWeapon(offhand);
    }
    static bool SupportedWeapon(HeroWeapon weapon)
    {
        var f=EquipmentTaxonomyRules.Family(weapon);
        return weapon==HeroWeapon.None||f==WeaponFamily.Sword||f==WeaponFamily.Dagger||f==WeaponFamily.Bow||f==WeaponFamily.Crossbow||f==WeaponFamily.Staff||f==WeaponFamily.Shield||f==WeaponFamily.Polearm||f==WeaponFamily.Axe||f==WeaponFamily.Impact;
    }
    public static bool TryBuild(HeroInstance hero,Transform parent,int layer,out GameObject result)
    {
        result=null;
        if(UseLegacyForComparison||hero==null||!Supports(hero.race,hero.weapon,hero.offHandWeapon)||Definition==null)return false;
        result=Create(CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade),parent,layer);
        result.GetComponent<ModularCharacterView>().Bind(hero,null);return true;
    }
    public static bool TryBuild(CombatUnit unit,Transform parent,int layer,out GameObject result)
    {
        result=null;
        if(UseLegacyForComparison||unit==null||unit.enemy||unit.mounted||!Supports(unit.race,unit.weapon,unit.offHandWeapon)||Definition==null)return false;
        result=Create(CharacterVisualProfile.Create(unit.visualSeed,unit.gender,unit.role,unit.starGrade),parent,layer);
        result.GetComponent<ModularCharacterView>().Bind(null,unit);return true;
    }
    public static GameObject Create(CharacterVisualProfile profile,Transform parent,int layer)
    {
        var root=new GameObject("ManhwaHero_"+profile.seed);root.transform.SetParent(parent,false);root.layer=layer;
        var view=root.AddComponent<ModularCharacterView>();view.Initialize(Definition,profile,layer);
        root.AddComponent<ProceduralAvatarMotion>().BindModular(view);
        return root;
    }
}
