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
    h = halka('Halka', 0.011, 0.0011, 28, 8); donustur(h, (0, 0.0435, 0.0013))  # deliğin içinden geçer, yerde yatar (2026-12-15)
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
    # 2026-12-16 mobil sadeleştirme: 10,2 bin -> ~3,5 bin üçgen (paket pahı 4 -> 3 kesim, dikiş dişleri pahsız, mendil alt bölme 2 -> 1)
    kutu('Paket', (0.2, 0.12, 0.05), (0, 0, 0.025), 0.9, 3, alt=1)
    # iki uçta ısıyla yapıştırılmış tırtıklı dikiş (gerçek paketlerdeki gibi)
    for sx in (-1, 1):
        kutu('Dikis', (0.007, 0.104, 0.011), (sx * 0.1, 0, 0.025), 0.4, 2)
        for k in range(13):
            kutu('Dikis', (0.0075, 0.0035, 0.0125), (sx * 0.1, -0.048 + k * 0.008, 0.025), 0)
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
    ob = nesne('Mendil', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.0012; m2 = ob.modifiers.new('A', 'SUBSURF'); m2.levels = 1
    birlestir('Dikis')


# ======================================================================= 16-40. bölüm eşyaları (2026-12-15, kural: etkileşimli eşya basit model olmaz)
def elips(ad, r, yer, olcek=(1, 1, 1), enlem=10, dilim=20, alt=1, eski=None):
    # eski=(enlem, dilim, alt): sadeleştirilmiş parçanın dış ölçüsü eski çözünürlüktekiyle aynı kalsın diye eksen başına telafi ölçeği
    if eski: olcek = tuple(a * b for a, b in zip(olcek, telafi(eski, (enlem, dilim, alt))))
    o = kure(ad, r, enlem, dilim, alt); return donustur(o, yer, (0, 0, 0), olcek)

# ---- 2026-12-16 mobil sadeleştirme yardımcıları
_OLCU = {}
def kure_olcu(enlem, dilim, alt):
    """birim kürenin (alt bölme uygulanmış) eksen başına yarı genişliği"""
    k = (enlem, dilim, alt)
    if k not in _OLCU:
        o = kure('_olcu', 1.0, enlem, dilim, alt); e = o.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = e.to_mesh()
        P = [v.co.copy() for v in me.vertices]; _OLCU[k] = tuple((max(p[i] for p in P) - min(p[i] for p in P)) / 2 for i in range(3))
        e.to_mesh_clear(); m = o.data; bpy.data.objects.remove(o, do_unlink=True); bpy.data.meshes.remove(m)
    return _OLCU[k]

def telafi(eski, yeni):
    a, b = kure_olcu(*eski), kure_olcu(*yeni); return tuple(a[i] / b[i] for i in range(3))

def ad_koru(ob):
    # etkisiz değiştirici (180° kenar ayırma hiçbir kenarı ayırmaz): alt bölmesi kaldırılan parçanın FBX mesh adı (ör. 'Gul.012')
    # dışa aktarımda eskisi gibi kalsın, Unity'deki mesh kimliği değişmesin
    m = ob.modifiers.new('K', 'EDGE_SPLIT'); m.split_angle = math.pi; m.use_edge_sharp = False; return ob

def ayi():
    # oturan peluş ayı, 28 cm (Unity'de 1,6 büyür): armut gövde, yuvarlak baş, açık renk ağız/karın/pati, kulak içi, iplik burun
    # 2026-12-16 mobil sadeleştirme: 20,5 bin -> ~5 bin üçgen (gövde/baş 6x12, küçük parçalar 4x8, hepsi alt bölmeli; kol/bacak 8 kenar)
    E = (10, 20, 1)
    elips('Govde', 0.07, (0, 0.005, 0.075), (1.05, 0.85, 1.1), 6, 12, eski=E)
    elips('Karin', 0.045, (0, -0.045, 0.072), (1, 0.35, 1.15), 4, 10, eski=E)
    elips('Bas', 0.062, (0, -0.004, 0.2), (1.08, 0.95, 0.95), 6, 12, eski=E)
    elips('Agiz', 0.026, (0, -0.056, 0.186), (1.15, 0.75, 0.85), 4, 10, eski=E)
    elips('Burun', 0.009, (0, -0.075, 0.196), (1.4, 0.8, 0.9), 6, 10, 0, eski=(8, 14, 0))
    boru('Dudak', [(-0.008, -0.074, 0.176), (-0.003, -0.077, 0.172), (0, -0.077, 0.178), (0.003, -0.077, 0.172), (0.008, -0.074, 0.176)], 0.0014, 6)
    for sx in (-1, 1):
        elips('Goz', 0.0075, (sx * 0.024, -0.054, 0.214), (1, 0.6, 1.1), 6, 10, 0, eski=(8, 14, 0))
        elips('Kulak', 0.024, (sx * 0.05, 0.004, 0.252), (1, 0.6, 1), 4, 8, eski=E)
        elips('KulakIc', 0.015, (sx * 0.051, -0.008, 0.25), (1, 0.4, 1), 4, 8, eski=E)
        o = boru('Kol', [(sx * 0.062, -0.005, 0.115), (sx * 0.082, -0.02, 0.085), (sx * 0.078, -0.035, 0.058)], [0.023, 0.022, 0.021], 8); o.modifiers.new('A', 'SUBSURF').levels = 1
        elips('Pati', 0.017, (sx * 0.076, -0.042, 0.05), (1, 0.8, 1), 4, 8, eski=E)
        o = boru('Bacak', [(sx * 0.042, -0.01, 0.03), (sx * 0.048, -0.05, 0.026), (sx * 0.05, -0.075, 0.028)], [0.028, 0.026, 0.025], 8); o.modifiers.new('A', 'SUBSURF').levels = 1
        elips('Taban', 0.02, (sx * 0.05, -0.098, 0.03), (1, 0.3, 1.15), 4, 8, eski=E)
    for ad in ('Goz', 'Kulak', 'KulakIc', 'Kol', 'Pati', 'Bacak', 'Taban'): birlestir(ad)

def _terlik_tek(x, uz, gen, motif):
    cev = [(px * gen / 0.1 + x, py * uz / 0.27) for px, py in taban_cevre(0.27, 0.1, 0.085)]
    o = kalip('Taban', cev, 0.0, 0.016, 0); m = o.modifiers.new('B', 'BEVEL'); m.width = 0.004; m.segments = 3
    kalip('Ic', [(x + (px - x) * 0.9, py * 0.94) for px, py in cev], 0.0155, 0.02, 0)
    # peluş kapalı burun: önde kubbe, topuk açık
    bm = bmesh.new(); hal = []
    for i in range(9):
        t = i / 8; y = -uz * 0.5 + 0.003 + t * uz * 0.56
        e_ = math.sin(min(1, t * 1.25) * math.pi / 2) ** 0.6  # burun ucu kapalı: genişlik ve yükseklik sıfırdan açılır
        w = gen * 0.53 * max(0.08, e_); h = 0.002 + 0.044 * e_
        hal.append([bm.verts.new((x + w * math.cos(a), y, 0.016 + h * math.sin(a))) for a in [k * math.pi / 10 for k in range(11)]])
    for a, b in zip(hal, hal[1:]):
        for k in range(10): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    ob = nesne('Ust', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.007; m.offset = 1; ob.modifiers.new('A', 'SUBSURF').levels = 1
    yz = -uz * 0.5 + 0.012 + uz * 0.55; boru('Kenar', [(x - gen * 0.5, yz, 0.017), (x - gen * 0.42, yz, 0.04), (x, yz, 0.053), (x + gen * 0.42, yz, 0.04), (x + gen * 0.5, yz, 0.017)], 0.006, 8)
    def yuz(fy, fx=0.0):  # üst yüzeyin dış noktası: fy = -0.5 (burun ucu) .. 0.06 (ağız), fx = -1..1 yan
        y = fy * uz; t = min(1.0, max(0.0, (y - (-uz * 0.5 + 0.003)) / (uz * 0.56)))
        e_ = math.sin(min(1, t * 1.25) * math.pi / 2) ** 0.6; w = gen * 0.53 * max(0.08, e_); h = 0.002 + 0.044 * e_
        a = math.acos(max(-1.0, min(1.0, fx)))
        return (x + (w + 0.007) * math.cos(a), y, 0.016 + (h + 0.007) * math.sin(a))
    if motif == 1:  # kedi: iki üçgen kulak, göz, pembe burun, bıyık
        for e in (-1, 1):
            px, py, pz = yuz(-0.02, e * 0.45)
            o = torna('Kulak', [(0, -0.004), (0.011, -0.004), (0.0, 0.02)], 12); donustur(o, (px, py, pz - 0.002), (-10, e * 25, 0), (1, 0.55, 1))
            px, py, pz = yuz(-0.2, e * 0.35); elips('Goz', 0.0048, (px, py, pz - 0.001), (1, 0.7, 1.2), 6, 12, 0)
        px, py, pz = yuz(-0.3); elips('Burun', 0.005, (px, py, pz), (1.3, 0.8, 0.8), 6, 12, 0)
        for e in (-1, 1):
            for d in (-1, 1):
                px, py, pz = yuz(-0.31, e * 0.25); boru('Biyik', [(px, py, pz + d * 0.002), (px + e * 0.022, py + 0.004, pz - 0.002 + d * 0.005)], 0.0007, 4)
    elif motif == 2:  # ördek: turuncu yassı gaga (burnun önünde), göz, tepede tüy
        px, py, pz = yuz(-0.33)
        o = torna('Gaga', [(0, -0.002), (0.017, -0.002), (0.018, 0.008), (0.013, 0.022), (0, 0.025)], 16); donustur(o, (px, py + 0.004, pz - 0.006), (100, 0, 0), (1, 1, 0.45))
        for e in (-1, 1):
            px, py, pz = yuz(-0.16, e * 0.4); elips('Goz', 0.005, (px, py, pz - 0.001), (1, 0.7, 1.2), 6, 12, 0)
        px, py, pz = yuz(0.0)
        boru('Tuy', [(px, py, pz - 0.003), (px + 0.004, py + 0.004, pz + 0.012), (px - 0.002, py + 0.008, pz + 0.018)], [0.004, 0.003, 0.0015], 6)
    else:  # düz: dikiş şeridi
        boru('Dikis', [yuz(-0.12, f) for f in (-0.95, -0.5, 0, 0.5, 0.95)], 0.002, 6)

def terlik_cift(motif):
    uz, gen = 0.17, 0.065
    for e in (-1, 1): _terlik_tek(e * gen * 0.6, uz, gen, motif)
    for ad in ('Taban', 'Ic', 'Ust', 'Kenar', 'Kulak', 'Goz', 'Biyik', 'Burun', 'Gaga', 'Tuy', 'Dikis'): birlestir(ad)

def kumanda():
    # TV kumandası 5 x 2,2 x 17 cm: yuvarlak kenarlı gövde, altı kavisli, üstte kırmızı güç, yön haçı + Tamam, sayı tuşları, ses/kanal,
    # önde kızılötesi pencere; arka uçta (+Y) pil kapağı oyuğu
    kutu('Govde', (0.05, 0.17, 0.02), (0, 0, 0.011), 0.9, 4)
    kutu('Pencere', (0.03, 0.004, 0.008), (0, -0.0855, 0.012), 0.5, 2)
    o = torna('Guc', [(0, 0), (0.0055, 0), (0.0055, 0.003), (0, 0.0035)], 16); donustur(o, (0, -0.066, 0.021))
    o = torna('Yon', [(0, 0), (0.014, 0), (0.014, 0.0025), (0, 0.003)], 24); donustur(o, (0, -0.036, 0.021))
    o = torna('Tamam', [(0, 0), (0.0055, 0), (0.0055, 0.004), (0, 0.0045)], 16); donustur(o, (0, -0.036, 0.021))
    for i in range(9):
        kutu('Tus', (0.009, 0.007, 0.003), ((i % 3 - 1) * 0.013, -0.01 + (i // 3) * 0.011, 0.0215), 0.6, 2)
    for sx in (-1, 1):
        kutu('SesTus', (0.008, 0.02, 0.003), (sx * 0.016, 0.034, 0.0215), 0.6, 2)
    kutu('PilKapagi', (0.036, 0.05, 0.002), (0, 0.05, 0.0213), 0.3, 2)
    for ad in ('Tus', 'SesTus'): birlestir(ad)

def fener():
    # el feneri yatar: eksen Y (cam -Y), eksen yüksekliği 3,25 cm. Gövde konik, tırtıklı kavrama halkaları, kafa geniş,
    # cam önde (Cam ayrı parça, oyunda yanar), üstte kaydırmalı düğme, arka uçta kordon halkası, üstte pil kapağı
    H = 0.0325
    def eks(o): return donustur(o, (0, 0, H), (90, 0, 0))
    o = torna('Govde', [(0, -0.085), (0.021, -0.085), (0.024, -0.08), (0.024, -0.02), (0.026, 0.02), (0.026, 0.06), (0, 0.06)], 32); eks(o)
    o = torna('Bas', [(0, 0.058), (0.027, 0.058), (0.031, 0.07), (0.033, 0.1), (0.034, 0.104), (0.034, 0.112), (0.029, 0.112), (0.029, 0.108), (0, 0.108)], 36); eks(o)
    o = torna('Cam', [(0, 0.1085), (0.029, 0.1085), (0.029, 0.110), (0, 0.111)], 32); eks(o)
    for i in range(5):
        h = halka('Kavrama', 0.0245, 0.0022, 32, 6); donustur(h, (0, 0.06 - 0.012 * i - 0.004, H), (90, 0, 0))
    o = torna('Kuyruk', [(0, -0.092), (0.022, -0.092), (0.023, -0.086), (0, -0.086)], 32); eks(o)
    h = halka('Kordon', 0.008, 0.002, 16, 6); donustur(h, (0, 0.1, H), (0, 90, 0))
    kutu('Dugme', (0.016, 0.024, 0.008), (0, -0.02, H + 0.025), 0.7, 3)
    kutu('PilYuvasi', (0.03, 0.05, 0.003), (0, 0.05, H + 0.0235), 0.4, 2)
    birlestir('Kavrama')
    for o in bpy.context.scene.objects:  # cam +Y'de kalır (Unity +z, eski fenerle aynı yön): Z çevresinde 180°
        o.data.transform(Matrix.Rotation(math.pi, 4, 'Z'))

def kek():
    # iki katlı misafir keki porselen ayaklı tabakta: krema şeritleri, akan krema damlaları, tepede çilekler, krema gülleri
    # 2026-12-16 mobil sadeleştirme: 10,8 bin -> ~3,5 bin üçgen (dilimler 48/40 -> 28/24, krema 24/20, gül/çilek alt bölmesiz, damla 8 -> 5 kenar)
    torna('Altlik', [(0, 0), (0.06, 0), (0.062, 0.006), (0.02, 0.02), (0.016, 0.07), (0.03, 0.08), (0.138, 0.085), (0.142, 0.095), (0.133, 0.095), (0, 0.09)], 28)
    torna('Kat1', [(0, 0.09), (0.12, 0.09), (0.122, 0.094), (0.122, 0.16), (0.118, 0.165), (0, 0.165)], 28)
    torna('Krema1', [(0, 0.163), (0.123, 0.163), (0.126, 0.168), (0.122, 0.176), (0, 0.177)], 24, alt=1)
    torna('Kat2', [(0, 0.177), (0.075, 0.177), (0.077, 0.181), (0.077, 0.232), (0.073, 0.237), (0, 0.237)], 24)
    torna('Krema2', [(0, 0.235), (0.078, 0.235), (0.081, 0.24), (0.075, 0.248), (0, 0.249)], 20, alt=1)
    for i in range(16):  # akan damlalar: kat kenarından aşağı farklı boyda
        a = 2 * math.pi * i / 16; L = 0.012 + 0.02 * (0.5 + 0.5 * math.sin(i * 2.3))
        c, s_ = math.cos(a), math.sin(a); r = 0.1235
        boru('Akinti', [(c * r, s_ * r, 0.168), (c * (r + 0.001), s_ * (r + 0.001), 0.168 - L * 0.6), (c * r, s_ * r, 0.168 - L)], [0.006, 0.0055, 0.0065], 5)
    for i in range(12):  # alt kat kenarında krema gülleri
        a = 2 * math.pi * (i + 0.5) / 12; c, s_ = math.cos(a) * 0.1, math.sin(a) * 0.1
        o = ad_koru(torna('Gul', [(0, 0), (0.011, 0.0), (0.012, 0.006), (0.006, 0.012), (0.002, 0.018), (0, 0.019)], 8)); donustur(o, (c, s_, 0.175), (0, 0, i * 25))
    for i in range(3):  # çilek: sivri ucu yukarıda, dibinde yeşil yaprak tacı
        a = math.radians(i * 120 + 20); c, s_ = math.cos(a) * 0.035, math.sin(a) * 0.035
        # alt bölme kalktı: uç eski yumuşatılmış yükseklikte (0,0295) kalsın
        o = ad_koru(torna('Cilek', [(0, 0), (0.0115, 0.0), (0.0145, 0.008), (0.0125, 0.017), (0.0075, 0.025), (0, 0.0295)], 10)); donustur(o, (c, s_, 0.247))
        for k_ in range(5):
            b = math.radians(k_ * 72 + i * 20)
            boru('Yaprak', [(c + 0.006 * math.cos(b), s_ + 0.006 * math.sin(b), 0.25), (c + 0.017 * math.cos(b), s_ + 0.017 * math.sin(b), 0.249)], [0.0035, 0.0012], 5)
    for ad in ('Akinti', 'Gul', 'Cilek', 'Yaprak'): birlestir(ad)

def termos():
    # termos 12 cm çap, 34 cm: gövde, kauçuk kavrama bandı, omuz, kapak-bardak, önde basmalı dökme ağzı, yanda sap
    torna('Govde', [(0, 0), (0.056, 0), (0.06, 0.006), (0.06, 0.24), (0.056, 0.255), (0.044, 0.268), (0, 0.268)], 40)
    torna('Bant', [(0, 0.08), (0.0615, 0.08), (0.0615, 0.17), (0, 0.17)], 40)
    torna('Taban', [(0, -0.001), (0.057, -0.001), (0.0605, 0.004), (0.0605, 0.016), (0, 0.016)], 40)
    torna('Boyun', [(0, 0.266), (0.04, 0.266), (0.04, 0.288), (0, 0.288)], 32)
    torna('Kapak', [(0, 0.286), (0.046, 0.286), (0.048, 0.29), (0.046, 0.335), (0.04, 0.342), (0, 0.343)], 36)
    o = boru('Agiz', [(0, -0.03, 0.28), (0, -0.05, 0.282), (0, -0.058, 0.276)], [0.011, 0.009, 0.007], 14)
    kutu('Dugme', (0.016, 0.016, 0.008), (0, -0.02, 0.292), 0.7, 3)
    boru('Sap', [(0.058, 0, 0.21), (0.085, 0, 0.2), (0.09, 0, 0.14), (0.085, 0, 0.09), (0.058, 0, 0.08)], 0.009, 12)

def lastik_tavuk():
    # şaka lastik tavuğu 27 cm: uzun sarkık gövde, ince uzun boyun, kırmızı ibik ve sakal, turuncu gaga, çarpı gözler, cılız bacaklar
    elips('Govde', 0.06, (0, 0.025, 0.075), (0.9, 1.45, 0.75))
    o = boru('Kuyruk', [(0, 0.1, 0.09), (0, 0.125, 0.12), (0, 0.13, 0.14)], [0.03, 0.022, 0.01], 12); o.modifiers.new('A', 'SUBSURF').levels = 1
    o = boru('Boyun', [(0, -0.05, 0.1), (0, -0.075, 0.15), (0, -0.088, 0.19)], [0.022, 0.016, 0.017], 14); o.modifiers.new('A', 'SUBSURF').levels = 1
    elips('Bas', 0.028, (0, -0.095, 0.215), (0.85, 1.15, 1))
    for i in range(4):
        elips('Ibik', 0.011 - i * 0.0012, (0, -0.112 + i * 0.012, 0.243 - i * 0.002), (0.5, 0.9, 1.3), 6, 12, 0)
    o = torna('Gaga', [(0, 0), (0.009, 0), (0.007, 0.012), (0, 0.024)], 12); donustur(o, (0, -0.118, 0.212), (90, 0, 0), (1, 1, 0.7))
    elips('Sakal', 0.009, (0, -0.118, 0.19), (0.5, 0.7, 1.4), 6, 12, 0)
    for sx in (-1, 1):
        g1 = kutu('Goz', (0.0025, 0.013, 0.0025), (0, 0, 0), 0.4, 1); donustur(g1, (sx * 0.023, -0.1, 0.222), (45, 0, 0))
        g2 = kutu('Goz', (0.0025, 0.013, 0.0025), (0, 0, 0), 0.4, 1); donustur(g2, (sx * 0.023, -0.1, 0.222), (-45, 0, 0))
        boru('Bacak', [(sx * 0.028, 0.03, 0.04), (sx * 0.03, 0.025, 0.006)], 0.0045, 8)
        for b in (-30, 0, 30):
            a = math.radians(b - 90); boru('Ayak', [(sx * 0.03, 0.025, 0.004), (sx * 0.03 + 0.018 * math.cos(a), 0.025 + 0.018 * math.sin(a), 0.003)], [0.003, 0.002], 6)
    for ad in ('Ibik', 'Goz', 'Bacak', 'Ayak'): birlestir(ad)

def kavanoz():
    # kurabiye kavanozu: kalın camlı gövde (iç boşluklu), içinde kurabiyeler, vidalı kırmızı kapak + topuz, önde etiket
    dis = [(0, 0), (0.075, 0), (0.088, 0.02), (0.092, 0.05), (0.092, 0.19), (0.08, 0.218), (0.064, 0.23), (0.064, 0.246)]
    ic = [(0.058, 0.246), (0.058, 0.232), (0.074, 0.214), (0.086, 0.19), (0.086, 0.05), (0.082, 0.024), (0.07, 0.008), (0, 0.008)]
    torna('Cam', dis + ic, 48)
    for i, (x, y, z, a) in enumerate([(-0.03, -0.02, 0.03, 20), (0.032, 0.01, 0.03, -15), (0.0, 0.03, 0.035, 40), (-0.01, -0.01, 0.06, 70), (0.02, -0.03, 0.075, 110), (-0.03, 0.02, 0.085, 150)]):
        o = torna('Kurabiye', [(0, 0), (0.03, 0), (0.033, 0.006), (0.03, 0.012), (0, 0.012)], 20); donustur(o, (x, y, z), (a, a * 0.5, 0))
    torna('Kapak', [(0, 0.24), (0.07, 0.24), (0.072, 0.244), (0.072, 0.272), (0.068, 0.28), (0, 0.282)], 40)
    for i in range(3):
        h = halka('Dis', 0.072, 0.0015, 40, 6); donustur(h, (0, 0, 0.25 + i * 0.008))
    torna('Tepe', [(0, 0.28), (0.012, 0.28), (0.01, 0.287), (0.018, 0.293), (0.019, 0.3), (0.014, 0.305), (0, 0.306)], 24)
    yay_bant('Etiket', 0.0918, 0.0935, 0.09, 0.15, -125, -55, 24)
    for ad in ('Kurabiye', 'Dis'): birlestir(ad)

def tahta_kasik():
    # tahta kaşık 30 cm: yassı oval sap (ucunda delik halkası), kaşık ağzı içi çukur; ağız +Y
    o = boru('Sap', [(0, -0.15, 0.009), (0, -0.07, 0.01), (0, 0.0, 0.011), (0, 0.045, 0.012)], [0.011, 0.009, 0.0075, 0.007], 14); donustur(o, (0, 0, 0), (0, 0, 0), (1.25, 1, 0.75))
    bm = bmesh.new(); sat = []; n = 10
    for i in range(n + 1):
        t = i / n; y = 0.045 + t * 0.085; gen = 0.03 * math.sin(math.pi * (0.12 + 0.88 * t)) + 0.006
        sat.append([bm.verts.new((gen * math.sin(a), y, 0.016 - 0.012 * math.cos(a) * (0.4 + 0.6 * math.sin(math.pi * t)))) for a in [k * math.pi / 8 - math.pi / 2 for k in range(9)]])
    for a, b in zip(sat, sat[1:]):
        for k in range(8): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    ob = nesne('Agiz', bm); m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = 0.004; ob.modifiers.new('A', 'SUBSURF').levels = 1
    h = halka('Delik', 0.006, 0.0022, 16, 6); donustur(h, (0, -0.138, 0.016))

def ekmek_govde():
    # ahşap ekmek kutusu gövdesi 36 x 24 x 18 cm: içi boş, kenarları pahlı, önde oyma ekmek resmi, altta ayak çıtaları
    kutu('Taban', (0.36, 0.24, 0.02), (0, 0, 0.012), 0.4, 2)
    for sy in (-1, 1): kutu('Duvar', (0.36, 0.02, 0.16), (0, sy * 0.11, 0.1), 0.35, 2)
    for sx in (-1, 1): kutu('Duvar', (0.02, 0.22, 0.16), (sx * 0.17, 0, 0.1), 0.35, 2)
    for sx in (-1, 1): kutu('Ayak', (0.03, 0.22, 0.008), (sx * 0.14, 0, 0.004), 0.5, 2)
    o = elips('Ekmek', 0.05, (0, -0.121, 0.1), (1, 0.12, 0.5), 10, 24, 1)
    for i in range(3): kutu('Cizik', (0.004, 0.003, 0.03), (-0.025 + i * 0.025, -0.1265, 0.105), 0.5, 1)
    kutu('Kenar', (0.37, 0.25, 0.012), (0, 0, 0.176), 0.4, 2)
    for ad in ('Duvar', 'Ayak', 'Cizik'): birlestir(ad)

def ekmek_kapak():
    # kapak 37 x 25 cm, ortası hafif kubbeli, önde topuz; orijin kapağın merkezi (oyunda açık hâli menteşeden döner)
    kutu('Kapak', (0.37, 0.25, 0.03), (0, 0, -0.012), 0.4, 3)
    o = elips('Kubbe', 0.12, (0, 0, 0.0), (1.45, 0.95, 0.18), 10, 32, 1)
    o = torna('Topuz', [(0, 0), (0.008, 0), (0.007, 0.01), (0.014, 0.016), (0.015, 0.022), (0.011, 0.027), (0, 0.028)], 20); donustur(o, (0, -0.105, 0.0))

def meyve_suyu():
    # meyve suyu kartonu 8 x 11,5 x 5 cm, üçgen çatı, sırt şeridi, önde elma resmi (kabartma, yaprak, sap), altta beyaz şerit, eğik pipet
    w, h, d = 0.08, 0.115, 0.05
    kutu('Govde', (w, d, h), (0, 0, h / 2), 0.08, 2)
    bm = bmesh.new(); v = [bm.verts.new(q) for q in ((-w / 2, -d / 2, h), (w / 2, -d / 2, h), (w / 2, d / 2, h), (-w / 2, d / 2, h), (-w / 2, 0, h + 0.022), (w / 2, 0, h + 0.022))]
    for f in ((0, 1, 5, 4), (2, 3, 4, 5), (1, 2, 5), (3, 0, 4), (3, 2, 1, 0)): bm.faces.new([v[i] for i in f])
    nesne('Cati', bm, False)
    kutu('Sirt', (w, 0.004, 0.012), (0, 0, h + 0.026), 0.3, 1)
    elips('Elma', 0.018, (0, -d / 2 - 0.001, 0.06), (1, 0.22, 0.95), 8, 20, 1)
    boru('Sap', [(0, -d / 2 - 0.004, 0.076), (0.002, -d / 2 - 0.004, 0.086)], 0.0018, 6)
    elips('Yaprak', 0.007, (0.008, -d / 2 - 0.004, 0.084), (1.3, 0.3, 0.6), 6, 12, 0)
    kutu('Serit', (w + 0.001, d + 0.001, 0.012), (0, 0, 0.022), 0.1, 1)
    boru('Pipet', [(0.02, 0.008, h + 0.01), (0.026, 0.012, h + 0.06), (0.03, 0.014, h + 0.068), (0.042, 0.016, h + 0.072)], 0.0035, 8)

def deterjan():
    # bulaşık deterjanı şişesi: yassı oval gövde (bel kavrama), omuz, vidalı kapak, uzun basmalı uç, önde etiket ve elma
    bm = bmesh.new(); hal = []; n = 32
    zs = [0, 0.006, 0.03, 0.07, 0.09, 0.11, 0.15, 0.168, 0.18, 0.188]
    rs = [(0.036, 0.021), (0.04, 0.025), (0.04, 0.025), (0.037, 0.023), (0.034, 0.021), (0.037, 0.023), (0.04, 0.025), (0.034, 0.022), (0.022, 0.017), (0.016, 0.016)]
    for z, (rx, ry) in zip(zs, rs): hal.append([bm.verts.new((rx * math.cos(2 * math.pi * i / n), ry * math.sin(2 * math.pi * i / n), z)) for i in range(n)])
    for a, b in zip(hal, hal[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    bm.faces.new(list(reversed(hal[0]))); bm.faces.new(hal[-1]); nesne('Govde', bm)
    torna('Kapak', [(0, 0.186), (0.017, 0.186), (0.018, 0.19), (0.018, 0.21), (0.014, 0.214), (0, 0.214)], 24)
    torna('Uc', [(0, 0.212), (0.007, 0.212), (0.006, 0.226), (0.003, 0.234), (0, 0.235)], 16)
    bm = bmesh.new(); hal = []
    for z in (0.05, 0.11):
        hal.append([bm.verts.new((0.0405 * math.cos(a), 0.0255 * math.sin(a), z)) for a in [math.radians(200 + k * 7) for k in range(21)]])
    for a, b in zip(hal, hal[1:]):
        for k in range(20): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    o = nesne('Etiket', bm); o.modifiers.new('S', 'SOLIDIFY').thickness = 0.0008
    elips('Elma', 0.011, (0, -0.0268, 0.08), (1, 0.25, 0.95), 8, 16, 0)
    elips('Yaprak', 0.005, (0.006, -0.0272, 0.091), (1.3, 0.3, 0.6), 6, 12, 0)

def toz_deterjan():
    # toz deterjan kutusu 15 x 7,5 x 20 cm: karton, üstte plastik taşıma sapı, renkli bant, önde köpük bulutları
    kutu('Kutu', (0.15, 0.075, 0.2), (0, 0, 0.1), 0.06, 2)
    kutu('Bant', (0.152, 0.077, 0.04), (0, 0, 0.155), 0.06, 1)
    for x, z, r in ((-0.03, 0.085, 0.022), (-0.005, 0.095, 0.026), (0.025, 0.088, 0.02), (0.045, 0.1, 0.014)):
        elips('Bulut', r, (x, -0.0385, z), (1, 0.15, 0.8), 8, 16, 1)
    for sx in (-1, 1): kutu('SapAyak', (0.01, 0.02, 0.012), (sx * 0.035, 0, 0.205), 0.4, 1)
    boru('Tutamak', [(-0.035, 0, 0.21), (-0.03, 0, 0.226), (0, 0, 0.23), (0.03, 0, 0.226), (0.035, 0, 0.21)], 0.006, 10)
    for ad in ('Bulut', 'SapAyak'): birlestir(ad)

def sabun():
    # kalıp sabun 9 x 6 x 3,5 cm: yumuşak köşeli, üstte kabartma oval, üstünde iki köpük kabarcığı
    kutu('Kalip', (0.09, 0.06, 0.035), (0, 0, 0.0175), 0.75, 4)
    elips('Kabartma', 0.022, (0, 0, 0.034), (1.4, 0.9, 0.12), 8, 24, 1)
    for x, y, r in ((0.025, 0.012, 0.008), (0.033, -0.004, 0.005)): elips('Kopuk', r, (x, y, 0.036 + r * 0.6), (1, 1, 1), 8, 14, 0)
    birlestir('Kopuk')

def kurabiye():
    # zencefilli kurabiye adam 11,5 x 16 x 2 cm, sırtüstü yatar, baş +Y: kabarık hamur, beyaz krema kenar süsü, göz, gülüş, düğmeler
    elips('Govde', 0.033, (0, 0.0, 0.01), (0.95, 1.15, 0.33), 8, 24, 1)
    elips('Bas', 0.026, (0, 0.056, 0.01), (1, 1, 0.38), 8, 24, 1)
    for sx in (-1, 1):
        o = boru('Kol', [(sx * 0.02, 0.022, 0.01), (sx * 0.045, 0.018, 0.01), (sx * 0.055, 0.012, 0.01)], [0.013, 0.012, 0.012], 12); donustur(o, (0, 0, 0), (0, 0, 0), (1, 1, 0.75))
        o = boru('Bacak', [(sx * 0.012, -0.025, 0.01), (sx * 0.022, -0.05, 0.01), (sx * 0.026, -0.065, 0.01)], [0.013, 0.013, 0.012], 12); donustur(o, (0, 0, 0), (0, 0, 0), (1, 1, 0.75))
        boru('Krema', [(sx * 0.04, 0.025, 0.02), (sx * 0.044, 0.018, 0.021), (sx * 0.04, 0.011, 0.02)], 0.0022, 6)
        boru('Krema', [(sx * 0.016, -0.055, 0.02), (sx * 0.024, -0.058, 0.021), (sx * 0.031, -0.055, 0.02)], 0.0022, 6)
        elips('Goz', 0.0035, (sx * 0.009, 0.062, 0.02), (1, 1, 0.6), 6, 12, 0)
    boru('Gulus', [(-0.009, 0.049, 0.019), (-0.004, 0.045, 0.02), (0.004, 0.045, 0.02), (0.009, 0.049, 0.019)], 0.0018, 6)
    for i in range(3): elips('Dugme', 0.004, (0, 0.012 - i * 0.014, 0.021), (1, 1, 0.6), 6, 12, 0)
    for ad in ('Kol', 'Bacak', 'Krema', 'Goz', 'Dugme'): birlestir(ad)

def elma():
    # elma 8 cm: üstü çukur, altı hafif basık, sap ve yaprak
    torna('Govde', [(0, 0.006), (0.018, 0.004), (0.032, 0.012), (0.04, 0.03), (0.04, 0.048), (0.034, 0.064), (0.022, 0.072), (0.01, 0.07), (0, 0.064)], 32, alt=1)
    boru('Sap', [(0, 0, 0.062), (0.002, 0, 0.078), (0.005, 0, 0.086)], [0.0028, 0.0024, 0.0022], 8)
    o = elips('Yaprak', 0.012, (0.016, 0, 0.08), (1.4, 0.55, 0.18), 8, 16, 1); donustur(o, (0, 0, 0), (0, -20, 0))

def _ince(o, z_esik, sx, sy, cy=0.0):
    """kutunun z_esik üstündeki köşelerini daralt (kabin, çanta ağzı)"""
    for v in o.data.vertices:
        if v.co.z > z_esik: v.co.x *= sx; v.co.y = cy + (v.co.y - cy) * sy
    o.data.update(); return o

def yildiz_cevre(R, r, n=5, cx=0.0, cy=0.0, don=90):
    return [(cx + (R if i % 2 == 0 else r) * math.cos(math.radians(don + i * 180 / n)), cy + (R if i % 2 == 0 else r) * math.sin(math.radians(don + i * 180 / n))) for i in range(2 * n)]

def araba_govde():
    # kurmalı teneke araba gövdesi, burnu +Y: yuvarlak gövde, daralan kabin, ön/arka/yan camlar, farlar, tampon, ızgara, kaput şeridi
    kutu('Govde', (0.072, 0.142, 0.03), (0, 0, 0.033), 0.45, 3)
    _ince(kutu('Kabin', (0.06, 0.068, 0.032), (0, -0.012, 0.063), 0.4, 3), 0.064, 0.85, 0.75, -0.012)
    for y, a in ((0.0185, 15), (-0.0425, -15)):
        o = kutu('Cam', (0.046, 0.003, 0.02), (0, 0, 0), 0.3, 2); donustur(o, (0, y, 0.064), (a, 0, 0))
    for sx in (-1, 1): kutu('Cam', (0.003, 0.044, 0.016), (sx * 0.0285, -0.012, 0.064), 0.3, 2)
    for sx in (-1, 1): elips('Far', 0.0065, (sx * 0.022, 0.0705, 0.037), (1, 0.45, 1), 8, 14, 0)
    for sy in (-1, 1): kutu('Tampon', (0.076, 0.007, 0.01), (0, sy * 0.0715, 0.022), 0.5, 2)
    kutu('Izgara', (0.026, 0.003, 0.009), (0, 0.0712, 0.031), 0.3, 1)
    kutu('Serit', (0.014, 0.046, 0.002), (0, 0.046, 0.0484), 0.3, 1); kutu('Serit', (0.014, 0.026, 0.002), (0, -0.058, 0.0484), 0.3, 1)
    for ad in ('Cam', 'Far', 'Tampon', 'Serit'): birlestir(ad)

def araba_teker():
    # tekerlek: lastik + jant + göbek, mil ekseni X
    o = torna('Lastik', [(0.0085, -0.006), (0.015, -0.006), (0.017, -0.0035), (0.017, 0.0035), (0.015, 0.006), (0.0085, 0.006)], 24); donustur(o, (0, 0, 0), (0, 90, 0))
    o = torna('Jant', [(0, -0.0062), (0.0092, -0.0062), (0.0095, -0.004), (0.0095, 0.004), (0.0092, 0.0062), (0, 0.0062)], 20); donustur(o, (0, 0, 0), (0, 90, 0))
    for sx in (-1, 1): elips('Gobek', 0.0035, (sx * 0.0064, 0, 0), (0.5, 1, 1), 6, 12, 0)
    birlestir('Gobek')

def kurma_anahtari():
    # kelebek kurma anahtarı: mil -Y yönüne, iki yuvarlak kanat
    boru('Mil', [(0, 0.004, 0), (0, -0.013, 0)], 0.003, 10)
    donustur(kure('Gobek', 0.0042, 8, 14), (0, -0.014, 0))
    for sx in (-1, 1): elips('Kanat', 0.009, (sx * 0.011, -0.014, 0), (1.15, 0.28, 0.8), 8, 16, 0)
    birlestir('Kanat')

def kup_susu():
    # oyuncak küpün yüz süsleri (küp 18 cm, merkezde): her yüzde kabartma çerçeve + şekil (daire, üçgen, yıldız, kalp)
    h = 0.09
    sekiller = [
        [(0.034 * math.cos(2 * math.pi * i / 24), 0.034 * math.sin(2 * math.pi * i / 24)) for i in range(24)],
        [(0, 0.04), (-0.038, -0.028), (0.038, -0.028)],
        yildiz_cevre(0.042, 0.018),
        [(0.0, -0.036)] + [(0.018 * s + 0.017 * math.cos(math.radians(a)) * s, 0.012 + 0.017 * math.sin(math.radians(a))) for s in (1,) for a in range(-40, 181, 20)]
            + [(-0.018 + 0.017 * math.cos(math.radians(a)), 0.012 + 0.017 * math.sin(math.radians(a))) for a in range(0, 221, 20)],
    ]
    yuzler = [(0, 0, 0), (180, 0, 0), (0, 90, 0), (0, -90, 0), (-90, 0, 0), (90, 0, 0)]
    for i, d in enumerate(yuzler):
        o = kalip('Sekil%d' % (i % 4), sekiller[i % 4], h - 0.002, h + 0.004, 1); donustur(o, (0, 0, 0), d)
        for (bx, by, x, y) in ((0.146, 0.01, 0, 0.068), (0.146, 0.01, 0, -0.068), (0.01, 0.146, 0.068, 0), (0.01, 0.146, -0.068, 0)):
            o = kutu('Cerceve', (bx, by, 0.006), (x, y, h + 0.001), 0.4, 1); donustur(o, (0, 0, 0), d)
    for ad in ('Sekil0', 'Sekil1', 'Sekil2', 'Sekil3', 'Cerceve'): birlestir(ad)

def koli_bandi():
    # koli bandı rulosu: karton göbek, sarılı bant, ucu kalkık
    torna('Karton', [(0.03, 0.0), (0.0385, 0.0), (0.0385, 0.05), (0.03, 0.05), (0.03, 0.0)], 40, False)
    torna('Bant', [(0.0385, 0.001), (0.06, 0.001), (0.061, 0.004), (0.061, 0.046), (0.06, 0.049), (0.0385, 0.049)], 48)
    yay_bant('Uc', 0.0608, 0.0622, 0.004, 0.046, -110, -70, 10)
    a = math.radians(-70); px, py = 0.0615 * math.cos(a), 0.0615 * math.sin(a); tx, ty = -math.sin(a), math.cos(a)
    o = kutu('Uc', (0.032, 0.0014, 0.042), (0, 0, 0), 0.2, 1); donustur(o, (px + tx * 0.016, py + ty * 0.016 - 0.002, 0.025), (0, 0, math.degrees(math.atan2(ty, tx)) - 6))
    birlestir('Uc')

def sihir_sapkasi():
    # sihirbaz şapkası + değnek: geniş kenarlı silindir şapka, kırmızı bant, önde yıldız, yanında değnek
    torna('Sapka', [(0, 0), (0.13, 0), (0.14, 0.006), (0.135, 0.014), (0.09, 0.016), (0.084, 0.02), (0.086, 0.1), (0.088, 0.17), (0.086, 0.178), (0, 0.18)], 48)
    torna('Bant', [(0.0855, 0.02), (0.0895, 0.022), (0.0895, 0.052), (0.0865, 0.054)], 48)
    o = kalip('Yildiz', yildiz_cevre(0.016, 0.007), 0.0885, 0.0925, 1); donustur(o, (0, 0, 0.037), (90, 0, 0))
    for o in (boru('Degnek', [(-0.072, 0, 0), (0.072, 0, 0)], 0.0055, 10), boru('DegnekUc', [(-0.1, 0, 0), (-0.072, 0, 0)], 0.0065, 10), boru('DegnekUc', [(0.072, 0, 0), (0.1, 0, 0)], 0.0065, 10)):
        donustur(o, (0, -0.148, 0.0065), (0, 0, -12))
    birlestir('DegnekUc')

def vazo():
    # seramik vazo 35 cm (eski profil), iki krem şerit, nokta deseni, içinde çiçek (sap, yapraklar, beş taç yaprak, göbek)
    torna('Govde', [(0, 0), (0.072, 0), (0.09, 0.054), (0.099, 0.135), (0.077, 0.225), (0.041, 0.279), (0.045, 0.324), (0.063, 0.351), (0.056, 0.354), (0.045, 0.349), (0.032, 0.315), (0, 0.3)], 40)
    for z, R in ((0.12, 0.0975), (0.2, 0.0838)): h = halka('Serit', R, 0.0055, 48, 8); donustur(h, (0, 0, z))
    for i in range(10):
        a = 2 * math.pi * (i + 0.5) / 10; donustur(kure('Nokta', 0.0065, 6, 10), (math.cos(a) * 0.0945, math.sin(a) * 0.0945, 0.16))
    boru('Sap', [(0, 0, 0.3), (0.004, -0.004, 0.36), (0.002, -0.012, 0.41), (0, -0.018, 0.43)], [0.006, 0.0055, 0.005, 0.0045], 8)
    for (x, y, z, a, b) in ((0.024, -0.006, 0.36, 0, 25), (-0.02, -0.01, 0.385, 180, 25)):
        o = elips('Yaprak', 0.022, (0, 0, 0), (1.2, 0.45, 0.12), 8, 14, 1); donustur(o, (x, y, z), (0, -b if a == 0 else b, 0))
    for i in range(5):
        a = 2 * math.pi * i / 5; o = elips('Tac', 0.021, (0, 0, 0), (1.0, 0.75, 0.32), 8, 14, 1)
        donustur(o, (math.cos(a) * 0.022, -0.02 + math.sin(a) * 0.022, 0.435), (0, -12, math.degrees(a)))
    donustur(kure('Gobek', 0.013, 8, 14), (0, -0.02, 0.442), (0, 0, 0), (1, 1, 0.7))
    for ad in ('Serit', 'Nokta', 'Yaprak', 'Tac'): birlestir(ad)

def cay_tepsisi():
    # bakır çay tepsisi 40 x 26 cm: kenarlı, kıvrık kulplu; dört ince belli bardak tabağıyla, kaşıklar, kapaklı şekerlik
    kutu('Taban', (0.40, 0.26, 0.01), (0, 0, 0.005), 0.3, 3)
    for sy in (-1, 1): kutu('Kenar', (0.42, 0.012, 0.026), (0, sy * 0.135, 0.013), 0.45, 2)
    for sx in (-1, 1): kutu('Kenar', (0.012, 0.27, 0.026), (sx * 0.205, 0, 0.013), 0.45, 2)
    for sx in (-1, 1): boru('Kulp', [(sx * 0.208, -0.05, 0.022), (sx * 0.228, -0.04, 0.03), (sx * 0.234, 0, 0.032), (sx * 0.228, 0.04, 0.03), (sx * 0.208, 0.05, 0.022)], 0.0055, 10)
    tabak = [(0, 0), (0.025, 0), (0.028, 0.004), (0.042, 0.010), (0.044, 0.013), (0.040, 0.013), (0.026, 0.008), (0, 0.008)]
    bardak = [(0, 0), (0.020, 0), (0.021, 0.006), (0.016, 0.030), (0.018, 0.045), (0.024, 0.075), (0.022, 0.075), (0.020, 0.062), (0, 0.062)]
    for x, y in ((-0.13, -0.055), (-0.13, 0.055), (-0.035, -0.055), (-0.035, 0.055)):
        o = torna('Tabak', tabak, 28); donustur(o, (x, y, 0.01))
        o = torna('Bardak', bardak, 24); donustur(o, (x, y, 0.018))
        boru('Kasik', [(x + 0.018, y - 0.024, 0.021), (x + 0.03, y, 0.021), (x + 0.036, y + 0.014, 0.022)], [0.0018, 0.0018, 0.004], 6)
    torna('Sekerlik', [(0, 0), (0.025, 0), (0.035, 0.02), (0.036, 0.045), (0.031, 0.05), (0, 0.05)], 28); donustur(bpy.data.objects['Sekerlik'], (0.11, 0, 0.01))
    torna('SekerlikKapak', [(0, 0), (0.033, 0), (0.034, 0.006), (0.02, 0.014), (0, 0.016)], 28); donustur(bpy.data.objects['SekerlikKapak'], (0.11, 0, 0.06))
    donustur(kure('Topuz', 0.008, 8, 12), (0.11, 0, 0.08))
    for ad in ('Kenar', 'Kulp', 'Tabak', 'Bardak', 'Kasik'): birlestir(ad)

def cizme():
    # bir çift sarı yağmur çizmesi: içi boş konç (ağız kenarı kalın), burun -Y, koyu taban, konçta bant
    for x in (-0.07, 0.07):
        o = torna('Konc', [(0, 0.03), (0.05, 0.03), (0.052, 0.12), (0.054, 0.22), (0.056, 0.275), (0.058, 0.282), (0.054, 0.288), (0.0475, 0.283), (0.0465, 0.25), (0, 0.25)], 32); donustur(o, (x, 0.02, 0), (0, 0, 0), (1, 1.05, 1))
        o = torna('Ic', [(0, 0.252), (0.0466, 0.252), (0.0472, 0.282), (0.0478, 0.283)], 32); donustur(o, (x, 0.02, 0), (0, 0, 0), (1, 1.05, 1))
        elips('Ayak', 0.06, (x, -0.04, 0.04), (0.9, 1.65, 0.62), 10, 24, 1)
        o = kalip('Taban', [(0.055 * math.cos(2 * math.pi * i / 28) * (1 if math.sin(2 * math.pi * i / 28) < 0.3 else 0.95), -0.04 + 0.105 * math.sin(2 * math.pi * i / 28)) for i in range(28)], 0.0, 0.014, 1)
        donustur(o, (x, 0, 0))
        h = halka('Bant', 0.0545, 0.0035, 32, 6); donustur(h, (x, 0.02, 0.23), (0, 0, 0), (1, 1.05, 1))
    for ad in ('Konc', 'Ic', 'Ayak', 'Taban', 'Bant'): birlestir(ad)

def ayakkabi_cift():
    # babanın bir çift kahverengi deri ayakkabısı (Sv20 ayakkabılığı, 2026-12-27): yuvarlak burunlu gövde (burun -Y), koyu kalın taban,
    # topuk, arkada koyu ağız, üstte bağcıklar; teki 26 cm, çift arası 2 cm
    for x in (-0.056, 0.056):
        elips('Ust', 0.06, (x, -0.004, 0.034), (0.8, 2.1, 0.58), 12, 28, 0)
        o = kalip('Taban', [(px, py - 0.004) for px, py in taban_cevre(0.262, 0.1, 0.086)], 0.0, 0.014, 0)
        m = o.modifiers.new('B', 'BEVEL'); m.width = 0.003; m.segments = 2; donustur(o, (x, 0, 0))
        kutu('Topuk', (0.07, 0.05, 0.02), (x, 0.094, 0.01), 0.4, 2)
        elips('Ic', 0.05, (x, 0.05, 0.063), (0.56, 0.95, 0.12), 6, 18, 0)
        for i, y in enumerate((-0.034, -0.016, 0.002)):
            z = 0.034 + 0.0348 * math.sqrt(max(0.0, 1 - ((y + 0.004) / 0.126) ** 2)) + 0.001
            boru('Bag', [(x - 0.021, y, z - 0.003), (x, y + 0.002, z + 0.001), (x + 0.021, y, z - 0.003)], 0.0022, 6)
    for ad in ('Ust', 'Taban', 'Topuk', 'Ic', 'Bag'): birlestir(ad)

def resim_defteri():
    # spiralli resim defteri 34 x 48 cm, düz yatar, spiral +Y: karton kapak, krem sayfa (üstünde güneşli ev çizimi), tel spiral, köşe bantları
    kutu('Kapak', (0.34, 0.48, 0.006), (0, 0, 0.003), 0.2, 2)
    kutu('Sayfa', (0.33, 0.462, 0.007), (0, -0.007, 0.0095), 0.1, 2)
    for i in range(12):
        h = halka('Spiral', 0.008, 0.0013, 16, 6); donustur(h, (-0.154 + i * 0.028, 0.229, 0.008), (0, 90, 0))
    kalip('Gunes', yildiz_cevre(0.035, 0.024, 10, 0.08, 0.13), 0.0130, 0.0136, 0)
    kalip('Ev', [(-0.1, -0.12), (0.02, -0.12), (0.02, -0.02), (-0.04, 0.04), (-0.1, -0.02)], 0.0130, 0.0136, 0)
    kalip('Cati', [(-0.11, -0.02), (-0.04, 0.05), (0.03, -0.02), (0.03, -0.008), (-0.04, 0.062), (-0.11, -0.008)], 0.0136, 0.0140, 0)
    kalip('Kapi', [(-0.05, -0.12), (-0.03, -0.12), (-0.03, -0.08), (-0.05, -0.08)], 0.0136, 0.0140, 0)
    for sx in (-1, 1):
        o = kutu('KoseBant', (0.06, 0.022, 0.002), (0, 0, 0), 0.3, 1); donustur(o, (sx * 0.148, -0.218, 0.0135), (0, 0, -sx * 40))
    for ad in ('Spiral', 'KoseBant'): birlestir(ad)

def el_cantasi():
    # annenin el çantası 30 x 12 x 20 cm: üste doğru daralan deri gövde, kapak, pirinç kilit, kavisli sap, dikiş çizgisi
    _ince(kutu('Govde', (0.3, 0.12, 0.2), (0, 0, 0.1), 0.35, 3), 0.15, 0.9, 0.78)
    _ince(kutu('Kapak', (0.276, 0.1, 0.06), (0, -0.002, 0.175), 0.4, 3), 0.18, 0.95, 0.9, -0.002)
    for sy in (-1, 1): kutu('Kapak', (0.25, 0.006, 0.07), (0, sy * 0.049, 0.16), 0.45, 2)
    kutu('Kilit', (0.04, 0.008, 0.024), (0, -0.054, 0.14), 0.4, 2)
    donustur(kure('Topuz', 0.006, 8, 12), (0, -0.06, 0.148))
    boru('Kulp', [(-0.085, 0, 0.198), (-0.08, 0, 0.25), (-0.045, 0, 0.29), (0, 0, 0.3), (0.045, 0, 0.29), (0.08, 0, 0.25), (0.085, 0, 0.198)], 0.0075, 12)
    for sx in (-1, 1): kutu('KulpAyak', (0.026, 0.03, 0.016), (sx * 0.085, 0, 0.2), 0.45, 2)
    kutu('Dikis', (0.29, 0.122, 0.003), (0, 0, 0.03), 0.2, 1)
    for ad in ('Kapak', 'KulpAyak'): birlestir(ad)

def _kusak(ad, R, yari):
    """küre yüzeyini saran şerit (ekvator bandı), merkez orijin"""
    pr = [(R * 0.9, -yari)] + [(math.sqrt(R * R - z * z), z) for z in [-yari + 2 * yari * i / 6 for i in range(7)]] + [(R * 0.9, yari)]
    return torna(ad, pr, 40)

def kucuk_top():
    # 12 cm lastik top: mavi gövde, sarı ekvator bandı, krem dikey bant
    donustur(kure('Top', 0.06, 16, 32), (0, 0, 0.06))
    o = _kusak('Serit1', 0.0604, 0.015); donustur(o, (0, 0, 0.06))
    o = _kusak('Serit2', 0.0608, 0.015); donustur(o, (0, 0, 0.06), (90, 0, 0))

def yumak():
    # yün yumağı (merkez orijin, r 5 cm): çekirdek, iki tonda çapraz sarımlar, yerde kıvrılan uç
    # 2026-12-16 mobil sadeleştirme: 15.0 bin -> ~3,7 bin üçgen (sarım 3->2 tel, halka 40x6 -> 20x4, çekirdek 12x24 -> 10x20)
    kure('Top', 0.047, 10, 20)
    don = [(0, 0, 0), (90, 0, 0), (40, 60, 0), (-40, 60, 0), (70, -50, 20), (20, 120, 70), (-65, 15, 40), (55, 160, -30), (10, -75, 55), (-25, 100, -60)]
    for i, d in enumerate(don):
        for k in range(2):
            h = halka('SarimA' if i % 2 == 0 else 'SarimB', 0.049 - k * 0.0022, 0.0034, 20, 4); donustur(h, (0, 0, 0), (d[0] + k * 10, d[1] + k * 7, d[2]))
    boru('Ip', [(0.03, -0.035, -0.022), (0.04, -0.05, -0.04), (0.06, -0.075, -0.0475), (0.09, -0.09, -0.0475), (0.12, -0.08, -0.0475), (0.14, -0.095, -0.0475)], 0.0026, 8)
    for ad in ('SarimA', 'SarimB'): birlestir(ad)

def ucurtma():
    # yere bırakılmış uçurtma (düz yatar): baklava yelken, iki renkli üçgen panel, çapraz çıtalar, zikzak kuyruk ve fiyonklar (kuyruk -X)
    cx = 0.05
    kalip('Yelken', [(0.17, 0), (cx, 0.16), (-0.225, 0), (cx, -0.16)], 0.004, 0.0075, 0)
    kalip('Desen', [(cx, 0), (0.17, 0), (cx, 0.16)], 0.0075, 0.0082, 0); kalip('Desen', [(cx, 0), (-0.225, 0), (cx, -0.16)], 0.0075, 0.0082, 0)
    boru('Cita', [(-0.225, 0, 0.0105), (0.17, 0, 0.0105)], 0.0035, 8); boru('Cita', [(cx, -0.16, 0.0115), (cx, 0.16, 0.0115)], 0.0035, 8)
    p = [(-0.225, 0, 0.004)]
    for i in range(5): p.append((p[-1][0] - 0.075, (1 if i % 2 == 0 else -1) * 0.03, 0.004))
    o = boru('Kurdele', p, 0.0045, 8); donustur(o, (0, 0, 0), (0, 0, 0), (1, 1, 0.6))
    for i in (2, 4):
        for s in (-1, 1): elips('Fiyonk', 0.014, (p[i][0], p[i][1] + s * 0.016, 0.006), (0.8, 1.2, 0.35), 6, 12, 0)
        donustur(kure('Fiyonk', 0.005, 6, 10), (p[i][0], p[i][1], 0.007))
    for ad in ('Desen', 'Cita', 'Fiyonk'): birlestir(ad)

def sandik_govde():
    # tahta oyuncak sandığı 70 x 42 x 40 cm (kapaksız gövde), önü -Y: tahta duvarlar, tahta aralığı oluklar, iki boyalı kuşak, köşe dikmeleri, yan kulplar, ayaklar
    w, h, d, t, tb = 0.7, 0.4, 0.42, 0.025, 0.04; yh = h - tb
    for x in (-1, 1):
        for y in (-1, 1): kutu('Ayak', (0.05, 0.05, tb), (x * (w / 2 - 0.04), y * (d / 2 - 0.04), tb / 2), 0.35, 2)
    kutu('Govde', (w, d, 0.02), (0, 0, tb + 0.01), 0.15, 2)
    for sy in (-1, 1): kutu('Govde', (w, t, yh), (0, sy * (d / 2 - t / 2), tb + yh / 2), 0.12, 2)
    for sx in (-1, 1): kutu('Govde', (t, d - 2 * t, yh), (sx * (w / 2 - t / 2), 0, tb + yh / 2), 0.12, 2)
    for z in (tb + yh / 3, tb + 2 * yh / 3):
        for sy in (-1, 1): kutu('Oluk', (w - 0.02, t + 0.002, 0.004), (0, sy * (d / 2 - t / 2), z), 0.2, 1)
        for sx in (-1, 1): kutu('Oluk', (t + 0.002, d - 0.02, 0.004), (sx * (w / 2 - t / 2), 0, z), 0.2, 1)
    for z in (tb + 0.07, h - 0.05): kutu('Desen', (w + 0.006, t + 0.006, 0.035), (0, -d / 2 + t / 2, z), 0.3, 2)
    for x in (-1, 1):
        for y in (-1, 1): kutu('Kose', (0.035, 0.035, yh), (x * (w / 2 - 0.012), y * (d / 2 - 0.012), tb + yh / 2), 0.3, 2)
    for sx in (-1, 1):
        boru('Kulp', [(sx * w / 2, -0.06, 0.28), (sx * (w / 2 + 0.02), -0.05, 0.27), (sx * (w / 2 + 0.024), 0, 0.265), (sx * (w / 2 + 0.02), 0.05, 0.27), (sx * w / 2, 0.06, 0.28)], 0.008, 10)
    for ad in ('Ayak', 'Govde', 'Oluk', 'Desen', 'Kose', 'Kulp'): birlestir(ad)

def sandik_kapak():
    # sandık kapağı; orijin arka menteşe kenarı, kapak -Y yönünde uzanır: tahta kapak, oluklar, boyalı kuşak, pirinç mandal, menteşeler
    w, d = 0.7, 0.42
    kutu('Kapak', (w + 0.02, d + 0.012, 0.03), (0, -d / 2, 0.015), 0.15, 2)
    for x in (-0.12, 0.12): kutu('Oluk', (0.004, d + 0.004, 0.0302), (x, -d / 2, 0.015), 0.2, 1)
    kutu('Kusak', (w + 0.024, 0.05, 0.012), (0, -d / 2, 0.032), 0.3, 2)
    kutu('Mandal', (0.06, 0.012, 0.05), (0, -d - 0.008, -0.012), 0.3, 2)
    donustur(kure('Percin', 0.006, 6, 10), (0, -d - 0.015, -0.02))
    for x in (-0.22, 0.22): o = boru('Mentese', [(x - 0.03, 0.004, 0.0), (x + 0.03, 0.004, 0.0)], 0.007, 10)
    birlestir('Oluk'); birlestir('Mentese')

def muzik_govde():
    # ceviz müzik kutusu 16 x 12 x 9 cm, kapaksız gövde, önü -Y: duvarlar, kadife iç, koyu kuşak, önde ay-yıldız kakma, küçük ayaklar
    w, h, d, t = 0.16, 0.09, 0.12, 0.012
    kutu('Govde', (w, d, t), (0, 0, t / 2 + 0.004), 0.2, 2)
    for sy in (-1, 1): kutu('Govde', (w, t, h - 0.004), (0, sy * (d / 2 - t / 2), h / 2 + 0.002), 0.2, 2)
    for sx in (-1, 1): kutu('Govde', (t, d - 2 * t, h - 0.004), (sx * (w / 2 - t / 2), 0, h / 2 + 0.002), 0.2, 2)
    kutu('Kadife', (w - 2 * t - 0.002, d - 2 * t - 0.002, 0.004), (0, 0, t + 0.006), 0.2, 1)
    kutu('Kusak', (w + 0.004, d + 0.004, 0.012), (0, 0, 0.022), 0.3, 2)
    for x in (-1, 1):
        for y in (-1, 1): donustur(kure('Ayak', 0.007, 6, 10), (x * (w / 2 - 0.014), y * (d / 2 - 0.014), 0.004), (0, 0, 0), (1, 1, 0.6))
    hil = [(0.016 * math.cos(math.radians(a)), 0.016 * math.sin(math.radians(a))) for a in range(60, 301, 15)] + [(0.006 + 0.012 * math.cos(math.radians(a)), 0.012 * math.sin(math.radians(a))) for a in range(250, 109, -15)]
    o = kalip('Kakma', hil, -0.0005, 0.0015, 0); donustur(o, (-0.012, -d / 2, 0.058), (90, 0, 0))
    o = kalip('Kakma', yildiz_cevre(0.008, 0.0035), -0.0005, 0.0015, 0); donustur(o, (0.018, -d / 2, 0.064), (90, 0, 0))
    for ad in ('Govde', 'Ayak', 'Kakma'): birlestir(ad)

def muzik_kapak():
    # kapak; orijin arka menteşe kenarı, -Y yönünde uzanır: yuvarlak kenarlı üst, ortada ay kakma, iç ayna
    w, d = 0.16, 0.12
    kutu('Ust', (w + 0.006, d + 0.004, 0.014), (0, -d / 2, 0.007), 0.35, 2)
    hil = [(0.018 * math.cos(math.radians(a)), 0.018 * math.sin(math.radians(a))) for a in range(60, 301, 15)] + [(0.007 + 0.0135 * math.cos(math.radians(a)), 0.0135 * math.sin(math.radians(a))) for a in range(250, 109, -15)]
    kalip('Kakma', [(x - 0.004, y - d / 2) for x, y in hil], 0.0138, 0.0155, 0)
    kalip('Kakma', yildiz_cevre(0.008, 0.0035, 5, 0.026, -d / 2 + 0.012), 0.0138, 0.0155, 0)
    kutu('Ayna', (w - 0.03, d - 0.03, 0.002), (0, -d / 2, -0.0002), 0.2, 1)
    birlestir('Kakma')

def muzik_ay():
    # kutunun içinde dönen ay: pirinç direk, hilal, küçük yıldız (orijin direğin dibi)
    boru('Direk', [(0, 0, 0), (0, 0, 0.062)], 0.0035, 10)
    hil = [(0.024 * math.cos(math.radians(a)), 0.024 * math.sin(math.radians(a))) for a in range(60, 301, 12)] + [(0.009 + 0.018 * math.cos(math.radians(a)), 0.018 * math.sin(math.radians(a))) for a in range(250, 109, -12)]
    o = kalip('Hilal', hil, -0.004, 0.004, 1); donustur(o, (-0.006, 0, 0.075), (90, 0, 0))
    o = kalip('Yildiz', yildiz_cevre(0.008, 0.0035), -0.0025, 0.0025, 1); donustur(o, (0.014, 0, 0.086), (90, 0, 0))

def muzik_kol():
    # kurma kolu: mil +X yönünde, iki kanatlı kelebek uç
    boru('Mil', [(-0.004, 0, 0), (0.012, 0, 0)], 0.0035, 10)
    for sz in (-1, 1): elips('Kanat', 0.011, (0.013, 0, sz * 0.012), (0.3, 0.85, 1.2), 8, 14, 0)
    donustur(kure('Gobek', 0.0045, 8, 12), (0.013, 0, 0))
    birlestir('Kanat')

def _one(o, y0=0.0):
    """Z boyunca kurulmuş nesneyi duvardan öne (-Y) çevir; z=0 -> y=y0"""
    return donustur(o, (0, y0, 0), (90, 0, 0))

def _hilal(R, r, dx, n=12):
    return [(R * math.cos(math.radians(a)), R * math.sin(math.radians(a))) for a in range(60, 301, n)] + [(dx + r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for a in range(250, 109, -n)]

def _vana(ad, alt, ust, govde_r, govde_y, kelepceler):
    boru('Boru', [(0, -0.02, alt), (0, -0.02, ust)], 0.015, 14)
    for z in kelepceler:
        h = halka('Kelepce', 0.0175, 0.004, 20, 6); donustur(h, (0, -0.02, z))
        kutu('Kelepce', (0.05, 0.012, 0.014), (0, -0.006, z), 0.4, 1)
    elips('Govde', govde_r, (0, govde_y, 0), (1, 1, 1.15), 10, 20, 1)
    for z in (-govde_r * 1.25, govde_r * 1.25): o = torna('Somun', [(0.019, -0.008), (0.021, -0.006), (0.021, 0.006), (0.019, 0.008)], 6, False); donustur(o, (0, -0.02, z))
    o = torna('Mil', [(0, 0), (0.0065, 0), (0.0065, 0.016), (0, 0.016)], 12); _one(o, govde_y - govde_r * 0.8)
    for ad2 in ('Kelepce', 'Somun'): birlestir(ad2)

def vana_govde(): _vana('VanaGovde', -0.3, 0.2, 0.027, -0.035, (0.15,))
def ana_vana_govde(): _vana('AnaVanaGovde', -0.3, 0.3, 0.032, -0.04, (-0.2, 0.2))

def vana_kol():
    # kelebek vana kolu: orijin milin ucu, kol +Z yönünde uzanır, ucunda kalın tutamak
    o = torna('Gobek', [(0, 0), (0.011, 0), (0.012, 0.004), (0.011, 0.012), (0, 0.013)], 16); _one(o, 0.004)
    kutu('Kol', (0.02, 0.01, 0.1), (0, -0.003, 0.045), 0.5, 3)
    kutu('Kol', (0.027, 0.016, 0.042), (0, -0.003, 0.078), 0.6, 3)
    birlestir('Kol')

def klozet_vanasi():
    # klozet ara musluğu: krom flanş, gövde, yan somun ve klozete giden örgülü hortum
    o = torna('Flans', [(0, 0), (0.028, 0), (0.028, 0.004), (0.02, 0.01), (0, 0.01)], 28); _one(o)
    o = torna('Govde', [(0, 0.009), (0.016, 0.009), (0.017, 0.02), (0.017, 0.048), (0.014, 0.055), (0, 0.055)], 20); _one(o)
    boru('Somun', [(-0.014, -0.035, 0), (-0.034, -0.035, 0)], 0.012, 6)
    boru('Hortum', [(-0.034, -0.035, 0), (-0.09, -0.036, -0.002), (-0.15, -0.034, -0.006), (-0.19, -0.032, -0.012)], 0.0068, 10)
    for i in range(14): h = halka('Orgu', 0.0072, 0.0009, 12, 4); donustur(h, (-0.045 - i * 0.01, -0.0355, -0.001 - i * 0.0007), (0, 90, 0))
    birlestir('Orgu')

def dugme_kapagi():
    # ocak düğme koruyucusu (2026-12-22 yeniden, gerçek ürün): ocağın ön paneline yapışan taban çerçeve, üstte menteşe pimi,
    # menteşeden sarkan kubbeli şeffaf kapak (arkası açık, 2 mm kabuk), her düğmenin önünde kubbe + çevre kaburgası (4 düğme yeri),
    # sağ altta tabana kancalanan sarı çocuk kilidi mandalı, solda yeşil etiket ve kilitli çocuk yüzü. 50 x 9 x ~5 cm.
    # Kök arka yüzün ortası (ocağa yaslanan yüz, y=0), ön -Y.
    # 2026-12-22 (A2, kubbe saydam olunca görüldü): kabartmalar ocak modelinin gerçek düğmelerine oturur (x ±0,067 / ±0,183;
    # eskiden ±0,04 / ±0,12, düğmeler kabartmaların dışında kalıyordu); kapak 50 cm, etiket ve mandal düğme aralarına alındı.
    kutu('Taban', (0.52, 0.006, 0.014), (0, -0.003, 0.038), 0.5, 2)
    kutu('Taban', (0.52, 0.006, 0.012), (0, -0.003, -0.039), 0.5, 2)
    for sx in (-1, 1): kutu('Taban', (0.012, 0.006, 0.09), (sx * 0.254, -0.003, 0), 0.5, 2)
    kutu('Taban', (0.05, 0.01, 0.006), (0.125, -0.008, -0.041), 0.5, 1)  # mandal karşılığı (tırnak yuvası)
    # şeffaf kubbe kapak: y -0.006..-0.044, z -0.044..0.032; üst kenar menteşe boğumlarına oturur
    yf = -0.044
    _tepsi('Kapak', (0.50, 0.076, 0.076), (0, -0.006, -0.006), 0.03, 4, 0.002, kes_y=0.0)
    for x in (-0.183, -0.067, 0.067, 0.183):
        elips('Kabartma', 0.026, (x, yf + 0.002, -0.006), (1, 0.32, 1), 8, 20, 0)
        h = halka('Kabartma', 0.0285, 0.0016, 24, 4); donustur(h, (x, yf - 0.0005, -0.006), (90, 0, 0))
    for x in (-0.228, 0.0, 0.228): kutu('Kabartma', (0.003, 0.003, 0.03), (x, yf - 0.0008, -0.006), 0.5, 1)
    # menteşe: pim + kapağa/tabana sırayla bağlı boğumlar
    boru('Mentese', [(-0.245, -0.009, 0.039), (0.245, -0.009, 0.039)], 0.0022, 8)
    for x in (-0.21, -0.125, -0.04, 0.04, 0.125, 0.21): boru('Mentese', [(x - 0.016, -0.009, 0.039), (x + 0.016, -0.009, 0.039)], 0.0042, 10)
    # çocuk kilidi mandalı: basmalı sarı düğme, tutunma çizgileri, alttan tabandaki yuvaya giren tırnak
    kutu('Mandal', (0.042, 0.01, 0.024), (0.125, yf - 0.003, -0.019), 0.6, 2)
    for dx in (-0.01, 0.0, 0.01): kutu('Mandal', (0.003, 0.0025, 0.016), (0.125 + dx, yf - 0.0085, -0.019), 0.5, 1)
    kutu('Mandal', (0.03, 0.004, 0.016), (0.125, yf + 0.002, -0.036), 0.4, 1)
    kutu('Mandal', (0.03, 0.032, 0.003), (0.125, -0.026, -0.0445), 0.4, 1)
    # yeşil etiket, kilitli çocuk yüzü ve üstünde küçük asma kilit simgesi
    elips('Etiket', 0.019, (-0.125, yf + 0.0005, -0.003), (1, 0.15, 1), 6, 20, 0)
    h = halka('Yuz', 0.0135, 0.0008, 24, 4); donustur(h, (-0.125, yf - 0.0022, -0.004), (90, 0, 0))
    for x in (-0.13, -0.12): elips('Yuz', 0.0018, (x, yf - 0.0024, 0.0), (1, 0.4, 1), 6, 8, 0)
    boru('Yuz', [(-0.1315, yf - 0.0026, -0.0085), (-0.125, yf - 0.0028, -0.0105), (-0.1185, yf - 0.0026, -0.0085)], 0.001, 5)
    h = halka('Yuz', 0.003, 0.0008, 12, 4); donustur(h, (-0.125, yf - 0.0024, 0.0125), (90, 0, 0))
    kutu('Yuz', (0.008, 0.0015, 0.0055), (-0.125, yf - 0.0026, 0.0095), 0.3, 1)
    for ad in ('Taban', 'Kabartma', 'Mentese', 'Mandal', 'Yuz'): birlestir(ad)

def kapi_kilidi():
    # kapı üstü kilit kasası: demir gövde, vidalar, pirinç anahtar deliği plakası, topuz, karşılık
    kutu('Govde', (0.11, 0.028, 0.085), (0, -0.004, 0), 0.3, 3)
    for x in (-0.045, 0.045):
        for z in (-0.033, 0.033): elips('Vida', 0.004, (x, -0.0185, z), (1, 0.5, 1), 6, 10, 0)
    kutu('Plaka', (0.05, 0.006, 0.06), (0, -0.021, 0), 0.5, 2)
    anahtar_deligi = [(0.0045 * math.cos(math.radians(a)), 0.006 + 0.0045 * math.sin(math.radians(a))) for a in range(-60, 241, 20)] + [(-0.004, -0.011), (0.004, -0.011)]
    o = kalip('Delik', anahtar_deligi, 0.0235, 0.0255, 0); donustur(o, (0, 0, -0.004), (90, 0, 0))
    o = torna('Topuz', [(0, 0), (0.005, 0), (0.005, 0.008), (0.011, 0.012), (0.012, 0.018), (0.009, 0.022), (0, 0.023)], 18); _one(o, -0.012); donustur(o, (-0.036, 0, 0.022))
    kutu('Karsilik', (0.035, 0.03, 0.07), (0.15, -0.004, 0), 0.3, 3)
    kutu('KarsilikDelik', (0.02, 0.003, 0.022), (0.15, -0.0195, -0.004), 0.4, 1)
    birlestir('Vida')

def kilit_dil():
    boru('Dil', [(-0.02, 0, 0), (0.02, 0, 0)], 0.008, 14)

def anahtar_askisi():
    # ev biçimli anahtar askısı 30 x 20 cm: tahta pano, çatı, pencere, pirinç kancalar, asılı iki anahtar
    ev = [(-0.15, -0.075), (0.15, -0.075), (0.15, 0.075), (0.08, 0.075), (0.08, 0.12), (-0.08, 0.12), (-0.08, 0.075), (-0.15, 0.075)]
    o = kalip('Tahta', ev, 0.0, 0.02, 0); donustur(o, (0, 0, 0), (90, 0, 0))
    for sx in (-1, 1): o = kutu('Cati', (0.19, 0.026, 0.024), (0, 0, 0), 0.4, 2); donustur(o, (sx * 0.08, -0.012, 0.104), (0, sx * 22, 0))
    kutu('Pencere', (0.045, 0.004, 0.045), (0, -0.021, 0.03), 0.3, 1)
    kutu('Kayit', (0.005, 0.005, 0.045), (0, -0.0235, 0.03), 0.3, 1); kutu('Kayit', (0.045, 0.005, 0.005), (0, -0.0235, 0.03), 0.3, 1)
    for x in (-0.1, 0.0, 0.1):
        kutu('Kanca', (0.016, 0.006, 0.016), (x, -0.022, -0.04), 0.5, 1)
        boru('Kanca', [(x, -0.02, -0.04), (x, -0.05, -0.042), (x, -0.058, -0.036), (x, -0.058, -0.028)], 0.003, 8)
    for x, ad in ((-0.1, 'Anahtar1'), (0.1, 'Anahtar2')):
        h = halka(ad, 0.012, 0.0013, 20, 6); donustur(h, (x, -0.05, -0.05), (90, 0, 0))
        o = kalip(ad, [(0.014 * math.cos(2 * math.pi * i / 16), 0.014 * math.sin(2 * math.pi * i / 16)) for i in range(16)], -0.003, 0.003, 1); donustur(o, (x, -0.05, -0.074), (90, 0, 0))
        kutu(ad, (0.008, 0.005, 0.05), (x, -0.05, -0.108), 0.3, 1)
        for i, (dx, dz) in enumerate(((0.008, -0.118), (0.006, -0.128))): kutu(ad, (0.01, 0.005, 0.007), (x + dx, -0.05, dz), 0.3, 1)
    for ad in ('Cati', 'Kayit', 'Kanca', 'Anahtar1', 'Anahtar2'): birlestir(ad)

def balik_yemi():
    # balık yemi kutusu 9 x 12 cm: silindir kap, mavi etiket bandı, üstünde turuncu balık, kırmızı serpme kapak (delikli)
    torna('Kutu', [(0, 0), (0.042, 0), (0.044, 0.004), (0.044, 0.118), (0, 0.118)], 32)
    torna('Etiket', [(0.0452, 0.032), (0.0452, 0.09)], 32, False)
    balik = [(0.016 * math.cos(math.radians(a)), 0.009 * math.sin(math.radians(a))) for a in range(-150, 151, 25)] + [(-0.026, 0.01), (-0.026, -0.01)]
    o = kalip('Balik', balik, 0.0455, 0.048, 1); donustur(o, (0, 0, 0.061), (90, 0, 0))
    elips('Goz', 0.0022, (0.008, -0.048, 0.063), (1, 0.5, 1), 6, 8, 0)
    torna('Kapak', [(0, 0.116), (0.046, 0.116), (0.047, 0.12), (0.047, 0.134), (0.043, 0.14), (0, 0.141)], 32)
    for i in range(7):
        a = 2 * math.pi * i / 6; rr = 0 if i == 6 else 0.016; elips('Delik', 0.0035, (rr * math.cos(a) + (0.012 if i == 6 else 0) * 0, rr * math.sin(a), 0.1405), (1, 1, 0.35), 6, 8, 0)
    birlestir('Delik')

def buyuk_saksi():
    # büyük toprak saksı (çap 46 cm) ve kauçuk ağacı: kalın ağızlı saksı, toprak, eğik gövde, iri parlak yapraklar
    # 2026-12-16 mobil sadeleştirme: 14,1 bin -> ~4 bin üçgen (yaprak 8x18 alt bölmeli -> 4x32 düz yumuşak, dış ölçü telafili; saksı 40 -> 28 dilim, taşlar 4x8)
    torna('Saksi', [(0, 0), (0.17, 0), (0.175, 0.01), (0.2, 0.33), (0.228, 0.34), (0.234, 0.35), (0.234, 0.405), (0.226, 0.412), (0.212, 0.408), (0.205, 0.37), (0, 0.37)], 28)
    torna('Toprak', [(0, 0.392), (0.12, 0.392), (0.2, 0.384), (0.206, 0.376), (0, 0.376)], 20)
    for i in range(10): elips('Tas', 0.012 + (i % 3) * 0.003, (math.cos(i * 2.1) * 0.13, math.sin(i * 2.1) * 0.13, 0.39), (1, 1, 0.5), 4, 8, 0)
    boru('Govde', [(0, 0, 0.38), (0.012, 0.004, 0.55), (0.004, -0.006, 0.75), (0.01, 0.0, 0.95)], [0.026, 0.022, 0.018, 0.012], 10)
    for i in range(11):
        a = i * 137.5; h = 0.6 + (i % 5) * 0.085 + i * 0.006; rr = 0.11 + (i % 3) * 0.025
        ad = 'YaprakA' if i % 2 == 0 else 'YaprakB'
        o = ad_koru(elips(ad, 0.07, (0, 0, 0), (2.0, 0.85, 0.12), 4, 32, 0, eski=(8, 18, 1)))
        donustur(o, (math.cos(math.radians(a)) * rr, math.sin(math.radians(a)) * rr, h), (0, 20 + (i % 4) * 8, a))
        o = boru('Sap', [(0, 0, h - 0.03), (math.cos(math.radians(a)) * rr * 0.4, math.sin(math.radians(a)) * rr * 0.4, h - 0.01)], 0.004, 4)
    for ad in ('Tas', 'YaprakA', 'YaprakB', 'Sap'): birlestir(ad)

def yemlik_tepsi():
    # haftalık yemlik tepsisi 50 x 11 cm: yuvarlak köşeli taban, beş bölme arası çıkıntı, önde gün işaret noktaları
    kutu('Tepsi', (0.5, 0.11, 0.045), (0, 0, 0.0225), 0.35, 3)
    for i in range(6): kutu('Ara', (0.008, 0.112, 0.006), (-0.25 + i * 0.1, 0, 0.046), 0.4, 1)
    for i in range(5): elips('Nokta', 0.006, (-0.2 + i * 0.1, -0.0555, 0.022), (1, 0.4, 1), 6, 10, 0)
    for ad in ('Ara', 'Nokta'): birlestir(ad)

def hortum_makara():
    # bahçe hortumu makarası: koyu ayak, iki yan çember + parmaklar, ortada sarılı yeşil hortum, yan kurma kolu; mil ekseni Y
    # 2026-12-16 mobil sadeleştirme: 10,5 bin -> ~3,9 bin üçgen (iç hortum katları 16x4, dış kat 24x6, çark 24x6, parmaklar 5 kenar)
    kutu('Ayak', (0.42, 0.18, 0.04), (0, 0, 0.02), 0.3, 2)
    for sy in (-1, 1):
        for sx in (-1, 1): boru('Cerceve', [(sx * 0.15, sy * 0.075, 0.04), (0, sy * 0.075, 0.2)], 0.011, 8)
        h = halka('Cark', 0.165, 0.009, 24, 6); donustur(h, (0, sy * 0.06, 0.2), (90, 0, 0))
        for k in range(6):
            a = k * math.pi / 3; boru('Cark', [(0, sy * 0.06, 0.2), (math.cos(a) * 0.16, sy * 0.06, 0.2 + math.sin(a) * 0.16)], 0.006, 5)
    o = torna('Mil', [(0, -0.09), (0.012, -0.09), (0.012, 0.09), (0, 0.09)], 14); donustur(o, (0, 0, 0.2), (90, 0, 0))
    for kat in range(3):
        for j in range(5):
            h = halka('Hortum', 0.085 + kat * 0.022, 0.011, 24 if kat == 2 else 16, 6 if kat == 2 else 4); donustur(h, (0, -0.044 + j * 0.022 + (kat % 2) * 0.011 * 0, 0.2), (90, 0, 0))
    boru('Kol', [(0, 0.09, 0.2), (0.07, 0.1, 0.2), (0.07, 0.13, 0.2)], 0.008, 8)
    for ad in ('Cerceve', 'Cark', 'Hortum', 'Kol'): birlestir(ad)

def hortum_tabanca():
    # sulama tabancası: namlu +Y (su yönü), ucunda başlık halkası, aşağı eğik sap, tetik, arkadan çıkan hortum
    boru('Govde', [(0, -0.03, 0), (0, 0.06, 0), (0, 0.14, 0)], [0.02, 0.018, 0.014], 12)
    o = torna('Bas', [(0.009, 0.0), (0.019, 0.0), (0.021, 0.008), (0.019, 0.022), (0.009, 0.022)], 16); donustur(o, (0, 0.135, 0), (-90, 0, 0))
    boru('Sap', [(0, -0.02, -0.01), (0, -0.035, -0.06), (0, -0.045, -0.11)], [0.018, 0.019, 0.017], 12)
    boru('Tetik', [(0, 0.0, -0.012), (0, 0.012, -0.045), (0, 0.004, -0.07)], 0.007, 8)
    boru('Hortum', [(0, -0.045, -0.115), (0, -0.06, -0.16), (0, -0.1, -0.2)], 0.011, 10)

def sebil():
    # meyve suyu sebili (yenilendi 2026-12-27, TestFlight 32 bulgusu: "çok basit"): ahşap kaide üstünde fıçı biçimli cam hazne
    # (alt kısmı portakal suyu, yüzeyde dilimler), hazne alt/üstünde metal çember, turuncu kapak ve topuz; önde musluğun altında
    # bardağın oturduğu metal damlama tablası ve ızgarası. Musluk ayrı model (SebilMusluk), Unity'de (0, 0.25, -0.15).
    kutu('Ayak', (0.30, 0.28, 0.12), (0, 0, 0.06), 0.22, 2)
    kutu('Ayak', (0.32, 0.30, 0.02), (0, 0, 0.01), 0.3, 2)        # kaide alt pervazı
    torna('Meyve', [(0, 0.122), (0.112, 0.122), (0.124, 0.135), (0.132, 0.2), (0.135, 0.3), (0.135, 0.36)], 32)
    torna('Cam', [(0.135, 0.36), (0.134, 0.44), (0.128, 0.5), (0.114, 0.53), (0.104, 0.536)], 32)
    torna('Yuzey', [(0, 0.355), (0.134, 0.355)], 32, False)
    for i in range(3):
        a = i * 2.2 + 0.4; o = torna('Dilim', [(0, 0), (0.03, 0), (0.032, 0.006), (0, 0.007)], 16); donustur(o, (math.cos(a) * 0.065, math.sin(a) * 0.065, 0.353))
    birlestir('Dilim')
    for z, R in ((0.14, 0.127), (0.36, 0.137)):
        o = halka('Bant', R, 0.007, 24, 6); donustur(o, (0, 0, z))
    birlestir('Bant')
    torna('Kapak', [(0, 0.53), (0.108, 0.53), (0.111, 0.546), (0.098, 0.566), (0, 0.572)], 32)
    torna('Topuz', [(0, 0.566), (0.013, 0.566), (0.018, 0.582), (0.011, 0.594), (0, 0.596)], 16)
    # damlama tablası: kaidenin önünde, musluğun tam altında; üstte ince ızgara çubukları (bardak bunun üstüne oturur)
    kutu('Tabla', (0.24, 0.2, 0.028), (0, -0.24, 0.014), 0.35, 2)
    kutu('Tabla', (0.22, 0.012, 0.04), (0, -0.336, 0.02), 0.4, 1)   # ön dudak
    for i in range(7):
        kutu('Izgara', (0.21, 0.01, 0.006), (0, -0.155 - i * 0.028, 0.031), 0.4, 1)
    birlestir('Tabla'); birlestir('Izgara'); birlestir('Ayak')

def sebil_musluk():
    # sebil musluğu (orijin haznenin önü): gri gövde -Y, aşağı ağız, kırmızı basmalı mandal
    boru('Govde', [(0, 0.03, 0), (0, -0.035, 0)], 0.018, 14)
    o = torna('Agiz', [(0, 0), (0.011, 0), (0.012, -0.02), (0.008, -0.03), (0, -0.03)], 14); donustur(o, (0, -0.03, -0.01))
    kutu('Mandal', (0.03, 0.016, 0.055), (0, -0.026, 0.04), 0.6, 3)

def mama_paketi():
    # kedi maması torbası 16 x 8 x 20 cm: dolgun torba, kıvrık ağız, krem kapama şeridi; iki yüzde kedi yüzü, balık ve mama taneleri
    kutu('Govde', (0.16, 0.08, 0.19), (0, 0, 0.095), 0.55, 3)
    kutu('Agiz', (0.155, 0.04, 0.035), (0, 0, 0.205), 0.4, 2)
    kutu('Serit', (0.162, 0.034, 0.022), (0, 0, 0.222), 0.4, 2)
    for yon in (0, 180):
        def d(o): return donustur(o, (0, 0, 0), (0, 0, yon))
        d(kutu('Zemin', (0.124, 0.004, 0.1), (0, -0.0405, 0.125), 0.3, 1))
        d(elips('Kafa', 0.03, (0, -0.0425, 0.12), (1.15, 0.12, 0.92), 8, 18, 1))
        for sx in (-1, 1):
            d(donustur(kalip('Kulak', [(sx * 0.014, 0.135), (sx * 0.034, 0.135), (sx * 0.03, 0.158)], 0.0415, 0.0445, 0), (0, 0, 0), (90, 0, 0)))
            d(elips('Goz', 0.0045, (sx * 0.013, -0.0455, 0.124), (1, 0.4, 1.2), 6, 10, 0))
            for dz, a in ((0.114, 8), (0.108, -8)): d(boru('Biyik', [(sx * 0.024, -0.045, dz), (sx * 0.05, -0.045, dz + math.sin(math.radians(a)) * 0.026)], 0.0011, 4))
        d(elips('Burun', 0.0035, (0, -0.046, 0.113), (1.3, 0.4, 1), 6, 10, 0))
        balik = [(-0.012 + 0.022 * math.cos(math.radians(a)), 0.05 + 0.01 * math.sin(math.radians(a))) for a in range(-150, 151, 25)] + [(-0.045, 0.062), (-0.045, 0.038)]
        o = kalip('Balik', balik, 0.0405, 0.0425, 1); donustur(o, (0, 0, 0), (90, 0, 0)); d(o)
        for t in range(4): d(elips('Tane', 0.0055, (0.042 - (t % 2) * 0.012, -0.042, 0.035 + (t // 2) * 0.011), (1.2, 0.5, 0.9), 6, 8, 0))
    for ad in ('Zemin', 'Kafa', 'Kulak', 'Goz', 'Biyik', 'Burun', 'Balik', 'Tane'): birlestir(ad)

def gece_lambasi():
    # prize takılan bulut gece lambası: beyaz plaka, kabarık bulut, uyuyan kapalı gözler, pembe yanaklar
    kutu('Plaka', (0.082, 0.014, 0.082), (0, 0, 0), 0.4, 2)
    for x, z, r in ((-0.024, -0.008, 0.026), (0.004, 0.01, 0.032), (0.034, -0.008, 0.024), (0.006, -0.018, 0.024)):
        elips('Bulut', r, (x, -0.022, z), (1, 0.7, 1), 10, 20, 1)
    for x in (-0.012, 0.02):
        boru('Goz', [(x - 0.006, -0.045, 0.0), (x, -0.0465, -0.004), (x + 0.006, -0.045, 0.0)], 0.0013, 5)
        elips('Yanak', 0.004, (x + (-0.006 if x < 0 else 0.006), -0.044, -0.009), (1.3, 0.4, 0.9), 6, 10, 0)
    for ad in ('Bulut', 'Goz', 'Yanak'): birlestir(ad)

def kurabiye_kutusu():
    # yuvarlak teneke kurabiye kutusu (çap 20 cm): mavi gövde, altın şerit, kabartmalı kapak, kapakta kurabiye resimleri ve damla çikolatalar
    torna('Govde', [(0, 0), (0.096, 0), (0.1, 0.004), (0.1, 0.088), (0, 0.088)], 40)
    torna('Serit', [(0.1015, 0.062), (0.1015, 0.078)], 40, False)
    torna('Kapak', [(0, 0.085), (0.104, 0.085), (0.106, 0.09), (0.106, 0.108), (0.1, 0.114), (0.06, 0.116), (0, 0.117)], 40)
    for x, y in ((-0.045, -0.03), (0.04, -0.04), (0.0, 0.045)):
        o = torna('Resim', [(0, 0), (0.024, 0), (0.026, 0.003), (0.022, 0.006), (0, 0.006)], 18); donustur(o, (x, y, 0.114))
        for k in range(4): elips('Cikolata', 0.0035, (x + math.cos(k * 1.8) * 0.012, y + math.sin(k * 1.8) * 0.012, 0.1205), (1, 1, 0.6), 6, 8, 0)
    for ad in ('Resim', 'Cikolata'): birlestir(ad)

def pencere_kolu():
    # pencere kolu: yuvarlak köşeli taban, öne çıkıp aşağı inen kol, pirinç kilit göbeği ve anahtar yarığı
    kutu('Taban', (0.05, 0.02, 0.1), (0, 0, 0), 0.6, 3)
    boru('Kol', [(0, -0.008, 0.0), (0, -0.026, 0.0), (0, -0.032, -0.03), (0, -0.032, -0.11)], [0.012, 0.012, 0.011, 0.01], 12)
    o = torna('KilitGobek', [(0, 0), (0.013, 0), (0.013, 0.008), (0.011, 0.011), (0, 0.011)], 18); _one(o, -0.009); donustur(o, (0, 0, 0.03))
    kutu('KilitDelik', (0.0035, 0.003, 0.012), (0, -0.0205, 0.03), 0.3, 1)

def duvar_saati():
    # yuvarlak ahşap duvar saati (çap 31 cm): kalın çerçeve, krem kadran, saat çizgileri, 9'da sarı hilal, merkez göbek
    o = torna('Kasa', [(0, 0), (0.15, 0), (0.155, 0.01), (0.155, 0.05), (0.148, 0.058), (0.132, 0.058), (0.128, 0.052), (0, 0.052)], 48); _one(o, 0.025)
    o = torna('Kadran', [(0, 0.052), (0.1285, 0.052), (0.1285, 0.055), (0, 0.055)], 48, False); _one(o, 0.025)
    for h in range(1, 13):
        a = h * 30
        if h == 9:
            o = kalip('Ay9', _hilal(0.013, 0.010, 0.005), -0.002, 0.002, 1); donustur(o, (-0.1, -0.032, 0), (90, 0, 0)); continue
        o = kutu('Cizgi', (0.008, 0.004, 0.024 if h % 3 == 0 else 0.013), (0, 0, 0), 0.3, 1)
        donustur(o, (math.sin(math.radians(a)) * 0.1, -0.032, math.cos(math.radians(a)) * 0.1), (0, a, 0))
    elips('Gobek', 0.011, (0, -0.048, 0), (1, 0.6, 1), 8, 14, 0)
    birlestir('Cizgi')

def _kure_dilim(ad, R, a0, a1, enlem=12, boy=6):
    """Z ekseni çevresinde a0..a1 derece arası küre dilimi (portakal dilimi), merkez orijin"""
    bm = bmesh.new(); alt = bm.verts.new((0, 0, -R)); ust = bm.verts.new((0, 0, R)); sat = []
    for j in range(boy + 1):
        a = math.radians(a0 + (a1 - a0) * j / boy)
        sat.append([bm.verts.new((R * math.sin(math.pi * i / enlem) * math.cos(a), R * math.sin(math.pi * i / enlem) * math.sin(a), -R * math.cos(math.pi * i / enlem))) for i in range(1, enlem)])
    for a, b in zip(sat, sat[1:]):
        for i in range(enlem - 2): bm.faces.new((a[i], b[i], b[i + 1], a[i + 1]))
        bm.faces.new((alt, b[0], a[0])); bm.faces.new((ust, a[-1], b[-1]))
    m = bm.verts.new((0, 0, 0))
    for kenar in (sat[0], sat[-1]):
        pts = [alt] + kenar + [ust]
        for q, r in zip(pts, pts[1:]): bm.faces.new((q, r, m) if kenar is sat[-1] else (r, q, m))
    return nesne(ad, bm, True)

def plaj_topu():
    # plaj topu (çap 22 cm, merkez orijin): sekiz renkli dilim, kutuplarda beyaz göbek, şişirme ağzı
    for i in range(8): _kure_dilim('Dilim%d' % (i % 4), 0.11, i * 45, i * 45 + 45)
    for z in (-1, 1): elips('Gobek', 0.026, (0, 0, z * 0.106), (1, 1, 0.35), 8, 16, 0)
    boru('Agiz', [(0.06, 0.02, 0.09), (0.066, 0.022, 0.098)], 0.006, 8)
    for ad in ('Dilim0', 'Dilim1', 'Dilim2', 'Dilim3', 'Gobek'): birlestir(ad)

def agac():
    # bahçe ağacı 2,6 m: kökleri yayılan eğri gövde, topun takıldığı dal ve çatal, yumuşak yaprak kümeleri
    boru('Govde', [(0, 0, -0.02), (0.01, 0.0, 0.5), (-0.02, 0.01, 1.1), (0.0, 0.0, 1.6), (0.02, 0.0, 2.05)], [0.14, 0.11, 0.095, 0.08, 0.05], 14)
    for i in range(5):
        a = i * 72 + 20; boru('Govde', [(0, 0, 0.18), (math.cos(math.radians(a)) * 0.13, math.sin(math.radians(a)) * 0.13, 0.05), (math.cos(math.radians(a)) * 0.24, math.sin(math.radians(a)) * 0.24, 0.0)], [0.07, 0.05, 0.025], 8)
    boru('Govde', [(0, 0, 1.5), (-0.25, -0.05, 1.6), (-0.55, -0.1, 1.7), (-0.72, -0.12, 1.84)], [0.06, 0.045, 0.035, 0.02], 10)
    boru('Govde', [(-0.36, -0.07, 1.64), (-0.46, -0.2, 1.72), (-0.52, -0.26, 1.86)], [0.03, 0.022, 0.014], 8)
    boru('Govde', [(0.0, 0.0, 1.8), (0.25, 0.08, 2.05)], [0.05, 0.03], 8)
    # 2026-12-16 mobil sadeleştirme: 21,4 bin -> ~5,5 bin üçgen (yaprak kümeleri 10x18 alt bölmeli -> 8x20 düz yumuşak, küçükler 6x14; dış ölçü telafili)
    import random; r = random.Random(5)
    for i in range(14):
        x = -0.2 + r.random() * 0.75 - 0.35; y = r.random() * 0.55 - 0.25; z = 2.0 + r.random() * 0.5; rr = 0.24 + r.random() * 0.12
        ad_koru(elips('YaprakA' if i % 2 == 0 else 'YaprakB', rr, (x, y, z), (1, 1, 0.8), 8, 20, 0, eski=(10, 18, 1)))
    for x, z in ((-0.72, 1.88), (-0.55, 1.95)): ad_koru(elips('YaprakB', 0.13, (x, -0.12, z), (1, 1, 0.8), 6, 14, 0, eski=(8, 14, 1)))
    for ad in ('Govde', 'YaprakA', 'YaprakB'): birlestir(ad)

def uyuyan_baba():
    # kanepede battaniyenin altında uyuyan baba (baş -X, ayak +X): yastık, yuvarlak baş, saç, kapalı gözler, bıyık, kulak;
    # dizleri kabaran, kenarı katlı battaniye; ucundan çıkan çoraplı ayaklar
    kutu('Yastik', (0.36, 0.36, 0.12), (-0.68, 0, 0.08), 0.8, 3)
    elips('Bas', 0.11, (-0.62, 0, 0.24), (1, 0.95, 1.05), 12, 24, 1)
    elips('Sac', 0.112, (-0.655, 0, 0.27), (0.85, 1.0, 0.9), 12, 24, 1)
    elips('Burun', 0.022, (-0.565, -0.0, 0.335), (0.9, 0.9, 1.2), 8, 12, 0)
    for sy in (-1, 1):
        boru('Goz', [(-0.585, sy * 0.04 - 0.012, 0.335), (-0.58, sy * 0.04, 0.33), (-0.585, sy * 0.04 + 0.012, 0.335)], 0.0035, 5)
        elips('Kulak', 0.024, (-0.63, sy * 0.104, 0.24), (0.7, 0.4, 1), 6, 10, 0)
    elips('Biyik', 0.03, (-0.545, 0, 0.3), (0.6, 1.6, 0.4), 8, 14, 0)
    bt = kutu('Battaniye', (1.25, 0.5, 0.24), (0.1, 0, 0.12), 0.7, 3)
    for v in bt.data.vertices:
        if v.co.z > 0.12: v.co.z += 0.09 * math.exp(-((v.co.x - 0.32) / 0.18) ** 2) + 0.03 * math.exp(-((v.co.x + 0.05) / 0.2) ** 2)
    bt.data.update()
    kutu('Kivrim', (0.12, 0.52, 0.07), (-0.46, 0, 0.23), 0.7, 3)
    for sy in (-1, 1):
        elips('Ayak', 0.06, (0.76, sy * 0.07, 0.11), (1.2, 0.8, 1.1), 8, 14, 1)
    for ad in ('Goz', 'Kulak', 'Ayak'): birlestir(ad)

def seker_sepeti():
    # Seviye 3 şeker sepeti (2026-12-15): oval hasır sepet 28 x 20 x 14 cm (dikey çubuk + yatay şerit örgü, kalın ağız kenarı),
    # üstte yay kulp (tepesi 28 cm), içi şeker yığını: iki ucu büzülmüş ambalajlı şekerler (4 renk) + yuvarlak lolipop
    # 2026-12-16 mobil sadeleştirme: 13,0 bin -> ~3,8 bin üçgen (dilimler 40 -> 24/20, çubuklar düz 2 noktalı, şekerler/lolipop/yığın seyrek)
    H = 0.14; SX = 1.4
    def r(z): return 0.088 + 0.012 * (z / H)
    dis = [(0, 0), (0.08, 0), (0.086, 0.006)] + [(r(H * i / 6), H * i / 6) for i in range(1, 7)]
    ic = [(r(H * i / 6) - 0.007, H * i / 6) for i in range(6, 0, -1)] + [(0.075, 0.01), (0, 0.01)]
    o = torna('Govde', dis + ic, 20); donustur(o, olcek=(SX, 1, 1))
    n = 26
    for i in range(n):
        a = 2 * math.pi * (i + 0.5) / n
        o = boru('Cubuk', [(math.cos(a) * (r(z) + 0.002), math.sin(a) * (r(z) + 0.002), z) for z in (0.006, H - 0.01)], 0.0024, 4, kapak=False)
        donustur(o, olcek=(SX, 1, 1))
    for k in range(3):
        z = 0.03 + k * 0.035
        o = halka('Serit', r(z) + 0.003, 0.0045, 20, 4); donustur(o, (0, 0, z), olcek=(SX, 1, 1))
    o = halka('Kenar', r(H) - 0.002, 0.0075, 20, 6); donustur(o, (0, 0, H), olcek=(SX, 1, 1))
    # kulp: iki uçtan kemer, örgülü görünsün diye iki ince boru sarmal
    yay = [(-0.125 + 0.25 * t, 0, H + 0.135 * math.sin(math.pi * t)) for t in [k / 12 for k in range(13)]]
    boru('Kulp', yay, 0.0065, 8)
    boru('Kulp', [(x, 0.006 * math.sin(k * 1.6 * 16 / 12), z + 0.006 * math.cos(k * 1.6 * 16 / 12)) for k, (x, _, z) in enumerate(yay)], 0.003, 5)
    for sx in (-1, 1): kutu('KulpBag', (0.014, 0.03, 0.03), (sx * 0.125, 0, H - 0.004), 0.5, 1)
    # şeker yığını (içi dolu görünsün)
    elips('Yigin', 0.1, (0, 0, H - 0.012), (1.25, 0.8, 0.22), 4, 12, 1)
    yer = [(-0.08, -0.03, 0.0, 15, 0), (-0.035, 0.03, 0.01, -30, 1), (0.01, -0.035, 0.015, 60, 2), (0.055, 0.025, 0.008, 5, 3),
           (0.085, -0.02, 0.0, -50, 0), (-0.06, 0.035, 0.0, 80, 2), (0.02, 0.035, 0.02, 25, 1), (-0.02, -0.005, 0.03, -70, 3),
           (0.05, -0.04, 0.005, 40, 1), (-0.095, 0.005, -0.004, 100, 3)]
    for x, y, dz, a, c in yer:
        ad = 'Seker%d' % (c + 1)
        g = elips(ad, 0.013, (0, 0, 0), (1.35, 1, 1), 4, 8, 0)
        for s_ in (-1, 1):
            u = torna(ad, [(0.002, 0), (0.007, 0.007), (0.011, 0.012), (0.009, 0.015), (0, 0.015)], 6)
            donustur(u, (s_ * 0.013, 0, 0), (0, s_ * 90, 0))
        for ob in [o for o in bpy.context.scene.objects if o.name.startswith(ad) and not o.get('yer')]:
            ob['yer'] = 1; donustur(ob, (x, y, H + 0.012 + dz), (0, 12, a))
    # lolipop: yassı spiral disk değil, kalın yuvarlak şeker + çubuk
    o = elips('Lolipop', 0.022, (0.0, 0.0, 0.0), (1, 0.45, 1), 4, 10, 1); donustur(o, (-0.03, 0.01, H + 0.09), (0, 0, 20))
    boru('Cubuk2', [(-0.025, 0.01, H + 0.068), (-0.012, 0.012, H + 0.02)], 0.0028, 8)
    for i in range(2):
        h = halka('Serit2', 0.013 - i * 0.006, 0.0022, 12, 4); donustur(h, (-0.03, 0.0, H + 0.09), (90, 0, 20))
    for ad in ('Cubuk', 'Serit', 'Kulp', 'KulpBag', 'Seker1', 'Seker2', 'Seker3', 'Seker4', 'Serit2'): birlestir(ad)

# ---- sigorta kutusu (2026-12-15, Seviye 8; 2026-12-22 yeniden: gerçek sigorta kutusu — iç pano kapağı, DIN rayında altı otomat,
# yazılı etiket şeritleri, üstten kablo rakorları, alttan kanal; ana şalter yük ayırıcı gövdesi; katlanmış sac kapak, panjur, döner mandal).
# Kök kutunun ortası (z=0 orta), arka +Y (duvar), ön -Y. Dış ölçü 0.30 x 0.10 x 0.40 değişmez (Unity SahneKurucu.Kesif buna göre).
def _tepsi(ad, boyut, yer, r, kesim, kal, kes_y=None):
    """Arkası (+Y) açık, kenarları yuvarlatılmış sac tepsi (katlanmış sac kapak / şeffaf kubbe). kes_y verilirse kutu o düzlemden
    kesilir (arka yarısı atılır); kal: içe doğru sac kalınlığı."""
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector((v.co.x * boyut[0], v.co.y * boyut[1], v.co.z * boyut[2]))
    bmesh.ops.bevel(bm, geom=list(bm.edges), offset=r, segments=kesim, profile=0.5, affect='EDGES', clamp_overlap=True)
    if kes_y is None:
        bm.normal_update(); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.y > 0.99], context='FACES')
    else:
        g = list(bm.verts) + list(bm.edges) + list(bm.faces)
        bmesh.ops.bisect_plane(bm, geom=g, plane_co=(0, kes_y, 0), plane_no=(0, 1, 0), clear_outer=True)
    ob = nesne(ad, bm, True, 0, aci=50)
    m = ob.modifiers.new('S', 'SOLIDIFY'); m.thickness = kal; m.offset = -1; m.use_even_offset = True
    return donustur(ob, yer)

def sigorta_kasa():
    w, h, d, t = 0.3, 0.4, 0.1, 0.01
    # sac kasa: arka duvar, üst/alt, yanlar ve önde içe katlanmış dudak
    kutu('Govde', (w, t, h), (0, d / 2 - t / 2, 0), 0.3, 2)
    for sz in (-1, 1): kutu('Govde', (w, d, t), (0, 0, sz * (h / 2 - t / 2)), 0.3, 2)
    for sx in (-1, 1): kutu('Govde', (t, d, h), (sx * (w / 2 - t / 2), 0, 0), 0.3, 2)
    for sz in (-1, 1): kutu('Govde', (w, 0.008, 0.02), (0, -d / 2 + 0.004, sz * (h / 2 - 0.01)), 0.4, 2)
    for sx in (-1, 1): kutu('Govde', (0.02, 0.008, h - 0.02), (sx * (w / 2 - 0.01), -d / 2 + 0.004, 0), 0.4, 2)
    # iç pano kapağı (otomatların boyunu dışarı veren pencereli sac, kenarları arkaya katlı): pencere z 0.078..0.122, x ±0.108
    yp, zc = -0.024, 0.1
    for zz, hh in ((0.146, 0.048), (0.054, 0.048)): kutu('Govde', (0.27, 0.003, hh), (0, yp, zz), 0.5, 1)
    for sx in (-1, 1): kutu('Govde', (0.027, 0.003, 0.046), (sx * 0.1215, yp, zc), 0.5, 1)
    for zz in (0.1685, 0.0315): kutu('Govde', (0.27, 0.018, 0.003), (0, yp + 0.009, zz), 0.5, 1)
    # DIN rayı (şapka profil) ve pano kapağı vidaları
    kutu('Ray', (0.27, 0.006, 0.035), (0, 0.037, zc), 0.3, 1)
    for sz in (-1, 1): kutu('Ray', (0.27, 0.008, 0.005), (0, 0.031, zc + sz * 0.016), 0.3, 1)
    for sx in (-1, 1):
        for zz in (0.05, 0.15):
            o = torna('Ray', [(0, 0), (0.0045, 0), (0.0045, 0.0012), (0.003, 0.0024), (0, 0.0026)], 10); _one(o, yp - 0.0015); donustur(o, (sx * 0.122, 0, zz))
    # altı otomat sigorta: arka gövde rayda, önde pencereden çıkan boyun, mandal kolu (biri aşağıda = atmış), boyunda ve panoda yazı etiketi
    for i in range(6):
        x = -0.09 + i * 0.036
        kutu('Sigorta', (0.034, 0.048, 0.085), (x, 0.003, zc), 0.2, 1)
        kutu('Sigorta', (0.031, 0.018, 0.044), (x, -0.028, zc), 0.3, 1)
        s = -1 if i == 4 else 1
        o = kutu('SigortaKol', (0.011, 0.016, 0.014), (0, 0, 0), 0.5, 1); donustur(o, (x, -0.039, zc + 0.006 * s), (-25 * s, 0, 0))
        kutu('SigortaKol', (0.013, 0.004, 0.022), (x, -0.0375, zc), 0.4, 1)       # kol yuvası
        kutu('Etiket', (0.024, 0.0015, 0.007), (x, -0.0375, zc - 0.0145), 0.2, 1)  # boyunda değer etiketi
        kutu('SigortaKol', (0.012, 0.0008, 0.0016), (x, -0.0384, zc - 0.0145), 0, 1)
        kutu('Etiket', (0.03, 0.0015, 0.013), (x, yp - 0.0022, 0.137), 0.2, 1)     # panoda devre adı etiketi
        for dz, ln in ((0.0025, 0.022), (-0.0022, 0.014 + 0.003 * (i % 3))):
            kutu('SigortaKol', (ln, 0.0008, 0.0014), (x - (0.022 - ln) / 2, yp - 0.0032, 0.137 + dz), 0, 1)
    # kablo kanalı (kapaklı) ve kablolar: alttan şaltere, şalterden otomatlara, üstteki rakorlardan otomatlara
    kutu('Kanal', (0.26, 0.03, 0.026), (0, 0.028, -0.172), 0.3, 2)
    kutu('Kanal', (0.264, 0.007, 0.03), (0, 0.0115, -0.171), 0.3, 2)
    for sx in (-1, 1):
        o = torna('Kanal', [(0.011, 0), (0.011, 0.004), (0.0095, 0.004), (0.0095, 0.008), (0.0075, 0.011), (0.0045, 0.011), (0.0045, 0.0)], 14)
        donustur(o, (sx * 0.1, 0.015, h / 2 - t), (180, 0, 0))
    for k, x in enumerate((-0.04, 0.0, 0.04)):
        boru('Kablo%d' % (k + 1), [(x, 0.02, -0.16), (x, 0.019, -0.15), (x * 0.75, 0.018, -0.138), (x * 0.75, 0.018, -0.12)], 0.0045, 8)
    for k, (x0, x1) in enumerate(((-0.03, -0.09), (0.0, -0.018), (0.03, 0.054))):
        boru('Kablo%d' % (k + 1), [(x0, 0.014, -0.01), (x0, 0.014, 0.012), ((x0 + x1) / 2, 0.012, 0.03), (x1, 0.01, 0.046), (x1, 0.01, 0.065)], 0.0035, 8)
    for k, sx in ((0, -1), (1, 1)):
        x = sx * 0.1
        boru('Kablo%d' % (k + 1), [(x, 0.015, 0.2), (x, 0.015, 0.175), (x * 0.92, 0.013, 0.16), (x * 0.9, 0.01, 0.145), (x * 0.9, 0.01, 0.13)], 0.004, 8)
    for ad in ('Govde', 'Ray', 'Sigorta', 'SigortaKol', 'Etiket', 'Kanal', 'Kablo1', 'Kablo2', 'Kablo3'): birlestir(ad)

def salter_govde():
    # ana şalter (dört kutuplu yük ayırıcı), orijin ortada, 0.12 x 0.06 x 0.14. Gövde + önde basamaklı boyun; koyu kol yuvası
    # (kol pivotu yerel (0, -0.035, ±0.012) yuvanın içinde); I / O etiketleri, üstte etiket şeridi, köşe vidaları, klemens delikleri.
    kutu('Govde', (0.12, 0.042, 0.14), (0, 0.009, 0), 0.25, 2)
    kutu('Govde', (0.106, 0.02, 0.092), (0, -0.02, 0), 0.3, 2)
    # yuva: boyundan çıkan ince çerçeve (y -0.03..-0.036) ve koyu taban; yarık x ±0.018, z ±0.05
    for sz in (-1, 1): kutu('Yuva', (0.062, 0.006, 0.01), (0, -0.033, sz * 0.055), 0.4, 1)
    for sx in (-1, 1): kutu('Yuva', (0.012, 0.006, 0.12), (sx * 0.025, -0.033, 0), 0.4, 1)
    kutu('Yuva', (0.04, 0.002, 0.104), (0, -0.031, 0), 0.3, 1)
    # etiketler: boyunda yuvanın sağında üstte "I", altta "O"; gövdenin üst ön yüzünde yazılı şerit
    for sz in (-1, 1): kutu('Etiket', (0.016, 0.0015, 0.018), (0.043, -0.0305, sz * 0.03), 0.2, 1)
    kutu('Yuva', (0.0022, 0.0008, 0.011), (0.043, -0.0317, 0.03), 0, 1)
    h = halka('Yuva', 0.0042, 0.0011, 14, 4); donustur(h, (0.043, -0.0315, -0.03), (90, 0, 0))
    kutu('Etiket', (0.088, 0.0015, 0.014), (0, -0.0125, 0.058), 0.2, 1)
    for dx, ln in ((-0.028, 0.022), (0.004, 0.03), (0.032, 0.014)): kutu('Yuva', (ln, 0.0008, 0.003), (dx, -0.0135, 0.058), 0, 1)
    # klemens delikleri (üst ve alt yüz) — kablolar buradan girer
    for sz in (-1, 1):
        for x in (-0.045, -0.015, 0.015, 0.045): kutu('Yuva', (0.012, 0.012, 0.002), (x, 0.004, sz * 0.0702), 0.3, 1)
    for sx in (-1, 1):
        for sz in (-1, 1):
            o = torna('Vida', [(0, 0), (0.0048, 0), (0.0048, 0.0012), (0.0032, 0.0026), (0, 0.003)], 10); _one(o, -0.012); donustur(o, (sx * 0.052, 0, sz * 0.06))
    for ad in ('Govde', 'Yuva', 'Etiket', 'Vida'): birlestir(ad)

def salter_kol():
    # orijin pivotta (yuvanın içinde, Unity'de iki kopya: biri 180° Z dönük = aşağı). Göbek X ekseninde döner; kol 15° öne eğik yukarı,
    # ucunda enine kabarık tutamak. Ön (-Y) en çok 2.2 cm: kapak kapalıyken kapağa değmez.
    boru('Kol', [(-0.013, 0, 0), (0.013, 0, 0)], 0.0085, 14)
    o = kutu('Kol', (0.02, 0.011, 0.046), (0, 0, 0), 0.5, 2); donustur(o, (0, -0.023 * math.sin(math.radians(15)), 0.023 * math.cos(math.radians(15))), (15, 0, 0))
    o = kutu('Tutamak', (0.032, 0.017, 0.016), (0, 0, 0), 0.85, 2); a = math.radians(15); donustur(o, (0, -0.048 * math.sin(a) - 0.002, 0.048 * math.cos(a)), (15, 0, 0))
    birlestir('Kol'); birlestir('Tutamak')

def sigorta_kapak():
    # orijin sol menteşe ekseni; kapak +X yönünde 31 cm, 41 cm yüksek, 1.2 cm kalın: kenarları arkaya katlı sac tepsi (arkası açık),
    # önde preslenmiş kabarık panel, altta panjur, sarı üçgen yıldırım levhası, sağda döner mandal (arkada kilit dili), iki menteşe
    w, h, t = 0.31, 0.41, 0.012
    x0 = 0.004; cx = (x0 + w) / 2
    _tepsi('Kapak', (w - x0, t, h), (cx, 0, 0), 0.004, 3, 0.002)
    kutu('Kapak', (w - x0 - 0.05, 0.003, h - 0.05), (cx, -t / 2 - 0.001, 0), 0.6, 2)
    yf = -t / 2 - 0.0025  # kabarık panelin ön yüzü
    for i in range(7):
        o = kutu('Panjur', (0.13, 0.0028, 0.011), (0, 0, 0), 0.4, 1); donustur(o, (cx, yf - 0.0022, -0.155 + i * 0.015), (-32, 0, 0))
    tri = [(0, 0.05), (-0.0433, -0.025), (0.0433, -0.025)]
    yuv = []
    for i in range(3):
        p, q, r_ = (Vector(tri[i - 1] + (0,)), Vector(tri[i] + (0,)), Vector(tri[(i + 1) % 3] + (0,)))
        for k in range(4):
            u = k / 3; a_ = q + (p - q).normalized() * 0.008 * (1 - u); b_ = q + (r_ - q).normalized() * 0.008 * u
            yuv.append(((a_ + b_) / 2).to_2d())
    o = kalip('Levha', [tuple(v) for v in yuv], 0.0, 0.0016, 1); donustur(o, (cx, yf, 0.075), (90, 0, 0))
    ic = [(Vector(p) * 0.8) for p in tri]
    yol = [(cx + v.x, yf - 0.0018, 0.075 + v.y - 0.002) for v in ic + ic[:1]]
    o = boru('Simsek', yol, 0.0017, 6); donustur(o)
    o = kalip('Simsek', [(-0.006, 0.026), (0.01, 0.026), (0.002, 0.006), (0.011, 0.006), (-0.008, -0.026), (-0.002, -0.002), (-0.011, -0.002)], 0.0, 0.0012, 0)
    donustur(o, (cx, yf - 0.0015, 0.07), (90, 0, 0)); donustur(o, olcek=(0.75, 1, 0.75)); donustur(o, (cx * 0.25, 0, 0.0175))
    # döner mandal: kabartma göbek + kanatlı tutamak; arkada kilit dili (kapalıyken kasanın ön dudağının arkasına girer)
    mx = w - 0.04
    o = torna('Mandal', [(0, 0), (0.0145, 0), (0.0145, 0.0025), (0.012, 0.0055), (0, 0.006)], 18); _one(o, -t / 2); donustur(o, (mx, 0, 0))
    o = kutu('Mandal', (0.009, 0.011, 0.036), (0, 0, 0), 0.6, 2); donustur(o, (mx, -t / 2 - 0.0105, 0))
    o = torna('Mandal', [(0, 0), (0.0045, 0), (0.0045, 0.012), (0, 0.012)], 10); _one(o, t / 2 + 0.012); donustur(o, (mx, 0, 0))
    kutu('Mandal', (0.017, 0.003, 0.018), (mx + 0.0105, t / 2 + 0.0095, 0), 0.4, 1)
    for sz in (-1, 1):
        o = torna('Mentese', [(0, -0.026), (0.0055, -0.026), (0.006, -0.024), (0.006, -0.009), (0.0052, -0.008), (0.0052, -0.007), (0.006, -0.006),
                              (0.006, 0.006), (0.0052, 0.007), (0.0052, 0.008), (0.006, 0.009), (0.006, 0.024), (0.0055, 0.026), (0, 0.026)], 10)
        donustur(o, (0, 0, sz * 0.15))
        o = torna('Mentese', [(0, 0), (0.002, 0), (0.002, 0.004), (0, 0.0045)], 8); donustur(o, (0, 0, sz * 0.15 + 0.026))
        kutu('Mentese', (0.016, 0.0025, 0.046), (0.011, -t / 2 - 0.0012, sz * 0.15), 0.4, 1)
    for ad in ('Kapak', 'Panjur', 'Simsek', 'Mandal', 'Mentese'): birlestir(ad)

def z_harfi():
    # horlama "Z" harfi (kabarık keçe), XZ düzleminde, kalınlık Y
    o = kalip('Z', [(-0.025, 0.025), (0.025, 0.025), (0.025, 0.014), (-0.008, -0.014), (0.025, -0.014), (0.025, -0.025), (-0.025, -0.025), (-0.025, -0.014), (0.008, 0.014), (-0.025, 0.014)], -0.005, 0.005, 1)
    donustur(o, (0, 0, 0), (90, 0, 0))

# ---- ortak: boolean ile oyuk (çamaşır makinesi kazanı). Kesici geçici; değiştiriciler uygulanır, kesici silinir.
def _oy(ob, kesici):
    m = ob.modifiers.new('B', 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.object = kesici; m.solver = 'EXACT'
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg)); eski = ob.data
    ob.modifiers.clear(); ob.data = me; bpy.data.meshes.remove(eski)
    for p in me.polygons: p.use_smooth = True
    m = ob.modifiers.new('K', 'EDGE_SPLIT'); m.split_angle = math.radians(40); m.use_edge_sharp = False
    bpy.data.objects.remove(kesici, do_unlink=True)
    return ob

# ---- akvaryum (2026-12-15, Seviye 8 yeniden model). Orijin sehpanın taban ortası, ön -Y; Unity Sv8Akvaryum kökü ile aynı.
# Sehpa 90 x 40 x 68 cm (+3 cm üst tabla), tank 66 x 32 cm x=-0.10'da, tank tabanı z=0.71, cam 0.74..1.18, kapak 1.19..1.25.
AKV_X, AKV_T = -0.10, 0.71

def akvaryum():
    # 2026-12-16 mobil sadeleştirme: 12,5 bin -> ~5 bin üçgen (pah kesimleri azaldı, çakıl taneleri 3x6, taşlar alt bölmesiz, bitki şeridi 4 kenar)
    tx, tb = AKV_X, AKV_T
    # sehpa/dolap: gövde, iki kapak, yuvarlak topuzlar, kısa ayaklar, üst tabla (hafif taşkın)
    kutu('Sehpa', (0.88, 0.38, 0.62), (0, 0.005, 0.37), 0.1, 2)
    kutu('SehpaUst', (0.92, 0.42, 0.03), (0, 0, 0.695), 0.4, 2)
    kutu('SehpaUst', (0.9, 0.4, 0.025), (0, 0.005, 0.0525), 0.4, 2)           # alt kuşak
    for sx in (-1, 1):
        for sy in (-1, 1): torna('SehpaAyak', [(0, 0), (0.02, 0), (0.024, 0.02), (0.026, 0.045), (0, 0.045)], 6).data.transform(Matrix.Translation((sx * 0.4, sy * 0.15, 0)))
        x = sx * 0.215
        kutu('SehpaKapak', (0.4, 0.016, 0.5), (x, -0.19, 0.37), 0.3, 2)
        kutu('SehpaKapak', (0.32, 0.006, 0.42), (x, -0.199, 0.37), 0.3, 1)    # kapak göbeği (çerçeveli panel)
        o = torna('SehpaKulp', [(0, 0), (0.008, 0), (0.006, 0.012), (0.013, 0.02), (0.012, 0.028), (0, 0.03)], 6); _one(o, -0.198)
        donustur(o, (x - sx * 0.15, 0, 0.42))
    # tank: koyu alt kuşak, cam hazne (içi boş kabuk), üst çerçeve, köşe silikonları
    kutu('TankTaban', (0.67, 0.33, 0.035), (tx, 0, tb + 0.0175), 0.4, 2)
    cw, cd, ch, k = 0.66, 0.32, 0.45, 0.007
    for sy in (-1, 1): kutu('Cam', (cw, k, ch), (tx, sy * (cd / 2 - k / 2), tb + 0.03 + ch / 2), 0.5, 1)
    for sx in (-1, 1): kutu('Cam', (k, cd - 2 * k, ch), (tx + sx * (cw / 2 - k / 2), 0, tb + 0.03 + ch / 2), 0.5, 1)
    for sx in (-1, 1):
        for sy in (-1, 1): kutu('Cerceve', (0.014, 0.014, ch), (tx + sx * (cw / 2 - 0.006), sy * (cd / 2 - 0.006), tb + 0.03 + ch / 2), 0)
    for sy in (-1, 1): kutu('Cerceve', (cw + 0.012, 0.02, 0.022), (tx, sy * (cd / 2 - 0.004), tb + 0.465), 0.45, 1)
    for sx in (-1, 1): kutu('Cerceve', (0.02, cd + 0.004, 0.022), (tx + sx * (cw / 2 - 0.004), 0, tb + 0.465), 0.45, 1)
    # su: camın hemen içinde, yüzey 1.16 (üstte ince hava payı)
    kutu('Su', (cw - 2 * k - 0.002, cd - 2 * k - 0.002, 0.42), (tx, 0, tb + 0.03 + 0.21), 0.06, 2)
    # çakıl: arkaya doğru yükselen tümsekli yatak + üstünde renkli çakıl taneleri
    bm = bmesh.new(); nx, ny = 12, 5; w, d = cw - 2 * k - 0.004, cd - 2 * k - 0.004; V = {}
    for i in range(nx + 1):
        for j in range(ny + 1):
            x = -w / 2 + w * i / nx; y = -d / 2 + d * j / ny
            h = 0.03 + 0.028 * (j / ny) + 0.006 * math.sin(i * 1.7 + j * 2.3) + 0.004 * math.cos(i * 2.9 - j * 1.1)
            V[i, j, 1] = bm.verts.new((tx + x, y, tb + 0.03 + h)); V[i, j, 0] = bm.verts.new((tx + x, y, tb + 0.031))
    for i in range(nx):
        for j in range(ny):
            bm.faces.new((V[i, j, 1], V[i + 1, j, 1], V[i + 1, j + 1, 1], V[i, j + 1, 1]))
    kenar = [(i, 0) for i in range(nx)] + [(nx, j) for j in range(ny)] + [(i, ny) for i in range(nx, 0, -1)] + [(0, j) for j in range(ny, 0, -1)]
    for a, b in zip(kenar, kenar[1:] + kenar[:1]):
        bm.faces.new((V[a + (0,)], V[b + (0,)], V[b + (1,)], V[a + (1,)]))
    bm.faces.new([V[p + (0,)] for p in kenar][::-1])
    nesne('Cakil', bm)
    for i in range(46):
        x = tx - 0.3 + ((i * 0.6180339) % 1) * 0.6; y = -0.13 + ((i * 0.37 + 0.11) % 1) * 0.26
        z = tb + 0.03 + 0.03 + 0.028 * ((y + 0.15) / 0.3) + 0.002
        elips('CakilRenk%d' % (i % 3 + 1), 0.009 + (i % 4) * 0.002, (x, y, z), (1.2, 1, 0.65), 3, 5, 0)
    # süs kale (sağ arka): kule + mazgallar + kapı oyuğu + yanında küçük kule
    def kule(x, y, r, h, ad):
        z0 = tb + 0.045
        torna(ad, [(0, z0), (r * 1.08, z0), (r, z0 + 0.01), (r * 0.96, z0 + h), (r * 1.15, z0 + h + 0.004), (r * 1.15, z0 + h + 0.018), (0, z0 + h + 0.018)], 12).data.transform(Matrix.Translation((x, y, 0)))
        for m in range(6):
            a = 2 * math.pi * m / 6
            kutu(ad, (r * 0.42, r * 0.42, 0.016), (x + math.cos(a) * r * 0.98, y + math.sin(a) * r * 0.98, z0 + h + 0.026), 0)
        return z0
    z0 = kule(tx + 0.15, 0.065, 0.042, 0.13, 'Kale'); kule(tx + 0.21, 0.09, 0.028, 0.08, 'Kale')
    kutu('Kale', (0.07, 0.05, 0.06), (tx + 0.18, 0.06, z0 + 0.03), 0.3, 2)
    kutu('KaleKapi', (0.028, 0.01, 0.04), (tx + 0.15, 0.065 - 0.043, z0 + 0.02), 0.6, 2)
    for zz in (0.07, 0.105): kutu('KaleKapi', (0.012, 0.01, 0.018), (tx + 0.15, 0.065 - 0.041, z0 + zz), 0.6, 1)
    kutu('Bayrak', (0.022, 0.003, 0.014), (tx + 0.161, 0.065, z0 + 0.2), 0.3, 1)
    boru('BayrakDirek', [(tx + 0.15, 0.065, z0 + 0.14), (tx + 0.15, 0.065, z0 + 0.21)], 0.0018, 6)
    # taşlar (ön sağ, yuvarlak dere taşı kümesi)
    for x, y, r, s in ((0.24, -0.05, 0.035, (1.3, 1, 0.7)), (0.275, -0.02, 0.025, (1.1, 1, 0.8)), (0.205, -0.085, 0.02, (1.2, 1, 0.6))):
        ad_koru(elips('Tas', r, (tx + x, y, tb + 0.065 + r * s[2] * 0.5), s, 6, 10, 0, eski=(8, 14, 1)))
    # su bitkileri: tabandan dalgalanan yassı yapraklar (sol taraf kümeleri + sağda bir küme)
    for kx, ky, n, boy in ((-0.24, 0.08, 7, 0.32), (-0.18, 0.1, 5, 0.25), (0.27, 0.1, 5, 0.22), (-0.27, -0.06, 4, 0.15)):
        for i in range(n):
            a = i * 2.4 + kx * 10; r0 = 0.01 + (i % 3) * 0.006; b = boy * (0.7 + 0.3 * ((i * 0.618) % 1))
            px, py = tx + kx + math.cos(a) * r0, ky + math.sin(a) * r0; z0 = tb + 0.055
            yon = Vector((math.cos(a), math.sin(a), 0)); dal = Vector((-yon.y, yon.x, 0)) * 0.012
            NS, BD = 6, 4  # yaprak boyunca nokta / kesit kenarı
            P = [Vector((px, py, z0)) + yon * (0.012 * t * t * 3) + dal * math.sin(t * 7 + i) + Vector((0, 0, b * t)) for t in [s / (NS - 1) for s in range(NS)]]
            ad = 'BitkiA' if i % 2 == 0 else 'BitkiB'
            o = boru(ad, [tuple(p) for p in P], [0.009 * (1 - 0.7 * (s / (NS - 1)) ** 2) + 0.001 for s in range(NS)], BD)
            # şerit yaprak: halka merkezine göre dışa (yon) doğrultuda yassılaştır, genişlik dal yönünde kalır
            for vi, v in enumerate(o.data.vertices):
                c = P[min(vi // BD, NS - 1)]; dv = v.co - c; v.co = c + dv - yon * dv.dot(yon) * 0.75
    # ışık kapağı (sabit), önünde sağda ışık düğmesi yuvası; düğme ayrı ad (Dugme)
    kutu('Kapak', (0.68, 0.34, 0.06), (tx, 0, 1.22), 0.4, 2)
    kutu('Kapak', (0.6, 0.29, 0.012), (tx, 0, 1.254), 0.5, 1)                 # üst kabartma
    kutu('DugmeYuva', (0.07, 0.01, 0.042), (tx + 0.27, -0.172, 1.22), 0.5, 2)
    kutu('Dugme', (0.05, 0.012, 0.03), (tx + 0.27, -0.179, 1.22), 0.6, 2)
    for ad in ('Sehpa', 'SehpaUst', 'SehpaAyak', 'SehpaKapak', 'SehpaKulp', 'Cam', 'Cerceve', 'CakilRenk1', 'CakilRenk2', 'CakilRenk3',
               'Kale', 'KaleKapi', 'Tas', 'BitkiA', 'BitkiB', 'Kapak'): birlestir(ad)

def akvaryum_isik():
    # ışık şeridi (kapağın altında, suyun üstünde). Orijin şeridin ortası; Unity'de (tx, 1.183, -0.1). Yanıkken ışıma, sönükken gri.
    kutu('Yuva', (0.58, 0.06, 0.014), (0, 0, 0.004), 0.5, 2)
    kutu('Isik', (0.54, 0.04, 0.01), (0, 0, -0.004), 0.6, 2)

def _yz(o):
    """XY düzleminde çizilmiş kalıbı (x: boy, y: yükseklik, z: kalınlık) YZ düzlemine çevir: x->Y, y->Z, z->X"""
    for v in o.data.vertices: v.co = Vector((v.co.z, v.co.x, v.co.y))
    o.data.update(); return o

def balik():
    # sevimli akvaryum balığı ~11 cm (kuyruk dahil). Orijin gövde ortası, başı +Y (Unity +z), sırtı +Z.
    o = torna('Govde', [(0, -0.048), (0.006, -0.046), (0.012, -0.038), (0.018, -0.022), (0.021, -0.004), (0.021, 0.012), (0.018, 0.026), (0.012, 0.036), (0.005, 0.042), (0, 0.043)], 14, True, 1)
    donustur(o, (0, 0, 0), (-90, 0, 0))
    for v in o.data.vertices: v.co.x *= 0.78; v.co.z *= 1.2
    # kuyruk: iki loblu yelpaze; sırt ve karın yüzgeci; yan yüzgeçler
    _yz(kalip('Kuyruk', [(-0.034, 0.004), (-0.05, 0.016), (-0.064, 0.03), (-0.076, 0.036), (-0.08, 0.026), (-0.072, 0.01), (-0.068, 0.0),
                         (-0.072, -0.01), (-0.08, -0.026), (-0.076, -0.036), (-0.064, -0.03), (-0.05, -0.016), (-0.034, -0.004)], -0.003, 0.003, 1))
    _yz(kalip('Yuzgec', [(-0.03, 0.016), (-0.01, 0.02), (0.01, 0.02), (-0.002, 0.03), (-0.016, 0.037), (-0.03, 0.034), (-0.034, 0.024)], -0.0025, 0.0025, 1))
    _yz(kalip('Yuzgec', [(-0.002, -0.018), (-0.018, -0.018), (-0.03, -0.022), (-0.034, -0.032), (-0.02, -0.032), (-0.008, -0.027)], -0.0025, 0.0025, 1))
    for sx in (-1, 1):
        o = elips('Yuzgec', 0.012, (0, 0, 0), (0.18, 1, 0.55), 6, 10, 0); donustur(o, (sx * 0.016, 0.006, -0.008), (0, sx * 35, sx * 30))
        elips('Goz', 0.0075, (sx * 0.0125, 0.024, 0.007), (0.6, 1, 1), 8, 12, 0)
        elips('GozBebek', 0.0042, (sx * 0.0165, 0.026, 0.008), (0.5, 1, 1), 6, 10, 0)
        elips('GozParilti', 0.0014, (sx * 0.0188, 0.028, 0.0105), (0.5, 1, 1), 4, 6, 0)
    elips('Agiz', 0.004, (0, 0.042, -0.002), (1.2, 0.5, 0.7), 6, 10, 0)
    for ad in ('Yuzgec', 'Goz', 'GozBebek', 'GozParilti'): birlestir(ad)

# ---- çamaşır makinesi (2026-12-15, Seviye 21 yeniden model). Orijin taban ortası, ön -Y; Unity YnCamasirMakinesi kökü ile aynı.
# Gövde 60 x 58 x 82 cm, ön yüz y=-0.29; kazan ağzı merkezi (0, z=0.38); panel z 0.69..0.81.
def camasir_makinesi():
    g = kutu('Govde', (0.6, 0.58, 0.79), (0, 0, 0.025 + 0.395), 0.12, 4)
    c = torna('kesici', [(0, 0), (0.152, 0), (0.152, 0.53), (0, 0.53)], 40, False); _one(c, 0.2)
    donustur(c, (0, 0, 0.38)); _oy(g, c)
    for sx in (-1, 1):
        for sy in (-1, 1): torna('Ayak', [(0, 0), (0.022, 0), (0.025, 0.012), (0.02, 0.03), (0, 0.03)], 14).data.transform(Matrix.Translation((sx * 0.24, sy * 0.22, 0)))
    # kazan ağzı lastiği (körük), kazanın içi beyaz gövdeye değmesin diye derin oyuk
    o = halka('Lastik', 0.152, 0.014, 40, 10); _one(o, -0.287); donustur(o, (0, 0, 0.38))
    o = torna('Lastik', [(0.151, 0.0), (0.139, 0.004), (0.137, 0.03), (0.151, 0.03), (0.151, 0.0)], 40, True); _one(o, -0.285); donustur(o, (0, 0, 0.38))
    # kazan ağzı çevresinde ince krom süs halkası
    o = halka('Krom', 0.172, 0.0045, 40, 8); _one(o, -0.29); donustur(o, (0, 0, 0.38))
    # üst panel bandı: hafif kabarık gri levha
    kutu('Panel', (0.58, 0.016, 0.12), (0, -0.296, 0.75), 0.35, 3)
    # deterjan çekmecesi (sol), tutamak oyuğu
    kutu('Cekmece', (0.17, 0.014, 0.085), (-0.185, -0.305, 0.75), 0.35, 3)
    kutu('CekmeceKulp', (0.1, 0.006, 0.016), (-0.185, -0.313, 0.725), 0.6, 2)
    # ekran + ışık + iki düğme
    kutu('Ekran', (0.085, 0.006, 0.042), (0.025, -0.305, 0.76), 0.4, 2)
    for i in range(3): kutu('EkranYazi', (0.012, 0.003, 0.02), (0.005 + i * 0.02, -0.309, 0.76), 0.3, 1)
    elips('Isik', 0.008, (-0.05, -0.305, 0.76), (1, 0.6, 1), 6, 12, 0)
    for i, z in enumerate((0.776, 0.724)):
        o = torna('Dugme', [(0, 0), (0.012, 0), (0.012, 0.006), (0.009, 0.01), (0, 0.011)], 14); _one(o, -0.303); donustur(o, (0.255, 0, z))
    # kadran çevresi: taban halkası + program çizgileri
    o = torna('KadranTaban', [(0.045, 0), (0.05, 0), (0.05, 0.004), (0.045, 0.004)], 32); _one(o, -0.303); donustur(o, (0.16, 0, 0.75))
    for i in range(9):
        a = math.radians(-135 + i * 33.75)
        kutu('Cizgi', (0.003, 0.004, 0.009), (0.16 + math.sin(a) * 0.059, -0.305, 0.75 + math.cos(a) * 0.059), 0.3, 1)
    # çizgileri merkeze doğru döndür
    for o in [o for o in bpy.context.scene.objects if o.name.startswith('Cizgi')]:
        cx = sum(v.co.x for v in o.data.vertices) / len(o.data.vertices); cz = sum(v.co.z for v in o.data.vertices) / len(o.data.vertices)
        a = math.atan2(cx - 0.16, cz - 0.75)
        o.data.transform(Matrix.Translation((cx, 0, cz)) @ Matrix.Rotation(a, 4, 'Y') @ Matrix.Translation((-cx, 0, -cz)))
    # alt servis kapağı (ön alt çizgi)
    kutu('Servis', (0.14, 0.006, 0.055), (0.19, -0.29, 0.075), 0.4, 2)
    for ad in ('Govde', 'Ayak', 'Lastik', 'Cizgi', 'Dugme', 'EkranYazi'): birlestir(ad)

def makine_tambur():
    # iç tambur: önü açık paslanmaz silindir, delikli iç yüz, üç kanatçık, dipte çamaşırlar.
    # Orijin tambur ekseni ortası; Unity'de makine kökünde (0, 0.38, 0.0) [Blender (0, 0.0, 0.38)]. Önü -Y. Dönerse yerel Y ekseni (Unity z).
    L = 0.4
    o = torna('Tambur', [(0, 0), (0.138, 0), (0.14, 0.01), (0.14, L), (0.146, L + 0.004), (0.146, L + 0.012), (0.132, L + 0.012), (0.132, 0.008), (0, 0.008)], 36, True)
    _one(o, L / 2 + 0.0); donustur(o, (0, -0.04, 0))
    for i in range(3):
        a = math.radians(90 + i * 120)
        kutu('Kanat', (0.03, L - 0.03, 0.03), (math.cos(a) * 0.122, -0.04 - 0.005, math.sin(a) * 0.122), 0.5, 2)
    for o in [o for o in bpy.context.scene.objects if o.name.startswith('Kanat')]:
        cx = sum(v.co.x for v in o.data.vertices) / len(o.data.vertices); cz = sum(v.co.z for v in o.data.vertices) / len(o.data.vertices)
        a = math.atan2(cz, cx)
        o.data.transform(Matrix.Translation((cx, 0, cz)) @ Matrix.Rotation(-(a - math.pi / 2), 4, 'Y') @ Matrix.Translation((-cx, 0, -cz)))
    for k in range(5):
        for i in range(14):
            a = 2 * math.pi * (i + 0.5 * (k % 2)) / 14; y = -0.04 + L / 2 - 0.05 - k * 0.075
            elips('Delik', 0.0055, (math.cos(a) * 0.131, y, math.sin(a) * 0.131), (0.4, 1, 1), 4, 6, 0).data.transform(
                Matrix.Translation((math.cos(a) * 0.131, 0, math.sin(a) * 0.131)) @ Matrix.Rotation(-a, 4, 'Y') @ Matrix.Translation((-math.cos(a) * 0.131, 0, -math.sin(a) * 0.131)))
    # çamaşırlar: tamburun dibinde kabarık yığın (camdan görünür)
    for x, y, z, r, s, ad in ((-0.05, -0.1, -0.085, 0.06, (1.3, 1.1, 0.6), 'Camasir1'), (0.055, -0.08, -0.09, 0.055, (1.2, 1.2, 0.55), 'Camasir1'),
                              (0.0, 0.0, -0.095, 0.07, (1.5, 1.4, 0.5), 'Camasir1'), (0.02, -0.14, -0.07, 0.04, (1.4, 0.9, 0.55), 'Camasir2'),
                              (-0.075, -0.03, -0.06, 0.04, (1.2, 1.3, 0.6), 'Camasir2')):
        elips(ad, r, (x, y, z), s, 8, 14, 1)
    o = boru('Corap', [(0.07, -0.16, -0.07), (0.03, -0.17, -0.045), (-0.03, -0.15, -0.05), (-0.05, -0.17, -0.075)], 0.014, 10, alt=1)
    for ad in ('Kanat', 'Delik', 'Camasir1', 'Camasir2'): birlestir(ad)

def makine_kapagi():
    # yuvarlak kapak. Orijin SOL menteşe; kapak merkezi +X 0.19'da, arkası y=0 (gövdeye bakar), önü -Y.
    # Unity: makine kökünde (-0.19, 0.38, -0.30)'a koy; açılınca yerel Y ekseninde +100 derece (dışa, sola).
    C = (0.19, 0.0, 0.0)
    o = torna('Cerceve', [(0.122, 0.0), (0.168, 0.0), (0.178, 0.008), (0.18, 0.02), (0.174, 0.032), (0.158, 0.04), (0.135, 0.038), (0.122, 0.028), (0.12, 0.01), (0.122, 0.0)], 48)
    _one(o, -0.003); donustur(o, C)
    o = halka('Krom', 0.142, 0.007, 48, 8); _one(o, -0.04); donustur(o, C)
    o = torna('Cam', [(0, -0.04), (0.06, -0.034), (0.1, -0.018), (0.124, 0.0), (0.124, 0.03), (0.1, 0.034), (0.06, 0.04), (0, 0.042)], 32)
    _one(o, 0.0); donustur(o, C)
    kutu('Kulp', (0.026, 0.03, 0.095), (0.19 + 0.168, -0.03, 0), 0.6, 3)
    kutu('Mentese', (0.04, 0.03, 0.09), (0.008, -0.012, 0), 0.5, 3)
    birlestir('Cerceve')

def makine_kadran():
    # program kadranı. Orijin kadranın arka yüz merkezi (panel yüzeyi), önü -Y; döner eksen yerel Y (Unity z).
    # Unity: makine kökünde (0.16, 0.75, -0.303).
    o = torna('Kadran', [(0, 0), (0.043, 0), (0.044, 0.006), (0.041, 0.024), (0.036, 0.03), (0, 0.031)], 32); _one(o, 0.0)
    kutu('Tutamak', (0.016, 0.022, 0.07), (0, -0.036, 0), 0.6, 3)
    kutu('Ibre', (0.006, 0.006, 0.022), (0, -0.048, 0.022), 0.5, 2)

# ---- 2026-12-22 yeni küçük eşyalar
def cekmece_kilidi():
    # çekmece kilit göbeği (2026-12-22): pirinç oval rozet (2.8 x 3.0 cm, kubbeli kenar), ortada 1.6 cm silindir göbek (rozetten 4 mm çıkık),
    # göbekte gerçek anahtar yarığı (delinmiş; koyu iç dolgu 'Delik' yarığın duvarlarını ve dibini kaplar). Orijin arka yüzün ortası
    # (çekmeceye değen yüz, y=0), ön -Y; toplam derinlik 6.5 mm.
    o = torna('Rozet', [(0, 0), (0.014, 0), (0.014, 0.0007), (0.0128, 0.0019), (0.0105, 0.0025), (0, 0.0025)], 32); _one(o); donustur(o, olcek=(1, 1, 1.08))
    g = torna('Gobek', [(0, 0.002), (0.0082, 0.002), (0.0082, 0.0056), (0.0077, 0.0063), (0.007, 0.0065), (0.0066, 0.0062), (0.0062, 0.0065), (0, 0.0065)], 28); _one(g)
    # anahtar deliği: üstte yuvarlak, altta aşağı doğru hafif genişleyen yarık (klasik mobilya kilidi)
    a0 = math.degrees(math.acos(0.0009 / 0.0022))
    yarik = [(-0.0012, -0.0052), (0.0012, -0.0052)] + \
            [(0.0022 * math.cos(math.radians(-a0 + k * (180 + 2 * a0) / 14)), 0.0032 + 0.0022 * math.sin(math.radians(-a0 + k * (180 + 2 * a0) / 14))) for k in range(15)]
    kes = kalip('_kes', yarik, 0.0035, 0.008, 0); donustur(kes, (0, 0, 0), (90, 0, 0))
    birlestir('Gobek'); _oy(bpy.data.objects['Gobek'], kes)
    # Delik: yarığın içini kaplayan koyu astar (dip + duvarlar, ön yüzü AÇIK; içe bakan yüzlerle oyuk görünür)
    bm = bmesh.new(); n = len(yarik); y0, y1 = -0.0034, -0.0064
    dip = [bm.verts.new((x * 0.97, y0, z * 0.97 + 0.00005)) for x, z in yarik]; agiz = [bm.verts.new((x * 0.97, y1, z * 0.97 + 0.00005)) for x, z in yarik]
    f = bm.faces.new(dip); bmesh.ops.triangulate(bm, faces=[f])
    for i in range(n): bm.faces.new((dip[i], dip[(i + 1) % n], agiz[(i + 1) % n], agiz[i]))
    d = nesne('Delik', bm, False, 0)
    me = d.data; me.update()
    if next(p for p in me.polygons if abs(p.normal.y) > 0.9).normal.y > 0: me.flip_normals()  # dip öne (-Y) baksın

def ortu_kancasi():
    # örtü askısı kancası (2026-12-22): oval ahşap plaka (6 x 9 cm, 1.5 cm, kenarı yuvarlak pervazlı), plakadan çıkan dökme J-kanca
    # (6 mm, duvardan 6 cm, ucu yukarı kıvrık, ucunda top), kancanın plakaya oturduğu kubbeli dökme taban, iki pirinç vida.
    # Orijin plakanın arka yüzü ortası (duvara değen, y=0), ön -Y, yukarı +Z. Asma noktası: ASMA_NOKTASI (çalışınca yazdırılır).
    o = torna('Plaka', [(0, 0), (0.03, 0), (0.03, 0.007), (0.0292, 0.0105), (0.027, 0.0128), (0.0235, 0.0142), (0.021, 0.015), (0, 0.015)], 36)
    _one(o); donustur(o, olcek=(1, 1, 1.5))
    zt = 0.006  # kanca tabanının yüksekliği
    o = torna('Kanca', [(0, 0), (0.0095, 0), (0.009, 0.0025), (0.0065, 0.0045), (0.0045, 0.0058), (0, 0.006)], 18); _one(o, -0.0148); donustur(o, (0, 0, zt))
    # merkez çizgisi: plakadan öne-aşağı inen kol, alt kıvrım, yukarı kalkan uç (Chaikin ile yumuşatılır)
    P = [Vector(p) for p in ((0, -0.014, zt), (0, -0.024, zt - 0.003), (0, -0.034, zt - 0.010), (0, -0.042, zt - 0.019), (0, -0.050, zt - 0.024),
                             (0, -0.0565, zt - 0.019), (0, -0.0585, zt - 0.009), (0, -0.0575, zt + 0.001))]
    for _ in range(3):
        Q = [P[0]]
        for a, b in zip(P, P[1:]): Q += [a * 0.75 + b * 0.25, a * 0.25 + b * 0.75]
        Q.append(P[-1]); P = Q
    r = 0.003
    boru('Kanca', [tuple(p) for p in P], r, 10)
    elips('Kanca', 0.0052, tuple(P[-1] + Vector((0, 0.0004, 0.0018))), (1, 1, 1), 8, 12, 0)
    # asma noktası: kıvrımın iç (üst) yüzeyinin en alçak noktası
    global ASMA_NOKTASI
    enalt = None
    for i in range(1, len(P) - 1):
        t = (P[i + 1] - P[i - 1]).normalized(); nrm = Vector((0, -t.z, t.y))  # YZ düzleminde dik
        if nrm.z < 0: nrm = -nrm
        q = P[i] + nrm * r
        if q.y < -0.03 and (enalt is None or q.z < enalt.z): enalt = q
    ASMA_NOKTASI = enalt
    print('[asma] OrtuKancasi asma noktasi (Blender x,y,z):', tuple(round(c, 4) for c in enalt))
    for zz in (0.034, -0.034):
        o = torna('Vida', [(0, 0), (0.0042, 0), (0.0042, 0.0008), (0.003, 0.0019), (0, 0.0022)], 12); _one(o, -0.0148); donustur(o, (0, 0, zz))
        k = kutu('_kes', (0.0075, 0.004, 0.0009), (0, -0.0172, zz), 0, 1); _oy(o, k)
    for ad in ('Kanca', 'Vida'): birlestir(ad)

def sac_kurutma_tutucu():
    # saç kurutma makinesi tutucusu (2026-12-22): yuvarlak köşeli duvar plakası (7 x 10 cm, 1.2 cm), öne çıkan iki kollu taşıyıcı ve
    # yatay halka (iç çap 6 cm, merkez duvardan 7 cm; makinenin ağzı halkadan aşağı geçer, gövde halkaya oturur), halkanın içinde
    # iki vida. Orijin plakanın arka yüzü ortası (duvara değen, y=0), ön -Y, yukarı +Z.
    kutu('Plaka', (0.07, 0.012, 0.10), (0, -0.006, 0), 0.9, 3)
    kutu('Plaka', (0.056, 0.003, 0.086), (0, -0.0125, 0), 0.6, 2)  # önde hafif kabarık yüz
    zr = -0.018; cy = -0.07; R = 0.0355; r = 0.0055
    h = halka('Halka', R, r, 40, 10); donustur(h, (0, cy, zr), (0, 0, 0), (1, 1, 1.25))
    # taşıyıcı kollar: plakanın önünden halkanın arka yayına, alttan destek payandası ile
    for sx in (-1, 1):
        a = math.radians(32); hx, hy = sx * R * math.sin(a), cy + R * math.cos(a)
        boru('Halka', [(sx * 0.02, -0.012, zr + 0.016), (sx * 0.02, -0.022, zr + 0.012), (hx, hy + 0.004, zr + 0.002), (hx, hy, zr)], 0.0045, 10)
        boru('Halka', [(sx * 0.016, -0.012, zr - 0.024), (sx * 0.018, -0.024, zr - 0.016), (hx * 0.95, hy + 0.002, zr - 0.004)], 0.0035, 8)
    for zz in (0.034, -0.036):
        o = torna('Vida', [(0, 0), (0.004, 0), (0.004, 0.0008), (0.0028, 0.0018), (0, 0.002)], 12); _one(o, -0.0152); donustur(o, (0, 0, zz))
        k = kutu('_kes', (0.007, 0.004, 0.0009), (0, -0.0175, zz), 0, 1); _oy(o, k)
    for ad in ('Plaka', 'Halka', 'Vida'): birlestir(ad)

if __name__ == '__main__':
    os.makedirs(CIKIS, exist_ok=True)
    for ad, f in (('SacKurutma', sac_kurutma), ('Tencere', tencere), ('TirasKopugu', tiras_kopugu), ('BaloncukSisesi', baloncuk_sisesi),
                  ('Sampuan', sampuan), ('LastikOrdek', lastik_ordek), ('Corap', corap), ('Terlik', terlik), ('Topuklu', topuklu),
                  ('TuvaletKagidi', tuvalet_kagidi), ('Pil', pil), ('UnPaketi', un_paketi), ('Kurek', kurek), ('Musluk', musluk), ('Anahtar', anahtar), ('Sepet', sepet),
                  ('RobotSupurge', robot_supurge), ('RobotFirca', robot_firca), ('IslakMendil', islak_mendil),
                  ('Ayi', ayi), ('TerlikKedi', lambda: terlik_cift(1)), ('TerlikOrdek', lambda: terlik_cift(2)), ('TerlikDuz', lambda: terlik_cift(0)),
                  ('Kumanda', kumanda), ('Fener', fener), ('Kek', kek), ('Termos', termos), ('LastikTavuk', lastik_tavuk),
                  ('Kavanoz', kavanoz), ('TahtaKasik', tahta_kasik), ('EkmekKutusuGovde', ekmek_govde), ('EkmekKutusuKapak', ekmek_kapak), ('MeyveSuyu', meyve_suyu),
                  ('Deterjan', deterjan), ('TozDeterjan', toz_deterjan), ('Sabun', sabun), ('Kurabiye', kurabiye), ('Elma', elma),
                  ('ArabaGovde', araba_govde), ('ArabaTeker', araba_teker), ('KurmaAnahtari', kurma_anahtari), ('KupSusu', kup_susu), ('KoliBandi', koli_bandi),
                  ('SihirSapkasi', sihir_sapkasi), ('Vazo', vazo), ('CayTepsisi', cay_tepsisi), ('Cizme', cizme), ('AyakkabiCift', ayakkabi_cift), ('ResimDefteri', resim_defteri), ('ElCantasi', el_cantasi),
                  ('KucukTop', kucuk_top), ('Yumak', yumak), ('Ucurtma', ucurtma), ('SandikGovde', sandik_govde), ('SandikKapak', sandik_kapak),
                  ('MuzikKutusuGovde', muzik_govde), ('MuzikKutusuKapak', muzik_kapak), ('MuzikAy', muzik_ay), ('MuzikKol', muzik_kol),
                  ('VanaGovde', vana_govde), ('AnaVanaGovde', ana_vana_govde), ('VanaKol', vana_kol), ('KlozetVanasi', klozet_vanasi), ('DugmeKapagi', dugme_kapagi),
                  ('KapiKilidi', kapi_kilidi), ('KilitDil', kilit_dil), ('AnahtarAskisi', anahtar_askisi), ('BalikYemi', balik_yemi), ('BuyukSaksi', buyuk_saksi),
                  ('YemlikTepsi', yemlik_tepsi), ('HortumMakara', hortum_makara), ('HortumTabanca', hortum_tabanca), ('Sebil', sebil), ('SebilMusluk', sebil_musluk),
                  ('MamaPaketi', mama_paketi), ('GeceLambasi', gece_lambasi), ('KurabiyeKutusu', kurabiye_kutusu), ('PencereKolu', pencere_kolu), ('DuvarSaati', duvar_saati),
                  ('PlajTopu', plaj_topu), ('Agac', agac), ('UyuyanBaba', uyuyan_baba), ('ZHarfi', z_harfi), ('SekerSepeti', seker_sepeti), ('SigortaKasa', sigorta_kasa), ('SalterGovde', salter_govde), ('SalterKol', salter_kol), ('SigortaKapak', sigorta_kapak),
                  ('Akvaryum', akvaryum), ('AkvaryumIsik', akvaryum_isik), ('Balik', balik), ('CamasirMakinesi', camasir_makinesi),
                  ('MakineTambur', makine_tambur), ('MakineKapagi', makine_kapagi), ('MakineKadran', makine_kadran),
                  ('CekmeceKilidi', cekmece_kilidi), ('OrtuKancasi', ortu_kancasi), ('SacKurutmaTutucu', sac_kurutma_tutucu)):
        if SECILI and ad not in SECILI: continue
        temizle(); f(); disa_aktar(ad)
