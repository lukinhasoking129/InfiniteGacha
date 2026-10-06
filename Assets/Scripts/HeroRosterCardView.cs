using UnityEngine;
using UnityEngine.UI;

// A recycled 2D element, never owns a model/camera/RenderTexture.
public sealed class HeroRosterCardView : MonoBehaviour
{
    public HeroInstance Hero { get; private set; }
    public RawImage Portrait { get; private set; }
    RectTransform rect;
    Text nameLabel, rank, classLabel, duty, teamLabel, warning;
    SummonCardFrameGraphic frame;
    Image selection;
    Text emblemCode;
    Image emblem;
    Button button;
    HeroRosterView owner;
    bool compact;
    public void Initialize(HeroRosterView view, RosterUiElements ui, bool list)
    {
        owner = view; compact = list; rect = (RectTransform)transform;
        frame = gameObject.AddComponent<SummonCardFrameGraphic>(); frame.raycastTarget = true;
        button = gameObject.AddComponent<Button>(); button.targetGraphic = frame; button.onClick.AddListener(() => owner.Select(Hero));
        gameObject.AddComponent<GameAudioUiEmitter>();
        var colors=button.colors;colors.highlightedColor=new Color(.80f,.94f,1);colors.pressedColor=new Color(.42f,.78f,.89f);colors.selectedColor=new Color(.75f,.93f,1);colors.fadeDuration=.08f;button.colors=colors;
        var nav = button.navigation; nav.mode = Navigation.Mode.Automatic; button.navigation = nav;
        var selected = RosterUiElements.Rect("Selected", rect); RosterUiElements.Stretch(selected, 1);
        selection = selected.gameObject.AddComponent<Image>(); selection.color = new Color(.3f,.8f,1,.17f); selection.raycastTarget = false;
        var portraitSlot=RosterUiElements.Rect("PortraitSlot",rect);
        Portrait = RosterUiElements.Rect("Portrait", portraitSlot).gameObject.AddComponent<RawImage>(); Portrait.raycastTarget = false;
        RosterUiElements.Stretch(Portrait.rectTransform);var aspect=Portrait.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        nameLabel = ui.Text("Name", rect, "", 0, true); rank = ui.Text("StarsLevel", rect, "");
        classLabel = ui.Text("ClassEmblem", rect, ""); duty = ui.Text("Duty", rect, ""); teamLabel = ui.Text("Team", rect, ""); warning = ui.Text("Notice", rect, "");
        nameLabel.alignment = rank.alignment = classLabel.alignment = duty.alignment = teamLabel.alignment = warning.alignment = list ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
        Place(portraitSlot, list ? .02f : .07f, list ? .1f : .38f, list ? .17f : .93f, list ? .9f : .93f);
        Place(nameLabel.rectTransform, list ? .19f : .07f, list ? .53f : .27f, list ? .67f : .93f, list ? .95f : .38f);
        Place(rank.rectTransform, list ? .69f : .07f, list ? .53f : .18f, .94f, list ? .95f : .27f);
        Place(classLabel.rectTransform, list ? .19f : .07f, list ? .10f : .93f, list ? .45f : .93f, list ? .53f : .995f);
        Place(duty.rectTransform, list ? .47f : .07f, list ? .10f : .09f, list ? .70f : .93f, list ? .53f : .18f);
        Place(teamLabel.rectTransform, list ? .71f : .07f, list ? .10f : .00f, .94f, list ? .53f : .09f);
        Place(warning.rectTransform, .06f, list ? .12f : .76f, list ? .17f : .32f, list ? .48f : .91f);
        var badge=RosterUiElements.Rect("ClassMedallion",rect);Place(badge,list ? .025f : .40f,list ? .72f : .86f,list ? .09f : .60f,list ? .97f : .975f);
        emblem=badge.gameObject.AddComponent<Image>();emblem.raycastTarget=false;
        emblemCode=ui.Text("ClassCode",badge,"");RosterUiElements.Stretch(emblemCode.rectTransform,2);emblemCode.alignment=TextAnchor.MiddleCenter;
        if(!list)
        {
            // Flow text by preferred height; do not squeeze long names/classes into fixed bands.
            var body=ui.Stack("CardBody",rect,false,14);RosterUiElements.Stretch(body,4);
            body.GetComponent<VerticalLayoutGroup>().spacing=3;
            portraitSlot.SetParent(body,false);var picture=RosterUiElements.Size(portraitSlot);picture.minHeight=70;picture.flexibleHeight=1;
            foreach(var label in new[]{nameLabel,rank,classLabel,duty,teamLabel})label.transform.SetParent(body,false);
            badge.SetAsLastSibling();warning.rectTransform.SetAsLastSibling();
        }
    }
    static void Place(RectTransform target, float x, float y, float xx, float yy)
    { target.anchorMin = new Vector2(x,y); target.anchorMax = new Vector2(xx,yy); target.offsetMin = target.offsetMax = Vector2.zero; }
    public void Bind(HeroInstance hero, int team, bool selected, HeroRosterPreferences preferences, RosterUiElements ui)
    {
        bool changed = Hero != hero; Hero = hero; gameObject.name = "Hero_" + hero.instanceId;
        frame.color = ui.Rarity(hero.starGrade); selection.enabled = selected;
        emblem.color=Color.Lerp(new Color(.025f,.035f,.055f),ui.Rarity(hero.starGrade),.40f);emblemCode.text=HeroClassBadgeUI.Code(hero);
        nameLabel.text = (hero.isFavorite ? "♥ " : "") + hero.displayName;
        rank.text = GameText.Get("roster91.rank", GameText.Arg("stars", new string('★', Mathf.Clamp(hero.starGrade,1,7))), GameText.Arg("level", hero.level));
        classLabel.text = preferences.showClass ? GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)) : "";
        duty.text = preferences.showDuty && team >= 0 ? GameText.Get("roster68.duty." + hero.squadDuty) : "";
        teamLabel.text = preferences.showTeam ? owner.TeamLabel(team) : "";
        if(!compact){classLabel.gameObject.SetActive(preferences.showClass);duty.gameObject.SetActive(preferences.showDuty && team>=0);teamLabel.gameObject.SetActive(preferences.showTeam);}
        warning.text = hero.deploymentRefusalActive ? "!" : ""; warning.color = new Color(1,.68f,.42f);
        if (changed || Portrait.texture == null) Portrait.texture = HeroCardPortraitService.LoadCurrent(hero);
        Portrait.color = Portrait.texture == null ? new Color(.17f,.23f,.33f) : Color.white;
    }
    public void SetPortrait(Texture2D texture)
    { Portrait.texture = texture; Portrait.color = texture == null ? new Color(.17f,.23f,.33f) : Color.white; }
}
