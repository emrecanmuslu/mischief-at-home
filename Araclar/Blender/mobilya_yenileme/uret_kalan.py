# Entegrasyon Asama 2 (kalan, 2026-12-19): hala Kutu3B kutularindan olusan mobilya prefablarinin stilize kece/oyuncak modelleri.
# Calistir: blender -b --python uret_kalan.py
# Eksen kurali (uret_mobilyalar.py ile ayni): Blender on yuzu -Y, yukari +Z. Unity'de (ModelEkle 180 derece dondurur)
#   Unity (x, y, z) = Blender (x, z, y)  ->  olculer prefabin eski kutu sinirindan (Unity yerel) y<->z degistirilerek yazildi.
# Duz mobilyalar: SahneKurucu.ModelDonustur.cs (KutuModelDonustur); acilir olanlar (Kapak*/Cekmece* ust duzey parcalar,
#   kulp '..._Kulp' cocuk): SahneKurucu.AcilirDonustur.cs (AcilirModelDonustur, klasor mobilya_yenileme).
# Agac parca adlari: icinde 'Ahsap' gecen parca Unity'de ahsap malzemesi alir; duz modelde parca adi tam 'Kapak'/'Kanat' olmaz
#   (KapaklariAcilirYap onu kapak sanar).
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

OUT_DIR = os.path.dirname(os.path.abspath(__file__))
BL_DIR = os.path.abspath(os.path.join(OUT_DIR, ".."))
for p in (os.path.join(BL_DIR, "dunya2"), os.path.join(BL_DIR, "oda_yapilari")):
    if p not in sys.path: sys.path.insert(0, p)
import uret_d2_parti1 as u
from uret_d2_parti1 import temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci
from acilir_yardimci import add_hollow_box, yap_cekmece, yap_kapak, disa_aktar_hiyerarsi, render_kapali_ve_acik

PREV_DIR = os.path.join(OUT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)
u.OUT_DIR, u.PREV_DIR = OUT_DIR, PREV_DIR

def H(hexs, k=1.0):
    h = hexs.lstrip('#'); return tuple(min(1.0, int(h[i:i+2], 16) / 255.0 * k) for i in (0, 2, 4))

def M(ad, hexs, rough=0.86, k=1.0):
    return mat(ad, H(hexs, k), rough)

def disa_aktar(ad):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    tris = 0
    for o in objs:
        o.select_set(True); o.data.calc_loop_triangles(); tris += len(o.data.loop_triangles)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(OUT_DIR, f"{ad}.fbx"), use_selection=True,
        global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
        axis_forward='-Z', axis_up='Y', bake_space_transform=True,
        object_types={'MESH'}, use_mesh_modifiers=True, mesh_smooth_type='FACE',
        use_tspace=False, embed_textures=False, path_mode='AUTO')
    print(f"[FBX] {ad}: {len(objs)} parca ({', '.join(o.name for o in objs)}), {tris} ucgen")

# ---------------- yardimcilar ----------------
def rr(hx, hy, r, n=3):
    """Yuvarlak koseli dikdortgen cevresi (CCW)."""
    r = min(r, hx * 0.95, hy * 0.95); pts = []
    for qx, qy, a0 in [(hx - r, hy - r, 0), (-(hx - r), hy - r, math.pi / 2), (-(hx - r), -(hy - r), math.pi), (hx - r, -(hy - r), 1.5 * math.pi)]:
        for k in range(n + 1):
            a = a0 + (math.pi / 2) * k / n; pts.append((qx + r * math.cos(a), qy + r * math.sin(a)))
    return pts

def add_sepet(bm, c, w, d, h, t, r, taper=1.06, dip=0.02):
    """Ici oyuk, ustu acik, yuvarlak koseli sepet kabugu (dis duvar + agiz + ic duvar + ic dip). Taban c[2]'de."""
    cx, cy, z0 = c
    def ring(hx, hy, rr_, z):
        return [bm.verts.new((cx + x, cy + y, z)) for x, y in rr(hx, hy, rr_)]
    ob = ring(w / 2, d / 2, r, z0)
    ot = ring(w / 2 * taper, d / 2 * taper, r * taper, z0 + h)
    it = ring(w / 2 * taper - t, d / 2 * taper - t, max(0.004, r * taper - t), z0 + h)
    ib = ring(w / 2 - t, d / 2 - t, max(0.004, r - t), z0 + dip)
    rings = [ob, ot, it, ib]; m = len(ob)
    for i in range(3):
        for k in range(m):
            kn = (k + 1) % m; bm.faces.new((rings[i][k], rings[i][kn], rings[i + 1][kn], rings[i + 1][k]))
    bm.faces.new(list(reversed(ob))); bm.faces.new(ib)

def sepet_bant(bm, c, w, d, h, z, r, kal, taper=1.06):
    """Sepet duvarinin disinda (z yuksekliginde) yatay orgu bandi: kapali yuvarlak tup."""
    f = 1.0 + (taper - 1.0) * (z / h)
    pts = [Vector((c[0] + x, c[1] + y, c[2] + z)) for x, y in rr(w / 2 * f + kal * 0.4, d / 2 * f + kal * 0.4, r * f + kal * 0.4, 3)]
    add_tube(bm, pts + [pts[0], pts[1]], kal, 6)

def add_lathe(bm, c, profil, segs=20, cap_alt=True, cap_ust=True):
    rings = []
    for (r, z) in profil:
        rings.append([bm.verts.new((c[0] + r * math.cos(2 * math.pi * k / segs), c[1] + r * math.sin(2 * math.pi * k / segs), c[2] + z)) for k in range(segs)])
    for i in range(len(rings) - 1):
        for k in range(segs):
            kn = (k + 1) % segs; bm.faces.new((rings[i][k], rings[i][kn], rings[i + 1][kn], rings[i + 1][k]))
    if cap_alt: bm.faces.new(list(reversed(rings[0])))
    if cap_ust: bm.faces.new(rings[-1])

def add_prizma(bm, c, kal, w_alt, w_ust, h, bevel=0.0):
    """YZ duzleminde yamuk kumas (elbise/gomlek govdesi), X'te ince. c: merkez."""
    cx, cy, cz = c; vs = []
    for x in (-kal / 2, kal / 2):
        for (yy, zz) in ((-w_alt / 2, -h / 2), (w_alt / 2, -h / 2), (w_ust / 2, h / 2), (-w_ust / 2, h / 2)):
            vs.append(bm.verts.new((cx + x, cy + yy, cz + zz)))
    a, b = vs[:4], vs[4:]
    bm.faces.new(list(reversed(a))); bm.faces.new(b)
    for k in range(4):
        kn = (k + 1) % 4; bm.faces.new((a[k], a[kn], b[kn], b[k]))

# ---------------- 1. KapakliDolap (acilir, mentese sol) ----------------
def govde_dolap(m_govde, m_ic, m_taban, raf=False):
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0.0, 0.505), (0.70, 0.42, 0.89), wall=0.022, open_front=True, bevel=0.006)
    add_box(bm, (0, -0.005, 0.935), (0.72, 0.44, 0.03), bevel=0.012)  # ust tabla
    if raf: add_box(bm, (0, 0.01, 0.4875), (0.656, 0.39, 0.018), bevel=0.004)
    parca("AhsapGovde", bm, m_govde)
    bm = bmesh.new()
    add_box(bm, (0, 0.0, 0.03), (0.70, 0.42, 0.06), bevel=0.012)  # koyu kaide
    parca("AhsapKaide", bm, m_taban)

def kapak_kalip(ad, cx, mentese, m_kapak, m_kulp, kulp_x):
    """Kapak (cerceve kabartmali tek mesh) + kulp/cocuk kilidi (ayri cocuk, kulp rengi)."""
    import acilir_yardimci as ay
    w, t, h = 0.67, 0.022, 0.86; cy, cz = -0.221, 0.49
    bm = bmesh.new()
    add_box(bm, (cx, cy, cz), (w, t, h), bevel=0.008)
    # cerceve citalari (kabartma pano hissi)
    for dz in (-0.355, 0.355): add_box(bm, (cx, cy - 0.012, cz + dz), (w - 0.13, 0.008, 0.022), bevel=0.003)
    for dx in (-(w / 2 - 0.065), (w / 2 - 0.065)): add_box(bm, (cx + dx, cy - 0.012, cz), (0.022, 0.008, 0.73), bevel=0.003)
    piv = (cx - w / 2, cy, cz) if mentese == "sol" else (cx + w / 2, cy, cz)
    kap = ay.parca_pivot(ad, bm, m_kapak, pivot=piv)
    bm = bmesh.new()
    kx = cx + kulp_x
    add_cyl(bm, (kx, cy - 0.032, cz + 0.04), 0.011, 0.011, 0.12, 8)  # dikey kulp cubugu
    for dz in (-0.05, 0.13): add_cyl(bm, (kx, cy - 0.022, cz + dz), 0.008, 0.008, 0.022, 6, (90, 0, 0))
    add_box(bm, (kx, cy - 0.020, cz + 0.20), (0.05, 0.018, 0.03), bevel=0.006)  # cocuk kilidi mandali
    add_box(bm, (kx + (0.03 if kulp_x < 0 else -0.03), cy - 0.026, cz + 0.20), (0.012, 0.012, 0.045), bevel=0.004)
    ay.parca_pivot(ad + "_Kulp", bm, m_kulp, pivot=piv, parent=kap)
    return kap

def ac_kap(ad, deg):
    o = bpy.data.objects.get(ad)
    if o: o.rotation_euler.z += math.radians(deg)

def ac_cek(ad, dist):
    o = bpy.data.objects.get(ad)
    if o: o.location.y -= dist

def m_kapakli_dolap():
    govde_dolap(M("AhsapCeviz", "B27347", 0.78), None, M("AhsapKoyu", "855233", 0.8))
    kapak_kalip("Kapak", 0.0, "sol", M("AhsapKapak", "B27347", 0.74, 1.05), M("Pirinc", "E0B56A", 0.45), 0.255)
    return lambda: ac_kap("Kapak", -100)

def m_temizlik_dolabi():
    g = M("AdacayiYesil", "8FAD99", 0.82)
    govde_dolap(g, None, M("AhsapKoyu", "855233", 0.8), raf=True)
    raf = 0.4965
    bm = bmesh.new()  # sprey sisesi: govde + omuz
    add_lathe(bm, (-0.20, 0.03, raf), [(0.026, 0.0), (0.03, 0.01), (0.03, 0.10), (0.02, 0.125), (0.012, 0.135)], 12)
    parca("Sprey", bm, M("SpreyMavi", "8CA8B8", 0.6))
    bm = bmesh.new()
    add_box(bm, (-0.20, 0.022, raf + 0.150), (0.034, 0.055, 0.03), bevel=0.008)  # tetikli bas
    add_box(bm, (-0.20, 0.005, raf + 0.126), (0.012, 0.014, 0.03), (12, 0, 0), bevel=0.004)
    parca("SpreyBas", bm, M("KirikBeyaz", "F0EDE0", 0.6))
    bm = bmesh.new(); add_box(bm, (-0.02, -0.02, raf + 0.016), (0.10, 0.065, 0.032), bevel=0.012); parca("Sunger", bm, M("SungerSari", "D6C26B", 0.95))
    bm = bmesh.new(); add_box(bm, (-0.02, -0.02, raf + 0.037), (0.10, 0.065, 0.012), bevel=0.004); parca("SungerYesil", bm, M("SungerYesil", "5C8552", 0.95))
    bm = bmesh.new()
    add_lathe(bm, (0.18, 0.04, raf), [(0.03, 0.0), (0.034, 0.012), (0.034, 0.12), (0.016, 0.15), (0.012, 0.16)], 12)
    parca("Sise", bm, M("SiseKiremit", "B86B52", 0.55))
    bm = bmesh.new(); add_cyl(bm, (0.18, 0.04, raf + 0.172), 0.016, 0.015, 0.026, 10); parca("SiseTipa", bm, M("KirikBeyaz", "F0EDE0", 0.6))
    kapak_kalip("Kapak", 0.0, "sag", M("AdacayiKapak", "96B6A1", 0.78), M("Pirinc", "CCA35C", 0.45), -0.255)
    return lambda: ac_kap("Kapak", 100)

# ---------------- 2. KucukDolap / komodin (2 acilir cekmece) ----------------
def m_kucuk_dolap():
    kir = M("AhsapKiremit", "C77057", 0.8)
    bm = bmesh.new()
    add_hollow_box(bm, (0, 0.0, 0.235), (0.45, 0.42, 0.37), wall=0.02, open_front=True, bevel=0.005)
    add_box(bm, (0, 0.005, 0.27), (0.41, 0.40, 0.016), bevel=0.003)  # ara bolme
    parca("AhsapGovde", bm, kir)
    bm = bmesh.new(); add_box(bm, (0, -0.006, 0.43), (0.50, 0.462, 0.04), bevel=0.015); parca("AhsapTabla", bm, M("AhsapTabla", "D7795E", 0.76))
    bm = bmesh.new()
    for sx in (-0.18, 0.18):
        for sy in (-0.16, 0.16): add_cyl(bm, (sx, sy, 0.03), 0.022, 0.03, 0.06, 10)  # konik ayak
    parca("AhsapAyak", bm, M("AhsapKoyuKiremit", "9F5A45", 0.8))
    on, ic, kl = M("KremOn", "FCD194", 0.74), M("AhsapIc", "CC9461", 0.84), M("KulpKiremit", "B5604A", 0.5)
    import acilir_yardimci as ay
    for ad, z in (("Cekmece_Alt", 0.19), ("Cekmece_Ust", 0.34)):
        c = ay.yap_cekmece(ad, (0, -0.22, z), (0.38, 0.02, 0.13), 0.34, on, ic, None)
        bm = bmesh.new(); add_sph(bm, (0, -0.2335, z + 0.005), 0.018, (1.0, 0.55, 1.0), 10, 6)
        ay.parca_pivot(ad + "_Kulp", bm, kl, pivot=(0, -0.22, z), parent=c)
    return lambda: (ac_cek("Cekmece_Ust", 0.20), ac_cek("Cekmece_Alt", 0.10))

# ---------------- 3. Raflar ----------------
def kosebent(bm, x_duvar, x_uc, y, z_ust, boy, kal):
    """Duvara yasli ahsap konsol: duvarda dikey dayanak + tahtanin altina kivrilan destek kolu."""
    add_box(bm, (x_duvar, y, z_ust - boy / 2), (kal, kal, boy), bevel=0.006)
    yon = -1 if x_uc < x_duvar else 1
    pts = [Vector((x_duvar, y, z_ust - boy + 0.01)), Vector((x_duvar + yon * 0.03, y, z_ust - boy * 0.55)),
           Vector((x_duvar + yon * 0.09, y, z_ust - 0.025)), Vector((x_uc, y, z_ust - 0.008))]
    add_tube(bm, pts, [0.012, 0.012, 0.011, 0.01], 6)

def m_raf():  # Unity: tahta 0.28 x 0.04 x 0.80 (z uzun), arkasi +x
    bm = bmesh.new(); add_box(bm, (0, 0, 0.04), (0.28, 0.80, 0.04), bevel=0.012)
    parca("AhsapTahta", bm, M("AhsapCeviz", "B27347", 0.76))
    bm = bmesh.new()
    for y in (-0.28, 0.28): kosebent(bm, 0.125, -0.06, y, 0.02, 0.13, 0.03)
    parca("AhsapDayanak", bm, M("AhsapKoyu", "855233", 0.8))

def m_mtf_duvar_rafi():  # Unity: tahta 1.0 x 0.04 x 0.25, dayanaklar x +-0.38, arkasi +z
    bm = bmesh.new(); add_box(bm, (0, 0, -0.02), (1.0, 0.25, 0.04), bevel=0.012)
    add_box(bm, (0, -0.118, -0.002), (0.96, 0.014, 0.012), bevel=0.004)  # on pervaz
    parca("AhsapTahta", bm, M("AhsapMese", "CC9E6B", 0.76))
    bm = bmesh.new()
    for x in (-0.38, 0.38):
        # yandan bakista S kivrimli konsol (duvardan one dogru incelen)
        add_tube(bm, [Vector((x, 0.11, -0.19)), Vector((x, 0.10, -0.12)), Vector((x, 0.04, -0.07)), Vector((x, -0.06, -0.045))], [0.018, 0.016, 0.014, 0.012], 8)
        add_box(bm, (x, 0.11, -0.115), (0.03, 0.03, 0.15), bevel=0.008)
    parca("AhsapDayanak", bm, M("AhsapKoyu", "855233", 0.8))
    cam = M("KavanozCam", "E3E8E0", 0.35)
    for ad, (x, y, h, r, renk) in {"Kavanoz1": (0.43, 0.03, 0.12, 0.034, "E3A842"), "Kavanoz2": (0.43, -0.06, 0.09, 0.029, "9E664C")}.items():
        bm = bmesh.new(); add_lathe(bm, (x, y, 0.0), [(r * 0.92, 0.0), (r, 0.01), (r, h * 0.78), (r * 0.8, h * 0.84)], 12)
        parca(ad + "Ici", bm, M(ad + "Bahar", renk, 0.8))
        bm = bmesh.new(); add_cyl(bm, (x, y, h * 0.84 + 0.012), r * 0.86, r * 0.82, 0.026, 12)
        parca("Ahsap" + ad + "Tipa", bm, M("AhsapMantar", "B88A5A", 0.85))

def m_banyo_rafi():  # Unity: tahta 0.20 x 0.03 x 0.60 (z uzun), arkasi +x
    bm = bmesh.new(); add_box(bm, (0, 0, 0), (0.20, 0.60, 0.03), bevel=0.012)
    add_box(bm, (-0.093, 0, 0.022), (0.014, 0.58, 0.018), bevel=0.005)  # on kenar dudak
    parca("Tabla", bm, M("Porselen", "F5F5ED", 0.4))
    bm = bmesh.new()
    for y in (-0.22, 0.22):
        add_cyl(bm, (0.085, y, -0.065), 0.013, 0.013, 0.10, 8)
        add_tube(bm, [Vector((0.085, y, -0.11)), Vector((0.07, y, -0.06)), Vector((0.02, y, -0.025)), Vector((-0.04, y, -0.018))], 0.009, 6)
    parca("Metal", bm, M("Krom", "C7CCD6", 0.35))
    bm = bmesh.new()
    add_box(bm, (0, 0.21, 0.105), (0.05, 0.07, 0.17), bevel=0.02)
    parca("Sampuan1", bm, M("SampuanSeftali", "F2B28C", 0.5))
    bm = bmesh.new()
    add_cyl(bm, (0, 0.21, 0.205), 0.014, 0.014, 0.022, 10); add_box(bm, (0, 0.199, 0.222), (0.012, 0.03, 0.012), bevel=0.004)  # pompa
    parca("Sampuan1Bas", bm, M("Beyaz", "FFFFFF", 0.5))
    bm = bmesh.new()
    add_lathe(bm, (0.02, 0.12, 0.015), [(0.026, 0.0), (0.03, 0.012), (0.03, 0.11), (0.014, 0.13), (0.012, 0.14)], 12)
    add_cyl(bm, (0.02, 0.12, 0.158), 0.014, 0.014, 0.02, 10)
    parca("Sampuan2", bm, M("SampuanYesil", "8CBF9E", 0.5))

def m_havlu_askisi():  # Unity: cubuk 0.5 (y 0, z -0.05), havlu 0.40 genis, asagi 0.47
    bm = bmesh.new()
    add_cyl(bm, (0, -0.05, 0), 0.011, 0.011, 0.47, 10, (0, 90, 0))
    for x in (-0.235, 0.235):
        add_sph(bm, (x, -0.05, 0), 0.014, segs=8, rings=6)
        add_cyl(bm, (x, -0.025, 0), 0.009, 0.009, 0.05, 8, (90, 0, 0))
        add_cyl(bm, (x, -0.003, 0), 0.02, 0.024, 0.008, 10, (90, 0, 0))  # duvar rozeti (bombeli)
    parca("Metal", bm, M("Krom", "C7CCD6", 0.35))
    hv = M("HavluMavi", "6BA8B2", 0.95)
    bm = bmesh.new()
    add_box(bm, (0, -0.068, -0.235), (0.40, 0.022, 0.47), (3, 0, 0), bevel=0.01)   # on sarkan kat
    add_box(bm, (0, -0.033, -0.16), (0.40, 0.02, 0.33), (-3, 0, 0), bevel=0.01)   # arka kat
    add_cyl(bm, (0, -0.05, 0.004), 0.026, 0.026, 0.405, 10, (0, 90, 0))          # cubugun ustunden kivrim
    parca("Havlu", bm, hv)
    bm = bmesh.new()
    for z in (-0.40, -0.43): add_box(bm, (0, -0.081 + (z + 0.235) * -0.05, z), (0.402, 0.006, 0.018), (3, 0, 0), bevel=0.002)
    parca("HavluSerit", bm, M("HavluKrem", "F5EBCC", 0.95))

# ---------------- 4. Sepetler ----------------
def camasir(bm, c, sc, rot):
    add_sph(bm, c, 0.5, sc, 10, 7, rot)

def m_camasir_sepeti():  # Unity: 0.44 x 0.515 x 0.387 (on -z'de corap sarkar)
    w, d, h = 0.40, 0.32, 0.485
    bm = bmesh.new(); add_sepet(bm, (0, 0, 0), w, d, h, 0.02, 0.05, taper=1.06)
    parca("Hasir", bm, M("Hasir", "C7A16B", 0.92))
    bm = bmesh.new()
    for z in (0.07, 0.17, 0.27, 0.37): sepet_bant(bm, (0, 0, 0), w, d, h, z, 0.05, 0.011)
    add_box(bm, (0, 0, 0.012), (w - 0.01, d - 0.01, 0.024), bevel=0.01)  # dip
    pts = [Vector((x, y, h + 0.004)) for x, y in rr(w / 2 * 1.06 - 0.006, d / 2 * 1.06 - 0.006, 0.05, 3)]
    add_tube(bm, pts + [pts[0], pts[1]], 0.016, 6)  # agiz kenari
    parca("HasirKoyu", bm, M("HasirKoyu", "99734A", 0.9))
    for ad, renk, cc, sc, rot in (("Camasir1", "D97A6B", (0, 0.0, 0.36), (0.36, 0.28, 0.17), (0, 0, 0)),
                                  ("Camasir2", "7A9ECC", (-0.07, 0.04, 0.44), (0.24, 0.19, 0.11), (8, 0, 25)),
                                  ("Camasir3", "F2D994", (0.08, -0.05, 0.445), (0.19, 0.15, 0.09), (-6, 0, -15))):
        bm = bmesh.new(); camasir(bm, cc, sc, rot); parca(ad, bm, M(ad, renk, 0.95))
    bm = bmesh.new()  # kenardan sarkan corap
    add_tube(bm, [Vector((0.12, -0.10, 0.44)), Vector((0.12, -0.16, 0.50)), Vector((0.12, -0.185, 0.47)), Vector((0.12, -0.19, 0.38)), Vector((0.12, -0.205, 0.345))], [0.02, 0.02, 0.02, 0.022, 0.024], 8)
    parca("Corap", bm, M("CorapKrem", "EDEBDB", 0.95))

def kulp_halka(bm, x, z, boy, r, yon):
    """Sepetin yanindan cikan yay kulp (YZ duzleminde yarim halka)."""
    pts = []
    for k in range(7):
        a = math.pi * k / 6
        pts.append(Vector((x + yon * 0.012 * math.sin(a), -boy / 2 * math.cos(a), z + boy * 0.35 * math.sin(a))))
    add_tube(bm, pts, r, 6)

def m_bahce_camasir_sepeti():  # Unity: 0.585 x 0.31 x 0.39
    w, d, h = 0.53, 0.36, 0.28
    bm = bmesh.new(); add_sepet(bm, (0, 0, 0), w, d, h, 0.022, 0.07, taper=1.04, dip=0.03)
    parca("Hasir", bm, M("HasirAcik", "D4AD73", 0.92))
    bm = bmesh.new()
    for z in (0.07, 0.15, 0.23): sepet_bant(bm, (0, 0, 0), w, d, h, z, 0.07, 0.01, taper=1.04)
    pts = [Vector((x, y, h + 0.004)) for x, y in rr(w / 2 * 1.04 - 0.006, d / 2 * 1.04 - 0.006, 0.07, 3)]
    add_tube(bm, pts + [pts[0], pts[1]], 0.015, 6)
    parca("Orgu", bm, M("HasirOrgu", "AE8E5E", 0.9))
    bm = bmesh.new()
    for x, yon in ((-0.276, -1), (0.276, 1)):
        add_tube(bm, [Vector((x, -0.07, 0.235)), Vector((x + yon * 0.016, -0.06, 0.27)), Vector((x + yon * 0.016, 0.06, 0.27)), Vector((x, 0.07, 0.235))], 0.012, 6)
    parca("Kulplar", bm, M("HasirKulp", "A98B5C", 0.9))
    for ad, renk, cc, sc, rot in (("Camasir1", "9EBDDB", (-0.10, 0.02, 0.245), (0.28, 0.24, 0.12), (0, 0, 10)),
                                  ("Camasir2", "F2CC8C", (0.12, -0.03, 0.25), (0.24, 0.22, 0.10), (0, 0, -12)),
                                  ("Camasir3", "E0948C", (0.02, 0.08, 0.27), (0.20, 0.16, 0.08), (5, 0, 30))):
        bm = bmesh.new(); camasir(bm, cc, sc, rot); parca(ad, bm, M(ad, renk, 0.95))

def m_oyuncak_sepeti():  # Unity: 0.612 x 0.362 x 0.412; ici BOS (yuva dipte y 0.02)
    w, d, h = 0.58, 0.38, 0.26
    bm = bmesh.new(); add_sepet(bm, (0, 0, 0), w, d, h, 0.024, 0.06, taper=1.04, dip=0.02)
    parca("Hasir", bm, M("HasirBal", "C29961", 0.92))
    bm = bmesh.new()
    for z in (0.06, 0.13, 0.20): sepet_bant(bm, (0, 0, 0), w, d, h, z, 0.06, 0.009, taper=1.04)
    parca("HasirDesen", bm, M("HasirKoyu", "946E45", 0.9))
    bm = bmesh.new()
    pts = [Vector((x, y, h + 0.006)) for x, y in rr(w / 2 * 1.04 - 0.008, d / 2 * 1.04 - 0.008, 0.06, 3)]
    add_tube(bm, pts + [pts[0], pts[1]], 0.017, 6)
    parca("HasirAgiz", bm, M("HasirAgiz", "CBA166", 0.9))
    bm = bmesh.new()
    for x in (-0.292, 0.292):
        add_tube(bm, [Vector((x, -0.08, h)), Vector((x, -0.075, h + 0.07)), Vector((x, 0.0, h + 0.095)), Vector((x, 0.075, h + 0.07)), Vector((x, 0.08, h))], 0.011, 6)
    parca("Kulplar", bm, M("HasirKoyu", "946E45", 0.9))

# ---------------- 5. Bahce camasir ipi ----------------
def mandal(bm, x, y, z):
    add_box(bm, (x, y, z), (0.016, 0.012, 0.05), bevel=0.004)

def m_camasir_ipi():  # Unity: direkler z +-1.0 (Blender y), boy 1.85; ipler x +-0.14 y 1.79
    bm = bmesh.new()
    for y in (-1.0, 1.0):
        add_cyl(bm, (0, y, 0.92), 0.022, 0.022, 1.80, 10)
        add_cyl(bm, (0, y, 0.03), 0.045, 0.03, 0.06, 10)  # zemin ayagi
        add_cyl(bm, (0, y, 1.80), 0.017, 0.017, 0.36, 8, (0, 90, 0))  # kol
        add_sph(bm, (0, y, 1.835), 0.024, segs=8, rings=6)
    parca("Direk", bm, M("DirekGri", "8C9194", 0.5))
    bm = bmesh.new()
    for x in (-0.14, 0.14):
        add_tube(bm, [Vector((x, -1.0, 1.80)), Vector((x, -0.5, 1.775)), Vector((x, 0.0, 1.768)), Vector((x, 0.5, 1.775)), Vector((x, 1.0, 1.80))], 0.0045, 5)
    parca("Ip", bm, M("IpKrem", "EBE6D9", 0.9))
    def ip_z(y): return 1.768 + 0.032 * (y / 1.0) ** 2
    # gomlek: govde + iki kol + yaka
    x, y0 = -0.14, -0.45; zt = ip_z(y0)
    bm = bmesh.new()
    add_prizma(bm, (x, y0, zt - 0.22), 0.02, 0.32, 0.28, 0.42)
    for s in (-1, 1): add_box(bm, (x, y0 + s * 0.17, zt - 0.10), (0.018, 0.10, 0.18), (s * 30, 0, 0), bevel=0.006)
    parca("Gomlek", bm, M("GomlekKrem", "FAF0D9", 0.95))
    bm = bmesh.new(); add_box(bm, (x, y0, zt - 0.03), (0.022, 0.12, 0.035), bevel=0.008); parca("GomlekYaka", bm, M("YakaMavi", "7A9ECC", 0.95))
    bm = bmesh.new()
    for yy in (-0.10, 0.0):
        z = ip_z(yy)
        add_box(bm, (x, yy, z - 0.08), (0.02, 0.06, 0.16), bevel=0.012)
        add_box(bm, (x, yy + 0.03, z - 0.17), (0.02, 0.10, 0.05), bevel=0.018)  # topuk/ayak
    parca("Corap", bm, M("CorapKirmizi", "D9614F", 0.95))
    x2 = 0.14; y1 = 0.35; z1 = ip_z(y1)
    bm = bmesh.new(); add_prizma(bm, (x2, y1, z1 - 0.20), 0.02, 0.34, 0.18, 0.40)
    for s in (-1, 1): add_box(bm, (x2, y1 + s * 0.075, z1 - 0.01), (0.018, 0.025, 0.05), bevel=0.006)  # askilar
    parca("Elbise", bm, M("ElbiseYesil", "9EC79E", 0.95))
    y2 = 0.72; z2 = ip_z(y2)
    bm = bmesh.new(); add_box(bm, (x2, y2, z2 - 0.10), (0.016, 0.20, 0.20), (0, 0, 0), bevel=0.01); parca("Mendil", bm, M("MendilSari", "FAD973", 0.95))
    bm = bmesh.new(); b2 = bmesh.new()
    for (xx, yy, wd) in ((x, y0, 0.32), (x, -0.10, 0.06), (x, 0.0, 0.06), (x2, y1, 0.18), (x2, y2, 0.20)):
        z = ip_z(yy)
        mandal(bm, xx, yy - wd * 0.35, z); mandal(b2, xx, yy + wd * 0.35, z)
    parca("MandalSari", bm, M("MandalSari", "F2C759", 0.6)); parca("MandalMavi", b2, M("MandalMavi", "73B2D9", 0.6))

# ---------------- 6. Ortulu masa (yalniz masa; ortu oynanista ayri kalir) ----------------
def m_ortulu_masa():  # Unity: ust 1.10 x 0.04 x 0.70 (y 0.68-0.72), ayaklar +-0.48, +-0.28
    bm = bmesh.new(); add_box(bm, (0, 0, 0.70), (1.10, 0.70, 0.04), bevel=0.014)
    parca("AhsapTabla", bm, M("AhsapMasa", "996945", 0.74))
    bm = bmesh.new()
    for sx in (-0.48, 0.48):
        for sy in (-0.28, 0.28):
            add_lathe(bm, (sx, sy, 0.0), [(0.018, 0.0), (0.022, 0.03), (0.026, 0.12), (0.03, 0.40), (0.034, 0.52), (0.026, 0.56), (0.03, 0.60), (0.032, 0.68)], 10)
    add_box(bm, (0, -0.28, 0.63), (0.92, 0.022, 0.08), bevel=0.006)  # etek tahtalari
    add_box(bm, (0, 0.28, 0.63), (0.92, 0.022, 0.08), bevel=0.006)
    for sx in (-0.48, 0.48): add_box(bm, (sx, 0, 0.63), (0.022, 0.52, 0.08), bevel=0.006)
    parca("AhsapAyak", bm, M("AhsapKoyu", "855233", 0.8))

# ---------------- 7. Davul ----------------
def m_davul():
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0.15, 0.012), (0.168, 0.03), (0.174, 0.09), (0.176, 0.15), (0.174, 0.21), (0.17, 0.272)], 22)
    parca("Kabuk", bm, M("DavulKirmizi", "9E4538", 0.6))
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0.168, 0.274), (0.14, 0.287), (0.09, 0.295), (0.04, 0.298), (0.004, 0.299)], 22, cap_alt=True, cap_ust=True)
    parca("Deri", bm, M("DavulDeri", "E8D9B5", 0.9))
    bm = bmesh.new()
    add_torus(bm, (0, 0, 0.279), 0.175, 0.012, 22, 6)
    add_torus(bm, (0, 0, 0.022), 0.173, 0.016, 22, 6)
    parca("Cember", bm, M("DavulPirinc", "CC9E54", 0.45))
    n, r, yA, yU = 8, 0.181, 0.055, 0.248
    bm = bmesh.new(); bd = bmesh.new()
    for i in range(n):
        a0, a1, a2 = i * 2 * math.pi / n, (i + 0.5) * 2 * math.pi / n, (i + 1) * 2 * math.pi / n
        u0 = Vector((math.cos(a0) * r, math.sin(a0) * r, yU)); al = Vector((math.cos(a1) * r, math.sin(a1) * r, yA)); u1 = Vector((math.cos(a2) * r, math.sin(a2) * r, yU))
        add_tube(bm, [u0, al, u1], 0.004, 5)
        add_sph(bd, tuple(u0), 0.01, segs=6, rings=4)
    parca("Ip", bm, M("DavulIp", "EBE0C7", 0.9)); parca("Dugum", bd, M("DavulPirinc", "CC9E54", 0.45))

# ---------------- 8. Kapi zili ----------------
def m_kapi_zili():  # duvara yasli zil plakasi 0.10 x 0.16 x 0.03 (arkasi duz, Blender y=0 duvar); ustte izgara, altta yuvarlak dugme
    bm = bmesh.new(); add_box(bm, (0, -0.006, 0), (0.10, 0.012, 0.16), bevel=0.01)
    parca("AhsapPlaka", bm, M("AhsapCeviz", "9E6B47", 0.72))
    bm = bmesh.new(); add_box(bm, (0, -0.016, 0.0), (0.078, 0.01, 0.136), bevel=0.006)
    parca("AhsapIcPlaka", bm, M("AhsapCita", "AE764F", 0.72))
    bm = bmesh.new()
    for k in range(4): add_cyl(bm, (0, -0.0215, 0.052 - k * 0.012), 0.0028, 0.0028, 0.05, 6, (0, 90, 0))  # ses izgarasi citalari
    parca("Izgara", bm, M("IzgaraKoyu", "805438", 0.8))
    bm = bmesh.new()
    add_torus(bm, (0, -0.022, -0.032), 0.019, 0.0045, 16, 6, (90, 0, 0))  # pirinc cerceve halka
    add_lathe(bm, (0, 0, 0), [(0.0155, 0.0), (0.0155, 0.004), (0.012, 0.007), (0.006, 0.0085), (0.0008, 0.009)], 14, cap_alt=True, cap_ust=True)
    parca("Dugme", bm, M("Pirinc", "DBAD52", 0.4))
    o = bpy.data.objects["Dugme"]
    # kubbe orijinde z ekseninde kuruldu: X'te +90 derece (z -> -y, one) dondurulup dugme yerine tasinir (torus koseleri haric)
    me = o.data; n_tor = 16 * 6; R = Matrix.Rotation(math.radians(90), 3, 'X')
    for k, v in enumerate(me.vertices):
        if k >= n_tor: v.co = R @ v.co + Vector((0, -0.021, -0.032))
    me.update()

STATIK = [
    ("k01_raf", "Mob_DuvarRafi", m_raf), ("k02_mtf_duvar_rafi", "Mob_MutfakDuvarRafi", m_mtf_duvar_rafi),
    ("k03_banyo_rafi", "Mob_BanyoRafi", m_banyo_rafi), ("k04_havlu_askisi", "Mob_HavluAskisi", m_havlu_askisi),
    ("k05_camasir_sepeti", "Mob_CamasirSepeti", m_camasir_sepeti), ("k06_bahce_camasir_sepeti", "Mob_BahceCamasirSepeti", m_bahce_camasir_sepeti),
    ("k07_oyuncak_sepeti", "Mob_OyuncakSepeti", m_oyuncak_sepeti), ("k08_camasir_ipi", "Mob_CamasirIpi", m_camasir_ipi),
    ("k09_ortulu_masa", "Mob_OrtuluMasa", m_ortulu_masa), ("k10_davul", "Mob_Davul", m_davul), ("k11_kapi_zili", "Mob_KapiZili", m_kapi_zili),
]
ACILIR = [
    ("k12_kapakli_dolap", "Mob_KapakliDolap", m_kapakli_dolap), ("k13_temizlik_dolabi", "Mob_TemizlikDolabi", m_temizlik_dolabi),
    ("k14_kucuk_dolap", "Mob_KucukDolap", m_kucuk_dolap),
]

sec = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
for tag, ad, fn in STATIK:
    if sec and ad not in sec: continue
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"mob_{tag}.png"))
for tag, ad, fn in ACILIR:
    if sec and ad not in sec: continue
    temizle(); ac = fn(); disa_aktar_hiyerarsi(OUT_DIR, ad); render_kapali_ve_acik(os.path.join(PREV_DIR, f"mob_{tag}.png"), ac)
print("KALAN MOBILYALAR TAMAM")
