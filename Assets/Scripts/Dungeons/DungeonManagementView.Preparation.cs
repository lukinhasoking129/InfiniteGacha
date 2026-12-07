using UnityEngine;
using UnityEngine.UI;

public sealed partial class DungeonManagementView
{
    void PreparationShortcut(int index)
    {
        var row=Row("DungeonPreparation",84);
        Description(row,TeamPreparationProjection.TeamName(save,index));
        var button=Button(row,"PrepareDungeonTeam","prepare98",()=>FindObjectOfType<GachaUI>()?.NavigationUI.PrepareDungeonTeam(index));
        button.GetComponentInChildren<Text>().text=TeamPreparationView.T("prepareTeam");button.interactable=save.activeMission==null && !GameSaveService.WriteProtected;
    }
}
