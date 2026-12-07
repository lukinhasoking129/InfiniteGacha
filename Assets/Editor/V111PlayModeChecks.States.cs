using System.Collections;
using UnityEngine;

public static partial class V111PlayModeChecks
{
    static IEnumerator CaptureStates(EquipmentDetailsUI record,Canvas canvas,GameSaveData save,EquipmentInstance original)
    {
        foreach(string state in new[]{"Common","Improved","Effect","Armor","Equipped","OffHand","Stored","Bonded","Worn","Broken","Summon","NoSpecificModel"})
        {
            var item=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(original));item.instanceId="state111-"+state;
            item.enhancementLevel=state=="Improved"?5:0;item.specialEffectId=state=="Effect"?"lightning":null;item.specialEffectName=state=="Effect"?"Eco do Trovão":null;
            var bearer=save.heroes[0];
            if(state=="Armor"){item.kind=EquipmentKind.Armor;item.armor=HeroArmor.Leather;item.displayName="Armadura de couro";}
            if(state=="Bonded")item.personalHeroId=bearer.instanceId;
            if(state=="Equipped")bearer.equippedMainHandId=item.instanceId;
            if(state=="OffHand"){item.weapon=HeroWeapon.Dagger;bearer.equippedOffHandId=item.instanceId;}
            if(state=="Stored"){item.weapon=HeroWeapon.Dagger;bearer.storedSecondaryWeaponId=item.instanceId;}
            if(state=="NoSpecificModel"){item.weapon=HeroWeapon.Grimoire;item.displayName="Grimório de estudo";}
            if(state=="Worn"||state=="Broken"){item.durability=state=="Broken"?0:24;item.sharpness=22;item.rust=47;}
            save.equipmentInventory.Add(item);string before=JsonUtility.ToJson(save);
            if(state=="Summon")record.ShowFromSummon(item);else record.Show(item);
            record.DetailsView.SelectSection(EquipmentDetailsSection.Overview);yield return null;
            Capture(canvas,record.DetailsView,"State-"+state,1280,720);
            if(state=="Bonded")Check(Button(record.DetailsView,"EquipmentBearerDetails")==null,"Personal bond mislabeled as current bearer");
            Check(JsonUtility.ToJson(save)==before,"Consulting state mutated save: "+state);record.Hide();yield return null;
        }
    }
}
