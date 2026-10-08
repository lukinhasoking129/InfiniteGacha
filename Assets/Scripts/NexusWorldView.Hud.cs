using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// Presentation access only: no resident/path/placement/simulation modifications.
public sealed partial class NexusWorldView
{
    bool allHudLabels;
    Transform hudLabelRoot;
    readonly Dictionary<string,TextMesh> hudBuildingLabels = new Dictionary<string,TextMesh>();
    readonly List<string> staleHudLabels=new List<string>();
    public void SetHudBuildingLabels(bool all)
    {
        allHudLabels=all;
        if(world==null || currentSave==null)return;
        if(hudLabelRoot==null){hudLabelRoot=new GameObject("HudBuildingLabels").transform;hudLabelRoot.SetParent(world.transform,false);hudLabelRoot.gameObject.layer=worldLayer;}
        foreach(var b in currentSave.nexusBuildings)
        {
            if(b==null)continue;
            if(!allHudLabels && b.instanceId!=selectedBuildingId)
            { if(hudBuildingLabels.TryGetValue(b.instanceId,out var hidden)&&hidden!=null)hidden.gameObject.SetActive(false);continue; }
            if(!hudBuildingLabels.TryGetValue(b.instanceId,out var label) || label==null)
            {
                var node=new GameObject("BuildingLabel_"+b.instanceId);node.layer=worldLayer;node.transform.SetParent(hudLabelRoot,false);
                label=node.AddComponent<TextMesh>();label.fontSize=42;label.characterSize=.04f;label.anchor=TextAnchor.LowerCenter;label.color=new Color(.93f,.97f,1);
                label.transform.localRotation=Quaternion.Euler(35,0,0);hudBuildingLabels[b.instanceId]=label;
            }
            label.transform.localPosition=new Vector3(b.gridX*2.05f,2.1f,b.gridZ*2.05f);
            string value=GameText.LocalizeLiteral(NexusBaseRules.DisplayName(b));if(label.text!=value)label.text=value;
            label.gameObject.SetActive(allHudLabels || b.instanceId==selectedBuildingId);
        }
        staleHudLabels.Clear();
        foreach(var pair in hudBuildingLabels)if(NexusBaseRules.Find(currentSave,pair.Key)==null)
        {if(pair.Value!=null)Destroy(pair.Value.gameObject);staleHudLabels.Add(pair.Key);}
        foreach(var id in staleHudLabels)hudBuildingLabels.Remove(id);
    }
    public void SelectHudBuilding(string id)
    {
        if(NexusBaseRules.Find(currentSave,id)==null)return;
        selectedBuildingId=id;RebuildBuildings();SetHudBuildingLabels(allHudLabels);SelectionChanged?.Invoke(SelectedBuilding);
    }
}
