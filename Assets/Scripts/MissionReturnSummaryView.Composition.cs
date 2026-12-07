using UnityEngine;
using UnityEngine.UI;

public sealed partial class MissionReturnSummaryView
{
    RectTransform rewardGrid;
    void BuildRewardGrid()
    {
        rewardGrid=SummonUiElements.Rect("CreditedRewardGrid",rows,Vector2.zero,Vector2.one);
        var grid=rewardGrid.gameObject.AddComponent<TowerCardGridLayout>();grid.minimumWidth=300;
    }
    void BuildChangedHero(MissionHeroChange hero)
    {
        BuildCompactHeroChange(hero);
    }
}
