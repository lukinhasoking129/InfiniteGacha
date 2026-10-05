/// Equipment remains in the inventory while equipped. Returning it means releasing
/// slot locks, never minting a copy. Death uses MemorialRules escrow instead.
public static class HeroEquipmentLifecycleRules
{
    public static void UnequipAfterTeamRemoval(GameSaveData save, HeroInstance hero)
    {
        if (save == null || hero == null || !hero.isAlive || save.activeMission != null) return;
        hero.equippedMainHandId = hero.equippedWeaponId = hero.equippedOffHandId = null;
        hero.storedSecondaryWeaponId = hero.equippedArmorId = null;
        hero.weapon = hero.offHandWeapon = HeroWeapon.None;
        hero.armor = HeroArmor.None;
        EquipmentGachaRules.RefreshHeroBonuses(save, hero);
        hero.weaponSlotVersion = 2; // An empty slot is intentional, not legacy gear to recreate.
    }
}
