"""Real Blender pose renders, no frame synthesis or game integration."""
import bpy,sys,json,math,argparse,time,re
from pathlib import Path
from mathutils import Vector,Quaternion,Matrix
pa=argparse.ArgumentParser();pa.add_argument('--source',required=True);pa.add_argument('--output',required=True);pa.add_argument('--mode',choices=['stills','video'],required=True);pa.add_argument('--start',type=int,default=1);pa.add_argument('--end',type=int,default=0);pa.add_argument('--engine',choices=['eevee','workbench'],default='eevee')
args=pa.parse_args(sys.argv[sys.argv.index('--')+1:])
out=Path(args.output).resolve()
if out.exists():raise RuntimeError('New output required')
out.mkdir(parents=True)
bpy.ops.wm.open_mainfile(filepath=str(Path(args.source).resolve()))
scene=bpy.context.scene;arm=next(o for o in scene.objects if o.type=='ARMATURE')
actor=bpy.data.objects['PreviewActor_NotExported'];camera=scene.camera
body=[o for o in scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]
# Fixed world-space anatomical close angle, calibrated once from the saved Idle.
hand_tip_offset=arm.matrix_world.to_quaternion()@arm.pose.bones['Bone_018'].matrix.to_quaternion()@arm.data.bones['Bone_018'].matrix_local.to_quaternion().inverted()@Vector((0,0,-1))
actions={n.removeprefix('Goblin_'):a for n,a in bpy.data.actions.items() if n.startswith('Goblin_')}
compiled={}
for name,action in actions.items():
    compiled[name]=[(arm.pose.bones[re.search(r'pose.bones\["([^"]+)"\]',fc.data_path).group(1)],fc.data_path.rsplit('.',1)[1],fc.array_index,fc) for fc in action.fcurves if fc.data_path.startswith('pose.bones[')]
arm.animation_data.action=None
def sample(name,seconds,loop=True):
    length=(actions[name].frame_range[1]-1)/30
    t=seconds%length if loop and length else min(seconds,length)
    values={}
    for pb,prop,index,fc in compiled[name]:
        key=(pb.name,prop)
        if key not in values:values[key]=[0.]* (4 if prop=='rotation_quaternion' else 3)
        values[key][index]=fc.evaluate(1+t*30)
    return values
def apply(values):
    for (name,prop),val in values.items():
        if prop=='rotation_quaternion':
            q=Quaternion(val);q.normalize();setattr(arm.pose.bones[name],prop,q)
        else:setattr(arm.pose.bones[name],prop,val)
def pose(name,t,loop=True):apply(sample(name,t,loop))
def blend(a,b,weight):
    result={}
    for k,x in a.items():
        y=b[k]
        result[k]=list(Quaternion(x).slerp(Quaternion(y),weight)) if k[1]=='rotation_quaternion' else [u+(w-u)*weight for u,w in zip(x,y)]
    return result
def label(name,text,y,size):
    curve=bpy.data.curves.new(name,'FONT');curve.body=text;curve.size=size;curve.align_y='TOP_BASELINE'
    obj=bpy.data.objects.new(name,curve);scene.collection.objects.link(obj);obj.parent=camera;obj.location=(-1.78,y,-.02);obj.display.show_shadows=False
    mat=bpy.data.materials.new(name+'_emission');mat.diffuse_color=(.97,.98,1,1);mat.use_nodes=True
    nodes=mat.node_tree.nodes;nodes.clear();em=nodes.new('ShaderNodeEmission');em.inputs['Color'].default_value=(.97,.98,1,1);em.inputs['Strength'].default_value=1
    output=nodes.new('ShaderNodeOutputMaterial');mat.node_tree.links.new(em.outputs[0],output.inputs['Surface']);curve.materials.append(mat)
    return obj
camera.data.ortho_scale=3.8;camera.data.clip_start=.001
title=label('Title','GOBLIN | REVISAO DO POLEGAR V0.112.4',.93,.075)
subtitle=label('MotionLabel','',.82,.055)
note=label('Scope','REVISAO DE MOVIMENTO - NAO INTEGRADO AO JOGO',-.92,.045)
scene.render.use_lock_interface=True
scene.render.resolution_x=1280;scene.render.resolution_y=720
scene.render.resolution_percentage=100
if hasattr(scene,'eevee'):scene.eevee.taa_render_samples=16
if args.engine=='workbench':
    # Textured studio preview, not a claim of final URP/PBR rendering parity.
    scene.render.engine='BLENDER_WORKBENCH';scene.display.render_aa='8'
    sh=scene.display.shading;sh.light='STUDIO';sh.studio_light='paint.sl';sh.studiolight_intensity=1.2;sh.color_type='TEXTURE';sh.show_shadows=True;sh.show_cavity=True;sh.cavity_type='BOTH';sh.show_specular_highlight=False
    bpy.data.materials['Neutral floor'].diffuse_color=(.45,.48,.51,1)
    for mat in bpy.data.materials:
        if not mat.use_nodes:continue
        candidates=[n for n in mat.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB']
        if candidates:mat.node_tree.nodes.active=candidates[0]
    verts=[];faces=[]
    for i in range(-60,61):
        d=i*.5
        for quad in [[(d-.004,-30,-.009),(d+.004,-30,-.009),(d+.004,30,-.009),(d-.004,30,-.009)],[(-30,d-.004,-.009),(30,d-.004,-.009),(30,d+.004,-.009),(-30,d+.004,-.009)]]:
            k=len(verts);verts.extend(quad);faces.append(tuple(range(k,k+4)))
    mesh=bpy.data.meshes.new('ReferenceGrid');mesh.from_pydata(verts,[],faces);mesh.update()
    obj=bpy.data.objects.new('ReferenceGrid',mesh);scene.collection.objects.link(obj)
    mat=bpy.data.materials.new('ReferenceGrid');mat.diffuse_color=(.32,.35,.38,1);obj.data.materials.append(mat)
def setup(name,t,angle='three',lod=0,travel=False,loop=True):
    pose(name,t,loop)
    # The low anatomical close is otherwise occluded by the opaque floor.
    # Expose the hand, never hide creature/equipment geometry. Whole-body shots
    # always restore the reference plane/grid to show support and clearance.
    for obj in scene.objects:
        if obj.name in ('ReferenceFloor_NotExported','ReferenceGrid'):
            obj.hide_render=angle=='tip'
    for o in body:o.hide_render=not o.name.endswith('LOD'+str(lod))
    offset=Vector((0,0,0))
    if travel and name in ('Walk','Run'):
        speed=(1.05/(32/30)) if name=='Walk' else 2/.6
        offset.y=-speed*t*.78
    actor.location=offset
    bpy.context.view_layer.update()
    if angle in ('palm','under','outer','back','tip'):
        focus=arm.matrix_world@arm.pose.bones['Bone_017'].head
        delta=arm.matrix_world.to_quaternion()@arm.pose.bones['Bone_018'].matrix.to_quaternion()@arm.data.bones['Bone_018'].matrix_local.to_quaternion().inverted()
        local={'palm':Vector((.45,-1,.15)),'under':Vector((.45,-.8,-.15)),'outer':Vector((1,-.25,.15)),'back':Vector((.2,1,.25)),'tip':hand_tip_offset}[angle]
        position=focus+local;camera.data.ortho_scale=.75
    elif angle=='side':position=Vector((4.3,-.12,1.7));focus=Vector((0,-.1,.72));camera.data.ortho_scale=3.8
    elif angle=='combat':position=Vector((4,-6,6));focus=Vector((0,0,.7));camera.data.ortho_scale=7
    else:position=Vector((3.5,-5,2.6));focus=Vector((0,-.12,.8));camera.data.ortho_scale=3.8
    camera.location=position+offset;camera.rotation_euler=(focus-position).to_track_quat('-Z','Y').to_euler()
    names={'Idle':'REPOUSO','Walk':'CAMINHADA','Run':'CORRIDA','SwordSlash':'CORTE COM ESPADA','Hit':'REACAO','Collapse':'QUEDA'}
    angles={'three':'3/4','side':'LATERAL','combat':'COMBATE','palm':'DETALHE DA PEGADA','under':'DETALHE POR BAIXO','outer':'DETALHE EXTERNO','back':'DORSO DA MAO','tip':'LADO DA PALMA / POLEGAR'}
    subtitle.data.body=names.get(name,name)+' | '+angles.get(angle,angle)+' | LOD'+str(lod)+' | VELOCIDADE NORMAL'
    # Overlay follows horizontal orthographic scale in distant view.
    scale=camera.data.ortho_scale/3.8
    for textobj in (title,subtitle,note):textobj.scale=(scale,scale,scale);textobj.location.x=-1.78*scale
    title.location.y=.93*scale;subtitle.location.y=.82*scale;note.location.y=-.92*scale
    bpy.context.view_layer.update()
if args.mode=='stills':
    tests=[('Idle',0,'back',0),('Idle',0,'three',0),('Idle',0,'palm',0),('Idle',0,'under',0),('Idle',0,'outer',0),('Idle',0,'tip',0),('Walk',.26,'three',0),('SwordSlash',.29,'three',0),('SwordSlash',.60,'three',0),('SwordSlash',.60,'under',0),('Collapse',1.8,'three',0),('Collapse',1.8,'palm',0),('Walk',.26,'three',1),('Walk',.26,'three',2)]
    rows=[]
    for i,(name,t,angle,lod) in enumerate(tests):
        setup(name,t,angle,lod,loop=False)
        file=out/(str(i+1).zfill(2)+'-'+name+'-'+angle+'-LOD'+str(lod)+'.png')
        scene.render.image_settings.file_format='PNG';scene.render.filepath=str(file)
        began=time.monotonic();bpy.ops.render.render(write_still=True)
        rows.append({'file':str(file),'motion':name,'time':t,'angle':angle,'lod':lod,'renderSeconds':time.monotonic()-began})
        print('STILL '+str(file),flush=True)
    (out/'stills.json').write_text(json.dumps(rows,indent=2),encoding='utf-8')
else:
    # Every output frame evaluates the actual keyed deform rig. No generated/interpolated images.
    shots=[
      (2.,'Idle','palm',0),(2.,'Idle','tip',0),(2.4,'SwordSlash','palm',0),
      (2.4,'Idle','three',0),(3.2,'Walk','three',0),(1.8,'Run','three',0),
      (2.4,'SwordSlash','three',0),(1.4,'Hit','three',0),(2.8,'Collapse','three',0),
      (2.,'Idle','side',0),(2.4,'SwordSlash','side',0)]
    timeline=[];cursor=0
    for duration,name,angle,lod in shots:
        frames=round(duration*24);timeline.append((cursor,cursor+frames,name,angle,lod));cursor+=frames
    def baseline(t):
        for p in arm.pose.bones:p.matrix_basis=Matrix.Identity(4)
        bpy.context.view_layer.update()
        step=math.sin(t*10)
        for i,n in enumerate((9,14,20,25)):
            pb=arm.pose.bones['Bone_%03d'%n];m=pb.matrix.copy();origin=m.translation.copy()
            delta=Quaternion(Vector((1,0,0)),math.radians(step*(1 if i%2==0 else -1)*18))
            pb.matrix=Matrix.Translation(origin)@delta.to_matrix().to_4x4()@Matrix.Translation(-origin)@m
        arm.location.z=abs(step)*.025
    def frame(scene):
        index=scene.frame_current-1
        shot=next(s for s in timeline if s[0]<=index<s[1])
        start,end,name,angle,lod=shot;t=(index-start)/24
        arm.location.z=0
        if name=='Transition':
            segments=[(1.,'Idle'),(2.,'Walk'),(.9,'Run'),(1.2,'SwordSlash'),(.7,'Hit'),(1.8,'Idle')]
            elapsed=0;previous='Idle';previous_duration=0
            for dur,n in segments:
                if t<elapsed+dur:
                    local=t-elapsed;setup(n,local,angle,lod)
                    if local<.16:apply(blend(sample(previous,max(0,previous_duration-1/24),previous in ('Idle','Walk','Run')),sample(n,local,n in ('Idle','Walk','Run')),local/.16))
                    subtitle.data.body='TRANSICOES DE PREVIA | '+previous+' > '+n
                    break
                elapsed+=dur;previous=n;previous_duration=dur
        elif name=='Combat':
            n='Walk' if t<3.2 else 'SwordSlash'
            setup(n,t if n=='Walk' else t-3.2,angle,lod,travel=False)
            subtitle.data.body='DISTANCIA APROXIMADA DE COMBATE | '+n
        elif name=='Baseline':
            setup('Idle',0,angle,lod);baseline(t)
            subtitle.data.body='FORMULA ATUAL REPRODUZIDA | NAO E CAPTURA UNITY'
        else:setup(name,t,angle,lod,travel=name in ('Walk','Run'),loop=name not in ('Hit','Collapse'))
    bpy.app.handlers.frame_change_pre.clear();bpy.app.handlers.frame_change_pre.append(frame)
    scene.render.fps=24;scene.frame_start=args.start;scene.frame_end=min(cursor,args.end) if args.end else cursor
    scene.render.image_settings.file_format='FFMPEG';scene.render.ffmpeg.format='MPEG4';scene.render.ffmpeg.codec='H264';scene.render.ffmpeg.constant_rate_factor='HIGH'
    scene.render.filepath=str(out/'Goblin-review.mp4')
    (out/'timeline.json').write_text(json.dumps({'fps':24,'frames':cursor,'seconds':cursor/24,'shots':timeline,'scope':'Actual Blender 3D renders; right thumb rotation and handle calibration revision only; other curves unchanged; no Unity integration'},indent=2),encoding='utf-8')
    bpy.ops.render.render(animation=True)
    print('VIDEO_COMPLETE '+scene.render.filepath,flush=True)
