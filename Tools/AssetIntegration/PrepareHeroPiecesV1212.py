"""Prepare every supplied head/hair/garment on both converted body copies.

Authoring body coverage and new clothing remain distinct. This does not admit
anything to the campaign or certify poses by numeric weight normalization.
"""
import array,json,math,sys
from pathlib import Path
import bpy,bmesh
from mathutils import Matrix,Vector
sys.path.insert(0,str(Path(__file__).parent))
import HeroFitCoreV1212 as core

project,sources,bodies,output=map(lambda p:Path(p).resolve(),sys.argv[sys.argv.index('--')+1:])
if output.exists():raise RuntimeError('New piece output required')
output.mkdir(parents=True);owner=core.pipeline(project);manifest={'parts':[],'failures':[]}
tokens={'Top':'Teal_Aristocrat_Attire','Pants':'Teal_Tactical_Cargo_Pants','Boots':'Brown_Buckle_Boot','Armor':'Ivory_Sentinel_Armor','Hair':'Midnight_Gaze','Narrow':'Silent_Gaze','Oval':'Stoic_Bald_Gaze'}
raw={kind:next((sources/'Raw').glob('*'+token+'*texture*')) for kind,token in tokens.items()}
def save_manifest():(output/'prepared.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
def fit_outside(obj,surface,margin=.008,max_shift=.060,outer_gap=.045,visible_seams_only=False):
    tree=core.nearest_tree([surface]);pushes=[];signed=[];excess=[]
    for vertex in obj.data.vertices:
        p=vertex.co;hit,normal,face,distance=tree.find_nearest(p);value=(p-hit).dot(normal);signed.append(value)
        # The colant donor includes its own shoulder/knee plates. It is NOT
        # rendered inside new clothes. Do not deform the authored armor to
        # follow those hidden plates or project its closed waist cap outside.
        if visible_seams_only and not(p.z>1.50 or abs(p.x)>.27 and p.z<1.12):
            target=hit+(p-hit).normalized()*outer_gap if distance>outer_gap else p.copy()
        elif value<margin:target=hit+normal*margin
        elif distance>outer_gap:target=hit+normal*outer_gap
        else:target=p.copy()
        shift=(target-p).length
        if shift>max_shift:excess.append({'from':tuple(p),'target':tuple(target),'shift':shift,'signed':value})
        pushes.append(shift);vertex.co=target
    obj.data.update()
    if max(pushes)>max_shift:
        print('CAGE_EXCESS',obj.name,sorted(excess,key=lambda x:-x['shift'])[:8],flush=True)
        raise RuntimeError('Initial cage needs local refit, max shift='+str(max(pushes)))
    return {'minSignedBefore':min(signed),'maxLocalShiftMeters':max(pushes),'marginMeters':margin,'outerGapMeters':outer_gap,'maxAllowedShiftMeters':max_shift,'visibleSeamsOnly':visible_seams_only}
def finish(name,kind,sex,piece,rig,texture_folder,surface,fit=None,budget=2000,morph=True,eye_rects=None):
    piece.name=piece.data.name=name
    stats=core.bind(piece,surface,rig,owner,.065 if kind not in ('Body','Face') else .08) if not piece.vertex_groups else owner.normalize_and_validate(piece,{b.name for b in rig.data.bones},4)
    folder=output/name;folder.mkdir()
    levels,level_stats=core.lods(piece,rig,owner,ratios=(1,.55,.30),budget=budget)
    if morph:
        for obj in levels:core.add_morphs(obj)
    if kind=='Body':
        for obj in levels:
            coverage=obj.data.color_attributes.new(name='CoveredForearm',type='BYTE_COLOR',domain='CORNER')
            for loop in obj.data.loops:
                p=obj.data.vertices[loop.vertex_index].co
                coverage.data[loop.index].color=(0,1 if abs(p.x)>.255 and p.z>1.015 else 0,0,1)
    fbx=folder/(name+'.fbx');core.export(fbx,levels+[rig],levels[0],owner)
    entry={'name':name,'kind':kind,'sex':sex,'fbx':str(fbx),'sha256':core.digest(fbx),
        'textureFolder':str(texture_folder),'textureSha256':{str(p.name):core.digest(p) for p in texture_folder.glob('*.png')},
        'weights':stats,'lods':level_stats,'morphs':['Slender','Powerful'] if morph else [],'fit':fit,'eyeUVRects':eye_rects or [],
        'approval':'PENDING native Unity fit/motion/hand/material/LOD/budget gates'}
    (folder/'prepared.json').write_text(json.dumps(entry,indent=2),encoding='utf-8');manifest['parts'].append(entry);save_manifest()
    for obj in levels:bpy.data.objects.remove(obj,do_unlink=True)
    bpy.data.objects.remove(piece,do_unlink=True)
    print('PIECE_PREPARED',name,level_stats,flush=True)
def report_failure(name,error):
    manifest['failures'].append({'name':name,'error':str(error)});save_manifest();print('PIECE_FAILED',name,str(error),flush=True)

for sex in ('Female','Male'):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    base_path=bodies/sex/(sex+'Base42.fbx');objects=core.load(base_path)
    base=core.single(objects,'MESH');rig=core.single(objects,'ARMATURE');rig.data.pose_position='REST'
    surface=owner.donor_surface([base]);base.hide_render=True
    tex=sources/'Rigs-r01'/('Meshy_AI_Bald_Armored_Sentinel_20261022_animate_ccbfacf2' if sex=='Female' else 'Meshy_AI_Azure_Sentinel_20261022_animate_e3c3a265')
    try:
        piece=core.clone_mesh(base,sex+'Body')
        core.trim(piece,(0,0,1.525),(0,0,1),remove_below=False)
        core.remove_faces(piece,lambda f:(lambda p:abs(p.x)>.255 and p.z<1.12 or abs(p.x)<.085 and p.z>1.455)(f.calc_center_median()))
        finish(sex+'Body','Body',sex,piece,rig,tex,surface,{'coverage':'Production body uses supplied neck and forearms/hands. Torso/legs/feet are normally covered by modular garments, as in the existing kit. Full converted colant is preserved separately in Bodies, not deleted from source.'},budget=2100)
    except Exception as e:report_failure(sex+'Body',e)
    for kind in ('Top','Pants','Boots','Armor'):
        name=sex+kind
        try:
            imported=core.load(raw[kind]/'Meshy_AI_model.fbx');piece=core.single(imported,'MESH')
            original=[piece.matrix_world@v.co for v in piece.data.vertices]
            if kind=='Top':
                coords=[Vector((p.x*.78,p.y*.76,p.z*.64+1.25)) for p in original]
            elif kind=='Armor':
                coords=[]
                for p in original:
                    z=p.z*1.02+1.265;sx=core.interpolate(z,[(.96,.74),(1.20,.79),(1.56,.84)])
                    shoulder=max(0,min(1,(z-1.37)/.09))*.018
                    coords.append(Vector((p.x*sx+(shoulder if p.x>0 else -shoulder),p.y*(.95 if abs(p.x)<.28 else 1.15),z)))
            elif kind=='Pants':
                lo=min(p.z for p in original);hi=max(p.z for p in original);coords=[]
                for p in original:
                    z=core.interpolate(p.z,[(lo,.145),(-.035,.56),(hi,1.055)])
                    spread=core.interpolate(z,[(.145,.028),(.56,.02),(.86,0),(1.055,0)])
                    depth=core.interpolate(z,[(.145,.06),(.31,.036),(.56,.015),(.85,0),(1.055,0)])
                    depth_scale=1.15 if sex=='Female' and z>.86 else .92
                    coords.append(Vector((p.x+(spread if p.x>0 else -spread),p.y*depth_scale-depth,z)))
            else:
                # Supplied boot is a side-view sculpt: -X toe becomes -Y front.
                coords=[Vector((.10-p.y*.30,p.x*.27-.065,p.z*.34+.17)) for p in original]
            core.freeze(piece,coords,owner)
            if kind=='Pants':
                # Keep the full calf cuff, remove only boot-covered stirrup tips.
                core.trim(piece,(0,0,.27),(0,0,1),remove_below=True)
            if kind=='Boots':
                other=core.clone_mesh(piece,'LeftBoot.Candidate')
                for v in other.data.vertices:v.co.x=-v.co.x
                bm=bmesh.new();bm.from_mesh(other.data);bmesh.ops.reverse_faces(bm,faces=list(bm.faces));bm.to_mesh(other.data);bm.free();other.data.update()
                owner.select_only([piece,other],piece);bpy.ops.object.join()
            fit=fit_outside(piece,surface,margin=.008,max_shift=.060,outer_gap=.045,visible_seams_only=kind in ('Armor','Top','Pants'))
            finish(name,kind,sex,piece,rig,raw[kind],surface,fit,budget={'Top':1600,'Pants':950,'Boots':600,'Armor':1450}[kind])
        except Exception as e:report_failure(name,e)
    # Heads are interchangeable, with the same game42 rest on both anatomies.
    if sex=='Female':
        for face in ('Oval','Narrow'):
            name='Face'+face
            try:
                piece=core.single(core.load(raw[face]/'Meshy_AI_model.fbx'),'MESH')
                coords=[Vector((p.x*.32,p.y*.32,p.z*.32+1.65)) for p in (piece.matrix_world@v.co for v in piece.data.vertices)]
                core.freeze(piece,coords,owner)
                # The lower neck is fitted to the body; facial features are not shrinkwrapped.
                tree=core.nearest_tree([base]);changes=[]
                for v in piece.data.vertices:
                    if v.co.z<1.535:
                        hit,normal,_,dist=tree.find_nearest(v.co);weight=1-max(0,min(1,(v.co.z-1.50)/.035))
                        target=hit+normal*.002;changes.append((target-v.co).length*weight);v.co=v.co.lerp(target,weight)
                rects=[];uv=piece.data.uv_layers.active
                for poly in piece.data.polygons:
                    p=sum((piece.data.vertices[i].co for i in poly.vertices),Vector())/len(poly.vertices)
                    if .022<abs(p.x)<.072 and 1.657<p.z<1.705 and p.y<-.045:
                        values=[uv.data[i].uv for i in poly.loop_indices]
                        rects.append({'x':min(v.x for v in values),'y':min(v.y for v in values),'w':max(v.x for v in values)-min(v.x for v in values),'h':max(v.y for v in values)-min(v.y for v in values)})
                finish(name,'Face','Both',piece,rig,raw[face],surface,{'maxNeckShiftMeters':max(changes) if changes else 0,'facialProjection':'Only lower neck fitted. Face/eye shape and source UVs retained.'},budget=1250,morph=False,eye_rects=rects)
            except Exception as e:report_failure(name,e)

# Isolate hair by provided texture chroma/luminance, then drop tiny eye/brow islands.
try:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    piece=core.single(core.load(raw['Hair']/'Meshy_AI_model.fbx'),'MESH')
    coords=[piece.matrix_world@v.co for v in piece.data.vertices];core.freeze(piece,coords,owner)
    tex_path=next(raw['Hair'].glob('*_texture.png'));image=bpy.data.images.load(str(tex_path))
    pixels=array.array('f',[0])*(image.size[0]*image.size[1]*4);image.pixels.foreach_get(pixels)
    bm=bmesh.new();bm.from_mesh(piece.data);uv=bm.loops.layers.uv.active
    def is_hair(face):
        p=face.calc_center_median()
        # The source is a full head. Keep its existing crown/back scalp surface
        # as a hair cap, including warm/noisy texels that color segmentation
        # alone removed. Front facial/neck geometry remains excluded.
        if p.z>.28 or p.y>.08 and p.z>-.08:return True
        t=sum((loop[uv].uv for loop in face.loops),Vector((0,0)))/len(face.loops)
        x=max(0,min(image.size[0]-1,int(t.x*image.size[0])));y=max(0,min(image.size[1]-1,int(t.y*image.size[1])))
        i=(y*image.size[0]+x)*4;r,g,b=pixels[i:i+3]
        return (.2126*r+.7152*g+.0722*b)<.80 and max(r,g,b)-min(r,g,b)<.13
    bmesh.ops.delete(bm,geom=[f for f in bm.faces if not is_hair(f)],context='FACES')
    seen=set();small=[]
    for face in bm.faces:
        if face in seen:continue
        component=[];stack=[face];seen.add(face)
        while stack:
            f=stack.pop();component.append(f)
            for edge in f.edges:
                for neighbor in edge.link_faces:
                    if neighbor not in seen:seen.add(neighbor);stack.append(neighbor)
        if len(component)<30:small.extend(component)
    if small:bmesh.ops.delete(bm,geom=small,context='FACES')
    bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS')
    bm.to_mesh(piece.data);bm.free();piece.data.update();del pixels
    print('HAIR_EXTRACTED_POLYGONS',len(piece.data.polygons),flush=True)
    if len(piece.data.polygons)<300:raise RuntimeError('Hair extraction too small; inspect threshold, do not admit')
    for v in piece.data.vertices:v.co=Vector((v.co.x*.346,v.co.y*.346,v.co.z*.32+1.672-1.70))
    head_trees=[]
    for face_name in ('FaceOval','FaceNarrow'):
        imported=core.load(output/face_name/(face_name+'.fbx'))
        head_trees.append(core.nearest_tree([o for o in imported if o.type=='MESH' and o.name.endswith('LOD0')]))
    crown_shifts=[]
    for vertex in piece.data.vertices:
        p=vertex.co+Vector((0,0,1.70));radius=Vector((p.x,p.y,0)).length
        if radius<.001 or not(p.z>1.74 or p.y>0 and p.z>1.60):continue
        direction=Vector((p.x,p.y,0)).normalized();required=radius
        for tree in head_trees:
            hit,normal,face,distance=tree.ray_cast(Vector((0,0,p.z)),direction,.30)
            if hit is not None:required=max(required,distance+.018)
        shift=required-radius;crown_shifts.append(shift)
        vertex.co+=direction*shift
    piece.data.update()
    piece.name=piece.data.name='HairAsymmetric'
    levels,stats=core.lods(piece,None,owner,ratios=(1,.56,.30),budget=900)
    folder=output/'HairAsymmetric';folder.mkdir();fbx=folder/'HairAsymmetric.fbx';core.export(fbx,levels,levels[0],owner)
    entry={'name':'HairAsymmetric','kind':'Hair','sex':'Both','fbx':str(fbx),'sha256':core.digest(fbx),'textureFolder':str(raw['Hair']),
        'textureSha256':{p.name:core.digest(p) for p in raw['Hair'].glob('*.png')},'lods':stats,'morphs':[],
        'fit':{'pivot':'Existing Head socket anchor1.70m','scalpEnvelopeMarginMeters':.018,'maxCrownShiftMeters':max(crown_shifts) if crown_shifts else 0,'extraction':'Provided color texture neutral dark faces plus existing crown/back cap. Front face/neck removed; components below30faces removed. Crown projected outside both supplied heads. Native inspection required; not a second head.'},'eyeUVRects':[],
        'approval':'PENDING native head/face/hair overlap/LOD/material review'}
    manifest['parts'].append(entry);save_manifest();print('HAIR_PREPARED',stats,flush=True)
except Exception as e:report_failure('HairAsymmetric',e)
if manifest['failures']:raise RuntimeError(str(len(manifest['failures']))+' candidates need refit; see prepared.json')
print('ALL_HERO_PARTS_PREPARED',len(manifest['parts']),flush=True)
