# Anne modeli (mgruosso "02_mujer_m", CC BY): iskeletsiz kaynak FBX -> Mixamo adlı insan iskeleti + otomatik ağırlık -> Unity FBX.
# Çalıştır: blender -b --factory-startup --python anne_iskelet.py -- <kaynak.fbx> <cikis.fbx> <doku_klasoru> <kayit.blend>
import bpy, sys, os, mathutils
kaynak, cikis, dokular, kayit = sys.argv[-4:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=kaynak)

# ölçeği/dönüşü uygula, kökten ayır
for o in list(bpy.data.objects):
    if o.type == 'MESH':
        mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
for o in list(bpy.data.objects):
    if o.type == 'EMPTY': bpy.data.objects.remove(o)
for o in bpy.data.objects:
    o.select_set(True); bpy.context.view_layer.objects.active = o
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
bpy.ops.object.select_all(action='DESELECT')
# ağız içi görünmüyor: sadeleştir
for ad in ('dw_teeths_geo1', 'up_teeths_geo1', 'tongue_geo1'):
    if ad in bpy.data.objects: bpy.data.objects.remove(bpy.data.objects[ad])

# iskelet (dünya, Z yukarı, ön -Y; karakterin solu +X)
B = {
 'Hips': (None, (0, 0.0, 0.93)), 'Spine': ('Hips', (0, -0.01, 1.02)), 'Spine1': ('Spine', (0, -0.02, 1.12)),
 'Spine2': ('Spine1', (0, -0.03, 1.22)), 'Neck': ('Spine2', (0, -0.04, 1.35)), 'Head': ('Neck', (0, -0.05, 1.42)),
 'HeadTop_End': ('Head', (0, -0.05, 1.68)),
}
for s, k in (('Left', 1), ('Right', -1)):
    B.update({
     s+'Shoulder': ('Spine2', (0.04*k, -0.02, 1.30)), s+'Arm': (s+'Shoulder', (0.13*k, 0.0, 1.292)),
     s+'ForeArm': (s+'Arm', (0.34*k, 0.0, 1.292)), s+'Hand': (s+'ForeArm', (0.62*k, 0.0, 1.29)),
     s+'HandEnd': (s+'Hand', (0.72*k, 0.0, 1.29)),
     s+'UpLeg': ('Hips', (0.093*k, 0.0, 0.90)), s+'Leg': (s+'UpLeg', (0.09*k, -0.03, 0.50)),
     s+'Foot': (s+'Leg', (0.09*k, 0.01, 0.08)), s+'ToeBase': (s+'Foot', (0.09*k, -0.10, 0.025)),
     s+'Toe_End': (s+'ToeBase', (0.09*k, -0.17, 0.025)),
    })
arm = bpy.data.armatures.new('Armature'); ao = bpy.data.objects.new('Armature', arm)
bpy.context.scene.collection.objects.link(ao); bpy.context.view_layer.objects.active = ao
bpy.ops.object.mode_set(mode='EDIT')
eb = {}
for ad, (ust, yer) in B.items():
    b = arm.edit_bones.new('mixamorig:' + ad); b.head = yer; eb[ad] = b
cocuk = {}
for ad, (ust, yer) in B.items():
    if ust: cocuk.setdefault(ust, []).append(ad)
for ad, b in eb.items():
    ust = B[ad][0]
    if ust: b.parent = eb[ust]
    # kuyruk: zincirdeki çocuk (omurga/kol/bacak), yoksa yukarı uzat
    zincir = [c for c in cocuk.get(ad, []) if not c.endswith('Shoulder') and not c.endswith('UpLeg')]
    if zincir: b.tail = eb[zincir[0]].head
    else:
        yon = (b.head - eb[ust].head).normalized() if ust else mathutils.Vector((0, 0, 1))
        b.tail = b.head + yon * 0.06
    if (b.tail - b.head).length < 1e-4: b.tail = b.head + mathutils.Vector((0, 0, 0.05))
for ad, b in eb.items():
    ust = B[ad][0]
    if ust and (b.head - eb[ust].tail).length < 1e-4: b.use_connect = True
bpy.ops.object.mode_set(mode='OBJECT')

# ağırlıklar: her parça ayrı çözülür (katmanlı giysilerde ısı yöntemi böyle daha sağlam); sert parçalar başa
sert = ('L_eye_geo1', 'R_eye_geo1', 'eyebrow_geo1', 'lentes_geo1', 'pelo_geo3', 'pelo_geo4')
for o in [o for o in bpy.data.objects if o.type == 'MESH']:
    bpy.ops.object.select_all(action='DESELECT')
    if o.name in sert:
        g = o.vertex_groups.new(name='mixamorig:Head'); g.add(range(len(o.data.vertices)), 1.0, 'REPLACE')
        mod = o.modifiers.new('Armature', 'ARMATURE'); mod.object = ao; o.parent = ao
        continue
    o.select_set(True); ao.select_set(True); bpy.context.view_layer.objects.active = ao
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')
    bos = sum(1 for v in o.data.vertices if not any(g.weight > 0.001 for g in v.groups))
    print('AGIRLIK', o.name, 'agirliksiz', bos, '/', len(o.data.vertices))
    if bos:  # ısı çözülemediyse: en yakın kemiğe
        kemikler = [(b.name, (ao.matrix_world @ b.head_local + ao.matrix_world @ b.tail_local) / 2) for b in arm.bones if not b.name.endswith(('_End', 'HandEnd'))]
        for v in o.data.vertices:
            if any(g.weight > 0.001 for g in v.groups): continue
            p = o.matrix_world @ v.co
            ad = min(kemikler, key=lambda k: (k[1] - p).length)[0]
            (o.vertex_groups.get(ad) or o.vertex_groups.new(name=ad)).add([v.index], 1.0, 'REPLACE')

# tek ağ
bpy.ops.object.select_all(action='DESELECT')
mesler = [o for o in bpy.data.objects if o.type == 'MESH']
for o in mesler: o.select_set(True)
govde = bpy.data.objects['body_03_geo1']; bpy.context.view_layer.objects.active = govde
bpy.ops.object.join(); govde.name = 'Anne_Govde'
# malzeme adları ve dokular (Unity doku klasöründen adla bulur)
ad = {'blinn1': 'Anne_GozlukCerceve', 'blinn2': 'Anne_GozlukCam', 'blinn10': 'Anne_Bluz', 'blinn11': 'Anne_Ceket', 'blinn12': 'Anne_Ten',
      'blinn13': 'Anne_Kas', 'blinn14': 'Anne_Goz', 'blinn15': 'Anne_Sac', 'blinn5': 'Anne_Pantolon', 'blinn6': 'Anne_Cizme', 'blinn7': 'Anne_CizmeTaban',
      'blinn8': 'Anne_Toka', 'blinn9': 'Anne_Kemer'}
for m in govde.data.materials:
    if m and m.name in ad: m.name = ad[m.name]
dosya = {'Anne_Ten': 'Anne_mat_cuerpo_01.png', 'Anne_Goz': 'Anne_mat_Eyes_Color.png', 'Anne_Sac': 'Anne_mat_Pelo_02_color.png'}
for m in govde.data.materials:
    if not m or m.name not in dosya: continue
    for n in m.node_tree.nodes:
        if n.type == 'TEX_IMAGE':
            n.image = bpy.data.images.load(os.path.join(dokular, dosya[m.name]))
print('UCGEN', sum(len(p.vertices) - 2 for p in govde.data.polygons))
bpy.ops.wm.save_as_mainfile(filepath=kayit)
bpy.ops.export_scene.fbx(filepath=cikis, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=False,
                         apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', path_mode='STRIP', mesh_smooth_type='FACE')
print('BITTI')
