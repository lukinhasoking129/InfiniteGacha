using System;
using System.IO;
using UnityEngine;

/// Preserve historical evidence memory-mapped by the Windows desktop viewer.
public static class EditorEvidenceWriter
{
    public static void WriteText(string path,string text)
    {
        try { File.WriteAllText(path,text); }
        catch(IOException error) when(GameSaveService.IsValidationSession && error.Message.Contains("1224")) {
            string folder="Docs/"+GachaUI.UiVersion; Directory.CreateDirectory(folder);
            string fallback=Path.Combine(folder,Path.GetFileNameWithoutExtension(path)+"-"+Guid.NewGuid().ToString("N")+Path.GetExtension(path));
            File.WriteAllText(fallback,text);
            Debug.Log("[Evidence] Locked historical artifact preserved; results written to "+fallback);
        }
    }
}
