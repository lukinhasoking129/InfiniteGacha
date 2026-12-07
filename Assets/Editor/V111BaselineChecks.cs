using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// The real previous EquipmentDetailsUI on an isolated canvas, not a mockup.
public static class V111BaselineChecks
{
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated session required");
        string folder = "Docs/0.111.0/Baseline/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var go = new GameObject("BaselineCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera;
        var camera = new GameObject("BaselineCamera", typeof(Camera)).GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.01f,.015f,.03f);
        camera.transform.position = new Vector3(0,0,-10); canvas.worldCamera = camera; canvas.planeDistance = 1;
        var scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080); scaler.matchWidthOrHeight = .5f;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var record = go.AddComponent<EquipmentDetailsUI>();
        record.Initialize(canvas, Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        var fixture = V070DomainChecks.Fixture(); var save = GameSaveService.Current;
        save.heroes = fixture.heroes; save.partyPresets = fixture.partyPresets; save.equipmentInventory = fixture.equipmentInventory;
        foreach (string state in new[] { "Common", "Improved", "Effect", "Armor", "Equipped", "Stored", "Bonded", "Worn", "Broken", "Summon", "ReadOnly" })
        {
            var item = new EquipmentInstance { instanceId="baseline-"+state, displayName="Espada do Horizonte «Arven»", kind=EquipmentKind.Weapon,
                weapon=HeroWeapon.LongSword, rankVersion=1, rank=EquipmentRank.E, rankModifier=EquipmentRankModifier.PlusPlus,
                strengthBonus=9, agilityBonus=3, conditionVersion=1, durability=90, maxDurability=106, sharpness=100,
                origin="Registro de fabricação disponível", material="Aço e couro", condition="Conservado", appearance="Lâmina longa com guarda de bronze e empunhadura escura.",
                description="Peça criada para uma empunhadura firme. Descrição histórica preservada." };
            if(state=="Improved") item.enhancementLevel=3;
            if(state=="Effect") {item.specialEffectId="lightning";item.specialEffectName="Eco do Trovão";item.specialEffectDescription="O impacto descarrega raio e pode saltar para um segundo inimigo próximo.";item.specialEffectPower=6;}
            if(state=="Armor") {item.kind=EquipmentKind.Armor;item.armor=HeroArmor.Leather;item.displayName="Armadura de couro";}
            if(state=="Bonded") item.personalHeroId=save.heroes[0].instanceId;
            if(state=="Equipped") save.heroes[0].equippedMainHandId=item.instanceId;
            if(state=="Stored") {item.weapon=HeroWeapon.Dagger;save.heroes[0].storedSecondaryWeaponId=item.instanceId;}
            if(state=="Worn"||state=="Broken") {item.durability=state=="Broken"?0:24;item.sharpness=22;item.rust=47;}
            save.equipmentInventory.Add(item);
            if(state=="ReadOnly") record.ShowReadOnly(item); else if(state=="Summon") record.ShowFromSummon(item); else record.Show(item);
            Canvas.ForceUpdateCanvases(); Capture(camera,folder+"/"+state+"-1280x720.png"); record.Hide();
        }
        File.WriteAllText(folder+"/scope.txt", "Native previous EquipmentDetailsUI, isolated fixture and canvas, 1280x720. No original inventory return, hardware touch or comparison captured in this baseline.");
        EditorApplication.Exit(0);
    }
    static void Capture(Camera camera,string path)
    {
        var rt=new RenderTexture(1280,720,24);rt.Create();camera.targetTexture=rt;
        var image=new Texture2D(1280,720,TextureFormat.RGBA32,false);
        try {Canvas.ForceUpdateCanvases();camera.Render();WorldTextureReadback.Into(rt,image);File.WriteAllBytes(path,image.EncodeToPNG());}
        finally {camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);}
    }
}
