"""Preserve a visibly labelled incomplete Unity capture, never a validation PASS."""
import bpy, json, sys
from pathlib import Path

before, after, host_result, destination = [Path(p).resolve() for p in sys.argv[sys.argv.index('--')+1:]]
if destination.exists():
    raise RuntimeError('Never overwrite evidence')
cut = json.loads(host_result.read_text(encoding='utf-8-sig'))
if cut['ExitCode'] != 125 or 'committed-memory' not in cut['StopReason']:
    raise RuntimeError('Expected explicitly incomplete memory-cut capture')
if (after/'result.txt').exists():
    raise RuntimeError('This narrow encoder expects a cut before the result receipt')
if not (before/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS '):
    raise RuntimeError('Retained previous path baseline receipt required')
candidate = sorted((after/'Frames').glob('*.jpg'))
if [p.stem for p in candidate] != [f'{i:04}' for i in range(144)]:
    raise RuntimeError('Four complete controlled actions required, no invented frames')
original = [before/'Frames'/p.name for p in candidate]
if not all(p.is_file() for p in original):
    raise RuntimeError('Matching prior-path frames missing')
destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
editor=scene.sequence_editor_create()
scene.render.use_sequencer=True
scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=1280,720,100
scene.render.fps=20
scene.view_settings.view_transform='Standard'
scene.view_settings.look='None'
names=['ESPADA LONGA','MACA','LANCA','BESTA']
for frames,label,start in [(original,'ANTES - CAMINHO ANTERIOR',1),(candidate,'CANDIDATO PARCIAL - NAO E ACEITE',145)]:
    strip=editor.strips.new_image(label,str(frames[0]),channel=1,frame_start=start)
    strip.directory=str(frames[0].parent)
    for path in frames[1:]:
        strip.elements.append(path.name)
    strip.frame_final_duration=144
    for channel,title,y,size in [(2,label,.965,23),(3,'REGISTRO ANTERIOR AO RETESTE FINAL | UNITY | 1x | SEM AUDIO',.025,16),
                                  (4,'CAPTURA INTERROMPIDA: 4/6 ARMAS | ENQUADRAMENTO LIMITADO',.925,16)]:
        caption=editor.strips.new_effect(title,'TEXT',channel=channel,frame_start=start,frame_end=start+144)
        caption.text,caption.location,caption.font_size,caption.use_shadow=title,(.5,y),size,True
    for index,name in enumerate(names):
        caption=editor.strips.new_effect(name,'TEXT',channel=5,frame_start=start+index*36,frame_end=start+(index+1)*36)
        caption.text,caption.location,caption.font_size,caption.use_shadow=name,(.5,.88),20,True
scene.frame_start,scene.frame_end=1,288
scene.render.image_settings.file_format='FFMPEG'
scene.render.ffmpeg.format,scene.render.ffmpeg.codec='MPEG4','H264'
scene.render.ffmpeg.constant_rate_factor='HIGH'
movie=destination/'Armas-registro-parcial-antes-depois.mp4'
scene.render.filepath=str(movie)
bpy.ops.render.render(animation=True)
for strip in list(editor.strips):
    editor.strips.remove(strip)
decoded=editor.strips.new_movie('Delivered partial movie',str(movie),channel=1,frame_start=1)
if decoded.frame_duration != 288 or (decoded.elements[0].orig_width,decoded.elements[0].orig_height)!=(1280,720):
    raise RuntimeError('Wrong movie dimensions or length')
scene.render.image_settings.file_format='PNG'
for frame in [14,158,206,266]:
    scene.frame_set(frame)
    scene.render.filepath=str(destination/f'MP4-decoded-{frame}.png')
    bpy.ops.render.render(write_still=True)
(destination/'media.json').write_text(json.dumps({'status':'parcial','encoding_decode':'verified',
    'before':str(before),'candidate':str(after),'interruption':cut,'file':str(movie),
    'frames':288,'fps':20,'seconds':14.4,'dimensions':[1280,720],
    'scope':'Actual Unity arena/avatars, four controlled actions with equal fixed framing/light/input. Before retains prior runtime paths via Editor-only switch. Incomplete earlier candidate, not final source approval. No audio, full battle, default-distance or FPS certification. Long sword exits top of original frame. Pistol/staff missing. No invented/interpolated motion.'},indent=2),encoding='utf-8')
print('V117_PARTIAL_MEDIA_DECODED '+str(movie))
