using UnityEngine;

/// Display-only memory of lost HP. No CombatUnit/Save/event/RNG dependencies.
public sealed class CombatHealthLossState
{
    object identity;int previousHp,previousMax;float lastClock,lossStarted,holdUntil;
    bool ready,losing;
    public float Current {get;private set;}
    public float Trail {get;private set;}
    public bool Visible=>Trail>Current+.0001f;
    public void Clear(){identity=null;ready=losing=false;Current=Trail=0;}
    public void Sample(object key,int hp,int maxHp,bool dead,float clock,bool animate)
    {
        if(float.IsNaN(clock)||float.IsInfinity(clock))clock=ready?lastClock:0;
        float ratio=maxHp>0?Mathf.Clamp01((float)hp/maxHp):0;
        if(!ready||!ReferenceEquals(identity,key)||previousMax!=maxHp||clock<lastClock||dead||hp<=0||!animate)
        {identity=key;ready=true;losing=false;Current=Trail=ratio;previousHp=hp;previousMax=maxHp;lastClock=clock;return;}
        float previousClock=lastClock;lastClock=clock;
        Current=ratio;
        if(hp>previousHp)
        {
            // A heal is official immediately. Drop the old loss rather than imply recoverable HP.
            Trail=ratio;losing=false;
        }
        else if(hp<previousHp)
        {
            if(!losing){lossStarted=clock;losing=true;}
            Trail=Mathf.Max(Trail,(float)previousHp/Mathf.Max(1,maxHp));
            // Repeated hits cannot postpone the band indefinitely.
            holdUntil=Mathf.Min(clock+.22f,lossStarted+.38f);
        }
        // Exponential convergence integrates only time after the hold boundary; stable
        // across frame rates, without smoothing the authoritative value or renewing forever.
        if(losing&&clock>=holdUntil)
        {float dt=Mathf.Max(0,clock-Mathf.Max(previousClock,holdUntil));Trail=Current+(Trail-Current)*Mathf.Exp(-9f*dt);}
        if(losing&&clock-lossStarted>=1.05f){Trail=Current;losing=false;}
        if(Trail-Current<.001f)Trail=Current;
        Trail=Mathf.Clamp(Trail,Current,1);
        if(!Visible)losing=false;
        previousHp=hp;previousMax=maxHp;
    }
}
