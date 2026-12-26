"""Ayarlar 'Bize yaz' simgesi: zarf (beyaz siluet, 256 px; ayar_simge.py ile aynı kalıp).
Kullanım: python -I zarf_simge.py <Arayuz/Doku klasoru>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw
kok = sys.argv[1]; N, S = 256, 4
im = Image.new("L", (N * S, N * S), 0); d = ImageDraw.Draw(im)
p = lambda *xy: [(x * S, y * S) for x, y in xy]
d.rounded_rectangle([24 * S, 56 * S, 232 * S, 200 * S], radius=22 * S, fill=255)   # zarf gövdesi
d.line(p((44, 78), (128, 140), (212, 78)), fill=0, width=16 * S, joint="curve")    # kapak çizgisi
for x, y in ((44, 78), (212, 78)): d.ellipse([(x - 8) * S, (y - 8) * S, (x + 8) * S, (y + 8) * S], fill=0)
a = np.asarray(im.resize((N, N), Image.LANCZOS)) / 255.0
Image.fromarray((np.dstack([np.ones((N, N, 3)), a]) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", "zarf.png"))
