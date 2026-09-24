using System.Collections.Generic;
using UnityEngine;

/// Visual ground contact uses the actor's ground anchor, including platform
/// elevation. Never raycasts portraits/buildings or shifts a simulation root.
public sealed class ModularFootPlacement
{
    readonly Transform root,model;
    readonly Transform[] upper=new Transform[2],lower=new Transform[2],foot=new Transform[2];
    readonly Quaternion[] rest=new Quaternion[2];
    readonly Vector3[,] sole=new Vector3[2,4];
    public ModularFootPlacement(Transform root,Transform model,Dictionary<string,Transform> bones)
    {
        this.root=root;this.model=model;
        for(int i=0;i<2;i++){
            string side=i==0?"Left":"Right";
            upper[i]=bones[side+"UpperLeg"];lower[i]=bones[side+"LowerLeg"];foot[i]=bones[side+"Foot"];
            rest[i]=Quaternion.Inverse(model.rotation)*foot[i].rotation;
            for(int n=0;n<4;n++)sole[i,n]=foot[i].InverseTransformPoint(model.TransformPoint(new Vector3((i==0?.10f:-.10f)+(n%2==0?-.056f:.056f),.022f,n<2?.207f:-.065f)));
        }
    }
    public void Solve(string motion)
    {
        if(motion=="Death")return;
        float scale=Mathf.Abs(model.lossyScale.y);
        for(int i=0;i<2;i++){
            float lift=SoleHeight(i)-root.position.y;
            if(lift>.045f*scale)continue;
            var rotation=foot[i].rotation;
            rotation=Quaternion.Slerp(rotation,model.rotation*rest[i],Mathf.Clamp01(1-lift/(.045f*scale))*.7f);
            foot[i].rotation=rotation;
            Vector3 target=foot[i].position;
            target.y+=Mathf.Max(0,root.position.y+.002f*scale-SoleHeight(i));
            var pole=model.TransformPoint(new Vector3(i==0?.10f:-.10f,.55f,.55f));
            if((target-foot[i].position).sqrMagnitude>.00000001f)
                ModularCharacterView.TwoBone(upper[i],lower[i],foot[i],target,pole);
            // Only support feet flatten. Swing feet retain their authored arc.
            foot[i].rotation=rotation;
        }
    }
    float SoleHeight(int side){float y=float.PositiveInfinity;for(int n=0;n<4;n++)y=Mathf.Min(y,foot[side].TransformPoint(sole[side,n]).y);return y;}
}
