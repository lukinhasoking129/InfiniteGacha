"""Encode existing real Unity gallery frames/native mixer; no generated/interpolated motion."""
import bpy, aud, json, sys
from pathlib import Path
import numpy as np

source,destination=[Path(p).resolve() for p in sys.argv[sys.argv.index('--')+1:]]
if destination.exists(): raise RuntimeError('Never overwrite evidence')
if not (source/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS '): raise RuntimeError('Native receipt required')
frames=sorted((source/'Frames').glob('*.jpg'))
if [p.stem for p in frames]!=[f'{i:04}' for i in range(240)]: raise RuntimeError('240 actual frames required')
destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.system.memory_cache_limit=64
scene=bpy.context.scene;editor=scene.sequence_editor_create()
scene.render.use_sequencer=True
scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=1280,720,100
scene.render.fps=20;scene.frame_start,scene.frame_end=1,240
scene.view_settings.view_transform='Standard';scene.view_settings.look='None'
strip=editor.strips.new_image('Actual Unity six-family gallery',str(frames[0]),channel=1,frame_start=1)
strip.directory=str(frames[0].parent)
for path in frames[1:]: strip.elements.append(path.name)
strip.frame_final_duration=240
editor.strips.new_sound('Native Unity main output',str(source/'Unity-main-output.wav'),channel=2,frame_start=1)
for begin,end,title in [(1,36,'ESPADA'),(36,64,'MACA'),(64,92,'LANCA'),(92,120,'BESTA'),(120,148,'PISTOLA'),(148,180,'CAJADO'),(180,241,'SIMULTANEIDADE - SEIS FAMILIAS')]:
    text=editor.strips.new_effect(title,'TEXT',channel=3,frame_start=begin,frame_end=end)
    text.text,text.location,text.font_size,text.use_shadow=title,(.5,.96),23,True
text=editor.strips.new_effect('Scope','TEXT',channel=4,frame_start=1,frame_end=241)
text.text='UNITY | GALERIA CONTROLADA 1x | AUDIO REAL PROVISORIO | NAO E BATALHA COMPLETA'
text.location,text.font_size,text.use_shadow=(.5,.025),15,True
scene.render.image_settings.file_format='FFMPEG';scene.render.ffmpeg.format='MPEG4';scene.render.ffmpeg.codec='H264'
scene.render.ffmpeg.constant_rate_factor='HIGH';scene.render.ffmpeg.audio_codec='AAC';scene.render.ffmpeg.audio_bitrate=192
scene.render.ffmpeg.audio_mixrate=48000;scene.render.ffmpeg.audio_channels='STEREO'
movie=destination/'GameFeel123-seis-armas.mp4';scene.render.filepath=str(movie)
bpy.ops.render.render(animation=True)
for strip in list(editor.strips): editor.strips.remove(strip)
strip=editor.strips.new_movie('Decoded deliverable',str(movie),channel=1,frame_start=1)
if strip.frame_duration!=240 or (strip.elements[0].orig_width,strip.elements[0].orig_height)!=(1280,720): raise RuntimeError('Decoded dimensions/duration')
samples=aud.Sound(str(movie)).data()
if samples is None or not np.isfinite(samples).all() or np.max(np.abs(samples))<1e-5: raise RuntimeError('Audio absent/invalid')
scene.render.image_settings.file_format='PNG'
for frame in [20,76,104,132,160,201]:
    scene.frame_set(frame);scene.render.filepath=str(destination/f'MP4-decoded-{frame}.png');bpy.ops.render.render(write_still=True)
(destination/'media.json').write_text(json.dumps({'file':str(movie),'encoding_decode':'verified','fps':20,'frames':240,'seconds':12,'dimensions':[1280,720],
 'audio':{'rate':48000,'channels':samples.shape[1],'peak':float(np.max(np.abs(samples))),'rms':float(np.sqrt(np.mean(samples.astype(np.float64)**2)))},
 'scope':'Real Unity models/arena and native mixer. Six-family controlled gallery, NOT a live battle, human listening, approved pose/aim, precise phase, FPS or device certification. No generated/interpolated motion.'},indent=2),encoding='utf-8')
print('V119_GALLERY_DECODED '+str(movie))
