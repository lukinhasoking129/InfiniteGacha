"""Goblin revision: anatomical wrist, forward gaze and supported forward collapse.

Only pose transforms are authored; native rig/weights/geometry stay unchanged.
"""
import bpy, math, importlib.util
from pathlib import Path
from mathutils import Vector, Quaternion, Matrix
_spec=importlib.util.spec_from_file_location('goblin_v112_base',Path(__file__).parents[1]/'GoblinV112'/'motion.py')
_base=importlib.util.module_from_spec(_spec);_spec.loader.exec_module(_base)
v=_base.v;smooth=_base.smooth;curve=_base.curve;vec_curve=_base.vec_curve;qaxis=_base.qaxis;PI=math.pi

class GoblinRig(_base.GoblinRig):
    def __init__(self,armature):
        super().__init__(armature)
        self.max_wrist_angle_change=0.;self.max_ground_correction=0.
        self.guard_twist=0.;self.twist_override=None;self.remember_guard=False
        self.body=[o for o in bpy.context.scene.objects if o.type=='MESH' and o.name.startswith('Goblin_LOD')]

    def forearm_hand(self,side,target,pole,blade=None):
        ids=('Bone_020','Bone_019','Bone_018') if side=='R' else ('Bone_025','Bone_024','Bone_023')
        self.solve(*ids,target,pole)
        lower=self.a.pose.bones[ids[1]]
        rest_direction=(self.rest[ids[2]].translation-self.rest[ids[1]].translation).normalized()
        direction=(lower.tail-lower.head).normalized()
        delta=rest_direction.rotation_difference(direction)
        if blade is not None:
            # The source hand curls around the rest X axis, not the old Z prop axis.
            # Twist the forearm and hand together; never kink the wrist to aim a prop.
            mapped=delta@v((1,0,0));wanted=v(blade).normalized()
            a=mapped-direction*mapped.dot(direction);b=wanted-direction*wanted.dot(direction)
            if a.length>1e-6 and b.length>1e-6:
                a.normalize();b.normalize()
                twist=math.atan2(direction.dot(a.cross(b)),max(-1,min(1,a.dot(b))))
                if self.remember_guard:self.guard_twist=twist
                if self.twist_override is not None:twist=self.twist_override
                delta=Quaternion(direction,twist)@delta
        self.orientation(ids[1],delta@self.rest[ids[1]].to_quaternion())
        self.orientation(ids[2],delta@self.rest[ids[2]].to_quaternion())
        before=rest_direction.angle(self.rest[ids[2]].to_3x3().col[1])
        after=direction.angle(self.a.pose.bones[ids[2]].matrix.to_3x3().col[1])
        self.max_wrist_angle_change=max(self.max_wrist_angle_change,abs(after-before))
        # Existing phalanges only; local grip curl follows the hand orientation.
        chains=[(29,28,27),(32,31,30),(35,34,33)] if side=='R' else [(38,37,36),(41,40,39),(44,43,42)]
        for chain in chains:
            for n in chain:self.a.pose.bones['Bone_%03d'%n].matrix_basis=Matrix.Identity(4)
        self.update()
        for chain in chains:
            for i,n in enumerate(chain):
                self.rotate('Bone_%03d'%n,Quaternion(delta@v((1,0,0)),math.radians(([32,58,42] if side=='R' else [5,9,7])[i])))

    def body_floor(self):
        self.update();dg=bpy.context.evaluated_depsgraph_get()
        lowest={n:1e9 for n in ('core','Rleg','Lleg','Rarm','Larm')}
        for obj in self.body:
            ev=obj.evaluated_get(dg);mesh=ev.to_mesh()
            names={g.index:g.name for g in obj.vertex_groups}
            for original,x in zip(obj.data.vertices,mesh.vertices):
                n=int(names[max(original.groups,key=lambda g:g.weight).group].split('_')[-1])
                group='Rleg' if 5<=n<=9 else 'Lleg' if 10<=n<=14 else 'Rarm' if 17<=n<=20 or 27<=n<=35 else 'Larm' if 22<=n<=25 or 36<=n<=44 else 'core'
                lowest[group]=min(lowest[group],(obj.matrix_world@x.co).z)
            ev.to_mesh_clear()
        return lowest

    def pose(self,motion,t):
        for p in self.a.pose.bones:p.matrix_basis=Matrix.Identity(4)
        self.update()
        run=motion=='Run';loc=motion in ('Walk','Run')
        self.remember_guard=motion=='Idle' and t==0
        self.twist_override=None
        if motion=='SwordSlash':
            # Authored roll avoids the projection singularity when blade and
            # forearm directions become parallel during the fast cutting arc.
            self.twist_override=self.guard_twist+math.radians(curve(t/1.2,[(0,0),(.24,-20),(.37,-35),(.53,-85),(.68,-100),(.84,-35),(1,0)]))
        phase=(t/(32/30))%1 if motion=='Walk' else (t/.6)%1 if run else 0
        breath=math.sin(4*PI*phase) if loc else math.sin(2*PI*t/2.4)
        yaw=0.;pitch=3.;roll=0.;dz=-.018+.004*breath;dx=0.;dy=0.;torso=0.;fall=0.
        hands={'R':v((.54,-.18,.80)),'L':v((-.48,-.14,.92))}
        poles={'R':v((.70,.20,.73)),'L':v((-.70,.18,.74))}
        blade=v((.10,-.43,.90));feet={s:p.copy() for s,p in self.ankles.items()}
        if loc:
            pitch=10 if run else 5
            yaw=(4 if run else 3)*math.sin(2*PI*phase);roll=(2 if run else 1.3)*math.sin(2*PI*phase)
            dz=(-.055 if run else -.025)+(.032 if run else .010)*math.cos(4*PI*phase)
            dx=.008*math.sin(2*PI*phase);torso=-yaw*1.4
            duty=.42 if run else .62;stride=2.0 if run else 1.05
            for s,shift in [('R',0),('L',.5)]:
                p=(phase+shift)%1;a=self.ankles[s].copy();a.z+=.028;distance=stride*duty
                if p<duty:a.y+=distance*(p/duty-.5)
                else:
                    u=(p-duty)/(1-duty);m=stride*(1-duty)
                    a.y+=(2*u**3-3*u*u+1)*distance/2+(u**3-2*u*u+u)*m+(-2*u**3+3*u*u)*(-distance/2)+(u**3-u*u)*m
                    a.z+=(.22 if run else .13)*math.sin(PI*u)**1.25
                feet[s]=a
            swing=math.sin(2*PI*phase)
            hands['R']+=v((.015,-(.075 if run else .035)*swing,.014*math.cos(2*PI*phase)))
            hands['L']+=v((-.01,(.16 if run else .09)*swing,.025*math.cos(2*PI*phase+PI)))
            blade=v((.10,-.57,.82)) if run else v((.10,-.43,.90))
        if motion=='SwordSlash':
            u=max(0,min(1,t/1.2))
            yaw=curve(u,[(0,0),(.27,24),(.48,-24),(.62,-28),(1,0)])
            pitch=curve(u,[(0,3),(.27,0),(.48,10),(.65,8),(1,3)])
            dz=curve(u,[(0,-.018),(.27,-.045),(.48,-.055),(.75,-.035),(1,-.018)])
            torso=curve(u,[(0,0),(.27,11),(.48,-13),(.72,-7),(1,0)])
            hands['R']=vec_curve(u,[(0,(.54,-.18,.80)),(.24,(.62,.04,1.16)),(.37,(.57,-.26,1.23)),(.50,(.22,-.56,1.00)),(.65,(.03,-.42,.76)),(.83,(.38,-.25,.76)),(1,(.54,-.18,.80))])
            blade=vec_curve(u,[(0,(.10,-.43,.90)),(.24,(.18,.08,.98)),(.37,(.25,-.40,.87)),(.5,(-.50,-.78,-.30)),(.65,(-.7,-.5,-.15)),(.83,(.05,-.6,.80)),(1,(.10,-.43,.90))])
            hands['L']=vec_curve(u,[(0,(-.48,-.14,.92)),(.27,(-.53,-.06,1.05)),(.5,(-.53,.06,.95)),(.72,(-.49,-.02,.92)),(1,(-.48,-.14,.92))])
            poles['R'].z+=.25*math.sin(PI*u)**2
            feet['L'].y-=.10*math.sin(PI*u)**2;feet['R'].y+=.035*math.sin(PI*u)**2
            for f in feet.values():f.z+=.017*math.sin(PI*u)**2
        if motion=='Hit':
            hit=curve(t/.7,[(0,0),(.16,1),(.4,.7),(1,0)])
            pitch-=hit*13;yaw=hit*7;dz-=hit*.025;torso=hit*4
            hands['R']+=v((.035,.07,.02))*hit;hands['L']+=v((-.02,.08,.04))*hit
        if motion=='Collapse':
            u=max(0,min(1,t/1.8));fall=smooth((u-.25)/.65)
            pitch=curve(u,[(0,3),(.2,16),(.43,35),(.67,56),(.86,65),(1,63)])
            roll=curve(u,[(0,0),(.2,3),(.42,8),(.67,12),(.86,15),(1,13)])
            yaw=curve(u,[(0,0),(.4,-3),(.8,-7),(1,-6)])
            dz=curve(u,[(0,-.018),(.2,-.16),(.43,-.33),(.7,-.46),(.88,-.49),(1,-.48)])
            dx=curve(u,[(0,0),(.25,.01),(.65,.04),(1,.05)])
            torso=curve(u,[(0,0),(.35,5),(.7,-5),(1,-7)])
            hands['R']=vec_curve(u,[(0,(.54,-.18,.80)),(.25,(.57,-.28,.65)),(.5,(.58,-.48,.32)),(.75,(.54,-.60,.22)),(1,(.53,-.60,.21))])
            hands['L']=vec_curve(u,[(0,(-.48,-.14,.92)),(.3,(-.43,-.34,.68)),(.6,(-.38,-.58,.28)),(.85,(-.36,-.61,.20)),(1,(-.36,-.61,.20))])
            poles['R']=vec_curve(u,[(0,(.70,.20,.73)),(.5,(.74,-.15,.25)),(1,(.76,-.28,.20))])
            poles['L']=vec_curve(u,[(0,(-.70,.18,.74)),(.6,(-.66,-.28,.25)),(1,(-.65,-.30,.18))])
            feet['R']=vec_curve(u,[(0,tuple(self.ankles['R'])),(.35,(.34,.40,.18)),(.67,(.38,.70,.18)),(1,(.38,.74,.18))])
            feet['L']=vec_curve(u,[(0,tuple(self.ankles['L'])),(.35,(-.30,.39,.18)),(.65,(-.28,.62,.18)),(1,(-.27,.65,.18))])
            blade=vec_curve(u,[(0,(.10,-.43,.90)),(.45,(.3,-.8,.35)),(.8,(.5,-.85,.05)),(1,(.5,-.86,.04))])
        root_q=qaxis((0,0,1),yaw)@qaxis((1,0,0),pitch)@qaxis((0,1,0),roll)
        self.a.pose.bones['Bone_000'].matrix=Matrix.LocRotScale(self.root+v((dx,dy,dz)),root_q@self.rest['Bone_000'].to_quaternion(),v((1,1,1)))
        self.update()
        self.rotate('Bone_004',qaxis((1,0,0),1.0*breath))
        self.rotate('Bone_003',qaxis((0,0,1),torso*.55));self.rotate('Bone_002',qaxis((0,0,1),torso*.45))
        # Lift anatomical gaze without changing head scale or source bind pose.
        # Local character-right rotates with the falling torso.
        right=root_q@v((1,0,0))
        self.rotate('Bone_016',qaxis(right,-5))
        self.rotate('Bone_015',qaxis(right,-12-pitch*.7)@qaxis((0,0,1),-yaw*.35))
        leg_lift={'R':0.,'L':0.}
        def limbs():
            for s,ids in [('R',('Bone_009','Bone_008','Bone_007')),('L',('Bone_014','Bone_013','Bone_012'))]:
                pole=v(((.35 if s=='R' else -.35),-.7,.43))
                if fall:pole=pole.lerp(v((.35 if s=='R' else -.30,.30,.12)),fall)
                pole.z+=leg_lift[s]
                self.solve(*ids,feet[s],pole)
                footq=self.rest[ids[2]].to_quaternion()
                self.orientation(ids[2],footq)
            self.forearm_hand('R',hands['R'],poles['R'],blade)
            self.forearm_hand('L',hands['L'],poles['L'])
        limbs()
        if motion=='Collapse':
            # Correct body contact then re-solve support limbs, rather than lifting
            # the entire curled pose and leaving both feet/hands hovering.
            for _ in range(5):
                lows=self.body_floor()
                if min(lows.values())>=-.012:break
                if lows['core']<-.012:
                    lift=-.010-lows['core'];self.max_ground_correction=max(self.max_ground_correction,lift)
                    root=self.a.pose.bones['Bone_000'];m=root.matrix.copy();m.translation.z+=lift;root.matrix=m;self.update()
                for s in ('R','L'):
                    if lows[s+'leg']<-.012:
                        lift=-.010-lows[s+'leg'];feet[s].z+=lift;leg_lift[s]+=lift
                    if lows[s+'arm']<-.012:
                        lift=-.010-lows[s+'arm'];hands[s].z+=lift;poles[s].z+=lift
                limbs()
        self.update()
        return dict(motion=motion,time=t,phase=phase,fall=fall)
