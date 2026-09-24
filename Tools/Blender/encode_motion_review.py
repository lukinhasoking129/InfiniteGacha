"""Encode actual Unity-rendered PNG frames; no generated or retouched imagery."""
import bpy, os, sys

root = os.path.abspath(os.path.join(os.path.dirname(__file__), '../..'))
walk = '--walk' in sys.argv
weapons = '--weapons' in sys.argv
frames = os.path.join(root, 'ReviewWork/v045-weapons' if weapons else 'ReviewWork/v044-walk' if walk else 'ReviewWork/v044-motion')
names = sorted(n for n in os.listdir(frames) if n.startswith('frame-') and n.endswith('.png'))
expected = 180 if weapons else 60 if walk else 300
if len(names) != expected:
    raise RuntimeError('Expected exactly %d validated Unity frames' % expected)
scene = bpy.context.scene
editor = scene.sequence_editor_create()
for strip in list(editor.strips):
    editor.strips.remove(strip)
strip = editor.strips.new_image('Unity runtime poses', os.path.join(frames, names[0]), channel=1, frame_start=1)
for name in names[1:]:
    strip.elements.append(name)
strip.frame_final_duration = len(names)
scene.render.resolution_x = 1280 if weapons else 720 if walk else 960
scene.render.resolution_y = 960 if walk else 720
scene.render.resolution_percentage = 100
scene.render.fps = 30
scene.frame_start = 1
scene.frame_end = len(names)
scene.render.use_sequencer = True
scene.view_settings.view_transform = 'Standard'
scene.render.image_settings.file_format = 'FFMPEG'
scene.render.ffmpeg.format = 'MPEG4'
scene.render.ffmpeg.codec = 'H264'
scene.render.ffmpeg.constant_rate_factor = 'HIGH'
scene.render.filepath = os.path.join(root, 'Docs/Visual-v044/Wardrobe/Weapons-motion.mp4' if weapons else 'Docs/Visual-v044/Catalog/Walking-side.mp4' if walk else 'Docs/Visual-v044/Refinement/Animation-review.mp4')
bpy.ops.render.render(animation=True)
print('V044_REVIEW_VIDEO_OK ' + scene.render.filepath)
