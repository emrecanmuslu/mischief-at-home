# Yenilenmis Cocuk Odasi A / B / C / D (Gercek D2_KampCadir ve D3_Ranza FBX'leriyle!)
import bpy, bmesh, math, os, sys
from mathutils import Vector

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
D2_DIR = os.path.abspath(os.path.join(DIR, "..", "dunya2"))
D3_DIR = os.path.abspath(os.path.join(DIR, "..", "dunya3"))
if DIR not in sys.path: sys.path.insert(0, DIR)
from uret_salon_abcd import (
    temizle, mat, parca, add_box, fbx_koy, pencere_perde_ekle, kapi_ekle, render_ikili
)
from uret_diger_odalar_abcd import dikdortgen_kabuk, cokgen_kabuk, cyatak, cmasa

def fbx_klasorden(klasor, fbx_ad, pos, rot_z=0.0, scale=1.0):
    yol = os.path.join(klasor, fbx_ad + ".fbx")
    if not os.path.exists(yol): return
    onceki = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=yol)
    yeniler = [o for o in bpy.data.objects if o not in onceki and o.type == 'MESH']
    p = bpy.data.objects.new(fbx_ad + "_Root", None)
    bpy.context.scene.collection.objects.link(p)
    p.location = Vector(pos); p.rotation_euler = (0,0,math.radians(rot_z)); p.scale = (scale,scale,scale)
    for o in yeniler: o.parent = p

# C-A: Klasik Kare Cocuk Odasi (dolu dolu)
def cocuk_a():
    dikdortgen_kabuk(5.0, 5.0, (0.82,0.68,0.50), (0.88,0.92,0.96), (0.95,0.90,0.82), (0.68,0.50,0.34))
    pencere_perde_ekle((0.35, 2.5, 1.62), 1.55, 1.15, 0, (0.94,0.76,0.78))
    cyatak((-1.65, 1.55, 0), 0); cmasa((0.35, 2.12, 0), 0); kapi_ekle((2.5, 1.45), 90)
    fbx_koy("Dekor_KitaplikMini", (2.26, -0.65, 0), -90, 1.1); fbx_koy("Dekor_DuvarBayrak", (-1.55, 2.38, 1.95), 0, 0.95)
    fbx_koy("Dekor_YuvarlakHali", (0.15, -0.25, 0), 0, 1.25); fbx_koy("Dekor_OyuncakSandigi", (-1.65, -1.35, 0), 90, 1.0)
    fbx_koy("Dekor_OyuncakTren", (0.15, -0.25, 0.02), -20, 1.3); fbx_koy("Dekor_Puf", (1.25, -0.95, 0), 0, 1.0)
    fbx_koy("Dekor_GeceLambasiYildiz", (0.65, 2.12, 0.71), 0, 1.0); fbx_koy("Dekor_DuvarSaati", (2.38, -0.65, 1.55), -90, 1.0)

# C-B: Cadir / Oyun Koseli Arka-Sag L-Oda (D2_KampCadir + yildiz gece lambasi!)
def cocuk_b():
    z = [(-2.5,-2.5), (2.6,-2.5), (2.6,0.5), (0.5,0.5), (0.5,2.6), (-2.5,2.6)]
    segs = [((-2.5,2.6),(0.5,2.6)), ((0.5,2.6),(0.5,0.5)), ((0.5,0.5),(2.6,0.5)), ((2.6,0.5),(2.6,-2.5))]
    cokgen_kabuk(z, segs, (0.82,0.68,0.50), (0.90,0.94,0.88), (0.96,0.92,0.84), (0.66,0.48,0.32))
    pencere_perde_ekle((-0.95, 2.6, 1.62), 1.48, 1.12, 0, (0.94,0.78,0.74))
    cyatak((-1.75, 1.62, 0), 0); kapi_ekle((2.6, -1.55), 90)
    # Arka-sag L basamaginin onunde GERCEK MINI KAMP CADIRI!
    fbx_klasorden(D2_DIR, "D2_KampCadir", (1.55, -0.15, 0), -25, 1.15)
    fbx_koy("Dekor_KitaplikMini", (0.18, 1.55, 0), -90, 1.0); fbx_koy("Dekor_DuvarBayrak", (1.55, 0.36, 1.92), 0, 0.95)
    fbx_koy("Dekor_YuvarlakHali", (-0.35, -0.65, 0), 0, 1.25); fbx_koy("Dekor_OyuncakTren", (-0.35, -0.65, 0.02), 15, 1.3)
    fbx_koy("Dekor_OyuncakSandigi", (-1.85, -1.35, 0), 90, 1.0); fbx_koy("Dekor_Puf", (0.95, -1.25, 0), 0, 1.0)

# C-C: Cumbali Okuma & Cizim Odasi (45 derece trapez cumba sediri!)
def cocuk_c():
    z = [(-2.5,-2.5), (2.5,-2.5), (2.5,2.1), (1.7,2.1), (1.1,3.1), (-1.1,3.1), (-1.7,2.1), (-2.5,2.1)]
    segs = [((-2.5,2.1),(-1.7,2.1)), ((-1.7,2.1),(-1.1,3.1)), ((-1.1,3.1),(1.1,3.1)), ((1.1,3.1),(1.7,2.1)), ((1.7,2.1),(2.5,2.1)), ((2.5,2.1),(2.5,-2.5))]
    cokgen_kabuk(z, segs, (0.82,0.68,0.50), (0.95,0.90,0.88), (0.90,0.84,0.88), (0.66,0.48,0.32))
    pencere_perde_ekle((0.0, 3.1, 1.60), 1.80, 1.15, 0, (0.96,0.86,0.78))
    bm = bmesh.new(); add_box(bm, (0.0, 2.74, 0.24), (2.04, 0.56, 0.42)); parca("OkumaSedir", bm, mat("SedirC",(0.54,0.76,0.84),0.90))
    cyatak((1.88, -0.65, 0), -90); cmasa((-1.95, 0.65, 0), 90); kapi_ekle((2.5, 1.25), 90)
    fbx_koy("Dekor_YuvarlakHali", (-0.25, -0.45, 0), 0, 1.25); fbx_koy("Dekor_OyuncakTren", (-0.25, -0.45, 0.02), -30, 1.3)
    fbx_koy("Dekor_OyuncakSandigi", (-1.55, -1.55, 0), 45, 1.0); fbx_koy("Dekor_DuvarBayrak", (2.36, -0.65, 1.88), -90, 0.95)
    fbx_koy("Dekor_Puf", (0.15, 1.55, 0), 0, 1.0); fbx_koy("Dekor_GeceLambasiYildiz", (-1.95, 0.65, 0.71), 90, 1.0)

# C-D: 45 Derece Panoramik & Ranza Koseli Oda (Gercek D3_Ranza FBX!)
def cocuk_d():
    z = [(-2.5,-2.5), (2.6,-2.5), (2.6,0.8), (0.8,2.6), (-2.5,2.6)]
    segs = [((-2.5,2.6),(0.8,2.6)), ((0.8,2.6),(2.6,0.8)), ((2.6,0.8),(2.6,-2.5))]
    cokgen_kabuk(z, segs, (0.80,0.66,0.48), (0.86,0.92,0.96), (0.82,0.88,0.94), (0.60,0.44,0.28))
    pencere_perde_ekle((1.70, 1.70, 1.60), 1.80, 1.15, -45, (0.94,0.84,0.76))
    # Arka-sol kosede GERCEK 2 KATLI RANZA!
    fbx_klasorden(D3_DIR, "D3_Ranza", (-1.75, 1.45, 0), 0, 1.0)
    cmasa((2.15, -0.15, 0), -90); kapi_ekle((2.6, -1.55), 90)
    fbx_koy("Dekor_KitaplikMini", (-0.15, 2.34, 0), 0, 1.05); fbx_koy("Dekor_DuvarBayrak", (-0.15, 2.48, 1.92), 0, 0.95)
    fbx_koy("Dekor_YuvarlakHali", (0.15, -0.35, 0), 0, 1.25); fbx_koy("Dekor_OyuncakTren", (0.15, -0.35, 0.02), -15, 1.3)
    fbx_koy("Dekor_OyuncakSandigi", (-1.65, -1.35, 0), 90, 1.0); fbx_koy("Dekor_Puf", (1.15, 1.05, 0), 0, 1.0)

for ad, fn in [("cocuk_odasi_A", cocuk_a), ("cocuk_odasi_B", cocuk_b), ("cocuk_odasi_C", cocuk_c), ("cocuk_odasi_D", cocuk_d)]:
    temizle(); fn(); render_ikili(os.path.join(PREV_DIR, f"{ad}.png"))
print("YENILENMIS COCUK ODASI A/B/C/D TAMAM!")
