using System;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;

public sealed partial class AudioCatalogValidator
{
    static void ValidateLayers(HashSet<string> cues,ref long decoded)
    {
        var library=Resources.Load<GameAudioLayerLibrary>(GameAudioLayerLibrary.ResourcePath);if(library==null)return;
        if(library.layers==null)throw new BuildFailedException("Null authored audio layers");
        var keys=new HashSet<string>(StringComparer.Ordinal);
        foreach(var layer in library.layers)
        {
            if(layer==null||!cues.Contains(layer.cue)||!Enum.IsDefined(typeof(GameAudioRole),layer.role)||
                !keys.Add(layer.cue+":"+(int)layer.role)||layer.clips==null||layer.clips.Length==0||layer.clips.Length>16||
                float.IsNaN(layer.gain)||float.IsInfinity(layer.gain)||layer.gain<=0||layer.gain>1)
                throw new BuildFailedException("Invalid/duplicate authored audio layer");
            foreach(var clip in layer.clips)
            {
                if(clip==null||clip.channels!=1||clip.loadType!=AudioClipLoadType.DecompressOnLoad)throw new BuildFailedException("Missing/nonresident/nonmono authored clip");
                decoded+=(long)clip.samples*clip.channels*4;
            }
        }
    }
}
