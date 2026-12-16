import bpy, sys
for yol in sys.argv[sys.argv.index('--') + 1:]:
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for c in (bpy.data.meshes, bpy.data.materials, bpy.data.armatures):
        for d in list(c): c.remove(d)
    bpy.ops.import_scene.fbx(filepath=yol)
    g = [o for o in bpy.data.objects if o.type == 'MESH'][0]; me = g.data; sira = []
    for p in me.polygons:
        if p.material_index not in sira: sira.append(p.material_index)
    print('[S]', yol.split('/')[-1], len(me.polygons), 'slot', [m.name for m in me.materials], '\n[S]  ilk gorunus', [me.materials[i].name for i in sira])
