using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// Scenario projection with explicit assumptions; it does NOT change rewards or fabricate achievements.
public static class SummonEconomyProjection
{
    public static void Generate()
    {
        var text=new StringBuilder("# Gemas e pulls por hora\n\nGerado das regras v"+GachaUI.UiVersion+". Sem moeda paga real.\n\n");
        text.AppendLine("Hipótese: 10 vitórias por hora (6 min com preparação por andar), sem derrotas ou gastos em instalações/pesquisa. Não é medição de jogadores. Recompensas de combate/eventos opcionais não incluídas. Replays mantêm recompensa; logo farm repetido pode superar esta progressão linear.\n");
        text.AppendLine("As faixas modelam vitórias regulares pós-tutorial, não a primeira sessão FTUE: entregas guiadas, recompensas zero de tutorial/replay e tempo de desbloqueio não foram simulados. Andares especiais na projeção são os de dez em dez (mundo normal); mundos de alta dificuldade com especiais a cada cinco podem pagar diferente.\n");
        text.AppendLine("| Faixa | Torre | Exploração única | Missão diária | Dungeon diária | Total gemas | Avançado/h | Premium/h | Ouro Torre | Comum/h |\n|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
        for(int start=1;start<=91;start+=10)
        {
            int tower=0,gold=0;
            for(int floor=start;floor<start+10;floor++)
            {
                var save=new GameSaveData { highestTowerFloor=floor-1,
                    activeMission=new MissionRun{floor=floor,isSpecialMission=floor%10==0} };
                tower+=CampaignRules.GemReward(save);gold+=CampaignRules.GoldReward(save);
            }
            int milestone=start+9,explore=ExplorationDungeonRules.GemReward(milestone),daily=8+milestone/10,dungeon=4;
            int total=tower+explore+daily+dungeon;
            text.AppendLine("| "+start+"–"+milestone+" | "+tower+" | "+explore+" | "+daily+" | "+dungeon+" | "+total+
                " | "+(total/(float)GachaUI.AdvancedCost).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+
                " | "+(total/(float)GachaUI.PremiumCost).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+
                " | "+gold+" | "+(gold/(float)GachaUI.StandardCost).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" |");
        }
        text.AppendLine("\nCustos existentes: Comum "+GachaUI.StandardCost+" ouro; Avançado "+GachaUI.AdvancedCost+" gemas; Premium "+GachaUI.PremiumCost+" gemas. Garantia compartilhada Avançado/Premium: 300. Não houve ajuste de preços ou taxas.\n");
        text.AppendLine("Conquistas: não existe pagamento de gemas implementado para este sistema; contribuição real considerada 0. Ganho por novos marcos únicos de conquista permanece pendente, não foi criado para inflar a projeção.\n");
        text.AppendLine("Diárias: a tabela inclui UMA primeira conclusão de dungeon (4 gemas) e UM contrato por sessão ilustrativa. Contratos só uma vez por dia de campanha; dungeon repetida paga 1 por vitória. Não extrapolar estas fontes como ilimitadas por hora. Exploração é única por marco.\n");
        text.AppendLine("Gemas continuam escassas em progressão normal; farm de andares altos/repetições e custos de construção/pesquisa exigem estudo de sessões reais. Modos de teste com recursos infinitos são excluídos.\n\nReprodução: Tools/SimulateSummonEconomy.ps1 ou menu Infinite Gacha/P23/Project gem economy.\n");
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Economy"));Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder,"GEMAS.md"),text.ToString());
    }
    [MenuItem("Infinite Gacha/P23/Project gem economy")]
    static void Menu()=>Generate();
    public static void RunBatch(){Generate();EditorApplication.Exit(0);}
}
