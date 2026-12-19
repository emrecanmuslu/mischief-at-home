# Dunya 3 — #21 D3_UyuyanBuyukanne (Anne_kaynak.blend tabanli, sallanan koltukta uyuyan gercek karakter kalitesinde buyukanne)
# Kullanim: blender -b -P uret_d3_buyukanne.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix, Euler

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
ANNE_BLEND = os.path.abspath(os.path.join(DIR, "..", "anne", "Anne_kaynak.blend"))

bpy.ops.wm.open_mainfile(filepath=ANNE_BLEND)

def s2l(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92

def set_mat_color(mat_name, srgb, rough=0.72, metal=0.0):
    m = bpy.data.materials.get(mat_name)
    if not m or not m.use_nodes: return
    b = m.node_tree.nodes.get("Principled BSDF")
    if not b: return
    # Varsa bagli texture baglantisini kes ki sicak buyukanne paleti dogrudan uygulansin
    for l in list(b.inputs["Base Color"].links): m.node_tree.links.remove(l)
    b.inputs["Base Color"].default_value = (s2l(srgb[0]), s2l(srgb[1]), s2l(srgb[2]), 1.0)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal

def yeni_mat(name, srgb, rough=0.72, metal=0.0, coat=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = (s2l(srgb[0]), s2l(srgb[1]), s2l(srgb[2]), 1.0)
        b.inputs["Roughness"].default_value = rough
        b.inputs["Metallic"].default_value = metal
        if coat > 0 and "Coat Weight" in b.inputs: b.inputs["Coat Weight"].default_value = coat
    return m

def parca(ad, bm, m, yumusak=True):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = yumusak
    ob = bpy.data.objects.new(ad, me)
    bpy.context.scene.collection.objects.link(ob)
    if m: ob.data.materials.append(m)
    return ob

def add_box(bm, c, s, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_cube(bm, size=1.0)
    for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x*s[0], v.co.y*s[1], v.co.z*s[2]))

def add_cyl(bm, c, r1, r2, h, segs=12, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=h)
    for v in res['verts']: v.co = Vector(c) + R @ v.co

def add_sph(bm, c, r, sc=(1,1,1), segs=14, rings=9, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=r)
    for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x*sc[0], v.co.y*sc[1], v.co.z*sc[2]))

def add_tube(bm, pts, r, segs=8):
    t0 = (pts[1]-pts[0]).normalized()
    up = Vector((0,0,1)) if abs(t0.z)<0.9 else Vector((1,0,0))
    n1 = t0.cross(up).normalized(); rings = []
    for i, p in enumerate(pts):
        t = (pts[min(i+1,len(pts)-1)] - pts[max(i-1,0)]).normalized()
        if i > 0:
            tp = (pts[i] - pts[max(i-2,0)]).normalized(); ax = tp.cross(t)
            if ax.length > 1e-5: n1 = (Matrix.Rotation(tp.angle(t), 3, ax.normalized()) @ n1).normalized()
        n2 = t.cross(n1).normalized()
        ri = r[i] if isinstance(r,(list,tuple)) else r
        rings.append([bm.verts.new(p + (n1*math.cos(2*math.pi*k/segs) + n2*math.sin(2*math.pi*k/segs))*ri) for k in range(segs)])
    for i in range(len(rings)-1):
        for k in range(segs): bm.faces.new((rings[i][k], rings[i][(k+1)%segs], rings[i+1][(k+1)%segs], rings[i+1][k]))

# 1. Buyukanne renk paleti (Anne_Govde materyalleri)
set_mat_color("Anne_Sac",           (0.86, 0.85, 0.86), 0.78)       # gumus-beyaz sac
set_mat_color("Anne_Kas",           (0.74, 0.72, 0.74), 0.80)       # gumus kas
set_mat_color("Anne_Ten",           (0.95, 0.80, 0.70), 0.70)       # sicak ten
set_mat_color("Anne_Goz",           (0.82, 0.66, 0.56), 0.75)       # kapali uyuyan goz kapagi tonu
set_mat_color("Anne_GozlukCerceve", (0.86, 0.68, 0.24), 0.28, 0.80) # altin okuma gozlugu
set_mat_color("Anne_GozlukCam",     (0.82, 0.90, 0.94), 0.12)       # hafif cam
set_mat_color("Anne_Ceket",         (0.76, 0.42, 0.48), 0.88)       # sicak gul-bordo orgu hirka
set_mat_color("Anne_Bluz",          (0.96, 0.92, 0.84), 0.85)       # krem dantel bluz
set_mat_color("Anne_Pantolon",      (0.44, 0.42, 0.56), 0.88)       # lavanta-lila rahat pantolon
set_mat_color("Anne_Kemer",         (0.56, 0.36, 0.24), 0.65)
set_mat_color("Anne_Toka",          (0.88, 0.70, 0.28), 0.30, 0.75)
set_mat_color("Anne_Cizme",         (0.48, 0.30, 0.26), 0.75)       # rahat ev terligi/ayakkabi
set_mat_color("Anne_CizmeTaban",    (0.30, 0.22, 0.18), 0.85)

# 2. Armature'u dunya ekseninde (world-space) oturur uyuma pozuna getir
arm = bpy.data.objects["Armature"]
anne = bpy.data.objects["Anne_Govde"]

def rotate_bone_world(pbone, deg_x=0.0, deg_y=0.0, deg_z=0.0):
    pbone.rotation_mode = 'QUATERNION'
    # Dunya uzayi rotasyonunu kemigin kendi yerel uzayina donustur
    arm_r = arm.matrix_world.to_3x3()
    bone_r = (arm_r @ pbone.bone.matrix_local.to_3x3()).normalized()
    w_rot = Euler((math.radians(deg_x), math.radians(deg_y), math.radians(deg_z)), 'XYZ').to_matrix()
    local_rot = bone_r.inverted() @ w_rot @ bone_r
    pbone.rotation_quaternion = local_rot.to_quaternion()

bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode='POSE')
for pb in arm.pose.bones:
    pb.rotation_mode = 'QUATERNION'
    pb.rotation_quaternion = (1, 0, 0, 0)
    pb.location = (0, 0, 0)

# Hips: koltuk minderine oturt
hips = arm.pose.bones["mixamorig:Hips"]
arm_r = arm.matrix_world.to_3x3()
hips_r = (arm_r @ hips.bone.matrix_local.to_3x3()).normalized()
# Dunyada (0, 0.08, -0.44) kaydir -> kalca y=0.08, z=0.49
hips.location = hips_r.inverted() @ Vector((0.0, 0.08, -0.44))

# Govde hafif yasli, bas huzurla one ve yana egik
rotate_bone_world(arm.pose.bones["mixamorig:Spine"],   deg_x= 8)
rotate_bone_world(arm.pose.bones["mixamorig:Spine1"],  deg_x= 6)
rotate_bone_world(arm.pose.bones["mixamorig:Neck"],    deg_x=-10, deg_y=6)
rotate_bone_world(arm.pose.bones["mixamorig:Head"],    deg_x=-18, deg_y=12, deg_z=-4)

# Bacaklar: uyluklar ileri (-Y), alt bacaklar asagi (-Z)
rotate_bone_world(arm.pose.bones["mixamorig:LeftUpLeg"],  deg_x=-86, deg_z= 6)
rotate_bone_world(arm.pose.bones["mixamorig:RightUpLeg"], deg_x=-86, deg_z=-6)
rotate_bone_world(arm.pose.bones["mixamorig:LeftLeg"],    deg_x= 84)
rotate_bone_world(arm.pose.bones["mixamorig:RightLeg"],   deg_x= 84)
rotate_bone_world(arm.pose.bones["mixamorig:LeftFoot"],   deg_x=  8)
rotate_bone_world(arm.pose.bones["mixamorig:RightFoot"],  deg_x=  8)

# Kollar: T-pozundan asagi indir, sonra posed eksenden dirsekleri ileri (-Y) ve ice kucaga buk
rotate_bone_world(arm.pose.bones["mixamorig:LeftShoulder"],  deg_y= 10)
rotate_bone_world(arm.pose.bones["mixamorig:RightShoulder"], deg_y=-10)
rotate_bone_world(arm.pose.bones["mixamorig:LeftArm"],       deg_x=-14, deg_y= 68, deg_z=-8)
rotate_bone_world(arm.pose.bones["mixamorig:RightArm"],      deg_x=-14, deg_y=-68, deg_z= 8)
bpy.context.view_layer.update()

def rotate_bone_posed_world(pbone, deg_x=0.0, deg_y=0.0, deg_z=0.0):
    pbone.rotation_mode = 'QUATERNION'
    arm_r = arm.matrix_world.to_3x3()
    bone_r = (arm_r @ pbone.matrix.to_3x3()).normalized()
    w_rot = Euler((math.radians(deg_x), math.radians(deg_y), math.radians(deg_z)), 'XYZ').to_matrix()
    local_rot = bone_r.inverted() @ w_rot @ bone_r
    pbone.rotation_quaternion = (local_rot.to_quaternion() @ pbone.rotation_quaternion).normalized()

rotate_bone_posed_world(arm.pose.bones["mixamorig:LeftForeArm"],  deg_x=-82, deg_z=-26)
rotate_bone_posed_world(arm.pose.bones["mixamorig:RightForeArm"], deg_x=-82, deg_z= 26)

bpy.context.view_layer.update()
head_pb = arm.pose.bones["mixamorig:Head"]
head_world = arm.matrix_world @ head_pb.head
head_tail_w = arm.matrix_world @ head_pb.tail
bpy.ops.object.mode_set(mode='OBJECT')

# 3. Pozlanmis Anne_Govde'yi kalici mesh'e cevir + hafif mobil optimize (Decimate 0.55)
bpy.ops.object.select_all(action='DESELECT')
anne.select_set(True)
bpy.context.view_layer.objects.active = anne
for mod in list(anne.modifiers):
    if mod.type == 'ARMATURE':
        bpy.ops.object.modifier_apply(modifier=mod.name)

# Hafif decimate ile yuzu/elleri bozmadan ~10k ucgene indir (mobil dostu)
dec = anne.modifiers.new("Dec", 'DECIMATE')
dec.ratio = 0.35
bpy.ops.object.modifier_apply(modifier=dec.name)
anne.name = "Buyukanne"

# Armature ve sahnedeki gereksiz isik/kamera nesnelerini sil
for o in list(bpy.data.objects):
    if o != anne:
        bpy.data.objects.remove(o, do_unlink=True)

# 4. Buyukanne gumus topuz (Head konumuna gore tam yerlesim)
bun_pos = head_world.lerp(head_tail_w, 0.72) + Vector((0.0, 0.115, 0.035))
bm = bmesh.new()
add_sph(bm, bun_pos, 0.064, (1.05, 0.95, 0.92), 16, 10)
parca("Topuz", bm, bpy.data.materials.get("Anne_Sac") or yeni_mat("SacTopuz",(0.86,0.85,0.86),0.78))

# 5. Detayli ahsap sallanan koltuk + minder (z=0 tabanli)
bm = bmesh.new()
for sx in (-0.31, 0.31):
    # Kavisli sallanan kizaklar
    pts = [Vector((sx,-0.46,0.10)), Vector((sx,-0.24,0.024)), Vector((sx,0.0,0.014)), Vector((sx,0.24,0.024)), Vector((sx,0.48,0.11))]
    add_tube(bm, pts, 0.022, 8)
    # On ve arka ayaklar
    add_cyl(bm, (sx,-0.24,0.34), 0.024, 0.021, 0.62, 10)
    add_cyl(bm, (sx, 0.24,0.62), 0.024, 0.020, 1.12, 10, (10,0,0))
    # Kolcaklar
    add_box(bm, (sx, 0.01, 0.65), (0.068, 0.54, 0.034))
# Oturma iskeleti + ust baslik + sirtlik tornali cubuklari
add_box(bm, (0, 0.02, 0.41), (0.64, 0.52, 0.055))
add_box(bm, (0, 0.34, 1.15), (0.64, 0.048, 0.085), (10,0,0))
add_box(bm, (0, 0.26, 0.66), (0.60, 0.038, 0.042), (10,0,0))
for k in range(-2, 3):
    add_cyl(bm, (k*0.115, 0.295, 0.90), 0.012, 0.012, 0.50, 8, (10,0,0))
# On-alt destek cubugu
add_cyl(bm, (0,-0.24,0.18), 0.015, 0.015, 0.60, 8, (0,90,0))
parca("Koltuk", bm, yeni_mat("CevizKoltuk",(0.52,0.32,0.18),0.68))

# Yumusak krem oturma ve sirt minderi (bacak/sac cakismasi olmadan)
bm = bmesh.new()
add_sph(bm, (0, 0.02, 0.432), 0.27, (1.00, 0.84, 0.13), 16, 8)
add_sph(bm, (0, 0.26, 0.78), 0.24, (0.94, 0.18, 0.85), 14, 8, (10,0,0))
parca("Minder", bm, yeni_mat("KremMinder",(0.96,0.92,0.84),0.90))

# Tum sahneyi kontrol et: en alt z=0'a otursun
objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
min_z = min((o.matrix_world @ Vector(c)).z for o in objs for c in o.bound_box)
if abs(min_z) > 0.002:
    for o in objs: o.location.z -= min_z

# 6. FBX disa aktar (esya_modelle.py uyumlu)
bpy.ops.object.select_all(action='DESELECT')
tris = 0
for o in objs:
    o.select_set(True)
    o.data.calc_loop_triangles()
    tris += len(o.data.loop_triangles)
bpy.ops.export_scene.fbx(
    filepath=os.path.join(DIR, "D3_UyuyanBuyukanne.fbx"), use_selection=True, object_types={'MESH'},
    use_mesh_modifiers=True, apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP',
    axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE'
)
print(f"[FBX] D3_UyuyanBuyukanne: {len(objs)} parca ({', '.join(o.name for o in objs)}), {tris} ucgen")

# 7. 4 acili onizleme render
scene = bpy.context.scene
scene.render.engine = 'BLENDER_EEVEE'
scene.render.resolution_x = 400; scene.render.resolution_y = 400
scene.render.image_settings.file_format = 'PNG'
if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'): scene.eevee.taa_render_samples = 16
if not scene.world: scene.world = bpy.data.worlds.new("W")
scene.world.use_nodes = True
bg = scene.world.node_tree.nodes.get("Background")
if bg: bg.inputs[0].default_value = (0.86, 0.82, 0.76, 1.0); bg.inputs[1].default_value = 0.85

pts_bb = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
bmin = Vector((min(v.x for v in pts_bb), min(v.y for v in pts_bb), min(v.z for v in pts_bb)))
bmax = Vector((max(v.x for v in pts_bb), max(v.y for v in pts_bb), max(v.z for v in pts_bb)))
center = (bmin + bmax) * 0.5
dist = max(0.08, (bmax - bmin).length * 0.52) * 2.95

for lpos, en in [((1.1,-1.3,1.5),420), ((-1.3,-0.8,1.0),190), ((0,1.5,1.2),200)]:
    ld = bpy.data.lights.new("L", 'AREA'); ld.energy = en*(dist/3.0)**2; ld.size = dist*0.85
    lo = bpy.data.objects.new("L", ld); scene.collection.objects.link(lo)
    lo.location = center + Vector(lpos)*dist
    lo.rotation_euler = (center - lo.location).to_track_quat('-Z','Y').to_euler()

cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 50
cam = bpy.data.objects.new("Cam", cam_d); scene.collection.objects.link(cam); scene.camera = cam
out_png = os.path.join(PREV_DIR, "d3_21_uyuyan_buyukanne.png")
tiles = []
for tag, dv in [("f",Vector((0,-1,0.18))),("r",Vector((1,0,0.18))),("t",Vector((0.68,-0.75,0.58))),("q",Vector((-0.72,-0.78,0.36)))]:
    p = center + dv.normalized()*dist
    cam.location = p; cam.rotation_euler = (center - p).to_track_quat('-Z','Y').to_euler()
    tmp = out_png + f".{tag}.png"; scene.render.filepath = tmp; bpy.ops.render.render(write_still=True); tiles.append(tmp)

imgs = [bpy.data.images.load(t) for t in tiles]
w, h = imgs[0].size[0], imgs[0].size[1]
out_img = bpy.data.images.new("Grid", width=w*2, height=h*2, alpha=True)
buf = [0.0]*(w*2*h*2*4)
for im, (gx, gy) in zip(imgs, [(0,1),(1,1),(0,0),(1,0)]):
    px = list(im.pixels)
    for row in range(h):
        s0 = row*w*4; d0 = ((gy*h+row)*(w*2)+gx*w)*4; buf[d0:d0+w*4] = px[s0:s0+w*4]
out_img.pixels.foreach_set(buf); out_img.filepath_raw = out_png; out_img.file_format = 'PNG'; out_img.save()
for t in tiles:
    try: os.remove(t)
    except: pass
print("D3_UyuyanBuyukanne TAMAM!")
