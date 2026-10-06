using System;
using System.Collections.Generic;
using UnityEngine;

/// Reusable scratch only; identical BFS order and waypoints to the existing resident planner.
public sealed class ResidentGridPathfinder
{
    static readonly Vector2Int[] directions={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
    readonly Queue<Vector2Int> frontier=new Queue<Vector2Int>();
    readonly HashSet<Vector2Int> visited=new HashSet<Vector2Int>();
    readonly Dictionary<Vector2Int,Vector2Int> previous=new Dictionary<Vector2Int,Vector2Int>();
    readonly List<Vector2Int> reversed=new List<Vector2Int>();
    public bool Build(Vector2Int start,Vector2Int goal,Queue<Vector3> output,Func<Vector2Int,bool> allowed)
    {
        output.Clear();frontier.Clear();visited.Clear();previous.Clear();reversed.Clear();
        frontier.Enqueue(start);visited.Add(start);bool found=start==goal;
        while(frontier.Count>0&&!found)
        {
            var current=frontier.Dequeue();foreach(var direction in directions)
            {
                var next=current+direction;if(visited.Contains(next)||!allowed(next))continue;
                visited.Add(next);previous[next]=current;
                if(next==goal){found=true;break;}frontier.Enqueue(next);
            }
        }
        if(!found)return false;var step=goal;
        while(step!=start){reversed.Add(step);if(!previous.TryGetValue(step,out step))break;}
        for(int i=reversed.Count-1;i>=0;i--)output.Enqueue(new Vector3(reversed[i].x*2.05f,.12f,reversed[i].y*2.05f));
        return true;
    }
}
