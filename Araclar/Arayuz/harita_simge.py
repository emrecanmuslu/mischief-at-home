"""Harita simgeleri (2026-12-14, kullanıcı isteği: yıldızlar 3B ve belirgin; bonus seviyeler özel görünsün).
  Simgeler/yildiz3B.png : yüzeyli (fasetli) 3B yıldız; her kol iki üçgen (sol açık, sağ koyu), koyu kenar,
                          alta düşen yumuşak gölge. Beyaz-gri tonlarda: Image.color ile boyanır (sarı / sönük).
  Simgeler/fiyonk.png   : hediye kutusu fiyonku (iki ilmek + düğüm), beyaz-gri tonlarda, boyanır.
Kullanım: python -I Araclar/Arayuz/harita_simge.py  (çıktı Assets/_Oyun/Arayuz/Doku/Simgeler)"""
import math, os
from PIL import Image, ImageDraw, ImageFilter

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "_Oyun", "Arayuz", "Doku", "Simgeler")
S = 4; N = 256; W = N * S

def gri(v, a=255):
    v = int(max(0, min(1, v)) * 255); return (v, v, v, a)

def yildiz():
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    cx, cy = W / 2, W / 2 - 6 * S
    R, r = W * 0.44, W * 0.19
    uc, ic = [], []
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        uc.append((cx + R * math.cos(a), cy + R * math.sin(a)))
        b = a + math.pi / 5
        ic.append((cx + r * math.cos(b), cy + r * math.sin(b)))
    poly = []
    for k in range(5): poly += [uc[k], ic[k]]
    # gölge
    g = Image.new("RGBA", (W, W), (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.polygon([(x, y + 14 * S) for x, y in poly], fill=(0, 0, 0, 110))
    g = g.filter(ImageFilter.GaussianBlur(7 * S)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # kenar (biraz büyük koyu yıldız)
    kenar = [(cx + (x - cx) * 1.06, cy + (y - cy) * 1.06) for x, y in poly]
    d.polygon(kenar, fill=gri(0.62))
    # yüzeyler: her uç için iki üçgen (merkez, uç, iç köşe)
    merkez = (cx, cy + 2 * S)
    for k in range(5):
        sol = ic[k - 1]; sag = ic[k]
        # ışık sol üstten: uçların açısına göre ton
        a = -math.pi / 2 + k * 2 * math.pi / 5
        isik = 0.5 + 0.5 * math.cos(a - (-math.pi * 0.75))
        d.polygon([merkez, sol, uc[k]], fill=gri(0.90 + 0.10 * isik))
        d.polygon([merkez, uc[k], sag], fill=gri(0.74 + 0.12 * isik))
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
