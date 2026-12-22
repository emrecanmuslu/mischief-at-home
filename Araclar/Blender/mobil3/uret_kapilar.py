# -*- coding: utf-8 -*-
# Gercek ic/dis kapi modelleri (2026-12-22, kullanici: "tum odalarda kapilar gercek kapi gibi durmuyor, cerceveli vs sanki
# duvara yapistirilmis gibi duruyor"). Kasa derinligi duvar kalinligi kadar (0,30 m), iki yuzde pervaz, kanatta gomme panolar,
# kol + rozet + anahtar deligi, menteseler, altta 8 mm bosluk. Kanat ayri nesne; orijini mentese ekseninde (zeminde).
# Calistir: "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python Araclar/Blender/mobil3/uret_kapilar.py
# Kok sozlesmesi (Blender): orijin = zemin, kapi boslugunun ortasi, DUVARIN ORTA DUZLEMI (y = 0). On yuz -Y (oda/kamera tarafi).
#   Kanat menteşesi solda (-X). Kanat 'on' (oda tarafinda) ise kanat -Y'ye (odaya), 'arka' ise +Y'ye acilir.
import bpy, bmesh, math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector, Matrix
import ortak as o_
from ortak import kutu, silindir, kure, torna, boru, nesne, malz

T = 0.30          # duvar kalinligi (oyundaki butun odalar: Duvar* 0,3 m)
G = 0.003         # kanat yan/ust bosluk
ALT = 0.008       # kanat alt bosluk
JT = 0.028        # kasa tahtasi kalinligi
PC, CW, RV = 0.016, 0.068, 0.005   # pervaz kalinligi, genisligi, kasadan geri cekme
E = 0.004         # kanadin kasa yuzunden iceride durusu

# renkler (onizleme; Unity'de SahneKurucu verir)
KASA_R = (0.95, 0.92, 0.86)
PIRINC = (0.86, 0.68, 0.32)
KOYU = (0.22, 0.18, 0.16)
CAM = (0.78, 0.90, 0.94)

VARYANTLAR = {
    # ad: W kanat genisligi, H kanat ust yuksekligi, tk kanat kalinligi, on: kanat oda tarafinda, tur, renk
    "Kapi_Ic_082": dict(W=0.82, H=2.00, tk=0.040, on=True, tur="ic", renk=(0.95, 0.93, 0.88)),
    "Kapi_Ic_085": dict(W=0.85, H=2.00, tk=0.040, on=True, tur="ic", renk=(0.95, 0.93, 0.88)),
    "Kapi_Dis_095": dict(W=0.95, H=2.05, tk=0.060, on=True, tur="dis", renk=(0.56, 0.34, 0.22)),
    "Kapi_Dis_088_Bahce": dict(W=0.88, H=2.03, tk=0.055, on=False, tur="bahce", renk=(0.36, 0.55, 0.60)),
    "Kapi_Veranda_150": dict(W=1.50, H=2.03, tk=0.050, on=False, tur="veranda", renk=(0.42, 0.58, 0.72)),
}

def dikdortgen_kalip(bm, nokta2, y0, y1):
    """xz duzleminde cokgen (nokta2: [(x, z)]) -> y0..y1 arasi prizma."""
    a = [bm.verts.new((x, y0, z)) for x, z in nokta2]; b = [bm.verts.new((x, y1, z)) for x, z in nokta2]; n = len(nokta2)
    bm.faces.new(a); bm.faces.new(list(reversed(b)))
    for i in range(n): bm.faces.new((a[i], b[i], b[(i + 1) % n], a[(i + 1) % n]))

def anahtar_deligi(bm, x, z, y, s, olcek=1.0):
    """Anahtar deligi (daire + uzun kuyruk), yuz normali s yonunde, 1,2 mm kabarik (koyu)."""
    pts = [(0.0042 * olcek * math.cos(math.radians(a)), 0.004 * olcek + 0.0042 * olcek * math.sin(math.radians(a))) for a in range(-50, 231, 28)]
    pts += [(-0.0026 * olcek, -0.009 * olcek), (0.0026 * olcek, -0.009 * olcek)]
    dikdortgen_kalip(bm, [(x + px, z + pz) for px, pz in pts], y, y + s * 0.0012)

def rozet(bm, x, z, y, s, r=0.026, d=0.009, dilim=16):
    """Yuvarlak rozet: yuzu y'de, s yonune kabarik."""
    torna(bm, [(0, 0), (r, 0), (r, d * 0.45), (r * 0.82, d), (0, d)], dilim, c=(x, y, z), rot=(90 if s < 0 else -90, 0, 0))

def kol(bm, x, z, y, s, yon):
    """Basma kol: rozet + boyun + yatay kol (yon: kolun uzandigi x yonu, menteseye dogru)."""
    rozet(bm, x, z, y, s)
    boru(bm, [(x, y + s * 0.006, z), (x, y + s * 0.046, z)], [0.0085, 0.0095], 10)
    uc = [(x, y + s * 0.050, z), (x + yon * 0.03, y + s * 0.054, z), (x + yon * 0.075, y + s * 0.055, z - 0.002), (x + yon * 0.112, y + s * 0.052, z - 0.007)]
    boru(bm, uc, [0.0105, 0.0098, 0.0094, 0.0098], 10)
    kure(bm, uc[-1], 0.0098, dilim=10, kat=5)
    kure(bm, uc[0], 0.0105, dilim=10, kat=5)

def kanat_kur(ad, x0, x1, z0, z1, yi, yo, s, v, mentese_x, kol_x, kol_yon, renk_m, pano_m, cam_m, kol_m, koyu_m):
    """Tek kanat: cerceve + gomme panolar (+ cam), kol, kilit. Pivot mentese ekseninde (x, y_h, 0)."""
    tk = abs(yo - yi); yc = (yi + yo) / 2; W = x1 - x0; H = z1
    yh = yo + s * 0.002
    rd = 0.006          # pano gomme derinligi
    sw = 0.10 if W > 0.6 else 0.085       # dikme genisligi
    tur = v["tur"]
    # --- bos acikliklar (kanat yerel x: x0..x1)
    xa, xb = x0 + sw, x1 - sw
    if tur == "ic":
        bol = [("pano", xa, xb, z0 + 0.19, 0.90), ("pano", xa, xb, 1.06, H - 0.10)]
        kol_z = 1.00
    elif tur == "dis":
        bol = [("pano", xa, xb, z0 + 0.22, 0.86), ("pano", xa, xb, 1.08, H - 0.11)]
        kol_z = 1.00
    elif tur == "bahce":
        bol = [("pano", xa, xb, z0 + 0.20, 0.88), ("cam", xa, xb, 1.08, H - 0.10)]
        kol_z = 1.00
    else:   # veranda: ust cam, alt pano
        bol = [("pano", xa, xb, z0 + 0.20, 0.80), ("cam", xa, xb, 0.96, H - 0.09)]
        kol_z = 1.00
    bm = bmesh.new()
    # cekirdek (ince) + cerceve (tam kalinlik): acikliklarda 6 mm gomme
    for tip, a0, a1, b0, b1 in bol:   # ince cekirdek yalniz pano bolmelerinde (cam bolmesi bos kalir)
        if tip == "pano": kutu(bm, ((a0 + a1) / 2, yc, (b0 + b1) / 2), (a1 - a0 + 0.004, tk - 2 * rd, b1 - b0 + 0.004))
    for xx0, xx1 in ((x0, xa), (xb, x1)):
        kutu(bm, ((xx0 + xx1) / 2, yc, (z0 + z1) / 2), (xx1 - xx0, tk, z1 - z0), pah=0.006, kose=1)
    zs = sorted([z0, z1] + [b[3] for b in bol] + [b[4] for b in bol])
    raylar = [(zs[i], zs[i + 1]) for i in range(0, len(zs), 2)]   # bosluk arasi dolu bantlar
    for za, zb in raylar:
        if zb - za > 0.002: kutu(bm, ((xa + xb) / 2, yc, (za + zb) / 2), (xb - xa + 0.004, tk, zb - za), pah=0.006, kose=1)
    # cam bolmesi: kayit (muntin) cubuklari kanat renginde
    for tip, a0, a1, b0, b1 in bol:
        if tip != "cam": continue
        nx = 2; nz = 3 if (b1 - b0) > 0.9 else 2
        for i in range(1, nx): kutu(bm, (a0 + (a1 - a0) * i / nx, yc, (b0 + b1) / 2), (0.022, tk - 0.012, b1 - b0), pah=0.004, kose=1)
        for j in range(1, nz): kutu(bm, ((a0 + a1) / 2, yc, b0 + (b1 - b0) * j / nz), (a1 - a0, tk - 0.012, 0.022), pah=0.004, kose=1)
    kan = nesne(ad, bm, renk_m, pivot=(mentese_x, yh, 0.0), aci=50)
    # --- panolar (yukseltilmis alan): ayri renk yuvasi
    bm = bmesh.new()
    for tip, a0, a1, b0, b1 in bol:
        if tip != "pano": continue
        kutu(bm, ((a0 + a1) / 2, yc, (b0 + b1) / 2), (a1 - a0 - 0.006, tk - 2 * rd + 0.007, b1 - b0 - 0.006), pah=min(0.03, (a1 - a0) * 0.12), kose=1)
    nesne("KapiPano", bm, pano_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan, aci=50)
    # --- cam
    if any(b[0] == "cam" for b in bol):
        bm = bmesh.new()
        for tip, a0, a1, b0, b1 in bol:
            if tip == "cam": kutu(bm, ((a0 + a1) / 2, yc, (b0 + b1) / 2), (a1 - a0 + 0.006, 0.006, b1 - b0 + 0.006))
        nesne("KapiCam", bm, cam_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan, yumusak=False)
    # --- kol (iki yuz), rozetler
    bm = bmesh.new(); bmk = bmesh.new()
    for f in (-1, 1):
        yy = yc + f * tk / 2
        if tur in ("dis", "bahce"):
            # uzun ayna (plaka) + kol + silindir kilit
            kutu(bm, (kol_x, yy + f * 0.004, kol_z - 0.06), (0.048, 0.008, 0.235), pah=0.004, kose=2)
            kol(bm, kol_x, kol_z, yy + f * 0.008, f, kol_yon)
            silindir(bm, (kol_x, yy + f * 0.011, kol_z - 0.13), 0.011, 0.0105, 0.008, 16, rot=(90, 0, 0))
            kutu(bmk, (kol_x, yy + f * 0.0155, kol_z - 0.13), (0.0024, 0.0012, 0.012))
            if tur == "dis":   # ikinci (gomme) kilit
                rozet(bm, kol_x, kol_z + 0.24, yy, f, r=0.021, d=0.007, dilim=16)
                silindir(bm, (kol_x, yy + f * 0.009, kol_z + 0.24), 0.0115, 0.011, 0.006, 16, rot=(90, 0, 0))
                kutu(bmk, (kol_x, yy + f * 0.0125, kol_z + 0.24), (0.0024, 0.0012, 0.012))
        else:
            kol(bm, kol_x, kol_z, yy, f, kol_yon)
            rozet(bm, kol_x, kol_z - 0.085, yy, f, r=0.019, d=0.007, dilim=16)
            anahtar_deligi(bmk, kol_x, kol_z - 0.085, yy + f * 0.0068, f)
    nesne("KapiKolu", bm, kol_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan)
    if tur == "dis":   # durbun (iki yuz) + mercek
        bmd = bmesh.new()
        dx = (x0 + x1) / 2
        for f in (-1, 1):
            yy = yc + f * tk / 2
            torna(bmd, [(0, 0), (0.016, 0), (0.016, 0.004), (0.012, 0.010), (0.0085, 0.011), (0.0085, 0.006), (0, 0.006)], 18, c=(dx, yy, 1.55), rot=(90 if f < 0 else -90, 0, 0))
            torna(bmk, [(0, 0), (0.0084, 0), (0.0084, 0.0075), (0, 0.0085)], 14, c=(dx, yy, 1.55), rot=(90 if f < 0 else -90, 0, 0))
        nesne("KapiDurbunu", bmd, kol_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan)
        bmt = bmesh.new()
        kutu(bmt, ((x0 + x1) / 2, yo + s * 0.0015, z0 + 0.12), (W - 0.12, 0.003, 0.2), pah=0.0015, kose=1)
        nesne("KapiTekmelik", bmt, kol_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan)
    if len(bmk.verts): nesne("KapiKilit", bmk, koyu_m, pivot=(mentese_x, yh, 0.0), ebeveyn=kan)
    else: bmk.free()
    return kan

def kapi(ad):
    v = VARYANTLAR[ad]; W, H, tk, on = v["W"], v["H"], v["tk"], v["on"]
    s = -1 if on else 1                    # kanadin acildigi y yonu
    cift = v["tur"] == "veranda"
    Wi = W + 2 * G if not cift else W + 3 * G
    Hi = H + G
    m_kasa = malz("Kasa", KASA_R, 0.6); m_kan = malz("Kanat", v["renk"], 0.55)
    m_pano = malz("Pano", tuple(c * 0.9 for c in v["renk"]), 0.6); m_kol = malz("Pirinc", PIRINC, 0.3, 0.8)
    m_koyu = malz("Koyu", KOYU, 0.5); m_cam = malz("Cam", CAM, 0.05, 0.0, 0.35); m_men = malz("Mentese", (0.78, 0.74, 0.66), 0.35, 0.7)
    # ---------------- kasa + pervaz + durdurucu citalar
    bm = bmesh.new()
    for sx in (-1, 1):
        kutu(bm, (sx * (Wi / 2 + JT / 2), 0, (Hi + JT) / 2), (JT, T, Hi + JT), pah=0.002, kose=1)
    kutu(bm, (0, 0, Hi + JT / 2), (Wi + 2 * JT, T, JT), pah=0.002, kose=1)
    yo = s * (T / 2 - E); yi = yo - s * tk
    for sx in (-1, 1):   # durdurucu: kanadin ardinda, kasadan 12 mm iceri
        kutu(bm, (sx * (Wi / 2 - 0.006), yi - s * 0.008, Hi / 2), (0.012, 0.016, Hi), pah=0.002, kose=1)
    kutu(bm, (0, yi - s * 0.008, Hi - 0.006), (Wi, 0.016, 0.012), pah=0.002, kose=1)
    xa = Wi / 2 + RV; zt = Hi + RV
    for f in (-1, 1):        # iki yuzde pervaz: taban tahta + dis kenarda kabarik citasi; basta tac
        y0 = f * (T / 2 + PC / 2)
        for sx in (-1, 1):
            kutu(bm, (sx * (xa + CW / 2), y0, zt / 2), (CW, PC, zt), pah=0.004, kose=1)
            kutu(bm, (sx * (xa + CW * 0.72), y0 + f * 0.006, zt / 2), (CW * 0.42, PC, zt), pah=0.005, kose=1)
            kutu(bm, (sx * (xa + CW / 2 + 0.004), y0 + f * 0.002, 0.11), (CW + 0.014, PC + 0.004, 0.22), pah=0.004, kose=1)   # taban (plinth) bloku
        kutu(bm, (0, y0, zt + CW * 0.55), (2 * (xa + CW), PC, CW * 1.1), pah=0.004, kose=1)
        kutu(bm, (0, y0 + f * 0.005, zt + CW * 1.1 + 0.007), (2 * (xa + CW) + 0.03, PC + 0.012, 0.018), pah=0.006, kose=2)
    nesne("KapiKasa", bm, m_kasa, aci=50)
    # ---------------- kanat(lar)
    kanatlar = []
    if not cift:
        hx = -Wi / 2 + G / 2
        k = kanat_kur("Kapi", -W / 2, W / 2, ALT, H, yi, yo, s, v, hx, W / 2 - 0.065, -1, m_kan, m_pano, m_cam, m_kol, m_koyu)
        kanatlar.append((k, hx))
    else:
        w2 = (Wi - 3 * G) / 2
        hl, hr = -Wi / 2 + G / 2, Wi / 2 - G / 2
        k1 = kanat_kur("KapiSol", -Wi / 2 + G, -Wi / 2 + G + w2, ALT, H, yi, yo, s, v, hl, -Wi / 2 + G + w2 - 0.055, -1, m_kan, m_pano, m_cam, m_kol, m_koyu)
        k2 = kanat_kur("KapiSag", Wi / 2 - G - w2, Wi / 2 - G, ALT, H, yi, yo, s, v, hr, Wi / 2 - G - w2 + 0.055, 1, m_kan, m_pano, m_cam, m_kol, m_koyu)
        kanatlar += [(k1, hl), (k2, hr)]
    # ---------------- menteseler (kasada, eksen uzerinde; kanatla birlikte donmez ama eksen ortak oldugu icin dogru gorunur)
    bm = bmesh.new()
    zler = [0.22, H - 0.26] if v["tur"] == "ic" else [0.22, H / 2 + 0.05, H - 0.26]
    yh = yo + s * 0.002
    for _, hx in kanatlar:
        for z in zler:
            silindir(bm, (hx, yh, z), 0.0075, 0.0075, 0.095, 12)
            kure(bm, (hx, yh, z + 0.051), 0.0064, dilim=10, kat=4)
            kure(bm, (hx, yh, z - 0.051), 0.0064, dilim=10, kat=4)
    nesne("Menteseler", bm, m_men)
    return [k for k, _ in kanatlar], dict(Wi=Wi, Hi=Hi, yo=yo, yi=yi, s=s, yh=yh)

# ---------------------------------------------------------------- onizleme baglami (disa aktarilmaz)
def duvar_baglam(Wi, Hi, delik=True, genis=2.4, yuk=2.6):
    m = malz("_Duvar", (0.93, 0.86, 0.74), 0.9); bm = bmesh.new()
    if delik:
        a = Wi / 2 + JT
        kutu(bm, (-(a + genis / 2) / 2, 0, yuk / 2), (genis / 2 - a, T, yuk))
        kutu(bm, ((a + genis / 2) / 2, 0, yuk / 2), (genis / 2 - a, T, yuk))
        kutu(bm, (0, 0, (Hi + JT + yuk) / 2), (2 * a, T, yuk - Hi - JT))
    else:
        kutu(bm, (0, 0, yuk / 2), (genis, T, yuk))
    s = malz("_Supurgelik", (0.80, 0.70, 0.58), 0.8)
    d = nesne("_Duvar", bm, m, yumusak=False)
    bm = bmesh.new()
    for f in (-1, 1):
        if delik:
            a = Wi / 2 + RV + CW + 0.01
            kutu(bm, (-(a + genis / 2) / 2, f * (T / 2 + 0.006), 0.045), (genis / 2 - a, 0.012, 0.09), pah=0.003, kose=1)
            kutu(bm, ((a + genis / 2) / 2, f * (T / 2 + 0.006), 0.045), (genis / 2 - a, 0.012, 0.09), pah=0.003, kose=1)
        else:
            kutu(bm, (0, f * (T / 2 + 0.006), 0.045), (genis, 0.012, 0.09), pah=0.003, kose=1)
    su = nesne("_Supurgelik", bm, s)
    return [d, su]

def eski_kapi():
    """Eski Kutu3B kapi (SahneKurucu.Banyo/Dunya23Oda: KapiKasa 0,04x2,08x0,94 + Kapi 0,06x2,0x0,82 + KapiKolu) duvar yuzune yapisik."""
    bm = bmesh.new(); kutu(bm, (0, -T / 2 - 0.02 + 0.005, 1.04), (0.94, 0.04, 2.08), pah=0.004)
    nesne("EskiKasa", bm, malz("EskiKasa", (0.86, 0.84, 0.78), 0.6))
    bm = bmesh.new(); kutu(bm, (0, -T / 2 - 0.03 + 0.01, 1.0), (0.82, 0.06, 2.0), pah=0.003)
    nesne("EskiKapi", bm, malz("EskiKapi", (0.95, 0.93, 0.88), 0.6))
    bm = bmesh.new(); kutu(bm, (0.32, -T / 2 - 0.07, 1.0), (0.05, 0.07, 0.05), pah=0.012)
    nesne("EskiKol", bm, malz("Pirinc", PIRINC, 0.3, 0.8))

def ac(kanatlar, bilgi, derece):
    for k in kanatlar:
        sol = k.location.x < 0
        # sol mentese: -Y'ye acmak icin -derece (s=-1), +Y'ye acmak icin +derece; sag mentese tersi
        a = math.radians(derece) * (1 if bilgi["s"] > 0 else -1)
        k.rotation_euler = (0, 0, a if sol else -a)

if __name__ == "__main__":
    ON_GOR = ("on", (0.0, -1.0, 0.05))
    UC = ("34", (0.85, -1.0, 0.32))
    ARKA34 = ("arka34", (0.85, 1.0, 0.32))
    sonuc = {}
    for ad in VARYANTLAR:
        o_.temizle()
        kanatlar, bilgi = kapi(ad)
        sonuc[ad] = o_.disa_aktar(ad)
        model = [x for x in bpy.context.scene.objects if x.type == 'MESH']
        baglam = duvar_baglam(bilgi["Wi"], bilgi["Hi"])
        on_cik = os.path.join(o_.ONIZLEME, ad)
        o_.render(on_cik, [ON_GOR], odak=model, boyut=(560, 760), uzak_carpan=1.12)
        ac(kanatlar, bilgi, 38)
        o_.render(on_cik, [UC if bilgi["s"] < 0 else ARKA34], odak=model, boyut=(560, 760), uzak_carpan=1.18)
    # eski kapi (karsilastirma)
    o_.temizle(); eski_kapi(); model = [x for x in bpy.context.scene.objects if x.type == 'MESH']
    duvar_baglam(0.94, 2.08, delik=False)
    o_.render(os.path.join(o_.ONIZLEME, "Eski_Kapi"), [("on", (0.0, -1.0, 0.05)), ("34", (0.85, -1.0, 0.32))], odak=model, boyut=(560, 760), uzak_carpan=1.12)
    # kaynak .blend: butun varyantlar yan yana (kapali)
    o_.temizle(); x = 0.0
    for ad in VARYANTLAR:
        once = set(bpy.data.objects); kapi(ad)
        yeni = [o for o in bpy.data.objects if o not in once]
        o_.koleksiyona_al(ad, yeni, (x, 0, 0)); x += VARYANTLAR[ad]["W"] + 0.8
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(o_.BURA, "kapilar.blend"))
    for ad, (t, s) in sonuc.items(): print(f"[OZET] {ad}: {t} ucgen, sorun {s}")
