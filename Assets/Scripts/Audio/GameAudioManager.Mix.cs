using System;
using UnityEngine;

public sealed partial class GameAudioManager
{
    struct Gate { public int cue; public string emitter; public double until; public uint ticket; }
    readonly Gate[] gates = new Gate[128];
    int[] lastVariants;
    double focusUntil, mixAt;
    public int CulledByDistance { get; private set; }
    public int DroppedByBudget { get; private set; }
    public int DroppedByCooldown { get; private set; }
    public int EssentialPlayed { get; private set; }
    public int LastVariant { get; private set; }
    public float BackgroundGain { get; private set; } = 1;
    public bool CombatPaused { get; private set; }
    public void SetCombatPaused(bool paused)
    {
        if (CombatPaused == paused) return; CombatPaused = paused;
        if (paused && voices != null) foreach (var voice in voices)
            if (!GameAudioMixPolicy.DuringPause(voice.role)) { voice.source.Stop(); voice.until = 0; }
    }
    bool Cooling(int index, string emitter, double now,uint ticket)
    {
        if (emitter == null&&ticket==0) return now < cooldowns[index];
        for (int i = 0; i < gates.Length; i++)
            if (gates[i].cue == index && gates[i].emitter == emitter && gates[i].ticket==ticket && now < gates[i].until) return true;
        return false;
    }
    void GateCue(int index, string emitter, double now, float seconds,uint ticket)
    {
        if (emitter == null&&ticket==0) { cooldowns[index] = now + seconds; return; }
        int oldest = 0;
        for (int i = 0; i < gates.Length; i++)
        {
            if (gates[i].emitter == emitter && gates[i].cue == index&&gates[i].ticket==ticket) { oldest = i; break; }
            if (gates[i].until < gates[oldest].until) oldest = i;
        }
        gates[oldest] = new Gate { cue = index, emitter = emitter, ticket=ticket, until = now + (ticket==0?seconds:Math.Max(.10,seconds)) };
    }
    public bool TryPlay(AudioCueRequested request)
    {
        if (voices == null || suspended || request.id == null || !lookup.TryGetValue(request.id, out int index)) return false;
        var cue = catalog.cues[index]; var role = GameAudioMixPolicy.Role(cue, request.role);
        if((int)role<0||(int)role>=RoleCount)return false;
        bool essential = GameAudioMixPolicy.Essential(role);
        if (CombatPaused && !GameAudioMixPolicy.DuringPause(role) || cue.clips == null || cue.clips.Length == 0) return false;
        if (!Finite(request.gain) || !Finite(request.pitch) || !Finite(request.duration) || !Finite(request.offset) || request.gain <= 0 || request.pitch <= 0) return false;
        double now = AudioSettings.dspTime;
        int layerKey=index*RoleCount+(int)role;
        if (Cooling(layerKey, request.emitter, now,request.ticket)) { DroppedByCooldown++; DroppedCues++; return false; }
        if (request.spatial && cue.spatial)
        {
            if (!Finite(request.position.x) || !Finite(request.position.y) || !Finite(request.position.z)) return false;
            // Listener belongs to the existing observer, at the view's ground focus. No raycast/occlusion claim.
            if (listenerTransform != null && (request.position - listenerTransform.position).sqrMagnitude > cue.maxDistance * cue.maxDistance)
            { CulledByDistance++; DroppedCues++; return false; }
        }
        int active = 0, sameRole = 0, ordinary = 0;
        foreach (var voice in voices) if (voice.until > now)
        { active++; if (voice.role == role) sameRole++; if (!GameAudioMixPolicy.Essential(voice.role)) ordinary++; }
        bool replaceOrdinary = !essential && ordinary >= voices.Length - GameAudioMixPolicy.Reserve(voices.Length);
        if (!essential && sameRole >= GameAudioMixPolicy.Cap(role, voices.Length))
        { DroppedByBudget++; DroppedCues++; return false; }
        int priority = GameAudioMixPolicy.Priority(cue, role);
        if(request.spatial&&listenerTransform!=null&&!essential)
            priority=Mathf.Min(254,priority+Mathf.FloorToInt(Mathf.Clamp01(Vector3.Distance(request.position,listenerTransform.position)/Mathf.Max(1,cue.maxDistance))*24));
        Voice selected = null;
        foreach (var voice in voices)
        {
            if (voice.until <= now) { if (!replaceOrdinary) { selected = voice; break; } continue; }
            if (replaceOrdinary && GameAudioMixPolicy.Essential(voice.role)) continue;
            if (voice.priority <= priority) continue;
            if (selected == null || voice.priority > selected.priority || voice.priority == selected.priority && voice.started < selected.started) selected = voice;
        }
        if (selected == null) { DroppedByBudget++; DroppedCues++; return false; }
        var layer=authoredLayers[layerKey];var clips=layer==null?cue.clips:layer.clips;
        int variant=layer==null?Mathf.Min(clips.Length-1,(int)(NextVariation()*clips.Length)):NextClip(layerKey,clips.Length);
        if(layer==null&&clips.Length>1&&variant==lastVariants[index])variant=(variant+1)%clips.Length;
        AudioClip clip = clips[variant]; if (clip == null) return false;
        if (selected.until > now) StolenVoices++;
        var source = selected.source; source.Stop(); source.clip = clip;
        source.outputAudioMixerGroup = catalog.groups[(int)cue.group]; source.priority = priority; source.loop = false;
        source.pitch = Mathf.Clamp(Mathf.Lerp(cue.pitch.x, cue.pitch.y, NextVariation()) * request.pitch, .5f, 1.5f);
        source.spatialBlend = request.spatial && cue.spatial ? 1 : 0;
        source.minDistance = 2; source.maxDistance = cue.maxDistance; source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.transform.position = request.position;
        float offset = layer==null?Mathf.Clamp(request.offset, 0, Mathf.Max(0, clip.length - .01f)):0; source.time = offset;
        float length = layer==null?(request.duration > 0 ? request.duration : GameAudioMixPolicy.Duration(role)):0;
        double duration = Math.Min((clip.length - offset) / source.pitch, length > 0 ? length : clip.length / source.pitch);
        selected.started = now; selected.until = now + duration; selected.priority = priority; selected.role = role;selected.authored=layer!=null;
        selected.gain = Mathf.Clamp01(Mathf.Lerp(cue.volume.x, cue.volume.y, NextVariation()) * Mathf.Clamp01(request.gain) * GameAudioMixPolicy.Gain(role)*(layer==null?1:layer.gain));
        if(layer!=null)AuthoredLayersPlayed++;
        if (essential) { focusUntil = Math.Max(focusUntil, now + Math.Min(1, duration + .15)); BackgroundGain = .50f; EssentialPlayed++; }
        source.volume = selected.gain * (essential ? 1 : BackgroundGain);
        source.Play(); source.SetScheduledEndTime(selected.until);
        lastVariants[index] = variant; LastVariant = variant;
        GateCue(layerKey, request.emitter, now, cue.cooldown,request.ticket); PlayedCues++;
        if (cue.duckSeconds > 0&&role!=GameAudioRole.Interface) Duck(cue.duckSeconds);
        if (essential) Duck((float)duration + .15f);
        UpdateVoiceMix(); PeakVoices = Mathf.Max(PeakVoices, ActiveVoices); return true;
    }
    Transform listenerTransform;
    public void SetListener(Transform listener) { listenerTransform = listener; }
    void ResetMixClock()
    {
        // A device interruption may restart dspTime at zero. Old deadlines must not mute a resumed game.
        Array.Clear(cooldowns, 0, cooldowns.Length); Array.Clear(gates, 0, gates.Length);
        focusUntil = 0; mixAt = AudioSettings.dspTime; BackgroundGain = 1;
    }
    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    void UpdateVoiceMix()
    {
        if (voices == null || suspended) return;
        double now = AudioSettings.dspTime; float dt = Mathf.Clamp((float)(now - mixAt), 0, .1f); mixAt = now;
        BackgroundGain = Mathf.MoveTowards(BackgroundGain, now < focusUntil ? .5f : 1, dt * 2.5f);
        foreach (var voice in voices)
        {
            if (voice.until <= now) { if (voice.source.isPlaying) voice.source.Stop(); continue; }
            // Main-thread tail fade reduces abrupt cuts; sample-accurate de-clicking is not certified.
            float fade = voice.authored?1:Mathf.Clamp01((float)(voice.until - now) / .025f);
            voice.source.volume = voice.gain * fade * (GameAudioMixPolicy.Essential(voice.role) ? 1 : BackgroundGain);
        }
        if (ambienceSource != null) ambienceSource.volume = ambienceBaseGain * BackgroundGain;
    }
}
