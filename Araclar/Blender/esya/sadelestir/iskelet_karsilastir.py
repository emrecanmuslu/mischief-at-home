# İki iskeletli FBX'i karşılaştırır: kemik adları/hiyerarşi/dinlenme konumları, köşe grubu adları, nesne/mesh adları, sınır kutusu, üçgen.
# Çalıştır: blender -b --factory-startup -P iskelet_karsilastir.py -- <a.fbx> <b.fbx>
import bpy, sys, os
from mathutils import Vector
A = sys.argv[sys.argv.index('--') + 1:]
def oku(yol):
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for c in (bpy.data.meshes, bpy.data.armatures, bpy.data.materials, bpy.data.images, bpy.data.actions):
        for d in list(c): c.remove(d)
    bpy.ops.import_scene.fbx(filepath=yol)
    r = {'nesne': sorted((o.name, o.type, o.parent.name if o.parent else None, o.data.name if o.data else None) for o in bpy.data.objects)}
    arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]; ms = [o for o in bpy.data.objects if o.type == 'MESH']
    r['kemik'] = {b.name: (b.parent.name if b.parent else None, tuple(arm.matrix_world @ b.head_local), tuple(arm.matrix_world @ b.tail_local)) for b in arm.data.bones}
    r['grup'] = sorted(g.name for o in ms for g in o.vertex_groups)
    mn = Vector((1e9,) * 3); mx = Vector((-1e9,) * 3); t = 0
    for o in ms:
        o.data.calc_loop_triangles(); t += len(o.data.loop_triangles)
        for v in o.data.vertices: w = o.matrix_world @ v.co; mn = Vector(map(min, mn, w)); mx = Vector(map(max, mx, w))
    r['kutu'] = (mn, mx); r['tri'] = t; r['kb'] = os.path.getsize(yol) / 1024
    r['malz'] = [m.name for o in ms for m in o.data.materials if m]
    # ağırlıksız köşe sayısı
    r['agirliksiz'] = sum(1 for o in ms for v in o.data.vertices if not any(g.weight > 1e-4 for g in v.groups))
    return r
a, b = oku(A[0]), oku(A[1])
print('[isk] tri', a['tri'], '->', b['tri'], '| KB %.0f -> %.0f' % (a['kb'], b['kb']))
print('[isk] nesneler ayni:', a['nesne'] == b['nesne'], b['nesne'])
print('[isk] kemik sayisi', len(a['kemik']), len(b['kemik']), 'adlar/hiyerarsi ayni:', {k: v[0] for k, v in a['kemik'].items()} == {k: v[0] for k, v in b['kemik'].items()})
fark = max((Vector(a['kemik'][k][i]) - Vector(b['kemik'][k][i])).length for k in a['kemik'] if k in b['kemik'] for i in (1, 2))
print('[isk] kemik dinlenme konumu en buyuk fark (mm): %.4f' % (fark * 1000))
print('[isk] kose gruplari ayni:', a['grup'] == b['grup'], len(a['grup']), len(b['grup']), 'eksik:', sorted(set(a['grup']) - set(b['grup']))[:20])
print('[isk] malzemeler ayni:', a['malz'] == b['malz'])
print('[isk] agirliksiz kose', a['agirliksiz'], b['agirliksiz'])
print('[isk] kutu farki mm', [round((b['kutu'][j][i] - a['kutu'][j][i]) * 1000, 2) for j in (0, 1) for i in range(3)])
