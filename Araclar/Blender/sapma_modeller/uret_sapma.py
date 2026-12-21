# Sapma modelleri — kucuk etkilesimli esyalar (dunya2 / dunya3 ile ayni yapi)
# Kullanim:
#   blender -b --python uret_sapma.py                 -> hepsi
#   blender -b --python uret_sapma.py -- D3_Gramofon  -> tek model (birden cok ad da olur)
# - Her renk/islev parcasi AYRI alt nesne; renk malzemenin temel renginde (Unity kurucusu buradan okur).
# - FBX ayarlari dunya23_ek_dekor ile ayni (axis_forward='-Z', axis_up='Y', bake_space_transform=True, FACE smooth).
# - Olcu metre; en alt z=0, x/y sinir kutusu ortada; on yuz -Y.
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

D2_DIR = r"C:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\dunya2"
if D2_DIR not in sys.path:
    sys.path.insert(0, D2_DIR)
import uret_d2_parti1 as u
from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci

OUT_DIR = r"C:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\sapma_modeller"
PREV_DIR = os.path.join(OUT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
u.PREV_DIR = PREV_DIR

# ---------------------------------------------------------------- yardimcilar
def R3(rot):
    return (Matrix.Rotation(math.radians(rot[2]), 3, 'Z') @ Matrix.Rotation(math.radians(rot[1]), 3, 'Y')
            @ Matrix.Rotation(math.radians(rot[0]), 3, 'X'))

def yon_rot(d):
    """+Z eksenini d yonune ceviren euler (derece, R3 ile uyumlu)."""
    e = Vector(d).normalized().to_track_quat('Z', 'Y').to_euler('XYZ')
    return (math.degrees(e.x), math.degrees(e.y), math.degrees(e.z))

def mat_cam(name, srgb, alpha=0.3):
    m = mat(name, srgb, 0.06)
    b = m.node_tree.nodes.get("Principled BSDF")
    if b and "Alpha" in b.inputs: b.inputs["Alpha"].default_value = alpha
    for at, val in (("surface_render_method", 'BLENDED'), ("blend_method", 'BLEND')):
        try: setattr(m, at, val)
        except Exception: pass
    return m

def add_lathe(bm, c, prof, segs=16, rot=(0,0,0), rmod=None):
    """Kapali donel profil (r, z); r==0 noktasi kutup olur."""
    R = R3(rot); C = Vector(c); rings = []
    for (r, z) in prof:
        if r <= 1e-7:
            rings.append([bm.verts.new(C + R @ Vector((0, 0, z)))])
        else:
            ring = []
            for k in range(segs):
                a = 2*math.pi*k/segs; rr = r*(rmod(a, z) if rmod else 1.0)
                ring.append(bm.verts.new(C + R @ Vector((rr*math.cos(a), rr*math.sin(a), z))))
            rings.append(ring)
    for i in range(len(rings)-1):
        A, B = rings[i], rings[i+1]
        if len(A) == 1 and len(B) == 1: continue
        if len(A) == 1:
            for k in range(segs): bm.faces.new((A[0], B[k], B[(k+1) % segs]))
        elif len(B) == 1:
            for k in range(segs): bm.faces.new((A[(k+1) % segs], A[k], B[0]))
        else:
            for k in range(segs): bm.faces.new((A[k], A[(k+1) % segs], B[(k+1) % segs], B[k]))

def cerceveler(pts):
    out = []; n1 = None; tprev = None
    for i, p in enumerate(pts):
        t = (pts[min(i+1, len(pts)-1)] - pts[max(i-1, 0)]).normalized()
        if n1 is None:
            up = Vector((0, 0, 1)) if abs(t.z) < 0.9 else Vector((1, 0, 0))
            n1 = t.cross(up).normalized()
        else:
            ax = tprev.cross(t)
            if ax.length > 1e-6: n1 = (Matrix.Rotation(tprev.angle(t), 3, ax.normalized()) @ n1)
        n1 = (n1 - t*n1.dot(t)).normalized(); n2 = t.cross(n1).normalized()
        out.append((t, n1, n2)); tprev = t
    return out

def add_horn(bm, pts, radii, wall, segs=24, rmod=None):
    """Cift cidarli acik boru (borazan): dis + ic yuzey, uclari dudakla kapali."""
    fr = cerceveler(pts); dis, ic = [], []
    for i, p in enumerate(pts):
        t, n1, n2 = fr[i]; r = radii[i]
        d1, d2 = [], []
        for k in range(segs):
            a = 2*math.pi*k/segs; m = rmod(a, i) if rmod else 1.0
            v = n1*math.cos(a) + n2*math.sin(a)
            d1.append(bm.verts.new(p + v*r*m)); d2.append(bm.verts.new(p + v*max(r*m - wall, r*0.3)))
        dis.append(d1); ic.append(d2)
    for i in range(len(pts)-1):
        for k in range(segs):
            kn = (k+1) % segs
            bm.faces.new((dis[i][k], dis[i][kn], dis[i+1][kn], dis[i+1][k]))
            bm.faces.new((ic[i][kn], ic[i][k], ic[i+1][k], ic[i+1][kn]))
    for j in (0, len(pts)-1):
        for k in range(segs):
            kn = (k+1) % segs
            bm.faces.new((dis[j][k], ic[j][k], ic[j][kn], dis[j][kn]))

def add_loft(bm, pts, A, B, p=2.0, segs=16, side=Vector((0, 1, 0)), caps=True):
    """Yol boyunca superelips kesitli govde. A: yan (side) yari genislik, B: dik yari kalinlik."""
    rings = []
    for i, c in enumerate(pts):
        t = (pts[min(i+1, len(pts)-1)] - pts[max(i-1, 0)]).normalized()
        n1 = (side - t*side.dot(t)).normalized(); n2 = t.cross(n1).normalized()
        ring = []
        for k in range(segs):
            a = 2*math.pi*k/segs; ca, sa = math.cos(a), math.sin(a)
            x = math.copysign(abs(ca)**(2.0/p), ca); z = math.copysign(abs(sa)**(2.0/p), sa)
            ring.append(bm.verts.new(c + n1*x*A[i] + n2*z*B[i]))
        rings.append(ring)
    for i in range(len(rings)-1):
        for k in range(segs):
            kn = (k+1) % segs
            bm.faces.new((rings[i][k], rings[i][kn], rings[i+1][kn], rings[i+1][k]))
    if caps:
        for j in (0, len(rings)-1):
            cv = bm.verts.new(pts[j])
            for k in range(segs): bm.faces.new((rings[j][k], rings[j][(k+1) % segs], cv))
    return rings

def add_supel(bm, c, h, p=3.0, segs=20, rings=12, rot=(0,0,0)):
    """Superelipsoid (yuvarlatilmis kutu/yastik)."""
    R = R3(rot)
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0)
    for v in res['verts']:
        d = v.co.normalized()
        s = (abs(d.x/h[0])**p + abs(d.y/h[1])**p + abs(d.z/h[2])**p)**(1.0/p)
        v.co = Vector(c) + R @ (d/s)

def add_prism(bm, pts2, z0, z1, c=(0,0,0), rot=(0,0,0), ust_olcek=1.0):
    """2B cokgen (merkeze gore yildiz bicimli olabilir) -> kalinlikli prizma; ust yuz olceklenebilir (pah)."""
    R = R3(rot); C = Vector(c); n = len(pts2)
    cx = sum(q[0] for q in pts2)/n; cy = sum(q[1] for q in pts2)/n
    alt = [bm.verts.new(C + R @ Vector((x, y, z0))) for x, y in pts2]
    ust = [bm.verts.new(C + R @ Vector((cx+(x-cx)*ust_olcek, cy+(y-cy)*ust_olcek, z1))) for x, y in pts2]
    ca = bm.verts.new(C + R @ Vector((cx, cy, z0))); cu = bm.verts.new(C + R @ Vector((cx, cy, z1)))
    for k in range(n):
        kn = (k+1) % n
        bm.faces.new((alt[k], alt[kn], ust[kn], ust[k]))
        bm.faces.new((alt[kn], alt[k], ca)); bm.faces.new((ust[k], ust[kn], cu))

def yildiz2(ro, ri, n=5, a0=90.0):
    return [((ro if k % 2 == 0 else ri)*math.cos(math.radians(a0 + k*180.0/n)),
             (ro if k % 2 == 0 else ri)*math.sin(math.radians(a0 + k*180.0/n))) for k in range(2*n)]

def rrect2(hx, hy, cr, n=3):
    pts = []; cx, cy = max(0.0, hx-cr), max(0.0, hy-cr)
    for qx, qy, a0 in [(cx, cy, 0), (-cx, cy, math.pi*0.5), (-cx, -cy, math.pi), (cx, -cy, math.pi*1.5)]:
        for k in range(n+1):
            a = a0 + (math.pi*0.5)*(k/n); pts.append((qx + cr*math.cos(a), qy + cr*math.sin(a)))
    return pts

def add_kubbe_on(bm, c, hx, hz, cr, bulge, nr=4, n=3, derin=0.004):
    """xz duzleminde yuvarlak koseli, -Y yonune bombeli yuzey (ekran/cam); arkasi kapali."""
    C = Vector(c); pts = rrect2(hx, hz, cr, n); rings = []
    for i in range(nr):
        s = 1.0 - i/nr; d = bulge*(1.0 - s*s)
        rings.append([bm.verts.new(C + Vector((x*s, -d, z*s))) for x, z in pts])
    m = len(pts); cv = bm.verts.new(C + Vector((0, -bulge, 0)))
    for i in range(nr-1):
        for k in range(m): bm.faces.new((rings[i][k], rings[i][(k+1) % m], rings[i+1][(k+1) % m], rings[i+1][k]))
    for k in range(m): bm.faces.new((rings[-1][k], rings[-1][(k+1) % m], cv))
    arka = [bm.verts.new(C + Vector((x, derin, z))) for x, z in pts]
    for k in range(m): bm.faces.new((arka[k], arka[(k+1) % m], rings[0][(k+1) % m], rings[0][k]))
    ca = bm.verts.new(C + Vector((0, derin, 0)))
    for k in range(m): bm.faces.new((arka[(k+1) % m], arka[k], ca))

# ---------------------------------------------------------------- ucgen butcesi (mobil: model basina < 2500)
# GIZLI_SIL: bu modellerde, baska bir KAPALI adanin (ayni ya da baska parca) TAMAMEN icinde kalan yuzler silinir.
#   Bu yuzler hicbir acidan gorunmez; gorunus ve olcu degismez, yalniz ucgen azalir.
# SEG: model basina segment/halka sayilari (eski degerler yorumda). Silueti belirleyen yuvarlaklar korunur,
#   kucuk/gomulu parcalar dusurulur.
GIZLI_SIL = {"D3_Gramofon", "D3_AileAlbumu", "D3_DenizYildizi", "D2_Yumurta", "D3_OyuncakDinozor"}
GIZLI_EPS = 2e-4
SEG = {
    # D3_Gramofon
    "gr_ayak": (8, 5),      # 12,7  ayaklar (yarisi pervaz altinda)
    "gr_tabla": 20,         # 28    plagin altinda kalan tabla
    "gr_plak": 20,          # 24
    "gr_etiket": 16,        # 20
    "gr_mil": 6,            # 8
    "gr_kol_taban": 12,     # 16
    "gr_kol_boru": 8,       # 10
    "gr_kafa": 12,          # 18
    "gr_boru_N": 9,         # 13 halka; halkalar agiza dogru sikilasir (borazan agzi ayni yumuslukta)
    "gr_boru": 24,          # 24 (8 dilim deseni icin 8'in kati kalmali)
    "gr_kurma": 8,          # 10
    "gr_kurma_top": (8, 6), # 10,6
    "gr_cita_kose": 1,      # 2   cita ve kurma kolu kutularinda pah dilimi (4 mm pah, fark gorunmez)
    # D3_OyuncakDinozor
    "od_govde": (12, 9),    # 14,9  alt govde / bas
    "od_gogus": (12, 7),    # 14,9  gogus / burun (cogu govdeye gomulu)
    "od_but": (12, 7),      # 12,7  (yan genisligi belirler, ayni kaldi)
    "od_ayak": (8, 6),      # 10,6
    "od_kol": (8, 6),       # 10,6
    "od_kuyruk": 14,        # 14  (silueti/olcuyu belirler, ayni kaldi)
    "od_karin": (10, 9),    # 14,9
    "od_diken": 6,          # 8
    "od_diken_uc": (6, 2),  # 6,4   2 mm'lik diken ucu
    "od_goz": (8, 6),       # 10,6
    "od_burun": (6, 3),     # 6,4   burun delikleri
    "od_sapka_kenar": 20,   # 24
    "od_sapka": 12,         # 18
    "od_ponpon": (8, 6),    # 10,6
}
_ERTELE = None

def parca(ad, bm, m, yumusak=True):
    """uret_d2_parti1.parca ile ayni; GIZLI_SIL modelinde parcalar toplanir, ayiklamadan sonra olusturulur."""
    if _ERTELE is not None:
        _ERTELE.append((ad, bm, m, yumusak)); return None
    return u.parca(ad, bm, m, yumusak)

def gizli_yuzleri_sil(bms, eps=GIZLI_EPS):
    """bms icindeki her adanin, baska bir kapali adanin tamamen icinde kalan yuzlerini siler."""
    from mathutils.bvhtree import BVHTree
    adalar = []
    for bm in bms:
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.verts.index_update()
        gor = set()
        for f0 in bm.faces:
            if f0 in gor: continue
            isl = {f0}; gor.add(f0); st = [f0]
            while st:
                f = st.pop()
                for e in f.edges:
                    for g in e.link_faces:
                        if g not in gor: gor.add(g); isl.add(g); st.append(g)
            kapali = all(len(e.link_faces) == 2 for f in isl for e in f.edges)
            bvh = None
            if kapali:
                vs = list({v for f in isl for v in f.verts}); ix = {v: i for i, v in enumerate(vs)}
                bvh = BVHTree.FromPolygons([v.co.copy() for v in vs], [[ix[v] for v in f.verts] for f in isl])
            adalar.append((bm, isl, bvh))
    yon = Vector((0.3127, 0.5371, 0.7834)).normalized()
    def icinde(p, bvh):
        loc, n, _, d = bvh.find_nearest(p)
        if loc is None or d < eps or (p - loc).dot(n) >= 0: return False
        say = 0; o = p.copy()
        for _ in range(64):
            h = bvh.ray_cast(o, yon)
            if h[0] is None: break
            say += 1; o = h[0] + yon*1e-6
        return say % 2 == 1
    sil = {id(bm): [] for bm in bms}
    for ai, (bm, isl, _) in enumerate(adalar):
        vs = {v for f in isl for v in f.verts}
        for bi, (_, _, bvh) in enumerate(adalar):
            if bi == ai or bvh is None: continue
            ic = {v for v in vs if icinde(v.co, bvh)}
            if not ic: continue
            for f in isl:
                if all(v in ic for v in f.verts): sil[id(bm)].append(f)
    for bm in bms:
        fs = list(set(sil[id(bm)]))
        if fs: bmesh.ops.delete(bm, geom=fs, context='FACES')

def butceli(ad, fn):
    def calis():
        global _ERTELE
        if ad not in GIZLI_SIL: return fn()
        _ERTELE = []
        try: fn()
        finally: liste, _ERTELE = _ERTELE, None
        gizli_yuzleri_sil([b for _, b, _, _ in liste])
        for a, b, m, y in liste: u.parca(a, b, m, y)
    return calis

def add_box_pah(bm, c, s, rot=(0,0,0), bevel=0.0, n=2):
    """uret_d2_parti1.add_box ile ayni bicim; kose yuvarlaginin dilim sayisi n ayarlanabilir."""
    R = R3(rot); sx, sy, sz = s[0]*0.5, s[1]*0.5, s[2]*0.5
    r = min(bevel, sx*0.42, sy*0.42, sz*0.42); cr_in = max(r*0.35, 1e-4)
    layers = [(-sz, rrect2(sx - r*0.75, sy - r*0.75, cr_in, n)), (-sz + r*0.65, rrect2(sx, sy, r, n)),
              (sz - r*0.65, rrect2(sx, sy, r, n)), (sz, rrect2(sx - r*0.75, sy - r*0.75, cr_in, n))]
    rings = [[bm.verts.new(Vector(c) + R @ Vector((x, y, z))) for x, y in pts] for z, pts in layers]
    m = len(rings[0])
    for i in range(len(rings) - 1):
        for k in range(m):
            kn = (k + 1) % m
            bm.faces.new((rings[i][k], rings[i][kn], rings[i+1][kn], rings[i+1][k]))
    bm.faces.new(list(reversed(rings[0]))); bm.faces.new(rings[-1])

def bez(P, t):
    a, b, c, d = [Vector(q) for q in P]; s = 1-t
    return a*s*s*s + b*3*s*s*t + c*3*s*t*t + d*t*t*t

# ---------------------------------------------------------------- 1. D3_Gramofon
def m_gramofon():
    ahsap = mat("Gr_Ceviz", (0.42, 0.26, 0.15), 0.55, coat=0.3)
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.098), (0.29, 0.29, 0.14), bevel=0.010)            # kutu
    add_box(bm, (0, 0, 0.030), (0.315, 0.315, 0.024), bevel=0.008)          # alt pervaz
    add_box(bm, (0, 0, 0.171), (0.305, 0.305, 0.014), bevel=0.005)          # ust pervaz
    for sx in (-1, 1):
        for sy in (-1, 1): add_sph(bm, (sx*0.125, sy*0.125, 0.0135), 0.019, (1, 1, 0.72), *SEG["gr_ayak"])
    kn = SEG["gr_cita_kose"]
    add_box_pah(bm, (0, -0.146, 0.098), (0.21, 0.010, 0.085), bevel=0.004, n=kn)      # on panel cita
    add_box_pah(bm, (0, 0.146, 0.098), (0.21, 0.010, 0.085), bevel=0.004, n=kn)
    for sx in (-1, 1): add_box_pah(bm, (sx*0.146, 0, 0.098), (0.010, 0.21, 0.085), bevel=0.004, n=kn)
    parca("Govde", bm, ahsap)
    bm = bmesh.new()
    add_lathe(bm, (-0.015, -0.010, 0), [(0, 0.178), (0.122, 0.178), (0.125, 0.181), (0.122, 0.185), (0, 0.185)], SEG["gr_tabla"])
    parca("Tabla", bm, mat("Gr_Kece", (0.18, 0.28, 0.20), 0.95))
    bm = bmesh.new()
    prof = [(0, 0.1850), (0.118, 0.1850), (0.120, 0.1862), (0.118, 0.1874), (0.105, 0.1870), (0.092, 0.1875),
            (0.079, 0.1870), (0.066, 0.1875), (0.053, 0.1870), (0.041, 0.1872), (0, 0.1872)]
    add_lathe(bm, (-0.015, -0.010, 0), prof, SEG["gr_plak"])
    parca("Plak", bm, mat("Gr_Plak", (0.09, 0.08, 0.09), 0.28))
    bm = bmesh.new()
    add_lathe(bm, (-0.015, -0.010, 0), [(0, 0.1870), (0.038, 0.1870), (0.038, 0.1885), (0, 0.1888)], SEG["gr_etiket"])
    parca("Etiket", bm, mat("Gr_Etiket", (0.50, 0.15, 0.14), 0.7))
    nikel = mat("Gr_Nikel", (0.66, 0.64, 0.60), 0.28, 0.9)
    bm = bmesh.new()
    add_cyl(bm, (-0.015, -0.010, 0.195), 0.0035, 0.0030, 0.020, SEG["gr_mil"])          # mil
    add_lathe(bm, (0.105, 0.105, 0.178), [(0, 0), (0.022, 0), (0.022, 0.006), (0.015, 0.010), (0.013, 0.030), (0, 0.030)], SEG["gr_kol_taban"])
    add_tube(bm, [Vector((0.105, 0.105, 0.203)), Vector((0.090, 0.060, 0.206)), Vector((0.060, 0.000, 0.207)),
                  Vector((0.030, -0.040, 0.205))], [0.0075, 0.0068, 0.0060, 0.0055], SEG["gr_kol_boru"])
    add_lathe(bm, (0.026, -0.046, 0.205), [(0, -0.007), (0.020, -0.007), (0.022, -0.004), (0.022, 0.004), (0.020, 0.007), (0, 0.007)], SEG["gr_kafa"], (90, 0, 35))
    add_cyl(bm, (0.026, -0.046, 0.192), 0.0012, 0.0006, 0.012, 6)           # igne
    parca("Kol", bm, nikel)
    bm = bmesh.new()
    P = [(0.105, 0.105, 0.205), (0.112, 0.112, 0.31), (0.06, 0.075, 0.345), (0.010, -0.015, 0.365)]
    N = SEG["gr_boru_N"]; ts = [1.0 - (1.0 - i/(N-1))**1.6 for i in range(N)]   # agiza dogru sik
    pts = [bez(P, t) for t in ts]
    radii = [0.0125 + 0.13*(t**3.0) for t in ts]
    add_horn(bm, pts, radii, 0.0028, SEG["gr_boru"], rmod=lambda a, i: 1.0 + 0.035*math.cos(8*a)*(ts[i]**2))
    parca("Boru", bm, mat("Gr_Pirinc", (0.72, 0.53, 0.24), 0.30, 0.88))
    bm = bmesh.new()
    add_cyl(bm, (0.157, 0.02, 0.105), 0.006, 0.006, 0.022, SEG["gr_kurma"], (0, 90, 0))
    add_box_pah(bm, (0.170, 0.02, 0.083), (0.006, 0.014, 0.052), bevel=0.003, n=SEG["gr_cita_kose"])
    add_cyl(bm, (0.181, 0.02, 0.062), 0.0045, 0.0045, 0.020, SEG["gr_kurma"], (0, 90, 0))
    add_sph(bm, (0.192, 0.02, 0.062), 0.0075, (1.1, 1, 1), *SEG["gr_kurma_top"])
    parca("Kurma", bm, nikel)

# ---------------------------------------------------------------- 2. D3_Tirmik
def m_tirmik():
    bm = bmesh.new()
    add_cyl(bm, (-0.03, 0, 0.0145), 0.0145, 0.0145, 0.86, 12, (0, 90, 0))
    add_sph(bm, (-0.46, 0, 0.0145), 0.0145, (0.55, 1, 1), 12, 6)
    add_cyl(bm, (-0.43, 0, 0.0145), 0.0155, 0.0155, 0.010, 12, (0, 90, 0))   # tutma bileziği
    parca("Sap", bm, mat("Tr_Disbudak", (0.58, 0.42, 0.27), 0.72))
    bm = bmesh.new()
    add_cyl(bm, (0.418, 0, 0.0145), 0.0170, 0.0130, 0.050, 12, (0, 90, 0))   # yuksuk
    u.uclari_kapat(bm, lambda b: add_tube(b, [Vector((0.442, 0, 0.0145)), Vector((0.455, 0, 0.0135)), Vector((0.470, 0, 0.012))], 0.006, 8))  # uclar kapali (2026-12-21)
    for sy in (-1, 1):
        u.uclari_kapat(bm, lambda b: add_tube(b, [Vector((0.438, 0, 0.016)), Vector((0.452, sy*0.07, 0.020)), Vector((0.468, sy*0.150, 0.014)),
                      Vector((0.474, sy*0.172, 0.012))], 0.0042, 8))
    add_box(bm, (0.476, 0, 0.012), (0.020, 0.36, 0.013), bevel=0.0045)
    for i in range(14):
        y = -0.165 + i*0.33/13
        u.uclari_kapat(bm, lambda b: add_tube(b, [Vector((0.478, y, 0.016)), Vector((0.480, y, 0.034)), Vector((0.486, y, 0.050)), Vector((0.496, y, 0.060))],
                 [0.0040, 0.0036, 0.0030, 0.0018], 6))
    parca("Dis", bm, mat("Tr_Demir", (0.30, 0.31, 0.32), 0.45, 0.75))

# ---------------------------------------------------------------- 3. D3_Pusula
def m_pusula():
    pirinc = mat("Pu_Pirinc", (0.70, 0.52, 0.26), 0.30, 0.88)
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0.0), (0.031, 0.0), (0.0375, 0.0016), (0.0412, 0.0055), (0.0425, 0.0105),
                              (0.0418, 0.0160), (0.0400, 0.0198), (0.0385, 0.0210), (0.0368, 0.0210),
                              (0.0358, 0.0175), (0, 0.0175)], 28)
    add_sph(bm, (0, 0, 0.0198), 0.0022, segs=8, rings=5)                    # ibre mili
    for sx in (-1, 1): add_cyl(bm, (sx*0.0065, 0.0432, 0.0210), 0.0026, 0.0026, 0.0070, 10, (0, 90, 0))  # mentese
    parca("Govde", bm, pirinc)
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0.0170), (0.0356, 0.0170), (0.0356, 0.0177), (0, 0.0181)], 28)
    parca("Kadran", bm, mat("Pu_Kadran", (0.20, 0.25, 0.30), 0.6))
    bm = bmesh.new()
    for k in range(16):
        a = k*22.5; L = 0.0060 if k % 4 == 0 else 0.0032; r = 0.0322 - L*0.5
        add_box(bm, (r*math.cos(math.radians(a)), r*math.sin(math.radians(a)), 0.0182), (L, 0.0011 if k % 4 else 0.0016, 0.0008), (0, 0, a))
    parca("Centik", bm, mat("Pu_Centik", (0.86, 0.81, 0.68), 0.6))
    yon = 35.0
    bm = bmesh.new(); add_prism(bm, [(-0.0032, 0), (0.0032, 0), (0, 0.027)], 0.0186, 0.0197, (0, 0, 0), (0, 0, yon), 0.6)
    parca("Ibre", bm, mat("Pu_Kirmizi", (0.64, 0.17, 0.14), 0.45))
    bm = bmesh.new(); add_prism(bm, [(0.0032, 0), (-0.0032, 0), (0, -0.027)], 0.0186, 0.0197, (0, 0, 0), (0, 0, yon), 0.6)
    parca("IbreBeyaz", bm, mat("Pu_Beyaz", (0.90, 0.88, 0.82), 0.45))
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0.0228), (0.020, 0.0222), (0.0367, 0.0206), (0.0367, 0.0201), (0.020, 0.0216), (0, 0.0222)], 28)
    parca("Cam", bm, mat_cam("Pu_Cam", (0.78, 0.84, 0.86), 0.25))
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0.0300), (0.025, 0.0293), (0.0370, 0.0272), (0.0420, 0.0238), (0.0425, 0.0212),
                              (0.0398, 0.0212), (0.0378, 0.0236), (0.025, 0.0268), (0, 0.0274)], 28)
    add_torus(bm, (0, 0, 0.02935), 0.024, 0.0008, 28, 4)                     # kapak isleme halkasi
    add_cyl(bm, (0, 0.0432, 0.0210), 0.0026, 0.0026, 0.0058, 10, (0, 90, 0))
    add_box(bm, (0, 0.040, 0.0216), (0.0058, 0.006, 0.0020))
    bmesh.ops.rotate(bm, verts=bm.verts, cent=(0, 0.0432, 0.0210), matrix=Matrix.Rotation(math.radians(-100), 3, 'X'))
    parca("Kapak", bm, pirinc)
    bm = bmesh.new()
    add_cyl(bm, (-0.0465, 0, 0.0105), 0.0028, 0.0028, 0.010, 10, (0, 90, 0))
    add_lathe(bm, (-0.0510, 0, 0.0105), [(0, 0), (0.0045, 0), (0.0048, 0.0015), (0.0048, 0.0050), (0.0042, 0.0062), (0, 0.0062)],
              16, (0, -90, 0), rmod=lambda a, z: 1.0 + 0.08*max(0, math.cos(10*a)))
    add_torus(bm, (-0.0665, 0, 0.0105), 0.0088, 0.0019, 18, 6, (90, 0, 0))
    parca("Halka", bm, pirinc)

# ---------------------------------------------------------------- 4. D2_ProjeksiyonSaati
SEG7 = {'0': 'abcdef', '1': 'bc', '2': 'abged', '3': 'abgcd', '4': 'fgbc', '5': 'afgcd', '6': 'afgedc', '7': 'abc', '8': 'abcdefg', '9': 'abcdfg'}
def add_rakam(bm, c, ch, w=0.0062, h=0.0115, t=0.0009, k=0.0012):
    x, y, z = c
    for s in SEG7[ch]:
        if s == 'a': add_box(bm, (x, y, z + h/2), (w, t, k))
        if s == 'g': add_box(bm, (x, y, z), (w, t, k))
        if s == 'd': add_box(bm, (x, y, z - h/2), (w, t, k))
        if s == 'b': add_box(bm, (x + w/2, y, z + h/4), (k, t, h/2))
        if s == 'c': add_box(bm, (x + w/2, y, z - h/4), (k, t, h/2))
        if s == 'f': add_box(bm, (x - w/2, y, z + h/4), (k, t, h/2))
        if s == 'e': add_box(bm, (x - w/2, y, z - h/4), (k, t, h/2))

def m_projeksiyon_saati():
    bm = bmesh.new()
    add_supel(bm, (0, 0, 0.040), (0.070, 0.044, 0.034), 4.0, 28, 14)
    for sx in (-1, 1): add_box(bm, (sx*0.045, 0, 0.004), (0.024, 0.060, 0.008), bevel=0.003)
    parca("Govde", bm, mat("Ps_Krem", (0.84, 0.79, 0.67), 0.55))
    bm = bmesh.new(); add_kubbe_on(bm, (0, -0.0430, 0.041), 0.050, 0.020, 0.007, 0.0016, 4, 3, 0.004)
    parca("Ekran", bm, mat("Ps_Ekran", (0.12, 0.14, 0.13), 0.12, coat=0.6))
    bm = bmesh.new()
    xs = [-0.030, -0.016, 0.004, 0.018]
    for x, ch in zip(xs, "0730"): add_rakam(bm, (x, -0.0450, 0.041), ch)
    for dz in (0.0032, -0.0032): add_box(bm, (-0.006, -0.0450, 0.041 + dz), (0.0014, 0.0009, 0.0014))
    parca("Rakam", bm, mat("Ps_Rakam", (0.80, 0.46, 0.20), 0.5))
    bm = bmesh.new()
    add_box(bm, (0, -0.012, 0.0745), (0.060, 0.016, 0.007), bevel=0.0028)   # erteleme cubugu
    for x in (-0.050, -0.040): add_cyl(bm, (x, 0.020, 0.0715), 0.0035, 0.0032, 0.006, 10)
    parca("Dugme", bm, mat("Ps_Bordo", (0.48, 0.18, 0.16), 0.5))
    bm = bmesh.new()
    hx, hy, hz = 0.034, 0.016, 0.073
    add_lathe(bm, (hx, hy, hz), [(0, 0), (0.012, 0), (0.012, 0.004), (0.008, 0.007), (0, 0.007)], 16)          # doner taban
    for sx in (-1, 1): add_box(bm, (hx + sx*0.0145, hy, hz + 0.014), (0.004, 0.010, 0.020), bevel=0.0018)  # catal
    d = Vector((0, -math.sin(math.radians(42)), math.cos(math.radians(42)))); hc = Vector((hx, hy, hz + 0.022))
    rot = yon_rot(d)
    add_lathe(bm, hc - d*0.012, [(0, 0), (0.011, 0), (0.0125, 0.003), (0.0125, 0.020), (0.0110, 0.024), (0.0095, 0.024),
                                  (0.0085, 0.021), (0.0060, 0.0235), (0, 0.0242)], 18, rot)
    parca("Mercek", bm, mat("Ps_Mercek", (0.18, 0.19, 0.21), 0.22, 0.3))

# ---------------------------------------------------------------- 5. D3_AileAlbumu
def m_aile_albumu():
    bm = bmesh.new()
    add_box(bm, (0.0150, 0, 0.0560), (0.270, 0.240, 0.008), bevel=0.003)
    add_box(bm, (0.0150, 0, 0.0040), (0.270, 0.240, 0.008), bevel=0.003)
    add_cyl(bm, (-0.120, 0, 0.030), 0.030, 0.030, 0.240, 18, (90, 0, 0))
    for y in (-0.085, -0.030, 0.030, 0.085): add_torus(bm, (-0.120, y, 0.030), 0.0302, 0.0022, 18, 5, (90, 0, 0))
    parca("Kapak", bm, mat("Al_Deri", (0.40, 0.13, 0.12), 0.68))
    bm = bmesh.new()
    for i in range(6):
        ins = 0.0015*(i % 2)
        add_box(bm, (0.0120 - ins*0.5, 0, 0.0115 + i*0.0074), (0.262 - ins, 0.228 - ins, 0.0072), bevel=0.0014)
    parca("Sayfa", bm, mat("Al_Sayfa", (0.88, 0.83, 0.70), 0.9))
    bm = bmesh.new()
    add_box(bm, (0.138, 0.040, 0.0258), (0.030, 0.075, 0.0012), (0, 0, 6))
    add_box(bm, (0.136, -0.060, 0.0405), (0.026, 0.060, 0.0012), (0, 0, -4))
    parca("Foto", bm, mat("Al_Foto", (0.62, 0.52, 0.40), 0.6))
    bm = bmesh.new(); e = 0.0016; L = 0.036
    for sy in (-1, 1):
        cx, cy = 0.150 + e, sy*(0.120 + e)
        tri = [(cx, cy), (cx - L, cy), (cx, cy - sy*L)]
        if sy < 0: tri = [tri[0], tri[2], tri[1]]
        for z0, z1 in ((0.0510, 0.0614), (-0.0014, 0.0090)):
            add_prism(bm, tri, z0, z1, ust_olcek=1.0)
            add_sph(bm, (cx - 0.010, cy - sy*0.010, z1), 0.0022, (1, 1, 0.5), 8, 4)
    parca("Kose", bm, mat("Al_Pirinc", (0.70, 0.54, 0.27), 0.32, 0.85))
    bm = bmesh.new(); zc = 0.0605
    yol = [Vector((0.022 + x, y, zc)) for x, y in rrect2(0.098, 0.090, 0.012, 2)]; yol.append(yol[0].copy()); yol.append(yol[1].copy())
    add_tube(bm, yol, 0.0013, 6)
    ov = [Vector((0.022 + 0.045*math.cos(2*math.pi*k/24), 0.036*math.sin(2*math.pi*k/24), zc)) for k in range(26)]
    add_tube(bm, ov, 0.0016, 6)
    for sx in (-1, 1):
        for sy in (-1, 1):
            add_sph(bm, (0.022 + sx*0.083, sy*0.075, zc), 0.0042, (1, 1, 0.45), 10, 5)
            add_tube(bm, [Vector((0.022 + sx*0.083, sy*0.075, zc)), Vector((0.022 + sx*0.070, sy*0.072, zc)),
                          Vector((0.022 + sx*0.062, sy*0.064, zc))], [0.0016, 0.0012, 0.0006], 5)
    add_prism(bm, yildiz2(0.008, 0.0035), zc - 0.0004, zc + 0.0016, (0.022, 0, 0), ust_olcek=0.7)
    parca("Cerceve", bm, mat("Al_Altin", (0.76, 0.60, 0.30), 0.30, 0.9))

# ---------------------------------------------------------------- 6. D2_DisMacunu
def m_dis_macunu():
    sk = 1.10
    gov = [(-0.074, 0.0145, 0.0055, 0.0055), (-0.071, 0.0145, 0.0090, 0.0088), (-0.066, 0.0145, 0.0150, 0.0138),
           (-0.058, 0.0145, 0.0172, 0.0145), (-0.040, 0.0140, 0.0182, 0.0140), (-0.020, 0.0125, 0.0192, 0.0124),
           (-0.002, 0.0102, 0.0203, 0.0098), (0.016, 0.0086, 0.0210, 0.0080), (0.032, 0.0068, 0.0215, 0.0062),
           (0.046, 0.0050, 0.0222, 0.0044)]
    pts = [Vector((x*sk, 0, z)) for x, z, a, b in gov]; A = [a for x, z, a, b in gov]; B = [b for x, z, a, b in gov]
    mx, mz, rr = 0.058*sk - 0.004, 0.0145, 0.0115
    for k, ang in enumerate((-70, -40, -10, 20, 50, 80, 110, 140, 165)):
        a = math.radians(ang)
        pts.append(Vector((mx + rr*math.cos(a), 0, mz + rr*math.sin(a)))); A.append(0.0225); B.append(0.0030 if k < 8 else 0.0022)
    bm = bmesh.new(); add_loft(bm, pts, A, B, 2.3, 20)
    parca("Tup", bm, mat("Dm_Krem", (0.89, 0.86, 0.79), 0.45))
    bm = bmesh.new()
    s0, s1 = 3, 6
    add_loft(bm, pts[s0:s1+1], [a*1.035 for a in A[s0:s1+1]], [b*1.05 for b in B[s0:s1+1]], 2.3, 20)
    parca("Serit", bm, mat("Dm_GriMavi", (0.30, 0.44, 0.54), 0.5))
    bm = bmesh.new()
    add_lathe(bm, (-0.074*sk + 0.001, 0, 0.0145), [(0, 0), (0.0112, 0), (0.0118, 0.002), (0.0118, 0.016), (0.0102, 0.0185), (0, 0.0188)],
              24, (0, -90, 0), rmod=lambda a, z: 1.0 + (0.04*max(0, math.cos(12*a)) if 0.003 < z < 0.015 else 0))
    parca("Kapak", bm, mat("Dm_Bordo", (0.50, 0.16, 0.15), 0.4))

# ---------------------------------------------------------------- 7. D2_DisFircasi
def m_dis_fircasi():
    s = [(-0.090, 0.0080, 0.0040, 0.0040), (-0.088, 0.0085, 0.0085, 0.0075), (-0.080, 0.0090, 0.0115, 0.0088),
         (-0.062, 0.0090, 0.0125, 0.0090), (-0.040, 0.0090, 0.0112, 0.0086), (-0.015, 0.0094, 0.0080, 0.0070),
         (0.012, 0.0100, 0.0052, 0.0046), (0.040, 0.0104, 0.0048, 0.0040), (0.050, 0.0105, 0.0068, 0.0042),
         (0.058, 0.0105, 0.0080, 0.0043), (0.082, 0.0105, 0.0080, 0.0043), (0.089, 0.0105, 0.0058, 0.0040), (0.091, 0.0105, 0.0025, 0.0025)]
    bm = bmesh.new()
    add_loft(bm, [Vector((x, 0, z)) for x, z, a, b in s], [a for *_, a, b in s], [b for *_, b in s], 2.4, 16)
    parca("Sap", bm, mat("Df_Sap", (0.26, 0.43, 0.47), 0.35))
    bm = bmesh.new()
    for x in [0.056 + i*0.0058 for i in range(6)]:
        for y in (-0.0045, 0, 0.0045):
            add_cyl(bm, (x, y, 0.0205), 0.0019, 0.0017, 0.0130, 6)
            add_sph(bm, (x, y, 0.0270), 0.0017, (1, 1, 0.6), 6, 3)
    parca("Kil", bm, mat("Df_Kil", (0.90, 0.88, 0.82), 0.8))
    bm = bmesh.new(); add_prism(bm, yildiz2(0.0075, 0.0032), 0.0168, 0.0195, (-0.062, 0, 0), ust_olcek=0.78)
    parca("Yildiz", bm, mat("Df_Hardal", (0.80, 0.60, 0.24), 0.45))

# ---------------------------------------------------------------- 8. D3_DenizYildizi
def m_deniz_yildizi():
    NT = 40; TS = [0.0, 0.28, 0.52, 0.72, 0.86, 0.95, 1.0]
    th0 = -math.pi/2; lifts = [0.018, 0.024, 0.015, 0.022, 0.017]
    def f(th): return (0.5 + 0.5*math.cos(5*(th - th0)))**1.15
    def Rr(th): return 0.024 + 0.054*f(th)
    def arm(th): return int(round((th - th0)/(2*math.pi/5))) % 5
    def lift(r, th): return lifts[arm(th)]*(r/0.08)**2
    def kal(r, t): return (0.0068 + 0.0110*max(0.0, 1 - r/0.085))*math.sqrt(max(0.0, 1 - t**4))
    def ust(r, th, t): return 0.0062 + lift(r, th) + kal(r, t)
    def alt(r, th, t): return 0.0062 + lift(r, th) - 0.38*kal(r, t)
    bm = bmesh.new(); top, bot = [], []
    for t in TS[1:]:
        rt, rb = [], []
        for k in range(NT):
            th = 2*math.pi*k/NT; r = t*Rr(th); x, y = r*math.cos(th), r*math.sin(th)
            v1 = bm.verts.new((x, y, ust(r, th, t))); rt.append(v1)
            rb.append(v1 if t >= 1.0 else bm.verts.new((x, y, alt(r, th, t))))
        top.append(rt); bot.append(rb)
    ct = bm.verts.new((0, 0, ust(0, 0, 0))); cb = bm.verts.new((0, 0, alt(0, 0, 0)))
    for rings, cv in ((top, ct), (bot, cb)):
        for k in range(NT): bm.faces.new((rings[0][k], rings[0][(k+1) % NT], cv))
        for i in range(len(rings)-1):
            for k in range(NT):
                kn = (k+1) % NT
                if rings[i][k] is rings[i+1][k] and rings[i][kn] is rings[i+1][kn]: continue
                bm.faces.new((rings[i][k], rings[i][kn], rings[i+1][kn], rings[i+1][k]))
    # tirtillar
    def tz(r, th): return ust(r, th, min(1.0, r/Rr(th)))
    for a in range(5):
        tha = th0 + a*2*math.pi/5
        for r in (0.016, 0.027, 0.038, 0.049, 0.060, 0.070):
            rb = 0.0046*(1 - 0.40*r/0.08)
            add_sph(bm, (r*math.cos(tha), r*math.sin(tha), tz(r, tha) - rb*0.35), rb, (1, 1, 0.75), 6, 4)
        for r in (0.022, 0.040, 0.056):
            d = 0.0085*(1 - r/0.09)
            for sgn in (-1, 1):
                th = tha + sgn*math.atan2(d, r); rb = 0.0032
                add_sph(bm, (r*math.cos(th), r*math.sin(th), tz(r, th) - rb*0.4), rb, (1, 1, 0.75), 6, 4)
    for k in range(5):
        th = th0 + math.pi/5 + k*2*math.pi/5
        add_sph(bm, (0.010*math.cos(th), 0.010*math.sin(th), tz(0.010, th) - 0.001), 0.0030, (1, 1, 0.75), 6, 4)
    parca("Govde", bm, mat("Dy_Kiremit", (0.60, 0.27, 0.15), 0.80))

# ---------------------------------------------------------------- 9. D2_Yumurta
def m_yumurta():
    H, R, z0 = 0.058, 0.0215, 0.040
    def egg(u):  # u 0 (alt) .. pi (ust)
        return (R*math.sin(u)*(1 + 0.11*math.cos(u)), z0 + H*0.5*(1 - math.cos(u)))
    def egg_r(z):
        best = 0.0
        for i in range(200):
            r, zz = egg(math.pi*i/199)
            if zz <= z: best = r
        return best
    eprof = [(0, z0)] + [egg(math.pi*i/14) for i in range(1, 14)] + [(0, z0 + H)]
    bm = bmesh.new(); add_lathe(bm, (0, 0, 0), eprof, 20)
    parca("Yumurta", bm, mat("Yu_Kabuk", (0.80, 0.64, 0.46), 0.6))
    ic = [(egg_r(z) + 0.0004, z) for z in (0.0425, 0.045, 0.048, 0.051, 0.054, 0.0565)]
    prof = [(0, 0), (0.0255, 0), (0.0265, 0.0028), (0.0250, 0.0068), (0.0175, 0.0105), (0.0108, 0.0155), (0.0094, 0.0215),
            (0.0115, 0.0270), (0.0175, 0.0330), (0.0215, 0.0410), (0.0235, 0.0490), (0.0238, 0.0555), (0.0228, 0.0580)]
    prof += list(reversed(ic)) + [(0.006, z0 - 0.0005), (0, z0 - 0.0005)]
    bm = bmesh.new(); add_lathe(bm, (0, 0, 0), prof, 22)
    parca("Kap", bm, mat("Yu_Yesil", (0.17, 0.33, 0.26), 0.25, coat=0.6))
    bm = bmesh.new()
    add_torus(bm, (0, 0, 0.0573), 0.0222, 0.0011, 22, 4)
    add_torus(bm, (0, 0, 0.0040), 0.0262, 0.0012, 22, 4)
    for k in range(10):
        a = 2*math.pi*k/10; rr = 0.0222
        add_sph(bm, (rr*math.cos(a), rr*math.sin(a), 0.0435), 0.0028, (0.40, 1, 1), 6, 4, (0, 0, math.degrees(a)))
        a2 = a + math.pi/10
        add_sph(bm, (0.0148*math.cos(a2), 0.0148*math.sin(a2), 0.0320), 0.0016, (0.40, 1, 1), 6, 4, (0, 0, math.degrees(a2)))
    parca("Desen", bm, mat("Yu_Krem", (0.86, 0.80, 0.66), 0.35))
    bm = bmesh.new()
    import random; rnd = random.Random(7)
    for i in range(14):
        u_ = rnd.uniform(0.9, 2.6); a = rnd.uniform(0, 2*math.pi); r, z = egg(u_)
        add_sph(bm, (r*math.cos(a), r*math.sin(a), z), rnd.uniform(0.0008, 0.0014), (0.35, 1, 1), 5, 3, (0, 0, math.degrees(a)))
    parca("Benek", bm, mat("Yu_Benek", (0.50, 0.35, 0.23), 0.7))

# ---------------------------------------------------------------- 10. D3_OyuncakDinozor
def m_oyuncak_dinozor():
    bm = bmesh.new()
    add_sph(bm, (0, 0.010, 0.068), 0.068, (1.0, 0.86, 1.0), *SEG["od_govde"])                 # alt govde
    add_sph(bm, (0, -0.002, 0.118), 0.050, (1.0, 0.92, 1.0), *SEG["od_gogus"])                 # gogus
    add_sph(bm, (0, -0.018, 0.172), 0.054, (1.0, 1.0, 0.86), *SEG["od_govde"])                # bas
    add_sph(bm, (0, -0.062, 0.160), 0.040, (1.0, 1.05, 0.74), *SEG["od_gogus"])                # burun
    for sx in (-1, 1):
        add_sph(bm, (sx*0.050, -0.030, 0.034), 0.036, (0.95, 1.25, 0.85), *SEG["od_but"])     # but
        add_sph(bm, (sx*0.054, -0.078, 0.019), 0.026, (0.95, 1.30, 0.72), *SEG["od_ayak"])     # ayak
        add_sph(bm, (sx*0.044, -0.048, 0.106), 0.013, (0.9, 1.9, 0.9), *SEG["od_kol"], (25, 0, sx*-12))  # kucuk kol
    tp = [Vector((0, 0.050, 0.050)), Vector((0.012, 0.078, 0.034)), Vector((0.045, 0.092, 0.024)),
          Vector((0.085, 0.080, 0.018)), Vector((0.112, 0.050, 0.014)), Vector((0.126, 0.018, 0.012))]
    add_loft(bm, tp, [0.034, 0.028, 0.022, 0.016, 0.010, 0.004], [0.032, 0.026, 0.019, 0.014, 0.009, 0.004], 2.0, SEG["od_kuyruk"],
             side=Vector((0, 0, 1)))
    parca("Govde", bm, mat("Od_Zeytin", (0.45, 0.50, 0.30), 0.92))
    bm = bmesh.new()
    add_sph(bm, (0, -0.040, 0.082), 0.046, (1.0, 0.45, 1.18), *SEG["od_karin"])               # karin
    for sx in (-1, 1):
        for dx in (-0.012, 0, 0.012):
            add_sph(bm, (sx*0.054 + dx, -0.101, 0.012), 0.0055, (1, 1, 0.8), 8, 5)    # parmak uclari
    parca("Karin", bm, mat("Od_Krem", (0.86, 0.80, 0.66), 0.95))
    bm = bmesh.new()
    elips = [((0, 0.010, 0.068), (0.068, 0.0585, 0.068)), ((0, -0.002, 0.118), (0.050, 0.046, 0.050)),
             ((0, -0.018, 0.172), (0.054, 0.054, 0.0464))]
    def sirt_y(z):
        best = -1.0
        for (cx, cy, cz), (rx, ry, rz) in elips:
            q = 1 - ((z - cz)/rz)**2
            if q > 0: best = max(best, cy + ry*math.sqrt(q))
        return best
    for i, z in enumerate((0.200, 0.172, 0.144, 0.116, 0.088)):
        y = sirt_y(z) - 0.004; s = 0.0125 - i*0.0005
        d = Vector((0, 1, 0.35 - i*0.12)).normalized(); b = Vector((0, y, z))
        add_cyl(bm, b + d*s*0.5, s*0.62, s*0.18, s, SEG["od_diken"], yon_rot(d)); add_sph(bm, b + d*s, s*0.2, segs=SEG["od_diken_uc"][0], rings=SEG["od_diken_uc"][1])
    for i in (1, 2, 3, 4):
        t = (tp[i+1] - tp[i-1]).normalized(); up = Vector((0, 0, 1)); up = (up - t*up.dot(t)).normalized()
        Bz = [0.032, 0.026, 0.019, 0.014, 0.009, 0.004][i]; s = 0.010 - i*0.0012
        b = tp[i] + up*(Bz - 0.002); d = (up + t*0.25).normalized()
        add_cyl(bm, b + d*s*0.5, s*0.62, s*0.18, s, SEG["od_diken"], yon_rot(d)); add_sph(bm, b + d*s, s*0.2, segs=SEG["od_diken_uc"][0], rings=SEG["od_diken_uc"][1])
    parca("Diken", bm, mat("Od_Koyu", (0.33, 0.38, 0.22), 0.92))
    bm = bmesh.new()
    for sx in (-1, 1): add_sph(bm, (sx*0.030, -0.058, 0.188), 0.0085, (1, 0.8, 1), *SEG["od_goz"])
    for sx in (-1, 1): add_sph(bm, (sx*0.011, -0.100, 0.168), 0.0030, (1, 0.6, 1), *SEG["od_burun"])
    parca("Goz", bm, mat("Od_Goz", (0.10, 0.09, 0.08), 0.2))
    # sapka (dik kurulup egilir)
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, -0.002), (0.020, -0.003), (0.048, -0.0055), (0.050, -0.0035), (0.047, -0.0005), (0.020, 0.002), (0, 0.003)], SEG["od_sapka_kenar"])
    yol = [Vector((0, 0, 0)), Vector((0, 0, 0.018)), Vector((0.002, 0, 0.036)), Vector((0.008, 0, 0.052)),
           Vector((0.020, 0, 0.064)), Vector((0.034, 0, 0.068))]
    rr = [0.031, 0.024, 0.017, 0.011, 0.006, 0.002]
    add_loft(bm, yol, rr, rr, 2.0, SEG["od_sapka"])
    yildiz_yer = []
    for (i, ang) in ((1, -60), (2, 70), (1, 160), (3, -150), (2, -15)):
        a = math.radians(ang); p = yol[i]; r = rr[i]
        n = Vector((math.cos(a), math.sin(a), 0.35)).normalized()
        yildiz_yer.append((p + Vector((math.cos(a)*r, math.sin(a)*r, 0)), n, 0.0060 if i == 1 else 0.0045))
    M = Matrix.Translation((0.004, -0.010, 0.212)) @ (Matrix.Rotation(math.radians(-14), 4, 'X') @ Matrix.Rotation(math.radians(10), 4, 'Y'))
    bmesh.ops.transform(bm, matrix=M, verts=bm.verts)
    parca("Sapka", bm, mat("Od_Lacivert", (0.16, 0.20, 0.34), 0.85))
    bm = bmesh.new()
    for p, n, s in yildiz_yer:
        P = M @ p; N3 = (M.to_3x3() @ n).normalized()
        add_prism(bm, yildiz2(s, s*0.42), -0.0006, 0.0012, P, yon_rot(N3), 0.75)
    add_sph(bm, M @ Vector((0.036, 0, 0.068)), 0.0050, segs=SEG["od_ponpon"][0], rings=SEG["od_ponpon"][1])       # uc ponponu
    parca("SapkaYildiz", bm, mat("Od_Hardal", (0.82, 0.65, 0.26), 0.6))

# ---------------------------------------------------------------- calisma
MODELLER = [
    ("D3_Gramofon", m_gramofon), ("D3_Tirmik", m_tirmik), ("D3_Pusula", m_pusula),
    ("D2_ProjeksiyonSaati", m_projeksiyon_saati), ("D3_AileAlbumu", m_aile_albumu),
    ("D2_DisMacunu", m_dis_macunu), ("D2_DisFircasi", m_dis_fircasi), ("D3_DenizYildizi", m_deniz_yildizi),
    ("D2_Yumurta", m_yumurta), ("D3_OyuncakDinozor", m_oyuncak_dinozor),
]
MODELLER = [(ad, butceli(ad, fn)) for ad, fn in MODELLER]

def mesler(objs=None):
    return objs if objs is not None else [o for o in bpy.context.scene.objects if o.type == 'MESH']

def sinir(objs):
    P = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    return (Vector((min(p.x for p in P), min(p.y for p in P), min(p.z for p in P))),
            Vector((max(p.x for p in P), max(p.y for p in P), max(p.z for p in P))))

def ortala(objs):
    mn, mx = sinir(objs); T = Matrix.Translation((-(mn.x+mx.x)*0.5, -(mn.y+mx.y)*0.5, -mn.z))
    for o in objs: o.data.transform(T); o.data.update()

def disa_aktar(ad):
    objs = mesler()
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(OUT_DIR, ad + ".fbx"), use_selection=True,
        global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True,
        object_types={'MESH'}, use_mesh_modifiers=True, mesh_smooth_type='FACE',
        use_tspace=False, embed_textures=False, path_mode='AUTO')
    tris = 0
    for o in objs: o.data.calc_loop_triangles(); tris += len(o.data.loop_triangles)
    mn, mx = sinir(objs); d = mx - mn
    print(f"[OLCU] {ad}: Unity x={d.x:.3f} y={d.z:.3f} z={d.y:.3f} m | {tris} ucgen | parcalar: {', '.join(o.name for o in objs)}")

def pano():
    adlar = [a for a, _ in MODELLER if os.path.exists(os.path.join(PREV_DIR, a + ".png"))]
    if not adlar: return
    w = h = 360; kol = 4; sat = (len(adlar) + kol - 1)//kol
    W, Hh = w*kol, h*sat; buf = None
    for i, ad in enumerate(adlar):
        im = bpy.data.images.load(os.path.join(PREV_DIR, ad + ".png")); iw = im.size[0]
        px = list(im.pixels)
        if buf is None: buf = px[0:4]*(W*Hh)
        gx = i % kol; gy = sat - 1 - i//kol
        for row in range(h):                    # 't' karesi: sol alt
            s0 = row*iw*4; d0 = ((gy*h + row)*W + gx*w)*4; buf[d0:d0 + w*4] = px[s0:s0 + w*4]
        bpy.data.images.remove(im)
    out = bpy.data.images.new("Pano", width=W, height=Hh, alpha=True)
    out.pixels.foreach_set(buf); out.filepath_raw = os.path.join(PREV_DIR, "_hepsi.png"); out.file_format = 'PNG'; out.save()
    bpy.data.images.remove(out)

def blend_kaydet():
    temizle()
    for c in list(bpy.data.collections): bpy.data.collections.remove(c)
    for i, (ad, fn) in enumerate(MODELLER):
        once = set(bpy.data.objects); fn(); yeni = [o for o in bpy.data.objects if o not in once]
        ortala(yeni); col = bpy.data.collections.new(ad); bpy.context.scene.collection.children.link(col)
        for o in yeni:
            for c in list(o.users_collection): c.objects.unlink(o)
            col.objects.link(o); o.location = ((i % 5)*0.7, (i//5)*0.7, 0)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT_DIR, "sapma_modeller.blend"))

if __name__ == "__main__":
    argv = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
    secim = [m for m in MODELLER if not argv or m[0] in argv]
    for ad, fn in secim:
        temizle(); fn(); ortala(mesler()); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, ad + ".png"))
    pano()
    blend_kaydet()
    print("SAPMA MODELLERI TAMAM")
