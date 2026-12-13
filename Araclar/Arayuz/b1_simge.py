"""Dünya 1 · Bölüm 1 (Sv02, Sv04, Sv07) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b1_simge.py <Arayuz/Doku klasoru>
- Simgeler/davul.png     : zikzak ipli oyuncak davul, üstünde çapraz iki baget (Sv04 "Uykucu Kedi")
- Simgeler/cizgifilm.png : antenli tüplü televizyon, ekranda gülen yıldız (Sv02, Sv07 çizgi film)
- Simgeler/trambolin.png : kanepe ve üstünde yay gibi zıplama izleri (Sv07 "Canı Sıkıldı")
seviye08_10_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw

kok = sys.argv[1]
os.makedirs(os.path.join(kok, "Simgeler"), exist_ok=True)
N, SS = 256, 4

def maske(ciz):
    im = Image.new("L", (N * SS, N * SS), 0); d = ImageDraw.Draw(im); ciz(d, SS)
    return im.resize((N, N), Image.LANCZOS)

def simge(ad, ciz):
    a = np.asarray(maske(ciz)) / 255.0
    arr = np.dstack([np.ones((N, N, 3)), a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", ad + ".png"))

def davul(d, s):
    # gövde (yan görünüş, alt ve üst elips kenarlı), üst deri elipsi kesik çizgiyle ayrılır; gövdede zikzak ip (kesik)
    d.rectangle([(52 * s, 120 * s), (204 * s, 200 * s)], fill=255)
    d.ellipse([(52 * s, 180 * s), (204 * s, 220 * s)], fill=255)
    d.ellipse([(52 * s, 100 * s), (204 * s, 140 * s)], fill=255)
    d.ellipse([(62 * s, 106 * s), (194 * s, 134 * s)], outline=0, width=5 * s)
    pts = [(62, 150), (88, 196), (114, 150), (140, 196), (166, 150), (192, 196)]
    d.line([(x * s, y * s) for x, y in pts], fill=0, width=6 * s, joint="curve")
    d.line([(56 * s, 148 * s), (200 * s, 148 * s)], fill=0, width=4 * s)
    # çapraz bagetler (uçları yuvarlak)
    for (a, b) in [((70, 30), (150, 104)), ((186, 30), (106, 104))]:
        d.line([(a[0] * s, a[1] * s), (b[0] * s, b[1] * s)], fill=255, width=12 * s)
        d.ellipse([((a[0] - 12) * s, (a[1] - 12) * s), ((a[0] + 12) * s, (a[1] + 12) * s)], fill=255)
simge("davul", davul)

def cizgifilm(d, s):
    # tüplü televizyon: yuvarlak köşeli kasa, kesik ekran, ekranda gülen yıldız, V anten, iki kısa ayak
    d.rounded_rectangle([(34 * s, 78 * s), (222 * s, 214 * s)], radius=26 * s, fill=255)
    d.rounded_rectangle([(52 * s, 94 * s), (178 * s, 198 * s)], radius=18 * s, fill=0)
    d.line([(128 * s, 78 * s), (84 * s, 24 * s)], fill=255, width=9 * s)
    d.line([(128 * s, 78 * s), (176 * s, 28 * s)], fill=255, width=9 * s)
    d.ellipse([(76 * s, 16 * s), (94 * s, 34 * s)], fill=255)
    d.ellipse([(168 * s, 20 * s), (186 * s, 38 * s)], fill=255)
    d.ellipse([(190 * s, 112 * s), (210 * s, 132 * s)], fill=0)
    d.ellipse([(190 * s, 148 * s), (210 * s, 168 * s)], fill=0)
    d.rectangle([(62 * s, 214 * s), (80 * s, 234 * s)], fill=255)
    d.rectangle([(176 * s, 214 * s), (194 * s, 234 * s)], fill=255)
    # ekrandaki yıldız
    x, y, r = 115, 146, 38
    pts = []
    for i in range(10):
        a = np.pi / 2 + i * np.pi / 5
        rr = r if i % 2 == 0 else r * 0.45
        pts.append(((x + rr * np.cos(a)) * s, (y - rr * np.sin(a)) * s))
    d.polygon(pts, fill=255)
simge("cizgifilm", cizgifilm)

def trambolin(d, s):
    # kanepe (arkalık, oturak, iki kol) ve üstünde yay biçimli zıplama izi + havada küçük yıldız
    d.rounded_rectangle([(40 * s, 150 * s), (216 * s, 214 * s)], radius=18 * s, fill=255)
    d.rounded_rectangle([(56 * s, 120 * s), (200 * s, 168 * s)], radius=16 * s, fill=255)
    d.rounded_rectangle([(28 * s, 140 * s), (66 * s, 214 * s)], radius=16 * s, fill=255)
    d.rounded_rectangle([(190 * s, 140 * s), (228 * s, 214 * s)], radius=16 * s, fill=255)
    d.line([(70 * s, 172 * s), (186 * s, 172 * s)], fill=0, width=5 * s)
    d.rectangle([(48 * s, 214 * s), (62 * s, 230 * s)], fill=255)
    d.rectangle([(194 * s, 214 * s), (208 * s, 230 * s)], fill=255)
    # yay (zikzak) ve zıplama kavisi
    pts = [(128, 112), (108, 100), (148, 88), (108, 76), (148, 64), (128, 52)]
    d.line([(x * s, y * s) for x, y in pts], fill=255, width=9 * s, joint="curve")
    d.arc([(52 * s, 30 * s), (120 * s, 120 * s)], 200, 290, fill=255, width=8 * s)
    d.arc([(136 * s, 30 * s), (204 * s, 120 * s)], 250, 340, fill=255, width=8 * s)
    x, y, r = 128, 30, 18
    pts = []
    for i in range(10):
        a = np.pi / 2 + i * np.pi / 5
        rr = r if i % 2 == 0 else r * 0.45
        pts.append(((x + rr * np.cos(a)) * s, (y - rr * np.sin(a)) * s))
    d.polygon(pts, fill=255)
simge("trambolin", trambolin)
print("tamam")
