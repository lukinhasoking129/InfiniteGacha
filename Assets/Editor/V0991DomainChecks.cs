using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Non-combat presentation regression. Does not certify rendering or performance.
public static class V0991DomainChecks
{
    static int checks;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        GameObject root=null;
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            GameText.Initialize(null);var save=V069DomainChecks.Fixture();save.highestTowerFloor=9;
            save.towerPresentation=new TowerPresentationPreferences{cards=false,showDossier=true,detailedResult=true};
            string previous=JsonUtility.ToJson(save);var restored=JsonUtility.FromJson<GameSaveData>(previous);
            var settings=TowerPresentationPreferences.Read(restored);Check(!settings.cards&&settings.showDossier&&settings.detailedResult,"0.99.0 preferences reset");
            settings.cards=true;Check(previous==JsonUtility.ToJson(restored),"Preference consultation aliases save");
            root=new GameObject("IsolatedTowerCards",typeof(RectTransform),typeof(Canvas));var canvas=root.GetComponent<Canvas>();
            var theme=new RosterUiElements(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"),canvas);
            var cardRoot=RosterUiElements.Rect("FloorCell",root.transform);var card=cardRoot.gameObject.AddComponent<TowerFloorCardView>();int selected=0;card.Initialize(theme,id=>selected=id);
            card.Bind(restored,10,true,false);cardRoot.GetComponent<Button>().onClick.Invoke();Check(selected==10,"Card bound to wrong floor");
            card.Bind(restored,100,false,true);cardRoot.GetComponent<Button>().onClick.Invoke();Check(selected==100,"Recycled card uses stale floor");
            Check(cardRoot.GetComponentsInChildren<Text>(true).Length==4,"Floor selection grows text hierarchy");
            var identityRoot=RosterUiElements.Rect("Participant",root.transform);var identity=identityRoot.gameObject.AddComponent<TowerHeroSummaryRow>();identity.Initialize(theme);
            identity.Bind(restored.heroes[0],restored.heroes[0].displayName,"metadata");identity.Bind(null,"Historical hero","deceased",GameText.Get("missionReturn.died"),false);
            Check(!identityRoot.GetComponentInChildren<Button>().interactable,"Historical/dead hero can execute live inspection");
            foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer "+graphic.name);
            Check(root.GetComponentsInChildren<Camera>(true).Length==0&&root.GetComponentsInChildren<RawImage>(true)[0].texture==null,"Card opens live preview/camera");
            Check(previous==JsonUtility.ToJson(restored),"Binding UI mutates heroes, campaign or replay");
            var floors=new List<int>();for(int range=0;range<10;range++){TowerPresentationProjection.FillFloors(floors,restored,range,0,false);Check(floors.Count==10,"Range missing floors");}
            Check(GameSaveData.LatestVersion==46,"Presentation changed save envelope");
            Directory.CreateDirectory("Docs/0.99.1");File.WriteAllText("Docs/0.99.1/polish-domain-result.txt","PASS "+checks+"\nOld UI preferences, reused floor bindings, read-only identity, no live preview and graphics components. Not layout/GPU/golden certification.\n");EditorApplication.Exit(0);
        }
        catch(Exception e){Directory.CreateDirectory("Docs/0.99.1");File.WriteAllText("Docs/0.99.1/polish-domain-result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
    }
}
