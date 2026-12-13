"""Hazır ikon görselinin (kullanıcının çizdirdiği, 2026-12-13: Araclar/Ikon/kaynak_YaramazMinikVazo.png) köşelerindeki beyaz arka planı
temizler: köşelerden bağlantılı beyaz bölge çerçevenin keçe rengiyle (komşu renk yayılımı + hafif doku gürültüsü) doldurulur,
tam kare 1024 iOS ikonu çıkar. Android uyarlanabilir: arka = çerçeve rengi, ön = ikon %70, yuvarlak köşeli (güvenli bölge).
Kullanım: python -I Araclar/Ikon/ikon_temizle.py <kaynak_png> <proje_kok>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
kaynak, kok = sys.argv[1], sys.argv[2]
D = os.path.join(kok, "Assets", "_Oyun", "Arayuz", "Ikon"); N = 1024
im = Image.open(kaynak).convert("RGB"); n = im.width
a = np.asarray(im).astype(np.float32)
isaret = Image.fromarray(((a.min(axis=2) > 228) * 255).astype(np.uint8))
m = np.zeros(a.shape[:2], bool)
for p in [(0, 0), (n - 1, 0), (0, n - 1), (n - 1, n - 1)]:
    t = isaret.copy(); ImageDraw.floodfill(t, p, 128); m |= np.asarray(t) == 128
mask = np.asarray(Image.fromarray((m * 255).astype(np.uint8)).filter(ImageFilter.MaxFilter(7))) > 0
b = a.copy(); bilinen = ~mask
while not bilinen.all():
    s = np.zeros_like(b); c = np.zeros(mask.shape, np.float32)
    for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, -1), (1, -1), (-1, 1)):
        kk = np.roll(np.roll(bilinen, dy, 0), dx, 1); s += np.roll(np.roll(b, dy, 0), dx, 1) * kk[..., None]; c += kk
    yeni = (~bilinen) & (c > 0); b[yeni] = s[yeni] / c[yeni][:, None]; bilinen |= yeni
b[mask] += np.random.default_rng(1).normal(0, 4, (mask.sum(), 3))
ik = Image.fromarray(np.clip(b, 0, 255).astype(np.uint8)).resize((N, N), Image.LANCZOS)
ik.save(os.path.join(D, "Ikon_1024.png"))
renk = tuple(int(v) for v in np.median(np.asarray(ik)[200:800, 8:30].reshape(-1, 3), axis=0))
Image.new("RGB", (N, N), renk).save(os.path.join(D, "Ikon_Arka.png"))
on = Image.new("RGBA", (N, N), (0, 0, 0, 0)); s = int(N * 0.70)
k = ik.resize((s, s), Image.LANCZOS).convert("RGBA"); mk = Image.new("L", (s, s), 0)
ImageDraw.Draw(mk).rounded_rectangle([0, 0, s - 1, s - 1], radius=int(s * 0.2), fill=255); k.putalpha(mk)
on.alpha_composite(k, ((N - s) // 2, (N - s) // 2)); on.save(os.path.join(D, "Ikon_On.png"))
