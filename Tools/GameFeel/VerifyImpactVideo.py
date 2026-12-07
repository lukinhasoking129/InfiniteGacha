"""Decode the delivered MP4, not the source screenshots, and sample both halves."""
import bpy, json, sys
from pathlib import Path

path = Path(sys.argv[sys.argv.index('--') + 1]).resolve()
report = path.parent / 'decode-result.json'
if report.exists():
    raise RuntimeError('Preserve earlier media validation')
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
editor = scene.sequence_editor_create()
strip = editor.strips.new_movie('Actual delivered MP4', str(path), channel=1, frame_start=1)
if strip.frame_duration != 240 or (strip.elements[0].orig_width, strip.elements[0].orig_height) != (1280, 720):
    raise RuntimeError('Wrong actual movie duration/dimensions')
scene.render.resolution_x, scene.render.resolution_y, scene.render.resolution_percentage = 1280, 720, 100
scene.render.fps, scene.render.use_sequencer = 20, True
scene.view_settings.view_transform = 'Standard'
scene.view_settings.look = 'None'
scene.render.image_settings.file_format = 'PNG'
for frame in [31, 151, 226]:
    scene.frame_set(frame)
    scene.render.filepath = str(path.parent / f'MP4-decoded-{frame}.png')
    bpy.ops.render.render(write_still=True)
report.write_text(json.dumps({'status': 'PASS', 'file': str(path), 'frames': strip.frame_duration, 'width':1280, 'height':720, 'fps':20, 'seconds':12, 'decoded_samples':[31,151,226], 'scope':'MP4 stream decoded locally by Blender; no recorded audio; not a device playback certification.'}, indent=2), encoding='utf-8')
