"""Encode actual Unity frames with factual captions; no motion synthesis."""
import bpy, sys, json, csv
from pathlib import Path
gallery, arena, output = map(Path, sys.argv[sys.argv.index('--') + 1:])
if output.exists():
    raise RuntimeError('Never overwrite a video')
output.mkdir(parents=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
editor = scene.sequence_editor_create()
scene.render.use_sequencer = True
scene.render.resolution_x = 1280
scene.render.resolution_y = 720
scene.render.resolution_percentage = 100
scene.render.fps = 24
scene.view_settings.view_transform = 'Standard'
scene.view_settings.look = 'None'
scene.sequencer_colorspace_settings.name = 'sRGB'
cursor = 1
inputs = []
def text(label, start, end, channel=3, y=.94, size=26):
    strip = editor.strips.new_effect(label, 'TEXT', channel=channel, frame_start=start, frame_end=end)
    strip.text = label
    strip.font_size = size
    strip.color = (1,1,1,1)
    strip.use_shadow = True
    strip.shadow_color = (0,0,0,1)
    strip.location = (.5,y)
    return strip
for directory, kind in [(gallery,'Galeria Unity'),(arena,'Arena do jogo - campanha isolada')]:
    frames = sorted((directory/'Frames').glob('*.jpg'))
    if not frames:
        raise RuntimeError('No actual frames: '+str(directory))
    strip = editor.strips.new_image(kind, str(frames[0]), channel=1, frame_start=cursor)
    for frame in frames[1:]: strip.elements.append(frame.name)
    strip.frame_final_duration = len(frames)
    end = cursor + len(frames)
    text('GOBLIN | INTEGRADO v0.113.0 | '+kind.upper(), cursor, end)
    text('Unity 2022.3.62f3 / URP - velocidade de apresentacao 1x',cursor,end,4,.055,18)
    if kind == 'Galeria Unity':
        rows = list(csv.DictReader((directory/'timeline.csv').open(newline='',encoding='utf-8')))
        labels = {'Idle':'Repouso','Walk':'Caminhada - passada por deslocamento','Run':'Corrida',
                  'SwordSlash':'Ataque - antecipacao oficial, corte e recuperacao','Hit':'Reacao a impacto',
                  'Collapse':'Queda - estado hp <= 0','Hand':'Pegada - nova amostra em repouso (nao e ressurreicao)','SideWalk':'Caminhada - vista lateral'}
        begin = 0
        for i in range(1,len(rows)+1):
            if i == len(rows) or rows[i]['segment'] != rows[begin]['segment']:
                text(labels[rows[begin]['segment']],cursor+begin,cursor+i,5,.885,22)
                begin = i
    else:
        text('Passo logico fixo de 50 ms | Goblins com espada | sem save pessoal',cursor,end,5,.885,21)
    inputs.append({'path':str(directory),'frames':len(frames),'start':cursor})
    cursor = end
scene.frame_start = 1
scene.frame_end = cursor-1
scene.render.image_settings.file_format = 'FFMPEG'
scene.render.ffmpeg.format = 'MPEG4'
scene.render.ffmpeg.codec = 'H264'
scene.render.ffmpeg.constant_rate_factor = 'HIGH'
scene.render.filepath = str(output/'Goblin-integrado-Unity.mp4')
bpy.ops.render.render(animation=True)
(output/'media.json').write_text(json.dumps({'inputs':inputs,'fps':24,'frames':cursor-1,'seconds':(cursor-1)/24,
    'scope':'Actual Unity frames, straight encoding and factual text only; no interpolation or generated motion'},indent=2),encoding='utf-8')
