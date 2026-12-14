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
