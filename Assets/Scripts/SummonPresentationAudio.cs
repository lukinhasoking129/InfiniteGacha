using System.Collections.Generic;
using UnityEngine;

/// P12 hook: subscribes to domain events, then delays sound until the corresponding visual reveal.
public sealed class SummonPresentationAudio : MonoBehaviour
{
    readonly Dictionary<string,int> pending=new Dictionary<string,int>();
    void OnEnable()
    {GameEventBus.Subscribe<SummonStarted>(Started);GameEventBus.Subscribe<SummonRevealed>(Observed);}
    void OnDisable()
    {GameEventBus.Unsubscribe<SummonStarted>(Started);GameEventBus.Unsubscribe<SummonRevealed>(Observed);pending.Clear();}
    void Started(SummonStarted value){pending.Clear();}
    void Observed(SummonRevealed value){pending[value.heroId]=value.rarity;}
    public void Reveal(HeroInstance hero)
    {
        int rarity;
        if(!pending.TryGetValue(hero.instanceId,out rarity))rarity=hero.starGrade;
        pending.Remove(hero.instanceId);
        GameEventBus.Publish(new SummonPresentationCue(hero.instanceId,rarity,PlayerAccessibility.ReduceMotion));
    }
}
public readonly struct SummonPresentationCue
{
    public readonly string heroId; public readonly int rarity; public readonly bool reducedFlashes;
    public SummonPresentationCue(string id,int grade,bool reduced){heroId=id;rarity=grade;reducedFlashes=reduced;}
}
