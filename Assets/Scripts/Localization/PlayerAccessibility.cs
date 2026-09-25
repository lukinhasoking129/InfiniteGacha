using System;
using UnityEngine;

public enum PlayerAction { Forward, Back, Left, Right, Attack, Skill, Pause }

/// <summary>Per-campaign preferences. Input mappings affect controls, never replay payloads.</summary>
public static class PlayerAccessibility
{
    public static event Action Changed;
    static GameSaveData Save => GameSaveService.Current;
    public static int FontPercent => Mathf.Clamp(Save.accessibilityFontPercent, 80, 150);
    public static int Palette => Mathf.Clamp(Save.accessibilityPalette, 0, 3);
    public static bool ReduceMotion => Save.accessibilityReduceMotion;
    public static bool Subtitles => Save.accessibilitySubtitles;
    public static int TouchButtonPercent => Mathf.Clamp(Save.accessibilityTouchButtonPercent, 80, 150);

    public static void SetFontPercent(int value)
    { Save.accessibilityFontPercent = Mathf.Clamp(value, 80, 150); Commit(); }
    public static void SetPalette(int value)
    { Save.accessibilityPalette = (value + 4) % 4; Commit(); }
    public static void SetReduceMotion(bool value)
    { Save.accessibilityReduceMotion = value; Commit(); }
    public static void SetSubtitles(bool value)
    { Save.accessibilitySubtitles = value; Commit(); }
    public static void SetTouchButtonPercent(int value)
    { Save.accessibilityTouchButtonPercent = Mathf.Clamp(value, 80, 150); Commit(); }

    public static KeyCode Binding(PlayerAction action)
    {
        switch (action)
        {
            case PlayerAction.Forward: return Save.keyForward;
            case PlayerAction.Back: return Save.keyBack;
            case PlayerAction.Left: return Save.keyLeft;
            case PlayerAction.Right: return Save.keyRight;
            case PlayerAction.Attack: return Save.keyAttack;
            case PlayerAction.Skill: return Save.keySkill;
            default: return Save.keyPause;
        }
    }

    public static void Remap(PlayerAction action, KeyCode code)
    {
        if (code == KeyCode.None || (int)code >= (int)KeyCode.Mouse0) return;
        KeyCode old = Binding(action);
        foreach (PlayerAction other in Enum.GetValues(typeof(PlayerAction)))
            if (other != action && Binding(other) == code) Assign(other, old);
        Assign(action, code);
        Commit();
    }

    static void Assign(PlayerAction action, KeyCode code)
    {
        switch (action)
        {
            case PlayerAction.Forward: Save.keyForward = code; break;
            case PlayerAction.Back: Save.keyBack = code; break;
            case PlayerAction.Left: Save.keyLeft = code; break;
            case PlayerAction.Right: Save.keyRight = code; break;
            case PlayerAction.Attack: Save.keyAttack = code; break;
            case PlayerAction.Skill: Save.keySkill = code; break;
            case PlayerAction.Pause: Save.keyPause = code; break;
        }
    }

    public static bool Held(PlayerAction action) => Input.GetKey(Binding(action));
    public static bool Pressed(PlayerAction action) => Input.GetKeyDown(Binding(action));

    public static Color AdaptColor(Color source)
    {
        if (Palette == 0) return source;
        // Categorical colorblind-safe accents; luminance and alpha are preserved.
        float luminance = source.r * 0.2126f + source.g * 0.7152f + source.b * 0.0722f;
        float saturation = Mathf.Max(source.r, source.g, source.b) - Mathf.Min(source.r, source.g, source.b);
        if (saturation < 0.12f) return source;
        Color.RGBToHSV(source, out float hue, out _, out _);
        Color accent;
        if (Palette == 3)
            accent = hue < 0.10f || hue > 0.92f ? new Color(0.92f, 0.35f, 0.27f) :
                hue < 0.27f ? new Color(0.78f, 0.32f, 0.67f) :
                hue < 0.58f ? new Color(0.10f, 0.72f, 0.64f) : new Color(0.86f, 0.50f, 0.20f);
        else
            accent = hue < 0.10f || hue > 0.92f ? new Color(0.84f, 0.37f, 0.12f) :
                hue < 0.27f ? new Color(0.93f, 0.79f, 0.22f) :
                hue < 0.52f ? new Color(0.11f, 0.47f, 0.72f) :
                hue < 0.78f ? new Color(0.35f, 0.70f, 0.89f) : new Color(0.72f, 0.38f, 0.58f);
        float accentLum = accent.r * 0.2126f + accent.g * 0.7152f + accent.b * 0.0722f;
        float adjust = luminance - accentLum;
        return new Color(Mathf.Clamp01(accent.r + adjust), Mathf.Clamp01(accent.g + adjust),
            Mathf.Clamp01(accent.b + adjust), source.a);
    }

    static void Commit()
    {
        GameSaveService.Save();
        Changed?.Invoke();
    }
}
