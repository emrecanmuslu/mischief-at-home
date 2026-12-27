# Seviye 45 bitis ani (2026-12-27): balkon korkulugunun kupestesine kelepceyle takili ACIK kus yemligi (D2_AcikYemlik), sevimli serce (D2_Serce)
# ve yem kabinin durdugu balkon masasi (D2_BalkonMasasi).
# uret_d2_parti1.py yardimcilari ve FBX ayarlari. Calistir: blender -b -P uret_d2_s45.py
import sys, os, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, disa_aktar, render_4aci, PREV_DIR
import bmesh, math
from mathutils import Vector

# ---- D2_AcikYemlik: koken = kupeste ustu (kelepce tabani) ortasi; uzun kenar X; on (tunek, tabela) -Y ----
def m_acik_yemlik():
    # korkuluga takili iki demir kelepce: koken = kupeste ustu; bacaklar kupesteyi (0.09 genis) iki yandan sarar
    bm = bmesh.new()
    for sx in (-0.12, 0.12):
        add_box(bm, (sx, 0, 0.004), (0.03, 0.13, 0.008), bevel=0.002)
        for sy in (-0.06, 0.06):
            add_box(bm, (sx, sy, -0.032), (0.03, 0.008, 0.072))
            add_box(bm, (sx, sy * 0.83, -0.066), (0.03, 0.02, 0.006))
        add_cyl(bm, (sx, 0.072, -0.04), 0.008, 0.008, 0.016, 10, (90, 0, 0))
        add_box(bm, (sx, 0.083, -0.04), (0.034, 0.006, 0.011))
    parca("Kelepce", bm, mat("YemlikMetal", (0.24, 0.27, 0.25), 0.45, 0.35))
    bm = bmesh.new()
    add_box(bm, (0, -0.03, 0.018), (0.36, 0.22, 0.02), bevel=0.004)
    add_box(bm, (0, -0.134, 0.038), (0.36, 0.012, 0.022), bevel=0.003)
    add_box(bm, (0, 0.074, 0.044), (0.36, 0.012, 0.034), bevel=0.003)
    for sx in (-0.174, 0.174): add_box(bm, (sx, -0.03, 0.042), (0.012, 0.22, 0.03), bevel=0.003)
    parca("Tepsi", bm, mat("YemlikAhsap", (0.74, 0.53, 0.33), 0.82), yumusak=False)
    bm = bmesh.new()
    add_box(bm, (0, -0.134, 0.0505), (0.364, 0.015, 0.004), bevel=0.0015)
    add_box(bm, (0, 0.074, 0.0625), (0.364, 0.015, 0.004), bevel=0.0015)
    for sx in (-0.174, 0.174): add_box(bm, (sx, -0.03, 0.0585), (0.015, 0.224, 0.004), bevel=0.0015)
    parca("Serit", bm, mat("YemlikSerit", (0.36, 0.60, 0.58), 0.7), yumusak=False)
    bm = bmesh.new()
    add_cyl(bm, (0, -0.168, 0.052), 0.0065, 0.0065, 0.40, 10, (0, 90, 0))
    for sx in (-0.15, 0.15): add_box(bm, (sx, -0.152, 0.042), (0.014, 0.034, 0.012), bevel=0.003)
    parca("Tunek", bm, mat("YemlikTunek", (0.84, 0.67, 0.45), 0.8))
    bm = bmesh.new(); add_box(bm, (0, -0.146, 0.056), (0.09, 0.008, 0.05), bevel=0.008)
    parca("Tabela", bm, mat("YemlikTabela", (0.96, 0.89, 0.73), 0.8))
    bm = bmesh.new()
    add_sph(bm, (0.006, -0.151, 0.054), 0.013, (1.35, 0.35, 1.0), 10, 6)
    add_sph(bm, (-0.013, -0.151, 0.066), 0.009, (1, 0.35, 1), 8, 6)
    add_cyl(bm, (-0.025, -0.151, 0.066), 0.004, 0.0, 0.008, 6, (0, -90, 0))
    add_box(bm, (0.026, -0.151, 0.058), (0.014, 0.004, 0.008), (0, -25, 0), bevel=0.001)
    parca("TabelaKus", bm, mat("YemlikTabelaKus", (0.95, 0.74, 0.25), 0.7))
    bm = bmesh.new()
    rnd = random.Random(45)
    for ix in range(4):
        for iy in range(3):
            x = -0.12 + ix * 0.08 + rnd.uniform(-0.008, 0.008); y = -0.092 + iy * 0.062 + rnd.uniform(-0.008, 0.008)
            add_sph(bm, (x, y, 0.031), rnd.uniform(0.040, 0.046), (1.0, 1.0, rnd.uniform(0.3, 0.38)), 10, 6)
    parca("Yem", bm, mat("YemlikYem", (0.88, 0.72, 0.40), 0.95))
    bm = bmesh.new()
    for i in range(16):
        x = rnd.uniform(-0.13, 0.13); y = rnd.uniform(-0.1, 0.04)
        add_sph(bm, (x, y, 0.047), 0.0065, (0.6, 1.4, 0.5), 6, 4, (0, 0, rnd.uniform(0, 180)))
    parca("Tohum", bm, mat("YemlikTohum", (0.27, 0.23, 0.20), 0.85))

# ---- D2_Serce: koken = ayaklar; on -Y ----
def m_serce():
    kah = mat("SerceKahve", (0.62, 0.45, 0.31), 0.9)
    bm = bmesh.new()
    add_sph(bm, (0, 0.005, 0.052), 0.042, (0.95, 1.25, 0.95), 14, 10)
    add_sph(bm, (0, -0.04, 0.092), 0.031, (1, 1, 1), 14, 10)
    parca("Govde", bm, kah)
    bm = bmesh.new(); add_sph(bm, (0, -0.021, 0.045), 0.036, (0.9, 0.8, 0.95), 12, 8); parca("Gogus", bm, mat("SerceGogus", (0.93, 0.85, 0.70), 0.9))
    bm = bmesh.new(); add_sph(bm, (0, -0.035, 0.111), 0.025, (1.0, 1.15, 0.55), 12, 6); parca("Takke", bm, mat("SerceTakke", (0.55, 0.52, 0.50), 0.9))
    bm = bmesh.new()
    for sx in (-1, 1): add_sph(bm, (sx * 0.026, -0.05, 0.087), 0.012, (0.5, 1, 1), 8, 6)
    parca("Yanak", bm, mat("SerceYanak", (0.96, 0.94, 0.90), 0.9))
    bm = bmesh.new(); add_cyl(bm, (0, -0.077, 0.088), 0.0095, 0.0, 0.022, 10, (90, 0, 0)); parca("Gaga", bm, mat("SerceGaga", (0.96, 0.72, 0.28), 0.6))
    bm = bmesh.new()
    for sx in (-1, 1): add_sph(bm, (sx * 0.019, -0.064, 0.099), 0.0068, (1, 1, 1), 8, 6)
    parca("Goz", bm, mat("SerceGoz", (0.10, 0.08, 0.08), 0.3))
    bm = bmesh.new()
    for sx in (-1, 1): add_sph(bm, (sx * 0.0215, -0.07, 0.1025), 0.0023, (1, 1, 1), 6, 4)
    parca("Parilti", bm, mat("SercePar", (1.0, 1.0, 1.0), 0.2))
    kan = mat("SerceKanat", (0.48, 0.33, 0.21), 0.9)
    for ad, sx in (("KanatSol", -1), ("KanatSag", 1)):
        bm = bmesh.new()
        add_sph(bm, (sx * 0.039, 0.014, 0.058), 0.034, (0.32, 1.15, 0.62), 10, 8, (-12, 0, sx * 8))
        add_sph(bm, (sx * 0.043, 0.03, 0.054), 0.02, (0.2, 1.1, 0.4), 8, 6, (-12, 0, sx * 8))
        parca(ad, bm, kan)
    bm = bmesh.new(); add_box(bm, (0, 0.066, 0.048), (0.036, 0.055, 0.008), (-24, 0, 0), bevel=0.003); parca("Kuyruk", bm, mat("SerceKuyruk", (0.42, 0.30, 0.20), 0.9))
    bm = bmesh.new()
    for sx in (-1, 1):
        add_cyl(bm, (sx * 0.013, 0, 0.012), 0.003, 0.003, 0.024, 6)
        for a in (-25, 0, 25): add_box(bm, (sx * 0.013, -0.007, 0.0018), (0.0042, 0.018, 0.0035), (0, 0, a), bevel=0.001)
    parca("Ayak", bm, mat("SerceAyak", (0.85, 0.55, 0.32), 0.7))

# ---- D2_BalkonMasasi: kucuk yuvarlak bistro masasi (O 0,68 m, 0,72 m); dovme demir ayak + ahsap tabla (derzli); koken = zemin ortasi ----
def m_balkon_masasi():
    demir = mat("MasaDemir", (0.20, 0.22, 0.21), 0.5, 0.4)
    R, H = 0.34, 0.72
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.36), 0.022, 0.022, 0.62, 14)                # orta direk
    add_cyl(bm, (0, 0, 0.675), 0.07, 0.05, 0.03, 18)                  # tabla altligi
    add_cyl(bm, (0, 0, 0.09), 0.045, 0.035, 0.05, 16)                 # topuz
    for i in range(3):                                                # uc kivrik ayak
        a = math.radians(90 + i * 120); d = Vector((math.cos(a), math.sin(a), 0))
        pts = [Vector((0, 0, 0.11)) + d * 0.02]
        for t in range(1, 9):
            u = t / 8.0
            pts.append(d * (0.04 + 0.22 * u) + Vector((0, 0, 0.11 * (1 - u) ** 1.6 + 0.012)))
        add_tube(bm, pts, 0.013, 8)
        add_sph(bm, tuple(pts[-1] + Vector((0, 0, -0.004))), 0.016, (1.2, 1.2, 0.6), 10, 6)
        sc = []
        for t in range(0, 9):                                         # kivrik destek: direkten tabla alti cembere
            u = t / 8.0
            sc.append(d * (0.02 + 0.30 * u ** 1.5) + Vector((0, 0, 0.30 + 0.385 * math.sin(u * math.pi * 0.5))))
        add_tube(bm, sc, 0.0075, 6)
    add_torus(bm, (0, 0, H - 0.04), R - 0.025, 0.009, 36, 8)          # tabla alti demir cember
    parca("Ayak", bm, demir)
    bm = bmesh.new(); add_cyl(bm, (0, 0, H - 0.016), R - 0.004, R - 0.004, 0.028, 40)    # tek parca ahsap tabla
    parca("Ust", bm, mat("MasaAhsap", (0.66, 0.45, 0.28), 0.8))
    bm = bmesh.new()                                                  # tablanin ustunde ince tahta derzleri
    for j in (-2, -1, 0, 1, 2):
        x = j * 0.1; half = math.sqrt(R * R - x * x) - 0.03
        add_box(bm, (x, 0, H - 0.0015), (0.004, 2 * half, 0.0012))
    parca("Derz", bm, mat("MasaDerz", (0.48, 0.31, 0.19), 0.85), yumusak=False)
    bm = bmesh.new(); add_torus(bm, (0, 0, H - 0.014), R, 0.013, 40, 8); parca("Kenar", bm, demir)

if __name__ == "__main__":
    for ad, fn in (("D2_AcikYemlik", m_acik_yemlik), ("D2_Serce", m_serce), ("D2_BalkonMasasi", m_balkon_masasi)):
        temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, "d2_s45_" + ad + ".png"))
    print("S45 MODELLER TAMAM")
