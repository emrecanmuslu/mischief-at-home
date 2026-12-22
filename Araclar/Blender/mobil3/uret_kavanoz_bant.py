# -*- coding: utf-8 -*-
# Kurabiye kavanozu (Seviye 9/15/16 MtfKavanoz), yerde devrik kavanoz (Seviye 15 delil), koli bandi rulosu ve kivrilabilir bant
# seridi (Seviye 16 bantlama A: capraz iki serit, Tasarim/UI_Taslaklar/tur13/bantlama.html). 2026-12-22.
# Calistir: "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python Araclar/Blender/mobil3/uret_kavanoz_bant.py
import bpy, bmesh, math, os, sys, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector, Matrix
import ortak as o_
from ortak import kutu, silindir, kure, torna, boru, nesne, malz

CAM_R = (0.80, 0.90, 0.90); KURABIYE_R = (0.82, 0.55, 0.30); KIRMIZI = (0.82, 0.30, 0.25); KREM = (0.96, 0.90, 0.75); CIKOLATA = (0.32, 0.20, 0.14)
BANT_R = (0.66, 0.45, 0.24); KARTON_R = (0.72, 0.58, 0.40); KESICI_R = (0.96, 0.58, 0.22); METAL = (0.78, 0.78, 0.80)

# ----------------------------------------------------------------- kavanoz olculeri (eski: 0,092 yaricap, 0,306 boy -> ayni zarf)
CAM_DIS = [(0, 0.006), (0.068, 0.0), (0.089, 0.008), (0.092, 0.024), (0.092, 0.182), (0.088, 0.200), (0.078, 0.215), (0.066, 0.227), (0.064, 0.234),
           (0.064, 0.263), (0.0605, 0.2672)]
CAM_IC = [(0.0585, 0.2655), (0.0585, 0.233), (0.0835, 0.201), (0.0875, 0.183), (0.0875, 0.028), (0.080, 0.017), (0, 0.016)]
KAPAK_Z0 = 0.236
KAPAK = [(0.0676, 0.236), (0.0738, 0.236), (0.0748, 0.2395), (0.0748, 0.2655), (0.0728, 0.2712), (0.062, 0.2762), (0.035, 0.2797), (0, 0.2807),
         (0, 0.2767), (0.035, 0.2757), (0.060, 0.2722), (0.0676, 0.2685)]
TEPE = [(0, 0.2795), (0.012, 0.2795), (0.0105, 0.2850), (0.0165, 0.2905), (0.0172, 0.2960), (0.0130, 0.3010), (0, 0.3022)]
DILIM = 22

def kurabiye_bm(bm, c, rot, r=0.031, h=0.013, dilim=12, yarim=False):
    prof = [(0, 0), (r * 0.84, 0), (r, h * 0.32), (r * 0.96, h * 0.72), (r * 0.70, h * 0.96), (0, h)]
    if not yarim:
        torna(bm, prof, dilim, c=c, rot=rot); return
    # yarim kurabiye: 180 derece torna + duz kirik yuz
    R = o_._R(rot); c = Vector(c); hal = []
    n = dilim // 2
    for rr, z in prof:
        if rr <= 1e-7: hal.append([bm.verts.new(c + R @ Vector((0, 0, z)))] * (n + 1))
        else: hal.append([bm.verts.new(c + R @ Vector((rr * math.cos(math.pi * i / n), rr * math.sin(math.pi * i / n), z))) for i in range(n + 1)])
    for a, b in zip(hal, hal[1:]):
        for i in range(n):
            q = [a[i], a[i + 1], b[i + 1], b[i]]; u = []
            for v in q:
                if v not in u: u.append(v)
            if len(u) >= 3: bm.faces.new(u)
    kirik = [h_[0] for h_ in hal] + [h_[-1] for h_ in reversed(hal)]
    u = []
    for v in kirik:
        if v not in u: u.append(v)
    bm.faces.new(u)

def cikolata_bm(bm, c, n=3, r=0.022, z=0.0125, tohum=1, rot=(0, 0, 0)):
    rnd = random.Random(tohum); R = o_._R(rot)
    for i in range(n):
        a = 2 * math.pi * i / n + rnd.uniform(-0.5, 0.5); d = r * rnd.uniform(0.25, 0.75)
        p = Vector((math.cos(a) * d, math.sin(a) * d, z))
        kure(bm, Vector(c) + R @ p, 0.0042, sc=(1, 1, 0.65), dilim=6, kat=3, rot=rot)

# kurabiyeler: baslangic (ustte, bos yerde) + donus; dusur() her birini cama / oncekilere degene dek asagi indirir (ic ice gecme yok)
KURABIYE_YER = [
    ((-0.024, 0.016, 0.10), (2, -1, 0)),
    ((0.030, -0.014, 0.13), (-4, 9, 30)),
    ((0.006, 0.030, 0.16), (18, 6, 70)),
    ((-0.020, -0.028, 0.19), (-14, -22, 10)),
    ((0.018, 0.010, 0.22), (-12, 28, 120)),
]

def dusur(bas, rot, yon, engeller, adim=0.0006, maks=0.3):
    from mathutils.bvhtree import BVHTree
    p = Vector(bas); onceki = None; yon = Vector(yon).normalized()
    for _ in range(int(maks / adim)):
        b = bmesh.new(); kurabiye_bm(b, p, rot); t = BVHTree.FromBMesh(b); b.free()
        if any(t.overlap(e) for e in engeller):
            return onceki if onceki is not None else tuple(p)
        onceki = tuple(p); p = p + yon * adim
    return onceki

def cam_bvh():
    from mathutils.bvhtree import BVHTree
    b = bmesh.new(); torna(b, CAM_DIS + CAM_IC, DILIM); t = BVHTree.FromBMesh(b); b.free(); return t

def yerlestir(liste, yon=(0, 0, -1)):
    from mathutils.bvhtree import BVHTree
    eng = [cam_bvh()]; sonuc = []
    for bas, rot in liste:
        c = dusur(bas, rot, yon, eng); sonuc.append((c, rot))
        b = bmesh.new(); kurabiye_bm(b, c, rot); eng.append(BVHTree.FromBMesh(b)); b.free()
    return sonuc

def kavanoz_parcalari(dolu=True, kurabiye_yer=None):
    m_cam = malz("Cam", CAM_R, 0.05, 0.0, 0.35); m_kur = malz("Kurabiye", KURABIYE_R, 0.8); m_kir = malz("KapakKirmizi", KIRMIZI, 0.45)
    m_et = malz("Etiket", KREM, 0.7); m_cik = malz("Cikolata", CIKOLATA, 0.6)
    bm = bmesh.new(); torna(bm, CAM_DIS + CAM_IC, DILIM)
    # vida disi: boyunda 1,6 tur helis, uclari incelen (kapali) boru
    pts, rr = [], []
    n = 26
    for i in range(n + 1):
        t = i / n; a = 2 * math.pi * 1.6 * t - math.pi / 2
        pts.append((0.0646 * math.cos(a), 0.0646 * math.sin(a), 0.2405 + 0.0175 * t)); rr.append(0.0019 * min(1.0, 5 * t, 5 * (1 - t)))
    boru(bm, pts, rr, 4)
    cam = nesne("Cam", bm, m_cam)
    # etiket: on yuzde kivrik ince levha (camin 0,3 mm disinda)
    bm = bmesh.new(); a0, a1, z0, z1, n = math.radians(-128), math.radians(-52), 0.084, 0.148, 10
    dis = [[bm.verts.new((r * math.cos(a0 + (a1 - a0) * i / n), r * math.sin(a0 + (a1 - a0) * i / n), z)) for i in range(n + 1)] for r, z in ((0.0923, z0), (0.0923, z1), (0.0935, z1), (0.0935, z0))]
    for k in range(4):
        A, B = dis[k], dis[(k + 1) % 4]
        for i in range(n): bm.faces.new((A[i], A[i + 1], B[i + 1], B[i]))
    bm.faces.new([d[0] for d in dis]); bm.faces.new([d[-1] for d in reversed(dis)])
    nesne("Etiket", bm, m_et)
    bm = bmesh.new(); kurabiye_bm(bm, (0, -0.0935, 0.116), (90, 0, 0), r=0.017, h=0.0035, dilim=10)
    nesne("EtiketResim", bm, m_kur)
    bm = bmesh.new(); cikolata_bm(bm, (0, -0.0968, 0.116), 3, 0.011, 0.0, 7, rot=(90, 0, 0))
    nesne("EtiketNokta", bm, m_cik)
    if dolu:
        liste = kurabiye_yer or yerlestir(KURABIYE_YER); ayri = []
        bm = bmesh.new(); bmc = bmesh.new()
        for k, (c, r) in enumerate(liste):
            kurabiye_bm(bm, c, r); b1 = bmesh.new(); kurabiye_bm(b1, c, r); ayri.append(b1)
            if k >= len(liste) - (2 if kurabiye_yer is None else 0): cikolata_bm(bmc, c, 3, 0.022, 0.0125, k, rot=r)
        u = o_.ic_cakisma([("Kurabiye", ayri)])
        if u: print("[UYARI] kurabiye kesisiyor:", u)
        for b1 in ayri: b1.free()
        nesne("Kurabiye", bm, m_kur)
        if len(bmc.verts): nesne("Cikolata", bmc, m_cik)
        else: bmc.free()
    # kapak (pivot: kapak alt kenari ortasi) + cocuklari
    bm = bmesh.new(); torna(bm, KAPAK, DILIM, kapali=True)
    kp = nesne("Kapak", bm, m_kir, pivot=(0, 0, KAPAK_Z0))
    bm = bmesh.new()
    for i in range(14):
        a = 2 * math.pi * (i + 0.5) / 14
        kutu(bm, (0.0756 * math.cos(a), 0.0756 * math.sin(a), 0.2525), (0.0028, 0.0034, 0.0215), rot=(0, 0, math.degrees(a)))
    nesne("Dis", bm, malz("KapakKoyu", tuple(c * 0.88 for c in KIRMIZI), 0.5), pivot=(0, 0, KAPAK_Z0), ebeveyn=kp)
    bm = bmesh.new(); torna(bm, TEPE, 12)
    nesne("Tepe", bm, m_kir, pivot=(0, 0, KAPAK_Z0), ebeveyn=kp)
    return cam, kp

def kavanoz():
    kavanoz_parcalari(True)

def kavanoz_devrik():
    """Seviye 15: kavanoz yan yatmis, kapak yanda, kurabiyelerin cogu disarida + kirintilar. Pivot: zemin, duzenin ortasi.
    Ucgen butcesi icin cam/kapak 20 dilim (dik kavanoz 22)."""
    global DILIM
    DILIM = 20
    try: _devrik()
    finally: DILIM = 22

def _devrik():
    # yatik kavanozun alt duvari (kavanoz yerelinde asagi yon): Rz(55) @ Ry(-90) @ (0,0,-1)
    dl = Vector((math.cos(math.radians(55)), math.sin(math.radians(55)), 0))
    bas = []
    for z, don, kay in ((0.05, 0, 0.0), (0.118, 35, 0.012)):
        e = (-dl).to_track_quat('Z', 'Y').to_euler(); e.rotate_axis('Z', math.radians(don))
        c = dl * 0.02 + Vector((-dl.y, dl.x, 0)) * kay + Vector((0, 0, z))
        bas.append((tuple(c), tuple(math.degrees(x) for x in e)))
    icerde = yerlestir(bas, tuple(dl))
    cam, kp = kavanoz_parcalari(True, icerde)
    jar = [o for o in bpy.context.scene.objects if o.type == 'MESH' and o.name not in ("Kapak", "Dis", "Tepe")]
    # yat: kavanoz ekseni +X (agiz saga), -Y'deki etiket yukari-one baksin diye eksen etrafinda cevir; sonra Z'de -28 derece
    M = Matrix.Translation((-0.09, 0.03, 0.0915)) @ Matrix.Rotation(math.radians(-28), 4, 'Z') @ Matrix.Rotation(math.radians(90), 4, 'Y') @ Matrix.Rotation(math.radians(-55), 4, 'Z')
    for o in jar:
        o.data.transform(M @ Matrix.Translation(o.location)); o.location = (0, 0, 0)
    # kapak: agzin onunde yerde, hafif egik
    kp.location = (0.33, -0.04, 0.0); kp.rotation_euler = (0, 0, math.radians(25))
    m_kur = bpy.data.materials["Kurabiye"]; m_cik = bpy.data.materials["Cikolata"]
    bm = bmesh.new(); bmc = bmesh.new()
    disari = [((0.22, -0.20, 0.0), (0, 0, 10)), ((0.06, -0.19, 0.0), (0, 0, 40)), ((0.37, -0.17, 0.0), (0, 0, 70))]
    dolu_yer = [((0.33, -0.04), 0.085), ((0.22, -0.20), 0.036), ((0.06, -0.19), 0.036), ((0.37, -0.17), 0.036), ((-0.02, -0.215), 0.036)]
    eksen0, eksen1 = Vector((-0.09, 0.03)), Vector((-0.09, 0.03)) + Vector((math.cos(math.radians(-28)), math.sin(math.radians(-28)))) * 0.27
    for k, (c, r) in enumerate(disari):
        kurabiye_bm(bm, c, r); cikolata_bm(bmc, c, 2, 0.02, 0.0125, 20 + k, rot=r)
    kurabiye_bm(bm, (-0.02, -0.215, 0.0), (0, 0, 200), yarim=True)        # isirilmis yarim kurabiye
    nesne("KurabiyeDis", bm, m_kur); nesne("CikolataDis", bmc, m_cik)
    # kirintilar: duzensiz kucuk parcalar (disk degil)
    rnd = random.Random(15); bm = bmesh.new()
    def bos(x, y, s):
        p = Vector((x, y))
        for c, r in dolu_yer:
            if (p - Vector(c)).length < r + s + 0.004: return False
        t = max(0.0, min(1.0, (p - eksen0).dot(eksen1 - eksen0) / (eksen1 - eksen0).length_squared))
        return (p - (eksen0 + (eksen1 - eksen0) * t)).length > 0.098 + s
    konan = 0
    while konan < 12:
        x, y = rnd.uniform(0.0, 0.45), rnd.uniform(-0.27, 0.06); s = rnd.uniform(0.004, 0.009)
        if not bos(x, y, s): continue
        dolu_yer.append(((x, y), s)); konan += 1
        res = bmesh.ops.create_icosphere(bm, subdivisions=1, radius=s)
        for v in res['verts']:
            v.co = Vector((x + v.co.x * rnd.uniform(0.7, 1.3), y + v.co.y * rnd.uniform(0.7, 1.3), s * 0.55 + v.co.z * 0.6))
    nesne("Kirinti", bm, m_kur)

# ----------------------------------------------------------------- serit (koli bandi ucu ve bant seridi)
def serit(bm, P, N, B, gen, kal, K=13, dis_bas=0.0, dis_son=0.0, uv=True):
    """P: merkez cizgisi, N: yuz normali, B: genislik yonu (nokta basina birim). Uclar dis (zikzak) derinligi dis_bas/son.
    Kapali ince kati: ust + alt yuz, yan ve uc duvarlari. UV: u boy (0..1), v en (0..1)."""
    n = len(P); L = [0.0]
    for i in range(1, n): L.append(L[-1] + (Vector(P[i]) - Vector(P[i - 1])).length)
    T = [(Vector(P[min(i + 1, n - 1)]) - Vector(P[max(i - 1, 0)])).normalized() for i in range(n)]
    ust, alt, uvd = [], [], {}
    for i in range(n):
        ru, ra = [], []
        for j in range(K):
            v = j / (K - 1)
            p = Vector(P[i]) + Vector(B[i]) * (v - 0.5) * gen
            if i == 0 and dis_bas and j % 2 == 0: p -= T[i] * dis_bas
            if i == n - 1 and dis_son and j % 2 == 0: p += T[i] * dis_son
            a = bm.verts.new(p + Vector(N[i]) * kal / 2); b = bm.verts.new(p - Vector(N[i]) * kal / 2)
            uvd[a] = uvd[b] = (L[i] / L[-1], v); ru.append(a); ra.append(b)
        ust.append(ru); alt.append(ra)
    tt = Vector(P[1]) - Vector(P[0]); ters_sarim = tt.cross(Vector(B[0])).dot(Vector(N[0])) < 0
    yuzler = []
    for i in range(n - 1):
        for j in range(K - 1):
            yuzler.append(bm.faces.new((ust[i][j], ust[i + 1][j], ust[i + 1][j + 1], ust[i][j + 1])))
            yuzler.append(bm.faces.new((alt[i][j + 1], alt[i + 1][j + 1], alt[i + 1][j], alt[i][j])))
        for j, ters in ((0, False), (K - 1, True)):
            q = (ust[i][j], alt[i][j], alt[i + 1][j], ust[i + 1][j])
            yuzler.append(bm.faces.new(tuple(reversed(q)) if ters else q))
    for i, ters in ((0, False), (n - 1, True)):
        for j in range(K - 1):
            q = (ust[i][j], ust[i][j + 1], alt[i][j + 1], alt[i][j])
            yuzler.append(bm.faces.new(tuple(reversed(q)) if ters else q))
    if ters_sarim: bmesh.ops.reverse_faces(bm, faces=yuzler)
    if uv:
        lay = bm.loops.layers.uv.verify()
        for f in yuzler:
            for l in f.loops: l[lay].uv = uvd[l.vert]

SERIT_L, SERIT_W, SERIT_KAL = 0.32, 0.048, 0.0005

def bant_seridi():
    """Duz serit: boy X (-L/2..L/2), en Y, yapiskan yuz -Z; 32 boy x 12 en bolme, uclar disli. Pivot ortada."""
    n = 33; P = [(-SERIT_L / 2 + SERIT_L * i / (n - 1), 0, 0) for i in range(n)]
    bm = bmesh.new(); serit(bm, P, [(0, 0, 1)] * n, [(0, 1, 0)] * n, SERIT_W, SERIT_KAL, 13, 0.0035, 0.0035)
    nesne("BantSeridi", bm, malz("Bant", BANT_R, 0.25, 0.0, 0.85), normal_duzelt=False)

def koli_bandi():
    m_kar = malz("Karton", KARTON_R, 0.9); m_bant = malz("Bant", BANT_R, 0.3); m_kes = malz("Kesici", KESICI_R, 0.45); m_met = malz("Metal", METAL, 0.3, 0.9)
    z0 = 0.003   # alt kol kalinligi kadar yukarida
    bm = bmesh.new(); torna(bm, [(0.0305, z0), (0.0362, z0), (0.0362, z0 + 0.0505), (0.0305, z0 + 0.0505)], 32, kapali=True)
    nesne("Karton", bm, m_kar)
    bm = bmesh.new(); torna(bm, [(0.0362, z0 + 0.0015), (0.0574, z0 + 0.0015), (0.0586, z0 + 0.003), (0.0586, z0 + 0.0475), (0.0574, z0 + 0.049), (0.0362, z0 + 0.049)], 32, kapali=True)
    nesne("Bant", bm, m_bant)
    # uc: rulonun yuzunde -25 dereceden -95 dereceye sarili, -95'te kesicinin altindan teget cikar, ucu disli
    P, N, B = [], [], []
    for i in range(9):
        a = math.radians(-25 - 70 * i / 8); r = 0.0590
        P.append((0.0593 * math.cos(a), 0.0593 * math.sin(a), z0 + 0.02525)); N.append((math.cos(a), math.sin(a), 0)); B.append((0, 0, 1))
    a = math.radians(-95); t = Vector((math.sin(a), -math.cos(a), 0)); nr = Vector((math.cos(a), math.sin(a), 0))
    for k in range(1, 6):
        d = 0.0055 * k; P.append(tuple(Vector(P[8]) + t * d + nr * (0.00035 * k * k))); nn = (nr - t * 0.07 * k).normalized(); N.append(tuple(nn)); B.append((0, 0, 1))
    bm = bmesh.new(); serit(bm, P, N, B, 0.0472, 0.0005, 9, 0.0, 0.0028)
    nesne("Uc", bm, m_bant, normal_duzelt=False)
    # takma kesici: iki kol (karton deligine kanca), kavisli koruyucu, disli metal agiz
    bm = bmesh.new(); ak = math.radians(-80)
    yon = Vector((math.cos(ak), math.sin(ak), 0))
    for zz, f in ((z0 + 0.0505 + 0.0017, 1), (z0 - 0.0017, -1)):
        merkez = yon * 0.0465
        kutu(bm, (merkez.x, merkez.y, zz), (0.034, 0.016, 0.003), pah=0.0012, kose=1, rot=(0, 0, math.degrees(ak)))
        kanca = yon * 0.0284
        kutu(bm, (kanca.x, kanca.y, zz - f * 0.006), (0.0022, 0.014, 0.012), pah=0.0008, kose=1, rot=(0, 0, math.degrees(ak)))
    # koruyucu kavisli levha: -65..-95 derece, r 0.0606..0.0636
    n = 6; hal = []
    for r in (0.0606, 0.0636):
        hal.append([[bm.verts.new((r * math.cos(math.radians(-65 - 30 * i / n)), r * math.sin(math.radians(-65 - 30 * i / n)), z)) for i in range(n + 1)] for z in (z0 - 0.003, z0 + 0.0535)])
    (ia, ib), (da, db) = hal
    for i in range(n):
        bm.faces.new((ia[i], ia[i + 1], ib[i + 1], ib[i])); bm.faces.new((da[i + 1], da[i], db[i], db[i + 1]))
        bm.faces.new((ia[i + 1], ia[i], da[i], da[i + 1])); bm.faces.new((ib[i], ib[i + 1], db[i + 1], db[i]))
    for k in (0, n): bm.faces.new((ia[k], ib[k], db[k], da[k]) if k == 0 else (ia[k], da[k], db[k], ib[k]))
    nesne("Kesici", bm, m_kes)
    # disler: -95 derece kenarinda, teget yonde 2,5 mm cikintili testere (7 dis)
    bm = bmesh.new(); a = math.radians(-95); c = Vector((0.0621 * math.cos(a), 0.0621 * math.sin(a), 0)); t = Vector((math.sin(a), -math.cos(a), 0)); nr = Vector((math.cos(a), math.sin(a), 0))
    zs = [z0 - 0.002 + (0.0545 + 0.0005) * i / 14 for i in range(15)]
    on = [c + Vector((0, 0, z)) + t * (0.0028 if i % 2 == 1 else 0.0) for i, z in enumerate(zs)]
    arka = [c + Vector((0, 0, z)) - t * 0.002 for z in zs]
    dv = [[bm.verts.new(p + nr * w) for p in on] + [bm.verts.new(p + nr * w) for p in reversed(arka)] for w in (-0.0011, 0.0011)]
    bm.faces.new(dv[0]); bm.faces.new(list(reversed(dv[1])))
    m = len(dv[0])
    for i in range(m): bm.faces.new((dv[0][i], dv[1][i], dv[1][(i + 1) % m], dv[0][(i + 1) % m]))
    nesne("KesiciDis", bm, m_met)

# ----------------------------------------------------------------- onizleme: kavanoz + capraz iki serit (A secenegi)
def _ust_profil():
    pts = sorted([(r, z) for r, z in KAPAK[:8]] + [(r, z) for r, z in TEPE], key=lambda p: p[0])
    def z_at(r):
        best = 0.0
        for (r0, z0), (r1, z1) in zip(pts, pts[1:]):
            if r0 <= r <= r1 and r1 > r0: best = max(best, z0 + (z1 - z0) * (r - r0) / (r1 - r0))
            if abs(r - r0) < 1e-6: best = max(best, z0)
        return best
    return z_at

def bantli_serit(aci, kat, ad):
    """Duz serit kapagin ustune gerilir: tepe topuzunun ustunden kenara dogru gergin (cadir), kenardan asagi kivrilir."""
    z_at = _ust_profil(); R = 0.0748; ek = 0.0009 + kat * 0.0007
    d = Vector((math.cos(math.radians(aci)), math.sin(math.radians(aci)), 0)); w = Vector((-d.y, d.x, 0))
    z_tepe, r_tepe, z_kenar = 0.3022 + ek, 0.011, 0.2712 + ek
    n = 45; P, N, B = [], [], []
    for i in range(n):
        s_ = -SERIT_L * 0.42 + SERIT_L * 0.84 * i / (n - 1); r = abs(s_); sg = 1 if s_ >= 0 else -1
        if r <= R:
            z = z_tepe if r <= r_tepe else z_tepe + (z_kenar - z_tepe) * (r - r_tepe) / (R - r_tepe)
            z = max(z, z_at(r) + ek)
            P.append(tuple(d * s_ + Vector((0, 0, z)))); N.append((0, 0, 1))
        else:
            dz = r - R; kv = min(1.0, dz / 0.006)          # kenarda 6 mm'de yumusak kivrim
            nn = (Vector((0, 0, 1)) * (1 - kv) + d * sg * kv).normalized()
            P.append(tuple(d * sg * (R + ek * kv) + Vector((0, 0, z_kenar - dz)))); N.append(tuple(nn))
        B.append(tuple(w))
    bm = bmesh.new(); serit(bm, P, N, B, SERIT_W, SERIT_KAL, 13, 0.0035, 0.0035)
    nesne(ad, bm, malz("Bant", BANT_R, 0.25, 0.0, 0.85), normal_duzelt=False)

def eski(ad):
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(o_.BURA, "..", "..", "..", "Assets", "_Oyun", "Modeller", "Esya", ad + ".fbx"))
    yeni = [o for o in bpy.data.objects if o not in once and o.type == 'MESH']
    renk = {"Cam": (CAM_R, 0.35), "Kurabiye": (KURABIYE_R, 1), "Kapak": (KIRMIZI, 1), "Dis": (tuple(c * 0.88 for c in KIRMIZI), 1), "Tepe": (KIRMIZI, 1),
            "Etiket": (KREM, 1), "Karton": (KARTON_R, 1), "Bant": ((0.96, 0.58, 0.22), 1), "Uc": ((0.96, 0.6, 0.23), 1)}
    for o in yeni:
        k = o.name.split('.')[0]; rr, al = renk.get(k, ((0.8, 0.8, 0.8), 1))
        o.data.materials.clear(); o.data.materials.append(malz("Eski" + k, rr, 0.5, 0.0, al))
    return yeni

if __name__ == "__main__":
    UC = ("34", (0.75, -1.0, 0.55)); ON = ("on", (0.0, -1.0, 0.12))
    sonuc = {}
    for ad, fn, gor, uz in (("Kavanoz", kavanoz, [UC, ON], 1.0), ("Kavanoz_Devrik", kavanoz_devrik, [UC, ("ust", (0.25, -0.6, 1.0))], 0.95),
                            ("KoliBandi", koli_bandi, [UC, ("on", (0.0, -1.0, 0.35))], 1.0), ("BantSeridi", bant_seridi, [("34", (0.6, -1.0, 0.7))], 0.75)):
        o_.temizle(); fn(); sonuc[ad] = o_.disa_aktar(ad)
        objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
        print("[CAKISMA]", ad, o_.cakisma(objs))
        o_.render(os.path.join(o_.ONIZLEME, ad), gor, uzak_carpan=uz)
    # Seviye 16 onizlemesi: kavanoz + capraz iki serit (A)
    o_.temizle(); kavanoz(); bantli_serit(35, 0, "BantSeridi"); bantli_serit(-55, 1, "BantSeridi")
    o_.render(os.path.join(o_.ONIZLEME, "Kavanoz_Bantli"), [("34", (0.6, -1.0, 0.9)), ("ust", (0.1, -0.35, 1.0))], uzak_carpan=0.9)
    # eski modeller
    for ad in ("Kavanoz", "KoliBandi"):
        o_.temizle(); objs = eski(ad)
        o_.render(os.path.join(o_.ONIZLEME, "Eski_" + ad), [UC, ON], odak=objs)
    # kaynak .blend
    o_.temizle(); x = 0.0
    for ad, fn in (("Kavanoz", kavanoz), ("Kavanoz_Devrik", kavanoz_devrik), ("KoliBandi", koli_bandi), ("BantSeridi", bant_seridi)):
        once = set(bpy.data.objects); fn(); yeni = [o for o in bpy.data.objects if o not in once]
        o_.koleksiyona_al(ad, yeni, (x, 0, 0)); x += 0.6
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(o_.BURA, "kavanoz_bant.blend"))
    for ad, (t, s) in sonuc.items(): print(f"[OZET] {ad}: {t} ucgen, sorun {s}")
