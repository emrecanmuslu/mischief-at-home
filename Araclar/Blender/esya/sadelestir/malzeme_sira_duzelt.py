# Var olan sadeleştirilmiş Anne .blend'inde yüzleri malzeme slotuna göre sıralar, .blend'i kaydeder, anne ayarlarıyla FBX'e aktarır.
# Çalıştır: blender -b --factory-startup Anne_Sade_kaynak.blend -P malzeme_sira_duzelt.py -- <cikis.fbx>
import bpy, sys
CIKIS = sys.argv[sys.argv.index('--') + 1]
g = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('_Govde')][0]
n0 = len(g.data.polygons)
bpy.context.view_layer.objects.active = g; g.select_set(True)
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.mesh.sort_elements(type='MATERIAL', elements={'FACE'}); bpy.ops.object.mode_set(mode='OBJECT')
assert len(g.data.polygons) == n0
bpy.ops.wm.save_mainfile()
bpy.ops.export_scene.fbx(filepath=CIKIS, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=False,
                         apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', path_mode='STRIP', mesh_smooth_type='FACE')
print('[sira] bitti', n0)
