using UnityEngine;

public sealed partial class GameAudioManager
{
    const int RoleCount=10;
    GameAudioLayerLibrary.Layer[] authoredLayers;
    int[] layerLastVariants;uint[] variantBags;
    public int AuthoredLayersPlayed {get;private set;}
    void InitializeLayers()
    {
        authoredLayers=new GameAudioLayerLibrary.Layer[catalog.cues.Length*RoleCount];
        layerLastVariants=new int[authoredLayers.Length];variantBags=new uint[authoredLayers.Length];
        for(int i=0;i<layerLastVariants.Length;i++)layerLastVariants[i]=-1;
        var library=Resources.Load<GameAudioLayerLibrary>(GameAudioLayerLibrary.ResourcePath);
        if(library==null||library.layers==null)return;
        foreach(var layer in library.layers)
            if(layer!=null&&layer.clips!=null&&layer.clips.Length>0&&layer.clips.Length<=16&&lookup.TryGetValue(layer.cue,out int cue))
                authoredLayers[cue*RoleCount+(int)layer.role]=layer;
    }
    int NextClip(int key,int count)
    {
        uint bag=variantBags[key];
        if(bag==0)bag=(1u<<count)-1;
        // Shuffle bag across six variants, no repeat even across bag boundaries.
        uint candidates=bag;
        if(count>1&&layerLastVariants[key]>=0)candidates&=~(1u<<layerLastVariants[key]);
        if(candidates==0){bag=(1u<<count)-1;candidates=bag&~(1u<<layerLastVariants[key]);}
        int available=0;for(int i=0;i<count;i++)if((candidates&(1u<<i))!=0)available++;
        int pick=Mathf.Min(available-1,(int)(NextVariation()*available)),selected=0;
        for(int i=0;i<count;i++)if((candidates&(1u<<i))!=0&&pick--==0){selected=i;break;}
        variantBags[key]=bag&~(1u<<selected);layerLastVariants[key]=selected;return selected;
    }
}
