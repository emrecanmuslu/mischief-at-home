"""Seviye haritası yamalı zemin desenleri (tur5 · A2, kullanıcı seçimi 2026-12-14): döşenebilir 128 px dokular.
Yama_Ekose (1. grup, sıcak ekose), Yama_Puantiye (2. grup, çamgöbeği benekli), Yama_Cizgi (3. grup/yakında, soluk mor çizgi),
Yama_Kare (küçük süs yaması, hardal dama). Kullanım: python -I Araclar/Arayuz/yama_desen.py <Arayuz/Doku klasoru>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw
kok = sys.argv[1]; N = 128

def karis(a, b, t): return tuple(int(a[i] * (1 - t) + b[i] * t) for i in range(3))
def kece(im):
    k = Image.open(os.path.join(kok, "Kece.png")).convert("L").crop((60, 60, 60 + N, 60 + N))
    g = np.asarray(k, np.float32) / 255.0; g = 0.95 + (g - g.mean()) * 0.3
    a = np.asarray(im, np.float32) * g[..., None]
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))

def ekose():
    zemin = (230, 196, 168); serit = (200, 96, 74)
    im = Image.new("RGB", (N, N), zemin); d = ImageDraw.Draw(im)
    d.rectangle([0, 0, N, 40], fill=karis(zemin, serit, 0.2)); d.rectangle([0, 0, 40, N], fill=karis(zemin, serit, 0.2))
    d.rectangle([0, 0, 40, 40], fill=karis(zemin, serit, 0.36))
    d.line([(0, 84), (N, 84)], fill=karis(zemin, (251, 243, 228), 0.6), width=3); d.line([(84, 0), (84, N)], fill=karis(zemin, (251, 243, 228), 0.6), width=3)
    return kece(im)

def puantiye():
    zemin = (203, 220, 209); nokta = karis(zemin, (95, 148, 136), 0.45)
    im = Image.new("RGB", (N, N), zemin); d = ImageDraw.Draw(im)
    for cx, cy in ((32, 32), (96, 96)): d.ellipse([cx - 13, cy - 13, cx + 13, cy + 13], fill=nokta)
    return kece(im)

def cizgi():
    zemin = (207, 197, 210); renk = karis(zemin, (125, 106, 168), 0.22)
    im = Image.new("RGB", (N, N), zemin); d = ImageDraw.Draw(im)
    for k in range(-2, 4):  # döşenebilir çapraz çizgi (eğim 1)
        o = k * 64
        d.polygon([(o, 0), (o + 26, 0), (o + 26 + N, N), (o + N, N)], fill=renk)
    return kece(im)

def kare():
    zemin = (226, 164, 65); acik = karis(zemin, (255, 255, 255), 0.25)
    im = Image.new("RGB", (N, N), zemin); d = ImageDraw.Draw(im)
    for y in range(0, N, 32):
        for x in range(0, N, 32):
            if (x // 32 + y // 32) % 2 == 0: d.rectangle([x, y, x + 31, y + 31], fill=acik)
    return kece(im)

for ad, f in (("Yama_Ekose", ekose), ("Yama_Puantiye", puantiye), ("Yama_Cizgi", cizgi), ("Yama_Kare", kare)):
    f().save(os.path.join(kok, ad + ".png"))
print("tamam")
