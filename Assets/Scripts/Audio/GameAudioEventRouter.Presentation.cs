using UnityEngine;

public sealed partial class GameAudioEventRouter
{
    ExpeditionArenaView PresentationArena
    {
        get
        {
#if UNITY_EDITOR
            if(owner==null)return validationArena;
#endif
            return owner==null?null:owner.GetComponent<ExpeditionArenaView>();
        }
    }
    Vector3 DischargePosition(Contact contact,out bool spatial)
    {
        var view=PresentationArena;
        if(view!=null&&view.TryPresentationWeaponOrigin(contact.attacker,contact.weapon,out var point))
        {spatial=true;return point;}
        // Known source position is a neutral fallback, not a guessed muzzle or barrel direction.
        return CuePosition(contact.attacker,out spatial);
    }
}
