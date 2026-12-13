"""Dünya içi keçe görselleri ve yeni simgeler.
Kullanım: python -I dunya_doku.py <Arayuz/Doku klasoru>
- Balon.png          : çocuğun düşünce balonu (krem keçe, dikiş, yumuşak gölge, iki kabarcık); dünyada SpriteRenderer
- Halka.png          : dokunma halkası (beyaz keçe halka)
- Simgeler/priz.png  : priz (beyaz siluet, delikler boş)
- Simgeler/kedi.png  : kedi başı (beyaz siluet)
- Simgeler/yumak.png : yün yumağı
"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

kok = sys.argv[1]
os.makedirs(os.path.join(kok, "Simgeler"), exist_ok=True)
rng = np.random.default_rng(11)
SS = 4

def maske(w, h, ciz):
    im = Image.new("L", (w * SS, h * SS), 0); d = ImageDraw.Draw(im); ciz(d, SS)
    return im.resize((w, h), Image.LANCZOS)

def gurultu(w, h, olcek=6, guc=0.06):
    k = rng.random((h // olcek + 2, w // olcek + 2))
    im = Image.fromarray((k * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
    lif = rng.random((h, w))
    return (np.asarray(im) / 255.0 - 0.5) * guc + (lif - 0.5) * guc * 0.6

def kece(m, renk, w, h):
    a = np.asarray(m) / 255.0
    n = gurultu(w, h)
    rgb = np.clip(np.array(renk)[None, None, :] / 255.0 + n[..., None], 0, 1)
    return np.dstack([rgb, a])

def birlestir(alt, ust):
    a1, a2 = alt[..., 3:], ust[..., 3:]
    a = a2 + a1 * (1 - a2)
    rgb = (ust[..., :3] * a2 + alt[..., :3] * a1 * (1 - a2)) / np.maximum(a, 1e-6)
    return np.dstack([rgb, a])

def kaydet(arr, yol):
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(yol)

# ---------------- balon ----------------
W, H = 560, 500
def bulut(d, s, buyut=0):
    b = buyut * s
    d.rounded_rectangle([(60 * s - b, 40 * s - b), (500 * s + b, 330 * s + b)], radius=140 * s + b, fill=255)
    d.ellipse([(78 * s - b, 352 * s - b), (150 * s + b, 424 * s + b)], fill=255)   # kabarcık 1
    d.ellipse([(36 * s - b, 438 * s - b), (76 * s + b, 478 * s + b)], fill=255)    # kabarcık 2
govde = maske(W, H, lambda d, s: bulut(d, s))
golge = maske(W, H, lambda d, s: bulut(d, s, 2)).filter(ImageFilter.GaussianBlur(10))
golge = np.roll(np.asarray(golge), 12, axis=0) / 255.0
g = np.dstack([np.full((H, W, 3), [0.27, 0.16, 0.08]), golge * 0.35])
k = kece(govde, (251, 243, 228), W, H)
# dikiş: içeride kesik çizgi
dik = Image.new("L", (W * SS, H * SS), 0); dd = ImageDraw.Draw(dik)
x0, y0, x1, y1, r = 86, 66, 474, 304, 116
cevre = []
for t in np.linspace(0, 1, 4000):
    # yuvarlak dikdörtgen çevresi boyunca nokta
    L = 2 * (x1 - x0 - 2 * r) + 2 * (y1 - y0 - 2 * r) + 2 * math.pi * r; u = t * L
    seg = [x1 - x0 - 2 * r, math.pi * r / 2, y1 - y0 - 2 * r, math.pi * r / 2, x1 - x0 - 2 * r, math.pi * r / 2, y1 - y0 - 2 * r, math.pi * r / 2]
    i = 0
    while u > seg[i]: u -= seg[i]; i += 1
    if i == 0: p = (x0 + r + u, y0)
    elif i == 1: a = -math.pi / 2 + u / r; p = (x1 - r + r * math.cos(a), y0 + r + r * math.sin(a))
    elif i == 2: p = (x1, y0 + r + u)
    elif i == 3: a = u / r; p = (x1 - r + r * math.cos(a), y1 - r + r * math.sin(a))
    elif i == 4: p = (x1 - r - u, y1)
    elif i == 5: a = math.pi / 2 + u / r; p = (x0 + r + r * math.cos(a), y1 - r + r * math.sin(a))
    elif i == 6: p = (x0, y1 - r - u)
    else: a = math.pi + u / r; p = (x0 + r + r * math.cos(a), y0 + r + r * math.sin(a))
    cevre.append(p)
adim = 26
for j in range(0, len(cevre) - 1, 1):
    pass
uz = np.cumsum([0] + [math.dist(cevre[i], cevre[i + 1]) for i in range(len(cevre) - 1)])
for bas in np.arange(0, uz[-1] - 14, adim):
    i0 = np.searchsorted(uz, bas); i1 = np.searchsorted(uz, bas + 14)
    dd.line([(cevre[i0][0] * SS, cevre[i0][1] * SS), (cevre[min(i1, len(cevre) - 1)][0] * SS, cevre[min(i1, len(cevre) - 1)][1] * SS)], fill=255, width=5 * SS)
dik = np.asarray(dik.resize((W, H), Image.LANCZOS)) / 255.0
dikis = np.dstack([np.full((H, W, 3), [0.67, 0.47, 0.35]), dik * 0.55])
balon = birlestir(birlestir(g, k), dikis)
kaydet(balon, os.path.join(kok, "Balon.png"))

# ---------------- halka ----------------
N = 256
def halka(d, s):
    d.ellipse([(20 * s, 20 * s), (236 * s, 236 * s)], fill=255)
    d.ellipse([(56 * s, 56 * s), (200 * s, 200 * s)], fill=0)
kaydet(kece(maske(N, N, halka), (255, 255, 255), N, N), os.path.join(kok, "Halka.png"))

# ---------------- simgeler (beyaz siluet, Image rengiyle boyanır) ----------------
def simge(ad, ciz):
    m = maske(N, N, ciz)
    a = np.asarray(m) / 255.0
    kaydet(np.dstack([np.ones((N, N, 3)), a]), os.path.join(kok, "Simgeler", ad + ".png"))

def priz(d, s):
    d.rounded_rectangle([(28 * s, 28 * s), (228 * s, 228 * s)], radius=46 * s, fill=255)
    d.ellipse([(58 * s, 58 * s), (198 * s, 198 * s)], fill=0)
    d.ellipse([(68 * s, 68 * s), (188 * s, 188 * s)], fill=255)
    d.ellipse([(88 * s, 112 * s), (118 * s, 142 * s)], fill=0)
    d.ellipse([(138 * s, 112 * s), (168 * s, 142 * s)], fill=0)
simge("priz", priz)

def kedi(d, s):
    d.ellipse([(36 * s, 70 * s), (220 * s, 230 * s)], fill=255)
    d.polygon([(44 * s, 130 * s), (52 * s, 26 * s), (112 * s, 84 * s)], fill=255)
    d.polygon([(212 * s, 130 * s), (204 * s, 26 * s), (144 * s, 84 * s)], fill=255)
    d.ellipse([(84 * s, 130 * s), (108 * s, 160 * s)], fill=0)
    d.ellipse([(148 * s, 130 * s), (172 * s, 160 * s)], fill=0)
    d.polygon([(118 * s, 172 * s), (138 * s, 172 * s), (128 * s, 184 * s)], fill=0)
simge("kedi", kedi)

def yumak(d, s):
    d.ellipse([(34 * s, 34 * s), (222 * s, 222 * s)], fill=255)
    for i, (a, b) in enumerate([((60, 70), (200, 150)), ((50, 130), (170, 210)), ((90, 44), (214, 120)), ((70, 100), (190, 196))]):
        d.arc([(a[0] * s, a[1] * s), (b[0] * s, b[1] * s)], 200, 340, fill=0, width=9 * s)
    d.line([(200 * s, 190 * s), (238 * s, 232 * s)], fill=255, width=10 * s)
simge("yumak", yumak)
print("tamam")
