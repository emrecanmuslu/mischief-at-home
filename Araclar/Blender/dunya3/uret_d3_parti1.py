# Dunya 3 — Parti 1 (12 etkilesimli esya · esya_modelle.py uyumlu ayri-parca yapi + mobil optimizasyonlu)
# 1 birim = 1 m, taban z = 0, on yuz -Y (Unity -z), her renk/islev parcasi AYRI alt nesne.
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

OUT_DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(OUT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)

def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    for l in list(bpy.data.lights): bpy.data.lights.remove(l)
    for c in list(bpy.data.cameras): bpy.data.cameras.remove(c)

def mat(name, srgb, rough=0.68, metal=0.0, coat=0.0, alpha=1.0):
    def s2l(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92
    lin = (s2l(srgb[0]), s2l(srgb[1]), s2l(srgb[2]), 1.0)
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = lin
        b.inputs["Roughness"].default_value = rough
        b.inputs["Metallic"].default_value = metal
        if coat > 0 and "Coat Weight" in b.inputs: b.inputs["Coat Weight"].default_value = coat
        if alpha < 1.0 and "Alpha" in b.inputs: b.inputs["Alpha"].default_value = alpha
    return m

def parca(ad, bm, m, yumusak=True):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = yumusak
    ob = bpy.data.objects.new(ad, me)
    bpy.context.scene.collection.objects.link(ob)
    if m: ob.data.materials.append(m)
    return ob

def add_box(bm, c, s, rot=(0,0,0), bevel=0.0):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    if bevel <= 0:
        res = bmesh.ops.create_cube(bm, size=1.0)
        for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x*s[0], v.co.y*s[1], v.co.z*s[2]))
        return
    sx, sy, sz = s[0]*0.5, s[1]*0.5, s[2]*0.5
    r = min(bevel, sx*0.42, sy*0.42, sz*0.42)
    def rrect(hx, hy, cr, n=2):
        pts = []
        cx, cy = max(0.0, hx - cr), max(0.0, hy - cr)
        for qx, qy, a0 in [(cx, cy, 0), (-cx, cy, math.pi*0.5), (-cx, -cy, math.pi), (cx, -cy, math.pi*1.5)]:
            for k in range(n + 1):
                a = a0 + (math.pi*0.5) * (k / n)
                pts.append((qx + cr*math.cos(a), qy + cr*math.sin(a)))
        return pts
    cr_in = max(r * 0.35, 1e-4)
    layers = [
        (-sz, rrect(sx - r*0.75, sy - r*0.75, cr_in)),
        (-sz + r*0.65, rrect(sx, sy, r)),
        ( sz - r*0.65, rrect(sx, sy, r)),
        ( sz, rrect(sx - r*0.75, sy - r*0.75, cr_in)),
    ]
    rings = [[bm.verts.new(Vector(c) + R @ Vector((x, y, z))) for x, y in pts] for z, pts in layers]
    m = len(rings[0])
    for i in range(len(rings) - 1):
        for k in range(m):
            kn = (k + 1) % m
            bm.faces.new((rings[i][k], rings[i][kn], rings[i+1][kn], rings[i+1][k]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])

def add_cyl(bm, c, r1, r2, h, segs=14, rot=(0,0,0), cap=True):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_cone(bm, cap_ends=cap, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=h)
    for v in res['verts']: v.co = Vector(c) + R @ v.co

def add_sph(bm, c, r, sc=(1,1,1), segs=12, rings=8, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=r)
    for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x*sc[0], v.co.y*sc[1], v.co.z*sc[2]))

def add_torus(bm, c, R_maj, r_min, su=18, sv=8, rot=(0,0,0)):
    Rm = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    rings = []
    for i in range(su):
        a = 2*math.pi*i/su; cp = Vector((R_maj*math.cos(a), R_maj*math.sin(a), 0)); rd = Vector((math.cos(a), math.sin(a), 0))
        rings.append([bm.verts.new(Vector(c) + Rm @ (cp + rd*(r_min*math.cos(2*math.pi*j/sv)) + Vector((0,0,r_min*math.sin(2*math.pi*j/sv))))) for j in range(sv)])
    for i in range(su):
        inext = (i+1)%su
        for j in range(sv):
            jnext = (j+1)%sv
            bm.faces.new((rings[i][j], rings[inext][j], rings[inext][jnext], rings[i][jnext]))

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

# ---- ic kabuk (2026-12-21, mobil test: "kovanin icinden duvar gorunuyor") ----
# Tek yuzlu acik kabugun (ust/alt acik silindir, abajur, yelken, bez) ici arka yuz kirpildigi icin gorunmez; icinden
# arkadaki duvar gorunur. Cozum malzemeyi cift yuzlu yapmak degil, kabuga gercek kalinlik vermek: ic yuz + agiz kenari.
def kalinlastir(bm, ekle, t, yon=None):
    """ekle(bm) ile eklenen ACIK yuzeye t kalinliginda ic kabuk ve agiz kenari verir (normalin tersine, ice dogru).
    yon: verilirse yuzey normali bu yone cevrilir (kalinlik ters tarafa gider; or. yelken/bez)."""
    onceki = set(bm.faces); ekle(bm)
    yeni = [f for f in bm.faces if f not in onceki]
    bmesh.ops.recalc_face_normals(bm, faces=yeni)
    bm.normal_update()
    if yon is not None and sum(f.normal.dot(Vector(yon)) * f.calc_area() for f in yeni) < 0:
        bmesh.ops.reverse_faces(bm, faces=yeni); bm.normal_update()
    vs = {v for f in yeni for v in f.verts}
    sinir = [e for e in bm.edges if e.is_boundary and e.verts[0] in vs and e.verts[1] in vs]
    ic = {v: bm.verts.new(v.co - v.normal * t) for v in vs}
    for f in yeni: bm.faces.new([ic[v] for v in reversed(f.verts)])
    for e in sinir:
        l = e.link_loops[0]; a, b = l.vert, l.link_loop_next.vert
        bm.faces.new((b, a, ic[a], ic[b]))

def uclari_kapat(bm, ekle):
    """ekle(bm) ile eklenen boru/tupun acik uclarini kapatir (ucundan ici gorunmesin)."""
    onceki = set(bm.faces); ekle(bm)
    vs = {v for f in bm.faces if f not in onceki for v in f.verts}
    sinir = [e for e in bm.edges if e.is_boundary and e.verts[0] in vs and e.verts[1] in vs]
    if sinir: bmesh.ops.holes_fill(bm, edges=sinir, sides=0)

def disa_aktar(ad):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    tris = 0
    for o in objs:
        o.select_set(True)
        o.data.calc_loop_triangles()
        tris += len(o.data.loop_triangles)
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(OUT_DIR, ad + '.fbx'), use_selection=True, object_types={'MESH'},
        use_mesh_modifiers=True, apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE'
    )
    print(f"[FBX] {ad}: {len(objs)} parca ({', '.join(o.name for o in objs)}), {tris} ucgen")
    return tris

def render_4aci(out_png):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 360; scene.render.resolution_y = 360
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
    for im in imgs + [out_img]: bpy.data.images.remove(im)

# ===== 1. D3_LastikTipa (0.08 x 0.06 x 0.08) =====
def m_lastik_tipa():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.018), 0.032, 0.040, 0.036, 18); add_cyl(bm, (0,0,0.038), 0.044, 0.044, 0.008, 18); parca("Govde", bm, mat("Lastik",(0.24,0.26,0.30),0.65))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.048), 0.008, 0.006, 0.014, 10); add_torus(bm, (0,0,0.062), 0.014, 0.0035, 14, 6, (90,0,0))
    # Kisa zincir halkalari
    for i in range(4):
        add_torus(bm, (0.018 + i*0.014, 0, 0.056 - i*0.009), 0.009, 0.0025, 10, 5, (90 if i%2==0 else 0, 0, 0))
    parca("Zincir", bm, mat("Metal",(0.78,0.80,0.84),0.25,0.85))

# ===== 2. D3_SuKovasiDerin (0.36 x 0.46 x 0.36) =====
def m_su_kovasi_derin():
    bm = bmesh.new()
    # Acik agizli kova govdesi: dis yuz + 8 mm ic kabuk (2026-12-21: tek yuzluydu, icinden arkadaki duvar gorunuyordu)
    kalinlastir(bm, lambda b: add_cyl(b, (0,0,0.22), 0.135, 0.175, 0.44, 20, cap=False), 0.008)
    add_cyl(bm, (0,0,0.008), 0.135, 0.135, 0.016, 20)
    add_torus(bm, (0,0,0.44), 0.176, 0.012, 20, 8)
    parca("Govde", bm, mat("Turkuaz",(0.26,0.68,0.74),0.42,coat=0.25))
    bm = bmesh.new()
    for z in (0.14, 0.30): add_torus(bm, (0,0,z), 0.148 + (z-0.14)*0.11, 0.005, 20, 6)
    parca("Serit", bm, mat("Krem",(0.96,0.93,0.86),0.55))
    bm = bmesh.new()
    pts = [Vector((-0.178,0,0.41)), Vector((-0.18,0,0.48)), Vector((-0.11,0,0.54)), Vector((0,0,0.56)), Vector((0.11,0,0.54)), Vector((0.18,0,0.48)), Vector((0.178,0,0.41))]
    add_tube(bm, pts, 0.007, 8)
    parca("Kulp", bm, mat("Metal",(0.76,0.78,0.80),0.25,0.85))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.56), 0.014, 0.014, 0.11, 10, (0,90,0)); parca("Tutamak", bm, mat("Ahsap",(0.72,0.52,0.32),0.75))

# ===== 3. D3_DarBoru (0.22 x 0.72 x 0.22) =====
def m_dar_boru():
    bm = bmesh.new()
    kalinlastir(bm, lambda b: add_cyl(b, (0,0,0.35), 0.078, 0.078, 0.68, 18, cap=False), 0.008) # ic kabuk (2026-12-21)
    add_cyl(bm, (0,0,0.015), 0.105, 0.105, 0.030, 18)
    add_torus(bm, (0,0,0.69), 0.082, 0.012, 18, 6)
    parca("Boru", bm, mat("Terakota",(0.78,0.42,0.28),0.68))
    bm = bmesh.new()
    for z in (0.18, 0.48): add_torus(bm, (0,0,z), 0.083, 0.007, 18, 6)
    add_cyl(bm, (0,-0.085,0.12), 0.018, 0.018, 0.035, 12, (90,0,0))
    parca("Kelepce", bm, mat("Metal",(0.74,0.76,0.78),0.30,0.82))

# ===== 4. D3_Dedektor (0.22 x 0.16 x 0.58) =====
def m_dedektor():
    # Taban arama bobini (on) + egik sap + kontrol kutusu + LED
    bm = bmesh.new(); add_cyl(bm, (0,-0.20,0.014), 0.105, 0.105, 0.022, 20); add_torus(bm, (0,-0.20,0.016), 0.095, 0.012, 20, 6); parca("Baslik", bm, mat("Koyu",(0.22,0.24,0.28),0.50))
    bm = bmesh.new()
    uclari_kapat(bm, lambda b: add_tube(b, [Vector((0,-0.20,0.022)), Vector((0,-0.04,0.095)), Vector((0,0.13,0.160)), Vector((0,0.25,0.205))], 0.012, 10)) # uclar kapali (2026-12-21)
    parca("Sap", bm, mat("Metal",(0.78,0.80,0.82),0.25,0.85))
    bm = bmesh.new()
    add_box(bm, (0,0.12,0.158), (0.095,0.11,0.055), (-22,0,0), bevel=0.012)
    uclari_kapat(bm, lambda b: add_tube(b, [Vector((0,0.17,0.175)), Vector((0,0.27,0.212))], 0.018, 10))
    parca("Govde", bm, mat("Sari",(0.94,0.72,0.20),0.38,coat=0.2))
    bm = bmesh.new(); add_sph(bm, (0,0.11,0.194), 0.018, segs=10, rings=6); parca("Led", bm, mat("Kirm",(0.92,0.22,0.20),0.20,coat=0.8))

# ===== 5. D3_KumTepecigi (0.42 x 0.18 x 0.42) =====
def m_kum_tepecigi():
    bm = bmesh.new()
    # Organik kubbe kum yigini (z=0 duz taban)
    segs, rings = 18, 7
    vrings = []
    for j in range(rings):
        t = j / (rings - 1) # 0=taban, 1=tepe
        r = 0.21 * math.cos(t * math.pi * 0.48)
        z = 0.175 * math.sin(t * math.pi * 0.5)
        ring = []
        for i in range(segs):
            a = 2*math.pi*i/segs
            wob = 1.0 + 0.06*math.sin(3*a + t*2.0) + 0.04*math.cos(5*a)
            ring.append(bm.verts.new(Vector((r*wob*math.cos(a), r*wob*math.sin(a), z))))
        vrings.append(ring)
    for j in range(rings - 1):
        for i in range(segs):
            inext = (i+1)%segs
            bm.faces.new((vrings[j][i], vrings[j][inext], vrings[j+1][inext], vrings[j+1][i]))
    bm.faces.new(list(reversed(vrings[0])))
    bm.faces.new(vrings[-1])
    parca("Kum", bm, mat("Kum",(0.92,0.80,0.54),0.92))
    bm = bmesh.new()
    add_sph(bm, (0.09,-0.10,0.065), 0.024, (1.2,0.9,0.55), 10, 6, (20,0,30))
    add_sph(bm, (-0.11,0.06,0.055), 0.018, (1.0,1.2,0.5), 8, 5, (-15,10,0))
    parca("Kabuk", bm, mat("Mercan",(0.92,0.54,0.48),0.65))

# ===== 6. D3_OyuncakYengec (0.18 x 0.09 x 0.14) =====
def m_oyuncak_yengec():
    bm = bmesh.new(); add_sph(bm, (0,0,0.042), 0.055, (1.25,0.92,0.58), 14, 8); parca("Govde", bm, mat("Kirm",(0.88,0.26,0.22),0.72))
    bm = bmesh.new()
    # Kiskaclar + 2 eklemli yere basan gercekci 6 yengec bacagi
    for sx in (-1,1):
        add_tube(bm, [Vector((sx*0.042,-0.028,0.042)), Vector((sx*0.068,-0.056,0.052)), Vector((sx*0.072,-0.072,0.058))], 0.0085, 8)
        add_sph(bm, (sx*0.075,-0.074,0.058), 0.022, (1.1,0.85,0.72), 10, 6)
        for dy in (-0.014, 0.010, 0.034):
            add_tube(bm, [
                Vector((sx*0.052, dy, 0.036)),
                Vector((sx*0.082, dy, 0.044)),
                Vector((sx*0.095, dy, 0.004)),
            ], 0.0055, 6)
    parca("Kiskac", bm, mat("KirmKoyu",(0.76,0.20,0.18),0.70))
    bm = bmesh.new()
    for sx in (-0.024, 0.024):
        add_cyl(bm, (sx,-0.038,0.074), 0.005, 0.005, 0.022, 8)
        add_sph(bm, (sx,-0.038,0.088), 0.012, segs=8, rings=6)
    parca("Goz", bm, mat("Beyaz",(0.98,0.97,0.94),0.35))
    bm = bmesh.new()
    for sx in (-0.024, 0.024): add_sph(bm, (sx,-0.048,0.088), 0.006, segs=6, rings=5)
    parca("GozBebek", bm, mat("Koyu",(0.12,0.12,0.14),0.25))
    bm = bmesh.new()
    add_cyl(bm, (0,0.058,0.048), 0.005, 0.005, 0.026, 8, (90,0,0))
    for sz in (-0.012, 0.012): add_torus(bm, (0,0.072,0.048+sz), 0.011, 0.003, 10, 5, (0,90,0))
    parca("Kurma", bm, mat("Altin",(0.92,0.72,0.22),0.32,0.8))

# ===== 7. D3_YayliPalyaco (0.20 x 0.34 x 0.20) =====
def m_yayli_palyaco():
    bm = bmesh.new(); add_box(bm, (0,0,0.075), (0.16,0.16,0.15), bevel=0.012); parca("Kutu", bm, mat("Mavi",(0.28,0.56,0.80),0.55))
    bm = bmesh.new()
    # Acilmis kapak + yay spiral
    add_box(bm, (0,0.095,0.195), (0.16,0.014,0.14), (-22,0,0))
    parca("Kapak", bm, mat("Sari",(0.94,0.74,0.24),0.55), yumusak=False)
    bm = bmesh.new()
    pts = [Vector((0.024*math.cos(t*4*math.pi), 0.024*math.sin(t*4*math.pi), 0.15 + t*0.095)) for t in [i/20 for i in range(21)]]
    add_tube(bm, pts, 0.006, 6)
    parca("Yay", bm, mat("Metal",(0.76,0.78,0.82),0.28,0.85))
    bm = bmesh.new(); add_sph(bm, (0,0,0.275), 0.044, segs=12, rings=8); parca("Bas", bm, mat("Krem",(0.98,0.92,0.84),0.82))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.335), 0.038, 0.004, 0.070, 12); add_sph(bm, (0,-0.044,0.272), 0.014, segs=8, rings=6); parca("Sapka", bm, mat("Kirm",(0.88,0.24,0.22),0.72))
    bm = bmesh.new(); add_torus(bm, (0,0,0.238), 0.042, 0.014, 14, 6); parca("Yaka", bm, mat("Yaka",(0.38,0.74,0.52),0.85))

# ===== 8. D3_EskiRadyo (0.34 x 0.24 x 0.16) =====
def m_eski_radyo():
    bm = bmesh.new(); add_box(bm, (0,0,0.115), (0.34,0.15,0.22), bevel=0.024); parca("Govde", bm, mat("Ceviz",(0.58,0.36,0.22),0.68))
    bm = bmesh.new()
    add_box(bm, (-0.055,-0.076,0.115), (0.17,0.012,0.15))
    parca("Izgara", bm, mat("Krem",(0.94,0.88,0.74),0.85), yumusak=False)
    bm = bmesh.new()
    add_box(bm, (0.095,-0.076,0.150), (0.095,0.012,0.055))
    parca("Kadran", bm, mat("Turkuaz",(0.62,0.86,0.84),0.25,coat=0.6), yumusak=False)
    bm = bmesh.new()
    for sx in (0.068, 0.122): add_cyl(bm, (sx,-0.084,0.078), 0.018, 0.016, 0.022, 12, (90,0,0))
    add_cyl(bm, (0.13,0.04,0.295), 0.005, 0.003, 0.15, 8, (0,12,0)); add_sph(bm, (0.145,0.04,0.368), 0.009, segs=8, rings=5)
    parca("Dugme", bm, mat("Altin",(0.90,0.70,0.26),0.30,0.8))

# ===== 9. D3_Telsiz (0.12 x 0.26 x 0.08) =====
def m_telsiz():
    bm = bmesh.new(); add_box(bm, (0,0,0.092), (0.092,0.056,0.175), bevel=0.014); parca("Govde", bm, mat("Turuncu",(0.90,0.46,0.22),0.45))
    bm = bmesh.new(); add_box(bm, (0,-0.029,0.135), (0.062,0.008,0.042)); parca("Ekran", bm, mat("Mint",(0.64,0.88,0.74),0.20,coat=0.5), yumusak=False)
    bm = bmesh.new()
    for z in (0.055, 0.075, 0.095): add_box(bm, (0,-0.029,z), (0.056,0.008,0.009))
    add_cyl(bm, (0.028,0,0.225), 0.007, 0.005, 0.095, 8)
    parca("Anten", bm, mat("Koyu",(0.22,0.24,0.28),0.50))
    bm = bmesh.new(); add_box(bm, (-0.048,0,0.115), (0.012,0.024,0.045)); parca("Tus", bm, mat("Sari",(0.96,0.78,0.24),0.40), yumusak=False)

# ===== 10. D3_FincanKulesi (0.34 x 0.52 x 0.34) =====
def m_fincan_kulesi():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.012), 0.16, 0.17, 0.024, 20); parca("Tepsi", bm, mat("Ahsap",(0.68,0.48,0.30),0.72))
    # 4 ust uste hafif egik fincan + tabak (2 renk grubu)
    b_acik, b_turk, b_tabak = bmesh.new(), bmesh.new(), bmesh.new()
    katlar = [
        (0.0, 0.0, 0.028, 0.0, b_turk),
        (0.012, -0.006, 0.148, 4.0, b_acik),
        (-0.014, 0.008, 0.268, -5.0, b_turk),
        (0.010, 0.004, 0.388, 6.0, b_acik),
    ]
    for cx, cy, z0, tilt, tgt in katlar:
        add_cyl(b_tabak, (cx,cy,z0+0.008), 0.068, 0.088, 0.016, 16, (0,tilt,0))
        add_cyl(tgt, (cx,cy,z0+0.062), 0.044, 0.056, 0.095, 16, (0,tilt,0))
        add_torus(tgt, (cx+0.058,cy,z0+0.064), 0.024, 0.007, 12, 6, (90,tilt,0))
    parca("Tabaklar", b_tabak, mat("Krem",(0.98,0.95,0.90),0.28,coat=0.6))
    parca("FincanTurkuaz", b_turk, mat("Turkuaz",(0.36,0.74,0.78),0.25,coat=0.7))
    parca("FincanMercan", b_acik, mat("Mercan",(0.90,0.52,0.44),0.25,coat=0.7))

# ===== 11. D3_CamFanus (0.36 x 0.34 x 0.36) =====
def m_cam_fanus():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.022), 0.135, 0.125, 0.044, 18); parca("Taban", bm, mat("Ahsap",(0.64,0.44,0.28),0.74))
    bm = bmesh.new(); add_sph(bm, (0,0,0.185), 0.155, (1.0,1.0,0.92), 18, 12); add_torus(bm, (0,0,0.320), 0.082, 0.012, 16, 6); parca("Cam", bm, mat("Cam",(0.74,0.90,0.96),0.08,coat=0.95,alpha=0.45))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.068), 0.105, 0.115, 0.036, 16); parca("Kum", bm, mat("Kum",(0.92,0.82,0.58),0.90))
    bm = bmesh.new(); add_sph(bm, (0.02,-0.02,0.175), 0.034, (1.3,0.75,0.85), 10, 7); add_cyl(bm, (-0.032,-0.02,0.175), 0.026, 0.004, 0.030, 8, (0,90,0)); parca("Balik", bm, mat("Turuncu",(0.96,0.52,0.16),0.35))

# ===== 12. D3_Kumbara (0.28 x 0.24 x 0.22) =====
def m_kumbara():
    bm = bmesh.new()
    add_sph(bm, (0,0,0.125), 0.105, (1.18,0.95,0.92), 16, 10)
    for sx in (-0.055,0.055):
        for sy in (-0.045,0.045): add_cyl(bm, (sx,sy,0.024), 0.018, 0.015, 0.048, 10)
    for sx in (-0.055,0.055): add_sph(bm, (sx,-0.035,0.205), 0.026, (0.8,0.5,1.1), 8, 6, (0,sx*200,0))
    parca("Govde", bm, mat("Pembe",(0.94,0.64,0.68),0.35,coat=0.4))
    bm = bmesh.new()
    add_cyl(bm, (0,-0.105,0.115), 0.032, 0.028, 0.032, 14, (90,0,0))
    parca("Burun", bm, mat("PembeKoyu",(0.86,0.48,0.54),0.40))
    bm = bmesh.new()
    add_box(bm, (0,0.01,0.220), (0.052,0.010,0.008))
    for sx in (-0.038, 0.038): add_sph(bm, (sx,-0.092,0.155), 0.011, segs=8, rings=6)
    parca("Detay", bm, mat("Koyu",(0.20,0.18,0.20),0.35))

PARTI1 = [
    ("01_lastik_tipa","D3_LastikTipa",m_lastik_tipa), ("02_su_kovasi_derin","D3_SuKovasiDerin",m_su_kovasi_derin),
    ("03_dar_boru","D3_DarBoru",m_dar_boru), ("04_dedektor","D3_Dedektor",m_dedektor),
    ("05_kum_tepecigi","D3_KumTepecigi",m_kum_tepecigi), ("06_oyuncak_yengec","D3_OyuncakYengec",m_oyuncak_yengec),
    ("07_yayli_palyaco","D3_YayliPalyaco",m_yayli_palyaco), ("08_eski_radyo","D3_EskiRadyo",m_eski_radyo),
    ("09_telsiz","D3_Telsiz",m_telsiz), ("10_fincan_kulesi","D3_FincanKulesi",m_fincan_kulesi),
    ("11_cam_fanus","D3_CamFanus",m_cam_fanus), ("12_kumbara","D3_Kumbara",m_kumbara),
]
if __name__ == "__main__":
    for tag, ad, fn in PARTI1:
        temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"d3_{tag}.png"))
    print("D3 PARTI 1 (12 MODEL · AYRI PARCA + OPTIMIZE) TAMAM!")
