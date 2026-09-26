using UnityEngine;

public sealed partial class NexusNavigationUI
{
    float audioLastRhythmBeat = -1;
    void ObserveCraftingAudio()
    {
        if (!craftingGameRunning || craftingSession == null || craftingSession.minigame != CraftingMinigameType.RhythmTrial)
        { audioLastRhythmBeat = -1; return; }
        if (Time.unscaledTime < craftingNextBeat || Mathf.Approximately(audioLastRhythmBeat, craftingNextBeat)) return;
        audioLastRhythmBeat = craftingNextBeat;
        GameEventBus.Publish(new AudioCueRequested("craft.rhythm-beat"));
    }
}
