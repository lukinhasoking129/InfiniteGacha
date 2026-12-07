"""Author poses on the existing Goblin deform rig. No source writes or gameplay."""
import bpy, math
from mathutils import Vector, Quaternion, Matrix
PI=math.pi
def v(x): return Vector(x)
def smooth(x): x=max(0,min(1,x)); return x*x*(3-2*x)
def lerp(a,b,t): return a+(b-a)*t
def curve(t,keys):
    if t<=keys[0][0]:return keys[0][1]
    for (a,x),(b,y) in zip(keys,keys[1:]):
        if t<=b:return lerp(x,y,smooth((t-a)/(b-a)))
    return keys[-1][1]
def vec_curve(t,keys):
    return v([curve(t,[(k,p[i]) for k,p in keys]) for i in range(3)])
def qaxis(axis,degrees):return Quaternion(v(axis),math.radians(degrees))

class GoblinRig:
    def __init__(self,armature):
        self.a=armature
        self.rest={b.name:b.matrix_local.copy() for b in armature.data.bones}
        self.ankles={'R':self.rest['Bone_007'].translation.copy(),'L':self.rest['Bone_012'].translation.copy()}
        self.root=self.rest['Bone_000'].translation.copy()
        self.max_error=0.
        for p in armature.pose.bones:p.rotation_mode='QUATERNION'
    def update(self):bpy.context.view_layer.update()
    def rotate(self,name,q):
        p=self.a.pose.bones[name];m=p.matrix.copy();o=m.translation.copy()
        p.matrix=Matrix.Translation(o)@q.to_matrix().to_4x4()@Matrix.Translation(-o)@m
        self.update()
    def orientation(self,name,q):
        p=self.a.pose.bones[name];p.matrix=Matrix.LocRotScale(p.head.copy(),q,v((1,1,1)));self.update()
    def aim(self,name,target):
        p=self.a.pose.bones[name]
        direction=v(target)-p.head
        current=p.tail-p.head
        if direction.length>1e-8:self.rotate(name,current.rotation_difference(direction))
    def solve(self,upper,lower,end,target,pole):
        self.update()
        a=self.a.pose.bones[upper].head.copy();target=v(target)
        l1=(self.rest[lower].translation-self.rest[upper].translation).length
        l2=(self.rest[end].translation-self.rest[lower].translation).length
        d=target-a;length=d.length
        unit=d.normalized()
        length=max(abs(l1-l2)+1e-5,min(length,l1+l2-1e-5))
        adjusted=a+unit*length
        bend=v(pole)-a;bend-=unit*bend.dot(unit)
        if bend.length<1e-6:bend=v((0,-1,0))
        bend.normalize()
        along=(length*length+l1*l1-l2*l2)/(2*length)
        knee=a+unit*along+bend*math.sqrt(max(0,l1*l1-along*along))
        self.aim(upper,knee);self.aim(lower,adjusted)
        self.max_error=max(self.max_error,(self.a.pose.bones[end].head-adjusted).length)
    def pose(self,motion,t):
        for p in self.a.pose.bones:p.matrix_basis=Matrix.Identity(4)
        self.update()
        phase=(t/(32/30))%1 if motion=='Walk' else (t/.6)%1 if motion=='Run' else 0
        run=motion=='Run';loc=motion in ('Walk','Run')
        breath=math.sin(4*PI*phase) if loc else math.sin(2*PI*t/2.4)
        yaw=0.;pitch=3.;roll=0.;dz=-.018+.004*breath
        torso=0.;fall=0.;hit=0.;load=0.;strike=0.
        hands={'R':v((.49,-.19,.94)),'L':v((-.49,-.16,1.02))}
        blade=v((.12,-.34,.93))
        feet={s:p.copy() for s,p in self.ankles.items()}
        if loc:
            pitch=12 if run else 6
            yaw=(4 if run else 3)*math.sin(2*PI*phase)
            roll=(2 if run else 1.3)*math.sin(2*PI*phase)
            dz=(-.065 if run else -.035)+( .04 if run else .012)*math.cos(4*PI*phase)
            torso=-yaw*1.4
            duty=.42 if run else .62
            stride=2.0 if run else 1.05
            for s,shift in [('R',0),('L',.5)]:
                p=(phase+shift)%1
                a=self.ankles[s].copy()
                distance=stride*duty
                if p<duty:
                    a.y+=distance*(p/duty-.5)
                else:
                    u=(p-duty)/(1-duty)
                    # Hermite swing: landing/take-off relative velocity matches stance.
                    m=stride*(1-duty)
                    a.y+=((2*u**3-3*u*u+1)*distance/2+
                          (u**3-2*u*u+u)*m+
                          (-2*u**3+3*u*u)*(-distance/2)+(u**3-u*u)*m)
                    a.z+=(.22 if run else .13)*math.sin(PI*u)**1.25
                feet[s]=a
            swing=math.sin(2*PI*phase)
            hands['R']=v((.53,-.16+(.11 if run else .045)*swing,.94+(.035 if run else .012)*math.cos(2*PI*phase)))
            hands['L']=v((-.5,-.18-(.18 if run else .11)*swing,.98+(.04 if run else .015)*math.cos(2*PI*phase+PI)))
            blade=v((.18,-.5,.85)) if run else v((.14,-.36,.92))
        if motion=='SwordSlash':
            u=max(0,min(1,t/1.2))
            yaw=curve(u,[(0,0),(.27,24),(.48,-24),(.62,-28),(1,0)])
            pitch=curve(u,[(0,3),(.27,0),(.48,12),(.65,10),(1,3)])
            dz=curve(u,[(0,-.018),(.27,-.055),(.48,-.07),(.75,-.045),(1,-.018)])
            torso=curve(u,[(0,0),(.27,11),(.48,-13),(.72,-7),(1,0)])
            hands['R']=vec_curve(u,[(0,(.49,-.19,.94)),(.24,(.58,.01,1.27)),(.37,(.5,-.26,1.33)),(.50,(.13,-.56,1.04)),(.65,(-.08,-.46,.82)),(.83,(.30,-.25,.88)),(1,(.49,-.19,.94))])
            blade=vec_curve(u,[(0,(.12,-.34,.93)),(.24,(.25,.18,.95)),(.37,(.28,-.48,.83)),(.5,(-.45,-.76,-.40)),(.65,(-.7,-.45,-.28)),(.83,(.1,-.6,.8)),(1,(.12,-.34,.93))])
            hands['L']=vec_curve(u,[(0,(-.49,-.16,1.02)),(.27,(-.51,-.08,1.1)),(.5,(-.51,.02,1.03)),(.72,(-.48,-.04,1.0)),(1,(-.49,-.16,1.02))])
            feet['L'].y-=.10*math.sin(PI*u)**2
            feet['R'].y+=.035*math.sin(PI*u)**2
        if motion=='Hit':
            hit=curve(t/.7,[(0,0),(.16,1),(.4,.7),(1,0)])
            pitch-=hit*16;yaw=hit*7;dz-=hit*.035;torso=hit*4
            hands['R']+=v((.04,.10,-.035))*hit
            hands['L']+=v((-.02,.12,.02))*hit
            blade=v((.12,-.34+.28*hit,.93))
        if motion=='Collapse':
            u=max(0,min(1,t/1.8))
            fall=smooth((u-.27)/.64)
            pitch=curve(u,[(0,3),(.22,19),(.47,29),(.8,8),(1,8)])
            roll=fall*81
            yaw=curve(u,[(0,0),(.5,-8),(1,-13)])
            dz=curve(u,[(0,-.018),(.25,-.16),(.52,-.30),(1,-.46)])
            torso=curve(u,[(0,0),(.3,8),(1,-12)])
            # Limb articulation begins before the body settles to its side.
            hands['R']=vec_curve(u,[(0,(.49,-.19,.94)),(.3,(.53,-.22,.72)),(.6,(.67,-.14,.24)),(1,(.76,-.12,.16))])
            hands['L']=vec_curve(u,[(0,(-.49,-.16,1.02)),(.4,(-.32,-.35,.66)),(1,(.15,-.3,.38))])
            blade=v((.28,-.9,.13))
        root_q=qaxis((0,0,1),yaw)@qaxis((1,0,0),pitch)@qaxis((0,1,0),roll)
        self.a.pose.bones['Bone_000'].matrix=Matrix.LocRotScale(self.root+v((.008*math.sin(2*PI*phase) if loc else 0,0,dz)),root_q@self.rest['Bone_000'].to_quaternion(),v((1,1,1)))
        self.update()
        self.rotate('Bone_004',qaxis((1,0,0),1.2*breath))
        self.rotate('Bone_003',qaxis((0,0,1),torso*.55))
        self.rotate('Bone_002',qaxis((0,0,1),torso*.45))
        self.rotate('Bone_015',qaxis((1,0,0),-pitch*.4)@qaxis((0,0,1),-yaw*.45))
        for s,ids in [('R',('Bone_009','Bone_008','Bone_007')),('L',('Bone_014','Bone_013','Bone_012'))]:
            target=feet[s]
            if fall:
                local=self.ankles[s]-self.root
                target=target.lerp(self.root+v((0,0,dz))+root_q@(local+v((0,-.12,.12 if s=='L' else .03))),fall)
            self.solve(*ids,target,v(((.35 if s=='R' else -.35),-.7,.43)))
            footq=(Quaternion().slerp(root_q,fall) if fall else Quaternion())@self.rest[ids[2]].to_quaternion()
            self.orientation(ids[2],footq)
        for s,ids in [('R',('Bone_020','Bone_019','Bone_018')),('L',('Bone_025','Bone_024','Bone_023'))]:
            self.solve(*ids,hands[s],v(((.9 if s=='R' else -.9),.24,.93)))
            direction=blade.normalized() if s=='R' else v((-.05,-.35,.94)).normalized()
            # Keep the existing wrist/palm topology; calibrated prop lives outside export.
            self.orientation(ids[2],v((0,0,1)).rotation_difference(direction)@self.rest[ids[2]].to_quaternion())
        # Modest finger curl around the owned sword. No weight or mesh edits.
        for chain in [(29,28,27),(35,34,33),(38,37,36),(44,43,42)]:
            for idx,n in enumerate(chain):
                self.rotate('Bone_%03d'%n,qaxis((1,0,0),[16,25,18][idx]))
        self.update()
        return dict(motion=motion,time=t,phase=phase,fall=fall)
    def key(self,frame):
        if frame==1:self.previous_quaternions={}
        for p in self.a.pose.bones:
            q=p.rotation_quaternion.copy();q.normalize()
            previous=self.previous_quaternions.get(p.name)
            if previous is not None and previous.dot(q)<0:q.negate()
            p.rotation_quaternion=q
            self.previous_quaternions[p.name]=q.copy()
            p.keyframe_insert('location',frame=frame,group=p.name)
            p.keyframe_insert('rotation_quaternion',frame=frame,group=p.name)
            p.keyframe_insert('scale',frame=frame,group=p.name)
