using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using Unity.Collections;
using UnityEngine;

public static partial class V119PlayModeChecks
{
    static IEnumerator Run()
    {
        var save=GameSaveService.Current;var prefs=GameAudioPreferences.Ensure(save);prefs.master=.8f;prefs.music=.35f;prefs.sfx=.8f;prefs.ui=.65f;prefs.voice=.8f;prefs.ambience=.5f;
        var quality=GameQualityProfile.Current;V105DomainChecks.Quality(GameQualityTier.Low);
        int captureRate=Time.captureFramerate;var configuration=AudioSettings.GetConfiguration();
        var host=new GameObject("V119 isolated actual arena");var canvasNode=new GameObject("V119 canvas",typeof(RectTransform),typeof(Canvas));var canvas=canvasNode.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var controller=host.AddComponent<ExpeditionController>();controller.enabled=false;var arena=host.AddComponent<ExpeditionArenaView>();arena.Initialize(controller,canvas,Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        typeof(ExpeditionController).GetField("arena",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(controller,arena);
        var fx=host.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);fx.BeginValidationSampling();
        var audio=host.AddComponent<GameAudioManager>();audio.Initialize(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath));audio.enabled=false;
        var router=host.AddComponent<GameAudioEventRouter>();router.Initialize(null);router.BindCaptureForValidation(arena);
        var observer=host.AddComponent<GameAudioWorldObserver>();observer.Initialize(null,audio);observer.enabled=false;
        var run=Gallery?GalleryFixture():Fixture();save.activeMission=run;arena.Open(run);fx.BindForValidation(arena,run,arena.AudioCamera);fx.ResetPresentation();
        var target=WorldRenderTarget.Create(1280,720,"V119 audio review");var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        var trace=new StringBuilder("frame,state_hash,audio_voices,played,dropped\n");Directory.CreateDirectory(Folder+"/Frames");
        FloatWave wave=null;bool recording=false;var hash=new StringBuilder();
        try
        {
            var recordingConfig=configuration;recordingConfig.speakerMode=AudioSpeakerMode.Stereo;
            Check(AudioSettings.Reset(recordingConfig),"Audio configuration rejected stereo capture");Time.captureFramerate=20;
            audio.PumpCaptureForValidation();audio.SetMusic(GameMusicState.Combat);
            Check(AudioRenderer.Start(),"Native audio renderer could not start");recording=true;
            wave=new FloatWave(Folder+"/Unity-main-output.wav",AudioSettings.outputSampleRate,2);
            yield return Frame();yield return Frame();
            for(int frame=0;frame<240;frame++)
            {
                audio.PumpCaptureForValidation();if(Gallery)AuthorGallery(run,frame);else AuthorFrame(run,frame);
                string logical=JsonUtility.ToJson(run);int rng=save.randomState;
                fx.TickForValidation(.05f);arena.RenderState(run,false);
                var camera=arena.AudioCamera;Vector3 focus=arena.PresentationPosition(run.heroes[1])+Vector3.up*.9f;
                camera.orthographic=true;camera.orthographicSize=Gallery?6.8f:5.6f;camera.transform.position=focus+new Vector3(4.5f,3,-7);camera.transform.LookAt(focus);
                observer.TickCaptureForValidation(run,arena);router.PumpCaptureForValidation();fx.CompleteWeaponMotionForValidation();audio.PumpCaptureForValidation();
                int samples=AudioRenderer.GetSampleCountForCaptureFrame();Check(samples>0&&samples<20000,"Native audio frame sample count invalid: "+samples);
                using(var buffer=new NativeArray<float>(samples*2,Allocator.Temp)){Check(AudioRenderer.Render(buffer),"Native audio render failed");wave.Append(buffer);}
                var previous=camera.targetTexture;try{camera.targetTexture=target;camera.aspect=1280f/720;camera.Render();WorldTextureReadback.Into(target,pixels);}finally{camera.targetTexture=previous;}
                File.WriteAllBytes(Folder+"/Frames/"+frame.ToString("D4")+".jpg",pixels.EncodeToJPG(85));if(frame==32||frame==142||frame==220)File.WriteAllBytes(Folder+"/Frame-"+frame+".png",pixels.EncodeToPNG());
                Check(logical==JsonUtility.ToJson(run)&&rng==save.randomState,"Audio/presentation mutated fixture or campaign RNG");
                string stateHash=GameSaveDiskStore.Hash(logical);hash.Append(stateHash);trace.AppendLine(frame+","+stateHash+","+audio.ActiveVoices+","+audio.PlayedCues+","+audio.DroppedCues);
                yield return Frame();
            }
            Check(wave.Peak>.00001f,"Recorded silence, not audible evidence");
            File.WriteAllText(Folder+"/scope.txt","Native AudioRenderer/main mixer+limiter, controlled typed facts and real arena/avatars; NOT a full battle, field recording, FPS or device certification. All clips remain original SYNTHETIC PLACEHOLDERS.\n240frames/20fps, stereo, rate="+AudioSettings.outputSampleRate+"; samples="+wave.Samples+"; peak="+wave.Peak+"; RMS="+wave.Rms+"; peakVoices="+audio.PeakVoices+"; played="+audio.PlayedCues+"; dropped="+audio.DroppedCues+"; stolen="+audio.StolenVoices);
            File.WriteAllText(Folder+"/trace.csv",trace.ToString());File.WriteAllText(Folder+"/logical-tape.sha256",GameSaveDiskStore.Hash(hash.ToString()));
            File.WriteAllText(Folder+"/presentation-counters.txt","authoredAudio="+audio.AuthoredLayersPlayed+"; hits="+fx.ProcessedHits+"; bursts="+fx.ImpactBursts+"; camera="+fx.CameraImpulses+"; globalStops="+fx.GlobalHitStops+"; volumeContacts="+fx.EstimatedVolumeContacts+"; cameraCulled="+fx.CulledCameraImpacts+"; bindings="+fx.WeaponBindings+"; trailSamples="+fx.WeaponTrailSamples+"; releases="+fx.ReleasedWeaponFacts+"; expired="+fx.ExpiredWeaponFacts+"; muzzle="+fx.MuzzleFlashes+"; bolts="+fx.VisibleBolts+"; rejectedAim="+fx.RejectedAimReconstructions);
        }
        finally
        {
            if(recording)AudioRenderer.Stop();wave?.Dispose();Time.captureFramerate=captureRate;AudioSettings.Reset(configuration);
            audio.StopEffects();arena.Close();target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(pixels);UnityEngine.Object.DestroyImmediate(host);UnityEngine.Object.DestroyImmediate(canvasNode);V105DomainChecks.Quality(quality);
        }
    }
    sealed class FloatWave:IDisposable
    {
        readonly BinaryWriter writer;public long Samples{get;private set;}public float Peak{get;private set;}double squares;
        public double Rms=>Samples>0?Math.Sqrt(squares/Samples):0;
        public FloatWave(string path,int rate,int channels)
        {
            if(File.Exists(path))throw new InvalidOperationException("Audio evidence exists");writer=new BinaryWriter(File.Open(path,FileMode.CreateNew));
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(0);writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)3);writer.Write((short)channels);writer.Write(rate);writer.Write(rate*channels*4);writer.Write((short)(channels*4));writer.Write((short)32);writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(0);
        }
        public void Append(NativeArray<float> values){foreach(float value in values){if(float.IsNaN(value)||float.IsInfinity(value))throw new InvalidOperationException("Non-finite main output");writer.Write(value);Peak=Mathf.Max(Peak,Mathf.Abs(value));squares+=(double)value*value;Samples++;}}
        public void Dispose(){long bytes=Samples*4;writer.Seek(4,SeekOrigin.Begin);writer.Write((int)bytes+36);writer.Seek(40,SeekOrigin.Begin);writer.Write((int)bytes);writer.Dispose();}
    }
}
