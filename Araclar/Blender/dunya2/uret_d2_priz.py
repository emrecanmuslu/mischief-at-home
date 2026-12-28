# Prizler v2 (2026-12-28, kullanici: "priz prize benzemiyor"): gercek Avrupa/Turk tipi (Schuko) priz gorunumu.
#  D2_UcluPriz: yerde duran grup priz — krem govde, 4 yuvarlak cukur yuva (ikiser yuvarlak delik + ust/alt metal topraklama
#    klipsi), solda isikli kirmizi anahtar; uc yuvada renkli Schuko fis (Fis1..3), kablolari arkaya kivrilir (PrizKablolari
#    fis ucunu ve tegetini bu kivrimdan olcer: uc arkaya bakar, onceki halka yukarida). Parcalar: Govde, Yuva, Delik,
#    Topraklama, Anahtar, Fis1, Fis2, Fis3.
#  DuvarPrizi: duvara gomulu priz — yuvarlak koseli beyaz cerceve, ortada kabarik yuz ve yuvarlak cukur, iki delik
#    (19 mm arali; priz kapaginin pimleriyle ayni), ust/alt topraklama klipsleri. On yuz -Y, duvar y=+0.007.
#    Parcalar: Cerceve, Yuz, Delik, Topraklama.
# 1 birim = 1 m; FBX ayarlari uret_d2_parti1 (disa_aktar). Calistirma: blender -b -P uret_d2_priz.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
D3 = os.path.join(os.path.dirname(DIR), "dunya3")
for p in (DIR, D3):
    if p not in sys.path: sys.path.insert(0, p)
from uret_d2_parti1 import PREV_DIR, temizle, mat, parca, add_box, add_cyl, add_tube, disa_aktar, uclari_kapat
from uret_d3_gece2 import add_lathe, render_tek, olcu
from uret_d2_zimpara import add_rslab

TAU = 2 * math.pi
os.makedirs(PREV_DIR, exist_ok=True)


def kes(ob, kesiciler):
    """ob'dan kesici kapali orgulerini cikarir (Boolean EXACT), kesicileri siler."""
    for i, k in enumerate(kesiciler):
        m = ob.modifiers.new(f"K{i}", 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.solver = 'EXACT'; m.object = k
    bpy.context.view_layer.objects.active = ob
    for m in list(ob.modifiers):
        with bpy.context.temp_override(object=ob, active_object=ob):
            bpy.ops.object.modifier_apply(modifier=m.name)
    for k in kesiciler: bpy.data.objects.remove(k, do_unlink=True)


def kesici(ad, ekle):
    bm = bmesh.new(); ekle(bm)
    return parca(ad, bm, None, yumusak=False)


def yumusat(ob, aci=40):
    """Duz yuzler keskin, egriler yumusak kalsin (kesik kenarlar golgede bozulmasin)."""
    me = ob.data
    for p in me.polygons: p.use_smooth = True
    m = ob.modifiers.new('K', 'EDGE_SPLIT'); m.split_angle = math.radians(aci); m.use_edge_sharp = False
    bpy.context.view_layer.objects.active = ob
    with bpy.context.temp_override(object=ob, active_object=ob):
        bpy.ops.object.modifier_apply(modifier=m.name)


# ---------------- ortak: Schuko yuva ----------------
YUVA_R, YUVA_D = 0.0195, 0.015     # cukur yaricapi ve derinligi
DELIK_R, DELIK_A = 0.0024, 0.0095  # delik yaricapi, merkezden uzaklik (19 mm arali)


def yuva_kesicileri(c, eksen, yan, d=YUVA_D):
    """c: cukur agzinin merkezi; eksen: agizdan iceri birim yon; yan: deliklerin dizildigi yon. Kesici orguler doner."""
    c = Vector(c); e = Vector(eksen).normalized(); y = Vector(yan).normalized()
    R = Matrix((y, y.cross(e) * -1, e)).transposed()   # yerel x=yan, z=eksen
    def silindir(bm, merkez, r, boy, segs):
        res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r, radius2=r, depth=boy)
        for v in res['verts']: v.co = merkez + R @ v.co
    ks = [kesici("kes_cukur", lambda bm: silindir(bm, c + e * (d * 0.5 - 0.001), YUVA_R, d + 0.002, 24))]
    for s in (-1, 1):
        ks.append(kesici("kes_delik", lambda bm, s=s: silindir(bm, c + e * (d + 0.0025) + y * (s * DELIK_A), DELIK_R, 0.006, 10)))
    return ks


def yuva_ekleri(bm_delik, bm_top, c, eksen, yan, d=YUVA_D):
    """Deliklerin dibinde koyu dolgu (delik karanlik gorunsun) ve cukur duvarinda karsilikli iki metal topraklama klipsi."""
    c = Vector(c); e = Vector(eksen).normalized(); y = Vector(yan).normalized(); u = y.cross(e) * -1
    R = Matrix((y, u, e)).transposed()
    for s in (-1, 1):
        m = c + e * (d + 0.0035) + y * (s * DELIK_A)
        res = bmesh.ops.create_cone(bm_delik, cap_ends=True, cap_tris=False, segments=10, radius1=DELIK_R * 1.02, radius2=DELIK_R * 1.02, depth=0.003)
        for v in res['verts']: v.co = m + R @ v.co
    for s in (-1, 1):
        # klips: cukur duvarina yaslanan ince metal dil (agizdan tabana), ucu hafif iceri kivrik
        m = c + e * (d * 0.5) + u * (s * (YUVA_R - 0.0009))
        res = bmesh.ops.create_cube(bm_top, size=1.0)
        for v in res['verts']: v.co = m + R @ Vector((v.co.x * 0.0085, v.co.y * 0.0018, v.co.z * (d - 0.002)))
        m2 = c + e * 0.0015 + u * (s * (YUVA_R - 0.0016))
        res = bmesh.ops.create_cube(bm_top, size=1.0)
        for v in res['verts']: v.co = m2 + R @ Vector((v.co.x * 0.0085, v.co.y * 0.0030, v.co.z * 0.0022))


# ---------------- D2_UcluPriz ----------------
G_X, G_Y, G_Z = 0.150, 0.039, 0.040      # govde yari uzunluk/yari genislik, yukseklik
YUVA_X = (-0.072, -0.012, 0.048, 0.108)  # 4 yuva; ilki bos, digerlerinde Fis1..3
FIS = [("Fis1", (0.86, 0.28, 0.24)), ("Fis2", (0.24, 0.56, 0.84)), ("Fis3", (0.94, 0.72, 0.20))]
KREM = (0.94, 0.92, 0.87)


def m_uclu_priz():
    bm = bmesh.new(); add_rslab(bm, (0, 0, 0), G_X, G_Y, G_Z, 0.014, 0.007)
    govde = parca("Govde", bm, mat("Priz_Krem", KREM, 0.45))
    ks = []
    for x in YUVA_X: ks += yuva_kesicileri((x, 0, G_Z), (0, 0, -1), (1, 0, 0))
    # anahtar yuvasi: sol uctaki dikdortgen cukur
    ks.append(kesici("kes_anahtar", lambda bm: add_box(bm, (-0.128, 0, G_Z), (0.022, 0.030, 0.012))))
    kes(govde, ks); yumusat(govde)
    # yuva icleri ayni govde malzemesi; bir ton koyu halka agiz cevresinde (yuva cizgisi) okunurlugu artirir
    bm = bmesh.new()
    for x in YUVA_X:
        add_lathe(bm, (x, 0, G_Z), [(YUVA_R + 0.0010, 0.0), (YUVA_R + 0.0034, 0.0), (YUVA_R + 0.0034, 0.0011), (YUVA_R + 0.0010, 0.0011)], 24)
    parca("Yuva", bm, mat("Priz_Halka", (0.84, 0.82, 0.77), 0.5))
    bd = bmesh.new(); bt = bmesh.new()
    for x in YUVA_X: yuva_ekleri(bd, bt, (x, 0, G_Z), (0, 0, -1), (1, 0, 0))
    parca("Delik", bd, mat("Priz_Delik", (0.12, 0.11, 0.10), 0.9), yumusak=False)
    parca("Topraklama", bt, mat("Priz_Metal", (0.74, 0.74, 0.76), 0.35, metal=0.6), yumusak=False)
    # anahtar: isikli kirmizi basculer (bir yani basik)
    bm = bmesh.new(); add_box(bm, (-0.128, 0, G_Z - 0.001), (0.019, 0.027, 0.014), rot=(0, 0, 0), bevel=0.003)
    for v in bm.verts:
        if v.co.z > G_Z - 0.001: v.co.z += 0.004 * (v.co.y / 0.0135)           # basculer egimi
    parca("Anahtar", bm, mat("Priz_Anahtar", (0.80, 0.24, 0.20), 0.38, coat=0.4), yumusak=False)
    # fisler: yuvaya oturan yuvarlak Schuko fis govdesi (tirtikli tutamak), ustte arkaya donen kablo cikisi
    for (ad, renk), x in zip(FIS, YUVA_X[1:]):
        bm = bmesh.new()
        z0 = G_Z - 0.008                                                           # yuvanin icine giren kisim
        def tirtik(a, k, r, z):
            return ((0.0009 if (k in (3, 4) and int(a / TAU * 16) % 2 == 0) else 0.0), 0.0)
        add_lathe(bm, (x, 0, 0), [(0.0185, z0), (0.0188, G_Z), (0.0205, G_Z + 0.002), (0.0205, G_Z + 0.008),
                                  (0.0190, G_Z + 0.012), (0.0190, G_Z + 0.024), (0.0178, G_Z + 0.030), (0.0130, G_Z + 0.034),
                                  (0.0, G_Z + 0.0345)], 16, mod=tirtik)
        # kablo: gerilim kilifi ustten cikar, arkaya kivrilip asagi iner (uc arkaya bakar)
        k = [Vector((x, 0.006, G_Z + 0.030)), Vector((x, 0.024, G_Z + 0.046)), Vector((x + 0.008, 0.046, G_Z + 0.044)),
             Vector((x + 0.015, 0.065, G_Z + 0.025))]
        uclari_kapat(bm, lambda b_: add_tube(b_, k[:2], [0.0075, 0.0060], 8))
        uclari_kapat(bm, lambda b_: add_tube(b_, [k[0] + (k[1] - k[0]) * 0.6, k[1], k[2], k[3]], 0.0052, 8))
        parca(ad, bm, mat(ad, renk, 0.42))


# ---------------- DuvarPrizi ----------------
DUVAR_D = 0.012   # duvar prizinin cukuru (cerceve 1,5 + yuz 0,45 cm; dip arkada ~7 mm kalir)
def m_duvar_prizi():
    # cerceve: yuvarlak koseli kare plaka (8 x 8 cm), on kenari yumusak pahli; duvardan 1,5 cm cikar (priz kapagi yuze oturur)
    bm = bmesh.new(); add_rslab(bm, (0, 0, 0), 0.040, 0.040, 0.015, 0.010, 0.003)
    for v in bm.verts: v.co = Vector((v.co.x, 0.007 - v.co.z, v.co.y))     # z (kalinlik) -> -y (one dogru)
    parca("Cerceve", bm, mat("DuvarPriz_Cerceve", (0.96, 0.95, 0.92), 0.4))
    # yuz: ortada kabarik yuvarlak koseli kare (5,6 cm), icinde yuvarlak cukur, iki delik
    bm = bmesh.new(); add_rslab(bm, (0, 0, 0), 0.028, 0.028, 0.0045, 0.008, 0.0018)
    for v in bm.verts: v.co = Vector((v.co.x, -0.008 + 0.0005 - v.co.z, v.co.y))
    yuz = parca("Yuz", bm, mat("DuvarPriz_Yuz", (0.92, 0.91, 0.87), 0.45))
    on = (0, -0.0125, 0)
    kes(yuz, yuva_kesicileri(on, (0, 1, 0), (1, 0, 0), DUVAR_D)); yumusat(yuz)
    # cukurun dibi cercevenin icine iner: cercevede de ayni cukur acilir
    cer = bpy.data.objects["Cerceve"]; kes(cer, yuva_kesicileri(on, (0, 1, 0), (1, 0, 0), DUVAR_D)); yumusat(cer)
    bd = bmesh.new(); bt = bmesh.new()
    yuva_ekleri(bd, bt, on, (0, 1, 0), (1, 0, 0), DUVAR_D)
    # orta vida (yuva dibinde, deliklerin arasinda)
    res = bmesh.ops.create_cone(bt, cap_ends=True, cap_tris=False, segments=10, radius1=0.0028, radius2=0.0024, depth=0.0016)
    for v in res['verts']: v.co = Vector(on) + Vector((0, DUVAR_D - 0.0007, 0)) + Matrix.Rotation(math.radians(90), 3, 'X') @ v.co
    parca("Delik", bd, mat("Priz_Delik", (0.12, 0.11, 0.10), 0.9), yumusak=False)
    parca("Topraklama", bt, mat("Priz_Metal", (0.74, 0.74, 0.76), 0.35, metal=0.6), yumusak=False)


MODELLER = [("D2_UcluPriz", m_uclu_priz, (0.55, -0.95, 0.75)), ("DuvarPrizi", m_duvar_prizi, (0.35, -1.0, 0.25))]
if __name__ == "__main__":
    for ad, fn, yon in MODELLER:
        temizle(); fn(); olcu(); disa_aktar(ad)
        render_tek(os.path.join(PREV_DIR, ad + ".png"), yon=yon, pay=0.8)
    print("PRIZ TAMAM")
