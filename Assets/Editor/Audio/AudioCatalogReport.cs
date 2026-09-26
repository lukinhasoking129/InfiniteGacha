using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class AudioCatalogReport
{
    public static void Generate(GameAudioCatalog catalog)
    {
        var csv = new StringBuilder("id,group,priority,clips,cooldown,spatial,optional_voice,compression,load_type,decoded_estimate_bytes\n");
        long decoded = 0;
        foreach (var cue in catalog.cues)
        {
            string compression = "none", load = "optional"; long bytes = 0;
            foreach (var clip in cue.clips)
            {
                var settings = ((AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip))).defaultSampleSettings;
                compression = settings.compressionFormat.ToString(); load = settings.loadType.ToString();
                if (settings.loadType == AudioClipLoadType.DecompressOnLoad) bytes += (long)clip.samples * clip.channels * 4;
            }
            decoded += bytes;
            csv.Append(cue.id).Append(',').Append(cue.group).Append(',').Append(cue.priority).Append(',').Append(cue.clips.Length).Append(',')
                .Append(cue.cooldown.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(cue.spatial).Append(',')
                .Append(cue.optionalVoice).Append(',').Append(compression).Append(',').Append(load).Append(',').Append(bytes).Append('\n');
        }
        for (int i = 0; i < catalog.music.Length; i++) csv.Append("music.").Append((GameMusicState)i).Append(",Music,0,1,0,False,False,Vorbis,Streaming,0\n");
        Directory.CreateDirectory("Docs/Audio"); Directory.CreateDirectory("Docs/0.52.0");
        File.WriteAllText("Docs/Audio/CUES.csv", csv.ToString());
        File.WriteAllText("Docs/0.52.0/audio-content-budget.txt", "Decoded short clips estimate: " + decoded + " bytes\nConfigured limit: " + catalog.maxDecodedClipBytes + " bytes\nStreaming native buffers and device audio memory: measured separately; mobile not certified\n");
    }
}
