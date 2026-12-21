# Meta Ev — Oda Ici Dekorasyon 3B Paketi (14 FBX · esya_modelle.py uyumlu ayri-parca + mobil optimize)
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
D2_DIR = os.path.abspath(os.path.join(DIR, "..", "dunya2"))
if D2_DIR not in sys.path: sys.path.insert(0, D2_DIR)
from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci, kalinlastir, uclari_kapat

def disa_aktar(ad):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    tris = 0
    for o in objs:
        o.select_set(True)
        o.data.calc_loop_triangles()
        tris += len(o.data.loop_triangles)
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(DIR, ad + '.fbx'), use_selection=True, object_types={'MESH'},
        use_mesh_modifiers=True, apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE'
    )
    print(f"[FBX] {ad}: {len(objs)} parca ({', '.join(o.name for o in objs)}), {tris} ucgen")
    return tris

# 1. Dekor_SaksiMonstera (Zemin/Sus · 0.42 x 0.72 x 0.42)
def m_saksi_monstera():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.14), 0.11, 0.15, 0.28, 18); add_torus(bm, (0,0,0.28), 0.15, 0.015, 18, 6); parca("Saksi", bm, mat("Terakota",(0.80,0.44,0.30),0.72))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.26), 0.135, 0.135, 0.02, 16); parca("Toprak", bm, mat("Toprak",(0.36,0.26,0.18),0.92))
    bm = bmesh.new()
    for k in range(6):
        a = k * (math.pi / 3) + 0.25
        dx, dy = math.cos(a), math.sin(a)
        h = 0.48 + (k % 2) * 0.12
        add_tube(bm, [Vector((0,0,0.26)), Vector((dx*0.08, dy*0.08, h*0.78)), Vector((dx*0.18, dy*0.18, h))], 0.008, 6)
        add_sph(bm, (dx*0.21, dy*0.21, h+0.02), 0.10, (1.15, 0.85, 0.22), 10, 6, (25*dy, -25*dx, math.degrees(a)))
    parca("Yaprak", bm, mat("Yesil",(0.28,0.58,0.34),0.75))

# 2. Dekor_SaksiKaktus (Esya Ustu/Sus · 0.18 x 0.28 x 0.18)
def m_saksi_kaktus():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.055), 0.058, 0.078, 0.11, 16); parca("Saksi", bm, mat("Krem",(0.96,0.92,0.84),0.45,coat=0.3))
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.175), 0.036, 0.034, 0.15, 12); add_sph(bm, (0,0,0.250), 0.034, segs=12, rings=7)
    add_cyl(bm, (-0.055,0,0.185), 0.020, 0.020, 0.065, 10); add_cyl(bm, (-0.038,0,0.165), 0.018, 0.018, 0.045, 8, (0,90,0)); add_sph(bm, (-0.055,0,0.218), 0.020, segs=8, rings=6)
    add_cyl(bm, (0.052,0,0.200), 0.018, 0.018, 0.055, 10); add_cyl(bm, (0.036,0,0.182), 0.016, 0.016, 0.040, 8, (0,90,0)); add_sph(bm, (0.052,0,0.228), 0.018, segs=8, rings=6)
    parca("Kaktus", bm, mat("Yesil2",(0.36,0.66,0.38),0.82))
    bm = bmesh.new(); add_sph(bm, (0,0,0.288), 0.020, (1.2,1.2,0.75), 10, 6); parca("Cicek", bm, mat("Pembe",(0.94,0.44,0.52),0.72))

# 3. Dekor_Puf (Zemin/Mobilya · 0.54 x 0.34 x 0.54)
def m_puf():
    bm = bmesh.new(); add_sph(bm, (0,0,0.17), 0.27, (1.0,1.0,0.64), 20, 12); parca("Govde", bm, mat("Mercan",(0.88,0.52,0.44),0.94))
    bm = bmesh.new(); add_torus(bm, (0,0,0.17), 0.268, 0.018, 20, 6); parca("Serit", bm, mat("Krem",(0.96,0.93,0.86),0.92))
    bm = bmesh.new(); add_sph(bm, (0,0,0.342), 0.032, (1,1,0.45), 12, 6); parca("Dugme", bm, mat("Altin",(0.92,0.74,0.28),0.65))

# 4. Dekor_GeceLambasiYildiz (Esya Ustu/Sus · 0.20 x 0.24 x 0.16)
def m_gece_lambasi():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.022), 0.088, 0.082, 0.044, 18); parca("Taban", bm, mat("Ahsap",(0.72,0.54,0.36),0.76))
    bm = bmesh.new()
    # 5 koseli dolgun yildiz
    pts_f, pts_b = [], []
    for k in range(10):
        a = math.pi/2 + k * math.pi / 5
        r = 0.095 if k % 2 == 0 else 0.044
        pts_f.append(bm.verts.new(Vector((r*math.cos(a), -0.022, 0.135 + r*math.sin(a)))))
        pts_b.append(bm.verts.new(Vector((r*math.cos(a),  0.022, 0.135 + r*math.sin(a)))))
    for k in range(10):
        kn = (k+1)%10
        bm.faces.new((pts_f[k], pts_f[kn], pts_b[kn], pts_b[k]))
    cf = bm.verts.new(Vector((0,-0.036,0.135))); cb = bm.verts.new(Vector((0,0.036,0.135)))
    for k in range(10):
        kn = (k+1)%10
        bm.faces.new((cf, pts_f[kn], pts_f[k]))
        bm.faces.new((cb, pts_b[k], pts_b[kn]))
    parca("Yildiz", bm, mat("Isik",(0.99,0.88,0.44),0.25,coat=0.6))

# 5. Dekor_OyuncakTren (Esya Ustu/Sus · 0.36 x 0.14 x 0.12)
def m_oyuncak_tren():
    bm = bmesh.new()
    add_box(bm, (-0.06,0,0.042), (0.16,0.086,0.036), bevel=0.008)
    add_cyl(bm, (-0.09,0,0.078), 0.034, 0.034, 0.10, 14, (0,90,0))
    add_box(bm, (0.09,0,0.048), (0.11,0.082,0.048), bevel=0.008) # vagon
    parca("Govde", bm, mat("Kirm",(0.86,0.28,0.24),0.45))
    bm = bmesh.new()
    add_box(bm, (-0.015,0,0.092), (0.068,0.082,0.072), bevel=0.008)
    add_cyl(bm, (-0.115,0,0.122), 0.016, 0.020, 0.042, 12)
    parca("Kabin", bm, mat("Turkuaz",(0.32,0.70,0.76),0.45))
    bm = bmesh.new()
    for sx in (-0.11, -0.02, 0.06, 0.12):
        for sy in (-0.046, 0.046): add_cyl(bm, (sx,sy,0.022), 0.022, 0.022, 0.014, 12, (90,0,0))
    parca("Teker", bm, mat("Sari",(0.94,0.74,0.22),0.42))

# 6. Dekor_DuvarRafi (Duvar · 0.72 x 0.24 x 0.20)
def m_duvar_rafi():
    bm = bmesh.new()
    add_box(bm, (0,0,0.04), (0.72,0.20,0.036), bevel=0.006)
    for sx in (-0.26, 0.26): add_box(bm, (sx,0.05,-0.015), (0.036,0.12,0.08))
    parca("Raf", bm, mat("Ahsap",(0.74,0.56,0.36),0.78))
    bm = bmesh.new()
    add_box(bm, (-0.20,-0.01,0.145), (0.042,0.13,0.175), bevel=0.005)
    add_box(bm, (-0.15,-0.01,0.135), (0.040,0.12,0.155), bevel=0.005)
    parca("Kitap1", bm, mat("Mavi",(0.34,0.60,0.78),0.75))
    bm = bmesh.new()
    add_box(bm, (-0.09,-0.01,0.140), (0.044,0.13,0.165), (0,12,0), bevel=0.005)
    parca("Kitap2", bm, mat("Mercan",(0.90,0.50,0.42),0.75))
    bm = bmesh.new(); add_cyl(bm, (0.20,-0.01,0.105), 0.044, 0.052, 0.095, 14); parca("Saksi", bm, mat("Krem",(0.96,0.92,0.84),0.55))
    bm = bmesh.new(); add_sph(bm, (0.20,-0.01,0.175), 0.056, (1.1,1.1,0.85), 12, 7); parca("Bitki", bm, mat("Yesil",(0.36,0.66,0.38),0.82))

# 7. Dekor_DuvarSaati (Duvar · 0.34 x 0.38 x 0.06)
def m_duvar_saati():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.17), 0.16, 0.16, 0.046, 22, (90,0,0))
    for sx in (-1,1): add_cyl(bm, (sx*0.10,0,0.31), 0.046, 0.008, 0.075, 10, (0,sx*-22,0)) # kedi kulagi!
    parca("Cerceve", bm, mat("Turkuaz",(0.38,0.72,0.76),0.45))
    bm = bmesh.new(); add_cyl(bm, (0,-0.024,0.17), 0.135, 0.135, 0.010, 22, (90,0,0)); parca("Kadran", bm, mat("Krem",(0.98,0.96,0.91),0.65))
    bm = bmesh.new()
    add_box(bm, (0,-0.034,0.205), (0.012,0.008,0.085)) # yelkovan
    add_box(bm, (0.032,-0.034,0.17), (0.065,0.008,0.014)) # akrep
    add_sph(bm, (0,-0.035,0.17), 0.014, segs=8, rings=6)
    parca("Ibeler", bm, mat("Koyu",(0.22,0.20,0.22),0.40))

# 8. Dekor_DuvarBayrak (Duvar · 1.20 x 0.28 x 0.04)
def m_duvar_bayrak():
    bm = bmesh.new()
    pts = [Vector((-0.58 + i*0.145, 0, 0.26 - 0.10*math.sin(i*math.pi/8))) for i in range(9)]
    add_tube(bm, pts, 0.006, 6); parca("Ip", bm, mat("Krem",(0.94,0.90,0.82),0.85))
    b1, b2, b3 = bmesh.new(), bmesh.new(), bmesh.new()
    for i in range(7):
        x = -0.45 + i * 0.15
        y0 = 0.24 - 0.095*math.sin((i+1)*math.pi/8)
        tgt = [b1, b2, b3][i % 3]
        v0 = tgt.verts.new(Vector((x-0.055, -0.004, y0)))
        v1 = tgt.verts.new(Vector((x+0.055, -0.004, y0)))
        v2 = tgt.verts.new(Vector((x, -0.004, y0-0.14)))
        v3 = tgt.verts.new(Vector((x-0.055,  0.004, y0)))
        v4 = tgt.verts.new(Vector((x+0.055,  0.004, y0)))
        v5 = tgt.verts.new(Vector((x,  0.004, y0-0.14)))
        tgt.faces.new((v0,v1,v2)); tgt.faces.new((v3,v5,v4))
        tgt.faces.new((v0,v3,v4,v1)); tgt.faces.new((v1,v4,v5,v2)); tgt.faces.new((v2,v5,v3,v0))
    parca("Bayrak1", b1, mat("Mercan",(0.90,0.48,0.42),0.90), yumusak=False)
    parca("Bayrak2", b2, mat("Sari",(0.95,0.76,0.26),0.90), yumusak=False)
    parca("Bayrak3", b3, mat("Turkuaz",(0.36,0.72,0.76),0.90), yumusak=False)

# 9. Dekor_YuvarlakHali (Zemin · 1.30 x 0.02 x 1.30)
def m_yuvarlak_hali():
    bm = bmesh.new(); add_cyl(bm, (0,0,0.008), 0.65, 0.65, 0.016, 28); parca("DisHalka", bm, mat("Mercan",(0.88,0.52,0.44),0.95))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.010), 0.48, 0.48, 0.016, 24); parca("OrtaHalka", bm, mat("Turkuaz",(0.42,0.74,0.76),0.95))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.012), 0.28, 0.28, 0.016, 20); parca("IcHalka", bm, mat("Krem",(0.97,0.94,0.86),0.95))

# 10. Dekor_KitaplikMini (Zemin/Mobilya · 0.86 x 0.82 x 0.32)
def m_kitaplik_mini():
    bm = bmesh.new()
    for sx in (-0.41, 0.41): add_box(bm, (sx,0,0.41), (0.04,0.32,0.82))
    for sz in (0.06, 0.42, 0.80): add_box(bm, (0,0,sz), (0.86,0.32,0.036))
    add_box(bm, (0,0.15,0.43), (0.82,0.02,0.74))
    parca("Govde", bm, mat("Ahsap",(0.76,0.58,0.38),0.78), yumusak=False)
    b1, b2 = bmesh.new(), bmesh.new()
    for i, sx in enumerate((-0.30,-0.22,-0.14,-0.04,0.08,0.18,0.28)):
        tgt = b1 if i % 2 == 0 else b2
        add_box(tgt, (sx,-0.02,0.57), (0.055,0.20,0.24 - (i%3)*0.025))
    parca("KitapMavi", b1, mat("Mavi",(0.36,0.62,0.80),0.75), yumusak=False)
    parca("KitapSari", b2, mat("Sari",(0.94,0.74,0.26),0.75), yumusak=False)

# 11. Dekor_Lambader (Zemin/Mobilya · 0.46 x 1.48 x 0.46)
def m_lambader():
    bm = bmesh.new()
    for k in range(3):
        a = k * 2 * math.pi / 3
        uclari_kapat(bm, lambda b: add_tube(b, [Vector((0.20*math.cos(a), 0.20*math.sin(a), 0.0)), Vector((0.03*math.cos(a), 0.03*math.sin(a), 1.12))], 0.018, 8)) # uclar kapali (2026-12-21)
    parca("Ayak", bm, mat("Ahsap",(0.68,0.48,0.30),0.74))
    bm = bmesh.new()
    kalinlastir(bm, lambda b: add_cyl(b, (0,0,1.28), 0.22, 0.14, 0.34, 22, cap=False), 0.006) # ic kabuk (2026-12-21)
    add_torus(bm, (0,0,1.11), 0.22, 0.008, 22, 6); add_torus(bm, (0,0,1.45), 0.14, 0.008, 20, 6)
    parca("Abajur", bm, mat("Krem",(0.98,0.93,0.80),0.82))

# 12. Dekor_CayTakimi (Esya Ustu/Sus · 0.34 x 0.18 x 0.26)
def m_cay_takimi():
    bm = bmesh.new(); add_box(bm, (0,0,0.012), (0.34,0.24,0.022), bevel=0.008); parca("Tepsi", bm, mat("Ahsap",(0.70,0.50,0.32),0.74))
    bm = bmesh.new()
    add_sph(bm, (-0.05,0.01,0.088), 0.068, (1.05,1.0,0.92), 16, 10)
    add_cyl(bm, (-0.05,0.01,0.152), 0.042, 0.036, 0.018, 14); add_sph(bm, (-0.05,0.01,0.168), 0.014, segs=8, rings=6)
    add_torus(bm, (-0.115,0.01,0.095), 0.034, 0.008, 12, 6, (90,0,0))
    add_cyl(bm, (0.02,0.01,0.105), 0.014, 0.009, 0.065, 10, (0,48,0))
    parca("Demlik", bm, mat("Turkuaz",(0.36,0.74,0.78),0.25,coat=0.7))
    bm = bmesh.new()
    for sy in (-0.055, 0.055): add_cyl(bm, (0.10,sy,0.048), 0.024, 0.030, 0.052, 14)
    parca("Fincanlar", bm, mat("Krem",(0.98,0.96,0.91),0.28,coat=0.6))

# 13. Dekor_OyuncakSandigi (Zemin/Mobilya · 0.68 x 0.42 x 0.40)
def m_oyuncak_sandigi():
    bm = bmesh.new(); add_box(bm, (0,0,0.18), (0.64,0.38,0.34), bevel=0.016); parca("Govde", bm, mat("Krem",(0.96,0.92,0.84),0.78))
    bm = bmesh.new(); add_box(bm, (0,0,0.375), (0.68,0.42,0.055), bevel=0.014); parca("Kapak", bm, mat("Mercan",(0.88,0.50,0.42),0.76))
    bm = bmesh.new(); add_sph(bm, (0,-0.195,0.19), 0.052, (1.0,0.3,1.0), 10, 6); parca("Sus", bm, mat("Sari",(0.95,0.76,0.24),0.55))

# 14. Dekor_MutfakBaharatlik (Esya Ustu/Sus · 0.30 x 0.16 x 0.12)
def m_baharatlik():
    bm = bmesh.new(); add_box(bm, (0,0,0.02), (0.30,0.11,0.036), bevel=0.006); add_box(bm, (0,0.046,0.08), (0.30,0.018,0.12)); parca("Stand", bm, mat("Ahsap",(0.72,0.52,0.34),0.76))
    bm = bmesh.new()
    for sx in (-0.09, 0.0, 0.09): add_cyl(bm, (sx,-0.008,0.088), 0.032, 0.032, 0.098, 14)
    parca("Kavanoz", bm, mat("Cam",(0.86,0.94,0.96),0.12,coat=0.9))
    bm = bmesh.new()
    for sx in (-0.09, 0.0, 0.09): add_cyl(bm, (sx,-0.008,0.145), 0.026, 0.028, 0.022, 12)
    parca("Mantar", bm, mat("Mantar",(0.78,0.60,0.40),0.90))

DEKORLAR = [
    ("01_saksi_monstera","Dekor_SaksiMonstera",m_saksi_monstera), ("02_saksi_kaktus","Dekor_SaksiKaktus",m_saksi_kaktus),
    ("03_puf","Dekor_Puf",m_puf), ("04_gece_lambasi","Dekor_GeceLambasiYildiz",m_gece_lambasi),
    ("05_oyuncak_tren","Dekor_OyuncakTren",m_oyuncak_tren), ("06_duvar_rafi","Dekor_DuvarRafi",m_duvar_rafi),
    ("07_duvar_saati","Dekor_DuvarSaati",m_duvar_saati), ("08_duvar_bayrak","Dekor_DuvarBayrak",m_duvar_bayrak),
    ("09_yuvarlak_hali","Dekor_YuvarlakHali",m_yuvarlak_hali), ("10_kitaplik_mini","Dekor_KitaplikMini",m_kitaplik_mini),
    ("11_lambader","Dekor_Lambader",m_lambader), ("12_cay_takimi","Dekor_CayTakimi",m_cay_takimi),
    ("13_oyuncak_sandigi","Dekor_OyuncakSandigi",m_oyuncak_sandigi), ("14_baharatlik","Dekor_MutfakBaharatlik",m_baharatlik),
]
if __name__ == "__main__":
    for tag, ad, fn in DEKORLAR:
        temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"dekor_{tag}.png"))
    print("META EV DEKOR (14 MODEL · AYRI PARCA + OPTIMIZE) TAMAM!")
