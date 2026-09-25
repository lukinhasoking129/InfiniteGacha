using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using TMPro;

public static class V047LocalizationChecks
{
    static readonly Regex Placeholder = new Regex(@"\{[a-zA-Z][a-zA-Z0-9_]*\}", RegexOptions.Compiled);

    public static void RunBatch()
    {
        try
        {
            int checks = ValidateAll();
            Debug.Log("[V047 Localization] PASSOU: " + checks + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    public static int ValidateAll()
    {
        int checks = 0;
        StringTableDocument pt = GameText.ReadDocument("pt-BR");
        StringTableDocument en = GameText.ReadDocument("en");
        Check(pt != null && pt.schemaVersion == 1 && pt.locale == "pt-BR", "Tabela fonte ausente.", ref checks);
        Check(en != null && en.schemaVersion == 1 && en.locale == "en", "Tabela inglesa ausente.", ref checks);
        var source = new Dictionary<string, StringTableEntry>(StringComparer.Ordinal);
        var target = new Dictionary<string, StringTableEntry>(StringComparer.Ordinal);
        foreach (StringTableEntry entry in pt.entries)
        {
            Check(entry != null && !string.IsNullOrWhiteSpace(entry.key), "Chave PT vazia.", ref checks);
            Check(!source.ContainsKey(entry.key), "Chave PT duplicada: " + entry.key, ref checks);
            source.Add(entry.key, entry);
        }
        foreach (StringTableEntry entry in en.entries)
        {
            Check(entry != null && !string.IsNullOrWhiteSpace(entry.key), "Chave EN vazia.", ref checks);
            Check(!target.ContainsKey(entry.key), "Chave EN duplicada: " + entry.key, ref checks);
            target.Add(entry.key, entry);
        }
        foreach (var pair in source)
        {
            Check(target.TryGetValue(pair.Key, out StringTableEntry translation), "Tradução EN ausente: " + pair.Key, ref checks);
            Check(FieldsMatch(pair.Value, translation), "Campos de plural divergentes: " + pair.Key, ref checks);
            Check(Placeholders(pair.Value.text).SetEquals(Placeholders(translation.text)),
                "Argumentos divergentes: " + pair.Key, ref checks);
            Check(Placeholders(pair.Value.one).SetEquals(Placeholders(translation.one)) &&
                Placeholders(pair.Value.other).SetEquals(Placeholders(translation.other)),
                "Argumentos plurais divergentes: " + pair.Key, ref checks);
        }
        Check(source.Count == target.Count, "EN contém chave órfã.", ref checks);
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        Check(font != null && font.fallbackFontAssetTable != null && font.fallbackFontAssetTable.Count > 0,
            "TMP não possui fallback de fonte.", ref checks);
        Check(font.HasCharacter('ç', true) && font.HasCharacter('Á', true) && font.HasCharacter('ñ', true),
            "Fallback TMP latino estendido incompleto.", ref checks);

        string previous = GameText.Locale;
        GameText.SetLocale("en", false);
        Check(GameText.Get("startup.continue") == "CONTINUE", "Hot-switch EN falhou.", ref checks);
        Check(GameText.Get("currency.summary", GameText.Arg("gems", 2), GameText.Arg("gold", 7),
            GameText.Arg("capacity", 10)).Contains("7/10"), "Argumentos nomeados falharam.", ref checks);
        Check(GameText.Plural("ui.housing", 1).Contains("hero housed") &&
            GameText.Plural("ui.housing", 2).Contains("heroes housed"), "Plural inglês falhou.", ref checks);
        GameText.SetLocale(GameText.PseudoLocale, false);
        Check(GameText.Get("startup.firstRun").Length >= pt.entries.First(e => e.key == "startup.firstRun").text.Length * 1.35f,
            "Pseudo-loc não expande texto em 40% aproximadamente.", ref checks);
        GameText.SetLocale(previous, false);

        // A real v41-shaped JSON fixture: no preferences, but valuable progress intact.
        const string oldJson = "{\"saveVersion\":41,\"gems\":97,\"gold\":1234,\"highestTowerFloor\":10," +
            "\"heroes\":[],\"equipmentInventory\":[],\"partyPresets\":[],\"missionReplays\":[]}";
        GameSaveData old = JsonUtility.FromJson<GameSaveData>(oldJson);
        old.Upgrade();
        Check(old.gems == 97 && old.gold == 1234 && old.highestTowerFloor == 10,
            "Migração v41 alterou progresso.", ref checks);
        Check(old.accessibilityFontPercent == 100 && old.accessibilitySubtitles && old.uiLanguage == "pt-BR",
            "Preferências v41 não migraram com defaults seguros.", ref checks);
        old.uiLanguage = "en";
        string serialized = JsonUtility.ToJson(old);
        GameSaveData restored = JsonUtility.FromJson<GameSaveData>(serialized);
        restored.Upgrade();
        Check(restored.uiLanguage == "en" && restored.gems == 97 && restored.highestTowerFloor == 10,
            "Idioma/progresso não persistem no save.", ref checks);
        return checks;
    }

    static bool FieldsMatch(StringTableEntry source, StringTableEntry target)
    {
        return string.IsNullOrEmpty(source.text) == string.IsNullOrEmpty(target.text) &&
            string.IsNullOrEmpty(source.one) == string.IsNullOrEmpty(target.one) &&
            string.IsNullOrEmpty(source.other) == string.IsNullOrEmpty(target.other);
    }

    static HashSet<string> Placeholders(string value) => new HashSet<string>(
        Placeholder.Matches(value ?? "").Cast<Match>().Select(match => match.Value), StringComparer.Ordinal);

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
