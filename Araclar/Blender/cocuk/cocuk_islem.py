import bpy, sys, re, os, math
from mathutils import Vector
blend, outdir, png = sys.argv[sys.argv.index('--')+1:]
os.makedirs(outdir, exist_ok=True)
bpy.ops.wm.open_mainfile(filepath=blend)
for n in ['Icosphere','Object_185','Object_187','Object_149','Object_155','Object_161','Object_163','Object_165','Object_167','Object_169','K','L']:
    o=bpy.data.objects.get(n)
    if o: bpy.data.objects.remove(o)
arm=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]
meshes=[o for o in bpy.data.objects if o.type=='MESH']
used=set(g.name for o in meshes for g in o.vertex_groups)
# gövdeyi sadeleştir
body=bpy.data.objects['Object_171']
bpy.context.view_layer.objects.active=body
d=body.modifiers.new('Sade','DECIMATE'); d.ratio=0.45
bpy.ops.object.select_all(action='DESELECT'); body.select_set(True)
# decimate'i armature'dan önce taşı ve uygula
bpy.ops.object.modifier_move_to_index(modifier='Sade', index=0)
bpy.ops.object.modifier_apply(modifier='Sade')
# kemik temizliği
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active=arm
bpy.ops.object.mode_set(mode='EDIT')
eb=arm.data.edit_bones
for b in list(eb):
    if b.name.endswith('_scaleCompensation') and b.name not in used:
        for c in b.children: c.parent=b.parent
        eb.remove(b)
def gerekli(b):
    return b.name in used or any(gerekli(c) for c in b.children)
for b in list(eb):
    if b.name in eb and not gerekli(b): eb.remove(b)
bpy.ops.object.mode_set(mode='OBJECT')
ad={}
for b in arm.data.bones:
    yeni=re.sub(r'_\d+$','',b.name); yeni=re.sub(r'^Boy_','',yeni)
    ad[b.name]=yeni
for eski,yeni in ad.items():
    if yeni not in arm.data.bones: arm.data.bones[eski].name=yeni
print('KEMIK', len(arm.data.bones), sorted(b.name for b in arm.data.bones)[:90])
# birleştir
bpy.ops.object.select_all(action='DESELECT')
meshes=[o for o in bpy.data.objects if o.type=='MESH']
for o in meshes: o.select_set(True)
bpy.context.view_layer.objects.active=body
bpy.ops.object.join(); body.name='Cocuk_Govde'
print('YUZ', len(body.data.polygons), 'malzeme', [m.name for m in body.data.materials])
# poz ve kayıtlı hareketi sıfırla (dışa aktarımda dinlenme pozu = T-poz)
arm.animation_data_clear()
for pb in arm.pose.bones: pb.matrix_basis.identity()
bpy.context.view_layer.update()
# boş ebeveynlerden kurtar, dönüş+ölçeği işle
for o in (arm, body):
    mw=o.matrix_world.copy(); o.parent=None; o.matrix_world=mw
bpy.context.view_layer.update()
if body.parent != arm:
    mw=body.matrix_world.copy(); body.parent=arm; body.matrix_parent_inverse=arm.matrix_world.inverted(); body.matrix_world=mw
for o in [x for x in bpy.data.objects if x.type=='EMPTY']: bpy.data.objects.remove(o)
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); body.select_set(True); bpy.context.view_layer.objects.active=arm
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
bpy.context.view_layer.update()
zs=[(body.matrix_world@v.co).z for v in body.data.vertices]
k=1.05/(max(zs)-min(zs))
arm.scale=(k,k,k); bpy.context.view_layer.update()
bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
bpy.context.view_layer.update()
vs=[body.matrix_world@v.co for v in body.data.vertices]
arm.location.x-=(max(v.x for v in vs)+min(v.x for v in vs))/2
arm.location.y-=(max(v.y for v in vs)+min(v.y for v in vs))/2
arm.location.z-=min(v.z for v in vs)
bpy.ops.object.transform_apply(location=True, rotation=False, scale=False)
bpy.context.view_layer.update()
vs=[body.matrix_world@v.co for v in body.data.vertices]
print('BOY', round(max(v.z for v in vs)-min(v.z for v in vs),3), 'EN', round(max(v.x for v in vs)-min(v.x for v in vs),3), 'body.parent', body.parent.name if body.parent else None, 'mod', [m.object.name for m in body.modifiers if m.type=='ARMATURE'])
for n in ('LeftHand','Head','LeftFoot'): print('KEMIKPOZ', n, tuple(round(x,2) for x in (arm.matrix_world@arm.data.bones[n].head_local)))
# dokular
for m in body.data.materials:
    for n in m.node_tree.nodes:
        if n.type=='TEX_IMAGE' and n.image:
            im=n.image; nm=f"Cocuk_{m.name}_{n.label or n.name}".replace(' ','_').replace('.','_')
            im.name=nm; im.filepath_raw=os.path.join(outdir, nm+'.png'); im.file_format='PNG'; im.save()
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.fbx(filepath=os.path.join(outdir,'Cocuk.fbx'), use_selection=True, object_types={'ARMATURE','MESH'}, apply_scale_options='FBX_SCALE_UNITS', add_leaf_bones=False, bake_anim=False, path_mode='STRIP', axis_forward='-Z', axis_up='Y', primary_bone_axis='Y', secondary_bone_axis='X')
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(outdir,'Cocuk_kaynak.blend'))
# önizleme
sc=bpy.context.scene; sc.render.engine='BLENDER_EEVEE'; sc.render.resolution_x=1200; sc.render.resolution_y=800
cam=bpy.data.objects.new('K', bpy.data.cameras.new('K')); sc.collection.objects.link(cam); sc.camera=cam
cam.location=(0.9,-2.6,1.1); cam.rotation_euler=(Vector((0,0,0.55))-Vector(cam.location)).to_track_quat('-Z','Z').to_euler(); cam.data.lens=50
if not sc.world: sc.world=bpy.data.worlds.new('W')
sc.world.use_nodes=True; sc.world.node_tree.nodes['Background'].inputs[0].default_value=(0.9,0.87,0.82,1)
l=bpy.data.objects.new('L', bpy.data.lights.new('L','SUN')); sc.collection.objects.link(l); l.data.energy=3.5; l.rotation_euler=(math.radians(50),0,math.radians(25))
sc.render.filepath=png; bpy.ops.render.render(write_still=True)
