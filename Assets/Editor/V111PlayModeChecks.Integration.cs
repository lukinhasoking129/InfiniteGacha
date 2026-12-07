using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static partial class V111PlayModeChecks
{
    static IEnumerator RunIntegration()
    {
        Directory.CreateDirectory(Folder);var owner=UnityEngine.Object.FindObjectOfType<GachaUI>();
        yield return null;owner.StartupUI.DismissForAutomatedTest();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.gameObject.SetActive(false);
        var save=GameSaveService.Current;var fixture=V111DomainChecks.Fixture();
        save.tutorialCompleted=true;save.ftue=null;save.story=null;save.activeMission=null;save.testMode=false;
        save.heroes.Clear();save.heroes.AddRange(fixture.heroes);save.partyPresets=fixture.partyPresets;save.activePartyIndex=0;save.partyHeroIds=save.partyPresets[0].heroIds;
        save.equipmentInventory=fixture.equipmentInventory;save.nexusBuildings=fixture.nexusBuildings;save.rankedMaterials=fixture.rankedMaterials;save.gold=fixture.gold;save.nexusMaterials=fixture.nexusMaterials;
        owner.Party.Initialize(owner.inventory);owner.inventory.NotifyProgressChanged();
        var nav=owner.NavigationUI;nav.Show(NexusPage.Equipment);yield return null;yield return null;
        var collection=nav.ItemCollection;collection.RefreshData();collection.SelectId("weapon:gear111");
        var item=save.equipmentInventory.Last();var row=collection.Results.First(r=>ReferenceEquals(r.source,item));collection.Select(row);yield return null;
        string preferences=JsonUtility.ToJson(collection.Preferences);float scroll=collection.CollectionScroll.content.anchoredPosition.y;int rng=save.randomState;
        var open=collection.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name=="ItemFullDetails");
        Check(open!=null,"Inventory full record entry absent");Click(open);yield return null;
        var record=UnityEngine.Object.FindObjectsOfType<EquipmentDetailsUI>().First(r=>r.Visible);
        var view=record.DetailsView;var canvas=owner.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        Capture(canvas,view,"Origin-Inventory",1920,1080);record.Hide();yield return null;
        Check(collection.Selected.id==row.id&&JsonUtility.ToJson(collection.Preferences)==preferences&&Mathf.Abs(collection.CollectionScroll.content.anchoredPosition.y-scroll)<1,"Inventory context lost");
        nav.OpenHeroEquipmentDetails(save.heroes[2],EquipmentSlot.MainHand);yield return null;yield return null;
        var candidate=GameObject.Find("SelectEquipment_gear111");Check(candidate!=null,"Candidate not in real picker");
        var details=candidate.GetComponentsInChildren<Button>().First(b=>b.name=="EquipmentPickerDetails");Click(details,0);yield return null;
        record=UnityEngine.Object.FindObjectsOfType<EquipmentDetailsUI>().First(r=>r.Visible);view=record.DetailsView;
        Capture(canvas,view,"Origin-Selection",1920,1080);record.Hide();yield return null;
        Check(GameObject.Find("EquipmentSelection")!=null,"Closing record closed picker");Click(GameObject.Find("EquipmentSelection").GetComponentsInChildren<Button>().First(b=>b.name=="Close"));yield return null;
        record.Show(item,new EquipmentDetailsContext{origin="integration",heroId=save.heroes[2].instanceId});view=record.DetailsView;
        view.ShowComparison(save.heroes[2],EquipmentSlot.MainHand);yield return null;
        Check(EquipmentChangePreview.TryCreate(save,save.heroes[2].instanceId,item.instanceId,EquipmentSlot.MainHand,out var expected,out _),"Live preview unavailable");
        ClickVisible(Button(view,"EquipmentConfirmEquip"));yield return null;
        Check(save.heroes[2].equippedMainHandId==item.instanceId&&expected.after.Equals(EquipmentChangePreview.Attributes.Read(save.heroes[2])),"Controller commit differs from preview");
        Check(save.randomState==rng,"Consult/equip consumed RNG");record.Hide();yield return null;
        var ceremony=owner.gameObject.AddComponent<EquipmentSummonCeremony>();ceremony.ManualClock=true;ceremony.Initialize(canvas,record);ceremony.Begin(new[]{item});ceremony.SkipAll();yield return null;
        Click(GameObject.Find("EquipmentCard_"+item.instanceId).GetComponentsInChildren<Button>().First(b=>b.name=="ItemDetails"));yield return null;
        Check(record.Visible&&ceremony.Busy&&ceremony.Summary,"Summon detail lost result");Capture(canvas,record.DetailsView,"Origin-Summon",1920,1080);record.Hide();yield return null;
        Check(ceremony.Busy&&ceremony.Summary,"Return lost summon summary");ceremony.Close();
        File.WriteAllText(Folder+"/integration-scope.txt","Actual GachaDemo: inventory selection/preferences/scroll return, preparation picker details/return, official ExpeditionController equip vs preview, summon result return. Pointer callbacks include one raycast-checked confirm. Not physical hardware input, memorial recovery or all hero-sheet return paths.");
    }
    static void ClickVisible(Button button)
    {
        Check(button!=null&&button.interactable,"Confirm unavailable");Canvas.ForceUpdateCanvases();var scroll=button.GetComponentInParent<ScrollRect>();
        if(scroll!=null){var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,button.transform);float shift=Mathf.Max(0,scroll.viewport.rect.yMin-bounds.min.y+6);scroll.content.anchoredPosition+=new Vector2(0,shift);scroll.velocity=Vector2.zero;Canvas.ForceUpdateCanvases();}
        var canvas=button.GetComponentInParent<Canvas>().rootCanvas;var data=new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left};
        data.position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
        Check(hits.Count>0&&ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==button.gameObject,"Confirm occluded");ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
}
