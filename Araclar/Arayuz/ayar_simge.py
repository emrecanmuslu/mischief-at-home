"""Ayarlar/duraklatma simgeleri: ses, sessiz, oynat, kalkan (gizlilik), bilgi, kapat, dil, titresim (telefon + dalga), tabure (niyet balonu).
Beyaz siluet, 256 px. Kullanım: python -I ayar_simge.py <Arayuz/Doku klasoru>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw
kok = sys.argv[1]; N, S = 256, 4

def kaydet(im, ad):
    a = np.asarray(im.resize((N, N), Image.LANCZOS)) / 255.0
    Image.fromarray((np.dstack([np.ones((N, N, 3)), a]) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", ad + ".png"))

def yeni():
    im = Image.new("L", (N * S, N * S), 0); return im, ImageDraw.Draw(im)

def p(*xy): return [(x * S, y * S) for x, y in xy]

def hoparlor(d):
    d.rounded_rectangle([28 * S, 96 * S, 84 * S, 160 * S], radius=10 * S, fill=255)
    d.polygon(p((70, 100), (132, 48), (132, 208), (70, 156)), fill=255)

im, d = yeni(); hoparlor(d)
for r in (40, 72):
    d.arc([(140 - r) * S, (128 - r) * S, (140 + r) * S, (128 + r) * S], -48, 48, fill=255, width=17 * S)
kaydet(im, "ses")

im, d = yeni(); hoparlor(d)
d.line(p((158, 96), (222, 160)), fill=255, width=20 * S); d.line(p((222, 96), (158, 160)), fill=255, width=20 * S)
for x, y in ((158, 96), (222, 160), (222, 96), (158, 160)): d.ellipse([(x - 10) * S, (y - 10) * S, (x + 10) * S, (y + 10) * S], fill=255)
kaydet(im, "sessiz")

im, d = yeni()
d.rounded_rectangle([60 * S, 40 * S, 196 * S, 216 * S], radius=8 * S, fill=0)
d.polygon(p((78, 40), (206, 128), (78, 216)), fill=255)
kaydet(im, "oynat")

im, d = yeni()  # kalkan (gizlilik)
d.polygon(p((128, 24), (214, 56), (206, 140), (128, 232), (50, 140), (42, 56)), fill=255)
d.line(p((92, 128), (120, 158), (170, 98)), fill=0, width=18 * S, joint="curve")
kaydet(im, "kalkan")

im, d = yeni()  # bilgi (emeği geçenler): daire içinde i
d.ellipse([20 * S, 20 * S, 236 * S, 236 * S], fill=255)
d.ellipse([112 * S, 56 * S, 144 * S, 88 * S], fill=0)
d.rounded_rectangle([112 * S, 106 * S, 144 * S, 200 * S], radius=12 * S, fill=0)
kaydet(im, "bilgi")

im, d = yeni()  # kapat (çarpı)
for a, b in (((64, 64), (192, 192)), ((192, 64), (64, 192))):
    d.line(p(a, b), fill=255, width=34 * S)
for x, y in ((64, 64), (192, 192), (192, 64), (64, 192)): d.ellipse([(x - 17) * S, (y - 17) * S, (x + 17) * S, (y + 17) * S], fill=255)
kaydet(im, "kapat")

im, d = yeni()  # dil (dünya küresi)
d.ellipse([24 * S, 24 * S, 232 * S, 232 * S], fill=255)
d.ellipse([40 * S, 40 * S, 216 * S, 216 * S], fill=0)
d.ellipse([88 * S, 28 * S, 168 * S, 228 * S], fill=255); d.ellipse([102 * S, 42 * S, 154 * S, 214 * S], fill=0)
d.rectangle([121 * S, 30 * S, 135 * S, 226 * S], fill=255)
d.rectangle([30 * S, 121 * S, 226 * S, 135 * S], fill=255)
d.rectangle([48 * S, 74 * S, 208 * S, 86 * S], fill=255); d.rectangle([48 * S, 170 * S, 208 * S, 182 * S], fill=255)
kaydet(im, "dil")

im, d = yeni()  # titresim (telefon + iki yanda titreşim dalgası)
d.rounded_rectangle([88 * S, 36 * S, 168 * S, 220 * S], radius=18 * S, fill=255)
d.rounded_rectangle([100 * S, 58 * S, 156 * S, 184 * S], radius=6 * S, fill=0)
d.ellipse([120 * S, 194 * S, 136 * S, 210 * S], fill=0)
for yon in (-1, 1):
    for i, x in enumerate((60, 30)):
        cx = 128 + yon * (128 - x)
        pts = [(cx + yon * (8 if k % 2 else -8), 80 + k * 24) for k in range(5)]
        d.line(p(*pts), fill=255, width=(12 - i * 2) * S, joint="curve")
kaydet(im, "titresim")

im, d = yeni()  # tabure (niyet balonu: çocuk tabureye tırmanacak)
d.rounded_rectangle([40 * S, 64 * S, 216 * S, 100 * S], radius=14 * S, fill=255)   # oturak
d.polygon(p((64, 96), (86, 96), (70, 228), (46, 228)), fill=255)                     # sol bacak
d.polygon(p((170, 96), (192, 96), (210, 228), (186, 228)), fill=255)                 # sağ bacak
d.rounded_rectangle([66 * S, 158 * S, 190 * S, 176 * S], radius=8 * S, fill=255)  # basamak
kaydet(im, "tabure")

im, d = yeni()  # muzik (çift sekizlik nota: mola ekranı müzik anahtarı)
d.ellipse([34 * S, 160 * S, 104 * S, 214 * S], fill=255); d.ellipse([146 * S, 136 * S, 216 * S, 190 * S], fill=255)
d.rectangle([88 * S, 56 * S, 104 * S, 190 * S], fill=255); d.rectangle([200 * S, 32 * S, 216 * S, 166 * S], fill=255)
d.polygon(p((88, 56), (216, 32), (216, 70), (88, 94)), fill=255)
kaydet(im, "muzik")

im, d = yeni()  # el (açık avuç: "Ver!" rozeti)
d.rounded_rectangle([62 * S, 110 * S, 194 * S, 232 * S], radius=40 * S, fill=255)           # avuç
for x, ust in ((66, 58), (100, 30), (134, 26), (168, 46)):                                 # dört parmak
    d.rounded_rectangle([x * S, ust * S, (x + 28) * S, 150 * S], radius=14 * S, fill=255)
d.polygon(p((62, 168), (24, 118), (40, 102), (88, 140)), fill=255)                          # başparmak
d.ellipse([18 * S, 98 * S, 48 * S, 128 * S], fill=255)
kaydet(im, "el")
