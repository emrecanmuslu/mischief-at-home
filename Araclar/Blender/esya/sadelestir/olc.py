# FBX ölçümü (2026-12-16, sadeleştirme): her FBX'i boş sahneye alır; nesne/mesh adları, üçgen sayısı, sınır kutusu JSON'a yazar.
# Çalıştır: blender -b --factory-startup -P olc.py -- <cikis.json> <a.fbx> [b.fbx ...]
import bpy, sys, json, os
from mathutils import Vector
A = sys.argv[sys.argv.index('--') + 1:]
sonuc = {}
for yol in A[1:]:
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    for a in list(bpy.data.armatures): bpy.data.armatures.remove(a)
    bpy.ops.import_scene.fbx(filepath=yol)
    parca = []; tri = 0; mn = Vector((1e9,) * 3); mx = Vector((-1e9,) * 3)
    for o in sorted(bpy.data.objects, key=lambda o: o.name):
        g = {'ad': o.name, 'tur': o.type, 'ebeveyn': o.parent.name if o.parent else None}
        if o.type == 'MESH':
            me = o.data; me.calc_loop_triangles(); t = len(me.loop_triangles); tri += t
            g.update(mesh=me.name, tri=t, kose=len(me.vertices), vgrup=len(o.vertex_groups))
            for v in me.vertices:
                w = o.matrix_world @ v.co; mn = Vector(map(min, mn, w)); mx = Vector(map(max, mx, w))
        if o.type == 'ARMATURE': g['kemik'] = len(o.data.bones)
        parca.append(g)
    sonuc[os.path.basename(yol)] = {'tri': tri, 'kb': round(os.path.getsize(yol) / 1024, 1), 'min': list(mn), 'max': list(mx), 'parca': parca}
json.dump(sonuc, open(A[0], 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
print('[olc] tamam', len(sonuc))
