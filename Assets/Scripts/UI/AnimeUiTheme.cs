using UnityEngine;

/// <summary>Shared visual tokens. Gameplay UI never owns campaign randomness.</summary>
[CreateAssetMenu(menuName = "Infinite Gacha/UI/Anime Theme", fileName = "AnimeUiThemeP22")]
public sealed class AnimeUiTheme : ScriptableObject
{
    public Color ink = new Color(0.012f, 0.020f, 0.045f, 0.96f);
    public Color nexusAccent = new Color(0.22f, 0.86f, 1f, 0.98f);
    public Color synthesisAccent = new Color(0.62f, 0.40f, 1f, 0.98f);
    public Color shopAccent = new Color(0.92f, 0.72f, 0.32f, 0.98f);
    public Color dangerAccent = new Color(1f, 0.28f, 0.38f, 0.98f);
    public Color trainingAccent = new Color(1f, 0.48f, 0.18f, 0.98f);
    public Color secondaryText = new Color(0.72f, 0.82f, 0.90f, 1f);
    public Color health = new Color(0.90f, 0.29f, 0.38f, 1f);
    public Color mana = new Color(0.25f, 0.66f, 1f, 1f);
    public Color energy = new Color(0.96f, 0.77f, 0.35f, 1f);
    public Color bronze = new Color(0.65f, 0.38f, 0.20f, 1f);
    public Color silver = new Color(0.69f, 0.78f, 0.85f, 1f);
    public Color gold = new Color(0.91f, 0.73f, 0.34f, 1f);
    public Color diamond = new Color(0.43f, 0.89f, 1f, 1f);
    [Range(14, 24)] public int actionFontSize = 17;
    [Range(12, 20)] public int compactFontSize = 15;
    [Range(4, 24)] public int spacing = 12;
    [Range(48, 96)] public int minimumTouchTarget = 48;
}
