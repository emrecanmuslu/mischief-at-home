# Ic kabuk duzeltmesi (2026-12-21, mobil test: "81'de kovanin icinden duvar gorunuyor").
# Acik agizli kaplarin ve ince yuzeylerin tek yuzlu kabugu, arka yuz kirpildigi icin icten bakinca gorunmuyordu.
# Duzeltme kaynak uretici betiklerde (kalinlastir / uclari_kapat, bkz. dunya2/uret_d2_parti1.py); bu betik yalniz
# etkilenen 8 modeli kendi ureticisiyle yeniden uretir, FBX'i ureticinin klasorune ve Assets'teki yerine yazar,
# hepsini ic_kabuk.blend'e toplar. Tarama: Unity'de Yaramaz/Denetim/Acik kap ic yuz taramasi (Loglar/IcYuzDenetimi.txt).
# Kullanim: blender -b --python Araclar/Blender/ic_kabuk/uret_ic_kabuk.py
import bpy, os, sys, shutil, importlib

BURA = os.path.dirname(os.path.abspath(__file__))
BLENDER = os.path.dirname(BURA)
PROJE = os.path.dirname(os.path.dirname(BLENDER))

def modul(klasor, ad):
    yol = os.path.join(BLENDER, klasor)
    if yol not in sys.path: sys.path.insert(0, yol)
    return importlib.import_module(ad)

d2 = modul("dunya2", "uret_d2_parti1")
d3 = modul("dunya3", "uret_d3_parti1")
d3b = modul("dunya3", "uret_d3_parti2")
dekor = modul("meta_ev_dekor", "uret_dekor")
ek = modul("dunya23_ek_dekor", "uret_ek_dekor")
sapma = modul("sapma_modeller", "uret_sapma")

ESYA, METAEV = "Assets/_Oyun/Modeller/Esya", "Assets/_Oyun/Modeller/MetaEv"
def tirmik():
    dict(sapma.MODELLER)["D3_Tirmik"](); sapma.ortala(sapma.mesler())

# (model adi, uretici, disa aktarim, ureticinin FBX klasoru, Assets klasoru)
LISTE = [
    ("D3_SuKovasiDerin", d3.m_su_kovasi_derin, lambda a: d3.disa_aktar(a), d3.OUT_DIR, ESYA),
    ("D3_DarBoru", d3.m_dar_boru, lambda a: d3.disa_aktar(a), d3.OUT_DIR, ESYA),
    ("D3_Dedektor", d3.m_dedektor, lambda a: d3.disa_aktar(a), d3.OUT_DIR, ESYA),
    ("D3_Hamak", d3b.m_hamak, lambda a: d3.disa_aktar(a), d3.OUT_DIR, ESYA),
    ("D2_MaketGemi", d2.m_maket_gemi, lambda a: d2.disa_aktar(a), d2.OUT_DIR, ESYA),
    ("Dekor_Lambader", dekor.m_lambader, lambda a: dekor.disa_aktar(a), dekor.DIR, METAEV),
    ("D3_PlajSemsiyesi", ek.m_plaj_semsiyesi, lambda a: ek.disa_aktar(ek.D3_DIR, a), ek.D3_DIR, ESYA),
    ("D3_Tirmik", tirmik, lambda a: sapma.disa_aktar(a), sapma.OUT_DIR, ESYA),
]

def acik_kenar(objs):
    import bmesh
    n = 0
    for o in objs:
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        n += sum(1 for e in bm.edges if e.is_boundary); bm.free()
    return n

if __name__ == "__main__":
    secim = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    for ad, fn, aktar, klasor, hedef in LISTE:
        if secim and ad not in secim: continue
        d2.temizle(); fn()
        objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
        aktar(ad)
        kaynak = os.path.join(klasor, ad + ".fbx"); varis = os.path.join(PROJE, hedef, ad + ".fbx")
        shutil.copyfile(kaynak, varis)
        tris = 0
        for o in objs: o.data.calc_loop_triangles(); tris += len(o.data.loop_triangles)
        print(f"[IC KABUK] {ad}: {tris} ucgen, acik kenar {acik_kenar(objs)} -> {hedef}")
    # kaynak .blend: duzeltilen 8 model yan yana
    d2.temizle()
    for c in list(bpy.data.collections): bpy.data.collections.remove(c)
    for i, (ad, fn, _, _, _) in enumerate(LISTE):
        once = set(bpy.data.objects)
        if ad == "D3_Tirmik": dict(sapma.MODELLER)[ad]()   # ortala() sahnedeki tum meshlere dokunur: yalniz yenilere uygulanir
        else: fn()
        yeni = [o for o in bpy.data.objects if o not in once]
        if ad == "D3_Tirmik": sapma.ortala(yeni)
        col = bpy.data.collections.new(ad); bpy.context.scene.collection.children.link(col)
        for o in yeni:
            for c in list(o.users_collection): c.objects.unlink(o)
            col.objects.link(o); o.location = ((i % 4) * 2.6, (i // 4) * 2.6, 0)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BURA, "ic_kabuk.blend"))
    print("IC KABUK TAMAM")
