# Oda Sekilleri — 12 Ozgun Yapi & Mobilya 3B Paketi (esya_modelle.py uyumlu ayri-parca + mobil optimize)
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
D2_DIR = os.path.abspath(os.path.join(DIR, "..", "dunya2"))
if D2_DIR not in sys.path: sys.path.insert(0, D2_DIR)
from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci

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

# 1. Yapi_AhsapMerdiven (Koridor K-B · 1.45 x 1.95 x 2.60)
def m_merdiven():
    # Alt kapali govde (yan panel + rihtlar)
    bm = bmesh.new()
    for i in range(6):
        h = 0.22 + i * 0.21
        add_box(bm, (0, -0.95 + i*0.38, h*0.5), (1.36, 0.38, h))
    parca("Govde", bm, mat("KremGovde",(0.94,0.90,0.82),0.82), yumusak=False)
    # Ahsap basamak tablalari (hafif burun cikintili)
    bm = bmesh.new()
    for i in range(6):
        z = 0.22 + i * 0.21
        add_box(bm, (0, -0.97 + i*0.38, z + 0.022), (1.42, 0.42, 0.044), bevel=0.008)
    parca("Basamaklar", bm, mat("Mese",(0.68,0.48,0.30),0.74))
    # Tornali korkuluk dikmeleri + egik kupeste (sol kenar x=-0.66)
    bm = bmesh.new()
    for i in range(6):
        z = 0.24 + i * 0.21
        add_cyl(bm, (-0.66, -0.96 + i*0.38, z + 0.42), 0.022, 0.018, 0.84, 8)
    add_tube(bm, [Vector((-0.66,-1.05,1.02)), Vector((-0.66,1.05,2.14))], 0.036, 10)
    add_sph(bm, (-0.66,-1.05,1.06), 0.048, segs=10, rings=6)
    parca("Korkuluk", bm, mat("Ceviz",(0.48,0.30,0.18),0.68))

# 2. Yapi_PergolaCardak (Detayli: kose payandalari, isik zinciri, sarmacik + cicekler!)
def m_pergola():
    bm = bmesh.new()
    for k in range(11): add_box(bm, (0, -1.10 + k*0.22, 0.045), (3.12, 0.20, 0.09))
    add_box(bm, (0, -1.22, 0.03), (3.16, 0.06, 0.06)); add_box(bm, (0, 1.22, 0.03), (3.16, 0.06, 0.06))
    parca("Deck", bm, mat("Deck",(0.76,0.58,0.38),0.82), yumusak=False)
    bm = bmesh.new()
    for sx in (-1.42, 1.42):
        for sy in (-1.06, 1.06):
            add_box(bm, (sx, sy, 1.24), (0.14, 0.14, 2.38))
            add_box(bm, (sx, sy, 0.14), (0.21, 0.21, 0.14)) # taban pabucu
            add_box(bm, (sx, sy, 2.42), (0.20, 0.20, 0.06)) # direk basligi
            # Kose payandalari (45 derece ahsap destek)
            add_box(bm, (sx - (0.22 if sx>0 else -0.22), sy, 2.15), (0.42, 0.09, 0.09), (0, 45 if sx>0 else -45, 0))
            add_box(bm, (sx, sy - (0.22 if sy>0 else -0.22), 2.15), (0.09, 0.42, 0.09), (-45 if sy>0 else 45, 0, 0))
        add_box(bm, (sx, 0, 2.40), (0.13, 2.46, 0.15))
    for sy in (-1.06, 1.06): add_box(bm, (0, sy, 2.40), (3.20, 0.13, 0.15))
    for k in range(8): add_box(bm, (0, -1.12 + k*0.32, 2.52), (3.32, 0.075, 0.12))
    parca("Iskelet", bm, mat("Ceviz",(0.56,0.36,0.20),0.78), yumusak=False)
    # Sarmasik dallari + cok katmanli yapraklar
    bm = bmesh.new()
    for sx in (-1.42, 1.42):
        add_tube(bm, [Vector((sx,1.06,0.20)), Vector((sx+0.08,0.98,1.05)), Vector((sx-0.06,1.12,1.90)), Vector((sx,1.06,2.45))], 0.022, 6)
    for px, py, pz, r in [
        (-1.42,1.04,1.35,0.16),(-1.38,1.08,1.78,0.20),(-1.42,1.06,2.22,0.24),(-1.05,1.08,2.50,0.22),(-0.55,1.06,2.54,0.20),
        (0.0,1.08,2.52,0.18),(0.65,1.06,2.52,0.20),(1.15,1.08,2.48,0.23),(1.42,1.04,2.15,0.22),(1.40,1.08,1.65,0.18)
    ]:
        add_sph(bm, (px,py,pz), r, (1.25,0.85,0.72), 10, 6)
    parca("Sarmasik", bm, mat("Yesil",(0.30,0.62,0.32),0.88))
    # Begonvil cicekleri
    bm = bmesh.new()
    for px, py, pz in [(-1.35,0.96,1.82),(-1.12,0.96,2.44),(-0.48,0.96,2.48),(0.70,0.96,2.46),(1.34,0.96,2.18),(1.36,0.96,1.68)]:
        add_sph(bm, (px,py,pz), 0.068, segs=8, rings=5)
    parca("Cicekler", bm, mat("Begonvil",(0.90,0.36,0.54),0.75))
    # On kiriste asili sicak ampul isik zinciri!
    bm = bmesh.new()
    pts = [Vector((-1.38 + i*0.345, -1.06, 2.34 - 0.14*math.sin(i*math.pi/8))) for i in range(9)]
    add_tube(bm, pts, 0.008, 6)
    parca("Kablo", bm, mat("Koyu",(0.22,0.20,0.20),0.60))
    bm = bmesh.new()
    for i in range(1, 8):
        p = pts[i]; add_sph(bm, (p.x, p.y, p.z - 0.05), 0.042, segs=8, rings=6)
    parca("Ampuller", bm, mat("Isik",(0.99,0.90,0.52),0.15,coat=0.8))

# 3. Yapi_MutfakAdasi (Detayli: Shaker kapaklar, cekmeceler, yan raf, havlu askisi, sirtlikli bar tabureleri!)
def m_mutfak_adasi():
    bm = bmesh.new()
    add_box(bm, (0, 0.12, 0.44), (2.06, 0.88, 0.84), bevel=0.015)
    add_box(bm, (0, 0.12, 0.05), (2.00, 0.82, 0.10)) # baza girintisi
    parca("Govde", bm, mat("Turkuaz",(0.40,0.68,0.72),0.62))
    bm = bmesh.new()
    add_box(bm, (0, 0.08, 0.89), (2.22, 1.06, 0.065), bevel=0.014)
    # Mermer ustunde kesme tahtasi!
    parca("Mermer", bm, mat("Mermer",(0.97,0.96,0.94),0.20,coat=0.55))
    # Shaker cerceveli kapaklar + ust cekmeceler (on ve arka)
    bm = bmesh.new()
    for sx in (-0.66, 0.0, 0.66):
        add_box(bm, (sx, -0.325, 0.72), (0.58, 0.025, 0.18)) # ust cekmece
        add_box(bm, (sx, -0.325, 0.36), (0.58, 0.025, 0.48)) # alt kapak
        add_box(bm, (sx,  0.565, 0.46), (0.58, 0.025, 0.66)) # arka panel
    parca("Kapaklar", bm, mat("TurkuazAcik",(0.50,0.75,0.79),0.58))
    bm = bmesh.new()
    for sx in (-0.66, 0.0, 0.66):
        add_box(bm, (sx, -0.35, 0.72), (0.14, 0.02, 0.022))
        add_box(bm, (sx, -0.35, 0.52), (0.12, 0.02, 0.022))
    # Sol kenarda pirinc havlu askisi
    add_cyl(bm, (-1.07, 0.12, 0.72), 0.012, 0.012, 0.48, 8, (90,0,0))
    for sy in (-0.18, 0.18): add_cyl(bm, (-1.04, 0.12+sy, 0.72), 0.012, 0.012, 0.06, 8, (0,90,0))
    parca("Kulp", bm, mat("Altin",(0.88,0.70,0.26),0.28,0.82))
    # 3 adet alcak sirtlikli, konik ayakli bar taburesi!
    b_ay, b_ot = bmesh.new(), bmesh.new()
    for sx in (-0.68, 0.0, 0.68):
        add_cyl(b_ot, (sx, -0.62, 0.62), 0.18, 0.17, 0.075, 16)
        add_box(b_ot, (sx, -0.78, 0.76), (0.32, 0.06, 0.22), (8,0,0), bevel=0.025) # yumusak sirtlik!
        for a in (45, 135, 225, 315):
            rad = math.radians(a)
            add_tube(b_ay, [Vector((sx+0.11*math.cos(rad), -0.62+0.11*math.sin(rad), 0.60)), Vector((sx+0.18*math.cos(rad), -0.62+0.18*math.sin(rad), 0.0))], 0.018, 6)
        add_torus(b_ay, (sx, -0.62, 0.22), 0.145, 0.012, 14, 6)
    parca("TabureAyak", b_ay, mat("Ahsap",(0.68,0.48,0.30),0.74))
    # Mermer ustunde bagimsiz kaldirilabilir ahsap kesme tahtasi
    b_kt = bmesh.new()
    add_box(b_kt, (0.55, 0.10, 0.935), (0.44, 0.32, 0.028), bevel=0.006)
    parca("KesmeTahtasi", b_kt, mat("Ahsap",(0.68,0.48,0.30),0.74))
    parca("TabureMinder", b_ot, mat("Mercan",(0.88,0.52,0.44),0.88))

# 4. Yapi_KahvaltiBari (Mutfak Mt-C · 2.55 x 1.05 x 1.15)
def m_kahvalti_bari():
    bm = bmesh.new()
    add_box(bm, (0, 0.20, 0.45), (2.45, 0.48, 0.90), bevel=0.012)
    parca("Govde", bm, mat("Krem",(0.95,0.92,0.85),0.72))
    bm = bmesh.new()
    add_box(bm, (0, 0.08, 0.92), (2.55, 0.78, 0.06), bevel=0.012)
    parca("Tezgah", bm, mat("Ahsap",(0.72,0.52,0.34),0.65))
    b_ay, b_ot = bmesh.new(), bmesh.new()
    for sx in (-0.80, 0.0, 0.80):
        add_cyl(b_ot, (sx, -0.45, 0.65), 0.16, 0.16, 0.06, 16)
        for a in (45, 135, 225, 315):
            rad = math.radians(a)
            add_cyl(b_ay, (sx+0.12*math.cos(rad), -0.45+0.12*math.sin(rad), 0.32), 0.016, 0.014, 0.64, 6)
        add_torus(b_ay, (sx, -0.45, 0.22), 0.12, 0.012, 12, 6)
    parca("TabureAyak", b_ay, mat("KoyuMetal",(0.30,0.32,0.36),0.40,0.7))
    parca("TabureMinder", b_ot, mat("Turkuaz",(0.40,0.72,0.74),0.88))

# 5. Yapi_SebzeTarhi (Detayli: marul rozetleri, turuncu havuclar, sirikli domatesler + el kuregi!)
def m_sebze_tarhi():
    bm = bmesh.new()
    for sz in (0.10, 0.24, 0.38):
        add_box(bm, (0, -0.44, sz), (1.74, 0.05, 0.12))
        add_box(bm, (0,  0.44, sz), (1.74, 0.05, 0.12))
        add_box(bm, (-0.85, 0, sz), (0.05, 0.92, 0.12))
        add_box(bm, ( 0.85, 0, sz), (0.05, 0.92, 0.12))
    for sx in (-0.86, 0.86):
        for sy in (-0.46, 0.46): add_box(bm, (sx, sy, 0.24), (0.10, 0.10, 0.48))
    # Ust kenar pervazi (oturma kenari)
    for sy in (-0.45, 0.45): add_box(bm, (0, sy, 0.47), (1.84, 0.11, 0.035))
    for sx in (-0.86, 0.86): add_box(bm, (sx, 0, 0.47), (0.11, 0.84, 0.035))
    # 2 domates sirigi
    for sx in (0.48, 0.66): add_cyl(bm, (sx, 0.18, 0.68), 0.014, 0.010, 0.62, 8)
    parca("Kasa", bm, mat("Ahsap",(0.66,0.46,0.28),0.82), yumusak=False)
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.36), (1.64, 0.82, 0.14))
    for sy in (-0.18, 0.18): add_cyl(bm, (0, sy, 0.42), 0.12, 0.12, 1.54, 8, (0,90,0)) # toprak kariklari
    parca("Toprak", bm, mat("Toprak",(0.36,0.25,0.17),0.95))
    # Sol bolge: 3 katmanli marul rozetleri | Orta: havuc yapraklari | Sag: domates calilari
    bm_y = bmesh.new()
    for sx, sy in [(-0.56,-0.18), (-0.56,0.18), (-0.28,0.18)]:
        add_sph(bm_y, (sx,sy,0.49), 0.11, (1.0,1.0,0.85), 10, 6)
        for k in range(5):
            a = k * 2*math.pi/5
            add_sph(bm_y, (sx+0.09*math.cos(a), sy+0.09*math.sin(a), 0.47), 0.085, (1.1,0.75,0.55), 8, 5, (0,0,math.degrees(a)))
    for sx, sy in [(-0.08,-0.18), (0.14,-0.18), (0.04,0.18)]:
        for k in range(4):
            a = k * math.pi/2 + 0.3
            add_cyl(bm_y, (sx+0.03*math.cos(a), sy+0.03*math.sin(a), 0.56), 0.016, 0.004, 0.16, 6, (18*math.sin(a), 18*math.cos(a), 0))
    for sx, sy, sz in [(0.48,0.18,0.62),(0.54,0.15,0.78),(0.64,0.20,0.68),(0.56,-0.16,0.58)]:
        add_sph(bm_y, (sx,sy,sz), 0.11, (1.1,1.0,0.85), 9, 5)
    parca("Yapraklar", bm_y, mat("Yesil",(0.28,0.64,0.32),0.88))
    # Turuncu havuc uclari + kirmizi domatesler
    bm_h = bmesh.new()
    for sx, sy in [(-0.08,-0.18), (0.14,-0.18), (0.04,0.18)]:
        add_cyl(bm_h, (sx, sy, 0.54), 0.022, 0.046, 0.10, 10)
    parca("Havuclar", bm_h, mat("Havuc",(0.95,0.48,0.14),0.55))
    bm_d = bmesh.new()
    for px, py, pz in [(0.42,0.12,0.62),(0.56,0.08,0.74),(0.68,0.14,0.66),(0.52,-0.22,0.58),(0.62,-0.18,0.64)]:
        add_sph(bm_d, (px,py,pz), 0.046, segs=8, rings=6)
    parca("Domatesler", bm_d, mat("Domates",(0.90,0.22,0.18),0.25,coat=0.6))
    # Kenarda dinlenen minik el kuregi
    bm_k = bmesh.new()
    add_cyl(bm_k, (-0.30, -0.46, 0.505), 0.015, 0.013, 0.14, 8, (0,90,15))
    add_box(bm_k, (-0.16, -0.43, 0.500), (0.14, 0.075, 0.012), (0,0,15))
    parca("Kurek", bm_k, mat("Metal",(0.76,0.78,0.82),0.30,0.8))

# 6. Yapi_BahceHavuzu (Bahce Bh-C · 2.15 x 0.72 x 2.15)
def m_bahce_havuzu():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.12), 1.06, 1.06, 0.24, 24)
    add_torus(bm, (0,0,0.24), 0.98, 0.10, 24, 8)
    parca("Bordur", bm, mat("Tas",(0.90,0.87,0.80),0.82))
    bm = bmesh.new(); add_cyl(bm, (0,0,0.20), 0.92, 0.92, 0.10, 24); parca("Su", bm, mat("Su",(0.30,0.76,0.92),0.12,coat=0.9))
    # Metal havuz merdiveni
    bm = bmesh.new()
    for sx in (-0.20, 0.20):
        add_tube(bm, [Vector((sx,0.78,0.18)), Vector((sx,0.78,0.64)), Vector((sx,1.05,0.68)), Vector((sx,1.16,0.52)), Vector((sx,1.16,0.0))], 0.022, 8)
    add_cyl(bm, (0, 1.16, 0.26), 0.016, 0.016, 0.40, 8, (0,90,0))
    parca("Merdiven", bm, mat("Metal",(0.80,0.82,0.85),0.22,0.88))

# 7. Yapi_CamDusKabin (Banyo Bn-C · 1.45 x 2.08 x 1.35)
def m_cam_dus():
    bm = bmesh.new(); add_box(bm, (0,0,0.045), (1.42, 1.32, 0.09), bevel=0.015); parca("Tekne", bm, mat("Porselen",(0.98,0.98,0.97),0.22))
    bm = bmesh.new()
    # Sol cam panel + metal cerceve direkleri + yagmur dus basligi
    add_box(bm, (-0.70, 0, 1.08), (0.025, 1.28, 1.98))
    parca("Cam", bm, mat("Cam",(0.74,0.90,0.96),0.08,coat=0.95))
    bm = bmesh.new()
    for sy in (-0.64, 0.64): add_box(bm, (-0.70, sy, 1.08), (0.045, 0.045, 2.00))
    add_box(bm, (-0.70, 0, 2.06), (0.045, 1.32, 0.045))
    # Yagmur dus borusu + baslik (arka duvarda)
    add_tube(bm, [Vector((0.0, 0.58, 1.05)), Vector((0.0, 0.58, 1.96)), Vector((0.0, 0.25, 1.96))], 0.018, 8)
    add_cyl(bm, (0.0, 0.22, 1.92), 0.12, 0.04, 0.045, 16)
    parca("Metal", bm, mat("Krom",(0.80,0.82,0.86),0.20,0.90))

# 8. Yapi_SpaKuvetPlatform (Banyo Bn-B · 3.10 x 0.88 x 1.55)
def m_spa_kuvet():
    bm = bmesh.new()
    add_box(bm, (0, 0.12, 0.10), (3.10, 1.30, 0.20), bevel=0.015)
    add_box(bm, (0, -0.66, 0.05), (1.50, 0.30, 0.10), bevel=0.010)
    parca("Platform", bm, mat("SpaAhsap",(0.72,0.54,0.36),0.74))
    bm = bmesh.new()
    add_box(bm, (-0.25, 0.12, 0.48), (1.68, 0.80, 0.56), bevel=0.08)
    parca("Kuvet", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.6))
    bm = bmesh.new(); add_box(bm, (-0.25, 0.12, 0.72), (1.44, 0.58, 0.08), bevel=0.03); parca("Su", bm, mat("Su",(0.50,0.82,0.94),0.12))
    bm = bmesh.new()
    add_tube(bm, [Vector((0.68,0.12,0.20)), Vector((0.68,0.12,0.86)), Vector((0.52,0.12,0.86)), Vector((0.50,0.12,0.80))], 0.018, 8)
    parca("Musluk", bm, mat("Altin",(0.88,0.70,0.26),0.25,0.85))

# 9. Yapi_TVUnitesi (Salon · 1.45 x 1.15 x 0.46)
def m_tv_unitesi():
    bm = bmesh.new(); add_box(bm, (0,0,0.32), (1.42, 0.44, 0.40), bevel=0.012)
    for sx in (-0.62, 0.62):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx,sy,0.06), 0.025, 0.018, 0.12, 10)
    parca("Konsol", bm, mat("Mese",(0.70,0.50,0.32),0.74))
    bm = bmesh.new()
    for sx in (-0.44, 0.44): add_box(bm, (sx,-0.225,0.32), (0.44, 0.02, 0.30)); add_sph(bm, (sx,-0.245,0.32), 0.016, segs=8, rings=6)
    parca("Cekmece", bm, mat("Krem",(0.96,0.92,0.84),0.65))
    bm = bmesh.new()
    add_box(bm, (0,0.02,0.86), (1.06, 0.055, 0.62), bevel=0.012)
    add_box(bm, (0,0.02,0.54), (0.16, 0.16, 0.06)); add_box(bm, (0,0.02,0.58), (0.06, 0.06, 0.10))
    parca("TV", bm, mat("Koyu",(0.18,0.20,0.24),0.32))
    bm = bmesh.new(); add_box(bm, (0,-0.012,0.86), (0.98, 0.015, 0.54)); parca("Ekran", bm, mat("Ekran",(0.32,0.48,0.60),0.12), yumusak=False)

# 10. Yapi_TekliBerjer (Salon · 0.86 x 0.86 x 0.82)
def m_tekli_berjer():
    bm = bmesh.new()
    add_box(bm, (0,-0.02,0.28), (0.76, 0.72, 0.24), bevel=0.05) # minder
    add_box(bm, (0, 0.28,0.58), (0.80, 0.22, 0.56), (-8,0,0), bevel=0.06) # sirtlik
    for sx in (-0.36, 0.36): add_box(bm, (sx,0,0.44), (0.16, 0.74, 0.36), bevel=0.04) # kolcak
    parca("Govde", bm, mat("AdaBerjer",(0.38,0.66,0.62),0.90))
    bm = bmesh.new(); add_sph(bm, (0,0.12,0.52), 0.20, (1.15,0.45,0.90), 12, 7, (-14,0,0)); parca("Kirlent", bm, mat("Krem",(0.97,0.94,0.86),0.92))
    bm = bmesh.new()
    for sx in (-0.30, 0.30):
        for sy in (-0.26, 0.26): add_cyl(bm, (sx,sy,0.09), 0.028, 0.020, 0.18, 10)
    parca("Ayaklar", bm, mat("Ahsap",(0.62,0.42,0.26),0.74))

# 11. Yapi_Portmanto (Koridor · 1.38 x 1.94 x 0.46)
def m_portmanto():
    bm = bmesh.new()
    add_box(bm, (0,0,0.24), (1.36, 0.44, 0.44), bevel=0.012) # bank govde
    add_box(bm, (0,0.12,1.88), (1.36, 0.26, 0.05), bevel=0.008) # ust sapka rafi
    parca("Ahsap", bm, mat("Mese",(0.70,0.50,0.32),0.74))
    bm = bmesh.new()
    add_box(bm, (0,0.19,1.16), (1.32, 0.05, 1.44)) # arka panel
    add_box(bm, (0,0,0.47), (1.30, 0.40, 0.06), bevel=0.02) # oturma minderi
    parca("Panel", bm, mat("Krem",(0.96,0.93,0.86),0.85))
    bm = bmesh.new()
    for sx in (-0.45, -0.15, 0.15, 0.45):
        add_cyl(bm, (sx, 0.14, 1.56), 0.012, 0.012, 0.08, 8, (90,0,0))
        add_sph(bm, (sx, 0.10, 1.56), 0.018, segs=8, rings=6)
    parca("Askilar", bm, mat("Altin",(0.88,0.70,0.26),0.30,0.8))

# 12. Yapi_BahceMasaSeti (Bahce · 1.90 x 0.88 x 1.90)
def m_bahce_masa():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.72), 0.58, 0.58, 0.05, 22)
    add_cyl(bm, (0,0,0.36), 0.07, 0.09, 0.72, 14)
    add_cyl(bm, (0,0,0.03), 0.34, 0.30, 0.06, 18)
    parca("Masa", bm, mat("Ahsap",(0.70,0.50,0.30),0.78))
    b_is, b_mi = bmesh.new(), bmesh.new()
    for a in (0, 90, 180, 270):
        rad = math.radians(a); px, py = 0.84*math.cos(rad), 0.84*math.sin(rad)
        add_box(b_is, (px, py, 0.42), (0.40, 0.40, 0.045), (0,0,a))
        add_box(b_is, (px+0.17*math.cos(rad), py+0.17*math.sin(rad), 0.66), (0.05, 0.38, 0.46), (0,0,a))
        for dx in (-0.15, 0.15):
            for dy in (-0.15, 0.15): add_cyl(b_is, (px+dx, py+dy, 0.21), 0.018, 0.016, 0.42, 6)
        add_box(b_mi, (px, py, 0.46), (0.34, 0.34, 0.04), (0,0,a), bevel=0.012)
    parca("Sandalyeler", b_is, mat("Turkuaz",(0.36,0.70,0.76),0.72))
    parca("Minderler", b_mi, mat("Krem",(0.97,0.94,0.86),0.90))

YAPILAR = [
    ("01_merdiven","Yapi_AhsapMerdiven",m_merdiven), ("02_pergola","Yapi_PergolaCardak",m_pergola),
    ("03_mutfak_adasi","Yapi_MutfakAdasi",m_mutfak_adasi), ("04_kahvalti_bari","Yapi_KahvaltiBari",m_kahvalti_bari),
    ("05_sebze_tarhi","Yapi_SebzeTarhi",m_sebze_tarhi), ("06_bahce_havuzu","Yapi_BahceHavuzu",m_bahce_havuzu),
    ("07_cam_dus","Yapi_CamDusKabin",m_cam_dus), ("08_spa_kuvet","Yapi_SpaKuvetPlatform",m_spa_kuvet),
    ("09_tv_unitesi","Yapi_TVUnitesi",m_tv_unitesi), ("10_tekli_berjer","Yapi_TekliBerjer",m_tekli_berjer),
    ("11_portmanto","Yapi_Portmanto",m_portmanto), ("12_bahce_masa","Yapi_BahceMasaSeti",m_bahce_masa),
]
for tag, ad, fn in YAPILAR:
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"yapi_{tag}.png"))
print("12 OZGUN YAPI & MOBILYA FBX TAMAM!")
