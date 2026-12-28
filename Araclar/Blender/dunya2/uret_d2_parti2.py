# Dunya 2 — Parti 2 (12 etkilesimli esya + 4 mobilya = 16 model · esya_modelle.py uyumlu ayri-parca + mobil optimizasyonlu)
# Kullanim: blender -b -P Araclar/Blender/dunya2/uret_d2_parti2.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from uret_d2_parti1 import (
    OUT_DIR, PREV_DIR, temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, disa_aktar, render_4aci
)

# ===== 13. D2_Tornavida (0.05 x 0.22 x 0.05) =====
def m_tornavida():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.055), 0.017, 0.019, 0.095, 12); add_sph(bm, (0,0,0.008), 0.017, (1,1,0.55), 10, 6); parca("Sap", bm, mat("Sari",(0.92,0.68,0.20),0.40))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.105), 0.018, 0.011, 0.014, 12); parca("Bilezik", bm, mat("Kirm",(0.84,0.26,0.22),0.42))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.162), 0.0045, 0.0045, 0.105, 8); add_box(bm, (0,0,0.216), (0.011,0.003,0.016)); parca("Mil", bm, mat("Metal",(0.78,0.80,0.82),0.22,0.90))

# ===== 14. D2_MekanikRobot (0.18 x 0.28 x 0.14) =====
def m_mekanik_robot():
    bm = bmesh.new(); add_box(bm, (0,0,0.145), (0.115,0.085,0.115), bevel=0.012); parca("Govde", bm, mat("Turk",(0.32,0.64,0.62),0.36,0.3))
    bm = bmesh.new(); add_box(bm, (0,0,0.235), (0.085,0.075,0.068), bevel=0.010); parca("Bas", bm, mat("Turk2",(0.42,0.72,0.70),0.36,0.3))
    bm = bmesh.new()
    for sx in (-1,1):
        add_box(bm, (sx*0.032,0,0.048), (0.032,0.040,0.075)); add_box(bm, (sx*0.032,-0.008,0.012), (0.038,0.062,0.024))
        add_cyl(bm, (sx*0.074,0,0.140), 0.014, 0.012, 0.095, 10, (12, sx*-14, 0))
    add_cyl(bm, (0,0,0.280), 0.004, 0.004, 0.028, 8)
    parca("KolBacak", bm, mat("Metal",(0.70,0.72,0.75),0.30,0.75))
    bm = bmesh.new()
    for sx in (-0.020,0.020): add_cyl(bm, (sx,-0.039,0.240), 0.011, 0.011, 0.008, 12, (90,0,0))
    add_box(bm, (0,-0.044,0.150), (0.068,0.008,0.045)); add_sph(bm, (0,0,0.296), 0.010, segs=10, rings=6)
    parca("GozPanel", bm, mat("Sari",(0.95,0.74,0.20),0.30,coat=0.4))
    bm = bmesh.new(); add_cyl(bm, (0,0.056,0.150), 0.006, 0.006, 0.030, 8, (90,0,0))
    for sz in (-0.016,0.016): add_torus(bm, (0,0.074,0.150+sz), 0.014, 0.0045, 12, 6, (0,90,0))
    parca("Kurma", bm, mat("Kirm",(0.86,0.28,0.24),0.35))

# ===== 15. D2_BoyaKutusu (0.20 x 0.24 x 0.20) =====
def m_boya_kutusu():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.095), 0.088, 0.088, 0.19, 18); add_torus(bm, (0,0,0.190), 0.088, 0.006, 18, 6); parca("Kutu", bm, mat("Metal",(0.78,0.80,0.82),0.28,0.8))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.095), 0.090, 0.090, 0.105, 18, cap=False); parca("Etiket", bm, mat("Krem",(0.98,0.95,0.89),0.75))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.189), 0.082, 0.082, 0.008, 16)
    # Kenardan akan kirmizi boya damlasi
    add_cyl(bm, (0,-0.091,0.162), 0.010, 0.013, 0.052, 10); add_sph(bm, (0,-0.091,0.135), 0.012, segs=8, rings=6)
    add_cyl(bm, (0.025,-0.088,0.172), 0.007, 0.009, 0.032, 8); parca("Boya", bm, mat("Kirm",(0.84,0.20,0.18),0.22,coat=0.7))
    # Ustte dinlenen firca (sap + kil)
    bm = bmesh.new(); add_box(bm, (-0.02,0.01,0.206), (0.14,0.024,0.012), (0,0,18)); parca("FircaSap", bm, mat("Ahsap",(0.72,0.52,0.34),0.78), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0.068,0.038,0.206), (0.048,0.034,0.014), (0,0,18)); parca("FircaKil", bm, mat("Kirm",(0.84,0.20,0.18),0.45), yumusak=False)

# ===== 16. D2_MasaVantilator (0.26 x 0.36 x 0.20) =====
def m_masa_vantilator():
    bm = bmesh.new(); add_cyl(bm, (0,0.01,0.022), 0.095, 0.072, 0.044, 18); add_cyl(bm, (0,0.03,0.115), 0.018, 0.015, 0.15, 12, (-10,0,0)); add_cyl(bm, (0,0.045,0.215), 0.042, 0.032, 0.095, 14, (90,0,0)); parca("Govde", bm, mat("Mint",(0.54,0.78,0.70),0.38,coat=0.3))
    bm = bmesh.new()
    for i in range(3): add_box(bm, (-0.026+i*0.026, -0.042, 0.044), (0.016,0.020,0.012))
    parca("Dugmeler", bm, mat("Krem",(0.98,0.95,0.89),0.5), yumusak=False)
    bm = bmesh.new(); add_sph(bm, (0,-0.012,0.215), 0.022, segs=10, rings=6)
    for k in range(4):
        a = k*(math.pi/2) + 0.4; R = Matrix.Rotation(a, 3, 'Y')
        add_box(bm, Vector((0,-0.012,0.215)) + R @ Vector((0.056,0,0)), (0.088,0.008,0.038), (18, math.degrees(a), 0))
    parca("Pervane", bm, mat("Sari",(0.94,0.72,0.22),0.38))
    bm = bmesh.new()
    add_torus(bm, (0,-0.018,0.215), 0.125, 0.0055, 22, 6, (90,0,0))
    add_torus(bm, (0,-0.032,0.215), 0.070, 0.004, 16, 6, (90,0,0))
    for k in range(6):
        a = k*(math.pi/3); add_cyl(bm, (0,-0.026,0.215), 0.003, 0.003, 0.24, 6, (0, math.degrees(a), 0))
    parca("Kafes", bm, mat("Metal",(0.78,0.80,0.82),0.25,0.85))

# ===== 17. D2_KurabiyeTepsi (0.34 x 0.06 x 0.26) =====
def m_kurabiye_tepsi():
    bm = bmesh.new(); add_box(bm, (0,0,0.006), (0.33,0.25,0.012))
    for sx in (-0.160,0.160): add_box(bm, (sx,0,0.018), (0.012,0.25,0.022))
    for sy in (-0.120,0.120): add_box(bm, (0,sy,0.018), (0.33,0.012,0.022))
    parca("Tepsi", bm, mat("Tepsi",(0.32,0.34,0.38),0.35,0.75), yumusak=False)
    bm_k, bm_c = bmesh.new(), bmesh.new()
    for cx in (-0.095, 0.0, 0.095):
        for cy in (-0.052, 0.052):
            add_cyl(bm_k, (cx,cy,0.020), 0.038, 0.034, 0.016, 12)
            for dx, dy in [(-0.014,-0.010),(0.012,-0.012),(0.002,0.014)]:
                add_sph(bm_c, (cx+dx, cy+dy, 0.028), 0.006, (1,1,0.5), 6, 4)
    parca("Kurabiye", bm_k, mat("Hamur",(0.76,0.50,0.24),0.84)); parca("Cikolata", bm_c, mat("Cik",(0.20,0.10,0.06),0.45))

# ===== 18. D2_SoganSepeti (0.22 x 0.14 x 0.22) =====
def m_sogan_sepeti():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.042), 0.088, 0.108, 0.084, 16); add_torus(bm, (0,0,0.084), 0.108, 0.010, 16, 6); parca("Sepet", bm, mat("Hasir",(0.76,0.58,0.36),0.90))
    bm_s, bm_y = bmesh.new(), bmesh.new()
    for pos, r in [((-0.038,-0.024,0.095),0.040),((0.038,-0.020,0.098),0.042),((0.0,0.036,0.096),0.040),((0.0,-0.010,0.120),0.036)]:
        add_sph(bm_s, pos, r, (1,1,0.92), 12, 8)
        add_cyl(bm_y, (pos[0],pos[1],pos[2]+r*0.95), 0.006, 0.002, 0.032, 6)
    parca("Sogan", bm_s, mat("MorSog",(0.58,0.22,0.42),0.55)); parca("Filiz", bm_y, mat("Yesil",(0.44,0.68,0.34),0.82))

# ===== 19. D2_MakyajCantasi (0.28 x 0.18 x 0.18) =====
def m_makyaj_cantasi():
    bm = bmesh.new(); add_box(bm, (0,0,0.088), (0.27,0.16,0.165), bevel=0.032); parca("Govde", bm, mat("Pembe",(0.92,0.54,0.64),0.86))
    bm = bmesh.new(); add_box(bm, (0,0,0.172), (0.24,0.018,0.012)); add_cyl(bm, (0.125,0,0.174), 0.014, 0.014, 0.006, 10, (90,0,0)); parca("Fermuar", bm, mat("Altin",(0.92,0.74,0.26),0.25,0.85))
    bm = bmesh.new(); add_sph(bm, (-0.016,-0.082,0.092), 0.020, (1,0.35,1), 10, 6); add_sph(bm, (0.016,-0.082,0.092), 0.020, (1,0.35,1), 10, 6); add_box(bm, (0,-0.082,0.076), (0.032,0.012,0.032), (0,45,0)); parca("Sus", bm, mat("Krem",(0.98,0.95,0.89),0.88))

# ===== 20. D2_UcluPriz (0.30 x 0.08 x 0.12) — ESKI; 2026-12-28'den beri uret_d2_priz.py uretir (listeden cikarildi) =====
def m_uclu_priz():
    bm = bmesh.new(); add_box(bm, (0,0,0.022), (0.28,0.085,0.044), bevel=0.008); parca("Govde", bm, mat("Krem",(0.95,0.93,0.88),0.45))
    bm = bmesh.new(); add_box(bm, (-0.11,0,0.046), (0.028,0.036,0.014), (0,10,0)); parca("Anahtar", bm, mat("Kirm",(0.86,0.22,0.20),0.38), yumusak=False)
    for idx, (ad, col, px) in enumerate([("Fis1",(0.86,0.28,0.24),-0.045),("Fis2",(0.24,0.56,0.84),0.030),("Fis3",(0.94,0.72,0.20),0.105)]):
        bm = bmesh.new(); add_cyl(bm, (px,0,0.056), 0.022, 0.020, 0.032, 12)
        add_tube(bm, [Vector((px,0,0.072)),Vector((px,0.025,0.095)),Vector((px+0.015,0.065,0.065))], 0.0055, 6)
        parca(ad, bm, mat(ad, col, 0.42))

# ===== 21. D2_BuharliCam (0.65 x 0.55 x 0.04) =====
def m_buharli_cam():
    bm = bmesh.new()
    for sx in (-0.31,0.31): add_box(bm, (sx,0,0.275), (0.04,0.042,0.55))
    for sz in (0.02,0.53): add_box(bm, (0,0,sz), (0.65,0.042,0.04))
    parca("Cerceve", bm, mat("Ahsap",(0.70,0.52,0.34),0.78), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0,0.005,0.275), (0.58,0.012,0.48)); parca("Ayna", bm, mat("Cam",(0.72,0.88,0.92),0.12,coat=0.9), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0,-0.006,0.275), (0.56,0.008,0.46)); parca("Buhar", bm, mat("Buhar",(0.94,0.96,0.98),0.90), yumusak=False)

# ===== 22. D2_KaraTahta (0.70 x 0.55 x 0.04) =====
def m_kara_tahta():
    bm = bmesh.new()
    for sx in (-0.33,0.33): add_box(bm, (sx,0,0.275), (0.045,0.042,0.55))
    for sz in (0.022,0.528): add_box(bm, (0,0,sz), (0.70,0.042,0.045))
    add_box(bm, (0,-0.036,0.018), (0.62,0.048,0.018)) # tebesir rafi
    parca("Cerceve", bm, mat("Ahsap",(0.66,0.46,0.28),0.78), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0,0.002,0.275), (0.62,0.014,0.47)); parca("Tahta", bm, mat("Tahta",(0.18,0.28,0.24),0.90), yumusak=False)
    bm = bmesh.new(); add_cyl(bm, (-0.14,-0.038,0.034), 0.006, 0.006, 0.065, 8, (0,90,8)); add_cyl(bm, (-0.05,-0.038,0.034), 0.006, 0.006, 0.055, 8, (0,90,-6)); parca("Tebesir", bm, mat("Krem",(0.98,0.97,0.94),0.92))
    bm = bmesh.new(); add_box(bm, (0.14,-0.038,0.042), (0.095,0.034,0.032)); parca("Silgi", bm, mat("Kirm",(0.80,0.36,0.28),0.88), yumusak=False)

# ===== 23. D2_LavantaKesesi (0.14 x 0.18 x 0.08) =====
def m_lavanta_kesesi():
    bm = bmesh.new(); add_sph(bm, (0,0,0.065), 0.065, (1.0,0.68,1.02), 14, 10); add_cyl(bm, (0,0,0.142), 0.022, 0.042, 0.042, 12); parca("Kese", bm, mat("Lav",(0.58,0.44,0.78),0.92))
    bm = bmesh.new(); add_torus(bm, (0,0,0.122), 0.025, 0.007, 14, 6)
    for sx in (-1,1): add_sph(bm, (sx*0.026,-0.026,0.122), 0.016, (1.2,0.6,0.8), 8, 6)
    parca("Kurdele", bm, mat("Krem",(0.98,0.95,0.89),0.86))
    bm = bmesh.new()
    for sx, ang in [(-0.015,-14),(0,0),(0.015,14)]: add_cyl(bm, (sx,0,0.168), 0.006, 0.004, 0.038, 6, (0,ang,0))
    parca("Cicek", bm, mat("MorKoyu",(0.42,0.26,0.64),0.88))

# ===== 24. D2_KampCadir (1.10 x 1.00 x 1.10) =====
def m_kamp_cadir():
    bm = bmesh.new()
    # 4 koseli piramit/A-cati cadir govdesi
    v = [bm.verts.new(p) for p in [(-0.52,-0.52,0),(0.52,-0.52,0),(0.52,0.52,0),(-0.52,0.52,0),(0,0,0.98)]]
    for a,b in [(1,2),(2,3),(3,0)]: bm.faces.new((v[a],v[b],v[4]))
    bm.faces.new((v[0],v[3],v[2],v[1]))
    parca("Govde", bm, mat("Krem",(0.96,0.91,0.80),0.90), yumusak=False)
    # On yuzde iki yana acilan kiremit kanat + orta fermuar
    bm = bmesh.new()
    u = [bm.verts.new(p) for p in [(-0.52,-0.52,0),(-0.02,-0.52,0),(0.02,-0.52,0),(0.52,-0.52,0),(0,0,0.98)]]
    bm.faces.new((u[0],u[1],u[4])); bm.faces.new((u[2],u[3],u[4]))
    parca("OnKanat", bm, mat("Kiremit",(0.80,0.38,0.29),0.90), yumusak=False)
    bm = bmesh.new()
    for sx in (-0.52,0.52):
        for sy in (-0.52,0.52):
            add_tube(bm, [Vector((sx,sy,0)), Vector((-sx*0.10,-sy*0.10,1.08))], 0.016, 6)
    parca("Direk", bm, mat("Ahsap",(0.62,0.44,0.28),0.84))
    bm = bmesh.new(); add_box(bm, (0,-0.26,0.49), (0.024,0.024,0.92), (-28,0,0)); parca("Fermuar", bm, mat("Altin",(0.92,0.72,0.22),0.35), yumusak=False)

# ===== 25. D2_CiftYatak (1.80 x 0.95 x 2.10) =====
def m_cift_yatak():
    bm = bmesh.new()
    add_box(bm, (0,0,0.22), (1.80,2.08,0.22)) # baza cercevesi
    add_box(bm, (0,1.01,0.54), (1.82,0.08,0.88)) # baslik
    for sx in (-0.82,0.82):
        for sy in (-0.96,0.96): add_cyl(bm, (sx,sy,0.06), 0.04, 0.035, 0.12, 10)
    parca("Iskelet", bm, mat("Ahsap",(0.62,0.44,0.30),0.78), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0,0,0.40), (1.72,1.98,0.20), bevel=0.03); parca("Silte", bm, mat("Krem",(0.97,0.95,0.90),0.90))
    bm = bmesh.new(); add_box(bm, (0,-0.26,0.44), (1.78,1.42,0.22), bevel=0.04); parca("Yorgan", bm, mat("Adacayi",(0.48,0.68,0.58),0.90))
    bm = bmesh.new()
    for sx in (-0.44,0.44): add_sph(bm, (sx,0.68,0.58), 0.34, (1.05,0.62,0.36), 12, 8, (-18,0,0))
    parca("Yastik", bm, mat("Krem2",(0.99,0.96,0.92),0.92))

# ===== 26. D2_MakyajMasasi (1.05 x 1.35 x 0.48) =====
def m_makyaj_masasi():
    bm = bmesh.new()
    add_box(bm, (0,0,0.72), (1.04,0.48,0.05)) # tabla
    add_box(bm, (0,0,0.63), (0.98,0.44,0.14)) # cekmece govdesi
    for sx in (-0.46,0.46):
        for sy in (-0.19,0.19): add_cyl(bm, (sx,sy,0.30), 0.028, 0.020, 0.60, 10)
    parca("Govde", bm, mat("Krem",(0.96,0.93,0.88),0.72))
    bm = bmesh.new()
    for sx in (-0.24,0.24):
        add_box(bm, (sx,-0.225,0.63), (0.44,0.02,0.11)); add_sph(bm, (sx,-0.248,0.63), 0.018, segs=8, rings=6)
    parca("Cekmece", bm, mat("Altin",(0.88,0.68,0.26),0.32,0.7))
    bm = bmesh.new()
    add_cyl(bm, (0,0.16,1.04), 0.28, 0.28, 0.04, 18, (90,0,0))
    for sx in (-0.14, 0.14): add_box(bm, (sx,0.16,0.785), (0.036,0.036,0.10))
    parca("AynaCerceve", bm, mat("Ahsap",(0.72,0.54,0.38),0.78))
    bm = bmesh.new(); add_cyl(bm, (0,0.138,1.04), 0.24, 0.24, 0.01, 18, (90,0,0)); parca("Ayna", bm, mat("Cam",(0.74,0.88,0.94),0.10,coat=0.9))

# ===== 27. D2_CalismaTezgahi (1.40 x 0.90 x 0.62) =====
def m_calisma_tezgahi():
    bm = bmesh.new(); add_box(bm, (0,0,0.88), (1.40,0.62,0.06)); add_box(bm, (0,0,0.24), (1.30,0.54,0.04)); parca("Tabla", bm, mat("Mese",(0.70,0.50,0.30),0.78), yumusak=False)
    bm = bmesh.new()
    for sx in (-0.64,0.64):
        for sy in (-0.26,0.26): add_box(bm, (sx,sy,0.43), (0.07,0.07,0.86))
    parca("Ayak", bm, mat("Koyu",(0.30,0.32,0.36),0.55,0.4), yumusak=False)
    bm = bmesh.new(); add_box(bm, (-0.28,0,0.76), (0.58,0.54,0.16)); add_box(bm, (-0.28,-0.29,0.76), (0.16,0.03,0.025)); parca("Cekmece", bm, mat("Kirm",(0.78,0.28,0.24),0.50), yumusak=False)
    bm = bmesh.new(); add_box(bm, (0.52,-0.33,0.88), (0.14,0.12,0.10)); add_cyl(bm, (0.52,-0.41,0.88), 0.014, 0.014, 0.14, 8, (0,90,0)); parca("Mengene", bm, mat("Mavi",(0.24,0.46,0.64),0.35,0.7))

# ===== 28. D2_KilerRafi (1.10 x 1.65 x 0.42) =====
def m_kiler_rafi():
    bm = bmesh.new()
    for sx in (-0.52,0.52):
        for sy in (-0.18,0.18): add_box(bm, (sx,sy,0.825), (0.05,0.05,1.65))
    parca("Direk", bm, mat("Ahsap",(0.58,0.40,0.26),0.82), yumusak=False)
    bm = bmesh.new()
    for sz in (0.18, 0.68, 1.18, 1.62): add_box(bm, (0,0,sz), (1.08,0.40,0.036))
    parca("Raflar", bm, mat("Mese",(0.76,0.58,0.38),0.80), yumusak=False)

PARTI2 = [
    ("13_tornavida","D2_Tornavida",m_tornavida), ("14_mekanik_robot","D2_MekanikRobot",m_mekanik_robot),
    ("15_boya_kutusu","D2_BoyaKutusu",m_boya_kutusu), ("16_masa_vantilator","D2_MasaVantilator",m_masa_vantilator),
    ("17_kurabiye_tepsi","D2_KurabiyeTepsi",m_kurabiye_tepsi), ("18_sogan_sepeti","D2_SoganSepeti",m_sogan_sepeti),
    ("19_makyaj_cantasi","D2_MakyajCantasi",m_makyaj_cantasi),  # 20 D2_UcluPriz: v2 uret_d2_priz.py (2026-12-28)
    ("21_buharli_cam","D2_BuharliCam",m_buharli_cam), ("22_kara_tahta","D2_KaraTahta",m_kara_tahta),
    ("23_lavanta_kesesi","D2_LavantaKesesi",m_lavanta_kesesi), ("24_kamp_cadir","D2_KampCadir",m_kamp_cadir),
    ("25_cift_yatak","D2_CiftYatak",m_cift_yatak), ("26_makyaj_masasi","D2_MakyajMasasi",m_makyaj_masasi),
    ("27_calisma_tezgahi","D2_CalismaTezgahi",m_calisma_tezgahi), ("28_kiler_rafi","D2_KilerRafi",m_kiler_rafi),
]
for tag, ad, fn in PARTI2:
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"d2_{tag}.png"))
print("PARTI 2 (16 MODEL · AYRI PARCA + OPTIMIZE) TAMAM!")
