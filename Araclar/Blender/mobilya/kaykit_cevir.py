# KayKit Furniture Bits (CC0) -> gerçek ölçülü FBX. Kullanım: blender -b --python kaykit_cevir.py -- <gltf klasörü> <çıktı klasörü>
# Oranlar GDD "Ölçek" tablosundan; KayKit ölçeği gerçeğin ~1,4 katı.
import bpy, sys, os, shutil
from mathutils import Vector
src, out = sys.argv[sys.argv.index('--')+1:]
LISTE = {  # KayKit adı: (oyundaki ad, tek oran, z ek oranı)
    'couch_pillows': ('Kanepe', 0.70, 1.0),
    'table_small': ('Masa', 0.72, 1.0),
    'shelf_B_small': ('DuvarRafi', 0.60, 1.0),
    'rug_rectangle_stripes_A': ('Hali', 0.80, 0.3),
    'armchair_pillows': ('Koltuk', 0.70, 1.0),
    'lamp_standing': ('Lamba', 0.65, 1.0),
    'cabinet_medium_decorated': ('Dolap', 0.50, 1.0),
    'pictureframe_large_B': ('Tablo', 0.50, 1.0),
    'cactus_small_A': ('Kaktus', 0.50, 1.0),
    'book_set': ('Kitaplar', 0.40, 1.0),
    # çocuk odası (Bölüm 3)
    'bed_single_A': ('Yatak', 0.70, 1.0),
    'rug_oval_A': ('OvalHali', 0.60, 0.3),
    'cabinet_small': ('KucukDolap', 0.45, 1.0),
    'lamp_table': ('MasaLambasi', 0.38, 1.0),
    'pillow_A': ('Yastik', 0.55, 1.0),
    'chair_A': ('Sandalye', 0.68, 1.0),
    'pictureframe_small_A': ('KucukTablo', 0.50, 1.0),
}
for kay, (ad, k, kz) in LISTE.items():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=os.path.join(src, kay + '.gltf'))
    ms = [o for o in bpy.data.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    for o in ms: o.select_set(True)
    bpy.context.view_layer.objects.active = ms[0]
    if len(ms) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active
    for e in [x for x in bpy.data.objects if x != o]: bpy.data.objects.remove(e)
    o.parent = None
    o.scale = (o.scale[0]*k, o.scale[1]*k, o.scale[2]*k*kz)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    o.name = ad; o.data.name = ad
    for m in o.data.materials: m.name = 'KayKit'
    lo = Vector((1e9,)*3); hi = Vector((-1e9,)*3)
    for v in o.data.vertices: lo = Vector(map(min, lo, v.co)); hi = Vector(map(max, hi, v.co))
    print('OLCU', ad, 'en=%.2f derin=%.2f boy=%.2f alt=%.2f' % (hi.x-lo.x, hi.y-lo.y, hi.z-lo.z, lo.z))
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, ad + '.fbx'), use_selection=False, object_types={'MESH'}, apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP', axis_forward='-Z', axis_up='Y', bake_space_transform=True)
shutil.copy(os.path.join(src, 'furniturebits_texture.png'), os.path.join(out, 'KayKit_doku.png'))
