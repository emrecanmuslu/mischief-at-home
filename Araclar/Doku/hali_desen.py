"""Yer halılarının deseni (kullanıcı isteği 2026-12-13): keçe dokulu, sıcak toprak renkli kilim desenleri.
Çıktı: Assets/_Oyun/Malzemeler/Doku/HaliDesen_Kare.png (oturma odası dikdörtgen halı), HaliDesen_Oval.png (oval halı).
Doku 3:2; SahneKurucu halı modeline üstten izdüşüm UV verir (uzun kenar = U).
Kullanım: python -I Araclar/Doku/hali_desen.py <proje_kok>"""
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
kok = sys.argv[1]
cikti = os.path.join(kok, "Assets", "_Oyun", "Malzemeler", "Doku")
W, H = 1536, 1024
KIREMIT = (178, 82, 62); KREM = (240, 226, 200); CAM = (78, 128, 120); HARDAL = (205, 150, 62); KAHVE = (110, 72, 52); MURDUM = (120, 70, 90)

def kece(im):
    k = Image.open(os.path.join(kok, "Assets", "_Oyun", "Arayuz", "Doku", "Kece.png")).convert("L").crop((60, 60, 452, 452)).resize((256, 256))
    t = Image.new("L", (W, H))
    for x in range(0, W, 256):
        for y in range(0, H, 256): t.paste(k, (x, y))
    g = np.asarray(t, np.float32) / 255.0; g = 0.93 + (g - g.mean()) * 0.45
    a = np.asarray(im.convert("RGB"), np.float32) * g[..., None]
    a += np.random.default_rng(3).normal(0, 3, a.shape)
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8))

def baklava(d, cx, cy, rx, ry, renk):
    d.polygon([(cx, cy - ry), (cx + rx, cy), (cx, cy + ry), (cx - rx, cy)], fill=renk)

def kare():
    im = Image.new("RGB", (W, H), CAM); d = ImageDraw.Draw(im)
    # dış kenar ve bordür
    d.rectangle([0, 0, W, H], fill=KAHVE); d.rectangle([28, 28, W - 28, H - 28], fill=KREM)
    d.rectangle([60, 60, W - 60, H - 60], fill=KIREMIT); d.rectangle([150, 150, W - 150, H - 150], fill=KREM)
    d.rectangle([176, 176, W - 176, H - 176], fill=CAM)
    # bordürde baklava zinciri
    n = int((W - 210) // 90); adim = (W - 210) / n
    for x in [105 + i * adim for i in range(n + 1)]:
        baklava(d, x, 105, 34, 34, HARDAL); baklava(d, x, H - 105, 34, 34, HARDAL)
    m = int((H - 210) // 90); adimy = (H - 210) / m
    for y in [105 + i * adimy for i in range(1, m)]:
        baklava(d, 105, y, 34, 34, HARDAL); baklava(d, W - 105, y, 34, 34, HARDAL)
    # ortada üç büyük madalyon (iç içe baklava)
    for i, cx in enumerate((W * 0.29, W * 0.5, W * 0.71)):
        cy = H / 2
        baklava(d, cx, cy, 190, 270, KREM); baklava(d, cx, cy, 160, 235, KIREMIT)
        baklava(d, cx, cy, 105, 155, HARDAL if i != 1 else KREM); baklava(d, cx, cy, 52, 78, KAHVE if i != 1 else KIREMIT)
        for s in (-1, 1):  # uçlarda kanca
            d.rectangle([cx - 14, cy + s * 285 - 14, cx + 14, cy + s * 285 + 14], fill=KREM)
    # alan köşelerinde küçük yıldızlar
    for cx, cy in ((260, 260), (W - 260, 260), (260, H - 260), (W - 260, H - 260)):
        baklava(d, cx, cy, 30, 30, HARDAL); baklava(d, cx, cy, 12, 12, KREM)
    return kece(im)

def stad(d, r, renk):
    """Modelin biçimi: yuvarlak uçlu dikdörtgen (stadyum). r = kenardan içe ölçek."""
    pw, ph = W / 2 * r, H / 2 * r
    d.rounded_rectangle([W / 2 - pw, H / 2 - ph, W / 2 + pw, H / 2 + ph], radius=ph, fill=renk)

def stad_nokta(r, n):
    pw, ph = W / 2 * r, H / 2 * r; duz = 2 * (pw - ph); L = 2 * duz + 2 * math.pi * ph
    for i in range(n):
        t = i / n * L
        if t < duz: yield (W / 2 - pw + ph + t, H / 2 - ph); continue
        t -= duz
        if t < math.pi * ph: a = -math.pi / 2 + t / ph; yield (W / 2 + pw - ph + math.cos(a) * ph, H / 2 + math.sin(a) * ph); continue
        t -= math.pi * ph
        if t < duz: yield (W / 2 + pw - ph - t, H / 2 + ph); continue
        t -= duz; a = math.pi / 2 + t / ph; yield (W / 2 - pw + ph + math.cos(a) * ph, H / 2 + math.sin(a) * ph)

def oval():
    im = Image.new("RGB", (W, H), KAHVE); d = ImageDraw.Draw(im)
    for r, renk in [(0.97, KIREMIT), (0.86, KREM), (0.82, HARDAL), (0.62, KIREMIT), (0.58, KREM), (0.54, CAM), (0.30, KREM), (0.26, KIREMIT)]:
        stad(d, r, renk)
    for x, y in stad_nokta(0.915, 40): d.ellipse([x - 13, y - 13, x + 13, y + 13], fill=KREM)
    for x, y in stad_nokta(0.72, 20): baklava(d, x, y, 34, 34, KIREMIT); baklava(d, x, y, 13, 13, KREM)
    for x, y in stad_nokta(0.42, 10): baklava(d, x, y, 26, 26, HARDAL)
    baklava(d, W / 2, H / 2, 70, 70, HARDAL); baklava(d, W / 2, H / 2, 30, 30, KREM)
    return kece(im)

kare().save(os.path.join(cikti, "HaliDesen_Kare.png"))
oval().save(os.path.join(cikti, "HaliDesen_Oval.png"))
print("tamam")
