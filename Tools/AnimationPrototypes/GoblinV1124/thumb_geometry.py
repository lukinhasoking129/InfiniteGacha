"""Measured thumb/pad placement and interior edge/triangle crossings; no mesh edits."""
import bpy
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.geometry import intersect_ray_tri

def inspect(arm,obj):
    ev=obj.evaluated_get(bpy.context.evaluated_depsgraph_get());mesh=ev.to_mesh()
    mesh.calc_loop_triangles()
    names={g.index:g.name for g in obj.vertex_groups}
    thumb={'Bone_%03d'%n for n in (32,31,30)}
    pad={'Bone_%03d'%n for n in (31,30)}
    fingers={'Bone_%03d'%n for n in (29,28,27,35,34,33)}
    finger_pad={'Bone_%03d'%n for n in (28,27,34,33)}
    def influence(vertex,group):return sum(g.weight for g in vertex.groups if names[g.group] in group)
    weights=[(influence(v,thumb),influence(v,fingers)) for v in obj.data.vertices]
    to_rest=(arm.data.bones['Bone_018'].matrix_local@arm.pose.bones['Bone_018'].matrix.inverted()@
             arm.matrix_world.inverted()@obj.matrix_world)
    points=[to_rest@v.co for v in mesh.vertices]
    centers={}
    for label,group in [('thumbPad',pad),('fingerPads',finger_pad)]:
        pts=[points[v.index] for v in obj.data.vertices if influence(v,group)>.65]
        centers[label]={'count':len(pts),'center':[sum(v[k] for v in pts)/len(pts) for k in range(3)]} if pts else None
    regions=[]
    for i in (0,1):
        tris=[tuple(t.vertices) for t in mesh.loop_triangles if min(weights[k][i] for k in t.vertices)>.25 and sum(weights[k][i] for k in t.vertices)/3>.65]
        regions.append(tris)
    crossed=[];broad=0
    if all(regions):
        trees=[BVHTree.FromPolygons(points,tris,all_triangles=True,epsilon=0.) for tris in regions]
        def crosses(t1,t2):
            for edge,tri in ((t1,t2),(t2,t1)):
                v=[points[k] for k in tri]
                for j in range(3):
                    start,end=points[edge[j]],points[edge[(j+1)%3]]
                    direction=end-start;length=direction.length
                    if length<1e-8:continue
                    direction/=length
                    hit=intersect_ray_tri(v[0],v[1],v[2],direction,start,True)
                    if hit is not None:
                        distance=(hit-start).dot(direction)
                        if 1e-5<distance<length-1e-5:return True
            return False
        for i,j in trees[0].overlap(trees[1]):
            t1,t2=regions[0][i],regions[1][j]
            if set(t1)&set(t2):continue
            broad+=1
            if crosses(t1,t2):crossed.append({'thumbTriangle':i,'fingerTriangle':j,'centerRestHand':[sum(points[k][axis] for k in (*t1,*t2))/6 for axis in range(3)]})
    ev.to_mesh_clear()
    return {'padCentersRestHand':centers,
            'outsideDepthDifference':centers['fingerPads']['center'][1]-centers['thumbPad']['center'][1] if all(centers.values()) else None,
            'regionTriangleCounts':[len(x) for x in regions],'broadPhaseNonAdjacentPairs':broad,
            'interiorThumbFingerCrossings':len(crossed),
            'firstCrossings':crossed[:12],
            'scope':'Weighted regions only, shared-vertex/web triangles excluded; strict interior segment/triangle hits, no coplanar containment or full-hand collision certification.'}
