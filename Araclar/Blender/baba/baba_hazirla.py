# Baba ("Casual Man Character", Bogdan Strielecki, CC BY): animasyonları at, ağları birleştir, Unity FBX.
# blender -b --factory-startup --python baba_hazirla.py -- <kaynak.fbx> <cikis.fbx>
import bpy, sys
kaynak, cikis = sys.argv[-2:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=kaynak)
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
arm.animation_data_clear()
bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='POSE'); bpy.ops.pose.select_all(action='SELECT'); bpy.ops.pose.transforms_clear(); bpy.ops.object.mode_set(mode='OBJECT')
mes = [o for o in bpy.data.objects if o.type == 'MESH']
bpy.ops.object.select_all(action='DESELECT')
for o in mes: o.select_set(True)
bpy.context.view_layer.objects.active = [o for o in mes if o.name == 'char_man'][0]
bpy.ops.object.join(); g = bpy.context.view_layer.objects.active; g.name = 'Baba_Govde'
for m in g.data.materials:
    if m: m.name = 'Baba_Atlas'
print('UCGEN', sum(len(p.vertices) - 2 for p in g.data.polygons), 'kemik', len(arm.data.bones))
bpy.ops.export_scene.fbx(filepath=cikis, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=False,
                         apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', path_mode='STRIP')
print('BITTI')
