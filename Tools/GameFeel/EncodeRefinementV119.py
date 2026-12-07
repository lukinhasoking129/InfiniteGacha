"""Encode the actual Unity frames/mixer output. Attenuation-only whole-take RMS matching, not LUFS."""
import bpy, aud, json, math, struct, sys
from pathlib import Path
import numpy as np

before, after, destination = [Path(p).resolve() for p in sys.argv[sys.argv.index('--')+1:]]
verify_only = destination.exists() and (destination/'GameFeel123-refinamento-antes-depois.mp4').is_file() and not (destination/'media.json').exists()
if destination.exists() and not verify_only:
    raise RuntimeError('Never overwrite evidence')
for folder in [before, after]:
    if not (folder/'result.txt').read_text(encoding='utf-8-sig').startswith('PASS '):
        raise RuntimeError('Complete native capture receipt required')
    if [p.stem for p in sorted((folder/'Frames').glob('*.jpg'))] != [f'{i:04}' for i in range(240)]:
        raise RuntimeError('Expected 240 real frames, no interpolation or invented frames')
if (before/'logical-tape.sha256').read_text() != (after/'logical-tape.sha256').read_text():
    raise RuntimeError('Logical event tapes differ')

def read_float_wav(path):
    raw = path.read_bytes()
    if raw[:4] != b'RIFF' or raw[8:12] != b'WAVE':
        raise RuntimeError('Not a RIFF wave')
    pos, data, fmt = 12, None, None
    while pos+8 <= len(raw):
        kind, size = raw[pos:pos+4], struct.unpack_from('<I',raw,pos+4)[0]
        chunk = raw[pos+8:pos+8+size]
        if kind == b'fmt ': fmt = struct.unpack_from('<HHIIHH',chunk)
        if kind == b'data': data = chunk
        pos += 8+size+(size%2)
    if not fmt or fmt[0] != 3 or fmt[1] != 2 or fmt[5] != 32 or not data:
        raise RuntimeError('Expected untouched native stereo IEEE float32 audio')
    values = np.frombuffer(data,dtype='<f4').reshape(-1,2)
    if not np.isfinite(values).all(): raise RuntimeError('Invalid captured samples')
    return values, fmt[2]

captures=[]
for folder in [before, after]:
    values, rate = read_float_wav(folder/'Unity-main-output.wav')
    rms=float(np.sqrt(np.mean(values.astype(np.float64)**2)))
    peak=float(np.max(np.abs(values)))
    if rms < 1e-5 or peak >= 1: raise RuntimeError('Silence or clipping in captured output')
    if abs(len(values)/rate-12) > .06: raise RuntimeError('Audio/video duration mismatch exceeds one capture frame')
    sections={}
    for label,start,end in [('single',.5,5.5),('crowd',6,10.5),('command',7,7.4),('down',10.8,11.9)]:
        part=values[int(start*rate):int(end*rate)]
        sections[label]={'rms':float(np.sqrt(np.mean(part.astype(np.float64)**2))), 'peak':float(np.max(np.abs(part)))}
    captures.append({'folder':str(folder),'rate':rate,'seconds':len(values)/rate,'rms':rms,'peak':peak,'sections_raw':sections})
target=min(c['rms'] for c in captures)
if not verify_only: destination.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.system.memory_cache_limit=64
scene=bpy.context.scene
editor=scene.sequence_editor_create()
scene.render.use_sequencer=True
scene.render.resolution_x,scene.render.resolution_y,scene.render.resolution_percentage=1280,720,100
scene.render.fps=20
scene.view_settings.view_transform='Standard';scene.view_settings.look='None'
scene.render.ffmpeg.audio_codec='AAC';scene.render.ffmpeg.audio_bitrate=192
scene.render.ffmpeg.audio_mixrate=48000;scene.render.ffmpeg.audio_channels='STEREO'
for index,(folder,label) in enumerate([(before,'ANTES'),(after,'DEPOIS - REFINAMENTO 01/02/03 PROVISORIO')]):
    start=1+index*240
    frames=sorted((folder/'Frames').glob('*.jpg'))
    strip=editor.strips.new_image(label,str(frames[0]),channel=1,frame_start=start)
    strip.directory=str(frames[0].parent)
    for path in frames[1:]: strip.elements.append(path.name)
    strip.frame_final_duration=240
    sound=editor.strips.new_sound(label+' Unity mixer',str(folder/'Unity-main-output.wav'),channel=2,frame_start=start)
    gain=target/captures[index]['rms'];sound.volume=gain;captures[index]['gain']=gain
    for channel,title,y,size in [(3,label,.967,23),(4,'UNITY | FATOS CONTROLADOS IDENTICOS | 1x | AUDIO REAL | RMS EQUIVALENTE',.025,15)]:
        text=editor.strips.new_effect(title,'TEXT',channel=channel,frame_start=start,frame_end=start+240)
        text.text,text.location,text.font_size,text.use_shadow=title,(.5,y),size,True
    for begin,end,title in [(0,30,'ACERTO COMUM'),(30,50,'CRITICO OFICIAL'),(50,70,'CONTUSAO'),(70,90,'PISTOLA'),
                            (90,110,'MAGIA'),(110,120,'DANO ZERO: CAUSA NAO INFORMADA'),(120,218,'SIMULTANEIDADE + COMANDOS'),(218,240,'ESTADOS OFICIAIS: INCAPACITACAO / MORTE')]:
        text=editor.strips.new_effect(title,'TEXT',channel=5,frame_start=start+begin,frame_end=start+end)
        text.text,text.location,text.font_size,text.use_shadow=title,(.5,.92),19,True
scene.frame_start,scene.frame_end=1,480
scene.render.image_settings.file_format='FFMPEG';scene.render.ffmpeg.format='MPEG4';scene.render.ffmpeg.codec='H264'
scene.render.ffmpeg.constant_rate_factor='HIGH'
movie=destination/'GameFeel123-refinamento-antes-depois.mp4';scene.render.filepath=str(movie)
if not verify_only: bpy.ops.render.render(animation=True)
for strip in list(editor.strips):editor.strips.remove(strip)
decoded=editor.strips.new_movie('Delivered movie',str(movie),channel=1,frame_start=1)
if decoded.frame_duration != 480 or (decoded.elements[0].orig_width,decoded.elements[0].orig_height)!=(1280,720):
    raise RuntimeError('Wrong decoded dimensions/duration')
sound=aud.Sound(str(movie));delivered=sound.data()
if delivered is None or not np.isfinite(delivered).all() or np.max(np.abs(delivered)) < 1e-5:
    raise RuntimeError('Delivered MP4 audio absent/invalid')
decoded_audio={'frames':len(delivered),'rate':48000, 'channels':delivered.shape[1],
               'peak':float(np.max(np.abs(delivered))), 'rms':float(np.sqrt(np.mean(delivered.astype(np.float64)**2)))}
half_rms=[float(np.sqrt(np.mean(part.astype(np.float64)**2))) for part in [delivered[:12*48000],delivered[12*48000:24*48000]]]
decoded_audio['half_rms']=half_rms
decoded_audio['half_rms_difference_db']=20*math.log10(half_rms[0]/half_rms[1])
if abs(decoded_audio['half_rms_difference_db']) > .5 or abs(len(delivered)-24*48000) > 2048:
    raise RuntimeError('Delivered audio RMS/duration not equivalent to the intended comparison')
scene.render.image_settings.file_format='PNG'
for frame in [33,143,253,383]:
    scene.frame_set(frame);scene.render.filepath=str(destination/f'MP4-decoded-{frame}.png');bpy.ops.render.render(write_still=True)
(destination/'media.json').write_text(json.dumps({'encoding_decode':'verified','captures':captures,'file':str(movie),
    'frames':480,'fps':20,'seconds':24,'dimensions':[1280,720],'target_rms':target,'decoded_audio':decoded_audio,
    'scope':'Real Unity arena/avatars and native main mixer. Controlled typed facts, not a live battle or perceived intelligibility certification. Source clips are original local synthesis, still PROVISIONAL. Whole-take RMS matching by attenuation only, not LUFS. Native DSP block rounding under one capture frame; no generated/interpolated movement or synthetic replacement soundtrack.'},indent=2),encoding='utf-8')
print('V119_MEDIA_AUDIO_DECODED '+str(movie))
