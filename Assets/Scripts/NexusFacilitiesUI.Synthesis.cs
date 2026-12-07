using UnityEngine;

public sealed partial class NexusNavigationUI
{
    SynthesisView synthesisView;
    public SynthesisView Synthesis => synthesisView;
    void BuildSynthesisChamber(Transform parent)
    {
        var root = Rect("SynthesisChamber", parent, .025f, .035f, .975f, .885f);
        NexusPageRegion.Bind(root);
        root.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(.012f, .019f, .033f, 1);
        synthesisChamberPanel = root.gameObject;
        synthesisView = root.gameObject.AddComponent<SynthesisView>();
        synthesisView.Initialize(ui.gemsText.font, root.GetComponentInParent<Canvas>(), FinishNexusAction, CloseSynthesisChamber,
            title => { if (baseTitle != null) baseTitle.text = SynthesisView.T("worldContext", GameText.Arg("world", NexusHudProjection.Identity(GameSaveService.Current)), GameText.Arg("screen", title)); });
        var backdrop = root.Find("PopupBackdrop"); if (backdrop != null) backdrop.name = "OpaqueBackdrop";
    }
}
