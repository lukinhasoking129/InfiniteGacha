using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public static partial class V098PlayModeChecks
{
    static void ValidateRenderedTeamCards(TeamPreparationView view)
    {
        foreach(var card in view.GetComponentsInChildren<TeamMemberCard>())
        {
            var duty=card.GetComponentsInChildren<Text>().FirstOrDefault(t=>t.name=="Duty");
            if(duty==null || duty.canvasRenderer.cull || string.IsNullOrEmpty(duty.text))continue;
            Check(duty.cachedTextGenerator.characterCountVisible>1,"Assigned duty has no generated visible text · "+GameText.Locale+" · "+card.name+" · "+duty.text);
        }
    }
    static void ValidateLayout(TeamPreparationView view)
    {
        Canvas.ForceUpdateCanvases();
        V0981PlayModeChecks.VerifyPresentation(view);
        var footer = view.transform.Find("TeamSafeArea/TeamLayout/ReadinessSummary") as RectTransform;
        Check(footer != null && (!footer.gameObject.activeInHierarchy || footer.rect.height <= 160),"Readiness footer consumes collection height · actual="+(footer==null?0:footer.rect.height));
        var consultation = view.GetComponentsInChildren<ScrollRect>().FirstOrDefault(s => s.name == "ParticipantDetails");
        Check(consultation != null && consultation.viewport.rect.height >= 120,"Consultation viewport squeezed below 120 units · actual="+(consultation==null?0:consultation.viewport.rect.height)+" · "+GameText.Locale+" · page="+(view.Preparation?"prepare":"teams")+" root="+((RectTransform)view.transform).rect.size);
        foreach(var text in view.GetComponentsInChildren<Text>())
        {
            if (!text.isActiveAndEnabled || string.IsNullOrEmpty(text.text))continue;
            var rect=text.rectTransform.rect;
            float height=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,rect.width),10000)))/text.pixelsPerUnit;
            Check(height<=rect.height+3,"Text clipped: "+text.name+" requires "+height+" available "+rect.height+" text="+text.text);
            Check(text.GetComponent<CanvasRenderer>()!=null,"CanvasRenderer absent");
        }
    }
}
