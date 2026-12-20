# Eski kaza izlerini bind (T) pozu koordinatlarina tasir (2026-12-20, kullanici karari 11).
# Kullanim: blender -b Araclar/Blender/cocuk/Cocuk_kaynak.blend -P Araclar/Blender/kaza_izi/uret_bind.py [-- ad1 ad2 ...]
#
# Neden: eski izler kemik basina gore pivotlu disa aktarilmisti; Unity'de ModelTak yalniz cocugun yonunu kullandigindan
# egilmis/kosan pozda yuz ve el modelleri kayiyordu. Asama 3'teki gibi (uret_asama3.py) her model cocugun dinlenme (T) pozundaki
# Blender dunya koordinatlarina alinir, tek mesh olarak (coklu malzeme) pivot (0,0,0) ile disa aktarilir. Unity: CocukIzi.BindTak
# (kok = kemik.localToWorld * bindpose * Euler(90,0,0)) — model kemigin o anki pozuna tam oturur.
# - uret.py / uret_d23.py ile uretilenler betikten yeniden kurulur (Blender'da onaylanan yerlerinde).
# - Betigi olmayan TK_Sargi, TK_Rulo, Kopuk_BasTaci, Kopuk_Omuz: mevcut FBX ice aktarilir, eski kurala gore (kok kaymasi + kemik basi) yerlestirilir.
# - El modelleri cocuk_hazirla()'nin kol pozunda (kollar asagi) kuruldu: el kemiginin poz-dinlenme farki (D) geri alinir.
# Cikti: Araclar/Blender/kaza_izi/<ad>.fbx ve Assets/_Oyun/Resources/Karakter/KazaIzi/<ad>.fbx (meta dosyalari korunur).
import bpy, os, sys, shutil
from mathutils import Vector, Matrix

SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
if SCRIPT_DIR not in sys.path: sys.path.insert(0, SCRIPT_DIR)
_args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
sys.argv = [sys.argv[0]]  # uret.py kendi komutunu calistirmasin
import uret
from uret import kemik_pos
import kedi_tuyu

KOK = os.path.abspath(os.path.join(SCRIPT_DIR, "..", "..", ".."))
UNITY_DIR = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Karakter", "KazaIzi")
ARM = bpy.data.objects['Object_132']

# uret_d23.py yuklenirken hepsini disa aktariyor: yalniz fonksiyon tanimlari calistirilir
_d23 = {"__file__": os.path.join(SCRIPT_DIR, "uret_d23.py"), "__name__": "uret_d23_tanim"}
_src = open(os.path.join(SCRIPT_DIR, "uret_d23.py"), encoding="utf-8").read()
exec(compile(_src.split("\nTUM = [")[0], "uret_d23.py", "exec"), _d23)

def D(kemik):
    """Kemigin poz - dinlenme farki (dunya uzayinda). Bas/govde kemikleri pozlanmadigindan birim; el icin kol pozu."""
    pb = ARM.pose.bones[kemik]
    return ARM.matrix_world @ pb.matrix @ pb.bone.matrix_local.inverted() @ ARM.matrix_world.inverted()

def ice_al(ad, kemik):
    """Betigi olmayan eski FBX: kok kaymasi (eski pivot = kemik basi) geri eklenir."""
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(SCRIPT_DIR, "eski_pivot", ad + ".fbx"), bake_space_transform=True)  # eski (kemik pivotlu) kopya: betik tekrar calisinca da ayni sonuc
    yeni = [o for o in bpy.data.objects if o not in once]
    piv = kemik_pos(kemik)
    kokler = [o for o in yeni if o.parent is None]
    for o in kokler: o.location = o.location + piv
    bpy.context.view_layer.update()
    return [o for o in yeni if o.type == 'MESH']

def d23(fn_ad):
    objs, piv, fbx, png = _d23[fn_ad]()
    return objs

# (fbx adi, kemik (Blender), kurucu)
ISLER = [
    ("Kaza_Abajur_Sapka", "Head", lambda: uret.kur_abajur()),
    ("Kaza_Hediye_Fiyonk", "Head", lambda: uret.kur_hediye()),
    ("Kaza_Kitap_Sapka", "Head", lambda: [uret.kur_kitap_yildiz()[0]]),
    ("Kaza_Yildiz_Halka", "Head", lambda: [uret.kur_kitap_yildiz()[1]]),
    ("Kaza_Kirmizi_Corap", "Head", lambda: uret.kur_corap()),
    ("Kaza_Tuy_Kumesi", "Head", lambda: [uret.kur_tuyler()[0]]),
    # kedi tuyu (Ertelenen is 3, 2026-12-21): buyuk tutamlar; gogus+omuz, sac, iki ust kol ayri kemiklere (kedi_tuyu.py)
    ("Kaza_Kedi_Tuyu", "Spine3", lambda: kedi_tuyu.kur("govde")),
    ("Kaza_Kedi_Tuyu_Sac", "Head", lambda: kedi_tuyu.kur("sac")),
    ("Kaza_Kedi_Tuyu_KolL", "LeftArm", lambda: kedi_tuyu.kur("kolL")),
    ("Kaza_Kedi_Tuyu_KolR", "RightArm", lambda: kedi_tuyu.kur("kolR")),
    ("Kaza_Ter_Damlasi", "Head", lambda: uret.kur_ter()),
    ("Kaza_Krema_Yuz", "Head", lambda: [uret.kur_krema_kurabiye()[0]]),
    ("Kaza_Kurabiye_El", "RightHand", lambda: [uret.kur_krema_kurabiye()[1]]),
    ("Kaza_Ruj_El", "RightHand", lambda: uret.kur_el_proplari("ruj")),
    ("Kaza_Yem_Kutu_El", "RightHand", lambda: uret.kur_el_proplari("yem")),
    ("Kaza_Kirik_Parca_El", "RightHand", lambda: uret.kur_el_proplari("parca")),
    ("Kaza_TK_Sargi", "Spine2", lambda: ice_al("Kaza_TK_Sargi", "Spine2")),
    ("Kaza_TK_Rulo", "RightHand", lambda: ice_al("Kaza_TK_Rulo", "RightHand")),
    ("Kaza_Kopuk_BasTaci", "Head", lambda: ice_al("Kaza_Kopuk_BasTaci", "Head")),
    ("Kaza_Kopuk_Omuz", "Spine3", lambda: ice_al("Kaza_Kopuk_Omuz", "Spine3")),
    ("Kaza_D2_BoyaKovasi_Bas", "Head", lambda: d23("k_boya_kovasi")),
    ("Kaza_D2_PatlakSimit_Bel", "Spine2", lambda: d23("k_patlak_simit")),
    ("Kaza_D2_KabloDolasmis", "Spine2", lambda: d23("k_kablo_dolasmis")),
    ("Kaza_D2_BantSarmis_El", "RightHand", lambda: d23("k_bant_el")),
    ("Kaza_D3_Dondurma_Bas", "Head", lambda: d23("k_dondurma_bas")),
    ("Kaza_D3_YosunYengec_Bas", "Head", lambda: d23("k_yosun_yengec")),
    ("Kaza_D3_KumKovasi_Bas", "Head", lambda: d23("k_kum_kovasi")),
    ("Kaza_D3_FincanYigin_El", "RightHand", lambda: d23("k_fincan_el")),
]

def temizle(korunan):
    for o in list(bpy.data.objects):
        if o in korunan: continue
        bpy.data.objects.remove(o, do_unlink=True)

def disa_aktar(objs, ad, kemik):
    """Kopyalar: degistiriciler uygulanir, birlestirilir, donusum veriye islenir (dunya), D geri alinir, pivot 0."""
    kopyalar = []
    bpy.context.view_layer.update()  # kurucular konumu yeni yazdi: matrix_world guncellenmeden okunursa konum kaybolur (eski Abajur/Fiyonk/Kitap hatasi)
    for o in objs:
        c = o.copy(); c.data = o.data.copy(); bpy.context.scene.collection.objects.link(c)
        mw = o.matrix_world.copy(); c.parent = None; c.matrix_world = mw
        kopyalar.append(c)
    bpy.context.view_layer.update()
    bpy.ops.object.select_all(action='DESELECT')
    for c in kopyalar:
        c.select_set(True); bpy.context.view_layer.objects.active = c
        for m in list(c.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)
        c.select_set(False)
    for c in kopyalar: c.select_set(True)
    bpy.context.view_layer.objects.active = kopyalar[0]
    if len(kopyalar) > 1: bpy.ops.object.join()
    t = bpy.context.view_layer.objects.active
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    t.data.transform(D(kemik).inverted()); t.data.update()
    t.name = ad
    yol = os.path.join(SCRIPT_DIR, ad + ".fbx")
    bpy.ops.object.select_all(action='DESELECT'); t.select_set(True); bpy.context.view_layer.objects.active = t
    bpy.ops.export_scene.fbx(filepath=yol, use_selection=True, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_ALL', use_mesh_modifiers=True, bake_space_transform=True)
    shutil.copyfile(yol, os.path.join(UNITY_DIR, ad + ".fbx"))
    tri = sum(len(p.vertices) - 2 for p in t.data.polygons)
    print(f"[BIND] {ad}: kemik {kemik}, {len(t.data.vertices)} kose, {tri} ucgen, sinir z {min(v.co.z for v in t.data.vertices):.3f}..{max(v.co.z for v in t.data.vertices):.3f}")
    bpy.data.objects.remove(t, do_unlink=True)

korunan = set(bpy.data.objects)
for ad, kemik, kur in ISLER:
    if _args and ad not in _args: continue
    objs = kur()
    disa_aktar(objs, ad, kemik)
    temizle(korunan)
print("BIND TAMAM")
