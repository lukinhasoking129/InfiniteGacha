using UnityEngine;

/// Local display parameters, not combat timing or campaign randomness.
public static class CombatNumberReadability
{
    public const float MaximumOffset=96;
    public static float Duration(CombatFxKind kind,float configured,bool exceptional=false)
    {return Mathf.Clamp(configured*(exceptional||kind==CombatFxKind.Critical||kind==CombatFxKind.Vital?1.15f:kind==CombatFxKind.Heal?.95f:.70f),.3f,1.2f);}
    public static float Scale(CombatFxKind kind,float age,bool reduce)
    {if(reduce||kind!=CombatFxKind.Critical&&kind!=CombatFxKind.Vital)return 1;float t=Mathf.Clamp01(age/.10f);return 1-.1f*(1-t)*(1-t)*(1-t);}
    public static bool Fits(Rect r,Rect bounds,Rect[] occupied,int count,Rect[] excluded,int exclusions)
    {
        if(r.xMin<bounds.xMin||r.yMin<bounds.yMin||r.xMax>bounds.xMax||r.yMax>bounds.yMax)return false;
        for(int i=0;i<count;i++)if(r.Overlaps(occupied[i]))return false;
        for(int i=0;i<exclusions;i++)if(r.Overlaps(excluded[i]))return false;return true;
    }
    public static bool TryLocal(Vector2 anchor,Vector2 size,Rect bounds,Rect[] occupied,int count,Rect[] excluded,int exclusions,out Vector2 offset)
    {
        // No distant grid: every rectangle stays inside a bounded neighbourhood.
        for(int row=0;row<5;row++)for(int column=0;column<3;column++)
        {
            int y=row==0?0:(row+1)/2*(row%2==1?1:-1),x=column==0?0:column==1?-1:1;
            var candidate=new Vector2(x*(size.x+6),y*(size.y+5));
            if(candidate.sqrMagnitude>MaximumOffset*MaximumOffset)continue;
            if(Fits(new Rect(anchor+candidate-size*.5f,size),bounds,occupied,count,excluded,exclusions)){offset=candidate;return true;}
        }
        offset=default;return false;
    }
}
