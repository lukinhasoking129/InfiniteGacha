using System;
using UnityEngine;

public static partial class GameFeel119SoundBuilder
{
    const int Rate=24000;
    static float Seconds(string cue,GameAudioRole role)=>role==GameAudioRole.Movement?.10f:role==GameAudioRole.Resonance?.13f:
        role==GameAudioRole.Discharge?.19f:(cue=="weapon.staff"?.20f:cue=="weapon.impact"?.18f:.12f)+(role==GameAudioRole.Critical?.045f:0);
    static float[] Synthesize(string cue,GameAudioRole role,int variant)
    {
        float seconds=Seconds(cue,role);var result=new float[(int)(seconds*Rate)];
        uint seed=2166136261;foreach(char c in cue)seed=(seed^c)*16777619;seed^=(uint)(variant*7321+(int)role*1093+119);
        double low=0,last=0,energy=0;float peak=0;double tuning=1+(variant-2.5)*.019;
        for(int i=0;i<result.Length;i++)
        {
            seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
            double noise=(seed&0xffffff)/8388608.0-1,t=i/(double)Rate,u=t/seconds;
            low+=.12*(noise-low);double high=noise-low,edge=noise-last;last=noise;
            double value;
            if(role==GameAudioRole.Movement)
            {
                double swell=Math.Sin(Math.PI*u)*Math.Sin(Math.PI*u);
                value=cue=="weapon.staff"?Tone(620,t,tuning)*.20*swell:
                    cue=="weapon.crossbow"?low*.8*swell+Tone(240,t,tuning)*.08*swell:
                    (high*.2+low*.65)*swell*(cue=="weapon.impact"?.8:1);
            }
            else if(role==GameAudioRole.Discharge)
                value=cue=="weapon.firearm"?(noise*.65*Math.Exp(-t*42)+low*.9*Math.Exp(-t*17)+Tone(95,t,tuning)*.32*Math.Exp(-t*24)):
                    Tone(210,t,tuning)*.40*Math.Exp(-t*40)+Tone(860,t,tuning)*.12*Math.Exp(-t*55)+high*.30*Math.Exp(-t*75);
            else if(role==GameAudioRole.Resonance)
                value=cue=="impact.metal"?(Tone(730,t,tuning)*.26+Tone(1370,t,tuning)*.12+Tone(2381,t,tuning)*.06)*Math.Exp(-t*30):
                    cue=="impact.leather"?low*.8*Math.Exp(-t*37)+high*.08*Math.Exp(-t*48):low*.65*Math.Exp(-t*52);
            else
            {
                switch(cue)
                {
                    case "weapon.impact":case "weapon.shield":case "weapon.unarmed":
                        value=(Tone(105,t,tuning)*.42+Tone(186,t,tuning)*.2+low*.75)*Math.Exp(-t*30)+high*.12*Math.Exp(-t*100);break;
                    case "weapon.staff":
                        value=(Math.Sin(2*Math.PI*510*t+Math.Sin(t*900)*2)*.18+Tone(1310,t,tuning)*.13+high*.12)*Math.Exp(-t*21);break;
                    case "weapon.firearm":case "weapon.crossbow":case "weapon.bow":
                        // Target contact is a dry short texture, not a second muzzle/discharge.
                        value=(low*.85+Tone(330,t,tuning)*.15)*Math.Exp(-t*52)+high*.14*Math.Exp(-t*100);break;
                    case "weapon.polearm":
                        value=edge*.17*Math.Exp(-t*90)+(Tone(900,t,tuning)*.16+low*.4)*Math.Exp(-t*48);break;
                    case "weapon.axe":
                        value=low*.85*Math.Exp(-t*35)+high*.22*Math.Exp(-t*60)+Tone(430,t,tuning)*.12*Math.Exp(-t*38);break;
                    default:
                        value=high*.26*Math.Exp(-t*55)+low*.45*Math.Exp(-t*42)+(Tone(cue=="weapon.dagger"?1540:1090,t,tuning)*.13+Tone(2430,t,tuning)*.055)*Math.Exp(-t*45);break;
                }
                if(role==GameAudioRole.Critical)
                {
                    // Additional attack/body texture inside ONE primary contact, not louder duplicate playback.
                    value+=low*.30*Math.Exp(-t*65)+Tone(170,t,tuning)*.10*Math.Exp(-t*42)+edge*.08*Math.Exp(-t*130);
                }
            }
            double fade=Math.Min(1,t/.0015)*Math.Min(1,(seconds-t)/.012);value*=Math.Max(0,fade);
            result[i]=(float)value;energy+=value*value;peak=Mathf.Max(peak,Mathf.Abs(result[i]));
        }
        float target=role==GameAudioRole.Movement?.08f:role==GameAudioRole.Resonance?.09f:.13f;
        float gain=Mathf.Min(target/(float)Math.Sqrt(energy/result.Length),.68f/Mathf.Max(.001f,peak));
        for(int i=0;i<result.Length;i++)result[i]*=gain;
        result[0]=result[result.Length-1]=0;return result;
    }
    static double Tone(double hz,double t,double tuning)=>Math.Sin(2*Math.PI*hz*t*tuning);
}
