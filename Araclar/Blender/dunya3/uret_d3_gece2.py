# Dunya 3 — Gece 2: D3_FincanKulesi yerine gececek 3 "kule" esyasi (ayri-parca + mobil optimize, <= ~2.500 ucgen)
#   D3_UcKatPasta · D3_ReceKavanozKulesi · D3_DondurmaTepsisi
# 1 birim = 1 m, taban z = 0, model merkezi x = y = 0, on yuz -Y (Unity -z); her renk/islev parcasi AYRI alt nesne,
# her parcanin kendi malzemesi (Base Color Unity'de FBX malzemesinden okunur). Disa aktarim: uret_d3_parti1.disa_aktar.
# Calistirma: blender -b -P uret_d3_gece2.py
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

DIR = os.path.dirname(os.path.abspath(__file__))
if DIR not in sys.path: sys.path.insert(0, DIR)
from uret_d3_parti1 import PREV_DIR, temizle, mat, parca, add_cyl, add_tube, disa_aktar, uclari_kapat

TAU = 2 * math.pi

# ---------------- yardimcilar ----------------
def rot(rx=0, ry=0, rz=0):
    return (Matrix.Rotation(math.radians(rz), 3, 'Z') @ Matrix.Rotation(math.radians(ry), 3, 'Y')
            @ Matrix.Rotation(math.radians(rx), 3, 'X'))

def donustur(bm, ekle, c=(0, 0, 0), R=None):
    """ekle(bm) ile eklenen yeni koseleri R ile dondurup c'ye tasir (yerel -> dunya)."""
    onceki = set(bm.verts); ekle(bm)
    for v in bm.verts:
        if v not in onceki:
            v.co = Vector(c) + ((R @ v.co) if R is not None else v.co)

def add_lathe(bm, c, prof, segs=16, mod=None, a0=0.0):
    """Profil (r, z) listesini Z ekseni etrafinda dondurur. r=0 noktasi tek kose (kapak yelpazesi).
    mod(a, k, r, z) -> (dr, dz): aci/halkaya gore dalga (krema, kumas etegi)."""
    rings = []
    for k, (r, z) in enumerate(prof):
        if r < 1e-6:
            rings.append([bm.verts.new(Vector(c) + Vector((0, 0, z)))])
            continue
        ring = []
        for i in range(segs):
            a = a0 + TAU * i / segs
            rr, zz = r, z
            if mod:
                dr, dz = mod(a, k, r, z); rr += dr; zz += dz
            ring.append(bm.verts.new(Vector(c) + Vector((rr * math.cos(a), rr * math.sin(a), zz))))
        rings.append(ring)
    for k in range(len(rings) - 1):
        A, B = rings[k], rings[k + 1]
        if len(A) == 1 and len(B) == 1: continue
        n = max(len(A), len(B))
        for i in range(n):
            j = (i + 1) % n
            if len(A) == 1: bm.faces.new((A[0], B[j], B[i]))
            elif len(B) == 1: bm.faces.new((A[i], A[j], B[0]))
            else: bm.faces.new((A[i], A[j], B[j], B[i]))

def add_wtorus(bm, c, R, r0, su, sv, rmod=None, zmod=None, Rmod=None):
    """Dalgali simit: kucuk yaricap / yukseklik / buyuk yaricap aciya gore degisir (krema bordur, ip)."""
    rings = []
    for i in range(su):
        a = TAU * i / su
        rm = r0 * (rmod(a) if rmod else 1.0)
        Ra = R + (Rmod(a) if Rmod else 0.0)
        zc = zmod(a) if zmod else 0.0
        cp = Vector((Ra * math.cos(a), Ra * math.sin(a), zc)); rd = Vector((math.cos(a), math.sin(a), 0))
        rings.append([bm.verts.new(Vector(c) + cp + rd * (rm * math.cos(TAU * j / sv)) +
                                   Vector((0, 0, rm * 1.15 * math.sin(TAU * j / sv)))) for j in range(sv)])
    for i in range(su):
        n = (i + 1) % su
        for j in range(sv):
            m = (j + 1) % sv
            bm.faces.new((rings[i][j], rings[n][j], rings[n][m], rings[i][m]))

def add_star(bm, c, r_out, r_in, n, kal, sark=0.0, R=None):
    """Yildiz bicimli yaprak tacı (cilek sapi): ust + alt yelpaze, uclari hafif sarkik."""
    def ekle(b):
        top = b.verts.new(Vector((0, 0, kal))); bot = b.verts.new(Vector((0, 0, 0)))
        ring = []
        for i in range(2 * n):
            a = math.pi * i / n
            r = r_out if i % 2 == 0 else r_in
            ring.append(b.verts.new(Vector((r * math.cos(a), r * math.sin(a), kal * 0.4 - (sark if i % 2 == 0 else 0)))))
        m = len(ring)
        for i in range(m):
            j = (i + 1) % m
            b.faces.new((top, ring[i], ring[j])); b.faces.new((bot, ring[j], ring[i]))
    donustur(bm, ekle, c, R)

def tumsek(a, n, keskin=2.0):
    """0..1 arasi periyodik tumsek (n tane), keskin > 1 tepeleri sivrilestirir."""
    return (0.5 + 0.5 * math.cos(n * a)) ** keskin

def render_tek(out_png, yon=(0.62, -0.95, 0.62), pay=1.0):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    scene = bpy.context.scene
    try: scene.render.engine = 'BLENDER_EEVEE'
    except Exception: scene.render.engine = 'BLENDER_EEVEE_NEXT'
    scene.render.resolution_x = 800; scene.render.resolution_y = 800; scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = 'PNG'
    scene.render.film_transparent = False
    try: scene.view_settings.view_transform = 'Standard'
    except Exception: pass
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'): scene.eevee.taa_render_samples = 32
    if not scene.world: scene.world = bpy.data.worlds.new("W")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    def s2l(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92
    if bg:
        # kamera duz acik arka plani gorur; sahneyi aydinlatan ortam isigi daha zayif (renkler solmasin)
        nt = scene.world.node_tree; bg.inputs[0].default_value = (s2l(0.94), s2l(0.92), s2l(0.88), 1.0); bg.inputs[1].default_value = 1.0
        amb = nt.nodes.new("ShaderNodeBackground"); amb.inputs[0].default_value = (0.80, 0.80, 0.82, 1.0); amb.inputs[1].default_value = 0.55
        lp = nt.nodes.new("ShaderNodeLightPath"); mix = nt.nodes.new("ShaderNodeMixShader")
        out = next(n for n in nt.nodes if n.type == 'OUTPUT_WORLD')
        nt.links.new(lp.outputs["Is Camera Ray"], mix.inputs[0]); nt.links.new(amb.outputs[0], mix.inputs[1])
        nt.links.new(bg.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], out.inputs["Surface"])
    pts = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
    bmin = Vector((min(v.x for v in pts), min(v.y for v in pts), min(v.z for v in pts)))
    bmax = Vector((max(v.x for v in pts), max(v.y for v in pts), max(v.z for v in pts)))
    center = (bmin + bmax) * 0.5
    dist = (bmax - bmin).length * 1.42 * pay
    for lpos, en in [((1.0, -1.2, 1.6), 210), ((-1.4, -0.7, 0.8), 60), ((-0.3, 1.4, 1.3), 120)]:
        ld = bpy.data.lights.new("L", 'AREA'); ld.energy = en * (dist / 3.0) ** 2; ld.size = dist * 0.9
        lo = bpy.data.objects.new("L", ld); scene.collection.objects.link(lo)
        lo.location = center + Vector(lpos) * dist
        lo.rotation_euler = (center - lo.location).to_track_quat('-Z', 'Y').to_euler()
    cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 50
    cam = bpy.data.objects.new("Cam", cam_d); scene.collection.objects.link(cam); scene.camera = cam
    p = center + Vector(yon).normalized() * dist
    cam.location = p; cam.rotation_euler = (center - p).to_track_quat('-Z', 'Y').to_euler()
    scene.render.filepath = out_png
    bpy.ops.render.render(write_still=True)

def olcu():
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    pts = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    print(f"[OLCU] {mx.x-mn.x:.3f} x {mx.y-mn.y:.3f} x {mx.z-mn.z:.3f} m  (min z {mn.z:.4f}, merkez x {0.5*(mn.x+mx.x):.3f} y {0.5*(mn.y+mx.y):.3f})")


# ===================== 1. D3_UcKatPasta =====================
def cilek(bm_c, bm_y, pos, r=0.015, h=0.028, R=None, tohum=0.0):
    """Damla bicimli cilek: sivri ucu asagida (kremaya hafif batik), ustunde yildiz yaprak taci."""
    prof = [(0, 0), (r * 0.42, h * 0.16), (r * 0.86, h * 0.45), (r, h * 0.72), (r * 0.80, h * 0.94), (0, h)]
    donustur(bm_c, lambda b: add_lathe(b, (0, 0, 0), prof, 8, a0=tohum), pos, R)
    donustur(bm_y, lambda b: add_star(b, (0, 0, h - 0.0012), r * 1.05, r * 0.38, 5, 0.0035, 0.002), pos, R)

def m_uc_kat_pasta():
    # --- Tepsi: ayakli pasta altligi (acik ahsap) ---
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0.0), (0.074, 0.0), (0.044, 0.014), (0.028, 0.034),
                              (0.142, 0.040), (0.152, 0.046), (0.150, 0.054), (0.0, 0.054)], 18)
    parca("Tepsi", bm, mat("Pasta_Altlik", (0.86, 0.70, 0.50), 0.70))
    zt = 0.054
    katlar = [(0.122, 0.092), (0.090, 0.086), (0.060, 0.080)]  # (yaricap, yukseklik)
    bm_k = bmesh.new(); bm_kr = bmesh.new(); bm_c = bmesh.new(); bm_y = bmesh.new()
    tabanlar = []
    for r, h in katlar:
        b0, b1 = zt, zt + h; e = 0.012
        add_lathe(bm_k, (0, 0, 0), [(0, b1), (r - e, b1), (r - e * 0.30, b1 - e * 0.30), (r, b1 - e),
                                    (r, b0 + 0.003), (0, b0)], 18)
        tabanlar.append((r, b0, b1)); zt = b1
    # --- Krema: katlarin dibinde ve en ust kenarda dalgali "deniz kabugu" bordur ---
    for i, (r, b0, b1) in enumerate(tabanlar):
        n = 7 + 2 * (2 - i); su = n * 3; rm = 0.0105 - 0.0012 * i
        add_wtorus(bm_kr, (0, 0, b0 + rm * 0.85), r + rm * 0.35, rm, su, 5,
                   rmod=lambda a, n=n: 0.62 + 0.48 * tumsek(a, n, 1.6),
                   zmod=lambda a, n=n, rm=rm: rm * 0.30 * tumsek(a, n, 1.6))
    r3, _, top3 = tabanlar[2]
    n = 7
    add_wtorus(bm_kr, (0, 0, top3 + 0.0055), r3 - 0.0085, 0.0085, n * 3, 5,
               rmod=lambda a: 0.60 + 0.50 * tumsek(a + 0.3, n, 1.6),
               zmod=lambda a: 0.003 * tumsek(a + 0.3, n, 1.6))
    parca("Kat", bm_k, mat("Pasta_Kat", (0.97, 0.87, 0.68), 0.70))
    parca("Krema", bm_kr, mat("Pasta_Krema", (0.99, 0.97, 0.93), 0.45, coat=0.4))
    # --- Cilekler: tepede 3 (mumlarin cevresinde), alt katlarin onunde 2+2 ---
    for k in range(3):
        a = math.radians(-90 + 60 + 120 * k)
        cilek(bm_c, bm_y, (0.030 * math.cos(a), 0.030 * math.sin(a), top3 - 0.003), 0.0160, 0.030,
              rot(8 * math.sin(a), -8 * math.cos(a), 0), tohum=k)
    for (r_alt, _, b1), (r_ust, _, _) in [(tabanlar[0], tabanlar[1]), (tabanlar[1], tabanlar[2])]:
        rr = 0.5 * (r_alt + r_ust) + 0.006
        for d in (-28, 28):
            a = math.radians(-90 + d)
            cilek(bm_c, bm_y, (rr * math.cos(a), rr * math.sin(a), b1 - 0.003), 0.0135, 0.025,
                  rot(-10 * math.sin(a), 10 * math.cos(a), 0), tohum=d)
    parca("Cilek", bm_c, mat("Pasta_Cilek", (0.80, 0.20, 0.20), 0.38, coat=0.6))
    parca("Yaprak", bm_y, mat("Pasta_Yaprak", (0.36, 0.60, 0.28), 0.60))
    # --- Mumlar (3) + alevler ---
    bm_m = bmesh.new(); bm_a = bmesh.new()
    for (x, y, h) in [(0.0, 0.010, 0.062), (-0.016, -0.010, 0.052), (0.016, -0.010, 0.052)]:
        add_cyl(bm_m, (x, y, top3 - 0.002 + h * 0.5), 0.0048, 0.0048, h, 8)
        add_lathe(bm_a, (x, y, top3 - 0.002 + h - 0.001), [(0, 0), (0.0042, 0.006), (0.0034, 0.013), (0, 0.022)], 6)
    parca("Mum", bm_m, mat("Pasta_Mum", (0.56, 0.72, 0.84), 0.45))
    parca("Alev", bm_a, mat("Pasta_Alev", (1.0, 0.72, 0.24), 0.30))


# ===================== 2. D3_ReceKavanozKulesi =====================
def kavanoz(b_cam, b_rece, b_ortu, b_ip, b_etk, R, H, c, Rm, tohum):
    """Yerel: taban z=0. Cam: alt taban bandi + omuz/boyun (bos cam), Rece: govde dolgusu, Ortu: kumas kapak, Ip, Etiket.
    Dondur ust yuzeyin z'sini verir (bir sonraki kavanoz buraya oturur)."""
    Rn = R * 0.76; zs = H * 0.74          # boyun yaricapi, recel ust siniri
    # Cam taban bandi (kalin cam dip)
    donustur(b_cam, lambda b: add_lathe(b, (0, 0, 0), [(0, 0), (R - 0.005, 0), (R, 0.005), (R, 0.014), (0, 0.014)], 16), c, Rm)
    # Recel dolgusu (camin ardindan gorunen govde)
    donustur(b_rece, lambda b: add_lathe(b, (0, 0, 0), [(0, 0.014), (R, 0.014), (R * 1.012, H * 0.40), (R, zs), (0, zs)], 16), c, Rm)
    # Cam omuz + boyun (bos cam)
    donustur(b_cam, lambda b: add_lathe(b, (0, 0, 0), [(0, zs), (R, zs), (R * 0.97, H * 0.84), (R * 0.84, H * 0.91),
                                                         (Rn, H * 0.93), (Rn, H), (0, H)], 16), c, Rm)
    # Ortu: ust kubbe + ip altinda buzulen, dalgali (tirtikli) etek; etegin ici cama geri kivrilir (kapali, ic gorunmez)
    zi = H * 0.955                         # ip yuksekligi
    def etek(a, k, r, z):
        if k == 5: return (0.006 * tumsek(a + tohum, 8, 1.5), -0.010 * tumsek(a + tohum, 8, 1.5))
        if k == 6: return (0.004 * tumsek(a + tohum, 8, 1.5), -0.010 * tumsek(a + tohum, 8, 1.5))
        if k == 4: return (0.0025 * tumsek(a + tohum, 8, 1.5), 0)
        return (0, 0)
    prof = [(0, H + 0.011), (Rn * 0.65, H + 0.010), (Rn + 0.004, H + 0.006), (Rn + 0.007, H - 0.002),
            (Rn + 0.003, zi + 0.002), (Rn + 0.014, H * 0.90), (R * 0.88, H * 0.865)]
    # son nokta: etegin alt ucu omuz yuzeyine (R*0.84..0.97 arasi) degip ice kivrilir
    prof.append((R * 0.80, H * 0.88))
    donustur(b_ortu, lambda b: add_lathe(b, (0, 0, 0), prof, 16, mod=etek), c, Rm)
    # Ip: ortuyu boyuna baglayan ince bag + iki kisa sarkik uc (onde)
    donustur(b_ip, lambda b: add_wtorus(b, (0, 0, zi), Rn + 0.0045, 0.0026, 14, 4), c, Rm)
    def uclar(b):
        for s in (-1, 1):
            a = math.radians(-90 + 12 * s)
            p0 = Vector(((Rn + 0.006) * math.cos(a), (Rn + 0.006) * math.sin(a), zi))
            out = Vector((math.cos(a), math.sin(a), 0))
            pts = [p0, p0 + out * 0.008 + Vector((0.004 * s, 0, -0.008)), p0 + out * 0.013 + Vector((0.007 * s, 0, -0.020))]
            uclari_kapat(b, lambda bb, pts=pts: add_tube(bb, pts, [0.0024, 0.0022, 0.002], 5))
    donustur(b_ip, uclar, c, Rm)
    # Etiket: on yuzde (-Y) govdeye sarili egri kagit (kalinlikli kapali serit)
    def etk(b):
        n = 6; a_w = math.radians(38); z0, z1 = H * 0.24, H * 0.56
        dis, ic = [], []
        for i in range(n + 1):
            a = -math.pi / 2 - a_w + 2 * a_w * i / n
            ro = R * 1.012 + 0.0025
            dis.append((b.verts.new(Vector((ro * math.cos(a), ro * math.sin(a), z0))), b.verts.new(Vector((ro * math.cos(a), ro * math.sin(a), z1)))))
            ri = R * 0.99
            ic.append((b.verts.new(Vector((ri * math.cos(a), ri * math.sin(a), z0))), b.verts.new(Vector((ri * math.cos(a), ri * math.sin(a), z1)))))
        for i in range(n):
            b.faces.new((dis[i][0], dis[i + 1][0], dis[i + 1][1], dis[i][1]))
            b.faces.new((ic[i][1], ic[i + 1][1], ic[i + 1][0], ic[i][0]))
            b.faces.new((dis[i][1], dis[i + 1][1], ic[i + 1][1], ic[i][1]))
            b.faces.new((ic[i][0], ic[i + 1][0], dis[i + 1][0], dis[i][0]))
        for i in (0, n):
            b.faces.new((dis[i][0], dis[i][1], ic[i][1], ic[i][0]))
    donustur(b_etk, etk, c, Rm)
    return H + 0.011

def m_rece_kavanoz_kulesi():
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0), (0.142, 0), (0.149, 0.004), (0.152, 0.022), (0.147, 0.026),
                              (0.140, 0.021), (0.138, 0.013), (0, 0.013)], 20)
    parca("Tepsi", bm, mat("Rece_Tepsi", (0.66, 0.46, 0.28), 0.74))
    b_cam, b_ip, b_etk, b_ortu = bmesh.new(), bmesh.new(), bmesh.new(), bmesh.new()
    b_rk, b_rt, b_rm = bmesh.new(), bmesh.new(), bmesh.new()
    # (R, H, dx, dy, egim_x, egim_y, recel)
    dizi = [(0.084, 0.128, 0.0, 0.0, 0, 0, b_rk), (0.068, 0.112, 0.006, -0.004, 2.5, -2.0, b_rt), (0.054, 0.094, -0.004, 0.003, -3.0, 3.0, b_rm)]
    z = 0.013; tilt = Matrix.Identity(3); off = Vector((0, 0, 0))
    for i, (R, H, dx, dy, ex, ey, b_rece) in enumerate(dizi):
        Rm = tilt @ rot(ex, ey, 0)
        base = off + Vector((dx, dy, z)) if i == 0 else top_c + tilt @ Vector((dx, dy, 0))
        tilt = Rm
        h_top = kavanoz(b_cam, b_rece, b_ortu, b_ip, b_etk, R, H, base, Rm, tohum=0.7 * i)
        top_c = base + Rm @ Vector((0, 0, h_top))
    parca("Cam", b_cam, mat("Rece_Cam", (0.80, 0.90, 0.93), 0.12, coat=0.9))
    parca("ReceKirmizi", b_rk, mat("Rece_Kirmizi", (0.70, 0.14, 0.18), 0.30, coat=0.7))
    parca("ReceTuruncu", b_rt, mat("Rece_Turuncu", (0.92, 0.54, 0.16), 0.30, coat=0.7))
    parca("ReceMor", b_rm, mat("Rece_Mor", (0.44, 0.20, 0.42), 0.30, coat=0.7))
    parca("Ortu", b_ortu, mat("Rece_Ortu", (0.84, 0.32, 0.30), 0.85))
    parca("Ip", b_ip, mat("Rece_Ip", (0.92, 0.86, 0.72), 0.85))
    parca("Etiket", b_etk, mat("Rece_Etiket", (0.97, 0.92, 0.80), 0.80))


# ===================== 3. D3_DondurmaTepsisi =====================
def yumru_yaricap(d, tohum):
    """Kepce topunun yuzey yaricap carpani (birim yon d icin): yumru + dipte tirtikli kepce eteği."""
    th = math.acos(max(-1.0, min(1.0, d.z))); ph = math.atan2(d.y, d.x)
    f = 1.0 + 0.065 * math.sin(3 * ph + tohum) * math.cos(2 * th + tohum * 0.7) + 0.045 * math.sin(5 * ph + 2 * tohum) * math.sin(3 * th)
    zc = d.z
    if -0.62 < zc < 0.0:
        f += 0.17 * math.exp(-((zc + 0.38) / 0.12) ** 2) * (0.45 + 0.55 * math.cos(6 * ph + tohum))
    return f

def top_yuzey(c, r, d, tohum, ek=0.0):
    return Vector(c) + Vector((d.x, d.y, d.z * 0.90)) * (r * yumru_yaricap(d, tohum) + ek)

def add_top(bm, c, r, tohum, segs=11, rings=8):
    res = bmesh.ops.create_uvsphere(bm, u_segments=segs, v_segments=rings, radius=1.0)
    for v in res['verts']:
        d = v.co.normalized(); v.co = top_yuzey(c, r, d, tohum)

def add_sos(bm, c, r, tohum, damlalar, segs=12, K=3):
    """Topun ustunu kaplayan akan sos: kalinlik +3.5 mm, kenar halkasi topun icine kivrilir (kapali gorunur, disk degil)."""
    def tmax(ph):
        t = 0.78
        for pj, amp in damlalar:
            dd = math.atan2(math.sin(ph - pj), math.cos(ph - pj))
            t += amp * math.exp(-(dd / 0.22) ** 2)
        return min(t, 1.50)
    def nokta(th, ph, ek):
        d = Vector((math.sin(th) * math.cos(ph), math.sin(th) * math.sin(ph), math.cos(th)))
        return top_yuzey(c, r, d, tohum, ek)
    top = bm.verts.new(nokta(0.0, 0.0, 0.0038))
    rings = []
    for k in range(1, K + 2):
        ring = []
        for i in range(segs):
            ph = TAU * i / segs + tohum
            tm = tmax(ph)
            if k <= K:
                th = tm * k / K; ek = 0.0038 if k < K else 0.0030
            else:
                th = tm + 0.06; ek = -0.0045
            ring.append(bm.verts.new(nokta(th, ph, ek)))
        rings.append(ring)
    for i in range(segs):
        bm.faces.new((top, rings[0][i], rings[0][(i + 1) % segs]))
    for k in range(len(rings) - 1):
        A, B = rings[k], rings[k + 1]
        for i in range(segs):
            j = (i + 1) % segs
            bm.faces.new((A[i], B[i], B[j], A[j]))

def kase(bm, c, R, H):
    """Ayakli seramik dondurma kasesi; ici topun altinda kalan dolu yuzey (rim'in biraz altinda)."""
    add_lathe(bm, c, [(0, 0), (R * 0.50, 0), (R * 0.36, 0.012), (R * 0.62, H * 0.42),
                      (R, H * 0.92), (R * 0.96, H), (R * 0.84, H * 0.95), (0, H * 0.80)], 14)

def kasik(bm, uc, govde_yon, sap_boy, yatik=False):
    """Kasik: elips kepce + hafif kavisli sap (uclari kapali)."""
    g = Vector(govde_yon).normalized()
    up = Vector((0, 0, 1))
    yan = g.cross(up); yan = yan.normalized() if yan.length > 1e-4 else Vector((1, 0, 0))
    nrm = yan.cross(g).normalized()
    # kepce
    res = bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=5, radius=1.0)
    M = Matrix((g * 0.019, yan * 0.013, nrm * 0.0048)).transposed()
    for v in res['verts']: v.co = Vector(uc) + M @ v.co
    p0 = Vector(uc) + g * 0.016
    pts = [p0, p0 + g * sap_boy * 0.35, p0 + g * sap_boy * 0.7 + nrm * 0.004, p0 + g * sap_boy + nrm * 0.009]
    uclari_kapat(bm, lambda b: add_tube(b, pts, [0.0040, 0.0036, 0.0042, 0.0052], 6))

def m_dondurma_tepsisi():
    # --- Tepsi: kenarli yuvarlak servis tepsisi + iki kulp + orta etajer (direk + ust tabak) ---
    bm = bmesh.new()
    add_lathe(bm, (0, 0, 0), [(0, 0), (0.150, 0), (0.157, 0.005), (0.160, 0.020), (0.155, 0.023),
                              (0.150, 0.016), (0.146, 0.010), (0, 0.010)], 24)
    for s in (-1, 1):
        pts = [Vector((s * (0.150 + 0.004), -0.038, 0.014)), Vector((s * 0.172, -0.030, 0.017)), Vector((s * 0.180, 0, 0.018)),
               Vector((s * 0.172, 0.030, 0.017)), Vector((s * (0.150 + 0.004), 0.038, 0.014))]
        uclari_kapat(bm, lambda b, pts=pts: add_tube(b, pts, 0.0055, 6))
    zp = 0.190
    add_cyl(bm, (0, 0, 0.010 + (zp - 0.010) * 0.5), 0.0075, 0.0075, zp - 0.010, 10)
    add_lathe(bm, (0, 0, 0), [(0, 0.004), (0.016, 0.004), (0.020, 0.012), (0.0075, 0.020), (0, 0.020)], 10)  # direk ayagi
    add_lathe(bm, (0, 0, 0), [(0, zp - 0.006), (0.050, zp - 0.004), (0.080, zp + 0.002), (0.083, zp + 0.010),
                              (0.078, zp + 0.011), (0.072, zp + 0.006), (0, zp + 0.006)], 20)
    parca("Tepsi", bm, mat("Dondurma_Tepsi", (0.58, 0.72, 0.80), 0.35, metal=0.25, coat=0.5))
    # --- Kaseler: altta 3 (sol-on, sag-on, arka), ustte 1 ---
    R, H = 0.052, 0.048
    alt = []
    for ang in (210, 330, 90):
        a = math.radians(ang); alt.append((0.090 * math.cos(a), 0.090 * math.sin(a), 0.010))
    ust = (0.0, 0.0, zp + 0.006)
    bm_k = bmesh.new()
    for c in alt + [ust]: kase(bm_k, c, R, H)
    parca("Kase", bm_k, mat("Dondurma_Kase", (0.97, 0.94, 0.88), 0.30, coat=0.6))
    # --- Toplar ---
    rt = 0.037
    def top_m(c): return (c[0], c[1], c[2] + H * 0.80 + rt * 0.76)
    b_ci, b_co, b_va, b_sos = bmesh.new(), bmesh.new(), bmesh.new(), bmesh.new()
    c_ci = top_m(alt[0]); add_top(b_ci, c_ci, rt, 0.3)
    c_va = top_m(alt[1]); add_top(b_va, c_va, rt, 1.7)
    c_co = top_m(alt[2]); add_top(b_co, c_co, rt, 2.9)
    c_u1 = top_m(ust); add_top(b_co, c_u1, rt, 4.1)
    c_u2 = (c_u1[0] + 0.003, c_u1[1] - 0.002, c_u1[2] + rt * 1.22); add_top(b_ci, c_u2, rt * 0.92, 5.3)
    # sos: en ustteki cilekli topta ve sag-ondaki vanilyada
    add_sos(b_sos, c_u2, rt * 0.92, 5.3, [(math.radians(-80), 0.55), (math.radians(-10), 0.38), (math.radians(120), 0.48), (math.radians(200), 0.30)])
    add_sos(b_sos, c_va, rt, 1.7, [(math.radians(-110), 0.50), (math.radians(-30), 0.32), (math.radians(150), 0.42)])
    parca("TopCilek", b_ci, mat("Dondurma_Cilek", (0.93, 0.62, 0.66), 0.55))
    parca("TopCikolata", b_co, mat("Dondurma_Cikolata", (0.48, 0.30, 0.19), 0.55))
    parca("TopVanilya", b_va, mat("Dondurma_Vanilya", (0.98, 0.91, 0.70), 0.55))
    parca("Sos", b_sos, mat("Dondurma_Sos", (0.28, 0.15, 0.09), 0.22, coat=0.8))
    # --- Kasiklar: biri sol-ondaki cilekli topa saplanmis, biri tepsinin onunde yatiyor ---
    bm_s = bmesh.new()
    cc = Vector(c_ci)
    kasik(bm_s, cc + Vector((-0.010, -0.014, 0.008)), (-0.55, -0.62, 0.55), 0.080)
    kasik(bm_s, (-0.032, -0.118, 0.010 + 0.0042), (1.0, 0.12, 0.0), 0.070, yatik=True)
    parca("Kasik", bm_s, mat("Dondurma_Kasik", (0.74, 0.76, 0.79), 0.30, metal=0.7))


MODELLER = [
    ("D3_UcKatPasta", m_uc_kat_pasta),
    ("D3_ReceKavanozKulesi", m_rece_kavanoz_kulesi),
    ("D3_DondurmaTepsisi", m_dondurma_tepsisi),
]
if __name__ == "__main__":
    sec = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    for ad, fn in MODELLER:
        if sec and ad not in sec: continue
        temizle(); fn(); olcu(); disa_aktar(ad); render_tek(os.path.join(PREV_DIR, ad + ".png"))
    print("D3 GECE 2 TAMAM")
