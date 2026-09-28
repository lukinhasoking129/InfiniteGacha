using System;
using System.IO;
using System.Reflection;
using UnityEngine;

public static class SaveFuzzSimulation
{
    static readonly FieldInfo Current = typeof(GameSaveService).GetField("current", BindingFlags.NonPublic | BindingFlags.Static);
    public static void Run(string folder, EconomyTestBudgets budget, SimulationAssertions test)
    {
        using (var csv = new SimulationCsv(folder + "/save-fuzz.csv", "case", "mutation", "recovered_checkpoint", "backup_preserved", "write_protected", "fixture_bytes"))
        {
            for (int i = 0; i < budget.saveFuzzCases; i++)
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                var mutations = new DeterministicRandom(560555 + i);
                var fixture = SimulationContext.Fresh(560300 + i);
                fixture.gold = 12345; fixture.gems = 777; fixture.advancedPullsSinceLegendary = 298; fixture.highestTowerFloor = 9;
                TutorialRules.InitializeNewSave(fixture, true);
                // Coprime with nine mutation modes: long files exercise every corruption category.
                if (i % 13 == 0)
                {
                    for (int f = 1; f <= 100; f++) TowerRules.Record(fixture, f, true);
                    string prototype = JsonUtility.ToJson(fixture.heroes[0]);
                    for (int h = 0; h < 1000; h++)
                    { var hero = JsonUtility.FromJson<HeroInstance>(prototype); hero.instanceId = "archive-" + h; hero.isAlive = false; fixture.heroes.Add(hero); }
                    Current.SetValue(null, fixture);
                    for (int r = 0; r < 20; r++)
                    {
                        var run = MissionSimulation.Create(fixture.heroes.GetRange(0, 1), 560555 + r, 1, fixture);
                        run.briefingAcknowledged = true;
                        MissionReplayRules.Begin(fixture, run);
                        for (int tick = 0; tick < 20 && run.phase == MissionPhase.Active; tick++)
                        {
                            MissionReplayRules.CaptureInput(fixture, run, 0, 0, false, false, true);
                            MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
                        }
                        MissionReplayRules.RecordRetreat(fixture, run, true); MissionSimulation.Retreat(run, true);
                        MissionReplayRules.Complete(fixture, run);
                    }
                    // Deliberate timer-resolution collision, not dependent on host clock.
                    foreach (var replay in fixture.missionReplays) replay.recordedUtcTicks = 123456789;
                }
                fixture.Upgrade(); Current.SetValue(null, fixture); GameSaveService.Save();
                string primary = File.ReadAllText(GameSaveService.SavePath), backup = File.ReadAllText(GameSaveService.BackupPath);
                long fixtureBytes = new FileInfo(GameSaveService.SavePath).Length;
                string expected = JsonUtility.ToJson(fixture); int mode = i % 9; string mutation;
                switch (mode)
                {
                    case 0: mutation = "empty"; File.WriteAllText(GameSaveService.SavePath, ""); break;
                    case 1: mutation = "truncated-random-offset"; File.WriteAllText(GameSaveService.SavePath, primary.Substring(0, mutations.Range(1, primary.Length))); break;
                    case 2: mutation = "unrelated-object"; File.WriteAllText(GameSaveService.SavePath, "{}"); break;
                    case 3: mutation = "parseable-bitflip"; File.WriteAllText(GameSaveService.SavePath, primary.Replace("12345", "12346")); break;
                    case 4: mutation = "absent-primary"; File.Delete(GameSaveService.SavePath); break;
                    case 5: mutation = "both-corrupt"; File.WriteAllText(GameSaveService.SavePath, "{}"); File.WriteAllText(GameSaveService.BackupPath, "["); break;
                    case 6: mutation = "future-version"; File.WriteAllText(GameSaveService.SavePath, expected.Replace("\"saveVersion\":"+GameSaveData.LatestVersion, "\"saveVersion\":999")); break;
                    case 7: mutation = "legacy-v18"; File.WriteAllText(GameSaveService.SavePath, expected.Replace("\"saveVersion\":"+GameSaveData.LatestVersion, "\"saveVersion\":18")); break;
                    default: mutation = "interrupted-temp"; File.WriteAllText(GameSaveService.SavePath + ".tmp", "{partial"); break;
                }
                string damaged = File.Exists(GameSaveService.SavePath) ? File.ReadAllText(GameSaveService.SavePath) : null;
                string backupAtReload = File.ReadAllText(GameSaveService.BackupPath);
                GameSaveService.Reload(); var recovered = GameSaveService.Current;
                if (mode < 5 || mode == 8)
                {
                    string actualJson = JsonUtility.ToJson(recovered);
                    if (actualJson != expected)
                    {
                        int first = 0; while (first < Math.Min(actualJson.Length, expected.Length) && actualJson[first] == expected[first]) first++;
                        throw new InvalidOperationException("Recovery changed " + mutation + " case " + i + " at " + first +
                            " expected=" + expected.Substring(Math.Max(0, first - 50), Math.Min(200, expected.Length - Math.Max(0, first - 50))) +
                            " actual=" + actualJson.Substring(Math.Max(0, first - 50), Math.Min(200, actualJson.Length - Math.Max(0, first - 50))));
                    }
                    test.Require(true, "Recovered exact checkpoint");
                    GameSaveService.Save();
                    test.Require(File.ReadAllText(GameSaveService.BackupPath) == backup, "Good backup overwritten after " + mutation);
                    GameSaveService.Reload(); test.Require(JsonUtility.ToJson(GameSaveService.Current) == expected, "Recovery failed after second restart");
                    foreach (var record in GameSaveService.Current.missionReplays)
                    {
                        var playback = MissionReplayRules.CreatePlayback(record, out var cursor, out _);
                        test.Require(playback != null, "Recovered replay unreadable");
                        for (int tick = 0; tick < record.totalTicks + 10 && !cursor.finished; tick++)
                            MissionReplayRules.StepPlayback(playback, cursor);
                        test.Require(cursor.finished && cursor.checksumMatches, "Recovered replay changed result");
                    }
                }
                else if (mode == 5 || mode == 6)
                {
                    test.Require(GameSaveService.WriteProtected, "Unrecoverable/future save not protected");
                    GameSaveService.Save(); test.Require(File.ReadAllText(GameSaveService.SavePath) == damaged, "Unrecoverable/future save overwritten");
                    test.Require(File.ReadAllText(GameSaveService.BackupPath) == backupAtReload, "Protected backup overwritten");
                }
                else
                {
                    test.Require(recovered.gold == fixture.gold && recovered.gems == fixture.gems && recovered.advancedPullsSinceLegendary == 298 &&
                        recovered.highestTowerFloor == 9 && recovered.heroes.Count == fixture.heroes.Count, "Legacy migration reset progress");
                    test.Require(recovered.saveVersion == GameSaveData.LatestVersion, "Old save not upgraded");
                }
                csv.Row(i, mutation, mode != 5, mode == 5 ? "not_recoverable" : File.ReadAllText(GameSaveService.BackupPath) == backup, GameSaveService.WriteProtected, fixtureBytes);
            }
            string personal = GameSaveService.SavePath;
            if (File.Exists(personal))
            {
                string source = File.ReadAllText(personal), digest = GameSaveDiskStore.Hash(source);
                using (GameSaveService.OpenIsolatedValidationStore())
                {
                    File.WriteAllText(GameSaveService.SavePath, source); GameSaveService.Reload(); var old = JsonUtility.FromJson<GameSaveData>(source);
                    test.Require(GameSaveService.Current.gems == old.gems && GameSaveService.Current.gold == old.gold &&
                        GameSaveService.Current.randomState == old.randomState && GameSaveService.Current.heroes.Count == old.heroes.Count, "Previous release balances/RNG/roster changed");
                    // Additive/default normalization is a migration, not progress loss.
                    // Compare the full independently upgraded reference as well as original balances above.
                    old.Upgrade();
                    test.Require(JsonUtility.ToJson(GameSaveService.Current) == JsonUtility.ToJson(old), "Previous release fields differ from independent migration");
                    GameSaveService.Save(); GameSaveService.Reload();
                    test.Require(GameSaveService.Current.advancedPullsSinceLegendary == old.advancedPullsSinceLegendary, "Previous release pity changed");
                }
                test.Require(GameSaveDiskStore.Hash(File.ReadAllText(personal)) == digest, "Personal save modified");
                csv.Row("previous-release", "read-only-copy", true, true, false, new FileInfo(personal).Length);
            }
        }
    }
}
