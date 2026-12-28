# Cesitlendirme 81-100 (2026-12-28) mutfak esyalari:
#  D3_Oklava: tahta oklava (S95 hamur toplama mini oyunu). Govde ortada kalin, iki ucta ince saplar, uclarda topuz.
#    Yatik durur (uzun eksen X), masaya oturur (min z 0). Parcalar: Govde, Sap, Un (govdede un tozu lekeleri).
#  D3_LimonSikacagi: cam narenciye sikacagi (S82 limon sikma mini oyunu). Yayvan cam tabak, ortada yivli koni, yanda tutamak,
#    karsida agiz; koninin ustunde yarim limon. Parcalar: Cam, Limon, LimonIc, Su (tabaktaki limon suyu).
# 1 birim = 1 m; on yuz -Y; FBX ayarlari uret_d3_parti1 (disa_aktar). Calistirma: blender -b -P uret_d3_mutfak.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
if DIR not in sys.path: sys.path.insert(0, DIR)
from uret_d3_parti1 import PREV_DIR, temizle, mat, parca, add_tube, disa_aktar
from uret_d3_gece2 import add_lathe, render_tek, olcu, tumsek

TAU = 2 * math.pi
os.makedirs(PREV_DIR, exist_ok=True)


def yatir(bm, onceki):
    """Yeni koseleri Z ekseninden X eksenine yatirir (lathe Z'de doner)."""
    R = Matrix.Rotation(math.radians(90), 3, 'Y')
    for v in bm.verts:
        if v not in onceki: v.co = R @ v.co


def m_oklava():
    r = 0.026
    # govde: hafif bombeli silindir, uclari yuvarlatilmis (Z ekseninde kurulur, sonra X'e yatirilir)
    bm = bmesh.new(); once = set(bm.verts)
    prof = [(0.0, -0.140), (0.018, -0.140), (0.024, -0.137), (r, -0.128), (r + 0.001, -0.06), (r + 0.0015, 0.0), (r + 0.001, 0.06),
            (r, 0.128), (0.024, 0.137), (0.018, 0.140), (0.0, 0.140)]
    add_lathe(bm, (0, 0, 0), prof, segs=20)
    yatir(bm, once)
    for v in bm.verts: v.co.z += r + 0.0015
    parca("Govde", bm, mat("Oklava_Govde", (0.86, 0.68, 0.46), 0.7))
    # saplar: govdeden cikan ince boyun + tutamak + topuz
    bm = bmesh.new()
    for s in (-1, 1):
        once = set(bm.verts)
        prof = [(0.0, 0.0), (0.008, 0.0), (0.008, 0.012), (0.012, 0.022), (0.0135, 0.050), (0.012, 0.074), (0.009, 0.080),
                (0.012, 0.084), (0.0125, 0.091), (0.009, 0.097), (0.0, 0.098)]
        add_lathe(bm, (0, 0, 0), prof, segs=14)
        R = Matrix.Rotation(math.radians(90 * s), 3, 'Y')
        for v in bm.verts:
            if v not in once: v.co = R @ v.co + Vector((s * 0.139, 0, r + 0.0015))
    parca("Sap", bm, mat("Oklava_Sap", (0.62, 0.42, 0.26), 0.65))
    # un tozu: govdenin ustunde ince, duzensiz yamalar (yuzeye yapisik kabuk; disk degil, govdeyle egri)
    bm = bmesh.new()
    for i, (x0, w, a0, aw) in enumerate([(-0.09, 0.05, 1.2, 0.9), (-0.01, 0.07, 1.6, 1.1), (0.07, 0.045, 1.0, 0.8)]):
        nx, na = 6, 6; ring = []
        for ix in range(nx + 1):
            ring.append([bm.verts.new(Vector((0, 0, 0))) for ia in range(na + 1)])
        # (x, aci) -> (x, y, z): govde yuzeyinin hemen ustunde, ortasi biraz kabarik
        for ix in range(nx + 1):
            for ia in range(na + 1):
                # kare izgara -> duzensiz kenarli leke (kare->daire esleme + kenar dalgasi)
                u, v = ix / nx * 2 - 1, ia / na * 2 - 1
                du, dv = u * math.sqrt(1 - v * v / 2), v * math.sqrt(1 - u * u / 2)
                th = math.atan2(dv, du); k = 1 + 0.22 * math.sin(3 * th + i * 1.7) + 0.12 * math.sin(5 * th + i)
                x = x0 + w * 0.5 + w * 0.5 * du * k; a = a0 + aw * 0.5 + aw * 0.5 * dv * k
                kenar = max(0.0, 1 - (du * du + dv * dv))
                rr = r + 0.0012 + 0.0008 * kenar
                ring[ix][ia].co = Vector((x, -rr * math.cos(a), r + 0.0015 + rr * math.sin(a)))
        for ix in range(nx):
            for ia in range(na):
                bm.faces.new((ring[ix][ia], ring[ix + 1][ia], ring[ix + 1][ia + 1], ring[ix][ia + 1]))
    parca("Un", bm, mat("Oklava_Un", (0.97, 0.95, 0.90), 0.95))


def m_limon_sikacagi():
    cam = mat("Sikacak_Cam", (0.80, 0.90, 0.86), 0.18)
    # tabak: yayvan, kalin kenarli cam kase (dis + ic yuzey tek profil), ortada yivli koni
    bm = bmesh.new()
    prof = [(0.0, 0.0), (0.058, 0.0), (0.066, 0.004), (0.071, 0.016), (0.073, 0.030), (0.075, 0.036), (0.072, 0.039),
            (0.066, 0.036), (0.063, 0.020), (0.056, 0.010), (0.036, 0.008)]
    add_lathe(bm, (0, 0, 0), prof, segs=28)
    # yivli koni: 12 yiv
    prof_k = [(0.036, 0.008), (0.031, 0.020), (0.024, 0.036), (0.016, 0.052), (0.007, 0.066), (0.0, 0.070)]
    add_lathe(bm, (0, 0, 0), prof_k, segs=24, mod=lambda a, k, rr, z: (0.003 * abs(math.cos(a * 6.0)) - 0.0015 if 0 < k < 5 else 0.0, 0.0))
    # agiz (-X): kenarda disari kivrik dudak
    agiz = [Vector((-0.070, 0, 0.034)), Vector((-0.083, 0, 0.037))]
    add_tube(bm, agiz, 0.007, segs=8)
    # tutamak (+X): yarim halka
    pts = [Vector((0.070 + 0.026 * math.sin(t * math.pi), 0, 0.030 - 0.016 * (1 - math.cos(t * math.pi)) * 0.5)) for t in [i / 8 for i in range(9)]]
    add_tube(bm, pts, 0.0065, segs=8)
    parca("Cam", bm, cam)
    # tabaktaki limon suyu: tabanin ustunde ince, dalgali yuzey (halka; koniyle tabak arasinda)
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0.035, 0.011), (0.046, 0.0125), (0.056, 0.0128), (0.060, 0.012), (0.0605, 0.010)], segs=28,
              mod=lambda a, k, rr, z: (0.0, 0.0006 * math.sin(a * 5 + k)))
    parca("Su", bm, mat("Sikacak_Su", (0.96, 0.88, 0.48), 0.1))
    # yarim limon: koninin ustunde, kesik yuzu asagi (koni ucu icine girer); disi kabuk, kenarda acik renk ic halka
    bm = bmesh.new()
    prof = [(0.0, 0.094), (0.014, 0.0925), (0.026, 0.0875), (0.034, 0.080), (0.0385, 0.071), (0.040, 0.063), (0.039, 0.058)]
    add_lathe(bm, (0, 0, 0), prof, segs=22, mod=lambda a, k, rr, z: (0.0007 * math.sin(a * 9 + k * 2), 0.0))
    # ucta kucuk meme
    add_lathe(bm, (0, 0, 0), [(0.0, 0.0995), (0.004, 0.098), (0.0055, 0.095), (0.0, 0.093)], segs=10)
    parca("Limon", bm, mat("Sikacak_Limon", (0.98, 0.84, 0.24), 0.55))
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0.039, 0.058), (0.035, 0.0565), (0.024, 0.0555), (0.010, 0.056), (0.0, 0.0565)], segs=22)
    parca("LimonIc", bm, mat("Sikacak_LimonIc", (0.99, 0.94, 0.66), 0.5))


MODELLER = [("D3_Oklava", m_oklava, (0.45, -1.0, 0.55)), ("D3_LimonSikacagi", m_limon_sikacagi, (0.55, -0.95, 0.75))]
if __name__ == "__main__":
    for ad, fn, yon in MODELLER:
        temizle(); fn(); olcu(); disa_aktar(ad)
        render_tek(os.path.join(PREV_DIR, ad + ".png"), yon=yon, pay=0.8)
    print("MUTFAK TAMAM")
