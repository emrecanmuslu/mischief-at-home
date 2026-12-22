import bpy, bmesh, math, os, sys
from mathutils import Vector

D2_DIR = r"c:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\dunya2"
if D2_DIR not in sys.path:
    sys.path.insert(0, D2_DIR)
import uret_d2_parti1 as u
from uret_d2_parti1 import (
    temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci
)

OUT_DIR  = r"c:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\mobilya_yenileme"
PREV_DIR = os.path.join(OUT_DIR, "onizleme")
# 2026-12-22: arguman verilirse yalniz istenen mobilyalar uretilir: blender -b -P uret_mobilyalar.py -- <cikis> [Mob_Ad|etiket ...]
ARGS = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
if ARGS: OUT_DIR = ARGS[0]; PREV_DIR = os.path.join(OUT_DIR, "onizleme")
SECILI = set(ARGS[1:])
os.makedirs(PREV_DIR, exist_ok=True)
u.OUT_DIR, u.PREV_DIR = OUT_DIR, PREV_DIR

def disa_aktar(ad):
    yol = os.path.join(OUT_DIR, f"{ad}.fbx")
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=yol, use_selection=True,
        global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True,
        object_types={'MESH'}, use_mesh_modifiers=True, mesh_smooth_type='FACE',
        use_tspace=False, embed_textures=False, path_mode='AUTO'
    )
    tris = sum(len(o.data.polygons) * 2 for o in objs)
    print(f"[FBX] {ad}: {len(objs)} parca ({', '.join(o.name for o in objs)}), {tris} ucgen")

# 1. Mob_Kanepe (Salon · 3'lu yumusak kece kanepe + kirlentler · 1.96 x 0.88 x 0.88)
def m_kanepe():
    bm = bmesh.new()
    add_box(bm, (0, 0.02, 0.22), (1.84, 0.78, 0.18), bevel=0.04) # alt kasa
    add_box(bm, (0, 0.34, 0.56), (1.88, 0.22, 0.56), (-7,0,0), bevel=0.06) # sirtlik
    for sx in (-0.88, 0.88):
        add_box(bm, (sx, 0.02, 0.44), (0.20, 0.84, 0.42), bevel=0.05) # yumusak kolcaklar
    parca("Govde", bm, mat("KanepeAda",(0.40,0.68,0.64),0.92))
    bm = bmesh.new()
    for sx in (-0.54, 0.0, 0.54):
        add_box(bm, (sx, -0.04, 0.36), (0.52, 0.66, 0.14), bevel=0.04) # 3 oturma minderi
        add_box(bm, (sx,  0.22, 0.62), (0.50, 0.14, 0.36), (-10,0,0), bevel=0.04) # 3 sirt minderi
    parca("Minderler", bm, mat("KanepeAcik",(0.48,0.74,0.70),0.92))
    bm = bmesh.new()
    add_sph(bm, (-0.64, 0.12, 0.54), 0.19, (1.05,0.42,0.95), 12, 7, (-14,0,18))
    parca("Kirlent_Sol", bm, mat("Hardal",(0.92,0.72,0.34),0.92))
    bm = bmesh.new()
    add_sph(bm, ( 0.64, 0.12, 0.54), 0.19, (1.05,0.42,0.95), 12, 7, (-14,0,-18))
    parca("Kirlent_Sag", bm, mat("Hardal",(0.92,0.72,0.34),0.92))
    bm = bmesh.new()
    for sx in (-0.80, 0.80):
        for sy in (-0.28, 0.28):
            add_cyl(bm, (sx, sy, 0.075), 0.030, 0.020, 0.15, 10)
    parca("Ayaklar", bm, mat("Ahsap",(0.62,0.42,0.26),0.74))

# 2. Mob_Kitaplik (Salon / Cocuk · 4 rafli kitaplik + renkli kitaplar · 1.04 x 1.72 x 0.38)
def m_kitaplik():
    bm = bmesh.new()
    for sx in (-0.49, 0.49): add_box(bm, (sx, 0, 0.86), (0.05, 0.36, 1.70), bevel=0.008)
    for sz in (0.12, 0.50, 0.88, 1.26, 1.68): add_box(bm, (0, 0, sz), (0.98, 0.35, 0.04), bevel=0.006)
    add_box(bm, (0, 0.165, 0.90), (0.98, 0.025, 1.60)) # arka panel
    for sx in (-0.42, 0.42):
        for sy in (-0.12, 0.12): add_cyl(bm, (sx, sy, 0.05), 0.024, 0.018, 0.10, 8)
    parca("Iskelet", bm, mat("Mese",(0.72,0.52,0.34),0.74))
    # Kitaplar (3 renk grubu, hafif egik dizili)
    b1, b2, b3 = bmesh.new(), bmesh.new(), bmesh.new()
    add_box(b1, (-0.34, 0.02, 1.40), (0.055, 0.22, 0.24)); add_box(b1, (-0.27, 0.02, 1.38), (0.055, 0.22, 0.20))
    add_box(b1, ( 0.28, 0.02, 1.02), (0.06,  0.22, 0.24)); add_box(b1, (-0.22, 0.02, 0.64), (0.06,  0.22, 0.24))
    add_box(b2, (-0.20, 0.02, 1.39), (0.06,  0.22, 0.22)); add_box(b2, (-0.11, 0.02, 1.38), (0.055, 0.22, 0.22), (0,-12,0))
    add_box(b2, ( 0.14, 0.02, 1.01), (0.055, 0.22, 0.22)); add_box(b2, (-0.30, 0.02, 0.63), (0.055, 0.22, 0.22))
    add_box(b3, ( 0.22, 0.02, 1.38), (0.28,  0.24, 0.20), bevel=0.012) # dekoratif saklama kutusu
    add_box(b3, (-0.26, 0.02, 1.01), (0.26,  0.24, 0.22), bevel=0.012)
    add_box(b3, ( 0.22, 0.02, 0.63), (0.26,  0.22, 0.20), bevel=0.012)
    parca("KitapMercan", b1, mat("Mercan",(0.86,0.44,0.38),0.84))
    parca("KitapTurkuaz", b2, mat("Turkuaz",(0.38,0.68,0.72),0.84))
    parca("Kutular", b3, mat("Krem",(0.95,0.90,0.78),0.88))

# 3. Mob_KediKulesi (Salon · 2 katli tirmalama kulesi + yuva + ponpon · 0.68 x 1.32 x 0.68)
def m_kedi_kulesi():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.03), (0.64, 0.64, 0.06), bevel=0.02) # taban
    add_box(bm, (-0.08, 0.06, 0.24), (0.38, 0.36, 0.36), bevel=0.03) # alt kedi yuvasi
    add_box(bm, ( 0.14, -0.08, 0.68), (0.38, 0.34, 0.05), bevel=0.02) # orta platform
    add_cyl(bm, (-0.06, 0.04, 1.18), 0.24, 0.22, 0.06, 18) # ust yatak tabani
    add_torus(bm, (-0.06, 0.04, 1.24), 0.21, 0.045, 18, 8) # ust yatak kenari
    parca("Pelus", bm, mat("KremPelus",(0.94,0.89,0.80),0.95))
    bm = bmesh.new()
    add_cyl(bm, (-0.08, -0.12, 0.22), 0.11, 0.11, 0.03, 14, (90,0,0)) # yuva giris deligi
    parca("YuvaIc", bm, mat("KoyuIc",(0.24,0.20,0.18),0.95))
    bm = bmesh.new()
    add_cyl(bm, ( 0.18, -0.10, 0.36), 0.055, 0.055, 0.62, 12) # sag direk
    add_cyl(bm, (-0.06,  0.04, 0.80), 0.058, 0.058, 0.76, 12) # ust direk
    parca("HasirDirek", bm, mat("Hasir",(0.78,0.62,0.40),0.90))
    bm = bmesh.new()
    add_cyl(bm, (0.14, 0.04, 1.06), 0.007, 0.007, 0.22, 6)
    add_sph(bm, (0.14, 0.04, 0.94), 0.045, segs=10, rings=7) # asili ponpon top
    parca("Ponpon", bm, mat("Mercan",(0.90,0.48,0.42),0.92))

# 4. Mob_YemekMasasi (Mutfak / Salon · Yuvarlatilmis ahsap masa · 1.38 x 0.76 x 0.84)
def m_yemek_masasi():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.735), (1.38, 0.84, 0.055), bevel=0.018)
    parca("Tabla", bm, mat("Mese",(0.74,0.54,0.34),0.66))
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.675), (1.22, 0.68, 0.07), bevel=0.008) # alt cerceve
    for sx in (-0.56, 0.56):
        for sy in (-0.30, 0.30):
            add_cyl(bm, (sx, sy, 0.35), 0.032, 0.022, 0.70, 10)
    parca("Ayaklar", bm, mat("KoyuMese",(0.60,0.42,0.26),0.74))

# 5. Mob_Sandalye (Genel · Ergonomik ahsap + minderli sandalye · 0.46 x 0.84 x 0.48)
def m_sandalye():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.43), (0.44, 0.44, 0.045), bevel=0.014)
    for sx in (-0.18, 0.18):
        add_cyl(bm, (sx, -0.17, 0.215), 0.020, 0.016, 0.43, 8)
        add_cyl(bm, (sx,  0.18, 0.42),  0.020, 0.016, 0.84, 8, (-5,0,0))
    add_box(bm, (0, 0.21, 0.74), (0.40, 0.035, 0.18), (-5,0,0), bevel=0.012) # ust sirtlik
    add_box(bm, (0, 0.19, 0.56), (0.36, 0.025, 0.04), (-5,0,0)) # ara cita
    parca("Iskelet", bm, mat("Mese",(0.72,0.52,0.34),0.72))
    bm = bmesh.new()
    add_box(bm, (0, -0.01, 0.47), (0.38, 0.38, 0.045), bevel=0.018)
    parca("Minder", bm, mat("Turkuaz",(0.44,0.74,0.74),0.90))

# 6. Mob_Gardirop (Cocuk / Ebeveyn · Cift kapakli + alt cekmeceli · 1.18 x 1.94 x 0.56)
def m_gardirop():
    bm = bmesh.new()
    add_box(bm, (0, 0, 1.00), (1.14, 0.52, 1.80), bevel=0.015)
    add_box(bm, (0, 0, 1.92), (1.20, 0.56, 0.05), bevel=0.012) # ust tac
    for sx in (-0.48, 0.48):
        for sy in (-0.20, 0.20): add_cyl(bm, (sx, sy, 0.05), 0.028, 0.022, 0.10, 8)
    parca("Govde", bm, mat("Krem",(0.96,0.93,0.86),0.72))
    bm = bmesh.new()
    for sx in (-0.27, 0.27):
        add_box(bm, (sx, -0.265, 1.18), (0.50, 0.025, 1.24), bevel=0.008) # 2 uzun kapak
    add_box(bm, (0, -0.265, 0.32), (1.04, 0.025, 0.34), bevel=0.008) # alt cekmece
    parca("Kapaklar", bm, mat("MintPastel",(0.70,0.86,0.82),0.68))
    bm = bmesh.new()
    for sx in (-0.06, 0.06): add_cyl(bm, (sx, -0.29, 1.16), 0.012, 0.012, 0.16, 8)
    for sx in (-0.24, 0.24): add_sph(bm, (sx, -0.29, 0.32), 0.020, segs=8, rings=6)
    parca("Kulplar", bm, mat("Altin",(0.88,0.70,0.26),0.26,0.84))

# 7. Mob_CekmeceliDolap (Genel · 3 cekmeceli sifonyer · 0.92 x 0.86 x 0.46)
def m_cekmeceli_dolap():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.46), (0.88, 0.44, 0.74), bevel=0.014)
    for sx in (-0.36, 0.36):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.05), 0.026, 0.018, 0.10, 8)
    parca("Govde", bm, mat("Mese",(0.72,0.52,0.34),0.74))
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.845), (0.94, 0.48, 0.04), bevel=0.010)
    for sz in (0.24, 0.47, 0.70):
        add_box(bm, (0, -0.225, sz), (0.78, 0.025, 0.19), bevel=0.008)
    parca("Cekmeceler", bm, mat("Krem",(0.96,0.93,0.86),0.70))
    bm = bmesh.new()
    for sz in (0.24, 0.47, 0.70):
        for sx in (-0.18, 0.18): add_sph(bm, (sx, -0.248, sz), 0.018, segs=8, rings=6)
    parca("Kulplar", bm, mat("Altin",(0.88,0.70,0.26),0.26,0.84))

# 8. Mob_Klozet (Banyo · Yuvarlatilmis porselen klozet · 0.42 x 0.78 x 0.66)
def m_klozet():
    bm = bmesh.new()
    add_cyl(bm, (0, -0.06, 0.16), 0.15, 0.19, 0.32, 16) # ayak
    add_cyl(bm, (0, -0.08, 0.36), 0.18, 0.21, 0.14, 18) # hazne
    add_box(bm, (0,  0.19, 0.56), (0.38, 0.20, 0.42), bevel=0.04) # rezervuar
    add_box(bm, (0,  0.19, 0.78), (0.40, 0.22, 0.04), bevel=0.015) # rezervuar kapagi
    add_cyl(bm, (0, -0.08, 0.44), 0.205, 0.205, 0.032, 18) # kapak
    parca("Porselen", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.70))
    bm = bmesh.new()
    add_cyl(bm, (0, 0.19, 0.805), 0.028, 0.028, 0.02, 12) # sifon dugmesi
    parca("Krom", bm, mat("Krom",(0.82,0.84,0.88),0.18,0.90))

# 9. Mob_KlasikKuvet (Banyo · Ayakli klasik porselen kuvet · 1.64 x 0.82 x 0.64 govde)
# 2026-12-22: govde dolu blok degildi, su yokken "bos" gorunemiyordu. Simdi gercekten oyuk: dis ceper alttan yukari genisler,
# ustte disa kivrik yuvarlak bordur, ic havuz yuvarlatilmis kosegen, ic taban z=0.16 (ic derinlik bordur ustunden 0.48),
# duvar ~4-5 cm. Su ayri nesne: ic havuzu z=0.615'e kadar dolduran govde (kenarlari ic duvara 3 mm gomulu, ustu duz).
def _kuvet_halka(bm, hx, hy, z, n=48, p=2.6):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n; c, s_ = math.cos(a), math.sin(a)
        pts.append(bm.verts.new((hx * math.copysign(abs(c) ** (2 / p), c), hy * math.copysign(abs(s_) ** (2 / p), s_), z)))
    return pts

def _kuvet_lof(bm, profil, n=48):
    """profil: [(hx, hy, z)] — ilk ve son eleman hx=0 ise kutup (yelpaze)."""
    hal = [[bm.verts.new((0, 0, z))] if hx <= 0 else _kuvet_halka(bm, hx, hy, z, n) for hx, hy, z in profil]
    for a, b in zip(hal, hal[1:]):
        for i in range(n):
            j = (i + 1) % n
            if len(a) == 1: bm.faces.new((a[0], b[j], b[i]))
            elif len(b) == 1: bm.faces.new((a[i], a[j], b[0]))
            else: bm.faces.new((a[i], a[j], b[j], b[i]))

KUVET_IC = [(0.765, 0.355, 0.625), (0.752, 0.342, 0.60), (0.735, 0.325, 0.50), (0.705, 0.298, 0.35), (0.675, 0.268, 0.24),
            (0.652, 0.244, 0.19), (0.62, 0.212, 0.168), (0.56, 0.152, 0.16)]
KUVET_IC_TABAN = 0.16

def m_klasik_kuvet():
    bm = bmesh.new()
    dis = [(0, 0, 0.09), (0.60, 0.21, 0.09), (0.652, 0.255, 0.098), (0.68, 0.28, 0.12), (0.712, 0.312, 0.20), (0.745, 0.345, 0.35),
           (0.775, 0.37, 0.50), (0.79, 0.382, 0.575), (0.808, 0.398, 0.596), (0.82, 0.41, 0.615), (0.818, 0.408, 0.632),
           (0.806, 0.396, 0.6425), (0.786, 0.376, 0.6425), (0.772, 0.362, 0.638)]
    _kuvet_lof(bm, dis + KUVET_IC + [(0, 0, KUVET_IC_TABAN)])
    parca("Kuvet", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.70))
    # su: ic profilin 0.615 altindaki halkalari 3 mm disa (duvarin icine), ustte duz yuzey
    zs = 0.615; (ax, ay, az), (bx, by, bz) = KUVET_IC[1], KUVET_IC[0]; t = (zs - az) / (bz - az)
    su = [(ax + (bx - ax) * t, ay + (by - ay) * t, zs)] + [p for p in KUVET_IC if p[2] < zs]
    su = [(0, 0, zs)] + [(hx + 0.003, hy + 0.003, max(z, KUVET_IC_TABAN + 0.004)) for hx, hy, z in su] + [(0, 0, KUVET_IC_TABAN + 0.004)]
    bm = bmesh.new(); _kuvet_lof(bm, su)
    parca("Su", bm, mat("Su",(0.48,0.82,0.94),0.12,coat=0.85))
    bm = bmesh.new()
    for sx in (-1, 1):
        for sy in (-1, 1):
            # pence ayak: yerde top, ustune kapanan 3 pence, govdeye yukselen kivrik bacak ve govdeye oturan genis omuz
            px, py = sx * 0.585, sy * 0.245
            add_sph(bm, (px, py, 0.03), 0.03, (1, 1, 1), 10, 6)
            for k in range(3):
                a = math.radians(-60 + 60 * k) + (0 if sx > 0 else math.pi)
                add_sph(bm, (px + math.cos(a) * 0.026, py + math.sin(a) * 0.026 * sy, 0.03), 0.012, (1.6, 0.8, 1.0), 8, 5, (0, -35, math.degrees(a)))
            add_tube(bm, [Vector((px, py, 0.05)), Vector((px * 0.985, py * 0.97, 0.08)), Vector((px * 0.96, py * 0.92, 0.105)), Vector((px * 0.94, py * 0.86, 0.125))],
                     [0.02, 0.018, 0.022, 0.03], 10)
            add_sph(bm, (px * 0.94, py * 0.86, 0.128), 0.034, (1.25, 1.0, 0.45), 12, 6)
    # klasik batarya: bordurun ucunda iki dikme, ust kopru, kugu boyunlu ağız, iki yildiz musluk
    bx = 0.789
    for sy in (-1, 1):
        add_cyl(bm, (bx, sy * 0.07, 0.668), 0.011, 0.009, 0.05, 10)
        add_sph(bm, (bx, sy * 0.07, 0.646), 0.017, (1, 1, 0.35), 10, 5)
        add_sph(bm, (bx, sy * 0.07, 0.708), 0.015, (1, 1, 0.9), 10, 6)
        for k in range(4):
            add_box(bm, (bx + math.cos(math.radians(45 + 90 * k)) * 0.012, sy * 0.07 + math.sin(math.radians(45 + 90 * k)) * 0.012, 0.722), (0.022, 0.007, 0.007), (0, 0, 45 + 90 * k))
    add_tube(bm, [Vector((bx, -0.07, 0.695)), Vector((bx, 0.07, 0.695))], 0.009, 8)
    add_tube(bm, [Vector((bx, 0, 0.695)), Vector((bx, 0, 0.76)), Vector((bx - 0.02, 0, 0.805)), Vector((bx - 0.065, 0, 0.815)), Vector((bx - 0.1, 0, 0.79)), Vector((bx - 0.11, 0, 0.76))], 0.0115, 10)
    parca("BataryaAyak", bm, mat("Altin",(0.88,0.70,0.26),0.24,0.86))

# 10. Mob_BahceBanki (Bahce · Citali ahsap + metal kolcakli + minderli bank · 1.46 x 0.84 x 0.62)
def m_bahce_banki():
    bm = bmesh.new()
    for sy in (-0.16, 0.0, 0.16): add_box(bm, (0, sy, 0.42), (1.40, 0.12, 0.035), bevel=0.008) # oturma citalari
    for sz in (0.58, 0.72, 0.84): add_box(bm, (0, 0.24 + (sz-0.58)*0.12, sz), (1.40, 0.035, 0.09), (-8,0,0), bevel=0.008)
    parca("Ahsap", bm, mat("BahceAhsap",(0.72,0.50,0.30),0.76))
    bm = bmesh.new()
    for sx in (-0.66, 0.66):
        add_box(bm, (sx, -0.20, 0.30), (0.045, 0.045, 0.60)) # on ayak + kolcak diregi
        add_box(bm, (sx,  0.22, 0.42), (0.045, 0.045, 0.84)) # arka ayak + sirt diregi
        add_box(bm, (sx,  0.01, 0.60), (0.055, 0.48,  0.04), bevel=0.01) # kolcak
        add_box(bm, (sx,  0.01, 0.40), (0.04,  0.44,  0.04)) # yan baglanti
    parca("Metal", bm, mat("KoyuYesilMetal",(0.24,0.38,0.34),0.36,0.70))
    bm = bmesh.new()
    add_box(bm, (0, -0.02, 0.46), (1.26, 0.40, 0.055), bevel=0.022)
    parca("Minder", bm, mat("Krem",(0.97,0.94,0.86),0.92))

# 11. Mob_BahceKumHavuzu (Bahce · Kose oturakli ahsap kum havuzu + kum tepesi · 1.56 x 0.36 x 1.56)
def m_kum_havuzu():
    bm = bmesh.new()
    for sy in (-0.74, 0.74): add_box(bm, (0, sy, 0.14), (1.56, 0.08, 0.28), bevel=0.012)
    for sx in (-0.74, 0.74): add_box(bm, (sx, 0, 0.14), (0.08, 1.40, 0.28), bevel=0.012)
    # 4 kosede ucgenimsi oturma tahtasi
    for sx in (-0.64, 0.64):
        for sy in (-0.64, 0.64): add_box(bm, (sx, sy, 0.285), (0.26, 0.26, 0.03), (0,0,45), bevel=0.008)
    parca("Kasa", bm, mat("Ahsap",(0.72,0.52,0.32),0.78))
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.11), (1.42, 1.42, 0.20))
    add_sph(bm, (-0.18, 0.12, 0.21), 0.34, (1.2,1.0,0.35), 14, 7) # yumusak kum tepesi
    add_sph(bm, ( 0.24,-0.16, 0.20), 0.24, (1.0,1.0,0.32), 12, 6)
    parca("Kum", bm, mat("Kum",(0.93,0.82,0.56),0.95))
    bm = bmesh.new()
    add_cyl(bm, (0.28, 0.28, 0.28), 0.065, 0.09, 0.14, 12) # minik kum kalibi/kovasi
    parca("Kova", bm, mat("Mercan",(0.90,0.42,0.36),0.55))

# 12. Mob_OyuncakSandigi (Cocuk Odasi · Yumusak kenarli yildizli sandik · 0.86 x 0.52 x 0.48)
def m_oyuncak_sandigi():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.24), (0.82, 0.44, 0.42), bevel=0.025)
    for sx in (-0.34, 0.34):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.025), 0.028, 0.022, 0.05, 8)
    parca("Govde", bm, mat("Krem",(0.96,0.92,0.84),0.78))
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.47), (0.88, 0.48, 0.06), bevel=0.02) # ust kapak
    parca("Kapak", bm, mat("MaviPastel",(0.52,0.76,0.88),0.72))
    bm = bmesh.new()
    # On yuzde kabartma yildiz suslemesi (2 capraz kutu + orta kure)
    add_box(bm, (0, -0.228, 0.25), (0.14, 0.02, 0.14), (0,0,0), bevel=0.005)
    add_box(bm, (0, -0.228, 0.25), (0.14, 0.02, 0.14), (0,45,0), bevel=0.005)
    parca("YildizSus", bm, mat("Hardal",(0.94,0.74,0.28),0.55))

# 13. Mob_Ayakkabilik (Koridor · 2 rafli + minderli antre ayakkabiligi · 0.88 x 0.50 x 0.34)
def m_ayakkabilik():
    bm = bmesh.new()
    for sx in (-0.41, 0.41): add_box(bm, (sx, 0, 0.23), (0.045, 0.32, 0.46), bevel=0.01)
    add_box(bm, (0, 0, 0.45), (0.86, 0.34, 0.035), bevel=0.01) # ust tabla
    for sz in (0.12, 0.28):
        for sy in (-0.09, 0.0, 0.09): add_box(bm, (0, sy, sz), (0.78, 0.045, 0.02)) # citali raflar
    parca("Ahsap", bm, mat("Mese",(0.72,0.52,0.34),0.74))
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.49), (0.80, 0.30, 0.055), bevel=0.02)
    parca("Minder", bm, mat("AdaYesil",(0.44,0.70,0.64),0.92))

MOBILYALAR = [
    ("01_kanepe",         "Mob_Kanepe",         m_kanepe),
    ("02_kitaplik",       "Mob_Kitaplik",       m_kitaplik),
    ("03_kedi_kulesi",    "Mob_KediKulesi",     m_kedi_kulesi),
    ("04_yemek_masasi",   "Mob_YemekMasasi",    m_yemek_masasi),
    ("05_sandalye",       "Mob_Sandalye",       m_sandalye),
    ("06_gardirop",       "Mob_Gardirop",       m_gardirop),
    ("07_cekmeceli_dolap","Mob_CekmeceliDolap", m_cekmeceli_dolap),
    ("08_klozet",         "Mob_Klozet",         m_klozet),
    ("09_klasik_kuvet",   "Mob_KlasikKuvet",    m_klasik_kuvet),
    ("10_bahce_banki",    "Mob_BahceBanki",     m_bahce_banki),
    ("11_kum_havuzu",     "Mob_BahceKumHavuzu", m_kum_havuzu),
    ("12_oyuncak_sandigi","Mob_OyuncakSandigi", m_oyuncak_sandigi),
    ("13_ayakkabilik",    "Mob_Ayakkabilik",    m_ayakkabilik),
]

for tag, ad, fn in MOBILYALAR:
    if SECILI and ad not in SECILI and tag not in SECILI: continue
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"mob_{tag}.png"))
print("YENILENEN MOBILYA FBX TAMAM!")
