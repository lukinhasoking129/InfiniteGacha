"""Straight encoding of real Unity frames; no interpolation, audio synthesis or retouched imagery."""
import bpy, json, sys
from pathlib import Path

baseline, candidate, destination, preparation = map(Path, sys.argv[sys.argv.index('--') + 1:])
destination = destination.resolve()
manifest = json.loads((preparation / 'source.json').read_text(encoding='utf-8'))
if destination.exists():
    raise RuntimeError('Video destination already exists; never overwrite evidence')
destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
editor = scene.sequence_editor_create()
scene.render.use_sequencer = True
scene.render.resolution_x, scene.render.resolution_y = 1280, 720
scene.render.resolution_percentage = 100
scene.render.fps = 20
scene.view_settings.view_transform = 'Standard'
scene.view_settings.look = 'None'
scene.sequencer_colorspace_settings.name = 'sRGB'
cursor = 1
inputs = []
count = 120
for directory, label in [(baseline, 'ANTES - APRESENTACAO ORIGINAL'), (candidate, 'DEPOIS - GAME-FEEL 01')]:
    key = 'Baseline' if directory == baseline else 'Candidate'
    if Path(manifest[key]).resolve() != directory.resolve():
        raise RuntimeError('Preparation source mismatch')
    frames = sorted((preparation.resolve() / key).glob('*.png'))
    if len(frames) < count or not (directory / 'result.txt').read_text(encoding='utf-8').startswith('PASS '):
        raise RuntimeError('Complete capture receipt and 120 actual frames required: ' + str(directory))
    frames = frames[:count]
    strip = editor.strips.new_image(label, str(frames[0]), channel=1, frame_start=cursor)
    strip.directory = str(frames[0].parent)
    for frame in frames[1:]:
        strip.elements.append(frame.name)
    strip.frame_final_duration = len(frames)
    end = cursor + len(frames)
    title = editor.strips.new_effect(label, 'TEXT', channel=2, frame_start=cursor, frame_end=end)
    title.text, title.font_size, title.location = label, 25, (.5, .965)
    title.use_shadow = True
    foot = editor.strips.new_effect('Scope', 'TEXT', channel=3, frame_start=cursor, frame_end=end)
    foot.text = 'UNITY REAL | MESMOS ESTADOS/EVENTOS | 1x | SEM AUDIO GRAVADO'
    foot.font_size, foot.location, foot.use_shadow = 17, (.5, .025), True
    for offset, length, segment in [(0, 60, '1 HEROI x 3 INIMIGOS'), (60, 60, 'COMBATE COLETIVO 3 x 3')]:
        text = editor.strips.new_effect(segment, 'TEXT', channel=4, frame_start=cursor+offset, frame_end=cursor+offset+length)
        text.text, text.font_size, text.location, text.use_shadow = segment, 19, (.5, .925), True
    inputs.append({'folder': str(directory), 'frames': len(frames), 'start': cursor})
    cursor = end
scene.frame_start, scene.frame_end = 1, cursor-1
scene.render.image_settings.file_format = 'FFMPEG'
scene.render.ffmpeg.format, scene.render.ffmpeg.codec = 'MPEG4', 'H264'
scene.render.ffmpeg.constant_rate_factor = 'HIGH'
scene.render.filepath = str(destination / 'Impactos-antes-depois.mp4')
bpy.ops.render.render(animation=True)
if not Path(scene.render.filepath).is_file():
    raise RuntimeError('Encoding returned without the expected MP4; not certified')
(destination / 'media.json').write_text(json.dumps({'inputs': inputs, 'fps': 20, 'seconds': 12, 'scope': 'First 120 matched logical frames from actual PASS captures. HUD preserved. No recorded audio, no motion synthesis; not achieved realtime FPS.'}, indent=2), encoding='utf-8')
print('V116_VIDEO_OK ' + scene.render.filepath)
