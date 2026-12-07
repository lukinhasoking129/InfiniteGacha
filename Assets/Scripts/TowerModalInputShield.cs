using UnityEngine;

/// Scoped modal lifecycle. Input is shielded, but the shield never pauses or
/// steps the simulation, saves the campaign, or polls the UI hierarchy.
public sealed class TowerModalInputShield : MonoBehaviour
{
    static int open;bool registered;
    public static bool BlocksInput=>open>0;
    void OnEnable(){if(!registered){registered=true;open++;}}
    void OnDisable(){if(registered){registered=false;open=Mathf.Max(0,open-1);}}
    void OnDestroy()=>OnDisable();
}
