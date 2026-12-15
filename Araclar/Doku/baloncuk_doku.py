# Sabun baloncuğu dokuları (2026-12-15): Baloncuk.png (saydam küre: ince film gökkuşağı kenarı + pencere parıltısı),
# BaloncukPat.png (patlama: incecik halka + damlacıklar). Kullanım: python -I baloncuk_doku.py <cikis_klasoru>
import sys, numpy as np
from PIL import Image
N = 256
y, x = np.mgrid[0:N, 0:N].astype(np.float32)
u = (x + 0.5) / N * 2 - 1; v = 1 - (y + 0.5) / N * 2
r = np.sqrt(u * u + v * v); ang = np.arctan2(v, u)

def hsv(h):  # h 0..1 → rgb dizisi
    h = h % 1.0; i = np.floor(h * 6); f = h * 6 - i
    q = 1 - f; t = f; i = i.astype(int) % 6
    r_ = np.choose(i, [1, q, 0, 0, t, 1]); g_ = np.choose(i, [t, 1, 1, q, 0, 0]); b_ = np.choose(i, [0, 0, t, 1, 1, q])
    return np.stack([r_, g_, b_], -1)

def yumusak(a, b, s):
    s = np.clip((s - a) / (b - a), 0, 1); return s * s * (3 - 2 * s)

# --- baloncuk
ic = r < 1
kenar = yumusak(0.70, 0.97, r) ** 1.5 * (1 - yumusak(0.975, 1.0, r))           # kenara doğru artan film
renk_h = 0.55 + 0.35 * np.sin(ang * 1.0 + r * 9.0) + 0.25 * r           # ince film bantları
film = hsv(renk_h) * 0.42 + 0.58                                         # pastel değil, ışıklı gökkuşağı
alfa = 0.035 + 0.6 * kenar                                               # içi neredeyse saydam
rgb = film.copy()
# alt yansıma yayı (zemin ışığı)
yay = np.exp(-((r - 0.80) / 0.06) ** 2) * yumusak(-0.2, -0.75, v) * 0.35
alfa = alfa + yay
# pencere parıltısı (sol üst) ve küçük parıltı (sağ alt)
def leke(cx, cy, sx, sy, rot=0.0):
    c, s = np.cos(rot), np.sin(rot); dx = u - cx; dy = v - cy
    a = (dx * c + dy * s) / sx; b = (-dx * s + dy * c) / sy
    return np.exp(-(a * a + b * b) ** 1.6)
p = np.clip(leke(-0.38, 0.42, 0.22, 0.12, 0.75) * 1.0 + leke(0.42, -0.40, 0.08, 0.05, 0.75) * 0.8, 0, 1)
rgb = rgb * (1 - p[..., None]) + p[..., None]
alfa = np.clip(np.maximum(alfa, p * 0.95), 0, 1) * ic
img = np.dstack([np.clip(rgb, 0, 1), alfa]) * 255
Image.fromarray(img.astype(np.uint8), 'RGBA').save(sys.argv[1] + '/Baloncuk.png')

# --- patlama: ince halka + 10 damlacık
halka = np.exp(-((r - 0.86) / 0.025) ** 2) * (0.55 + 0.45 * np.sin(ang * 7) ** 2)
d = np.zeros_like(r)
for i in range(10):
    a = i / 10 * 2 * np.pi + 0.3 * np.sin(i * 3.1); rr = 0.66 + 0.25 * ((i * 37) % 10) / 10
    d = np.maximum(d, np.exp(-(((u - np.cos(a) * rr) ** 2 + (v - np.sin(a) * rr) ** 2) / 0.0012)))
al = np.clip(halka * 0.8 + d, 0, 1)
img = np.dstack([np.ones_like(r), np.ones_like(r), np.ones_like(r), al]) * 255
Image.fromarray(img.astype(np.uint8), 'RGBA').save(sys.argv[1] + '/BaloncukPat.png')
print('ok')
