using System.Collections.Generic;
using UnityEngine;

/// P12 hook: subscribes to domain events, then delays sound until the corresponding visual reveal.
public sealed class SummonPresentationAudio : MonoBehaviour
{
    readonly Dictionary<string,int> pending=new Dictionary<string,int>();
    readonly Dictionary<int,AudioClip> clips=new Dictionary<int,AudioClip>();
    AudioSource source;
    void Awake()
    {
        source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;
        source.spatialBlend=0;source.volume=.18f;
    }
    void OnEnable()
    {GameEventBus.Subscribe<SummonStarted>(Started);GameEventBus.Subscribe<SummonRevealed>(Observed);}
    void OnDisable()
    {GameEventBus.Unsubscribe<SummonStarted>(Started);GameEventBus.Unsubscribe<SummonRevealed>(Observed);pending.Clear();}
    void Started(SummonStarted value){pending.Clear();source.PlayOneShot(Tone(0));}
    void Observed(SummonRevealed value){pending[value.heroId]=value.rarity;}
    public void Reveal(HeroInstance hero)
    {
        int rarity;
        if(!pending.TryGetValue(hero.instanceId,out rarity))rarity=hero.starGrade;
        pending.Remove(hero.instanceId);
        source.PlayOneShot(Tone(rarity));
        GameEventBus.Publish(new SummonPresentationCue(hero.instanceId,rarity,PlayerAccessibility.ReduceMotion));
    }
    AudioClip Tone(int rarity)
    {
        AudioClip clip;if(clips.TryGetValue(rarity,out clip))return clip;
        int rate=22050;var samples=new float[rate/2];
        float frequency=165+rarity*55;
        for(int i=0;i<samples.Length;i++)
        {
            float t=i/(float)rate,envelope=Mathf.Sin(Mathf.PI*i/samples.Length)*Mathf.Exp(-t*6);
            samples[i]=(Mathf.Sin(t*frequency*Mathf.PI*2)+.3f*Mathf.Sin(t*frequency*3*Mathf.PI))*envelope*.28f;
        }
        clip=AudioClip.Create("OriginalSummonChime"+rarity,samples.Length,1,rate,false);
        clip.SetData(samples,0);clips.Add(rarity,clip);return clip;
    }
    void OnDestroy(){foreach(AudioClip clip in clips.Values)Destroy(clip);}
}
public readonly struct SummonPresentationCue
{
    public readonly string heroId; public readonly int rarity; public readonly bool reducedFlashes;
    public SummonPresentationCue(string id,int grade,bool reduced){heroId=id;rarity=grade;reducedFlashes=reduced;}
}
