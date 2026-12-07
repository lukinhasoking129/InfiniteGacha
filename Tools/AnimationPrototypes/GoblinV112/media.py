"""Encode/decode actual locally rendered movies through Blender VSE."""
import bpy,sys,argparse,json
from pathlib import Path
pa=argparse.ArgumentParser();pa.add_argument('--mode',choices=['inspect','concat'],required=True);pa.add_argument('--input',action='append',required=True);pa.add_argument('--output',required=True)
args=pa.parse_args(sys.argv[sys.argv.index('--')+1:]);out=Path(args.output)
if out.exists():raise RuntimeError('New output required')
out.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True);scene=bpy.context.scene
editor=scene.sequence_editor_create();scene.render.use_sequencer=True
scene.render.resolution_x=1280;scene.render.resolution_y=720;scene.render.resolution_percentage=100;scene.render.fps=24
scene.view_settings.view_transform='Standard';scene.view_settings.look='None';scene.sequencer_colorspace_settings.name='sRGB'
cursor=1;rows=[]
for file in args.input:
    strip=editor.strips.new_movie(Path(file).stem,str(Path(file).resolve()),channel=1,frame_start=cursor)
    rows.append({'file':str(Path(file).resolve()),'frames':strip.frame_final_duration,'fps':strip.fps,'width':strip.elements[0].orig_width,'height':strip.elements[0].orig_height})
    cursor+=strip.frame_final_duration
if args.mode=='concat':
    scene.frame_start=1;scene.frame_end=cursor-1
    scene.render.image_settings.file_format='FFMPEG';scene.render.ffmpeg.format='MPEG4';scene.render.ffmpeg.codec='H264';scene.render.ffmpeg.constant_rate_factor='HIGH'
    scene.render.filepath=str(out/'Goblin-aprovacao.mp4')
    bpy.ops.render.render(animation=True)
else:
    scene.render.image_settings.file_format='PNG'
    points=sorted(set([1,*[round(1+(cursor-2)*p/10) for p in range(11)]]))
    for f in points:
        scene.frame_set(f);scene.render.filepath=str(out/('Frame-'+str(f).zfill(5)+'.png'))
        bpy.ops.render.render(write_still=True)
        print('DECODED '+str(f),flush=True)
(out/'media.json').write_text(json.dumps({'inputs':rows,'totalFrames':cursor-1,'fps':24,'seconds':(cursor-1)/24,'scope':'Actual movie decode or straight concatenation; no image synthesis'},indent=2),encoding='utf-8')
