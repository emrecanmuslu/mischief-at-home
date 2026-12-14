"""Dünya 1 · Bölüm 3 "Misafir Geliyor" balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b3_simge.py <Arayuz/Doku klasoru>
- Simgeler/sapka.png  : sihirbaz şapkası ve değnek (Sv18 Örtü Sihirbazı)
- Simgeler/kapi.png   : aralık kapı ve dışarı ok (Sv19 Kapı Kaçağı, Sv24 kapı adımları)
- Simgeler/sulama.png : damlalı sulama kabı (Sv20 Sulama Kabı)
- Simgeler/terlik.png : bir çift terlik (Sv21 Kimin Terliği?, Sv24 1. adım)
- Simgeler/kek.png    : katlı, kremalı, çilekli kek (Sv23 Misafir Keki)
- Simgeler/zil.png    : kapı zili ve ses dalgaları (Sv24 Zil Çaldı!)
- Simgeler/b3ElmaSuyu.png : pipetli meyve suyu kutusu, önünde elma (yeni Seviye 19 yanıltıcı balon: çocuğun sandığı)
seviye08_10_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw

kok = sys.argv[1]
os.makedirs(os.path.join(kok, "Simgeler"), exist_ok=True)
N, SS = 256, 4


def maske(ciz):
    im = Image.new("L", (N * SS, N * SS), 0); d = ImageDraw.Draw(im); ciz(d, SS)
    return im.resize((N, N), Image.LANCZOS)


def simge(ad, ciz):
    a = np.asarray(maske(ciz)) / 255.0
    arr = np.dstack([np.ones((N, N, 3)), a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", ad + ".png"))


def yildiz(d, s, x, y, r, oran=0.45):
    pts = []
    for i in range(10):
        a = np.pi / 2 + i * np.pi / 5
        rr = r if i % 2 == 0 else r * oran
        pts.append(((x + rr * np.cos(a)) * s, (y - rr * np.sin(a)) * s))
    d.polygon(pts, fill=255)


def sapka(d, s):
    # silindir şapka: geniş kenar (elips), hafif daralan gövde, kurdele kesik; sağ üstte değnek ve yıldız
    d.ellipse([(28 * s, 184 * s), (204 * s, 224 * s)], fill=255)
    d.polygon([(66 * s, 200 * s), (166 * s, 200 * s), (156 * s, 70 * s), (76 * s, 70 * s)], fill=255)
    d.ellipse([(76 * s, 58 * s), (156 * s, 82 * s)], fill=255)
    d.rectangle([(68 * s, 166 * s), (164 * s, 180 * s)], fill=0)
    d.line([(150 * s, 150 * s), (222 * s, 58 * s)], fill=255, width=12 * s)
    yildiz(d, s, 226, 46, 26)
    yildiz(d, s, 196, 112, 10)
simge("sapka", sapka)


def kapi(d, s):
    # kasa (çerçeve) içinde yarı açık kapı kanadı (yamuk), topuz kesik; sağda dışarıyı gösteren ok
    d.rectangle([(46 * s, 28 * s), (150 * s, 236 * s)], fill=255)
    d.rectangle([(60 * s, 42 * s), (136 * s, 236 * s)], fill=0)
    d.polygon([(60 * s, 42 * s), (112 * s, 60 * s), (112 * s, 222 * s), (60 * s, 236 * s)], fill=255)
    d.ellipse([(92 * s, 132 * s), (106 * s, 146 * s)], fill=0)
    d.rectangle([(160 * s, 120 * s), (206 * s, 142 * s)], fill=255)
    d.polygon([(200 * s, 98 * s), (240 * s, 131 * s), (200 * s, 164 * s)], fill=255)
simge("kapi", kapi)


def sulama(d, s):
    # gövde (yuvarlak köşeli), üst kulp (kesik halka), çapraz emzik ve süzgeç başı; ucunda üç damla
    d.rounded_rectangle([(40 * s, 110 * s), (150 * s, 210 * s)], radius=22 * s, fill=255)
    d.ellipse([(58 * s, 52 * s), (132 * s, 126 * s)], fill=255)
    d.ellipse([(76 * s, 70 * s), (114 * s, 108 * s)], fill=0)
    d.rectangle([(40 * s, 110 * s), (150 * s, 128 * s)], fill=255)
    d.line([(140 * s, 170 * s), (204 * s, 104 * s)], fill=255, width=18 * s)
    d.polygon([(190 * s, 92 * s), (226 * s, 82 * s), (216 * s, 118 * s)], fill=255)
    for (x, y) in [(222, 140), (206, 170), (236, 176)]:
        d.ellipse([((x - 8) * s, (y - 6) * s), ((x + 8) * s, (y + 12) * s)], fill=255)
        d.polygon([((x - 7) * s, (y + 1) * s), (x * s, (y - 16) * s), ((x + 7) * s, (y + 1) * s)], fill=255)
simge("sulama", sulama)


def terlik(d, s):
    # yukarıdan bakış: iki terlik tabanı (uzun oval), burun bantları kesikle ayrılır
    for (x0, y0) in [(44, 40), (136, 56)]:
        d.rounded_rectangle([(x0 * s, y0 * s), ((x0 + 76) * s, (y0 + 168) * s)], radius=38 * s, fill=255)
        d.line([((x0 + 6) * s, (y0 + 74) * s), ((x0 + 70) * s, (y0 + 74) * s)], fill=0, width=8 * s)
        d.ellipse([((x0 + 26) * s, (y0 + 30) * s), ((x0 + 50) * s, (y0 + 52) * s)], fill=0)
simge("terlik", terlik)


def kek(d, s):
    # iki katlı kek: alt kat geniş, üst kat dar; aralarda krema dalgası kesik, tepede çilek
    d.rounded_rectangle([(36 * s, 140 * s), (220 * s, 222 * s)], radius=14 * s, fill=255)
    d.rounded_rectangle([(66 * s, 82 * s), (190 * s, 146 * s)], radius=12 * s, fill=255)
    for i in range(6):
        x = 44 + i * 30
        d.ellipse([(x * s, 156 * s), ((x + 24) * s, 176 * s)], fill=0)
    d.rectangle([(36 * s, 156 * s), (220 * s, 166 * s)], fill=0)
    d.ellipse([(108 * s, 34 * s), (148 * s, 80 * s)], fill=255)
    d.polygon([(116 * s, 40 * s), (128 * s, 22 * s), (140 * s, 40 * s)], fill=255)
simge("kek", kek)


def zil(d, s):
    # çan biçimli zil, altında tokmak; iki yanda ses dalgaları
    d.pieslice([(66 * s, 44 * s), (190 * s, 168 * s)], 180, 360, fill=255)
    d.polygon([(66 * s, 106 * s), (190 * s, 106 * s), (206 * s, 186 * s), (50 * s, 186 * s)], fill=255)
    d.rounded_rectangle([(40 * s, 178 * s), (216 * s, 198 * s)], radius=8 * s, fill=255)
    d.ellipse([(112 * s, 196 * s), (144 * s, 228 * s)], fill=255)
    d.ellipse([(116 * s, 26 * s), (140 * s, 50 * s)], fill=255)
    for r in (0, 1):
        d.arc([((18 - r * 14) * s, (70 - r * 16) * s), ((58 - r * 14) * s, (170 + r * 16) * s)], 120, 240, fill=255, width=10 * s)
        d.arc([((198 + r * 14) * s, (70 - r * 16) * s), ((238 + r * 14) * s, (170 + r * 16) * s)], 300, 60, fill=255, width=10 * s)
simge("zil", zil)

def elmaSuyu(d, s):
    # kutu gövdesi ve üst kat (çatı), eğik pipet; gövdede elma kesiği (içi boş elma, sapı ve yaprağı dolu)
    d.rounded_rectangle([(62 * s, 78 * s), (176 * s, 236 * s)], radius=14 * s, fill=255)
    d.polygon([(62 * s, 82 * s), (176 * s, 82 * s), (160 * s, 56 * s), (78 * s, 56 * s)], fill=255)
    d.line([(140 * s, 60 * s), (182 * s, 14 * s)], fill=255, width=12 * s)
    d.line([(182 * s, 14 * s), (210 * s, 16 * s)], fill=255, width=12 * s)
    d.ellipse([(84 * s, 132 * s), (154 * s, 202 * s)], fill=0)
    d.ellipse([(98 * s, 146 * s), (140 * s, 190 * s)], fill=255)
    d.rectangle([(116 * s, 112 * s), (124 * s, 140 * s)], fill=0)
    d.ellipse([(124 * s, 112 * s), (150 * s, 128 * s)], fill=0)
simge("b3ElmaSuyu", elmaSuyu)
print("tamam")
