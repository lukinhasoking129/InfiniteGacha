using UnityEngine;

// One action vocabulary for desktop, touch and test input. The providers only
// describe intent; mission rules still receive the same fixed-step values.
public enum GameAction
{
    Interact, Attack, Skill1, FocusNext, CameraMode, RotateCamera,
    Formation, ControlMode, Pause, Confirm, Cancel, OpenMenu,
    Advance, Retreat, Defend, FocusFire, Split, Protect, UseSkills, Survive
}

public interface IGameInput
{
    Vector2 Move { get; }
    Vector2 Orbit { get; }
    float Zoom { get; }
    bool Pressed(GameAction action);
    bool Held(GameAction action);
}

public sealed class KeyboardMouseGameInput : IGameInput
{
    public Vector2 Move => new Vector2(
        (PlayerAccessibility.Held(PlayerAction.Right) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) -
        (PlayerAccessibility.Held(PlayerAction.Left) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f),
        (PlayerAccessibility.Held(PlayerAction.Forward) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) -
        (PlayerAccessibility.Held(PlayerAction.Back) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f));
    public Vector2 Orbit => Input.GetMouseButton(1) ? new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) : Vector2.zero;
    public float Zoom => Input.mouseScrollDelta.y;

    public bool Pressed(GameAction action)
    {
        switch (action)
        {
            case GameAction.Attack: return PlayerAccessibility.Pressed(PlayerAction.Attack);
            case GameAction.Skill1: return PlayerAccessibility.Pressed(PlayerAction.Skill);
            case GameAction.Pause: return PlayerAccessibility.Pressed(PlayerAction.Pause);
            case GameAction.FocusNext: return Input.GetKeyDown(KeyCode.Tab);
            case GameAction.CameraMode: return Input.GetKeyDown(KeyCode.C);
            case GameAction.RotateCamera: return Input.GetKeyDown(KeyCode.R);
            case GameAction.Formation: return Input.GetKeyDown(KeyCode.G);
            case GameAction.ControlMode: return Input.GetKeyDown(KeyCode.T);
            case GameAction.Advance: return Input.GetKeyDown(KeyCode.F1);
            case GameAction.Retreat: return Input.GetKeyDown(KeyCode.F2);
            case GameAction.Defend: return Input.GetKeyDown(KeyCode.F3);
            case GameAction.FocusFire: return Input.GetKeyDown(KeyCode.F4);
            case GameAction.Split: return Input.GetKeyDown(KeyCode.F5);
            case GameAction.Protect: return Input.GetKeyDown(KeyCode.F6);
            case GameAction.UseSkills: return Input.GetKeyDown(KeyCode.F7);
            case GameAction.Survive: return Input.GetKeyDown(KeyCode.F9);
            case GameAction.Confirm: return Input.GetKeyDown(KeyCode.Return);
            case GameAction.Cancel: return Input.GetKeyDown(KeyCode.Escape);
            case GameAction.OpenMenu: return Input.GetKeyDown(KeyCode.M);
            case GameAction.Interact: return Input.GetKeyDown(KeyCode.E);
            default: return false;
        }
    }

    public bool Held(GameAction action) => action == GameAction.Attack && PlayerAccessibility.Held(PlayerAction.Attack);
}

public sealed class TouchGameInput : IGameInput
{
    readonly bool[] queued = new bool[System.Enum.GetValues(typeof(GameAction)).Length];
    readonly bool[] held = new bool[System.Enum.GetValues(typeof(GameAction)).Length];
    Vector2 move;
    Vector2 orbit;
    float zoom;

    public Vector2 Move => move;
    public Vector2 Orbit => orbit;
    public float Zoom => zoom;
    public void SetMove(Vector2 value) => move = Vector2.ClampMagnitude(value, 1f);
    public void AddOrbit(Vector2 value) => orbit += value;
    public void AddZoom(float value) => zoom += value;
    public void ClearGestures() { orbit = Vector2.zero; zoom = 0f; }
    public void ButtonDown(GameAction action) { int index = (int)action; queued[index] = true; held[index] = true; }
    public void ButtonUp(GameAction action) => held[(int)action] = false;
    public bool Pressed(GameAction action)
    {
        int index = (int)action;
        bool result = queued[index];
        queued[index] = false;
        return result;
    }
    public bool Held(GameAction action) => held[(int)action];
    public void Reset()
    {
        System.Array.Clear(queued, 0, queued.Length);
        System.Array.Clear(held, 0, held.Length);
        move = orbit = Vector2.zero; zoom = 0f;
    }
}

public static class GameInput
{
    static readonly KeyboardMouseGameInput keyboard = new KeyboardMouseGameInput();
    public static readonly TouchGameInput Touch = new TouchGameInput();
    public static IGameInput TestOverride { get; set; }
    public static bool ForceTouchForTests { get; set; }
    public static bool TouchMode => Application.isMobilePlatform || ForceTouchForTests;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EnableTouchValidation()
    {
        if (GameSaveService.IsValidationSession &&
            System.Array.Exists(System.Environment.GetCommandLineArgs(), argument => argument == "-v048TouchTest"))
            ForceTouchForTests = true;
    }
    public static Vector2 Move => TestOverride != null ? TestOverride.Move :
        TouchMode && Touch.Move.sqrMagnitude > 0.001f ? Touch.Move : keyboard.Move;
    public static bool Pressed(GameAction action) => TestOverride != null ? TestOverride.Pressed(action) :
        Touch.Pressed(action) || keyboard.Pressed(action);
    public static bool Held(GameAction action) => TestOverride != null ? TestOverride.Held(action) :
        Touch.Held(action) || keyboard.Held(action);
}
