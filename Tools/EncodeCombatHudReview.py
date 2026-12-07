"""Encode unretouched V102 Unity evidence; no game assets are generated."""
import pathlib, bpy, sys, re

root = pathlib.Path(__file__).resolve().parent.parent
suffix = ""
version = "0.102.0"
if "--" in sys.argv:
    arguments = sys.argv[sys.argv.index("--") + 1:]
    if len(arguments) not in (1, 2) or not arguments[0].isalnum():
        raise RuntimeError("Optional evidence suffix must be alphanumeric")
    suffix = "-" + arguments[0]
    if len(arguments) == 2:
        if not re.fullmatch(r"0\.\d+\.\d+", arguments[1]):
            raise RuntimeError("Invalid evidence version")
        version = arguments[1]
for mode in ("PC", "Touch"):
    folder = root / "Docs" / version / ("Sequence-" + mode)
    frames = sorted(folder.glob("Frame*-1280x720.png"))
    if len(frames) != 40:
        raise RuntimeError(f"Expected 40 real Unity captures for {mode}")
    output = root / "Docs" / version / ("Orders" + suffix + "-" + mode + ".mp4")
    if output.exists():
        raise RuntimeError("Preserve previous evidence: " + str(output))
    scene = bpy.context.scene
    editor = scene.sequence_editor_create()
    for old in list(editor.strips):
        editor.strips.remove(old)
    strip = editor.strips.new_image("Actual Unity captures", str(frames[0]), channel=1, frame_start=1)
    for frame in frames[1:]:
        strip.elements.append(frame.name)
    strip.frame_final_duration = len(frames)
    scene.render.resolution_x, scene.render.resolution_y = 1280, 720
    scene.render.resolution_percentage = 100
    scene.render.fps = 20
    scene.frame_start, scene.frame_end = 1, len(frames)
    scene.render.use_sequencer = True
    scene.view_settings.view_transform = "Standard"
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.filepath = str(output)
    bpy.ops.render.render(animation=True)
