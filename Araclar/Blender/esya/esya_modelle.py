# Etkileşimli eşyaların gerçekçi modelleri (2026-12-15, kullanıcı: "kullanılabilir eşyaların modelleri gerçekçi olsun").
# Çalıştır: blender -b -P esya_modelle.py -- <cikis_klasoru> [ad ...]
# Her model ayrı FBX; renk parçaları ayrı nesne (Unity'de plastik/düz malzeme + parça rengi atanır). Ölçü metre, taban z=0,
# ön yüz Blender -Y (Unity -z). Gövdeler yumuşak gölgeli; organik parçalarda alt bölme (subsurf) dışa aktarımda uygulanır.
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix

ARGS = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
CIKIS = ARGS[0] if ARGS else os.path.dirname(__file__)
SECILI = set(ARGS[1:])

def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for m in list(bpy.data.meshes): bpy.data.meshes.remove(m)

def nesne(ad, bm, yumusak=True, alt=0, aci=None):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = yumusak
    ob = bpy.data.objects.new(ad, me); bpy.context.scene.collection.objects.link(ob)
    if alt: m = ob.modifiers.new('A', 'SUBSURF'); m.levels = alt; m.render_levels = alt
    if aci is not None:
        m = ob.modifiers.new('K', 'EDGE_SPLIT'); m.split_angle = math.radians(aci); m.use_edge_sharp = False
    return ob

def donustur(ob, yer=(0, 0, 0), don=(0, 0, 0), olcek=(1, 1, 1)):
    M = Matrix.Translation(Vector(yer)) @ Matrix.Rotation(math.radians(don[2]), 4, 'Z') @ Matrix.Rotation(math.radians(don[1]), 4, 'Y') \
        @ Matrix.Rotation(math.radians(don[0]), 4, 'X') @ Matrix.Diagonal(Vector((*olcek, 1)))
    ob.data.transform(M); ob.data.update(); return ob

def torna(ad, profil, dilim=32, yumusak=True, alt=0, aci=None):
    """profil: [(r, z)] alttan üste; r=0 kutup. Z ekseni etrafında döndürür."""
    bm = bmesh.new(); halkalar = []
    for r, z in profil:
        if r <= 1e-7: halkalar.append([bm.verts.new((0, 0, z))])
        else: halkalar.append([bm.verts.new((r * math.cos(2 * math.pi * i / dilim), r * math.sin(2 * math.pi * i / dilim), z)) for i in range(dilim)])
    for a, b in zip(halkalar, halkalar[1:]):
        if len(a) == 1 and len(b) == 1: continue
        for i in range(dilim):
            j = (i + 1) % dilim
            if len(a) == 1: bm.faces.new((a[0], b[j], b[i]))
            elif len(b) == 1: bm.faces.new((a[i], a[j], b[0]))
            else: bm.faces.new((a[i], a[j], b[j], b[i]))
    return nesne(ad, bm, yumusak, alt, aci)

def kure(ad, r, enlem=12, dilim=24, alt=0):
    return torna(ad, [(r * math.sin(math.pi * i / enlem), -r * math.cos(math.pi * i / enlem)) for i in range(enlem + 1)], dilim, True, alt)

def boru(ad, noktalar, r, dilim=12, kapak=True, yumusak=True, alt=0):
    """noktalar boyunca boru; r sayı ya da nokta başına liste. Uçlar kapalı (kapak)."""
    P = [Vector(p) for p in noktalar]; n = len(P)
    R = r if isinstance(r, (list, tuple)) else [r] * n
    T = []
    for i in range(n):
        t = (P[min(i + 1, n - 1)] - P[max(i - 1, 0)]).normalized(); T.append(t)
    yukari = Vector((0, 0, 1)) if abs(T[0].z) < 0.9 else Vector((1, 0, 0))
    N = T[0].cross(yukari).normalized(); bm = bmesh.new(); halkalar = []
    for i in range(n):
        if i > 0:
            ax = T[i - 1].cross(T[i])
            if ax.length > 1e-6: N = (Matrix.Rotation(T[i - 1].angle(T[i]), 3, ax.normalized()) @ N).normalized()
        B = T[i].cross(N)
        halkalar.append([bm.verts.new(P[i] + (N * math.cos(2 * math.pi * k / dilim) + B * math.sin(2 * math.pi * k / dilim)) * R[i]) for k in range(dilim)])
    for a, b in zip(halkalar, halkalar[1:]):
        for k in range(dilim): bm.faces.new((a[k], a[(k + 1) % dilim], b[(k + 1) % dilim], b[k]))
    if kapak:
        for h, uc in ((halkalar[0], P[0]), (halkalar[-1], P[-1])):
            c = bm.verts.new(uc)
            for k in range(dilim): bm.faces.new((h[k], h[(k + 1) % dilim], c))
    return nesne(ad, bm, yumusak, alt)

def kutu(ad, boyut, yer=(0, 0, 0), pah=0.25, kesim=3, alt=0):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector((v.co.x * boyut[0], v.co.y * boyut[1], v.co.z * boyut[2]))
    if pah > 0:
        bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(boyut) * pah * 0.5, segments=kesim, profile=0.5, affect='EDGES', clamp_overlap=True)
    ob = nesne(ad, bm, True, alt, aci=40)
    return donustur(ob, yer)

def halka(ad, R, r, dilim=32, boru_dilim=10):
    bm = bmesh.new(); hal = []
    for i in range(dilim):
        a = 2 * math.pi * i / dilim; c = Vector((math.cos(a), math.sin(a), 0))
        hal.append([bm.verts.new(c * (R + r * math.cos(2 * math.pi * k / boru_dilim)) + Vector((0, 0, r * math.sin(2 * math.pi * k / boru_dilim)))) for k in range(boru_dilim)])
    for i in range(dilim):
        a, b = hal[i], hal[(i + 1) % dilim]
        for k in range(boru_dilim): bm.faces.new((a[k], b[k], b[(k + 1) % boru_dilim], a[(k + 1) % boru_dilim]))
    return nesne(ad, bm)

def disa_aktar(ad):
    bpy.ops.object.select_all(action='DESELECT')
    for o in bpy.context.scene.objects: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(CIKIS, ad + '.fbx'), use_selection=True, object_types={'MESH'}, use_mesh_modifiers=True,
                             apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP', axis_forward='-Z', axis_up='Y', bake_space_transform=True,
                             mesh_smooth_type='FACE')
    tri = sum(len(o.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh().loop_triangles) if False else 0 for o in bpy.context.scene.objects)
    print('[model]', ad, len(bpy.context.scene.objects), 'parca')

# ======================================================================= modeller
def sac_kurutma():
    # gövde ekseni -Y (ağız önde); gövde ekseni 17 cm yükseklikte; sap aşağı, tabanı yerde (sapın ucuna oturur)
    H = 0.17; arka = 0.065
    g = torna('Govde', [(0, 0), (0.022, 0.002), (0.036, 0.008), (0.044, 0.02), (0.047, 0.04), (0.047, 0.09), (0.045, 0.115), (0.040, 0.132), (0.034, 0.14), (0, 0.14)], 40)
    donustur(g, (0, arka, H), (90, 0, 0))
    a = torna('Agiz', [(0, 0.128), (0.035, 0.128), (0.034, 0.15), (0.031, 0.19), (0.029, 0.205), (0.024, 0.207), (0.021, 0.2), (0, 0.19)], 40)
    donustur(a, (0, arka, H), (90, 0, 0))
    iz = torna('Izgara', [(0, -0.002), (0.03, -0.002), (0.032, 0.004), (0.0, 0.006)], 32)
    donustur(iz, (0, arka, H), (90, 0, 0))
    for i, rr in enumerate((0.012, 0.022)):
        h = halka('IzgaraHalka', rr, 0.0022, 32, 8); donustur(h, (0, arka + 0.003, H), (90, 0, 0))
    s = boru('Sap', [(0, 0.012, H - 0.03), (0, 0.016, H - 0.07), (0, 0.022, H - 0.11), (0, 0.028, 0.012)], [0.02, 0.0205, 0.0205, 0.019], 20)
    donustur(s, (0, 0, 0), (0, 0, 0), (1.15, 1, 1))
    t = torna('SapTaban', [(0, 0), (0.021, 0), (0.024, 0.006), (0.022, 0.016), (0, 0.016)], 24); donustur(t, (0, 0.028, 0), (0, 0, 0), (1.15, 1, 1))
    kutu('Dugme', (0.016, 0.012, 0.028), (0, 0.0, H - 0.07), 0.45)
    kutu('Dugme2', (0.012, 0.010, 0.012), (0, 0.004, H - 0.105), 0.45)
    boru('Kablo', [(0, 0.04, 0.006), (0, 0.075, 0.006), (0.02, 0.11, 0.006), (0.055, 0.125, 0.006), (0.085, 0.11, 0.006)], 0.0045, 10)

def tencere():
    torna('Govde', [(0, 0), (0.108, 0), (0.116, 0.004), (0.12, 0.016), (0.12, 0.112), (0.125, 0.114), (0.125, 0.12), (0.113, 0.12), (0.113, 0.03), (0, 0.03)], 48)
    torna('Kapak', [(0, 0.116), (0.127, 0.116), (0.127, 0.121), (0.115, 0.126), (0.08, 0.137), (0.035, 0.142), (0, 0.143)], 48)
    torna('Topuz', [(0, 0.14), (0.01, 0.14), (0.008, 0.15), (0.017, 0.156), (0.019, 0.163), (0.015, 0.168), (0, 0.169)], 24)
    for sx in (-1, 1):
        boru('Kulp', [(sx * 0.118, -0.032, 0.093), (sx * 0.142, -0.03, 0.1), (sx * 0.153, 0, 0.102), (sx * 0.142, 0.03, 0.1), (sx * 0.118, 0.032, 0.093)], 0.0075, 12)

def tiras_kopugu():
    torna('Govde', [(0, 0), (0.031, 0), (0.033, 0.004), (0.033, 0.15), (0.031, 0.158), (0.024, 0.166), (0.014, 0.17), (0, 0.171)], 40)
    torna('Etiket', [(0.0333, 0.045), (0.0333, 0.115), (0.0, 0.115), (0.0, 0.045)], 40)
    torna('Omuz', [(0, 0.004), (0.0335, 0.004), (0.0335, 0.012), (0, 0.012)], 40)
    torna('Baslik', [(0, 0.168), (0.016, 0.168), (0.016, 0.176), (0.013, 0.19), (0.011, 0.196), (0, 0.197)], 24)
    kutu('Uc', (0.008, 0.016, 0.008), (0, -0.012, 0.19), 0.45)
    torna('Kopuk', [(0, 0.0), (0.012, 0.002), (0.014, 0.008), (0.010, 0.014), (0, 0.016)], 16, alt=1); donustur(bpy.data.objects['Kopuk'], (0, -0.022, 0.183))

def baloncuk_sisesi():
    torna('Govde', [(0, 0), (0.028, 0), (0.03, 0.005), (0.03, 0.085), (0.026, 0.1), (0.017, 0.108), (0.016, 0.116), (0, 0.116)], 36)
    torna('Su', [(0.0302, 0.012), (0.0302, 0.055), (0, 0.055), (0, 0.012)], 36)
    torna('Etiket', [(0.0305, 0.03), (0.0305, 0.072), (0, 0.072), (0, 0.03)], 36)
    torna('Kapak', [(0, 0.112), (0.02, 0.112), (0.021, 0.115), (0.021, 0.132), (0.018, 0.135), (0, 0.135)], 28)
    for i in range(12):
        a = 2 * math.pi * i / 12; kutu('KapakDis', (0.003, 0.003, 0.016), (math.cos(a) * 0.0212, math.sin(a) * 0.0212, 0.1235), 0.4, 2)

def sampuan():
    torna('Govde', [(0, 0), (0.034, 0), (0.037, 0.006), (0.038, 0.03), (0.037, 0.13), (0.033, 0.152), (0.022, 0.166), (0.016, 0.17), (0, 0.17)], 36)
    donustur(bpy.data.objects['Govde'], olcek=(1, 0.6, 1))
    torna('Etiket', [(0.0385, 0.04), (0.0385, 0.11), (0, 0.11), (0, 0.04)], 36); donustur(bpy.data.objects['Etiket'], olcek=(1, 0.61, 1))
    torna('Cicek', [(0, 0), (0.012, 0), (0.012, 0.002), (0, 0.002)], 5, False); donustur(bpy.data.objects['Cicek'], (0, -0.0235, 0.075), (90, 0, 0))
    torna('Kapak', [(0, 0.166), (0.019, 0.166), (0.02, 0.172), (0.02, 0.19), (0.017, 0.196), (0, 0.197)], 28); donustur(bpy.data.objects['Kapak'], olcek=(1.05, 0.8, 1))
    kutu('KapakDil', (0.012, 0.01, 0.004), (0, -0.012, 0.195), 0.4)

def lastik_ordek():
    g = torna('Govde', [(0, 0), (0.035, 0.002), (0.052, 0.016), (0.058, 0.034), (0.054, 0.052), (0.04, 0.064), (0.02, 0.07), (0, 0.071)], 32, alt=1)
    donustur(g, (0, 0.008, 0), (0, 0, 0), (0.82, 1.08, 1))
    k = torna('Kuyruk', [(0, 0), (0.018, 0.004), (0.016, 0.022), (0.006, 0.034), (0, 0.036)], 16, alt=1); donustur(k, (0, 0.058, 0.045), (-55, 0, 0), (1, 0.6, 1))
    b = kure('Bas', 0.034, 12, 24, 0); donustur(b, (0, -0.032, 0.098))
    for sx in (-1, 1):
        k = kure('Kanat', 0.026, 8, 16); donustur(k, (sx * 0.043, 0.012, 0.042), (0, 0, sx * 8), (0.32, 1, 0.62))
        e = kure('GozAk', 0.0085, 8, 16); donustur(e, (sx * 0.015, -0.06, 0.108))
        e = kure('Goz', 0.0052, 8, 16); donustur(e, (sx * 0.016, -0.067, 0.109))
    gg = kure('Gaga', 0.02, 8, 16); donustur(gg, (0, -0.068, 0.088), (0, 0, 0), (1.05, 0.95, 0.42))

def corap():
    # yerde yan yatmış yün çorap: konç (+Y) → topuk → ayak (+X) → burun; yassı kesit
    yol = [(0, 0.17, 0.016), (0, 0.11, 0.016), (0, 0.05, 0.016), (0.004, 0.0, 0.016), (0.03, -0.03, 0.016), (0.07, -0.036, 0.016), (0.11, -0.03, 0.016), (0.128, -0.022, 0.016)]
    r = [0.038, 0.036, 0.035, 0.036, 0.035, 0.034, 0.03, 0.012]
    c = boru('Konc', yol[:4], r[:4], 20, kapak=False); donustur(c, olcek=(1, 1, 0.42))
    a = boru('Ayak', yol[3:7], r[3:7], 20, kapak=False); donustur(a, olcek=(1, 1, 0.42))
    b = boru('Burun', yol[6:], r[6:], 20); donustur(b, olcek=(1, 1, 0.42))
    t = boru('Topuk', [(-0.012, 0.02, 0.016), (-0.008, -0.005, 0.016), (0.012, -0.022, 0.016)], [0.03, 0.032, 0.03], 20); donustur(t, olcek=(1, 1, 0.43))
    for y in (0.15, 0.135):
        s = boru('Bant', [(0, y + 0.006, 0.016), (0, y - 0.006, 0.016)], 0.0385, 20); donustur(s, olcek=(1, 1, 0.43))
    ag = boru('Agiz', [(0, 0.178, 0.016), (0, 0.17, 0.016)], [0.036, 0.039], 20); donustur(ag, olcek=(1, 1, 0.43))

def taban_cevre(uzun, gen_on, gen_arka, n=28):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n; y = math.sin(a) * uzun / 2
        g = gen_on if y < 0 else gen_arka
        x = math.cos(a) * g / 2 * (1 - 0.12 * (y / (uzun / 2)) ** 2)
        pts.append((x, y))
    return pts

def kalip(ad, cevre, z0, z1, alt=1):
    bm = bmesh.new(); alt_v = [bm.verts.new((x, y, z0)) for x, y in cevre]; ust_v = [bm.verts.new((x, y, z1)) for x, y in cevre]
    bm.faces.new(alt_v[::-1]); bm.faces.new(ust_v); n = len(cevre)
    for i in range(n): bm.faces.new((alt_v[i], alt_v[(i + 1) % n], ust_v[(i + 1) % n], ust_v[i]))
    return nesne(ad, bm, True, alt)

def terlik():
    cev = taban_cevre(0.27, 0.10, 0.085)
    kalip('Taban', cev, 0.0, 0.022, 2)
    kalip('Ic', [(x * 0.92, y * 0.95) for x, y in cev], 0.021, 0.026, 2)
    # bant: önde kemer şeklinde, peluş
    yol = [(-0.052, -0.04, 0.02), (-0.045, -0.04, 0.05), (0, -0.04, 0.066), (0.045, -0.04, 0.05), (0.052, -0.04, 0.02)]
    for dy in (-0.035, -0.012, 0.012, 0.035):
        pass
    bm = bmesh.new(); hal = []
    for dy in (-0.075, -0.04, -0.005):
        hal.append([bm.verts.new((x, y + dy + 0.04, z)) for x, y, z in yol])
    for a, b in zip(hal, hal[1:]):
        for i in range(len(yol) - 1): bm.faces.new((a[i], a[i + 1], b[i + 1], b[i]))
    ob = nesne('Bant', bm, True, 0)
    m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.014; m.offset = 0
    m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 2

def topuklu():
    for sx in (-1, 1):
        x = sx * 0.048
        # taban: arkadan (topuk 8 cm) öne inen eğri şerit
        yan = [(0.10, 0.082), (0.075, 0.078), (0.045, 0.06), (0.015, 0.032), (-0.02, 0.012), (-0.06, 0.006), (-0.1, 0.006), (-0.125, 0.008)]
        bm = bmesh.new(); sat = []
        for y, z in yan:
            w = 0.03 if y > 0.06 else (0.026 if y > 0 else 0.034)
            sat.append([bm.verts.new((x + s * w, y, z)) for s in (-1, 1)])
        for a, b in zip(sat, sat[1:]): bm.faces.new((a[0], a[1], b[1], b[0]))
        ob = nesne('Taban', bm, True, 0); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.008; m.offset = -1
        m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 2
        boru('Topuk', [(x, 0.095, 0.075), (x, 0.097, 0.04), (x, 0.1, 0.004)], [0.011, 0.008, 0.006], 12)
        # burun kabuğu: ön yarım elipsoit kabuk
        b = torna('Burun', [(0, 0), (0.03, 0.0), (0.034, 0.012), (0.03, 0.026), (0.018, 0.034), (0, 0.036)], 28, alt=1)
        donustur(b, (x, -0.07, 0.004), (0, 0, 0), (1.0, 1.75, 1.15))
        # arka kap (topuk çanağı)
        bm = bmesh.new(); n = 12; ic = []; dis = []
        for i in range(n + 1):
            a = math.pi * i / n; px = x + math.cos(a) * 0.03; py = 0.075 + math.sin(a) * 0.028
            ic.append((bm.verts.new((px, py, 0.078)), bm.verts.new((px, py, 0.112))))
        for a, b in zip(ic, ic[1:]): bm.faces.new((a[0], b[0], b[1], a[1]))
        ob = nesne('Arka', bm, True, 0); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.005; m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 1

def tuvalet_kagidi():
    torna('Rulo', [(0.021, 0.0), (0.054, 0.0), (0.056, 0.003), (0.056, 0.097), (0.054, 0.1), (0.021, 0.1), (0.021, 0.0)], 40)
    torna('Bobin', [(0.0195, -0.001), (0.0215, -0.001), (0.0215, 0.101), (0.0195, 0.101), (0.0195, -0.001)], 32)
    bm = bmesh.new(); sat = []
    for i in range(7):
        t = i / 6; z = 0.096 - t * 0.09; y = -0.056 - math.sin(t * 1.6) * 0.012
        sat.append([bm.verts.new((s * 0.047, y, z)) for s in (-1, 1)])
    for a, b in zip(sat, sat[1:]): bm.faces.new((a[0], a[1], b[1], b[0]))
    ob = nesne('Ucu', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.002

def pil():
    # yatık kalem pil (eksen Y, + ucu önde -Y)
    for ad, prof in (('Govde', [(0, -0.03), (0.0105, -0.03), (0.011, -0.028), (0.011, 0.028), (0.0105, 0.03), (0, 0.03)]),
                     ('Alt', [(0, 0.012), (0.0112, 0.012), (0.0112, 0.0302), (0.0106, 0.0315), (0, 0.0315)]),
                     ('Uc', [(0, -0.0302), (0.0045, -0.0302), (0.0045, -0.036), (0.0038, -0.0375), (0, -0.0375)])):
        o = torna(ad, prof, 28); donustur(o, (0, 0, 0.011), (-90, 0, 0))

def anahtar():
    # yatık anahtar (z yukarı), ağzı -Y (önde), başı +Y: mavi lastik kaplı baş + delik kenarı + anahtarlık halkası,
    # pirinç omuz ve dişli ağız (2026-12-15: 11. bölümdeki "mıknatıs anahtar" anahtara benzemiyordu)
    bas = [(math.cos(2 * math.pi * i / 28) * 0.0135 * (1.0 if math.sin(2 * math.pi * i / 28) > 0 else 0.9), 0.030 + math.sin(2 * math.pi * i / 28) * 0.0125) for i in range(28)]
    kalip('Bas', bas, 0.0, 0.0065, 2)
    d = halka('Delik', 0.0042, 0.0013, 20, 8); donustur(d, (0, 0.036, 0.0066))
    h = halka('Halka', 0.011, 0.0011, 28, 8); donustur(h, (0, 0.0435, 0.0033), (0, 90, 0))  # deliğin içinden geçer
    kutu('Omuz', (0.011, 0.007, 0.0045), (0, 0.0145, 0.00325), 0.3, 2)
    agiz = [(-0.0032, 0.012), (-0.0032, -0.034), (0.0, -0.040), (0.0032, -0.036), (0.0072, -0.032), (0.0072, -0.027), (0.0032, -0.024),
            (0.0062, -0.020), (0.0062, -0.015), (0.0032, -0.012), (0.0078, -0.008), (0.0078, -0.003), (0.0032, 0.000), (0.0032, 0.012)]
    kalip('Agiz', agiz, 0.0012, 0.0053, 0)
    kutu('Oluk', (0.0012, 0.044, 0.0008), (-0.0008, -0.013, 0.0055), 0.2, 1)

def birlestir(ad):
    obs = [o for o in bpy.context.scene.objects if o.name == ad or o.name.startswith(ad + '.')]
    if len(obs) < 2: return
    bpy.ops.object.select_all(action='DESELECT')
    for o in obs: o.select_set(True)
    bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); obs[0].name = ad

def sepet():
    # hasır oyuncak sepeti (2026-12-15, 12. bölüm): yuvarlak, hafif genişleyen, içi boş (taban + duvar kalınlığı), dikey örgü
    # çubukları, yatay örgü şeritleri, kalın ağız kenarı, iki yanda kulp. Taban 0, ağız 0,32 m, ağız çapı ~0,58 m.
    H = 0.32
    def r(z): return 0.245 + 0.04 * (z / H) + 0.012 * math.sin(math.pi * z / H)
    dis = [(0, 0), (0.225, 0), (0.24, 0.008)] + [(r(H * i / 8), H * i / 8) for i in range(1, 9)]
    ic = [(r(H * i / 8) - 0.016, H * i / 8) for i in range(8, 0, -1)] + [(0.21, 0.02), (0, 0.02)]
    torna('Govde', dis + ic, 48, True, 0)
    n = 28
    for i in range(n):
        a = 2 * math.pi * (i + 0.5) / n
        boru('Cubuk', [(math.cos(a) * (r(z) + 0.004), math.sin(a) * (r(z) + 0.004), z) for z in [0.012 + (H - 0.03) * k / 6 for k in range(7)]], 0.0042, 6)
    for k in range(5):
        z = 0.045 + k * 0.058
        o = halka('Serit', r(z) + 0.006, 0.0085, 48, 8); donustur(o, (0, 0, z))
    o = halka('Kenar', r(H) - 0.007, 0.0145, 48, 10); donustur(o, (0, 0, H))
    for sx in (-1, 1):
        o = halka('Kulp', 0.055, 0.011, 24, 8); donustur(o, (sx * (r(H - 0.06) + 0.012), 0, H - 0.055), (90, 0, 90))
    for ad in ('Cubuk', 'Serit', 'Kulp'): birlestir(ad)

def un_paketi():
    # kâğıt torba: alt dikdörtgen, üstte katlanmış ağız (kama)
    kutu('Govde', (0.2, 0.11, 0.25), (0, 0, 0.125), 0.08, 2)
    bm = bmesh.new(); v = [bm.verts.new(p) for p in ((-0.1, -0.055, 0.248), (0.1, -0.055, 0.248), (0.1, 0.055, 0.248), (-0.1, 0.055, 0.248), (-0.1, -0.006, 0.29), (0.1, -0.006, 0.29), (0.1, 0.006, 0.29), (-0.1, 0.006, 0.29))]
    for f in ((0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7), (3, 2, 1, 0)): bm.faces.new([v[i] for i in f])
    nesne('Kivrim', bm, False)
    kutu('Katlama', (0.204, 0.022, 0.028), (0, 0, 0.29), 0.4)
    kutu('Etiket', (0.204, 0.114, 0.1), (0, 0, 0.13), 0.06, 2)
    for i in range(3):
        b = boru('Basak', [(-0.025 + i * 0.025, -0.059, 0.105), (-0.025 + i * 0.025 + (i - 1) * 0.008, -0.059, 0.155)], [0.006, 0.004], 8)

def kurek():
    # oyuncak kürek yerde yatar; ağız +Y, sap -Y
    bm = bmesh.new(); n = 9; sat = []
    for i in range(n):
        y = 0.045 + i * 0.016; gen = 0.05 * (1 - 0.25 * (i / (n - 1)) ** 2)
        sat.append([bm.verts.new((gen * math.sin(a), y, 0.016 - 0.012 * math.cos(a))) for a in [k * math.pi / 8 - math.pi / 2 for k in range(9)]])
    for a, b in zip(sat, sat[1:]):
        for k in range(8): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    ob = nesne('Agiz', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.004; m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 1
    boru('Boyun', [(0, 0.05, 0.012), (0, 0.03, 0.012)], [0.012, 0.011], 14)
    boru('Sap', [(0, 0.035, 0.012), (0, -0.15, 0.012)], 0.0095, 14)
    boru('Tutamak', [(-0.035, -0.17, 0.012), (-0.03, -0.195, 0.012), (0, -0.205, 0.012), (0.03, -0.195, 0.012), (0.035, -0.17, 0.012), (0, -0.152, 0.012), (-0.035, -0.17, 0.012)], 0.008, 10, kapak=False)

def musluk():
    # duvara takılı bahçe musluğu: kök duvar yüzü (y=0), ön -Y
    o = torna('Rozet', [(0, 0), (0.042, 0), (0.044, -0.004), (0.036, -0.012), (0, -0.013)], 32); donustur(o, (0, 0, 0), (90, 0, 0))
    o = torna('Boru', [(0, 0), (0.016, 0), (0.016, 0.09), (0, 0.09)], 24); donustur(o, (0, 0, 0), (90, 0, 0))
    o = torna('Govde', [(0, -0.04), (0.022, -0.038), (0.03, -0.02), (0.032, 0.0), (0.03, 0.02), (0.022, 0.034), (0, 0.036)], 28); donustur(o, (0, -0.12, 0))
    o = torna('Agiz', [(0, 0), (0.014, 0), (0.014, 0.06), (0.017, 0.064), (0.017, 0.085), (0.012, 0.09), (0, 0.09)], 24); donustur(o, (0, -0.125, -0.02), (180, 0, 0))
    for i in range(4):
        h = halka('Dis', 0.0172, 0.0016, 24, 6); donustur(h, (0, -0.125, -0.088 + i * 0.006))
    o = torna('Mil', [(0, 0), (0.009, 0), (0.009, 0.045), (0, 0.045)], 6, False); donustur(o, (0, -0.12, 0.03))


def yay_bant(ad, r_ic, r_dis, z0, z1, a0, a1, n=40):
    """Z ekseni çevresinde a0..a1 (derece) arası kalın yay (tampon, pencere). Açı 0 = +X, -90 = ön (-Y)."""
    bm = bmesh.new(); hal = []
    for i in range(n + 1):
        a = math.radians(a0 + (a1 - a0) * i / n); c, s_ = math.cos(a), math.sin(a)
        hal.append([bm.verts.new((r * c, r * s_, z)) for r, z in ((r_ic, z0), (r_dis, z0), (r_dis, z1), (r_ic, z1))])
    for a, b in zip(hal, hal[1:]):
        for k in range(4): bm.faces.new((a[k], b[k], b[(k + 1) % 4], a[(k + 1) % 4]))
    bm.faces.new(list(reversed(hal[0]))); bm.faces.new(hal[-1])
    return nesne(ad, bm, True, 0, aci=50)

def robot_supurge():
    # robot süpürge (2026-12-15, kullanıcı: basit model olmasın): çap 34 cm, yükseklik 9 cm (+ lidar kulesi 2,4 cm). Ön -Y.
    # Parçalar: yuvarlatılmış gövde, koyu üst kapak (oyuk halkalı), önde siyah tampon ve sensör penceresi, lidar kulesi,
    # güç düğmesi + LED halkası, altta tekerler ve ön sarhoş teker. Yan fırça ayrı model (RobotFirca), dönmesi için.
    torna('Govde', [(0, 0.008), (0.158, 0.008), (0.166, 0.013), (0.17, 0.025), (0.17, 0.07), (0.167, 0.08), (0.16, 0.087), (0.15, 0.09), (0, 0.09)], 72, True, 0, aci=40)
    torna('Kapak', [(0, 0.089), (0.146, 0.089), (0.146, 0.0915), (0.142, 0.0935), (0, 0.0935)], 72)
    o = halka('Oluk', 0.118, 0.0016, 72, 6); donustur(o, (0, 0, 0.0935))
    yay_bant('Tampon', 0.1695, 0.176, 0.014, 0.072, -170, -10, 48)
    yay_bant('Pencere', 0.1755, 0.1772, 0.04, 0.058, -130, -50, 32)
    torna('Kule', [(0, 0.093), (0.042, 0.093), (0.042, 0.112), (0.039, 0.116), (0, 0.116)], 40)
    yay_bant('KuleBant', 0.0418, 0.0428, 0.098, 0.108, 0, 360, 40)
    o = torna('Dugme', [(0, 0.0935), (0.014, 0.0935), (0.014, 0.0965), (0.011, 0.0985), (0, 0.099)], 24); donustur(o, (0, 0.075, 0))
    o = halka('Led', 0.0165, 0.0018, 32, 6); donustur(o, (0, 0.075, 0.095))
    o = torna('Dugme2', [(0, 0.0935), (0.008, 0.0935), (0.008, 0.096), (0, 0.097)], 20); donustur(o, (0.035, 0.08, 0))
    for sx in (-1, 1):
        t = halka('Teker', 0.022, 0.009, 24, 10); donustur(t, (sx * 0.118, 0.0, 0.03), (0, 90, 0))
    o = kure('Sarhos', 0.011, 8, 16); donustur(o, (0, -0.12, 0.011))
    birlestir('Teker')

def robot_firca():
    # yan fırça: göbek + 3 kol (hafif kıvrık, uçları ince); merkez orijinde, döner
    torna('Gobek', [(0, 0), (0.014, 0), (0.016, 0.004), (0.012, 0.009), (0, 0.01)], 24)
    for i in range(3):
        a = math.radians(i * 120)
        pts = []
        for k in range(6):
            t = k / 5; r = 0.012 + 0.07 * t; b = a + 0.35 * t * t
            pts.append((r * math.cos(b), r * math.sin(b), 0.004 - 0.003 * t))
        boru('Kil', pts, [0.0035, 0.003, 0.0026, 0.0022, 0.0018, 0.0012], 8)
    birlestir('Kil')

def islak_mendil():
    # ıslak mendil paketi (2026-12-15): yumuşak yastık paket 20 x 12 x 5 cm, üstte menteşeli plastik kapak (arkaya açık),
    # ağızdan dışarı sarkan kıvrımlı mendil, ön yüzde etiket şeridi. Ön -Y.
    kutu('Paket', (0.2, 0.12, 0.05), (0, 0, 0.025), 0.9, 4, alt=1)
    # iki uçta ısıyla yapıştırılmış tırtıklı dikiş (gerçek paketlerdeki gibi)
    for sx in (-1, 1):
        kutu('Dikis', (0.007, 0.104, 0.011), (sx * 0.1, 0, 0.025), 0.4, 2)
        for k in range(13):
            kutu('Dikis', (0.0075, 0.0035, 0.0125), (sx * 0.1, -0.048 + k * 0.008, 0.025), 0.4, 1)
    # üstte kapak çevresinde renkli baskı şeridi (pakete oturur)
    kutu('Etiket', (0.128, 0.07, 0.0015), (0, 0, 0.0493), 0.5, 3)
    kutu('Cerceve', (0.096, 0.058, 0.006), (0, 0, 0.0505), 0.5, 3)
    kutu('Agiz', (0.072, 0.03, 0.003), (0, 0, 0.0535), 0.6, 2)
    # açık kapak: menteşe arkada (+Y), kapak dik durur, hafif geride
    o = kutu('KapakPlaka', (0.096, 0.058, 0.006), (0, -0.029, 0), 0.5, 3); donustur(o, (0, 0.029, 0.054), (-100, 0, 0))
    # dışarı sarkan mendil: ağızdan çekilmiş, ortası kabarık, kenarları dalgalı ince kumaş; ucu öne doğru kıvrılıp düşer
    bm = bmesh.new(); sat = []; NI, NJ = 10, 9
    for i in range(NI + 1):
        t = i / NI
        z = 0.053 + 0.07 * math.sin(t * math.pi * 0.6) - 0.02 * max(0, t - 0.7) / 0.3
        y = -0.004 - 0.035 * t * t
        gen = 0.03 + 0.022 * t
        sira = []
        for j in range(NJ + 1):
            x = (j / NJ) * 2 - 1
            dalga = 0.007 * math.sin(x * 9 + t * 4) * t + 0.004 * math.sin(t * 11 + x * 2)
            kabar = 0.018 * (1 - x * x) * math.sin(t * math.pi)
            sira.append(bm.verts.new((x * gen * (1 - 0.35 * (1 - t) * (1 - t)), y + dalga + kabar * 0.4, z + kabar * 0.5 - 0.01 * x * x * t)))
        sat.append(sira)
    for a, b in zip(sat, sat[1:]):
        for k in range(NJ): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    ob = nesne('Mendil', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.0012; m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 2
    birlestir('Dikis')


if __name__ == '__main__':
    os.makedirs(CIKIS, exist_ok=True)
    for ad, f in (('SacKurutma', sac_kurutma), ('Tencere', tencere), ('TirasKopugu', tiras_kopugu), ('BaloncukSisesi', baloncuk_sisesi),
                  ('Sampuan', sampuan), ('LastikOrdek', lastik_ordek), ('Corap', corap), ('Terlik', terlik), ('Topuklu', topuklu),
                  ('TuvaletKagidi', tuvalet_kagidi), ('Pil', pil), ('UnPaketi', un_paketi), ('Kurek', kurek), ('Musluk', musluk), ('Anahtar', anahtar), ('Sepet', sepet),
                  ('RobotSupurge', robot_supurge), ('RobotFirca', robot_firca), ('IslakMendil', islak_mendil)):
        if SECILI and ad not in SECILI: continue
        temizle(); f(); disa_aktar(ad)
