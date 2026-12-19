# Dunya 2 & Dunya 3 Cocuk Kaza Izleri (8 yeni kemik-pivotlu FBX + 4 aci onizleme — revize v2)
# Kullanim: blender -b Araclar/Blender/cocuk/Cocuk_kaynak.blend -P Araclar/Blender/kaza_izi/uret_d23.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Euler

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path:
    sys.path.insert(0, SCRIPT_DIR)

import uret as base
from uret import cocuk_hazirla, kemik_pos, make_mat, export_fbx, render_4aci

PREV_DIR = os.path.join(SCRIPT_DIR, "onizleme")
os.makedirs(PREV_DIR, exist_ok=True)

def temizle_ek():
    for o in list(bpy.data.objects):
        if o.name.startswith("KZ_"):
            bpy.data.objects.remove(o, do_unlink=True)
    for o in list(bpy.data.objects):
        if o.type in ('CAMERA', 'LIGHT') and o.name in ('Cam', 'L', 'L.001', 'L.002'):
            bpy.data.objects.remove(o, do_unlink=True)

def yeni_mesh(ad, bm, mat, smooth=True):
    m = bpy.data.meshes.new(ad)
    bm.to_mesh(m); bm.free()
    for p in m.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(ad, m)
    bpy.context.scene.collection.objects.link(o)
    o.data.materials.append(mat)
    return o

def add_cyl(bm, pos, r1, r2, h, segs=16, rot=(0,0,0)):
    res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=segs, radius1=r1, radius2=r2, depth=h)
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bmesh.ops.transform(bm, matrix=M, verts=res['verts'])
    bmesh.ops.translate(bm, vec=Vector(pos), verts=res['verts'])

def add_hollow_cyl(bm, pos, r_out, r_in, h, segs=24, rot=(0,0,0)):
    """Duz kenarli ici bos silindirik rulo (koli bandi gibi)."""
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    o_bot, o_top, i_bot, i_top = [], [], [], []
    for k in range(segs):
        a = 2*math.pi*k/segs; ca, sa = math.cos(a), math.sin(a)
        o_bot.append(bm.verts.new(M @ Vector((r_out*ca, r_out*sa, -h*0.5)) + Vector(pos)))
        o_top.append(bm.verts.new(M @ Vector((r_out*ca, r_out*sa,  h*0.5)) + Vector(pos)))
        i_bot.append(bm.verts.new(M @ Vector((r_in*ca,  r_in*sa,  -h*0.5)) + Vector(pos)))
        i_top.append(bm.verts.new(M @ Vector((r_in*ca,  r_in*sa,   h*0.5)) + Vector(pos)))
    for k in range(segs):
        kn = (k+1)%segs
        bm.faces.new((o_bot[k], o_bot[kn], o_top[kn], o_top[k]))
        bm.faces.new((i_bot[kn], i_bot[k], i_top[k], i_top[kn]))
        bm.faces.new((o_top[k], o_top[kn], i_top[kn], i_top[k]))
        bm.faces.new((i_bot[k], i_bot[kn], o_bot[kn], o_bot[k]))

def add_sph(bm, pos, r, scale=(1,1,1), segs=12, rings=8, rot=(0,0,0)):
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=r)
    for v in res['verts']:
        v.co.x *= scale[0]; v.co.y *= scale[1]; v.co.z *= scale[2]
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bmesh.ops.transform(bm, matrix=M, verts=res['verts'])
    bmesh.ops.translate(bm, vec=Vector(pos), verts=res['verts'])

def add_box(bm, pos, size, rot=(0,0,0)):
    res = bmesh.ops.create_cube(bm, size=1.0)
    for v in res['verts']:
        v.co.x *= size[0]; v.co.y *= size[1]; v.co.z *= size[2]
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bmesh.ops.transform(bm, matrix=M, verts=res['verts'])
    bmesh.ops.translate(bm, vec=Vector(pos), verts=res['verts'])

def add_torus(bm, pos, R, r, maj=22, min_s=8, rot=(0,0,0)):
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    rings = []
    for i in range(maj):
        a = 2*math.pi*i/maj; ca, sa = math.cos(a), math.sin(a)
        ring = []
        for j in range(min_s):
            b = 2*math.pi*j/min_s; cb, sb = math.cos(b), math.sin(b)
            p = Vector(((R + r*cb)*ca, (R + r*cb)*sa, r*sb))
            ring.append(bm.verts.new(M @ p + Vector(pos)))
        rings.append(ring)
    for i in range(maj):
        r1, r2 = rings[i], rings[(i+1)%maj]
        for j in range(min_s):
            bm.faces.new((r1[j], r2[j], r2[(j+1)%min_s], r1[(j+1)%min_s]))

def add_tube(bm, pts, r, segs=8):
    rings = []
    for idx, p in enumerate(pts):
        if idx == 0: t = (pts[1]-pts[0]).normalized()
        elif idx == len(pts)-1: t = (pts[-1]-pts[-2]).normalized()
        else: t = (pts[idx+1]-pts[idx-1]).normalized()
        up = Vector((0,0,1)) if abs(t.z) < 0.9 else Vector((1,0,0))
        n1 = t.cross(up).normalized(); n2 = t.cross(n1).normalized()
        ring = [bm.verts.new(p + (n1*math.cos(2*math.pi*k/segs) + n2*math.sin(2*math.pi*k/segs))*r) for k in range(segs)]
        rings.append(ring)
    for i in range(len(rings)-1):
        for k in range(segs):
            bm.faces.new((rings[i][k], rings[i][(k+1)%segs], rings[i+1][(k+1)%segs], rings[i+1][k]))

cocuk_hazirla()
P_HEAD  = kemik_pos('Head')
P_SPINE = kemik_pos('Spine2')
P_HAND  = kemik_pos('RightHand')

# 1. Kaza_D2_BoyaKovasi_Bas (Head) — Metal boya kovasi + kova yuzeyine yapisik parlak kirmizi boya akintilari!
def k_boya_kovasi():
    c = P_HEAD + Vector((0.0, 0.01, 0.205))
    rot = (-10, 8, 0)
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bm_k = bmesh.new()
    add_cyl(bm_k, c, 0.135, 0.115, 0.19, 20, rot)
    add_torus(bm_k, c + M @ Vector((0, 0, -0.088)), 0.138, 0.010, 20, 6, rot)
    # Metal tel kulp
    add_torus(bm_k, c + Vector((0.0, -0.07, -0.01)), 0.136, 0.0045, 20, 6, (50, 8, 0))
    o1 = yeni_mesh("KZ_Kova", bm_k, make_mat("MetalKova", (0.76, 0.78, 0.82), 0.28, 0.84))
    # Kova agiz kenarini saran parlak kirmizi boya + kova disina yapisik ince yukari/asagi sizintilar (havada sarkan cubuk YOK!)
    bm_b = bmesh.new()
    add_torus(bm_b, c + M @ Vector((0, 0, -0.082)), 0.139, 0.011, 22, 7, rot)
    # Kova dis yuzeyine yapismis boya lekeleri (kovanin ustunde akan boya hissi)
    for ang, h_len in [(-115, 0.055), (-70, 0.085), (-25, 0.045), (30, 0.065), (145, 0.050)]:
        rad = math.radians(ang)
        r_mid = 0.134
        p_bot = c + M @ Vector((r_mid*math.cos(rad), r_mid*math.sin(rad), -0.082))
        p_top = c + M @ Vector(((r_mid-0.008)*math.cos(rad), (r_mid-0.008)*math.sin(rad), -0.082 + h_len))
        add_tube(bm_b, [p_bot, p_top], 0.012, 7)
        add_sph(bm_b, p_top, 0.013, (1,1,1), 8, 6)
    # Kova tepesinde kucuk kirmizi boya sicramasi
    add_sph(bm_b, c + M @ Vector((0.03, -0.03, 0.095)), 0.038, (1.2, 0.9, 0.18), 10, 6, rot)
    o2 = yeni_mesh("KZ_Boya", bm_b, make_mat("KirmiziBoya", (0.88, 0.16, 0.14), 0.15, coat=0.90))
    return [o1, o2], P_HEAD, "Kaza_D2_BoyaKovasi_Bas.fbx", "kaza_d2_01_boya_kovasi.png"

# 2. Kaza_D2_PatlakSimit_Bel (Spine2) — Bele gecmis turkuaz sisme simit + temiz sari halka seritler + kirmizi X tamir yamasi + hava supabi!
def k_patlak_simit():
    c = P_SPINE + Vector((0.0, 0.0, 0.02))
    rot = (10, -8, 0)
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bm_s = bmesh.new()
    add_torus(bm_s, c, 0.188, 0.052, 24, 10, rot)
    o1 = yeni_mesh("KZ_Simit", bm_s, make_mat("TurkuazSimit", (0.28, 0.74, 0.86), 0.32, coat=0.50))
    # Simit borusunu tam saran 4 ince sari halka seridi
    bm_y = bmesh.new()
    for ang in (20, 110, 200, 290):
        rad = math.radians(ang)
        p_ring = c + M @ Vector((0.188*math.cos(rad), 0.188*math.sin(rad), 0))
        add_torus(bm_y, p_ring, 0.0535, 0.008, 14, 6, (90, 0, ang))
    o2 = yeni_mesh("KZ_Serit", bm_y, make_mat("SariSerit", (0.96, 0.80, 0.24), 0.42))
    # Onde ustte kirmizi X seklinde tamir yamasi (patlak simit oldugunu hemen anlatir!) + beyaz supap
    bm_p = bmesh.new()
    pp = c + M @ Vector((0.08, -0.185, 0.052))
    add_box(bm_p, pp, (0.052, 0.016, 0.006), (10, -8, 45))
    add_box(bm_p, pp, (0.052, 0.016, 0.006), (10, -8, -45))
    o3 = yeni_mesh("KZ_Yama", bm_p, make_mat("KirmiziYama", (0.90, 0.24, 0.22), 0.65))
    bm_v = bmesh.new()
    add_cyl(bm_v, c + M @ Vector((-0.09, -0.175, 0.056)), 0.008, 0.008, 0.018, 10, rot)
    o4 = yeni_mesh("KZ_Supap", bm_v, make_mat("BeyazSupap", (0.96, 0.96, 0.96), 0.35))
    return [o1, o2, o3, o4], P_SPINE, "Kaza_D2_PatlakSimit_Bel.fbx", "kaza_d2_02_patlak_simit.png"

# 3. Kaza_D2_KabloDolasmis (Spine2) — 3 renkli kablo + gercekci yuvarlak Avrupa tipi fis (bogaz + baslik + 2 metal pim!)
def k_kablo_dolasmis():
    c = P_SPINE + Vector((0.0, 0.0, 0.04))
    objs = []
    specs = [
        ("KZ_KabloK", (0.88, 0.24, 0.22), 0.06, 14, -8),
        ("KZ_KabloM", (0.24, 0.56, 0.88), -0.01, -12, 12),
        ("KZ_KabloS", (0.94, 0.76, 0.22), -0.07, 8, 16),
    ]
    for ad, col, dz, rx, ry in specs:
        bm = bmesh.new()
        add_torus(bm, c + Vector((0, 0, dz)), 0.132, 0.011, 22, 7, (rx, ry, 0))
        objs.append(yeni_mesh(ad, bm, make_mat(ad, col, 0.42)))
    # Kablodan one sarkan gercekci siyah fis (kablo uzantisi + konik bogaz + yuvarlak yassi fis basligi)
    bm_f = bmesh.new()
    p0 = c + Vector((0.04, -0.132, -0.07))
    p1 = c + Vector((0.055, -0.165, -0.10))
    add_tube(bm_f, [p0, p1], 0.008, 8) # kablo uzantisi
    add_cyl(bm_f, p1 + Vector((0, -0.008, -0.016)), 0.014, 0.009, 0.024, 12, (25, 0, 0)) # strain-relief bogaz
    add_cyl(bm_f, p1 + Vector((0, -0.018, -0.036)), 0.026, 0.026, 0.022, 16, (25, 0, 0)) # yuvarlak fis govdesi
    objs.append(yeni_mesh("KZ_FisGovde", bm_f, make_mat("SiyahFis", (0.18, 0.19, 0.22), 0.35)))
    bm_m = bmesh.new()
    for dx in (-0.011, 0.011):
        add_cyl(bm_m, p1 + Vector((dx, -0.028, -0.058)), 0.0032, 0.0032, 0.026, 8, (25, 0, 0)) # 2 parlak metal pim
    objs.append(yeni_mesh("KZ_FisPim", bm_m, make_mat("KromPim", (0.86, 0.88, 0.92), 0.18, 0.92)))
    return objs, P_SPINE, "Kaza_D2_KabloDolasmis.fbx", "kaza_d2_03_kablo.png"

# 4. Kaza_D2_BantSarmis_El (RightHand) — Gercekci duz kenarli genis koli bandi rulosu + yassi sarkan bant seridi!
def k_bant_el():
    c = P_HAND + Vector((0.0, -0.015, -0.015))
    rot = (12, 78, 0)
    bm_b = bmesh.new()
    # Duz kenarli gercekci koli bandi rulosu (r_out=0.055, r_in=0.038, genislik=0.048 m)
    add_hollow_cyl(bm_b, c, 0.055, 0.038, 0.048, 24, rot)
    # Rulodan teget acilip asagi sarkan duz yassi bant seridi (ince dikdortgen levha, boru degil!)
    add_box(bm_b, c + Vector((0.0, -0.052, -0.055)), (0.046, 0.0025, 0.11), (12, 0, 0))
    add_box(bm_b, c + Vector((0.0, -0.064, -0.135)), (0.046, 0.0025, 0.06), (-18, 0, 0))
    o1 = yeni_mesh("KZ_Bant", bm_b, make_mat("KoliBandi", (0.78, 0.56, 0.28), 0.24, coat=0.65), smooth=False)
    bm_k = bmesh.new()
    add_hollow_cyl(bm_k, c, 0.038, 0.033, 0.049, 24, rot) # ic karton boru
    o2 = yeni_mesh("KZ_Karton", bm_k, make_mat("Karton", (0.58, 0.44, 0.28), 0.88), smooth=False)
    return [o1, o2], P_HAND, "Kaza_D2_BantSarmis_El.fbx", "kaza_d2_04_koli_bandi.png"

# 5. Kaza_D3_Dondurma_Bas (Head) — Onaylandi (degismedi)
def k_dondurma_bas():
    c = P_HEAD + Vector((0.04, -0.03, 0.25))
    bm_d = bmesh.new()
    add_sph(bm_d, c + Vector((0, 0, -0.02)), 0.068, (1.15, 1.10, 0.72), 14, 8)
    for dx, dy, dz in [(-0.045, -0.04, -0.05), (0.04, -0.05, -0.06), (0.01, -0.065, -0.08)]:
        add_sph(bm_d, c + Vector((dx, dy, dz)), 0.022, (0.9, 0.9, 1.4), 8, 6)
    o1 = yeni_mesh("KZ_Dondurma", bm_d, make_mat("CilekPembe", (0.96, 0.56, 0.66), 0.35, coat=0.45))
    bm_k = bmesh.new()
    add_cyl(bm_k, c + Vector((0.02, -0.01, 0.075)), 0.052, 0.005, 0.14, 14, (-12, 16, 0))
    o2 = yeni_mesh("KZ_Kulah", bm_k, make_mat("Gofret", (0.86, 0.64, 0.36), 0.80))
    return [o1, o2], P_HEAD, "Kaza_D3_Dondurma_Bas.fbx", "kaza_d3_05_dondurma.png"

# 6. Kaza_D3_YosunYengec_Bas (Head) — Havada sarkan borular KALDIRILDI! Saca yapisik ince yosun yapraklari + dogru 2-eklemli 6 bacakli yengec!
def k_yosun_yengec():
    c = P_HEAD + Vector((0.0, 0.0, 0.245))
    # Sacin tepesinde yengecin altina yapisik ince, yassi deniz yosunu yapraklari (kafanin yanindan sarkan cubuk YOK!)
    bm_y = bmesh.new()
    for ang, rx in [(-40, 14), (20, -12), (110, 15), (200, -14)]:
        rad = math.radians(ang)
        px = c.x + 0.062*math.cos(rad); py = c.y + 0.062*math.sin(rad)
        add_sph(bm_y, (px, py, c.z - 0.012), 0.042, (1.35, 0.48, 0.12), 8, 5, (rx, 0, ang))
    o1 = yeni_mesh("KZ_Yosun", bm_y, make_mat("DenizYosunu", (0.20, 0.54, 0.32), 0.58, coat=0.25))
    # Dogru 2 eklemli 6 bacakli + kiskacli + sapli beyaz gozlu sevimli kirmizi yengec!
    yc = c + Vector((0.0, -0.015, 0.032))
    bm_c = bmesh.new()
    add_sph(bm_c, yc, 0.055, (1.28, 0.95, 0.62), 14, 8) # govde
    for sx in (-1, 1):
        # Kiskac kolu + kiskac
        add_tube(bm_c, [yc + Vector((sx*0.042,-0.025,0.0)), yc + Vector((sx*0.068,-0.055,0.010)), yc + Vector((sx*0.072,-0.070,0.015))], 0.0085, 8)
        add_sph(bm_c, yc + Vector((sx*0.075,-0.072,0.016)), 0.022, (1.1,0.85,0.72), 10, 6)
        # 2 eklemli kafaya dogru oturan 3+3 = 6 bacak!
        for dy in (-0.014, 0.010, 0.034):
            add_tube(bm_c, [
                yc + Vector((sx*0.052, dy, -0.004)),
                yc + Vector((sx*0.084, dy,  0.006)),
                yc + Vector((sx*0.098, dy, -0.036)),
            ], 0.0055, 6)
    o2 = yeni_mesh("KZ_Yengec", bm_c, make_mat("YengecKirmizi", (0.90, 0.28, 0.22), 0.42))
    bm_gb = bmesh.new()
    for sx in (-0.024, 0.024):
        add_cyl(bm_gb, yc + Vector((sx, -0.036, 0.034)), 0.005, 0.005, 0.022, 8)
        add_sph(bm_gb, yc + Vector((sx, -0.036, 0.048)), 0.012, segs=8, rings=6)
    o3 = yeni_mesh("KZ_YengecGozBeyaz", bm_gb, make_mat("BeyazGoz", (0.98, 0.97, 0.94), 0.30))
    bm_g = bmesh.new()
    for sx in (-0.024, 0.024): add_sph(bm_g, yc + Vector((sx, -0.046, 0.048)), 0.006, segs=8, rings=6)
    o4 = yeni_mesh("KZ_YengecGoz", bm_g, make_mat("SiyahGoz", (0.10, 0.10, 0.12), 0.15))
    return [o1, o2, o3, o4], P_HEAD, "Kaza_D3_YosunYengec_Bas.fbx", "kaza_d3_06_yosun_yengec.png"

# 7. Kaza_D3_KumKovasi_Bas (Head) — Diskler KALDIRILDI! Temiz plaj kovasi + on kenarda sevimli deniz yildizi + kova ustunde minik kurek!
def k_kum_kovasi():
    c = P_HEAD + Vector((-0.01, 0.01, 0.21))
    rot = (-8, -10, 0)
    M = Euler(tuple(math.radians(a) for a in rot), 'XYZ').to_matrix().to_4x4()
    bm_k = bmesh.new()
    add_cyl(bm_k, c, 0.132, 0.100, 0.17, 18, rot)
    add_torus(bm_k, c + M @ Vector((0, 0, -0.078)), 0.136, 0.012, 18, 6, rot)
    o1 = yeni_mesh("KZ_KumKovasi", bm_k, make_mat("TuruncuKova", (0.96, 0.56, 0.20), 0.42))
    # Kovanin on yuzeyine yapismis 5 kollu sevimli mercan deniz yildizi!
    bm_y = bmesh.new()
    sp = c + M @ Vector((0.0, -0.118, 0.005))
    add_sph(bm_y, sp, 0.020, (1.0, 0.45, 1.0), 8, 6, rot)
    for k in range(5):
        a = math.radians(k * 72 + 18)
        tip = sp + M @ Vector((0.044*math.cos(a), -0.004, 0.044*math.sin(a)))
        add_tube(bm_y, [sp, tip], 0.009, 6)
    o2 = yeni_mesh("KZ_DenizYildizi", bm_y, make_mat("MercanYildiz", (0.94, 0.36, 0.34), 0.65))
    # Kova tepesinde ters duran minik mavi plastik kum kuregi
    bm_kr = bmesh.new()
    kp = c + M @ Vector((0.01, 0.0, 0.095))
    add_cyl(bm_kr, kp + M @ Vector((-0.04, 0, 0.008)), 0.009, 0.009, 0.09, 8, (rot[0], rot[1]+90, rot[2]+20))
    add_box(bm_kr, kp + M @ Vector((0.035, 0.01, 0.006)), (0.065, 0.048, 0.012), (rot[0], rot[1], rot[2]+20))
    o3 = yeni_mesh("KZ_PlastikKurek", bm_kr, make_mat("TurkuazKurek", (0.30, 0.74, 0.84), 0.38))
    return [o1, o2, o3], P_HEAD, "Kaza_D3_KumKovasi_Bas.fbx", "kaza_d3_07_kum_kovasi.png"

# 8. Kaza_D3_FincanYigin_El (RightHand) — Onaylandi (degismedi)
def k_fincan_el():
    c = P_HAND + Vector((0.0, -0.05, 0.02))
    bm_p = bmesh.new()
    add_cyl(bm_p, c, 0.075, 0.055, 0.014, 16, (10, -15, 0))
    add_cyl(bm_p, c + Vector((0.0, 0.0, 0.045)), 0.038, 0.048, 0.075, 16, (10, -15, 0))
    add_torus(bm_p, c + Vector((0.048, 0.0, 0.048)), 0.020, 0.006, 12, 6, (90, 0, 0))
    o1 = yeni_mesh("KZ_Fincan", bm_p, make_mat("Porselen", (0.98, 0.97, 0.94), 0.18, coat=0.75))
    bm_c = bmesh.new()
    add_cyl(bm_c, c + Vector((0.0, 0.0, 0.072)), 0.042, 0.042, 0.012, 14, (10, -15, 0))
    o2 = yeni_mesh("KZ_Cay", bm_c, make_mat("Cay", (0.58, 0.24, 0.10), 0.14, coat=0.8))
    return [o1, o2], P_HAND, "Kaza_D3_FincanYigin_El.fbx", "kaza_d3_08_fincan.png"

TUM = [k_boya_kovasi, k_patlak_simit, k_kablo_dolasmis, k_bant_el, k_dondurma_bas, k_yosun_yengec, k_kum_kovasi, k_fincan_el]

for fn in TUM:
    temizle_ek()
    objs, piv, fbx_ad, png_ad = fn()
    export_fbx(objs, fbx_ad, piv)
    render_4aci(os.path.join(PREV_DIR, png_ad))
    tris = sum(len(o.data.polygons)*2 for o in objs)
    print(f"[KAZA D23 v2] {fbx_ad}: {len(objs)} parca, {tris} ucgen")

print("8 DUNYA 2 & 3 KAZA IZI (REVIZE v2) TAMAM!")
