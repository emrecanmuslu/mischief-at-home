"""Dünya 1 · Bölüm 4 sonu / Bölüm 5 başı (Seviye 27–34, 2026-12-14) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b45_simge.py <Arayuz/Doku klasoru>
- Simgeler/b4Ucurtma.png : baklava uçurtma, çaprazında çıtalar, fiyonklu kuyruk (Seviye 28 Uçurtma Kurtarma)
- Simgeler/b4Ayak.png    : iki çıplak ayak izi, parmak kabartmalı (Seviye 30 Mavi Ayak İzleri)
b3_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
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


def ucurtma(d, s):
    # baklava yelken (üstte), çaprazında kesik çıtalar, alt uçtan kıvrılan kuyruk ve iki fiyonk
    d.polygon([(112 * s, 18 * s), (184 * s, 84 * s), (112 * s, 168 * s), (40 * s, 84 * s)], fill=255)
    d.line([(112 * s, 26 * s), (112 * s, 160 * s)], fill=0, width=7 * s)
    d.line([(50 * s, 84 * s), (174 * s, 84 * s)], fill=0, width=7 * s)
    pts = [(112 + 26 * np.sin(t * 0.075), 168 + t) for t in range(0, 84, 4)]
    d.line([(x * s, y * s) for x, y in pts], fill=255, width=7 * s, joint="curve")
    for (x, y) in (pts[7], pts[16]):
        d.polygon([((x - 20) * s, (y - 12) * s), (x * s, y * s), ((x - 20) * s, (y + 12) * s)], fill=255)
        d.polygon([((x + 20) * s, (y - 12) * s), (x * s, y * s), ((x + 20) * s, (y + 12) * s)], fill=255)


def ayak(d, s, x, y, aci, ayna):
    # tek ayak izi: oval taban, topuk, beş parmak noktası (büyükten küçüğe)
    def p(u, v):
        c, sn = np.cos(aci), np.sin(aci)
        return ((x + u * c - v * sn) * s, (y + u * sn + v * c) * s)
    for (u, v, r) in [(0, 22, 26), (0, -14, 20), (0, -34, 18)]:
        cx, cy = p(u, v); d.ellipse([(cx - r * s, cy - r * s * 1.15), (cx + r * s, cy + r * s * 1.15)], fill=255)
    for i, (u, v, r) in enumerate([(-14, -62, 9), (2, -66, 8), (15, -62, 7), (25, -54, 6), (32, -44, 5)]):
        cx, cy = p(u * ayna, v); d.ellipse([(cx - r * s, cy - r * s), (cx + r * s, cy + r * s)], fill=255)


def ayaklar(d, s):
    ayak(d, s, 84, 156, -0.18, -1)
    ayak(d, s, 168, 104, 0.18, 1)


simge("b4Ucurtma", ucurtma)
simge("b4Ayak", ayaklar)
print("tamam")
