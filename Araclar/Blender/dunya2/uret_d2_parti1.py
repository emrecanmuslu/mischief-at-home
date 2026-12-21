# Dunya 2 — Parti 1 (12 etkilesimli esya · esya_modelle.py uyumlu ayri-parca yapi + mobil optimizasyonlu)
# - Her renk/islev parcasi AYRI alt nesne (Govde, Sap, Kapak, Kulp, Etiket...) -> Unity'de mevcut boru hattiyla %100 uyumlu.
# - FBX ayarlari esya_modelle.py ile birebir ayni (FBX_SCALE_UNITS, axis_forward='-Z', axis_up='Y', bake_space_transform=True).
# - Mobil optimizasyon: dusuk segment sayilari (hedef < 1500 ucgen / kucuk esya).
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

def mat(name, srgb, rough=0.68, metal=0.0, coat=0.0):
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

# ===== 1. D2_ElPompasi =====
def m_el_pompasi():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.145), 0.030, 0.030, 0.22, 16); parca("Govde", bm, mat("Sari",(0.92,0.68,0.22),0.38))
    bm = bmesh.new(); add_box(bm, (0,0,0.012), (0.15,0.09,0.024)); add_cyl(bm, (0,0,0.028), 0.042, 0.038, 0.022, 14); add_cyl(bm, (0,0,0.258), 0.034, 0.034, 0.018, 14); add_cyl(bm, (0,-0.036,0.085), 0.020, 0.020, 0.016, 14, (90,0,0)); parca("Taban", bm, mat("Koyu",(0.22,0.20,0.22),0.55))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.295), 0.009, 0.009, 0.075, 10); add_cyl(bm, (0.052,-0.072,0.142), 0.009, 0.004, 0.028, 10, (20,15,0)); parca("Metal", bm, mat("Metal",(0.76,0.78,0.80),0.25,0.85))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.330), 0.015, 0.015, 0.145, 12, (0,90,0)); add_sph(bm, (-0.072,0,0.330), 0.016, segs=10, rings=6); add_sph(bm, (0.072,0,0.330), 0.016, segs=10, rings=6); add_cyl(bm, (0,-0.045,0.085), 0.014, 0.014, 0.004, 12, (90,0,0)); parca("Sap", bm, mat("Kirm",(0.84,0.28,0.24),0.42))
    bm = bmesh.new(); add_tube(bm, [Vector((0.030,0,0.040)),Vector((0.072,-0.02,0.045)),Vector((0.088,-0.04,0.11)),Vector((0.068,-0.055,0.175)),Vector((0.055,-0.068,0.155))], 0.007, 8); parca("Hortum", bm, mat("Koyu",(0.22,0.20,0.22),0.55))

# ===== 2. D2_SismeMinder =====
def m_sisme_minder():
    bm1, bm2 = bmesh.new(), bmesh.new()
    for i in range(5):
        x = -0.26 + i*0.13; tgt = bm1 if i%2==0 else bm2
        add_cyl(tgt, (x,0,0.115), 0.082, 0.082, 0.54, 12, (90,0,0))
        add_sph(tgt, (x,-0.27,0.115), 0.082, (1,0.72,1), 10, 6)
        add_sph(tgt, (x, 0.27,0.115), 0.082, (1,0.72,1), 10, 6)
    for b in (bm1, bm2):
        for v in b.verts:
            if v.co.z < 0: v.co.z = 0
    parca("Govde", bm1, mat("Turk",(0.37,0.62,0.58),0.52))
    parca("Serit", bm2, mat("Acik",(0.50,0.74,0.69),0.52))
    bm3 = bmesh.new(); add_box(bm3, (0,0,0.115), (0.71,0.68,0.024)); add_cyl(bm3, (0.355,-0.18,0.12), 0.018, 0.015, 0.032, 10, (0,90,0)); parca("Sibop", bm3, mat("Krem",(0.96,0.92,0.84),0.75))

# ===== 3. D2_SismeHavuz =====
def m_sisme_havuz():
    bm = bmesh.new(); add_torus(bm, (0,0,0.060), 0.47, 0.056, 24, 10); add_torus(bm, (0,0,0.250), 0.47, 0.056, 24, 10); parca("Govde", bm, mat("Mavi",(0.32,0.66,0.86),0.36,coat=0.4))
    bm = bmesh.new(); add_torus(bm, (0,0,0.155), 0.47, 0.056, 24, 10); add_cyl(bm, (0.52,-0.08,0.255), 0.016, 0.014, 0.03, 10, (0,90,0)); parca("Serit", bm, mat("Bey",(0.96,0.97,0.98),0.36))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.015), 0.48, 0.48, 0.03, 24); parca("Taban", bm, mat("Su",(0.55,0.82,0.94),0.25))

# ===== 4. D2_ParfumSisesi =====
def m_parfum():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.062), 0.048, 0.054, 0.115, 8); parca("Govde", bm, mat("Cam",(0.95,0.56,0.66),0.14,coat=0.9), yumusak=False)
    bm = bmesh.new(); add_cyl(bm, (0,0,0.004), 0.044, 0.048, 0.008, 8); add_cyl(bm, (0,0,0.132), 0.020, 0.018, 0.028, 14); add_cyl(bm, (0,0,0.162), 0.014, 0.014, 0.036, 14); add_cyl(bm, (-0.018,-0.012,0.170), 0.005, 0.004, 0.024, 8, (0,90,-30)); add_tube(bm, [Vector((0.014,0,0.165)),Vector((0.042,0,0.158)),Vector((0.058,0,0.138))], 0.004, 6); parca("Baslik", bm, mat("Altin",(0.90,0.72,0.28),0.22,0.9))
    bm = bmesh.new(); add_sph(bm, (0.068,0,0.116), 0.026, (0.95,0.95,1.18), 12, 8); parca("Pompa", bm, mat("Mor",(0.56,0.34,0.64),0.78))
    bm = bmesh.new(); add_box(bm, (0,-0.051,0.065), (0.048,0.006,0.042)); parca("Etiket", bm, mat("Krem",(0.98,0.95,0.89),0.82), yumusak=False)

# ===== 5. D2_UykuMaskesi =====
def m_uyku_maskesi():
    bm = bmesh.new(); add_sph(bm, (-0.048,0,0.018), 0.054, (1.05,0.95,0.34), 14, 8); add_sph(bm, (0.048,0,0.018), 0.054, (1.05,0.95,0.34), 14, 8); add_sph(bm, (0,0.008,0.018), 0.036, (1.1,0.75,0.32), 10, 6); parca("Govde", bm, mat("Mor",(0.54,0.44,0.72),0.90))
    bm = bmesh.new()
    for sx in (-1,1): add_tube(bm, [Vector((sx*(0.026+k*0.014), -0.006-math.sin(k/3*math.pi)*0.014, 0.037)) for k in range(4)], 0.0035, 6)
    parca("Kirpik", bm, mat("Koyu",(0.26,0.18,0.14),0.88))
    bm = bmesh.new(); add_tube(bm, [Vector((-0.098,0,0.018)),Vector((-0.088,0.075,0.016)),Vector((0,0.115,0.016)),Vector((0.088,0.075,0.016)),Vector((0.098,0,0.018))], 0.0055, 6); parca("Lastik", bm, mat("Krem",(0.98,0.95,0.89),0.90))

# ===== 6. D2_Firilak =====
def m_firilak():
    bm = bmesh.new(); add_cyl(bm, (0,0.012,0.11), 0.007, 0.006, 0.22, 10); parca("Sap", bm, mat("Ahsap",(0.72,0.54,0.36),0.82))
    hub = Vector((0,-0.006,0.215))
    renkler = [("Kanat1",(0.86,0.32,0.26)),("Kanat2",(0.94,0.72,0.20)),("Kanat3",(0.32,0.66,0.60)),("Kanat4",(0.54,0.44,0.72))]
    for k, (ad, col) in enumerate(renkler):
        bm = bmesh.new(); Rz = Matrix.Rotation(k*(math.pi/2)+0.35, 3, 'Y'); off = Vector((0,0.004,0))
        vs = [bm.verts.new(hub + Rz @ Vector(p)) for p in [(0,0,0),(0.068,-0.004,0.018),(0.056,-0.016,0.062),(0.014,-0.002,0.048)]]
        us = [bm.verts.new(v.co + off) for v in vs]
        bm.faces.new(vs); bm.faces.new(us[::-1])
        for i in range(4): j=(i+1)%4; bm.faces.new((vs[i],us[i],us[j],vs[j]))
        parca(ad, bm, mat(ad, col, 0.45), yumusak=False)
    bm = bmesh.new(); add_sph(bm, hub+Vector((0,-0.008,0)), 0.015, (1,0.65,1), 10, 6); parca("Dugme", bm, mat("Krem",(0.98,0.95,0.89),0.45))

# ===== 7. D2_TatilValizi =====
def m_tatil_valizi():
    bm = bmesh.new(); add_box(bm, (0,0,0.185), (0.56,0.24,0.34), bevel=0.026); parca("Govde", bm, mat("Valiz",(0.84,0.42,0.34),0.65))
    bm = bmesh.new()
    for sx in (-0.16,0.16): add_box(bm, (sx,0,0.185), (0.036,0.252,0.352))
    add_tube(bm, [Vector((-0.07,0,0.355)),Vector((-0.06,0,0.405)),Vector((0,0,0.415)),Vector((0.06,0,0.405)),Vector((0.07,0,0.355))], 0.013, 8)
    for sx in (-0.20,0.20):
        for sy in (-0.08,0.08): add_cyl(bm, (sx,sy,0.008), 0.014, 0.016, 0.016, 8)
    parca("Kemer", bm, mat("Deri",(0.46,0.28,0.18),0.72))
    bm = bmesh.new()
    for sx in (-0.16,0.16): add_box(bm, (sx,-0.130,0.22), (0.044,0.012,0.040))
    add_box(bm, (0,0,0.185), (0.568,0.014,0.348)); parca("Fermuar", bm, mat("Altin",(0.90,0.72,0.26),0.28,0.8), yumusak=False)
    bm = bmesh.new(); add_box(bm, (-0.03,-0.123,0.24), (0.09,0.006,0.06), (0,12,0)); parca("Etiket1", bm, mat("St1",(0.32,0.66,0.60),0.6), yumusak=False)
    bm = bmesh.new(); add_cyl(bm, (0.05,-0.123,0.14), 0.040, 0.040, 0.006, 12, (90,0,0)); parca("Etiket2", bm, mat("St2",(0.95,0.76,0.24),0.6))

# ===== 8. D2_GunesGozlugu =====
def m_gunes_gozlugu():
    bm = bmesh.new()
    for sx in (-1,1):
        add_torus(bm, (sx*0.046,-0.065,0.034), 0.030, 0.0065, 16, 8, (90,0,0))
        add_tube(bm, [Vector((sx*0.078,-0.062,0.040)),Vector((sx*0.076,0.035,0.038)),Vector((sx*0.072,0.068,0.015))], 0.0055, 6)
    parca("Cerceve", bm, mat("Cer",(0.86,0.36,0.28),0.32,coat=0.5))
    bm = bmesh.new()
    for sx in (-1,1): add_cyl(bm, (sx*0.046,-0.065,0.034), 0.027, 0.027, 0.005, 16, (90,0,0))
    parca("Cam", bm, mat("Cam",(0.10,0.14,0.18),0.08,coat=0.95))
    bm = bmesh.new(); add_tube(bm, [Vector((-0.016,-0.065,0.038)),Vector((0,-0.068,0.044)),Vector((0.016,-0.065,0.038))], 0.0045, 6); parca("Kopru", bm, mat("Altin",(0.90,0.72,0.26),0.25,0.85))

# ===== 9. D2_RuzgarCani =====
def m_ruzgar_cani():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.40), 0.095, 0.095, 0.020, 16); add_sph(bm, (0,0,0.22), 0.022, segs=10, rings=6); add_cyl(bm, (0,0,0.055), 0.036, 0.036, 0.010, 14, (90,0,0)); parca("Govde", bm, mat("Ahsap",(0.68,0.48,0.30),0.80))
    bm1, bm2, bmip = bmesh.new(), bmesh.new(), bmesh.new()
    add_torus(bm1, (0,0,0.44), 0.025, 0.005, 14, 6, (90,0,0))
    for k, ln in enumerate([0.22,0.19,0.16,0.20,0.17]):
        a = k*(2*math.pi/5); x, y = 0.068*math.cos(a), 0.068*math.sin(a)
        add_cyl(bm1 if k%2==0 else bm2, (x,y,0.35-ln/2), 0.011, 0.011, ln, 10)
        add_cyl(bmip, (x,y,0.37), 0.002, 0.002, 0.04, 5)
    add_cyl(bmip, (0,0,0.23), 0.0025, 0.0025, 0.34, 5)
    parca("Can1", bm1, mat("Alt",(0.92,0.76,0.34),0.22,0.9)); parca("Can2", bm2, mat("Turk",(0.37,0.64,0.60),0.30,0.5)); parca("Ip", bmip, mat("Krem",(0.94,0.90,0.82),0.90))

# ===== 10. D2_MandalKutu =====
def m_mandal_kutu():
    bm = bmesh.new(); add_box(bm, (0,0,0.008), (0.15,0.15,0.016))
    for sx in (-0.070,0.070): add_box(bm, (sx,0,0.042), (0.014,0.15,0.068))
    for sy in (-0.070,0.070): add_box(bm, (0,sy,0.042), (0.15,0.014,0.068))
    parca("Kutu", bm, mat("Sepet",(0.82,0.68,0.48),0.88), yumusak=False)
    gruplar = [("Mandal1",(0.86,0.32,0.26),[((-0.035,-0.02,0.065),(18,25,10)),((-0.070,-0.02,0.088),(0,0,0))]),
               ("Mandal2",(0.94,0.72,0.20),[((0.025,-0.03,0.070),(-15,-20,45))]),
               ("Mandal3",(0.32,0.66,0.60),[((-0.010,0.03,0.068),(22,-12,-30)),((0.070,0.02,0.088),(0,0,180))]),
               ("Mandal4",(0.54,0.44,0.72),[((0.040,0.02,0.062),(-25,15,70))])]
    for ad, col, lst in gruplar:
        bm = bmesh.new()
        for pos, rot in lst: add_box(bm, pos, (0.016,0.012,0.072), rot)
        parca(ad, bm, mat(ad, col, 0.45), yumusak=False)

# ===== 11. D2_MaketGemi =====
def m_maket_gemi():
    bm = bmesh.new(); add_box(bm, (0,0,0.008), (0.20,0.09,0.016))
    for sx in (-0.065,0.065): add_box(bm, (sx,0,0.028), (0.016,0.055,0.034))
    add_sph(bm, (0,0,0.085), 0.19, (1,0.36,0.30), 16, 8)
    for v in bm.verts:
        if v.co.z > 0.095: v.co.z = 0.095
    add_cyl(bm, (-0.01,0,0.225), 0.007, 0.004, 0.27, 8); add_cyl(bm, (0.04,0,0.135), 0.005, 0.004, 0.13, 8, (0,90,0))
    parca("Govde", bm, mat("Ahsap",(0.54,0.34,0.22),0.72))
    bm = bmesh.new(); add_box(bm, (-0.01,0,0.096), (0.31,0.10,0.012)); parca("Guverte", bm, mat("Mavi",(0.20,0.42,0.62),0.65), yumusak=False)
    def sail(bm, p0, p1, p2, by):
        # 5 mm kalin kapali kabuk (2026-12-21; eskiden iki ayri yaprakti, normaller ayni yone donup bir yandan gorunmuyordu)
        def yaprak(b):
            vm = (p0+p1+p2)/3 + Vector((0,by,0))
            v = [b.verts.new(p) for p in (p0,p1,p2,vm)]
            for a,c in [(0,1),(1,2),(2,0)]: b.faces.new((v[a],v[c],v[3]))
        kalinlastir(bm, yaprak, 0.005, yon=(0,-1,0))
    bm = bmesh.new(); sail(bm, Vector((0,0,0.135)),Vector((0.14,0,0.135)),Vector((0,0,0.335)),-0.028); sail(bm, Vector((-0.02,0,0.130)),Vector((-0.155,0,0.115)),Vector((-0.02,0,0.315)),-0.022); parca("Yelken", bm, mat("Krem",(0.98,0.95,0.89),0.88))
    bm = bmesh.new(); sail(bm, Vector((-0.01,0,0.340)),Vector((-0.01,0,0.362)),Vector((0.055,0,0.351)),-0.004); parca("Bayrak", bm, mat("Kirm",(0.84,0.26,0.22),0.72))

# ===== 12. D2_KusYemligi =====
def m_kus_yemligi():
    bm = bmesh.new(); add_box(bm, (0,0.01,0.115), (0.16,0.15,0.175)); add_cyl(bm, (0,0.01,0.285), 0.014, 0.014, 0.22, 10, (90,0,0)); parca("Govde", bm, mat("Duv",(0.95,0.89,0.76),0.88), yumusak=False)
    bm = bmesh.new()
    for sx in (-1,1): add_box(bm, (sx*0.068,0.01,0.235), (0.155,0.22,0.022), (0,sx*38,0))
    parca("Cati", bm, mat("Cati",(0.78,0.37,0.28),0.86), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0,0,0.014), (0.23,0.23,0.028)); add_box(bm, (0,-0.095,0.032), (0.21,0.018,0.022)); add_cyl(bm, (0,-0.090,0.088), 0.007, 0.007, 0.055, 8, (90,0,0)); add_torus(bm, (0,0.01,0.312), 0.020, 0.005, 12, 6, (90,0,0)); parca("Taban", bm, mat("Ahsap",(0.56,0.38,0.26),0.84))
    bm = bmesh.new(); add_cyl(bm, (0,-0.066,0.135), 0.030, 0.030, 0.012, 12, (90,0,0)); parca("Delik", bm, mat("Koyu",(0.22,0.15,0.11),0.95))
    bm = bmesh.new(); add_sph(bm, (0,-0.072,0.028), 0.042, (1.8,0.6,0.35), 10, 6); parca("Yem", bm, mat("Yem",(0.88,0.68,0.26),0.90))

PARTI1 = [
    ("01_el_pompasi","D2_ElPompasi",m_el_pompasi), ("02_sisme_minder","D2_SismeMinder",m_sisme_minder),
    ("03_sisme_havuz","D2_SismeHavuz",m_sisme_havuz), ("04_parfum_sisesi","D2_ParfumSisesi",m_parfum),
    ("05_uyku_maskesi","D2_UykuMaskesi",m_uyku_maskesi), ("06_firilak","D2_Firilak",m_firilak),
    ("07_tatil_valizi","D2_TatilValizi",m_tatil_valizi), ("08_gunes_gozlugu","D2_GunesGozlugu",m_gunes_gozlugu),
    ("09_ruzgar_cani","D2_RuzgarCani",m_ruzgar_cani), ("10_mandal_kutu","D2_MandalKutu",m_mandal_kutu),
    ("11_maket_gemi","D2_MaketGemi",m_maket_gemi), ("12_kus_yemligi","D2_KusYemligi",m_kus_yemligi),
]
if __name__ == "__main__":
    for tag, ad, fn in PARTI1:
        temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"d2_{tag}.png"))
    print("PARTI 1 (AYRI PARCA + OPTIMIZE) TAMAM!")
