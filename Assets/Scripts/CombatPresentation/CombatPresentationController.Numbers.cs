using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class CombatPresentationController
{
    sealed class NumberSlot { public TextMeshProUGUI text,meaning;public Vector3 point;public string targetId;public CombatFxKind kind;public float life,duration;public int lane,priority,context;public bool culled,placed,suppressed;public Vector2 size,offset; }
    NumberSlot[] numbers;
    RectTransform numberRoot;
    TextMeshProUGUI alertText;
    GameObject alertPanel;
    float alertRemaining;
    int numberSequence;
    Material readableNumberMaterial;
    public int ProducedNumbers {get;private set;}
    public int DroppedNumbers {get;private set;}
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
        readableNumberMaterial=new Material(Profile.numberFont.material){name="Combat numbers shared outline"};
        if(readableNumberMaterial.HasProperty("_OutlineWidth"))readableNumberMaterial.SetFloat("_OutlineWidth",.16f);
        if(readableNumberMaterial.HasProperty("_OutlineColor"))readableNumberMaterial.SetColor("_OutlineColor",new Color(.015f,.02f,.025f,.95f));
        numbers=new NumberSlot[MobileBudget?Profile.mobileNumbers:Profile.pcNumbers];
        for(int i=0;i<numbers.Length;i++)
        {
            var text=NewText("Damage-"+i,numberRoot,32);text.rectTransform.sizeDelta=new Vector2(240,56);
            text.rectTransform.anchorMin=text.rectTransform.anchorMax=new Vector2(.5f,.5f);
            text.fontSharedMaterial=readableNumberMaterial;
            var meaning=NewText("Meaning",text.transform,16);meaning.fontSharedMaterial=readableNumberMaterial;
            meaning.fontStyle=FontStyles.Bold;meaning.gameObject.SetActive(false);
            text.SetText("-9999");text.ForceMeshUpdate();text.gameObject.SetActive(false);numbers[i]=new NumberSlot {text=text,meaning=meaning};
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
    void Number(Vector3 point,int amount,CombatFxKind kind,int importance=0)
    {EmitNumber(point,amount,kind,importance,null);}
    void EmitNumber(Vector3 point,int amount,CombatFxKind kind,int importance,string targetId)
    {
        int priority=Mathf.Max(importance,kind==CombatFxKind.Critical||kind==CombatFxKind.Vital?2:kind==CombatFxKind.Heal||kind==CombatFxKind.Immune?1:0);
        int index=FindNumberSlot(priority);
        if(index>=0)
        {
            NumberSlot slot=numbers[index];bool replacing=slot.life>0;slot.point=point;slot.duration=CombatNumberReadability.Duration(kind,Profile.numberSeconds,importance>=3);slot.life=slot.duration;slot.lane=numberSequence++;slot.priority=priority;slot.culled=slot.placed=slot.suppressed=false;
            slot.targetId=targetId;slot.kind=kind;slot.context=run!=null&&targetId!=null&&(targetId==run.controlledId||targetId==run.selectedEnemyId)?1:0;
            var victim=Unit(targetId);if(victim!=null&&(victim.nearDeath||victim.dead))slot.context=2;
            slot.text.color=Profile.ColorFor(kind);
            slot.meaning.text=NumberMeaning(kind);slot.meaning.color=slot.text.color;slot.meaning.gameObject.SetActive(slot.meaning.text.Length>0);
            // Shape/prefix + color: meaning remains legible without color discrimination.
            string format=kind==CombatFxKind.Critical?"! -{0:0}":kind==CombatFxKind.Vital?"V -{0:0}":kind==CombatFxKind.Poison?"P -{0:0}":
                kind==CombatFxKind.Bleeding?"B -{0:0}":kind==CombatFxKind.Heal?"+{0:0}":kind==CombatFxKind.Immune||kind==CombatFxKind.NoDamage?"0":"-{0:0}";
            slot.text.SetText(format,amount);SizeNumber(slot);slot.text.gameObject.SetActive(true);if(!replacing)ActiveNumbers++;ProducedNumbers++;return;
        }
        DroppedNumbers++;
    }
    public void NumberForValidation(Vector3 point,int amount,CombatFxKind kind) { Number(point,amount,kind);UpdateNumbers(0,true); }
    void UpdateNumbers(float dt,bool afterPose=false)
    {
        ActiveNumbers=0;
        for(int i=0;i<numbers.Length;i++)
        {
            var slot=numbers[i];if(slot.life<=0)continue;slot.life-=dt;
            if(slot.life<=0){slot.text.gameObject.SetActive(false);continue;}
            ActiveNumbers++;
        }
        // The arena applies this frame's presentation pose in Update. Do not make
        // a permanent collision decision using last frame's world-gauge anchors.
        if(arena!=null&&!afterPose)return;
        PrepareNumberLayout();
        // Important facts claim space first; routine hits never displace critical/heal/zero semantics.
        for(int priority=3;priority>=0;priority--)for(int context=2;context>=0;context--)for(int i=0;i<numbers.Length;i++)
            if(numbers[i].life>0&&numbers[i].priority==priority&&numbers[i].context==context)PlaceNumber(numbers[i]);
    }
    void ShowAlert(string text) { if(alertText==null)return;alertText.text=text;alertRemaining=2.6f;alertPanel.SetActive(true); }
    void UpdateAlert() { if(alertRemaining<=0)return;alertRemaining-=Time.unscaledDeltaTime;if(alertRemaining<=0)alertPanel.SetActive(false); }
    void ClearPools()
    {
        if(particles!=null)System.Array.Clear(particles,0,particles.Length);
        if(particleRenderer!=null)particleRenderer.enabled=false;
        if(numbers!=null)foreach(var slot in numbers){slot.life=0;slot.text.gameObject.SetActive(false);}
        numberSequence=0;placedNumbers=0;
        ActiveParticles=ActiveNumbers=0;
        ClearWeaponMotion();
        if(alertPanel!=null)alertPanel.SetActive(false);alertRemaining=0;
    }
    void DisposePools() { if(particleMesh!=null)Destroy(particleMesh);if(readableNumberMaterial!=null)Destroy(readableNumberMaterial); }
}
