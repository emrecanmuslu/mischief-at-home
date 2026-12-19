# Dunya 3 — Parti 2 (8 esya/oyuncak + 4 mobilya = 12 model · ayri-parca + mobil optimize)
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
if DIR not in sys.path: sys.path.insert(0, DIR)
from uret_d3_parti1 import (
    PREV_DIR, temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, disa_aktar, render_4aci
)

# ===== 13. D3_ElAynasi (0.24 x 0.36 x 0.12) =====
def m_el_aynasi():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.015), 0.085, 0.075, 0.030, 16) # ayak
    add_cyl(bm, (0,0,0.095), 0.016, 0.014, 0.14, 12)  # sap
    add_cyl(bm, (0,0,0.245), 0.112, 0.112, 0.026, 20, (90,0,0)) # cerceve
    parca("Cerceve", bm, mat("Altin",(0.88,0.68,0.28),0.32,0.75))
    bm = bmesh.new()
    add_cyl(bm, (0,-0.014,0.245), 0.094, 0.094, 0.008, 20, (90,0,0))
    parca("Ayna", bm, mat("Cam",(0.76,0.90,0.96),0.08,coat=0.95))

# ===== 14. D3_GolgeLambasi (0.22 x 0.42 x 0.22) =====
def m_golge_lambasi():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.018), 0.095, 0.082, 0.036, 18)
    add_cyl(bm, (0,0,0.16), 0.015, 0.013, 0.25, 12)
    parca("Govde", bm, mat("Ahsap",(0.66,0.46,0.28),0.74))
    bm = bmesh.new()
    add_cyl(bm, (0,-0.025,0.32), 0.092, 0.056, 0.145, 18, (-75,0,0))
    parca("Baslik", bm, mat("Turkuaz",(0.32,0.68,0.74),0.45))
    bm = bmesh.new()
    add_sph(bm, (0,-0.068,0.305), 0.046, segs=12, rings=8)
    parca("Ampul", bm, mat("Isik",(0.99,0.92,0.62),0.15,coat=0.8))

# ===== 15. D3_PelusTavsan (0.16 x 0.26 x 0.14) =====
def m_pelus_tavsan():
    bm = bmesh.new()
    add_sph(bm, (0,0,0.068), 0.056, (0.95,0.88,1.12), 14, 8) # govde
    add_sph(bm, (0,-0.005,0.150), 0.048, (1.0,0.95,0.95), 14, 8) # kafa
    for sx in (-1,1):
        add_sph(bm, (sx*0.024,0.004,0.222), 0.020, (0.75,0.48,2.2), 10, 6, (0,sx*-12,0)) # uzun kulak
        add_sph(bm, (sx*0.052,-0.014,0.082), 0.018, (0.9,1.1,0.8), 8, 6) # kol
        add_sph(bm, (sx*0.034,-0.032,0.022), 0.022, (0.85,1.25,0.72), 8, 6) # ayak
    add_sph(bm, (0,0.056,0.040), 0.020, segs=8, rings=6) # kuyruk
    parca("Govde", bm, mat("Krem",(0.96,0.92,0.84),0.92))
    bm = bmesh.new()
    for sx in (-1,1): add_sph(bm, (sx*0.024,-0.004,0.220), 0.012, (0.65,0.35,1.7), 8, 5, (0,sx*-12,0))
    add_sph(bm, (0,-0.051,0.146), 0.009, (1.2,0.8,0.8), 8, 5)
    parca("Pembe", bm, mat("Pembe",(0.94,0.62,0.66),0.88))
    bm = bmesh.new()
    for sx in (-0.018,0.018): add_sph(bm, (sx,-0.044,0.160), 0.007, segs=6, rings=5)
    parca("Goz", bm, mat("Koyu",(0.15,0.14,0.16),0.25))

# ===== 16. D3_PelusBalina (0.24 x 0.16 x 0.18) =====
def m_pelus_balina():
    bm = bmesh.new()
    add_sph(bm, (0,-0.01,0.072), 0.080, (1.10,1.35,0.82), 16, 10) # govde
    for sx in (-1,1): add_sph(bm, (sx*0.092,-0.015,0.046), 0.030, (1.2,0.65,0.32), 8, 5, (0,sx*18,sx*-22)) # yuzgec
    add_sph(bm, (0,0.112,0.078), 0.032, (0.55,0.95,0.45), 8, 5, (28,0,0)) # kuyruk sapi
    for sx in (-1,1): add_sph(bm, (sx*0.038,0.132,0.092), 0.028, (1.2,0.65,0.25), 8, 5, (15,0,sx*25)) # kuyruk kanadi
    parca("Govde", bm, mat("Mavi",(0.32,0.58,0.82),0.88))
    bm = bmesh.new()
    add_sph(bm, (0,-0.02,0.044), 0.068, (1.02,1.22,0.52), 14, 8)
    parca("Karin", bm, mat("Krem",(0.96,0.94,0.88),0.90))
    bm = bmesh.new()
    for sx in (-0.056,0.056): add_sph(bm, (sx,-0.088,0.076), 0.010, segs=8, rings=5)
    parca("Goz", bm, mat("Koyu",(0.14,0.14,0.16),0.25))
    bm = bmesh.new()
    for sx in (-1,1):
        add_tube(bm, [Vector((0,-0.02,0.132)), Vector((sx*0.014,-0.02,0.158)), Vector((sx*0.034,-0.02,0.150))], 0.006, 6)
    parca("Su", bm, mat("Turkuaz",(0.62,0.88,0.96),0.25,coat=0.6))

# ===== 17. D3_PlastikTekne (0.22 x 0.16 x 0.12) =====
def m_plastik_tekne():
    # Tek parca sukunetli tekne govdesi (kictan sivri buruna loft)
    bm = bmesh.new()
    # (y, half_w_bottom, half_w_top, z_bottom, z_top)
    kesitler = [
        ( 0.105, 0.042, 0.056, 0.004, 0.052), # kic
        ( 0.045, 0.050, 0.064, 0.000, 0.054), # orta-arka
        (-0.025, 0.046, 0.062, 0.000, 0.058), # orta-on
        (-0.082, 0.024, 0.038, 0.008, 0.066), # burun yakini
        (-0.118, 0.002, 0.004, 0.022, 0.074), # sivri burun ucu
    ]
    rings = []
    for y, wb, wt, zb, zt in kesitler:
        # 6 noktalik yuvarlak omurga profili (sag ust -> sag alt -> omurga -> sol alt -> sol ust -> guverte ortasi)
        pts = [
            Vector(( wt, y, zt)),
            Vector(( wb, y, zb + 0.010)),
            Vector(( 0.0, y, zb)),
            Vector((-wb, y, zb + 0.010)),
            Vector((-wt, y, zt)),
        ]
        rings.append([bm.verts.new(p) for p in pts])
    for i in range(len(rings) - 1):
        for k in range(4):
            bm.faces.new((rings[i][k], rings[i+1][k], rings[i+1][k+1], rings[i][k+1]))
        # Guverte ust kapagi
        bm.faces.new((rings[i][4], rings[i+1][4], rings[i+1][0], rings[i][0]))
    bm.faces.new(list(reversed(rings[0]))) # kic aynasi
    bm.faces.new(rings[-1]) # burun ucu
    parca("Govde", bm, mat("Kirm",(0.86,0.26,0.22),0.34,coat=0.35))
    # Beyaz kupeşte (yan şerit) + kamara
    bm = bmesh.new()
    add_box(bm, (0, 0.018, 0.084), (0.076, 0.092, 0.054), bevel=0.012)
    add_box(bm, (0, 0.018, 0.113), (0.084, 0.100, 0.010), bevel=0.004) # kamara catisi
    parca("Kamara", bm, mat("Krem",(0.98,0.96,0.91),0.34,coat=0.35))
    # Sari-kirmizi baca
    bm = bmesh.new()
    add_cyl(bm, (0, 0.032, 0.138), 0.017, 0.015, 0.048, 14)
    add_torus(bm, (0, 0.032, 0.156), 0.016, 0.004, 14, 6)
    parca("Baca", bm, mat("Sari",(0.95,0.74,0.20),0.36))
    # On + yan kopru camlari + can simidi
    bm = bmesh.new()
    add_box(bm, (0, -0.029, 0.088), (0.052, 0.006, 0.022))
    for sx in (-0.039, 0.039): add_box(bm, (sx, 0.016, 0.088), (0.006, 0.056, 0.020))
    parca("Cam", bm, mat("Turkuaz",(0.38,0.76,0.88),0.12,coat=0.85), yumusak=False)
    bm = bmesh.new()
    for sx in (-0.044, 0.044): add_torus(bm, (sx, 0.048, 0.068), 0.016, 0.0055, 14, 6, (0,90,0))
    parca("Simit", bm, mat("Turuncu",(0.96,0.44,0.18),0.40))

# ===== 18. D3_PlajCantasi (0.42 x 0.32 x 0.20) =====
def m_plaj_cantasi():
    bm = bmesh.new()
    add_box(bm, (0,0,0.135), (0.38,0.18,0.26), bevel=0.032)
    parca("Govde", bm, mat("Hasir",(0.88,0.78,0.58),0.88))
    bm = bmesh.new()
    add_box(bm, (0,0,0.135), (0.388,0.186,0.072), bevel=0.020)
    parca("Serit", bm, mat("Turkuaz",(0.28,0.68,0.76),0.82))
    bm = bmesh.new()
    for sy in (-0.062, 0.062):
        pts = [Vector((-0.095,sy,0.255)), Vector((-0.085,sy,0.325)), Vector((0,sy,0.355)), Vector((0.085,sy,0.325)), Vector((0.095,sy,0.255))]
        add_tube(bm, pts, 0.011, 8)
    parca("Sap", bm, mat("Krem",(0.96,0.93,0.86),0.85))
    bm = bmesh.new(); add_box(bm, (0,0,0.266), (0.32,0.016,0.012)); add_sph(bm, (0.16,0,0.266), 0.015, segs=8, rings=6); parca("Fermuar", bm, mat("Altin",(0.90,0.72,0.24),0.32,0.8))

# ===== 19. D3_DenizKabugu (0.14 x 0.12 x 0.14) =====
def m_deniz_kabugu():
    # Gercek parametrik oluklu tarak (scallop) deniz kabugu (tek parca akici mesh)
    bm = bmesh.new()
    nu, nv = 28, 10  # nu: yelpaze acisi boyunca, nv: menteseden kenara
    ribs = 9
    top_grid, bot_grid = [], []
    for iv in range(nv + 1):
        v = iv / nv  # 0=mentese, 1=dis kenar
        r = 0.012 + v * 0.066
        # Kubbe yuksekligi (ortada kabarik, kenarda iner)
        dome = 0.028 * math.sin(v * math.pi * 0.88)
        t_row, b_row = [], []
        for iu in range(nu + 1):
            u = (iu / nu) * 2.0 - 1.0  # -1..+1
            ang = u * math.radians(68.0)
            # 9 adet oluklu dalga (kenara dogru derinlesir)
            flute = math.cos(u * ribs * math.pi)
            r_eff = r + 0.0045 * (v ** 1.3) * flute
            x = r_eff * math.sin(ang)
            y = 0.042 - r_eff * math.cos(ang)
            arch = math.cos(u * math.pi * 0.45)
            z_top = 0.012 + dome * arch + 0.0042 * v * (0.5 + 0.5 * flute) * arch
            z_bot = max(0.002, z_top - (0.009 - 0.004 * v))
            t_row.append(bm.verts.new(Vector((x, y, z_top))))
            b_row.append(bm.verts.new(Vector((x, y, z_bot))))
        top_grid.append(t_row)
        bot_grid.append(b_row)
    for iv in range(nv):
        for iu in range(nu):
            bm.faces.new((top_grid[iv][iu], top_grid[iv+1][iu], top_grid[iv+1][iu+1], top_grid[iv][iu+1]))
            bm.faces.new((bot_grid[iv][iu], bot_grid[iv][iu+1], bot_grid[iv+1][iu+1], bot_grid[iv+1][iu]))
    # Dis kenar, mentese ve yan duvarlari kapat
    for iu in range(nu):
        bm.faces.new((top_grid[nv][iu], bot_grid[nv][iu], bot_grid[nv][iu+1], top_grid[nv][iu+1]))
        bm.faces.new((top_grid[0][iu], top_grid[0][iu+1], bot_grid[0][iu+1], bot_grid[0][iu]))
    for iv in range(nv):
        bm.faces.new((top_grid[iv][0], bot_grid[iv][0], bot_grid[iv+1][0], top_grid[iv+1][0]))
        bm.faces.new((top_grid[iv][nu], top_grid[iv+1][nu], bot_grid[iv+1][nu], bot_grid[iv][nu]))
    # Mentese yan kulakciklari (klasik tarak kabugu silueti)
    for sx in (-1, 1):
        add_box(bm, (sx*0.022, 0.036, 0.011), (0.024, 0.014, 0.008), (0, 0, sx*14), bevel=0.003)
    parca("Kabuk", bm, mat("Mercan",(0.95,0.72,0.64),0.36,coat=0.45))
    # Ic sedef parlakligi + minik inci
    bm = bmesh.new()
    add_sph(bm, (0, 0.004, 0.012), 0.013, segs=12, rings=8)
    parca("Inci", bm, mat("Inci",(0.99,0.97,0.92),0.12,coat=0.95))

# ===== 20. D3_GunesSapkasi (0.36 x 0.14 x 0.36) =====
def m_gunes_sapkasi():
    bm = bmesh.new()
    add_cyl(bm, (0,0,0.016), 0.185, 0.175, 0.018, 22) # genis kenar
    add_sph(bm, (0,0,0.068), 0.095, (1.0,1.0,0.78), 18, 10) # kubbe tepe
    parca("Hasir", bm, mat("Hasir",(0.90,0.78,0.52),0.88))
    bm = bmesh.new()
    add_torus(bm, (0,0,0.034), 0.096, 0.011, 20, 6)
    for sx in (-1,1): add_sph(bm, (sx*0.032,-0.105,0.034), 0.022, (1.3,0.45,0.75), 8, 5, (0,0,sx*18))
    parca("Kurdele", bm, mat("Turkuaz",(0.28,0.68,0.76),0.75))

# ===== 21. D3_UyuyanBuyukanne (0.95 x 1.10 x 0.95) =====
def m_uyuyan_buyukanne():
    # Sallanan ahsap koltuk
    bm = bmesh.new()
    for sx in (-0.34, 0.34):
        pts = [Vector((sx,-0.44,0.09)), Vector((sx,-0.22,0.02)), Vector((sx,0,0.01)), Vector((sx,0.22,0.02)), Vector((sx,0.44,0.09))]
        add_tube(bm, pts, 0.024, 8) # sallanan kizak
        add_box(bm, (sx,-0.26,0.26), (0.045,0.045,0.44)) # on ayak
        add_box(bm, (sx,0.24,0.52), (0.045,0.045,0.92), (10,0,0)) # arka direk
        add_box(bm, (sx,-0.02,0.58), (0.06,0.54,0.04)) # kolcak
    add_box(bm, (0,0,0.36), (0.68,0.58,0.06)) # oturma
    add_box(bm, (0,0.28,0.74), (0.64,0.05,0.56), (12,0,0)) # sirtlik
    parca("Koltuk", bm, mat("Ceviz",(0.54,0.34,0.20),0.74), yumusak=False)
    # Buyukanne etek + hirka (sicak lavanta/gul)
    bm = bmesh.new()
    add_sph(bm, (0,-0.04,0.46), 0.24, (1.05,1.15,0.68), 14, 8) # kucak/etek
    for sx in (-0.11,0.11): add_cyl(bm, (sx,-0.30,0.26), 0.055, 0.065, 0.36, 10, (14,0,0))
    parca("Etek", bm, mat("Lavanta",(0.56,0.46,0.68),0.90))
    bm = bmesh.new()
    add_sph(bm, (0,0.08,0.68), 0.21, (1.05,0.85,1.10), 14, 8) # hirka govde
    for sx in (-1,1): add_cyl(bm, (sx*0.21,-0.04,0.64), 0.052, 0.046, 0.30, 10, (68,0,sx*-22))
    parca("Hirka", bm, mat("Gul",(0.86,0.52,0.56),0.90))
    # Bas + beyaz topuz + gozluk
    bm = bmesh.new(); add_sph(bm, (0,0.02,0.95), 0.125, (0.95,1.0,1.02), 14, 9, (18,0,0)); parca("Bas", bm, mat("Ten",(0.96,0.82,0.72),0.78))
    bm = bmesh.new()
    add_sph(bm, (0,0.05,0.99), 0.130, (1.02,0.98,0.88), 14, 8)
    add_sph(bm, (0,0.11,1.10), 0.068, segs=12, rings=8) # topuz
    parca("Sac", bm, mat("Beyaz",(0.94,0.93,0.92),0.85))
    bm = bmesh.new()
    for sx in (-0.045,0.045): add_torus(bm, (sx,-0.105,0.94), 0.028, 0.005, 12, 5, (75,0,0))
    parca("Gozluk", bm, mat("Altin",(0.90,0.72,0.24),0.28,0.8))

# ===== 22. D3_Sezlong (0.75 x 0.55 x 1.75) =====
def m_sezlong():
    bm = bmesh.new()
    for sx in (-0.34, 0.34):
        add_box(bm, (sx,-0.25,0.26), (0.05,1.15,0.05))
        add_box(bm, (sx,0.54,0.44), (0.05,0.62,0.05), (34,0,0))
        for sy in (-0.75, 0.25): add_box(bm, (sx,sy,0.13), (0.05,0.05,0.26))
        add_box(bm, (sx,0.72,0.275), (0.05,0.05,0.55))
    parca("Iskelet", bm, mat("Ahsap",(0.74,0.56,0.36),0.78), yumusak=False)
    bm = bmesh.new()
    add_box(bm, (0,-0.25,0.31), (0.64,1.12,0.06), bevel=0.02)
    add_box(bm, (0,0.52,0.48), (0.64,0.60,0.06), (34,0,0), bevel=0.02)
    parca("Minder", bm, mat("Turkuaz",(0.30,0.66,0.78),0.88))
    bm = bmesh.new()
    add_sph(bm, (0,0.68,0.63), 0.18, (1.45,0.55,0.42), 12, 7, (34,0,0))
    parca("Yastik", bm, mat("Krem",(0.98,0.96,0.90),0.90))

# ===== 23. D3_Ranza (1.05 x 1.75 x 2.00) =====
def m_ranza():
    bm = bmesh.new()
    for sx in (-0.49, 0.49):
        for sy in (-0.96, 0.96): add_box(bm, (sx,sy,0.875), (0.07,0.07,1.75)) # 4 dikme
    for z in (0.30, 1.24):
        add_box(bm, (0,0,z), (1.02,1.96,0.12)) # 2 baza
    # Ust kat korkuluk
    for sx in (-0.49, 0.49): add_box(bm, (sx,0,1.56), (0.04,1.92,0.05))
    add_box(bm, (0,0.96,1.56), (0.98,0.04,0.05))
    add_box(bm, (0,-0.96,1.56), (0.98,0.04,0.05))
    # On tarafta merdiven
    for sx in (-0.36, -0.04): add_box(bm, (sx,-0.98,0.80), (0.04,0.04,1.54))
    for sz in (0.34, 0.66, 0.98, 1.30): add_box(bm, (-0.20,-0.98,sz), (0.32,0.035,0.035))
    parca("Iskelet", bm, mat("Ahsap",(0.72,0.54,0.34),0.78), yumusak=False)
    bm = bmesh.new()
    for z in (0.44, 1.38): add_box(bm, (0,0,z), (0.92,1.86,0.16), bevel=0.03)
    parca("Silte", bm, mat("Krem",(0.98,0.96,0.90),0.90))
    bm = bmesh.new()
    add_box(bm, (0,-0.22,0.48), (0.96,1.32,0.18), bevel=0.035)
    add_box(bm, (0,-0.22,1.42), (0.96,1.32,0.18), bevel=0.035)
    parca("Yorgan", bm, mat("Mavi",(0.38,0.66,0.80),0.90))
    bm = bmesh.new()
    for z in (0.58, 1.52): add_sph(bm, (0,0.68,z), 0.24, (1.45,0.65,0.34), 10, 6, (-15,0,0))
    parca("Yastik", bm, mat("Mercan",(0.92,0.56,0.48),0.92))

# ===== 24. D3_Hamak (2.10 x 0.95 x 0.85) =====
def m_hamak():
    bm = bmesh.new()
    add_box(bm, (0,0,0.045), (1.76,0.10,0.08)) # alt kiris
    for sx in (-0.86, 0.86):
        add_box(bm, (sx,0,0.045), (0.10,0.84,0.08)) # enine ayak
        add_box(bm, (sx*1.08,0,0.46), (0.08,0.08,0.92), (0, sx*22, 0)) # egik direk
    parca("Iskelet", bm, mat("Ahsap",(0.66,0.46,0.28),0.78), yumusak=False)
    # Kavisli hamak bezi (ucgen/quad serit)
    bm = bmesh.new()
    segs = 12
    w_mid = 0.36
    rows = []
    for i in range(segs + 1):
        t = i / segs # 0..1
        x = -0.82 + t * 1.64
        sag = 0.34 * math.sin(t * math.pi)
        z = 0.78 - sag
        hw = 0.08 + (w_mid - 0.08) * math.sin(t * math.pi)
        rows.append([bm.verts.new(Vector((x, -hw, z))), bm.verts.new(Vector((x, 0, z - 0.05*math.sin(t*math.pi)))), bm.verts.new(Vector((x, hw, z)))])
    for i in range(segs):
        for j in range(2):
            bm.faces.new((rows[i][j], rows[i+1][j], rows[i+1][j+1], rows[i][j+1]))
    # Kalinlik vermek icin solidify yerine alt yuzey (0.012 offset)
    rows2 = [[bm.verts.new(v.co + Vector((0,0,-0.015))) for v in r] for r in rows]
    for i in range(segs):
        for j in range(2):
            bm.faces.new((rows2[i][j], rows2[i][j+1], rows2[i+1][j+1], rows2[i+1][j]))
    parca("Kumas", bm, mat("Mercan",(0.88,0.46,0.38),0.90))
    bm = bmesh.new()
    for sx in (-1,1): add_tube(bm, [Vector((sx*1.04,0,0.86)), Vector((sx*0.82,0,0.78))], 0.012, 6)
    parca("Halat", bm, mat("Krem",(0.94,0.90,0.80),0.88))
    bm = bmesh.new(); add_sph(bm, (-0.52,0,0.62), 0.16, (0.85,1.25,0.45), 10, 6, (0,24,0)); parca("Yastik", bm, mat("Turkuaz",(0.36,0.72,0.78),0.90))

PARTI2 = [
    ("13_el_aynasi","D3_ElAynasi",m_el_aynasi), ("14_golge_lambasi","D3_GolgeLambasi",m_golge_lambasi),
    ("15_pelus_tavsan","D3_PelusTavsan",m_pelus_tavsan), ("16_pelus_balina","D3_PelusBalina",m_pelus_balina),
    ("17_plastik_tekne","D3_PlastikTekne",m_plastik_tekne), ("18_plaj_cantasi","D3_PlajCantasi",m_plaj_cantasi),
    ("19_deniz_kabugu","D3_DenizKabugu",m_deniz_kabugu), ("20_gunes_sapkasi","D3_GunesSapkasi",m_gunes_sapkasi),
    # 21 D3_UyuyanBuyukanne ayri script ile uretilir: uret_d3_buyukanne.py (Anne_kaynak.blend tabanli)
    ("22_sezlong","D3_Sezlong",m_sezlong),
    ("23_ranza","D3_Ranza",m_ranza), ("24_hamak","D3_Hamak",m_hamak),
]
for tag, ad, fn in PARTI2:
    temizle(); fn(); disa_aktar(ad); render_4aci(os.path.join(PREV_DIR, f"d3_{tag}.png"))
print("D3 PARTI 2 (12 MODEL · AYRI PARCA + OPTIMIZE) TAMAM!")
