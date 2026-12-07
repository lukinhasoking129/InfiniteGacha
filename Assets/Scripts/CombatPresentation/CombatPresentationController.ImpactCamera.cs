using UnityEngine;

public sealed partial class CombatPresentationController
{
    int chosenPriority=-1;float chosenWeight,nextCameraImpact,nextSelectiveStop;
    Vector3 chosenDirection,appliedCameraPosition;float appliedCameraFov,appliedCameraSize;
    Vector2 impactCameraDirection=Vector2.right;
    void ChooseCameraImpact(DisplayEvent e,int priority)
    {
        if(!CombatImpactPolicy.Replaces(chosenPriority,chosenWeight,priority,e.impact.weight))return;
        chosenPriority=priority;chosenWeight=e.impact.weight;chosenDirection=e.direction;
    }
    void CommitCameraImpact()
    {
        if(chosenPriority<0)return;
        // Ordinary hits never freeze the world. At most one exceptional stop per cooldown.
        if(chosenPriority>=4&&!ReducedShake&&realClock>=nextSelectiveStop)
        {
            TimeSource.HitStop(Mathf.Min(.045f,chosenPriority>=4?Profile.heavyStop:Profile.bladeStop));
            nextSelectiveStop=realClock+Mathf.Max(2f,Profile.impactStopCooldown);GlobalHitStops++;
        }
        if(!ReducedShake&&realClock>=nextCameraImpact)
        {
            float amplitude=chosenPriority>=2?Mathf.Min(.035f,Profile.criticalShake*.35f):Mathf.Min(.008f,Profile.normalShake*.2f)*chosenWeight;
            if(cameraView!=null)
            {
                impactCameraDirection=new Vector2(Vector3.Dot(chosenDirection,cameraView.transform.right),Vector3.Dot(chosenDirection,cameraView.transform.up)*.45f);
                if(impactCameraDirection.sqrMagnitude<.001f)impactCameraDirection=new Vector2(.8f,.2f);
                impactCameraDirection.Normalize();
            }
            shakeStrength=amplitude;shakeRemaining=.14f;
            nextCameraImpact=realClock+(chosenPriority>=2?.22f:.35f);CameraImpulses++;
        }
    }
    void ApplyImpactCamera()
    {
        if(cameraView==null||run==null||!EffectsEnabled||presentationPaused)return;
        offsetCamera=cameraView;baseCameraPosition=cameraView.transform.position;
        baseCameraFov=cameraView.fieldOfView;baseCameraSize=cameraView.orthographicSize;offsetApplied=true;
        if(!ReducedShake&&shakeRemaining>0)
        {
            float t=1-Mathf.Clamp01(shakeRemaining/.14f);
            float recoil=Mathf.Sin(t*Mathf.PI*3)*Mathf.Pow(1-t,3)*shakeStrength;
            cameraView.transform.position+=(cameraView.transform.right*impactCameraDirection.x+cameraView.transform.up*impactCameraDirection.y)*recoil;
        }
        if(!ReducedShake&&dramaRemaining>0)
        {
            float t=Mathf.Sin(Mathf.Clamp01(dramaRemaining/.8f)*Mathf.PI);
            cameraView.fieldOfView=baseCameraFov*(1-t*.015f);cameraView.orthographicSize=baseCameraSize*(1-t*.015f);
        }
        // No auto-aim and no transform rotation. Only restore properties still owned by this effect.
        appliedCameraPosition=cameraView.transform.position;appliedCameraFov=cameraView.fieldOfView;appliedCameraSize=cameraView.orthographicSize;
    }
    void RestoreImpactCamera()
    {
        if(!offsetApplied||offsetCamera==null){offsetApplied=false;return;}
        if((offsetCamera.transform.position-appliedCameraPosition).sqrMagnitude<.00000001f)offsetCamera.transform.position=baseCameraPosition;
        if(Mathf.Abs(offsetCamera.fieldOfView-appliedCameraFov)<.0001f)offsetCamera.fieldOfView=baseCameraFov;
        if(Mathf.Abs(offsetCamera.orthographicSize-appliedCameraSize)<.0001f)offsetCamera.orthographicSize=baseCameraSize;
        offsetApplied=false;
    }
}
