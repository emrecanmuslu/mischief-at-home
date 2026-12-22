# -*- coding: utf-8 -*-
# Haftalik (tatil) balik yemligi: 50 x 11 cm, bes renkli kapakli bolme (Seviye 8 / Seviye 20, SahneKurucu.Seviye08_10.cs Sv8YemlikKur).
# Eski YemlikTepsi dolu bir kutuydu (bolmeler yalniz ust cizgi), kapaklar Unity'de Kutu3B levhaydi. Yenisi: gercek oyuk bolmeler
# (ic duvarlari kalinlikli), her bolmeye arka menteseli ayri kapak (Kapak0..4, orijin mentese ekseninde), on tirnak, bolme ici yem
# yigini (Yem0..4, acilinca gorunur). Calistir: blender -b --factory-startup --python Araclar/Blender/mobil3/uret_yemlik.py
import bpy, bmesh, math, os, sys, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import ortak as o_
from ortak import kutu, silindir, kure, torna, nesne, malz

L, D, H = 0.50, 0.11, 0.045      # dis olculer (eski YemlikTepsi ile ayni)
DT, TB = 0.0045, 0.005           # duvar ve taban kalinligi
EKSEN_Y, EKSEN_Z = 0.0556, 0.0482   # kapak mentese ekseni (arka ust kenar)
RENKLER = [(0.33, 0.55, 0.85), (0.85, 0.32, 0.26), (0.56, 0.42, 0.75), (0.40, 0.70, 0.40), (0.95, 0.78, 0.30)]   # Sv8: mavi, kirmizi, mor, yesil, sari
BEYAZ = (0.95, 0.94, 0.90); YEM = (0.93, 0.60, 0.25)
XS = [-0.2 + i * 0.1 for i in range(5)]

def yemlik(acik=()):
    m_t = malz("Tepsi", BEYAZ, 0.45); m_a = malz("Ara", tuple(c * 0.92 for c in BEYAZ), 0.5); m_n = malz("Nokta", (0.85, 0.32, 0.26), 0.5)
    bm = bmesh.new()
    kutu(bm, (0, 0, TB / 2), (L, D, TB), pah=0.002, kose=1)
    for sy in (-1, 1): kutu(bm, (0, sy * (D / 2 - DT / 2), H / 2), (L, DT, H), pah=0.0018, kose=1)
    for sx in (-1, 1): kutu(bm, (sx * (L / 2 - DT / 2), 0, H / 2), (DT, D - 0.002, H), pah=0.0018, kose=1)
    # tepsi menteseleri: kapak aralarinda, ayni eksende (kapaklarla kesismez)
    for i in range(6):
        xa, xb = (-0.25 + 0.004, -0.25 + 0.022) if i == 0 else ((0.25 - 0.022, 0.25 - 0.004) if i == 5 else (-0.25 + i * 0.1 - 0.024, -0.25 + i * 0.1 + 0.024))
        silindir(bm, ((xa + xb) / 2, EKSEN_Y, EKSEN_Z), 0.0026, 0.0026, xb - xa, 10, rot=(0, 90, 0))
        kutu(bm, ((xa + xb) / 2, 0.0553, 0.0458), (xb - xa, 0.0034, 0.0034))
    nesne("Tepsi", bm, m_t, aci=50)
    bm = bmesh.new()
    for i in range(1, 5): kutu(bm, (-0.25 + i * 0.1, 0, TB + (H - TB - 0.002) / 2), (0.004, D - 2 * DT + 0.001, H - TB - 0.002), pah=0.0015, kose=1)
    nesne("Ara", bm, m_a, aci=50)
    bm = bmesh.new()
    for x in XS: kure(bm, (x, -D / 2 - 0.0002, 0.024), 0.0045, sc=(1, 0.45, 1), dilim=8, kat=4)
    nesne("Nokta", bm, m_n)
    # yem yiginlari (duzensiz tepecik + ustte iki tane), kapak acilinca gorunur
    m_y = malz("Yem", YEM, 0.8)
    for i, x in enumerate(XS):
        rnd = random.Random(80 + i); bm = bmesh.new()
        prof = [(0, TB + 0.0002), (0.030, TB + 0.0002), (0.028, TB + 0.005), (0.019, TB + 0.0105), (0.008, TB + 0.0145), (0, TB + 0.0155)]
        torna(bm, prof, 10)
        for v in bm.verts:
            if v.co.z > TB + 0.001:
                k = rnd.uniform(0.78, 1.18); v.co.x *= k; v.co.y *= k; v.co.z = TB + (v.co.z - TB) * rnd.uniform(0.75, 1.2)
        for v in bm.verts: v.co.x = x + v.co.x * 1.2; v.co.y = v.co.y * 1.3
        for k in range(2):
            a = rnd.uniform(0, 6.28); d = rnd.uniform(0.004, 0.014)
            kure(bm, (x + math.cos(a) * d, math.sin(a) * d, TB + 0.0125 + 0.0015 * k), 0.0034, dilim=6, kat=3)
        nesne(f"Yem{i}", bm, m_y)
    # kapaklar: orijin mentese ekseninde; arka kenarda mentese boğumu, onde tirnak
    for i, x in enumerate(XS):
        bm = bmesh.new()
        y0, y1 = -D / 2 - 0.0005, 0.0526
        kutu(bm, (x, (y0 + y1) / 2, H + 0.0029), (0.094, y1 - y0, 0.0052), pah=0.002, kose=1)
        kutu(bm, (x, y0 - 0.004, H + 0.0022), (0.032, 0.009, 0.0034), pah=0.0014, kose=1)   # tirnak
        silindir(bm, (x, EKSEN_Y, EKSEN_Z), 0.0028, 0.0028, 0.046, 10, rot=(0, 90, 0))
        k = nesne(f"Kapak{i}", bm, malz(f"Kapak{i}", RENKLER[i], 0.4), pivot=(x, EKSEN_Y, EKSEN_Z), aci=50)
        if i in acik: k.rotation_euler = (math.radians(-105), 0, 0)

def eski():
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(o_.BURA, "..", "..", "..", "Assets", "_Oyun", "Modeller", "Esya", "YemlikTepsi.fbx"))
    yeni = [o for o in bpy.data.objects if o not in once and o.type == 'MESH']
    for o in yeni:
        k = o.name.split('.')[0]; o.data.materials.clear()
        o.data.materials.append(malz("Eski" + k, {"Tepsi": BEYAZ, "Ara": tuple(c * 0.92 for c in BEYAZ), "Nokta": (0.85, 0.32, 0.26)}.get(k, BEYAZ), 0.5))
    # eski Unity kapaklari (Kutu3B 0,088 x 0,012 x 0,1, y 0,051), kirmizi ve sari acik (-100 derece)
    for i, x in enumerate(XS):
        bm = bmesh.new()
        if i in (1, 4):
            kutu(bm, (x, 0.05 + 0.006, 0.051 + 0.05), (0.088, 0.012, 0.1), pah=0.0018)   # yaklasik: arkada dik
        else:
            kutu(bm, (x, 0, 0.051), (0.088, 0.1, 0.012), pah=0.0018)
        yeni.append(nesne(f"EskiKapak{i}", bm, malz(f"Kapak{i}", RENKLER[i], 0.4)))
    return yeni

if __name__ == "__main__":
    UC = ("34", (0.55, -1.0, 0.75)); ON = ("on", (0.0, -1.0, 0.35))
    o_.temizle(); yemlik(); t = o_.disa_aktar("YemlikTepsi")
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    print("[CAKISMA]", o_.cakisma(objs))
    for o in objs:
        if o.name.startswith("Kapak") and o.name[-1] in "14": o.rotation_euler = (math.radians(-105), 0, 0)   # kirmizi ve sari acik (oyundaki gibi)
        if o.name in ("Yem1", "Yem4"): o.hide_render = True                                                   # verilmis gunler bos
    print("[CAKISMA acik]", o_.cakisma(objs))
    o_.render(os.path.join(o_.ONIZLEME, "YemlikTepsi"), [UC, ON], uzak_carpan=1.0)
    o_.temizle(); objs = eski()
    o_.render(os.path.join(o_.ONIZLEME, "Eski_YemlikTepsi"), [UC, ON], odak=objs, uzak_carpan=1.0)
    o_.temizle(); yemlik((1, 4)); o_.koleksiyona_al("YemlikTepsi", [o for o in bpy.data.objects])
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(o_.BURA, "yemlik.blend"))
    print("[OZET] YemlikTepsi", t)
