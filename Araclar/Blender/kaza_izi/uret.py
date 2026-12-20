# Kaza izi 3B aksesuarlari (2026-12-17): cocugun modeli uzerinde olculu, kemik pivotlu FBX + 4 aci onizleme.
# Kullanim: blender -b Araclar/Blender/cocuk/Cocuk_kaynak.blend -P Araclar/Blender/kaza_izi/uret.py -- <komut> [arg...]
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

ARGS = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
KOK = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
DOKU_DIR = os.path.join(KOK, "Assets", "_Oyun", "Modeller", "Cocuk", "Dokular")
OUT_DIR = os.path.dirname(os.path.abspath(__file__))

def cocuk_hazirla():
    for img in bpy.data.images:
        bn = os.path.basename(img.filepath.replace('\\', '/'))
        if not bn: continue
        cand = os.path.join(DOKU_DIR, bn)
        if os.path.exists(cand):
            img.filepath = cand
            img.reload()

    arm = bpy.data.objects['Object_132']
    def world_rot(bone_name, axis_world, deg):
        pb = arm.pose.bones.get(bone_name)
        if not pb: return
        M_arm = arm.matrix_world
        M_bw = M_arm @ pb.matrix
        R = Matrix.Rotation(math.radians(deg), 4, Vector(axis_world).normalized())
        piv = M_bw.translation
        pb.matrix = M_arm.inverted() @ (Matrix.Translation(piv) @ R @ Matrix.Translation(-piv) @ M_bw)
        bpy.context.view_layer.update()

    for pb in arm.pose.bones:
        pb.rotation_mode = 'QUATERNION'
        pb.rotation_quaternion = (1, 0, 0, 0)
        pb.location = (0, 0, 0)
    bpy.context.view_layer.update()

    world_rot('LeftShoulder',  (0, 1, 0),  10)
    world_rot('RightShoulder', (0, 1, 0), -10)
    world_rot('LeftArm',       (0, 1, 0),  64)
    world_rot('RightArm',      (0, 1, 0), -64)
    world_rot('LeftArm',       (1, 0, 0),  -5)
    world_rot('RightArm',      (1, 0, 0),  -8)
    world_rot('LeftForeArm',   (1, 0, 0), -18)
    world_rot('RightForeArm',  (1, 0, 0), -25)
    bpy.context.view_layer.update()

def make_mat(name, color, rough=0.82, metal=0.0, coat=0.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = (*color, 1.0)
        b.inputs["Roughness"].default_value = rough
        b.inputs["Metallic"].default_value = metal
        if coat > 0 and "Coat Weight" in b.inputs:
            b.inputs["Coat Weight"].default_value = coat
    return m

def kemik_pos(name):
    arm = bpy.data.objects['Object_132']
    return (arm.matrix_world @ arm.pose.bones[name].head).copy()

def export_fbx(objs, filename, pivot_world):
    filepath = os.path.join(OUT_DIR, filename)
    clones = []
    for o in objs:
        c = o.copy(); c.data = o.data.copy()
        bpy.context.scene.collection.objects.link(c)
        c.parent = None; c.matrix_world = o.matrix_world.copy()
        bpy.context.view_layer.update()
        bpy.ops.object.select_all(action='DESELECT')
        c.select_set(True); bpy.context.view_layer.objects.active = c
        for mod in list(c.modifiers):
            bpy.ops.object.modifier_apply(modifier=mod.name)
        c.location = c.location - pivot_world
        clones.append(c)
    bpy.ops.object.select_all(action='DESELECT')
    for c in clones: c.select_set(True)
    bpy.context.view_layer.objects.active = clones[0]
    bpy.ops.export_scene.fbx(
        filepath=filepath, use_selection=True, apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL', use_mesh_modifiers=True, bake_space_transform=True
    )
    for c in clones: bpy.data.objects.remove(c, do_unlink=True)
    print("EXPORTED:", filepath)

def render_4aci(out_png):
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 420
    scene.render.resolution_y = 420
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = 'PNG'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 16

    # Duzgun gri arka plan + yumusak 3-nokta isik
    if not scene.world:
        scene.world = bpy.data.worlds.new("W")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs[0].default_value = (0.16, 0.16, 0.17, 1.0)
        bg.inputs[1].default_value = 0.7

    for lpos, energy in [((1.4, -2.0, 2.2), 180), ((-1.6, -1.2, 1.6), 90), ((0.0, 2.0, 1.8), 110)]:
        ld = bpy.data.lights.new("L", 'AREA')
        ld.energy = energy; ld.size = 1.4
        lo = bpy.data.objects.new("L", ld)
        scene.collection.objects.link(lo)
        lo.location = Vector(lpos)
        lo.rotation_euler = (Vector((0, 0, 0.6)) - Vector(lpos)).to_track_quat('-Z', 'Y').to_euler()

    cam_d = bpy.data.cameras.new("Cam")
    cam_d.lens = 55
    cam = bpy.data.objects.new("Cam", cam_d)
    scene.collection.objects.link(cam)
    scene.camera = cam

    center = Vector((0.0, -0.02, 0.58))
    dist = 2.05
    views = [
        ("front", Vector((0, -1, 0.05))),
        ("right", Vector((1, 0, 0.05))),
        ("left",  Vector((-1, 0, 0.05))),
        ("3q",    Vector((-0.68, -0.82, 0.35))),
    ]
    tiles = []
    for tag, dvec in views:
        p = center + dvec.normalized() * dist
        cam.location = p
        cam.rotation_euler = (center - p).to_track_quat('-Z', 'Y').to_euler()
        tmp = out_png + f".{tag}.png"
        scene.render.filepath = tmp
        bpy.ops.render.render(write_still=True)
        tiles.append(tmp)

    # 2x2 birlestir (Blender image API ile harici kutuphanesiz!)
    imgs = [bpy.data.images.load(t) for t in tiles]
    w, h = imgs[0].size[0], imgs[0].size[1]
    out_img = bpy.data.images.new("Grid", width=w*2, height=h*2, alpha=True)
    buf = [0.0] * (w*2 * h*2 * 4)
    # Blender pixel sirasi alttan uste: (0,1)=sol-ust, (1,1)=sag-ust, (0,0)=sol-alt, (1,0)=sag-alt
    placements = [(0, 1), (1, 1), (0, 0), (1, 0)]
    for im, (gx, gy) in zip(imgs, placements):
        px = list(im.pixels)
        for row in range(h):
            src0 = row * w * 4
            dst0 = ((gy * h + row) * (w * 2) + gx * w) * 4
            buf[dst0:dst0 + w*4] = px[src0:src0 + w*4]
    out_img.pixels.foreach_set(buf)
    out_img.filepath_raw = out_png
    out_img.file_format = 'PNG'
    out_img.save()
    for t in tiles:
        try: os.remove(t)
        except: pass
    print("RENDERED:", out_png)

# ===== MODEL 3: ABAJUR SAPKA =====
def kur_abajur():
    mat_kumas  = make_mat("Kaza_AbajurKumas", (0.95, 0.80, 0.45), 0.88)
    mat_serit  = make_mat("Kaza_AbajurSerit", (0.78, 0.36, 0.27), 0.84)
    mat_pirinc = make_mat("Kaza_Pirinc",      (0.82, 0.65, 0.25), 0.32, metal=0.85)
    bm = bmesh.new()
    segs, r_bot, r_top, h = 48, 0.148, 0.088, 0.150
    rings = []
    z_steps = [0.0, 0.012, 0.05, 0.10, 0.138, h]
    for zi, z in enumerate(z_steps):
        t = z / h
        r_base = r_bot * (1 - t) + r_top * t
        rim_boost = 0.0035 if zi in (0, 1, 4, 5) else 0.0
        ring = []
        for i in range(segs):
            a = 2 * math.pi * i / segs
            wave = math.sin(a * 16) * 0.0055 * (0.3 if zi in (0, 5) else 1.0)
            r = r_base + wave + rim_boost
            ring.append(bm.verts.new((r * math.cos(a), r * math.sin(a), z)))
        rings.append(ring)
    for k in range(len(rings) - 1):
        mi = 1 if k in (0, len(rings) - 2) else 0
        for i in range(segs):
            j = (i + 1) % segs
            bm.faces.new((rings[k][i], rings[k][j], rings[k+1][j], rings[k+1][i])).material_index = mi
    for k in range(3):
        ang = k * (2 * math.pi / 3)
        p0, p1 = Vector((0, 0, h - 0.014)), Vector(((r_top-0.006)*math.cos(ang), (r_top-0.006)*math.sin(ang), h - 0.014))
        side = (p1 - p0).normalized().cross(Vector((0, 0, 1))).normalized()
        up = Vector((0, 0, 1)); w = 0.0025
        q0 = [bm.verts.new(p0+side*w), bm.verts.new(p0-side*w), bm.verts.new(p0-up*w), bm.verts.new(p0+up*w)]
        q1 = [bm.verts.new(p1+side*w), bm.verts.new(p1-side*w), bm.verts.new(p1-up*w), bm.verts.new(p1+up*w)]
        for m in range(4):
            bm.faces.new((q0[m], q0[(m+1)%4], q1[(m+1)%4], q1[m])).material_index = 2
    for ci in range(4):
        res = bmesh.ops.create_uvsphere(bm, u_segments=10, v_segments=8, radius=0.0045 if ci < 3 else 0.011)
        for v in res['verts']: v.co += Vector((r_bot*0.88 + ci*0.002, -0.02, -0.010 - ci*0.016))
        for f in bm.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = 2 if ci < 3 else 1
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new("Abajur_Sapka"); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    ob = bpy.data.objects.new("Abajur_Sapka", me)
    bpy.context.scene.collection.objects.link(ob)
    for m in (mat_kumas, mat_serit, mat_pirinc): ob.data.materials.append(m)
    m_sol = ob.modifiers.new("Kalinlik", 'SOLIDIFY'); m_sol.thickness = 0.0045; m_sol.offset = 1.0
    ob.location = Vector((-0.006, 0.002, 0.948))
    ob.rotation_euler = (math.radians(-10), math.radians(9), math.radians(12))
    return [ob]

# ===== MODEL 4: HEDIYE FIYONGU + KIVRIK KURDELE (Sv14) =====
def kur_hediye():
    # Blender linear RGB: tok, canli hediye kirmizisi ve zengin altin sarisi
    mat_kirmizi = make_mat("Kaza_HediyeKirmizi", (0.58, 0.028, 0.025), 0.44)
    mat_altin   = make_mat("Kaza_HediyeAltin",   (0.85, 0.50, 0.04),  0.32, metal=0.25)
    bm = bmesh.new()

    def add_strip(pts, widths, normals, mat_idx=0, v_notch=False):
        n = len(pts); rows = []
        for i in range(n):
            p = pts[i]
            t = (pts[min(i+1, n-1)] - pts[max(i-1, 0)]).normalized()
            nrm = normals[i].normalized()
            side = t.cross(nrm)
            if side.length < 1e-5: side = Vector((0, 1, 0))
            side.normalize()
            w = widths[i]; row = []
            for j in range(5):
                u = (j / 4.0) - 0.5
                notch = -t * (0.015 * (1.0 - abs(u)*2.0)) if (v_notch and i == n - 1) else Vector()
                row.append(bm.verts.new(p + side * (u * w) + notch))
            rows.append(row)
        for i in range(n - 1):
            for j in range(4):
                bm.faces.new((rows[i][j], rows[i+1][j], rows[i+1][j+1], rows[i][j+1])).material_index = mat_idx

    # Iki kabarik fiyonk kulagi
    for side_s in (-1, 1):
        pts, ws, ns = [], [], []
        M = 28
        for i in range(M + 1):
            ang = 2 * math.pi * i / M
            lx = side_s * (0.052 * (1 - math.cos(ang)))
            lz = 0.036 * math.sin(ang) + 0.028 * (1 - math.cos(ang)) * 0.50
            ly = 0.010 * math.sin(ang)
            pts.append(Vector((lx, ly, lz)))
            ws.append(0.026 + 0.038 * (0.5 * (1 - math.cos(ang))))
            ns.append(Vector((math.cos(ang) * side_s * -0.35, -0.88, math.sin(ang) * 0.35 + 0.22)))
        add_strip(pts, ws, ns, 0)

    # Orta dugum yastigi
    res_k = bmesh.ops.create_uvsphere(bm, u_segments=16, v_segments=12, radius=0.025)
    for v in res_k['verts']:
        v.co.x *= 0.88; v.co.y *= 1.15; v.co.z *= 0.96
        v.co += Vector((0, 0, 0.018))
    for f in bm.faces:
        if all(v in res_k['verts'] for v in f.verts): f.material_index = 0

    # Iki yana sarkan V-centikli kurdele kuyruklari (sacin disindan acikca iner, ic ice gecmez!)
    for side_s in (-1, 1):
        t_pts = [
            Vector((side_s * 0.014, -0.010,  0.014)),
            Vector((side_s * 0.064, -0.020,  0.004)),
            Vector((side_s * 0.112, -0.016, -0.024)),
            Vector((side_s * 0.130, -0.024, -0.068)),
            Vector((side_s * 0.136, -0.016, -0.108)),
        ]
        t_w = [0.024, 0.032, 0.038, 0.042, 0.044]
        t_n = [Vector((side_s*0.5, -0.7, 0.5)), Vector((side_s*0.7, -0.6, 0.3)), Vector((side_s*0.9, -0.4, 0.1)), Vector((side_s*0.95, -0.3, 0)), Vector((side_s*0.95, -0.3, 0))]
        add_strip(t_pts, t_w, t_n, 0, v_notch=True)

    # Iki adet altin kivrik hediye kurdelesi
    for side_s, y_off in ((-1, 0.018), (1, -0.016)):
        c_pts, c_w, c_n = [], [], []
        NC = 32
        for i in range(NC + 1):
            u = i / NC; ang = u * 3.2 * math.pi; r_sp = 0.015 * (1 - u * 0.28)
            px = side_s * (0.018 + u * 0.105) + math.cos(ang) * r_sp * 0.4
            py = y_off + math.sin(ang) * r_sp
            pz = 0.026 + math.sin(u * math.pi) * 0.052 - u * 0.028 + math.cos(ang) * r_sp
            c_pts.append(Vector((px, py, pz)))
            c_w.append(0.011)
            c_n.append(Vector((0, math.cos(ang), math.sin(ang))))
        add_strip(c_pts, c_w, c_n, 1)

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new("Hediye_Fiyonk"); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    ob = bpy.data.objects.new("Hediye_Fiyonk", me)
    bpy.context.scene.collection.objects.link(ob)
    ob.data.materials.append(mat_kirmizi)
    ob.data.materials.append(mat_altin)
    m_sol = ob.modifiers.new("Kalinlik", 'SOLIDIFY'); m_sol.thickness = 0.0036; m_sol.offset = 0.0
    m_sub = ob.modifiers.new("Yumusak", 'SUBSURF'); m_sub.levels = 1; m_sub.render_levels = 1
    ob.location = Vector((0.004, -0.010, 1.044))
    ob.rotation_euler = (math.radians(-4), math.radians(-5), math.radians(-5))
    return [ob]

# ===== MODEL 5: KAFADA TERS ACIK KITAP + DONEN KECE YILDIZLAR (Sv28/33/12) =====
def kur_kitap_yildiz():
    mat_kapak  = make_mat("Kaza_KitapKapak",  (0.08, 0.30, 0.28), 0.72)  # camgobegi bez kapak
    mat_altin  = make_mat("Kaza_KitapAltin",  (0.85, 0.56, 0.08), 0.32, metal=0.45)
    mat_sayfa  = make_mat("Kaza_KitapSayfa",  (0.92, 0.88, 0.76), 0.88)
    mat_ayrac  = make_mat("Kaza_KitapAyrac",  (0.65, 0.05, 0.05), 0.65)
    mat_yildiz = make_mat("Kaza_YildizSari",  (0.95, 0.68, 0.06), 0.38, coat=0.35)

    # --- 1) Ters acik kitap (cati gibi bas tepesinde) ---
    bm = bmesh.new()
    L = 0.21  # kitap yuksekligi (on-arka)
    W = 0.135 # tek kanat genisligi
    ang_open = math.radians(34)  # acilma acisi (asagi egik cati)

    # Sirt (spine)
    sp_w = 0.028
    res_s = bmesh.ops.create_cube(bm, size=1.0)
    for v in res_s['verts']:
        v.co = Vector((v.co.x * sp_w, v.co.y * (L + 0.006), v.co.z * 0.010))
    for f in bm.faces:
        if all(v in res_s['verts'] for v in f.verts): f.material_index = 0

    # Sirt ustunde iki altin sus seridi
    for sy in (-0.065, 0.065):
        res_g = bmesh.ops.create_cube(bm, size=1.0)
        for v in res_g['verts']:
            v.co = Vector((v.co.x * (sp_w + 0.002), sy + v.co.y * 0.012, 0.004 + v.co.z * 0.004))
        for f in bm.faces:
            if all(v in res_g['verts'] for v in f.verts): f.material_index = 1

    # Sol ve sag kapak kanatlari + krem sayfa bloklari
    for side in (-1, 1):
        # Sert kapak
        res_c = bmesh.ops.create_cube(bm, size=1.0)
        for v in res_c['verts']:
            lx = (v.co.x + 0.5) * W  # 0..W
            ly = v.co.y * L
            lz = v.co.z * 0.007
            # Cati gibi asagi eg
            px = side * (sp_w * 0.45 + lx * math.cos(ang_open))
            pz = -lx * math.sin(ang_open) + lz
            v.co = Vector((px, ly, pz))
        for f in bm.faces:
            if all(v in res_c['verts'] for v in f.verts): f.material_index = 0

        # Kalin sayfa blogu (kapagin hemen altinda, ucu hafif kivrik)
        N_p = 8
        cols_top, cols_bot = [], []
        for i in range(N_p + 1):
            u = i / N_p
            lx = u * (W - 0.010)
            sag = math.sin(u * math.pi) * 0.008  # dogal sayfa kavisi
            px = side * (sp_w * 0.35 + lx * math.cos(ang_open))
            pz_t = -lx * math.sin(ang_open) - 0.004 - sag * 0.3
            pz_b = pz_t - (0.018 * (1.0 - 0.25 * u))
            cols_top.append((bm.verts.new((px, -L*0.46, pz_t)), bm.verts.new((px, L*0.46, pz_t))))
            cols_bot.append((bm.verts.new((px, -L*0.46, pz_b)), bm.verts.new((px, L*0.46, pz_b))))
        for i in range(N_p):
            # Ust, alt, on, arka yuzler
            for quad in [
                (cols_top[i][0], cols_top[i+1][0], cols_top[i+1][1], cols_top[i][1]),
                (cols_bot[i][1], cols_bot[i+1][1], cols_bot[i+1][0], cols_bot[i][0]),
                (cols_top[i][0], cols_bot[i][0], cols_bot[i+1][0], cols_top[i+1][0]),
                (cols_top[i+1][1], cols_bot[i+1][1], cols_bot[i][1], cols_top[i][1]),
            ]:
                bm.faces.new(quad).material_index = 2
        # Dis kenar kapama
        bm.faces.new((cols_top[-1][0], cols_bot[-1][0], cols_bot[-1][1], cols_top[-1][1])).material_index = 2

    # Arkadan sarkan kirmizi kitap ayraci kurdelesi
    ay_pts = [Vector((0.004, L*0.46, -0.008)), Vector((0.010, L*0.54, -0.032)), Vector((0.016, L*0.56, -0.068)), Vector((0.012, L*0.58, -0.098))]
    rows = []
    for p in ay_pts:
        rows.append((bm.verts.new(p + Vector((-0.008, 0, 0))), bm.verts.new(p + Vector((0.008, 0, 0)))))
    for i in range(len(rows) - 1):
        bm.faces.new((rows[i][0], rows[i+1][0], rows[i+1][1], rows[i][1])).material_index = 3

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me_k = bpy.data.meshes.new("Kitap_Sapka"); bm.to_mesh(me_k); bm.free()
    for p in me_k.polygons: p.use_smooth = False
    ob_k = bpy.data.objects.new("Kitap_Sapka", me_k)
    bpy.context.scene.collection.objects.link(ob_k)
    for m in (mat_kapak, mat_altin, mat_sayfa, mat_ayrac): ob_k.data.materials.append(m)
    ob_k.location = Vector((-0.004, -0.004, 1.078))
    ob_k.rotation_euler = (math.radians(-6), math.radians(8), math.radians(-10))

    # --- 2) Donen kece yildiz halkasi (3 dolgun 5-koseli yildiz) ---
    bm_y = bmesh.new()
    def add_star(center, r_out=0.028, r_in=0.012, thick=0.011, tilt=(0, 0, 0)):
        R = Matrix.Rotation(math.radians(tilt[2]), 3, 'Z') @ Matrix.Rotation(math.radians(tilt[1]), 3, 'Y') @ Matrix.Rotation(math.radians(tilt[0]), 3, 'X')
        ring = []
        for i in range(10):
            a = math.pi/2 + i * (math.pi / 5)
            r = r_out if i % 2 == 0 else r_in
            ring.append(bm_y.verts.new(center + R @ Vector((r * math.cos(a), 0.0, r * math.sin(a)))))
        vf = bm_y.verts.new(center + R @ Vector((0.0, -thick, 0.0)))
        vb = bm_y.verts.new(center + R @ Vector((0.0,  thick, 0.0)))
        for i in range(10):
            j = (i + 1) % 10
            bm_y.faces.new((ring[i], ring[j], vf))
            bm_y.faces.new((ring[j], ring[i], vb))

    star_specs = [
        (0,   0.030, (10, -8,  15)),
        (120, 0.024, (-8, 10, 130)),
        (240, 0.027, (12,  6, 250)),
    ]
    halo_r = 0.145
    halo_z = 1.135
    for deg, r_s, tlt in star_specs:
        a = math.radians(deg - 35)
        pos = Vector((halo_r * math.cos(a), -0.012 + halo_r * math.sin(a), halo_z + math.sin(a) * 0.014))
        add_star(pos, r_out=r_s, r_in=r_s*0.44, thick=r_s*0.36, tilt=tlt)

    bmesh.ops.recalc_face_normals(bm_y, faces=bm_y.faces)
    me_y = bpy.data.meshes.new("Yildiz_Halka"); bm_y.to_mesh(me_y); bm_y.free()
    for p in me_y.polygons: p.use_smooth = True
    ob_y = bpy.data.objects.new("Yildiz_Halka", me_y)
    bpy.context.scene.collection.objects.link(ob_y)
    ob_y.data.materials.append(mat_yildiz)
    return [ob_k, ob_y]

# ===== MODEL 6: KAFADA TEK KIRMIZI CORAP (Sv21 Pembe Camasir) =====
def kur_corap():
    mat_kirmizi = make_mat("Kaza_CorapKirmizi", (0.62, 0.03, 0.03), 0.86)
    mat_beyaz   = make_mat("Kaza_CorapBeyaz",   (0.92, 0.90, 0.85), 0.88)
    mat_serit   = make_mat("Kaza_CorapSerit",   (0.95, 0.72, 0.14), 0.86)

    bm = bmesh.new()
    # Bas tepesinden sag yana sarkmis yumusak orgu corap:
    # u=0 (bilek lastigi, bas tepesinde) -> orta (topuk kivrimi) -> u=1 (burun ucu, yana sarkar)
    path = [
        (Vector((-0.055,  0.015, 1.052)), 0.036, 0.022, 1), # beyaz bilek lastigi
        (Vector((-0.032,  0.008, 1.064)), 0.035, 0.021, 2), # sari serit
        (Vector((-0.005,  0.000, 1.070)), 0.036, 0.022, 0), # kirmizi govde
        (Vector(( 0.028, -0.008, 1.068)), 0.037, 0.023, 0),
        (Vector(( 0.058, -0.014, 1.055)), 0.042, 0.026, 1), # beyaz topuk kabarikligi
        (Vector(( 0.088, -0.020, 1.032)), 0.036, 0.022, 0), # ayak ustu
        (Vector(( 0.112, -0.026, 1.000)), 0.033, 0.020, 0),
        (Vector(( 0.126, -0.030, 0.965)), 0.028, 0.018, 1), # beyaz burun
        (Vector(( 0.130, -0.032, 0.942)), 0.014, 0.010, 1), # burun ucu
    ]
    segs = 20
    rings = []
    for idx, (p, rx, rz, mi) in enumerate(path):
        t = (path[min(idx+1, len(path)-1)][0] - path[max(idx-1, 0)][0]).normalized()
        up = Vector((0, 0, 1))
        if abs(t.dot(up)) > 0.92: up = Vector((1, 0, 0))
        side = t.cross(up).normalized()
        nrm = side.cross(t).normalized()
        ring = []
        for k in range(segs):
            a = 2 * math.pi * k / segs
            # Hafif yassi orgu kesiti
            vpos = p + side * (rx * math.cos(a)) + nrm * (rz * math.sin(a))
            ring.append(bm.verts.new(vpos))
        rings.append((ring, mi))

    for i in range(len(rings) - 1):
        r0, m0 = rings[i]
        r1, m1 = rings[i + 1]
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new((r0[k], r0[j], r1[j], r1[k])).material_index = m0

    # Burun ucunu kapat
    tip_c = bm.verts.new(path[-1][0] + Vector((0.002, -0.002, -0.012)))
    for k in range(segs):
        bm.faces.new((rings[-1][0][k], rings[-1][0][(k+1)%segs], tip_c)).material_index = 1

    # Bilek acikligini hafif iceri kivir (bos agiz hissi)
    cuff_c = bm.verts.new(path[0][0] + Vector((0.015, -0.005, 0.002)))
    for k in range(segs):
        bm.faces.new((rings[0][0][(k+1)%segs], rings[0][0][k], cuff_c)).material_index = 0

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new("Kirmizi_Corap"); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    ob = bpy.data.objects.new("Kirmizi_Corap", me)
    bpy.context.scene.collection.objects.link(ob)
    for m in (mat_kirmizi, mat_beyaz, mat_serit): ob.data.materials.append(m)
    m_sub = ob.modifiers.new("Yumusak", 'SUBSURF'); m_sub.levels = 1; m_sub.render_levels = 1
    return [ob]

# ===== MODEL 7: KECE TUY KUMESI (Minder) + KEDI TUYU (Kedi) =====
def _add_feather(bm, origin, rot_deg, length=0.075, width=0.022, mat_vane=0, mat_quill=1):
    R = Matrix.Rotation(math.radians(rot_deg[2]), 3, 'Z') @ Matrix.Rotation(math.radians(rot_deg[1]), 3, 'Y') @ Matrix.Rotation(math.radians(rot_deg[0]), 3, 'X')
    # Orta sap (quill) + kavisli yumusak tuy yapragi
    N = 10
    left_v, mid_v, right_v = [], [], []
    for i in range(N + 1):
        u = i / N
        z = u * length
        bend = math.sin(u * math.pi * 0.85) * length * 0.16
        # Tuy profili: sap kismi (u<0.2) dar, orta genis, uc yuvarlak
        if u < 0.18:
            w = 0.002
        else:
            uu = (u - 0.18) / 0.82
            w = width * (max(0.0, math.sin(uu * math.pi)) ** 0.72)
            # Dogal tuy centigi
            if i == 5: w *= 0.72
        p_m = origin + R @ Vector((0, bend, z))
        p_l = origin + R @ Vector((-w, bend - w*0.18, z))
        p_r = origin + R @ Vector(( w, bend - w*0.18, z))
        mid_v.append(bm.verts.new(p_m))
        left_v.append(bm.verts.new(p_l))
        right_v.append(bm.verts.new(p_r))
    for i in range(N):
        mi = mat_quill if i < 2 else mat_vane
        bm.faces.new((left_v[i], mid_v[i], mid_v[i+1], left_v[i+1])).material_index = mi
        bm.faces.new((mid_v[i], right_v[i], right_v[i+1], mid_v[i+1])).material_index = mi

def kur_tuyler():
    mat_tuy   = make_mat("Kaza_MinderTuy",  (0.95, 0.93, 0.87), 0.86)
    mat_sap   = make_mat("Kaza_TuySap",     (0.84, 0.78, 0.68), 0.75)
    mat_kedi  = make_mat("Kaza_KediTuyu",   (0.82, 0.38, 0.12), 0.88)
    mat_kedi2 = make_mat("Kaza_KediTuyuAc", (0.94, 0.65, 0.30), 0.88)

    # A) Minder tuy kumesi (sac tepesinde ve yanlarinda 7 yumusak beyaz tuy)
    bm1 = bmesh.new()
    specs_m = [
        (Vector(( 0.005, -0.015, 1.032)), (-18,  12,  10), 0.088, 0.024),
        (Vector((-0.052, -0.022, 1.018)), (-22, -32, -25), 0.078, 0.022),
        (Vector(( 0.058, -0.010, 1.016)), (-12,  36,  30), 0.080, 0.022),
        (Vector((-0.025,  0.032, 1.028)), ( 28, -18, 160), 0.074, 0.020),
        (Vector(( 0.035,  0.036, 1.024)), ( 25,  24, 195), 0.072, 0.020),
        (Vector((-0.082, -0.032, 0.975)), (-35, -55, -15), 0.062, 0.018),
        (Vector(( 0.082, -0.025, 0.978)), (-25,  55,  20), 0.064, 0.018),
    ]
    for pos, rot, ln, wd in specs_m:
        _add_feather(bm1, pos, rot, ln, wd, 0, 1)
    bmesh.ops.recalc_face_normals(bm1, faces=bm1.faces)
    me1 = bpy.data.meshes.new("Tuy_Kumesi"); bm1.to_mesh(me1); bm1.free()
    for p in me1.polygons: p.use_smooth = True
    ob1 = bpy.data.objects.new("Tuy_Kumesi", me1)
    bpy.context.scene.collection.objects.link(ob1)
    ob1.data.materials.append(mat_tuy); ob1.data.materials.append(mat_sap)
    ob1.modifiers.new("Kalinlik", 'SOLIDIFY').thickness = 0.0022

    # B) Kedi tuyu tutamlari (pijama gogus/omuz yuzeyine YAPIŞIK, yatay/capraz duran turuncu-krem kedi tuyu tutamlari)
    bm2 = bmesh.new()
    specs_k = [
        (Vector((-0.042, -0.079, 0.640)), ( 8, -32,  10), 0.046, 0.012, 0),
        (Vector(( 0.036, -0.079, 0.618)), ( 6,  38, -12), 0.044, 0.011, 1),
        (Vector((-0.012, -0.083, 0.580)), ( 8, -18,   8), 0.048, 0.012, 0),
        (Vector(( 0.052, -0.071, 0.680)), ( 8,  45,  12), 0.040, 0.011, 0),
        (Vector((-0.056, -0.070, 0.672)), ( 8, -48, -10), 0.042, 0.011, 1),
        (Vector(( 0.018, -0.084, 0.532)), ( 6,  25,  -8), 0.044, 0.011, 0),
    ]
    for pos, rot, ln, wd, mi in specs_k:
        _add_feather(bm2, pos, rot, ln, wd, mi, mi)
    bmesh.ops.recalc_face_normals(bm2, faces=bm2.faces)
    me2 = bpy.data.meshes.new("Kedi_Tuyu"); bm2.to_mesh(me2); bm2.free()
    for p in me2.polygons: p.use_smooth = True
    ob2 = bpy.data.objects.new("Kedi_Tuyu", me2)
    bpy.context.scene.collection.objects.link(ob2)
    ob2.data.materials.append(mat_kedi); ob2.data.materials.append(mat_kedi2)
    ob2.modifiers.new("Kalinlik", 'SOLIDIFY').thickness = 0.0020
    return [ob1, ob2]

# ===== MODEL 8: CIZGI FILM TER DAMLASI (Lekesiz Yakalanma: TV/Kacis/Baba) =====
def kur_ter():
    mat_su  = make_mat("Kaza_TerMavi",  (0.14, 0.56, 0.92), 0.14, coat=0.90)
    mat_par = make_mat("Kaza_TerParlak",(0.92, 0.98, 1.00), 0.08, coat=1.00)

    bm = bmesh.new()
    # Damla formu: altta yuvarlak, ustte sivri (torna profili)
    def add_drop(center, scale=1.0, tilt=(0, 0, 0)):
        R = Matrix.Rotation(math.radians(tilt[2]), 3, 'Z') @ Matrix.Rotation(math.radians(tilt[1]), 3, 'Y') @ Matrix.Rotation(math.radians(tilt[0]), 3, 'X')
        prof = [
            (0.000, -0.026), (0.012, -0.024), (0.020, -0.016), (0.022, -0.006),
            (0.019,  0.006), (0.013,  0.020), (0.006,  0.034), (0.000,  0.044),
        ]
        segs = 20
        rings = []
        for r, z in prof:
            if r < 1e-6:
                rings.append([bm.verts.new(center + R @ Vector((0, 0, z * scale)))])
            else:
                rings.append([bm.verts.new(center + R @ Vector((r*scale*math.cos(2*math.pi*i/segs), r*scale*0.78*math.sin(2*math.pi*i/segs), z*scale))) for i in range(segs)])
        for a, b in zip(rings, rings[1:]):
            for i in range(segs):
                j = (i + 1) % segs
                if len(a) == 1: f = bm.faces.new((a[0], b[j], b[i]))
                elif len(b) == 1: f = bm.faces.new((a[i], a[j], b[0]))
                else: f = bm.faces.new((a[i], a[j], b[j], b[i]))
                f.material_index = 0
        # Ustunde minik beyaz parlama damlacigi (anime/cizgi film parlakligi)
        res_h = bmesh.ops.create_uvsphere(bm, u_segments=10, v_segments=8, radius=0.0055 * scale)
        for v in res_h['verts']:
            v.co.z *= 1.6; v.co.y *= 0.6
            v.co = center + R @ (v.co + Vector((-0.007*scale, -0.014*scale, -0.003*scale)))
        for f in bm.faces:
            if all(v in res_h['verts'] for v in f.verts): f.material_index = 1

    # Sol sakak yaninda buyuk ana damla + hemen ustunde minik ikinci damla
    add_drop(Vector((0.128, -0.032, 0.968)), scale=1.18, tilt=(0, 14, 0))
    add_drop(Vector((0.148, -0.025, 1.022)), scale=0.58, tilt=(0, 22, 0))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new("Ter_Damlasi"); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    ob = bpy.data.objects.new("Ter_Damlasi", me)
    bpy.context.scene.collection.objects.link(ob)
    ob.data.materials.append(mat_su); ob.data.materials.append(mat_par)
    return [ob]

# ===== MODEL 9: KREMA + RENKLI PASTACILIK SUSU + ISIRILMIS KURABIYE (Sv3/23/37/40) =====
def kur_krema_kurabiye():
    mat_krema   = make_mat("Kaza_KremaBeyaz",   (0.96, 0.93, 0.85), 0.36, coat=0.35)
    mat_cilek   = make_mat("Kaza_KremaPembe",   (0.90, 0.35, 0.45), 0.40)
    mat_sus_s   = make_mat("Kaza_SusSari",      (0.95, 0.72, 0.08), 0.35)
    mat_sus_m   = make_mat("Kaza_SusMavi",      (0.14, 0.55, 0.88), 0.35)
    mat_sus_y   = make_mat("Kaza_SusYesil",     (0.18, 0.70, 0.32), 0.35)
    mat_hamur   = make_mat("Kaza_KurabiyeHamur",(0.65, 0.40, 0.18), 0.86)
    mat_cikol   = make_mat("Kaza_Cikolata",     (0.14, 0.06, 0.03), 0.45)

    # A) Yuzde & burunda kabarik krema + renkli pasta susleri (Head kemigine)
    bm1 = bmesh.new()
    # Burun ve sag yanak uzerinde yumusak krem santi obekleri (yuz y≈-0.105..-0.114, z≈0.84..0.88)
    blobs = [
        (( 0.002, -0.114, 0.856), 0.015, 0), # burun ucu krema
        ((-0.008, -0.110, 0.864), 0.010, 0),
        ((-0.038, -0.102, 0.848), 0.018, 0), # sag yanak buyuk krema bulasigi
        ((-0.052, -0.095, 0.855), 0.013, 0),
        ((-0.028, -0.105, 0.838), 0.012, 0),
        (( 0.036, -0.101, 0.844), 0.014, 1), # sol yanak cilekli krema damlasi
        (( 0.024, -0.106, 0.834), 0.010, 0),
        # Sac tepesinde minik krema topagi
        (( 0.028, -0.045, 1.032), 0.026, 0),
        (( 0.014, -0.048, 1.046), 0.018, 0),
        (( 0.022, -0.044, 1.060), 0.010, 0),
    ]
    for pos, r, mi in blobs:
        res = bmesh.ops.create_uvsphere(bm1, u_segments=12, v_segments=8, radius=r)
        for v in res['verts']:
            v.co.y *= 0.72
            v.co += Vector(pos)
        for f in bm1.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = mi

    # Renkli pasta susleri (sprinkles) kremanin ustunde
    sprinkles = [
        ((-0.040, -0.114, 0.850), (20, 35, 10), 2),
        ((-0.050, -0.106, 0.858), (-15, 60, 40), 3),
        (( 0.004, -0.125, 0.858), (10, -40, 20), 4),
        (( 0.038, -0.112, 0.845), (30, 15, -25), 2),
        (( 0.028, -0.064, 1.038), (15, 50, 10), 3),
        (( 0.018, -0.060, 1.050), (-25, -30, 50), 1),
        (( 0.038, -0.055, 1.030), (40, 20, -15), 4),
    ]
    for pos, rot, mi in sprinkles:
        R = Matrix.Rotation(math.radians(rot[2]), 3, 'Z') @ Matrix.Rotation(math.radians(rot[1]), 3, 'Y') @ Matrix.Rotation(math.radians(rot[0]), 3, 'X')
        res = bmesh.ops.create_cone(bm1, cap_ends=True, cap_tris=False, segments=8, radius1=0.0028, radius2=0.0028, depth=0.012)
        for v in res['verts']: v.co = Vector(pos) + R @ v.co
        for f in bm1.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = mi

    bmesh.ops.recalc_face_normals(bm1, faces=bm1.faces)
    me1 = bpy.data.meshes.new("Krema_Yuz"); bm1.to_mesh(me1); bm1.free()
    for p in me1.polygons: p.use_smooth = True
    ob1 = bpy.data.objects.new("Krema_Yuz", me1)
    bpy.context.scene.collection.objects.link(ob1)
    for m in (mat_krema, mat_cilek, mat_sus_s, mat_sus_m, mat_sus_y): ob1.data.materials.append(m)

    # B) Sag elde isirilmis cikolata parcali kurabiye (RightHand kemigine)
    rh = kemik_pos('RightHand'); rm = kemik_pos('RightHandMiddle1')
    palm = rh.lerp(rm, 0.65) + Vector((0.010, -0.005, -0.005))

    bm2 = bmesh.new()
    segs = 28; r_c = 0.044; thick = 0.014
    top_v, bot_v = [], []
    for i in range(segs):
        a = 2 * math.pi * i / segs
        # Sag ustte buyuk isirik izi (a ≈ 0.3..1.25 rad)
        r = r_c * (1.0 + 0.04 * math.sin(a * 5))
        if 0.25 < a < 1.35:
            bite = math.sin((a - 0.25) / 1.10 * math.pi)
            r -= 0.022 * bite
        top_v.append(bm2.verts.new((r * math.cos(a),  thick/2, r * math.sin(a))))
        bot_v.append(bm2.verts.new((r * math.cos(a), -thick/2, r * math.sin(a))))
    ct = bm2.verts.new((0,  thick/2 + 0.004, 0))
    cb = bm2.verts.new((0, -thick/2 - 0.004, 0))
    for i in range(segs):
        j = (i + 1) % segs
        bm2.faces.new((top_v[i], top_v[j], ct)).material_index = 0
        bm2.faces.new((bot_v[j], bot_v[i], cb)).material_index = 0
        bm2.faces.new((bot_v[i], bot_v[j], top_v[j], top_v[i])).material_index = 0
    # Cikolata parcalari
    for cx, cz in [(-0.018, 0.012), (-0.012, -0.018), (0.016, -0.015), (0.002, 0.002), (-0.024, -0.004)]:
        for sy in (-1, 1):
            res = bmesh.ops.create_uvsphere(bm2, u_segments=8, v_segments=6, radius=0.0065)
            for v in res['verts']:
                v.co.y *= 0.55; v.co += Vector((cx, sy * (thick/2 + 0.001), cz))
            for f in bm2.faces:
                if all(v in res['verts'] for v in f.verts): f.material_index = 1

    bmesh.ops.recalc_face_normals(bm2, faces=bm2.faces)
    me2 = bpy.data.meshes.new("Kurabiye_El"); bm2.to_mesh(me2); bm2.free()
    for p in me2.polygons: p.use_smooth = True
    ob2 = bpy.data.objects.new("Kurabiye_El", me2)
    bpy.context.scene.collection.objects.link(ob2)
    ob2.data.materials.append(mat_hamur); ob2.data.materials.append(mat_cikol)
    ob2.location = palm
    ob2.rotation_euler = (math.radians(15), math.radians(-20), math.radians(25))
    return [ob1, ob2]

# ===== MODEL 10: SUC ALETI EL PROPLARI (Ruj, Yem Kutusu, Kirik Vazo Parcasi) =====
def kur_el_proplari(hangisi="ruj"):
    rh = kemik_pos('RightHand'); rm = kemik_pos('RightHandMiddle1')
    palm = rh.lerp(rm, 0.62) + Vector((0.012, -0.004, -0.004))

    if hangisi == "ruj":
        mat_siyah = make_mat("Kaza_RujSiyah",   (0.05, 0.05, 0.06), 0.25, coat=0.6)
        mat_altin = make_mat("Kaza_RujAltin",   (0.85, 0.62, 0.18), 0.22, metal=0.90)
        mat_uc    = make_mat("Kaza_RujKirmizi", (0.68, 0.02, 0.04), 0.22, coat=0.5)
        bm = bmesh.new()
        # Alt siyah govde
        res1 = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=20, radius1=0.014, radius2=0.014, depth=0.052)
        for v in res1['verts']: v.co.z -= 0.018
        for f in bm.faces:
            if all(v in res1['verts'] for v in f.verts): f.material_index = 0
        # Orta altin bilezik + kovan
        res2 = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=20, radius1=0.0125, radius2=0.0125, depth=0.032)
        for v in res2['verts']: v.co.z += 0.020
        for f in bm.faces:
            if all(v in res2['verts'] for v in f.verts): f.material_index = 1
        # Egik kesimli kirmizi ruj ucu
        res3 = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=20, radius1=0.010, radius2=0.009, depth=0.034)
        for v in res3['verts']:
            if v.co.z > 0:
                v.co.z += v.co.y * 0.85  # ikonik egik ruj kesimi!
            v.co.z += 0.048
        for f in bm.faces:
            if all(v in res3['verts'] for v in f.verts): f.material_index = 2
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        me = bpy.data.meshes.new("Ruj_El"); bm.to_mesh(me); bm.free()
        for p in me.polygons: p.use_smooth = True
        ob = bpy.data.objects.new("Ruj_El", me)
        bpy.context.scene.collection.objects.link(ob)
        for m in (mat_siyah, mat_altin, mat_uc): ob.data.materials.append(m)
        ob.location = palm
        ob.rotation_euler = (math.radians(-42), math.radians(15), math.radians(-10))
        return [ob]

    elif hangisi == "yem":
        mat_kutu  = make_mat("Kaza_YemKutu",  (0.10, 0.45, 0.65), 0.42)
        mat_kapak = make_mat("Kaza_YemKapak", (0.90, 0.42, 0.10), 0.42)
        mat_etik  = make_mat("Kaza_YemEtiket",(0.95, 0.86, 0.55), 0.70)
        bm = bmesh.new()
        # Silindir balik/kedi yemi kutusu
        res1 = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=22, radius1=0.026, radius2=0.026, depth=0.078)
        for f in bm.faces:
            if all(v in res1['verts'] for v in f.verts): f.material_index = 0
        # Orta etiket seridi
        res2 = bmesh.ops.create_cone(bm, cap_ends=False, segments=22, radius1=0.0268, radius2=0.0268, depth=0.042)
        for f in bm.faces:
            if all(v in res2['verts'] for v in f.verts): f.material_index = 2
        # Yana acilmis turuncu kapak
        res3 = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=22, radius1=0.028, radius2=0.028, depth=0.012)
        R_lid = Matrix.Rotation(math.radians(65), 3, 'X')
        for v in res3['verts']:
            v.co = Vector((0, 0.026, 0.042)) + R_lid @ (v.co + Vector((0, -0.022, 0.006)))
        for f in bm.faces:
            if all(v in res3['verts'] for v in f.verts): f.material_index = 1
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        me = bpy.data.meshes.new("Yem_Kutu_El"); bm.to_mesh(me); bm.free()
        for p in me.polygons: p.use_smooth = True
        ob = bpy.data.objects.new("Yem_Kutu_El", me)
        bpy.context.scene.collection.objects.link(ob)
        for m in (mat_kutu, mat_kapak, mat_etik): ob.data.materials.append(m)
        ob.location = palm + Vector((0.0, -0.008, -0.006))
        ob.rotation_euler = (math.radians(125), math.radians(20), math.radians(-15)) # ters donmus dokulur gibi
        return [ob]

    else: # kirik vazo parcasi (kulp + kirik seramik kabuk)
        mat_ser   = make_mat("Kaza_SeramikDis", (0.78, 0.34, 0.24), 0.32, coat=0.5)
        mat_ic    = make_mat("Kaza_SeramikIc",  (0.92, 0.88, 0.82), 0.80)
        bm = bmesh.new()
        # Kavisli kirik seramik parcasi
        kose = [(0.0, 0.052), (0.036, 0.024), (0.028, -0.028), (-0.006, -0.042), (-0.034, -0.012), (-0.024, 0.032)]
        kal = 0.007
        v_out, v_in = [], []
        for x, z in kose:
            y = -(x*x + z*z) * 5.2
            v_out.append(bm.verts.new((x, y - kal/2, z)))
            v_in.append(bm.verts.new((x, y + kal/2, z)))
        co = bm.verts.new((0, -kal/2, 0)); ci = bm.verts.new((0, kal/2, 0))
        n = len(kose)
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((v_out[i], v_out[j], co)).material_index = 0
            bm.faces.new((v_in[j], v_in[i], ci)).material_index = 1
            bm.faces.new((v_out[i], v_in[i], v_in[j], v_out[j])).material_index = 1
        # Yanda kirik vazo kulpu (C seklinde kavis)
        segs_h = 10; r_h = 0.006
        rings_h = []
        for i in range(segs_h + 1):
            a = -math.pi*0.48 + (i/segs_h) * math.pi*0.96
            p = Vector((0.028 + 0.022 * math.cos(a), -0.006, 0.028 * math.sin(a)))
            t = Vector((-math.sin(a), 0, math.cos(a))).normalized()
            n1 = Vector((math.cos(a), 0, math.sin(a))).normalized()
            n2 = Vector((0, 1, 0))
            rings_h.append([bm.verts.new(p + (n1*math.cos(2*math.pi*k/8) + n2*math.sin(2*math.pi*k/8))*r_h) for k in range(8)])
        for i in range(segs_h):
            for k in range(8):
                bm.faces.new((rings_h[i][k], rings_h[i][(k+1)%8], rings_h[i+1][(k+1)%8], rings_h[i+1][k])).material_index = 0
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        me = bpy.data.meshes.new("Kirik_Parca_El"); bm.to_mesh(me); bm.free()
        for p in me.polygons: p.use_smooth = True
        ob = bpy.data.objects.new("Kirik_Parca_El", me)
        bpy.context.scene.collection.objects.link(ob)
        ob.data.materials.append(mat_ser); ob.data.materials.append(mat_ic)
        ob.location = palm
        ob.rotation_euler = (math.radians(10), math.radians(-18), math.radians(22))
        return [ob]

# ===== KOMUT CALISTIR =====
cocuk_hazirla()
cmd = ARGS[0] if ARGS else ""
if cmd == "abajur_export":
    export_fbx(kur_abajur(), "Kaza_Abajur_Sapka.fbx", kemik_pos('Head'))
elif cmd == "hediye_onizle":
    kur_hediye(); render_4aci(ARGS[1])
elif cmd == "hediye_export":
    export_fbx(kur_hediye(), "Kaza_Hediye_Fiyonk.fbx", kemik_pos('Head'))
elif cmd == "kitap_onizle":
    kur_kitap_yildiz(); render_4aci(ARGS[1])
elif cmd == "kitap_export":
    ob_k, ob_y = kur_kitap_yildiz()
    export_fbx([ob_k], "Kaza_Kitap_Sapka.fbx", kemik_pos('Head'))
    export_fbx([ob_y], "Kaza_Yildiz_Halka.fbx", kemik_pos('Head'))
elif cmd == "corap_onizle":
    kur_corap(); render_4aci(ARGS[1])
elif cmd == "corap_export":
    export_fbx(kur_corap(), "Kaza_Kirmizi_Corap.fbx", kemik_pos('Head'))
elif cmd == "tuy_onizle":
    kur_tuyler(); render_4aci(ARGS[1])
elif cmd == "tuy_export":
    ob1, ob2 = kur_tuyler()
    export_fbx([ob1], "Kaza_Tuy_Kumesi.fbx", kemik_pos('Head'))
    export_fbx([ob2], "Kaza_Kedi_Tuyu.fbx", kemik_pos('Spine3'))
elif cmd == "ter_onizle":
    kur_ter(); render_4aci(ARGS[1])
elif cmd == "ter_export":
    export_fbx(kur_ter(), "Kaza_Ter_Damlasi.fbx", kemik_pos('Head'))
elif cmd == "krema_onizle":
    kur_krema_kurabiye(); render_4aci(ARGS[1])
elif cmd == "krema_export":
    ob1, ob2 = kur_krema_kurabiye()
    export_fbx([ob1], "Kaza_Krema_Yuz.fbx", kemik_pos('Head'))
    export_fbx([ob2], "Kaza_Kurabiye_El.fbx", ob2.matrix_world.translation.copy())
elif cmd == "ruj_onizle":
    kur_el_proplari("ruj"); render_4aci(ARGS[1])
elif cmd == "ruj_export":
    o = kur_el_proplari("ruj")[0]
    export_fbx([o], "Kaza_Ruj_El.fbx", o.matrix_world.translation.copy())
elif cmd == "yem_onizle":
    kur_el_proplari("yem"); render_4aci(ARGS[1])
elif cmd == "yem_export":
    o = kur_el_proplari("yem")[0]
    export_fbx([o], "Kaza_Yem_Kutu_El.fbx", o.matrix_world.translation.copy())
elif cmd == "parca_onizle":
    kur_el_proplari("parca"); render_4aci(ARGS[1])
elif cmd == "parca_export":
    o = kur_el_proplari("parca")[0]
    export_fbx([o], "Kaza_Kirik_Parca_El.fbx", o.matrix_world.translation.copy())
