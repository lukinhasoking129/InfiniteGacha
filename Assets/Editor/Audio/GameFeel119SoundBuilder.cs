using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// Original procedural sound design, not recorded foley or licensed reference audio.
public static partial class GameFeel119SoundBuilder
{
    const string Root="Assets/Audio/GameFeel119";
    const string Library="Assets/Resources/Audio/GameFeel119Layers.asset";
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            if(File.Exists(Library)||Directory.Exists(Root))throw new InvalidOperationException("New destination required; never overwrite authored assets");
            var catalog=Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath);
            long existing=catalog.cues.SelectMany(c=>c.clips).Where(c=>c!=null&&c.loadType==AudioClipLoadType.DecompressOnLoad).Sum(c=>(long)c.samples*c.channels*4);
            var layers=new List<GameAudioLayerLibrary.Layer>();var recipe=new List<Tuple<string,GameAudioRole>>();
            foreach(string family in new[]{"sword","dagger","axe","polearm","bow","crossbow","impact","staff","firearm","shield","thrown","unarmed"})
            {
                recipe.Add(Tuple.Create("weapon."+family,GameAudioRole.Contact));recipe.Add(Tuple.Create("weapon."+family,GameAudioRole.Critical));
                if(new[]{"sword","dagger","polearm","impact","crossbow","firearm","staff"}.Contains(family))recipe.Add(Tuple.Create("weapon."+family,GameAudioRole.Movement));
            }
            foreach(string material in new[]{"metal","cloth","leather"})recipe.Add(Tuple.Create("impact."+material,GameAudioRole.Resonance));
            foreach(string family in new[]{"crossbow","firearm"})recipe.Add(Tuple.Create("weapon."+family,GameAudioRole.Discharge));
            long authored=0;var report=new StringBuilder("cue,role,variant,path,samples,rate,peak,rms,provenance\n");
            // Calculate budget before writing any asset.
            foreach(var r in recipe)authored+=(long)(Seconds(r.Item1,r.Item2)*Rate)*4*6;
            if(existing+authored>catalog.maxDecodedClipBytes)throw new InvalidOperationException("Combined decoded budget exceeded: "+(existing+authored));
            Directory.CreateDirectory(Root);
            foreach(var r in recipe)
            {
                var layer=new GameAudioLayerLibrary.Layer{cue=r.Item1,role=r.Item2,clips=new AudioClip[6],gain=r.Item2==GameAudioRole.Discharge?.65f:1};
                for(int v=0;v<6;v++)
                {
                    string path=Root+"/"+r.Item1+"-"+r.Item2+"-"+v+".wav";
                    var samples=Synthesize(r.Item1,r.Item2,v);WriteWave(path,samples);
                    AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                    var importer=(AudioImporter)AssetImporter.GetAtPath(path);var settings=importer.defaultSampleSettings;
                    settings.loadType=AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.PCM;
                    settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;settings.preloadAudioData=true;importer.defaultSampleSettings=settings;
                    importer.forceToMono=true;importer.SaveAndReimport();
                    layer.clips[v]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    report.AppendLine(r.Item1+","+r.Item2+","+v+","+path+","+samples.Length+","+Rate+","+samples.Max(x=>Mathf.Abs(x)).ToString("R",System.Globalization.CultureInfo.InvariantCulture)+","+Math.Sqrt(samples.Average(x=>(double)x*x)).ToString("R",System.Globalization.CultureInfo.InvariantCulture)+",original-local-synthesis-PROVISIONAL");
                }
                layers.Add(layer);
            }
            var library=ScriptableObject.CreateInstance<GameAudioLayerLibrary>();library.layers=layers.ToArray();AssetDatabase.CreateAsset(library,Library);AssetDatabase.SaveAssets();
            string folder="Docs/0.119.0/SoundDesign/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            File.WriteAllText(folder+"/sources.csv",report.ToString());File.WriteAllText(folder+"/result.txt","PASS generated "+layers.Count+" layers/"+layers.Count*6+" mono PCM variants. Existing decoded="+existing+"; authored="+authored+"; combined="+(existing+authored)+" / "+catalog.maxDecodedClipBytes+"B. Technical asset generation, NOT human listening/foley approval.");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void WriteWave(string path,float[] samples)
    {
        using(var writer=new BinaryWriter(File.Open(path,FileMode.CreateNew)))
        {
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+samples.Length*2);writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(Rate);writer.Write(Rate*2);writer.Write((short)2);writer.Write((short)16);writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(samples.Length*2);
            foreach(float sample in samples)writer.Write((short)Mathf.RoundToInt(Mathf.Clamp(sample,-1,1)*32767));
        }
    }
}
