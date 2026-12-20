# Acilir kapak, surgu cekmece ve ici oyuk govde yardimcilari (Unity Acilir.cs uyumlu pivot + hiyerarsi!)
# Pivot kurali:
#   - Kapak (sol mentese): pivot sol on kenarda (x_sol, y_on, z_orta) -> Z etrafinda (Unity Y) acilir
#   - Kapak (sag mentese): pivot sag on kenarda (x_sag, y_on, z_orta) -> Z etrafinda (Unity Y) acilir
#   - Kapak (ust/sandik):  pivot arka ust kenarda (x_orta, y_arka, z_mentese) -> X etrafinda acilir
#   - Kapak (firin alt):   pivot alt on kenarda (x_orta, y_on, z_alt) -> X etrafinda one acilir
#   - Cekmece:             pivot cekmece on/orta merkezinde -> -Y (Unity -Z) one kayar; ici oyuk 3B kutu!
import bpy, bmesh, math, os
from mathutils import Vector, Euler
import uret_d2_parti1 as u
from uret_d2_parti1 import add_box, add_cyl, add_sph, add_torus, add_tube, mat

def parca_pivot(ad, bm, materyal, pivot=(0,0,0), parent=None, yumusak=True):
    """Dunya koordinatlarinda kurulmus bmesh'i 'pivot' noktasini origin yapacak sekilde objeye cevirir."""
    pv = Vector(pivot)
    if pv.length > 0:
        bmesh.ops.translate(bm, vec=-pv, verts=bm.verts)
    m = bpy.data.meshes.new(ad)
    bm.to_mesh(m); bm.free()
    for p in m.polygons:
        p.use_smooth = yumusak
    o = bpy.data.objects.new(ad, m)
    bpy.context.scene.collection.objects.link(o)
    o.data.materials.append(materyal)
    if parent is not None:
        o.parent = parent
        o.location = pv - parent.location
    else:
        o.location = pv
    return o

def add_hollow_box(bm, center, size, wall=0.028, open_front=True, open_top=False, bevel=0.004):
    """Ici tamamen oyuk 3B dolap/sandik/cekmece kutusu olusturur."""
    cx, cy, cz = center
    sx, sy, sz = size
    # Taban
    add_box(bm, (cx, cy, cz - sz*0.5 + wall*0.5), (sx, sy, wall), bevel=bevel)
    # Ust (acik degilse)
    if not open_top:
        add_box(bm, (cx, cy, cz + sz*0.5 - wall*0.5), (sx, sy, wall), bevel=bevel)
    # Sol & Sag yan duvar
    h_in = sz - (wall if open_top else 2*wall)
    z_in = cz + (wall*0.5 if open_top else 0.0)
    add_box(bm, (cx - sx*0.5 + wall*0.5, cy, z_in), (wall, sy, h_in), bevel=bevel)
    add_box(bm, (cx + sx*0.5 - wall*0.5, cy, z_in), (wall, sy, h_in), bevel=bevel)
    # Arka duvar (+Y)
    add_box(bm, (cx, cy + sy*0.5 - wall*0.5, z_in), (sx - 2*wall, wall, h_in), bevel=bevel)
    # On duvar (-Y, acik degilse)
    if not open_front:
        add_box(bm, (cx, cy - sy*0.5 + wall*0.5, z_in), (sx - 2*wall, wall, h_in), bevel=bevel)

def yap_cekmece(ad, center_on, on_boy, ic_derin, mat_on, mat_kutu, mat_kulp=None, kulp_tip="cubuk", kulp_cift=False):
    """
    Bagimsiz acilir 3B cekmece grubu uretir:
      - Ana obje (ad): on kapak yuzeyi (pivot: on kapak merkezi)
      - Child 'IcKutu': arkasindaki ici oyuk 3B ahsap/krem cekmece haznesi
      - Child 'Kulp':   on yuzdeki kulp/topuz (cekmeceyle birlikte kayar!)
    center_on: (x, y_on, z)  |  on_boy: (w, kalinlik, h)  |  ic_derin: arkaya dogru derinlik
    """
    cx, cy, cz = center_on
    w, t, h = on_boy
    bm_on = bmesh.new()
    add_box(bm_on, (cx, cy, cz), (w, t, h), bevel=min(0.008, t*0.3))
    ana = parca_pivot(ad, bm_on, mat_on, pivot=center_on)

    # Cekmece ic haznesi (oyuk kutu, on kapagin hemen arkasinda)
    bm_ic = bmesh.new()
    kw, kh, kd = max(0.06, w - 0.04), max(0.04, h - 0.03), ic_derin
    add_hollow_box(bm_ic, (cx, cy + t*0.5 + kd*0.5, cz - 0.005), (kw, kd, kh), wall=0.014, open_front=True, open_top=True, bevel=0.002)
    parca_pivot(ad + "_IcKutu", bm_ic, mat_kutu, pivot=center_on, parent=ana)

    if mat_kulp is not None:
        bm_k = bmesh.new()
        xs = (-w*0.24, w*0.24) if kulp_cift else (0.0,)
        for dx in xs:
            if kulp_tip == "topuz":
                add_sph(bm_k, (cx + dx, cy - t*0.5 - 0.015, cz), 0.016, segs=8, rings=6)
            else:
                add_box(bm_k, (cx + dx, cy - t*0.5 - 0.014, cz), (min(0.14, w*0.30), 0.018, 0.020), bevel=0.004)
        parca_pivot(ad + "_Kulp", bm_k, mat_kulp, pivot=center_on, parent=ana)
    return ana

def yap_kapak(ad, center, size, mentese, mat_kapak, mat_kulp=None, kulp_taraf="sag", kulp_tip="cubuk", kulp_z_off=0.0, kulp_yatay=False, bevel=0.008):
    """
    Mentese kenarina pivotlu bagimsiz acilir kapak + child kulp uretir.
    mentese: 'sol' | 'sag' | 'ust_arka' | 'alt_on'
    """
    cx, cy, cz = center
    w, t, h = size
    if mentese == "sol":
        piv = (cx - w*0.5, cy, cz)
    elif mentese == "sag":
        piv = (cx + w*0.5, cy, cz)
    elif mentese == "ust_arka":
        piv = (cx, cy + t*0.5, cz - h*0.5) # sandik kapagi: arka alt kenar (t=derinlik, h=kalinlik)
    elif mentese == "alt_on":
        piv = (cx, cy, cz - h*0.5) # firin kapagi: alt kenar
    else:
        piv = center

    bm = bmesh.new()
    add_box(bm, center, size, bevel=bevel)
    kapak = parca_pivot(ad, bm, mat_kapak, pivot=piv)

    if mat_kulp is not None:
        bm_k = bmesh.new()
        if mentese == "alt_on":
            # Firin kapagi ust yatay tutamak
            kz = cz + h*0.36
            add_cyl(bm_k, (cx, cy - t*0.5 - 0.032, kz), 0.012, 0.012, w*0.64, 10, (0, 90, 0))
            for sx in (-w*0.26, w*0.26):
                add_cyl(bm_k, (cx + sx, cy - t*0.5 - 0.016, kz), 0.010, 0.010, 0.032, 8, (90, 0, 0))
        else:
            kx = cx + (w*0.34 if kulp_taraf == "sag" else -w*0.34 if kulp_taraf == "sol" else 0.0)
            kz = cz + kulp_z_off
            ky = cy - t*0.5 - 0.015
            if kulp_tip == "topuz":
                add_sph(bm_k, (kx, ky, kz), 0.016, segs=8, rings=6)
            elif kulp_tip == "retro_kol":
                add_cyl(bm_k, (kx, cy - t*0.5 - 0.036, kz), 0.013, 0.013, 0.22, 10)
                for dz in (-0.09, 0.09):
                    add_cyl(bm_k, (kx, cy - t*0.5 - 0.018, kz + dz), 0.011, 0.011, 0.038, 8, (90, 0, 0))
            else:
                if kulp_yatay:
                    add_box(bm_k, (kx, ky, kz), (0.095, 0.018, 0.018), bevel=0.004)
                else:
                    add_cyl(bm_k, (kx, ky - 0.004, kz), 0.011, 0.011, min(0.16, h*0.24), 8)
        parca_pivot(ad + "_Kulp", bm_k, mat_kulp, pivot=piv, parent=kapak)
    return kapak

def disa_aktar_hiyerarsi(hedef_dir, ad):
    """Parent-child hiyerarsisini ve yerel pivotlari %100 koruyarak Unity uyumlu FBX disa aktarir."""
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    bpy.ops.object.select_all(action='DESELECT')
    tris = 0
    for o in objs:
        o.select_set(True)
        o.data.calc_loop_triangles()
        tris += len(o.data.loop_triangles)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(hedef_dir, ad + '.fbx'),
        use_selection=True,
        object_types={'MESH'},
        use_mesh_modifiers=True,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_UNITS',
        path_mode='STRIP',
        axis_forward='-Z',
        axis_up='Y',
        bake_space_transform=False,  # parent-child menteşe/çekmece pivotlarını korur!
        mesh_smooth_type='FACE'
    )
    kokler = [o.name for o in objs if o.parent is None]
    print(f"[FBX-ACILIR] {ad}: {len(objs)} mesh ({len(kokler)} kok: {', '.join(kokler)}), {tris} ucgen")
    return tris

def render_kapali_ve_acik(out_png, ac_fn=None):
    """
    4 acili onizleme alir:
      Sol ust:  Kapali on gorunum
      Sag ust:  Kapali yan gorunum
      Sol alt:  ACIK 3/4 sol-on (kapaklar menteseden donmus, cekmeceler one cekilmis!)
      Sag alt:  ACIK 3/4 sag-on
    Boylece hem kapali gorunum hem acilir mekanizma + ici oyuk govde tek gorselde dogrulanir!
    """
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 360; scene.render.resolution_y = 360
    scene.render.image_settings.file_format = 'PNG'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 16
    if not scene.world: scene.world = bpy.data.worlds.new("W")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg: bg.inputs[0].default_value = (0.86, 0.82, 0.76, 1.0); bg.inputs[1].default_value = 0.85

    bpy.context.view_layer.update()
    pts_bb = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
    bmin = Vector((min(v.x for v in pts_bb), min(v.y for v in pts_bb), min(v.z for v in pts_bb)))
    bmax = Vector((max(v.x for v in pts_bb), max(v.y for v in pts_bb), max(v.z for v in pts_bb)))
    center = (bmin + bmax) * 0.5
    dist = max(0.25, (bmax - bmin).length * 0.54) * 3.10

    for lpos, en in [((1.1,-1.3,1.5),420), ((-1.3,-0.8,1.0),190), ((0,1.5,1.2),200)]:
        ld = bpy.data.lights.new("L", 'AREA'); ld.energy = en*(dist/3.0)**2; ld.size = dist*0.85
        lo = bpy.data.objects.new("L", ld); scene.collection.objects.link(lo)
        lo.location = center + Vector(lpos)*dist
        lo.rotation_euler = (center - lo.location).to_track_quat('-Z','Y').to_euler()

    cam_d = bpy.data.cameras.new("Cam"); cam_d.lens = 50
    cam = bpy.data.objects.new("Cam", cam_d); scene.collection.objects.link(cam); scene.camera = cam

    def cek(tag, dv):
        p = center + dv.normalized()*dist
        cam.location = p; cam.rotation_euler = (center - p).to_track_quat('-Z','Y').to_euler()
        tmp = out_png + f".{tag}.png"; scene.render.filepath = tmp
        bpy.ops.render.render(write_still=True); return tmp

    # 1-2: Kapali on ve yan
    t1 = cek("f", Vector((0, -1, 0.16)))
    t2 = cek("r", Vector((1,  0, 0.16)))
    # 3-4: Acik 3/4 acilari (yalniz onizleme icin acar; FBX zaten kapali disa aktarilmistir!)
    if ac_fn is not None:
        ac_fn()
        bpy.context.view_layer.update()
    t3 = cek("t", Vector((-0.68, -0.82, 0.44)))
    t4 = cek("q", Vector(( 0.68, -0.82, 0.40)))

    tiles = [t1, t2, t3, t4]
    imgs = [bpy.data.images.load(t) for t in tiles]
    w, h = imgs[0].size[0], imgs[0].size[1]
    out_img = bpy.data.images.new("Grid", width=w*2, height=h*2, alpha=True)
    buf = [0.0]*(w*2*h*2*4)
    for im, (gx, gy) in zip(imgs, [(0,1),(1,1),(0,0),(1,0)]):
        px = list(im.pixels)
        for row in range(h):
            s0 = row*w*4; d0 = ((gy*h+row)*(w*2)+gx*w)*4; buf[d0:d0+w*4] = px[s0:s0+w*4]
    out_img.pixels.foreach_set(buf); out_img.filepath_raw = out_png; out_img.file_format = 'PNG'; out_img.save()
    for t in tiles:
        try: os.remove(t)
        except: pass
    for im in imgs + [out_img]: bpy.data.images.remove(im)
