# Karakter önizleme (2026-12-16): .blend'i açar, bağlama pozunda üç çekim çizer (tam boy, baş yakın, sağ el yakın).
# Üst sıra dokulu, alt sıra düz gri + kenar çizgisi (geometri yoğunluğu görünsün diye wireframe katmanı).
# Çalıştır: blender -b --factory-startup <x.blend> -P karakter_onizle.py -- <cikis_on_eki>
import bpy, sys, math
from mathutils import Vector
OUT = sys.argv[sys.argv.index('--') + 1]
sc = bpy.context.scene
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
for pb in arm.pose.bones: pb.matrix_basis.identity()
arm.data.pose_position = 'REST'
for o in list(bpy.data.objects):
    if o.type in ('CAMERA', 'LIGHT') or (o.type == 'MESH' and not o.name.endswith('_Govde')): o.hide_render = True
g = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('_Govde')][0]
bpy.context.view_layer.update()
def kemik(*adlar):
    for b in arm.data.bones:
        if any(b.name.endswith(a) for a in adlar): return arm.matrix_world @ ((b.head_local + b.tail_local) / 2)
vs = [g.matrix_world @ v.co for v in g.data.vertices]
boy = max(v.z for v in vs) - min(v.z for v in vs)
cekim = {'tam': (Vector((0, 0, boy * 0.5)), boy * 1.05), 'bas': (kemik('Head'), boy * 0.2), 'el': (kemik('RightHand', 'Right_Hand'), boy * 0.12)}
sc.render.engine = 'BLENDER_WORKBENCH'; sc.render.resolution_x = sc.render.resolution_y = 600
sh = sc.display.shading; sh.light = 'STUDIO'; sh.show_cavity = False; sh.show_object_outline = False
cam = bpy.data.objects.new('OnKam', bpy.data.cameras.new('OnKam')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = 'ORTHO'
yon = Vector((0.35, -1, 0.15)).normalized()
wf = None
for kip in ('doku', 'tel'):
    if kip == 'doku': sh.color_type = 'TEXTURE'
    else:
        sh.color_type = 'SINGLE'; sh.single_color = (0.8, 0.8, 0.8)
        wf = g.modifiers.new('Tel', 'WIREFRAME'); wf.thickness = boy * 0.0006; wf.use_replace = False; wf.use_even_offset = False
        wf.material_offset = 0
    for ad, (mer, olc) in cekim.items():
        if mer is None: continue
        cam.location = mer + yon * 5; cam.rotation_euler = (-yon).to_track_quat('-Z', 'Y').to_euler(); cam.data.ortho_scale = olc
        sc.render.filepath = '%s_%s_%s.png' % (OUT, kip, ad); bpy.ops.render.render(write_still=True)
print('[konizle] tamam')
