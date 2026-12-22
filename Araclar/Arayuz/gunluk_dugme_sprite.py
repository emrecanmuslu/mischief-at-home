"""Günlük düğmesi (tur 13 · A Fiyonklu kutu) parçaları: krem gövde, kapak, fiyonk, hale halkası, keçe kırıntısı.
Ölçüler taslağın SVG'sinden (viewBox 100), 4 kat çözünürlük. Çıktı: Assets/_Oyun/Arayuz/Doku/Simgeler/gunluk_*.png
Çalıştır: python -I Araclar/Arayuz/gunluk_dugme_sprite.py"""
import math, os, sys
from PIL import Image, ImageDraw, ImageFilter
K = 4
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', '_Oyun', 'Arayuz', 'Doku', 'Simgeler')
def hx(h, a=255):
    h = h.lstrip('#'); return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)
DIKIS = (150, 105, 75, 153)

def dikis(d, x0, y0, x1, y1, r, en=2.0):
    # kesik çizgili yuvarlak dikdörtgen (5 dolu, 4 boş birim)
    yol = []
    def yay(cx, cy, a0, a1):
        for i in range(13):
            a = math.radians(a0 + (a1 - a0) * i / 12); yol.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    yay(x1 - r, y0 + r, -90, 0); yay(x1 - r, y1 - r, 0, 90); yay(x0 + r, y1 - r, 90, 180); yay(x0 + r, y0 + r, 180, 270); yol.append(yol[0])
    kesik(d, yol, en)

def kesik(d, yol, en, dolu=5.0, bos=4.0):
    t = 0.0; ciz = True; kalan = dolu
    for (ax, ay), (bx, by) in zip(yol, yol[1:]):
        L = math.hypot(bx - ax, by - ay); s = 0.0
        while s < L:
            adim = min(kalan, L - s)
            p = (ax + (bx - ax) * s / L, ay + (by - ay) * s / L); q = (ax + (bx - ax) * (s + adim) / L, ay + (by - ay) * (s + adim) / L)
            if ciz: d.line([(p[0] * K, p[1] * K), (q[0] * K, q[1] * K)], fill=DIKIS, width=int(en * K))
            s += adim; kalan -= adim
            if kalan <= 1e-6: ciz = not ciz; kalan = dolu if ciz else bos

def golgeli(im, dy=2.5, blur=1.6, op=0.3):
    a = im.split()[3]
    g = Image.new('RGBA', im.size, (70, 40, 15, 0)); g.putalpha(a.point(lambda v: int(v * op)))
    g = g.filter(ImageFilter.GaussianBlur(blur * K))
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(g, (0, int(dy * K))); out.alpha_composite(im)
    return out

def tuval(w, h): return Image.new('RGBA', (int(w * K), int(h * K)), (0, 0, 0, 0))

def kaydet(im, ad):
    im.save(os.path.join(OUT, ad + '.png')); print(ad, im.size)

# gövde: rect 62x40 rx7, kurdele 10, iç dikiş (svg x19 y50) -> 8 birim pay (gölge)
P = 4
im = tuval(62 + 2 * P, 40 + 2 * P + 3); d = ImageDraw.Draw(im)
d.rounded_rectangle([P * K, P * K, (P + 62) * K, (P + 40) * K], 7 * K, fill=hx('fbf3e4'))
d.rectangle([(P + 26) * K, P * K, (P + 36) * K, (P + 40) * K], fill=hx('c8604a'))
dikis(d, P + 5, P + 5, P + 57, P + 35, 4)
kaydet(golgeli(im), 'gunluk_govde')
# kapak: rect 74x16 rx6, kurdele 10 (#b3503d), yatay dikiş
im = tuval(74 + 2 * P, 16 + 2 * P + 3); d = ImageDraw.Draw(im)
d.rounded_rectangle([P * K, P * K, (P + 74) * K, (P + 16) * K], 6 * K, fill=hx('f0e2c8'))
d.rectangle([(P + 32) * K, P * K, (P + 42) * K, (P + 16) * K], fill=hx('b3503d'))
kesik(d, [(P + 5, P + 8), (P + 69, P + 8)], 1.6)
kaydet(golgeli(im), 'gunluk_kapak')
# fiyonk: iki eğik elips (12x8, ±28°), iç gölge elipsleri, ortada düğüm (r6). svg bölgesi x24..76, y17..41
def elips(im, cx, cy, rx, ry, aci, renk):
    L = tuval(100, 100); dl = ImageDraw.Draw(L)
    dl.ellipse([(cx - rx) * K, (cy - ry) * K, (cx + rx) * K, (cy + ry) * K], fill=renk)
    L = L.rotate(-aci, center=(cx * K, cy * K), resample=Image.BICUBIC)
    im.alpha_composite(L)
f = tuval(100, 100)
elips(f, 38, 28, 12, 8, -28, hx('c8604a')); elips(f, 62, 28, 12, 8, 28, hx('c8604a'))
elips(f, 39, 29, 5.5, 3.4, -28, hx('9e4636')); elips(f, 61, 29, 5.5, 3.4, 28, hx('9e4636'))
ImageDraw.Draw(f).ellipse([44 * K, 28 * K, 56 * K, 40 * K], fill=hx('b3503d'))
f = golgeli(f).crop((22 * K, 14 * K, 78 * K, 46 * K))
kaydet(f, 'gunluk_fiyonk')
# hale: beyaz halka (renk Unity'de krem), 84 birim çap, 3 birim kalın
im = tuval(90, 90); ImageDraw.Draw(im).ellipse([3 * K, 3 * K, 87 * K, 87 * K], outline=(255, 255, 255, 255), width=3 * K)
kaydet(im, 'gunluk_hale')
# keçe kırıntısı: düzensiz damla (beyaz; renk Unity'de)
im = tuval(22, 22); d = ImageDraw.Draw(im)
pts = []
for i in range(24):
    a = 2 * math.pi * i / 24; r = 8.5 + 1.6 * math.sin(3 * a + 0.7) + 0.9 * math.cos(5 * a)
    pts.append(((11 + r * math.cos(a)) * K, (11 + r * 0.82 * math.sin(a)) * K))
d.polygon(pts, fill=(255, 255, 255, 255))
kaydet(im, 'gunluk_kirinti')
