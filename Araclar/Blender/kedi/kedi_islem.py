"""Toon Cat FREE (Omabuarts, CC-BY) -> Unity FBX, gerçek ölçü.
Kullanım: blender -b --factory-startup --python kedi_islem.py -- <kedi.glb> <cikis_klasoru>
- Arka plan küresi atılır; gövde 0,45 m boya getirilir (omuz ~0,25 m).
- Eylemler: Yuru (asıl yürüyüş döngüsü), Bosta (kuyruk sallama + nefes + baş çevirme; kodla anahtarlanır).
"""
import bpy, sys, math, os, shutil
from mathutils import Quaternion, Vector
glb, cikis = sys.argv[-2], sys.argv[-1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=glb)
for o in list(bpy.data.objects):
    if o.type == 'MESH' and o.name == 'Icosphere': bpy.data.objects.remove(o)
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
govde = [o for o in bpy.data.objects if o.type == 'MESH'][0]
# kökleri çöz: dünya dönüşümünü koruyarak boşlukları at
m = arm.matrix_world.copy(); arm.parent = None; arm.matrix_world = m
if govde.parent != arm:
    m = govde.matrix_world.copy(); govde.parent = arm; govde.matrix_world = m
for o in list(bpy.data.objects):
    if o.type == 'EMPTY': bpy.data.objects.remove(o)
bpy.context.view_layer.update()
# ölçü: dünya sınır kutusu
def kutu():
    # iskeletle bükülmüş (görünen) hâl: bağlama duruşu ile görünen duruş farklı olabilir
    dg = bpy.context.evaluated_depsgraph_get(); ev = govde.evaluated_get(dg); me = ev.to_mesh()
    vs = [ev.matrix_world @ v.co for v in me.vertices]; ev.to_mesh_clear()
    mn = Vector((min(v.x for v in vs), min(v.y for v in vs), min(v.z for v in vs)))
    mx = Vector((max(v.x for v in vs), max(v.y for v in vs), max(v.z for v in vs)))
    return mn, mx
mn, mx = kutu(); boyut = mx - mn
print("OLCU_ONCE", tuple(round(x, 3) for x in boyut))
uzun = max(boyut.x, boyut.y)
k = 0.55 / uzun  # kuyruk dahil boy (toon kedi: büyük baş, kısa gövde)
arm.scale = arm.scale * k
bpy.context.view_layer.update()
mn, mx = kutu()
arm.location -= Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mn.z))  # ayaklar yerde, ortada
bpy.context.view_layer.update()
# ölçek UYGULANMAZ: yürüyüş eylemindeki kemik konum anahtarları eski ölçekte; nesne ölçeği hepsini birlikte küçültür
for o in bpy.data.objects: o.select_set(o in (arm, govde))
bpy.context.view_layer.objects.active = arm
bpy.ops.object.transform_apply(location=True, rotation=True, scale=False)
bpy.context.view_layer.update()
print("ARM", tuple(round(x,3) for x in arm.location), tuple(round(x,3) for x in arm.scale), "GOVDE", tuple(round(x,3) for x in govde.location), tuple(round(x,3) for x in govde.scale))
mn, mx = kutu(); print("OLCU_SONRA", tuple(round(x, 3) for x in (mx - mn)))
# yürüyüşte kökün ileri kayması (kök hareketi) varsa kaldır: oyunda kediyi kod yürütür
def egriler(act):
    if hasattr(act, 'fcurves'): return list(act.fcurves)
    return [fc for l in act.layers for st in l.strips for cb in st.channelbags for fc in cb.fcurves]
kokler = [b.name for b in arm.pose.bones if b.parent is None]
print("KOKLER", kokler, [fc.data_path for fc in egriler(bpy.data.actions[0]) if fc.data_path.endswith('location')])
for fc in egriler(bpy.data.actions[0]):
    if fc.data_path.endswith('location') and fc.data_path.split('"')[1] in kokler:
        ilk = fc.keyframe_points[0].co.y if len(fc.keyframe_points) else 0
        for kp in fc.keyframe_points: kp.co.y = ilk; kp.handle_left.y = ilk; kp.handle_right.y = ilk
# eylemler
yur = bpy.data.actions[0]; yur.name = "Yuru"
arm.animation_data_create()
bos = bpy.data.actions.new("Bosta")
arm.animation_data.action = bos
pb = arm.pose.bones
def anahtar(ad, kare, eksen, aci):
    if ad not in pb: return
    b = pb[ad]; b.rotation_mode = 'QUATERNION'
    b.rotation_quaternion = Quaternion(eksen, math.radians(aci))
    b.keyframe_insert("rotation_quaternion", frame=kare)
N = 60
for i in range(0, N + 1, 5):
    t = i / N * 2 * math.pi
    for j, ad in enumerate(['tail_07', 'tail.01_08', 'tail.02_09', 'tail.03_010']):
        anahtar(ad, i, (0, 0, 1), 14 * math.sin(t - j * 0.7))
    anahtar('torso_02', i, (1, 0, 0), 1.5 * math.sin(t * 2))
    anahtar('head_018', i, (0, 0, 1), 10 * math.sin(t * 0.5))
bos.frame_range = (0, N)
# FBX: iki eylem ayrı alım (take)
for o in bpy.data.objects: o.select_set(o in (arm, govde))
os.makedirs(cikis, exist_ok=True)
bpy.ops.export_scene.fbx(filepath=os.path.join(cikis, "Kedi.fbx"), use_selection=True, apply_scale_options='FBX_SCALE_UNITS',
    axis_forward='-Z', axis_up='Y', bake_space_transform=False, add_leaf_bones=False, bake_anim=True,
    bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, path_mode='COPY', embed_textures=False)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.abspath(__file__)), "Kedi_kaynak.blend"))
print("BITTI")
