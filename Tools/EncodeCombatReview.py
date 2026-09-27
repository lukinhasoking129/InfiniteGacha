"""Encode unretouched Unity captures using the installed Blender sequencer only."""
import bpy, os, sys
args = sys.argv[sys.argv.index('--') + 1:]
root = os.path.abspath(args[0])
for label in ('Before', 'After'):
    folder = os.path.join(root, 'ReviewWork', 'v053-' + label)
    names = sorted(n for n in os.listdir(folder) if n.startswith('frame-') and n.endswith('.png'))
    if len(names) != 150:
        raise RuntimeError('Expected 150 actual Unity frames: ' + label)
    scene = bpy.context.scene
    editor = scene.sequence_editor_create()
    for strip in list(editor.strips):
        editor.strips.remove(strip)
    strip = editor.strips.new_image('Unity combat ' + label, os.path.join(folder, names[0]), channel=1, frame_start=1)
    for name in names[1:]:
        strip.elements.append(name)
    strip.frame_final_duration = len(names)
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720
    scene.render.resolution_percentage = 100
    scene.render.fps = 30
    scene.frame_start, scene.frame_end = 1, len(names)
    scene.render.use_sequencer = True
    scene.view_settings.view_transform = 'Standard'
    scene.render.image_settings.file_format = 'FFMPEG'
    scene.render.ffmpeg.format = 'MPEG4'
    scene.render.ffmpeg.codec = 'H264'
    scene.render.ffmpeg.constant_rate_factor = 'HIGH'
    scene.render.filepath = os.path.join(root, 'Docs', '0.53.0', 'Combat-' + label + '.mp4')
    bpy.ops.render.render(animation=True)
    print('P13_VIDEO_OK ' + scene.render.filepath)
