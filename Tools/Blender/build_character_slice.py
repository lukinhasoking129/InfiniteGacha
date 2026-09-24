"""Original modular manhwa character meshes. Blender 4.4, background-safe.

All visible surfaces are authored from cross-sections/patches/curves, not
Blender/Unity stock body primitives. Rerunnable; outputs only the v044 kit.
"""
import bpy, math, json, os, sys, argparse
from mathutils import Vector, Quaternion
from math import sin, cos, pi

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '../..'))
CHAR = os.path.join(ROOT, 'Assets/Art/Characters/Generated')
EQUIP = os.path.join(ROOT, 'Assets/Art/Equipment/Generated')
SOURCE = os.path.join(ROOT, 'Assets/Art/Source/Blender')
for p in (CHAR, EQUIP, SOURCE): os.makedirs(p, exist_ok=True)
SKIN, HAIR, CLOTH, DARK, LEATHER, METAL, GOLD, IRIS, WHITE, INK, LIP, GLOW = range(12)
COLORS = [(0.58,.35,.24),(.045,.026,.018),(.045,.13,.15),(.026,.032,.050),(.12,.052,.023),
          (.40,.48,.53),(.34,.20,.065),(.10,.26,.30),(.60,.58,.49),(.008,.008,.014),(.30,.10,.095),(.05,.38,.43)]
PALETTE = None
stats = {}

class Surface:
    def __init__(self, name):
        self.name=name; self.v=[]; self.f=[]; self.c=[]; self.uv=[]; self.w=[]
    def vertex(self, pos, cat, uv=(0,0), bone='Hips', tone=1):
        self.v.append(tuple(pos)); self.c.append(((cat+.5)/16, tone, 0, 1)); self.uv.append(uv)
        self.w.append({bone:1} if isinstance(bone,str) else dict(bone)); return len(self.v)-1
    def ring(self, points, radii, cat, bone='Hips', sides=16, phase=0, fold=0, caps=True):
        """Loft elliptical sections; coordinates are x,y,z, with -Y forward."""
        start=len(self.v)
        for j,(p,r) in enumerate(zip(points,radii)):
            weights=bone[j] if isinstance(bone,list) else bone
            for k in range(sides):
                a=2*pi*k/sides+phase
                ripple=1+fold*sin(a*5+j*.7)*sin(pi*j/max(1,len(points)-1))
                self.vertex((p[0]+cos(a)*r[0]*ripple,p[1]+sin(a)*r[1]*ripple,p[2]),cat,
                            (k/sides,j/max(1,len(points)-1)),weights)
        for j in range(len(points)-1):
            for k in range(sides):
                a=start+j*sides+k; b=start+j*sides+(k+1)%sides
                self.f.append((a,b,b+sides,a+sides))
        if caps:
            self.f.append(tuple(start+k for k in reversed(range(sides))))
            end=start+(len(points)-1)*sides; self.f.append(tuple(end+k for k in range(sides)))
    def tube(self, points, widths, cat, bone='Hips', sides=8, depth=1):
        start=len(self.v)
        for j,pp in enumerate(points):
            p=Vector(pp)
            tangent=Vector(points[min(j+1,len(points)-1)])-Vector(points[max(0,j-1)])
            tangent.normalize(); axis=tangent.cross(Vector((0,1,0)))
            if axis.length < .01: axis=tangent.cross(Vector((1,0,0)))
            axis.normalize(); second=tangent.cross(axis).normalized()
            for k in range(sides):
                a=k*2*pi/sides; pos=p+axis*cos(a)*widths[j]+second*sin(a)*widths[j]*depth
                self.vertex(pos,cat,(k/sides,j/max(1,len(points)-1)),bone[j] if isinstance(bone,list) else bone)
        for j in range(len(points)-1):
            for k in range(sides):
                a=start+j*sides+k;b=start+j*sides+(k+1)%sides;self.f.append((a,b,b+sides,a+sides))
        self.f.append(tuple(start+k for k in reversed(range(sides))))
        end=start+(len(points)-1)*sides;self.f.append(tuple(end+k for k in range(sides)))
    def patch(self, rows, cat, bone='Chest', tone=1):
        start=len(self.v); cols=len(rows[0])
        for j,row in enumerate(rows):
            for k,p in enumerate(row): self.vertex(p,cat,(k/(cols-1),j/max(1,len(rows)-1)),bone[j] if isinstance(bone,list) else bone,tone)
        for j in range(len(rows)-1):
            for k in range(cols-1):
                a=start+j*cols+k;self.f.append((a,a+1,a+1+cols,a+cols))
    def oval(self, center, rx, rz, cat, bone='Head', bulge=.001, count=24):
        cx,cy,cz=center; start=self.vertex(center,cat,(.5,.5),bone)
        for k in range(count):
            a=2*pi*k/count;self.vertex((cx+rx*cos(a),cy+bulge*sin(a)**2,cz+rz*sin(a)),cat,((cos(a)+1)/2,(sin(a)+1)/2),bone)
        for k in range(count): self.f.append((start,start+1+k,start+1+(k+1)%count))
    def almond(self, center, width, height, side):
        """Curved anime eye aperture, with a lifted outer corner, not a disk."""
        cx,cy,cz=center
        start=self.vertex(center,WHITE,(.5,.5),'Head')
        for k in range(32):
            a=k*2*pi/32;u=cos(a);v=sin(a)*abs(sin(a))**.35
            self.vertex((cx+width*u,cy+.0025*abs(u),cz+height*v+side*u*.003),WHITE,((u+1)/2,(v+1)/2),'Head')
        for k in range(32):self.f.append((start,start+1+k,start+1+(k+1)%32))
    def object(self, rig=None, lod=0):
        mesh=bpy.data.meshes.new(self.name);mesh.from_pydata(self.v,[],self.f);mesh.update()
        obj=bpy.data.objects.new(self.name,mesh);bpy.context.collection.objects.link(obj)
        mesh.materials.append(PALETTE)
        attr=mesh.color_attributes.new(name='Palette',type='FLOAT_COLOR',domain='POINT')
        for i,c in enumerate(self.c):attr.data[i].color=c
        uv=mesh.uv_layers.new(name='UVMap')
        for poly in mesh.polygons:
            poly.use_smooth=True
            for li in poly.loop_indices: uv.data[li].uv=self.uv[mesh.loops[li].vertex_index]
        # Recalculate winding consistently for closed and open modular surfaces.
        bpy.context.view_layer.objects.active=obj;obj.select_set(True)
        bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.mesh.normals_make_consistent(inside=False);bpy.ops.object.mode_set(mode='OBJECT')
        obj.select_set(False)
        if rig:
            for i,weights in enumerate(self.w):
                for name,weight in weights.items():
                    group=obj.vertex_groups.get(name) or obj.vertex_groups.new(name=name);group.add([i],weight,'REPLACE')
            mod=obj.modifiers.new('SharedHumanoidSkin','ARMATURE');mod.object=rig;obj.parent=rig
        return obj

def material():
    mat=bpy.data.materials.new('V044_VertexPalette');mat.use_nodes=True
    nodes=mat.node_tree.nodes;links=mat.node_tree.links;nodes.clear()
    out=nodes.new('ShaderNodeOutputMaterial'); bsdf=nodes.new('ShaderNodeBsdfPrincipled')
    attr=nodes.new('ShaderNodeAttribute');attr.attribute_name='Palette'
    sep=nodes.new('ShaderNodeSeparateColor');links.new(attr.outputs['Color'],sep.inputs['Color'])
    ramp=nodes.new('ShaderNodeValToRGB');ramp.color_ramp.interpolation='CONSTANT'
    for i,c in enumerate(COLORS):
        el=ramp.color_ramp.elements[0] if i==0 else ramp.color_ramp.elements.new(i/16)
        el.position=i/16;el.color=(*c,1)
    links.new(sep.outputs['Red'],ramp.inputs[0])
    # The generated atlas is used by the source material, not just stored unused.
    tex=nodes.new('ShaderNodeTexImage');tex.image=bpy.data.images.load(os.path.join(ROOT,'Assets/Art/ModularCharacters/Textures/CharacterSurfaceAtlas.png'))
    uv=nodes.new('ShaderNodeTexCoord');mapping=nodes.new('ShaderNodeVectorMath');mapping.operation='MULTIPLY';mapping.inputs[1].default_value=(.48,.48,1)
    offset=nodes.new('ShaderNodeVectorMath');offset.operation='ADD';offset.inputs[1].default_value=(.01,.51,0)
    links.new(uv.outputs['UV'],mapping.inputs[0]);links.new(mapping.outputs[0],offset.inputs[0]);links.new(offset.outputs[0],tex.inputs['Vector'])
    mix=nodes.new('ShaderNodeMixRGB');mix.blend_type='MULTIPLY';mix.inputs[0].default_value=.18
    links.new(ramp.outputs['Color'],mix.inputs[1]);links.new(tex.outputs['Color'],mix.inputs[2]);links.new(mix.outputs[0],bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value=.62;links.new(bsdf.outputs[0],out.inputs['Surface']);return mat

def skeleton():
    data=bpy.data.armatures.new('ManhwaHumanoid');obj=bpy.data.objects.new('Rig',data);bpy.context.collection.objects.link(obj)
    bpy.context.view_layer.objects.active=obj;obj.select_set(True);bpy.ops.object.mode_set(mode='EDIT')
    def bone(name,head,tail,parent=None):
        b=data.edit_bones.new(name);b.head=head;b.tail=tail
        if parent:b.parent=data.edit_bones[parent]
    bone('Root',(0,0,0),(0,0,.1))
    bone('Hips',(0,0,.94),(0,0,1.10),'Root')
    bone('Spine',(0,0,1.10),(0,0,1.29),'Hips')
    bone('Chest',(0,0,1.29),(0,0,1.49),'Spine')
    bone('Neck',(0,0,1.49),(0,0,1.62),'Chest')
    bone('Head',(0,0,1.62),(0,0,1.83),'Neck')
    for s,side in ((-1,'Left'),(1,'Right')):
        bone(side+'Shoulder',(s*.025,0,1.47),(s*.18,0,1.47),'Chest')
        bone(side+'UpperArm',(s*.18,0,1.47),(s*.30,-.012,1.19),side+'Shoulder')
        bone(side+'LowerArm',(s*.30,-.012,1.19),(s*.35,-.045,.96),side+'UpperArm')
        bone(side+'Hand',(s*.35,-.045,.96),(s*.36,-.06,.885),side+'LowerArm')
        for finger,offset,length in [('Index',-.023,.062),('Middle',-.006,.07),('Ring',.012,.064),('Little',.028,.052)]:
            bone(side+finger+'Proximal',(s*(.36+offset),-.06,.899),(s*(.36+offset),-.075,.899-length*.5),side+'Hand')
            bone(side+finger+'Distal',(s*(.36+offset),-.075,.899-length*.5),(s*(.36+offset),-.093,.899-length),side+finger+'Proximal')
        bone(side+'ThumbProximal',(s*.328,-.055,.937),(s*.317,-.084,.909),side+'Hand')
        bone(side+'ThumbDistal',(s*.317,-.084,.909),(s*.328,-.102,.891),side+'ThumbProximal')
        bone(side+'UpperLeg',(s*.095,0,.99),(s*.10,-.01,.56),'Hips')
        bone(side+'LowerLeg',(s*.10,-.01,.56),(s*.10,0,.11),side+'UpperLeg')
        bone(side+'Foot',(s*.10,0,.11),(s*.10,-.14,.052),side+'LowerLeg')
        bone(side+'Toes',(s*.10,-.14,.052),(s*.10,-.205,.048),side+'Foot')
    bpy.ops.object.mode_set(mode='OBJECT');obj.select_set(False)
    return obj

def torso_rings(female=False,inflate=0):
    # bottom to top, narrower waist and anatomical upper chest, no sphere torso
    profiles=[(1.00,.139,.087),(1.07,.141,.080),(1.15,.126,.079),(1.25,.149,.097),(1.35,.171,.112),(1.43,.173,.096),(1.48,.143,.075),(1.515,.054,.052)]
    if female:
        profiles=[(1.00,.150,.096),(1.07,.132,.086),(1.15,.108,.076),
                  (1.25,.125,.091),(1.35,.146,.113),(1.43,.147,.091),
                  (1.48,.121,.067),(1.515,.043,.044)]
    else:
        profiles=[(z,x*(1.06 if z>1.28 and z<1.5 else 1),y) for z,x,y in profiles]
    return [(0,-.006,z) for z,x,y in profiles],[(x+inflate,y+inflate) for z,x,y in profiles]

def skin_mesh(female,face_variant=0):
    surf=Surface('Body')
    points,r=torso_rings(female);surf.ring(points,r,SKIN, ['Hips','Hips','Spine','Spine','Chest','Chest','Chest','Neck'],sides=24)
    surf.ring([(0,0,1.48),(0,0,1.54),(0,-.002,1.615)],[(.054,.052),(.047,.049),(.049,.048)],SKIN,'Neck',sides=20)
    # Eight radial rings define jaw, cheeks, brow and cranium. Face has a flattened front arc.
    head=Surface('Face'+str(face_variant));start=0; sides=48
    rings=([(1.590,.015,.043),(1.606,.032,.059),(1.623,.049,.066),
            (1.644,.068,.075),(1.668,.079,.079),(1.695,.082,.083),
            (1.723,.080,.086),(1.75,.077,.083),(1.778,.068,.075),
            (1.799,.045,.059),(1.814,.019,.033),(1.818,.002,.012)] if female else
           [(1.589,.029,.047),(1.608,.055,.064),(1.631,.073,.074),
            (1.653,.081,.081),(1.678,.087,.085),(1.704,.088,.089),
            (1.733,.085,.088),(1.759,.079,.083),(1.783,.068,.075),
            (1.801,.047,.057),(1.813,.020,.034),(1.818,.002,.012)])
    for j,(z,rx,ry) in enumerate(rings):
        for k in range(sides):
            a=k*2*pi/sides;x=cos(a)*rx;y=sin(a)*ry
            if y<0:
                # cheek/nasal planar face instead of a spherical doll head
                y=-ry*(.65*abs(sin(a))+.35*math.sqrt(abs(sin(a))))
                if abs(x)<.018 and 1.644<z<1.705:y-=.008*(1-abs(x)/.018)
            head.vertex((x,y,z),SKIN,(k/sides,j/(len(rings)-1)),'Head')
    for j in range(len(rings)-1):
        for k in range(sides):
            a=j*sides+k;b=j*sides+(k+1)%sides;head.f.append((a,b,b+sides,a+sides))
    head.f.append(tuple(reversed(range(sides))));head.f.append(tuple((len(rings)-1)*sides+k for k in range(sides)))
    # Nose bridge, nostril, mouth and chin planes are explicitly modeled.
    nw=.009 if female else .012;tip=.106 if female else .115
    head.patch([[(-nw,-.084,1.695),(0,-.095,1.698),(nw,-.084,1.695)],
                [(-nw,-.088,1.665),(0,-tip,1.662),(nw,-.088,1.665)],
                [(-nw,-.081,1.656),(0,-.093,1.653),(nw,-.081,1.656)]],SKIN,'Head')
    head.tube([(-.018,-.080,1.637),(-.007,-.084,1.638),(0,-.085,1.637),(.010,-.083,1.637),(.018,-.079,1.638)], [.0006,.001,.001,.001,.0005],LIP,'Head',8,.6)
    head.tube([(-.009,-.081,1.632),(0,-.084,1.631),(.010,-.080,1.632)],[.0007,.0012,.0006],SKIN,'Head',8)
    for s,side in ((-1,'Left'),(1,'Right')):
        head.ring([(s*.080,.005,1.658),(s*.090,.004,1.666),(s*.096,.004,1.682),(s*.091,.006,1.701),(s*.084,.006,1.709)],[(.006,.009),(.010,.013),(.012,.015),(.009,.012),(.003,.006)],SKIN,'Head',16)
        # Slightly slanted almond eye, white inset + iris + lash arc.
        cx=s*(.039 if female else .043);cy=-.085 if female else -.089;cz=1.690 if female else 1.694
        eye_height=.0120 if female else .0097;eye_width=.0255 if female else .025
        head.almond((cx,cy,cz),eye_width,eye_height,s)
        head.oval((cx,cy-.0018,cz),.0086 if female else .0080,eye_height*.91,IRIS,bulge=0,count=32)
        head.oval((cx,cy-.0030,cz+.001),.0030,eye_height*.60,INK,bulge=0,count=20)
        head.oval((cx-.003,cy-.0042,cz+.005),.0028,.0032,WHITE,bulge=0,count=12)
        head.oval((cx+.003,cy-.0040,cz-.005),.0012,.0015,WHITE,bulge=0,count=8)
        lid=[(cx+eye_width*u,cy+.0025*abs(u)-.001,cz+eye_height*max(0,1-u*u)**.675+s*u*.003) for u in (-1,-.65,0,.65,1)]
        head.tube(lid,[.0006,.0015,.0018 if female else .0015,.0015,.0006],INK,'Head',8)
        head.tube([(cx+s*eye_width,cy+.001,cz+.003),(cx+s*.031,cy+.002,cz+.007)], [.0012,.0001],INK,'Head',6)
        if female:head.tube([(cx+s*.024,cy,cz+.005),(cx+s*.033,cy+.003,cz+.010)],[.0016,.0001],INK,'Head',6)
        brow=.0018 if female else .0031
        head.tube([(cx-s*.023,cy+.006,cz+.020),(cx,cy+.003,cz+.025),(cx+s*.024,cy+.006,cz+.024)],[brow*.6,brow,brow*.15],HAIR,'Head',8)
        # Continuous wrist-to-palm loft: no overlapping capped parts at the
        # joint, which previously opened a black seam as the wrist bent.
        hand_width=.92 if female else 1.03
        surf.ring([(s*.36,-.063,.884),(s*.359,-.060,.898),(s*.356,-.051,.926),(s*.35,-.045,.951),(s*.35,-.045,.97),
                   (s*.335,-.036,1.02),(s*.321,-.028,1.11),(s*.3,-.012,1.19),(s*.263,0,1.28),(s*.225,0,1.39),(s*.18,0,1.475)],
                  [(hand_width*.031,.014),(.034*hand_width,.018),(.032*hand_width,.020),(.024,.025),(.026,.029),
                   (.032,.034),(.043,.037),(.039,.036),(.050,.052),(.059,.06),(.063,.065)],SKIN,
                  [side+'Hand',side+'Hand',side+'Hand',{side+'Hand':.8,side+'LowerArm':.2},{side+'Hand':.25,side+'LowerArm':.75},
                   side+'LowerArm',side+'LowerArm',{side+'LowerArm':.5,side+'UpperArm':.5},side+'UpperArm',side+'UpperArm',side+'UpperArm'],24)
        for finger,offset,length in [('Index',-.023,.062),('Middle',-.006,.07),('Ring',.012,.064),('Little',.028,.052)]:
            x=s*(.36+offset);prox=side+finger+'Proximal';dist=side+finger+'Distal';size=.89 if female else 1
            surf.tube([(x,-.060,.913),(x,-.063,.890),(x,-.073,.899-length*.46),(x,-.078,.899-length*.57),
                       (x,-.087,.899-length*.84),(x,-.093,.899-length),(x,-.0935,.896-length)],
                      [v*size for v in (.0095,.009,.0088,.0077,.0065,.0057,.0028)],SKIN,
                      [{side+'Hand':.35,prox:.65},prox,prox,{prox:.45,dist:.55},dist,dist,dist],12,.84)
        surf.tube([(s*.334,-.052,.937),(s*.321,-.066,.925),(s*.317,-.084,.909),(s*.324,-.096,.897),(s*.328,-.102,.891)],
                  [.015,.013,.0105,.008,.005],SKIN,[side+'Hand',side+'ThumbProximal',side+'ThumbProximal',side+'ThumbDistal',side+'ThumbDistal'],12,.83)
    # Six face silhouettes, with all features deformed by the same map.
    # Above the brow the cranium remains compatible with every hairstyle.
    jaw,cheek,chin,eye_slant=(
        (1,1,0,0),(.78,.94,-.008,.0015),(1.17,1.07,.003,-.001),
        (.93,1.08,.005,0),(1.12,.96,-.009,.001),(1.02,1.02,.012,-.0015)
    )[face_variant]
    for i,(x,y,z) in enumerate(head.v):
        lower=max(0,min(1,(1.67-z)/.065));middle=max(0,1-abs(z-1.66)/.055)
        sx=1+(jaw-1)*lower+(cheek-1)*middle
        eye_region=max(0,1-abs(z-1.697)/.033)
        head.v[i]=(x*sx,y,z+chin*lower+eye_slant*eye_region*abs(x)/.043)
    # Every currently supported outfit covers the thorax/upper arms. Keep the
    # authored vertices and weights, but omit fully clothed skin faces from the
    # rendered body. This is a clothing coverage mask, not physics or a new body.
    # Neck, forearms, palms and fingers remain. Bare-torso modules would need
    # their own uncovered body variant rather than displaying this dressed mesh.
    surf.f=[f for f in surf.f if not (1.19<sum(surf.v[n][2] for n in f)/len(f)<1.505)]
    return surf,head

def clothes(female,variant):
    top=Surface('Top'+str(variant));bottom=Surface('Bottom'+str(variant%6))
    boots=Surface('Boots'+str(variant%3));belt=Surface('Belt')
    surf=top;style=variant;variant=variant%3;points,r=torso_rings(female,.009)
    surf.ring(points,r,CLOTH if variant==1 else WHITE,['Hips','Hips','Spine','Spine','Chest','Chest','Chest','Neck'],24,fold=.013)
    if variant in (0,2):
        # Curved shell follows the actual shirt cross sections, with a V opening.
        # Flat three-column patches cut through the shirt under perspective.
        for s in (-1,1):
            rows=[];edge=[]
            p2,r2=torso_rings(female,.023)
            for j in range(7):
                z=p2[j][2];rx,ry=r2[j];opening=(.10,.10,.10,.17,.34,.49,.64)[j]
                rows.append([(s*rx*sin(opening+(pi-opening)*k/12),-.006-ry*cos(opening+(pi-opening)*k/12),z) for k in range(13)])
                edge.append((s*rx*sin(opening),-.010-ry*cos(opening),z))
            binding=['Hips','Hips','Spine','Spine','Chest','Chest','Chest']
            surf.patch(rows,CLOTH,binding)
            surf.tube(edge,[.0025]*len(edge),LEATHER,binding,6)
    for s,side in ((-1,'Left'),(1,'Right')):
        surf.ring([(s*.301,-.012,1.19),(s*.291,-.01,1.22),(s*.261,0,1.3),(s*.222,0,1.40),(s*.18,0,1.475)],
                  [(.051,.047),(.055,.055),(.063,.061),(.07,.071),(.066,.07)],WHITE if variant==0 else DARK,
                  [side+'LowerArm',side+'UpperArm',side+'UpperArm',side+'UpperArm',side+'UpperArm'],20,fold=.07)
        surf.ring([(s*.3,-.012,1.19),(s*.291,-.01,1.235)],[(.054,.048),(.060,.052)],WHITE if variant==0 else CLOTH,side+'UpperArm',20)
        surf=bottom
        # Independent lower slot; all pieces keep the same joint weights.
        surf.ring([(s*.10,.0,.13),(s*.10,0,.23),(s*.10,.008,.38),(s*.10,-.010,.56),(s*.095,0,.7),(s*.09,0,.86),(s*.083,0,1.018)],
                  [(.029,.036),(.035,.041),(.053,.066),(.059,.055),(.073,.082),(.088,.095),(.093,.10)],DARK,
                  [side+'Foot',side+'LowerLeg',side+'LowerLeg',{side+'LowerLeg':.5,side+'UpperLeg':.5},side+'UpperLeg',side+'UpperLeg','Hips'],20,fold=.04)
        if style%6 in (1,4):
            for z in (.70,.74):
                surf.ring([(s*.095,0,z),(s*.095,0,z+.021)],[(.079,.090),(.081,.092)],LEATHER,side+'UpperLeg',16)
        if style%6 in (2,5):
            surf.patch([[(s*.10-.042,-.072,.61),(s*.10+.042,-.072,.61)],
                        [(s*.10-.046,-.084,.55),(s*.10+.046,-.084,.55)],
                        [(s*.10-.039,-.068,.49),(s*.10+.039,-.068,.49)]],LEATHER,side+'LowerLeg')
        for i,v in enumerate(surf.v):
            x,y,z=v
            if x*s>0 and .62<z<.98:
                fullness=(.0,.015,.005,.027,.02,.010)[style%6]*sin((z-.62)/.36*pi)
                surf.v[i]=(x+(x-s*.095)*fullness/.09,y*(1+fullness/.09),z)
        surf=boots
        surf.ring([(s*.10,-.067,.025),(s*.10,-.074,.047),(s*.10,-.079,.077),(s*.10,-.035,.12),(s*.10,0,.175),(s*.10,0,.29)],
                  [(.053,.126),(.054,.131),(.05,.125),(.046,.082),(.043,.052),(.048,.06)],LEATHER,
                  [side+'Foot',side+'Foot',side+'Foot',{side+'Foot':.6,side+'LowerLeg':.4},side+'LowerLeg',side+'LowerLeg'],20,fold=.015)
        surf.ring([(s*.10,-.068,.022),(s*.10,-.068,.044)],[(.055,.131),(.056,.133)],INK,side+'Foot',20)
        surf.ring([(s*.10,0,.264),(s*.10,0,.298)],[(.052,.064),(.056,.067)],LEATHER,side+'LowerLeg',20)
        for i in range(5):
            z=.1+i*.019;foot_weight=max(0,min(1,(.175-z)/.075))
            surf.tube([(s*.10-.030,-.071,z),(s*.10+.031,-.073,z+.011)],[.0025,.0025],GOLD,
                      {side+'Foot':foot_weight,side+'LowerLeg':1-foot_weight},6)
        if style%3==1:
            surf.ring([(s*.1,0,.29),(s*.1,.002,.39)],[(.048,.061),(.057,.073)],LEATHER,side+'LowerLeg',20)
            surf.ring([(s*.1,.002,.36),(s*.1,.002,.395)],[(.061,.077),(.062,.078)],DARK,side+'LowerLeg',20)
        elif style%3==2:
            surf.patch([[(s*.1-.038,-.161,.067),(s*.1,-.198,.067),(s*.1+.038,-.161,.067)],
                        [(s*.1-.041,-.087,.114),(s*.1,-.099,.131),(s*.1+.041,-.087,.114)]],METAL,side+'Foot')
        surf=top
        # Continuous shoulder yoke blends torso and upper-arm weights. A rigid
        # chest patch left a visible triangular seam when the idle pose breathed.
        surf.tube([(s*.085,0,1.454),(s*.137,0,1.458),(s*.184,0,1.444),(s*.23,0,1.405)],
                  [.045,.057,.068,.069],WHITE if variant==0 else DARK,
                  ['Chest',{'Chest':.75,side+'UpperArm':.25},{'Chest':.25,side+'UpperArm':.75},side+'UpperArm'],20,1.04)
        # Turned-down linen lapels.
        if style not in (5,6,9):
            surf.patch([[(s*.014,-.064,1.5),(s*.054,-.051,1.525),(s*.088,-.064,1.492)],
                        [(s*.033,-.084,1.443),(s*.07,-.094,1.456),(s*.107,-.075,1.466)]],WHITE)
    surf=belt
    surf.ring([(0,0,1.052),(0,0,1.089)],[(.173,.122),(.172,.120)],LEATHER,'Hips',32)
    # Belt buckle, button row, gusset seams.
    surf.tube([(-.023,-.116,1.055),(-.024,-.116,1.087),(.024,-.116,1.087),(.024,-.116,1.055),(-.023,-.116,1.055)],[.004]*5,GOLD,'Hips',6)
    surf=top
    for z in (1.14,1.2,1.26,1.32):surf.oval((0,-.122,z),.004,.004,GOLD,'Spine',count=10)
    if style in (1,2,7,8,10,11):
        # Split hanging cloth panels attached to hips; avoid rigid torso-to-knee skin.
        for s in (-1,1):
            surf.patch([[(s*.023,-.117,1.04),(s*.147,-.091,1.04)],
                        [(s*.026,-.133,.89),(s*.165,-.105,.89)],
                        [(s*.029,-.151,.68),(s*.184,-.126,.73)]],CLOTH,['Hips',{'Hips':.65,('Left' if s<0 else 'Right')+'UpperLeg':.35},('Left' if s<0 else 'Right')+'UpperLeg'])
            leg=('Left' if s<0 else 'Right')+'UpperLeg'
            surf.tube([(s*.027,-.122,1.03),(s*.030,-.140,.9),(s*.032,-.156,.68),(s*.182,-.132,.731)], [.0028]*4,GOLD,['Hips',{'Hips':.65,leg:.35},leg,leg],6)
    if style in (3,4):
        material=WHITE if style==3 else LEATHER
        surf.patch([[(-.075,-.133,1.36),(.075,-.133,1.36)],
                    [(-.13,-.128,1.11),(.13,-.128,1.11)],
                    [(-.16,-.148,.91),(.16,-.148,.91)]],material,['Chest','Spine','Hips'])
        for s in (-1,1):
            surf.patch([[(s*.008,-.15,.92),(s*.16,-.15,.92)],
                        [(s*.012,-.17,.67),(s*.175,-.16,.70)]],material,['Hips',('Left' if s<0 else 'Right')+'UpperLeg'])
            surf.tube([(s*.075,-.136,1.36),(s*.070,-.076,1.49),(s*.075,.06,1.47)], [.012]*3,LEATHER,'Chest',6)
    if style in (5,6,9):
        surf.ring([(0,0,1.455),(0,0,1.515),(0,0,1.55)],[(.155,.12),(.09,.085),(.068,.067)],CLOTH,['Chest','Chest','Neck'],24,fold=.04,caps=False)
    if style>=6:
        for s,side in ((-1,'Left'),(1,'Right')):
            for z in (1.27,1.33):
                x=s*(.275 if z<1.3 else .25)
                surf.ring([(x,0,z),(x,0,z+.015)],[(.067,.065),(.067,.065)],LEATHER,side+'UpperArm',16)
        if style in (7,9,11):
            surf.patch([[(-.12,.078,1.45),(0,.14,1.48),(.12,.078,1.45)],
                        [(-.20,.17,1.20),(0,.19,1.20),(.20,.17,1.20)],
                        [(-.22,.21,1.00),(0,.23,.97),(.22,.21,1.00)]],CLOTH,['Chest','Spine','Hips'])
    return top,bottom,boots,belt

def armor_lining(female):
    """Close fitting underlayer: no external vest, buttons or collar under plate."""
    surf=Surface('TopLining');points,r=torso_rings(female,.005)
    surf.ring(points,r,DARK,['Hips','Hips','Spine','Spine','Chest','Chest','Chest','Neck'],24,caps=False)
    for s,side in ((-1,'Left'),(1,'Right')):
        surf.ring([(s*.30,-.012,1.19),(s*.263,0,1.28),(s*.225,0,1.39),(s*.18,0,1.475)],
                  [(.047,.044),(.058,.060),(.067,.068),(.071,.073)],CLOTH,
                  [{side+'LowerArm':.5,side+'UpperArm':.5},side+'UpperArm',side+'UpperArm',side+'UpperArm'],24,fold=.008,caps=False)
        surf.tube([(s*.085,0,1.454),(s*.137,0,1.458),(s*.184,0,1.444),(s*.23,0,1.405)],
                  [.038,.048,.060,.060],CLOTH,
                  ['Chest',{'Chest':.75,side+'UpperArm':.25},{'Chest':.25,side+'UpperArm':.75},side+'UpperArm'],16)
    return surf

def armour(female):
    surf=Surface('ArmorHeavy');factor=.91 if female else 1
    # Cuirass: front center ridge, shaped side panels and an actual back shell.
    for s in (-1,1):
        surf.patch([[(0,-.12,1.145),(s*.117*factor,-.096,1.15),(s*.132*factor,-.044,1.17)],
                    [(0,-.139,1.24),(s*.14*factor,-.110,1.25),(s*.155*factor,-.035,1.27)],
                    [(0,-.157,1.35),(s*.15*factor,-.127,1.36),(s*.18*factor,-.033,1.37)],
                    [(0,-.13,1.42),(s*.11*factor,-.111,1.44),(s*.162*factor,-.028,1.45)],
                    [(0,-.071,1.478),(s*.065*factor,-.069,1.48),(s*.13*factor,-.039,1.48)]],METAL)
        surf.tube([(s*.13*factor,-.043,1.48),(s*.17*factor,-.04,1.38),(s*.149*factor,-.043,1.26),(s*.131*factor,-.05,1.17),(0,-.125,1.139)], [.003]*5,GOLD,'Chest',7)
    surf.tube([(0,-.127,1.145),(0,-.146,1.25),(0,-.164,1.35),(0,-.138,1.42),(0,-.079,1.478)],[.0028]*5,GOLD,'Chest',6)
    # Original split-leaf inlay and recessed seams: readable ornament rather
    # than a uniform white cuirass. No insignia from reference games.
    for side in (-1,1):
        surf.tube([(0,-.164,1.347),(side*.036,-.165,1.372),(side*.064,-.146,1.413),
                   (side*.019,-.151,1.387),(0,-.164,1.347)],[.0024]*5,GOLD,'Chest',6)
        surf.tube([(side*.027,-.156,1.292),(side*.071,-.139,1.307),(side*.097,-.130,1.329)], [.002]*3,DARK,'Chest',6)
    surf.oval((0,-.170,1.36),.008,.014,GLOW,'Chest',count=12)
    surf.patch([[(-.135,.069,1.17),(0,.124,1.17),(.135,.069,1.17)],
                [(-.15,.080,1.30),(0,.139,1.30),(.15,.08,1.30)],
                [(-.147,.077,1.425),(0,.124,1.435),(.147,.077,1.425)],
                [(-.079,.065,1.487),(0,.083,1.497),(.079,.065,1.487)]],METAL)
    surf.tube([(0,.128,1.18),(0,.145,1.30),(0,.13,1.43),(0,.087,1.49)],[.0025]*4,GOLD,'Chest',6)
    surf.ring([(0,0,1.12),(0,0,1.15)],[(.144,.108),(.143,.11)],METAL,'Hips',24)
    for s,side in ((-1,'Left'),(1,'Right')):
        for i in range(3 if s<0 else 2):
            z=1.49-i*.042;x=s*(.19+i*.011)
            surf.ring([(x,0,z-.022),(x,0,z),(x,0,z+.029)],[(.096,.091),(.109,.098),(.081,.079)],METAL,side+'UpperArm',16)
            surf.tube([(x-.078,-.057,z-.013),(x,-.095,z-.019),(x+.078,-.057,z-.013)],[.003]*3,GOLD,side+'UpperArm',6)
        surf.ring([(s*.35,-.045,.971),(s*.33,-.03,1.057),(s*.319,-.024,1.144)],[(.031,.034),(.048,.047),(.046,.049)],METAL,side+'LowerArm',16)
        surf.ring([(s*.351,-.045,.967),(s*.350,-.045,.982)],[(.034,.038),(.035,.039)],GOLD,side+'LowerArm',16)
        surf.ring([(s*.1,0,.14),(s*.1,.005,.25),(s*.10,.007,.4),(s*.10,-.018,.525)],[(.058,.071),(.067,.078),(.071,.087),(.067,.073)],METAL,side+'LowerLeg',20)
        surf.tube([(s*.10,-.082,.15),(s*.10,-.091,.30),(s*.10,-.094,.42),(s*.10,-.098,.53)],[.0028]*4,GOLD,side+'LowerLeg',6)
        surf.ring([(s*.1,-.017,.505),(s*.1,-.021,.55),(s*.1,-.014,.588)],[(.044,.056),(.067,.068),(.045,.048)],METAL,side+'LowerLeg',16)
    return surf

def flexible_armour(female,medium):
    surf=Surface('ArmorMedium' if medium else 'ArmorLight')
    points,radii=torso_rings(female,.035)
    binding=['Hips','Hips','Spine','Spine','Chest','Chest','Chest','Neck']
    surf.ring(points[:7],radii[:7],LEATHER,binding[:7],24,fold=.04,caps=False)
    def shell_point(z,angle):
        for j in range(1,len(points)):
            if z<=points[j][2]:
                t=(z-points[j-1][2])/(points[j][2]-points[j-1][2])
                rx=radii[j-1][0]*(1-t)+radii[j][0]*t+.007
                ry=radii[j-1][1]*(1-t)+radii[j][1]*t+.007
                return (sin(angle)*rx,-.006-cos(angle)*ry,z)
        raise ValueError('Armor patch outside shell')
    for row in range(4):
        z=1.16+row*.065
        for col in range(7):
            a=-1.2+col*.4+(row%2)*.09
            surf.patch([[shell_point(z,t) for t in (a-.16,a,a+.16)],
                        [shell_point(z+.048,t) for t in (a-.16,a,a+.16)]],
                       METAL if medium else CLOTH,'Spine' if row<2 else 'Chest')
    for s,side in ((-1,'Left'),(1,'Right')):
        surf.tube([(s*.10,-.09,1.44),(s*.16,-.01,1.47),(s*.20,.01,1.43)], [.036,.052,.045],LEATHER,side+'UpperArm',12)
        surf.ring([(s*.346,-.04,.99),(s*.324,-.026,1.12)],[(.036,.042),(.049,.053)],LEATHER,side+'LowerArm',16)
        if medium:surf.ring([(s*.1,0,.25),(s*.1,-.012,.49)],[(.065,.075),(.066,.076)],METAL,side+'LowerLeg',16)
    return surf

def hair(style,female=False):
    surf=Surface('Hair'+str(style));count=22
    # Radial scalp patch has a high hairline at the forehead: the old closed
    # ring covered the eyes like a helmet. Locks have curved five-column volume.
    rows=[]
    for j in range(9):
        t=j/8;row=[]
        for k in range(49):
            a=k*2*pi/48;front=max(0,-sin(a));edge_z=1.68+.073*front
            angle=t*pi*.48
            row.append((cos(a)*.097*sin(angle),.01+sin(a)*.105*sin(angle),1.842-(1.842-edge_z)*(1-cos(angle))))
        rows.append(row)
    surf.patch(rows,HAIR,'Head')
    for i in range(count):
        a=i*2*pi/count;front=sin(a)<-.28
        top=Vector((cos(a)*.033,sin(a)*.040,1.830))
        shoulder=Vector((cos(a)*.107,sin(a)*.112,1.779))
        if front:
            # Side-part, with visible brows and both eyes. Varied pointed tips.
            end_z=1.725+.015*sin(i*1.7)
            shift=.016 if style==1 else -.012
            if style in (2,5,8):end_z+=.035;shift=cos(a)*.014
            if style in (3,6,9):end_z+=.018;shift=cos(a)*.027
            if style in (4,7):end_z+=.013;shift=.024
            end=Vector((cos(a)*.090+shift,-.106-abs(cos(a))*.008,end_z))
        else:
            length=([.055,.19 if female else .12,.025,.115,.055,.024,.16,.07,.035,.24])[style]
            spread=1.22 if style==3 else 1.15 if style==9 else 1
            end=Vector((cos(a)*.104*spread,sin(a)*.088*spread+.018,1.704-length*(.60+.4*max(0,sin(a)))))
        side=Vector((-sin(a),cos(a),0));out=Vector((cos(a),sin(a),.10)).normalized();rows=[]
        for j,t in enumerate((0,.16,.34,.53,.70,.86,1)):
            control=shoulder+out*(.045 if style==3 else .028 if style==9 else .015)
            p=(1-t)**2*top+2*(1-t)*t*control+t*t*end
            width=(.008,.021,.027,.029,.024,.016,.0007)[j]*(1+.10*sin(i*2))
            rows.append([p-side*width,p-side*width*.54+out*.004,p+out*.008,p+side*width*.54+out*.004,p+side*width])
        surf.patch(rows,HAIR,'Head')
    # Distinct authored silhouettes beyond length/color: crest, tied tails,
    # raised bun and side braid. Rooted at scalp/back rather than face.
    if style==2:
        # A swept quiff built from broad, tapering locks, not a vertical pipe.
        for j in range(5):
            x=-.065+j*.024
            surf.tube([(x,-.059,1.80),(x+.005,-.049,1.842),
                       (x+.027,-.010,1.864),(x+.065,.045,1.852)],
                      [.022,.025,.018,.001],HAIR,'Head',10,.55)
    if style==8:
        for j in range(9):
            a=j*2*pi/9
            surf.tube([(cos(a)*.041,sin(a)*.040,1.817),
                       (cos(a)*.069,sin(a)*.065,1.848),
                       (cos(a)*.122,sin(a)*.114,1.862+.016*sin(j*2))],
                      [.032,.025,.001],HAIR,'Head',10,.6)
    if style in (4,7):
        if style==4:
            surf.tube([(0,.09,1.76),(0,.145,1.77),(.02,.18,1.68),(.03,.17,1.56),(.045,.185,1.49)], [.030,.034,.033,.026,.002],HAIR,'Head',16)
        else:
            for side in (-1,1):
                surf.tube([(side*.075,.07,1.76),(side*.135,.095,1.74),(side*.15,.10,1.62),(side*.17,.1,1.55)], [.02,.027,.024,.001],HAIR,'Head',12)
    if style==5:
        surf.ring([(0,.065,1.80),(0,.075,1.84),(0,.075,1.88),(0,.070,1.90)],[(.022,.024),(.05,.047),(.039,.035),(.001,.001)],HAIR,'Head',24)
    if style==6:
        for strand in range(3):
            pts=[(.096+.012*sin(j*1.7+strand*2*pi/3),.023+.013*cos(j*1.7+strand*2*pi/3),1.68-j*.020) for j in range(10)]
            surf.tube(pts,[.014-j*.0009 for j in range(10)],HAIR,'Head',8)
    return surf

def body_shape_keys(obj):
    """Three compatible body archetypes; identical warp for skin and clothes.
    Preserve face, hands, feet and joint centers. This is anatomy, not scale.
    Applied after LOD simplification so every LOD has matching shape channels.
    """
    if obj.name.startswith(('Face','Hair')):return
    obj.shape_key_add(name='Basis')
    for name,amount in [('Slender',-1),('Powerful',1)]:
        shape=obj.shape_key_add(name=name)
        for v in shape.data:
            x,y,z=v.co; ax=abs(x)
            torso=max(0,1-abs(z-1.32)/.30)*max(0,1-max(0,ax-.18)/.11)
            arm=max(0,1-abs(z-1.28)/.26)*max(0,min(1,(ax-.20)/.10))
            thigh=max(0,1-abs(z-.80)/.25)
            center=(.30 if z<1.3 else .23)*(1 if x>0 else -1)
            v.co.x=x*(1+amount*.12*torso)+(x-center)*amount*.19*arm
            v.co.y=y*(1+amount*(.16*torso+.24*arm+.10*thigh))

def cargo():
    surf=Surface('Cargo')
    surf.ring([(.158,-.042,.905),(.168,-.043,.922),(.168,-.043,.992),(.157,-.043,1.015)],[(.031,.018),(.049,.027),(.048,.025),(.030,.015)],LEATHER,'Hips',12)
    surf.patch([[ (.122,-.067,1.025),(.207,-.067,1.025)],[(.12,-.076,.983),(.206,-.076,.983)],[(.151,-.078,.962),(.181,-.078,.962)]],LEATHER,'Hips')
    surf.oval((.165,-.080,.982),.004,.005,GOLD,'Hips',count=10)
    surf.ring([(-.15,-.066,.941),(-.15,-.066,.951),(-.15,-.066,.985),(-.15,-.066,1.006),(-.15,-.066,1.026)],[(.010,.010),(.022,.020),(.019,.018),(.008,.008),(.008,.008)],GLOW,'Hips',16)
    surf.ring([(-.15,-.066,1.021),(-.15,-.066,1.034)],[(.010,.010),(.009,.009)],LEATHER,'Hips',12)
    return surf

def export_meshes(rig, surfaces, path):
    objects=[rig]
    for surf in surfaces:
        # Shorter anatomical neck; same transform in every head/hair module.
        for i,v in enumerate(surf.v):
            x,y,z=v
            if surf.name.startswith(('Face','Hair')):z-=.040
            elif surf.name=='Body' and z>1.51:z-=min(.04,(z-1.51)*.4)
            surf.v[i]=(x,y,z)
        obj=surf.object(rig);base_name=surf.name;obj.name=base_name+'_LOD0';objects.append(obj)
        for lod,ratio in ((1,.52),(2,.24)):
            clone=obj.copy();clone.data=obj.data.copy();clone.name=base_name+'_LOD'+str(lod);bpy.context.collection.objects.link(clone)
            bpy.context.view_layer.objects.active=clone
            dec=clone.modifiers.new('LOD simplification','DECIMATE');dec.ratio=ratio
            bpy.ops.object.modifier_move_up(modifier=dec.name)
            bpy.ops.object.modifier_apply(modifier=dec.name)
            objects.append(clone)
        for target in objects[-3:]:body_shape_keys(target)
    for o in bpy.context.selected_objects:o.select_set(False)
    for o in objects:o.select_set(True)
    bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=path,use_selection=True,object_types={'MESH','ARMATURE'},add_leaf_bones=False,
        bake_anim=False,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR',use_custom_props=True)
    stats[os.path.basename(path)]={o.name:sum(len(p.vertices)-2 for p in o.data.polygons) for o in objects if o.type=='MESH'}
    return objects

def animation_library(rig):
    # Frame-keyed rig animation, exported as individual actions. No runtime sin-wave limb posing.
    duration={'Idle':90,'Walk':32,'Run':23,'Slash':27,'Thrust':32,'Chop':34,'Smash':43,'Bow':38,'Crossbow':35,'Cast':48,'Guard':45,'Hit':18,'Death':54,'Work':46,'UseItem':45}
    rig.animation_data_create()
    for name,end in duration.items():
        action=bpy.data.actions.new(name);rig.animation_data.action=action
        # Explicit endpoint avoids a hitch where an even-length clip used to
        # end one sampled frame short of its authored neutral/loop pose.
        for frame in sorted(set(range(1,end+1,2))|{end}):
            phase=(frame-1)/(end-1);wave=sin(phase*2*pi)
            for p in rig.pose.bones:p.rotation_mode='XYZ';p.rotation_euler=(0,0,0);p.location=(0,0,0)
            def rot(b,x=0,y=0,z=0):rig.pose.bones[b].rotation_euler=tuple(math.radians(v) for v in (x,y,z))
            def curve(keys):
                for i in range(1,len(keys)):
                    if phase<=keys[i][0]:
                        t=(phase-keys[i-1][0])/(keys[i][0]-keys[i-1][0]);t=t*t*(3-2*t)
                        return keys[i-1][1]*(1-t)+keys[i][1]*t
                return keys[-1][1]
            # Relaxed elbows/wrists instead of a rigid mannequin A-pose.
            for side in ('Left','Right'):
                rot(side+'LowerArm',x=-7);rot(side+'Hand',x=4)
            if name=='Idle':
                rot('Chest',x=wave*.65,y=cos(phase*2*pi)*.45);rot('Head',x=-.8+wave*.45,z=wave*.5)
                rig.pose.bones['Hips'].location.x=wave*.002
                rot('LeftUpperArm',x=1.2+wave*.5);rot('RightUpperArm',x=-1.1-wave*.5)
            if name in ('Walk','Run'):
                amp=21 if name=='Walk' else 36
                for s,side in ((-1,'Left'),(1,'Right')):
                    cycle=(phase+(0 if s<0 else .5))%1;leg_wave=cos(cycle*2*pi)
                    swing=max(0,sin(cycle*2*pi))
                    rot(side+'UpperLeg',x=leg_wave*amp)
                    # Positive local X bends the heel backwards. Negative X
                    # bent the knee forwards (confirmed against bone vectors).
                    rot(side+'LowerLeg',x=3+swing*(34 if name=='Walk' else 64))
                    rot(side+'Foot',x=-leg_wave*8+swing*12)
                    rot(side+'Toes',x=max(0,-sin(cycle*2*pi))*12)
                    rot(side+'UpperArm',x=-leg_wave*amp*.57,z=-s*2)
                    rot(side+'LowerArm',x=-13-swing*(7 if name=='Walk' else 37))
                rig.pose.bones['Hips'].location.z=(1-cos(phase*4*pi))*(.005 if name=='Walk' else .011)
                rot('Hips',y=wave*2.3,z=wave*3);rot('Chest',x=6 if name=='Run' else 1,y=-wave*3,z=-wave*2)
                rot('Head',x=-2 if name=='Run' else 0,y=wave*1.2)
            if name=='Slash':
                lift=curve([(0,-8),(.26,-78),(.40,-110),(.59,-20),(.80,9),(1,-8)])
                twist=curve([(0,0),(.28,-24),(.43,-18),(.62,30),(1,0)])
                rot('RightUpperArm',x=lift,z=curve([(0,0),(.30,-34),(.62,14),(1,0)]))
                rot('RightLowerArm',x=curve([(0,-12),(.30,-65),(.52,-12),(.72,-8),(1,-12)]))
                rot('RightHand',x=curve([(0,0),(.3,-12),(.55,14),(1,0)]))
                # Upright bones use local Y along their length: rotate around
                # Y for torso yaw, not Z (which produced a sideways lean).
                rot('Chest',x=curve([(0,0),(.3,-3),(.62,8),(1,0)]),y=twist)
                rot('Hips',y=twist*.40);rot('Head',y=-twist*.45)
                rot('LeftLowerArm',x=-28);rot('LeftUpperArm',x=-20,z=12)
            if name in ('Thrust','Chop','Smash'):
                heavy=name=='Smash';thrust=name=='Thrust'
                lift=curve([(0,-16),(.32,-40 if thrust else -132 if heavy else -108),(.51,-92 if thrust else -42),(.70,-68 if thrust else 12),(1,-16)])
                twist=curve([(0,0),(.32,-24),(.55,29),(1,0)])
                if thrust:twist*=.22
                rot('RightUpperArm',x=lift,z=-12 if thrust else -24)
                rot('RightLowerArm',x=curve([(0,-25),(.32,-77),(.55,-9),(1,-25)]))
                rot('Chest',x=curve([(0,0),(.32,-5),(.58,13 if heavy else 7),(1,0)]),y=twist)
                rot('Hips',y=twist*.45);rot('Head',y=-twist*.45)
                rot('LeftUpperArm',x=-30,z=16);rot('LeftLowerArm',x=-38)
                if not thrust:
                    # Weight transfer and a deliberate recovery instead of
                    # rotating only the arm on a motionless pair of legs.
                    load=curve([(0,0),(.30,.45),(.57,1),(.78,.5),(1,0)])
                    rot('LeftUpperLeg',x=-5*load);rot('RightUpperLeg',x=7*load)
                    rot('LeftLowerLeg',x=11*load);rot('RightLowerLeg',x=8*load)
                    rig.pose.bones['Hips'].location.z=-.025*load
                    rot('LeftHand',x=15)
            if name in ('Bow','Crossbow'):
                rot('LeftUpperArm',x=-87,z=12);rot('LeftLowerArm',x=-4)
                rot('RightUpperArm',x=-67,z=-35 if name=='Bow' else -12);rot('RightLowerArm',x=-63 if name=='Bow' else -32)
                rot('Chest',y=-10);rot('Head',y=12)
            if name=='Cast':
                rot('RightUpperArm',x=-54-sin(pi*phase)*35);rot('LeftUpperArm',x=-35,z=15);rot('LeftLowerArm',x=-35)
            if name=='Guard':rot('LeftUpperArm',x=-60,z=15);rot('LeftLowerArm',x=-42);rot('RightUpperArm',x=-25);rot('RightLowerArm',x=-42)
            if name=='Hit':
                recoil=curve([(0,0),(.18,1),(.42,.65),(1,0)])
                rot('Chest',x=-16*recoil,z=5*recoil);rot('Head',x=-9*recoil);rot('RightUpperArm',z=-12*recoil)
                rot('Hips',x=4*recoil);rot('LeftLowerLeg',x=8*recoil)
            if name=='Death':
                t=curve([(0,0),(.24,.10),(.62,.9),(.76,1),(1,1)])
                rot('Root',x=-87*t,z=8*t);rig.pose.bones['Root'].location.z=.025*t
                rot('Chest',x=-6*sin(pi*phase));rot('Head',x=10*t);rot('LeftLowerLeg',x=20*t);rot('RightUpperArm',z=-18*t)
            if name=='Work':rot('RightUpperArm',x=-45-30*wave);rot('RightLowerArm',x=-30-25*wave);rot('Chest',x=4+3*wave)
            if name=='UseItem':rot('RightUpperArm',x=-35*sin(pi*phase));rot('RightLowerArm',x=-115*sin(pi*phase));rot('Head',x=-8*sin(pi*phase))
            for p in rig.pose.bones:
                p.keyframe_insert('rotation_euler',frame=frame,group=p.name);p.keyframe_insert('location',frame=frame,group=p.name)
        action.use_fake_user=True
    rig.animation_data.action=None
    for p in rig.pose.bones:p.rotation_euler=(0,0,0);p.location=(0,0,0)
    for o in bpy.context.selected_objects:o.select_set(False)
    rig.select_set(True);bpy.context.view_layer.objects.active=rig
    bpy.ops.export_scene.fbx(filepath=os.path.join(ROOT,'Assets/Art/Animations/ManhwaMotion.fbx'),use_selection=True,
        object_types={'ARMATURE'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
        bake_anim_simplify_factor=.3,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS')

def weapons():
    for item_index,name in enumerate(('Blade','Bow','Crossbow','Staff','Shield','Spear','Axe','Hammer')):
        s=Surface(name)
        if name=='Blade':
            s.ring([(0,0,-.15),(0,0,-.13),(0,0,.015)],[(.022,.021),(.017,.016),(.017,.016)],LEATHER,sides=12)
            s.tube([(-.13,0,.02),(-.07,0,.005),(0,0,.018),(.07,0,.005),(.13,0,.02)],[.012]*5,GOLD,sides=8)
            s.ring([(0,0,.03),(0,0,.10),(0,0,.67),(0,0,.82)],[(.029,.011),(.033,.010),(.023,.008),(.0005,.0005)],METAL,sides=4,phase=0)
            s.ring([(0,0,-.185),(0,0,-.163),(0,0,-.14)],[(.014,.015),(.024,.024),(.013,.014)],GOLD,sides=8)
        elif name=='Bow':
            s.tube([(0,.1,-.51),(0,.055,-.42),(0,-.048,-.25),(0,-.08,-.1),(0,-.081,0),(0,-.08,.1),(0,-.048,.25),(0,.055,.42),(0,.1,.51)],
                   [.009,.018,.022,.023,.025,.023,.022,.018,.009],LEATHER,sides=12,depth=.75)
            s.tube([(0,.10,-.51),(0,.14,0),(0,.10,.51)],[.0018]*3,WHITE,sides=6)
            s.tube([(0,-.084,-.06),(0,-.084,.06)],[.028,.028],DARK,sides=12)
            s.tube([(0,-.32,0),(0,.34,0)],[.004,.004],LEATHER,sides=6)
            s.tube([(0,-.38,0),(0,-.31,0)],[.0001,.012],METAL,sides=4)
        elif name=='Crossbow':
            s.tube([(0,.20,0),(0,.08,0),(0,-.12,0),(0,-.40,0)],[.030,.040,.042,.024],LEATHER,sides=8,depth=.6)
            s.tube([(-.28,-.25,0),(-.2,-.36,0),(0,-.41,0),(.2,-.36,0),(.28,-.25,0)],[.008,.015,.021,.015,.008],METAL,sides=8)
            s.tube([(-.28,-.25,0),(0,-.09,.01),(.28,-.25,0)],[.0018]*3,WHITE,sides=6)
            s.tube([(0,.04,0),(0,.05,-.095)],[.017,.022],LEATHER,sides=8)
            s.tube([(0,-.10,.042),(0,-.49,.042)],[.004,.004],LEATHER,sides=6)
            s.tube([(0,-.52,.042),(0,-.47,.042)],[.001,.013],METAL,sides=4)
        elif name=='Staff':
            s.tube([(0,0,-.73),(0,0,-.68),(0,0,.63),(0,0,.72)],[.01,.018,.025,.03],LEATHER,sides=12)
            s.ring([(0,0,.64),(0,0,.72),(0,0,.81),(0,0,.86)],[(.02,.02),(.046,.046),(.033,.033),(.001,.001)],GLOW,sides=6)
            for x in (-1,1):s.tube([(0,0,.65),(x*.065,0,.72),(x*.048,0,.84)],[.012,.013,.004],GOLD,sides=8)
        elif name in ('Spear','Axe','Hammer'):
            length=.92 if name=='Spear' else .40
            s.tube([(0,0,-length),(0,0,-length+.06),(0,0,length)], [.012,.020,.019],LEATHER,sides=12)
            for z in (-.14,.14):s.ring([(0,0,z),(0,0,z+.027)],[(.024,.024),(.024,.024)],DARK,sides=12)
            if name=='Spear':
                s.ring([(0,0,.90),(0,0,1.00),(0,0,1.13),(0,0,1.36)],[(.025,.02),(.062,.018),(.043,.012),(.001,.001)],METAL,sides=4)
                s.tube([(-.13,0,.98),(0,0,.93),(.13,0,.98)],[.006,.014,.006],GOLD,sides=6)
            elif name=='Axe':
                for y in (-.018,.018):
                    s.patch([[(0,y,.43),(.16,y,.52),(.29,y*.4,.58)],[(0,y,.36),(.17,y,.36),(.33,y*.2,.35)],[(0,y,.28),(.13,y,.22),(.28,y*.4,.15)]],METAL)
                s.tube([(-.105,0,.35),(0,0,.36)],[.025,.032],METAL,sides=8)
                s.ring([(0,0,.24),(0,0,.46)],[(.031,.03),(.03,.03)],GOLD,sides=8)
            else:
                s.tube([(-.17,0,.36),(-.13,0,.36),(.12,0,.36),(.17,0,.36)], [.057,.073,.073,.057],METAL,sides=8)
                for x in (-.14,.14):s.tube([(x-.012,0,.36),(x+.012,0,.36)],[.076,.076],GOLD,sides=8)
                s.ring([(0,0,.27),(0,0,.44)],[(.031,.03),(.032,.03)],DARK,sides=8)
        else:
            s.patch([[(-.22,0,.26),(0,-.032,.31),(.22,0,.26)],
                     [(-.24,0,.05),(0,-.067,.08),(.24,0,.05)],
                     [(-.18,0,-.16),(0,-.048,-.19),(.18,0,-.16)],
                     [(-.025,0,-.31),(0,-.02,-.33),(.025,0,-.31)]],METAL)
            s.tube([(-.22,-.008,.26),(0,-.04,.31),(.22,-.008,.26),(.24,-.008,.05),(.18,-.008,-.16),(0,-.028,-.33),(-.18,-.008,-.16),(-.24,-.008,.05),(-.22,-.008,.26)],[.01]*9,GOLD,sides=6)
            s.tube([(-.06,.02,0),(-.06,.085,0),(.06,.085,0),(.06,.02,0)],[.012]*4,LEATHER,sides=8)
        o=s.object();o.name=name
        for selected in bpy.context.selected_objects:selected.select_set(False)
        o.select_set(True);bpy.context.view_layer.objects.active=o
        bpy.ops.export_scene.fbx(filepath=os.path.join(EQUIP,name+'.fbx'),use_selection=True,object_types={'MESH'},bake_anim=False,
            axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',colors_type='LINEAR')
        stats[name+'.fbx']=sum(len(p.vertices)-2 for p in o.data.polygons)
        o.location.x=item_index*1.4
    bpy.ops.file.pack_all()
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SOURCE,'Equipment-v044.blend'))

def main():
    global PALETTE
    bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
    PALETTE=material();bpy.context.scene.render.fps=30
    for female in (False,True):
        rig=skeleton();rig['kit_version']='0.45.1';rig['adult_heads_ratio']=7.7
        body,head=skin_mesh(female)
        faces=[head]+[skin_mesh(female,i)[1] for i in range(1,6)]
        wardrobe=[clothes(female,i) for i in range(12)]
        surfaces=[body]+faces+[hair(i,female) for i in range(10)]+[w[0] for w in wardrobe]+[w[1] for w in wardrobe[:6]]+[w[2] for w in wardrobe[:3]]+[armor_lining(female),wardrobe[0][3],armour(female),flexible_armour(female,False),flexible_armour(female,True),cargo()]
        label='Female' if female else 'Male'
        objects=export_meshes(rig,surfaces,os.path.join(CHAR,label+'Kit.fbx'))
        if not female:animation_library(rig)
        # Store editable rigged sources with only one outfit/LOD visible.
        for o in objects:
            if o.type=='MESH':o.hide_render=not(o.name.endswith('LOD0') and (o.name.startswith(('Body','Face0_','Cargo','Belt','Boots0_','Bottom0_','Hair1_' if female else 'Hair0_','Top8_' if female else 'Top0_','ArmorHeavy' if female else '__'))))
        bpy.ops.file.pack_all()
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SOURCE,label+'Kit-v044.blend'))
        for o in list(bpy.data.objects):bpy.data.objects.remove(o,do_unlink=True)
        for a in list(bpy.data.actions):bpy.data.actions.remove(a)
    weapons()
    with open(os.path.join(SOURCE,'mesh-budget.json'),'w',encoding='utf8') as f:json.dump(stats,f,indent=2)
    print('V044_KIT_COMPLETE '+json.dumps({k:sum(v.values()) if isinstance(v,dict) else v for k,v in stats.items()}))

if __name__=='__main__':main()
