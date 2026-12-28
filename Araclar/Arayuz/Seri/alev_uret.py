# Galibiyet serisi alev sprite'ları (2026-12-28): Alev.dc.html'deki SVG yollarından beyaz (sonradan renklenen) katmanlar.
# Çıktı: Assets/_Oyun/Resources/Arayuz/Seri/*.png  — dış, orta, iç alev; çatlak; kesik halka; dolu halka; daire.
import os, re, sys, math
from PIL import Image, ImageDraw

KOK = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
CIKTI = os.path.join(KOK, 'Assets', '_Oyun', 'Resources', 'Arayuz', 'Seri')
os.makedirs(CIKTI, exist_ok=True)
SS = 4  # süper örnekleme

DIS = "M50 5 C58 30 85 45 85 78 C85 100 69 115 50 115 C31 115 15 100 15 80 C15 62 26 52 32 42 C35 55 42 62 50 62 C46 45 44 25 50 5 Z"
ORTA = "M50 35 C55 52 72 62 72 84 C72 100 62 110 50 110 C38 110 28 101 28 88 C28 76 36 70 40 62 C42 72 46 76 50 76 C48 64 47 50 50 35 Z"
IC = "M50 62 C54 74 62 80 62 92 C62 102 57 108 50 108 C43 108 38 102 38 94 C38 86 44 82 46 76 C48 82 50 84 50 84 C49 76 48 70 50 62 Z"

def yol_noktalari(d, n=40):
    t = re.findall(r'[MCLZ]|-?\d+(?:\.\d+)?', d)
    i = 0; p = []; cur = (0, 0); cmd = None
    while i < len(t):
        if t[i] in 'MCLZ': cmd = t[i]; i += 1
        if cmd == 'M': cur = (float(t[i]), float(t[i+1])); p.append(cur); i += 2
        elif cmd == 'L': cur = (float(t[i]), float(t[i+1])); p.append(cur); i += 2
        elif cmd == 'C':
            c1 = (float(t[i]), float(t[i+1])); c2 = (float(t[i+2]), float(t[i+3])); e = (float(t[i+4]), float(t[i+5])); i += 6
            for k in range(1, n + 1):
                s = k / n; a = (1-s)**3; b = 3*(1-s)**2*s; c = 3*(1-s)*s*s; dd = s**3
                p.append((a*cur[0]+b*c1[0]+c*c2[0]+dd*e[0], a*cur[1]+b*c1[1]+c*c2[1]+dd*e[1]))
            cur = e
        elif cmd == 'Z': pass
    return p

def alev(d, ad, gen=200, boy=240):
    # viewBox 0 0 100 120 → gen x boy piksel (taban altta: pivot alt orta)
    W, H = gen * SS, boy * SS
    im = Image.new('L', (W, H), 0); dr = ImageDraw.Draw(im)
    sx, sy = W / 100.0, H / 120.0
    dr.polygon([(x * sx, y * sy) for x, y in yol_noktalari(d)], fill=255)
    im = im.resize((gen, boy), Image.LANCZOS)
    out = Image.new('RGBA', (gen, boy), (255, 255, 255, 0)); out.putalpha(im)
    out.save(os.path.join(CIKTI, ad + '.png'))

def catlak(ad, gen=200, boy=240):
    # Kaza.dc.html: M10 9 L13 13 L11 15 L14 19 (24'lük kutu, alev yolu 7..17 x 2..20) → alevin 100x120 kutusuna
    W, H = gen * SS, boy * SS
    im = Image.new('L', (W, H), 0); dr = ImageDraw.Draw(im)
    def c(x, y):  # 24'lük alev kutusu (x 7..17, y 2..20) → 100x120 (x 15..85, y 5..115)
        return ((15 + (x - 7) / 10.0 * 70) / 100.0 * W, (5 + (y - 2) / 18.0 * 110) / 120.0 * H)
    pts = [c(10, 9), c(13, 13), c(11, 15), c(14, 19)]
    dr.line(pts, fill=255, width=int(7 * SS), joint='curve')
    for q in (pts[0], pts[-1]): r = 3.5 * SS; dr.ellipse([q[0]-r, q[1]-r, q[0]+r, q[1]+r], fill=255)
    im = im.resize((gen, boy), Image.LANCZOS)
    out = Image.new('RGBA', (gen, boy), (255, 255, 255, 0)); out.putalpha(im)
    out.save(os.path.join(CIKTI, ad + '.png'))

def halka(ad, n=256, kalinlik=0.05, kesik=None):
    W = n * SS
    im = Image.new('L', (W, W), 0); dr = ImageDraw.Draw(im)
    r = W * 0.5 - 2 * SS; k = kalinlik * W
    if kesik is None:
        dr.ellipse([W/2-r, W/2-r, W/2+r, W/2+r], fill=255); dr.ellipse([W/2-r+k, W/2-r+k, W/2+r-k, W/2+r-k], fill=0)
    else:
        adet, oran = kesik
        for i in range(adet):
            a0 = 360.0 * i / adet; a1 = a0 + 360.0 / adet * oran
            dr.arc([W/2-r, W/2-r, W/2+r, W/2+r], a0, a1, fill=255, width=int(k))
    im = im.resize((n, n), Image.LANCZOS)
    out = Image.new('RGBA', (n, n), (255, 255, 255, 0)); out.putalpha(im)
    out.save(os.path.join(CIKTI, ad + '.png'))

def daire(ad, n=128):
    W = n * SS
    im = Image.new('L', (W, W), 0); ImageDraw.Draw(im).ellipse([SS, SS, W - SS, W - SS], fill=255)
    im = im.resize((n, n), Image.LANCZOS)
    out = Image.new('RGBA', (n, n), (255, 255, 255, 0)); out.putalpha(im)
    out.save(os.path.join(CIKTI, ad + '.png'))

alev(DIS, 'alev_dis'); alev(ORTA, 'alev_orta'); alev(IC, 'alev_ic'); catlak('alev_catlak')
halka('halka_kesik', kalinlik=0.035, kesik=(28, 0.55)); halka('halka_dolu', kalinlik=0.14); daire('daire')
print('tamam ->', CIKTI)
