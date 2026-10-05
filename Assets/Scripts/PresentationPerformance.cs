using System;
using UnityEngine;

/// Presentation switches only. The reference mode is restricted to isolated tests.
public static class PresentationPerformance
{
    public static readonly bool StressBenchmark = GameSaveService.IsValidationSession &&
        Array.IndexOf(Environment.GetCommandLineArgs(), "-performanceP21") >= 0;
    static readonly bool residentTrafficTest = GameSaveService.IsValidationSession &&
        Array.IndexOf(Environment.GetCommandLineArgs(), "-residentTrafficStress") >= 0;
    public static int ResidentDisplayLimit => StressBenchmark || residentTrafficTest ? 48 : 12;
    static readonly bool reference = GameSaveService.IsValidationSession &&
        Array.IndexOf(Environment.GetCommandLineArgs(), "-performanceReference") >= 0;
    public static bool Enabled => !reference;
}

/// External adapter: preserves the art team's modules and all simulation ticks.
public sealed class CharacterPresentationBudget
{
    readonly Camera camera;
    readonly Transform root;
    readonly LODGroup lod;
    float nextSample, previousClock;
    int previousHp = int.MinValue, previousEquipment = int.MinValue;
    float attack, hit;
    public int SkippedSamples { get; private set; }

    public CharacterPresentationBudget(Camera camera, Transform root, ModularCharacterView modular)
    {
        this.camera = camera; this.root = root;
        if (modular != null)
        {
            // Explicit Apply still works. Do not let the autonomous preview Update
            // resample the same world actor behind the owner's update budget.
            modular.enabled = false;
            lod = modular.GetComponentInChildren<LODGroup>(true);
        }
    }

    public bool ShouldSample(CombatUnit state, float clock)
    {
        // Switching the display clock or resetting a visual session must not
        // leave the distance budget waiting for the previous clock's deadline.
        if (clock < previousClock) nextSample = clock;
        previousClock = clock;
        if (camera == null || root == null) return true;
        int hp = state == null ? 1 : state.hp;
        int equipment = state == null ? 0 : (int)state.weapon + 100 * (int)state.armor +
            10000 * (int)state.offHandWeapon + (state.weaponBroken ? 1000000 : 0);
        bool eventChanged = hp != previousHp || equipment != previousEquipment ||
            state != null && (state.attackEffect > attack || state.flash > hit);
        previousHp = hp; previousEquipment = equipment;
        attack = state == null ? 0 : state.attackEffect; hit = state == null ? 0 : state.flash;
        Vector3 viewport = camera.WorldToViewportPoint(root.position + Vector3.up);
        bool visible = camera.enabled && viewport.z > 0 && viewport.x > -.12f && viewport.x < 1.12f &&
            viewport.y > -.12f && viewport.y < 1.12f;
        float height = camera.orthographic ? 1.8f / (2 * camera.orthographicSize) :
            1.8f / (2 * Mathf.Max(.1f, viewport.z) * Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad * .5f));
        float interval = !visible ? .1f : height < .045f ? 1f / 15 : height < .075f ? 1f / 30 : 0;
        if (lod != null) lod.ForceLOD(visible && height < .045f ? 2 : -1);
        if (!eventChanged && clock < nextSample) { SkippedSamples++; return false; }
        nextSample = clock + interval;
        return true;
    }
}

/// Releases only a mesh created by this runtime owner, never an imported asset.
public sealed class PresentationMeshOwner : MonoBehaviour
{
    public Mesh OwnedMesh;
    void OnDestroy() { if (OwnedMesh != null) Destroy(OwnedMesh); }
}
