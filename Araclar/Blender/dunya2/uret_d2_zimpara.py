# Dunya 2 — D2_ZimparaMakinesi (2026-12-28): atolye tezgahinda duran, fise takili, elle tutulan titresimli (avuc) zimpara makinesi.
# Parcalar: Govde (hardal sarisi), Sap (ustte avuc tutamagi, koyu gri kaucuk), Taban (koyu gri yassi taban),
#   Kagit (tabanin altina kenetli zimpara kagidi, kum/bej; on-arka kivrik dilleri tabana kenetli), Dugme (sag yanda kirmizi),
#   Kablo (arkadan cikar, tezgaha iner, saga kivrilip tezgah ustunde yatar), Toz (arkada kumas toz torbasi).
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

# ---------------- olculer ----------------
Z_KAGIT = 0.004            # zimpara kagidi kalinligi (z 0..0.004)
Z_TABAN = 0.020            # taban ustu
# Govde kesitleri (z, yari genislik X, yari uzunluk Y): tabana oturan genis etek, yukari dogru yuvarlanan sevimli kubbe
GOVDE = [(Z_TABAN, 0.049, 0.061), (0.026, 0.053, 0.066), (0.036, 0.054, 0.067), (0.052, 0.051, 0.063),
         (0.066, 0.046, 0.057), (0.078, 0.039, 0.048), (0.087, 0.030, 0.037), (0.092, 0.020, 0.025)]

def govde_yari(z):
    """z yuksekligindeki govde yari genisligi/uzunlugu (dogrusal ara deger)."""
    for (z0, a0, b0), (z1, a1, b1) in zip(GOVDE, GOVDE[1:]):
        if z0 <= z <= z1:
            t = (z - z0) / (z1 - z0); return a0 + (a1 - a0) * t, b0 + (b1 - b0) * t
    return GOVDE[-1][1], GOVDE[-1][2]


def m_zimpara():
    # --- Kagit: tabanin altinda ince levha (kosesi yuvarlak) + on/arka kenarda tabana kivrilip kenetlenen diller ---
    bm = bmesh.new()
    add_rslab(bm, (0, 0, 0), 0.0575, 0.0715, Z_KAGIT, 0.009, 0.0012)
    for s in (-1, 1):
        add_box(bm, (0, s * 0.0705, Z_KAGIT + 0.006), (0.084, 0.003, 0.012))
    parca("Kagit", bm, mat("Zimpara_Kagit", (0.80, 0.70, 0.52), 0.95))

    # --- Taban: koyu gri yassi dikdortgen taban (kagidin ustunde) ---
    bm = bmesh.new()
    add_rslab(bm, (0, 0, Z_KAGIT), 0.0555, 0.0690, Z_TABAN - Z_KAGIT, 0.010, 0.004)
    parca("Taban", bm, mat("Zimpara_Taban", (0.30, 0.30, 0.32), 0.80))

    # --- Govde: hardal sarisi yuvarlak hatli kubbe + arkada toz cikis agzi ---
    bm = bmesh.new()
    add_se_govde(bm, GOVDE, n=20, p=3.2)
    PORT_X, PORT_Z, PORT_R = -0.010, 0.040, 0.0135
    add_cyl(bm, (PORT_X, 0.071, PORT_Z), PORT_R, PORT_R * 0.92, 0.024, 12, rot=(90, 0, 0))
    parca("Govde", bm, mat("Zimpara_Govde", (0.84, 0.63, 0.24), 0.55, coat=0.3))

    # --- Sap: ustte mantar bicimli avuc tutamagi (govdenin ustune oturur, kenari hafif tasar) ---
    bm = bmesh.new()
    add_se_govde(bm, [(0.083, 0.032, 0.040), (0.090, 0.038, 0.048), (0.100, 0.041, 0.052), (0.111, 0.039, 0.049),
                      (0.119, 0.032, 0.041), (0.1245, 0.020, 0.026)], n=20, p=2.4)
    parca("Sap", bm, mat("Zimpara_Sap", (0.21, 0.21, 0.23), 0.92))

    # --- Dugme: sag yanda (+X) kirmizi acma dugmesi ---
    bm = bmesh.new()
    zd = 0.058; a, _ = govde_yari(zd)
    add_box(bm, (a + 0.0015, -0.012, zd), (0.010, 0.026, 0.016), bevel=0.004)
    parca("Dugme", bm, mat("Zimpara_Dugme", (0.74, 0.17, 0.14), 0.45, coat=0.4))

    # --- Toz: arkada kumas toz torbasi (agzi cikis borusunu sarar, arka ucu tezgaha sarkip oturur) ---
    bm = bmesh.new()
    # (y, r, zc): agiz -> genis karin -> yuvarlak arka uc
    prof = [(0.076, 0.0165, PORT_Z), (0.086, 0.0175, PORT_Z - 0.001), (0.096, 0.026, 0.035), (0.110, 0.032, 0.0300),
            (0.126, 0.032, 0.0285), (0.139, 0.025, 0.0250), (0.146, 0.013, 0.0230), (0.148, 0.0, 0.0225)]
    n = 12; rings = []
    for k, (y, r, zc) in enumerate(prof):
        if r < 1e-6:
            rings.append([bm.verts.new(Vector((PORT_X, y, zc)))]); continue
        ring = []
        for i in range(n):
            t = TAU * i / n
            rr = r * (1.0 + (0.06 * tumsek(t, 5, 1.5) if 2 <= k <= 5 else 0.0))   # kumas kirisigi
            x = PORT_X + rr * 1.06 * math.cos(t); z = zc + rr * 0.92 * math.sin(t)
            ring.append(bm.verts.new(Vector((x, y, max(z, 0.0)))))
        rings.append(ring)
    for k in range(len(rings) - 1):
        A, B = rings[k], rings[k + 1]
        for i in range(n):
            j = (i + 1) % n
            if len(B) == 1: bm.faces.new((A[i], A[j], B[0]))
            else: bm.faces.new((A[i], A[j], B[j], B[i]))
    # agiz kenarindaki bag (kumas buzgusu) — ayni malzeme
    add_cyl(bm, (PORT_X, 0.079, PORT_Z), 0.0185, 0.0185, 0.006, 12, rot=(90, 0, 0))
    parca("Toz", bm, mat("Zimpara_Toz", (0.78, 0.75, 0.68), 0.95))

    # --- Kablo: arkada sag kosedeki kaucuk kilif -> asagi kivrilip tezgaha iner -> saga ve one dogru tezgahta yatar ---
    bm = bmesh.new()
    RK = 0.0048
    kx, kz = 0.030, 0.050
    _, b = govde_yari(kz)
    y0 = b * (1 - (kx / govde_yari(kz)[0]) ** 3.2) ** (1 / 3.2)       # govde arka yuzeyi (kilifin ciktigi yer)
    k0 = Vector((kx, y0 - 0.008, kz)); k1 = Vector((kx + 0.008, y0 + 0.016, kz - 0.006))
    uclari_kapat(bm, lambda b_: add_tube(b_, [k0, (k0 + k1) * 0.5, k1], [0.0085, 0.0075, 0.0062], 8))   # gerilim kilifi
    yol = [k1 - (k1 - k0).normalized() * 0.004, k1 + Vector((0.006, 0.012, -0.006)),
           Vector((0.054, 0.096, 0.022)), Vector((0.062, 0.108, 0.009)), Vector((0.072, 0.120, RK)),
           Vector((0.088, 0.128, RK)), Vector((0.101, 0.120, RK)), Vector((0.107, 0.100, RK)),
           Vector((0.106, 0.074, RK)), Vector((0.100, 0.050, RK)), Vector((0.096, 0.030, RK))]
    pts = catmull(yol, 2)
    for p in pts:
        p.z = max(p.z, RK)                                              # tezgahin icine girmesin
        if p.y >= 0.118 or p.x >= 0.08: p.z = RK                       # tezgaha yatan kisim z=0'a oturur
    uclari_kapat(bm, lambda b_: add_tube(b_, pts, RK, 6))
    parca("Kablo", bm, mat("Zimpara_Kablo", (0.08, 0.08, 0.09), 0.60))


MODELLER = [("D2_ZimparaMakinesi", m_zimpara)]
if __name__ == "__main__":
    for ad, fn in MODELLER:
        temizle(); fn(); olcu(); disa_aktar(ad); render_tek(os.path.join(PREV_DIR, ad + ".png"), yon=(0.80, -0.90, 0.52))
    print("D2 ZIMPARA TAMAM")
