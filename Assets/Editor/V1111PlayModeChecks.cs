using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Executed inside the existing V111 native capture matrix, after layout settles.
// No second fixture/controller and no rebaselining of existing expectations.
public static class V1111PlayModeChecks
{
    public static void RunBatch()=>V111PlayModeChecks.RunBatch();
    public static int Verify(EquipmentDetailsView view)
    {
        int checks=0;
        Action<bool,string> assert=(ok,reason)=>{checks++;if(!ok)throw new InvalidOperationException("Refinement: "+reason);};
        var nodes=view.GetComponentsInChildren<RectTransform>();
        var rank=nodes.FirstOrDefault(n=>n.name=="EquipmentRankBadge");var enhancement=nodes.FirstOrDefault(n=>n.name=="EquipmentImprovementBadge");
        assert(rank!=null&&enhancement!=null&&rank!=enhancement,"Rank and enhancement identities must remain separate");
        assert(view.GetComponent<UiPopupLayer>().Backdrop.color.a==1,"Underlying UI leaks through equipment reading surface");
        if(GameInput.TouchMode)
        {
            var identity=nodes.First(n=>n.name=="EquipmentIdentityScroll");var body=nodes.First(n=>n.name=="EquipmentSectionBody");
            assert(identity.rect.width>body.rect.width*.9f,"Touch still uses a desktop sidebar");
            var a=new Vector3[4];var b=new Vector3[4];identity.GetWorldCorners(a);body.GetWorldCorners(b);
            assert(a[0].y>=b[1].y-1,"Touch identity overlaps reading body");
        }
        var panel=nodes.FirstOrDefault(n=>n.name=="EquipmentDialogInset");
        if(panel!=null)assert(panel.GetComponent<Image>().color.a==1,"Review panel not opaque");
        foreach(var card in nodes.Where(n=>n.name=="EquipmentOperationCosts"||n.name=="EquipmentHeroComparison"||n.name=="EquipmentItemComparison"||n.name=="OperationBonusChanges"))
        {
            foreach(string column in new[]{"CostAvailable","CostConsumed","Before","After","Delta"})
            {
                var values=card.GetComponentsInChildren<Text>().Where(t=>t.name==column).ToArray();if(values.Length<2)continue;
                float x=Right(values[0].rectTransform);
                foreach(var value in values.Skip(1))assert(Mathf.Abs(Right(value.rectTransform)-x)<1,"Unaligned numeric column: "+column);
            }
        }
        var identities=nodes.FirstOrDefault(n=>n.name=="EquipmentComparisonIdentities");
        if(identities!=null)assert(Mathf.Abs(((RectTransform)identities.GetChild(0)).rect.width-((RectTransform)identities.GetChild(1)).rect.width)<1,"Comparison identities have unequal columns");
        foreach(var button in view.GetComponentsInChildren<Button>().Where(b=>b.name=="EquipmentConfirmOperation"||b.name=="EquipmentConfirmEquip"))
        {
            assert(button.GetComponentInParent<ScrollRect>()==null,"Confirmation scrolls away with the costs");
            assert(button.GetComponentInParent<UiPopupLayer>()!=view.GetComponent<UiPopupLayer>(),"Confirmation not owned by its review layer");
            assert(!view.Projection.ReadOnly||!button.interactable,"Read-only review can execute a command");
        }
        return checks;
    }
    static float Right(RectTransform rect){var corners=new Vector3[4];rect.GetWorldCorners(corners);return corners[2].x;}
}
