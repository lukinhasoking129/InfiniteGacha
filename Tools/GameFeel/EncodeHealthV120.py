"""Actual Unity HUD frames only. Silent A/B at native capture speed; no interpolation."""
import bpy, json, sys
from pathlib import Path

before, after, destination = [Path(p).resolve() for p in sys.argv[sys.argv.index('--')+1:]]
if destination.exists():
    raise RuntimeError('Never overwrite evidence')
for folder in [before, after]:
    if not (folder/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS '):
        raise RuntimeError('Complete native runner receipt required')
    if [p.stem for p in sorted((folder/'Frames').glob('*.jpg'))] != [f'{i:04}' for i in range(160)]:
        raise RuntimeError('160 original Unity frames required')
if (before/'logical-tape.sha256').read_text() != (after/'logical-tape.sha256').read_text():
    raise RuntimeError('HP/target event tapes differ')
destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.system.memory_cache_limit=64
scene=bpy.context.scene
editor=scene.sequence_editor_create()
scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=1280,800,100
scene.render.fps=20
scene.view_settings.view_transform='Standard'
scene.view_settings.look='None'
scene.view_settings.exposure=0
scene.view_settings.gamma=1
for folder,start,label in [(before,1,'ANTES | '+before.parents[1].name),(after,161,'DEPOIS | GAME-FEEL04 '+after.parents[1].name)]:
    images=sorted((folder/'Frames').glob('*.jpg'))
    strip=editor.strips.new_image(label,str(images[0]),channel=1,frame_start=start)
    for image in images[1:]: strip.elements.append(image.name)
    strip.frame_final_duration=160
    strip.transform.offset_y=-20
    for text,y,size,channel in [(label,.965,23,3),('UNITY | FATOS CONTROLADOS IDENTICOS | 20fps / 1x | SEM AUDIO',.0125,13,4)]:
        title=editor.strips.new_effect(text,'TEXT',channel=channel,frame_start=start,frame_end=start+160)
        title.text,title.location,title.font_size,title.use_shadow=text,(.5,y),size,True
scene.frame_start,scene.frame_end=1,320
scene.render.image_settings.file_format='FFMPEG'
scene.render.ffmpeg.format='MPEG4'
scene.render.ffmpeg.codec='H264'
scene.render.ffmpeg.constant_rate_factor='HIGH'
movie=destination/'GameFeel04-vida-antes-depois.mp4'
scene.render.filepath=str(movie)
bpy.ops.render.render(animation=True)
for strip in list(editor.strips): editor.strips.remove(strip)
decoded=editor.strips.new_movie('Delivered video',str(movie),channel=1,frame_start=1)
if decoded.frame_duration!=320 or (decoded.elements[0].orig_width,decoded.elements[0].orig_height)!=(1280,800):
    raise RuntimeError('Wrong decoded dimensions/duration')
scene.render.image_settings.file_format='PNG'
for frame in [24,76,184,236]:
    scene.frame_set(frame)
    scene.render.filepath=str(destination/f'MP4-decoded-{frame}.png')
    bpy.ops.render.render(write_still=True)
(destination/'media.json').write_text(json.dumps({'file':str(movie),'frames':320,'fps':20,'seconds':16,'dimensions':[1280,800],'unity_frame_dimensions':[1280,720],
    'audio':'none','before':str(before),'after':str(after),'logical_tapes':'equal',
    'scope':'Actual Unity arena/HUD/overlay, controlled facts. Native 1280x720 image in a1280x800 canvas; labels in added black margins, never over HP. Not live battle/FPS/perceptual/device certification. No AI or interpolated motion.'},indent=2),encoding='utf-8')
print('V120_MEDIA_DECODED '+str(movie))
