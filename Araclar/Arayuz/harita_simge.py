"""Harita simgeleri (2026-12-14, kullanıcı isteği: yıldızlar 3B ve belirgin; bonus seviyeler özel görünsün).
  Simgeler/yildiz3B.png : parlak altın 3B yıldız (renkli; kazanılmamışta Image.color ile soluklaşır).
  Simgeler/fiyonk.png   : hediye kutusu fiyonku (iki ilmek + düğüm), beyaz-gri tonlarda, boyanır.
Kullanım: python -I Araclar/Arayuz/harita_simge.py  (çıktı Assets/_Oyun/Arayuz/Doku/Simgeler)"""
import math, os
from PIL import Image, ImageDraw, ImageFilter

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Oyun", "Arayuz", "Doku", "Simgeler")
S = 4; N = 256; W = N * S

def gri(v, a=255):
    v = int(max(0, min(1, v)) * 255); return (v, v, v, a)

def yildiz():
    """Parlak altın 3B yıldız (2026-12-14, kullanıcı isteği: oyundaki tüm yıldızlar 3B ve parlak). Renkli çizilir
    (boyama beyazdan parlak olamaz): kollar iki yüzlü (açık/koyu altın), koyu kenar, üst kolda beyaz parlama, sol üstte ışıltı,
    altta yumuşak gölge. Kazanılmamış yıldız Image.color ile soluklaştırılır."""
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    cx, cy = W / 2, W / 2 - 6 * S
    R, r = W * 0.44, W * 0.20
    uc, ic = [], []
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        uc.append((cx + R * math.cos(a), cy + R * math.sin(a)))
        b = a + math.pi / 5
        ic.append((cx + r * math.cos(b), cy + r * math.sin(b)))
    poly = []
    for k in range(5): poly += [uc[k], ic[k]]
    g = Image.new("RGBA", (W, W), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.polygon([(x, y + 14 * S) for x, y in poly], fill=(70, 40, 10, 120))
    g = g.filter(ImageFilter.GaussianBlur(7 * S)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    kenar = [(cx + (x - cx) * 1.07, cy + (y - cy) * 1.07) for x, y in poly]
    d.polygon(kenar, fill=(176, 104, 22, 255))
    merkez = (cx, cy + 2 * S)
    def karis(c1, c2, t): return tuple(int(c1[i] + (c2[i] - c1[i]) * t) for i in range(3)) + (255,)
    acik_a, acik_b = (255, 214, 92), (255, 238, 150)
    koyu_a, koyu_b = (232, 160, 40), (250, 192, 64)
    for k in range(5):
        sol = ic[k - 1]; sag = ic[k]
        a = -math.pi / 2 + k * 2 * math.pi / 5
        isik = 0.5 + 0.5 * math.cos(a - (-math.pi * 0.75))
        d.polygon([merkez, sol, uc[k]], fill=karis(acik_a, acik_b, isik))
        d.polygon([merkez, uc[k], sag], fill=karis(koyu_a, koyu_b, isik))
    # parlama: üst kolun ve sol üst kolun açık yüzünde ince beyaz şerit
    p = Image.new("RGBA", (W, W), (0, 0, 0, 0)); pd = ImageDraw.Draw(p)
    for k in (0, 4):
        sol = ic[k - 1]; u = uc[k]
        a1 = (merkez[0] * 0.55 + sol[0] * 0.45, merkez[1] * 0.55 + sol[1] * 0.45)
        b1 = (u[0] * 0.88 + merkez[0] * 0.12, u[1] * 0.88 + merkez[1] * 0.12)
        c1 = (sol[0] * 0.7 + u[0] * 0.3, sol[1] * 0.7 + u[1] * 0.3)
        pd.polygon([a1, b1, c1], fill=(255, 255, 255, 150))
    p = p.filter(ImageFilter.GaussianBlur(2 * S)); im.alpha_composite(p)
    # ışıltı: sol üstte dört köşeli küçük parıltı
    lx, ly, L = cx - R * 0.48, cy - R * 0.38, W * 0.07
    pd2 = ImageDraw.Draw(im)
    pd2.polygon([(lx, ly - L), (lx + L * 0.22, ly), (lx, ly + L), (lx - L * 0.22, ly)], fill=(255, 255, 240, 235))
    pd2.polygon([(lx - L, ly), (lx, ly + L * 0.22), (lx + L, ly), (lx, ly - L * 0.22)], fill=(255, 255, 240, 235))
    return im.resize((N, N), Image.LANCZOS)

def fiyonk():
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    g = Image.new("RGBA", (W, W), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    d = ImageDraw.Draw(im)
    cx, cy = W / 2, W * 0.55
    def ilmek(yon, dd, renk, iç):
        x0 = cx + yon * W * 0.06; x1 = cx + yon * W * 0.44
        kutu = [min(x0, x1), cy - W * 0.30, max(x0, x1), cy + W * 0.12]
        dd.ellipse(kutu, fill=renk)
        if iç:
            ix0 = cx + yon * W * 0.17; ix1 = cx + yon * W * 0.31
            dd.ellipse([min(ix0, ix1), cy - W * 0.15, max(ix0, ix1), cy - W * 0.03], fill=gri(0.72))
    for yon in (-1, 1): ilmek(yon, gd, (0, 0, 0, 100), False)
    g = g.transform(g.size, Image.AFFINE, (1, 0, 0, 0, 1, -10 * S)).filter(ImageFilter.GaussianBlur(6 * S)); im.alpha_composite(g)
    for yon in (-1, 1): ilmek(yon, d, gri(0.92), True)
    # kurdele uçları
    for yon in (-1, 1):
        d.polygon([(cx, cy), (cx + yon * W * 0.10, cy + W * 0.38), (cx + yon * W * 0.22, cy + W * 0.34)], fill=gri(0.80))
    # düğüm
    d.rounded_rectangle([cx - W * 0.09, cy - W * 0.13, cx + W * 0.09, cy + W * 0.07], radius=W * 0.04, fill=gri(1.0))
    return im.resize((N, N), Image.LANCZOS)

os.makedirs(KOK, exist_ok=True)
yildiz().save(os.path.join(KOK, "yildiz3B.png"))
fiyonk().save(os.path.join(KOK, "fiyonk.png"))
print("tamam")
