using UnityEngine;

public sealed partial class EquipmentDetailsView
{
    public void ToggleModel()
    {
        if(model!=null){ReleaseModel();Layout();return;}
        if(projection.Item.kind!=EquipmentKind.Weapon||PreviewRenderer.Instance==null)return;
        var template=new GameObject("EquipmentPreviewTemplate");
        try
        {
            if(!MeshyWeaponPresentation.TryCreate(template.transform,projection.Item.weapon,LayerMask.NameToLayer("PreviewUI"),out var visual))return;
            // Native weapon geometry is +Z. Stand it vertically for this isolated
            // presentation, never adjust the source asset or equipped socket.
            visual.transform.localRotation=Quaternion.Euler(-90,0,0);
            modelImage.gameObject.SetActive(true);
            model=PreviewRenderer.Instance.CreatePreview(template,modelImage,512,1,new Color(.025f,.035f,.059f));
            if(model==null){modelImage.gameObject.SetActive(false);return;}
            var auto=model.instance.GetComponent<PreviewRotator>();if(auto!=null)auto.enabled=false;
            modelRotation=model.instance.transform.rotation;
            visualNote.text=T(MeshyWeaponPresentation.IsExact(projection.Item.weapon)?"specificModelShort":"familyModelShort");
            modelButton.GetComponentInChildren<UnityEngine.UI.Text>().text=T("backToIllustration");
            var controls=ui.Stack("EquipmentModelControls",identityArt,true);ui.RowSize(controls);
            ui.Button("EquipmentRotateLeft",controls,"−30°",()=>RotateModel(-30));
            ui.Button("EquipmentResetModel",controls,T("resetModel"),ResetModel);
            ui.Button("EquipmentRotateRight",controls,"+30°",()=>RotateModel(30));Layout();
        }
        finally{Destroy(template);}
    }
    public void RotateModel(float degrees){if(model!=null)model.instance.transform.Rotate(Vector3.up,degrees,Space.World);}
    public void ResetModel(){if(model!=null)model.instance.transform.rotation=modelRotation;}
    public void ReleaseModel()
    {
        if(model!=null){PreviewRenderer.Instance?.ReleasePreview(model);model=null;}
        if(modelImage!=null)modelImage.gameObject.SetActive(false);
        var controls=identityArt?.Find("EquipmentModelControls");if(controls!=null){controls.gameObject.SetActive(false);Destroy(controls.gameObject);}
        if(modelButton!=null)modelButton.GetComponentInChildren<UnityEngine.UI.Text>().text=T("view3D");
        if(visualNote!=null)visualNote.text=T("illustrationShort");
    }
}
