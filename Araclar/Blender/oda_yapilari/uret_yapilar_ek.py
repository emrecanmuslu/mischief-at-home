# Oda Sekilleri — 6 Ek Ozgun Mobilya & Yapi FBX (13..18 · yenilenen odalarda kullanilan eksik parcalar)
import bpy, bmesh, math, os, sys
from mathutils import Vector

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
D2_DIR = os.path.abspath(os.path.join(DIR, "..", "dunya2"))
if DIR not in sys.path: sys.path.insert(0, DIR)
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

# 13. Yapi_CocukYatagi (Cocuk Odasi · 1.08 x 0.86 x 1.78)
def m_cocuk_yatagi():
    bm = bmesh.new()
    add_box(bm, (0,0,0.20), (1.06, 1.76, 0.18), bevel=0.015)
    add_box(bm, (0,0.84,0.48), (1.08, 0.08, 0.72), bevel=0.025) # yumusak baslik
    add_box(bm, (0,-0.84,0.34), (1.08, 0.08, 0.44), bevel=0.02) # ayak ucu
    add_box(bm, (-0.51,0.25,0.42), (0.04, 0.85, 0.22), bevel=0.01) # yan guvenlik korkulugu
    for sx in (-0.46,0.46):
        for sy in (-0.78,0.78): add_cyl(bm, (sx,sy,0.06), 0.032, 0.026, 0.12, 10)
    parca("Iskelet", bm, mat("Ahsap",(0.76,0.58,0.38),0.76))
    bm = bmesh.new(); add_box(bm, (0,0,0.34), (0.96, 1.66, 0.16), bevel=0.03); parca("Silte", bm, mat("Krem",(0.98,0.96,0.91),0.90))
    bm = bmesh.new(); add_box(bm, (0,-0.22,0.38), (1.00, 1.18, 0.18), bevel=0.035); parca("Yorgan", bm, mat("GokMavi",(0.44,0.72,0.86),0.90))
    bm = bmesh.new(); add_sph(bm, (0,0.58,0.48), 0.24, (1.45,0.72,0.36), 12, 7, (-14,0,0)); parca("Yastik", bm, mat("Sari",(0.96,0.82,0.34),0.92))

# 14. Yapi_CalismaMasasi (Cocuk Odasi · 1.18 x 0.92 x 0.88)
def m_calisma_masasi():
    bm = bmesh.new()
    add_box(bm, (0,0.12,0.70), (1.16, 0.56, 0.045), bevel=0.010)
    add_box(bm, (0.38,0.12,0.35), (0.36, 0.50, 0.66), bevel=0.010) # sag cekmece blogu
    for sy in (-0.10, 0.34): add_cyl(bm, (-0.50, sy, 0.35), 0.026, 0.020, 0.68, 10)
    parca("Masa", bm, mat("Beyaz",(0.96,0.94,0.90),0.68))
    bm = bmesh.new()
    for sz in (0.20, 0.42, 0.58):
        add_box(bm, (0.38,-0.14,sz), (0.30, 0.02, 0.14)); add_sph(bm, (0.38,-0.16,sz), 0.016, segs=8, rings=6)
    parca("Cekmece", bm, mat("Mese",(0.74,0.54,0.34),0.72))
    # Onunde sevimli sandalye
    bm = bmesh.new()
    add_box(bm, (-0.16,-0.32,0.42), (0.40, 0.38, 0.05), bevel=0.015)
    add_box(bm, (-0.16,-0.50,0.66), (0.40, 0.05, 0.36), (6,0,0), bevel=0.015)
    for dx in (-0.15,0.15):
        for dy in (-0.14,0.14): add_cyl(bm, (-0.16+dx,-0.32+dy,0.21), 0.018, 0.014, 0.42, 8)
    parca("Sandalye", bm, mat("Mercan",(0.90,0.52,0.44),0.80))

# 15. Yapi_DresuarAyna (Koridor · 1.18 x 1.88 x 0.42)
def m_dresuar_ayna():
    bm = bmesh.new()
    add_box(bm, (0,0,0.74), (1.16, 0.38, 0.14), bevel=0.012)
    for sx in (-0.50,0.50):
        for sy in (-0.14,0.14): add_cyl(bm, (sx,sy,0.35), 0.026, 0.018, 0.70, 10)
    add_box(bm, (0,0,0.22), (1.02, 0.30, 0.03)) # alt raf
    parca("Dresuar", bm, mat("Ceviz",(0.58,0.38,0.24),0.72))
    bm = bmesh.new()
    for sx in (-0.28, 0.28): add_sph(bm, (sx,-0.20,0.74), 0.018, segs=8, rings=6)
    add_torus(bm, (0,0.14,1.46), 0.38, 0.032, 24, 8, (90,0,0)) # altin yuvarlak ayna cercevesi
    parca("Altin", bm, mat("Altin",(0.88,0.70,0.26),0.28,0.82))
    bm = bmesh.new(); add_cyl(bm, (0,0.14,1.46), 0.35, 0.35, 0.015, 24, (90,0,0)); parca("Ayna", bm, mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95))

# 16. Yapi_MutfakTezgahSeti (Mutfak · 2.15 x 2.08 x 0.68)
def m_mutfak_tezgah():
    bm = bmesh.new(); add_box(bm, (0,0,0.44), (2.10, 0.62, 0.84), bevel=0.010); parca("AltDolap", bm, mat("Krem",(0.96,0.93,0.86),0.72))
    # Alt & ust kapak panelleri + cekmeceler
    bm = bmesh.new()
    for sx in (-0.75, -0.25, 0.25, 0.75):
        add_box(bm, (sx, -0.315, 0.72), (0.44, 0.022, 0.16)) # ust cekmece
        add_box(bm, (sx, -0.315, 0.34), (0.44, 0.022, 0.50)) # alt kapak
    parca("AltKapak", bm, mat("KremAcik",(0.99,0.97,0.92),0.68))
    bm = bmesh.new(); add_box(bm, (0,0,0.88), (2.16, 0.66, 0.05), bevel=0.008); parca("Tezgah", bm, mat("Mese",(0.70,0.50,0.32),0.70))
    bm = bmesh.new()
    add_box(bm, (0,0.12,1.76), (2.10, 0.36, 0.64), bevel=0.010)
    for sx in (-0.75, -0.25, 0.25, 0.75):
        add_box(bm, (sx, -0.065, 1.76), (0.44, 0.022, 0.56)) # ust dolap kapaklari
    parca("UstDolap", bm, mat("Mint",(0.62,0.82,0.78),0.70))
    # Pirinc kulplar
    bm = bmesh.new()
    for sx in (-0.75, -0.25, 0.25, 0.75):
        add_box(bm, (sx, -0.335, 0.72), (0.10, 0.018, 0.018))
        add_box(bm, (sx, -0.335, 0.50), (0.09, 0.018, 0.018))
        add_box(bm, (sx, -0.085, 1.56), (0.09, 0.018, 0.018))
    parca("Kulplar", bm, mat("Altin",(0.88,0.70,0.26),0.28,0.82))
    # Evye + kugu boynu musluk + 4'lu ocak gozu
    bm = bmesh.new()
    add_box(bm, (-0.52,0,0.905), (0.56, 0.42, 0.02))
    add_tube(bm, [Vector((-0.52,0.22,0.91)), Vector((-0.52,0.22,1.16)), Vector((-0.52,0.06,1.16)), Vector((-0.52,0.06,1.10))], 0.014, 8)
    parca("EvyeMusluk", bm, mat("Krom",(0.80,0.82,0.86),0.20,0.90))
    bm = bmesh.new()
    add_box(bm, (0.52,0,0.91), (0.64, 0.48, 0.02))
    for dx in (-0.16, 0.16):
        for dy in (-0.12, 0.12): add_cyl(bm, (0.52+dx, dy, 0.93), 0.075, 0.075, 0.015, 14)
    parca("Ocak", bm, mat("Koyu",(0.20,0.22,0.24),0.38))

# 17. Yapi_BanyoLavaboSeti (Banyo · 0.98 x 1.88 x 0.52)
def m_banyo_lavabo():
    bm = bmesh.new(); add_box(bm, (0,0,0.44), (0.94, 0.48, 0.78), bevel=0.015)
    for sx in (-0.40,0.40):
        for sy in (-0.18,0.18): add_cyl(bm, (sx,sy,0.04), 0.024, 0.020, 0.08, 8)
    parca("Dolap", bm, mat("Turkuaz",(0.46,0.78,0.80),0.50))
    bm = bmesh.new(); add_box(bm, (0,0,0.85), (0.98, 0.52, 0.05), bevel=0.012); add_cyl(bm, (0,-0.02,0.92), 0.22, 0.25, 0.10, 18); parca("Lavabo", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.7))
    bm = bmesh.new()
    add_tube(bm, [Vector((0,0.18,0.88)), Vector((0,0.18,1.06)), Vector((0,0.06,1.06))], 0.013, 8)
    for sx in (-0.22, 0.22): add_sph(bm, (sx,-0.25,0.58), 0.016, segs=8, rings=6)
    parca("Batarya", bm, mat("Altin",(0.88,0.70,0.26),0.25,0.85))
    bm = bmesh.new(); add_box(bm, (0,0.20,1.48), (0.82, 0.05, 0.74), bevel=0.02); parca("AynaCerceve", bm, mat("Ahsap",(0.70,0.52,0.34),0.74))
    bm = bmesh.new(); add_box(bm, (0,0.17,1.48), (0.72, 0.02, 0.64)); parca("Ayna", bm, mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95), yumusak=False)

# 18. Yapi_BuzdolabiRetro (Mutfak · 0.78 x 1.86 x 0.74)
def m_buzdolabi_retro():
    bm = bmesh.new()
    add_box(bm, (0,0,0.94), (0.76, 0.70, 1.80), bevel=0.06)
    parca("Govde", bm, mat("MintRetro",(0.56,0.84,0.80),0.26,coat=0.55))
    bm = bmesh.new()
    add_box(bm, (0,-0.355,1.32), (0.72, 0.02, 0.02)) # kapak ayirici cizgi
    for sz in (1.48, 1.12):
        add_cyl(bm, (-0.24, -0.39, sz), 0.014, 0.014, 0.22, 10)
        for dz in (-0.09, 0.09): add_cyl(bm, (-0.24, -0.36, sz+dz), 0.012, 0.012, 0.05, 8, (90,0,0))
    for sx in (-0.30,0.30):
        for sy in (-0.26,0.26): add_cyl(bm, (sx,sy,0.03), 0.032, 0.028, 0.06, 10)
    parca("Krom", bm, mat("Krom",(0.82,0.84,0.88),0.18,0.92))

EKLER = [
    ("13_cocuk_yatagi","Yapi_CocukYatagi",m_cocuk_yatagi), ("14_calisma_masasi","Yapi_CalismaMasasi",m_calisma_masasi),
    ("15_dresuar_ayna","Yapi_DresuarAyna",m_dresuar_ayna), ("16_mutfak_tezgah","Yapi_MutfakTezgahSeti",m_mutfak_tezgah),
    ("17_banyo_lavabo","Yapi_BanyoLavaboSeti",m_banyo_lavabo), ("18_buzdolabi_retro","Yapi_BuzdolabiRetro",m_buzdolabi_retro),
]
for tag, ad, fn in EKLER:
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"yapi_{tag}.png"))
print("6 EK OZGUN MOBILYA FBX (13..18) TAMAM!")
