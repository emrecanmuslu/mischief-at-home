# Acilir Kapakli / Cekmeceli / Ici Oyuk Mobilyalar — 14 FBX Revizyonu (Unity Acilir.cs uyumlu!)
# Tum kapaklar mentese kenarina pivotlu (kulplari child); tum cekmeceler 3B oyuk kutu + kulp child;
# tum govdeler ici oyuk (esya saklanabilir / yuva konabilir).
import bpy, bmesh, math, os, sys
from mathutils import Vector

YAPI_DIR = os.path.dirname(os.path.abspath(__file__))
MOB_DIR  = os.path.abspath(os.path.join(YAPI_DIR, "..", "mobilya_yenileme"))
D2_DIR   = os.path.abspath(os.path.join(YAPI_DIR, "..", "dunya2"))
for p in (YAPI_DIR, D2_DIR):
    if p not in sys.path: sys.path.insert(0, p)

from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube
from acilir_yardimci import (
    parca_pivot, add_hollow_box, yap_cekmece, yap_kapak, disa_aktar_hiyerarsi, render_kapali_ve_acik
)

PREV_YAPI = os.path.join(YAPI_DIR, "onizleme")
PREV_MOB  = os.path.join(MOB_DIR,  "onizleme")
PREV_AC   = os.path.join(YAPI_DIR, "onizleme_acilir")
os.makedirs(PREV_AC, exist_ok=True)

def ac_cek(ad, dist=0.22):
    o = bpy.data.objects.get(ad)
    if o: o.location.y -= dist

def ac_kap(ad, deg_z=0, deg_x=0):
    o = bpy.data.objects.get(ad)
    if o:
        o.rotation_euler.z += math.radians(deg_z)
        o.rotation_euler.x += math.radians(deg_x)

# 1. Yapi_TVUnitesi (Ici oyuk konsol + orta acik raf + 2 acilir cekmece + TV + Ekran)
def m_tv_unitesi():
    m_mese = mat("Mese",(0.70,0.50,0.32),0.74)
    m_krem = mat("Krem",(0.96,0.92,0.84),0.68)
    m_ic   = mat("AhsapIc",(0.84,0.72,0.56),0.82)
    m_alt  = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    # Ici oyuk konsol kasasi + 2 ic dikme + orta raf
    add_hollow_box(bm, (0, 0, 0.32), (1.42, 0.44, 0.40), wall=0.028, open_front=True, bevel=0.008)
    for sx in (-0.23, 0.23): add_box(bm, (sx, 0.01, 0.32), (0.026, 0.40, 0.35)) # cekmece bolmeleri
    add_box(bm, (0, 0.01, 0.32), (0.44, 0.38, 0.024)) # orta acik raf
    for sx in (-0.62, 0.62):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.06), 0.025, 0.018, 0.12, 10)
    parca("Konsol", bm, m_mese)
    # 2 bagimsiz 3B oyuk cekmece (sol ve sag)
    yap_cekmece("Cekmece_Sol", (-0.46, -0.22, 0.32), (0.43, 0.024, 0.32), 0.34, m_krem, m_ic, m_alt, "topuz")
    yap_cekmece("Cekmece_Sag", ( 0.46, -0.22, 0.32), (0.43, 0.024, 0.32), 0.34, m_krem, m_ic, m_alt, "topuz")
    # TV + Ekran
    bm = bmesh.new()
    add_box(bm, (0, 0.02, 0.86), (1.06, 0.055, 0.62), bevel=0.012)
    add_box(bm, (0, 0.02, 0.54), (0.16, 0.16, 0.06)); add_box(bm, (0, 0.02, 0.58), (0.06, 0.06, 0.10))
    parca("TV", bm, mat("Koyu",(0.18,0.20,0.24),0.32))
    bm = bmesh.new(); add_box(bm, (0, -0.012, 0.86), (0.98, 0.015, 0.54)); parca("Ekran", bm, mat("Ekran",(0.32,0.48,0.60),0.12), yumusak=False)
    return lambda: (ac_cek("Cekmece_Sol", 0.22), ac_cek("Cekmece_Sag", 0.14))

# 2. Yapi_DresuarAyna (Ici oyuk konsol + 2 acilir cekmece + ayna)
def m_dresuar_ayna():
    m_cev  = mat("Ceviz",(0.58,0.38,0.24),0.72)
    m_cev2 = mat("CevizOn",(0.64,0.44,0.28),0.68)
    m_ic   = mat("AhsapIc",(0.84,0.72,0.56),0.82)
    m_alt  = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.75), (1.16, 0.38, 0.16), wall=0.024, open_front=True, bevel=0.006)
    add_box(bm, (0, 0.01, 0.75), (0.024, 0.34, 0.12)) # orta bolme
    for sx in (-0.50, 0.50):
        for sy in (-0.14, 0.14): add_cyl(bm, (sx, sy, 0.34), 0.026, 0.018, 0.68, 10)
    add_box(bm, (0, 0, 0.22), (1.02, 0.30, 0.03)) # alt raf
    parca("Dresuar", bm, m_cev)
    yap_cekmece("Cekmece_Sol", (-0.28, -0.19, 0.75), (0.52, 0.022, 0.115), 0.30, m_cev2, m_ic, m_alt, "topuz")
    yap_cekmece("Cekmece_Sag", ( 0.28, -0.19, 0.75), (0.52, 0.022, 0.115), 0.30, m_cev2, m_ic, m_alt, "topuz")
    bm = bmesh.new(); add_torus(bm, (0, 0.14, 1.46), 0.38, 0.032, 24, 8, (90,0,0)); parca("AynaCerceve", bm, m_alt)
    bm = bmesh.new(); add_cyl(bm, (0, 0.14, 1.46), 0.35, 0.35, 0.015, 24, (90,0,0)); parca("Ayna", bm, mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95))
    return lambda: (ac_cek("Cekmece_Sol", 0.20), ac_cek("Cekmece_Sag", 0.12))

# 3. Yapi_MutfakTezgahSeti (Ici oyuk alt/ust dolap + 4 cekmece + 4 alt kapak + 4 ust kapak + evye + ocak)
def m_mutfak_tezgah():
    m_krem  = mat("Krem",(0.96,0.93,0.86),0.72)
    m_krem2 = mat("KremAcik",(0.99,0.97,0.92),0.68)
    m_ic    = mat("AhsapIc",(0.86,0.78,0.66),0.82)
    m_mint  = mat("Mint",(0.62,0.82,0.78),0.70)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    # Alt dolap ici oyuk (4 bolmeli + orta raf)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.44), (2.10, 0.62, 0.84), wall=0.028, open_front=True, bevel=0.006)
    for sx in (-0.50, 0.0, 0.50): add_box(bm, (sx, 0.01, 0.44), (0.024, 0.56, 0.78))
    add_box(bm, (0, 0.02, 0.61), (2.04, 0.56, 0.024)) # cekmece alt rafi
    add_box(bm, (0, 0.04, 0.32), (2.04, 0.50, 0.024)) # dolap ic rafi
    parca("AltDolap", bm, m_krem)
    # 4 ayri 3B oyuk cekmece + 4 ayri menteseli alt kapak
    xs = (-0.75, -0.25, 0.25, 0.75)
    for i, sx in enumerate(xs, 1):
        yap_cekmece(f"Cekmece_{i}", (sx, -0.315, 0.72), (0.45, 0.024, 0.16), 0.46, m_krem2, m_ic, m_alt, "cubuk")
        ment = "sol" if i % 2 == 1 else "sag"
        ktar = "sag" if ment == "sol" else "sol"
        yap_kapak(f"Kapak_Alt_{i}", (sx, -0.315, 0.33), (0.45, 0.024, 0.52), ment, m_krem2, m_alt, kulp_taraf=ktar, kulp_z_off=0.14)
    # Tezgah
    bm = bmesh.new(); add_box(bm, (0, 0, 0.88), (2.16, 0.66, 0.05), bevel=0.008); parca("Tezgah", bm, mat("Mese",(0.70,0.50,0.32),0.70))
    # Ust dolap ici oyuk + 4 menteseli ust kapak
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0.12, 1.76), (2.10, 0.36, 0.64), wall=0.026, open_front=True, bevel=0.006)
    for sx in (-0.50, 0.0, 0.50): add_box(bm, (sx, 0.13, 1.76), (0.022, 0.31, 0.58))
    add_box(bm, (0, 0.14, 1.76), (2.04, 0.28, 0.022)) # ic raf
    parca("UstDolap", bm, m_mint)
    for i, sx in enumerate(xs, 1):
        ment = "sol" if i % 2 == 1 else "sag"
        ktar = "sag" if ment == "sol" else "sol"
        yap_kapak(f"Kapak_Ust_{i}", (sx, -0.065, 1.76), (0.45, 0.024, 0.58), ment, m_mint, m_alt, kulp_taraf=ktar, kulp_z_off=-0.18)
    # Evye + musluk + ocak
    bm = bmesh.new()
    add_box(bm, (-0.52, 0, 0.905), (0.56, 0.42, 0.02))
    add_tube(bm, [Vector((-0.52,0.22,0.91)), Vector((-0.52,0.22,1.16)), Vector((-0.52,0.06,1.16)), Vector((-0.52,0.06,1.10))], 0.014, 8)
    parca("EvyeMusluk", bm, mat("Krom",(0.80,0.82,0.86),0.20,0.90))
    bm = bmesh.new()
    add_box(bm, (0.52, 0, 0.91), (0.64, 0.48, 0.02))
    for dx in (-0.16, 0.16):
        for dy in (-0.12, 0.12): add_cyl(bm, (0.52+dx, dy, 0.93), 0.075, 0.075, 0.015, 14)
    parca("Ocak", bm, mat("Koyu",(0.20,0.22,0.24),0.38))
    return lambda: (ac_cek("Cekmece_1", 0.24), ac_kap("Kapak_Alt_2", deg_z=95), ac_kap("Kapak_Ust_3", deg_z=-95))

# 4. Yapi_MutfakTezgahTekil (Mevcut MtfTezgahCekmeceli / MtfTezgahKilitli 1-1: solda 3 cekmece + sagda 2 menteseli kapak!)
def m_mutfak_tezgah_tekil():
    m_krem  = mat("Krem",(0.96,0.93,0.86),0.72)
    m_krem2 = mat("KremAcik",(0.99,0.97,0.92),0.68)
    m_ic    = mat("AhsapIc",(0.86,0.78,0.66),0.82)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.44), (1.36, 0.62, 0.84), wall=0.028, open_front=True, bevel=0.008)
    add_box(bm, (-0.12, 0.01, 0.44), (0.026, 0.56, 0.78)) # sol cekmece blogu ile sag dolap bolmesi
    add_box(bm, ( 0.27, 0.03, 0.42), (0.76,  0.50, 0.024)) # sag dolap ic rafi
    parca("Govde", bm, m_krem)
    # Solda 3 acilir 3B cekmece
    for idx, sz in enumerate((0.18, 0.44, 0.70), 1):
        yap_cekmece(f"Cekmece_{idx}", (-0.39, -0.315, sz), (0.48, 0.024, 0.22), 0.46, m_krem2, m_ic, m_alt, "cubuk")
    # Sagda 2 menteseli kapak (Kapak_Sol sol kenardan, Kapak_Sag sag kenardan acilir!)
    yap_kapak("Kapak_Sol", (0.08, -0.315, 0.44), (0.36, 0.024, 0.74), "sol", m_krem2, m_alt, kulp_taraf="sag", kulp_z_off=0.08)
    yap_kapak("Kapak_Sag", (0.46, -0.315, 0.44), (0.36, 0.024, 0.74), "sag", m_krem2, m_alt, kulp_taraf="sol", kulp_z_off=0.08)
    bm = bmesh.new(); add_box(bm, (0, 0, 0.88), (1.42, 0.66, 0.05), bevel=0.008); parca("Tezgah", bm, mat("Mese",(0.70,0.50,0.32),0.70))
    return lambda: (ac_cek("Cekmece_3", 0.25), ac_cek("Cekmece_2", 0.14), ac_kap("Kapak_Sol", deg_z=-95), ac_kap("Kapak_Sag", deg_z=95))

# 5. Yapi_MutfakOcakFirin (Mevcut MtfOcak 1-1: ici oyuk firin + izgara + alt menteseli FirinKapak + 4 ocak dugmesi!)
def m_mutfak_ocak():
    m_krem = mat("Krem",(0.96,0.93,0.86),0.65)
    m_koyu = mat("FirinIc",(0.22,0.24,0.27),0.45)
    m_krom = mat("Krom",(0.82,0.84,0.88),0.20,0.90)
    m_cam  = mat("FirinCam",(0.26,0.32,0.38),0.10,coat=0.90)
    bm = bmesh.new()
    # Dis govde: alt firin haznesi ici oyuk + ust kontrol paneli seridi
    add_hollow_box(bm, (0, 0, 0.38), (0.72, 0.62, 0.68), wall=0.045, open_front=True, bevel=0.010)
    add_box(bm, (0, 0, 0.79), (0.72, 0.62, 0.16), bevel=0.010) # ust kontrol/ocak govdesi
    for sx in (-0.30, 0.30):
        for sy in (-0.25, 0.25): add_cyl(bm, (sx, sy, 0.02), 0.028, 0.024, 0.04, 8)
    parca("Govde", bm, m_krem)
    # Firin ic haznesi + izgara rafi
    bm = bmesh.new()
    for sx in (-0.22, -0.11, 0.0, 0.11, 0.22): add_cyl(bm, (sx, 0.02, 0.36), 0.006, 0.006, 0.46, 6, (90,0,0))
    for sy in (-0.18, 0.22): add_cyl(bm, (0, sy, 0.36), 0.007, 0.007, 0.54, 6, (0,90,0))
    parca("FirinIzgara", bm, m_krom)
    # Alt menteseden one-asagi acilan firin kapagi + cam + krom tutamak child!
    fk = yap_kapak("FirinKapak", (0, -0.315, 0.38), (0.64, 0.032, 0.58), "alt_on", m_krem, m_krom, bevel=0.010)
    bm_c = bmesh.new(); add_box(bm_c, (0, -0.322, 0.36), (0.48, 0.026, 0.34), bevel=0.008)
    parca_pivot("FirinKapak_Cam", bm_c, m_cam, pivot=(0, -0.315, 0.09), parent=fk, yumusak=False)
    # Ust 4'lu ocak gozleri
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.875), (0.66, 0.56, 0.02))
    for dx in (-0.16, 0.16):
        for dy in (-0.13, 0.13): add_cyl(bm, (dx, dy, 0.895), 0.085, 0.080, 0.022, 16)
    parca("OcakUst", bm, m_koyu)
    # 4 ayri donebilen ocak dugmesi
    for i, sx in enumerate((-0.22, -0.08, 0.08, 0.22)):
        bm_d = bmesh.new()
        add_cyl(bm_d, (sx, -0.325, 0.79), 0.024, 0.022, 0.028, 12, (90,0,0))
        add_box(bm_d, (sx, -0.340, 0.795), (0.008, 0.010, 0.026))
        parca_pivot(f"Dugme_{i}", bm_d, m_koyu, pivot=(sx, -0.315, 0.79))
    return lambda: ac_kap("FirinKapak", deg_x=78)

# 6. Yapi_MutfakAdasi (Ici oyuk govde + 3 acilir cekmece + 3 menteseli alt kapak + 3 bar taburesi)
def m_mutfak_adasi():
    m_turk  = mat("Turkuaz",(0.40,0.68,0.72),0.62)
    m_turk2 = mat("TurkuazAcik",(0.50,0.75,0.79),0.58)
    m_ic    = mat("AhsapIc",(0.86,0.78,0.66),0.82)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0.12, 0.44), (2.06, 0.86, 0.84), wall=0.032, open_front=True, bevel=0.008)
    for sx in (-0.34, 0.34): add_box(bm, (sx, 0.14, 0.44), (0.026, 0.78, 0.78))
    add_box(bm, (0, 0.14, 0.61), (1.98, 0.78, 0.026))
    add_box(bm, (0, 0.16, 0.34), (1.98, 0.70, 0.026))
    parca("Govde", bm, m_turk)
    bm = bmesh.new(); add_box(bm, (0, 0.08, 0.89), (2.22, 1.06, 0.065), bevel=0.014); parca("Mermer", bm, mat("Mermer",(0.97,0.96,0.94),0.20,coat=0.55))
    for idx, sx in enumerate((-0.66, 0.0, 0.66), 1):
        yap_cekmece(f"Cekmece_{idx}", (sx, -0.32, 0.72), (0.58, 0.024, 0.18), 0.56, m_turk2, m_ic, m_alt, "cubuk")
        ment = "sol" if idx != 3 else "sag"
        ktar = "sag" if ment == "sol" else "sol"
        yap_kapak(f"Kapak_{idx}", (sx, -0.32, 0.33), (0.58, 0.024, 0.50), ment, m_turk2, m_alt, kulp_taraf=ktar, kulp_z_off=0.14)
    # Sol kenarda pirinc havlu askisi
    bm = bmesh.new()
    add_cyl(bm, (-1.07, 0.12, 0.72), 0.012, 0.012, 0.48, 8, (90,0,0))
    for sy in (-0.18, 0.18): add_cyl(bm, (-1.04, 0.12+sy, 0.72), 0.012, 0.012, 0.06, 8, (0,90,0))
    parca("HavluAskisi", bm, m_alt)
    # 3 adet bar taburesi (arka tarafta veya on tarafta; tabureler ayri child)
    b_ay, b_ot = bmesh.new(), bmesh.new()
    for sx in (-0.68, 0.0, 0.68):
        add_cyl(b_ot, (sx, 0.74, 0.62), 0.18, 0.17, 0.075, 16)
        add_box(b_ot, (sx, 0.90, 0.76), (0.32, 0.06, 0.22), (-8,0,0), bevel=0.025)
        for a in (45, 135, 225, 315):
            rad = math.radians(a)
            add_tube(b_ay, [Vector((sx+0.11*math.cos(rad), 0.74+0.11*math.sin(rad), 0.60)), Vector((sx+0.18*math.cos(rad), 0.74+0.18*math.sin(rad), 0.0))], 0.018, 6)
        add_torus(b_ay, (sx, 0.74, 0.22), 0.145, 0.012, 14, 6)
    parca("TabureAyak", b_ay, mat("Ahsap",(0.68,0.48,0.30),0.74))
    parca("TabureMinder", b_ot, mat("Mercan",(0.88,0.52,0.44),0.88))
    return lambda: (ac_cek("Cekmece_2", 0.24), ac_kap("Kapak_1", deg_z=-95), ac_kap("Kapak_3", deg_z=95))

# 7. Yapi_BanyoLavaboSeti (Ici oyuk alt dolap + 2 menteseli kapak + lavabo + ici oyuk menteseli Ayna Dolabi!)
def m_banyo_lavabo():
    m_turk  = mat("Turkuaz",(0.46,0.78,0.80),0.50)
    m_turk2 = mat("TurkuazAcik",(0.54,0.84,0.86),0.48)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.25,0.85)
    m_ahsap = mat("Ahsap",(0.70,0.52,0.34),0.74)
    m_cam   = mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95)
    # Alt dolap ici oyuk + ic raf
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.44), (0.94, 0.48, 0.78), wall=0.028, open_front=True, bevel=0.008)
    add_box(bm, (0, 0.03, 0.42), (0.88, 0.38, 0.024)) # ic raf
    for sx in (-0.40, 0.40):
        for sy in (-0.18, 0.18): add_cyl(bm, (sx, sy, 0.04), 0.024, 0.020, 0.08, 8)
    parca("Dolap", bm, m_turk)
    yap_kapak("Kapak_Sol", (-0.225, -0.245, 0.44), (0.43, 0.024, 0.70), "sol", m_turk2, m_alt, kulp_taraf="sag", kulp_tip="topuz", kulp_z_off=0.12)
    yap_kapak("Kapak_Sag", ( 0.225, -0.245, 0.44), (0.43, 0.024, 0.70), "sag", m_turk2, m_alt, kulp_taraf="sol", kulp_tip="topuz", kulp_z_off=0.12)
    bm = bmesh.new(); add_box(bm, (0, 0, 0.85), (0.98, 0.52, 0.05), bevel=0.012); add_cyl(bm, (0,-0.02,0.92), 0.22, 0.25, 0.10, 18); parca("Lavabo", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.7))
    bm = bmesh.new(); add_tube(bm, [Vector((0,0.18,0.88)), Vector((0,0.18,1.06)), Vector((0,0.06,1.06))], 0.013, 8); parca("Batarya", bm, m_alt)
    # Ustte gercek ici oyuk Ayna Dolabi + sol menteseden acilan AynaKapak!
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0.15, 1.50), (0.82, 0.18, 0.74), wall=0.024, open_front=True, bevel=0.006)
    add_box(bm, (0, 0.16, 1.38), (0.76, 0.14, 0.02))
    add_box(bm, (0, 0.16, 1.62), (0.76, 0.14, 0.02))
    parca("AynaDolabi_Govde", bm, m_ahsap)
    ak = yap_kapak("AynaDolabi_Kapak", (0, 0.05, 1.50), (0.80, 0.028, 0.72), "sol", m_ahsap, m_alt, kulp_taraf="sag", kulp_tip="topuz", kulp_z_off=-0.10)
    bm_a = bmesh.new(); add_box(bm_a, (0, 0.032, 1.50), (0.70, 0.012, 0.62))
    parca_pivot("AynaDolabi_Cam", bm_a, m_cam, pivot=(-0.40, 0.05, 1.50), parent=ak, yumusak=False)
    return lambda: (ac_kap("Kapak_Sol", deg_z=-95), ac_kap("Kapak_Sag", deg_z=95), ac_kap("AynaDolabi_Kapak", deg_z=-85))

# 8. Yapi_AynaDolabi (Tekil AynaDolabi.prefab 1-1: ici oyuk, rafsiz (2026-12-26) + sol menteseli kapak + ayna child!)
def m_ayna_dolabi():
    m_ahsap = mat("Ahsap",(0.70,0.52,0.34),0.74)
    m_krem  = mat("Krem",(0.96,0.93,0.86),0.72)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.25,0.85)
    m_cam   = mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.37), (0.78, 0.20, 0.74), wall=0.024, open_front=True, bevel=0.008)
    # ic raf yok (kullanici karari 2026-12-26: raflar arasina esya sigmiyordu): ici tek bolme, esya tabana konur
    parca("Govde", bm, m_krem)
    ak = yap_kapak("Kapak", (0, -0.105, 0.37), (0.76, 0.028, 0.72), "sol", m_ahsap, m_alt, kulp_taraf="sag", kulp_tip="topuz", kulp_z_off=-0.10)
    bm_a = bmesh.new(); add_box(bm_a, (0, -0.122, 0.37), (0.66, 0.012, 0.62))
    parca_pivot("Kapak_Ayna", bm_a, m_cam, pivot=(-0.38, -0.105, 0.37), parent=ak, yumusak=False)
    return lambda: ac_kap("Kapak", deg_z=-90)

# 9. Yapi_BuzdolabiRetro (Ici oyuk 2 bolmeli + 3 ic raf + sag menteseden acilan Kapak_Ust & Kapak_Alt + krom kulplar child!)
def m_buzdolabi_retro():
    m_mint = mat("MintRetro",(0.56,0.84,0.80),0.26,coat=0.55)
    m_ic   = mat("BuzIc",(0.95,0.97,0.98),0.28)
    m_raf  = mat("CamRaf",(0.76,0.90,0.96),0.10,coat=0.90)
    m_krom = mat("Krom",(0.82,0.84,0.88),0.18,0.92)
    bm = bmesh.new()
    # Ici oyuk dis govde + bolme rafi (z=1.32)
    add_hollow_box(bm, (0, 0.02, 0.94), (0.76, 0.64, 1.80), wall=0.045, open_front=True, bevel=0.014)
    add_box(bm, (0, 0.02, 1.32), (0.68, 0.56, 0.045)) # dondurucu / sogutucu ayirici
    parca("Govde", bm, m_mint)
    bm = bmesh.new()
    for sz in (0.42, 0.74, 1.04, 1.56): add_box(bm, (0, 0.04, sz), (0.65, 0.50, 0.022)) # ic raflar
    parca("IcRaflar", bm, m_raf, yumusak=False)
    bm = bmesh.new()
    for sx in (-0.30, 0.30):
        for sy in (-0.24, 0.24): add_cyl(bm, (sx, sy, 0.025), 0.032, 0.028, 0.05, 10)
    parca("Ayaklar", bm, m_krom)
    # 2 ayri sag menteseli retro kapak (kulplari solda, menteseler sagda!)
    yap_kapak("Kapak_Ust", (0, -0.325, 1.59), (0.74, 0.065, 0.49), "sag", m_mint, m_krom, kulp_taraf="sol", kulp_tip="retro_kol", kulp_z_off=-0.04, bevel=0.024)
    yap_kapak("Kapak_Alt", (0, -0.325, 0.68), (0.74, 0.065, 1.24), "sag", m_mint, m_krom, kulp_taraf="sol", kulp_tip="retro_kol", kulp_z_off=0.40, bevel=0.024)
    return lambda: (ac_kap("Kapak_Ust", deg_z=90), ac_kap("Kapak_Alt", deg_z=85))

# 10. Yapi_CalismaMasasi (Sag cekmece blogu ici oyuk + 3 acilir 3B cekmece + sandalye)
def m_calisma_masasi():
    m_beyaz = mat("Beyaz",(0.96,0.94,0.90),0.68)
    m_mese  = mat("Mese",(0.74,0.54,0.34),0.72)
    m_ic    = mat("AhsapIc",(0.86,0.76,0.62),0.82)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    add_box(bm, (0, 0.12, 0.70), (1.16, 0.56, 0.045), bevel=0.010)
    add_hollow_box(bm, (0.38, 0.12, 0.35), (0.36, 0.50, 0.66), wall=0.024, open_front=True, bevel=0.006)
    for sy in (-0.10, 0.34): add_cyl(bm, (-0.50, sy, 0.35), 0.026, 0.020, 0.68, 10)
    parca("Masa", bm, m_beyaz)
    for idx, sz in enumerate((0.16, 0.36, 0.56), 1):
        yap_cekmece(f"Cekmece_{idx}", (0.38, -0.135, sz), (0.30, 0.022, 0.17), 0.40, m_mese, m_ic, m_alt, "topuz")
    bm = bmesh.new()
    add_box(bm, (-0.16,-0.32,0.42), (0.40, 0.38, 0.05), bevel=0.015)
    add_box(bm, (-0.16,-0.50,0.66), (0.40, 0.05, 0.36), (6,0,0), bevel=0.015)
    for dx in (-0.15,0.15):
        for dy in (-0.14,0.14): add_cyl(bm, (-0.16+dx,-0.32+dy,0.21), 0.018, 0.014, 0.42, 8)
    parca("Sandalye", bm, mat("Mercan",(0.90,0.52,0.44),0.80))
    return lambda: (ac_cek("Cekmece_3", 0.22), ac_cek("Cekmece_2", 0.12))

# 11. Mob_Kitaplik (Ust 3 acik raf yuvali + alt ici oyuk dolap + 2 menteseli kapak!)
def m_kitaplik():
    m_mese  = mat("Mese",(0.72,0.52,0.34),0.74)
    m_krem  = mat("Krem",(0.96,0.93,0.86),0.70)
    m_alt   = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    for sx in (-0.49, 0.49): add_box(bm, (sx, 0, 0.88), (0.05, 0.36, 1.66), bevel=0.008)
    for sz in (0.10, 0.58, 0.94, 1.30, 1.68): add_box(bm, (0, 0, sz), (0.98, 0.35, 0.038), bevel=0.006)
    add_box(bm, (0, 0.165, 0.89), (0.98, 0.025, 1.60)) # arka panel
    for sx in (-0.42, 0.42):
        for sy in (-0.12, 0.12): add_cyl(bm, (sx, sy, 0.05), 0.024, 0.018, 0.10, 8)
    parca("Iskelet", bm, m_mese)
    # Altta 2 menteseli dolap kapagi (ici tamamen oyuk — anahtar/esya saklanabilir!)
    yap_kapak("Kapak_Sol", (-0.23, -0.18, 0.34), (0.45, 0.024, 0.44), "sol", m_krem, m_alt, kulp_taraf="sag", kulp_tip="topuz", kulp_z_off=0.06)
    yap_kapak("Kapak_Sag", ( 0.23, -0.18, 0.34), (0.45, 0.024, 0.44), "sag", m_krem, m_alt, kulp_taraf="sol", kulp_tip="topuz", kulp_z_off=0.06)
    # Ust raflarin kenarlarinda minimal renkli kitaplar (raflarin ortasi esya koymak icin bos!)
    b1, b2 = bmesh.new(), bmesh.new()
    add_box(b1, (-0.36, 0.02, 1.44), (0.055, 0.22, 0.24)); add_box(b1, (-0.29, 0.02, 1.42), (0.055, 0.22, 0.20))
    add_box(b1, ( 0.35, 0.02, 1.08), (0.06,  0.22, 0.24))
    add_box(b2, (-0.22, 0.02, 1.43), (0.06,  0.22, 0.22), (0,-10,0))
    add_box(b2, ( 0.27, 0.02, 1.07), (0.055, 0.22, 0.22))
    parca("KitapMercan", b1, mat("Mercan",(0.86,0.44,0.38),0.84))
    parca("KitapTurkuaz", b2, mat("Turkuaz",(0.38,0.68,0.72),0.84))
    return lambda: (ac_kap("Kapak_Sol", deg_z=-95), ac_kap("Kapak_Sag", deg_z=95))

# 12. Mob_Gardirop (Ici tamamen oyuk + ust raf + aski cubugu + 2 menteseli kapak + alt acilir 3B cekmece!)
def m_gardirop():
    m_krem = mat("Krem",(0.96,0.93,0.86),0.72)
    m_mint = mat("MintPastel",(0.70,0.86,0.82),0.68)
    m_ic   = mat("AhsapIc",(0.86,0.78,0.66),0.82)
    m_alt  = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    m_krom = mat("Krom",(0.82,0.84,0.88),0.20,0.90)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 1.00), (1.14, 0.52, 1.80), wall=0.032, open_front=True, bevel=0.010)
    add_box(bm, (0, 0, 1.92), (1.20, 0.56, 0.05), bevel=0.012) # ust tac
    add_box(bm, (0, 0.01, 0.52), (1.08, 0.46, 0.028)) # cekmece ust bolmesi
    add_box(bm, (0, 0.02, 1.56), (1.08, 0.42, 0.026)) # ust ic raf
    for sx in (-0.48, 0.48):
        for sy in (-0.20, 0.20): add_cyl(bm, (sx, sy, 0.05), 0.028, 0.022, 0.10, 8)
    parca("Govde", bm, m_krem)
    bm = bmesh.new(); add_cyl(bm, (0, 0.0, 1.44), 0.014, 0.014, 1.06, 10, (0, 90, 0)); parca("AskiCubugu", bm, m_krom)
    # 2 menteseli uzun kapak + 1 alt acilir 3B cekmece
    yap_kapak("Kapak_Sol", (-0.27, -0.265, 1.20), (0.52, 0.026, 1.32), "sol", m_mint, m_alt, kulp_taraf="sag", kulp_z_off=-0.04)
    yap_kapak("Kapak_Sag", ( 0.27, -0.265, 1.20), (0.52, 0.026, 1.32), "sag", m_mint, m_alt, kulp_taraf="sol", kulp_z_off=-0.04)
    yap_cekmece("Cekmece_Alt", (0, -0.265, 0.31), (1.06, 0.026, 0.36), 0.42, m_mint, m_ic, m_alt, "topuz", kulp_cift=True)
    return lambda: (ac_kap("Kapak_Sol", deg_z=-95), ac_kap("Kapak_Sag", deg_z=95), ac_cek("Cekmece_Alt", 0.26))

# 13. Mob_CekmeceliDolap (Ici oyuk govde + 3 ayri acilir 3B cekmece!)
def m_cekmeceli_dolap():
    m_mese = mat("Mese",(0.72,0.52,0.34),0.74)
    m_krem = mat("Krem",(0.96,0.93,0.86),0.70)
    m_ic   = mat("AhsapIc",(0.86,0.78,0.66),0.82)
    m_alt  = mat("Altin",(0.88,0.70,0.26),0.26,0.84)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.46), (0.88, 0.44, 0.74), wall=0.028, open_front=True, bevel=0.010)
    for sx in (-0.36, 0.36):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.05), 0.026, 0.018, 0.10, 8)
    parca("Govde", bm, m_mese)
    bm = bmesh.new(); add_box(bm, (0, 0, 0.845), (0.94, 0.48, 0.04), bevel=0.010); parca("UstTabla", bm, m_krem)
    for idx, sz in enumerate((0.23, 0.46, 0.69), 1):
        yap_cekmece(f"Cekmece_{idx}", (0, -0.225, sz), (0.80, 0.024, 0.20), 0.36, m_krem, m_ic, m_alt, "topuz", kulp_cift=True)
    return lambda: (ac_cek("Cekmece_3", 0.24), ac_cek("Cekmece_2", 0.14))

# 14. Mob_OyuncakSandigi (Ici tamamen oyuk sandik + arka ust menteseden acilan Kapak!)
def m_oyuncak_sandigi():
    m_krem = mat("Krem",(0.96,0.92,0.84),0.78)
    m_mavi = mat("MaviPastel",(0.52,0.76,0.88),0.72)
    m_sari = mat("Hardal",(0.94,0.74,0.28),0.55)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0, 0.24), (0.82, 0.44, 0.40), wall=0.032, open_front=False, open_top=True, bevel=0.012)
    for sx in (-0.34, 0.34):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.025), 0.028, 0.022, 0.05, 8)
    parca("Govde", bm, m_krem)
    # Arka ust menteseden yukari-geriye acilan kapak!
    yap_kapak("Kapak", (0, 0, 0.47), (0.88, 0.48, 0.06), "ust_arka", m_mavi, bevel=0.018)
    bm = bmesh.new()
    add_box(bm, (0, -0.226, 0.25), (0.14, 0.02, 0.14), (0,0,0), bevel=0.005)
    add_box(bm, (0, -0.226, 0.25), (0.14, 0.02, 0.14), (0,45,0), bevel=0.005)
    parca("YildizSus", bm, m_sari)
    return lambda: ac_kap("Kapak", deg_x=-95)

TUM_ACILIR = [
    (YAPI_DIR, PREV_YAPI, "yapi_09_tv_unitesi.png",         "Yapi_TVUnitesi",         m_tv_unitesi),
    (YAPI_DIR, PREV_YAPI, "yapi_15_dresuar_ayna.png",       "Yapi_DresuarAyna",       m_dresuar_ayna),
    (YAPI_DIR, PREV_YAPI, "yapi_16_mutfak_tezgah.png",      "Yapi_MutfakTezgahSeti",  m_mutfak_tezgah),
    (YAPI_DIR, PREV_YAPI, "yapi_19_mutfak_tezgah_tekil.png","Yapi_MutfakTezgahTekil", m_mutfak_tezgah_tekil),
    (YAPI_DIR, PREV_YAPI, "yapi_20_mutfak_ocak_firin.png",  "Yapi_MutfakOcakFirin",   m_mutfak_ocak),
    (YAPI_DIR, PREV_YAPI, "yapi_03_mutfak_adasi.png",       "Yapi_MutfakAdasi",       m_mutfak_adasi),
    (YAPI_DIR, PREV_YAPI, "yapi_17_banyo_lavabo.png",       "Yapi_BanyoLavaboSeti",   m_banyo_lavabo),
    (YAPI_DIR, PREV_YAPI, "yapi_21_ayna_dolabi.png",        "Yapi_AynaDolabi",        m_ayna_dolabi),
    (YAPI_DIR, PREV_YAPI, "yapi_18_buzdolabi_retro.png",    "Yapi_BuzdolabiRetro",    m_buzdolabi_retro),
    (YAPI_DIR, PREV_YAPI, "yapi_14_calisma_masasi.png",     "Yapi_CalismaMasasi",     m_calisma_masasi),
    (MOB_DIR,  PREV_MOB,  "mob_02_kitaplik.png",            "Mob_Kitaplik",           m_kitaplik),
    (MOB_DIR,  PREV_MOB,  "mob_06_gardirop.png",            "Mob_Gardirop",           m_gardirop),
    (MOB_DIR,  PREV_MOB,  "mob_07_cekmeceli_dolap.png",     "Mob_CekmeceliDolap",     m_cekmeceli_dolap),
    (MOB_DIR,  PREV_MOB,  "mob_12_oyuncak_sandigi.png",     "Mob_OyuncakSandigi",     m_oyuncak_sandigi),
]

# tek model yeniden uretimi (2026-12-26): ACILIR_SADECE=Yapi_AynaDolabi blender -b -P uret_acilir_revize.py
SADECE = os.environ.get("ACILIR_SADECE")
for fbx_dir, prev_dir, png_ad, fbx_ad, fn in TUM_ACILIR:
    if SADECE and fbx_ad != SADECE: continue
    temizle()
    ac_fn = fn()
    disa_aktar_hiyerarsi(fbx_dir, fbx_ad)
    out_p = os.path.join(prev_dir, png_ad)
    render_kapali_ve_acik(out_p, ac_fn)
    # Acilir galeriye de kopyala
    import shutil
    shutil.copy2(out_p, os.path.join(PREV_AC, png_ad))

print("14 ACILIR KAPAKLI / CEKMECELI / ICI OYUK FBX REVIZYONU TAMAM!")
