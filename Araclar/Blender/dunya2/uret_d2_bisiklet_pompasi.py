# Dunya 2 — D2_BisikletPompasi (2026-12-28, Seviye 58 "Bisiklet Pompası"): ayakli (yer) bisiklet pompasi.
# Ayri parcalar: Taban (ayaklik), Govde (silindir), Metal (mil, kapak, hortum ucu), Sap (T sap), Kadran (saat yuzu), Ibre, Hortum.
# Yardimcilar ve FBX ayarlari uret_d2_parti1.py ile ayni.
# Calistir: "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python Araclar/Blender/dunya2/uret_d2_bisiklet_pompasi.py
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from uret_d2_parti1 import *

def m_bisiklet_pompasi():
    koyu = mat("Koyu", (0.20, 0.19, 0.21), 0.55)
    # ayaklik: ortada göbek, iki yana ayak basacak tırtıllı pedler
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.026), 0.046, 0.042, 0.052, 16)
    for sx in (-1, 1):
        add_box(bm, (sx * 0.088, 0, 0.012), (0.115, 0.058, 0.024), bevel=0.008)
        for k in range(3): add_box(bm, (sx * (0.052 + k * 0.03), 0, 0.026), (0.008, 0.05, 0.006))
    add_cyl(bm, (0, -0.040, 0.082), 0.036, 0.036, 0.020, 18, (90, 0, 0))   # saat kasası
    parca("Taban", bm, koyu)
    bm = bmesh.new(); add_cyl(bm, (0, 0, 0.235), 0.031, 0.031, 0.37, 18); parca("Govde", bm, mat("Kirm", (0.80, 0.27, 0.23), 0.38, coat=0.3))
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.428), 0.034, 0.030, 0.018, 16)                    # üst kapak
    add_cyl(bm, (0, 0, 0.475), 0.0075, 0.0075, 0.080, 10)                  # mil
    add_torus(bm, (0, -0.051, 0.082), 0.033, 0.004, 18, 6, (90, 0, 0))     # saat çerçevesi
    add_cyl(bm, (0.068, -0.012, 0.365), 0.011, 0.009, 0.034, 10, (0, 0, 0)) # hortum ucu (valf başlığı)
    parca("Metal", bm, mat("Metal", (0.76, 0.78, 0.80), 0.25, 0.85))
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.522), 0.017, 0.017, 0.20, 14, (0, 90, 0))
    for sx in (-1, 1): add_sph(bm, (sx * 0.1, 0, 0.522), 0.0175, segs=12, rings=6)
    parca("Sap", bm, koyu)
    bm = bmesh.new(); add_cyl(bm, (0, -0.0505, 0.082), 0.029, 0.029, 0.003, 18, (90, 0, 0)); parca("Kadran", bm, mat("Krem", (0.96, 0.93, 0.86), 0.7))
    bm = bmesh.new(); add_box(bm, (0.006, -0.0535, 0.088), (0.004, 0.002, 0.024), (0, 25, 0)); add_box(bm, (-0.010, -0.0530, 0.096), (0.016, 0.0015, 0.006)); parca("Ibre", bm, mat("Ibre", (0.84, 0.22, 0.20), 0.5))
    bm = bmesh.new()
    add_tube(bm, [Vector((0.040, 0.0, 0.030)), Vector((0.075, 0.012, 0.030)), Vector((0.090, 0.02, 0.07)), Vector((0.092, 0.02, 0.18)),
                  Vector((0.088, 0.012, 0.28)), Vector((0.078, 0.0, 0.33)), Vector((0.068, -0.012, 0.348))], 0.0075, 8)
    parca("Hortum", bm, koyu)

if __name__ == "__main__":
    temizle(); m_bisiklet_pompasi(); disa_aktar("D2_BisikletPompasi")
    render_4aci(os.path.join(PREV_DIR, "d2_bisiklet_pompasi.png"))
    print("BISIKLET POMPASI TAMAM")
