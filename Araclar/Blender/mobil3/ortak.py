# -*- coding: utf-8 -*-
# mobil3 ortak yardimcilari (2026-12-22): Blender'da on hazirlanan modeller (kapilar, kavanoz, yemlik, portmanto, koli bandi).
# Kurallar (proje: esya_modelle.py / acilir_yardimci.py ile ayni):
#   - Olcu metre, taban z = 0, on yuz Blender -Y (Unity'de ModelEkle 180 derece cevirir -> yerel -z).
#   - Her renk yuvasi ayri nesne (Unity ModelEkle: MP("Ad", renk) / MD("Ad", renk) nesne adiyla eslesir).
#   - Mentese/kapak parcalarinin nesne orijini (pivot) mentese ekseninde; cocuk parcalar (kol, pano...) ebeveyniyle doner.
#   - Butun parcalar kapali katidir (acik kenar yok, normaller disa); acik kaplarda gercek ic kabuk (dfdbb76 kurali).
#   - FBX: FBX_SCALE_UNITS, axis_forward -Z, axis_up Y, bake_space_transform=False (ebeveyn-cocuk pivotlari korunur).
import bpy, bmesh, math, os
from mathutils import Vector, Matrix

BURA = os.path.dirname(os.path.abspath(__file__))
ONIZLEME = os.path.join(BURA, "onizleme")
os.makedirs(ONIZLEME, exist_ok=True)

# ------------------------------------------------------------------ sahne
def temizle():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o, do_unlink=True)
    for c in list(bpy.data.collections): bpy.data.collections.remove(c)
    for kol in (bpy.data.meshes, bpy.data.lights, bpy.data.cameras, bpy.data.images):
        for x in list(kol): kol.remove(x)

def _lin(c): return ((c + 0.055) / 1.055) ** 2.4 if c > 0.04045 else c / 12.92

def malz(ad, rgb, puruz=0.6, metal=0.0, alfa=1.0):
    """Onizleme malzemesi (Unity'de renk/malzeme SahneKurucu'dan verilir; burada yalniz render ve FBX malzeme adi icin)."""
    m = bpy.data.materials.get(ad) or bpy.data.materials.new(ad)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    if b:
        b.inputs["Base Color"].default_value = (_lin(rgb[0]), _lin(rgb[1]), _lin(rgb[2]), 1.0)
        b.inputs["Roughness"].default_value = puruz
        b.inputs["Metallic"].default_value = metal
        if alfa < 1.0:
            b.inputs["Alpha"].default_value = alfa
            if "Specular IOR Level" in b.inputs: b.inputs["Specular IOR Level"].default_value = 0.9
    m.diffuse_color = (_lin(rgb[0]), _lin(rgb[1]), _lin(rgb[2]), alfa)
    m.use_backface_culling = True          # Unity URP Cull Back gibi: ters normal / acik kabuk onizlemede de gorunur
    if alfa < 1.0:
        try: m.surface_render_method = 'BLENDED'
        except Exception: pass
        try: m.use_transparency_overlap = True
        except Exception: pass
    return m

def nesne(ad, bm, m=None, yumusak=True, aci=None, pivot=None, ebeveyn=None, normal_duzelt=True):
    """bmesh'i nesneye cevirir. pivot: dunya koordinatinda orijin. ebeveyn: donmemis ebeveyn (orijini dunya konumunda)."""
    if normal_duzelt: bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    pv = Vector(pivot) if pivot is not None else Vector((0, 0, 0))
    if pv.length > 0: bmesh.ops.translate(bm, vec=-pv, verts=bm.verts)
    me = bpy.data.meshes.new(ad); bm.to_mesh(me); bm.free()
    for p in me.polygons: p.use_smooth = yumusak
    ob = bpy.data.objects.new(ad, me)
    bpy.context.scene.collection.objects.link(ob)
    if m is not None: ob.data.materials.append(m)
    if aci is not None:
        k = ob.modifiers.new('K', 'EDGE_SPLIT'); k.split_angle = math.radians(aci); k.use_edge_sharp = False
    if ebeveyn is not None:
        bpy.context.view_layer.update()
        ob.parent = ebeveyn; ob.matrix_parent_inverse = Matrix.Identity(4)
        ob.location = pv - ebeveyn.matrix_world.translation
    else:
        ob.location = pv
    return ob

# ------------------------------------------------------------------ geometri (hepsi kapali kati)
def _R(rot):
    return Matrix.Rotation(math.radians(rot[2]), 3, 'Z') @ Matrix.Rotation(math.radians(rot[1]), 3, 'Y') @ Matrix.Rotation(math.radians(rot[0]), 3, 'X')

def kutu(bm, c, s, pah=0.0, rot=(0, 0, 0), kose=2):
    """Pahli (yuvarlatilmis kenarli) kutu. pah: kenar yaricapi (m)."""
    R = _R(rot); c = Vector(c)
    if pah <= 0:
        res = bmesh.ops.create_cube(bm, size=1.0)
        for v in res['verts']: v.co = c + R @ Vector((v.co.x * s[0], v.co.y * s[1], v.co.z * s[2]))
        return
    sx, sy, sz = s[0] * 0.5, s[1] * 0.5, s[2] * 0.5
    r = min(pah, sx * 0.45, sy * 0.45, sz * 0.45)
    def rr(hx, hy, cr):
        pts = []; cx, cy = max(0.0, hx - cr), max(0.0, hy - cr)
        for qx, qy, a0 in [(cx, cy, 0), (-cx, cy, math.pi * 0.5), (-cx, -cy, math.pi), (cx, -cy, math.pi * 1.5)]:
            for k in range(kose + 1):
                a = a0 + (math.pi * 0.5) * (k / kose); pts.append((qx + cr * math.cos(a), qy + cr * math.sin(a)))
        return pts
    ic = max(r * 0.3, 1e-4)
    kat = [(-sz, rr(sx - r * 0.7, sy - r * 0.7, ic)), (-sz + r * 0.7, rr(sx, sy, r)), (sz - r * 0.7, rr(sx, sy, r)), (sz, rr(sx - r * 0.7, sy - r * 0.7, ic))]
    hal = [[bm.verts.new(c + R @ Vector((x, y, z))) for x, y in p] for z, p in kat]
    n = len(hal[0])
    for i in range(3):
        for k in range(n): bm.faces.new((hal[i][k], hal[i][(k + 1) % n], hal[i + 1][(k + 1) % n], hal[i + 1][k]))
    bm.faces.new(list(reversed(hal[0]))); bm.faces.new(hal[-1])

def silindir(bm, c, r1, r2, h, dilim=16, rot=(0, 0, 0)):
    R = _R(rot)
    res = bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=dilim, radius1=r1, radius2=r2, depth=h)
    for v in res['verts']: v.co = Vector(c) + R @ v.co

def kure(bm, c, r, sc=(1, 1, 1), dilim=12, kat=8, rot=(0, 0, 0)):
    R = _R(rot)
    res = bmesh.ops.create_uvsphere(bm, u_segments=dilim, v_segments=kat, radius=r)
    for v in res['verts']: v.co = Vector(c) + R @ Vector((v.co.x * sc[0], v.co.y * sc[1], v.co.z * sc[2]))

def torna(bm, profil, dilim=24, c=(0, 0, 0), rot=(0, 0, 0), kapali=False, aci0=0.0, olcek=(1, 1, 1)):
    """profil [(r, z)] -> Z ekseni etrafinda doner. r=0 noktalar kutup olur. kapali=True: son halka ilke baglanir (halka kesitli kati)."""
    R = _R(rot); c = Vector(c); hal = []
    for r, z in profil:
        if r <= 1e-7: hal.append([bm.verts.new(c + R @ Vector((0, 0, z)))])
        else:
            hal.append([bm.verts.new(c + R @ Vector((r * math.cos(aci0 + 2 * math.pi * i / dilim) * olcek[0], r * math.sin(aci0 + 2 * math.pi * i / dilim) * olcek[1], z * olcek[2]))) for i in range(dilim)])
    ciftler = list(zip(hal, hal[1:])) + ([(hal[-1], hal[0])] if kapali else [])
    for a, b in ciftler:
        if len(a) == 1 and len(b) == 1: continue
        for i in range(dilim):
            j = (i + 1) % dilim
            if len(a) == 1: bm.faces.new((a[0], b[j], b[i]))
            elif len(b) == 1: bm.faces.new((a[i], a[j], b[0]))
            else: bm.faces.new((a[i], a[j], b[j], b[i]))

def boru(bm, noktalar, r, dilim=10, kapak=True):
    """Noktalar boyunca boru; r sayi ya da nokta basina liste (0 -> sivri uc). Uclar kapali."""
    P = [Vector(p) for p in noktalar]; n = len(P)
    Rr = r if isinstance(r, (list, tuple)) else [r] * n
    T = [(P[min(i + 1, n - 1)] - P[max(i - 1, 0)]).normalized() for i in range(n)]
    yuk = Vector((0, 0, 1)) if abs(T[0].z) < 0.9 else Vector((1, 0, 0))
    N = T[0].cross(yuk).normalized(); hal = []
    for i in range(n):
        if i > 0:
            ax = T[i - 1].cross(T[i])
            if ax.length > 1e-7: N = (Matrix.Rotation(T[i - 1].angle(T[i]), 3, ax.normalized()) @ N).normalized()
        B = T[i].cross(N)
        if Rr[i] <= 1e-7: hal.append([bm.verts.new(P[i])])
        else: hal.append([bm.verts.new(P[i] + (N * math.cos(2 * math.pi * k / dilim) + B * math.sin(2 * math.pi * k / dilim)) * Rr[i]) for k in range(dilim)])
    for a, b in zip(hal, hal[1:]):
        for k in range(dilim):
            kk = (k + 1) % dilim
            if len(a) == 1: bm.faces.new((a[0], b[k], b[kk]))
            elif len(b) == 1: bm.faces.new((a[k], a[kk], b[0]))
            else: bm.faces.new((a[k], a[kk], b[kk], b[k]))
    if kapak:
        if len(hal[0]) > 1: bm.faces.new(list(reversed(hal[0])))
        if len(hal[-1]) > 1: bm.faces.new(hal[-1])

def simit(bm, c, R, r, su=24, sv=8, rot=(0, 0, 0)):
    Rm = _R(rot); hal = []
    for i in range(su):
        a = 2 * math.pi * i / su; cp = Vector((R * math.cos(a), R * math.sin(a), 0)); rd = Vector((math.cos(a), math.sin(a), 0))
        hal.append([bm.verts.new(Vector(c) + Rm @ (cp + rd * (r * math.cos(2 * math.pi * j / sv)) + Vector((0, 0, r * math.sin(2 * math.pi * j / sv))))) for j in range(sv)])
    for i in range(su):
        a, b = hal[i], hal[(i + 1) % su]
        for j in range(sv): bm.faces.new((a[j], b[j], b[(j + 1) % sv], a[(j + 1) % sv]))

def kesit_cek(bm, kesitler, kapak=True):
    """kesitler: ayni sayida noktali halkalar (Vector listesi), alttan uste; aralarini orer, uclari kapatir."""
    hal = [[bm.verts.new(Vector(p)) for p in k] for k in kesitler]; n = len(hal[0])
    for a, b in zip(hal, hal[1:]):
        for k in range(n): bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k]))
    if kapak: bm.faces.new(list(reversed(hal[0]))); bm.faces.new(hal[-1])

# ------------------------------------------------------------------ disa aktarma ve denetim
def ucgen(objs=None):
    dg = bpy.context.evaluated_depsgraph_get(); t = 0
    for o in (objs or [o for o in bpy.context.scene.objects if o.type == 'MESH']):
        e = o.evaluated_get(dg); me = e.to_mesh(); me.calc_loop_triangles(); t += len(me.loop_triangles); e.to_mesh_clear()
    return t

def denetle(objs=None):
    """Acik kenar ve ters ada sayisi (kapali parcalarda isaretli hacim < 0 ise ters)."""
    sorun = []
    for o in (objs or [o for o in bpy.context.scene.objects if o.type == 'MESH']):
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
        acik = sum(1 for e in bm.edges if e.is_boundary)
        hacim = 0.0
        for f in bm.faces:
            vs = [v.co for v in f.verts]
            for i in range(1, len(vs) - 1): hacim += vs[0].dot(vs[i].cross(vs[i + 1])) / 6
        bm.free()
        if acik or hacim < 0: sorun.append(f"{o.name}: acik kenar {acik}, hacim {hacim:.6f}")
    return sorun

def disa_aktar(ad, klasor=BURA):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(filepath=os.path.join(klasor, ad + '.fbx'), use_selection=True, object_types={'MESH'}, use_mesh_modifiers=True,
                             global_scale=1.0, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS', path_mode='STRIP',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=False, mesh_smooth_type='FACE', use_tspace=False)
    t = ucgen(objs); s = denetle(objs)
    print(f"[MOBIL3] {ad}: {len(objs)} parca, {t} ucgen, sorun: {s if s else 'yok'}  |  " + ", ".join(f"{o.name}={ucgen([o])}" for o in objs))
    return t, s

# ------------------------------------------------------------------ onizleme
def _isik_kamera(merkez, uzak):
    sc = bpy.context.scene
    for ad, rot, guc, aci in (("Gunes", (52, 0, 28), 2.6, 8.0), ("Dolgu", (65, 0, -120), 0.7, 25.0)):
        ld = bpy.data.lights.new(ad, 'SUN'); ld.energy = guc; ld.angle = math.radians(aci)
        lo = bpy.data.objects.new(ad, ld); sc.collection.objects.link(lo)
        lo.rotation_euler = tuple(math.radians(x) for x in rot)
    cd = bpy.data.cameras.new("Kam"); cd.lens = 50
    kam = bpy.data.objects.new("Kam", cd); sc.collection.objects.link(kam); sc.camera = kam
    return kam

def render(cikis_on, gorunumler, odak=None, boyut=(640, 640), uzak_carpan=1.0, zemin=True, arka=(0.90, 0.86, 0.80), merkez=None, lens=50):
    """gorunumler: [(etiket, yon_vektoru)]. odak: cerceveye sigacak nesneler (yoksa butun meshler). Dosyalar: <cikis_on>_<etiket>.png"""
    sc = bpy.context.scene
    sc.render.engine = 'BLENDER_EEVEE'
    sc.render.resolution_x, sc.render.resolution_y = boyut
    sc.render.image_settings.file_format = 'PNG'; sc.render.film_transparent = False
    try: sc.view_settings.view_transform = 'Standard'
    except Exception: pass
    if hasattr(sc, 'eevee') and hasattr(sc.eevee, 'taa_render_samples'): sc.eevee.taa_render_samples = 32
    if not sc.world: sc.world = bpy.data.worlds.new("D")
    sc.world.use_nodes = True
    bg = sc.world.node_tree.nodes.get("Background")
    if bg: bg.inputs[0].default_value = (_lin(arka[0]), _lin(arka[1]), _lin(arka[2]), 1); bg.inputs[1].default_value = 0.55
    objs = odak or [o for o in sc.objects if o.type == 'MESH']
    bpy.context.view_layer.update()
    pts = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
    mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    c = merkez if merkez is not None else (mn + mx) * 0.5
    uzak = max(0.08, (mx - mn).length * 0.5) * 3.0 * uzak_carpan
    eklenen = []
    if zemin:
        bm = bmesh.new(); kutu(bm, (c.x, c.y, mn.z - 0.0005 - uzak * 0.01), (uzak * 8, uzak * 8, uzak * 0.02))
        z = nesne("_Zemin", bm, malz("_Zemin", (0.93, 0.90, 0.85), 0.9)); eklenen.append(z)
    kam = _isik_kamera(c, uzak); kam.data.lens = lens
    eklenen += [kam] + [o for o in sc.objects if o.type == 'LIGHT']
    dosyalar = []
    for et, yon in gorunumler:
        p = c + Vector(yon).normalized() * uzak
        kam.location = p; kam.rotation_euler = (c - p).to_track_quat('-Z', 'Y').to_euler()
        f = f"{cikis_on}_{et}.png"; sc.render.filepath = f; bpy.ops.render.render(write_still=True); dosyalar.append(f)
    for o in eklenen:
        d = o.data; bpy.data.objects.remove(o, do_unlink=True)
        if isinstance(d, bpy.types.Mesh): bpy.data.meshes.remove(d)
        elif isinstance(d, bpy.types.Light): bpy.data.lights.remove(d)
        elif isinstance(d, bpy.types.Camera): bpy.data.cameras.remove(d)
    return dosyalar

UC_DORT = ("34", (0.75, -1.0, 0.55))
ON = ("on", (0.0, -1.0, 0.12))

def koleksiyona_al(ad, objs, kayma=(0, 0, 0)):
    """Kaynak .blend icin: verilen nesneleri adli koleksiyona tasir ve kaydirir (kok nesneler)."""
    col = bpy.data.collections.new(ad); bpy.context.scene.collection.children.link(col)
    for o in objs:
        for c in list(o.users_collection): c.objects.unlink(o)
        col.objects.link(o)
        if o.parent is None: o.location += Vector(kayma)
    return col

def cakisma(objs, esik=0.0):
    """Nesne ciftleri arasinda kesisen ucgen var mi (BVH overlap). Ebeveyn-cocuk ciftleri de denetlenir. [(a, b, adet)]"""
    from mathutils.bvhtree import BVHTree
    bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); agac = {}
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh()
        vs = [o.matrix_world @ v.co for v in me.vertices]; fs = [list(p.vertices) for p in me.polygons]
        agac[o.name] = BVHTree.FromPolygons(vs, fs); e.to_mesh_clear()
    sonuc = []
    ad = list(agac)
    for i in range(len(ad)):
        for j in range(i + 1, len(ad)):
            n = len(agac[ad[i]].overlap(agac[ad[j]]))
            if n > esik: sonuc.append((ad[i], ad[j], n))
    return sonuc

def ic_cakisma(bm_ad_listesi):
    """Ayni nesne icindeki ayri adalar (or. kurabiyeler) kesisiyor mu: [(ad, [bmesh parcalari])] -> uyari listesi."""
    from mathutils.bvhtree import BVHTree
    uyari = []
    for ad, parcalar in bm_ad_listesi:
        agaclar = [BVHTree.FromBMesh(b) for b in parcalar]
        for i in range(len(agaclar)):
            for j in range(i + 1, len(agaclar)):
                if agaclar[i].overlap(agaclar[j]): uyari.append(f"{ad}[{i}]x[{j}]")
    return uyari
