# Meta Ev — Detayli stilize kece 3B bahce/doga ve kilitli oda modelleri (2026-12-17, v2 detayli)
# Kullanim: blender -b -P Araclar/Blender/meta_ev/uret_doga.py
import bpy, bmesh, math, os, random
from mathutils import Vector, Matrix

OUT_DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(OUT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)

def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    for l in list(bpy.data.lights): bpy.data.lights.remove(l)
    for c in list(bpy.data.cameras): bpy.data.cameras.remove(c)

def make_mat(name, srgb, rough=0.90, metal=0.0, coat=0.0):
    def s2l(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92
    lin = (s2l(srgb[0]), s2l(srgb[1]), s2l(srgb[2]), 1.0)
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = lin
        b.inputs["Roughness"].default_value = rough
        b.inputs["Metallic"].default_value = metal
        if "Specular IOR Level" in b.inputs:
            b.inputs["Specular IOR Level"].default_value = 0.14
        if coat > 0 and "Coat Weight" in b.inputs:
            b.inputs["Coat Weight"].default_value = coat
    return m

def add_organic_puff(bm, center, radius, scale=(1,1,1), segs=18, rings=12, bump=0.07, seed=1, mi=0):
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=radius)
    for v in res['verts']:
        d = v.co.normalized()
        n = (math.sin(d.x*5.1 + seed) * math.cos(d.y*4.7 - seed) + math.sin(d.z*6.3 + seed*2)*0.5) * bump
        v.co *= (1.0 + n)
        v.co = Vector((v.co.x*scale[0], v.co.y*scale[1], v.co.z*scale[2])) + Vector(center)
    for f in bm.faces:
        if all(v in res['verts'] for v in f.verts): f.material_index = mi

def add_flower(bm, center, normal, radius=0.075, mi_petal=3, mi_core=4):
    """5 yaprakli stilize cicek + sari orta gobek."""
    n = normal.normalized()
    up = Vector((0, 0, 1)) if abs(n.z) < 0.9 else Vector((1, 0, 0))
    u = n.cross(up).normalized()
    v = n.cross(u).normalized()
    # 5 yaprak
    for k in range(5):
        a = k * (2 * math.pi / 5)
        p_dir = u * math.cos(a) + v * math.sin(a)
        p_pos = Vector(center) + p_dir * (radius * 0.52)
        res = bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=6, radius=radius * 0.42)
        for vt in res['verts']:
            # Yapragi yassilastir
            local = u * vt.co.x + v * vt.co.y + n * (vt.co.z * 0.35)
            vt.co = p_pos + local
        for f in bm.faces:
            if all(vt in res['verts'] for vt in f.verts): f.material_index = mi_petal
    # Orta gobek
    res_c = bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=6, radius=radius * 0.34)
    for vt in res_c['verts']:
        vt.co = Vector(center) + n * (radius * 0.14) + vt.co * 0.9
    for f in bm.faces:
        if all(vt in res_c['verts'] for vt in f.verts): f.material_index = mi_core

def add_leaf_blade(bm, origin, rot_deg, length=0.16, width=0.055, mi=0):
    """Kavisli sivri, ince 3B kalinlikli stilize yaprak/ot bicagi."""
    R = Matrix.Rotation(math.radians(rot_deg[2]), 3, 'Z') @ Matrix.Rotation(math.radians(rot_deg[1]), 3, 'Y') @ Matrix.Rotation(math.radians(rot_deg[0]), 3, 'X')
    N = 6; th = 0.004
    lv, mv, rv, mb = [], [], [], []
    for i in range(N + 1):
        u = i / N
        z = u * length
        bend = (u * u) * length * 0.38
        w = max(0.0015, width * (max(0.0, math.sin(u * math.pi)) ** 0.75))
        lv.append(bm.verts.new(Vector(origin) + R @ Vector((-w, bend, z))))
        mv.append(bm.verts.new(Vector(origin) + R @ Vector(( 0, bend - w*0.18 - th, z))))
        mb.append(bm.verts.new(Vector(origin) + R @ Vector(( 0, bend - w*0.18 + th, z))))
        rv.append(bm.verts.new(Vector(origin) + R @ Vector(( w, bend, z))))
    for i in range(N):
        bm.faces.new((lv[i], mv[i], mv[i+1], lv[i+1])).material_index = mi
        bm.faces.new((mv[i], rv[i], rv[i+1], mv[i+1])).material_index = mi
        bm.faces.new((rv[i], mb[i], mb[i+1], rv[i+1])).material_index = mi
        bm.faces.new((mb[i], lv[i], lv[i+1], mb[i+1])).material_index = mi

def add_tube(bm, pts, radii, segs=12, cap=True, mi=0, bark_flute=0.0):
    rings = []
    for i, (p, r) in enumerate(zip(pts, radii)):
        t = (pts[min(i+1, len(pts)-1)] - pts[max(i-1, 0)]).normalized()
        up = Vector((0, 0, 1)) if abs(t.z) < 0.9 else Vector((1, 0, 0))
        n1 = t.cross(up).normalized()
        n2 = t.cross(n1).normalized()
        ring = []
        for k in range(segs):
            a = 2 * math.pi * k / segs
            fl = 1.0 + bark_flute * math.sin(a * 5 + i * 0.4)
            ring.append(bm.verts.new(p + (n1 * math.cos(a) + n2 * math.sin(a)) * (r * fl)))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new((rings[i][k], rings[i][j], rings[i+1][j], rings[i+1][k])).material_index = mi
    if cap:
        cb = bm.verts.new(pts[0]); ct = bm.verts.new(pts[-1])
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new((rings[0][j], rings[0][k], cb)).material_index = mi
            bm.faces.new((rings[-1][k], rings[-1][j], ct)).material_index = mi

def finish_obj(name, bm, mats, smooth=True):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = smooth
    ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    for m in mats: ob.data.materials.append(m)
    return ob

def export_fbx(ob, filename):
    path = os.path.join(OUT_DIR, filename)
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=True, apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL', use_mesh_modifiers=True, bake_space_transform=True
    )
    print("EXPORTED:", path)

def render_4aci(objs, out_png, center, dist):
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 420
    scene.render.resolution_y = 420
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = 'PNG'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 16

    if not scene.world: scene.world = bpy.data.worlds.new("W")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs[0].default_value = (0.70, 0.83, 0.90, 1.0)
        bg.inputs[1].default_value = 0.85

    for lpos, energy, sz in [((dist*1.1, -dist*1.3, dist*1.5), 440 * (dist/3.0)**2, dist*0.8),
                             ((-dist*1.3, -dist*0.8, dist*1.0), 190 * (dist/3.0)**2, dist*0.9),
                             ((0, dist*1.5, dist*1.2), 210 * (dist/3.0)**2, dist*0.9)]:
        ld = bpy.data.lights.new("L", 'AREA')
        ld.energy = energy; ld.size = sz
        lo = bpy.data.objects.new("L", ld)
        scene.collection.objects.link(lo)
        lo.location = Vector(lpos) + center
        lo.rotation_euler = (center - lo.location).to_track_quat('-Z', 'Y').to_euler()

    cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 50
    cam = bpy.data.objects.new("Cam", cam_d)
    scene.collection.objects.link(cam); scene.camera = cam

    views = [
        ("front", Vector((0, -1, 0.18))),
        ("right", Vector((1, 0, 0.18))),
        ("top3q", Vector((0.72, -0.78, 0.56))),
        ("3q",    Vector((-0.72, -0.78, 0.34))),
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

    imgs = [bpy.data.images.load(t) for t in tiles]
    w, h = imgs[0].size[0], imgs[0].size[1]
    out_img = bpy.data.images.new("Grid", width=w*2, height=h*2, alpha=True)
    buf = [0.0] * (w*2 * h*2 * 4)
    for im, (gx, gy) in zip(imgs, [(0,1),(1,1),(0,0),(1,0)]):
        px = list(im.pixels)
        for row in range(h):
            s0 = row * w * 4
            d0 = ((gy * h + row) * (w * 2) + gx * w) * 4
            buf[d0:d0+w*4] = px[s0:s0+w*4]
    out_img.pixels.foreach_set(buf)
    out_img.filepath_raw = out_png; out_img.file_format = 'PNG'; out_img.save()
    for t in tiles:
        try: os.remove(t)
        except: pass
    for im in imgs + [out_img]: bpy.data.images.remove(im)
    print("RENDERED:", out_png)

# ===== 1. DETAYLI YUVARLAK KECE AGAC (kokler, kovuk, 3 dal, 13 organik yaprak obegi, 5-yaprakli cicekler + elmalar) =====
def kur_agac_yuvarlak():
    m_govde  = make_mat("Kece_Kahve",     (0.52, 0.37, 0.27), 0.92)
    m_koyu   = make_mat("Kece_KahveKoyu", (0.28, 0.18, 0.12), 0.95)
    m_yes1   = make_mat("Kece_Yesil1",    (0.39, 0.62, 0.33), 0.92)
    m_yes2   = make_mat("Kece_Yesil2",    (0.51, 0.74, 0.41), 0.92)
    m_yes3   = make_mat("Kece_Yesil3",    (0.62, 0.80, 0.46), 0.92)
    m_pembe  = make_mat("Kece_CicekPembe",(0.95, 0.56, 0.64), 0.85)
    m_sari   = make_mat("Kece_Hardal",    (0.95, 0.76, 0.24), 0.82)
    m_elma   = make_mat("Kece_Elma",      (0.84, 0.28, 0.24), 0.45, coat=0.35)

    bm = bmesh.new()
    # Hafif kivrik, kabuk oluklu ana govde
    trunk_pts = [Vector((0.0, 0.0, 0.0)), Vector((0.02, -0.01, 0.32)), Vector((-0.02, 0.01, 0.68)),
                 Vector((0.01, 0.0, 1.02)), Vector((0.0, 0.0, 1.28))]
    trunk_r   = [0.24, 0.16, 0.135, 0.115, 0.09]
    add_tube(bm, trunk_pts, trunk_r, segs=16, mi=0, bark_flute=0.07)

    # 4 kok cikintisi (yere saglam tutunan)
    for k in range(4):
        a = k * (math.pi / 2) + 0.35
        r_pts = [Vector((0.06*math.cos(a), 0.06*math.sin(a), 0.24)),
                 Vector((0.20*math.cos(a), 0.20*math.sin(a), 0.09)),
                 Vector((0.34*math.cos(a), 0.34*math.sin(a), 0.01))]
        add_tube(bm, r_pts, [0.09, 0.065, 0.025], segs=10, mi=0)

    # Govde onunde sevimli agac kovugu (halka + koyu ic)
    add_organic_puff(bm, (-0.01, -0.145, 0.62), 0.068, (0.95, 0.42, 1.15), segs=12, rings=8, bump=0.04, mi=0)
    add_organic_puff(bm, (-0.01, -0.162, 0.62), 0.044, (0.90, 0.35, 1.10), segs=12, rings=8, bump=0.02, mi=1)

    # 3 organik dal
    branches = [
        ([Vector((-0.02, 0.0, 0.88)), Vector((-0.24, -0.06, 1.10)), Vector((-0.44, -0.08, 1.26))], [0.08, 0.06, 0.035]),
        ([Vector(( 0.02, 0.0, 0.94)), Vector(( 0.26,  0.04, 1.14)), Vector(( 0.46,  0.06, 1.30))], [0.08, 0.055, 0.035]),
        ([Vector(( 0.00, 0.02, 0.98)), Vector(( 0.02,  0.24, 1.18)), Vector(( 0.04,  0.38, 1.34))], [0.07, 0.05, 0.03]),
    ]
    for bpts, brs in branches:
        add_tube(bm, bpts, brs, segs=10, mi=0)

    # Zengin, organik 13 yaprak obegi (3 yesil tonu, hafif yumrulu)
    canopy = [
        (( 0.00,  0.00, 1.84), 0.54, (1.12, 1.05, 0.90), 2, 1),
        ((-0.46, -0.12, 1.44), 0.42, (1.06, 1.00, 0.88), 3, 2),
        (( 0.48,  0.06, 1.46), 0.44, (1.06, 1.00, 0.88), 2, 3),
        (( 0.04,  0.42, 1.50), 0.42, (1.05, 0.98, 0.88), 3, 4),
        ((-0.06, -0.40, 1.42), 0.40, (1.08, 0.96, 0.86), 4, 5),
        ((-0.34,  0.30, 1.58), 0.36, (1.04, 1.00, 0.90), 2, 6),
        (( 0.36, -0.28, 1.54), 0.35, (1.04, 1.00, 0.90), 4, 7),
        ((-0.26, -0.28, 1.72), 0.34, (1.02, 1.00, 0.92), 4, 8),
        (( 0.28,  0.26, 1.74), 0.36, (1.02, 1.00, 0.92), 3, 9),
        (( 0.02, -0.05, 2.18), 0.32, (1.10, 1.05, 0.82), 4, 10),
        ((-0.58,  0.14, 1.32), 0.28, (1.00, 1.00, 0.88), 2, 11),
        (( 0.58, -0.12, 1.34), 0.27, (1.00, 1.00, 0.88), 3, 12),
    ]
    for pos, r, sc, mi, sd in canopy:
        add_organic_puff(bm, pos, r, sc, segs=16, rings=10, bump=0.08, seed=sd, mi=mi)

    # 5-yaprakli stilize cicekler (kanopi on yuzeyinde acikca gorunsun) + kucuk kirmizi elmalar
    add_flower(bm, (-0.42, -0.52, 1.50), Vector((-0.5, -0.85, 0.2)), 0.095, 5, 6)
    add_flower(bm, ( 0.38, -0.54, 1.62), Vector(( 0.4, -0.85, 0.3)), 0.092, 5, 6)
    add_flower(bm, ( 0.02, -0.74, 1.42), Vector(( 0.0, -0.95, 0.1)), 0.090, 5, 6)
    add_flower(bm, ( 0.62, -0.26, 1.54), Vector(( 0.85, -0.4, 0.2)), 0.088, 5, 6)
    for apos in [(-0.22, -0.58, 1.24), (0.34, -0.52, 1.28), (0.58, 0.08, 1.24)]:
        add_organic_puff(bm, apos, 0.078, (1.0, 1.0, 0.94), segs=12, rings=8, bump=0.03, mi=7)

    # Kok dibinde kucuk yesil ot tutamlari
    for gpos, ang in [((-0.26, -0.18, 0.0), (14, -18, 20)), ((0.24, -0.20, 0.0), (16, 22, -25)), ((-0.12, -0.28, 0.0), (18, 5, 10))]:
        add_leaf_blade(bm, gpos, ang, 0.20, 0.045, mi=3)
        add_leaf_blade(bm, gpos, (ang[0]+8, ang[1]-18, ang[2]+40), 0.15, 0.038, mi=4)

    for v in bm.verts:
        if v.co.z < 0: v.co.z = 0
    return finish_obj("Ev_Agac_Yuvarlak", bm, [m_govde, m_koyu, m_yes1, m_yes2, m_yes3, m_pembe, m_sari, m_elma])

# ===== 2. DETAYLI KECE CAM AGACI (4 katmanli dilimli/sarkik dallar + kozalaklar + koklu govde) =====
def kur_agac_cam():
    m_govde = make_mat("Kece_Kahve",   (0.50, 0.35, 0.25), 0.92)
    m_cam1  = make_mat("Kece_Cam1",    (0.28, 0.50, 0.45), 0.92)
    m_cam2  = make_mat("Kece_Cam2",    (0.36, 0.59, 0.49), 0.92)
    m_cam3  = make_mat("Kece_Cam3",    (0.47, 0.70, 0.48), 0.92)
    m_koza  = make_mat("Kece_Kozalak", (0.44, 0.28, 0.16), 0.88)

    bm = bmesh.new()
    # Oluklu govde + kok genislemesi
    add_tube(bm, [Vector((0,0,0)), Vector((0,0,0.32)), Vector((0,0,0.72))], [0.21, 0.14, 0.11], segs=14, mi=0, bark_flute=0.08)

    # 4 katmanli dilimli/sarkik cam dallari (her katmanda 7-9 ayri dal lobu!)
    tiers = [
        (0.56, 0.88, 0.26, 0.68, 9, 0.0,  1),
        (1.06, 0.72, 0.22, 0.64, 8, 0.38, 2),
        (1.52, 0.54, 0.16, 0.58, 7, 0.15, 3),
        (1.94, 0.36, 0.02, 0.54, 6, 0.52, 2),
    ]
    for z0, r_out, r_top, h, n_lobes, phase, mi in tiers:
        segs = n_lobes * 4
        ring_b, ring_m, ring_t = [], [], []
        for i in range(segs):
            a = 2 * math.pi * i / segs + phase
            # Her dal lobu disari cikar ve ucu hafif asagi sarkar!
            lobe = (math.cos(n_lobes * (a - phase)) + 1.0) * 0.5  # 0..1
            rb = r_out * (0.78 + 0.26 * (lobe ** 0.75))
            zb = z0 - 0.09 * lobe
            rm = (r_out * 0.55 + r_top * 0.45) * (0.86 + 0.15 * lobe)
            zm = z0 + h * 0.50
            ring_b.append(bm.verts.new((rb * math.cos(a), rb * math.sin(a), zb)))
            ring_m.append(bm.verts.new((rm * math.cos(a), rm * math.sin(a), zm)))
            ring_t.append(bm.verts.new((r_top * math.cos(a), r_top * math.sin(a), z0 + h)))
        cb = bm.verts.new((0, 0, z0 + 0.05))
        ct = bm.verts.new((0, 0, z0 + h + 0.06))
        for i in range(segs):
            j = (i + 1) % segs
            bm.faces.new((ring_b[i], ring_b[j], ring_m[j], ring_m[i])).material_index = mi
            bm.faces.new((ring_m[i], ring_m[j], ring_t[j], ring_t[i])).material_index = mi
            bm.faces.new((ring_b[j], ring_b[i], cb)).material_index = mi
            bm.faces.new((ring_t[i], ring_t[j], ct)).material_index = mi

    # Alt dallardan sarkan sevimli kozalaklar
    for k in range(5):
        a = k * (2 * math.pi / 5) + 0.3
        pos = Vector((0.62 * math.cos(a), 0.62 * math.sin(a), 0.52 + (k % 2) * 0.46))
        add_organic_puff(bm, pos, 0.062, (0.78, 0.78, 1.35), segs=10, rings=8, bump=0.12, seed=k, mi=4)

    for v in bm.verts:
        if v.co.z < 0: v.co.z = 0
    return finish_obj("Ev_Agac_Cam", bm, [m_govde, m_cam1, m_cam2, m_cam3, m_koza])

# ===== 3. DETAYLI CICEKLI KECE CALI (yaprak bicaklari + 9 organik obek + 5-yaprakli cicekler + meyveler) =====
def kur_cali():
    m_yes1  = make_mat("Kece_Yesil1",    (0.38, 0.61, 0.33), 0.92)
    m_yes2  = make_mat("Kece_Yesil2",    (0.49, 0.72, 0.40), 0.92)
    m_yes3  = make_mat("Kece_Yesil3",    (0.60, 0.79, 0.46), 0.92)
    m_pembe = make_mat("Kece_CicekPembe",(0.95, 0.54, 0.62), 0.85)
    m_sari  = make_mat("Kece_Hardal",    (0.95, 0.75, 0.22), 0.82)
    m_krem  = make_mat("Kece_Krem",      (0.98, 0.95, 0.89), 0.85)
    m_meyve = make_mat("Kece_Meyve",     (0.84, 0.26, 0.24), 0.45)

    bm = bmesh.new()
    puffs = [
        (( 0.00,  0.00, 0.28), 0.28, (1.12, 0.96, 0.90), 1, 1),
        ((-0.26,  0.04, 0.21), 0.23, (1.06, 0.96, 0.86), 0, 2),
        (( 0.27, -0.02, 0.22), 0.24, (1.06, 0.96, 0.86), 0, 3),
        (( 0.02, -0.18, 0.18), 0.19, (1.04, 0.92, 0.84), 2, 4),
        ((-0.14,  0.16, 0.24), 0.20, (1.02, 0.94, 0.86), 1, 5),
        (( 0.16,  0.15, 0.23), 0.19, (1.02, 0.94, 0.86), 2, 6),
        (( 0.00,  0.02, 0.42), 0.17, (1.05, 0.95, 0.84), 2, 7),
    ]
    for pos, r, sc, mi, sd in puffs:
        add_organic_puff(bm, pos, r, sc, segs=14, rings=10, bump=0.09, seed=sd, mi=mi)

    # Eteklere dogal disari cikan sivri yapraklar
    for k in range(10):
        a = k * (2 * math.pi / 10) + 0.2
        pos = Vector((0.32 * math.cos(a), 0.26 * math.sin(a), 0.04))
        deg_z = math.degrees(a) - 90
        add_leaf_blade(bm, pos, (42, 0, deg_z), 0.22, 0.062, mi=0 if k % 2 else 1)

    # 5-yaprakli stilize cicekler
    add_flower(bm, (-0.18, -0.25, 0.31), Vector((-0.4, -0.8, 0.4)), 0.070, 3, 4)
    add_flower(bm, ( 0.19, -0.24, 0.28), Vector(( 0.4, -0.8, 0.4)), 0.068, 5, 4)
    add_flower(bm, ( 0.00, -0.12, 0.52), Vector(( 0.0, -0.4, 0.9)), 0.072, 3, 4)
    add_flower(bm, ( 0.34, -0.10, 0.33), Vector(( 0.8, -0.4, 0.4)), 0.060, 5, 4)
    add_flower(bm, (-0.33, -0.08, 0.30), Vector((-0.8, -0.4, 0.4)), 0.060, 4, 5)
    # Minik kirmizi meyveler
    for bpos in [(0.06, -0.32, 0.21), (-0.08, -0.30, 0.22), (0.28, -0.18, 0.19)]:
        add_organic_puff(bm, bpos, 0.028, (1,1,1), segs=8, rings=6, bump=0.02, mi=6)

    for v in bm.verts:
        if v.co.z < 0: v.co.z = 0
    return finish_obj("Ev_Cali_Cicekli", bm, [m_yes1, m_yes2, m_yes3, m_pembe, m_sari, m_krem, m_meyve])

# ===== 4. DETAYLI TAS PATIKA (pahli duzensiz kayrak taslar + cakillar + aralarinda ot tutamlari) =====
def kur_tas_patika():
    m_tas1 = make_mat("Kece_TasKrem", (0.91, 0.86, 0.76), 0.90)
    m_tas2 = make_mat("Kece_TasBej",  (0.83, 0.76, 0.65), 0.90)
    m_tas3 = make_mat("Kece_TasGri",  (0.75, 0.71, 0.64), 0.90)
    m_ot   = make_mat("Kece_Yesil2",  (0.50, 0.72, 0.40), 0.92)

    bm = bmesh.new()
    def add_flagstone(center, rx, ry, h, sides, rot_z, seed, mi):
        rng = random.Random(seed)
        R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
        ring_b, ring_m, ring_t = [], [], []
        for i in range(sides):
            a = 2 * math.pi * i / sides
            jr = 0.88 + rng.random() * 0.24
            px, py = rx * jr * math.cos(a), ry * jr * math.sin(a)
            ring_b.append(bm.verts.new(Vector(center) + R @ Vector((px*1.02, py*1.02, 0.0))))
            ring_m.append(bm.verts.new(Vector(center) + R @ Vector((px, py, h*0.72))))
            ring_t.append(bm.verts.new(Vector(center) + R @ Vector((px*0.86, py*0.86, h + rng.uniform(-0.005, 0.006)))))
        ct = bm.verts.new(Vector(center) + Vector((0, 0, h + 0.008)))
        cb = bm.verts.new(Vector(center))
        for i in range(sides):
            j = (i + 1) % sides
            bm.faces.new((ring_b[i], ring_b[j], ring_m[j], ring_m[i])).material_index = mi
            bm.faces.new((ring_m[i], ring_m[j], ring_t[j], ring_t[i])).material_index = mi
            bm.faces.new((ring_t[i], ring_t[j], ct)).material_index = mi
            bm.faces.new((ring_b[j], ring_b[i], cb)).material_index = mi

    # 4 ana kayrak tasi + 4 kucuk cakil
    add_flagstone((-0.07, -0.52, 0), 0.27, 0.20, 0.055, 7,  14, 1, 0)
    add_flagstone(( 0.09, -0.14, 0), 0.24, 0.19, 0.052, 6, -18, 2, 1)
    add_flagstone((-0.05,  0.24, 0), 0.26, 0.21, 0.055, 7,   8, 3, 0)
    add_flagstone(( 0.06,  0.60, 0), 0.22, 0.18, 0.050, 6, -10, 4, 2)
    for pos, r, mi in [((0.26, -0.38, 0), 0.075, 2), ((-0.26, 0.04, 0), 0.08, 1), ((0.24, 0.42, 0), 0.07, 0), ((-0.22, -0.26, 0), 0.06, 2)]:
        add_flagstone(pos, r, r*0.82, 0.038, 6, r*400, int(r*1000), mi)
    # Taslar arasinda minik yesil ot bicaklari
    for gp in [(-0.20, -0.34, 0), (0.22, -0.04, 0), (-0.18, 0.40, 0)]:
        add_leaf_blade(bm, gp, (22, -12, 15), 0.12, 0.026, mi=3)
        add_leaf_blade(bm, gp, (28,  18, 85), 0.09, 0.022, mi=3)

    return finish_obj("Ev_Tas_Patika", bm, [m_tas1, m_tas2, m_tas3, m_ot], smooth=False)

# ===== 5. DETAYLI BAHCE KAYASI (yontulmus stilize kayalar + yosun sapkasi + 2 minik benekli mantar!) =====
def kur_tas_kaya():
    m_kaya1  = make_mat("Kece_Kaya1",   (0.75, 0.70, 0.63), 0.90)
    m_kaya2  = make_mat("Kece_Kaya2",   (0.63, 0.59, 0.53), 0.90)
    m_yosun  = make_mat("Kece_Yosun",   (0.45, 0.68, 0.36), 0.94)
    m_sap    = make_mat("Kece_MantarS", (0.96, 0.92, 0.82), 0.88)
    m_bas    = make_mat("Kece_MantarB", (0.82, 0.25, 0.22), 0.72)

    bm = bmesh.new()
    # Stilize yontulmus kayalar (icosphere + hafif duz yuzler)
    def add_boulder(center, rx, ry, rz, seed, mi):
        rng = random.Random(seed)
        res = bmesh.ops.create_icosphere(bm, subdivisions=2, radius=1.0)
        for v in res['verts']:
            d = v.co.normalized()
            n = 0.86 + 0.22 * math.sin(d.x*3.7 + seed) * math.cos(d.y*4.1 - seed) + rng.uniform(-0.04, 0.04)
            v.co = Vector((d.x * rx * n, d.y * ry * n, d.z * rz * n)) + Vector(center)
            if v.co.z < 0: v.co.z = 0
        for f in bm.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = mi

    add_boulder(( 0.00,  0.00, 0.20), 0.35, 0.28, 0.25, 11, 0)
    add_boulder(( 0.30, -0.10, 0.12), 0.22, 0.19, 0.16, 22, 1)
    add_boulder((-0.26,  0.10, 0.10), 0.18, 0.16, 0.13, 33, 1)

    # Ana kayanin ustunde yumusak yosun yastigi
    add_organic_puff(bm, (-0.04, 0.02, 0.39), 0.20, (1.15, 0.95, 0.35), segs=14, rings=8, bump=0.10, seed=5, mi=2)

    # Kayanin dibinde 2 sevimli benekli kirmizi mantar!
    def add_mushroom(pos, sc=1.0, tilt=(0,0,0)):
        R = Matrix.Rotation(math.radians(tilt[1]), 3, 'Y') @ Matrix.Rotation(math.radians(tilt[0]), 3, 'X')
        add_tube(bm, [Vector(pos), Vector(pos) + R @ Vector((0, 0, 0.11*sc))], [0.026*sc, 0.018*sc], segs=10, mi=3)
        cap_c = Vector(pos) + R @ Vector((0, 0, 0.11*sc))
        res = bmesh.ops.create_uvsphere(bm, u_segments=14, v_segments=8, radius=0.068*sc)
        for v in res['verts']:
            v.co.z = max(-0.012*sc, v.co.z * 0.68)
            v.co = cap_c + R @ v.co
        for f in bm.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = 4
        # Krem benekler
        for sp in [(0.032, -0.025, 0.025), (-0.030, -0.020, 0.028), (0.005, 0.032, 0.032)]:
            add_organic_puff(bm, cap_c + R @ (Vector(sp)*sc), 0.013*sc, (1,1,0.5), segs=8, rings=6, bump=0, mi=3)

    add_mushroom((-0.26, -0.18, 0.0), 1.15, (8, -10, 0))
    add_mushroom((-0.17, -0.23, 0.0), 0.72, (12, 14, 0))

    return finish_obj("Ev_Tas_Kaya", bm, [m_kaya1, m_kaya2, m_yosun, m_sap, m_bas])

# ===== 6. DETAYLI KECE BULUT (11 asimetrik obek + alt pastel golge + kece dikis izi!) =====
def kur_bulut():
    m_ust   = make_mat("Kece_BulutUst",   (0.99, 0.98, 0.95), 0.95)
    m_alt   = make_mat("Kece_BulutAlt",   (0.90, 0.93, 0.96), 0.95)
    m_dikis = make_mat("Kece_BulutDikis", (0.80, 0.85, 0.90), 0.92)

    bm = bmesh.new()
    puffs = [
        (( 0.00,  0.00,  0.26), 0.64, (1.12, 0.86, 0.94), 0, 1),
        ((-0.58,  0.04,  0.10), 0.50, (1.08, 0.84, 0.88), 0, 2),
        (( 0.62, -0.04,  0.14), 0.52, (1.10, 0.85, 0.90), 0, 3),
        ((-1.05,  0.02, -0.04), 0.36, (1.06, 0.80, 0.78), 0, 4),
        (( 1.10,  0.00, -0.02), 0.38, (1.06, 0.80, 0.80), 0, 5),
        (( 0.24, -0.26,  0.14), 0.42, (1.05, 0.82, 0.86), 0, 6),
        ((-0.30, -0.24,  0.06), 0.38, (1.05, 0.82, 0.84), 0, 7),
        (( 0.18,  0.28,  0.14), 0.44, (1.05, 0.82, 0.84), 0, 8),
        # Alt kabarik kivrimlar (pastel gok golgeli)
        ((-0.45, -0.08, -0.20), 0.36, (1.25, 0.82, 0.55), 1, 9),
        (( 0.42, -0.08, -0.20), 0.38, (1.25, 0.82, 0.55), 1, 10),
        (( 0.00, -0.06, -0.22), 0.42, (1.25, 0.84, 0.52), 1, 11),
    ]
    for pos, r, sc, mi, sd in puffs:
        add_organic_puff(bm, pos, r, sc, segs=16, rings=10, bump=0.05, seed=sd, mi=mi)

    # On yuzde ince kece dikis izleri (el isi hissi!)
    for k in range(7):
        x = -0.85 + k * 0.28
        res = bmesh.ops.create_cube(bm, size=1.0)
        for v in res['verts']: v.co = Vector((x + v.co.x*0.12, -0.44 + v.co.y*0.03, -0.18 + math.sin(k)*0.03 + v.co.z*0.028))
        for f in bm.faces:
            if all(v in res['verts'] for v in f.verts): f.material_index = 2

    return finish_obj("Ev_Bulut", bm, [m_ust, m_alt, m_dikis])

# ===== 7. DETAYLI ARKA PLAN KECE TEPE (iki tonlu katmanli cayir + minik yamalar) =====
def kur_tepe():
    m_tepe1 = make_mat("Kece_Tepe1", (0.58, 0.78, 0.48), 0.95)
    m_tepe2 = make_mat("Kece_Tepe2", (0.68, 0.85, 0.55), 0.95)
    m_yama  = make_mat("Kece_Tepe3", (0.76, 0.88, 0.58), 0.95)

    bm = bmesh.new()
    add_organic_puff(bm, ( 0.0,  0.0, 0.0), 3.4, (1.45, 0.88, 0.78), segs=28, rings=16, bump=0.04, seed=1, mi=0)
    add_organic_puff(bm, (-3.4,  0.3, 0.0), 2.5, (1.35, 0.84, 0.66), segs=22, rings=12, bump=0.04, seed=2, mi=1)
    add_organic_puff(bm, ( 3.6,  0.2, 0.0), 2.7, (1.30, 0.82, 0.70), segs=22, rings=12, bump=0.04, seed=3, mi=1)
    # On etekte gunesli cayir yamasi
    add_organic_puff(bm, (-0.8, -1.6, 0.0), 2.0, (1.40, 0.75, 0.46), segs=20, rings=10, bump=0.03, seed=4, mi=2)
    for v in bm.verts:
        if v.co.z < 0: v.co.z = 0
    return finish_obj("Ev_Tepe", bm, [m_tepe1, m_tepe2, m_yama])

# ===== 8. DETAYLI KILITLI ODA CATISI (tek tek oluklu kiremitler + yuvarlak cati penceresi + ahsap mertek + tugla baca!) =====
def kur_cati():
    m_kir1  = make_mat("Kece_Kiremit1", (0.78, 0.37, 0.28), 0.88)
    m_kir2  = make_mat("Kece_Kiremit2", (0.68, 0.30, 0.22), 0.88)
    m_kir3  = make_mat("Kece_Kiremit3", (0.85, 0.45, 0.32), 0.88)
    m_krem  = make_mat("Kece_Krem",     (0.98, 0.95, 0.89), 0.88)
    m_duvar = make_mat("Kece_Duvar",    (0.95, 0.80, 0.76), 0.92)
    m_ahsap = make_mat("Kece_Ahsap",    (0.56, 0.40, 0.29), 0.88)
    m_cam   = make_mat("Kece_Cam",      (0.62, 0.82, 0.90), 0.22, coat=0.6)

    bm = bmesh.new()
    W, D, H = 4.4, 3.8, 1.42
    t = 0.14
    rng = random.Random(7)

    # Sol ve sag ucgen alin duvarlari + yuvarlak cati penceresi!
    for sx in (-1, 1):
        x0 = sx * (W/2 - 0.20)
        v1 = bm.verts.new((x0, -D/2 + 0.18, 0.0))
        v2 = bm.verts.new((x0,  D/2 - 0.18, 0.0))
        v3 = bm.verts.new((x0,  0.0,        H - 0.05))
        bm.faces.new((v1, v2, v3) if sx > 0 else (v2, v1, v3)).material_index = 4

        # Yuvarlak cati penceresi (cerceve + cam + arti kayit)
        wx = x0 + sx * 0.02
        wz = H * 0.42
        res_f = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=20, radius1=0.34, radius2=0.34, depth=0.08)
        Ry = Matrix.Rotation(math.pi/2, 3, 'Y')
        for v in res_f['verts']: v.co = Vector((wx, 0, wz)) + Ry @ v.co
        for f in bm.faces:
            if all(v in res_f['verts'] for v in f.verts): f.material_index = 3
        res_g = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=20, radius1=0.26, radius2=0.26, depth=0.10)
        for v in res_g['verts']: v.co = Vector((wx, 0, wz)) + Ry @ v.co
        for f in bm.faces:
            if all(v in res_g['verts'] for v in f.verts): f.material_index = 6
        # Arti kayitlar
        for bar_sz in [(0.12, 0.52, 0.045), (0.12, 0.045, 0.52)]:
            res_c = bmesh.ops.create_cube(bm, size=1.0)
            for v in res_c['verts']: v.co = Vector((wx + sx*0.01, v.co.y*bar_sz[1], wz + v.co.z*bar_sz[2])) + Vector((v.co.x*bar_sz[0], 0, 0))
            for f in bm.faces:
                if all(v in res_c['verts'] for v in f.verts): f.material_index = 3

    # Iki egik cati kanadi + TEK TEK DIZILMIS KIREMITLER + sacak ahsap mertekleri!
    for sy in (-1, 1):
        p_eave  = Vector((0, sy * D/2, 0.0))
        p_ridge = Vector((0, 0.0, H))
        L_slope = (p_eave - p_ridge).length
        mid = (p_eave + p_ridge) * 0.5
        ang_x = math.atan2(H, D/2) * (-sy)
        R = Matrix.Rotation(ang_x, 3, 'X')
        nrm = Vector((0, sy * H, D/2)).normalized()

        # Alt ahsap cati tabani
        res_base = bmesh.ops.create_cube(bm, size=1.0)
        for v in res_base['verts']:
            v.co = mid + R @ Vector((v.co.x * (W - 0.06), v.co.y * (L_slope - 0.04), v.co.z * t))
        for f in bm.faces:
            if all(v in res_base['verts'] for v in f.verts): f.material_index = 5

        # 5 sira x 11 sutun tek tek kabartmali kiremit!
        rows, cols = 5, 11
        tile_w = (W + 0.04) / cols
        tile_l = (L_slope + 0.06) / rows
        for r_i in range(rows):
            u = (r_i + 0.5) / rows
            for c_i in range(cols):
                x_t = -W/2 + (c_i + 0.5) * tile_w + (0.04 if r_i % 2 else -0.04) * 0.3
                c_pos = p_ridge.lerp(p_eave, u) + Vector((x_t, 0, 0)) + nrm * (t * 0.54 + (rows - r_i) * 0.004)
                mi = [0, 1, 2][(r_i * 3 + c_i + rng.randint(0, 1)) % 3]
                res_t = bmesh.ops.create_cube(bm, size=1.0)
                # Hafif bombeli ve alt ucu kalin kiremit
                for v in res_t['verts']:
                    dome = 0.015 * (1.0 - (v.co.x * 2.0)**2)
                    v.co = c_pos + R @ Vector((v.co.x * (tile_w * 0.94), v.co.y * (tile_l * 1.06), v.co.z * 0.045 + dome))
                for f in bm.faces:
                    if all(v in res_t['verts'] for v in f.verts): f.material_index = mi

        # Sacak altinda gorunen 7 ahsap mertek ucu
        for k in range(7):
            xm = -W/2 + 0.35 + k * ((W - 0.70) / 6.0)
            res_m = bmesh.ops.create_cube(bm, size=1.0)
            for v in res_m['verts']:
                v.co = Vector((xm, sy * (D/2 - 0.14), -0.06)) + R @ Vector((v.co.x * 0.10, v.co.y * 0.28, v.co.z * 0.10))
            for f in bm.faces:
                if all(v in res_m['verts'] for v in f.verts): f.material_index = 5

    # Mahya (yuvarlatilmis krem mahya kiremitleri)
    for k in range(10):
        xm = -W/2 + 0.22 + k * ((W - 0.44) / 9.0)
        add_organic_puff(bm, (xm, 0.0, H + 0.08), 0.16, (1.5, 0.72, 0.62), segs=10, rings=6, bump=0.02, mi=3)

    # Detayli tugla baca + kademeli baslik + baca borusu
    bx, by, bz = 1.25, 0.58, H * 0.80
    for box_c, box_s, mi in [
        ((bx, by, bz),        (0.50, 0.50, 0.96), 1),
        ((bx, by, bz + 0.44), (0.58, 0.58, 0.12), 0),
        ((bx, by, bz + 0.54), (0.66, 0.66, 0.12), 3),
    ]:
        res_b = bmesh.ops.create_cube(bm, size=1.0)
        for v in res_b['verts']: v.co = Vector((box_c[0]+v.co.x*box_s[0], box_c[1]+v.co.y*box_s[1], box_c[2]+v.co.z*box_s[2]))
        for f in bm.faces:
            if all(v in res_b['verts'] for v in f.verts): f.material_index = mi
    # Baca borusu (silindir)
    res_p = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=14, radius1=0.14, radius2=0.16, depth=0.22)
    for v in res_p['verts']: v.co += Vector((bx, by, bz + 0.68))
    for f in bm.faces:
        if all(v in res_p['verts'] for v in f.verts): f.material_index = 0

    return finish_obj("Ev_Kilitli_Cati", bm, [m_kir1, m_kir2, m_kir3, m_krem, m_duvar, m_ahsap, m_cam], smooth=False)

# ===== 9. DETAYLI KECE ASMA KILIT (kece dikis cercevesi + kose percinleri + altin anahtar plakasi + metal bilezik!) =====
def kur_kilit():
    m_sari  = make_mat("Kece_Hardal",    (0.90, 0.64, 0.24), 0.84)
    m_altin = make_mat("Kece_Altin",     (0.96, 0.78, 0.34), 0.35, metal=0.45)
    m_koyu  = make_mat("Kece_KahveKoyu", (0.30, 0.20, 0.14), 0.90)
    m_metal = make_mat("Kece_KilitDemir",(0.68, 0.65, 0.62), 0.32, metal=0.75)
    m_krem  = make_mat("Kece_Krem",      (0.98, 0.95, 0.89), 0.90)

    bm = bmesh.new()
    W_k, D_k, H_k, r_c = 0.48, 0.19, 0.40, 0.070
    prof2d = []
    corners = [( W_k/2 - r_c,  H_k/2 - r_c, 0), (-W_k/2 + r_c,  H_k/2 - r_c, math.pi/2),
               (-W_k/2 + r_c, -H_k/2 + r_c, math.pi), ( W_k/2 - r_c, -H_k/2 + r_c, 1.5*math.pi)]
    for cx_c, cz_c, a0 in corners:
        for k in range(5):
            a = a0 + k * (math.pi / 2) / 4
            prof2d.append((cx_c + r_c * math.cos(a), 0.21 + cz_c + r_c * math.sin(a)))
    y_layers = [(-D_k/2, 0.88), (-D_k*0.36, 1.0), (D_k*0.36, 1.0), (D_k/2, 0.88)]
    rings_k = [[bm.verts.new((px*sc, yl, 0.21 + (pz-0.21)*sc)) for px, pz in prof2d] for yl, sc in y_layers]
    np = len(prof2d)
    for li in range(len(rings_k) - 1):
        for i in range(np):
            j = (i + 1) % np
            bm.faces.new((rings_k[li][i], rings_k[li][j], rings_k[li+1][j], rings_k[li+1][i])).material_index = 0
    cf = bm.verts.new((0, -D_k/2 - 0.008, 0.21)); cb = bm.verts.new((0, D_k/2 + 0.008, 0.21))
    for i in range(np):
        j = (i + 1) % np
        bm.faces.new((rings_k[0][j], rings_k[0][i], cf)).material_index = 0
        bm.faces.new((rings_k[-1][i], rings_k[-1][j], cb)).material_index = 0

    # On ve arka yuzde krem kece dikis cizgileri + 4 kose altin percini!
    for sy in (-1, 1):
        fy = sy * (D_k/2 + 0.006)
        # Yatay ust/alt dikis
        for sx_i in range(-3, 4):
            for sz_pos in (0.065, 0.355):
                res_s = bmesh.ops.create_cube(bm, size=1.0)
                for v in res_s['verts']: v.co = Vector((sx_i*0.052 + v.co.x*0.028, fy + v.co.y*0.012, sz_pos + v.co.z*0.014))
                for f in bm.faces:
                    if all(v in res_s['verts'] for v in f.verts): f.material_index = 4
        # Dikey sol/sag dikis
        for sz_i in range(-2, 3):
            for sx_pos in (-0.185, 0.185):
                res_s = bmesh.ops.create_cube(bm, size=1.0)
                for v in res_s['verts']: v.co = Vector((sx_pos + v.co.x*0.014, fy + v.co.y*0.012, 0.21 + sz_i*0.052 + v.co.z*0.028))
                for f in bm.faces:
                    if all(v in res_s['verts'] for v in f.verts): f.material_index = 4
        # 4 kose altin percini
        for rx in (-0.17, 0.17):
            for rz in (0.08, 0.34):
                add_organic_puff(bm, (rx, fy, rz), 0.018, (1, 0.5, 1), segs=10, rings=6, bump=0, mi=1)

    # On yuzde altin anahtar rozet plakasi + net gorunen koyu anahtar deligi
    add_organic_puff(bm, (0, -D_k/2 - 0.008, 0.21), 0.088, (1.0, 0.18, 1.25), segs=16, rings=8, bump=0, mi=1)
    add_organic_puff(bm, (0, -D_k/2 - 0.024, 0.242), 0.038, (1.0, 0.28, 1.0), segs=12, rings=8, bump=0, mi=2)
    res_kh = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=8, radius1=0.034, radius2=0.018, depth=0.105)
    for v in res_kh['verts']: v.co = Vector((v.co.x, -D_k/2 - 0.024 + v.co.y*0.28, 0.172 + v.co.z))
    for f in bm.faces:
        if all(v in res_kh['verts'] for v in f.verts): f.material_index = 2

    # Metal bilezikler (halkanin govdeye girdigi yerde)
    r_arc = 0.138
    for sx in (-1, 1):
        res_col = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=14, radius1=0.056, radius2=0.052, depth=0.045)
        for v in res_col['verts']: v.co += Vector((sx * r_arc, 0, 0.41))
        for f in bm.faces:
            if all(v in res_col['verts'] for v in f.verts): f.material_index = 1

    # Kalin celik kilit halkasi (sabit Y normaliyle burkulmasiz temiz U-halka!)
    N_sh = 28; r_tube = 0.038
    pts_sh = []
    for i in range(N_sh + 1):
        u = i / N_sh
        if u < 0.2: pts_sh.append(Vector((-r_arc, 0, 0.38 + (u/0.2)*0.12)))
        elif u <= 0.8:
            ang = math.pi - ((u - 0.2)/0.6) * math.pi
            pts_sh.append(Vector((r_arc*math.cos(ang), 0, 0.50 + r_arc*math.sin(ang))))
        else: pts_sh.append(Vector((r_arc, 0, 0.50 - ((u-0.8)/0.2)*0.12)))
    sh_rings = []
    for i, p in enumerate(pts_sh):
        t = (pts_sh[min(i+1, len(pts_sh)-1)] - pts_sh[max(i-1, 0)]).normalized()
        n1 = Vector((0, 1, 0))
        n2 = t.cross(n1).normalized()
        sh_rings.append([bm.verts.new(p + (n1*math.cos(2*math.pi*k/14) + n2*math.sin(2*math.pi*k/14))*r_tube) for k in range(14)])
    for i in range(len(sh_rings) - 1):
        for k in range(14):
            bm.faces.new((sh_rings[i][k], sh_rings[i][(k+1)%14], sh_rings[i+1][(k+1)%14], sh_rings[i+1][k])).material_index = 3

    return finish_obj("Ev_Asma_Kilit", bm, [m_sari, m_altin, m_koyu, m_metal, m_krem])

# ===== HEPSINI URET, FBX DISA AKTAR, 4 ACI ONIZLE =====
MODELLER = [
    ("01_agac_yuvarlak", "Ev_Agac_Yuvarlak.fbx", kur_agac_yuvarlak, Vector((0, 0, 1.15)), 4.1),
    ("02_agac_cam",      "Ev_Agac_Cam.fbx",      kur_agac_cam,      Vector((0, 0, 1.20)), 4.1),
    ("03_cali_cicekli",  "Ev_Cali_Cicekli.fbx",  kur_cali,          Vector((0, 0, 0.26)), 1.6),
    ("04_tas_patika",    "Ev_Tas_Patika.fbx",    kur_tas_patika,    Vector((0, 0, 0.06)), 2.2),
    ("05_tas_kaya",      "Ev_Tas_Kaya.fbx",      kur_tas_kaya,      Vector((0, 0, 0.18)), 1.5),
    ("06_bulut",         "Ev_Bulut.fbx",         kur_bulut,         Vector((0, 0, 0.08)), 4.4),
    ("07_tepe",          "Ev_Tepe.fbx",          kur_tepe,          Vector((0, 0, 1.00)), 14.0),
    ("08_kilitli_cati",  "Ev_Kilitli_Cati.fbx",  kur_cati,          Vector((0, 0, 0.78)), 7.8),
    ("09_asma_kilit",    "Ev_Asma_Kilit.fbx",    kur_kilit,         Vector((0, 0, 0.34)), 1.48),
]

for tag, fbx, fn, ctr, dst in MODELLER:
    temizle()
    ob = fn()
    export_fbx(ob, fbx)
    render_4aci([ob], os.path.join(PREV_DIR, f"ev_{tag}.png"), ctr, dst)

# Toplu Diorama
temizle()
m_cimen  = make_mat("Diorama_Cimen",  (0.64, 0.80, 0.51))
m_toprak = make_mat("Diorama_Toprak", (0.52, 0.36, 0.25))
bm_ada = bmesh.new()
add_organic_puff(bm_ada, (0, 0, -0.35), 4.9, (1.35, 1.05, 0.14), segs=32, rings=12, bump=0.03, mi=0)
add_organic_puff(bm_ada, (0, 0, -0.86), 4.5, (1.30, 1.00, 0.22), segs=24, rings=10, bump=0.05, mi=1)
finish_obj("Diorama_Ada", bm_ada, [m_cimen, m_toprak])

cati = kur_cati(); cati.location = (0.0, 0.4, 2.0)
bm_k = bmesh.new()
res_k = bmesh.ops.create_cube(bm_k, size=1.0)
for v in res_k['verts']: v.co = Vector((v.co.x*4.0, 0.4 + v.co.y*3.4, 1.0 + v.co.z*2.0))
finish_obj("Ornek_Oda", bm_k, [make_mat("Kece_Duvar", (0.95, 0.80, 0.76))], smooth=False)

kilit = kur_kilit();         kilit.location = (0.0, 0.4, 3.72); kilit.scale = (1.3, 1.3, 1.3)
ag1   = kur_agac_yuvarlak(); ag1.location   = (-3.4, 0.8, 0.0)
ag2   = kur_agac_cam();      ag2.location   = ( 3.4, 1.2, 0.0)
ca1   = kur_cali();          ca1.location   = (-2.6, -1.6, 0.0)
ca2   = kur_cali();          ca2.location   = ( 2.5, -1.5, 0.0); ca2.rotation_euler = (0, 0, 1.8)
pat   = kur_tas_patika();    pat.location   = ( 0.0, -2.3, 0.0)
kay   = kur_tas_kaya();      kay.location   = (-3.8, -0.8, 0.0)
bul   = kur_bulut();         bul.location   = (-2.8,  2.8, 4.5); bul.scale = (0.85, 0.85, 0.85)
bul2  = kur_bulut();         bul2.location  = ( 3.0,  2.4, 4.1); bul2.scale = (0.65, 0.65, 0.65)
tep   = kur_tepe();          tep.location   = ( 0.0,  6.5, -0.4)

render_4aci(list(bpy.data.objects), os.path.join(PREV_DIR, "ev_00_diorama_toplu.png"), Vector((0, 0.4, 1.6)), 12.5)
print("ALL DETAILED META EV NATURE MODELS DONE!")
