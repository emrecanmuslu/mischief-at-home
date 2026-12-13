"""Dünya 1 · Bölüm 2 (Öğle Telaşı) balon/görev simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b2_simge.py <Arayuz/Doku klasoru>
- Simgeler/b2Sabun.png    : sabun kalıbı ve üç baloncuk (Sv10 Dans Pisti)
- Simgeler/b2Deterjan.png : bulaşık deterjanı şişesi ve damla (Sv12 Deterjan Dolabı)
- Simgeler/b2Ordek.png    : lastik ördek (Sv13 Ördek Sifonu)
- Simgeler/b2Kek.png      : dilim kek, üstünde kiraz (Sv14 Anneye Kek)
- Simgeler/b2Rulo.png     : açılan tuvalet kâğıdı rulosu (Sv15 Tuvalet Kâğıdı Şenliği)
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

def halka(d, s, x, y, r, w):
    d.ellipse([((x - r) * s, (y - r) * s), ((x + r) * s, (y + r) * s)], fill=255)
    d.ellipse([((x - r + w) * s, (y - r + w) * s), ((x + r - w) * s, (y + r - w) * s)], fill=0)

def sabun(d, s):
    # yuvarlak köşeli sabun kalıbı (hafif eğik), üstünde oyuk çizgi; sağ üstte üç baloncuk halkası
    d.rounded_rectangle([(34 * s, 120 * s), (184 * s, 206 * s)], radius=34 * s, fill=255)
    d.rounded_rectangle([(64 * s, 146 * s), (154 * s, 166 * s)], radius=10 * s, fill=0)
    halka(d, s, 186, 84, 30, 9)
    halka(d, s, 124, 66, 20, 7)
    halka(d, s, 212, 30, 14, 6)
simge("b2Sabun", sabun)

def deterjan(d, s):
    # yassı şişe gövdesi, omuz, uzun kapak ve akıtma ucu; gövdede etiket kesiği; yanında bir damla
    d.rounded_rectangle([(60 * s, 96 * s), (168 * s, 232 * s)], radius=26 * s, fill=255)
    d.polygon([(76 * s, 100 * s), (152 * s, 100 * s), (134 * s, 70 * s), (94 * s, 70 * s)], fill=255)
    d.rounded_rectangle([(96 * s, 34 * s), (132 * s, 74 * s)], radius=8 * s, fill=255)
    d.polygon([(108 * s, 36 * s), (120 * s, 36 * s), (126 * s, 14 * s), (114 * s, 12 * s)], fill=255)
    d.rounded_rectangle([(80 * s, 140 * s), (148 * s, 188 * s)], radius=12 * s, fill=0)
    d.ellipse([(96 * s, 150 * s), (132 * s, 180 * s)], fill=255)
    # damla
    d.ellipse([(186 * s, 150 * s), (226 * s, 190 * s)], fill=255)
    d.polygon([(188 * s, 164 * s), (224 * s, 164 * s), (206 * s, 118 * s)], fill=255)
simge("b2Deterjan", deterjan)

def ordek(d, s):
    # yan duran lastik ördek: gövde, kalkık kuyruk, baş, gaga; göz kesik, kanat çizgisi kesik
    d.ellipse([(34 * s, 118 * s), (214 * s, 222 * s)], fill=255)
    d.polygon([(180 * s, 146 * s), (226 * s, 104 * s), (238 * s, 112 * s), (218 * s, 176 * s)], fill=255)
    d.ellipse([(52 * s, 40 * s), (138 * s, 126 * s)], fill=255)
    d.ellipse([(12 * s, 82 * s), (72 * s, 108 * s)], fill=255)
    d.ellipse([(82 * s, 68 * s), (100 * s, 86 * s)], fill=0)
    d.arc([(104 * s, 138 * s), (186 * s, 200 * s)], 200, 330, fill=0, width=8 * s)
simge("b2Ordek", ordek)

def kek(d, s):
    # üçgen kek dilimi (önden kat çizgileri kesik), üstte krema dalgası ve kiraz
    d.polygon([(30 * s, 214 * s), (226 * s, 214 * s), (226 * s, 112 * s), (30 * s, 172 * s)], fill=255)
    d.line([(44 * s, 188 * s), (214 * s, 160 * s)], fill=0, width=8 * s)
    # krema dalgası (üst kenar boyunca küçük tepecikler)
    for i in range(6):
        x = 44 + i * 34
        y = 166 - i * 10
        d.ellipse([((x - 18) * s, (y - 16) * s), ((x + 18) * s, (y + 12) * s)], fill=255)
    # kiraz ve sapı
    d.ellipse([(170 * s, 56 * s), (214 * s, 100 * s)], fill=255)
    d.line([(192 * s, 60 * s), (212 * s, 24 * s)], fill=255, width=7 * s)
    d.ellipse([(180 * s, 66 * s), (192 * s, 78 * s)], fill=0)
simge("b2Kek", kek)

def rulo(d, s):
    # yandan rulo: gövde (yuvarlak köşeli dikdörtgen) + üstte elips ağız (ortası delik); alttan dalgalı kâğıt şeridi
    d.rounded_rectangle([(38 * s, 60 * s), (150 * s, 170 * s)], radius=20 * s, fill=255)
    d.ellipse([(38 * s, 34 * s), (150 * s, 86 * s)], fill=255)
    d.ellipse([(76 * s, 48 * s), (112 * s, 72 * s)], fill=0)
    d.arc([(38 * s, 34 * s), (150 * s, 86 * s)], 0, 180, fill=0, width=5 * s)
    # şerit: rulonun sağ altından dalgalanarak iner
    pts = []
    for i in range(0, 41):
        t = i / 40.0
        x = 140 + t * 90
        y = 150 + t * 80 + np.sin(t * np.pi * 2.2) * 16
        pts.append((x, y))
    ust = [(x * s, (y - 13) * s) for x, y in pts]
    alt = [(x * s, (y + 13) * s) for x, y in reversed(pts)]
    d.polygon(ust + alt, fill=255)
    # şeritte delikli kesim çizgileri
    for t in (0.35, 0.7):
        x = 140 + t * 90; y = 150 + t * 80 + np.sin(t * np.pi * 2.2) * 16
        d.line([((x - 4) * s, (y - 13) * s), ((x + 4) * s, (y + 13) * s)], fill=0, width=4 * s)
simge("b2Rulo", rulo)
print("tamam")
