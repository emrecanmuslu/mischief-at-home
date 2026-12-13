# Süs çizimleri: tablo ve pencere manzarası, 3 tarz (pastel boya / sade / suluboya).
# Kullanım: python -I sus_ciz.py <cikti_klasoru>
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(7)

def renk(r, g, b): return np.array([r, g, b], dtype=np.float32)

GOK_UST = renk(0.55, 0.76, 0.89); GOK_ALT = renk(0.83, 0.91, 0.94)
GUNES = renk(0.98, 0.79, 0.36); BULUT = renk(0.99, 0.99, 0.97)
TEPE_ARKA = renk(0.45, 0.63, 0.42); TEPE_ON = renk(0.62, 0.77, 0.43)
CATI = renk(0.77, 0.36, 0.27); DUVAR = renk(0.95, 0.87, 0.70); KAPI = renk(0.55, 0.36, 0.24)
GOVDE = renk(0.52, 0.35, 0.23); YAPRAK = renk(0.31, 0.53, 0.30); YAPRAK2 = renk(0.40, 0.62, 0.33)
CIT = renk(0.83, 0.65, 0.45); CICEK = [renk(0.92, 0.45, 0.40), renk(0.98, 0.80, 0.35), renk(0.95, 0.95, 0.92)]
UZAK = renk(0.62, 0.74, 0.70); KOMSU_CATI = renk(0.66, 0.40, 0.32); KOMSU_DUVAR = renk(0.90, 0.84, 0.74)
KAGIT = renk(0.97, 0.95, 0.90); CAM_PENCERE = renk(0.55, 0.62, 0.66)

S = 2  # süper örnekleme

class Sahne:
    def __init__(s, w, h): s.w, s.h, s.katman = w, h, []
    def maske(s, ciz):
        m = Image.new("L", (s.w * S, s.h * S), 0); d = ImageDraw.Draw(m); ciz(d, s.w * S, s.h * S)
        return m
    def ekle(s, ciz, c, tur="sekil"): s.katman.append((s.maske(ciz), c, tur))

def tepe(d, W, H, y0, genlik, faz, uzun=1.0):
    pts = [(0, H)]
    for i in range(0, 101):
        x = i / 100
        y = y0 + genlik * math.sin((x * uzun + faz) * math.pi * 2) * 0.5 + genlik * 0.3 * math.sin((x * 2.7 + faz) * math.pi * 2)
        pts.append((x * W, y * H))
    pts.append((W, H)); d.polygon(pts, fill=255)

def bulut(d, W, H, cx, cy, r):
    for dx, dy, k in [(-1.1, 0.2, 0.75), (0, 0, 1.0), (1.0, 0.15, 0.8), (0.5, -0.45, 0.7), (-0.5, -0.35, 0.65)]:
        rr = r * k; x = (cx + dx * r * 0.9) * W; y = (cy + dy * r) * H
        d.ellipse([x - rr * W, y - rr * W * 0.8, x + rr * W, y + rr * W * 0.8], fill=255)
    d.rectangle([(cx - r * 1.6) * W, (cy + r * 0.05) * H, (cx + r * 1.6) * W, (cy + r * 0.05) * H + r * W * 0.55], fill=255)

def agac(s, x, y, boy):  # x,y: gövde dibi (oran)
    s.ekle(lambda d, W, H: d.rectangle([(x - boy * 0.06) * W, (y - boy * 0.55) * H, (x + boy * 0.06) * W, y * H], fill=255) if False else d.rectangle([(x - boy * 0.06) * W, (y - boy * 0.3) * H, (x + boy * 0.06) * W, y * H], fill=255), GOVDE)
    def tac(d, W, H):
        for dx, dy, k in [(0, -0.78, 0.36), (-0.2, -0.6, 0.28), (0.2, -0.6, 0.28), (0, -0.5, 0.3)]:
            cx, cy, r = (x + dx * boy * 0.6) * W, (y + dy * boy) * H, k * boy * H
            d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=255)
    s.ekle(tac, YAPRAK)

def ev(s, x, y, gen, duvar=DUVAR, cati=CATI, kapi=True):
    hgt = gen * 0.75
    s.ekle(lambda d, W, H: d.rectangle([(x - gen / 2) * W, (y - hgt) * H, (x + gen / 2) * W, y * H], fill=255), duvar)
    s.ekle(lambda d, W, H: d.polygon([((x - gen * 0.62) * W, (y - hgt) * H), ((x + gen * 0.62) * W, (y - hgt) * H), (x * W, (y - hgt - gen * 0.55 * W / H * 1.0) * H)], fill=255), cati)
    if kapi:
        s.ekle(lambda d, W, H: d.rectangle([(x - gen * 0.1) * W, (y - hgt * 0.55) * H, (x + gen * 0.1) * W, y * H], fill=255), KAPI)
    s.ekle(lambda d, W, H: d.rectangle([(x + gen * 0.18) * W, (y - hgt * 0.75) * H, (x + gen * 0.38) * W, (y - hgt * 0.45) * H], fill=255), CAM_PENCERE)

def tablo_sahnesi():
    s = Sahne(916, 500)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.9 * W - 0.055 * W, 0.2 * H - 0.055 * W, 0.9 * W + 0.055 * W, 0.2 * H + 0.055 * W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.22, 0.2, 0.06), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.5, 0.13, 0.045), BULUT)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.58, 0.16, 0.1), TEPE_ARKA)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.76, 0.1, 0.55, 0.8), TEPE_ON)
    ev(s, 0.36, 0.78, 0.16)
    agac(s, 0.68, 0.86, 0.52)
    agac(s, 0.13, 0.74, 0.4)
    for i, (fx, fy) in enumerate([(0.5, 0.9), (0.56, 0.93), (0.82, 0.9), (0.88, 0.94), (0.24, 0.92)]):
        c = CICEK[i % 3]
        s.ekle(lambda d, W, H, fx=fx, fy=fy: d.ellipse([fx * W - 9 * S, fy * H - 9 * S, fx * W + 9 * S, fy * H + 9 * S], fill=255), c)
    return s

def pencere_sahnesi():
    s = Sahne(700, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.27, 0.16, 0.08), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.74, 0.26, 0.06), BULUT)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.5, 0.08, 0.3, 1.3), UZAK)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.6, 0.06, 0.8, 0.9), TEPE_ARKA)
    ev(s, 0.7, 0.66, 0.26, KOMSU_DUVAR, KOMSU_CATI, kapi=False)
    agac(s, 0.18, 0.72, 0.5)
    agac(s, 0.42, 0.7, 0.36)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.7 * H, W, H], fill=255), TEPE_ON)
    def cit(d, W, H):
        for i in range(9):
            x = (0.04 + i * 0.12) * W
            d.polygon([(x - 0.025 * W, 0.98 * H), (x - 0.025 * W, 0.8 * H), (x, 0.76 * H), (x + 0.025 * W, 0.8 * H), (x + 0.025 * W, 0.98 * H)], fill=255)
        d.rectangle([0, 0.83 * H, W, 0.855 * H], fill=255); d.rectangle([0, 0.92 * H, W, 0.945 * H], fill=255)
    s.ekle(cit, CIT)
    return s

# ---------- tarzlar ----------
def gurultu(w, h, olcek, tohum, yumusak=False):
    r = np.random.default_rng(tohum)
    k = r.random((max(2, h // olcek + 2), max(2, w // olcek + 2))).astype(np.float32)
    im = Image.fromarray((k * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
    if yumusak: im = im.filter(ImageFilter.GaussianBlur(olcek * 0.6))
    a = np.asarray(im, dtype=np.float32) / 255
    if yumusak: a = (a - a.min()) / max(1e-3, a.max() - a.min())
    return a

def gok_gradyan(w, h):
    t = np.linspace(0, 1, h, dtype=np.float32)[:, None, None]
    return GOK_UST * (1 - t) + GOK_ALT * t

def ciz(sahne, tarz, dosya):
    W, H = sahne.w * S, sahne.h * S
    tuval = np.ones((H, W, 3), np.float32) * KAGIT
    for i, (m, c, tur) in enumerate(sahne.katman):
        a = np.asarray(m, np.float32) / 255
        if tarz == "sade":
            renkk = gok_gradyan(W, H) if tur == "gok" else c
            if tur == "gunes":
                parilti = np.asarray(m.filter(ImageFilter.GaussianBlur(40 * S)), np.float32) / 255
                tuval = tuval * (1 - parilti[..., None] * 0.35) + GUNES * parilti[..., None] * 0.35
            tuval = tuval * (1 - a[..., None]) + renkk * a[..., None]
        elif tarz == "pastel":
            # boya kalemi: titrek kenar, çapraz çizgili doku, kâğıt boşlukları; gök yalnız üstte bir şerit
            if tur == "gok":
                t = np.linspace(0, 1, H, dtype=np.float32)[:, None]
                a = np.clip(1.25 - t * 2.4, 0, 1) * np.ones((1, W), np.float32)
                renkk = GOK_UST
            else: renkk = c
            mm = m.filter(ImageFilter.GaussianBlur(1.5 * S))
            n = gurultu(W, H, 6 * S, i) * 0.6
            a = np.asarray(mm, np.float32) / 255 if tur != "gok" else a
            a = np.clip((a - 0.5 + n * 0.5) * 3 + 0.5, 0, 1) if tur != "gok" else a * (0.7 + n * 0.5)
            yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
            cizgi = 0.5 + 0.5 * np.sin((xx * 0.9 + yy * 0.45) / (1.1 * S) + gurultu(W, H, 6 * S, i + 50) * 9)
            dok = np.clip(0.8 + cizgi * 0.15 + gurultu(W, H, 1 * S, i + 90) * 0.3, 0, 1)
            a = a * dok
            tuval = tuval * (1 - a[..., None]) + renkk * a[..., None]
            if tur not in ("gok",):
                kenar = np.asarray(m.filter(ImageFilter.FIND_EDGES).filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(1)), np.float32) / 255
                kenar = np.clip(kenar * 2.2, 0, 1) * (0.5 + gurultu(W, H, 4 * S, i + 7) * 0.5)
                tuval = tuval * (1 - kenar[..., None] * 0.55) + (renkk * 0.55) * kenar[..., None] * 0.55
        else:  # suluboya
            renkk = gok_gradyan(W, H) if tur == "gok" else c
            yum = np.asarray(m.filter(ImageFilter.GaussianBlur(3 * S)), np.float32) / 255
            dalga = gurultu(W, H, 30 * S, i + 20, True)
            a = np.clip(yum * 1.3 - 0.15 + (dalga - 0.5) * 0.2, 0, 1) * 0.93
            ic = np.asarray(m.filter(ImageFilter.GaussianBlur(9 * S)), np.float32) / 255
            kenar = np.clip(yum - ic, 0, 1) * 2.0  # pigment kenarda toplanır
            leke = 0.9 + gurultu(W, H, 22 * S, i + 30, True) * 0.18
            renkk2 = renkk * leke[..., None] if tur != "gok" else renkk
            tuval = tuval * (1 - a[..., None]) + renkk2 * a[..., None]
            tuval = tuval * (1 - kenar[..., None] * 0.25) + renkk * 0.7 * kenar[..., None] * 0.25
    # kâğıt dokusu
    if tarz != "sade":
        kag = gurultu(W, H, 2 * S, 999) * 0.06 + gurultu(W, H, 40 * S, 998) * 0.04
        tuval = tuval * (0.95 + kag[..., None])
    img = Image.fromarray((np.clip(tuval, 0, 1) * 255).astype(np.uint8)).resize((sahne.w, sahne.h), Image.LANCZOS)
    img.save(os.path.join(OUT, dosya))

KEDI = renk(0.55, 0.55, 0.58); KEDI_IC = renk(0.93, 0.70, 0.68); GOZ = renk(0.25, 0.28, 0.25)
UCURTMA = renk(0.88, 0.38, 0.33); UCURTMA2 = renk(0.98, 0.80, 0.35); KUS = renk(0.35, 0.36, 0.40)

def kedi_sahnesi():  # çocuk odası küçük tablosu: çocuğun kedi resmi
    s = Sahne(290, 400)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.72 * W, 0.06 * H, 0.94 * W, 0.06 * H + 0.22 * W], fill=255), GUNES)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.8, 0.04, 0.2, 0.7), TEPE_ON)
    def govde(d, W, H):
        d.ellipse([0.24 * W, 0.5 * H, 0.76 * W, 0.86 * H], fill=255)
        d.ellipse([0.3 * W, 0.27 * H, 0.7 * W, 0.27 * H + 0.4 * W], fill=255)
        d.polygon([(0.32 * W, 0.36 * H), (0.34 * W, 0.2 * H), (0.46 * W, 0.29 * H)], fill=255)
        d.polygon([(0.68 * W, 0.36 * H), (0.66 * W, 0.2 * H), (0.54 * W, 0.29 * H)], fill=255)
        for i in range(14):  # kuyruk
            t = i / 13; x = 0.74 + 0.12 * math.sin(t * 2.2); y = 0.82 - 0.3 * t
            d.ellipse([(x - 0.035) * W, y * H - 0.035 * W, (x + 0.035) * W, y * H + 0.035 * W], fill=255)
    s.ekle(govde, KEDI)
    s.ekle(lambda d, W, H: (d.polygon([(0.355 * W, 0.33 * H), (0.36 * W, 0.24 * H), (0.43 * W, 0.295 * H)], fill=255), d.polygon([(0.645 * W, 0.33 * H), (0.64 * W, 0.24 * H), (0.57 * W, 0.295 * H)], fill=255)), KEDI_IC)
    s.ekle(lambda d, W, H: (d.ellipse([0.39 * W, 0.37 * H, 0.45 * W, 0.37 * H + 0.06 * W], fill=255), d.ellipse([0.55 * W, 0.37 * H, 0.61 * W, 0.37 * H + 0.06 * W], fill=255)), GOZ)
    s.ekle(lambda d, W, H: d.polygon([(0.47 * W, 0.43 * H), (0.53 * W, 0.43 * H), (0.5 * W, 0.455 * H)], fill=255), KEDI_IC)
    def kalp(d, W, H):
        cx, cy, r = 0.2 * W, 0.16 * H, 0.06 * W
        d.ellipse([cx - 2 * r, cy - r, cx, cy + r], fill=255); d.ellipse([cx, cy - r, cx + 2 * r, cy + r], fill=255)
        d.polygon([(cx - 1.95 * r, cy + 0.3 * r), (cx + 1.95 * r, cy + 0.3 * r), (cx, cy + 2.4 * r)], fill=255)
    s.ekle(kalp, CICEK[0])
    return s

def ucurtma_sahnesi():  # çocuk odası penceresi: ağaç, uçurtma, kuşlar
    s = Sahne(600, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.24, 0.2, 0.08), BULUT)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.6, 0.08, 0.6, 1.1), UZAK)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.7, 0.06, 0.1, 0.8), TEPE_ARKA)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.78 * H, W, H], fill=255), TEPE_ON)
    agac(s, 0.8, 0.86, 0.62)
    def ip(d, W, H):
        for i in range(40):
            t = i / 39; x = 0.52 - 0.12 * t + 0.03 * math.sin(t * 9); y = 0.33 + 0.4 * t
            d.ellipse([x * W - 2 * S, y * H - 2 * S, x * W + 2 * S, y * H + 2 * S], fill=255)
    s.ekle(ip, KUS)
    s.ekle(lambda d, W, H: d.polygon([(0.52 * W, 0.12 * H), (0.62 * W, 0.22 * H), (0.52 * W, 0.34 * H), (0.42 * W, 0.22 * H)], fill=255), UCURTMA)
    s.ekle(lambda d, W, H: d.polygon([(0.52 * W, 0.12 * H), (0.62 * W, 0.22 * H), (0.52 * W, 0.22 * H)], fill=255), UCURTMA2)
    s.ekle(lambda d, W, H: d.polygon([(0.42 * W, 0.22 * H), (0.52 * W, 0.34 * H), (0.52 * W, 0.22 * H)], fill=255), UCURTMA2)
    def kuslar(d, W, H):
        for (x, y, k) in [(0.72, 0.12, 1), (0.8, 0.17, 0.8), (0.12, 0.4, 0.7)]:
            for yon in (-1, 1):
                for i in range(12):
                    t = i / 11; px = x + yon * 0.035 * k * t; py = y - 0.02 * k * math.sin(t * math.pi)
                    d.ellipse([px * W - 2.5 * S, py * H - 2.5 * S, px * W + 2.5 * S, py * H + 2.5 * S], fill=255)
    s.ekle(kuslar, KUS)
    return s

if len(sys.argv) > 2 and sys.argv[2] == "son":
    ciz(tablo_sahnesi(), "pastel", "Tablo_Salon.png")
    ciz(pencere_sahnesi(), "pastel", "Pencere_Salon.png")
    ciz(kedi_sahnesi(), "pastel", "Tablo_Cocuk.png")
    ciz(ucurtma_sahnesi(), "pastel", "Pencere_Cocuk.png")
    print("son"); sys.exit(0)

for tarz in ("pastel", "sade", "suluboya"):
    ciz(tablo_sahnesi(), tarz, f"Tablo_{tarz}.png")
    ciz(pencere_sahnesi(), tarz, f"Pencere_{tarz}.png")
print("tamam")
