# İskeletli karakter sadeleştirme DENEMESİ (2026-12-16, mobil üçgen bütçesi; 2. sürüm: görünüm öncelikli, yarı yarıya).
# Asıl FBX'e yazmaz; çıkış ayrı dosyaya verilir. Kaynak .blend açılır (kemik/ağırlık/bağlama pozu/köşe grupları/adlar aynen).
# 1) Üstü başka malzemeyle tamamen örtülü İÇ KAT yüzleri silinir (kıyafet altı ten; annede ceket altı bluz): sadeleşen dış kat
#    içe kayınca alttaki dışarı taşmasın. 2) Decimate (Collapse) parça parça: her geçişte yalnız bir parça (malzeme ya da ten bölgesi)
#    kendi oranıyla azalır, geri kalan donuk. Yüz/dudak teni, kaş, yaka, açık kıyafet/saç kenarları hiç azalmaz; oran geniş yüzeylerde
#    (ayakkabı, pantolon, gövde teni). Dışa aktarım ayarları karakterin kendi betiğindekiyle aynı.
# Çalıştır: blender -b --factory-startup <kaynak.blend> -P karakter_sade.py -- <cocuk|anne> <hedef_ucgen (yalnız rapor)> <cikis.fbx> [kayit.blend]
import bpy, sys, re, bmesh, collections
from mathutils.bvhtree import BVHTree
A = sys.argv[sys.argv.index('--') + 1:]
TUR, HEDEF, CIKIS = A[0], int(A[1]), A[2]
KAYIT = A[3] if len(A) > 3 else None
ORTU = 0.035        # iç kat örtülü sayılması için dış kata en çok uzaklık (m)

# Parça başına KALAN oran (1.0 = dokunulmaz). Parça = malzeme; ten ayrıca bölgeye ayrılır (ten_bas/ten_el/ten_govde).
# 'kenar': o parçanın açık kenar köşeleri dondurulur (yaka ağzı, ceket önü, saç tutam uçları). 'ic': örtülüyse silinecek iç katlar.
AYAR = {
    'cocuk': {'oran': {'lambert10': 0.18, 'lambert11': 0.18, 'lambert9': 0.4, 'lambert8': 0.55, 'ten_govde': 0.5, 'ten_el': 0.8,
                       'lambert2': 0.8, 'lambert4': 0.5, 'lambert6': 0.7},
              'kenar': {'lambert8', 'lambert2'}, 'yaka_malz': 'lambert8', 'ic': []},
    # annede saç ve gözlük camı dokunulmaz (ilk denemede saç arkadan topaklandı, cam köşelendi); pay gövde/pantolon/çizmeden
    'anne': {'oran': {'ten_govde': 0.25, 'ten_el': 0.65, 'Anne_Pantolon': 0.28, 'Anne_Cizme': 0.22, 'Anne_CizmeTaban': 0.18, 'Anne_Kemer': 0.4,
                      'Anne_Bluz': 0.8, 'Anne_Ceket': 0.7, 'Anne_Goz': 0.4, 'Anne_GozlukCerceve': 0.65},
             'kenar': {'Anne_Ceket', 'Anne_Bluz', 'Anne_Sac'}, 'yaka_malz': None, 'ic': ['Anne_Bluz']},
}[TUR]

govde = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('_Govde')][0]
me = govde.data; me.calc_loop_triangles(); once = len(me.loop_triangles)
gad = {g.index: g.name for g in govde.vertex_groups}
def kume(desen): return {i for i, n in gad.items() if re.search(desen, n, re.I)}
BAS, EL, AYAK, BOYUN = kume(r'Head|Eye|Jaw'), kume(r'Hand|Thumb|Index|Middle|Ring|Pinky'), kume(r'Foot|Toe'), kume(r'Neck')
def pay(v, k): return sum(x.weight for x in v.groups if x.group in k)
mi = {m.name: i for i, m in enumerate(me.materials) if m}

# ten malzemesi: el ağırlıklı yüzlerde en çok kullanılan
say = collections.Counter(p.material_index for p in me.polygons if all(pay(me.vertices[i], EL) > 0.5 for i in p.vertices))
TEN = say.most_common(1)[0][0]; TEN_AD = me.materials[TEN].name
print('[sade] ten malzemesi', TEN_AD)

# 1) örtülü iç kat yüzlerini sil
ic = {TEN} | {mi[a] for a in AYAR['ic'] if a in mi}
bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table()
sil = []
for k in ic:
    dis = [f for f in bm.faces if f.material_index != k and f.material_index != TEN]
    agac = BVHTree.FromPolygons([v.co.copy() for v in bm.verts], [[v.index for v in f.verts] for f in dis])
    for f in bm.faces:
        if f.material_index != k: continue
        n = f.normal
        if all(agac.ray_cast(p + n * 0.0003, n, ORTU)[0] is not None for p in [f.calc_center_median()] + [v.co for v in f.verts]): sil.append(f)
sayac = collections.Counter(me.materials[f.material_index].name for f in sil)
bmesh.ops.delete(bm, geom=sil, context='FACES')
bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
bm.to_mesh(me); bm.free(); me.calc_loop_triangles(); orta = len(me.loop_triangles)
print('[sade] ortulu ic kat silindi', dict(sayac), 'ucgen', once, '->', orta)

# 2) parça parça sadeleştir: her geçişte yalnız o parçanın köşeleri serbest, geri kalan her şey donuk (ağırlık 1 = hiç çökmez)
def parca_ad(me, p, v_bolge):
    ad = me.materials[p.material_index].name
    if p.material_index != TEN: return ad
    b = collections.Counter(v_bolge[i] for i in p.vertices).most_common(1)[0][0]
    return 'ten_' + b
def gecis(hedef_ad, kalan):
    global me
    me = govde.data; me.calc_loop_triangles()
    vb = {}
    for v in me.vertices:
        vb[v.index] = 'bas' if pay(v, BAS) + pay(v, BOYUN) > 0.3 else ('el' if pay(v, EL) > 0.5 else 'govde')
    serbest = set(); donuk = set(); n_parca = 0
    poly_ad = {p.index: parca_ad(me, p, vb) for p in me.polygons}
    for t in me.loop_triangles:
        if poly_ad[t.polygon_index] == hedef_ad: n_parca += 1
    for p in me.polygons:
        (serbest if poly_ad[p.index] == hedef_ad else donuk).update(p.vertices)
    yaka = mi.get(AYAR['yaka_malz']) if AYAR['yaka_malz'] else None
    bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
    sinir = {v.index for v in bm.verts if any(e.is_boundary for e in v.link_edges)}; bm.free()
    for p in me.polygons:
        if poly_ad[p.index] != hedef_ad: continue
        for i in p.vertices:
            v = me.vertices[i]
            if hedef_ad in AYAR['kenar'] and i in sinir: donuk.add(i)
            if p.material_index == yaka and (pay(v, BOYUN) + pay(v, BAS) > 0.05 or (v.co.z > 0.72 and abs(v.co.x) < 0.1)): donuk.add(i)
    if not n_parca: return
    g = govde.vertex_groups.new(name='_Koru'); g.add(list(donuk), 1.0, 'REPLACE')
    toplam = len(me.loop_triangles); hedef = toplam - n_parca * (1 - kalan)
    bpy.context.view_layer.objects.active = govde
    d = govde.modifiers.new('Sade', 'DECIMATE'); d.decimate_type = 'COLLAPSE'; d.ratio = hedef / toplam
    d.use_symmetry = True; d.symmetry_axis = 'X'
    d.vertex_group = '_Koru'; d.invert_vertex_group = True; d.vertex_group_factor = 1.0
    bpy.ops.object.modifier_move_to_index(modifier='Sade', index=0)
    bpy.ops.object.modifier_apply(modifier='Sade')
    govde.vertex_groups.remove(govde.vertex_groups['_Koru'])
    me = govde.data; me.calc_loop_triangles()
    print('[sade] gecis %-20s %5d ucgen, kalan %.2f -> toplam %d' % (hedef_ad, n_parca, kalan, len(me.loop_triangles)))

for ad, kalan in AYAR['oran'].items(): gecis(ad, kalan)
me = govde.data; me.calc_loop_triangles()
son = collections.Counter(me.materials[t.material_index].name for t in me.loop_triangles)
print('[sade] ucgen', once, '->', len(me.loop_triangles), '(hedef %d)' % HEDEF, dict(son))

# yüzleri malzeme slotuna göre sırala: Unity alt mesh sırasını malzemenin yüzlerde İLK GÖRÜNDÜĞÜ sıraya göre kurar;
# decimate yüz sırasını karıştırınca prefabdaki malzemeler yanlış alt mesh'e gider (Anne'de ceket gözlük camını aldı, 2026-12-16)
def malzeme_sirala(ob):
    bpy.ops.object.select_all(action='DESELECT'); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.mesh.sort_elements(type='MATERIAL', elements={'FACE'}); bpy.ops.object.mode_set(mode='OBJECT')
    sira = []
    for p in ob.data.polygons:
        if p.material_index not in sira: sira.append(p.material_index)
    assert sira == sorted(sira), sira
malzeme_sirala(govde)

bpy.ops.object.select_all(action='DESELECT')
for o in bpy.data.objects:
    if o.type in ('ARMATURE', 'MESH'): o.select_set(True)
if TUR == 'cocuk':   # Araclar/Blender/cocuk/cocuk_islem.py ile aynı
    bpy.ops.export_scene.fbx(filepath=CIKIS, use_selection=True, object_types={'ARMATURE', 'MESH'}, apply_scale_options='FBX_SCALE_UNITS', add_leaf_bones=False,
                             bake_anim=False, path_mode='STRIP', axis_forward='-Z', axis_up='Y', primary_bone_axis='Y', secondary_bone_axis='X')
else:                # Araclar/Blender/anne/anne_iskelet.py ile aynı
    bpy.ops.export_scene.fbx(filepath=CIKIS, object_types={'ARMATURE', 'MESH'}, add_leaf_bones=False, bake_anim=False,
                             apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', path_mode='STRIP', mesh_smooth_type='FACE')
if KAYIT: bpy.ops.wm.save_as_mainfile(filepath=KAYIT, copy=True)
print('[sade] bitti', CIKIS)
