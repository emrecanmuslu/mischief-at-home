"""Seviye 5 (Mutfak) balon simgesi: un çuvalı, ağzı bağlı, önünde başak. Beyaz siluet, 256 px.
Kullanım: python -I un_simge.py <Arayuz/Doku klasoru>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw
kok = sys.argv[1]; N, SS = 256, 4
im = Image.new("L", (N * SS, N * SS), 0); d = ImageDraw.Draw(im); s = SS
# çuval gövdesi: altta geniş, yuvarlak
d.rounded_rectangle([(52 * s, 96 * s), (204 * s, 236 * s)], radius=46 * s, fill=255)
d.polygon([(78 * s, 104 * s), (178 * s, 104 * s), (156 * s, 70 * s), (100 * s, 70 * s)], fill=255)
# bağ (boğum) ve ağızdan çıkan kumaş uçları
d.rounded_rectangle([(92 * s, 62 * s), (164 * s, 80 * s)], radius=9 * s, fill=0)
d.rounded_rectangle([(96 * s, 65 * s), (160 * s, 77 * s)], radius=6 * s, fill=255)
d.polygon([(100 * s, 64 * s), (84 * s, 26 * s), (116 * s, 44 * s), (128 * s, 20 * s), (140 * s, 44 * s), (172 * s, 26 * s), (156 * s, 64 * s)], fill=255)
# önde başak (oyuk çizgi): sap + taneler
d.line([(128 * s, 214 * s), (128 * s, 128 * s)], fill=0, width=7 * s)
for i, y in enumerate(range(134, 200, 18)):
    for sx in (-1, 1):
        cx, cy = 128 + sx * 15, y + 8
        d.ellipse([((cx - 9) * s, (cy - 13) * s), ((cx + 9) * s, (cy + 13) * s)], fill=0)
d.ellipse([(119 * s, 112 * s), (137 * s, 138 * s)], fill=0)
a = np.asarray(im.resize((N, N), Image.LANCZOS)) / 255.0
Image.fromarray((np.dstack([np.ones((N, N, 3)), a]) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", "un.png"))
