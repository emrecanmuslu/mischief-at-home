"""Seviye 8 (akvaryum) ve Seviye 10 (uyku vakti) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I seviye08_10_simge.py <Arayuz/Doku klasoru>
- Simgeler/balik.png : yan dönmüş balık (göz kesik, kuyruk yelpaze)
- Simgeler/ay.png    : hilal ay ve iki küçük yıldız (uyku)
banyo_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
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

def balik(d, s):
    # gövde (yatay elips), kuyruk (üçgen yelpaze), sırt yüzgeci; göz ve solungaç kesik
    d.ellipse([(46 * s, 78 * s), (182 * s, 178 * s)], fill=255)
    d.polygon([(168 * s, 128 * s), (232 * s, 74 * s), (218 * s, 128 * s), (232 * s, 182 * s)], fill=255)
    d.polygon([(96 * s, 86 * s), (122 * s, 50 * s), (146 * s, 88 * s)], fill=255)
    d.ellipse([(76 * s, 108 * s), (96 * s, 128 * s)], fill=0)
    d.arc([(92 * s, 96 * s), (132 * s, 160 * s)], 300, 60, fill=0, width=7 * s)
simge("balik", balik)

def ay(d, s):
    # hilal: büyük daireden kaydırılmış daire oyulur; sağ üstte iki yıldız
    d.ellipse([(40 * s, 46 * s), (200 * s, 206 * s)], fill=255)
    d.ellipse([(92 * s, 22 * s), (232 * s, 162 * s)], fill=0)
    for (x, y, r) in [(196, 172, 20), (222, 116, 13)]:
        pts = []
        for i in range(10):
            a = np.pi / 2 + i * np.pi / 5
            rr = r if i % 2 == 0 else r * 0.45
            pts.append(((x + rr * np.cos(a)) * s, (y - rr * np.sin(a)) * s))
        d.polygon(pts, fill=255)
simge("ay", ay)
print("tamam")
