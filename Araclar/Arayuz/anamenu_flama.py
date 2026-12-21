"""Ana menü V2 "Bayraklı yay" keçe dokuları (tek atlas, 1024x1024).
Kullanım: python -I anamenu_flama.py <cikis_png>
Parçalar (piksel dikdörtgenleri SahneKurucu.AnaFlama.cs'teki Parcalar ile aynı; y üstten):
  Ip         (0,0,1024,96)    : iki çivi arası sarkan bükümlü ip (çiviler uçlarda)
  FlamaGovde (0,104,256,336)  : beyaz keçe flama (renk Image ile verilir), altı sivri
  FlamaDikis (264,104,256,336): flamanın kesik dikişi (beyaz)
  FlamaGolge (528,104,256,336): yumuşak gölge
  Igne       (792,104,80,224) : iplikli iğne (ucu aşağıda)
  YayZemin   (0,448,520,272)  : kahve keçe yarım halka + boş iğne delikleri (merkez alt kenarın ortası)
  YayIplik   (0,728,520,272)  : hardal iplik yarım halka (Image Filled Radial180 ile dolar)
"""
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

rng = np.random.default_rng(11)
W = H = 1024
SS = 4  # süper örnekleme


def gurultu(w, h, olcekler=((6, .5), (24, .3), (96, .2))):
    t = np.zeros((h, w))
    for hucre, ag in olcekler:
        g = rng.random((hucre + 2, hucre + 2))
        im = Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        t += ag * np.asarray(im) / 255.0
    return (t - t.min()) / max(1e-6, t.max() - t.min())


def kece_deger(w, h):
    g = gurultu(w, h)
    lif = gurultu(w, h, ((48, .6), (128, .4)))
    d = 0.88 + 0.10 * g - 0.10 * (lif > 0.72) + 0.06 * (lif < 0.18)
    return np.clip(d, 0, 1)


def maske_cokgen(w, h, nokta, yaricap=0):
    im = Image.new("L", (w * SS, h * SS), 0)
    dr = ImageDraw.Draw(im)
    dr.polygon([(x * SS, y * SS) for x, y in nokta], fill=255)
    if yaricap > 0:  # köşeleri yumuşat: bulanıklaştır + eşikle
        im = im.filter(ImageFilter.GaussianBlur(yaricap * SS * 0.5))
        im = im.point(lambda v: 255 if v > 127 else 0)
    return np.asarray(im.resize((w, h), Image.LANCZOS)) / 255.0


def yapistir(atlas, parca, x, y):
    atlas.alpha_composite(parca, (x, y))


def rgba(deger, alfa, renk=(1, 1, 1)):
    r = np.dstack([deger * renk[0], deger * renk[1], deger * renk[2], alfa])
    return Image.fromarray((np.clip(r, 0, 1) * 255).astype(np.uint8), "RGBA")


def kesik_yol(dr, yol, kal, dolu, bos, renk, kapali=True):
    """Çoklu çizgi boyunca kesik dikiş (yuvarlak uçlu kısa çizgiler)."""
    pts = list(yol) + ([yol[0]] if kapali else [])
    parcalar = []
    for i in range(len(pts) - 1):
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]
        L = math.hypot(x1 - x0, y1 - y0)
        parcalar.append((x0, y0, x1, y1, L))
    toplam = sum(p[4] for p in parcalar)
    s = 0.0
    adim = dolu + bos
    n = int(toplam // adim)
    adim = toplam / max(1, n)  # kapalı yolda dikiş eşit dağılsın
    dolu_o = dolu / (dolu + bos) * adim

    def nokta(u):
        for x0, y0, x1, y1, L in parcalar:
            if u <= L:
                t = u / L if L else 0
                return x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            u -= L
        return pts[-1]
    for k in range(n):
        a = k * adim; b = a + dolu_o
        ara = [nokta(a + (b - a) * j / 6) for j in range(7)]
        dr.line([(x * SS, y * SS) for x, y in ara], fill=renk, width=int(kal * SS), joint="curve")
        for x, y in (ara[0], ara[-1]):
            r = kal * SS / 2
            dr.ellipse((x * SS - r, y * SS - r, x * SS + r, y * SS + r), fill=renk)


def yuvarla_cokgen(nokta, r, adim=8):
    """Çokgen köşelerini r yarıçaplı yaylarla yuvarlar (dikiş yolu için)."""
    out = []
    n = len(nokta)
    for i in range(n):
        p0 = np.array(nokta[i - 1], float); p1 = np.array(nokta[i], float); p2 = np.array(nokta[(i + 1) % n], float)
        a = p0 - p1; b = p2 - p1
        a /= np.linalg.norm(a); b /= np.linalg.norm(b)
        aci = math.acos(np.clip(np.dot(a, b), -1, 1))
        d = r / math.tan(aci / 2)
        q0 = p1 + a * d; q1 = p1 + b * d
        for j in range(adim + 1):
            t = j / adim
            # ikinci derece Bezier (köşe noktası denetim)
            q = (1 - t) ** 2 * q0 + 2 * (1 - t) * t * p1 + t * t * q1
            out.append((float(q[0]), float(q[1])))
    return out


atlas = Image.new("RGBA", (W, H), (0, 0, 0, 0))

# ---------------- Flama (256x336) ----------------
FW, FH = 256, 336
dis = [(10, 6), (246, 6), (246, 250), (128, 326), (10, 250)]
alfa = maske_cokgen(FW, FH, yuvarla_cokgen(dis, 16, 10))
deger = kece_deger(FW, FH)
# kenara doğru hafif koyulaşma (keçe kalınlığı)
yum = np.asarray(Image.fromarray((alfa * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(7))) / 255.0
deger = deger * (0.86 + 0.14 * np.clip(yum * 1.6 - 0.3, 0, 1))
yapistir(atlas, rgba(deger, alfa), 0, 104)

# dikiş: içten 20 px
ic = [(30, 24), (226, 24), (226, 238), (128, 300), (30, 238)]
dk = Image.new("RGBA", (FW * SS, FH * SS), (0, 0, 0, 0))
kesik_yol(ImageDraw.Draw(dk), yuvarla_cokgen(ic, 12, 8), 5.5, 12, 8, (255, 255, 255, 235))
dk = dk.resize((FW, FH), Image.LANCZOS)
yapistir(atlas, dk, 264, 104)

# gölge: aynı biçim, içe çekilip bulanık
gm = Image.fromarray((maske_cokgen(FW, FH, yuvarla_cokgen([(22, 16), (234, 16), (234, 244), (128, 312), (22, 244)], 16, 10)) * 255).astype(np.uint8))
gm = gm.filter(ImageFilter.GaussianBlur(9))
g = np.asarray(gm) / 255.0
yapistir(atlas, rgba(np.ones_like(g) * 0.0, g * 0.95, (1, 1, 1)), 528, 104)

# ---------------- İğne (80x224) ----------------
IW, IH = 80, 224
ig = Image.new("RGBA", (IW * SS, IH * SS), (0, 0, 0, 0))
d = ImageDraw.Draw(ig)
cx = 30
# iplik: iğnenin gözünden sağa kıvrılıp aşağı sarkar
ip = []
for j in range(41):
    t = j / 40
    x = cx + 6 + 34 * math.sin(t * math.pi * 0.9) * (1 - 0.25 * t)
    y = 26 + 150 * t
    ip.append((x * SS, y * SS))
d.line(ip, fill=(226, 164, 65, 255), width=6 * SS, joint="curve")
d.line([(x - 1.2 * SS, y) for x, y in ip], fill=(246, 206, 120, 200), width=2 * SS, joint="curve")
# gövde: yukarıda göz, aşağıda sivri uç
govde = [(cx - 5, 12), (cx + 5, 12), (cx + 4, 170), (cx, 214), (cx - 4, 170)]
d.polygon([(x * SS, y * SS) for x, y in govde], fill=(150, 162, 166, 255))
govde2 = [(cx - 3, 14), (cx + 3.4, 14), (cx + 2.6, 168), (cx, 206), (cx - 2.4, 168)]
d.polygon([(x * SS, y * SS) for x, y in govde2], fill=(214, 222, 224, 255))
d.line([((cx - 1.2) * SS, 30 * SS), ((cx - 1.2) * SS, 168 * SS)], fill=(250, 252, 252, 230), width=int(1.6 * SS))
d.ellipse(((cx - 2.2) * SS, 18 * SS, (cx + 2.2) * SS, 32 * SS), fill=(70, 70, 70, 0))
# göz deliği (saydam)
goz = Image.new("L", ig.size, 0); ImageDraw.Draw(goz).ellipse(((cx - 1.8) * SS, 18 * SS, (cx + 1.8) * SS, 32 * SS), fill=255)
a = np.asarray(ig).copy(); a[..., 3] = np.where(np.asarray(goz) > 0, 0, a[..., 3]); ig = Image.fromarray(a, "RGBA")
# iplik gözden geçer: gözün üstünde kısa ilmek
d = ImageDraw.Draw(ig)
d.arc(((cx - 2) * SS, 12 * SS, (cx + 14) * SS, 34 * SS), 200, 40, fill=(226, 164, 65, 255), width=5 * SS)
ig = ig.resize((IW, IH), Image.LANCZOS)
yapistir(atlas, ig, 792, 104)

# ---------------- Yarım yay (520x272), merkez (260, 272) ----------------
YW, YH = 520, 272
cx, cy = 260.0, 272.0
ys, xs = np.mgrid[0:YH * SS, 0:YW * SS] / SS + 0.5 / SS
r = np.hypot(xs - cx, ys - cy)
ust = ys <= cy
# zemin bandı 194..250, uçlar yuvarlak
RD, RI = 250.0, 194.0
band = (r >= RI) & (r <= RD) & ust
# yuvarlak uçlar (alt kenarda iki yarım daire)
RM, KAL = (RD + RI) / 2, (RD - RI) / 2
for sx in (cx - RM, cx + RM):
    band |= (np.hypot(xs - sx, ys - cy) <= KAL) & ust
alfa = band.reshape(YH, SS, YW, SS).mean(axis=(1, 3))
deger = kece_deger(YW, YH)
renk = (0x8a / 255, 0x6a / 255, 0x55 / 255)
zemin = rgba(deger, alfa, renk)
# boş iğne delikleri: orta yarıçapta noktalar
zd = Image.new("RGBA", (YW * SS, YH * SS), (0, 0, 0, 0)); dz = ImageDraw.Draw(zd)
n = 46
for k in range(n + 1):
    t = math.pi * (1 - k / n)
    x = cx + RM * math.cos(t); y = cy - RM * math.sin(t)
    rr = 2.3 * SS
    dz.ellipse((x * SS - rr, y * SS - rr, x * SS + rr, y * SS + rr), fill=(255, 246, 230, 150))
zemin.alpha_composite(zd.resize((YW, YH), Image.LANCZOS))
yapistir(atlas, zemin, 0, 448)

# iplik: 211..233 arası hardal, bükümlü çizgilerle
RIi, RDi = RM - 11, RM + 11
ip_m = (r >= RIi) & (r <= RDi) & ust
aci = np.arctan2(cy - ys, xs - cx)  # 0 sağ, pi sol
uz = aci * RM
bukum = ((uz + (r - RM) * 0.9) % 12) < 5.5  # eğik büküm çizgileri
ipa = ip_m.reshape(YH, SS, YW, SS).mean(axis=(1, 3))
bk = (ip_m & bukum).reshape(YH, SS, YW, SS).mean(axis=(1, 3))
kenar = np.clip(1 - np.abs(r - RM) / 11, 0, 1).reshape(YH, SS, YW, SS).mean(axis=(1, 3))
base = np.array([0xe2, 0xa4, 0x41]) / 255
koyu = np.array([0xc4, 0x86, 0x2c]) / 255
acik = np.array([0xf3, 0xc8, 0x6e]) / 255
golge = 0.85 + 0.15 * kenar
rgb = (base[None, None, :] * (1 - bk[..., None]) + koyu[None, None, :] * bk[..., None]) * golge[..., None]
rgb = rgb * (1 - 0.35 * (kenar[..., None] > 0.75) * 0) + acik[None, None, :] * 0.0
iplik = Image.fromarray((np.dstack([np.clip(rgb, 0, 1), ipa]) * 255).astype(np.uint8), "RGBA")
yapistir(atlas, iplik, 0, 728)

# ---------------- İp (1024x96) + çiviler ----------------
IPW, IPH = 1024, 96
ipim = Image.new("RGBA", (IPW * SS, IPH * SS), (0, 0, 0, 0)); d = ImageDraw.Draw(ipim)
X0, X1, Y0, SARK = 32, 992, 40, 46


def ip_y(x):
    u = (x - (X0 + X1) / 2) / ((X1 - X0) / 2)
    return Y0 + SARK * (1 - u * u)


pts = [(x * SS, ip_y(x) * SS) for x in np.linspace(X0, X1, 200)]
d.line([(x, y + 3 * SS) for x, y in pts], fill=(70, 45, 30, 70), width=9 * SS, joint="curve")  # gölge
d.line(pts, fill=(0x8a, 0x6a, 0x55, 255), width=8 * SS, joint="curve")
# büküm: eğik açık çizgiler
for x in np.arange(X0 + 6, X1 - 4, 9.0):
    y = ip_y(x)
    d.line([((x - 2.4) * SS, (y + 3) * SS), ((x + 2.4) * SS, (y - 3) * SS)], fill=(0xb0, 0x90, 0x76, 255), width=int(2.2 * SS))
for x in (X0, X1):  # çiviler
    y = ip_y(x); R = 13
    d.ellipse(((x - R) * SS, (y - R + 3) * SS, (x + R) * SS, (y + R + 3) * SS), fill=(60, 38, 26, 90))
    d.ellipse(((x - R) * SS, (y - R) * SS, (x + R) * SS, (y + R) * SS), fill=(0x6b, 0x4a, 0x3a, 255))
    d.ellipse(((x - R + 4) * SS, (y - R + 3) * SS, (x - 1) * SS, (y - 2) * SS), fill=(0x9a, 0x76, 0x60, 255))
yapistir(atlas, ipim.resize((IPW, IPH), Image.LANCZOS), 0, 0)

atlas.save(sys.argv[1], optimize=True)
print("tamam", atlas.size)
