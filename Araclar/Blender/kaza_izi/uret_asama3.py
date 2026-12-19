# Asama 3 kalan kaza izleri (2026-12-20): Camur, Buhar, Sigorta — kemik pivotlu FBX + 4 aci onizleme.
# Kullanim: blender -b Araclar/Blender/cocuk/Cocuk_kaynak.blend -P Araclar/Blender/kaza_izi/uret_asama3.py [-- onizle]
# Renkler dogrusal (linear) yazilir: Unity ice aktarimi sRGB'ye cevirir (ornek 0.073 -> 0.30).
# Unity tarafi: CocukIzi.BindTak — kok = kemik.localToWorld * bindpose * Euler(90,0,0); mesh koordinatlari Blender dunya (T pozu).
# Kural: her FBX TEK mesh nesnesi (coklu malzeme) — CocukIzi.ModelTak kok kaymasini bu varsayimla okur.
# Topaklar cocugun yuzeyine isin atilarak oturtulur (BVH); yassi disk yok: her leke kabarik, duzensiz topak kumesi.
import bpy, bmesh, math, os, sys, random
from mathutils import Vector, Matrix, noise
from mathutils.bvhtree import BVHTree

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path: sys.path.insert(0, SCRIPT_DIR)
_args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
sys.argv = [sys.argv[0]]  # uret.py kendi komutunu calistirmasin
import uret
from uret import cocuk_hazirla, kemik_pos, make_mat, export_fbx, render_4aci

PREV_DIR = os.path.join(SCRIPT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
SADECE_ONIZLE = "onizle" in _args

cocuk_hazirla()
P_HEAD = kemik_pos('Head')
P_HAND = kemik_pos('RightHand')

# ---- cocuk yuzeyi (pozlu) ----
_govde = bpy.data.objects['Cocuk_Govde']
_dg = bpy.context.evaluated_depsgraph_get()
_ev = _govde.evaluated_get(_dg)
_me = _ev.to_mesh()
_bm = bmesh.new(); _bm.from_mesh(_me); _bm.transform(_govde.matrix_world)
BVH = BVHTree.FromBMesh(_bm)
_bm.free(); _ev.to_mesh_clear()

BAS_MERKEZ = Vector((0.0, -0.005, 0.905))

def yuzey(yon, merkez=BAS_MERKEZ, uzak=0.6):
    """merkez + yon dogrultusunda en distaki yuzey noktasi ve normali."""
    d = Vector(yon).normalized()
    loc, nor, _, _ = BVH.ray_cast(merkez + d * uzak, -d, uzak * 2)
    if loc is None: return merkez + d * 0.12, d
    if nor.dot(d) < 0: nor = -nor
    return loc, nor

def on(x, z):
    """yuzun onunden (+y yonune) isin: verilen x (cocugun sagi -x), z yuksekliginde yuz yuzeyi."""
    loc, nor, _, _ = BVH.ray_cast(Vector((x, -0.5, z)), Vector((0, 1, 0)), 1.0)
    if loc is None: return Vector((x, -0.11, z)), Vector((0, -1, 0))
    if nor.y > 0: nor = -nor
    return loc, nor

def taban(normal):
    n = normal.normalized()
    t = n.cross(Vector((0, 0, 1)))
    if t.length < 1e-3: t = n.cross(Vector((1, 0, 0)))
    t.normalize(); b = n.cross(t)
    return t, b, n

def _malzeme_ata(bm, verts, mi):
    vs = set(verts)
    for f in bm.faces:
        if f.verts[0] in vs: f.material_index = mi

def topak(bm, merkez, normal, r, basik=0.55, puruz=0.28, mi=0, segs=12, rings=8, tohum=0, yapis=True):
    """Kabarik, duzensiz topak: normal yonunde basik ama kubbeli kure (disk degil), gurultuyle yamulmus."""
    t, b, n = taban(normal)
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0)
    for v in res['verts']:
        p = v.co.copy()
        k = 1.0 + puruz * noise.noise(p * 2.3 + Vector((tohum * 1.7, tohum * 0.9, tohum * 2.1)))
        lx, ly, lz = p.x * r * k, p.y * r * k, p.z * r * basik * k
        if yapis and lz < 0: lz *= 0.35  # alt yuz yuzeye yapisik, ustu kabarik
        v.co = merkez + t * lx + b * ly + n * lz
    _malzeme_ata(bm, res['verts'], mi)
    return res['verts']

def kume(bm, merkez, normal, r, adet=4, mi=0, tohum=0, basik=0.55):
    """Bir ana topak + cevresinde kucuk topaklar (gercek camur bulasigi gibi)."""
    rnd = random.Random(tohum)
    topak(bm, merkez, normal, r, basik, mi=mi, tohum=tohum)
    t, b, n = taban(normal)
    for i in range(adet):
        a = rnd.uniform(0, 2 * math.pi); d = r * rnd.uniform(0.75, 1.25)
        p = merkez + (t * math.cos(a) + b * math.sin(a)) * d
        topak(bm, p, normal, r * rnd.uniform(0.35, 0.6), basik, mi=mi, segs=10, rings=6, tohum=tohum * 7 + i)

def akinti(bm, yonler, r0, r1, mi=0, merkez=BAS_MERKEZ, damla=True, tohum=0):
    """Yuzey boyunca akan dil: isin noktalarinda gittikce incelen topaklar + uclarda damla."""
    n = len(yonler)
    for i, y in enumerate(yonler):
        p, nor = yuzey(y, merkez)
        r = r0 + (r1 - r0) * (i / max(1, n - 1))
        topak(bm, p, nor, r, 0.6, 0.15, mi=mi, segs=8, rings=6, tohum=tohum + i)
    if damla:
        p, nor = yuzey(yonler[-1], merkez)
        topak(bm, p + Vector((0, 0, -r1 * 1.1)) + nor * r1 * 0.2, nor, r1 * 1.15, 1.0, 0.1, mi=mi, segs=10, rings=6)

def yay(a, b, adim):
    """iki yon arasinda yumusak gecis."""
    a, b = Vector(a), Vector(b)
    return [a.lerp(b, i / (adim - 1)) for i in range(adim)]

def tek_nesne(ad, bm, mats):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = True
    o = bpy.data.objects.new(ad, me)
    bpy.context.scene.collection.objects.link(o)
    for m in mats: o.data.materials.append(m)
    return o

# ============ 1. CAMUR: yuzde + sacta kabarik camur, elde camur topagi ============
def k_camur_yuz():
    m_islak = make_mat("Kaza_CamurIslak", (0.073, 0.033, 0.012), 0.40, coat=0.25)
    m_kuru  = make_mat("Kaza_CamurKuru",  (0.147, 0.078, 0.030), 0.9)
    bm = bmesh.new()
    # sac tepesinde sicrama: ana kubbe + disa ve asagi kacan kesintisiz diller + kopmus damlaciklar
    tp, tn = yuzey((0.15, 0.05, 1.0))
    kume(bm, tp, tn, 0.045, 6, 0, tohum=1, basik=0.55)
    for i, (a, b_) in enumerate([((0.55, -0.1, 0.85), (1.0, -0.3, 0.05)), ((-0.4, -0.45, 0.85), (-0.85, -0.7, 0.2)),
                    ((-0.1, 0.6, 0.85), (-0.2, 1.0, 0.05)), ((0.35, 0.4, 0.85), (0.8, 0.7, 0.1))]):
        akinti(bm, yay(a, b_, 7), 0.022, 0.009, 0, tohum=11 + i * 10)
    for i, y in enumerate([(0.6, 0.5, 0.7), (-0.6, 0.1, 0.8), (0.2, -0.55, 0.85)]):
        p, n = yuzey(y); topak(bm, p, n, 0.010, 0.8, 0.2, mi=1, segs=8, rings=6, tohum=30 + i)
    # yuzde (gozlerden uzak): alnin sag ustu + kisa akinti, sol yanak, cene; burun ucunda minik topak
    p, n = on(-0.05, 0.955); kume(bm, p, n, 0.020, 3, 0, tohum=3)
    for i, z in enumerate([0.948, 0.938, 0.928, 0.92]):
        p, n = on(-0.075 - i * 0.004, z); topak(bm, p, n, 0.011 - i * 0.0012, 0.6, 0.15, mi=0, segs=10, rings=6, tohum=40 + i)
    p, n = on(0.055, 0.838); kume(bm, p, n, 0.017, 3, 0, tohum=5)
    p, n = on(0.062, 0.826); topak(bm, p, n, 0.008, 0.7, 0.2, mi=1, segs=8, rings=6, tohum=6)
    p, n = on(-0.02, 0.792); kume(bm, p, n, 0.012, 2, 0, tohum=7)
    p, n = on(0.004, 0.858); topak(bm, p, n, 0.007, 0.8, 0.2, mi=1, segs=8, rings=6, tohum=9)
    return tek_nesne("Camur_Yuz", bm, [m_islak, m_kuru])

def k_camur_el():
    m_islak = make_mat("Kaza_CamurIslak", (0.073, 0.033, 0.012), 0.40, coat=0.25)
    m_kuru  = make_mat("Kaza_CamurKuru",  (0.147, 0.078, 0.030), 0.9)
    bm = bmesh.new()
    eli = kemik_pos('RightHand').lerp(kemik_pos('RightHandMiddle1'), 0.5)
    # elin cevresine isin: avucu ve el sirtini saran camur, bilekte kurumus halka topaklar
    for i, y in enumerate([(0, -1, 0), (-1, -0.3, 0.1), (0.4, -0.6, -0.5), (-0.5, 0.2, -0.6), (0.2, 0.8, 0.0)]):
        p, n = yuzey(y, eli, 0.25); kume(bm, p, n, 0.016, 2, 0 if i % 2 == 0 else 1, tohum=50 + i, basik=0.7)
    bil = kemik_pos('RightHand')
    for i in range(6):
        a = 2 * math.pi * i / 6
        p, n = yuzey((math.cos(a), math.sin(a), 0.25), bil + Vector((0, 0, 0.02)), 0.25)
        topak(bm, p, n, 0.012, 0.7, 0.25, mi=1, segs=8, rings=6, tohum=70 + i)
    # parmak ucundan sarkan damla
    uc = kemik_pos('RightHandMiddle1')
    p, n = yuzey((0, 0, -1), uc + Vector((0, -0.01, 0)), 0.25)
    topak(bm, p + Vector((0, 0, -0.006)), Vector((0, 0, -1)), 0.010, 1.2, 0.1, mi=0, segs=10, rings=6)
    return tek_nesne("Camur_El", bm, [m_islak, m_kuru])

# ============ 2. BUHAR: basin ustunde kivrilan yumusak buhar bulutu ============
def k_buhar():
    m_buhar = make_mat("Kaza_Buhar", (0.93, 0.93, 0.91), 0.65)
    bm = bmesh.new()
    tp, _ = yuzey((0, 0, 1))
    # sacin ustunde cikis halkasi (kucuk yumusak toplar)
    for i in range(5):
        a = 2 * math.pi * i / 5 + 0.3
        p, n = yuzey((math.cos(a) * 0.4, math.sin(a) * 0.4, 1.0))
        topak(bm, p + n * 0.012, n, 0.022, 0.85, 0.08, 0, 12, 8, tohum=80 + i, yapis=False)
    # S kivrimiyla yukselen ince kol (alttan yukari kalinlasir)
    kol = [(0.00, 0.000, 0.030, 0.020), (0.022, 0.00, 0.055, 0.022), (0.030, 0.0, 0.082, 0.024),
           (0.012, 0.0, 0.108, 0.026), (-0.018, 0.0, 0.130, 0.028)]
    for i, (x, y, z, r) in enumerate(kol):
        topak(bm, tp + Vector((x, y, z)), Vector((0, 0, 1)), r, 0.92, 0.08, 0, 14, 9, tohum=i, yapis=False)
    # tepede kabarik bulut: yatay oval kume, kivrik ucu yana kacar
    bulut = [(-0.02, 0.0, 0.165, 0.046), (0.035, 0.01, 0.170, 0.040), (-0.065, -0.005, 0.160, 0.034),
             (0.005, -0.03, 0.190, 0.036), (0.0, 0.03, 0.188, 0.034), (-0.04, 0.0, 0.200, 0.030),
             (0.07, 0.0, 0.158, 0.026), (0.095, 0.0, 0.142, 0.018), (0.108, 0.0, 0.124, 0.012)]
    for i, (x, y, z, r) in enumerate(bulut):
        topak(bm, tp + Vector((x, y, z)), Vector((0, 0, 1)), r, 0.88, 0.08, 0, 14, 9, tohum=20 + i, yapis=False)
    return tek_nesne("Buhar_Bulut", bm, [m_buhar])

# ============ 3. SIGORTA: elektrik carpmis kavrulmus sac tutamlari + is topaklari + kivilcim ============
def zikzak_tutam(bm, kok, normal, boy, kal, mi, tohum):
    """Koke kalin, ucu sivri, zikzak kirilan sac tutami (koni zinciri)."""
    rnd = random.Random(tohum)
    t, b, n = taban(normal)
    pts = [kok - n * 0.01]
    adim = 4
    for i in range(1, adim + 1):
        s = 1 if i % 2 else -1
        pts.append(kok + n * boy * i / adim + (t * s * rnd.uniform(0.25, 0.4) + b * rnd.uniform(-0.15, 0.15)) * boy / adim)
    segs = 6
    rings = []
    for i, p in enumerate(pts):
        r = kal * (1 - i / (len(pts))) + 0.0008
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        tt, bb, _ = taban(d)
        rings.append([bm.verts.new(p + (tt * math.cos(2 * math.pi * k / segs) + bb * math.sin(2 * math.pi * k / segs)) * r) for k in range(segs)])
    uc = bm.verts.new(pts[-1] + (pts[-1] - pts[-2]).normalized() * kal * 1.2)
    yeni = [v for rg in rings for v in rg] + [uc]
    for i in range(len(rings) - 1):
        for k in range(segs):
            bm.faces.new((rings[i][k], rings[i][(k + 1) % segs], rings[i + 1][(k + 1) % segs], rings[i + 1][k]))
    for k in range(segs):
        bm.faces.new((rings[-1][k], rings[-1][(k + 1) % segs], uc))
    _malzeme_ata(bm, yeni, mi)

def simsek(bm, a, b, kal, mi):
    """Kucuk zikzak kivilcim cizgisi (3 kirik), kalin kutu zinciri."""
    a, b = Vector(a), Vector(b)
    d = b - a; t, bb, n = taban(d)
    pts = [a, a + d * 0.4 + t * d.length * 0.22, a + d * 0.55 - t * d.length * 0.18, b]
    yeni = []
    for p, q in zip(pts, pts[1:]):
        res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=6, radius1=kal, radius2=kal * 0.8, depth=(q - p).length + kal)
        R = (q - p).to_track_quat('Z', 'Y').to_matrix().to_4x4()
        bmesh.ops.transform(bm, matrix=R, verts=res['verts'])
        bmesh.ops.translate(bm, vec=(p + q) * 0.5, verts=res['verts'])
        yeni += res['verts']
    _malzeme_ata(bm, yeni, mi)

def k_sigorta():
    m_kavruk = make_mat("Kaza_SacKavruk", (0.017, 0.012, 0.010), 0.95)
    m_is     = make_mat("Kaza_Is",        (0.010, 0.009, 0.009), 0.97)
    m_kivil  = make_mat("Kaza_Kivilcim",  (0.89, 0.45, 0.04), 0.5)
    bm = bmesh.new()
    rnd = random.Random(9)
    # sacin tepesinden her yone diken diken kavrulmus tutamlar
    for i in range(20):
        a = 2 * math.pi * i / 20 + rnd.uniform(-0.15, 0.15)
        el = rnd.uniform(0.35, 0.95)
        y = (math.cos(a) * (1 - el * 0.6), math.sin(a) * (1 - el * 0.6) + 0.15, el)
        p, n = yuzey(y)
        if n.y < -0.6 and p.z < 0.97: continue  # yuzun onune tutam yok
        zikzak_tutam(bm, p, (n + Vector((0, 0, 0.6))).normalized(), rnd.uniform(0.05, 0.08), rnd.uniform(0.007, 0.010), 0, 100 + i)
    # yanaklarda, burunda, alnda is topaklari (kabarik, duzensiz kurum)
    for i, (x, z, r) in enumerate([(-0.055, 0.838, 0.015), (0.055, 0.842, 0.013), (0.002, 0.857, 0.008), (0.04, 0.952, 0.013)]):
        p, n = on(x, z); kume(bm, p, n, r, 3, 1, tohum=200 + i, basik=0.45)
    # basin cevresinde 3 kucuk kivilcim (havada sabit, basa bagli)
    for (a, b) in [((-0.16, -0.02, 1.07), (-0.22, -0.04, 1.00)), ((0.17, -0.05, 1.09), (0.23, -0.02, 1.02)), ((0.05, 0.10, 1.13), (0.10, 0.14, 1.08))]:
        simsek(bm, a, b, 0.0055, 2)
    return tek_nesne("Sigorta_Sac", bm, [m_kavruk, m_is, m_kivil])

def yakin(out_png):
    sc = bpy.context.scene; cam = sc.camera
    sc.render.resolution_x = 520; sc.render.resolution_y = 520
    c = Vector((0, -0.02, 0.97))
    for tag, d in [("on", Vector((0, -1, 0.1))), ("capraz", Vector((-0.75, -0.8, 0.3)))]:
        cam.location = c + d.normalized() * 0.9
        cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
        sc.render.filepath = out_png.replace(".png", "_" + tag + ".png")
        bpy.ops.render.render(write_still=True)

def temizle():
    for o in list(bpy.data.objects):
        if o.name.split('.')[0] in ("Camur_Yuz", "Camur_El", "Buhar_Bulut", "Sigorta_Sac", "Cam", "L"):
            bpy.data.objects.remove(o, do_unlink=True)

ISLER = [
    ("camur", lambda: [k_camur_yuz(), k_camur_el()], [("Kaza_Camur_Yuz.fbx", 0, "Head"), ("Kaza_Camur_El.fbx", 1, "RightHand")], "kaza_a3_01_camur.png"),
    ("buhar", lambda: [k_buhar()], [("Kaza_Buhar_Bulut.fbx", 0, "Head")], "kaza_a3_02_buhar.png"),
    ("sigorta", lambda: [k_sigorta()], [("Kaza_Sigorta_Sac.fbx", 0, "Head")], "kaza_a3_03_sigorta.png"),
]
sec = [a for a in _args if a != "onizle"]
for ad, kur, ciktilar, png in ISLER:
    if sec and ad not in sec: continue
    temizle()
    objs = kur()
    for o in objs: print(f"[A3] {o.name}: {len(o.data.vertices)} kose, {sum(len(p.vertices) - 2 for p in o.data.polygons)} ucgen")
    render_4aci(os.path.join(PREV_DIR, png))
    yakin(os.path.join(PREV_DIR, png.replace(".png", "_yakin.png")))
    if not SADECE_ONIZLE:
        for fbx, i, kemik in ciktilar:
            o = objs[i]
            # Unity'de bind pozuyla (SkinnedMeshRenderer.bindposes) yerlesir: model dinlenme (T) pozundaki koordinatlara geri alinir.
            # Bas kemigi pozlamada donmediginden yalniz el modelleri degisir.
            arm = bpy.data.objects['Object_132']; pb = arm.pose.bones[kemik]
            D = arm.matrix_world @ pb.matrix @ pb.bone.matrix_local.inverted() @ arm.matrix_world.inverted()
            o.data.transform(D.inverted()); o.data.update()
            export_fbx([o], fbx, arm.matrix_world @ pb.bone.head_local)
print("A3 TAMAM")
