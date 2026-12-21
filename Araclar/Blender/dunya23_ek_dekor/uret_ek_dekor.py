import bpy, bmesh, math, os, sys
from mathutils import Vector

D2_DIR = r"c:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\dunya2"
D3_DIR = r"c:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\dunya3"
if D2_DIR not in sys.path:
    sys.path.insert(0, D2_DIR)
import uret_d2_parti1 as u
from uret_d2_parti1 import (
    temizle, mat, parca, add_box, add_cyl, add_sph, add_torus, add_tube, render_4aci
)

PREV_DIR = r"c:\Users\User\Desktop\development\MischiefAtHome\Araclar\Blender\dunya23_ek_dekor\onizleme"
os.makedirs(PREV_DIR, exist_ok=True)
u.PREV_DIR = PREV_DIR

def disa_aktar(hedef_dir, ad):
    yol = os.path.join(hedef_dir, f"{ad}.fbx")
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

# 1. D2_UtuMasasi (Dunya 2 Kiler/Camasir · 1.18 x 0.86 x 0.40 — utu ayrilabilir!)
def m_utu_masasi():
    bm = bmesh.new()
    # X-tipi capraz metal ayaklar + utu koyma metal rafı
    for sy in (-0.11, 0.11):
        add_tube(bm, [Vector((-0.42, sy, 0.0)), Vector((0.36, sy, 0.82))], 0.016, 8)
        add_tube(bm, [Vector(( 0.42, sy, 0.0)), Vector((-0.36, sy, 0.82))], 0.016, 8)
    for sx in (-0.42, 0.42):
        add_cyl(bm, (sx, 0, 0.015), 0.018, 0.018, 0.28, 8, (90,0,0)) # alt kaymaz cubuk
    add_box(bm, (0.58, 0, 0.835), (0.24, 0.30, 0.025), bevel=0.006) # sag utu tepsisi
    parca("Ayaklar", bm, mat("KremMetal",(0.86,0.85,0.82),0.34,0.65))
    # Yumusak kece kilifli utu tablasi (sol ucu yuvarlatilmis burun)
    bm = bmesh.new()
    add_box(bm, (0.04, 0, 0.845), (0.88, 0.36, 0.045), bevel=0.018)
    add_cyl(bm, (-0.40, 0, 0.845), 0.16, 0.16, 0.045, 16) # yuvarlak uc
    parca("TablaKilif", bm, mat("MintCizgili",(0.64,0.84,0.80),0.90))
    # Utu (ayri bagimsiz child mesh — parmakla kaldirilabilir!)
    bm = bmesh.new()
    add_box(bm, (0.56, 0, 0.875), (0.18, 0.11, 0.045), bevel=0.015)
    add_tube(bm, [Vector((0.63,0,0.90)), Vector((0.62,0,0.96)), Vector((0.50,0,0.96)), Vector((0.49,0,0.90))], 0.014, 8)
    parca("Utu", bm, mat("Mercan",(0.90,0.48,0.42),0.36))

# 2. D2_KurutmaAski (Dunya 2 Kiler/Balkon · Katlanir kanatli camasir kurutmaligi · 1.56 x 0.98 x 0.56)
def m_kurutma_aski():
    bm = bmesh.new()
    # Ana cerceve + acik yan kanatlar + X ayaklar
    for sy in (-0.26, 0.26): add_box(bm, (0, sy, 0.86), (0.96, 0.024, 0.024))
    for sx in (-0.48, 0.48): add_box(bm, (sx, 0, 0.86), (0.024, 0.54, 0.024))
    for i in range(6):
        sy = -0.20 + i * 0.08
        add_cyl(bm, (0, sy, 0.86), 0.006, 0.006, 0.94, 6, (0,90,0)) # orta teller
    # Sol ve sag acik kanatlar (hafif yukari egimli)
    for yon in (-1, 1):
        for sy in (-0.25, 0.25):
            add_tube(bm, [Vector((yon*0.48, sy, 0.86)), Vector((yon*0.80, sy, 0.96))], 0.011, 6)
        add_cyl(bm, (yon*0.80, 0, 0.96), 0.011, 0.011, 0.52, 6, (90,0,0))
        for k in (1, 2, 3):
            px = yon * (0.48 + k * 0.08)
            pz = 0.86 + k * 0.025
            add_cyl(bm, (px, 0, pz), 0.005, 0.005, 0.48, 6, (90,0,0))
    # X ayaklar
    for sy in (-0.24, 0.24):
        add_tube(bm, [Vector((-0.40, sy, 0.0)), Vector((0.38, sy, 0.85))], 0.014, 6)
        add_tube(bm, [Vector(( 0.40, sy, 0.0)), Vector((-0.38, sy, 0.85))], 0.014, 6)
    parca("Iskelet", bm, mat("BeyazMetal",(0.94,0.94,0.92),0.32,0.55))
    # Asili 2 yumusak havlu (ayri child mesh — kaldirilabilir!)
    bm = bmesh.new()
    add_box(bm, (-0.18, -0.12, 0.72), (0.28, 0.035, 0.30), bevel=0.012)
    parca("Havlu_Mavi", bm, mat("GokMavi",(0.52,0.76,0.88),0.92))
    bm = bmesh.new()
    add_box(bm, (0.20, 0.12, 0.74), (0.26, 0.035, 0.26), bevel=0.012)
    parca("Havlu_Sari", bm, mat("Hardal",(0.94,0.78,0.38),0.92))

# 3. D3_PlajSemsiyesi (Dunya 3 PlajAvlu · Mavi-beyaz dilimli plaj semsiyesi · 1.85 x 2.15 x 1.85)
def m_plaj_semsiyesi():
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.06), 0.22, 0.20, 0.12, 16) # agirlik tabani
    add_cyl(bm, (0, 0, 1.08), 0.024, 0.022, 2.08, 12) # ahsap direk
    add_sph(bm, (0, 0, 2.14), 0.035, segs=10, rings=6) # tepe topuzu
    parca("Direk", bm, mat("Ahsap",(0.74,0.54,0.34),0.72))
    # 8 dilimli kubbe (4 mavi, 4 krem — temiz koni dilimleri)
    b_m, b_k = bmesh.new(), bmesh.new()
    N = 8
    r_alt, z_alt, z_ust = 0.94, 1.78, 2.12
    def dilimler(target, cift):
        for i in range(N):
            if i % 2 != cift: continue
            a0 = i * 2*math.pi / N
            a1 = (i + 1) * 2*math.pi / N
            v0 = target.verts.new(Vector((0, 0, z_ust)))
            v1 = target.verts.new(Vector((r_alt*math.cos(a0), r_alt*math.sin(a0), z_alt)))
            v2 = target.verts.new(Vector((r_alt*math.cos(a1), r_alt*math.sin(a1), z_alt)))
            # Alt etek (sac) parcasi
            v3 = target.verts.new(Vector((r_alt*math.cos(a0), r_alt*math.sin(a0), z_alt - 0.12)))
            v4 = target.verts.new(Vector((r_alt*math.cos(a1), r_alt*math.sin(a1), z_alt - 0.12)))
            target.faces.new((v0, v1, v2))
            target.faces.new((v1, v3, v4, v2))
    # 8 mm kalin kumas (2026-12-21): tek yuzluydu, alttan/yandan bakinca kubbenin ici gorunmuyordu
    u.kalinlastir(b_m, lambda b: dilimler(b, 0), 0.008, yon=(0,0,1))
    u.kalinlastir(b_k, lambda b: dilimler(b, 1), 0.008, yon=(0,0,1))
    parca("KubbeMavi", b_m, mat("EgeMavi",(0.28,0.62,0.82),0.88), yumusak=False)
    parca("KubbeKrem", b_k, mat("Krem",(0.97,0.95,0.88),0.90), yumusak=False)

# 4. D3_CanSimidiDiregi (Dunya 3 PlajAvlu · Iskele diregi + ayrilabilir kirmizi-beyaz can simidi · 0.62 x 1.38 x 0.36)
def m_can_simidi_diregi():
    bm = bmesh.new()
    add_cyl(bm, (0, 0, 0.68), 0.085, 0.075, 1.36, 12) # kalin ahsap iskele diregi
    add_cyl(bm, (0, 0, 0.04), 0.18, 0.16, 0.08, 14) # taban
    add_cyl(bm, (0, -0.10, 1.12), 0.016, 0.016, 0.10, 8, (90,0,0)) # aski civi
    parca("IskeleDiregi", bm, mat("YipranmisAhsap",(0.66,0.50,0.36),0.84))
    # Halat sarimi
    bm = bmesh.new()
    for sz in (1.22, 1.26, 1.30): add_torus(bm, (0, 0, sz), 0.082, 0.014, 14, 6)
    parca("Halat", bm, mat("Hasir",(0.82,0.68,0.44),0.92))
    # Can simidi (ayri child mesh — kaldirilabilir!)
    bm_b, bm_k = bmesh.new(), bmesh.new()
    add_torus(bm_b, (0, -0.14, 0.88), 0.24, 0.075, 22, 10, (90,0,0))
    for a in (0, 90, 180, 270):
        rad = math.radians(a)
        add_box(bm_k, (0.24*math.cos(rad), -0.14, 0.88 + 0.24*math.sin(rad)), (0.10, 0.16, 0.10), (0, a, 0), bevel=0.015)
    parca("CanSimidi_Beyaz", bm_b, mat("Beyaz",(0.97,0.96,0.94),0.55))
    parca("CanSimidi_Kirmizi", bm_k, mat("Kirmizi",(0.88,0.28,0.24),0.55))

# 5. D3_PorselenVitrin (Dunya 3 YazlikSalon · Ege mavisi camli porselen vitrin · 1.02 x 1.88 x 0.44)
def m_porselen_vitrin():
    bm = bmesh.new()
    add_box(bm, (0, 0, 0.36), (0.96, 0.42, 0.62), bevel=0.014) # alt dolap
    for sx in (-0.45, 0.45): add_box(bm, (sx, 0, 1.26), (0.05, 0.40, 1.18), bevel=0.008) # yan dikmeler
    add_box(bm, (0, 0.185, 1.26), (0.94, 0.03, 1.18)) # arka panel
    add_box(bm, (0, 0, 1.86), (1.04, 0.46, 0.055), bevel=0.012) # ust tac
    for sz in (0.96, 1.32, 1.66): add_box(bm, (0, 0.02, sz), (0.86, 0.34, 0.03)) # 3 raf
    for sx in (-0.40, 0.40):
        for sy in (-0.15, 0.15): add_cyl(bm, (sx, sy, 0.035), 0.026, 0.020, 0.07, 8)
    parca("Govde", bm, mat("EgeMaviPastel",(0.54,0.76,0.84),0.68))
    # Alt kapak panelleri + altin kulplar
    bm = bmesh.new()
    for sx in (-0.22, 0.22): add_box(bm, (sx, -0.215, 0.36), (0.40, 0.02, 0.50), bevel=0.008)
    parca("AltKapaklar", bm, mat("Krem",(0.96,0.93,0.86),0.70))
    bm = bmesh.new()
    for sx in (-0.06, 0.06): add_sph(bm, (sx, -0.235, 0.44), 0.018, segs=8, rings=6)
    parca("Kulplar", bm, mat("Altin",(0.88,0.70,0.26),0.26,0.84))
    # Ince cerceveli vitrin kapak citalari (ici acik gorunur, porselenler net secilir!)
    bm = bmesh.new()
    add_box(bm, (0, -0.19, 1.26), (0.035, 0.025, 1.14)) # orta dikey cita
    for sz in (0.70, 1.26, 1.82): add_box(bm, (0, -0.19, sz), (0.86, 0.025, 0.035)) # yatay citalar
    parca("VitrinCerceve", bm, mat("Krem",(0.96,0.93,0.86),0.70))
    # Raf ici dekoratif porselen tabaklar & vazolar (ayri child mesh)
    bm = bmesh.new()
    for sx in (-0.24, 0.0, 0.24): add_cyl(bm, (sx, 0.08, 1.48), 0.095, 0.095, 0.02, 14, (80,0,0))
    for sx in (-0.22, 0.20): add_cyl(bm, (sx, 0.02, 1.07), 0.068, 0.048, 0.16, 12)
    add_sph(bm, (0.0, 0.02, 1.05), 0.075, (1.0,1.0,1.2), 10, 7) # orta porselen demlik/vazo
    for sx in (-0.22, 0.22): add_cyl(bm, (sx, 0.04, 0.78), 0.055, 0.065, 0.11, 12)
    parca("PorselenSus", bm, mat("Porselen",(0.98,0.98,0.97),0.18,coat=0.75))

EK_DEKORLAR = [
    (D2_DIR, "01_utu_masasi",       "D2_UtuMasasi",       m_utu_masasi),
    (D2_DIR, "02_kurutma_aski",     "D2_KurutmaAski",     m_kurutma_aski),
    (D3_DIR, "03_plaj_semsiyesi",   "D3_PlajSemsiyesi",   m_plaj_semsiyesi),
    (D3_DIR, "04_can_simidi_direk", "D3_CanSimidiDiregi", m_can_simidi_diregi),
    (D3_DIR, "05_porselen_vitrin",  "D3_PorselenVitrin",  m_porselen_vitrin),
]

if __name__ == "__main__":
    for hdir, tag, ad, fn in EK_DEKORLAR:
        temizle(); fn(); disa_aktar(hdir, ad); render_4aci(os.path.join(PREV_DIR, f"ek_{tag}.png"))
    print("5 EK DUNYA 2 & 3 DEKOR FBX TAMAM!")
