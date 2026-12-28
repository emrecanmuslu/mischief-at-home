# Dunya 2 — Hazine sandigi (2026-12-28, Seviye 59 "Hazine Oku"; OyuncakKutusu'nun yeni gorunumu, butun bolumlerde).
# Iki FBX: D2_HazineSandigi (govde: tahta kalaslar, demir kosebent/kusak, menteşe, kilit arkaligi, pirinc percin)
#          D2_HazineKapak   (bombeli kapak: kalaslar, demir kusaklar, pirinc kopca; dokunma noktasi alt yuz ortasi)
# Olculer OyuncakKutusu carpistiricilarina uyar: govde 0,50 x 0,32 x 0,30 m; kapak altı y=0,30. On yuz -Y.
# Calistir: "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python Araclar/Blender/dunya2/uret_d2_hazine_sandigi.py
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from uret_d2_parti1 import *

TAHTA = ("Tahta", (0.65, 0.45, 0.30), 0.78)
KOYU = ("KoyuTahta", (0.42, 0.26, 0.16), 0.8)
DEMIR = ("Demir", (0.31, 0.28, 0.28), 0.42, 0.6)
PIRINC = ("Pirinc", (0.88, 0.66, 0.29), 0.35, 0.75)

def M(t): return mat(*t)

def m_govde():
    W, D, H0, H1 = 0.50, 0.32, 0.03, 0.30
    # tahta: üç sıra kalas (aralarında bevel oluğu), dört duvar
    bm = bmesh.new()
    sira = (H1 - H0) / 3.0
    for r in range(3):
        zc = H0 + sira * (r + 0.5); h = sira - 0.004
        for sy in (-1, 1): add_box(bm, (0, sy * (D / 2 - 0.015), zc), (W, 0.03, h), bevel=0.009)
        for sx in (-1, 1): add_box(bm, (sx * (W / 2 - 0.015), 0, zc), (0.03, D - 0.05, h), bevel=0.009)
    parca("Govde", bm, M(TAHTA))
    # iç taban + kaide
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.04), (W - 0.05, D - 0.05, 0.02))
    add_box(bm, (0, 0, 0.016), (W + 0.018, D + 0.018, 0.032), bevel=0.01)
    parca("Ic", bm, M(KOYU))
    # demir: köşe bentleri (L), iki dikey kuşak (ön + arka), menteşe, kilit arkalığı, üst ağız şeridi
    bm = bmesh.new()
    hz = (H1 + H0) / 2; hh = H1 - H0 + 0.004
    for sx in (-1, 1):
        for sy in (-1, 1):
            add_box(bm, (sx * (W / 2 - 0.026), sy * (D / 2 + 0.004), hz), (0.052, 0.008, hh), bevel=0.003)
            add_box(bm, (sx * (W / 2 + 0.004), sy * (D / 2 - 0.026), hz), (0.008, 0.052, hh), bevel=0.003)
        for sy in (-1, 1): add_box(bm, (sx * 0.125, sy * (D / 2 + 0.004), hz), (0.034, 0.008, hh), bevel=0.003)
        # menteşe: arkada levha + yatay boru
        add_box(bm, (sx * 0.125, D / 2 + 0.009, 0.272), (0.062, 0.006, 0.05), bevel=0.003)
        add_cyl(bm, (sx * 0.125, D / 2 + 0.012, H1), 0.011, 0.011, 0.066, 12, (0, 90, 0))
    add_box(bm, (0, -(D / 2 + 0.005), 0.236), (0.092, 0.008, 0.104), bevel=0.012)   # kilit arkalığı (kalkan)
    parca("Metal", bm, M(DEMIR))
    # pirinç perçinler (kuşak ve köşe bentlerinde)
    bm = bmesh.new()
    for sx in (-1, 1):
        for z in (0.06, 0.165, 0.27):
            for sy in (-1, 1):
                add_sph(bm, (sx * 0.125, sy * (D / 2 + 0.009), z), 0.0075, segs=8, rings=5)
                add_sph(bm, (sx * (W / 2 - 0.026), sy * (D / 2 + 0.009), z), 0.0065, segs=8, rings=5)
    parca("Percin", bm, M(PIRINC))

def yay(R, zc, a):
    return Vector((0.0, R * math.sin(a), zc + R * math.cos(a)))

def m_kapak():
    W, D = 0.51, 0.33
    T = 0.024                     # alt kasnak yüksekliği
    S = 0.072                     # bombe
    R = ((D / 2) ** 2 + S ** 2) / (2 * S); zc = T + S - R; th = math.asin((D / 2) / R)
    # tahta: alt kasnak + iki yan alın (bombeli dilim) + üstte 4 kalas
    bm = bmesh.new()
    add_box(bm, (0, 0, T / 2), (W, D, T), bevel=0.008)
    N = 12
    prof = [Vector((0.0, -D / 2, T))] + [yay(R, zc, -th + 2 * th * i / N) for i in range(N + 1)] + [Vector((0.0, D / 2, T))]
    for sx in (-1, 1):
        x0, x1 = sx * (W / 2 - 0.022), sx * (W / 2)
        a = [bm.verts.new(Vector((x0, p.y, p.z))) for p in prof]
        b = [bm.verts.new(Vector((x1, p.y, p.z))) for p in prof]
        bm.faces.new(a); bm.faces.new(list(reversed(b)))
        for i in range(len(prof)):
            j = (i + 1) % len(prof)
            bm.faces.new((a[i], a[j], b[j], b[i]))
    K = 4
    for k in range(K):
        f = -th + 2 * th * (k + 0.5) / K
        gen = 2 * R * math.sin(th / K) - 0.004
        p = yay(R - 0.006, zc, f)
        add_box(bm, (0, p.y, p.z), (W - 0.04, gen, 0.026), (-math.degrees(f), 0, 0), bevel=0.008)
    parca("Kapak", bm, M(TAHTA))
    # demir: iki kuşak bombeyi sarar, alın kenarları, ön ağız şeridi, arka menteşe levhaları
    bm = bmesh.new()
    Nb = 16
    for sx in (-1, 1):
        for i in range(Nb):
            f = -th + 2 * th * (i + 0.5) / Nb
            p = yay(R + 0.009, zc, f)
            add_box(bm, (sx * 0.125, p.y, p.z), (0.036, 2 * (R + 0.009) * math.sin(th / Nb) + 0.003, 0.008), (-math.degrees(f), 0, 0))
        for sy in (-1, 1): add_box(bm, (sx * 0.125, sy * (D / 2 + 0.003), T / 2 + 0.003), (0.036, 0.008, T + 0.006))
        for i in range(Nb):   # alın kenarı (bombe boyunca ince şerit)
            f = -th + 2 * th * (i + 0.5) / Nb
            p = yay(R + 0.004, zc, f)
            add_box(bm, (sx * (W / 2 - 0.012), p.y, p.z), (0.03, 2 * (R + 0.004) * math.sin(th / Nb) + 0.003, 0.008), (-math.degrees(f), 0, 0))
        add_box(bm, (sx * 0.125, D / 2 + 0.006, 0.006), (0.062, 0.006, 0.036), bevel=0.003)
    add_box(bm, (0, -(D / 2 + 0.003), 0.007), (W + 0.004, 0.008, 0.014), bevel=0.003)
    parca("KapakMetal", bm, M(DEMIR))
    # pirinç köpçe: kapağın önünden sarkan dil + halka, kuşak perçinleri
    bm = bmesh.new()
    add_box(bm, (0, -(D / 2 + 0.008), 0.004), (0.044, 0.007, 0.056), bevel=0.01)
    add_torus(bm, (0, -(D / 2 + 0.013), -0.026), 0.013, 0.0035, 14, 6, (90, 0, 0))
    for sx in (-1, 1):
        for i in (2, 6, 9, 13):
            f = -th + 2 * th * (i + 0.5) / Nb
            p = yay(R + 0.014, zc, f)
            add_sph(bm, (sx * 0.125, p.y, p.z), 0.0065, segs=8, rings=5)
    parca("Kopca", bm, M(PIRINC))

if __name__ == "__main__":
    temizle(); m_govde(); disa_aktar("D2_HazineSandigi")
    temizle(); m_kapak(); disa_aktar("D2_HazineKapak")
    # önizleme: kapak yerinde
    temizle(); m_govde()
    once = set(o.name for o in bpy.context.scene.objects)
    m_kapak()
    for o in bpy.context.scene.objects:
        if o.name not in once: o.location.z += 0.30
    render_4aci(os.path.join(PREV_DIR, "d2_hazine_sandigi.png"))
    print("HAZINE SANDIGI TAMAM")
