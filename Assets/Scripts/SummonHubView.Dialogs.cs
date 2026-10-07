using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonHubView
{
    bool historyAll;
    RectTransform Dialog(string name,string heading)
    {
        CloseModal();var holder=RosterUiElements.Rect(name,transform);RosterUiElements.Stretch(holder);modal=holder.gameObject;
        ui.Plate(holder,new Color(.006f,.012f,.022f,.97f));
        var panel=ui.Stack("SummonDialogPanel",holder,false,22);Anchor(panel,.14f,.06f,.86f,.94f);ui.Plate(panel);
        var header=ui.Stack("SummonDialogHeader",panel,true);ui.RowSize(header);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var title=ui.Text("SummonDialogTitle",header,heading,ui.FontSize+4,true);RosterUiElements.Size(title.transform,-1,0,1);
        ui.Button("CloseSummonDialog",header,T("close"),CloseModal,180);
        ui.Scroll("SummonDialogScroll",panel,out var content);UiPopupLayer.Show(modal);return content;
    }
    void Paragraph(Transform content,string value,int height=90,bool bold=false)
    {ui.Text("SummonInformation",content,value,ui.FontSize,bold).gameObject.AddComponent<SummonTextLayout>();}
    public void OpenRates()
    {
        var rows=Dialog("SummonRatesDialog",T("rates"));var save=GameSaveService.Current;
        Paragraph(rows,prefs.equipment?T("arsenal"):AltarName(Tier),55,true);
        bool guaranteed=prefs.equipment?save.equipmentPullsSinceEpic+1>=EquipmentGachaRules.HighRankPity:SummonTransparencyRules.NextIsGuaranteed(owner.gacha,Tier);
        Paragraph(rows,T("baseRates"),50,true);RatesRows(rows,false);
        if(guaranteed){Paragraph(rows,T("guaranteedNext"),65,true);RatesRows(rows,true);}
        Paragraph(rows,GuaranteeExplanation(),100);
        if(!prefs.equipment)
        {
            Paragraph(rows,GameText.Get("summon.archive.magic",GameText.Arg("chance",ProceduralHeroGenerator.MagicChancePerTenThousand(Tier)/100f)),65);
            var banner=SummonBannerRules.Current(save);
            Paragraph(rows,T("featured",GameText.Arg("name",banner.name),GameText.Arg("stars",banner.stars),GameText.Arg("chance",banner.percentWithinRarity)),120);
            Paragraph(rows,GameText.Get("world.banner.eligibility"),120);
        }
        else Paragraph(rows,T("equipmentGuarantee"),110);
    }
    void RatesRows(Transform content,bool guaranteed)
    {
        int[] counts=prefs.equipment?SummonSelectionProjection.EquipmentRates(guaranteed):SummonTransparencyRules.RarityCounts(Tier,SummonTransparencyRules.PortalLevel(GameSaveService.Current),guaranteed);
        for(int i=0;i<counts.Length;i++)if(counts[i]>0)
        {
            string rank=prefs.equipment?((EquipmentRank)i).ToString():(i+1)+"★";
            Paragraph(content,rank+"    "+(counts[i]/(prefs.equipment?1000f:100f)).ToString("0.000",CultureInfo.InvariantCulture)+"%",50);
        }
    }
    string GuaranteeExplanation()
    {
        if(!prefs.equipment&&Tier==SummonTier.Standard)return T("commonGuarantee");
        return T(prefs.equipment?"itemPity":"heroPity",GameText.Arg("current",prefs.equipment?GameSaveService.Current.equipmentPullsSinceEpic:owner.gacha.AdvancedPullsSinceLastLegendary),GameText.Arg("target",prefs.equipment?EquipmentGachaRules.HighRankPity:owner.gacha.advancedPityThreshold));
    }
    public void OpenAltarDetails()
    {
        var rows=Dialog("SummonAltarDetailsDialog",prefs.equipment?T("arsenal"):AltarName(Tier));
        Paragraph(rows,T(prefs.equipment?"equipmentDescription":"description."+prefs.altar));
        Paragraph(rows,range.text,55,true);Paragraph(rows,GuaranteeExplanation());
        if(prefs.equipment)Paragraph(rows,T("equipmentGuarantee"));
        else Paragraph(rows,T("capacity",GameText.Arg("count",NexusHousingRules.LivingCount(GameSaveService.Current)),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(GameSaveService.Current))));
        Paragraph(rows,P(prefs.equipment?"equipmentArt":"heroArt"));
        ui.Button("AltarDetailsProbabilities",rows,T("rates"),OpenRates);
    }
    public void OpenHistory(){ShowHistory(false);}
    void ShowHistory(bool all)
    {
        historyAll=all;
        var rows=Dialog("SummonHistoryDialog",T("history"));
        if(prefs.equipment){Paragraph(rows,T("equipmentHistoryGap"),150);ui.Button("GoToSummonedEquipment",rows,T("inventory"),()=>{CloseModal();owner.NavigationUI.Show(NexusPage.Equipment);});return;}
        ui.Button("SummonHistoryScope",rows,T(all?"historyAll":"historyAltar"),()=>ShowHistory(!all));
        Paragraph(rows,T("historyRetention",GameText.Arg("count",SummonJournalRules.HistoryLimit)),75);
        var entries=GameSaveService.Current.summonHistory;int found=0;
        for(int i=entries.Count-1;i>=0;i--)
        {
            var entry=entries[i];if(entry==null||!all&&entry.tier!=Tier)continue;found++;
            Paragraph(rows,"#"+entry.sequence+"   "+entry.name+"   "+entry.stars+"★\n"+GameText.LocalizeLiteral(entry.className)+" · "+AltarName(entry.tier),90);
        }
        if(found==0)Paragraph(rows,GameText.Get("summon.archive.empty"));
    }
    public void OpenPresentation()
    {
        var rows=Dialog("SummonPresentationDialog",T("presentation"));
        Toggle(rows,"QuickSummon",T("quick"),prefs.quick,value=>prefs.quick=value);
        Toggle(rows,"SkipSummon",T("skip"),prefs.skip,value=>prefs.skip=value);
        Toggle(rows,"ListSummonResults",T("list"),prefs.list,value=>prefs.list=value);
        Toggle(rows,"OrderSummonResults",T("rarityOrder"),prefs.rarityOrder,value=>prefs.rarityOrder=value);
        Toggle(rows,"HideSummonInformation",T("hideSecondary"),prefs.hideSecondary,value=>prefs.hideSecondary=value);
        var sizes=ui.Stack("SummonSizes",rows,true);ui.RowSize(sizes);
        for(int i=0;i<3;i++){int size=i;ui.Button("SummonSize_"+i,sizes,T("size."+i)+(prefs.size==i?" ✓":""),()=>{prefs.size=size;Persist();OpenPresentation();});}
        Paragraph(rows,T("accessibility"),110);
        ui.Button("RestoreSummonPresentation",rows,T("restore"),()=>{prefs.Restore();Persist();owner.SetAltarMode(false);Refresh();OpenPresentation();});
    }
    void Toggle(Transform rows,string name,string caption,bool value,Action<bool> apply)
    {ui.Button(name,rows,caption+" · "+T(value?"on":"off"),()=>{apply(!value);Persist();Refresh();OpenPresentation();});}
    void CloseModal(){if(modal!=null){modal.SetActive(false);Destroy(modal);modal=null;}}
}
