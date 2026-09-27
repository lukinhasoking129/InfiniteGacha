using UnityEngine;
using UnityEngine.UI;

public sealed partial class WorldDialogueController
{
    RectTransform MakeModal(string name)
    {
        Close(); modal = SummonUiElements.Modal(name,canvas);
        modal.GetComponent<Canvas>().sortingOrder = 460;
        var safe = SummonUiElements.Rect("Safe",modal.transform,Vector2.zero,Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        return safe;
    }
    public void ShowScene()
    {
        var save = GameSaveService.Current;
        if (save.story == null || WorldContent.Scene(save.story.activeScene) == null || save.activeMission != null) return;
        var hero = WorldStoryRules.Hero(save,save.story.activeHero);
        var scene = WorldContent.Scene(save.story.activeScene);
        var safe = MakeModal("WorldDialogue");
        var art = SummonUiElements.Rect("Backdrop",safe,Vector2.zero,Vector2.one).gameObject.AddComponent<RawImage>();
        art.texture = Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1"); art.color = new Color(.27f,.31f,.38f); art.raycastTarget = false;
        ColorUtility.TryParseHtmlString(save.worldIdentity.accentHex,out Color accent);
        var plate = SummonUiElements.Plate("NarrativePanel",safe,new Vector2(.035f,.08f),new Vector2(.965f,.93f),new Color(.014f,.029f,.053f,.96f));
        AnimeUiPolish.AddVisibleFrame(plate.rectTransform,accent);
        var image = SummonUiElements.Rect("RolePortrait",safe,new Vector2(.065f,.36f),new Vector2(.31f,.86f)).gameObject.AddComponent<RawImage>();
        image.texture = HeroCardPortraitService.GetOrCapture(hero,image,384,1); image.raycastTarget = false;
        speaker = SummonUiElements.Label("StorySpeaker",safe,new Vector2(.36f,.78f),new Vector2(.90f,.89f),"",32);
        speaker.alignment = TextAnchor.MiddleLeft;
        line = SummonUiElements.Label("StoryText",safe,new Vector2(.36f,.38f),new Vector2(.91f,.75f),"",28);
        line.alignment = TextAnchor.UpperLeft;
        line.raycastTarget = true;
        var advance = line.gameObject.AddComponent<Button>(); advance.transition = Selectable.Transition.None;
        advance.onClick.AddListener(NextLine);
        next = SummonUiElements.Button("StoryNext",safe,new Vector2(.61f,.14f),new Vector2(.90f,.25f),GameText.Get("story.next"),NextLine);
        var choiceRoot = SummonUiElements.Rect("StoryChoices",safe,new Vector2(.36f,.12f),new Vector2(.90f,.34f)); choices = choiceRoot.gameObject;
        var layout = choices.AddComponent<VerticalLayoutGroup>(); layout.spacing = 10; layout.childControlHeight = true;
        layout.childControlWidth = true; layout.childForceExpandHeight = true;
        foreach (var option in scene.choices) {
            string id = option.id;
            var button = SummonUiElements.Button("StoryChoice_"+id,choiceRoot,Vector2.zero,Vector2.one,GameText.Get(option.textKey),()=>Choose(id));
            button.gameObject.AddComponent<LayoutElement>().minHeight = 64;
        }
        SummonUiElements.Button("StorySkip",safe,new Vector2(.065f,.12f),new Vector2(.29f,.23f),GameText.Get("story.skip"),Skip);
        var speed = SummonUiElements.Button("StorySpeed",safe,new Vector2(.065f,.25f),new Vector2(.29f,.34f),"",()=> {
            save.story.charactersPerSecond = save.story.charactersPerSecond < 60 ? 80 : 30; GameSaveService.Save(); Refresh(); });
        speedLabel = speed.GetComponentInChildren<Text>();
        Refresh();
    }
    public void ShowLog()
    {
        var save = GameSaveService.Current; if (!WorldIdentityRules.IsGenerated(save) || save.story == null) return;
        var safe = MakeModal("WorldStoryLog");
        SummonUiElements.Label("LogTitle",safe,new Vector2(.08f,.85f),new Vector2(.92f,.96f),save.worldName+" • "+GameText.Get("story.log"),32);
        var scrollRoot = SummonUiElements.Plate("LogScroll",safe,new Vector2(.08f,.22f),new Vector2(.92f,.82f),new Color(.02f,.05f,.08f));
        var scroll = scrollRoot.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false;
        var viewport = SummonUiElements.Rect("Viewport",scrollRoot.transform,Vector2.zero,Vector2.one); viewport.gameObject.AddComponent<RectMask2D>();
        var content = SummonUiElements.Rect("Entries",viewport,new Vector2(0,1),Vector2.one); content.pivot = new Vector2(.5f,1);
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>(); layout.spacing = 12; layout.padding = new RectOffset(14,14,14,14);
        layout.childControlHeight = layout.childControlWidth = true; layout.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        foreach (var entry in save.story.log) {
            var hero = WorldStoryRules.Hero(save,entry.heroId);
            var label = SummonUiElements.Label("LogEntry",content,Vector2.zero,Vector2.one,WorldIdentityRules.Text(save,entry.textKey,hero),24);
            label.alignment = TextAnchor.MiddleLeft; label.gameObject.AddComponent<LayoutElement>().preferredHeight = 110;
        }
        scroll.viewport = viewport; scroll.content = content;
        SummonUiElements.Button("LogClose",safe,new Vector2(.35f,.06f),new Vector2(.65f,.17f),GameText.Get("story.close"),Close);
    }
}
