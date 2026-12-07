using System;
using UnityEngine;

/// Optional original local synthesis; never replaces or edits the original catalog.
public sealed class GameAudioLayerLibrary : ScriptableObject
{
    [Serializable] public sealed class Layer
    {
        public string cue;public GameAudioRole role;public AudioClip[] clips;
        public float gain=1;
    }
    public Layer[] layers;
    public const string ResourcePath="Audio/GameFeel119Layers";
}
