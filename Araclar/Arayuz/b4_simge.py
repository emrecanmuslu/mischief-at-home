"""Dünya 1 · Bölüm 4 "Bahçe Günü" (Sv26–Sv32) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b4_simge.py <Arayuz/Doku klasoru>
- Simgeler/b4Cicek.png  : toprağa saplı el küreği ve yanında papatya (Sv26 "çiçekleri kazacak")
- Simgeler/b4Kova.png   : kulplu oyuncak kova, üstünde kum kalesi tepesi (Sv26 kum havuzu planı)
- Simgeler/b4Hortum.png : hortum tabancası ve fışkıran su damlaları (Sv28 "içeriyi sulayacak")
- Simgeler/b4Mama.png   : balık desenli mama paketi ve dökülen taneler (Sv29 "kedi mamasını yiyecek")
- Simgeler/b4Sulama.png : emzikli sulama kabı, ağzından damlalar (Sv30 Ters Gün)
- Simgeler/b4Bulut.png  : yağmur bulutu ve eğik damlalar (Sv32 "Yağmur Geliyor")
seviye08_10_simge.py / b1_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar).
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


def P(pts, s):
    return [(x * s, y * s) for x, y in pts]


def damla(d, s, x, y, r, fill=255):
    # damla: altta daire, üstte sivri uç
    d.ellipse([((x - r) * s, (y - r) * s), ((x + r) * s, (y + r) * s)], fill=fill)
    d.polygon(P([(x - r * 0.92, y - r * 0.35), (x, y - r * 2.3), (x + r * 0.92, y - r * 0.35)], s), fill=fill)


def cicek(d, s):
    # toprak tümseği, içine eğik saplanmış el küreği (sivri ağız aşağıda), solda papatya
    d.pieslice([(20 * s, 186 * s), (236 * s, 286 * s)], 180, 360, fill=255)
    # kürek: sap (yuvarlak uçlu) + boğaz + yaprak biçimli ağız
    d.line(P([(196, 34), (160, 104)], s), fill=255, width=22 * s)
    d.ellipse(P([(184, 22), (208, 46)], s), fill=255)
    d.line(P([(160, 104), (150, 124)], s), fill=255, width=9 * s)
    d.polygon(P([(132, 120), (170, 128), (160, 172), (138, 196), (124, 166)], s), fill=255)
    # papatya: sap, yaprak, taç (ortası boş halka)
    d.line(P([(78, 196), (80, 112)], s), fill=255, width=8 * s)
    d.ellipse(P([(80, 146), (114, 162)], s), fill=255)
    for i in range(8):
        a = i * np.pi / 4
        cx, cy = 80 + np.cos(a) * 26, 88 + np.sin(a) * 26
        d.ellipse(P([(cx - 15, cy - 15), (cx + 15, cy + 15)], s), fill=255)
    d.ellipse(P([(66, 74), (94, 102)], s), fill=0)
    d.ellipse(P([(71, 79), (89, 97)], s), fill=255)
simge("b4Cicek", cicek)


def kova(d, s):
    # kova gövdesi (yamuk), ağız kenarı, kulp; üstünde kale tepesi (mazgallı)
    d.polygon(P([(58, 118), (198, 118), (180, 228), (76, 228)], s), fill=255)
    d.rounded_rectangle(P([(50, 106), (206, 126)], s), radius=8 * s, fill=255)
    d.line(P([(70, 160), (186, 160)], s), fill=0, width=6 * s)
    d.arc(P([(60, 40), (196, 196)], s), 200, 340, fill=255, width=10 * s)
    # kale: gövde + üç mazgal
    d.rectangle(P([(92, 70), (164, 108)], s), fill=255)
    for x in (92, 118, 144):
        d.rectangle(P([(x, 52), (x + 20, 72)], s), fill=255)
    d.rounded_rectangle(P([(118, 84), (138, 108)], s), radius=8 * s, fill=0)
simge("b4Kova", kova)


def hortum(d, s):
    # tabanca: kabza + tetik + namlu; arkadan kıvrılan hortum; önden yelpaze gibi damlalar
    d.rounded_rectangle(P([(70, 96), (170, 126)], s), radius=12 * s, fill=255)
    d.polygon(P([(80, 116), (110, 116), (96, 196), (64, 192)], s), fill=255)
    d.line(P([(112, 126), (124, 160)], s), fill=255, width=9 * s)
    d.rounded_rectangle(P([(164, 102), (186, 120)], s), radius=6 * s, fill=255)
    d.arc(P([(20, 170), (110, 250)], s), 180, 330, fill=255, width=14 * s)
    d.line(P([(72, 192), (60, 208)], s), fill=255, width=14 * s)
    for (x, y, r) in [(212, 92, 11), (226, 128, 12), (210, 160, 10), (236, 64, 9), (196, 60, 8)]:
        damla(d, s, x, y, r)
simge("b4Hortum", hortum)


def mama(d, s):
    # mama paketi (üstü kıvrık torba), üstünde balık silueti (kesik); önünde dökülen taneler
    d.polygon(P([(64, 60), (176, 60), (186, 210), (54, 210)], s), fill=255)
    d.rounded_rectangle(P([(58, 44), (182, 66)], s), radius=6 * s, fill=255)
    d.line(P([(62, 72), (178, 72)], s), fill=0, width=5 * s)
    # balık: gövde elips + kuyruk üçgeni + göz
    d.ellipse(P([(84, 116), (146, 152)], s), fill=0)
    d.polygon(P([(140, 134), (166, 116), (166, 152)], s), fill=0)
    d.ellipse(P([(96, 126), (106, 136)], s), fill=255)
    for (x, y) in [(196, 214), (214, 200), (222, 222), (204, 232), (232, 208)]:
        d.ellipse(P([(x - 9, y - 7), (x + 9, y + 7)], s), fill=255)
simge("b4Mama", mama)


def sulama(d, s):
    # gövde (yuvarlak köşeli), üst kulp, eğik emzik + süzgeç başlığı, damlalar
    d.rounded_rectangle(P([(52, 104), (164, 210)], s), radius=20 * s, fill=255)
    d.arc(P([(66, 56), (150, 150)], s), 190, 350, fill=255, width=14 * s)
    d.polygon(P([(150, 150), (164, 132), (222, 86), (230, 100), (168, 168)], s), fill=255)
    d.polygon(P([(214, 74), (240, 92), (232, 112), (208, 96)], s), fill=255)
    d.line(P([(62, 150), (154, 150)], s), fill=0, width=6 * s)
    for (x, y, r) in [(236, 140, 9), (222, 168, 10), (242, 186, 8)]:
        damla(d, s, x, y, r)
simge("b4Sulama", sulama)


def bulut(d, s):
    # kabarık bulut (üç tümsek + taban), altında eğik yağmur damlaları
    d.ellipse(P([(40, 76), (122, 150)], s), fill=255)
    d.ellipse(P([(88, 42), (184, 136)], s), fill=255)
    d.ellipse(P([(150, 78), (226, 150)], s), fill=255)
    d.rounded_rectangle(P([(60, 108), (210, 152)], s), radius=22 * s, fill=255)
    for (x, y) in [(76, 196), (122, 186), (168, 196), (98, 236), (146, 230), (194, 236)]:
        d.line(P([(x + 8, y - 22), (x - 4, y + 4)], s), fill=255, width=11 * s)
simge("b4Bulut", bulut)

print("tamam")
