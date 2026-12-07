"""Encode actual Unity frames without retouching. No game asset or master FBX writes."""
import pathlib, sys, json, bpy

args=sys.argv[sys.argv.index("--")+1:]
if len(args)!=2:
    raise RuntimeError("Exact capture folder and new MP4 destination required")
folder=pathlib.Path(args[0]).resolve()
output=pathlib.Path(args[1]).resolve()
frames=sorted(folder.glob("Frame*-960x720.png"))
if len(frames)<3 or output.exists():
    raise RuntimeError("Require real frames and a destination that does not exist")
scene=bpy.context.scene
editor=scene.sequence_editor_create()
strip=editor.strips.new_image("Actual Unity captures",str(frames[0]),channel=1,frame_start=1)
for frame in frames[1:]:strip.elements.append(frame.name)
strip.frame_final_duration=len(frames)
scene.render.resolution_x,scene.render.resolution_y=960,720
scene.render.resolution_percentage=100
scene.render.fps=12
scene.frame_start,scene.frame_end=1,len(frames)
scene.render.use_sequencer=True
scene.view_settings.view_transform="Standard"
scene.view_settings.look="None"
scene.render.image_settings.file_format="FFMPEG"
scene.render.ffmpeg.format="MPEG4"
scene.render.ffmpeg.codec="H264"
scene.render.ffmpeg.constant_rate_factor="HIGH"
scene.render.filepath=str(output)
bpy.ops.render.render(animation=True)
if not output.exists() or output.stat().st_size<1024:
    raise RuntimeError("Video not produced")
print(json.dumps({"frames":len(frames),"fps":12,"seconds":len(frames)/12,"path":str(output),"scope":"Actual sampled Unity poses, not recorded player input or FPS."}))
