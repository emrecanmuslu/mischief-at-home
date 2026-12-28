# Dunya 3 — Kagit ucak (2026-12-28, Seviye 103 "pencereden kagit ucak firlatacak": ucak sahnede yoktu).
# Klasik ok ucak: iki kanat (hafif yukari kivrik, dihedral), ortada asagi katlanmis omurga; ince kagit kalinligi.
# Burun -Y (Unity -Z), taban (omurga alti) z=0. ~26 cm boy, 18 cm kanat acikligi (cocugun elinde buyuk ve okunur).
# Calistir: "C:/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup --python Araclar/Blender/dunya3/uret_d3_kagit_ucak.py
import sys, os
DIR = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(DIR, "..", "dunya2"))
import uret_d2_parti1 as h
from uret_d2_parti1 import *
h.OUT_DIR = DIR
PREV = os.path.join(DIR, "onizleme"); os.makedirs(PREV, exist_ok=True)

KAGIT = ("Kagit", (0.95, 0.93, 0.87), 0.85)
CIZGI = ("Cizgi", (0.36, 0.52, 0.72), 0.8)

def ucak():
    L0, L1 = -0.13, 0.13          # burun, kuyruk (y)
    zk = 0.036                     # kanat kokunun yuksekligi (omurga ust kenari)
    def kanat(sx):
        def ekle(bm):
            n = bm.verts.new((0, L0, zk + 0.004))
            k = bm.verts.new((0, L1, zk))
            u = bm.verts.new((sx * 0.090, L1, zk + 0.016))
            bm.faces.new((n, k, u) if sx < 0 else (n, u, k))
        return ekle
    bm = bmesh.new()
    for sx in (-1, 1): kalinlastir(bm, kanat(sx), 0.0015, yon=(0, 0, 1))
    parca("Kanat", bm, M(KAGIT), yumusak=False)
    # omurga: burundan kuyruga asagi katlanmis ince ucgen (iki yuz, V kesit)
    bm = bmesh.new()
    def omurga(bm):
        for sx in (-1, 1):
            n = bm.verts.new((0, L0, zk + 0.004)); k = bm.verts.new((sx * 0.004, L1, zk)); a = bm.verts.new((0, L1 - 0.01, 0.0))
            bm.faces.new((n, k, a) if sx > 0 else (n, a, k))
    omurga(bm)
    parca("Omurga", bm, M(KAGIT), yumusak=False)
    # kanat ust yuzunde iki ince kalem cizgisi (katlama izi, cocuk cizimi)
    bm = bmesh.new()
    for sx in (-1, 1):
        add_box(bm, (sx * 0.040, 0.075, zk + 0.0075), (0.004, 0.09, 0.0012), rot=(0, 0, -sx * 22))
    parca("Cizgi", bm, M(CIZGI), yumusak=False)

def M(t): return mat(*t)

if __name__ == "__main__":
    temizle(); ucak(); disa_aktar("D3_KagitUcak"); render_4aci(os.path.join(PREV, "d3_kagit_ucak.png"))
    print("KAGIT UCAK TAMAM")
