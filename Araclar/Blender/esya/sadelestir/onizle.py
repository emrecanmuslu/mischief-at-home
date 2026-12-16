# Önce/sonra önizleme (2026-12-16 sadeleştirme): iki FBX'i yan yana (solda önce, sağda sonra) aynı açıdan Workbench ile çizer.
# Çalıştır: blender -b --factory-startup -P onizle.py -- <cikis_klasoru> <once_klasoru> <sonra_klasoru> <ad> [ad ...]
# Ad 'X|yol_once.fbx|yol_sonra.fbx' biçiminde de verilebilir. Parça rengi taban adına göre sabit (iki tarafta aynı).
import bpy, sys, os, math, zlib
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index('--') + 1:]
CIKIS, ONCE, SONRA = A[0], A[1], A[2]
YON = Vector((0.55, -1.0, 0.5)).normalized()   # kameranın baktığı yerden nesneye doğru tersi (ön -Y, hafif sağ üst)

def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for c in (bpy.data.meshes, bpy.data.armatures, bpy.data.materials, bpy.data.actions, bpy.data.cameras):
        for d in list(c): c.remove(d)

def al(yol):
    once = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=yol)
    yeni = [o for o in bpy.data.objects if o not in once]
    for o in yeni:
        if o.animation_data: o.animation_data_clear()
        for m in o.modifiers:
            if m.type == 'ARMATURE': m.show_viewport = m.show_render = False   # bağlama pozunda göster
        taban = o.name.split('.')[0]; h = zlib.crc32(taban.encode())
        if taban in ('Cam', 'Su'): o.hide_render = True   # akvaryum: içi görünsün
        import colorsys; o.color = (*colorsys.hsv_to_rgb((h % 360) / 360, 0.35, 0.85), 1)
    return yeni

def kutu(obs):
    mn = Vector((1e9,) * 3); mx = Vector((-1e9,) * 3)
    for o in obs:
        if o.type != 'MESH' or o.hide_render: continue
        for c in o.bound_box:
            w = o.matrix_world @ Vector(c); mn = Vector(map(min, mn, w)); mx = Vector(map(max, mx, w))
    return mn, mx

sc = bpy.context.scene
sc.render.engine = 'BLENDER_WORKBENCH'; sc.render.resolution_x, sc.render.resolution_y = 1000, 520
sc.display.shading.light = 'STUDIO'; sc.display.shading.color_type = 'OBJECT'
sc.display.shading.show_cavity = True; sc.display.shading.cavity_type = 'BOTH'; sc.display.shading.show_object_outline = True
sc.display.shading.show_specular_highlight = True
sc.render.film_transparent = False; sc.world = sc.world or bpy.data.worlds.new('W')
for is_ in A[3:]:
    if '|' in is_:
        p = is_.split('|'); ad = p[0]; yo, ys = p[1], p[2]
    else:
        ad = is_; yo, ys = os.path.join(ONCE, ad + '.fbx'), os.path.join(SONRA, ad + '.fbx')
    temizle()
    a = al(yo); mn, mx = kutu(a)
    b = al(ys)
    # sağdakini kameranın sağ yönünde kaydır (iki model aynı yükseklikte görünsün)
    sag = Vector((0, 0, 1)).cross(YON).normalized()
    if sag.x < 0: sag = -sag
    kos0 = [Vector((x, y, z)) for x in (mn.x, mx.x) for y in (mn.y, mx.y) for z in (mn.z, mx.z)]
    gen = max(k.dot(sag) for k in kos0) - min(k.dot(sag) for k in kos0)
    kaydir = Matrix.Translation(sag * gen * 1.2)
    for o in b:
        if o.parent is None: o.matrix_world = kaydir @ o.matrix_world
    bpy.context.view_layer.update()
    mn, mx = kutu(a + b); mer = (mn + mx) / 2
    cam = bpy.data.objects.new('Kam', bpy.data.cameras.new('Kam')); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = 'ORTHO'
    rot = YON.to_track_quat('Z', 'Y'); cam.rotation_euler = rot.to_euler()
    cam.location = mer + YON * ((mx - mn).length * 3)
    bpy.context.view_layer.update()
    R = cam.matrix_world.to_3x3().inverted()
    kos = [Vector((x, y, z)) for x in (mn.x, mx.x) for y in (mn.y, mx.y) for z in (mn.z, mx.z)]
    P = [R @ (k - mer) for k in kos]
    w = max(p.x for p in P) - min(p.x for p in P); h = max(p.y for p in P) - min(p.y for p in P)
    asp = sc.render.resolution_x / sc.render.resolution_y
    cam.data.ortho_scale = max(w, h * asp) * 1.08
    sc.render.filepath = os.path.join(CIKIS, ad + '.png')
    bpy.ops.render.render(write_still=True)
    print('[onizle]', ad)
