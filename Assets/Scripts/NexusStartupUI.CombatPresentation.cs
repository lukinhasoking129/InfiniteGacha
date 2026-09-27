using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusStartupUI
{
    GameObject impactPanel;
    Text impactTitle,impactBack;
    readonly Text[] impactCaptions=new Text[4];
    readonly List<GameObject> impactHidden=new List<GameObject>();
    static readonly string[] ImpactKeys={"combatFx.enabled","combatFx.reduceShake","combatFx.reduceFlashes","combatFx.noBlood"};
    void BuildImpactSettings(Font font)
    {
        CaptionButton("CombatPresentationSettings",font,.69f,.10f,.94f,.20f,OpenImpactSettings).text=GameText.Get("combatFx.open");
        impactPanel=CreateRect("ImpactPanel",settingsPanel.transform,Vector2.zero,Vector2.one).gameObject;
        impactPanel.AddComponent<Image>().color=new Color(.012f,.025f,.052f,1);
        RectTransform content=CreateRect("Content",impactPanel.transform,new Vector2(.08f,.08f),new Vector2(.92f,.92f));
        var layout=content.gameObject.AddComponent<VerticalLayoutGroup>();layout.spacing=18;layout.childControlHeight=layout.childControlWidth=true;
        layout.childForceExpandHeight=false;layout.padding=new RectOffset(20,20,16,16);
        impactTitle=AudioLabel(content,font,"Title",28);Element(impactTitle.gameObject,72);
        for(int i=0;i<4;i++)
        {
            int index=i;var button=CreateButton("ImpactToggle-"+i,content,font,"",0,0,1,1,()=>ToggleImpact(index));
            Element(button.gameObject,88);impactCaptions[i]=button.GetComponentInChildren<Text>();
        }
        var back=CreateButton("ImpactBack",content,font,"",0,0,1,1,CloseImpactSettings);Element(back.gameObject,72);
        impactBack=back.GetComponentInChildren<Text>();impactPanel.SetActive(false);
    }
    public void OpenImpactSettings()
    {
        if(impactPanel==null)return;
        CloseAudioSettings();
        if(!impactPanel.activeSelf)
        {
            impactHidden.Clear();foreach(Transform child in settingsPanel.transform)
                if(child.gameObject!=impactPanel && child.gameObject.activeSelf){impactHidden.Add(child.gameObject);child.gameObject.SetActive(false);}
        }
        impactPanel.SetActive(true);impactPanel.transform.SetAsLastSibling();RefreshImpactSettings();
    }
    public void CloseImpactSettings()
    {
        if(impactPanel!=null)impactPanel.SetActive(false);
        foreach(var sibling in impactHidden)if(sibling!=null)sibling.SetActive(true);impactHidden.Clear();
    }
    void ToggleImpact(int index)
    {
        var p=CombatPresentationPreferences.Ensure(GameSaveService.Current);
        switch(index){case 0:p.enabled=!p.enabled;break;case 1:p.reduceShake=!p.reduceShake;break;case 2:p.reduceFlashes=!p.reduceFlashes;break;case 3:p.noBlood=!p.noBlood;break;}
        if(CombatPresentationController.Instance!=null)CombatPresentationController.Instance.ResetPresentation();
        GameSaveService.Save();RefreshImpactSettings();
    }
    void RefreshImpactSettings()
    {
        if(impactTitle==null)return;impactTitle.text=GameText.Get("combatFx.title");impactBack.text=GameText.Get("startup.back");
        var p=CombatPresentationPreferences.Ensure(GameSaveService.Current);
        for(int i=0;i<4;i++)
        {
            bool value=i==0?p.enabled:i==1?p.reduceShake:i==2?p.reduceFlashes:p.noBlood;
            impactCaptions[i].text=GameText.Get(ImpactKeys[i])+"  •  "+GameText.Get(value?"combatFx.on":"combatFx.off");
        }
        SetLabel(settingsPanel.transform.Find("CombatPresentationSettings"),GameText.Get("combatFx.open"));
    }
}
