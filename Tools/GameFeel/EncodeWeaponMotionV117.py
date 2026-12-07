"""Encode actual Unity actions from matching runs; captions only, no generated motion or audio."""
import bpy, json, sys
from pathlib import Path

import hashlib, math
manifest, destination = [Path(p).resolve() for p in sys.argv[sys.argv.index('--') + 1:]]
inputs = json.loads(manifest.read_text(encoding='utf-8-sig'))
weapon_count=inputs.get('weapon_count',6)
if weapon_count not in (4,6):
    raise RuntimeError('Only explicit four-weapon partial or full six-weapon review')
frame_count=weapon_count*36
def capture_frames(key, directory):
    frames, receipts = [], []
    for folder in inputs[key]:
        source = Path(folder).resolve()
        receipt = json.loads((source / 'capture.json').read_text(encoding='utf-8-sig'))
        if (not (source / 'result.txt').read_text(encoding='utf-8-sig').startswith('PASS ')
                or receipt['candidate'] != (key == 'after') or not math.isclose(receipt['framing'],2.8,abs_tol=1e-5)):
            raise RuntimeError('Matching, passed 2.8 framing captures required')
        batch = sorted((source / directory).glob('*.jpg'))
        if len(batch) != receipt['count'] * 36:
            raise RuntimeError('Incomplete capture part')
        frames.extend(batch)
        receipts.append({'folder':str(source), 'capture':receipt,
                         'receipt_sha256':hashlib.sha256((source/'result.txt').read_bytes()).hexdigest()})
    frames.sort(key=lambda p:p.name)
    if [p.stem for p in frames] != [f'{i:04}' for i in range(frame_count)]:
        raise RuntimeError('Missing, duplicated or mismatched weapon frames')
    return frames, receipts
before, before_receipts = capture_frames('before', 'Frames')
after, after_receipts = capture_frames('after', 'Frames')
combat, _ = capture_frames('after', 'CombatFrames')
if destination.exists():
    raise RuntimeError('Never overwrite evidence')
destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.system.memory_cache_limit=64
scene = bpy.context.scene
editor = scene.sequence_editor_create()
for flag in ('use_cache_raw','use_cache_preprocessed','use_cache_composite','use_cache_final'):
    if hasattr(editor,flag):
        setattr(editor,flag,False)
scene.render.use_sequencer = True
scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage = 1280, 720, 100
scene.render.fps = 20
scene.view_settings.view_transform = 'Standard'
scene.view_settings.look = 'None'
scene.sequencer_colorspace_settings.name='sRGB'
names = ['ESPADA LONGA', 'MACA', 'LANCA', 'BESTA', 'PISTOLA', 'CAJADO']
cursor = 1
for frames, label in [(before, 'ANTES - CAMINHO ANTERIOR'), (after, 'DEPOIS - GAME-FEEL 02'), (combat, 'DEPOIS - ZOOM PADRAO DA ARENA')]:
    # Each bounded job has a separate directory; no copying or mixing failed attempts.
    for i in range(weapon_count):
        batch = frames[i*36:(i+1)*36]
        images = editor.strips.new_image(label+str(i), str(batch[0]), channel=1, frame_start=cursor+i*36)
        images.directory = str(batch[0].parent)
        for path in batch[1:]:
            if path.parent != batch[0].parent:
                raise RuntimeError('A weapon cannot span capture jobs')
            images.elements.append(path.name)
        images.frame_final_duration = 36
    title = editor.strips.new_effect(label, 'TEXT', channel=2, frame_start=cursor, frame_end=cursor+frame_count)
    title.text, title.font_size, title.location, title.use_shadow = label, 23, (.5, .96), True
    foot = editor.strips.new_effect('Controlled scope', 'TEXT', channel=3, frame_start=cursor, frame_end=cursor+frame_count)
    foot.text, foot.font_size, foot.location, foot.use_shadow = f'UNITY | AMOSTRA {weapon_count}/6 | ACOES CONTROLADAS | 1x | SEM AUDIO', 17, (.5, .025), True
    for i, name in enumerate(names[:weapon_count]):
        text = editor.strips.new_effect(name, 'TEXT', channel=4, frame_start=cursor+i*36, frame_end=cursor+(i+1)*36)
        text.text, text.font_size, text.location, text.use_shadow = name, 20, (.5, .915), True
    cursor += frame_count
scene.frame_start, scene.frame_end = 1, frame_count*3
scene.render.image_settings.file_format = 'FFMPEG'
scene.render.ffmpeg.format, scene.render.ffmpeg.codec = 'MPEG4', 'H264'
scene.render.ffmpeg.constant_rate_factor = 'HIGH'
movie = destination / 'Armas-em-movimento-antes-depois.mp4'
scene.render.filepath = str(movie)
bpy.ops.render.render(animation=True)
if not movie.is_file():
    raise RuntimeError('Expected MP4 not produced')
for strip in list(editor.strips):
    editor.strips.remove(strip)
decoded = editor.strips.new_movie('Delivered MP4', str(movie), channel=1, frame_start=1)
if decoded.frame_duration != frame_count*3 or (decoded.elements[0].orig_width, decoded.elements[0].orig_height) != (1280, 720):
    raise RuntimeError('Wrong delivered movie dimensions/duration')
scene.render.image_settings.file_format = 'PNG'
decode_samples=[14,frame_count+14,frame_count+86,frame_count+122,frame_count*2+14,frame_count*3-22]
for frame in decode_samples:
    scene.frame_set(frame)
    scene.render.filepath = str(destination / f'MP4-decoded-{frame}.png')
    bpy.ops.render.render(write_still=True)
(destination / 'media.json').write_text(json.dumps({'status':'parcial' if weapon_count<6 else 'verified media, not global acceptance', 'encoding_decode':'verified', 'weapons':weapon_count, 'file':str(movie), 'before':before_receipts, 'after':after_receipts, 'frames':frame_count*3, 'fps':20, 'seconds':frame_count*3/20, 'size':[1280,720], 'decode_samples':decode_samples, 'notes':inputs.get('notes',''), 'scope':'Real arena/animation pipeline, controlled actions. First two passes have equal framing/light/inputs. Third pass shows candidate at default 9.4 arena zoom; not a before/after comparison. Before uses retained previous runtime paths with an editor-only switch. Not live battle/FPS/audio/device certification.'}, indent=2), encoding='utf-8')
print('V117_VIDEO_PASS ' + str(movie))
