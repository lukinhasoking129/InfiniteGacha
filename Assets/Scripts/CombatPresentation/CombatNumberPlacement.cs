using UnityEngine;

/// Bounded presentation-only placement. No grouping, gameplay queries or allocations.
public static class CombatNumberPlacement
{
    public static bool TryPlace(Vector2 anchor,Vector2 size,Rect bounds,Rect[] occupied,int count,Rect[] excluded,int exclusions,out Rect result)
    {
        result=default;if(size.x>bounds.width||size.y>bounds.height)return false;
        for(int level=0;level<7;level++)for(int column=0;column<5;column++)
        {
            int side=column==0?0:(column+1)/2*(column%2==1?-1:1);
            var p=anchor+new Vector2(side*(size.x+8),level*(size.y+7));
            p.x=Mathf.Clamp(p.x,bounds.xMin+size.x*.5f,bounds.xMax-size.x*.5f);
            p.y=Mathf.Clamp(p.y,bounds.yMin+size.y*.5f,bounds.yMax-size.y*.5f);
            var candidate=new Rect(p-size*.5f,size);bool blocked=false;
            for(int i=0;i<exclusions&&!blocked;i++)blocked=candidate.Overlaps(excluded[i]);
            for(int i=0;i<count&&!blocked;i++)blocked=candidate.Overlaps(occupied[i]);
            if(!blocked){result=candidate;return true;}
        }
        return false;
    }
}
