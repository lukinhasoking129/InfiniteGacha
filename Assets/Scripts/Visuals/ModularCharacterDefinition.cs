using UnityEngine;

[CreateAssetMenu(menuName = "Infinite Gacha/Visual/Modular character kit")]
public sealed class ModularCharacterDefinition : ScriptableObject
{
    public string revision = "0.45.1-polish";
    public GameObject male, female;
    public GameObject dwarfMale, dwarfFemale;
    public GameObject faeMale, faeFemale, sylvanMale, sylvanFemale;
    public GameObject beastkinMale, beastkinFemale, draconidMale, draconidFemale;
    public GameObject revenantMale, revenantFemale, demonkinMale, demonkinFemale;
    public GameObject riderMale, riderFemale;
    public GameObject mountHorse;
    public Avatar maleAvatar, femaleAvatar;
    public Material surface;
    public AnimationClip[] motions;
    public GameObject blade, bow, crossbow, staff, shield;
    public GameObject spear, axe, hammer;
    public GameObject pistol, musket, rifle, chakram;
    // Global style indices: leave 0..9 null to retain the authored FBX styles.
    public GameObject[] hairPrefabs = System.Array.Empty<GameObject>();
    // Sparse global indices: 0..5 remain the six embedded faces unless explicitly overridden.
    public GameObject[] facePrefabs = System.Array.Empty<GameObject>();
    // Global sparse indices. Null entries keep the original 12/6/3 variants.
    public GameObject[] topPrefabs = System.Array.Empty<GameObject>();
    public GameObject[] bottomPrefabs = System.Array.Empty<GameObject>();
    public GameObject[] bootsPrefabs = System.Array.Empty<GameObject>();
    // Opt-in only. Empty IDs/catalogs retain legacy bodies and stable seed ranges.
    public string defaultMaleBodyVariantId, defaultFemaleBodyVariantId;
    public ModularBodyVariant[] bodyVariants = System.Array.Empty<ModularBodyVariant>();
    public ModularPieceMaterialBinding[] pieceMaterials = System.Array.Empty<ModularPieceMaterialBinding>();
    public GameObject armorLightPrefab, armorMediumPrefab, armorHeavyPrefab;
    public float worldScale = 1.25f;
    public int maxLod0Triangles = 15000;
    public int maxActiveRenderers = 14;
}
