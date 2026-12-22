# -*- coding: utf-8 -*-
# Duvar askiligi (portmanto) temiz yeniden uretimi (2026-12-22, kullanici: "Seviye 18 askilikta sorun var, modelinde olabilir";
# Seviye 7 de ayni model: KrdPortmanto -> Yapi_DuvarPortmanto). Eski modelin sorunlari ENTEGRASYON.md'de.
# Ayni koordinat sozlesmesi: kok zeminde, arka yuz y = 0 duvarda, on -Y; tahta 1,66 m; kancalar x = -0,30 / -0,02 / +0,15 / +0,38.
# Ayni alt nesne adlari ve hiyerarsi: Tahta, Kancalar, Mont (> MontYaka, MontDugme), Semsiye (> SemsiyeSap, SemsiyeKlips).
# Calistir: blender -b --factory-startup --python Araclar/Blender/mobil3/uret_portmanto.py
import bpy, bmesh, math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import ortak as o_
from ortak import kutu, silindir, kure, torna, boru, simit, kesit_cek, nesne, malz

KX = (-0.30, -0.02, 0.15, 0.38)
CEVIZ = (0.62, 0.42, 0.28); CEVIZ2 = (0.46, 0.30, 0.20); PIRINC = (0.88, 0.70, 0.26)
MONT = (0.38, 0.46, 0.56); MONT2 = (0.30, 0.37, 0.46); DUGME = (0.24, 0.20, 0.18); SEMS = (0.56, 0.34, 0.46)
KANCA_R = 0.0065
# alt J kancanin yolu (x'e gore): duvardan cikar, asagi kivrilir, cukur (besik) y ~ -0.085, z ~ 1.612, ucu yukari kalkar
def kanca_yolu(x):
    return [(x, -0.034, 1.640), (x, -0.050, 1.628), (x, -0.066, 1.6155), (x, -0.084, 1.6105), (x, -0.099, 1.6165), (x, -0.107, 1.630), (x, -0.108, 1.642)]
BESIK_Y, BESIK_Z = -0.084, 1.6105   # cukurun merkez cizgisi (asilan halkalar bunun etrafinda)

def yuvarlak_kesit(cx, cy, z, gx, gy, n=16, kare=0.35):
    """Yuvarlatilmis dikdortgen kesit (superelips): gx/gy yari genislik/derinlik."""
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n; c, s = math.cos(a), math.sin(a)
        e = 2.0 / (2.0 + kare * 4)   # 0.35 -> ~0.59: yumusak kose
        x = math.copysign(abs(c) ** e, c) * gx; y = math.copysign(abs(s) ** e, s) * gy
        pts.append(Vector((cx + x, cy + y, z)))
    return pts

def portmanto():
    m_ceviz = malz("Ceviz", CEVIZ, 0.72); m_ceviz2 = malz("CevizKoyu", CEVIZ2, 0.7); m_pir = malz("Pirinc", PIRINC, 0.3, 0.8)
    m_mont = malz("MontKece", MONT, 0.9); m_mont2 = malz("MontYaka", MONT2, 0.9); m_dug = malz("Dugme", DUGME, 0.45); m_sem = malz("Semsiye", SEMS, 0.85)
    # ---------------- Tahta: pano + ust raf + iki kivrimli konsol + dort ahsap tapa
    bm = bmesh.new()
    kutu(bm, (0, -0.016, 1.66), (0.94, 0.032, 0.14), pah=0.009, kose=2)
    kutu(bm, (0, -0.048, 1.7485), (0.98, 0.096, 0.023), pah=0.008, kose=2)
    for sx in (-0.40, 0.40):     # konsol: ceyrek daire profilli, x'te 2,2 cm kalin
        prof = [(0.0, 1.737), (0.0, 1.676)] + [(-0.068 * math.sin(math.radians(a)), 1.676 + 0.061 * (1 - math.cos(math.radians(a)))) for a in range(15, 91, 15)]
        a_ = [bm.verts.new((sx - 0.011, y - 0.032, z)) for y, z in prof]; b_ = [bm.verts.new((sx + 0.011, y - 0.032, z)) for y, z in prof]
        n = len(prof); bm.faces.new(a_); bm.faces.new(list(reversed(b_)))
        for i in range(n): bm.faces.new((a_[i], b_[i], b_[(i + 1) % n], a_[(i + 1) % n]))
    for sx in (-0.43, 0.43):
        for sz in (1.62, 1.70): kure(bm, (sx, -0.032, sz), 0.009, sc=(1, 0.45, 1), dilim=10, kat=5)
    nesne("Tahta", bm, m_ceviz, aci=50)
    # ---------------- Kancalar: rozet + ust kisa dis + alt J, uclarinda top (kapali)
    bm = bmesh.new()
    for x in KX:
        torna(bm, [(0, 0), (0.018, 0), (0.018, 0.003), (0.014, 0.008), (0, 0.009)], 14, c=(x, -0.032, 1.640), rot=(90, 0, 0))
        boru(bm, [(x, -0.036, 1.649), (x, -0.052, 1.660), (x, -0.063, 1.675), (x, -0.065, 1.688)], 0.0052, 8)
        kure(bm, (x, -0.065, 1.692), 0.0078, dilim=8, kat=5)
        boru(bm, kanca_yolu(x), KANCA_R, 8)
        kure(bm, (x, -0.108, 1.646), 0.0092, dilim=8, kat=5)
    nesne("Kancalar", bm, m_pir)
    # ---------------- Mont: kancadaki askisindan sarkar (pivot eskiyle ayni: (-0.30, -0.10, 1.62))
    mx, my = -0.30, -0.088
    sec = [  # (z, yari genislik, yari derinlik, on/arka kayma)
        (1.586, 0.055, 0.030, 0.0), (1.570, 0.120, 0.042, 0.0), (1.545, 0.168, 0.050, 0.0), (1.48, 0.184, 0.054, -0.002),
        (1.30, 0.182, 0.056, -0.004), (1.10, 0.192, 0.058, -0.004), (0.935, 0.208, 0.060, -0.002), (0.905, 0.204, 0.056, 0.0)]
    bm = bmesh.new()
    kesit_cek(bm, [yuvarlak_kesit(mx, my + d, z, gx, gy, 16) for z, gx, gy, d in sec])
    for s in (-1, 1):   # kollar: omuzdan sarkar, dirsekte hafif one, manset
        yol = [(mx + s * 0.150, my, 1.540), (mx + s * 0.196, my - 0.004, 1.46), (mx + s * 0.214, my - 0.010, 1.24), (mx + s * 0.212, my - 0.014, 1.04), (mx + s * 0.208, my - 0.014, 1.005)]
        boru(bm, yol, [0.050, 0.046, 0.042, 0.039, 0.0], 10)
        boru(bm, [(mx + s * 0.211, my - 0.014, 1.075), (mx + s * 0.210, my - 0.014, 1.035)], 0.0425, 10)   # manset
        kutu(bm, (mx + s * 0.095, my - 0.060, 1.08), (0.11, 0.012, 0.115), pah=0.005, kose=1)          # cep
        kutu(bm, (mx + s * 0.095, my - 0.066, 1.132), (0.118, 0.012, 0.03), pah=0.005, kose=1)         # cep kapagi
    kutu(bm, (mx, my - 0.058, 1.24), (0.022, 0.010, 0.60), pah=0.004, kose=1)                           # on pat (dugmelik)
    mont = nesne("Mont", bm, m_mont, pivot=(mx, -0.10, 1.62))
    # yaka + askı halkasi (besikte kancanin etrafinda; kancaya degmez)
    bm = bmesh.new()
    simit(bm, (mx, my - 0.004, 1.571), 0.058, 0.016, 20, 6)
    for s in (-1, 1): kutu(bm, (mx + s * 0.04, my - 0.045, 1.535), (0.05, 0.012, 0.09), pah=0.006, kose=1, rot=(8, 0, s * 18))   # klapalar
    R_h, r_h = 0.0185, 0.0028
    zc = BESIK_Z + KANCA_R + 0.0008 - (R_h - r_h)
    simit(bm, (mx, BESIK_Y, zc), R_h, r_h, 16, 6, rot=(90, 0, 0))
    boru(bm, [(mx, BESIK_Y, zc - R_h + 0.002), (mx, BESIK_Y, 1.585)], 0.0045, 6)   # halka ile yaka arasi bant
    nesne("MontYaka", bm, m_mont2, pivot=(mx, -0.10, 1.62), ebeveyn=mont)
    bm = bmesh.new()
    for z in (1.44, 1.32, 1.20, 1.08):
        torna(bm, [(0, 0), (0.012, 0), (0.0125, 0.003), (0.009, 0.006), (0, 0.0065)], 12, c=(mx, my - 0.0635, z), rot=(90, 0, 0))
    nesne("MontDugme", bm, m_dug, pivot=(mx, -0.10, 1.62), ebeveyn=mont)
    # ---------------- Semsiye: kapali, sapinin kivrimiyla kancadan asili (pivot eskiyle ayni: (0.38, -0.10, 1.63))
    sx, R_c, r_c = 0.38, 0.019, 0.0085
    ax = sx + R_c                                  # semsiye ekseni (kivrimin bir ucu)
    bm = bmesh.new()
    kesitler = []
    for z, r in ((1.500, 0.010), (1.470, 0.026), (1.40, 0.040), (1.28, 0.046), (1.14, 0.040), (1.03, 0.024), (0.985, 0.009)):
        kesitler.append([Vector((ax + r * (1 + 0.16 * math.cos(8 * 2 * math.pi * i / 16)) * math.cos(2 * math.pi * i / 16),
                                 BESIK_Y + r * (1 + 0.16 * math.cos(8 * 2 * math.pi * i / 16)) * math.sin(2 * math.pi * i / 16), z)) for i in range(16)])
    kesit_cek(bm, kesitler)
    kesit_cek(bm, [[Vector((ax + 0.0475 * math.cos(2 * math.pi * i / 16), BESIK_Y + 0.0475 * math.sin(2 * math.pi * i / 16), z)) for i in range(16)] for z in (1.262, 1.288)])   # kayis
    sems = nesne("Semsiye", bm, m_sem, pivot=(sx, -0.10, 1.63))
    bm = bmesh.new()
    kiv = [(sx + R_c * math.cos(math.radians(a)), BESIK_Y, BESIK_Z + R_c * math.sin(math.radians(a))) for a in range(0, 211, 15)]
    boru(bm, [(ax, BESIK_Y, 1.50), (ax, BESIK_Y, 1.56)] + kiv, [0.0052, 0.0075] + [r_c] * (len(kiv) - 1) + [0.0075], 8)
    kure(bm, kiv[-1], 0.0078, dilim=8, kat=5)
    torna(bm, [(0, 0.935), (0.004, 0.938), (0.0085, 0.975), (0.0092, 0.99), (0, 0.992)], 8, c=(ax, BESIK_Y, 0))   # alt uc (yuksuk)
    nesne("SemsiyeSap", bm, m_ceviz2, pivot=(sx, -0.10, 1.63), ebeveyn=sems)
    bm = bmesh.new(); torna(bm, [(0, 0), (0.0085, 0), (0.008, 0.003), (0, 0.0045)], 10, c=(ax, BESIK_Y - 0.0475, 1.275), rot=(90, 0, 0))
    nesne("SemsiyeKlips", bm, m_pir, pivot=(sx, -0.10, 1.63), ebeveyn=sems)

def eski():
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(o_.BURA, "..", "..", "..", "Assets", "_Oyun", "Modeller", "Esya", "Yapi_DuvarPortmanto.fbx"))
    yeni = [o for o in bpy.data.objects if o not in once and o.type == 'MESH']
    for o in yeni:
        for m in o.data.materials:
            if m: m.use_backface_culling = True    # Unity'deki gibi arka yuz kirpilir: ters normaller gorunur
    return yeni

if __name__ == "__main__":
    UC = ("34", (0.75, -1.0, 0.35)); ON = ("on", (0.0, -1.0, 0.05)); YAKIN = ("yakin", (0.55, -1.0, 0.25))
    o_.temizle(); portmanto(); t = o_.disa_aktar("Yapi_DuvarPortmanto")
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    print("[CAKISMA]", o_.cakisma(objs))
    o_.render(os.path.join(o_.ONIZLEME, "Yapi_DuvarPortmanto"), [UC, ON], uzak_carpan=0.95)
    k = [o for o in objs if o.name in ("Kancalar", "MontYaka", "SemsiyeSap", "Tahta")]
    o_.render(os.path.join(o_.ONIZLEME, "Yapi_DuvarPortmanto"), [YAKIN], odak=k, uzak_carpan=0.45, merkez=Vector((0.25, -0.08, 1.63)))
    o_.temizle(); objs = eski()
    print("[ESKI CAKISMA]", o_.cakisma(objs))
    o_.render(os.path.join(o_.ONIZLEME, "Eski_Yapi_DuvarPortmanto"), [UC, ON], odak=objs, uzak_carpan=0.95)
    o_.render(os.path.join(o_.ONIZLEME, "Eski_Yapi_DuvarPortmanto"), [YAKIN], odak=objs, uzak_carpan=0.45, merkez=Vector((0.25, -0.08, 1.63)))
    o_.temizle(); portmanto(); o_.koleksiyona_al("Yapi_DuvarPortmanto", list(bpy.data.objects))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(o_.BURA, "portmanto.blend"))
    print("[OZET] Yapi_DuvarPortmanto", t)
