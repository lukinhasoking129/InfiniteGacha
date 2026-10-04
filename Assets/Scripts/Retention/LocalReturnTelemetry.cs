using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

/// Bounded, consent-only local ledger. No names, account identifiers, network or campaign RNG.
public static class LocalReturnTelemetry
{
    public const int Limit = 2000;
    static string validationExports;
    public static string ExportDirectory => GameSaveService.IsValidationSession ? validationExports ??
        (validationExports = Path.Combine(Path.GetTempPath(), "InfiniteGacha-Metrics-" + Guid.NewGuid().ToString("N"))) : Path.Combine(Application.persistentDataPath,"Exports");
    public static void SetConsent(GameSaveData s, bool enabled)
    {
        if (!ReturnRules.Enabled(s)) return;
        s.returnLoop.telemetryOptIn = enabled;
        FtueRules.SetMetrics(s, enabled);
        if (!enabled) s.returnLoop.telemetry.Clear();
    }
    public static void Record(GameSaveData s, string kind, int floor, int value, string context, IDungeonClock clock)
    {
        if (!ReturnRules.Enabled(s) || !s.returnLoop.telemetryOptIn || s.testMode) return;
        var list = s.returnLoop.telemetry;
        if (list.Count >= Limit) list.RemoveAt(0);
        list.Add(new LocalMetricRow { utc = clock.UtcNow.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture),
            kind = kind, floor = floor, value = value, context = context });
    }
    static string Cell(string value)
    {
        value = value ?? "";
        // CSV quoting AND spreadsheet formula neutralization (user strings are never executed).
        if (value.Length > 0 && "=+-@\t\r".IndexOf(value[0]) >= 0) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
    public static string Csv(GameSaveData s)
    {
        var text = new StringBuilder("utc,kind,floor,value,context\r\n");
        if (!ReturnRules.Enabled(s) || !s.returnLoop.telemetryOptIn) return text.ToString();
        foreach (var r in s.returnLoop.telemetry)
            text.Append(Cell(r.utc)).Append(',').Append(Cell(r.kind)).Append(',').Append(r.floor.ToString(CultureInfo.InvariantCulture))
                .Append(',').Append(r.value.ToString(CultureInfo.InvariantCulture)).Append(',').Append(Cell(r.context)).Append("\r\n");
        return text.ToString();
    }
    public static bool Export(GameSaveData s, string directory, out string path)
    {
        path = ""; if (!ReturnRules.Enabled(s) || !s.returnLoop.telemetryOptIn) return false;
        try
        {
            Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "local-metrics-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + "-" + Guid.NewGuid().ToString("N") + ".csv");
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, Csv(s), new UTF8Encoding(true)); File.Move(temporary, path); return true;
        }
        catch (IOException) { path = ""; return false; }
        catch (UnauthorizedAccessException) { path = ""; return false; }
    }
}

public sealed class ReturnTelemetryListener : MonoBehaviour
{
    GachaUI owner;
    bool Live => owner != null && owner.StartupUI != null && !owner.StartupUI.Visible && !owner.Expedition.IsReplayPlayback;
    public void Initialize(GachaUI ui)
    {
        owner = ui;
        GameEventBus.Subscribe<FloorEntered>(Entered); GameEventBus.Subscribe<FloorCleared>(Cleared);
        GameEventBus.Subscribe<FloorFailed>(Failed); GameEventBus.Subscribe<HeroDied>(Died);
        GameEventBus.Subscribe<GemSpent>(Spent); GameEventBus.Subscribe<FtueMetricRecorded>(Ftue);
    }
    void Write(string kind, int floor, int value, string context)
    { if (Live) LocalReturnTelemetry.Record(GameSaveService.Current, kind, floor, value, context, DungeonActivityRules.Clock); }
    void Entered(FloorEntered e) => Write("floor_entered", e.floor, 1, "");
    void Cleared(FloorCleared e) => Write("floor_cleared", e.floor, 1, "");
    void Failed(FloorFailed e) => Write("floor_failed", e.floor, 1, "");
    void Died(HeroDied e) => Write("hero_death", e.floor, 1, "");
    void Spent(GemSpent e) => Write("gems_spent", GameSaveService.Current.highestTowerFloor, e.amount, e.source);
    void Ftue(FtueMetricRecorded e) => Write("ftue", GameSaveService.Current.highestTowerFloor, (int)e.seconds, e.step + ":" + e.outcome);
    void OnDestroy()
    {
        GameEventBus.Unsubscribe<FloorEntered>(Entered); GameEventBus.Unsubscribe<FloorCleared>(Cleared);
        GameEventBus.Unsubscribe<FloorFailed>(Failed); GameEventBus.Unsubscribe<HeroDied>(Died);
        GameEventBus.Unsubscribe<GemSpent>(Spent); GameEventBus.Unsubscribe<FtueMetricRecorded>(Ftue);
    }
}
