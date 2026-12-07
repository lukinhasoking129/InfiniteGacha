using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a readable low-poly humanoid from a hero's persistent visual seed.
/// No prefab assignment is required: the same hero keeps the same face, hair,
/// outfit, role equipment and rarity details in every screen.
/// </summary>
public static class ProceduralAvatarFactory
{
    public static void PortraitColors(HeroInstance hero, out Color skin, out Color hair, out Color outfit, out Color eyes)
    {
        int seed = hero == null || hero.visualSeed == 0 ? 0x13579BDF : hero.visualSeed;
        var random = new DeterministicRandom(seed);
        HeroRace race = hero == null ? HeroRace.Human : hero.race;
        HeroRole role = hero == null ? HeroRole.Vanguard : hero.role;
        skin = RaceSkin(race, random.Range(0, 6));
        hair = Hair(random.Range(0, 8));
        outfit = RoleColor(role, random.Range(0, 1000) / 999.0);
        random.Range(0, 2); // cloth light/dark choice consumed by the 3D avatar
        eyes = EyeColor(random.Range(0, 6));
    }
    struct EquipmentVisualProfile
    {
        public bool rustyMainHand;
        public int mainRank, offhandRank, armorRank;
        public int mainSeed, offhandSeed, armorSeed;
    }

    /// <summary>
    /// Procedural faces are authored toward local -Z (the eyes, nose and
    /// jacket front all use negative Z). Centralizing this conversion prevents
    /// Nexus and combat views from disagreeing about which side is "forward".
    /// </summary>
    public static Quaternion RotationForMovement(Vector3 movement)
    {
        movement.y = 0f;
        return movement.sqrMagnitude < 0.000001f
            ? Quaternion.identity
            : Quaternion.LookRotation(-movement.normalized, Vector3.up);
    }

    public static GameObject Build(HeroInstance hero, Transform parent, int layer, Shader shader = null)
    {
        HeroIdentityRules.UpgradeHero(hero);
        if (ModularCharacterFactory.TryBuild(hero, parent, layer, out GameObject modular)) return MeshyWeaponPresentation.Attach(modular, hero, null);
        EquipmentVisualProfile equipment = EquipmentProfile(hero);
        HeroWeapon visibleWeapon = equipment.rustyMainHand ? HeroWeapon.Sword : hero.weapon;
        GameObject avatar = Build(hero.displayName, hero.visualSeed, hero.gender, hero.race, hero.role, visibleWeapon, hero.armor,
            hero.starGrade, hero.awakeningLevel, false, equipment, parent, layer, shader);
        AttachOffhand(avatar, hero.offHandWeapon, equipment.offhandRank, equipment.offhandSeed, layer, shader);
        AvatarMeshBatcher.TryBatch(avatar);
        return avatar;
    }

    public static GameObject Build(CombatUnit unit, Transform parent, int layer, Shader shader = null)
    {
        if (MeshyCreaturePresentation.TryBuild(unit, parent, layer, out GameObject creature)) return ApplyEnemyVariant(creature, unit, layer, shader);
        if (ModularCharacterFactory.TryBuild(unit, parent, layer, out GameObject modular)) return MeshyWeaponPresentation.Attach(MeshyCreaturePresentation.AttachMount(modular, unit, layer), null, unit);
        if (unit.enemy && GameRenderPipeline.IsUrp) shader = GameRenderPipeline.ToonLite;
        if (unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Slimes)
            return FinishEnemyAvatar(ApplyEnemyVariant(BuildSlime(unit, parent, layer, shader), unit, layer, shader));
        if (unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Wolves)
            return FinishEnemyAvatar(ApplyEnemyVariant(BuildWolf(unit, parent, layer, shader), unit, layer, shader));
        if (unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.GiantInsects)
            return FinishEnemyAvatar(ApplyEnemyVariant(BuildInsect(unit, parent, layer, shader), unit, layer, shader));
        if (unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.FungalCreatures)
            return FinishEnemyAvatar(ApplyEnemyVariant(BuildFungus(unit, parent, layer, shader), unit, layer, shader));
        HeroRace race = unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Goblins ? HeroRace.Draconid : unit.race;
        EquipmentVisualProfile equipment = EquipmentProfile(unit);
        HeroWeapon visibleWeapon = unit.fightingUnarmed ? HeroWeapon.None : unit.weaponBroken ? HeroWeapon.Dagger :
            unit.usingRustyWeapon || unit.weapon == HeroWeapon.None ? HeroWeapon.Sword : unit.weapon;
        GameObject avatar = Build(unit.name, unit.visualSeed, unit.gender, race, unit.role, visibleWeapon, unit.armor,
            unit.starGrade, unit.awakeningLevel, unit.enemy, equipment, parent, layer, shader);
        if (unit.enemy && unit.enemyArchetype == WorldEnemyArchetype.Goblins)
            avatar.transform.localScale = new Vector3(0.78f, 0.72f, 0.78f);
        if (!unit.enemy) AttachOffhand(avatar, unit.offHandWeapon, equipment.offhandRank, equipment.offhandSeed, layer, shader);
        if (unit.mounted) AttachMount(avatar, unit, layer, shader);
        return FinishEnemyAvatar(ApplyEnemyVariant(avatar, unit, layer, shader));
    }

    static GameObject FinishEnemyAvatar(GameObject avatar)
    {
        AvatarMeshBatcher.TryBatch(avatar);
        return avatar;
    }

    static GameObject ApplyEnemyVariant(GameObject avatar, CombatUnit unit, int layer, Shader requestedShader)
    {
        if (avatar == null || unit == null || !unit.enemy) return avatar;
        float scale = unit.enemyVariant == EnemyVariant.Ogre ? 1.62f :
            unit.enemyVariant == EnemyVariant.MotherSpider ? 1.48f :
            unit.enemyVariant == EnemyVariant.SiegeAutomaton ? 1.54f :
            unit.enemyVariant == EnemyVariant.PackAlpha ? 1.28f :
            unit.enemyCommander ? 1.16f : 1f;
        avatar.transform.localScale = Vector3.Scale(avatar.transform.localScale, Vector3.one * scale);
        ProceduralAvatarMaterials owner = avatar.GetComponent<ProceduralAvatarMaterials>();
        if (owner == null) return avatar;
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        Material command = owner.Make(shader, unit.enemyCommander ? new Color(1f, 0.18f, 0.08f) : new Color(0.75f, 0.12f, 0.64f), 0.42f);
        if (unit.enemyCommander)
        {
            Part("CommanderCrest", avatar.transform, PrimitiveType.Cube, new Vector3(0, 2.42f, 0),
                new Vector3(0.48f, 0.10f, 0.18f), command, layer).transform.localRotation = Quaternion.Euler(0, 0, 45f);
        }
        if (unit.enemyVariant == EnemyVariant.MotherSpider)
        {
            Material brood = owner.Make(shader, new Color(0.38f, 0.05f, 0.22f));
            Part("BroodAbdomen", avatar.transform, PrimitiveType.Sphere, new Vector3(0, 0.62f, 1.18f),
                new Vector3(0.92f, 0.72f, 1.25f), brood, layer);
        }
        else if (unit.enemyVariant == EnemyVariant.Ogre || unit.enemyVariant == EnemyVariant.SiegeAutomaton)
        {
            Part("EliteShoulderL", avatar.transform, PrimitiveType.Sphere, new Vector3(-0.67f, 1.67f, 0), new Vector3(0.42f, 0.24f, 0.46f), command, layer);
            Part("EliteShoulderR", avatar.transform, PrimitiveType.Sphere, new Vector3(0.67f, 1.67f, 0), new Vector3(0.42f, 0.24f, 0.46f), command, layer);
        }
        return avatar;
    }

    static void AttachMount(GameObject avatar, CombatUnit unit, int layer, Shader requestedShader)
    {
        if (avatar == null) return;
        if(MeshyCreaturePresentation.CanAttachMountFor(unit)){MeshyCreaturePresentation.AttachMount(avatar,unit,layer);return;}
        // Lift the already-authored rider while keeping the mount in the same
        // animated root. Weapons, armour and labels therefore remain aligned.
        var riderParts = new List<Transform>();
        for (int i = 0; i < avatar.transform.childCount; i++) riderParts.Add(avatar.transform.GetChild(i));
        foreach (Transform child in riderParts) child.localPosition += Vector3.up * 1.05f;
        ProceduralAvatarMaterials owner = avatar.GetComponent<ProceduralAvatarMaterials>();
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (owner == null) return;
        var random = new DeterministicRandom(unchecked(unit.visualSeed ^ 0x4D0A7));
        Color hideColor = Color.Lerp(new Color(0.15f, 0.11f, 0.09f), new Color(0.42f, 0.27f, 0.17f), random.Value01());
        if (unit.mountType != null && unit.mountType.IndexOf("Sombrio", System.StringComparison.OrdinalIgnoreCase) >= 0)
            hideColor = Color.Lerp(hideColor, new Color(0.10f, 0.12f, 0.22f), 0.62f);
        Material hide = owner.Make(shader, hideColor);
        Material harness = owner.Make(shader, new Color(0.12f, 0.07f, 0.035f));
        Material eye = owner.Make(shader, new Color(1f, 0.28f, 0.06f), 0.32f);
        Part("MountBody", avatar.transform, PrimitiveType.Capsule, new Vector3(0, 0.78f, 0.12f), new Vector3(0.68f, 0.82f, 0.78f), hide, layer)
            .transform.localRotation = Quaternion.Euler(90, 0, 0);
        Part("MountNeck", avatar.transform, PrimitiveType.Capsule, new Vector3(0, 1.02f, -0.68f), new Vector3(0.38f, 0.72f, 0.38f), hide, layer)
            .transform.localRotation = Quaternion.Euler(-28f, 0, 0);
        Part("MountHead", avatar.transform, PrimitiveType.Cube, new Vector3(0, 1.22f, -1.15f), new Vector3(0.52f, 0.48f, 0.72f), hide, layer);
        Part("MountEyeL", avatar.transform, PrimitiveType.Sphere, new Vector3(-0.24f, 1.30f, -1.48f), new Vector3(0.07f, 0.08f, 0.05f), eye, layer);
        Part("MountEyeR", avatar.transform, PrimitiveType.Sphere, new Vector3(0.24f, 1.30f, -1.48f), new Vector3(0.07f, 0.08f, 0.05f), eye, layer);
        for (int side = -1; side <= 1; side += 2)
            for (int front = -1; front <= 1; front += 2)
                Part("MountLeg", avatar.transform, PrimitiveType.Capsule,
                    new Vector3(side * 0.42f, 0.35f, front * 0.55f), new Vector3(0.17f, 0.48f, 0.17f), hide, layer);
        Part("MountSaddle", avatar.transform, PrimitiveType.Cube, new Vector3(0, 1.26f, 0.16f), new Vector3(0.82f, 0.16f, 0.72f), harness, layer);
    }

    static EquipmentVisualProfile EquipmentProfile(HeroInstance hero)
    {
        EquipmentInstance main = null, offhand = null, armor = null;
        GameSaveData save = GameSaveService.Current;
        if (save != null && hero != null)
        {
            main = EquipmentGachaRules.Find(save, hero.equippedMainHandId);
            if (main == null) main = EquipmentGachaRules.Find(save, hero.equippedWeaponId);
            offhand = EquipmentGachaRules.Find(save, hero.equippedOffHandId);
            armor = EquipmentGachaRules.Find(save, hero.equippedArmorId);
        }
        return new EquipmentVisualProfile
        {
            // The rusty emergency sword is issued only on deployment. Nexus
            // avatars and cards show the person's real persistent equipment.
            rustyMainHand = false,
            mainRank = main == null ? -1 : (int)main.rank,
            offhandRank = offhand == null ? -1 : (int)offhand.rank,
            armorRank = armor == null ? -1 : (int)armor.rank,
            mainSeed = main == null ? (hero == null ? 0 : hero.visualSeed ^ 0x2511) : main.appearanceSeed,
            offhandSeed = offhand == null ? (hero == null ? 0 : hero.visualSeed ^ 0x4193) : offhand.appearanceSeed,
            armorSeed = armor == null ? (hero == null ? 0 : hero.visualSeed ^ 0x7381) : armor.appearanceSeed
        };
    }

    static EquipmentVisualProfile EquipmentProfile(CombatUnit unit)
    {
        if (unit != null && !unit.enemy)
        {
            GameSaveData save = GameSaveService.Current;
            HeroInstance hero = save == null || save.heroes == null ? null : save.heroes.Find(candidate => candidate != null && candidate.instanceId == unit.id);
            if (hero != null)
            {
                EquipmentVisualProfile exact = EquipmentProfile(hero);
                exact.rustyMainHand = unit.usingRustyWeapon;
                return exact;
            }
        }
        int suggestedRank = unit == null || unit.enemy ? Mathf.Clamp((unit == null ? 1 : unit.starGrade) - 2, 0, (int)EquipmentRank.S) : -1;
        return new EquipmentVisualProfile
        {
            rustyMainHand = unit != null && unit.usingRustyWeapon,
            mainRank = suggestedRank,
            armorRank = suggestedRank,
            offhandRank = suggestedRank,
            mainSeed = unit == null ? 0 : unit.visualSeed ^ 0x2511,
            offhandSeed = unit == null ? 0 : unit.visualSeed ^ 0x4193,
            armorSeed = unit == null ? 0 : unit.visualSeed ^ 0x7381
        };
    }

    static void AttachOffhand(GameObject avatar, HeroWeapon weapon, int rank, int appearanceSeed, int layer, Shader requestedShader)
    {
        if (avatar == null || weapon == HeroWeapon.None) return;
        Transform leftArm = avatar.transform.Find("LeftArmJoint");
        Transform rightArm = avatar.transform.Find("RightArmJoint");
        ProceduralAvatarMaterials owner = avatar.GetComponent<ProceduralAvatarMaterials>();
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (leftArm == null || owner == null) return;
        Color rankColor = EquipmentRankColor(rank);
        Material metal = owner.Make(shader, Color.Lerp(new Color(0.46f, 0.54f, 0.61f), rankColor, Mathf.Clamp01(rank * 0.045f)));
        Material accent = owner.Make(shader, rankColor, rank >= (int)EquipmentRank.A ? 0.36f : 0f);
        Material dark = owner.Make(shader, new Color(0.12f, 0.085f, 0.065f));
        if (weapon == HeroWeapon.Shield)
        {
            BuildShield(leftArm, metal, accent, dark, rank, appearanceSeed, layer, "OffHand");
        }
        else if (rightArm != null) BuildWeapon(leftArm, rightArm, weapon, HeroRole.Guardian, metal, accent, dark, rank, appearanceSeed, false, layer);
    }

    static GameObject BuildSlime(CombatUnit unit, Transform parent, int layer, Shader requestedShader)
    {
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var root = new GameObject("Avatar_" + unit.name);
        root.layer = layer; root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        var random = new DeterministicRandom(unit.visualSeed);
        Color bodyColor = Color.Lerp(new Color(0.08f, 0.62f, 0.52f), new Color(0.55f, 0.18f, 0.75f), random.Value01());
        Material body = owner.Make(shader, bodyColor);
        Material core = owner.Make(shader, new Color(0.85f, 1f, 0.35f));
        Material eye = owner.Make(shader, new Color(0.04f, 0.06f, 0.08f));
        Part("SlimeBody", root.transform, PrimitiveType.Sphere, new Vector3(0, 0.58f, 0), new Vector3(1.05f, 0.72f, 1.05f), body, layer);
        Part("SlimeCrown", root.transform, PrimitiveType.Sphere, new Vector3(0, 1.05f, 0), new Vector3(0.72f, 0.62f, 0.72f), body, layer);
        Part("Core", root.transform, PrimitiveType.Sphere, new Vector3(0, 0.55f, -0.32f), new Vector3(0.28f, 0.28f, 0.18f), core, layer);
        Part("EyeL", root.transform, PrimitiveType.Sphere, new Vector3(-0.24f, 0.92f, -0.58f), new Vector3(0.11f, 0.14f, 0.07f), eye, layer);
        Part("EyeR", root.transform, PrimitiveType.Sphere, new Vector3(0.24f, 0.92f, -0.58f), new Vector3(0.11f, 0.14f, 0.07f), eye, layer);
        return root;
    }

    static GameObject BuildWolf(CombatUnit unit, Transform parent, int layer, Shader requestedShader)
    {
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var root = new GameObject("Avatar_" + unit.name);
        root.layer = layer; root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        var random = new DeterministicRandom(unit.visualSeed);
        Color furColor = Color.Lerp(new Color(0.22f, 0.25f, 0.29f), new Color(0.50f, 0.43f, 0.34f), random.Value01());
        Material fur = owner.Make(shader, furColor);
        Material dark = owner.Make(shader, new Color(0.04f, 0.05f, 0.06f));
        Material eye = owner.Make(shader, new Color(1f, 0.38f, 0.08f));
        Part("WolfBody", root.transform, PrimitiveType.Capsule, new Vector3(0, 0.95f, 0.1f), new Vector3(0.58f, 0.88f, 0.62f), fur, layer).transform.localRotation = Quaternion.Euler(90, 0, 0);
        Part("WolfHead", root.transform, PrimitiveType.Sphere, new Vector3(0, 1.12f, -0.82f), new Vector3(0.62f, 0.55f, 0.72f), fur, layer);
        Part("Muzzle", root.transform, PrimitiveType.Cube, new Vector3(0, 1.0f, -1.18f), new Vector3(0.34f, 0.26f, 0.42f), dark, layer);
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject ear = Part("Ear", root.transform, PrimitiveType.Cube, new Vector3(side * 0.29f, 1.55f, -0.78f), new Vector3(0.20f, 0.38f, 0.16f), fur, layer);
            ear.transform.localRotation = Quaternion.Euler(0, 0, side * 18);
            Part("Eye", root.transform, PrimitiveType.Sphere, new Vector3(side * 0.22f, 1.20f, -1.15f), new Vector3(0.09f, 0.09f, 0.06f), eye, layer);
            Part("FrontLeg", root.transform, PrimitiveType.Capsule, new Vector3(side * 0.33f, 0.47f, -0.55f), new Vector3(0.18f, 0.47f, 0.18f), fur, layer);
            Part("BackLeg", root.transform, PrimitiveType.Capsule, new Vector3(side * 0.33f, 0.47f, 0.62f), new Vector3(0.20f, 0.48f, 0.20f), fur, layer);
        }
        GameObject tail = Part("Tail", root.transform, PrimitiveType.Capsule, new Vector3(0, 1.05f, 0.98f), new Vector3(0.16f, 0.68f, 0.16f), fur, layer);
        tail.transform.localRotation = Quaternion.Euler(55, 0, 0);
        return root;
    }

    static GameObject BuildInsect(CombatUnit unit, Transform parent, int layer, Shader requestedShader)
    {
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var root = new GameObject("Avatar_" + unit.name);
        root.layer = layer; root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        var random = new DeterministicRandom(unit.visualSeed);
        Material shell = owner.Make(shader, Color.Lerp(new Color(0.22f, 0.12f, 0.05f), new Color(0.18f, 0.48f, 0.22f), random.Value01()));
        Material eye = owner.Make(shader, new Color(1f, 0.25f, 0.05f));
        Part("Thorax", root.transform, PrimitiveType.Sphere, new Vector3(0, 0.72f, 0), new Vector3(0.72f, 0.62f, 0.94f), shell, layer);
        Part("Abdomen", root.transform, PrimitiveType.Sphere, new Vector3(0, 0.68f, 0.82f), new Vector3(0.62f, 0.55f, 0.92f), shell, layer);
        Part("Head", root.transform, PrimitiveType.Sphere, new Vector3(0, 0.82f, -0.78f), new Vector3(0.52f, 0.45f, 0.50f), shell, layer);
        for (int side = -1; side <= 1; side += 2) for (int i = 0; i < 3; i++)
        {
            GameObject leg = Part("Leg", root.transform, PrimitiveType.Cube,
                new Vector3(side * (0.62f + i * 0.10f), 0.43f, -0.42f + i * 0.48f), new Vector3(0.75f, 0.09f, 0.10f), shell, layer);
            leg.transform.localRotation = Quaternion.Euler(0, side * (15 + i * 8), side * -18);
        }
        Part("EyeL", root.transform, PrimitiveType.Sphere, new Vector3(-0.2f, 0.88f, -1.14f), new Vector3(0.11f, 0.11f, 0.08f), eye, layer);
        Part("EyeR", root.transform, PrimitiveType.Sphere, new Vector3(0.2f, 0.88f, -1.14f), new Vector3(0.11f, 0.11f, 0.08f), eye, layer);
        return root;
    }

    static GameObject BuildFungus(CombatUnit unit, Transform parent, int layer, Shader requestedShader)
    {
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var root = new GameObject("Avatar_" + unit.name);
        root.layer = layer; root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        var random = new DeterministicRandom(unit.visualSeed);
        Material stem = owner.Make(shader, new Color(0.68f, 0.63f, 0.46f));
        Material cap = owner.Make(shader, Color.Lerp(new Color(0.48f, 0.12f, 0.24f), new Color(0.20f, 0.48f, 0.32f), random.Value01()));
        Material glow = owner.Make(shader, new Color(0.55f, 1f, 0.40f));
        Part("Stem", root.transform, PrimitiveType.Capsule, new Vector3(0, 0.72f, 0), new Vector3(0.52f, 0.78f, 0.52f), stem, layer);
        Part("Cap", root.transform, PrimitiveType.Sphere, new Vector3(0, 1.55f, 0), new Vector3(1.08f, 0.42f, 1.08f), cap, layer);
        for (int i = -1; i <= 1; i++)
            Part("Spore", root.transform, PrimitiveType.Sphere, new Vector3(i * 0.38f, 1.68f, -0.28f), new Vector3(0.12f, 0.08f, 0.12f), glow, layer);
        Part("EyeL", root.transform, PrimitiveType.Sphere, new Vector3(-0.18f, 0.92f, -0.47f), new Vector3(0.09f, 0.11f, 0.06f), glow, layer);
        Part("EyeR", root.transform, PrimitiveType.Sphere, new Vector3(0.18f, 0.92f, -0.47f), new Vector3(0.09f, 0.11f, 0.06f), glow, layer);
        return root;
    }

    static GameObject Build(string displayName, int seed, HeroGender gender, HeroRace race, HeroRole role, HeroWeapon weapon,
        HeroArmor armor, int stars, int awakening, bool enemy, EquipmentVisualProfile equipment, Transform parent, int layer, Shader requestedShader)
    {
        Shader shader = requestedShader != null ? requestedShader : GameRenderPipeline.Toon;
        if (shader == null) shader = Shader.Find("Unlit/Color");
        var root = new GameObject("Avatar_" + (string.IsNullOrEmpty(displayName) ? "Unknown" : displayName));
        root.layer = layer;
        if (parent != null) root.transform.SetParent(parent, false);
        var owner = root.AddComponent<ProceduralAvatarMaterials>();
        var random = new DeterministicRandom(seed == 0 ? 0x13579BDF : seed);

        Color skin = RaceSkin(race, random.Range(0, 6));
        Color hair = Hair(random.Range(0, 8));
        Color outfit = enemy ? new Color(0.43f, 0.07f, 0.08f) : RoleColor(role, random.Range(0, 1000) / 999.0);
        Color cloth = Color.Lerp(outfit, random.Range(0, 2) == 0 ? Color.black : Color.white, 0.22f);
        Color armorRankColor = EquipmentRankColor(equipment.armorRank);
        Color weaponRankColor = EquipmentRankColor(equipment.mainRank);
        Color metal = armor == HeroArmor.Plate
            ? Color.Lerp(new Color(0.48f, 0.56f, 0.66f), armorRankColor, Mathf.Clamp01(equipment.armorRank * 0.055f))
            : Color.Lerp(new Color(0.26f, 0.31f, 0.35f), armorRankColor, Mathf.Clamp01(equipment.armorRank * 0.035f));
        Color accent = RarityColor(stars);
        Material skinMat = owner.Make(shader, skin);
        Material hairMat = owner.Make(shader, hair);
        Material outfitMat = owner.Make(shader, outfit);
        Material clothMat = owner.Make(shader, cloth);
        Material metalMat = owner.Make(shader, metal);
        Material armorAccentMat = owner.Make(shader, armorRankColor, equipment.armorRank >= (int)EquipmentRank.A ? 0.32f : 0f);
        Material weaponMetalMat = owner.Make(shader, equipment.rustyMainHand ? new Color(0.38f, 0.24f, 0.15f) :
            Color.Lerp(new Color(0.62f, 0.70f, 0.78f), weaponRankColor, Mathf.Clamp01(equipment.mainRank * 0.05f)));
        Material weaponAccentMat = owner.Make(shader, equipment.rustyMainHand ? new Color(0.29f, 0.13f, 0.07f) : weaponRankColor,
            !equipment.rustyMainHand && equipment.mainRank >= (int)EquipmentRank.A ? 0.42f : 0f);
        Material leatherMat = owner.Make(shader, Color.Lerp(new Color(0.20f, 0.105f, 0.065f), armorRankColor,
            Mathf.Clamp01(equipment.armorRank * 0.025f)));
        Material darkMat = owner.Make(shader, new Color(0.055f, 0.065f, 0.085f));
        Material accentMat = owner.Make(shader, accent);
        Color irisColor = enemy ? new Color(1f, 0.18f, 0.08f) : EyeColor(random.Range(0, 6));
        Material eyeWhiteMat = owner.Make(shader, enemy ? new Color(0.24f, 0.06f, 0.06f) : new Color(0.92f, 0.96f, 1f));
        Material eyeMat = owner.Make(shader, irisColor, enemy ? 0.18f : 0f);
        Material pupilMat = owner.Make(shader, new Color(0.012f, 0.018f, 0.035f));
        Material highlightMat = owner.Make(shader, enemy ? new Color(1f, 0.64f, 0.28f) : new Color(0.92f, 0.98f, 1f));
        Material lipMat = owner.Make(shader, Color.Lerp(skin, new Color(0.62f, 0.10f, 0.16f), 0.38f));

        Transform pelvis = MeshPart("Pelvis", root.transform, TaperedBoxMesh(), new Vector3(0, 0.89f, 0),
            new Vector3(0.62f, 0.34f, 0.42f), clothMat, layer).transform;
        Transform torso = MeshPart("Torso", root.transform, TaperedTorsoMesh(), new Vector3(0, 1.46f, 0),
            new Vector3(0.86f, 0.86f, 0.48f), outfitMat, layer).transform;
        Part("Neck", root.transform, PrimitiveType.Cylinder, new Vector3(0, 1.92f, 0), new Vector3(0.17f, 0.13f, 0.17f), skinMat, layer);
        // Keep facial features under an unscaled anchor. Parenting eyes and
        // hair directly to a scaled sphere used to shrink and bury them inside
        // the head, which is why earlier avatars read as featureless blobs.
        var headAnchor = new GameObject("HeadJoint");
        headAnchor.layer = layer;
        headAnchor.transform.SetParent(root.transform, false);
        headAnchor.transform.localPosition = new Vector3(0, 2.28f, 0);
        Transform head = headAnchor.transform;
        Part("Face", head, PrimitiveType.Sphere, Vector3.zero,
            gender == HeroGender.Masculino ? new Vector3(0.72f, 0.78f, 0.70f) : new Vector3(0.70f, 0.77f, 0.68f), skinMat, layer);
        Part("AnimeChin", head, PrimitiveType.Sphere, new Vector3(0, -0.18f, -0.025f), new Vector3(0.53f, 0.45f, 0.54f), skinMat, layer);

        int hairStyle = random.Range(0, 4);
        BuildAnimeHair(head, root.transform, hairStyle, gender, hairMat, layer);
        for (int tuft = -2; tuft <= 2; tuft++)
        {
            GameObject fringe = MeshPart("HairFringe", head, HairLockMesh(),
                new Vector3(tuft * 0.12f, 0.20f - Mathf.Abs(tuft) * 0.018f, -0.34f),
                new Vector3(tuft == 0 ? 0.18f : 0.15f, 0.38f - Mathf.Abs(tuft) * 0.035f, 0.12f), hairMat, layer);
            fringe.transform.localRotation = Quaternion.Euler(10f, tuft * 2f, tuft * -9f);
        }
        BuildAnimeEye(head, -0.16f, eyeWhiteMat, eyeMat, pupilMat, highlightMat, darkMat, layer, false);
        BuildAnimeEye(head, 0.16f, eyeWhiteMat, eyeMat, pupilMat, highlightMat, darkMat, layer, true);
        Part("Nose", head, PrimitiveType.Sphere, new Vector3(0, -0.075f, -0.378f), new Vector3(0.055f, 0.068f, 0.038f), skinMat, layer);
        Part("Mouth", head, PrimitiveType.Cube, new Vector3(0, -0.205f, -0.374f), new Vector3(0.14f, 0.024f, 0.018f), lipMat, layer);
        BuildRaceFeatures(race, head, root.transform, skinMat, hairMat, accentMat, layer);

        Transform leftArm = Limb("LeftArm", root.transform, new Vector3(-0.55f, 1.72f, 0), clothMat, skinMat, darkMat, layer);
        Transform rightArm = Limb("RightArm", root.transform, new Vector3(0.55f, 1.72f, 0), clothMat, skinMat, darkMat, layer);
        Transform leftLeg = Limb("LeftLeg", root.transform, new Vector3(-0.22f, 0.84f, 0), clothMat, skinMat, darkMat, layer, true);
        Transform rightLeg = Limb("RightLeg", root.transform, new Vector3(0.22f, 0.84f, 0), clothMat, skinMat, darkMat, layer, true);

        BuildBaseOutfit(root.transform, torso, role, outfitMat, clothMat, darkMat, accentMat, layer);
        BuildArmorVisual(root.transform, leftArm, rightArm, leftLeg, rightLeg, armor, metalMat, leatherMat,
            armorAccentMat, darkMat, equipment.armorRank, equipment.armorSeed, layer);
        BuildRoleDetails(root.transform, role, clothMat, accentMat, layer);
        BuildWeapon(rightArm, leftArm, weapon, role, weaponMetalMat, weaponAccentMat, darkMat,
            equipment.mainRank, equipment.mainSeed, equipment.rustyMainHand, layer);

        GameObject ring = Part("RarityRing", root.transform, PrimitiveType.Cylinder, new Vector3(0, 0.025f, 0),
            new Vector3(0.72f + Mathf.Clamp(stars, 1, 7) * 0.055f, 0.018f, 0.72f + Mathf.Clamp(stars, 1, 7) * 0.055f), accentMat, layer);
        ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (awakening > 0)
        {
            for (int i = 0; i < Mathf.Min(3, awakening); i++)
            {
                float angle = i * Mathf.PI * 2f / Mathf.Max(1, awakening);
                GameObject crystal = Part("AwakeningCrystal", root.transform, PrimitiveType.Cube,
                    new Vector3(Mathf.Sin(angle) * 0.9f, 1.0f + i * 0.22f, Mathf.Cos(angle) * 0.9f),
                    new Vector3(0.12f, 0.38f, 0.12f), accentMat, layer);
                crystal.transform.localRotation = Quaternion.Euler(35, angle * Mathf.Rad2Deg, 45);
            }
        }
        if (enemy && stars >= 3)
        {
            Part("HornL", head, PrimitiveType.Cylinder, new Vector3(-0.2f, 0.38f, 0), new Vector3(0.07f, 0.24f, 0.07f), accentMat, layer).transform.localRotation = Quaternion.Euler(0, 0, -20);
            Part("HornR", head, PrimitiveType.Cylinder, new Vector3(0.2f, 0.38f, 0), new Vector3(0.07f, 0.24f, 0.07f), accentMat, layer).transform.localRotation = Quaternion.Euler(0, 0, 20);
        }
        var motion = root.AddComponent<ProceduralAvatarMotion>();
        motion.Initialize(torso, pelvis, leftArm, rightArm, leftLeg, rightLeg, owner.Materials);
        return root;
    }

    static Transform Limb(string name, Transform parent, Vector3 position, Material material, Material skin, Material dark, int layer, bool leg = false)
    {
        GameObject pivot = new GameObject(name + "Joint");
        pivot.layer = layer;
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = position;
        if (leg)
        {
            Part(name + "Upper", pivot.transform, PrimitiveType.Capsule, new Vector3(0, -0.25f, 0),
                new Vector3(0.205f, 0.32f, 0.205f), material, layer);
            Part(name + "Lower", pivot.transform, PrimitiveType.Capsule, new Vector3(0, -0.66f, 0.01f),
                new Vector3(0.165f, 0.30f, 0.165f), material, layer);
            MeshPart(name + "Boot", pivot.transform, TaperedBoxMesh(), new Vector3(0, -0.91f, -0.08f),
                new Vector3(0.28f, 0.30f, 0.42f), dark, layer);
        }
        else
        {
            Part(name + "Upper", pivot.transform, PrimitiveType.Capsule, new Vector3(0, -0.22f, 0),
                new Vector3(0.17f, 0.27f, 0.17f), material, layer);
            Part(name + "Lower", pivot.transform, PrimitiveType.Capsule, new Vector3(0, -0.54f, -0.01f),
                new Vector3(0.14f, 0.24f, 0.14f), material, layer);
            Part(name + "Hand", pivot.transform, PrimitiveType.Sphere, new Vector3(0, -0.79f, -0.015f),
                new Vector3(0.16f, 0.18f, 0.14f), skin, layer);
        }
        return pivot.transform;
    }

    static void BuildAnimeHair(Transform head, Transform root, int style, HeroGender gender, Material hair, int layer)
    {
        Part("HairCap", head, PrimitiveType.Sphere, new Vector3(0, 0.23f, 0.045f), new Vector3(0.74f, 0.42f, 0.70f), hair, layer);
        Part("HairBack", head, PrimitiveType.Sphere, new Vector3(0, 0.05f, 0.25f),
            new Vector3(0.68f, style == 1 || gender == HeroGender.Feminino ? 0.78f : 0.56f, 0.46f), hair, layer);
        if (style == 1 || (style == 3 && gender == HeroGender.Feminino))
        {
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject lockPart = MeshPart("LongHairLock", head, HairLockMesh(), new Vector3(side * 0.38f, -0.26f, 0.16f),
                    new Vector3(0.25f, 0.82f, 0.22f), hair, layer);
                lockPart.transform.localRotation = Quaternion.Euler(-8f, side * 7f, side * -5f);
            }
            MeshPart("LongHairBack", head, CapePanelMesh(), new Vector3(0, -0.32f, 0.31f),
                new Vector3(0.62f, 0.95f, 0.11f), hair, layer);
        }
        else if (style == 2)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject sideSpike = MeshPart("HairSideSpike", head, HairLockMesh(), new Vector3(side * 0.43f, 0.02f, 0.08f),
                    new Vector3(0.22f, 0.55f, 0.20f), hair, layer);
                sideSpike.transform.localRotation = Quaternion.Euler(0, 0, side * 28f);
            }
        }
        else if (style == 3)
        {
            Part("HairKnot", head, PrimitiveType.Sphere, new Vector3(0.34f, 0.43f, 0.12f), new Vector3(0.25f, 0.25f, 0.25f), hair, layer);
            MeshPart("HairRibbon", head, HairLockMesh(), new Vector3(0.37f, 0.15f, 0.20f), new Vector3(0.15f, 0.45f, 0.10f), hair, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, -15f);
        }
        // A small rear strand prevents the haircut from reading as a helmet
        // when the camera rotates behind the character.
        MeshPart("HairNape", head, HairLockMesh(), new Vector3(0, -0.12f, 0.35f), new Vector3(0.25f, 0.42f, 0.13f), hair, layer);
    }

    static void BuildAnimeEye(Transform head, float x, Material white, Material iris, Material pupil, Material highlight,
        Material liner, int layer, bool mirrored)
    {
        Part(mirrored ? "EyeWhiteR" : "EyeWhiteL", head, PrimitiveType.Sphere, new Vector3(x, 0.015f, -0.342f),
            new Vector3(0.19f, 0.13f, 0.040f), white, layer);
        Part(mirrored ? "IrisR" : "IrisL", head, PrimitiveType.Sphere, new Vector3(x, 0.008f, -0.371f),
            new Vector3(0.095f, 0.112f, 0.028f), iris, layer);
        Part(mirrored ? "PupilR" : "PupilL", head, PrimitiveType.Sphere, new Vector3(x, 0.003f, -0.389f),
            new Vector3(0.039f, 0.071f, 0.018f), pupil, layer);
        Part(mirrored ? "EyeSparkR" : "EyeSparkL", head, PrimitiveType.Sphere, new Vector3(x - 0.027f, 0.050f, -0.405f),
            new Vector3(0.027f, 0.035f, 0.011f), highlight, layer);
        GameObject brow = Part(mirrored ? "BrowR" : "BrowL", head, PrimitiveType.Cube,
            new Vector3(x, 0.155f, -0.348f), new Vector3(0.19f, 0.030f, 0.025f), liner, layer);
        brow.transform.localRotation = Quaternion.Euler(0, 0, mirrored ? -6f : 6f);
    }

    static void BuildBaseOutfit(Transform root, Transform torso, HeroRole role, Material outfit, Material cloth,
        Material dark, Material accent, int layer)
    {
        Part("HighCollar", root, PrimitiveType.Cylinder, new Vector3(0, 1.86f, 0), new Vector3(0.28f, 0.10f, 0.28f), dark, layer);
        MeshPart("JacketFront", torso, TaperedBoxMesh(), new Vector3(0, -0.03f, -0.285f),
            new Vector3(0.68f, 0.72f, 0.075f), cloth, layer);
        GameObject lapelL = MeshPart("LapelL", torso, HairLockMesh(), new Vector3(-0.16f, 0.12f, -0.34f),
            new Vector3(0.17f, 0.50f, 0.055f), outfit, layer);
        GameObject lapelR = MeshPart("LapelR", torso, HairLockMesh(), new Vector3(0.16f, 0.12f, -0.34f),
            new Vector3(0.17f, 0.50f, 0.055f), outfit, layer);
        lapelL.transform.localRotation = Quaternion.Euler(0, 0, -20f);
        lapelR.transform.localRotation = Quaternion.Euler(0, 0, 20f);
        Part("Belt", root, PrimitiveType.Cube, new Vector3(0, 1.03f, -0.02f), new Vector3(0.66f, 0.105f, 0.44f), dark, layer);
        Part("BeltClasp", root, PrimitiveType.Cube, new Vector3(0, 1.03f, -0.25f), new Vector3(0.14f, 0.14f, 0.055f), accent, layer)
            .transform.localRotation = Quaternion.Euler(0, 0, 45f);
        MeshPart("TunicFront", root, CapePanelMesh(), new Vector3(0, 0.75f, -0.225f),
            new Vector3(role == HeroRole.Guardian ? 0.68f : 0.54f, 0.55f, 0.07f), cloth, layer);
    }

    static void BuildArmorVisual(Transform root, Transform leftArm, Transform rightArm, Transform leftLeg, Transform rightLeg,
        HeroArmor armor, Material metal, Material leather, Material rankAccent, Material dark, int rank, int seed, int layer)
    {
        if (armor == HeroArmor.None) return;
        if (armor == HeroArmor.Cloth)
        {
            MeshPart("ClothRobeFront", root, CapePanelMesh(), new Vector3(0, 0.71f, -0.24f), new Vector3(0.72f, 0.75f, 0.08f), leather, layer);
            MeshPart("ClothRobeBack", root, CapePanelMesh(), new Vector3(0, 0.82f, 0.25f), new Vector3(0.82f, 1.0f, 0.07f), leather, layer)
                .transform.localRotation = Quaternion.Euler(-6f, 180f, 0);
            Part("ClothBrooch", root, PrimitiveType.Sphere, new Vector3(0, 1.72f, -0.28f), new Vector3(0.15f, 0.15f, 0.07f), rankAccent, layer);
            Part("ClothCuffL", leftArm, PrimitiveType.Cylinder, new Vector3(0, -0.57f, 0), new Vector3(0.19f, 0.10f, 0.19f), rankAccent, layer);
            Part("ClothCuffR", rightArm, PrimitiveType.Cylinder, new Vector3(0, -0.57f, 0), new Vector3(0.19f, 0.10f, 0.19f), rankAccent, layer);
        }
        else if (armor == HeroArmor.Leather)
        {
            MeshPart("LeatherCuirass", root, TaperedTorsoMesh(), new Vector3(0, 1.47f, -0.02f), new Vector3(0.92f, 0.78f, 0.52f), leather, layer);
            GameObject strapL = Part("LeatherStrapL", root, PrimitiveType.Cube, new Vector3(-0.14f, 1.48f, -0.29f), new Vector3(0.09f, 0.72f, 0.055f), dark, layer);
            GameObject strapR = Part("LeatherStrapR", root, PrimitiveType.Cube, new Vector3(0.14f, 1.48f, -0.29f), new Vector3(0.09f, 0.72f, 0.055f), dark, layer);
            strapL.transform.localRotation = Quaternion.Euler(0, 0, -18f); strapR.transform.localRotation = Quaternion.Euler(0, 0, 18f);
            Part("LeatherBuckle", root, PrimitiveType.Cube, new Vector3(0, 1.39f, -0.34f), new Vector3(0.15f, 0.15f, 0.055f), rankAccent, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, 45f);
            Part("LeatherPauldronL", root, PrimitiveType.Sphere, new Vector3(-0.57f, 1.69f, 0), new Vector3(0.34f, 0.22f, 0.37f), leather, layer);
            Part("LeatherPauldronR", root, PrimitiveType.Sphere, new Vector3(0.57f, 1.69f, 0), new Vector3(0.34f, 0.22f, 0.37f), leather, layer);
            Part("LeatherBracerL", leftArm, PrimitiveType.Cylinder, new Vector3(0, -0.54f, 0), new Vector3(0.18f, 0.19f, 0.18f), leather, layer);
            Part("LeatherBracerR", rightArm, PrimitiveType.Cylinder, new Vector3(0, -0.54f, 0), new Vector3(0.18f, 0.19f, 0.18f), leather, layer);
        }
        else
        {
            MeshPart("PlateCuirass", root, TaperedTorsoMesh(), new Vector3(0, 1.48f, -0.015f), new Vector3(1.00f, 0.82f, 0.57f), metal, layer);
            MeshPart("PlateBreastplate", root, TaperedBoxMesh(), new Vector3(0, 1.53f, -0.325f), new Vector3(0.68f, 0.48f, 0.08f), metal, layer);
            for (int side = -1; side <= 1; side += 2)
            {
                Part("PlatePauldron", root, PrimitiveType.Sphere, new Vector3(side * 0.61f, 1.72f, 0), new Vector3(0.40f, 0.25f, 0.42f), metal, layer);
                Part("PlateVambrace", side < 0 ? leftArm : rightArm, PrimitiveType.Cylinder, new Vector3(0, -0.53f, 0), new Vector3(0.19f, 0.23f, 0.19f), metal, layer);
                Part("PlateGreave", side < 0 ? leftLeg : rightLeg, PrimitiveType.Cylinder, new Vector3(0, -0.66f, -0.04f), new Vector3(0.20f, 0.27f, 0.20f), metal, layer);
                MeshPart("PlateFauld", root, CapePanelMesh(), new Vector3(side * 0.29f, 0.89f, -0.18f), new Vector3(0.34f, 0.44f, 0.08f), metal, layer)
                    .transform.localRotation = Quaternion.Euler(0, 0, side * -7f);
            }
            Part("PlateChestEmblem", root, PrimitiveType.Cube, new Vector3(0, 1.55f, -0.39f), new Vector3(0.18f, 0.18f, 0.055f), rankAccent, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, seed % 2 == 0 ? 45f : 0f);
        }
        if (rank >= (int)EquipmentRank.B)
        {
            Part("ArmorRankGem", root, PrimitiveType.Sphere, new Vector3(0, 1.69f, -0.40f), new Vector3(0.10f, 0.13f, 0.055f), rankAccent, layer);
            Part("ArmorTrim", root, PrimitiveType.Cube, new Vector3(0, 1.14f, -0.30f), new Vector3(0.63f, 0.055f, 0.04f), rankAccent, layer);
        }
    }

    static void BuildRoleDetails(Transform root, HeroRole role, Material cloth, Material accent, int layer)
    {
        if (role == HeroRole.Duelist)
        {
            MeshPart("DuelistCoatL", root, CapePanelMesh(), new Vector3(-0.22f, 0.68f, 0.19f), new Vector3(0.32f, 0.88f, 0.075f), cloth, layer)
                .transform.localRotation = Quaternion.Euler(-8f, 0, 6f);
            MeshPart("DuelistCoatR", root, CapePanelMesh(), new Vector3(0.22f, 0.68f, 0.19f), new Vector3(0.32f, 0.88f, 0.075f), cloth, layer)
                .transform.localRotation = Quaternion.Euler(-8f, 0, -6f);
        }
        else if (role == HeroRole.Ranger)
        {
            Part("RangerQuiver", root, PrimitiveType.Cylinder, new Vector3(0.37f, 1.26f, 0.27f), new Vector3(0.14f, 0.54f, 0.14f), cloth, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, -16f);
            for (int i = 0; i < 3; i++)
                Part("QuiverArrow", root, PrimitiveType.Cylinder, new Vector3(0.27f + i * 0.09f, 1.78f + i * 0.02f, 0.28f), new Vector3(0.025f, 0.32f, 0.025f), accent, layer);
        }
        else if (role == HeroRole.Arcanist || role == HeroRole.Support)
        {
            MeshPart("CasterMantle", root, CapePanelMesh(), new Vector3(0, 1.08f, 0.25f), new Vector3(0.84f, 1.18f, 0.08f), cloth, layer);
            Part("CasterFocus", root, PrimitiveType.Sphere, new Vector3(0, 1.70f, -0.34f), new Vector3(0.13f, 0.15f, 0.07f), accent, layer);
        }
        else if (role == HeroRole.Guardian)
        {
            MeshPart("GuardianTabard", root, CapePanelMesh(), new Vector3(0, 1.22f, -0.34f), new Vector3(0.48f, 0.88f, 0.065f), cloth, layer);
        }
    }

    static void BuildWeapon(Transform rightArm, Transform leftArm, HeroWeapon weapon, HeroRole role, Material metal,
        Material accent, Material dark, int rank, int appearanceSeed, bool rusty, int layer)
    {
        if (weapon == HeroWeapon.None) return;
        if (MeshyWeaponPresentation.TryCreateLegacy(rightArm, weapon, rusty, layer)) return;
        weapon = EquipmentTaxonomyRules.VisualRepresentative(weapon);
        if (weapon == HeroWeapon.Bow)
        {
            GameObject anchorObject = new GameObject("BowHandAnchor");
            anchorObject.layer = layer; anchorObject.transform.SetParent(rightArm, false);
            anchorObject.transform.localPosition = new Vector3(0, -0.79f, -0.18f);
            anchorObject.transform.localRotation = Quaternion.Euler(0, -8f, -6f);
            Transform anchor = anchorObject.transform;
            GameObject upper = MeshPart("BowUpper", anchor, TaperedBoxMesh(), new Vector3(0.10f, 0.36f, 0), new Vector3(0.075f, 0.72f, 0.075f), dark, layer);
            GameObject lower = MeshPart("BowLower", anchor, TaperedBoxMesh(), new Vector3(0.10f, -0.36f, 0), new Vector3(0.075f, 0.72f, 0.075f), dark, layer);
            upper.transform.localRotation = Quaternion.Euler(0, 0, -18f); lower.transform.localRotation = Quaternion.Euler(0, 0, 18f);
            Part("BowGrip", anchor, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.055f, 0.20f, 0.055f), accent, layer);
            Part("BowString", anchor, PrimitiveType.Cube, new Vector3(0.31f, 0, 0), new Vector3(0.018f, 1.36f, 0.018f), metal, layer);
            GameObject arrow = Part("NockedArrow", anchor, PrimitiveType.Cylinder, new Vector3(0.18f, 0, -0.34f), new Vector3(0.025f, 0.52f, 0.025f), accent, layer);
            arrow.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            return;
        }
        if (weapon == HeroWeapon.Crossbow)
        {
            GameObject anchorObject = new GameObject("CrossbowHandAnchor");
            anchorObject.layer = layer; anchorObject.transform.SetParent(rightArm, false);
            anchorObject.transform.localPosition = new Vector3(0, -0.79f, -0.16f);
            anchorObject.transform.localRotation = Quaternion.Euler(-8f, 0, 5f);
            Transform anchor = anchorObject.transform;
            Part("CrossbowGrip", anchor, PrimitiveType.Cube, new Vector3(0, -0.10f, -0.05f), new Vector3(0.10f, 0.32f, 0.12f), dark, layer)
                .transform.localRotation = Quaternion.Euler(-18f, 0, 0);
            Part("CrossbowStock", anchor, PrimitiveType.Cube, new Vector3(0, 0, -0.42f), new Vector3(0.13f, 0.12f, 0.90f), dark, layer);
            Part("CrossbowArms", anchor, PrimitiveType.Cube, new Vector3(0, 0, -0.72f), new Vector3(0.92f, 0.09f, 0.12f), metal, layer);
            Part("CrossbowString", anchor, PrimitiveType.Cube, new Vector3(0, 0.015f, -0.62f), new Vector3(0.78f, 0.018f, 0.018f), accent, layer);
            GameObject bolt = Part("CrossbowBolt", anchor, PrimitiveType.Cylinder, new Vector3(0, 0.10f, -0.55f), new Vector3(0.025f, 0.52f, 0.025f), accent, layer);
            bolt.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            return;
        }
        if (weapon == HeroWeapon.Shield)
        {
            BuildShield(leftArm, metal, accent, dark, rank, appearanceSeed, layer, "Equipped");
            return;
        }
        if (weapon == HeroWeapon.Mace || weapon == HeroWeapon.Warhammer || weapon == HeroWeapon.Axe)
        {
            float length = weapon == HeroWeapon.Warhammer ? 1.25f : 1.05f;
            Part("ImpactHandle", rightArm, PrimitiveType.Cylinder, new Vector3(0.17f, -0.30f, -0.16f), new Vector3(0.055f, length * 0.5f, 0.055f), dark, layer);
            Vector3 headPosition = new Vector3(0.17f, -0.30f + length * 0.55f, -0.16f);
            if (weapon == HeroWeapon.Mace)
            {
                Part("MaceHead", rightArm, PrimitiveType.Sphere, headPosition, new Vector3(0.25f, 0.25f, 0.25f), metal, layer);
                for (int i = 0; i < 4; i++)
                    Part("MaceFlange", rightArm, PrimitiveType.Cube, headPosition + new Vector3((i - 1.5f) * 0.11f, 0, 0), new Vector3(0.055f, 0.34f, 0.10f), accent, layer)
                        .transform.localRotation = Quaternion.Euler(0, 0, i * 45f);
            }
            else if (weapon == HeroWeapon.Axe)
            {
                GameObject axe = MeshPart("AxeBlade", rightArm, AxeBladeMesh(), headPosition + new Vector3(-0.17f, 0, 0), new Vector3(0.48f, 0.42f, 0.10f), metal, layer);
                axe.transform.localRotation = Quaternion.Euler(0, 0, appearanceSeed % 2 == 0 ? 5f : -5f);
            }
            else
            {
                Part("HammerHead", rightArm, PrimitiveType.Cube, headPosition, new Vector3(0.56f, 0.25f, 0.27f), metal, layer);
                Part("HammerFaceL", rightArm, PrimitiveType.Cube, headPosition + new Vector3(-0.32f, 0, 0), new Vector3(0.16f, 0.32f, 0.34f), accent, layer);
                MeshPart("HammerSpike", rightArm, BladeMesh(), headPosition + new Vector3(0.38f, 0, 0), new Vector3(0.13f, 0.42f, 0.13f), metal, layer)
                    .transform.localRotation = Quaternion.Euler(0, 0, -90f);
            }
            AddWeaponRankOrnament(rightArm, rank, accent, new Vector3(0.17f, -0.48f, -0.19f), layer);
            return;
        }
        if (weapon == HeroWeapon.Staff)
        {
            Part("StaffShaft", rightArm, PrimitiveType.Cylinder, new Vector3(0.17f, -0.04f, -0.16f), new Vector3(0.055f, 0.83f, 0.055f), dark, layer);
            Part("StaffCrown", rightArm, PrimitiveType.Sphere, new Vector3(0.17f, 0.83f, -0.16f), new Vector3(0.27f, 0.27f, 0.27f), accent, layer);
            Part("StaffCore", rightArm, PrimitiveType.Sphere, new Vector3(0.17f, 0.83f, -0.31f), new Vector3(0.13f, 0.13f, 0.08f), metal, layer);
            for (int side = -1; side <= 1; side += 2)
                MeshPart("StaffProng", rightArm, HairLockMesh(), new Vector3(0.17f + side * 0.19f, 0.77f, -0.16f), new Vector3(0.12f, 0.38f, 0.09f), metal, layer)
                    .transform.localRotation = Quaternion.Euler(0, 0, side * -28f);
            return;
        }
        if (weapon == HeroWeapon.Spear || weapon == HeroWeapon.ShortSpear)
        {
            bool compact = weapon == HeroWeapon.ShortSpear;
            float shaftHalf = compact ? 0.59f : 0.88f;
            float headY = compact ? 0.62f : 0.92f;
            Part("SpearShaft", rightArm, PrimitiveType.Cylinder, new Vector3(0.17f, -0.03f, -0.16f), new Vector3(0.052f, shaftHalf, 0.052f), dark, layer);
            MeshPart("SpearHead", rightArm, BladeMesh(), new Vector3(0.17f, headY, -0.16f), new Vector3(0.25f, compact ? 0.38f : 0.50f, 0.10f), metal, layer);
            Part("SpearBinding", rightArm, PrimitiveType.Cylinder, new Vector3(0.17f, compact ? 0.46f : 0.68f, -0.16f), new Vector3(0.09f, 0.11f, 0.09f), accent, layer);
            AddWeaponRankOrnament(rightArm, rank, accent, new Vector3(0.17f, compact ? 0.36f : 0.58f, -0.19f), layer);
            return;
        }

        float bladeLength = weapon == HeroWeapon.LongSword ? 1.20f : weapon == HeroWeapon.ShortSword ? 0.66f : weapon == HeroWeapon.Dagger ? 0.44f : 0.88f;
        float bladeWidth = weapon == HeroWeapon.LongSword ? 0.24f : weapon == HeroWeapon.Dagger ? 0.14f : 0.19f;
        // Keep the sword visibly outside the forearm. Parenting every blade
        // directly to the arm made it look like a straight extension of it.
        GameObject weaponAnchorObject = new GameObject("SwordGripAnchor");
        weaponAnchorObject.layer = layer;
        weaponAnchorObject.transform.SetParent(rightArm, false);
        // The grip pivot sits inside the procedural hand (the hand centre is
        // y=-0.79 on the arm joint). The former forearm pivot left a visible
        // gap and made the sword float parallel to the arm.
        weaponAnchorObject.transform.localPosition = new Vector3(0f, -0.79f, -0.04f);
        // The blade leaves the fist toward the character's front instead of
        // climbing back along the forearm. This also keeps its silhouette
        // separate from the arm when viewed from an isometric camera.
        weaponAnchorObject.transform.localRotation = Quaternion.Euler(rusty ? 58f : 52f, -10f, rusty ? -31f : -25f);
        Transform weaponAnchor = weaponAnchorObject.transform;
        Vector3 guard = new Vector3(0, -0.22f, 0);
        Part(rusty ? "RustyGrip" : "WeaponGrip", weaponAnchor, PrimitiveType.Cylinder, new Vector3(0, 0.02f, 0),
            new Vector3(0.055f, 0.22f, 0.055f), dark, layer);
        GameObject crossguard = Part(rusty ? "RustyGuard" : "WeaponGuard", weaponAnchor, PrimitiveType.Cube, guard,
            new Vector3(weapon == HeroWeapon.Dagger ? 0.30f : 0.43f, 0.065f, 0.10f), accent, layer);
        crossguard.transform.localRotation = Quaternion.Euler(0, 0, rusty ? -7f : (appearanceSeed % 3 - 1) * 4f);
        MeshPart(rusty ? "RustySwordBlade" : weapon + "Blade", weaponAnchor, BladeMesh(),
            new Vector3(0, -(bladeLength * 0.5f + 0.25f), 0), new Vector3(bladeWidth, bladeLength, 0.10f), metal, layer);
        Part("WeaponPommel", weaponAnchor, PrimitiveType.Sphere, new Vector3(0, 0.25f, 0), new Vector3(0.10f, 0.10f, 0.10f), accent, layer);
        if (rusty)
        {
            Part("RustPatchA", weaponAnchor, PrimitiveType.Cube, new Vector3(-0.04f, -0.34f, -0.056f), new Vector3(0.10f, 0.12f, 0.012f), accent, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, 18f);
            Part("RustPatchB", weaponAnchor, PrimitiveType.Cube, new Vector3(0.03f, -0.59f, -0.056f), new Vector3(0.07f, 0.09f, 0.012f), accent, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, -11f);
        }
        else AddWeaponRankOrnament(weaponAnchor, rank, accent, new Vector3(0, 0.03f, -0.07f), layer);

        // A second blade is created only by AttachOffhand when an actual item
        // occupies that slot. Role alone must never invent equipment.
    }

    static void BuildShield(Transform arm, Material metal, Material accent, Material dark, int rank, int appearanceSeed, int layer, string prefix)
    {
        GameObject shield = Part(prefix + "Shield", arm, PrimitiveType.Cylinder, new Vector3(-0.08f, -0.43f, -0.27f),
            new Vector3(0.56f, 0.075f, 0.68f), metal, layer);
        shield.transform.localRotation = Quaternion.Euler(90, 0, 0);
        Part(prefix + "ShieldBoss", arm, PrimitiveType.Sphere, new Vector3(-0.08f, -0.43f, -0.36f), new Vector3(0.19f, 0.15f, 0.10f), accent, layer);
        Part(prefix + "ShieldBandV", arm, PrimitiveType.Cube, new Vector3(-0.08f, -0.43f, -0.35f), new Vector3(0.09f, 0.92f, 0.055f), dark, layer);
        Part(prefix + "ShieldBandH", arm, PrimitiveType.Cube, new Vector3(-0.08f, -0.43f, -0.36f), new Vector3(0.75f, 0.09f, 0.055f), dark, layer);
        if (rank >= (int)EquipmentRank.B)
            Part(prefix + "ShieldCrest", arm, PrimitiveType.Cube, new Vector3(-0.08f, -0.18f, -0.40f), new Vector3(0.18f, 0.18f, 0.045f), accent, layer)
                .transform.localRotation = Quaternion.Euler(0, 0, appearanceSeed % 2 == 0 ? 45f : 0f);
    }

    static void AddWeaponRankOrnament(Transform arm, int rank, Material accent, Vector3 position, int layer)
    {
        if (rank < (int)EquipmentRank.B) return;
        Part("WeaponRankGem", arm, PrimitiveType.Sphere, position, new Vector3(0.095f, 0.115f, 0.06f), accent, layer);
    }

    static Mesh taperedBoxMesh, taperedTorsoMesh, hairLockMesh, capePanelMesh, bladeMesh, axeBladeMesh;

    static Mesh TaperedBoxMesh()
    {
        if (taperedBoxMesh == null) taperedBoxMesh = CreateTaperedPrism("AnimeTaperedBox", 0.50f, 0.50f, 0.43f, 0.43f);
        return taperedBoxMesh;
    }

    static Mesh TaperedTorsoMesh()
    {
        if (taperedTorsoMesh == null) taperedTorsoMesh = CreateTaperedPrism("AnimeTorso", 0.38f, 0.44f, 0.55f, 0.38f);
        return taperedTorsoMesh;
    }

    static Mesh HairLockMesh()
    {
        if (hairLockMesh == null) hairLockMesh = CreateTaperedPrism("AnimeHairLock", 0.09f, 0.34f, 0.50f, 0.50f);
        return hairLockMesh;
    }

    static Mesh CapePanelMesh()
    {
        if (capePanelMesh == null) capePanelMesh = CreateTaperedPrism("AnimeCapePanel", 0.50f, 0.50f, 0.36f, 0.46f);
        return capePanelMesh;
    }

    static Mesh BladeMesh()
    {
        if (bladeMesh == null) bladeMesh = CreateTaperedPrism("AnimeBlade", 0.32f, 0.50f, 0.035f, 0.36f);
        return bladeMesh;
    }

    static Mesh AxeBladeMesh()
    {
        if (axeBladeMesh != null) return axeBladeMesh;
        axeBladeMesh = CreateExtrudedPolygon("AnimeAxeBlade", new[]
        {
            new Vector2(-0.50f, -0.42f), new Vector2(0.24f, -0.30f), new Vector2(0.24f, 0.42f),
            new Vector2(-0.28f, 0.50f), new Vector2(-0.48f, 0.18f)
        });
        return axeBladeMesh;
    }

    static Mesh CreateTaperedPrism(string name, float bottomHalfX, float bottomHalfZ, float topHalfX, float topHalfZ)
    {
        Vector3[] corners =
        {
            new Vector3(-bottomHalfX, -0.5f, -bottomHalfZ), new Vector3(bottomHalfX, -0.5f, -bottomHalfZ),
            new Vector3(bottomHalfX, -0.5f, bottomHalfZ), new Vector3(-bottomHalfX, -0.5f, bottomHalfZ),
            new Vector3(-topHalfX, 0.5f, -topHalfZ), new Vector3(topHalfX, 0.5f, -topHalfZ),
            new Vector3(topHalfX, 0.5f, topHalfZ), new Vector3(-topHalfX, 0.5f, topHalfZ)
        };
        return CreateHardEdgedMesh(name, corners, new[]
        {
            0, 1, 2, 0, 2, 3, 7, 6, 5, 7, 5, 4,
            0, 4, 5, 0, 5, 1, 1, 5, 6, 1, 6, 2,
            2, 6, 7, 2, 7, 3, 3, 7, 4, 3, 4, 0
        });
    }

    static Mesh CreateExtrudedPolygon(string name, Vector2[] polygon)
    {
        int count = polygon.Length;
        var vertices = new Vector3[count * 2];
        for (int i = 0; i < count; i++)
        {
            vertices[i] = new Vector3(polygon[i].x, polygon[i].y, -0.5f);
            vertices[i + count] = new Vector3(polygon[i].x, polygon[i].y, 0.5f);
        }
        var triangles = new List<int>();
        for (int i = 1; i < count - 1; i++)
        {
            triangles.Add(0); triangles.Add(i + 1); triangles.Add(i);
            triangles.Add(count); triangles.Add(count + i); triangles.Add(count + i + 1);
        }
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            triangles.Add(i); triangles.Add(next); triangles.Add(count + next);
            triangles.Add(i); triangles.Add(count + next); triangles.Add(count + i);
        }
        return CreateHardEdgedMesh(name, vertices, triangles.ToArray());
    }

    static Mesh CreateHardEdgedMesh(string name, Vector3[] sourceVertices, int[] sourceTriangles)
    {
        // Duplicate triangle vertices so every face keeps a crisp normal. The
        // toon bands and outline remain readable even when the avatar is tiny.
        Vector3[] vertices = new Vector3[sourceTriangles.Length];
        int[] triangles = new int[sourceTriangles.Length];
        Vector2[] uv = new Vector2[sourceTriangles.Length];
        for (int i = 0; i < sourceTriangles.Length; i++)
        {
            vertices[i] = sourceVertices[sourceTriangles[i]];
            triangles[i] = i;
            uv[i] = new Vector2(vertices[i].x + 0.5f, vertices[i].y + 0.5f);
        }
        var mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mesh.UploadMeshData(true);
        return mesh;
    }

    static GameObject MeshPart(string name, Transform parent, Mesh mesh, Vector3 position, Vector3 scale, Material material, int layer)
    {
        var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        part.layer = layer;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<MeshFilter>().sharedMesh = mesh;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return part;
    }

    static GameObject Part(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material, int layer)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name; part.layer = layer;
        part.transform.SetParent(parent, false); part.transform.localPosition = position; part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>(); renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying) Object.Destroy(collider);
            else Object.DestroyImmediate(collider);
        }
        return part;
    }

    static Color EquipmentRankColor(int rank)
    {
        if (rank < 0) return new Color(0.50f, 0.54f, 0.59f);
        switch ((EquipmentRank)Mathf.Clamp(rank, 0, (int)EquipmentRank.Z))
        {
            case EquipmentRank.E: return new Color(0.35f, 0.82f, 0.43f);
            case EquipmentRank.D: return new Color(0.24f, 0.62f, 1f);
            case EquipmentRank.C: return new Color(0.38f, 0.82f, 0.95f);
            case EquipmentRank.B: return new Color(0.68f, 0.35f, 1f);
            case EquipmentRank.A: return new Color(1f, 0.52f, 0.18f);
            case EquipmentRank.S: return new Color(1f, 0.82f, 0.20f);
            case EquipmentRank.Z: return new Color(0.92f, 0.98f, 1f);
            default: return new Color(0.70f, 0.75f, 0.80f);
        }
    }

    static Color EyeColor(int index)
    {
        Color[] palette =
        {
            new Color(0.20f, 0.58f, 0.92f), new Color(0.18f, 0.72f, 0.53f), new Color(0.62f, 0.32f, 0.90f),
            new Color(0.74f, 0.45f, 0.20f), new Color(0.22f, 0.82f, 0.88f), new Color(0.78f, 0.22f, 0.36f)
        };
        return palette[Mathf.Abs(index) % palette.Length];
    }

    static Color RoleColor(HeroRole role, double variant)
    {
        Color baseColor;
        switch (role)
        {
            case HeroRole.Guardian: baseColor = new Color(0.16f, 0.38f, 0.70f); break;
            case HeroRole.Duelist: baseColor = new Color(0.60f, 0.16f, 0.42f); break;
            case HeroRole.Ranger: baseColor = new Color(0.11f, 0.52f, 0.40f); break;
            case HeroRole.Arcanist: baseColor = new Color(0.44f, 0.20f, 0.70f); break;
            case HeroRole.Support: baseColor = new Color(0.20f, 0.58f, 0.62f); break;
            default: baseColor = new Color(0.67f, 0.31f, 0.10f); break;
        }
        return Color.Lerp(baseColor, variant > 0.5 ? Color.white : Color.black, 0.10f + (float)variant * 0.08f);
    }

    static Color Skin(int index)
    {
        Color[] palette = { new Color(0.98f,0.79f,0.64f), new Color(0.88f,0.63f,0.45f), new Color(0.67f,0.43f,0.30f),
            new Color(0.43f,0.27f,0.20f), new Color(0.94f,0.70f,0.54f), new Color(0.76f,0.52f,0.38f) };
        return palette[index % palette.Length];
    }

    static Color RaceSkin(HeroRace race, int index)
    {
        if (race == HeroRace.Sylvan) return Color.Lerp(Skin(index), new Color(0.55f, 0.78f, 0.50f), 0.22f);
        if (race == HeroRace.Fae) return Color.Lerp(Skin(index), new Color(0.62f, 0.75f, 1f), 0.28f);
        if (race == HeroRace.Demonkin) return Color.Lerp(Skin(index), new Color(0.50f, 0.12f, 0.18f), 0.35f);
        if (race == HeroRace.Draconid) return new Color(0.32f, 0.55f, 0.43f);
        if (race == HeroRace.Revenant) return new Color(0.55f, 0.62f, 0.68f);
        return Skin(index);
    }

    static void BuildRaceFeatures(HeroRace race, Transform head, Transform root, Material skin, Material hair, Material accent, int layer)
    {
        if (race == HeroRace.Sylvan || race == HeroRace.Fae || race == HeroRace.Beastkin)
        {
            Part("RaceEarL", head, PrimitiveType.Cube, new Vector3(-0.36f, 0.04f, 0), new Vector3(0.28f, 0.10f, 0.12f), skin, layer).transform.localRotation = Quaternion.Euler(0, 0, 18);
            Part("RaceEarR", head, PrimitiveType.Cube, new Vector3(0.36f, 0.04f, 0), new Vector3(0.28f, 0.10f, 0.12f), skin, layer).transform.localRotation = Quaternion.Euler(0, 0, -18);
        }
        if (race == HeroRace.Demonkin || race == HeroRace.Draconid)
        {
            Part("RaceHornL", head, PrimitiveType.Cylinder, new Vector3(-0.2f, 0.38f, 0), new Vector3(0.07f, 0.25f, 0.07f), accent, layer).transform.localRotation = Quaternion.Euler(0, 0, -20);
            Part("RaceHornR", head, PrimitiveType.Cylinder, new Vector3(0.2f, 0.38f, 0), new Vector3(0.07f, 0.25f, 0.07f), accent, layer).transform.localRotation = Quaternion.Euler(0, 0, 20);
        }
        if (race == HeroRace.Fae)
        {
            Part("FaeWingL", root, PrimitiveType.Cube, new Vector3(-0.48f, 1.38f, 0.28f), new Vector3(0.42f, 0.72f, 0.05f), accent, layer).transform.localRotation = Quaternion.Euler(0, 18, -24);
            Part("FaeWingR", root, PrimitiveType.Cube, new Vector3(0.48f, 1.38f, 0.28f), new Vector3(0.42f, 0.72f, 0.05f), accent, layer).transform.localRotation = Quaternion.Euler(0, -18, 24);
        }
    }

    static Color Hair(int index)
    {
        Color[] palette = { new Color(0.08f,0.06f,0.05f), new Color(0.26f,0.12f,0.05f), new Color(0.65f,0.54f,0.30f),
            new Color(0.72f,0.73f,0.78f), new Color(0.13f,0.20f,0.32f), new Color(0.34f,0.08f,0.11f),
            new Color(0.12f,0.38f,0.36f), new Color(0.38f,0.20f,0.48f) };
        return palette[index % palette.Length];
    }

    public static Color RarityColor(int stars)
    {
        if (stars <= 2) return new Color(0.68f, 0.37f, 0.17f); // bronze
        if (stars <= 4) return new Color(0.76f, 0.82f, 0.90f); // prata
        if (stars <= 6) return new Color(1f, 0.72f, 0.18f);    // ouro
        return new Color(0.48f, 0.92f, 1f);                   // diamante
    }
}

public sealed class ProceduralAvatarMaterials : MonoBehaviour
{
    readonly List<Material> materials = new List<Material>();
    public IReadOnlyList<Material> Materials => materials;
    public Material Make(Shader shader, Color color) => Make(shader, color, 0f);

    public Material Make(Shader shader, Color color, float emission)
    {
        Material material = new Material(shader) { color = color };
        if (material.HasProperty("_ShadowColor")) material.SetColor("_ShadowColor", new Color(0.18f, 0.22f, 0.34f, 1f));
        if (material.HasProperty("_RimColor")) material.SetColor("_RimColor", Color.Lerp(color, new Color(0.42f, 0.84f, 1f), 0.42f));
        if (material.HasProperty("_RimStrength")) material.SetFloat("_RimStrength", emission > 0 ? 0.48f : 0.28f);
        if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", color);
        if (material.HasProperty("_Emission")) material.SetFloat("_Emission", emission);
        if (material.HasProperty("_OutlineColor")) material.SetColor("_OutlineColor", new Color(0.012f, 0.018f, 0.04f, 1f));
        if (material.HasProperty("_OutlineWidth")) material.SetFloat("_OutlineWidth", 0.012f);
        materials.Add(material);
        return material;
    }
    void OnDestroy() { foreach (Material material in materials) if (material != null) Destroy(material); }
}

public sealed class ProceduralAvatarMotion : MonoBehaviour
{
    ModularCharacterView modular;
    MeshyCreatureView creature,meshyMount;
    public void BindMeshy(MeshyCreatureView view) { creature=view; }
    public void BindMeshyMount(MeshyCreatureView view) { meshyMount=view; }
    CharacterPresentationBudget presentationBudget;
    public void SetPresentationCamera(Camera camera)
    {
        if (PresentationPerformance.Enabled && presentationBudget == null)
            presentationBudget = new CharacterPresentationBudget(camera, transform, modular);
    }
    public void BindModular(ModularCharacterView view) { modular = view; }
    public void SetBaseActivity(bool working) { if (modular != null) modular.BaseWorking = working; }
    Transform torso, pelvis, leftArm, rightArm, leftLeg, rightLeg;
    Quaternion torsoBase, leftArmBase, rightArmBase, leftLegBase, rightLegBase;
    Vector3 restLocalPosition, torsoBaseScale;
    Vector3 previousWorld;
    IReadOnlyList<Material> materials;
    readonly List<Color> baseColors = new List<Color>();
    float lastExternal = -10;
    float lastMovedAt = -10;
    public int PoseUpdates { get; private set; }
    public bool IsWalking { get; private set; }

    public void Initialize(Transform body, Transform hips, Transform armL, Transform armR, Transform legL, Transform legR, IReadOnlyList<Material> ownedMaterials)
    {
        torso = body; pelvis = hips; leftArm = armL; rightArm = armR; leftLeg = legL; rightLeg = legR;
        torsoBase = torso.localRotation; leftArmBase = leftArm.localRotation; rightArmBase = rightArm.localRotation;
        leftLegBase = leftLeg.localRotation; rightLegBase = rightLeg.localRotation;
        restLocalPosition = transform.localPosition;
        torsoBaseScale = torso.localScale;
        materials = ownedMaterials; baseColors.Clear();
        for (int i = 0; i < materials.Count; i++) baseColors.Add(materials[i].color);
        previousWorld = transform.parent == null ? transform.position : transform.parent.position;
    }

    public void CaptureRestTransform()
    {
        if(creature!=null)creature.CaptureRestTransform();
        if(meshyMount!=null)meshyMount.CaptureRestTransform();
        restLocalPosition = transform.localPosition;
        previousWorld = transform.parent == null ? transform.position : transform.parent.position;
        lastMovedAt = -10;
        IsWalking = false;
    }

    public void Apply(CombatUnit unit, float clock)
    {
        if (presentationBudget != null && !presentationBudget.ShouldSample(unit, clock)) return;
        if(meshyMount!=null)meshyMount.Apply(unit,clock);
        if(creature!=null){creature.Apply(unit,clock);IsWalking=creature.IsWalking;PoseUpdates++;return;}
        if (modular != null) { modular.Apply(unit, clock); IsWalking = modular.IsWalking; PoseUpdates++; return; }
        if (unit == null || torso == null) return;
        lastExternal = Time.unscaledTime;
        Vector3 position = transform.parent == null ? transform.position : transform.parent.position;
        Vector3 delta = position - previousWorld;
        bool movedThisFrame = delta.sqrMagnitude > 0.00002f && unit.hp > 0;
        if (movedThisFrame)
        {
            lastMovedAt = Time.unscaledTime;
        }
        previousWorld = position;
        // Simulation positions advance every 50 ms, while this view renders every frame.
        // Keep Walk active briefly between ticks instead of falling back to Idle.
        IsWalking = unit.hp > 0 && Time.unscaledTime - lastMovedAt < 0.12f;
        float stride = IsWalking ? Mathf.Sin(clock * 10f) * 34f : 0f;
        Pose(stride, IsWalking, unit.attackEffect > 0, unit.hp <= 0, unit.flash > 0, unit.guardTime > 0, clock);
        Color tint = unit.hp <= 0 ? new Color(0.38f,0.40f,0.43f) : unit.flash > 0 ? Color.white :
            !string.IsNullOrEmpty(unit.pendingTargetId) ? new Color(1f,0.55f,0.18f) : unit.guardTime > 0 ? new Color(0.35f,0.78f,1f) : Color.white;
        for (int i = 0; i < materials.Count && i < baseColors.Count; i++) materials[i].color = Color.Lerp(baseColors[i], tint, tint == Color.white && unit.flash <= 0 ? 0 : 0.58f);
    }

    void Update()
    {
        if (torso != null && Time.unscaledTime - lastExternal > 0.15f)
        {
            IsWalking = false;
            Pose(0, false, false, false, false, false, Time.unscaledTime);
        }
    }

    void Pose(float stride, bool moving, bool attack, bool dead, bool hurt, bool guarded, float clock)
    {
        PoseUpdates++;
        if (dead)
        {
            transform.localPosition = restLocalPosition + new Vector3(0, 0.18f, 0);
            transform.localRotation = Quaternion.Euler(0, 0, 82);
            return;
        }
        float breath = Mathf.Sin(clock * 2.4f);
        float stepBob = moving ? Mathf.Abs(Mathf.Sin(clock * 10f)) * 0.045f : 0;
        transform.localPosition = restLocalPosition + new Vector3(0, stepBob, hurt ? -0.11f : 0);
        torso.localScale = new Vector3(torsoBaseScale.x * (1f + breath * 0.018f), torsoBaseScale.y * (1f + breath * 0.025f), torsoBaseScale.z);
        leftArm.localRotation = leftArmBase * Quaternion.Euler(moving ? stride : 0, 0, 0);
        rightArm.localRotation = rightArmBase * Quaternion.Euler(attack ? -112 : moving ? -stride : 0, guarded ? -26 : 0, 0);
        leftLeg.localRotation = leftLegBase * Quaternion.Euler(moving ? -stride : 0, 0, 0);
        rightLeg.localRotation = rightLegBase * Quaternion.Euler(moving ? stride : 0, 0, 0);
        torso.localRotation = torsoBase * Quaternion.Euler(hurt ? -10 : 0, attack ? -12 : 0, moving ? breath * 2.5f : 0);
        pelvis.localRotation = Quaternion.Euler(0, 0, moving ? -breath * 2.5f : 0);
    }
}
