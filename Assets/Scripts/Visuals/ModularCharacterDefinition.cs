using UnityEngine;

[CreateAssetMenu(menuName = "Infinite Gacha/Visual/Modular character kit")]
public sealed class ModularCharacterDefinition : ScriptableObject
{
    public string revision = "0.45.1-polish";
    public GameObject male, female;
    public Avatar maleAvatar, femaleAvatar;
    public Material surface;
    public AnimationClip[] motions;
    public GameObject blade, bow, crossbow, staff, shield;
    public GameObject spear, axe, hammer;
    public float worldScale = 1.25f;
    public int maxLod0Triangles = 15000;
    public int maxActiveRenderers = 14;
}
