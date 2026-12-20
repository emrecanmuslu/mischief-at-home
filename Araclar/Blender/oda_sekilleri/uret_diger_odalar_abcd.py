# Dunya 1 & Meta Ev — Her Odaya Ozgu 4 Mimari Sekil (Mutfak, Cocuk Odasi, Koridor, Banyo, Bahce = 20 ozgun render)
# Tum sekiller %0 kor nokta (KAM 1) ve Secenek A tam yasam alani standardinda!
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
if DIR not in sys.path: sys.path.insert(0, DIR)
from uret_salon_abcd import (
    temizle, mat, parca, add_box, add_poly_zemin, add_duvar_seg,
    fbx_koy, pencere_perde_ekle, kapi_ekle, tablo_galerisi, render_ikili
)

def add_cyl(bm, c, r1, r2, h, segs=14, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=h)
    for v in res['verts']: v.co = Vector(c) + R @ v.co

def dikdortgen_kabuk(w, d, z_col, d_col, l_col, s_col, acik=False):
    hw, hd = w * 0.5, d * 0.5
    z = [(-hw,-hd), (hw,-hd), (hw,hd), (-hw,hd)]
    bm = bmesh.new(); add_poly_zemin(bm, z); parca("Zemin", bm, mat("Z", z_col, 0.80))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    h = 1.10 if acik else 2.65
    add_duvar_seg(bm_d, bm_l, bm_s, (-hw, hd), (hw, hd), h=h)
    add_duvar_seg(bm_d, bm_l, bm_s, ( hw, hd), (hw,-hd), h=h)
    parca("Duvar", bm_d, mat("D", d_col, 0.88))
    if not acik:
        parca("Lambri", bm_l, mat("L", l_col, 0.80))
        parca("Sup", bm_s, mat("S", s_col, 0.76))

def cokgen_kabuk(z_pts, segs, z_col, d_col, l_col, s_col, acik=False):
    bm = bmesh.new(); add_poly_zemin(bm, z_pts); parca("Zemin", bm, mat("Z", z_col, 0.80))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    h = 1.10 if acik else 2.65
    for p1, p2 in segs: add_duvar_seg(bm_d, bm_l, bm_s, p1, p2, h=h)
    parca("Duvar", bm_d, mat("D", d_col, 0.88))
    if not acik:
        parca("Lambri", bm_l, mat("L", l_col, 0.80))
        parca("Sup", bm_s, mat("S", s_col, 0.76))

# ==================== 1. MUTFAK (4 OZGUN SEKIL) ====================
def tezgah(pos, boy=2.1, rot_z=0, ust_dolap=True):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.44)), (boy, 0.62, 0.84), (0,0,rot_z)); parca("TezgahAlt", bm, mat("DolapKrem",(0.95,0.92,0.85),0.72))
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.88)), (boy+0.04, 0.66, 0.05), (0,0,rot_z)); parca("TezgahUst", bm, mat("Ahsap",(0.68,0.48,0.30),0.70))
    if ust_dolap:
        bm = bmesh.new(); add_box(bm, cp+R@Vector((0,0.08,1.76)), (boy, 0.36, 0.62), (0,0,rot_z)); parca("UstDolap", bm, mat("DolapMint",(0.66,0.82,0.78),0.72))

def masa_sandalye(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.74)), (1.30, 0.82, 0.05), (0,0,rot_z))
    for sx in (-0.54,0.54):
        for sy in (-0.32,0.32): add_box(bm, cp+R@Vector((sx,sy,0.37)), (0.06,0.06,0.74), (0,0,rot_z))
    parca("Masa", bm, mat("Mese",(0.72,0.52,0.32),0.74))
    bm = bmesh.new()
    for sx in (-0.34, 0.34):
        for sy, srot in ((-0.54, 0), (0.54, 180)):
            p = cp + R @ Vector((sx, sy, 0))
            add_box(bm, p+Vector((0,0,0.42)), (0.38, 0.38, 0.05), (0,0,rot_z+srot))
            add_box(bm, p+Matrix.Rotation(math.radians(rot_z+srot),3,'Z')@Vector((0,-0.17,0.68)), (0.38, 0.05, 0.48), (0,0,rot_z+srot))
    parca("Sand", bm, mat("Mercan",(0.88,0.52,0.44),0.82))
    bm = bmesh.new(); add_cyl(bm, cp+Vector((0,0,0.88)), 0.14, 0.14, 0.18, 16); parca("Tencere", bm, mat("BulmacaKirm",(0.90,0.20,0.18),0.25))

def buzdolabi(pos, rot_z=0):
    bm = bmesh.new(); add_box(bm, Vector(pos)+Vector((0,0,0.92)), (0.76, 0.72, 1.84), (0,0,rot_z)); parca("Buz", bm, mat("MintBuz",(0.58,0.82,0.80),0.32))

def mutfak_a(): # Klasik L-Tezgahli Kare
    dikdortgen_kabuk(5.0, 5.0, (0.88,0.84,0.76), (0.96,0.92,0.82), (0.82,0.88,0.84), (0.64,0.46,0.30))
    tezgah((-0.55, 2.15, 0), 2.30, 0); buzdolabi((-2.05, 2.10, 0), 0); kapi_ekle((2.5, 1.35), 90)
    tezgah((2.15, -0.65, 0), 1.85, -90); masa_sandalye((-0.45, -0.45, 0), 0)
    fbx_koy("Dekor_CayTakimi", (-0.55, 2.05, 0.90), 0, 1.0); fbx_koy("Dekor_MutfakBaharatlik", (2.15, -0.55, 0.90), -90, 1.0)
    fbx_koy("Dekor_SaksiMonstera", (-2.05, -1.85, 0), 20, 1.0); fbx_koy("Dekor_DuvarSaati", (1.25, 2.38, 1.75), 0, 1.0)

def mutfak_b(): # Ada Tezgahli Genis Mutfak (5.6 x 4.8 m)
    dikdortgen_kabuk(5.6, 4.8, (0.86,0.82,0.74), (0.95,0.91,0.83), (0.78,0.86,0.84), (0.62,0.44,0.28))
    tezgah((-0.30, 2.05, 0), 3.10, 0); buzdolabi((-2.30, 2.00, 0), 0); kapi_ekle((2.8, 1.25), 90)
    pencere_perde_ekle((2.8, -0.75, 1.60), 1.55, 1.12, -90, (0.94,0.86,0.74))
    # ORTADA MUTFAK ADASI + 3 BAR TABURESI!
    bm = bmesh.new(); add_box(bm, (-0.10, -0.15, 0.45), (2.05, 0.92, 0.86)); parca("AdaAlt", bm, mat("AdaTurkuaz",(0.44,0.70,0.74),0.72))
    bm = bmesh.new(); add_box(bm, (-0.10, -0.15, 0.90), (2.18, 1.04, 0.06)); parca("AdaUst", bm, mat("Mermer",(0.97,0.96,0.94),0.25))
    bm = bmesh.new()
    for sx in (-0.65, 0.0, 0.65):
        add_cyl(bm, (-0.10+sx, -0.82, 0.62), 0.17, 0.17, 0.05, 14)
        add_cyl(bm, (-0.10+sx, -0.82, 0.31), 0.04, 0.05, 0.62, 10)
    parca("Tabureler", bm, mat("Mercan",(0.88,0.52,0.44),0.75))
    bm = bmesh.new(); add_cyl(bm, (-0.10, -0.15, 1.02), 0.14, 0.14, 0.18, 16); parca("Tencere", bm, mat("BulmacaKirm",(0.90,0.20,0.18),0.25))
    fbx_koy("Dekor_CayTakimi", (0.55, -0.15, 0.93), 0, 1.0); fbx_koy("Dekor_SaksiMonstera", (-2.30, -1.75, 0), 20, 1.05)

def mutfak_c(): # Acik Kiler Nisli Mutfak
    z = [(-2.5,-2.5), (2.5,-2.5), (2.5,1.2), (3.3,1.2), (3.3,2.5), (-2.5,2.5)]
    segs = [((-2.5,2.5),(3.3,2.5)), ((3.3,2.5),(3.3,1.2)), ((3.3,1.2),(2.5,1.2)), ((2.5,1.2),(2.5,-2.5))]
    cokgen_kabuk(z, segs, (0.88,0.84,0.76), (0.96,0.92,0.82), (0.86,0.82,0.74), (0.64,0.46,0.30))
    tezgah((-0.55, 2.15, 0), 2.30, 0); buzdolabi((-2.05, 2.10, 0), 0)
    # Sag-arka kiler nisinde 4 katli kiler rafi + kavanozlar!
    bm = bmesh.new()
    for sz in (0.35, 0.85, 1.35, 1.85): add_box(bm, (2.45, 2.22, sz), (1.35, 0.42, 0.045))
    parca("KilerRaflar", bm, mat("Ahsap",(0.68,0.48,0.30),0.76))
    fbx_koy("Dekor_MutfakBaharatlik", (2.15, 2.22, 0.88), 0, 1.15)
    fbx_koy("Dekor_CayTakimi", (2.65, 2.22, 1.38), 0, 1.0)
    kapi_ekle((2.5, -1.25), 90); masa_sandalye((-0.25, -0.35, 0), 0)
    fbx_koy("Dekor_SaksiMonstera", (-2.05, -1.85, 0), 20, 1.0)

def mutfak_d(): # Uzun Galeri Mutfak (6.0 x 3.8 m)
    dikdortgen_kabuk(6.0, 3.8, (0.86,0.83,0.75), (0.95,0.92,0.86), (0.80,0.86,0.82), (0.62,0.44,0.28))
    tezgah((-0.20, 1.56, 0), 3.80, 0); buzdolabi((-2.55, 1.52, 0), 0); kapi_ekle((3.0, 0.35), 90)
    # On-orta uzun kahvalti bari + tabureler
    bm = bmesh.new(); add_box(bm, (-0.25, -0.85, 0.78), (2.45, 0.56, 0.06))
    for sx in (-1.10, 1.10): add_box(bm, (-0.25+sx, -0.85, 0.39), (0.08, 0.48, 0.78))
    parca("KahvaltiBar", bm, mat("Mese",(0.72,0.52,0.32),0.72))
    bm = bmesh.new()
    for sx in (-0.8, 0.0, 0.8): add_cyl(bm, (-0.25+sx, -1.32, 0.52), 0.16, 0.16, 0.05, 14); add_cyl(bm, (-0.25+sx, -1.32, 0.26), 0.04, 0.05, 0.52, 10)
    parca("BarTabure", bm, mat("SariT",(0.94,0.74,0.26),0.75))
    bm = bmesh.new(); add_cyl(bm, (-0.25, -0.85, 0.90), 0.14, 0.14, 0.18, 16); parca("Tencere", bm, mat("BulmacaKirm",(0.90,0.20,0.18),0.25))
    fbx_koy("Dekor_MutfakBaharatlik", (0.65, 1.50, 0.90), 0, 1.0); fbx_koy("Dekor_SaksiMonstera", (-2.50, -1.25, 0), 20, 1.0)

# ==================== 2. COCUK ODASI (4 OZGUN SEKIL) ====================
def cyatak(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.22)), (1.05, 1.75, 0.24), (0,0,rot_z))
    add_box(bm, cp+R@Vector((0,0.84,0.48)), (1.08, 0.08, 0.72), (0,0,rot_z)); parca("YatakIsk", bm, mat("AhsapY",(0.74,0.56,0.36),0.76))
    bm = bmesh.new(); add_box(bm, cp+R@Vector((0,-0.15,0.38)), (0.96, 1.25, 0.18), (0,0,rot_z)); parca("Yorgan", bm, mat("GokY",(0.44,0.72,0.86),0.90))
    bm = bmesh.new(); add_box(bm, cp+R@Vector((0,0.58,0.44)), (0.72, 0.34, 0.16), (0,0,rot_z)); parca("Yastik", bm, mat("SariY",(0.96,0.82,0.36),0.92))

def cmasa(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.68)), (1.15, 0.56, 0.05), (0,0,rot_z))
    for sx in (-0.50,0.50): add_box(bm, cp+R@Vector((sx,0,0.34)), (0.06,0.48,0.68), (0,0,rot_z))
    parca("MasaC", bm, mat("BeyazM",(0.96,0.94,0.90),0.70))

def cocuk_a(): # Klasik Kare
    dikdortgen_kabuk(5.0, 5.0, (0.82,0.68,0.50), (0.88,0.92,0.96), (0.95,0.90,0.82), (0.68,0.50,0.34))
    pencere_perde_ekle((0.35, 2.5, 1.62), 1.55, 1.15, 0, (0.94,0.76,0.78))
    cyatak((-1.65, 1.55, 0), 0); cmasa((0.35, 2.12, 0), 0); kapi_ekle((2.5, 1.45), 90)
    fbx_koy("Dekor_KitaplikMini", (2.26, -0.65, 0), -90, 1.1); fbx_koy("Dekor_DuvarBayrak", (-1.55, 2.38, 1.95), 0, 0.95)
    fbx_koy("Dekor_YuvarlakHali", (0.15, -0.25, 0), 0, 1.25); fbx_koy("Dekor_OyuncakSandigi", (-1.65, -1.35, 0), 90, 1.0)
    fbx_koy("Dekor_OyuncakTren", (0.15, -0.25, 0.02), -20, 1.3); fbx_koy("Dekor_Puf", (1.25, -0.95, 0), 0, 1.0)

def cocuk_b(): # Egimli Cati / Mansard Tavanli Oda!
    dikdortgen_kabuk(5.0, 5.0, (0.80,0.66,0.48), (0.92,0.90,0.84), (0.88,0.82,0.72), (0.62,0.44,0.28))
    # Arka duvarda 35 derece egimli mansard cati paneli + ahsap kirisler + cati penceresi!
    bm = bmesh.new(); add_box(bm, (0.0, 2.02, 2.35), (5.05, 1.35, 0.14), (35,0,0)); parca("MansardCati", bm, mat("CatiAhsap",(0.78,0.62,0.44),0.80))
    bm = bmesh.new()
    for sx in (-1.6, 0.0, 1.6): add_box(bm, (sx, 2.00, 2.26), (0.12, 1.38, 0.14), (35,0,0))
    parca("Kirisler", bm, mat("KoyuKiris",(0.54,0.36,0.22),0.75))
    bm = bmesh.new(); add_box(bm, (0.0, 2.00, 2.30), (1.15, 0.78, 0.16), (35,0,0)); parca("CatiPenc", bm, mat("Gok",(0.62,0.84,0.95),0.15))
    cyatak((-1.55, 1.45, 0), 0); cmasa((0.45, 1.95, 0), 0); kapi_ekle((2.5, 1.25), 90)
    fbx_koy("Dekor_YuvarlakHali", (0.10, -0.45, 0), 0, 1.25); fbx_koy("Dekor_OyuncakTren", (0.10, -0.45, 0.02), -25, 1.3)
    fbx_koy("Dekor_OyuncakSandigi", (-1.65, -1.35, 0), 90, 1.0); fbx_koy("Dekor_KitaplikMini", (2.26, -0.75, 0), -90, 1.05)

def cocuk_c(): # Basamakli Oyun Platformlu (+22 cm sahneli) Oda!
    dikdortgen_kabuk(5.0, 5.0, (0.82,0.68,0.50), (0.88,0.94,0.90), (0.94,0.90,0.82), (0.64,0.46,0.30))
    # Arka-sol kosede +22cm yukseltilmis ahsap oyun sahnesi + 2 basamak!
    bm = bmesh.new(); add_box(bm, (-0.95, 1.45, 0.11), (3.05, 2.05, 0.22)); add_box(bm, (-0.95, 0.30, 0.055), (1.40, 0.32, 0.11)); parca("Platform", bm, mat("SahneAhsap",(0.74,0.54,0.34),0.76))
    fbx_koy("Dekor_YuvarlakHali", (-0.95, 1.45, 0.225), 0, 1.05); fbx_koy("Dekor_OyuncakTren", (-0.95, 1.45, 0.24), -15, 1.25)
    fbx_koy("Dekor_Puf", (-1.85, 1.85, 0.22), 0, 0.95); fbx_koy("Dekor_DuvarBayrak", (-0.95, 2.38, 1.95), 0, 1.05)
    cyatak((1.88, -0.65, 0), -90); kapi_ekle((2.5, 1.45), 90)
    fbx_koy("Dekor_OyuncakSandigi", (-1.65, -1.45, 0), 90, 1.0); fbx_koy("Dekor_KitaplikMini", (1.25, 2.26, 0), 0, 1.05)

def cocuk_d(): # Kemerli Uyku Nisli Oda!
    dikdortgen_kabuk(5.0, 5.0, (0.82,0.68,0.50), (0.95,0.90,0.88), (0.90,0.82,0.84), (0.66,0.48,0.32))
    # Arka duvarda yatagi saran sicak kemerli uyku oyugu (sol & sag yan dolap + ust kemer kopru)
    bm = bmesh.new()
    add_box(bm, (-2.02, 2.15, 1.30), (0.88, 0.68, 2.60)) # sol kemer dolap
    add_box(bm, ( 0.42, 2.15, 1.30), (0.88, 0.68, 2.60)) # sag kemer dolap
    add_box(bm, (-0.80, 2.15, 2.28), (1.75, 0.68, 0.62)) # ust kemer kopru
    parca("UykuKemer", bm, mat("KemerKrem",(0.97,0.94,0.88),0.78))
    cyatak((-0.80, 1.62, 0), 0); cmasa((2.15, -0.55, 0), -90); kapi_ekle((2.5, 1.45), 90)
    fbx_koy("Dekor_YuvarlakHali", (0.05, -0.55, 0), 0, 1.25); fbx_koy("Dekor_OyuncakTren", (0.05, -0.55, 0.02), 20, 1.3)
    fbx_koy("Dekor_GeceLambasiYildiz", (2.15, -0.55, 0.71), -90, 1.0); fbx_koy("Dekor_OyuncakSandigi", (-1.75, -1.45, 0), 90, 1.0)

# ==================== 3. KORIDOR / ANTRE (4 OZGUN SEKIL) ====================
def portmanto(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.25)), (1.35, 0.44, 0.44), (0,0,rot_z)); parca("Bank", bm, mat("AhsapK",(0.68,0.48,0.30),0.74))
    bm = bmesh.new(); add_box(bm, cp+R@Vector((0,0.16,1.15)), (1.35, 0.08, 1.45), (0,0,rot_z)); parca("AskiPanel", bm, mat("KremK",(0.95,0.92,0.86),0.78))

def dresuar(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.74)), (1.15, 0.38, 0.14), (0,0,rot_z))
    for sx in (-0.50,0.50): add_box(bm, cp+R@Vector((sx,0,0.34)), (0.05,0.32,0.68), (0,0,rot_z))
    parca("Dresuar", bm, mat("CevizD",(0.58,0.38,0.24),0.72))
    bm = bmesh.new(); add_cyl(bm, cp+R@Vector((0,0.16,1.52)), 0.36, 0.36, 0.04, 20, (90,0,rot_z)); parca("AynaD", bm, mat("CamD",(0.74,0.88,0.95),0.10))

def koridor_a(): # Dar-Uzun Klasik Koridor (6.2 x 3.4 m!)
    dikdortgen_kabuk(6.2, 3.4, (0.76,0.58,0.40), (0.94,0.89,0.82), (0.86,0.78,0.68), (0.58,0.40,0.26))
    kapi_ekle((-1.85, 1.7), 0); kapi_ekle((3.1, 0.0), 90); portmanto((0.45, 1.42, 0), 0)
    bm = bmesh.new(); add_box(bm, (0.0, -0.10, 0.012), (4.6, 1.10, 0.018)); parca("Yolluk", bm, mat("Yolluk",(0.80,0.46,0.38),0.95))
    tablo_galerisi((1.95, 1.58, 1.65), 0); fbx_koy("Dekor_SaksiMonstera", (-2.65, 1.22, 0), 20, 1.0)
    fbx_koy("Dekor_Puf", (-1.65, -0.95, 0), 0, 0.95)

def koridor_b(): # Merdiven Sahanlikli Antre!
    dikdortgen_kabuk(5.2, 5.0, (0.76,0.58,0.40), (0.94,0.89,0.82), (0.86,0.78,0.68), (0.58,0.40,0.26))
    # Arka-sag kosede 6 basamak yukari cikan ahsap merdiven + korkuluk!
    bm = bmesh.new()
    for i in range(6):
        add_box(bm, (1.45, -0.40 + i*0.44, 0.11 + i*0.21), (1.45, 0.46, 0.22 + i*0.42))
    parca("Merdiven", bm, mat("MerdivenAhsap",(0.66,0.46,0.28),0.74))
    bm = bmesh.new(); add_box(bm, (0.74, 0.68, 1.45), (0.08, 2.75, 0.08), (25,0,0)); parca("Korkuluk", bm, mat("KoyuK",(0.46,0.30,0.18),0.70))
    portmanto((-0.95, 2.22, 0), 0); kapi_ekle((2.6, -1.55), 90)
    bm = bmesh.new(); add_box(bm, (-0.55, -0.25, 0.012), (2.4, 1.25, 0.018)); parca("Yolluk", bm, mat("Yolluk",(0.38,0.64,0.60),0.95))
    fbx_koy("Dekor_SaksiMonstera", (-2.12, 2.02, 0), 20, 1.05); fbx_koy("Dekor_Puf", (-1.25, -1.45, 0), 0, 1.0)

def koridor_c(): # Genis Sekizgen Giris Fuayesi!
    z = [(-2.5,-2.5), (2.5,-2.5), (2.5,0.8), (0.9,2.5), (-0.9,2.5), (-2.5,0.8)]
    segs = [((-2.5,0.8),(-0.9,2.5)), ((-0.9,2.5),(0.9,2.5)), ((0.9,2.5),(2.5,0.8)), ((2.5,0.8),(2.5,-2.5))]
    cokgen_kabuk(z, segs, (0.86,0.82,0.74), (0.95,0.91,0.85), (0.88,0.80,0.70), (0.60,0.42,0.28))
    kapi_ekle((0.0, 2.5), 0); dresuar((1.48, 1.48, 0), -45); portmanto((2.20, -0.85, 0), -90)
    fbx_koy("Dekor_YuvarlakHali", (0.0, -0.25, 0), 0, 1.35); fbx_koy("Dekor_SaksiMonstera", (-1.55, 1.45, 0), 30, 1.1)
    fbx_koy("Dekor_Puf", (-1.35, -1.25, 0), 0, 1.0)

def koridor_d(): # Acik Ahsap Kemerli Koridor!
    dikdortgen_kabuk(5.8, 3.8, (0.78,0.60,0.42), (0.95,0.90,0.83), (0.86,0.78,0.68), (0.58,0.40,0.26))
    # Ortada acik tavan kirisi + arka duvar kemer sutunu (%0 kor nokta!)
    bm = bmesh.new()
    add_box(bm, (0.0, 1.72, 1.32), (0.36, 0.36, 2.64)) # arka sutun
    add_box(bm, (0.0, 0.0, 2.48), (0.36, 3.80, 0.32))  # ust acik kiris
    parca("KemerGecit", bm, mat("AhsapKemer",(0.62,0.42,0.26),0.74))
    portmanto((-1.45, 1.62, 0), 0); dresuar((1.45, 1.62, 0), 0); kapi_ekle((2.9, 0.0), 90)
    bm = bmesh.new(); add_box(bm, (0.0, -0.15, 0.012), (4.4, 1.15, 0.018)); parca("Yolluk", bm, mat("Yolluk",(0.84,0.52,0.42),0.95))
    fbx_koy("Dekor_SaksiMonstera", (-2.45, -1.25, 0), 20, 1.0)

# ==================== 4. BANYO (4 OZGUN SEKIL) ====================
def kuvet(pos, rot_z=0):
    bm = bmesh.new(); add_box(bm, Vector(pos)+Vector((0,0,0.32)), (1.65, 0.78, 0.58), (0,0,rot_z)); parca("Kuvet", bm, mat("Porselen",(0.98,0.98,0.97),0.20))
    bm = bmesh.new(); add_box(bm, Vector(pos)+Vector((0,0,0.56)), (1.42, 0.56, 0.14), (0,0,rot_z)); parca("SuIci", bm, mat("Su",(0.54,0.84,0.94),0.12))

def lavabo(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.44)), (0.95, 0.48, 0.84), (0,0,rot_z)); parca("LavDolap", bm, mat("TurkuazD",(0.48,0.78,0.80),0.45))
    bm = bmesh.new(); add_box(bm, cp+R@Vector((0,0.18,1.46)), (0.78, 0.04, 0.72), (0,0,rot_z)); parca("AynaB", bm, mat("CamB",(0.76,0.90,0.96),0.10))

def camasir(pos, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z'); cp = Vector(pos)
    bm = bmesh.new(); add_box(bm, cp+Vector((0,0,0.44)), (0.64, 0.62, 0.86), (0,0,rot_z)); parca("Camasir", bm, mat("BeyazC",(0.97,0.97,0.96),0.30))
    bm = bmesh.new(); add_cyl(bm, cp+R@Vector((0,-0.32,0.42)), 0.21, 0.21, 0.04, 18, (90,0,rot_z)); parca("KapakC", bm, mat("CamC",(0.36,0.56,0.68),0.15))

def banyo_a(): # Klasik Kare Banyo
    dikdortgen_kabuk(5.0, 5.0, (0.86,0.92,0.90), (0.94,0.97,0.96), (0.62,0.84,0.86), (0.48,0.74,0.78))
    kuvet((-1.15, 2.02, 0), 0); lavabo((0.95, 2.18, 0), 0); camasir((2.10, -0.75, 0), -90); kapi_ekle((2.5, 1.35), 90)
    bm = bmesh.new(); add_box(bm, (0.0, 0.25, 0.012), (1.85, 1.15, 0.018)); parca("PaspasB", bm, mat("SariP",(0.96,0.78,0.36),0.95))
    fbx_koy("Dekor_SaksiMonstera", (-2.05, -1.65, 0), 20, 0.95); fbx_koy("Dekor_DuvarRafi", (2.34, -0.75, 1.52), -90, 1.0)

def banyo_b(): # Yukseltilmis Spa Platformlu Banyo!
    dikdortgen_kabuk(5.0, 5.0, (0.84,0.90,0.88), (0.95,0.96,0.94), (0.72,0.86,0.82), (0.58,0.44,0.30))
    # Arka duvarda +20cm ahsap spa platformu + basamak + ustunde kuvet!
    bm = bmesh.new(); add_box(bm, (-0.55, 1.75, 0.10), (3.40, 1.35, 0.20)); add_box(bm, (-0.55, 0.95, 0.05), (1.60, 0.32, 0.10)); parca("SpaPlatform", bm, mat("SpaAhsap",(0.72,0.54,0.36),0.74))
    kuvet((-0.85, 1.88, 0.20), 0); lavabo((2.18, -0.65, 0), -90); kapi_ekle((2.5, 1.35), 90)
    fbx_koy("Dekor_SaksiMonstera", (0.65, 1.85, 0.20), -20, 1.0); fbx_koy("Dekor_Puf", (-1.45, -1.15, 0), 0, 0.95)
    bm = bmesh.new(); add_box(bm, (-0.25, -0.35, 0.012), (1.80, 1.15, 0.018)); parca("PaspasB", bm, mat("SariP",(0.96,0.78,0.36),0.95))

def banyo_c(): # Seffaf Cam Dusakabinli Uzun Banyo (5.6 x 3.8 m)!
    dikdortgen_kabuk(5.6, 3.8, (0.86,0.92,0.92), (0.95,0.98,0.98), (0.58,0.82,0.86), (0.44,0.70,0.76))
    # Arka-sag kosede seffaf cam dusakabin (%0 kor nokta!)
    bm = bmesh.new(); add_box(bm, (2.00, 1.15, 0.04), (1.45, 1.35, 0.08)); parca("DusTekne", bm, mat("Porselen",(0.98,0.98,0.97),0.20))
    bm = bmesh.new()
    add_box(bm, (1.28, 1.15, 1.05), (0.04, 1.35, 2.02)) # cam bolme
    parca("DusCam", bm, mat("DusCam",(0.68,0.88,0.96),0.10))
    lavabo((-0.45, 1.58, 0), 0); camasir((-2.15, 1.52, 0), 0); kapi_ekle((2.8, -0.85), 90)
    bm = bmesh.new(); add_box(bm, (-0.45, -0.45, 0.012), (2.20, 1.05, 0.018)); parca("PaspasB", bm, mat("MercanP",(0.90,0.56,0.48),0.95))
    fbx_koy("Dekor_SaksiMonstera", (-2.35, -1.25, 0), 20, 0.95)

def banyo_d(): # Camasir Nisli Banyo!
    z = [(-2.5,-2.5), (2.5,-2.5), (2.5,-1.2), (3.3,-1.2), (3.3,0.8), (2.5,0.8), (2.5,2.5), (-2.5,2.5)]
    segs = [((-2.5,2.5),(2.5,2.5)), ((2.5,2.5),(2.5,0.8)), ((2.5,0.8),(3.3,0.8)), ((3.3,0.8),(3.3,-1.2)), ((3.3,-1.2),(2.5,-1.2)), ((2.5,-1.2),(2.5,-2.5))]
    cokgen_kabuk(z, segs, (0.86,0.92,0.90), (0.94,0.97,0.96), (0.64,0.84,0.86), (0.48,0.74,0.78))
    kuvet((-1.10, 2.02, 0), 0); lavabo((0.95, 2.18, 0), 0); kapi_ekle((2.5, 1.65), 90)
    # Sag nisin icinde camasir makinesi + ustte 2 ahsap deterjan rafi!
    camasir((2.82, -0.20, 0), -90)
    bm = bmesh.new()
    for sz in (1.28, 1.72): add_box(bm, (2.92, -0.20, sz), (0.55, 1.75, 0.045))
    parca("CamasirRaf", bm, mat("Ahsap",(0.72,0.52,0.34),0.76))
    bm = bmesh.new(); add_box(bm, (-0.15, 0.15, 0.012), (1.85, 1.15, 0.018)); parca("PaspasB", bm, mat("SariP",(0.96,0.78,0.36),0.95))
    fbx_koy("Dekor_SaksiMonstera", (-2.05, -1.65, 0), 20, 0.95)

# ==================== 5. BAHCE (4 OZGUN SEKIL) ====================
def bmasa(pos):
    cp = Vector(pos)
    bm = bmesh.new(); add_cyl(bm, cp+Vector((0,0,0.72)), 0.56, 0.56, 0.05, 18); add_cyl(bm, cp+Vector((0,0,0.36)), 0.08, 0.10, 0.72, 12); parca("BMasa", bm, mat("AhsapB",(0.70,0.50,0.30),0.78))
    bm = bmesh.new()
    for a in (0, 90, 180, 270):
        rad = math.radians(a); px, py = cp.x + 0.82*math.cos(rad), cp.y + 0.82*math.sin(rad)
        add_box(bm, (px, py, 0.40), (0.36, 0.36, 0.05)); add_box(bm, (px+0.15*math.cos(rad), py+0.15*math.sin(rad), 0.64), (0.05, 0.34, 0.44), (0,0,a))
    parca("BSand", bm, mat("TurkuazB",(0.36,0.72,0.76),0.72))

def agac(pos, sc=1.0):
    cp = Vector(pos)
    bm = bmesh.new(); add_cyl(bm, cp+Vector((0,0,0.45*sc)), 0.14*sc, 0.10*sc, 0.90*sc, 10); parca("AG", bm, mat("Govde",(0.52,0.34,0.22),0.88))
    bm = bmesh.new()
    for dx,dy,dz,r in [(0,0,1.15,0.55),(-0.32,0.1,0.95,0.38),(0.32,-0.1,0.98,0.38),(0,0,1.48,0.36)]:
        res = bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=7, radius=r*sc)
        for v in res['verts']: v.co += cp + Vector((dx*sc, dy*sc, dz*sc))
    parca("AT", bm, mat("Yaprak",(0.36,0.66,0.34),0.90), yumusak=True)

def bahce_a(): # Klasik Citli Cim Bahce
    dikdortgen_kabuk(5.0, 5.0, (0.58,0.76,0.42), (0.76,0.58,0.38), (0.76,0.58,0.38), (0.64,0.46,0.28), acik=True)
    bm = bmesh.new(); add_box(bm, (-0.55, 1.35, 0.04), (3.0, 1.85, 0.08)); parca("Deck", bm, mat("Deck",(0.74,0.56,0.36),0.82))
    bmasa((-0.55, 1.35, 0.08)); agac((-2.0, 2.0, 0), 1.0); agac((1.95, 1.95, 0), 0.9)
    fbx_koy("Dekor_SaksiMonstera", (1.85, -0.65, 0), 20, 1.1); fbx_koy("Dekor_Puf", (-1.45, -1.25, 0), 0, 1.05)

def bahce_b(): # Ahsap Pergolali / Cardakli Bahce!
    dikdortgen_kabuk(5.2, 5.0, (0.56,0.74,0.40), (0.76,0.58,0.38), (0.76,0.58,0.38), (0.64,0.46,0.28), acik=True)
    # 4 direkli acik ahsap pergola cardak + ust golgelik kirisleri!
    bm = bmesh.new()
    add_box(bm, (-0.35, 1.05, 0.05), (3.1, 2.4, 0.10))
    for sx in (-1.8, 1.1):
        for sy in (-0.05, 2.15): add_box(bm, (sx, sy, 1.25), (0.12, 0.12, 2.40))
    for k in range(6): add_box(bm, (-0.35, 0.0 + k*0.42, 2.46), (3.25, 0.09, 0.12))
    parca("Pergola", bm, mat("Pergola",(0.62,0.42,0.24),0.80))
    bmasa((-0.35, 1.05, 0.10)); agac((2.05, 1.95, 0), 0.95); fbx_koy("Dekor_Puf", (-1.45, -1.35, 0), 0, 1.05)

def bahce_c(): # Tas Terasli & Mini Havuzlu Bahce!
    dikdortgen_kabuk(5.2, 5.0, (0.58,0.76,0.42), (0.84,0.78,0.70), (0.84,0.78,0.70), (0.70,0.64,0.56), acik=True)
    bm = bmesh.new(); add_box(bm, (-0.95, 1.25, 0.08), (2.9, 2.2, 0.16)); parca("TasTeras", bm, mat("Tas",(0.86,0.82,0.74),0.88))
    bmasa((-0.95, 1.25, 0.16))
    # Yuvarlak mavi bahce havuzu + kenar borduru
    bm = bmesh.new(); add_cyl(bm, (1.15, -0.55, 0.08), 1.05, 1.05, 0.16, 24); parca("HavuzKenar", bm, mat("Tas",(0.90,0.88,0.82),0.85))
    bm = bmesh.new(); add_cyl(bm, (1.15, -0.55, 0.11), 0.90, 0.90, 0.14, 24); parca("HavuzSu", bm, mat("SuB",(0.32,0.76,0.92),0.15))
    agac((1.95, 1.95, 0), 0.95); fbx_koy("Dekor_Puf", (-1.55, -1.35, 0), 0, 1.05)

def bahce_d(): # Tas Patikali & Sebze Tarhli Hobi Bahcesi!
    dikdortgen_kabuk(5.2, 5.0, (0.58,0.76,0.42), (0.76,0.58,0.38), (0.76,0.58,0.38), (0.64,0.46,0.28), acik=True)
    # Kivrimli tas patika
    bm = bmesh.new()
    for i, (px, py) in enumerate([(-1.4,-1.8),(-0.8,-1.1),(-0.2,-0.4),(0.4,0.3),(1.0,1.0),(1.5,1.7)]):
        add_cyl(bm, (px, py, 0.02), 0.34, 0.32, 0.04, 12)
    parca("Patika", bm, mat("Tas",(0.84,0.80,0.72),0.90))
    # 2 adet yukseltilmis ahsap sebze tarhi + yesil fideler!
    bm_k, bm_t, bm_y = bmesh.new(), bmesh.new(), bmesh.new()
    for cx, cy in [(-1.35, 1.35), (1.35, -0.95)]:
        add_box(bm_k, (cx, cy, 0.22), (1.75, 0.95, 0.42))
        add_box(bm_t, (cx, cy, 0.40), (1.58, 0.78, 0.10))
        for dx in (-0.52, 0.0, 0.52):
            for dy in (-0.18, 0.18):
                res = bmesh.ops.create_uvsphere(bm_y, u_segments=8, v_segments=6, radius=0.16)
                for v in res['verts']: v.co += Vector((cx+dx, cy+dy, 0.52))
    parca("TarhKasa", bm_k, mat("AhsapT",(0.64,0.44,0.26),0.82))
    parca("TarhToprak", bm_t, mat("ToprakT",(0.36,0.26,0.18),0.95))
    parca("Fideler", bm_y, mat("FideYesil",(0.32,0.68,0.34),0.88), yumusak=True)
    agac((1.95, 2.05, 0), 0.95); fbx_koy("Dekor_SaksiMonstera", (-2.10, -0.35, 0), 20, 1.05)

HEPSI = [
    ("mutfak_A", mutfak_a), ("mutfak_B", mutfak_b), ("mutfak_C", mutfak_c), ("mutfak_D", mutfak_d),
    ("cocuk_odasi_A", cocuk_a), ("cocuk_odasi_B", cocuk_b), ("cocuk_odasi_C", cocuk_c), ("cocuk_odasi_D", cocuk_d),
    ("koridor_A", koridor_a), ("koridor_B", koridor_b), ("koridor_C", koridor_c), ("koridor_D", koridor_d),
    ("banyo_A", banyo_a), ("banyo_B", banyo_b), ("banyo_C", banyo_c), ("banyo_D", banyo_d),
    ("bahce_A", bahce_a), ("bahce_B", bahce_b), ("bahce_C", bahce_c), ("bahce_D", bahce_d),
]
for ad, fn in HEPSI:
    temizle(); fn(); render_ikili(os.path.join(PREV_DIR, f"{ad}.png"))
print("20 ODAYA OZGU MIMARI SEKIL TAMAM!")
