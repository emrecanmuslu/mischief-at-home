import bpy, sys, math
from mathutils import Vector
glb, png, blend = sys.argv[sys.argv.index('--')+1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=glb)
bpy.context.view_layer.update()
lo=Vector((1e9,)*3); hi=Vector((-1e9,)*3); top=0
for o in bpy.data.objects:
    if o.type=='MESH':
        top+=len(o.data.polygons)
        print('M', o.name, len(o.data.polygons), [m.name for m in o.data.materials if m], [md.type for md in o.modifiers])
        for c in o.bound_box:
            w=o.matrix_world@Vector(c); lo=Vector(map(min,lo,w)); hi=Vector(map(max,hi,w))
    elif o.type=='ARMATURE': print('ARM', o.name, len(o.data.bones), tuple(o.scale))
print('TOPLAM', top, 'SINIR', tuple(round(x,2) for x in lo), tuple(round(x,2) for x in hi), 'ANIM', [a.name for a in bpy.data.actions])
sc=bpy.context.scene; sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=900; sc.render.resolution_y=900
mid=(lo+hi)/2; h=(hi-lo).length
cam=bpy.data.objects.new('K', bpy.data.cameras.new('K')); sc.collection.objects.link(cam); sc.camera=cam
cam.location=mid+Vector((0.35,-1,0.15)).normalized()*h*1.5
cam.rotation_euler=(mid-cam.location).to_track_quat('-Z','Z').to_euler()
w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(0.9,0.87,0.82,1)
l=bpy.data.objects.new('L', bpy.data.lights.new('L','SUN')); sc.collection.objects.link(l); l.data.energy=3; l.rotation_euler=(math.radians(50),0,math.radians(30))
sc.render.filepath=png; bpy.ops.render.render(write_still=True)
bpy.ops.wm.save_as_mainfile(filepath=blend)
