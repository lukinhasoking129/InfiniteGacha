using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatPresentationController
{
    sealed class NumberSlot { public TextMeshProUGUI text;public Vector3 point;public float life;public int lane; }
    NumberSlot[] numbers;
    RectTransform numberRoot;
    TextMeshProUGUI alertText;
    GameObject alertPanel;
    float alertRemaining;
    int numberSequence;
    void BuildPools()
    {
        BuildParticlePool();
        var canvasObject=new GameObject("CombatFxOverlay",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));canvasObject.transform.SetParent(transform,false);
        var canvas=canvasObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=350;
        canvasObject.layer=owner==null?5:owner.gemsText.gameObject.layer;
        var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        numberRoot=new GameObject("Numbers",typeof(RectTransform)).GetComponent<RectTransform>();numberRoot.SetParent(canvasObject.transform,false);
        numberRoot.gameObject.layer=canvasObject.layer;
        numberRoot.anchorMin=Vector2.zero;numberRoot.anchorMax=Vector2.one;numberRoot.offsetMin=numberRoot.offsetMax=Vector2.zero;
        numberRoot.gameObject.AddComponent<SafeAreaInset>();
        numbers=new NumberSlot[MobileBudget?Profile.mobileNumbers:Profile.pcNumbers];
        for(int i=0;i<numbers.Length;i++)
        {
            var text=NewText("Damage-"+i,numberRoot,32);text.rectTransform.sizeDelta=new Vector2(240,56);
            text.rectTransform.anchorMin=text.rectTransform.anchorMax=new Vector2(.5f,.5f);
            text.SetText("-9999");text.ForceMeshUpdate();text.gameObject.SetActive(false);numbers[i]=new NumberSlot {text=text};
        }
        alertPanel=new GameObject("AwakeningNotice",typeof(RectTransform),typeof(Image));alertPanel.layer=canvasObject.layer;alertPanel.transform.SetParent(numberRoot,false);
        alertPanel.GetComponent<Image>().color=new Color(.02f,.035f,.07f,.94f);alertPanel.GetComponent<Image>().raycastTarget=false;
        var rect=alertPanel.GetComponent<RectTransform>();rect.anchorMin=new Vector2(.23f,.79f);rect.anchorMax=new Vector2(.77f,.86f);rect.offsetMin=rect.offsetMax=Vector2.zero;
        alertText=NewText("AwakeningText",rect,23);alertText.rectTransform.anchorMin=Vector2.zero;alertText.rectTransform.anchorMax=Vector2.one;
        alertText.rectTransform.offsetMin=new Vector2(14,4);alertText.rectTransform.offsetMax=new Vector2(-14,-4);
        alertText.enableAutoSizing=true;alertText.fontSizeMin=16;alertText.fontSizeMax=23;alertText.text="";alertPanel.SetActive(false);
    }
    TextMeshProUGUI NewText(string name,Transform parent,int size)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(TextMeshProUGUI));go.layer=parent.gameObject.layer;go.transform.SetParent(parent,false);
        var text=go.GetComponent<TextMeshProUGUI>();text.font=Profile.numberFont;text.fontSize=size;text.alignment=TextAlignmentOptions.Center;
        text.raycastTarget=false;text.enableWordWrapping=false;text.richText=false;text.color=Color.white;
        text.fontSharedMaterial=Profile.numberFont.material;return text;
    }
    void Number(Vector3 point,int amount,CombatFxKind kind)
    {
        for(int i=0;i<numbers.Length;i++) if(numbers[i].life<=0)
        {
            NumberSlot slot=numbers[i];slot.point=point;slot.life=Profile.numberSeconds;slot.lane=numberSequence++%9;
            slot.text.color=Profile.ColorFor(kind);
            // Shape/prefix + color: meaning remains legible without color discrimination.
            string format=kind==CombatFxKind.Critical?"! -{0:0}":kind==CombatFxKind.Vital?"V -{0:0}":kind==CombatFxKind.Poison?"P -{0:0}":
                kind==CombatFxKind.Bleeding?"B -{0:0}":kind==CombatFxKind.Heal?"+{0:0}":kind==CombatFxKind.Immune?"0 / -":"-{0:0}";
            slot.text.SetText(format,amount);slot.text.gameObject.SetActive(true);ActiveNumbers++;return;
        }
    }
    public void NumberForValidation(Vector3 point,int amount,CombatFxKind kind) { Number(point,amount,kind);UpdateNumbers(0); }
    void UpdateNumbers(float dt)
    {
        ActiveNumbers=0;
        for(int i=0;i<numbers.Length;i++)
        {
            var slot=numbers[i];if(slot.life<=0)continue;slot.life-=dt;
            if(slot.life<=0){slot.text.gameObject.SetActive(false);continue;}
            ActiveNumbers++;var projected=cameraView==null?new Vector3(.5f,.5f,1):cameraView.WorldToViewportPoint(slot.point);
            slot.text.gameObject.SetActive(projected.z>0 && projected.x>0 && projected.x<1 && projected.y>0 && projected.y<1);
            if(!slot.text.gameObject.activeSelf)continue;
            var rect=slot.text.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(Mathf.Clamp(projected.x,.1f,.74f),Mathf.Clamp(projected.y,.3f,.74f));
            rect.anchoredPosition=new Vector2((slot.lane%3-1)*98,18+(1-slot.life/Profile.numberSeconds)*54+(slot.lane/3)*42);
            slot.text.alpha=Mathf.Clamp01(slot.life/.18f);
        }
    }
    void ShowAlert(string text) { if(alertText==null)return;alertText.text=text;alertRemaining=2.6f;alertPanel.SetActive(true); }
    void UpdateAlert() { if(alertRemaining<=0)return;alertRemaining-=Time.unscaledDeltaTime;if(alertRemaining<=0)alertPanel.SetActive(false); }
    void ClearPools()
    {
        if(particles!=null)System.Array.Clear(particles,0,particles.Length);
        if(particleRenderer!=null)particleRenderer.enabled=false;
        if(numbers!=null)foreach(var slot in numbers){slot.life=0;slot.text.gameObject.SetActive(false);}
        ActiveParticles=ActiveNumbers=0;
        if(alertPanel!=null)alertPanel.SetActive(false);alertRemaining=0;
    }
    void DisposePools() { if(particleMesh!=null)Destroy(particleMesh); }
}
