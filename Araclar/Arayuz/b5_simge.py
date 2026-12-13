"""Dünya 1 · Bölüm 5 (Uyku Vakti, Sv33-Sv39) balon simgeleri: beyaz siluet, oyunda SpriteRenderer rengiyle boyanır.
Kullanım: python -I b5_simge.py <Arayuz/Doku klasoru>
- Simgeler/b5Kup.png   : üst üste iki oyuncak küp (Sv33 küp adası)
- Simgeler/b5Fener.png : el feneri ve ışık huzmesi (Sv34, Sv39)
- Simgeler/b5Kapi.png  : aralık kapı (Sv34 kaçış)
- Simgeler/b5Ordek.png : lastik ördek (Sv35)
- Simgeler/b5Tavuk.png : lastik tavuk (Sv35)
- Simgeler/b5Yatak.png : yaylı yatak, zıplama çizgileri (Sv37)
- Simgeler/b5Saat.png  : duvar saati 9'u gösteriyor (Sv38)
- Simgeler/b5Hale.png  : yumuşak ışık halesi (duvara düşen fener ışığı; simge değil, ışık lekesi)
seviye08_10_simge.py ile aynı biçim (256 px, 4x örnekleme, yumuşak kenar). Dosya adları b5 önekli: öbür bölümlerin simgeleriyle çakışmasın.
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


def kaydet(ad, a):
    arr = np.dstack([np.ones((N, N, 3)), a])
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(os.path.join(kok, "Simgeler", ad + ".png"))


def simge(ad, ciz):
    kaydet(ad, np.asarray(maske(ciz)) / 255.0)


def yildiz(d, s, x, y, r, renk=255):
    pts = []
    for i in range(10):
        a = np.pi / 2 + i * np.pi / 5
        rr = r if i % 2 == 0 else r * 0.45
        pts.append(((x + rr * np.cos(a)) * s, (y - rr * np.sin(a)) * s))
    d.polygon(pts, fill=renk)


def kup(d, s):
    # alttaki büyük küp, üstünde biraz dönük küçük küp; yüzlerde oyulmuş harf yerine nokta deseni
    d.rounded_rectangle([(40 * s, 120 * s), (150 * s, 226 * s)], radius=14 * s, fill=255)
    d.rounded_rectangle([(66 * s, 146 * s), (124 * s, 200 * s)], radius=8 * s, fill=0)
    d.rounded_rectangle([(76 * s, 156 * s), (114 * s, 190 * s)], radius=6 * s, fill=255)
    pts = [(130, 40), (214, 64), (192, 146), (108, 122)]
    d.polygon([(x * s, y * s) for x, y in pts], fill=255)
    d.ellipse([(148 * s, 78 * s), (172 * s, 102 * s)], fill=0)
    d.rounded_rectangle([(168 * s, 160 * s), (224 * s, 226 * s)], radius=10 * s, fill=255)
simge("b5Kup", kup)


def fener(d, s):
    # gövde (çapraz), baş, düğme oyuk; önden yelpaze ışık
    d.polygon([(30 * s, 196 * s), (60 * s, 226 * s), (130 * s, 156 * s), (100 * s, 126 * s)], fill=255)
    d.polygon([(92 * s, 118 * s), (138 * s, 164 * s), (168 * s, 134 * s), (122 * s, 88 * s)], fill=255)
    d.ellipse([(72 * s, 166 * s), (88 * s, 182 * s)], fill=0)
    d.polygon([(146 * s, 84 * s), (172 * s, 110 * s), (240 * s, 70 * s), (186 * s, 16 * s)], fill=255)
    d.line([(160 * s, 96 * s), (214 * s, 42 * s)], fill=0, width=6 * s)
simge("b5Fener", fener)


def kapi(d, s):
    # kasa ve içeri açılmış kanat (perspektif), kol
    d.rectangle([(56 * s, 24 * s), (200 * s, 232 * s)], fill=255)
    d.rectangle([(76 * s, 44 * s), (180 * s, 232 * s)], fill=0)
    d.polygon([(76 * s, 44 * s), (142 * s, 62 * s), (142 * s, 214 * s), (76 * s, 232 * s)], fill=255)
    d.ellipse([(122 * s, 128 * s), (136 * s, 142 * s)], fill=0)
simge("b5Kapi", kapi)


def ordek(d, s):
    # yüzen lastik ördek: gövde, kuyruk ucu, baş, gaga; göz oyuk
    d.ellipse([(40 * s, 116 * s), (214 * s, 214 * s)], fill=255)
    d.polygon([(190 * s, 150 * s), (236 * s, 104 * s), (214 * s, 176 * s)], fill=255)
    d.ellipse([(52 * s, 46 * s), (136 * s, 130 * s)], fill=255)
    d.polygon([(58 * s, 90 * s), (14 * s, 98 * s), (58 * s, 112 * s)], fill=255)
    d.ellipse([(82 * s, 70 * s), (100 * s, 88 * s)], fill=0)
    d.arc([(104 * s, 140 * s), (176 * s, 196 * s)], 200, 340, fill=0, width=6 * s)
simge("b5Ordek", ordek)


def tavuk(d, s):
    # lastik tavuk: uzun boyun, ibik, gaga, sarkık bacaklar (komik)
    d.ellipse([(96 * s, 118 * s), (220 * s, 196 * s)], fill=255)
    d.polygon([(110 * s, 140 * s), (70 * s, 60 * s), (96 * s, 54 * s), (138 * s, 132 * s)], fill=255)
    d.ellipse([(52 * s, 30 * s), (110 * s, 84 * s)], fill=255)
    d.polygon([(60 * s, 34 * s), (66 * s, 6 * s), (80 * s, 26 * s), (90 * s, 4 * s), (98 * s, 30 * s)], fill=255)
    d.polygon([(54 * s, 56 * s), (22 * s, 66 * s), (56 * s, 72 * s)], fill=255)
    d.ellipse([(72 * s, 46 * s), (86 * s, 60 * s)], fill=0)
    for x in (140, 178):
        d.line([(x * s, 190 * s), ((x - 10) * s, 236 * s)], fill=255, width=9 * s)
        d.line([((x - 10) * s, 236 * s), ((x - 30) * s, 240 * s)], fill=255, width=8 * s)
simge("b5Tavuk", tavuk)


def yatak(d, s):
    # yandan yatak (başlık + şilte + ayaklar), üstünde zıplama yayları
    d.rounded_rectangle([(24 * s, 110 * s), (48 * s, 220 * s)], radius=8 * s, fill=255)
    d.rounded_rectangle([(36 * s, 150 * s), (232 * s, 196 * s)], radius=16 * s, fill=255)
    d.rectangle([(212 * s, 196 * s), (228 * s, 224 * s)], fill=255)
    d.rounded_rectangle([(54 * s, 128 * s), (104 * s, 154 * s)], radius=12 * s, fill=255)
    for i, x in enumerate((128, 170, 212)):
        y0 = 30 + i * 10
        pts = []
        for k in range(9):
            pts.append(((x + (14 if k % 2 else -14)) * s, (y0 + k * 10) * s))
        d.line(pts, fill=255, width=7 * s)
simge("b5Yatak", yatak)


def saat(d, s):
    # yuvarlak saat: kasa halkası, akrep 9'u, yelkovan 12'yi gösterir; 9'un yerinde küçük ay
    d.ellipse([(24 * s, 24 * s), (232 * s, 232 * s)], fill=255)
    d.ellipse([(44 * s, 44 * s), (212 * s, 212 * s)], fill=0)
    for k in range(12):
        if k == 9:
            continue
        a = np.pi / 2 - k * np.pi / 6
        x, y = 128 + 70 * np.cos(a), 128 - 70 * np.sin(a)
        d.ellipse([((x - 6) * s, (y - 6) * s), ((x + 6) * s, (y + 6) * s)], fill=255)
    d.ellipse([(52 * s, 110 * s), (88 * s, 146 * s)], fill=255)
    d.ellipse([(64 * s, 104 * s), (96 * s, 136 * s)], fill=0)
    d.line([(128 * s, 128 * s), (84 * s, 128 * s)], fill=255, width=14 * s)
    d.line([(128 * s, 128 * s), (128 * s, 62 * s)], fill=255, width=10 * s)
    d.ellipse([(116 * s, 116 * s), (140 * s, 140 * s)], fill=255)
simge("b5Saat", saat)

# ışık halesi: ortası parlak, kenara doğru yumuşakça sönen leke (kenarda sıfır)
yy, xx = np.mgrid[0:N, 0:N]
r = np.sqrt((xx - (N - 1) / 2) ** 2 + (yy - (N - 1) / 2) ** 2) / (N / 2)
kaydet("b5Hale", np.clip(1 - r, 0, 1) ** 1.8)
print("tamam")
