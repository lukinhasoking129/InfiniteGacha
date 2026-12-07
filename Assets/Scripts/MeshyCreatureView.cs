using System.Collections.Generic;
using UnityEngine;

/// <summary>Approved goblin clips, with provisional fallback, on the existing presentation clock.</summary>
public sealed class MeshyCreatureView : MonoBehaviour
{
    struct Joint { public Transform node; public Quaternion rest; public Vector3 axis; }
    Joint[] gait;
    Dictionary<string,Transform> bones;
    MeshyCreatureEquipment equipment;
    MeshyWolfRiderPose seated;
    GoblinAnimationPlayer approved;
    Transform actor;
    Vector3 previous,restPosition;
    Quaternion restRotation;
    float movedAt=-10;
    public MeshyCreatureKind Kind {get;private set;}
    public bool IsWalking {get;private set;}
    public int PoseUpdates {get;private set;}
    public string RightGripBone {get;private set;}
    public Vector3 RightGripOffset {get;private set;}
    public bool UsesApprovedAnimation => approved!=null&&approved.Active;
    public string CurrentMotion => UsesApprovedAnimation?approved.Motion:"Provisional";
    public float AnimationTime => UsesApprovedAnimation?approved.SampleTime:0;
    public GoblinAnimationSet ApprovedSet => approved?.Set;
    public void CaptureRestTransform(){restPosition=transform.localPosition;restRotation=transform.localRotation;}
    public void SeatOnWolf(){if(Kind==MeshyCreatureKind.Goblin&&seated==null)seated=new MeshyWolfRiderPose(this);}
    public Transform Bone(string name)=>bones!=null&&bones.TryGetValue(name,out var value)?value:null;
    public void BindEquipment(CombatUnit unit)
    {
        if(Kind!=MeshyCreatureKind.Goblin&&Kind!=MeshyCreatureKind.Ogre)return;
        equipment=gameObject.AddComponent<MeshyCreatureEquipment>();equipment.Initialize(this,unit);
    }
    public void Initialize(MeshyCreatureSet.Model model,Transform owner)
    {
        Kind=model.kind;RightGripBone=model.rightGripBone;RightGripOffset=model.rightGripOffset;
        actor=owner;previous=owner.parent==null?owner.position:owner.parent.position;
        restPosition=transform.localPosition;restRotation=transform.localRotation;
        bones=new Dictionary<string,Transform>();foreach(var t in GetComponentsInChildren<Transform>(true))bones[t.name]=t;
        var joints=new List<Joint>();
        foreach(string name in model.gaitBones??System.Array.Empty<string>())if(bones.TryGetValue(name,out var t))
        {
            Quaternion rest=t.localRotation;
            if(Kind==MeshyCreatureKind.Ogre&&joints.Count>=2)
                rest=Quaternion.AngleAxis(-Mathf.Sign(transform.InverseTransformPoint(t.position).x)*45f,t.parent.InverseTransformDirection(transform.forward))*rest;
            t.localRotation=rest;joints.Add(new Joint{node=t,rest=rest,axis=t.parent.InverseTransformDirection(transform.right)});
        }
        gait=joints.ToArray();
        if(Kind==MeshyCreatureKind.Goblin)
        {
            var animations=Resources.Load<GoblinAnimationSet>(GoblinAnimationSet.Resource);
            if(animations!=null&&animations.Ready)approved=new GoblinAnimationPlayer(gameObject,bones,animations);
        }
    }
    public void Apply(CombatUnit unit,float clock)
    {
        if(unit==null||actor==null)return;
        if(approved!=null&&seated==null&&GoblinAnimationSet.Supports(unit))
        {
            transform.localPosition=restPosition;transform.localRotation=restRotation;
            approved.Apply(unit,clock,actor.position);IsWalking=approved.Walking;
            if(equipment!=null)equipment.Refresh(unit);PoseUpdates++;return;
        }
        approved?.Restore();
        if(equipment!=null)equipment.Refresh(unit);
        Vector3 position=actor.parent==null?actor.position:actor.parent.position;
        if(unit.hp>0&&(position-previous).sqrMagnitude>.00002f)movedAt=clock;
        previous=position;IsWalking=unit.hp>0&&clock-movedAt<.12f;
        float step=IsWalking?Mathf.Sin(clock*10f):0;
        bool mount=Kind==MeshyCreatureKind.Horse||Kind==MeshyCreatureKind.WolfMount;
        for(int i=0;i<gait.Length;i++)
        {
            float stride=step*(i%2==0?1:-1)*(mount?16f:Kind==MeshyCreatureKind.Beetle?9f:18f);
            if(unit.attackEffect>0&&!mount&&i>=2)stride-=18f;
            gait[i].node.localRotation=Quaternion.AngleAxis(stride,gait[i].axis)*gait[i].rest;
        }
        seated?.Apply();
        bool reduced=CombatPresentationController.Instance!=null&&CombatPresentationController.Instance.ReducedFlashes;
        transform.localPosition=restPosition+Vector3.up*(IsWalking?Mathf.Abs(step)*.025f:0);
        transform.localRotation=restRotation*(unit.hp<=0?Quaternion.Euler(0,0,82):Quaternion.identity);
        if(unit.flash>0&&!reduced)transform.localPosition+=transform.forward*-.04f;
        PoseUpdates++;
    }
}
