using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class V090ResidentPathProbe
{
    public sealed class Result {public int checks;public long beforeBytes,afterBytes;public double beforeMs,afterMs;}
    static readonly Vector2Int[] directions={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
    static bool Allowed(Vector2Int p) => Math.Abs(p.x)<=16&&Math.Abs(p.y)<=16&&!(p.x==0&&Math.Abs(p.y)<12);
    // Preserved pre-v090 BFS for byte-for-byte waypoint comparison (not a second production implementation).
    static void Before(Vector2Int start,Vector2Int goal,Queue<Vector3> output)
    {
        output.Clear();var frontier=new Queue<Vector2Int>();var visited=new HashSet<Vector2Int>();var previous=new Dictionary<Vector2Int,Vector2Int>();
        frontier.Enqueue(start);visited.Add(start);bool found=start==goal;
        while(frontier.Count>0&&!found)
        {
            var current=frontier.Dequeue();foreach(var direction in directions){var next=current+direction;
                if(visited.Contains(next)||!Allowed(next))continue;visited.Add(next);previous[next]=current;
                if(next==goal){found=true;break;}frontier.Enqueue(next);}
        }
        if(!found)return;var reversed=new List<Vector2Int>();var step=goal;
        while(step!=start){reversed.Add(step);if(!previous.TryGetValue(step,out step))break;}
        reversed.Reverse();foreach(var cell in reversed)output.Enqueue(new Vector3(cell.x*2.05f,.12f,cell.y*2.05f));
    }
    public static Result Run()
    {
        var result=new Result();var solver=new ResidentGridPathfinder();var old=new Queue<Vector3>();var current=new Queue<Vector3>();
        Func<Vector2Int,bool> allowed=Allowed;
        for(int i=0;i<1000;i++)
        {
            var start=new Vector2Int(-16+i%12,-16+i%33);var goal=new Vector2Int(4+i%12,16-i%33);
            Before(start,goal,old);solver.Build(start,goal,current,allowed);
            if(old.Count!=current.Count)throw new InvalidOperationException("Waypoint count drift");result.checks++;
            while(old.Count>0){if(old.Dequeue()!=current.Dequeue())throw new InvalidOperationException("BFS ordering drift");result.checks++;}
        }
        var from=new Vector2Int(-16,-16);var to=new Vector2Int(16,16);var watch=new Stopwatch();
        Before(from,to,old);solver.Build(from,to,current,allowed); // Maximum storage warmup.
        long bytes=GC.GetAllocatedBytesForCurrentThread();watch.Restart();
        for(int i=0;i<50;i++)Before(from,to,old);watch.Stop();result.beforeMs=watch.Elapsed.TotalMilliseconds;result.beforeBytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
        bytes=GC.GetAllocatedBytesForCurrentThread();watch.Restart();
        for(int i=0;i<50;i++)solver.Build(from,to,current,allowed);watch.Stop();result.afterMs=watch.Elapsed.TotalMilliseconds;result.afterBytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
        if(result.afterBytes!=0)throw new InvalidOperationException("Warm BFS GC: "+result.afterBytes);result.checks++;return result;
    }
}
