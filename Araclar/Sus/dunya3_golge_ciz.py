"""Dunya 3 — Golge Tiyatrosu Siluetleri (5 seffaf yumusak kenarli PNG, 512x512).
IsikYansima.cs (Mod=Golge · S97, S106, S115, S120F) icin duvar Quad'inda acilacak golgeler:
- Golge_Tavsan.png  (sevimli dogru golge)
- Golge_Balina.png  (sevimli dogru golge)
- Golge_Dinozor.png (sevimli dogru golge)
- Golge_Kaktus.png  (yanlis/komik korkutucu golge)
- Golge_Tirmik.png  (yanlis/komik korkutucu golge)
"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "dunya3_golgeler")
os.makedirs(OUT, exist_ok=True)
N, SS = 512, 2

def kaydet_golge(ad, ciz, sicak_renk=(28, 22, 36)):
    m = Image.new("L", (N * SS, N * SS), 0)
    d = ImageDraw.Draw(m)
    ciz(d, SS)
    # Yumusak duvar golgesi kenari (Gaussian blur)
    m = m.filter(ImageFilter.GaussianBlur(radius=9 * SS))
    m = m.resize((N, N), Image.LANCZOS)
    a = (np.asarray(m, np.float32) / 255.0) * 0.82  # yari saydam sicak golge
    rgb = np.zeros((N, N, 3), np.float32)
    rgb[..., 0] = sicak_renk[0] / 255.0
    rgb[..., 1] = sicak_renk[1] / 255.0
    rgb[..., 2] = sicak_renk[2] / 255.0
    arr = np.dstack([rgb, a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(OUT, ad + ".png"))

def g_tavsan(d, s):
    # Yan profilden sevimli oturan dev tavsan golgesi
    d.ellipse([(140*s, 220*s), (360*s, 450*s)], fill=255) # govde
    d.ellipse([(110*s, 140*s), (255*s, 275*s)], fill=255) # kafa
    d.ellipse([(165*s, 24*s), (225*s, 195*s)], fill=255)  # arka kulak
    d.polygon([(205*s, 165*s), (285*s, 42*s), (318*s, 68*s), (235*s, 185*s)], fill=255) # egik kulak
    d.ellipse([(345*s, 365*s), (410*s, 430*s)], fill=255) # ponpon kuyruk
    d.ellipse([(102*s, 405*s), (230*s, 462*s)], fill=255) # on ayak
    # Sevimli parlayan goz deligi
    d.ellipse([(148*s, 185*s), (168*s, 205*s)], fill=0)

def g_balina(d, s):
    # Dev sevimli balina + su fiskiyesi
    d.ellipse([(58*s, 175*s), (368*s, 395*s)], fill=255)
    d.polygon([(332*s, 280*s), (464*s, 195*s), (435*s, 295*s), (468*s, 378*s)], fill=255) # kuyruk
    d.ellipse([(150*s, 345*s), (240*s, 425*s)], fill=255) # alt yuzgec
    # Su fiskiyesi
    d.arc([(140*s, 62*s), (220*s, 195*s)], 240, 360, fill=255, width=18*s)
    d.arc([(212*s, 62*s), (292*s, 195*s)], 180, 300, fill=255, width=18*s)
    d.ellipse([(115*s, 250*s), (138*s, 273*s)], fill=0)

def g_dinozor(d, s):
    # Sevimli uzun boyunlu dost dinozor
    d.ellipse([(148*s, 245*s), (375*s, 415*s)], fill=255) # govde
    d.polygon([(195*s, 275*s), (155*s, 105*s), (205*s, 100*s), (252*s, 268*s)], fill=255) # uzun boyun
    d.ellipse([(105*s, 72*s), (218*s, 146*s)], fill=255) # bas
    d.polygon([(345*s, 315*s), (470*s, 360*s), (355*s, 385*s)], fill=255) # kuyruk
    for x in (175, 222, 295, 336):
        d.rounded_rectangle([(x*s, 365*s), ((x+34)*s, 462*s)], radius=14*s, fill=255)
    d.ellipse([(148*s, 96*s), (166*s, 114*s)], fill=0)

def g_kaktus(d, s):
    # Komik korkutucu dev kollarini kaldirmis dikenli kaktus canavari
    d.rounded_rectangle([(202*s, 72*s), (310*s, 464*s)], radius=52*s, fill=255)
    d.rounded_rectangle([(78*s, 165*s), (154*s, 315*s)], radius=36*s, fill=255)
    d.rounded_rectangle([(78*s, 255*s), (220*s, 322*s)], radius=28*s, fill=255)
    d.rounded_rectangle([(358*s, 130*s), (434*s, 285*s)], radius=36*s, fill=255)
    d.rounded_rectangle([(292*s, 225*s), (434*s, 292*s)], radius=28*s, fill=255)
    # Diken cikintilari
    for sx, sy, dx, dy in [(202,120,-26,-8),(202,190,-26,0),(310,110,26,-8),(310,180,26,0),(78,210,-24,-6),(434,175,24,-6),(256,72,0,-28)]:
        d.polygon([(sx*s, (sy-10)*s), (sx*s, (sy+10)*s), ((sx+dx)*s, (sy+dy)*s)], fill=255)
    # Sasirtici gozler
    d.ellipse([(224*s, 142*s), (248*s, 166*s)], fill=0)
    d.ellipse([(264*s, 142*s), (288*s, 166*s)], fill=0)

def g_tirmik(d, s):
    # Komik canavar pencesi gibi gorunen bahce tirmigi golgesi
    d.rounded_rectangle([(236*s, 225*s), (276*s, 472*s)], radius=16*s, fill=255) # sap
    d.rounded_rectangle([(82*s, 190*s), (430*s, 240*s)], radius=20*s, fill=255)  # baslik
    for x in (96, 152, 208, 264, 320, 376):
        d.polygon([(x*s, 205*s), ((x+34)*s, 205*s), ((x+17)*s, 58*s)], fill=255) # 6 sivri dis

for ad, fn in [("Golge_Tavsan", g_tavsan), ("Golge_Balina", g_balina), ("Golge_Dinozor", g_dinozor), ("Golge_Kaktus", g_kaktus), ("Golge_Tirmik", g_tirmik)]:
    kaydet_golge(ad, fn)
print("DUNYA 3 GOLGE SILUETLERI (5 PNG) TAMAM!")
