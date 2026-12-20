# Kedi tuyu kaza izi (Ertelenen is 3, kullanici karari 2026-12-21): buyuk kabarik tuy tutamlari gogus + omuzlarda,
# iki ust kolda ve sacta. uret_bind.py ISLER listesinden cagrilir (cocuk_hazirla() pozu: kollar asagi; bind disa aktarimi
# D(kemik) ile T pozuna geri alir). Her bolge ayri FBX: Kaza_Kedi_Tuyu (Spine3), Kaza_Kedi_Tuyu_Sac (Head),
# Kaza_Kedi_Tuyu_KolL (LeftArm), Kaza_Kedi_Tuyu_KolR (RightArm) — kol tutamlari kol kemigiyle oynar, kosarken/egilirken kaymaz.
# Tutam = kabarik kok topagi + ayni yone taranmis kalin, kisa, yatik tuy telleri (disk/yassi silindir yok). Ucgen ~4500 (yalniz kaza sonunda).
# Renkler dogrusal (linear); malzeme adlari eskisiyle ayni (Kaza_KediTuyu / Kaza_KediTuyuAc).
import bpy, bmesh, math, random
from mathutils import Vector, Matrix, noise
from mathutils.bvhtree import BVHTree
from uret import make_mat, kemik_pos

_BVH = None
def _bvh():
    global _BVH
    if _BVH is None:
        g = bpy.data.objects['Cocuk_Govde']
        dg = bpy.context.evaluated_depsgraph_get()
        ev = g.evaluated_get(dg); me = ev.to_mesh()
        bm = bmesh.new(); bm.from_mesh(me); bm.transform(g.matrix_world)
        _BVH = BVHTree.FromBMesh(bm)
        bm.free(); ev.to_mesh_clear()
    return _BVH

def yuzey(merkez, yon, uzak=0.4):
    """merkez + yon*uzak noktasindan merkeze dogru isin: en distaki deri/giysi/sac yuzeyi ve disa bakan normali."""
    d = Vector(yon).normalized(); m = Vector(merkez)
    loc, nor, _, _ = _bvh().ray_cast(m + d * uzak, -d, uzak * 2)
    if loc is None: return m + d * 0.05, d
    if nor.dot(d) < 0: nor = -nor
    return loc, nor

def taban(n):
    n = n.normalized()
    t = n.cross(Vector((0, 0, 1)))
    if t.length < 1e-3: t = n.cross(Vector((1, 0, 0)))
    t.normalize(); return t, n.cross(t), n

def _tel(bm, kok, yon, n, boy, r0, mi, rnd):
    """Tek tuy teli: 3 kenarli, 4 bolum, ucta sivri; yuzeye yakin yatar, uca dogru hafif kalkar ve kivrilir."""
    t, b, _ = taban(yon)
    kivrim = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)).normalized() if rnd.random() < 0.9 else Vector((1, 0, 0))
    yan = (t * kivrim.x + b * kivrim.y)
    halkalar = []; N = 3
    for i in range(N + 1):
        u = i / N
        merkez = kok + yon * (boy * u) + n * (boy * 0.10 * u * u) + yan * (boy * 0.20 * u * u)
        if i == N:
            halkalar.append([bm.verts.new(merkez)]); break
        r = r0 * (1.0 - 0.65 * u)
        ring = []
        for k in range(3):
            a = 2 * math.pi * k / 3 + i * 0.4
            ring.append(bm.verts.new(merkez + (n * math.cos(a) + yon.cross(n).normalized() * math.sin(a)) * r))
        halkalar.append(ring)
    for i in range(N):
        A, B = halkalar[i], halkalar[i + 1]
        for k in range(3):
            if len(B) == 1: f = bm.faces.new((A[k], A[(k + 1) % 3], B[0]))
            else: f = bm.faces.new((A[k], A[(k + 1) % 3], B[(k + 1) % 3], B[k]))
            f.material_index = mi
    # kok kapagi (gorunmez, topagin icinde) yok: tel kok topagina gomulu

def tutam(bm, p, n, boy, tohum):
    """Kabarik kedi tuyu topagi: yuzeye yapisik, kubbeli, duzensiz kok topagi + ayni yone taranmis kalin, kisa, yatik teller
    (diken/yildiz gibi her yone acilmaz; tarak gibi bir yone yatar, uclari hafif kalkar)."""
    rnd = random.Random(tohum)
    t, b, n = taban(n)
    rk = boy * 0.34
    res = bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=5, radius=1.0)
    for v in res['verts']:
        q = v.co.copy(); k = 1.0 + 0.32 * noise.noise(q * 2.4 + Vector((tohum, tohum * 0.7, 0)))
        lz = q.z * rk * 0.55 * k
        if lz < 0: lz *= 0.25  # alt yuz giysiye yapisik
        v.co = p + t * (q.x * rk * 1.15 * k) + b * (q.y * rk * 0.85 * k) + n * lz
    vs = set(res['verts'])
    for f in bm.faces:
        if f.verts[0] in vs: f.material_index = tohum % 2
    ana = rnd.uniform(0, 2 * math.pi); adet = rnd.randint(7, 9)
    for i in range(adet):
        a = ana + rnd.uniform(-0.6, 0.6)  # ayni yone taranmis
        yon = (t * math.cos(a) + b * math.sin(a)) + n * rnd.uniform(0.0, 0.10)
        yon.normalize()
        ofs = (t * rnd.uniform(-1, 1) + b * rnd.uniform(-1, 1)) * rk * 0.55
        kok = p + n * rk * rnd.uniform(0.1, 0.35) + ofs
        _tel(bm, kok, yon, n, boy * rnd.uniform(0.5, 0.85), boy * rnd.uniform(0.14, 0.19), (i + tohum) % 2, rnd)

def _nesne(ad, bm):
    mat_k = make_mat("Kaza_KediTuyu", (0.82, 0.38, 0.12), 0.88)
    mat_a = make_mat("Kaza_KediTuyuAc", (0.94, 0.65, 0.30), 0.88)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(o)
    o.data.materials.append(mat_k); o.data.materials.append(mat_a)
    return o

def kur(bolge):
    bm = bmesh.new(); s = 0
    if bolge == "govde":
        # gogus onu (-y): 7 buyuk tutam
        for (x, z, boy) in [(-0.045, 0.655, 0.072), (0.040, 0.630, 0.068), (-0.008, 0.590, 0.075), (0.058, 0.680, 0.062),
                            (-0.062, 0.600, 0.064), (0.022, 0.548, 0.066), (-0.040, 0.540, 0.060)]:
            p, n = yuzey((x, 0.0, z), (0, -1, 0)); tutam(bm, p, n, boy, s); s += 1
        # omuz ustleri (boyun yaninda, trapez): 2'ser
        for sx in (1, -1):
            for (dx, dy) in [(0.055, -0.012), (0.085, 0.010)]:
                p, n = yuzey((sx * dx, dy, 0.68), (sx * 0.35, -0.15, 1.0), 0.25); tutam(bm, p, n, 0.058, s); s += 1
        # sirt ustu: 2
        for (x, z) in [(0.03, 0.66), (-0.035, 0.60)]:
            p, n = yuzey((x, 0.0, z), (0, 1, 0)); tutam(bm, p, n, 0.062, s); s += 1
    elif bolge == "sac":
        m = Vector((0.0, -0.005, 0.905))
        for (d, boy) in [((0.45, -0.25, 0.85), 0.060), ((-0.55, 0.10, 0.80), 0.058), ((0.05, 0.55, 0.80), 0.056),
                         ((-0.25, -0.55, 0.75), 0.052), ((0.80, 0.25, 0.35), 0.050)]:
            p, n = yuzey(m, d, 0.5); tutam(bm, p, n, boy, 40 + s); s += 1
    elif bolge in ("kolL", "kolR"):
        on = "Left" if bolge == "kolL" else "Right"; sx = 1 if bolge == "kolL" else -1
        a = kemik_pos(on + "Arm"); b = kemik_pos(on + "ForeArm"); ax = (b - a)
        for (u, yon, boy) in [(0.35, (sx * 1.0, -0.6, 0.2), 0.058), (0.62, (sx * 0.5, -1.0, 0.0), 0.054), (0.80, (sx * 1.0, 0.3, 0.0), 0.050)]:
            m = a + ax * u
            p, n = yuzey(m, yon, 0.2); tutam(bm, p, n, boy, 80 + s + (0 if sx > 0 else 20)); s += 1
    return [_nesne("Kedi_Tuyu_" + bolge, bm)]
