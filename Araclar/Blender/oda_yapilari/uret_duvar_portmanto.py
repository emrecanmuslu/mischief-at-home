# -*- coding: utf-8 -*-
"""
Yapi_DuvarPortmanto.fbx — KrdPortmanto.prefab 1-1 olculu duvar askiligi (duvar paneli).
Unity KrdPortmanto ile birebir koordinat uyumu:
  - Kok: z = 0 (zemin), arka yuz y = 0 (duvara yapisik), on -Y (Unity -Z)
  - Panel/Tahta: z = 1.66 m, genislik 0.94 m (+ ince ust raf taci z = 1.74 m)
  - 4 pirinc kanca: x = -0.30, -0.02, +0.15 (sirt cantasi yuvasi bos!), +0.38
  - Sol kancada (-0.30) ayri child: Mont + MontDugme (z = 0.89..1.63 m)
  - Sag kancada (+0.38) ayri child: Semsiye + SemsiyeSap (z = 0.94..1.66 m)
  - Toplam kaplama: ~0.96 x 0.85 m (alttaki Mob_Ayakkabilik ile sifir cakisma!)
"""
import os, sys, math, shutil
import bpy, bmesh
from mathutils import Vector

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
for p in (SCRIPT_DIR, os.path.abspath(os.path.join(SCRIPT_DIR, "..", "dunya2"))):
    if p not in sys.path:
        sys.path.insert(0, p)

from uret_d2_parti1 import temizle, mat, add_box, add_cyl, add_sph, add_tube, parca
from acilir_yardimci import parca_pivot, disa_aktar_hiyerarsi, render_kapali_ve_acik

YAPI_DIR   = SCRIPT_DIR
REVIZE_DIR = os.path.abspath(os.path.join(SCRIPT_DIR, "..", "acilir_mobilyalar_revize"))
os.makedirs(os.path.join(REVIZE_DIR, "onizleme"), exist_ok=True)
os.makedirs(os.path.join(YAPI_DIR, "onizleme"), exist_ok=True)
os.makedirs(os.path.join(YAPI_DIR, "onizleme_acilir"), exist_ok=True)

def m_duvar_portmanto():
    m_ceviz  = mat("Ceviz",     (0.62, 0.42, 0.28), 0.72)
    m_ceviz2 = mat("CevizKoyu", (0.46, 0.30, 0.20), 0.70)
    m_pirinc = mat("Pirinc",    (0.88, 0.70, 0.26), 0.25, 0.85)
    m_mont   = mat("MontKece",  (0.38, 0.46, 0.56), 0.88)
    m_mont2  = mat("MontYaka",  (0.30, 0.37, 0.46), 0.90)
    m_dugme  = mat("Dugme",     (0.24, 0.20, 0.18), 0.45)
    m_sems   = mat("Semsiye",   (0.56, 0.34, 0.46), 0.84)

    # 1. Duvar tahtasi + ince ust dekoratif raf taci (y = 0 duvara yapisik)
    bm = bmesh.new()
    add_box(bm, (0.0, -0.018, 1.66), (0.94, 0.036, 0.145), bevel=0.008)
    # Ince ust raf (sapka / anahtarlik silueti icin; derinlik sadece 9 cm)
    add_box(bm, (0.0, -0.045, 1.742), (0.98, 0.090, 0.024), bevel=0.007)
    # Iki kucuk alt destek konsolu (raf altinda)
    for sx in (-0.38, 0.38):
        add_box(bm, (sx, -0.045, 1.718), (0.028, 0.058, 0.030), bevel=0.004)
    parca("Tahta", bm, m_ceviz)

    # 2. 4 pirinc J-kanca (birebir KrdPortmanto x koordinatlari: -0.30, -0.02, +0.15, +0.38)
    bm = bmesh.new()
    for sx in (-0.30, -0.02, 0.15, 0.38):
        # Rozet taban
        add_cyl(bm, (sx, -0.038, 1.635), 0.016, 0.018, 0.008, 10, (90, 0, 0))
        # J-kanca kivrimi
        pts = [
            Vector((sx, -0.038, 1.635)),
            Vector((sx, -0.072, 1.622)),
            Vector((sx, -0.096, 1.628)),
            Vector((sx, -0.104, 1.652)),
        ]
        add_tube(bm, pts, 0.0075, 8)
        # Kanca ucu pirinc topuz
        add_sph(bm, (sx, -0.104, 1.656), 0.0115, segs=8, rings=6)
    parca("Kancalar", bm, m_pirinc)

    # 3. Sol kancada (-0.30) stilize kece mont (ayri child, alttan z=0.89 m)
    mx = -0.30
    bm = bmesh.new()
    # Ana govde (yumusak pahli, hafif etek acilimli)
    add_box(bm, (mx, -0.105, 1.24), (0.36, 0.115, 0.68), bevel=0.034)
    # Omuz yuvarlatma
    add_cyl(bm, (mx, -0.105, 1.545), 0.056, 0.056, 0.36, 10, (0, 90, 0))
    # Sol & sag kollar (hafif yana sarkik)
    for s in (-1, 1):
        add_cyl(bm, (mx + s * 0.195, -0.102, 1.27), 0.044, 0.052, 0.56, 10, (0, -s * 5.0, 0))
        add_sph(bm, (mx + s * 0.180, -0.102, 1.54), 0.048, segs=8, rings=6)
    # Iki on cep
    for s in (-1, 1):
        add_box(bm, (mx + s * 0.095, -0.160, 1.07), (0.105, 0.018, 0.115), bevel=0.006)
    mont_obj = parca_pivot("Mont", bm, m_mont, pivot=(mx, -0.10, 1.62))

    # Mont yaka + aski halkasi (Mont'un child'i)
    bm_y = bmesh.new()
    add_box(bm_y, (mx, -0.112, 1.585), (0.17, 0.095, 0.070), bevel=0.016)
    # Kancaya gecen asma halkasi
    add_tube(bm_y, [Vector((mx - 0.022, -0.102, 1.605)), Vector((mx, -0.100, 1.648)), Vector((mx + 0.022, -0.102, 1.605))], 0.006, 6)
    parca_pivot("MontYaka", bm_y, m_mont2, pivot=(mx, -0.10, 1.62), parent=mont_obj)

    # 3 dugme (Mont'un child'i)
    bm_d = bmesh.new()
    for sz in (1.44, 1.29, 1.14):
        add_cyl(bm_d, (mx, -0.165, sz), 0.014, 0.014, 0.010, 10, (90, 0, 0))
    parca_pivot("MontDugme", bm_d, m_dugme, pivot=(mx, -0.10, 1.62), parent=mont_obj)

    # 4. Sag kancada (+0.38) kapali semsiye (ayri child, alttan z=0.94 m)
    sx = 0.38
    bm = bmesh.new()
    # Kumas govde (yukaridan asagi daralan konik silindir + yumusak kat)
    add_cyl(bm, (sx, -0.100, 1.285), 0.016, 0.044, 0.54, 12)
    # Kumas kayis seridi (ortada)
    add_cyl(bm, (sx, -0.100, 1.28), 0.036, 0.036, 0.026, 12)
    sems_obj = parca_pivot("Semsiye", bm, m_sems, pivot=(sx, -0.10, 1.63))

    # Ahsap J-sap + alt uc (Semsiye'nin child'i)
    bm_s = bmesh.new()
    # J-kivrimli ahsap sap kancaya asili
    jpts = [
        Vector((sx, -0.100, 1.555)),
        Vector((sx, -0.100, 1.635)),
        Vector((sx + 0.012, -0.100, 1.662)),
        Vector((sx + 0.036, -0.100, 1.662)),
        Vector((sx + 0.048, -0.100, 1.638)),
        Vector((sx + 0.048, -0.100, 1.612)),
    ]
    add_tube(bm_s, jpts, 0.0105, 8)
    # Alt ahsap sivri uc
    add_cyl(bm_s, (sx, -0.100, 0.978), 0.005, 0.013, 0.076, 8)
    parca_pivot("SemsiyeSap", bm_s, m_ceviz2, pivot=(sx, -0.10, 1.63), parent=sems_obj)

    # Pirinc kumas klipsi
    bm_k = bmesh.new()
    add_sph(bm_k, (sx, -0.136, 1.28), 0.009, segs=8, rings=6)
    parca_pivot("SemsiyeKlips", bm_k, m_pirinc, pivot=(sx, -0.10, 1.63), parent=sems_obj)

    return None

temizle()
m_duvar_portmanto()
disa_aktar_hiyerarsi(YAPI_DIR, "Yapi_DuvarPortmanto")
shutil.copy2(
    os.path.join(YAPI_DIR, "Yapi_DuvarPortmanto.fbx"),
    os.path.join(REVIZE_DIR, "Yapi_DuvarPortmanto.fbx"),
)

# 4 acili onizleme al ve 3 yere kaydet
png_ad = "yapi_22_duvar_portmanto.png"
out_p = os.path.join(YAPI_DIR, "onizleme", png_ad)
render_kapali_ve_acik(out_p, ac_fn=None)
shutil.copy2(out_p, os.path.join(YAPI_DIR, "onizleme_acilir", png_ad))
shutil.copy2(out_p, os.path.join(REVIZE_DIR, "onizleme", png_ad))
print("Yapi_DuvarPortmanto.fbx TAMAM!")
