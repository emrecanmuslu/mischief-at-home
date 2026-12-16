# İskeletli karakter sadeleştirme DENEMESİ (2026-12-16, mobil üçgen bütçesi). Asıl FBX'e yazmaz; çıkışı ayrı dosyaya verilir.
# Önce kıyafet altında kalan ten yüzleri silinir. Kaynak .blend açılır (kemikler/ağırlıklar/bağlama pozu aynen), gövdeye Decimate (Collapse) en başta uygulanır;
# baş/boyun, el/parmak ve ayak köşeleri "Koru" ağırlığıyla daha az sadeleşir. Dışa aktarım ayarları karakterin kendi betiğindekiyle aynı.
# Çalıştır: blender -b --factory-startup <kaynak.blend> -P karakter_sade.py -- <tur: cocuk|anne> <oran> <koru_carpani> <cikis.fbx> [kayit.blend|-] [simetri 1|0] [koru_ust 0..1] [ortu_mesafe_m]
# <oran> 1'den büyükse hedef üçgen sayısı olarak okunur
import bpy, sys, re
A = sys.argv[sys.argv.index('--') + 1:]
TUR, ORAN, KORU, CIKIS = A[0], float(A[1]), float(A[2]), A[3]
KAYIT = A[4] if len(A) > 4 and A[4] != '-' else None
SIMETRI = (A[5] != '0') if len(A) > 5 else True
KORU_UST = float(A[6]) if len(A) > 6 else 0.8
govde = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.endswith('_Govde')][0]
me = govde.data; me.calc_loop_triangles(); once = len(me.loop_triangles)

# koruma ağırlığı: baş/boyun/yüz ve el/parmak kemiklerine bağlı ağırlıkların toplamı (0..1)
DESEN = re.compile(r'(Head|Neck|Eye|Jaw|Hand|Thumb|Index|Middle|Ring|Pinky|Finger)', re.I)
AYAK = re.compile(r'(Foot|Toe)', re.I)   # taban yere bassın diye ayak/parmak da korunur (yarım ağırlık)
gidx = {g.index: g.name for g in govde.vertex_groups if DESEN.search(g.name)}
aidx = {g.index: g.name for g in govde.vertex_groups if AYAK.search(g.name) and g.index not in gidx}
print('[sade] koru gruplari', len(gidx), sorted(gidx.values())[:40])
koru = govde.vertex_groups.new(name='_Koru')
for v in me.vertices:
    # üst sınır KORU_UST < 1: tam 1 ağırlıklı köşe Blender'da hiç çökmez (sadeleştirme tabanda takılır), biraz pay bırakılır
    w = KORU_UST * min(1.0, sum(g.weight for g in v.groups if g.group in gidx) + 0.6 * sum(g.weight for g in v.groups if g.group in aidx))
    if w > 0.001: koru.add([v.index], w, 'REPLACE')

# kıyafetin altında kalan ten yüzleri silinir: sadeleşen kıyafet içe kayınca altındaki gövde dışarı taşmasın (ve boşa üçgen gitmesin).
# Ten malzemesi = el ağırlıklı yüzlerde en çok kullanılan malzeme. Bir ten yüzünün merkezi ve tüm köşelerinden yüz normali yönünde
# atılan ışın ÖRTU mesafesi içinde başka malzemeli yüze çarpıyorsa yüz örtülü sayılır.
import bmesh, collections
from mathutils.bvhtree import BVHTree
ORTU = float(A[7]) if len(A) > 7 else 0.035
elg = {g.index for g in govde.vertex_groups if re.search(r'Hand', g.name)}
say = collections.Counter(p.material_index for p in me.polygons if all(sum(x.weight for x in me.vertices[i].groups if x.group in elg) > 0.5 for i in p.vertices))
ten = say.most_common(1)[0][0]
print('[sade] ten malzemesi', me.materials[ten].name)
bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table()
digerleri = [f for f in bm.faces if f.material_index != ten]
agac = BVHTree.FromPolygons([v.co.copy() for v in bm.verts], [[v.index for v in f.verts] for f in digerleri])
sil = []
for f in bm.faces:
    if f.material_index != ten: continue
    n = f.normal
    if all(agac.ray_cast(p + n * 0.0003, n, ORTU)[0] is not None for p in [f.calc_center_median()] + [v.co for v in f.verts]): sil.append(f)
bmesh.ops.delete(bm, geom=sil, context='FACES')
bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
bm.to_mesh(me); bm.free(); me.calc_loop_triangles(); orta = len(me.loop_triangles)
print('[sade] ortulu ten yuzu silindi', len(sil), 'ucgen', once, '->', orta)
if ORAN > 1: ORAN = min(1.0, ORAN / orta)   # 1'den büyük oran = hedef üçgen sayısı
bpy.context.view_layer.objects.active = govde
d = govde.modifiers.new('Sade', 'DECIMATE'); d.decimate_type = 'COLLAPSE'; d.ratio = ORAN
d.use_symmetry = SIMETRI; d.symmetry_axis = 'X'
d.vertex_group = '_Koru'; d.invert_vertex_group = True; d.vertex_group_factor = KORU   # Koru=1 -> çökme maliyeti artar
bpy.ops.object.modifier_move_to_index(modifier='Sade', index=0)
bpy.ops.object.modifier_apply(modifier='Sade')
govde.vertex_groups.remove(govde.vertex_groups['_Koru'])
me = govde.data; me.calc_loop_triangles(); print('[sade] ucgen', once, '->', len(me.loop_triangles))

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
