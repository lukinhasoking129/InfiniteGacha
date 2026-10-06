using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

/// Geometry-only visibility graph. No scene, wall clock, RNG or mutable path cursor.
/// Rebuilding this derived graph after loading a checkpoint produces the same route.
public static class DeterministicNavigation
{
    const float Clearance = .32f;
    static readonly ConditionalWeakTable<MissionRun, Graph> graphs = new ConditionalWeakTable<MissionRun, Graph>();
    static readonly ConditionalWeakTable<MissionRun, Graph>.CreateValueCallback factory = Create;
    sealed class Block
    {
        public float x, z, w, d, cos, sin, minX, maxX, minZ, maxZ;
        public Vector2 Local(Vector2 p) { float dx = p.x-x, dz = p.y-z; return new Vector2(dx*cos-dz*sin, dx*sin+dz*cos); }
        public Vector2 World(float a, float b) => new Vector2(x+a*cos+b*sin, z-a*sin+b*cos);
        public bool Contains(Vector2 p) { p=Local(p); return Math.Abs(p.x)<w && Math.Abs(p.y)<d; }
        public bool Crosses(Vector2 a, Vector2 b)
        {
            if(Math.Max(a.x,b.x)<=minX||Math.Min(a.x,b.x)>=maxX||Math.Max(a.y,b.y)<=minZ||Math.Min(a.y,b.y)>=maxZ)return false;
            a=Local(a); b=Local(b); float low=0, high=1;
            return Slab(a.x,b.x-a.x,-w,w,ref low,ref high) && Slab(a.y,b.y-a.y,-d,d,ref low,ref high) && high>low;
        }
        static bool Slab(float start,float delta,float min,float max,ref float low,ref float high)
        {
            if(Math.Abs(delta)<.000001f) return start>min && start<max;
            float a=(min-start)/delta,b=(max-start)/delta;if(a>b){float t=a;a=b;b=t;}
            low=Math.Max(low,a);high=Math.Min(high,b);return high>low;
        }
    }
    sealed class Graph
    {
        public readonly List<Block> blocks = new List<Block>();
        public readonly List<Vector2> nodes = new List<Vector2>();
        public readonly float[,] edges;
        public readonly float[] distances;
        public readonly int[] parents;
        public readonly bool[] visited;
        public Graph(MissionRun run)
        {
            if(run.tacticalObstacles!=null) foreach(var o in run.tacticalObstacles)
            {
                if(o==null || o.kind==4) continue; // Traversable high ground remains traversable.
                float angle=o.rotation*(float)Math.PI/180f;
                var b=new Block{x=o.x,z=o.z,w=Math.Max(0,o.width)*.5f+Clearance,d=Math.Max(0,o.depth)*.5f+Clearance,
                    cos=(float)Math.Cos(angle),sin=(float)Math.Sin(angle)};
                float ex=Math.Abs(b.cos)*b.w+Math.Abs(b.sin)*b.d,ez=Math.Abs(b.sin)*b.w+Math.Abs(b.cos)*b.d;
                // Conservative broad phase; exact rotated slabs still decide collision.
                b.minX=b.x-ex-.00001f;b.maxX=b.x+ex+.00001f;b.minZ=b.z-ez-.00001f;b.maxZ=b.z+ez+.00001f;blocks.Add(b);
            }
            foreach(var b in blocks) for(int i=0;i<4;i++)
            {
                var p=b.World((i==0||i==3?-1:1)*(b.w+.025f),(i<2?-1:1)*(b.d+.025f));
                if(Math.Abs(p.x)<=MissionSimulation.MapHalfWidth(run) && Math.Abs(p.y)<=MissionSimulation.MapHalfDepth(run) && Free(p)) nodes.Add(p);
            }
            int n=nodes.Count; edges=new float[n,n]; distances=new float[n];parents=new int[n];visited=new bool[n];
            for(int i=0;i<n;i++) for(int j=i+1;j<n;j++) if(Clear(nodes[i],nodes[j])) edges[i,j]=edges[j,i]=Vector2.Distance(nodes[i],nodes[j]);
        }
        public bool Free(Vector2 p) { foreach(var b in blocks) if(b.Contains(p)) return false;return true; }
        public bool Clear(Vector2 a,Vector2 b) { foreach(var obstacle in blocks) if(obstacle.Crosses(a,b)) return false;return true; }
    }
    public static bool Enabled(MissionRun run) => run!=null && run.navigationRulesVersion==1 && !run.isFtuePrologue && !TowerChallengeRules.IsFloor20(run);
    public static bool Steer(MissionRun run,float x,float z,float tx,float tz,out float sx,out float sz)
    {
        sx=x;sz=z;if(!Enabled(run)) {sx=tx;sz=tz;return true;}
        var g=graphs.GetValue(run,factory);var start=new Vector2(x,z);var target=new Vector2(tx,tz);
        // A target inside a blocker is approached at its nearest boundary, not teleported through it.
        foreach(var b in g.blocks) if(b.Contains(target))
        {
            var p=b.Local(target);float dx=b.w-Math.Abs(p.x),dz=b.d-Math.Abs(p.y);
            if(dx<dz) p.x=(p.x<0?-1:1)*(b.w+.025f);else p.y=(p.y<0?-1:1)*(b.d+.025f);
            target=b.World(p.x,p.y);
        }
        if(!g.Free(start) || !g.Free(target)) return false;
        if(g.Clear(start,target)){sx=target.x;sz=target.y;return true;}
        int n=g.nodes.Count;
        for(int i=0;i<n;i++){g.distances[i]=g.Clear(start,g.nodes[i])?Vector2.Distance(start,g.nodes[i]):float.PositiveInfinity;g.parents[i]=-1;g.visited[i]=false;}
        float best=float.PositiveInfinity;int end=-1;
        for(int iteration=0;iteration<n;iteration++)
        {
            int at=-1;float distance=float.PositiveInfinity;
            for(int i=0;i<n;i++) if(!g.visited[i] && g.distances[i]<distance){distance=g.distances[i];at=i;}
            if(at<0 || distance>=best) break;g.visited[at]=true;
            if(g.Clear(g.nodes[at],target)){float cost=distance+Vector2.Distance(g.nodes[at],target);if(cost<best){best=cost;end=at;}}
            for(int i=0;i<n;i++) if(!g.visited[i] && g.edges[at,i]>0 && distance+g.edges[at,i]<g.distances[i])
            {g.distances[i]=distance+g.edges[at,i];g.parents[i]=at;}
        }
        if(end<0) return false;while(g.parents[end]>=0)end=g.parents[end];sx=g.nodes[end].x;sz=g.nodes[end].y;return true;
    }
    static Graph Create(MissionRun run) => new Graph(run);
    public static bool CanStep(MissionRun run,float x,float z,float tx,float tz) => !Enabled(run) ||
        graphs.GetValue(run,factory).Clear(new Vector2(x,z),new Vector2(tx,tz));
    public static void Invalidate(MissionRun run) { if(run!=null)graphs.Remove(run); }
}
