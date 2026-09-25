using System;
using UnityEditor;
using UnityEngine;

public static class V048MobileChecks
{
    public static void RunBatch()
    {
        try
        {
            int count = ValidateAll();
            Debug.Log("[V048 Mobile] PASSOU: " + count + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    public static int ValidateAll()
    {
        int checks = 0;
        var touch = new TouchGameInput();
        touch.ButtonDown(GameAction.Attack);
        Check(touch.Held(GameAction.Attack) && touch.Pressed(GameAction.Attack), "Botão de ataque não dispara.", ref checks);
        Check(!touch.Pressed(GameAction.Attack), "Botão de ataque repetiu sem novo toque.", ref checks);
        touch.ButtonUp(GameAction.Attack);
        Check(!touch.Held(GameAction.Attack), "Botão de ataque ficou preso.", ref checks);
        touch.ButtonDown(GameAction.Attack);
        touch.ButtonUp(GameAction.Attack);
        Check(touch.Pressed(GameAction.Attack), "Toque curto de ataque não ficou na fila para o próximo passo.", ref checks);
        touch.SetMove(new Vector2(2f, 2f));
        Check(touch.Move.magnitude <= 1.001f && touch.Move.x > 0.6f, "Joystick fora do raio.", ref checks);
        touch.SetMove(Vector2.zero);
        Check(touch.Move == Vector2.zero, "Joystick não voltou ao centro.", ref checks);
        Check(Mathf.Abs(TouchGestureMath.PinchZoom(Vector2.zero, new Vector2(80, 0),
            Vector2.zero, new Vector2(160, 0)) - 1f) < 0.001f, "Pinça não gerou zoom estável.", ref checks);
        int campaignSeed = GameSaveService.Current.randomState;
        GameInput.TestOverride = touch;
        touch.ButtonDown(GameAction.FocusNext);
        Check(GameInput.Pressed(GameAction.FocusNext), "Injeção da ação lógica falhou.", ref checks);
        GameInput.TestOverride = null;
        Check(GameSaveService.Current.randomState == campaignSeed, "Input consumiu RNG da campanha.", ref checks);
        const string v41 = "{\"saveVersion\":41,\"gems\":93,\"gold\":876,\"highestTowerFloor\":10," +
            "\"heroes\":[],\"equipmentInventory\":[],\"partyPresets\":[],\"missionReplays\":[]}";
        GameSaveData migrated = JsonUtility.FromJson<GameSaveData>(v41);
        migrated.Upgrade();
        Check(migrated.gems == 93 && migrated.gold == 876 && migrated.highestTowerFloor == 10,
            "Migração de save anterior perdeu progresso.", ref checks);
        Check(migrated.saveVersion == GameSaveData.LatestVersion, "Formato de save mudou sem necessidade.", ref checks);
        return checks;
    }

    static void Check(bool ok, string message, ref int count)
    { if (!ok) throw new InvalidOperationException(message); count++; }
}
