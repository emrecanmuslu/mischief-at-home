# Dunya 2 — D2_ZimparaMakinesi (2026-12-28): atolye tezgahinda duran, fise takili, elle tutulan titresimli (avuc) zimpara makinesi.
# v2 (2026-12-28): Kagit, Taban, Kelepce (metal), Govde (hardal), Havalandirma (koyu yariklar), Sap (kaucuk avuc kapagi),
#   Dugme (onde), Toz (arkada torba), Kablo (tutamagin arkasindan, tezgaha yatar).
# 1 birim = 1 m, taban z = 0, model merkezi x = y = 0 (govde), on yuz -Y (Unity -z); her renk parcasi AYRI alt nesne + kendi malzemesi.
# Yardimcilar ve FBX ayarlari: uret_d2_parti1 (disa_aktar) + dunya3/uret_d3_gece2 (add_lathe, render_tek, olcu).
# Calistirma: blender -b -P uret_d2_zimpara.py
import bpy, bmesh, math, os, sys
from mathutils import Vector

DIR = os.path.dirname(os.path.abspath(__file__))
D3 = os.path.join(os.path.dirname(DIR), "dunya3")
for p in (DIR, D3):
    if p not in sys.path: sys.path.insert(0, p)
from uret_d2_parti1 import PREV_DIR, temizle, mat, parca, add_box, add_cyl, add_tube, disa_aktar, uclari_kapat
from uret_d3_gece2 import add_lathe, render_tek, olcu, tumsek

TAU = 2 * math.pi
os.makedirs(PREV_DIR, exist_ok=True)

# ---------------- yardimcilar ----------------
def se_nokta(t, a, b, p=3.0):
    """Superelips (yuvarlatilmis dikdortgen) noktasi: p=2 elips, p buyudukce koseli."""
    c, s = math.cos(t), math.sin(t)
    e = 2.0 / p
    return (a * math.copysign(abs(c) ** e, c), b * math.copysign(abs(s) ** e, s))

def add_se_govde(bm, halkalar, n=20, p=3.0, alt_kapak=True, ust_kapak=True):
    """halkalar: [(z, a, b)] alttan uste; superelips kesitli kapali govde (alt/ust tek kose yelpaze)."""
    rings = []
    for z, a, b in halkalar:
        rings.append([bm.verts.new(Vector((*se_nokta(TAU * i / n, a, b, p), z))) for i in range(n)])
    for k in range(len(rings) - 1):
        A, B = rings[k], rings[k + 1]
        for i in range(n):
            j = (i + 1) % n
            bm.faces.new((A[i], A[j], B[j], B[i]))
    if alt_kapak:
        c = bm.verts.new(Vector((0, 0, halkalar[0][0])))
        for i in range(n): bm.faces.new((rings[0][(i + 1) % n], rings[0][i], c))
    if ust_kapak:
        c = bm.verts.new(Vector((0, 0, halkalar[-1][0] + 0.002)))
        for i in range(n): bm.faces.new((rings[-1][i], rings[-1][(i + 1) % n], c))

def add_rslab(bm, c, hx, hy, h, cr, ev, n=3):
    """Kosesi yuvarlatilmis dikdortgen levha (plan kose yaricapi cr, dikey kenar pahi ev). c = alt yuz merkezi."""
    def rrect(ax, ay, r):
        pts = []
        cx, cy = ax - r, ay - r
        for qx, qy, a0 in [(cx, cy, 0), (-cx, cy, math.pi * 0.5), (-cx, -cy, math.pi), (cx, -cy, math.pi * 1.5)]:
            for k in range(n + 1):
                a = a0 + (math.pi * 0.5) * (k / n)
                pts.append((qx + r * math.cos(a), qy + r * math.sin(a)))
        return pts
    cx, cy, z0 = c
    layers = [(z0, rrect(hx - ev, hy - ev, cr - ev)), (z0 + ev, rrect(hx, hy, cr)),
              (z0 + h - ev, rrect(hx, hy, cr)), (z0 + h, rrect(hx - ev, hy - ev, cr - ev))]
    rings = [[bm.verts.new(Vector((cx + x, cy + y, z))) for x, y in pts] for z, pts in layers]
    m = len(rings[0])
    for i in range(len(rings) - 1):
        for k in range(m):
            kn = (k + 1) % m
            bm.faces.new((rings[i][k], rings[i][kn], rings[i + 1][kn], rings[i + 1][k]))
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])

def catmull(pts, bol=3):
    """Kontrol noktalarindan yumusak egri (Catmull-Rom), uclar sabit."""
    P = [Vector(p) for p in pts]
    out = []
    for i in range(len(P) - 1):
        p0 = P[max(i - 1, 0)]; p1 = P[i]; p2 = P[i + 1]; p3 = P[min(i + 2, len(P) - 1)]
        for s in range(bol):
            t = s / bol; t2 = t * t; t3 = t2 * t
            out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2 + (-p0 + 3 * p1 - 3 * p2 + p3) * t3))
    out.append(P[-1])
    return out

# ---------------- olculer (v2, 2026-12-28: kullanici "gercek zimpara makinesine benzesin") ----------------
# Gercek 1/4 yaprak avuc zimpara (orbital): kagit + kelepceli dikdortgen taban, havalandirma yarikli motor govdesi,
# ustte govdeye oturan kaucuk kapli avuc tutamagi, onde acma-kapama dugmesi, arkada toz cikisi + toz torbasi,
# tutamagin arkasindan gerilim kilifli kablo.
Z_KAGIT = 0.003
Z_TABAN = 0.021
PX, PY = 0.056, 0.066          # taban yari olculeri (11,2 x 13,2 cm)
# Govde: (z, yari genislik X, yari uzunluk Y) — tabana oturan etek, belde motor govdesi, yukarida tutamaga genisleyen omuz
GOVDE = [(Z_TABAN, 0.051, 0.061), (0.026, 0.052, 0.062), (0.031, 0.049, 0.059), (0.040, 0.044, 0.053),
         (0.062, 0.042, 0.051), (0.080, 0.044, 0.054), (0.092, 0.0445, 0.0555), (0.098, 0.040, 0.050)]
# Sap (kaucuk avuc kapagi): govdenin omzunu sarar, ustte basik kubbe
SAP = [(0.086, 0.0470, 0.0582), (0.089, 0.0482, 0.0596), (0.100, 0.0480, 0.0594), (0.114, 0.0450, 0.0560),
       (0.126, 0.0385, 0.0485), (0.134, 0.0280, 0.0360), (0.138, 0.012, 0.016)]

def yari(tablo, z):
    for (z0, a0, b0), (z1, a1, b1) in zip(tablo, tablo[1:]):
        if z0 <= z <= z1:
            t = (z - z0) / (z1 - z0); return a0 + (a1 - a0) * t, b0 + (b1 - b0) * t
    return tablo[-1][1], tablo[-1][2]


def m_zimpara():
    # --- Kagit: tabanin altinda; on ve arkada tabanin yanina kivrilip kelepceye giren diller ---
    bm = bmesh.new()
    add_rslab(bm, (0, 0, 0), PX + 0.0012, PY + 0.0012, Z_KAGIT, 0.008, 0.001)
    for s in (-1, 1):
        add_box(bm, (0, s * (PY + 0.0018), Z_KAGIT + 0.0085), (PX * 2 - 0.012, 0.0022, 0.017))
    parca("Kagit", bm, mat("Zimpara_Kagit", (0.78, 0.66, 0.47), 0.95))

    # --- Taban: koyu gri taban plakasi ---
    bm = bmesh.new()
    add_rslab(bm, (0, 0, Z_KAGIT), PX, PY, Z_TABAN - Z_KAGIT, 0.008, 0.003)
    parca("Taban", bm, mat("Zimpara_Taban", (0.20, 0.20, 0.22), 0.85))

    # --- Kelepce: on ve arkada kagidi tutan metal tel kelepce (yatay cubuk + kalkik kol) ---
    bm = bmesh.new()
    for s in (-1, 1):
        y = s * (PY - 0.004)
        add_box(bm, (0, y, Z_TABAN + 0.0035), (PX * 2 - 0.022, 0.006, 0.006), bevel=0.0025)
        for sx in (-1, 1):
            add_box(bm, (sx * (PX - 0.012), y, Z_TABAN + 0.0015), (0.008, 0.009, 0.004))   # mafsal
        # kol: sag uctan govdeye dogru kalkik dil
        add_box(bm, (PX - 0.020, y - s * 0.0045, Z_TABAN + 0.010), (0.014, 0.004, 0.016), rot=(s * 18, 0, 0))
    parca("Kelepce", bm, mat("Zimpara_Metal", (0.70, 0.71, 0.72), 0.35, metal=0.6))

    # --- Govde: hardal sarisi motor govdesi + arkada toz cikis borusu ---
    bm = bmesh.new()
    add_se_govde(bm, GOVDE, n=16, p=3.4, alt_kapak=True, ust_kapak=True)
    PORT_X, PORT_Z, PORT_R = 0.0, 0.034, 0.0125
    add_cyl(bm, (PORT_X, 0.064, PORT_Z), PORT_R, PORT_R * 0.92, 0.024, 12, rot=(90, 0, 0))
    parca("Govde", bm, mat("Zimpara_Govde", (0.80, 0.58, 0.22), 0.55, coat=0.3))

    # --- Havalandirma: govdenin iki yaninda ve onunde koyu dikey yariklar ---
    bm = bmesh.new()
    zv = 0.055
    a, b = yari(GOVDE, zv)
    for sx in (-1, 1):
        for k in range(5):
            y = -0.026 + k * 0.013
            add_box(bm, (sx * (a + 0.0002), y, zv), (0.0028, 0.0045, 0.020))
    for k in range(4):
        x = -0.0195 + k * 0.013
        add_box(bm, (x, -(b + 0.0002), zv - 0.002), (0.0045, 0.0028, 0.016))
    parca("Havalandirma", bm, mat("Zimpara_Yarik", (0.14, 0.13, 0.13), 0.9))

    # --- Sap: kaucuk kapli avuc tutamagi (govdenin omzunu sarar) ---
    bm = bmesh.new()
    add_se_govde(bm, SAP, n=16, p=2.8, alt_kapak=True, ust_kapak=True)
    parca("Sap", bm, mat("Zimpara_Sap", (0.22, 0.23, 0.25), 0.92))

    # --- Dugme: onde, tutamagin hemen altinda basmali acma dugmesi (kiremit) ---
    bm = bmesh.new()
    zd = 0.074; _, bd = yari(GOVDE, zd)
    add_box(bm, (0, -(bd + 0.0025), zd), (0.022, 0.007, 0.012), bevel=0.003)
    parca("Dugme", bm, mat("Zimpara_Dugme", (0.72, 0.22, 0.16), 0.45, coat=0.4))

    # --- Toz: arkada toz torbasi (agzi cikis borusunu sarar, ucu tezgaha oturur) ---
    bm = bmesh.new()
    prof = [(0.070, 0.0150, PORT_Z), (0.080, 0.0160, PORT_Z - 0.001), (0.090, 0.024, 0.031), (0.104, 0.029, 0.0285),
            (0.120, 0.029, 0.0275), (0.132, 0.022, 0.0245), (0.138, 0.011, 0.0225), (0.140, 0.0, 0.022)]
    n = 12; rings = []
    for k, (y, r, zc) in enumerate(prof):
        if r < 1e-6:
            rings.append([bm.verts.new(Vector((PORT_X, y, zc)))]); continue
        ring = []
        for i in range(n):
            t = TAU * i / n
            rr = r * (1.0 + (0.06 * tumsek(t, 5, 1.5) if 2 <= k <= 5 else 0.0))
            x = PORT_X + rr * 1.06 * math.cos(t); z = zc + rr * 0.92 * math.sin(t)
            ring.append(bm.verts.new(Vector((x, y, max(z, 0.0)))))
        rings.append(ring)
    for k in range(len(rings) - 1):
        A, B = rings[k], rings[k + 1]
        for i in range(n):
            j = (i + 1) % n
            if len(B) == 1: bm.faces.new((A[i], A[j], B[0]))
            else: bm.faces.new((A[i], A[j], B[j], B[i]))
    add_cyl(bm, (PORT_X, 0.073, PORT_Z), 0.0172, 0.0172, 0.006, 12, rot=(90, 0, 0))
    parca("Toz", bm, mat("Zimpara_Toz", (0.74, 0.70, 0.62), 0.95))

    # --- Kablo: tutamagin arkasindan gerilim kilifi -> asagi kivrilir -> tezgahta saga ve one yatar ---
    bm = bmesh.new()
    RK = 0.0046
    kz = 0.112; _, bk = yari(SAP, kz)
    k0 = Vector((0.020, bk - 0.006, kz)); k1 = Vector((0.026, bk + 0.020, kz - 0.010))
    uclari_kapat(bm, lambda b_: add_tube(b_, [k0, (k0 + k1) * 0.5, k1], [0.0085, 0.0074, 0.0060], 8))   # gerilim kilifi
    # tezgahta derli toplu kalsin (S56: arkaya uzanan kablo tezgah kenarindan havaya tasiyordu): govdenin sag-arka
    # kosesinden iner, govdenin sag yaninda one dogru kivrilarak yatar (y <= 0.095; toz torbasindan kisa)
    yol = [k1 - (k1 - k0).normalized() * 0.004, k1 + Vector((0.008, 0.008, -0.012)),
           Vector((0.052, 0.092, 0.072)), Vector((0.066, 0.094, 0.040)), Vector((0.075, 0.091, 0.014)), Vector((0.084, 0.084, RK)),
           Vector((0.100, 0.066, RK)), Vector((0.110, 0.036, RK)), Vector((0.111, 0.002, RK)),
           Vector((0.104, -0.034, RK)), Vector((0.090, -0.062, RK))]
    pts = catmull(yol, 2)
    for p in pts:
        p.z = max(p.z, RK)
        if p.x >= 0.084 and p.y <= 0.085: p.z = RK
    uclari_kapat(bm, lambda b_: add_tube(b_, pts, RK, 6))
    parca("Kablo", bm, mat("Zimpara_Kablo", (0.09, 0.09, 0.10), 0.60))


MODELLER = [("D2_ZimparaMakinesi", m_zimpara)]
if __name__ == "__main__":
    for ad, fn in MODELLER:
        temizle(); fn(); olcu(); disa_aktar(ad)
        render_tek(os.path.join(PREV_DIR, ad + ".png"), yon=(0.80, -0.90, 0.52))
        for o in [o for o in bpy.context.scene.objects if o.type != 'MESH']: bpy.data.objects.remove(o, do_unlink=True)
        render_tek(os.path.join(PREV_DIR, ad + "_arka.png"), yon=(-0.85, 0.95, 0.55))
    print("D2 ZIMPARA TAMAM")
