using UnityEngine;

public sealed partial class CombatPresentationController
{
    public int CulledCameraImpacts {get;private set;}
    public int EstimatedVolumeContacts {get;private set;}
    Vector3 ContactPoint(CombatUnit unit,Vector3 direction)
    {
        if(arena!=null&&arena.TryPresentationContact(unit==null?null:unit.id,direction,out var point))
        {EstimatedVolumeContacts++;return point;}
        // No public anatomy signal: explicitly estimated fallback, no collision claim.
        return Position(unit)+Vector3.up*(unit!=null&&unit.enemyVariant==EnemyVariant.Ogre?1.5f:
            unit!=null&&unit.enemy&&unit.enemyArchetype==WorldEnemyArchetype.Goblins?.65f:1.05f);
    }
    bool VisibleImpact(Vector3 point)
    {
        if(cameraView==null)return false;
        var viewport=cameraView.WorldToViewportPoint(point);
        return viewport.z>0&&viewport.x>.04f&&viewport.x<.96f&&viewport.y>.04f&&viewport.y<.96f&&
            (point-cameraView.transform.position).sqrMagnitude<Profile.farDistance*Profile.farDistance;
    }
    float ImpactAngle(Vector3 direction)
    {
        if(cameraView==null||direction.sqrMagnitude<.001f)return 0;
        return Mathf.Atan2(Vector3.Dot(direction,cameraView.transform.up),Vector3.Dot(direction,cameraView.transform.right));
    }
}
