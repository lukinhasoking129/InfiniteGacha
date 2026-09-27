using System;
using UnityEngine;

public sealed partial class CombatPresentationController
{
    struct KnownSkill { public string hero,skill; }
    readonly KnownSkill[] knownSkills=new KnownSkill[2048];int knownSkillCount;
    readonly string[] knownHeroes=new string[128];int knownHeroCount;
    float skillPollAt;
    bool LearnKey(string hero,string skill)
    {
        for(int i=0;i<knownSkillCount;i++)if(knownSkills[i].hero==hero && knownSkills[i].skill==skill)return false;
        if(knownSkillCount>=knownSkills.Length)return false;
        knownSkills[knownSkillCount++]=new KnownSkill {hero=hero,skill=skill};return true;
    }
    void ObserveSkills()
    {
        if(realClock<skillPollAt)return;skillPollAt=realClock+.35f;
        foreach(var hero in GameSaveService.Current.heroes)
        {
            bool known=false;for(int i=0;i<knownHeroCount;i++)if(knownHeroes[i]==hero.instanceId){known=true;break;}
            if(!known && knownHeroCount<knownHeroes.Length)knownHeroes[knownHeroCount++]=hero.instanceId;
            if(hero.abilities==null)continue;
            foreach(var skill in hero.abilities)
                if(skill!=null && LearnKey(hero.instanceId,skill.skillId) && known && EffectsEnabled)
                    ShowAlert(GameText.Get(skill.fusionDepth>0?"combatFx.combined":"combatFx.awakened",GameText.Arg("hero",hero.displayName),GameText.Arg("skill",GameText.LocalizeLiteral(skill.displayName))));
        }
    }
    public void TaggedSkillForValidation(Vector3 point,CombatFxElement tag,int rank)
    { TaggedSkill(point,tag,Mathf.Clamp(rank,0,2)); }
    void TaggedSkill(Vector3 point,CombatFxElement tag,float rank)
    {
        Color color=CombatFxProfile.ElementColor(tag);int count=10+(int)(rank*4);
        for(int i=0;i<count;i++)
        {
            float t=i/(float)count,a=t*Mathf.PI*2;Vector3 radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            Vector3 position=point,velocity=Vector3.up;float size=.09f;
            switch(tag)
            {
                case CombatFxElement.Fire:position+=radial*.25f;velocity=Vector3.up*(1.5f+Random01()*2)+radial*.4f;break;
                case CombatFxElement.Water:position+=radial*.45f;velocity=radial*1.8f+Vector3.up*.15f;size=.11f;break;
                case CombatFxElement.Wind:position+=radial*.7f+Vector3.up*(t*1.5f);velocity=new Vector3(-radial.z,1,radial.x)*1.4f;break;
                case CombatFxElement.Earth:position+=radial*.8f;velocity=radial*.35f+Vector3.up*(.5f+Random01());size=.17f;break;
                case CombatFxElement.Space:position+=radial*(1-t);velocity=-radial*1.1f+Vector3.up*.4f;break;
                case CombatFxElement.Support:position+=radial*.45f+Vector3.up*t;velocity=Vector3.up*.8f;break;
                case CombatFxElement.Divine:position+=radial*.5f;velocity=Vector3.up*(2+t);size=.06f;break;
                case CombatFxElement.Poison:position+=radial*.65f;velocity=radial*.3f+Vector3.up*.35f;size=.14f;break;
                default:velocity=radial*1.5f+Vector3.up*.7f;break;
            }
            Emit(position,velocity,color,size,.55f);
        }
    }
}
