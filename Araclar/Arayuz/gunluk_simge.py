"""Günlük hediye / sandık / dükkân simgeleri (2026-12-14, kullanıcı kararı: 7 günlük takvim, yıldız sandığı, ipucu paketleri).
  Simgeler/takvim.png : duvar takvimi (iki halka, üst şerit, ızgara), beyaz-gri tonlarda (Image.color ile boyanır).
  Simgeler/sandik.png : ahşap hazine sandığı, renkli 3B (altın kilit, metal kuşaklar, gölge).
  Simgeler/tik.png    : kalın onay işareti, beyaz (boyanır).
Kullanım: python -I Araclar/Arayuz/gunluk_simge.py  (çıktı Assets/_Oyun/Arayuz/Doku/Simgeler)"""
import os
from PIL import Image, ImageDraw, ImageFilter

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Oyun", "Arayuz", "Doku", "Simgeler")
S = 4; N = 256; W = N * S


def takvim():
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    x0, y0, x1, y1 = W * 0.12, W * 0.18, W * 0.88, W * 0.88
    d.rounded_rectangle([x0, y0, x1, y1], radius=W * 0.09, fill=(255, 255, 255, 255))
    # üst şerit (koyu gri: boyanınca rengin koyusu olur)
    d.rounded_rectangle([x0, y0, x1, y0 + W * 0.2], radius=W * 0.09, fill=(200, 200, 200, 255))
    d.rectangle([x0, y0 + W * 0.1, x1, y0 + W * 0.2], fill=(200, 200, 200, 255))
    # halkalar
    for hx in (0.33, 0.67):
        d.rounded_rectangle([W * hx - W * 0.045, W * 0.08, W * hx + W * 0.045, W * 0.3], radius=W * 0.04, fill=(150, 150, 150, 255))
    # ızgara: 3x3 kare, biri dolu (bugün)
    gx0, gy0 = x0 + W * 0.1, y0 + W * 0.28
    a = W * 0.14; ar = W * 0.06
    for r in range(3):
        for c in range(3):
            px, py = gx0 + c * (a + ar), gy0 + r * (a * 0.85 + ar * 0.6)
            dolu = (r, c) == (1, 1)
            d.rounded_rectangle([px, py, px + a, py + a * 0.85], radius=W * 0.025, fill=(120, 120, 120, 255) if dolu else (215, 215, 215, 255))
    return im.resize((N, N), Image.LANCZOS)


def sandik():
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    g = Image.new("RGBA", (W, W), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.ellipse([W * 0.14, W * 0.80, W * 0.86, W * 0.94], fill=(70, 40, 10, 130))
    g = g.filter(ImageFilter.GaussianBlur(6 * S)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    kx0, kx1 = W * 0.12, W * 0.88
    # gövde
    d.rounded_rectangle([kx0, W * 0.46, kx1, W * 0.86], radius=W * 0.05, fill=(122, 70, 36, 255))
    d.rounded_rectangle([kx0 + W * 0.03, W * 0.49, kx1 - W * 0.03, W * 0.83], radius=W * 0.04, fill=(170, 102, 52, 255))
    for i in range(3):  # tahta çizgileri
        y = W * (0.58 + i * 0.08)
        d.line([kx0 + W * 0.05, y, kx1 - W * 0.05, y], fill=(140, 82, 40, 255), width=int(W * 0.012))
    # kapak (kubbe)
    d.rounded_rectangle([kx0 - W * 0.02, W * 0.24, kx1 + W * 0.02, W * 0.5], radius=W * 0.13, fill=(122, 70, 36, 255))
    d.rounded_rectangle([kx0 + W * 0.01, W * 0.27, kx1 - W * 0.01, W * 0.47], radius=W * 0.11, fill=(190, 116, 60, 255))
    d.rounded_rectangle([kx0 + W * 0.06, W * 0.29, kx1 - W * 0.2, W * 0.34], radius=W * 0.03, fill=(222, 150, 92, 255))  # parlama
    # metal kuşaklar
    for kx in (0.27, 0.73):
        cx = W * kx
        d.rectangle([cx - W * 0.04, W * 0.25, cx + W * 0.04, W * 0.86], fill=(232, 168, 52, 255))
        d.rectangle([cx - W * 0.04, W * 0.25, cx - W * 0.015, W * 0.86], fill=(252, 206, 98, 255))
    # kilit
    d.rounded_rectangle([W * 0.42, W * 0.42, W * 0.58, W * 0.62], radius=W * 0.03, fill=(176, 104, 22, 255))
    d.rounded_rectangle([W * 0.435, W * 0.435, W * 0.565, W * 0.605], radius=W * 0.025, fill=(250, 196, 70, 255))
    d.ellipse([W * 0.48, W * 0.49, W * 0.52, W * 0.53], fill=(110, 60, 20, 255))
    d.polygon([(W * 0.49, W * 0.52), (W * 0.51, W * 0.52), (W * 0.515, W * 0.57), (W * 0.485, W * 0.57)], fill=(110, 60, 20, 255))
    # ışıltı
    lx, ly, L = W * 0.8, W * 0.2, W * 0.07
    d.polygon([(lx, ly - L), (lx + L * 0.22, ly), (lx, ly + L), (lx - L * 0.22, ly)], fill=(255, 255, 240, 235))
    d.polygon([(lx - L, ly), (lx, ly + L * 0.22), (lx + L, ly), (lx, ly - L * 0.22)], fill=(255, 255, 240, 235))
    return im.resize((N, N), Image.LANCZOS)


def tik():
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(W * 0.18, W * 0.52), (W * 0.42, W * 0.76), (W * 0.84, W * 0.26)], fill=(255, 255, 255, 255), width=int(W * 0.15), joint="curve")
    for x, y in ((W * 0.18, W * 0.52), (W * 0.84, W * 0.26)):
        r = W * 0.075; d.ellipse([x - r, y - r, x + r, y + r], fill=(255, 255, 255, 255))
    return im.resize((N, N), Image.LANCZOS)


if __name__ == "__main__":
    for ad, f in (("takvim", takvim), ("sandik", sandik), ("tik", tik)):
        f().save(os.path.join(KOK, ad + ".png"))
    print("tamam")


# ---- Kutu açılışı parçaları (2026-12-14, kullanıcı seçimi tur7 · A "Dokun, sars, patlat"): gövde ve kapak ayrı (kapak uçar)
def _dikis(d, kutu, r, renk, kal):
    x0, y0, x1, y1 = kutu; adim = kal * 3.2; uz = kal * 1.8
    # yalnız yatay kenarlara kısa çizgiler (keçe dikişi)
    x = x0 + r
    while x < x1 - r:
        d.line([x, y0, x + uz, y0], fill=renk, width=int(kal)); d.line([x, y1, x + uz, y1], fill=renk, width=int(kal)); x += adim


def sandik_govde():
    w, h = 400 * S // 2, 220 * S // 2
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, w, h], radius=h * 0.16, fill=(122, 70, 36, 255))
    d.rounded_rectangle([w * 0.03, h * 0.05, w * 0.97, h * 0.9], radius=h * 0.13, fill=(170, 102, 52, 255))
    for i in range(3):
        y = h * (0.3 + i * 0.2); d.line([w * 0.06, y, w * 0.94, y], fill=(140, 82, 40, 255), width=int(h * 0.025))
    _dikis(d, (w * 0.07, h * 0.12, w * 0.93, h * 0.82), h * 0.05, (240, 205, 160, 200), h * 0.022)
    for kx in (0.24, 0.76):
        cx = w * kx; d.rectangle([cx - w * 0.05, 0, cx + w * 0.05, h * 0.93], fill=(232, 168, 52, 255)); d.rectangle([cx - w * 0.05, 0, cx - w * 0.02, h * 0.93], fill=(252, 206, 98, 255))
    # kilit (gövdenin üst ortasında)
    d.rounded_rectangle([w * 0.42, 0, w * 0.58, h * 0.42], radius=h * 0.06, fill=(176, 104, 22, 255))
    d.rounded_rectangle([w * 0.435, h * 0.02, w * 0.565, h * 0.39], radius=h * 0.05, fill=(250, 196, 70, 255))
    d.ellipse([w * 0.48, h * 0.1, w * 0.52, h * 0.18], fill=(110, 60, 20, 255)); d.rectangle([w * 0.49, h * 0.15, w * 0.51, h * 0.3], fill=(110, 60, 20, 255))
    return im.resize((400, 220), Image.LANCZOS)


def sandik_kapak():
    w, h = 420 * S // 2, 170 * S // 2
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, w, h], radius=h * 0.6, fill=(122, 70, 36, 255))
    d.rectangle([0, h * 0.5, w, h], fill=(122, 70, 36, 255))
    d.rounded_rectangle([w * 0.025, h * 0.06, w * 0.975, h * 0.9], radius=h * 0.5, fill=(190, 116, 60, 255))
    d.rounded_rectangle([w * 0.1, h * 0.14, w * 0.6, h * 0.3], radius=h * 0.08, fill=(222, 150, 92, 255))
    for kx in (0.25, 0.75):
        cx = w * kx; d.rectangle([cx - w * 0.048, h * 0.02, cx + w * 0.048, h], fill=(232, 168, 52, 255)); d.rectangle([cx - w * 0.048, h * 0.02, cx - w * 0.02, h], fill=(252, 206, 98, 255))
    return im.resize((420, 170), Image.LANCZOS)


def hediye_govde():
    w, h = 380 * S // 2, 240 * S // 2
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, w, h], radius=h * 0.12, fill=(196, 140, 42, 255))
    d.rounded_rectangle([w * 0.03, h * 0.04, w * 0.97, h * 0.9], radius=h * 0.1, fill=(232, 172, 64, 255))
    _dikis(d, (w * 0.06, h * 0.1, w * 0.94, h * 0.84), h * 0.05, (255, 240, 200, 220), h * 0.02)
    d.rectangle([w * 0.44, 0, w * 0.56, h], fill=(200, 76, 60, 255)); d.rectangle([w * 0.44, 0, w * 0.47, h], fill=(226, 112, 92, 255))
    return im.resize((380, 240), Image.LANCZOS)


def hediye_kapak():
    w, h = 420 * S // 2, 200 * S // 2
    im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    ky = h * 0.5
    d.rounded_rectangle([0, ky, w, h], radius=h * 0.12, fill=(196, 140, 42, 255))
    d.rounded_rectangle([w * 0.02, ky + h * 0.04, w * 0.98, h * 0.94], radius=h * 0.1, fill=(240, 184, 76, 255))
    d.rectangle([w * 0.44, ky, w * 0.56, h], fill=(200, 76, 60, 255))
    # fiyonk: iki eğik ilmek (içi gölgeli) + düğüm
    for s_ in (-1, 1):
        L = Image.new("RGBA", (w, h), (0, 0, 0, 0)); ld = ImageDraw.Draw(L)
        cx, cy = w * 0.5 + s_ * w * 0.15, ky - h * 0.14
        ld.ellipse([cx - w * 0.16, cy - h * 0.16, cx + w * 0.16, cy + h * 0.16], fill=(176, 58, 46, 255))
        ld.ellipse([cx - w * 0.1 + s_ * w * 0.02, cy - h * 0.1, cx + w * 0.08 + s_ * w * 0.02, cy + h * 0.1], fill=(132, 40, 32, 255))
        ld.ellipse([cx - w * 0.13, cy - h * 0.18, cx + w * 0.02, cy - h * 0.1], fill=(222, 110, 92, 255))
        L = L.rotate(s_ * 18, center=(w * 0.5, ky), resample=Image.BICUBIC)
        im.alpha_composite(L)
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([w * 0.44, ky - h * 0.13, w * 0.56, ky + h * 0.08], radius=h * 0.05, fill=(200, 76, 60, 255))
    return im.resize((420, 200), Image.LANCZOS)


def isin():
    import math
    n = 512 * S // 2
    im = Image.new("L", (n, n), 0); d = ImageDraw.Draw(im)
    c = n / 2
    for k in range(16):
        a0 = k * 2 * math.pi / 16; a1 = a0 + math.pi / 16 * 0.85
        d.polygon([(c, c), (c + c * 1.5 * math.cos(a0), c + c * 1.5 * math.sin(a0)), (c + c * 1.5 * math.cos(a1), c + c * 1.5 * math.sin(a1))], fill=255)
    maske = Image.new("L", (n, n), 0); md = ImageDraw.Draw(maske)
    for i in range(60):
        r = c * (1 - i / 60); v = int(255 * (i / 60) ** 0.8); md.ellipse([c - r, c - r, c + r, c + r], fill=v)
    from PIL import ImageChops
    a = ImageChops.multiply(im, maske).filter(ImageFilter.GaussianBlur(2 * S))
    out = Image.new("RGBA", (n, n), (255, 255, 255, 0)); out.putalpha(a)
    return out.resize((512, 512), Image.LANCZOS)


def parilti():
    n = 256
    im = Image.new("RGBA", (n, n), (255, 255, 255, 0)); d = ImageDraw.Draw(im)
    c = n / 2
    for i in range(80):
        r = c * (1 - i / 80); v = int(255 * (i / 80) ** 1.6); d.ellipse([c - r, c - r, c + r, c + r], fill=(255, 255, 255, v))
    return im.filter(ImageFilter.GaussianBlur(3))


if __name__ == "__main__":
    for ad, f in (("kutu_sandikGovde", sandik_govde), ("kutu_sandikKapak", sandik_kapak), ("kutu_hediyeGovde", hediye_govde),
                  ("kutu_hediyeKapak", hediye_kapak), ("isin", isin), ("parilti", parilti)):
        f().save(os.path.join(KOK, ad + ".png"))
    print("parçalar tamam")


# ---- Puan isteği kalbinin yüzü (2026-12-14, kullanıcı seçimi tur7 · Puan A "Atan kalp, duygulu yüz"): kalp.png ile aynı çerçeve
def _yuz(tur):
    S = 4; W = 256 * S
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    koyu = (70, 34, 28, 255); yanak = (255, 170, 150, 150)
    ex, ey = (96 * S, 160 * S), 118 * S
    for x in ex:  # yanaklar
        d.ellipse([x - 22 * S, ey + 26 * S, x + 22 * S, ey + 42 * S], fill=yanak)
    if tur == "mutlu":
        for x in ex:  # kapalı gülen gözler (^ ^)
            d.arc([x - 15 * S, ey - 10 * S, x + 15 * S, ey + 16 * S], 200, 340, fill=koyu, width=6 * S)
        d.chord([108 * S, 138 * S, 148 * S, 176 * S], 0, 180, fill=koyu)
        d.ellipse([118 * S, 156 * S, 138 * S, 172 * S], fill=(230, 110, 100, 255))
    else:
        dy = 6 * S if tur == "uzgun" else 0
        for x in ex:
            d.ellipse([x - 11 * S, ey - 14 * S + dy, x + 11 * S, ey + 14 * S + dy], fill=koyu)
            d.ellipse([x - 5 * S, ey - 9 * S + dy, x + 2 * S, ey - 2 * S + dy], fill=(255, 255, 255, 235))
        if tur == "uzgun":
            for x, s_ in ((ex[0], 1), (ex[1], -1)):  # düşük kaşlar
                d.line([x - 14 * S, ey - 22 * S + (s_ * 6 * S), x + 14 * S, ey - 22 * S - (s_ * 6 * S)], fill=koyu, width=5 * S)
            d.arc([110 * S, 162 * S, 146 * S, 186 * S], 200, 340, fill=koyu, width=6 * S)
        else:
            d.arc([110 * S, 140 * S, 146 * S, 168 * S], 20, 160, fill=koyu, width=6 * S)
    return im.resize((256, 256), Image.LANCZOS)

if __name__ == "__main__":
    for t in ("normal", "mutlu", "uzgun"):
        _yuz(t).save(os.path.join(KOK, "kalpYuz_" + t + ".png"))
    print("yüzler tamam")


# ---- Haftalık sıralama kupası (2026-12-14, tur8): beyaz tek renk simge (arayüzde boyanır), öbür simgelerle aynı çizgi
def kupa():
    S = 4; W = 256 * S
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    b = (255, 255, 255, 255)
    # kulplar (halka), kase, sap, kaide
    for s_ in (-1, 1):
        cx = 128 * S + s_ * 70 * S
        d.ellipse([cx - 34 * S, 58 * S, cx + 34 * S, 122 * S], outline=b, width=14 * S)
    d.chord([64 * S, -10 * S, 192 * S, 160 * S], 0, 180, fill=b)
    d.rectangle([64 * S, 40 * S, 192 * S, 76 * S], fill=b)
    d.polygon([(112 * S, 150 * S), (144 * S, 150 * S), (138 * S, 190 * S), (118 * S, 190 * S)], fill=b)
    d.rounded_rectangle([82 * S, 186 * S, 174 * S, 214 * S], radius=8 * S, fill=b)
    d.rounded_rectangle([70 * S, 210 * S, 186 * S, 232 * S], radius=8 * S, fill=b)
    # yıldız oyuğu
    import math
    pts = []
    for i in range(10):
        r = (26 if i % 2 == 0 else 11) * S; a = -math.pi / 2 + i * math.pi / 5
        pts.append((128 * S + r * math.cos(a), 98 * S + r * math.sin(a)))
    d.polygon(pts, fill=(0, 0, 0, 0))
    return im.resize((256, 256), Image.LANCZOS)

if __name__ == "__main__":
    kupa().save(os.path.join(KOK, "kupa.png")); print("kupa tamam")
