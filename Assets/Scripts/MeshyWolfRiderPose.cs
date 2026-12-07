using UnityEngine;

/// <summary>Provisional seated visual pose for the supplied goblin, not a new mount mechanic.</summary>
public sealed class MeshyWolfRiderPose
{
    readonly Transform[] hips;
    readonly Quaternion[] rest;
    readonly Vector3[] pitch,spread;
    public MeshyWolfRiderPose(MeshyCreatureView rider)
    {
        hips=new[]{rider.Bone("Bone_009"),rider.Bone("Bone_014")};
        rest=new Quaternion[2];pitch=new Vector3[2];spread=new Vector3[2];
        for(int i=0;i<2;i++)if(hips[i]!=null)
        {
            rest[i]=hips[i].localRotation;
            pitch[i]=hips[i].parent.InverseTransformDirection(rider.transform.right);
            spread[i]=hips[i].parent.InverseTransformDirection(rider.transform.forward);
        }
        // The existing mount adapter lifted this grounded goblin by 1.05m.
        // Lower its pelvis into the actual saddle rather than leaving feet on it.
        rider.transform.localPosition+=new Vector3(0,-.64f,-.20f);
        rider.CaptureRestTransform();Apply();
    }
    public void Apply()
    {
        for(int i=0;i<2;i++)if(hips[i]!=null)
            hips[i].localRotation=Quaternion.AngleAxis(i==0?12:-12,spread[i])*Quaternion.AngleAxis(-35,pitch[i])*rest[i];
    }
}
