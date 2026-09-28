using System.Collections.Generic;
using UnityEngine;

/// Original memorial architecture, built outside the protected character/art pipeline.
public sealed partial class NexusWorldView
{
    Mesh memorialStoneMesh,memorialArchMesh;
    void BuildMemorialArchitecture(Transform parent,NexusBuildingState building)
    {
        if(memorialStoneMesh==null)
        {
            var vertices=new List<Vector3>();var faces=new List<int>();
            MemorialBlock(vertices,faces,new Vector3(-1.36f,1,0),new Vector3(.22f,1.9f,2.65f));
            MemorialBlock(vertices,faces,new Vector3(1.36f,1,0),new Vector3(.22f,1.9f,2.65f));
            MemorialBlock(vertices,faces,new Vector3(0,1,1.28f),new Vector3(2.8f,1.9f,.18f));
            for(int side=-1;side<=1;side+=2)
            {
                MemorialBlock(vertices,faces,new Vector3(side*.95f,.7f,-1.3f),new Vector3(.75f,1.4f,.25f));
                MemorialBlock(vertices,faces,new Vector3(side*1.55f,.18f,-.9f),new Vector3(.35f,.30f,.70f));
                for(int y=0;y<4;y++)MemorialBlock(vertices,faces,new Vector3(side*1.4f,.35f+y*.39f,-1.32f),new Vector3(.37f,.24f,.35f));
            }
            memorialStoneMesh=MemorialMesh("MemoryHallStonework",vertices,faces);
            vertices.Clear();faces.Clear();
            const int segments=20;
            for(int i=0;i<segments;i++)
            {
                float a=i*Mathf.PI/segments,b=(i+1)*Mathf.PI/segments;
                int first=vertices.Count;
                for(int depth=0;depth<2;depth++)foreach(float radius in new[]{.62f,.80f})
                    foreach(float angle in new[]{a,b})vertices.Add(new Vector3(Mathf.Cos(angle)*radius,1.30f+Mathf.Sin(angle)*radius,-1.40f+depth*.20f));
                foreach(int index in new[]{0,2,3,0,3,1,4,5,7,4,7,6,0,1,5,0,5,4,2,6,7,2,7,3})faces.Add(first+index);
            }
            memorialArchMesh=MemorialMesh("MemoryHallVault",vertices,faces);
        }
        float rise=building.level>=3?1.3f:1f;
        Color stone=new Color(.72f,.70f,.77f),violet=new Color(.34f,.27f,.49f);
        MeshPrimitive("MemorialStonework",parent,memorialStoneMesh,Vector3.zero,new Vector3(1,rise,1),stone);
        MeshPrimitive("FunctionalDoor",parent,memorialArchMesh,Vector3.zero,new Vector3(1,rise,1),new Color(.48f,.43f,.57f));
        MeshPrimitive("MemorialRoof",parent,GetHipRoofMesh(),new Vector3(0,2.05f*rise,0),new Vector3(1.62f,.48f,1.55f),violet);
        if(building.level>=2)MeshPrimitive("MemorialWingRoof",parent,GetHipRoofMesh(),new Vector3(1.26f,.70f,.2f),new Vector3(.65f,.32f,.80f),violet);
        for(int i=0;i<Mathf.Min(10,building.level);i++)
            MeshPrimitive("MemorialLight",parent,GetHipRoofMesh(),new Vector3(-1.1f+i*.23f,.24f,-1.58f),new Vector3(.07f,.13f,.07f),new Color(.70f,.82f,1));
    }
    static Mesh MemorialMesh(string name,List<Vector3> vertices,List<int> faces)
    { var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetTriangles(faces,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh; }
    static void MemorialBlock(List<Vector3> vertices,List<int> faces,Vector3 center,Vector3 size)
    {
        int first=vertices.Count;
        foreach(float z in new[]{-.5f,.5f})foreach(float y in new[]{-.5f,.5f})foreach(float x in new[]{-.5f,.5f})
            vertices.Add(center+Vector3.Scale(new Vector3(x,y,z),size));
        foreach(int index in new[]{0,2,3,0,3,1,4,5,7,4,7,6,0,1,5,0,5,4,2,6,7,2,7,3,0,4,6,0,6,2,1,3,7,1,7,5})faces.Add(first+index);
    }
}
