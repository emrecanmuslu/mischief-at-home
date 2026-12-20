# Dunya 1 & Meta Ev — Salon A / B / C / D "Secenek A: 5x5m Tam Yasam Alani + Lambri + Simetri"
# - 5x5m oda siniri korunur (mevcut 40 bolum bozulmaz)
# - Alt yari ahsap lambri + kornisli perde + 3'lu tablo galerisi
# - Tam oturma grubu: 3'lu kanepe + 90 derece donuk tekli berjer + buyuk hali + sehpa + TV unitesi/konsol
# - On-sol alcak cocuk oyun kosesi (yuvarlak hali + oyuncak sandigi + tren + puf; < 42 cm -> KAM 1'i kesmez!)
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
PREV_DIR = os.path.join(DIR, "onizleme")
DEKOR_DIR = os.path.abspath(os.path.join(DIR, "..", "meta_ev_dekor"))
os.makedirs(PREV_DIR, exist_ok=True)

def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)
    for l in list(bpy.data.lights): bpy.data.lights.remove(l)
    for c in list(bpy.data.cameras): bpy.data.cameras.remove(c)

def mat(name, srgb, rough=0.78, metal=0.0):
    def s2l(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = (s2l(srgb[0]), s2l(srgb[1]), s2l(srgb[2]), 1.0)
        b.inputs["Roughness"].default_value = rough
        b.inputs["Metallic"].default_value = metal
    return m

def parca(ad, bm, m, yumusak=False):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = yumusak
    ob = bpy.data.objects.new(ad, me)
    bpy.context.scene.collection.objects.link(ob)
    if m: ob.data.materials.append(m)
    return ob

def add_box(bm, c, s, rot=(0,0,0)):
    R = Matrix.Rotation(math.radians(rot[2]),3,'Z') @ Matrix.Rotation(math.radians(rot[1]),3,'Y') @ Matrix.Rotation(math.radians(rot[0]),3,'X')
    res = bmesh.ops.create_cube(bm, size=1.0)
    for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x*s[0], v.co.y*s[1], v.co.z*s[2]))

def add_poly_zemin(bm, pts_2d, z0=-0.10, z1=0.0):
    b = [bm.verts.new(Vector((x, y, z0))) for x, y in pts_2d]
    t = [bm.verts.new(Vector((x, y, z1))) for x, y in pts_2d]
    n = len(pts_2d)
    bm.faces.new(t); bm.faces.new(list(reversed(b)))
    for i in range(n):
        inext = (i + 1) % n
        bm.faces.new((b[i], b[inext], t[inext], t[i]))

def add_duvar_seg(bm_duvar, bm_lambri, bm_sup, p1, p2, h=2.65, kal=0.14):
    v1, v2 = Vector((p1[0], p1[1], 0)), Vector((p2[0], p2[1], 0))
    d = v2 - v1; L = d.length
    if L < 1e-4: return
    ang = math.degrees(math.atan2(d.y, d.x))
    mid = (v1 + v2) * 0.5
    add_box(bm_duvar, mid + Vector((0, 0, h * 0.5)), (L + kal, kal, h), (0, 0, ang))
    # Alt yari ahsap lambri (0..1.02m) + ust cita + supurgelik
    add_box(bm_lambri, mid + Vector((0, 0, 0.51)), (L + kal + 0.01, kal + 0.022, 1.02), (0, 0, ang))
    add_box(bm_sup,    mid + Vector((0, 0, 1.03)), (L + kal + 0.02, kal + 0.042, 0.045), (0, 0, ang))
    add_box(bm_sup,    mid + Vector((0, 0, 0.065)), (L + kal + 0.02, kal + 0.040, 0.13), (0, 0, ang))

def fbx_koy(fbx_ad, pos, rot_z=0.0, scale=1.0):
    yol = os.path.join(DEKOR_DIR, fbx_ad + ".fbx")
    if not os.path.exists(yol): return
    onceki = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=yol)
    yeniler = [o for o in bpy.data.objects if o not in onceki and o.type == 'MESH']
    p = bpy.data.objects.new(fbx_ad + "_Root", None)
    bpy.context.scene.collection.objects.link(p)
    p.location = Vector(pos)
    p.rotation_euler = (0, 0, math.radians(rot_z))
    p.scale = (scale, scale, scale)
    for o in yeniler: o.parent = p

def pencere_perde_ekle(c, gen=1.60, yuk=1.18, rot_z=0, perde_renk=(0.94,0.82,0.74)):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
    cp = Vector(c)
    bm = bmesh.new()
    add_box(bm, cp, (gen + 0.14, 0.16, yuk + 0.14), (0,0,rot_z))
    add_box(bm, cp + R @ Vector((0, -0.05, -yuk*0.5 - 0.04)), (gen + 0.24, 0.22, 0.06), (0,0,rot_z))
    add_box(bm, cp + R @ Vector((0, -0.02, 0)), (0.05, 0.18, yuk), (0,0,rot_z))
    add_box(bm, cp + R @ Vector((0, -0.02, 0)), (gen, 0.18, 0.05), (0,0,rot_z))
    parca("PencereCerceve", bm, mat("Beyaz",(0.97,0.95,0.91),0.60))
    bm = bmesh.new(); add_box(bm, cp, (gen, 0.15, yuk), (0,0,rot_z)); parca("PencereCam", bm, mat("Gok",(0.62,0.84,0.95),0.12))
    bm = bmesh.new(); add_box(bm, cp + R @ Vector((0, -0.11, yuk*0.5 + 0.18)), (gen + 0.72, 0.05, 0.05), (0,0,rot_z)); parca("Kornis", bm, mat("KoyuAhsap",(0.48,0.32,0.20),0.70))
    bm = bmesh.new()
    for sx in (-1, 1):
        add_box(bm, cp + R @ Vector((sx*(gen*0.5 + 0.18), -0.11, -0.15)), (0.30, 0.09, yuk + 0.72), (0,0,rot_z))
    parca("Perde", bm, mat("Perde", perde_renk, 0.92))

def kapi_ekle(c, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
    cp = Vector((c[0], c[1], 0))
    bm = bmesh.new(); add_box(bm, cp + Vector((0,0,1.06)), (0.96, 0.17, 2.12), (0,0,rot_z)); parca("Kapi", bm, mat("Kapi",(0.54,0.34,0.20),0.72))
    bm = bmesh.new(); add_box(bm, cp + R @ Vector((0.32, -0.11, 1.02)), (0.12, 0.05, 0.04), (0,0,rot_z)); parca("KapiKolu", bm, mat("Altin",(0.88,0.70,0.26),0.30,0.8))

def tablo_galerisi(c, rot_z=0, renkler=((0.88,0.58,0.50),(0.48,0.74,0.76),(0.92,0.78,0.44))):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
    cp = Vector(c)
    for i, dx in enumerate((-0.46, 0.0, 0.46)):
        h = 0.48 if i == 1 else 0.38
        w = 0.38 if i == 1 else 0.32
        p = cp + R @ Vector((dx, 0, 0))
        bm = bmesh.new(); add_box(bm, p, (w + 0.07, 0.045, h + 0.07), (0,0,rot_z)); parca("TabloCerc", bm, mat("Cerceve",(0.58,0.40,0.26),0.72))
        bm = bmesh.new(); add_box(bm, p + R @ Vector((0,-0.018,0)), (w, 0.025, h), (0,0,rot_z)); parca("TabloIc", bm, mat(f"TI{i}", renkler[i], 0.85))

def tv_konsol_ekle(c, rot_z=0):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
    cp = Vector(c)
    bm = bmesh.new()
    add_box(bm, cp + Vector((0,0,0.28)), (1.35, 0.44, 0.40), (0,0,rot_z))
    for sx in (-0.58, 0.58):
        for sy in (-0.16, 0.16): add_box(bm, cp + R @ Vector((sx,sy,0.04)), (0.05,0.05,0.08), (0,0,rot_z))
    parca("Konsol", bm, mat("Mese",(0.68,0.48,0.30),0.74))
    bm = bmesh.new()
    add_box(bm, cp + R @ Vector((0, 0.02, 0.84)), (0.98, 0.06, 0.58), (0,0,rot_z))
    add_box(bm, cp + R @ Vector((0, 0.02, 0.52)), (0.14, 0.14, 0.10), (0,0,rot_z))
    parca("TV", bm, mat("KoyuTV",(0.20,0.22,0.26),0.35))
    bm = bmesh.new(); add_box(bm, cp + R @ Vector((0, -0.015, 0.84)), (0.90, 0.02, 0.50), (0,0,rot_z)); parca("TVEkran", bm, mat("Ekran",(0.36,0.52,0.62),0.15))

def berjer_ekle(pos, rot_z=0, renk=(0.38,0.66,0.62)):
    R = Matrix.Rotation(math.radians(rot_z), 3, 'Z')
    cp = Vector(pos)
    bm = bmesh.new()
    add_box(bm, cp + R @ Vector((0,0,0.24)), (0.82, 0.78, 0.36), (0,0,rot_z))
    add_box(bm, cp + R @ Vector((0,0.28,0.58)), (0.82, 0.22, 0.54), (0,0,rot_z))
    for sx in (-0.34, 0.34): add_box(bm, cp + R @ Vector((sx,0,0.42)), (0.16, 0.78, 0.36), (0,0,rot_z))
    parca("Berjer", bm, mat("Berjer", renk, 0.90))
    bm = bmesh.new(); add_box(bm, cp + R @ Vector((0,0.12,0.50)), (0.34, 0.14, 0.30), (10,0,rot_z)); parca("BerjerYastik", bm, mat("Kirlent",(0.96,0.92,0.84),0.92))

def tam_oturma_grubu(kanepe_pos, sehpa_pos, berjer_pos, kanepe_rot=0, berjer_rot=90, kanepe_renk=(0.90,0.72,0.30), berjer_renk=(0.38,0.66,0.62), hali_renk=(0.36,0.64,0.60)):
    R = Matrix.Rotation(math.radians(kanepe_rot), 3, 'Z')
    cp = Vector(kanepe_pos); sp = Vector(sehpa_pos)
    # Genis 3'lu kanepe (2.00 m)
    bm = bmesh.new()
    add_box(bm, cp + R @ Vector((0, 0, 0.24)), (2.00, 0.82, 0.36), (0,0,kanepe_rot))
    add_box(bm, cp + R @ Vector((0, 0.31, 0.56)), (2.00, 0.22, 0.52), (0,0,kanepe_rot))
    for sx in (-0.92, 0.92): add_box(bm, cp + R @ Vector((sx, 0, 0.42)), (0.18, 0.82, 0.38), (0,0,kanepe_rot))
    parca("Kanepe", bm, mat("Kanepe", kanepe_renk, 0.90))
    bm = bmesh.new()
    for sx in (-0.62, 0.0, 0.62): add_box(bm, cp + R @ Vector((sx, 0.13, 0.50)), (0.36, 0.14, 0.32), (10,0,kanepe_rot + sx*18))
    parca("Kirlent", bm, mat("Kirlent",(0.96,0.92,0.84),0.92))
    # Tekli berjer
    berjer_ekle(berjer_pos, berjer_rot, berjer_renk)
    # BUYUK cift katmanli hali (2.85 x 2.25 m!)
    bm = bmesh.new(); add_box(bm, (sp.x, sp.y, 0.010), (2.85, 2.20, 0.018), (0,0,kanepe_rot)); parca("Hali", bm, mat("Hali", hali_renk, 0.96))
    bm = bmesh.new(); add_box(bm, (sp.x, sp.y, 0.012), (2.46, 1.82, 0.018), (0,0,kanepe_rot)); parca("HaliIc", bm, mat("HaliIc",(0.95,0.91,0.82),0.96))
    # Sehpa + CANLI MAVI BULMACA VAZOSU + kucuk dergi
    bm = bmesh.new()
    add_box(bm, sp + Vector((0,0,0.40)), (1.02, 0.62, 0.05), (0,0,kanepe_rot))
    for sx in (-0.43,0.43):
        for sy in (-0.24,0.24): add_box(bm, sp + R @ Vector((sx,sy,0.20)), (0.06,0.06,0.40), (0,0,kanepe_rot))
    parca("Sehpa", bm, mat("Ahsap",(0.64,0.42,0.24),0.74))
    bm = bmesh.new(); add_box(bm, sp + R @ Vector((-0.26, 0.04, 0.435)), (0.28, 0.22, 0.02), (0,0,kanepe_rot+12)); parca("Dergi", bm, mat("Dergi",(0.92,0.56,0.46),0.75))
    bm = bmesh.new()
    res = bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=0.095, radius2=0.115, depth=0.30)
    for v in res['verts']: v.co += sp + Vector((0.08,0,0.57))
    parca("Vazo", bm, mat("VazoMavi",(0.14,0.56,0.92),0.20))

def cocuk_oyun_kosesi(pos):
    # On-sol alcak oyun kosesi (< 42 cm yukseklik -> KAM 1'i hic kapatmaz!)
    cp = Vector(pos)
    fbx_koy("Dekor_YuvarlakHali",  cp, 0, 0.92)
    fbx_koy("Dekor_OyuncakSandigi",cp + Vector((-0.38, -0.35, 0)), 45, 0.88)
    fbx_koy("Dekor_OyuncakTren",   cp + Vector(( 0.20,  0.10, 0.015)), -25, 1.15)
    fbx_koy("Dekor_Puf",           cp + Vector(( 0.68, -0.22, 0)), 0, 0.92)

# ===== TIP A: Klasik Kare (5x5m · Tam Yasam Alani + Lambri) =====
def salon_a():
    z_pts = [(-2.5,-2.5), (2.5,-2.5), (2.5,2.5), (-2.5,2.5)]
    bm = bmesh.new(); add_poly_zemin(bm, z_pts); parca("Zemin", bm, mat("ParkeA",(0.80,0.62,0.42),0.78))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    add_duvar_seg(bm_d, bm_l, bm_s, (-2.5, 2.5), (2.5, 2.5))
    add_duvar_seg(bm_d, bm_l, bm_s, ( 2.5,-2.5), (2.5, 2.5))
    parca("Duvar", bm_d, mat("DuvarA",(0.94,0.89,0.80),0.88))
    parca("Lambri", bm_l, mat("LambriA",(0.88,0.80,0.68),0.82))
    parca("Supurgelik", bm_s, mat("SupA",(0.62,0.44,0.28),0.76))
    pencere_perde_ekle((-0.55, 2.5, 1.62), 1.65, 1.12, 0)
    tam_oturma_grubu((-0.55, 1.96, 0), (-0.55, 0.55, 0), (-1.92, 0.55, 0), 0, -90)
    kapi_ekle((2.5, 1.45), 90)
    tv_konsol_ekle((2.16, -0.75, 0), -90)
    tablo_galerisi((2.40, -0.75, 1.72), -90)
    cocuk_oyun_kosesi((-1.15, -1.45, 0))
    fbx_koy("Dekor_SaksiMonstera", (-2.08, 2.02, 0), 20, 1.1)
    fbx_koy("Dekor_Lambader",      ( 1.96, 2.04, 0), 0, 1.0)
    fbx_koy("Dekor_DuvarRafi",     ( 1.05, 2.34, 1.56), 0, 1.05)
    fbx_koy("Dekor_SaksiKaktus",   ( 2.16,-1.28, 0.48), 0, 0.9)

# ===== TIP B: L-Tipi Koseli (Arka-sag basamakli · %0 Kor Nokta + Tam Yasam Alani) =====
def salon_b():
    z_pts = [(-2.5,-2.5), (2.6,-2.5), (2.6,0.5), (0.5,0.5), (0.5,2.6), (-2.5,2.6)]
    bm = bmesh.new(); add_poly_zemin(bm, z_pts); parca("Zemin", bm, mat("ParkeB",(0.78,0.64,0.46),0.78))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    for p1, p2 in [((-2.5,2.6),(0.5,2.6)), ((0.5,2.6),(0.5,0.5)), ((0.5,0.5),(2.6,0.5)), ((2.6,0.5),(2.6,-2.5))]:
        add_duvar_seg(bm_d, bm_l, bm_s, p1, p2)
    parca("Duvar", bm_d, mat("DuvarB",(0.88,0.91,0.85),0.88))
    parca("Lambri", bm_l, mat("LambriB",(0.82,0.86,0.78),0.82))
    parca("Supurgelik", bm_s, mat("SupB",(0.58,0.42,0.28),0.76))
    pencere_perde_ekle((-0.95, 2.6, 1.62), 1.55, 1.12, 0, (0.86,0.90,0.88))
    tam_oturma_grubu((-0.95, 2.06, 0), (-0.95, 0.65, 0), (-2.05, 0.65, 0), 0, -90, (0.86,0.56,0.48), (0.90,0.74,0.34), (0.42,0.64,0.58))
    kapi_ekle((2.6, -1.55), 90)
    tv_konsol_ekle((1.55, 0.16, 0), 0)
    tablo_galerisi((0.39, 1.48, 1.66), -90)
    cocuk_oyun_kosesi((-0.65, -1.45, 0))
    fbx_koy("Dekor_SaksiMonstera", (-2.12, 2.12, 0), 30, 1.05)
    fbx_koy("Dekor_Lambader",      ( 0.12, 2.18, 0), 0, 1.0)
    fbx_koy("Dekor_DuvarRafi",     ( 1.55, 0.34, 1.62), 0, 1.05)
    fbx_koy("Dekor_DuvarSaati",    ( 2.48,-0.35, 1.65), -90, 1.05)

# ===== TIP C: Cumbali Genis Salon (45 derece trapez cumba · %0 Kor Nokta + Tam Yasam Alani) =====
def salon_c():
    z_pts = [(-2.5,-2.5), (2.5,-2.5), (2.5,2.1), (1.7,2.1), (1.1,3.1), (-1.1,3.1), (-1.7,2.1), (-2.5,2.1)]
    bm = bmesh.new(); add_poly_zemin(bm, z_pts); parca("Zemin", bm, mat("ParkeC",(0.82,0.66,0.44),0.78))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    for p1, p2 in [((-2.5,2.1),(-1.7,2.1)), ((-1.7,2.1),(-1.1,3.1)), ((-1.1,3.1),(1.1,3.1)), ((1.1,3.1),(1.7,2.1)), ((1.7,2.1),(2.5,2.1)), ((2.5,2.1),(2.5,-2.5))]:
        add_duvar_seg(bm_d, bm_l, bm_s, p1, p2)
    parca("Duvar", bm_d, mat("DuvarC",(0.95,0.88,0.82),0.88))
    parca("Lambri", bm_l, mat("LambriC",(0.90,0.81,0.72),0.82))
    parca("Supurgelik", bm_s, mat("SupC",(0.62,0.44,0.28),0.76))
    pencere_perde_ekle((0.0, 3.1, 1.60), 1.82, 1.15, 0, (0.96,0.92,0.84))
    pencere_perde_ekle((1.40, 2.60, 1.60), 0.72, 1.10, -59, (0.96,0.92,0.84))
    bm = bmesh.new(); add_box(bm, (0.0, 2.74, 0.25), (2.06, 0.56, 0.44)); parca("Sedir", bm, mat("Sedir",(0.84,0.52,0.44),0.90))
    kapi_ekle((2.5, 1.15), 90)
    tam_oturma_grubu((1.94, -0.75, 0), (0.38, -0.75, 0), (0.38, 0.75, 0), -90, 0, (0.44,0.66,0.72), (0.92,0.74,0.32), (0.86,0.56,0.46))
    tablo_galerisi((2.39, -0.75, 1.72), -90)
    cocuk_oyun_kosesi((-1.42, -1.25, 0))
    fbx_koy("Dekor_SaksiMonstera", (-2.05, 1.60, 0), 25, 1.1)
    fbx_koy("Dekor_Lambader",      ( 1.98,-2.02, 0), 0, 1.0)
    fbx_koy("Dekor_DuvarSaati",    (-2.05, 1.96, 1.62), 0, 1.05)
    fbx_koy("Dekor_KitaplikMini",  (-2.02, 0.65, 0), 90, 1.0)

# ===== TIP D: 45 Derece Kose Kesik Panoramik Salon (%0 Kor Nokta + Tam Yasam Alani) =====
def salon_d():
    z_pts = [(-2.5,-2.5), (2.6,-2.5), (2.6,0.8), (0.8,2.6), (-2.5,2.6)]
    bm = bmesh.new(); add_poly_zemin(bm, z_pts); parca("Zemin", bm, mat("ParkeD",(0.76,0.58,0.40),0.78))
    bm_d, bm_l, bm_s = bmesh.new(), bmesh.new(), bmesh.new()
    for p1, p2 in [((-2.5,2.6),(0.8,2.6)), ((0.8,2.6),(2.6,0.8)), ((2.6,0.8),(2.6,-2.5))]:
        add_duvar_seg(bm_d, bm_l, bm_s, p1, p2)
    parca("Duvar", bm_d, mat("DuvarD",(0.86,0.90,0.95),0.88))
    parca("Lambri", bm_l, mat("LambriD",(0.78,0.84,0.90),0.82))
    parca("Supurgelik", bm_s, mat("SupD",(0.54,0.38,0.24),0.76))
    pencere_perde_ekle((1.70, 1.70, 1.60), 1.85, 1.16, -45, (0.94,0.92,0.88))
    kapi_ekle((2.6, -1.55), 90)
    tam_oturma_grubu((-0.85, 2.04, 0), (-0.85, 0.62, 0), (0.85, 0.85, 0), 0, 45, (0.92,0.74,0.28), (0.86,0.52,0.46), (0.36,0.62,0.74))
    tablo_galerisi((-0.85, 2.48, 1.68), 0)
    tv_konsol_ekle((2.24, -0.10, 0), -90)
    cocuk_oyun_kosesi((-1.10, -1.40, 0))
    fbx_koy("Dekor_SaksiMonstera", ( 0.45, 2.12, 0), -20, 1.1)
    fbx_koy("Dekor_Lambader",      (-2.12, 2.12, 0), 0, 1.0)
    fbx_koy("Dekor_DuvarRafi",     ( 2.44,-0.10, 1.62), -90, 1.05)

def render_ikili(out_png):
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 580; scene.render.resolution_y = 480
    scene.render.image_settings.file_format = 'PNG'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'): scene.eevee.taa_render_samples = 16
    if not scene.world: scene.world = bpy.data.worlds.new("W")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg: bg.inputs[0].default_value = (0.88, 0.84, 0.78, 1.0); bg.inputs[1].default_value = 0.85

    for lpos, en in [((-2.5,-2.5,4.2),950), ((1.5,-1.5,3.8),480), ((0,2.5,3.2),320)]:
        ld = bpy.data.lights.new("L", 'AREA'); ld.energy = en; ld.size = 3.0
        lo = bpy.data.objects.new("L", ld); scene.collection.objects.link(lo)
        lo.location = Vector(lpos)
        lo.rotation_euler = (Vector((0.2,0.3,0.6)) - lo.location).to_track_quat('-Z','Y').to_euler()

    cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 28
    cam = bpy.data.objects.new("Cam", cam_d); scene.collection.objects.link(cam); scene.camera = cam

    cam.location = Vector((-3.55, -3.55, 3.35))
    cam.rotation_euler = (Vector((0.40, 0.50, 0.70)) - cam.location).to_track_quat('-Z','Y').to_euler()
    t1 = out_png + ".k1.png"; scene.render.filepath = t1; bpy.ops.render.render(write_still=True)

    cam_d.type = 'ORTHO'; cam_d.ortho_scale = 7.4
    cam.location = Vector((0.0, 0.25, 7.0))
    cam.rotation_euler = (0, 0, 0)
    t2 = out_png + ".top.png"; scene.render.filepath = t2; bpy.ops.render.render(write_still=True)

    im1, im2 = bpy.data.images.load(t1), bpy.data.images.load(t2)
    w, h = im1.size[0], im1.size[1]
    out_img = bpy.data.images.new("Pair", width=w*2, height=h, alpha=True)
    buf = [0.0] * (w*2*h*4)
    p1, p2 = list(im1.pixels), list(im2.pixels)
    for row in range(h):
        s0 = row*w*4
        d1 = (row*(w*2))*4; d2 = (row*(w*2) + w)*4
        buf[d1:d1+w*4] = p1[s0:s0+w*4]
        buf[d2:d2+w*4] = p2[s0:s0+w*4]
    out_img.pixels.foreach_set(buf); out_img.filepath_raw = out_png; out_img.file_format = 'PNG'; out_img.save()
    for t in (t1, t2):
        try: os.remove(t)
        except: pass
    for im in (im1, im2, out_img): bpy.data.images.remove(im)

for tag, fn in [("salon_A_kare", salon_a), ("salon_B_Ltipi", salon_b), ("salon_C_cumbali", salon_c), ("salon_D_kesik", salon_d)]:
    temizle(); fn(); render_ikili(os.path.join(PREV_DIR, f"{tag}.png"))
print("SALON A/B/C/D SECENEK A TAM YASAM ALANI TAMAM!")
