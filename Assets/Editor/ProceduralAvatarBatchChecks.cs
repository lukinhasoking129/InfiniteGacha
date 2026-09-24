using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Structural regression checks for the runtime-built anime avatars.</summary>
public static class ProceduralAvatarBatchChecks
{
    public static void RunBatch()
    {
        Require(GameSaveService.IsValidationSession,
            "Execute os checks de avatar com -infiniteGachaValidation para não tocar na campanha local.");
        GameObject host = null;
        bool previousVisualMode = ModularCharacterFactory.UseLegacyForComparison;
        try
        {
            // Keep the legacy assertions for species/equipment outside the slice,
            // and run the FBX/rig/UV/determinism suite for the new renderer.
            if (ModularCharacterFactory.Definition != null) ModularCharacterChecks.Run();
            ModularCharacterFactory.UseLegacyForComparison = true;
            GameSaveData save = GameSaveService.Current;
            save.heroes.Clear();
            save.equipmentInventory.Clear();

            host = new GameObject("AvatarValidationHost");
            HeroInstance rustyHero = Hero("rusty", "Lina", 24817);
            save.heroes.Add(rustyHero);
            GameObject rusty = ProceduralAvatarFactory.Build(rustyHero, host.transform, 0);
            Require(FindDeep(rusty.transform, "RustySwordBlade") == null,
                "A espada enferrujada temporária vazou da missão para o avatar do Nexus.");
            Require(FindDeep(rusty.transform, "EyeWhiteL") != null && FindDeep(rusty.transform, "HairFringe") != null,
                "Rosto anime ou cabelo em camadas ausente.");

            HeroInstance gearedHero = Hero("geared", "Kael", 79133);
            EquipmentInstance sword = Item("blade-a", EquipmentKind.Weapon, HeroWeapon.LongSword, HeroArmor.None, EquipmentRank.A, 771);
            EquipmentInstance shield = Item("shield-b", EquipmentKind.Weapon, HeroWeapon.Shield, HeroArmor.None, EquipmentRank.B, 519);
            EquipmentInstance plate = Item("plate-s", EquipmentKind.Armor, HeroWeapon.None, HeroArmor.Plate, EquipmentRank.S, 913);
            save.equipmentInventory.Add(sword); save.equipmentInventory.Add(shield); save.equipmentInventory.Add(plate);
            gearedHero.weapon = HeroWeapon.LongSword;
            gearedHero.offHandWeapon = HeroWeapon.Shield;
            gearedHero.armor = HeroArmor.Plate;
            gearedHero.equippedMainHandId = gearedHero.equippedWeaponId = sword.instanceId;
            gearedHero.equippedOffHandId = shield.instanceId;
            gearedHero.equippedArmorId = plate.instanceId;
            save.heroes.Add(gearedHero);

            GameObject geared = ProceduralAvatarFactory.Build(gearedHero, host.transform, 0);
            Require(FindDeep(geared.transform, "RustySwordBlade") == null, "Equipamento real ainda foi renderizado como espada enferrujada.");
            Require(FindDeep(geared.transform, "LongSwordBlade") != null, "Espada longa equipada não apareceu.");
            Transform swordAnchor = FindDeep(geared.transform, "SwordGripAnchor");
            Transform swordBlade = FindDeep(geared.transform, "LongSwordBlade");
            Require(swordAnchor != null && swordBlade != null && swordBlade.localPosition.y < -0.5f &&
                Quaternion.Angle(swordAnchor.localRotation, Quaternion.identity) > 35f,
                "A espada ainda flutua/sube linearmente sobre o antebraço em vez de sair da mão.");
            Require(FindDeep(geared.transform, "OffHandShield") != null, "Escudo secundário equipado não apareceu.");
            Require(FindDeep(geared.transform, "PlateCuirass") != null && FindDeep(geared.transform, "PlateGreave") != null,
                "Armadura de placas não possui silhueta completa.");
            Require(FindDeep(geared.transform, "ArmorRankGem") != null && FindDeep(geared.transform, "WeaponRankGem") != null,
                "Rank alto não alterou visualmente arma e armadura.");
            Require(geared.GetComponentsInChildren<Renderer>(true).Length <= 90,
                "Avatar ultrapassou o orçamento de 90 renderizadores.");

            HeroInstance archer = Hero("bow-user", "AYLA • ARQUEIRA", 33917);
            EquipmentInstance bow = Item("bow-c", EquipmentKind.Weapon, HeroWeapon.Bow, HeroArmor.None, EquipmentRank.C, 181);
            save.equipmentInventory.Add(bow);
            archer.weapon = HeroWeapon.Bow;
            archer.equippedMainHandId = archer.equippedWeaponId = bow.instanceId;
            save.heroes.Add(archer);
            GameObject bowAvatar = ProceduralAvatarFactory.Build(archer, host.transform, 0);
            Transform bowAnchor = FindDeep(bowAvatar.transform, "BowHandAnchor");
            Require(bowAnchor != null && bowAnchor.parent != null && bowAnchor.parent.name == "RightArmJoint" &&
                bowAnchor.localPosition.y < -0.68f && FindDeep(bowAvatar.transform, "NockedArrow") != null,
                "O arco não está preso à mão direita ou não possui flecha orientada para disparo.");

            HeroInstance crossbowman = Hero("crossbow-user", "DORAN • BESTEIRO", 44981);
            EquipmentInstance crossbow = Item("crossbow-b", EquipmentKind.Weapon, HeroWeapon.Crossbow, HeroArmor.None, EquipmentRank.B, 281);
            save.equipmentInventory.Add(crossbow);
            crossbowman.weapon = HeroWeapon.Crossbow;
            crossbowman.equippedMainHandId = crossbowman.equippedWeaponId = crossbow.instanceId;
            save.heroes.Add(crossbowman);
            GameObject crossbowAvatar = ProceduralAvatarFactory.Build(crossbowman, host.transform, 0);
            Transform crossbowAnchor = FindDeep(crossbowAvatar.transform, "CrossbowHandAnchor");
            Require(crossbowAnchor != null && crossbowAnchor.parent != null && crossbowAnchor.parent.name == "RightArmJoint" &&
                crossbowAnchor.localPosition.y < -0.68f && FindDeep(crossbowAvatar.transform, "CrossbowBolt") != null,
                "A besta não está presa à mão direita ou não possui virote alinhado.");

            ProceduralAvatarMaterials materials = geared.GetComponent<ProceduralAvatarMaterials>();
            bool hasEmission = false;
            foreach (Material material in materials.Materials)
                if (material != null && material.HasProperty("_Emission") && material.GetFloat("_Emission") > 0.2f) hasEmission = true;
            Require(hasEmission, "Equipamento de rank alto não ativou detalhe emissivo toon.");

            var unit = new CombatUnit { id = "mission-rusty", name = "Mira", visualSeed = 117,
                role = HeroRole.Vanguard, race = HeroRace.Human, gender = HeroGender.Feminino,
                weapon = HeroWeapon.Sword, usingRustyWeapon = true, armor = HeroArmor.None, starGrade = 1,
                hp = 100, maxHp = 100 };
            GameObject missionAvatar = ProceduralAvatarFactory.Build(unit, host.transform, 0);
            Require(FindDeep(missionAvatar.transform, "RustySwordBlade") != null,
                "Unidade de missão perdeu a espada enferrujada de fallback.");

            Quaternion eastFacing = ProceduralAvatarFactory.RotationForMovement(Vector3.right);
            Vector3 visibleFaceDirection = eastFacing * Vector3.back;
            Require(Vector3.Dot(visibleFaceDirection.normalized, Vector3.right) > 0.999f,
                "O eixo visual do rosto não aponta para a direção do deslocamento.");
            GameObject movingActor = new GameObject("FacingValidationActor");
            movingActor.transform.SetParent(host.transform, false);
            GameObject movingAvatar = ProceduralAvatarFactory.Build(unit, movingActor.transform, 0);
            ProceduralAvatarMotion movingMotion = movingAvatar.GetComponent<ProceduralAvatarMotion>();
            movingActor.transform.position = Vector3.right;
            movingMotion.Apply(unit, 1f);
            Require(Quaternion.Angle(movingAvatar.transform.localRotation, Quaternion.identity) < 0.01f,
                "A animação interna voltou a girar o avatar por cima do contêiner de movimento.");

            Debug.Log("[Avatar anime] PASSOU: rosto/cabelo, fallback somente na missão, slots equipados, ranks, orientação e orçamento visual validados.");
        }
        catch (Exception exception)
        {
            Debug.LogError("[Avatar anime] FALHOU: " + exception);
            throw;
        }
        finally
        {
            ModularCharacterFactory.UseLegacyForComparison = previousVisualMode;
            if (host != null) UnityEngine.Object.DestroyImmediate(host);
        }
    }

    /// <summary>
    /// Renders the procedural models without any arena/UI dependency. Run with
    /// -batchmode (and a real D3D device, without -nographics).
    /// </summary>
    public static void CaptureShowcase()
    {
        Require(GameSaveService.IsValidationSession,
            "Execute o showcase com -infiniteGachaValidation para não tocar na campanha local.");
        RunBatch();

        GameObject stage = null;
        RenderTexture target = null;
        Texture2D capture = null;
        RenderTexture previous = RenderTexture.active;
        int oldAntiAliasing = QualitySettings.antiAliasing;
        try
        {
            GameSaveData save = GameSaveService.Current;
            save.heroes.Clear();
            save.equipmentInventory.Clear();
            stage = new GameObject("AnimeAvatarShowcase");

            Shader toon = Resources.Load<Shader>("AnimeToon");
            Require(toon != null && toon.isSupported, "Shader AnimeToon indisponível para o showcase.");
            Shader flat = Shader.Find("Unlit/Color");
            Require(flat != null, "Shader Unlit/Color indisponível para o cenário do showcase.");
            ProceduralAvatarMaterials environment = stage.AddComponent<ProceduralAvatarMaterials>();
            Material backdrop = environment.Make(flat, new Color(0.025f, 0.045f, 0.085f));
            Material floor = environment.Make(flat, new Color(0.065f, 0.095f, 0.14f));
            Material cyan = environment.Make(toon, new Color(0.10f, 0.78f, 0.92f), 0.28f);
            Material violet = environment.Make(toon, new Color(0.56f, 0.28f, 0.94f), 0.22f);
            Material gold = environment.Make(toon, new Color(1.0f, 0.66f, 0.16f), 0.26f);

            ShowcasePrimitive("Backdrop", stage.transform, PrimitiveType.Cube, new Vector3(0, 2.35f, 2.25f),
                new Vector3(13.5f, 6.5f, 0.12f), backdrop);
            ShowcasePrimitive("Floor", stage.transform, PrimitiveType.Cube, new Vector3(0, -0.10f, 0),
                new Vector3(13.5f, 0.18f, 5.0f), floor);
            for (int i = -3; i <= 3; i++)
                ShowcasePrimitive("BackdropRune", stage.transform, PrimitiveType.Cube, new Vector3(i * 1.65f, 2.45f, 2.14f),
                    new Vector3(0.035f, 4.55f, 0.03f), i % 2 == 0 ? cyan : violet).transform.localRotation = Quaternion.Euler(0, 0, i * 7f);

            HeroInstance lina = Hero("showcase-rusty", "LINA • RECRUTA", 24817);
            lina.role = HeroRole.Duelist; lina.starGrade = 1; lina.gender = HeroGender.Feminino;
            save.heroes.Add(lina);

            HeroInstance aerin = Hero("showcase-ranger", "AERIN • BATEDORA", 38119);
            aerin.role = HeroRole.Ranger; aerin.starGrade = 3; aerin.race = HeroRace.Sylvan;
            EquipmentInstance bow = Item("showcase-bow", EquipmentKind.Weapon, HeroWeapon.Bow, HeroArmor.None, EquipmentRank.C, 225);
            EquipmentInstance leather = Item("showcase-leather", EquipmentKind.Armor, HeroWeapon.None, HeroArmor.Leather, EquipmentRank.B, 781);
            save.equipmentInventory.Add(bow); save.equipmentInventory.Add(leather);
            aerin.weapon = HeroWeapon.Bow; aerin.armor = HeroArmor.Leather;
            aerin.equippedMainHandId = aerin.equippedWeaponId = bow.instanceId; aerin.equippedArmorId = leather.instanceId;
            save.heroes.Add(aerin);

            HeroInstance kael = Hero("showcase-guardian", "KAEL • GUARDIÃO", 79133);
            kael.role = HeroRole.Guardian; kael.starGrade = 5; kael.gender = HeroGender.Masculino;
            EquipmentInstance sword = Item("showcase-sword", EquipmentKind.Weapon, HeroWeapon.LongSword, HeroArmor.None, EquipmentRank.A, 771);
            EquipmentInstance shield = Item("showcase-shield", EquipmentKind.Weapon, HeroWeapon.Shield, HeroArmor.None, EquipmentRank.B, 519);
            EquipmentInstance plate = Item("showcase-plate", EquipmentKind.Armor, HeroWeapon.None, HeroArmor.Plate, EquipmentRank.S, 913);
            save.equipmentInventory.Add(sword); save.equipmentInventory.Add(shield); save.equipmentInventory.Add(plate);
            kael.weapon = HeroWeapon.LongSword; kael.offHandWeapon = HeroWeapon.Shield; kael.armor = HeroArmor.Plate;
            kael.equippedMainHandId = kael.equippedWeaponId = sword.instanceId;
            kael.equippedOffHandId = shield.instanceId; kael.equippedArmorId = plate.instanceId;
            save.heroes.Add(kael);

            HeroInstance[] heroes = { lina, aerin, kael };
            Material[] pedestals = { cyan, violet, gold };
            string[] captions =
            {
                "LINA\nESPADA ENFERRUJADA",
                "AERIN\nARCO C  •  COURO B",
                "KAEL\nESPADA A  •  ESCUDO B  •  PLACAS S"
            };
            float[] positions = { -2.65f, 0f, 2.65f };
            for (int i = 0; i < heroes.Length; i++)
            {
                GameObject pedestal = ShowcasePrimitive("Pedestal_" + i, stage.transform, PrimitiveType.Cylinder,
                    new Vector3(positions[i], 0.03f, 0.12f), new Vector3(1.28f, 0.16f, 1.28f), pedestals[i]);
                GameObject avatar = ProceduralAvatarFactory.Build(heroes[i], stage.transform, 0, toon);
                avatar.transform.localPosition = new Vector3(positions[i], 0.13f, 0);
                avatar.transform.localScale = Vector3.one * 1.18f;
                avatar.transform.localRotation = Quaternion.Euler(0, i == 0 ? -8f : i == 2 ? 8f : 0f, 0);
                AddCaption(stage.transform, captions[i], new Vector3(positions[i], 3.48f, 0), pedestals[i].color, 0.023f);
            }

            AddCaption(stage.transform, "INFINITE GACHA  •  PROCEDURAL ANIME CHARACTER SHOWCASE",
                new Vector3(0, 4.25f, 0.25f), new Color(0.82f, 0.92f, 1f), 0.032f);

            GameObject cameraObject = new GameObject("ShowcaseCamera", typeof(Camera));
            cameraObject.transform.SetParent(stage.transform, false);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.018f, 0.028f, 0.052f, 1f);
            camera.allowHDR = false; camera.allowMSAA = true;
            camera.nearClipPlane = 0.05f; camera.farClipPlane = 40f; camera.fieldOfView = 31f;
            camera.aspect = 16f / 9f;
            camera.transform.position = new Vector3(0, 2.18f, -10.8f);
            camera.transform.LookAt(new Vector3(0, 1.72f, 0.05f));

            GameObject keyLight = new GameObject("KeyLight", typeof(Light));
            keyLight.transform.SetParent(stage.transform, false);
            keyLight.transform.rotation = Quaternion.Euler(42f, -32f, 0);
            Light light = keyLight.GetComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.15f;
            light.color = new Color(0.82f, 0.90f, 1f);
            RenderSettings.ambientLight = new Color(0.28f, 0.32f, 0.45f);

            const int width = 1600, height = 900;
            target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            { name = "AvatarShowcaseRT", antiAliasing = 4, useMipMap = false, autoGenerateMips = false };
            target.Create();
            camera.targetTexture = target;
            QualitySettings.antiAliasing = 4;
            camera.Render();
            RenderTexture.active = target;
            capture = new Texture2D(width, height, TextureFormat.RGB24, false);
            capture.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
            capture.Apply(false, false);
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/v024-avatar-showcase.png"));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, capture.EncodeToPNG());
            Require(File.Exists(path) && new FileInfo(path).Length > 16000, "Captura de avatar ficou vazia ou incompleta.");
            Debug.Log("[Avatar anime] CAPTURA: " + path);
        }
        finally
        {
            RenderTexture.active = previous;
            QualitySettings.antiAliasing = oldAntiAliasing;
            if (capture != null) UnityEngine.Object.DestroyImmediate(capture);
            if (target != null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            if (stage != null) UnityEngine.Object.DestroyImmediate(stage);
        }
    }

    static HeroInstance Hero(string id, string name, int seed)
    {
        return new HeroInstance { instanceId = id, displayName = name, visualSeed = seed, gender = HeroGender.Feminino,
            race = HeroRace.Human, role = HeroRole.Duelist, starGrade = 3, level = 1, isAlive = true,
            maxHealth = 70, currentHealth = 70, strength = 8, intelligence = 6, resistance = 7, agility = 9 };
    }

    static EquipmentInstance Item(string id, EquipmentKind kind, HeroWeapon weapon, HeroArmor armor, EquipmentRank rank, int seed)
    {
        return new EquipmentInstance { instanceId = id, displayName = id, kind = kind, weapon = weapon, armor = armor,
            rank = rank, rankVersion = 1, appearanceSeed = seed };
    }

    static GameObject ShowcasePrimitive(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject primitive = GameObject.CreatePrimitive(type);
        primitive.name = name; primitive.transform.SetParent(parent, false);
        primitive.transform.localPosition = position; primitive.transform.localScale = scale;
        primitive.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = primitive.GetComponent<Collider>();
        if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
        return primitive;
    }

    static void AddCaption(Transform parent, string text, Vector3 position, Color color, float size = 0.037f)
    {
        GameObject label = new GameObject("Caption_" + text, typeof(TextMesh));
        label.transform.SetParent(parent, false); label.transform.localPosition = position;
        TextMesh mesh = label.GetComponent<TextMesh>();
        mesh.text = text; mesh.anchor = TextAnchor.MiddleCenter; mesh.alignment = TextAlignment.Center;
        mesh.fontSize = 64; mesh.characterSize = size; mesh.color = color;
    }

    static Transform FindDeep(Transform root, string name)
    {
        if (root.name == name) return root;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindDeep(root.GetChild(i), name);
            if (found != null) return found;
        }
        return null;
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
