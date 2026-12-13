"""Banyo bölümünün (Seviye 6) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I banyo_simge.py <Arayuz/Doku klasoru>
- Simgeler/kopuk.png    : tıraş köpüğü kutusu, başlığından köpük taşıyor
- Simgeler/baloncuk.png : üç baloncuk (parlama kesikli)
dunya_doku.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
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

def kopuk(d, s):
    # kutu gövdesi (yuvarlak köşeli), omuz, başlık; üstte taşan köpük bulutu
    d.rounded_rectangle([(78 * s, 108 * s), (162 * s, 236 * s)], radius=22 * s, fill=255)
    d.rounded_rectangle([(92 * s, 90 * s), (148 * s, 116 * s)], radius=10 * s, fill=255)
    d.rectangle([(104 * s, 70 * s), (136 * s, 94 * s)], fill=255)
    d.rectangle([(92 * s, 150 * s), (148 * s, 160 * s)], fill=0)  # etiket çizgisi
    for (x, y, r) in [(150, 62, 26), (184, 46, 30), (214, 74, 24), (176, 84, 20), (128, 58, 18)]:
        d.ellipse([((x - r) * s, (y - r) * s), ((x + r) * s, (y + r) * s)], fill=255)
simge("kopuk", kopuk)

def baloncuk(d, s):
    for (x, y, r, w) in [(98, 150, 70, 14), (186, 92, 44, 11), (178, 196, 30, 9)]:
        d.ellipse([((x - r) * s, (y - r) * s), ((x + r) * s, (y + r) * s)], fill=255)
        d.ellipse([((x - r + w) * s, (y - r + w) * s), ((x + r - w) * s, (y + r - w) * s)], fill=0)
        # parlama: halkanın içinde küçük kavis
        d.arc([((x - r * 0.62) * s, (y - r * 0.62) * s), ((x + r * 0.62) * s, (y + r * 0.62) * s)], 200, 250, fill=255, width=int(w * 0.8) * s)
simge("baloncuk", baloncuk)
print("tamam")
