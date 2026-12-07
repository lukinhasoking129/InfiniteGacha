using UnityEngine;

/// <summary>Keep protected modular rig/animation code intact. No periodic hierarchy scan.</summary>
[DefaultExecutionOrder(200)]
public sealed class MeshyWeaponSocket : MonoBehaviour
{
    ModularCharacterView view;
    HeroInstance hero;
    CombatUnit unit;
    bool mainHand, dirty;
    Transform current;
    public void Initialize(ModularCharacterView character, HeroInstance person, CombatUnit combat, bool main)
    { view = character; hero = person; unit = combat; mainHand = main; dirty = true; RefreshNow(); }
    void OnTransformChildrenChanged() { dirty = true; }
    void LateUpdate() { if (dirty) RefreshNow(); }
    public void RefreshNow()
    {
        dirty = false;
        if (view == null || MeshyWeaponPresentation.UseLegacyForComparison) return;
        HeroWeapon weapon = mainHand ? view.VisibleWeapon : hero != null ? hero.offHandWeapon :
            unit != null ? unit.offHandWeapon : HeroWeapon.None;
        // Do not turn emergency rust/broken-weapon stand-ins into ornamental paid-looking weapons.
        if (mainHand && unit != null && (unit.usingRustyWeapon || unit.weaponBroken || unit.fightingUnarmed || unit.weapon == HeroWeapon.None)) return;
        if (!MeshyWeaponPresentation.Supports(weapon)) return;
        Transform equipped = null;
        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            if (child.gameObject.activeSelf && child.name.StartsWith("Equipped.", System.StringComparison.Ordinal))
            { equipped = child; break; }
        }
        if (equipped == null || equipped == current || !MeshyWeaponPresentation.TryCreate(equipped, weapon, gameObject.layer, out var visual)) return;
        current = equipped;
        // Leave original mesh transforms available to the existing tool-hand IK, but hide their surfaces.
        foreach (var renderer in equipped.GetComponentsInChildren<Renderer>(true))
            if (!renderer.transform.IsChildOf(visual.transform)) renderer.enabled = false;
        foreach (var group in equipped.GetComponentsInChildren<LODGroup>(true))
            if (!group.transform.IsChildOf(visual.transform)) group.enabled = false;
        var scale = equipped.localScale;
        var inverse = new Vector3(1 / scale.x, 1 / scale.y, 1 / scale.z);
        visual.transform.localScale = Vector3.Scale(visual.transform.localScale, inverse);
        // Retain the existing FBX -90X correction. Tool-hand IK uses this frame,
        // not the bare socket's forward axis (verified by V104GripAudit).
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localPosition = Vector3.Scale(Quaternion.Inverse(equipped.localRotation) * -equipped.localPosition, inverse);
        MeshyEquippedOrientation.Apply(visual, weapon, mainHand);
    }
}
