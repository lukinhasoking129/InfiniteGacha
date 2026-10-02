using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// Compatibility entry point: use the P21 model; never overwrite the authored economy report.
public static class SummonEconomyProjection
{
    public static void Generate()
    {
        string folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Docs/Economy/Projection-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")));
        Directory.CreateDirectory(folder);
        var checks=new SimulationAssertions();GemIncomeSimulation.Run(folder,checks);
        File.WriteAllText(Path.Combine(folder,"README.md"),"# Projeção de gemas\n\nModelo P21: 28 dias, 40 minutos hipotéticos/dia; não é medição humana.\n"+
            "Premissas e decisão: Docs/Economy/GEMAS.md. CSVs desta pasta não sobrescrevem esse documento.\nVerificações: "+checks.Count+".\n");
        Debug.Log("GEM_PROJECTION "+folder);
    }
    [MenuItem("Infinite Gacha/P23/Project gem economy")]
    static void Menu()=>Generate();
    public static void RunBatch(){try{Generate();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
}
