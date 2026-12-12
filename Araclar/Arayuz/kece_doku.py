"""Keçe-karton arayüz dokularını üretir (Unity'ye girer).
Kullanım: python -I kece_doku.py <simge_json> <cikis_klasoru>
- Kece.png   : beyaz keçe yama (yuvarlak köşe 96, kenarlık 104; renk Image ile verilir, Tiled kullanılır)
- Dikis.png  : beyaz kesik dikiş (aynı ölçü, Tiled)
- Golge.png  : yumuşak gölge (Sliced)
- Puantiye.png: duvar kâğıdı (krem + noktalar, döşenir)
- Parazit.png : ev kamerası sinyal paraziti (döşenir)
- Simgeler/*.png : taslak SVG simgeleri
"""
import sys, os, json, base64
import numpy as np
from PIL import Image, ImageFilter

cikis = sys.argv[2]
os.makedirs(os.path.join(cikis, "Simgeler"), exist_ok=True)
rng = np.random.default_rng(7)

def doseli_gurultu(n, olcekler=((8, .5), (32, .3), (128, .2))):
    """n periyotlu (döşenebilir) değer gürültüsü 0..1"""
    t = np.zeros((n, n))
    for hucre, agirlik in olcekler:
        g = rng.random((hucre, hucre))
        k = n // hucre
        x = np.arange(n) / k
        i0 = np.floor(x).astype(int); f = x - i0; f = f * f * (3 - 2 * f)
        i1 = (i0 + 1) % hucre; i0 = i0 % hucre
        a = g[np.ix_(i0, i0)] * (1 - f)[None, :] + g[np.ix_(i0, i1)] * f[None, :]
        b = g[np.ix_(i1, i0)] * (1 - f)[None, :] + g[np.ix_(i1, i1)] * f[None, :]
        t += agirlik * (a * (1 - f)[:, None] + b * f[:, None])
    return (t - t.min()) / (t.max() - t.min())

def yuvarlak_sdf(px, py, w, h, r):
    qx = np.abs(px - w / 2) - (w / 2 - r); qy = np.abs(py - h / 2) - (h / 2 - r)
    return np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r

N, R, SS = 512, 96, 4
# --- Keçe
ys, xs = np.mgrid[0:N * SS, 0:N * SS] / SS + 0.5 / SS
alfa = (yuvarlak_sdf(xs, ys, N, N, R) < 0).reshape(N, SS, N, SS).mean(axis=(1, 3))
g = doseli_gurultu(256)
lif = doseli_gurultu(256, ((64, .6), (128, .4)))
g = np.tile(g, (2, 2)); lif = np.tile(lif, (2, 2))
# 104 kenarlıkla döşenen orta bölge 304: gürültü 256 periyotlu → orta bölge sınırında dikiş izi olmasın diye 304'e yeniden örnekle
def periyot(t, p):
    im = Image.fromarray((t[:256, :256] * 255).astype(np.uint8)).resize((p, p), Image.BICUBIC)
    a = np.asarray(im) / 255.0
    out = np.zeros((N, N))
    for yy in range(N):
        for_x = (np.arange(N) - 104) % p
        out[yy] = a[(yy - 104) % p, for_x]
    return out
g = periyot(g, 304); lif = periyot(lif, 304)
deger = 0.88 + 0.10 * g - 0.10 * (lif > 0.72) + 0.06 * (lif < 0.18)
deger = np.clip(deger, 0, 1)
kece = np.dstack([deger, deger, deger, alfa])
Image.fromarray((kece * 255).astype(np.uint8), "RGBA").save(os.path.join(cikis, "Kece.png"))

# --- Dikiş (iç kenardan 24 içeride, 7 kalın, 19 periyot: 11 dolu 8 boş)
ICE, KAL, P, DOLU = 24, 7.0, 19, 11
d = yuvarlak_sdf(xs, ys, N, N, R) + ICE
cizgi = np.abs(d) < KAL / 2
# yol boyunca konum: düz kenarda koordinat, köşede yay
ri = R - ICE
cx = np.clip(xs, R, N - R); cy = np.clip(ys, R, N - R)
kose = (xs != cx) & (ys != cy)
konum = np.where(np.abs(xs - N / 2) * (N - 2 * R) > 0, 0, 0).astype(float)
yatay = np.abs(ys - N / 2) > np.abs(xs - N / 2)
konum = np.where(yatay, xs - 104, ys - 104)
aci = np.arctan2(ys - cy, xs - cx)
konum = np.where(kose, (aci % (np.pi / 2)) * ri, konum)
desen = (konum % P) < DOLU
dikis = (cizgi & desen).reshape(N, SS, N, SS).mean(axis=(1, 3))
Image.fromarray((np.dstack([np.ones((N, N)), np.ones((N, N)), np.ones((N, N)), dikis * 0.85]) * 255).astype(np.uint8), "RGBA").save(os.path.join(cikis, "Dikis.png"))

# --- Gölge (256, köşe 64, 24 bulanık)
G = 256
im = Image.new("L", (G, G), 0)
ys2, xs2 = np.mgrid[0:G, 0:G] + 0.5
a = (yuvarlak_sdf(xs2, ys2, G - 64, G - 64, 52) < 0)
a = np.pad(a[:G - 64, :G - 64], 32)
im = Image.fromarray((a * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(14))
sh = np.asarray(im) / 255.0
Image.fromarray((np.dstack([np.zeros((G, G))] * 3 + [sh]) * 255).astype(np.uint8), "RGBA").save(os.path.join(cikis, "Golge.png"))

# --- Puantiye duvar kâğıdı (128, döşenir)
T = 128
ys3, xs3 = (np.mgrid[0:T * SS, 0:T * SS] + .5) / SS
nok = np.zeros_like(xs3, dtype=bool)
for (ox, oy) in ((32, 32), (96, 96)):
    nok |= np.hypot((xs3 - ox), (ys3 - oy)) < 9
nok = nok.reshape(T, SS, T, SS).mean(axis=(1, 3))
gz = doseli_gurultu(T, ((8, .6), (32, .4)))
taban = np.array([0.937, 0.890, 0.812]); nokta = np.array([0.86, 0.75, 0.62])
renk = taban[None, None] * (1 - nok[..., None]) + nokta[None, None] * nok[..., None]
renk = renk * (0.97 + 0.04 * gz[..., None])
Image.fromarray((np.clip(renk, 0, 1) * 255).astype(np.uint8), "RGB").save(os.path.join(cikis, "Puantiye.png"))

# --- Parazit (kamera sinyal karlanması: gri kumlanma + yatay tarama çizgileri, döşenir)
P2 = 256
kar = rng.random((P2, P2))
tarama = (np.arange(P2) % 4 < 2)[:, None] * 0.25
bant = np.repeat(rng.random((P2 // 8, 1)), 8, axis=0) * 0.35
deg = np.clip(kar * 0.8 + tarama + bant, 0, 1)
Image.fromarray((np.dstack([deg, deg, deg, np.full((P2, P2), 1.0)]) * 255).astype(np.uint8), "RGBA").save(os.path.join(cikis, "Parazit.png"))

# --- Kose (ev kamerası köşe çerçevesi: krem kalın L, yuvarlak dış köşe, altında kahve gölge; sol-üst yönlü)
SS, KB, KT, KR, KG = 4, 200, 26, 58, 8
n = KB * SS
yy, xx = np.mgrid[0:n, 0:n] / SS
def L(ox, oy):
    x, y = xx - ox, yy - oy
    d = np.hypot(x - KR, y - KR)
    kose = (x < KR) & (y < KR) & (d <= KR) & (d >= KR - KT)
    kol = ((x >= 0) & (x < KT) & (y >= KR) & (y < KB - KG)) | ((y >= 0) & (y < KT) & (x >= KR) & (x < KB - KG))
    return (kose | kol).astype(float)
govde, golge = L(0, 0), L(0, KG)
a = np.clip(govde + golge * 0.35 * (1 - govde), 0, 1)
renk = np.where(govde[..., None] > 0, np.array([251, 243, 228]), np.array([70, 40, 20]))
img = Image.fromarray(np.dstack([renk, a * 255]).astype(np.uint8), "RGBA").resize((KB, KB), Image.LANCZOS)
img.save(os.path.join(cikis, "Kose.png"))

# --- Tarama (yumuşak yatay tarama çizgisi, döşenir: 2 dolu + 4 boş satır)
t = np.zeros((6, 4, 4), np.uint8); t[:2] = 255
Image.fromarray(t, "RGBA").save(os.path.join(cikis, "Tarama.png"))

# --- Simgeler
veri = json.loads(json.loads(open(sys.argv[1], encoding="utf-8").read()))
for ad, url in veri.items():
    open(os.path.join(cikis, "Simgeler", ad + ".png"), "wb").write(base64.b64decode(url.split(",", 1)[1]))
print("tamam", list(veri))
