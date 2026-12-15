# Baba kaynağından "mixamo.com" yürüyüş animasyonu (ebeveyn yürüyüşü). Hiyerarşi Baba.fbx ile aynı kalsın diye ağ da gider
# (yalnız iskelet dışa aktarılınca Armature kökü düşüyor, birim cm'ye kayıyor ve Humanoid kalça yerin dibine iniyordu).
# blender -b --factory-startup --python yuru_ayikla.py -- <kaynak.fbx> <cikis.fbx>
import bpy, sys
kaynak, cikis = sys.argv[-2:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=kaynak)
arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
yuru = [a for a in bpy.data.actions if 'mixamo' in a.name][0]
for a in list(bpy.data.actions):
    if a != yuru: bpy.data.actions.remove(a)
arm.animation_data.action = yuru; yuru.name = 'Yuru'
s, e = yuru.frame_range; bpy.context.scene.frame_start = int(s); bpy.context.scene.frame_end = int(e)
print('KARE', s, e)
bpy.ops.export_scene.fbx(filepath=cikis, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False,
                         bake_anim_use_nla_strips=False, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y')
print('BITTI')
