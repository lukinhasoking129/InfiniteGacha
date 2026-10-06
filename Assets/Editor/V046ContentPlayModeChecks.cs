using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Checks a data-only building in the actual Nexus scene with an isolated save.</summary>
[InitializeOnLoad]
public static class V046ContentPlayModeChecks
{
    const string Active = "V046.Content.Play.Active";
    static bool started, finished;
    static int exitCode;
    static double deadline;

    static V046ContentPlayModeChecks()
    {
        if (SessionState.GetBool(Active, false)) Subscribe();
    }

    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession)
            throw new InvalidOperationException("Sessão isolada obrigatória.");
        SessionState.SetBool(Active, true);
        started = finished = false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe();
        EditorApplication.EnterPlaymode();
    }

    static void Subscribe()
    {
        deadline = EditorApplication.timeSinceStartup + 120;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Active);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(exitCode);
            return;
        }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "tempo esgotado"); return; }
        if (started || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.NavigationUI == null) return;
        started = true;
        ui.StartCoroutine(Safe(Check(ui)));
    }

    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more;
            object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish(false, exception.Message);
                yield break;
            }
            if (!more) { Finish(true, "edifício JSON presente no Nexus 3D"); yield break; }
            yield return next;
        }
    }

    static IEnumerator Check(GachaUI ui)
    {
        yield return null;
        GameSaveData save = GameSaveService.Current;
        save.tutorialCompleted = true;
        save.nexusMaterials = 100;
        save.gems = 20;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get("route-observatory");
        if (definition == null) throw new InvalidOperationException("Observatório JSON ausente.");
        int x = 0, z = 0;
        string message = "Nenhuma posição livre.";
        bool found = false;
        int bestDistance = int.MaxValue;
        for (int row = -5; row <= 5; row++)
            for (int column = -5; column <= 5; column++)
                if (NexusBaseRules.CanPlaceAt(save, definition.id, column, row, 0, null, out message))
                {
                    int distance = column * column + row * row;
                    if (distance >= bestDistance) continue;
                    x = column; z = row; bestDistance = distance; found = true;
                }
        if (!found || !NexusBaseRules.TryPlace(save, definition.id, x, z, 0,
            out NexusBuildingState placed, out message))
            throw new InvalidOperationException("Construção por dados falhou: " + message);
        ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null;
        yield return null;
        NexusWorldView world = UnityEngine.Object.FindObjectOfType<NexusWorldView>();
        GameObject model = GameObject.Find(placed.instanceId + "_Custom");
        if (world == null || !world.TextureReady || model == null ||
            model.GetComponentsInChildren<Renderer>().Length == 0)
            throw new InvalidOperationException("Observatório não apareceu no Nexus 3D.");
        string capture = Path.GetFullPath(Path.Combine("Docs", PlayerSettings.bundleVersion,
            "Captures", "Observatorio-Nexus.png"));
        if (!world.CaptureFrame(capture)) throw new InvalidOperationException("Captura vazia do Nexus.");
        Debug.Log("[V046 PlayMode] Observatório " + placed.instanceId + " renderizado; captura: " + capture);

        var hero = new HeroInstance
        {
            instanceId = "v046-content-skill", displayName = "Guarda de teste", starGrade = 2,
            level = 3, visualSeed = 460003, isAlive = true, weapon = HeroWeapon.Sword,
            gender = HeroGender.Feminino, role = HeroRole.Vanguard, origin = "Vale do Leste",
            background = "aprendiz de socorro", profession = "Socorrista", appearance = "",
            maxHealth = 74, currentHealth = 74, strength = 15, resistance = 17,
            intelligence = 12, agility = 13, potential = 42,
            abilities = new List<HeroSkillInstance>
            {
                new HeroSkillInstance { skillId = "field_aid", displayName = "Primeiros socorros",
                    level = 2, category = "Conhecimento", activeCombat = false },
                new HeroSkillInstance { skillId = "pain_control", displayName = "Resistência à Dor",
                    level = 2, category = "Disciplina", activeCombat = false }
            }
        };
        if (!HeroSkillRules.TryCombineCompatibleSkills(hero, out message) ||
            !HeroSkillRules.HasAbility(hero, "Guarda de socorro sob dor básica"))
            throw new InvalidOperationException("Receita JSON não funcionou em Play Mode: " + message);
        var combat = new HeroCombatStats { attack = 10, defense = 5, focus = 5, range = 2,
            speed = 3, attackInterval = 1 };
        HeroSkillRules.ApplyPassiveCombatEffects(hero, ref combat);
        if (combat.defense <= 5) throw new InvalidOperationException("Habilidade JSON sem efeito em combate.");
        save.heroes.Add(hero);
        ui.inventory.NotifyProgressChanged();
        ui.NavigationUI.Show(NexusPage.Heroes);
        yield return null;
        yield return null;
        ui.NavigationUI.HeroCollection?.RevealHero(hero.instanceId);
        if (GameObject.Find("Hero_" + hero.instanceId) == null)
            throw new InvalidOperationException("Herói com habilidade JSON não apareceu no inventário.");
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Show(hero);
        string heroCapture = Path.GetFullPath(Path.Combine("Docs", PlayerSettings.bundleVersion,
            "Captures", "Habilidade-Heroi.png"));
        if (!GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(), heroCapture))
            throw new InvalidOperationException("Captura vazia do herói.");
        Debug.Log("[V046 PlayMode] Nova combinação visível no inventário, defesa " + combat.defense +
            "; captura: " + heroCapture);
    }

    static void Finish(bool passed, string message)
    {
        if (finished) return;
        finished = true;
        exitCode = passed ? 0 : 1;
        Debug.Log("[V046 PlayMode] " + (passed ? "PASSOU: " : "FALHOU: ") + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
