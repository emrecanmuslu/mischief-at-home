"""Uygulama ikonu: turuncu keçe zemin + dikiş, çocuk (oyundan çizim, Captures/.../ikon_cocuk.png), sağ üstte düşünce balonunda vazo.
Çıktı: Assets/_Oyun/Arayuz/Ikon/Ikon_1024.png (tam), Ikon_On.png (Android uyarlanabilir ön plan, saydam), Ikon_Arka.png (arka plan).
Kullanım: python -I Araclar/Ikon/ikon_yap.py <cocuk_png> <proje_kok>"""
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops
cocuk_yol, kok = sys.argv[1], sys.argv[2]
doku = os.path.join(kok, "Assets", "_Oyun", "Arayuz", "Doku")
cikti = os.path.join(kok, "Assets", "_Oyun", "Arayuz", "Ikon"); os.makedirs(cikti, exist_ok=True)
N = 1024
TURUNCU = (217, 112, 78); KREM = (251, 243, 228); KAHVE = (106, 74, 58); VAZO = (95, 140, 190)

def kece_zemin(renk, n):
    k = Image.open(os.path.join(doku, "Kece.png")).convert("RGBA")
    k = k.crop((60, 60, 452, 452)).resize((n // 2, n // 2), Image.LANCZOS)
    tile = Image.new("RGBA", (n, n))
    for x in range(0, n, n // 2):
        for y in range(0, n, n // 2): tile.paste(k, (x, y))
    g = np.asarray(tile.convert("L"), dtype=np.float32) / 255.0
    g = 0.95 + (g - g.mean()) * 0.35
    arr = np.clip(np.dstack([np.full((n, n), c, np.float32) * g for c in renk]), 0, 255).astype(np.uint8)
    return Image.fromarray(arr, "RGB").convert("RGBA")

def dikis(im, pay, yaricap, renk=(255, 255, 255, 170), en=10, adim=34):
    d = ImageDraw.Draw(im)
    x0, y0, x1, y1 = pay, pay, N - pay, N - pay
    # yuvarlak köşeli dikdörtgen çevresinde kesik çizgi
    import math
    yol = []
    r = yaricap
    def yay(cx, cy, a0, a1):
        for i in range(24):
            a = math.radians(a0 + (a1 - a0) * i / 23); yol.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    yol.append((x0 + r, y0)); yol.append((x1 - r, y0)); yay(x1 - r, y0 + r, -90, 0)
    yol.append((x1, y1 - r)); yay(x1 - r, y1 - r, 0, 90); yol.append((x0 + r, y1)); yay(x0 + r, y1 - r, 90, 180)
    yol.append((x0, y0 + r)); yay(x0 + r, y0 + r, 180, 270)
    # yolu eşit aralıklı noktalara böl
    nok = []
    for (ax, ay), (bx, by) in zip(yol, yol[1:] + yol[:1]):
        L = math.hypot(bx - ax, by - ay); k = max(1, int(L / 2))
        for i in range(k): nok.append((ax + (bx - ax) * i / k, ay + (by - ay) * i / k))
    toplam = 0; ciz = True; bas = nok[0]
    for p, q in zip(nok, nok[1:]):
        toplam += math.hypot(q[0] - p[0], q[1] - p[1])
        if toplam >= (adim * 0.62 if ciz else adim * 0.38):
            if ciz: d.line([bas, q], fill=renk, width=en)
            ciz = not ciz; toplam = 0; bas = q

def golge(katman, kayma=(0, 18), bulanik=22, opak=0.35):
    a = katman.split()[3].filter(ImageFilter.GaussianBlur(bulanik))
    g = Image.new("RGBA", katman.size, (60, 30, 15, 0)); g.putalpha(a.point(lambda v: int(v * opak)))
    s = Image.new("RGBA", katman.size, (0, 0, 0, 0)); s.alpha_composite(g, kayma); return s

def on_plan():
    on = Image.new("RGBA", (N, N), (0, 0, 0, 0))
    c = Image.open(cocuk_yol).convert("RGBA")
    bb = c.getbbox(); c = c.crop(bb).transpose(Image.FLIP_LEFT_RIGHT)  # gözleri balona baksın
    olc = 1010 / c.width if c.width > c.height else 980 / c.height
    c = c.resize((int(c.width * olc), int(c.height * olc)), Image.LANCZOS)
    kat = Image.new("RGBA", (N, N), (0, 0, 0, 0)); kat.alpha_composite(c, ((N - c.width) // 2 - 70, N - c.height + 40) if True else (0, 0))
    on.alpha_composite(golge(kat)); on.alpha_composite(kat)
    # düşünce balonu (keçe krem) + vazo
    bal = Image.new("RGBA", (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(bal)
    d.ellipse([640, 90, 960, 360], fill=KREM + (255,))
    d.ellipse([600, 360, 660, 420], fill=KREM + (255,)); d.ellipse([570, 430, 604, 464], fill=KREM + (255,))
    vazo = Image.open(os.path.join(doku, "Simgeler", "vazo.png")).convert("RGBA").resize((190, 190), Image.LANCZOS)
    renkli = Image.new("RGBA", vazo.size, VAZO + (255,)); renkli.putalpha(vazo.split()[3])
    bal.alpha_composite(renkli, (672, 130))
    on.alpha_composite(golge(bal, (0, 12), 14, 0.3)); on.alpha_composite(bal)
    # balonun ünlem işareti (yaramazlık geliyor)
    d2 = ImageDraw.Draw(on)
    d2.rounded_rectangle([872, 140, 906, 258], radius=17, fill=(200, 96, 74, 255)); d2.ellipse([870, 272, 908, 310], fill=(200, 96, 74, 255))
    return on

arka = kece_zemin(TURUNCU, N)
on = on_plan()
tam = arka.copy(); dikis(tam, 46, 150); tam.alpha_composite(on)
tam.convert("RGB").save(os.path.join(cikti, "Ikon_1024.png"))
arka.convert("RGB").save(os.path.join(cikti, "Ikon_Arka.png"))
# uyarlanabilir ön plan: güvenli bölge ortadaki %66; ön planı %80'e küçült
k = on.resize((int(N * 0.8), int(N * 0.8)), Image.LANCZOS); onA = Image.new("RGBA", (N, N), (0, 0, 0, 0)); onA.alpha_composite(k, (int(N * 0.1), int(N * 0.1)))
onA.save(os.path.join(cikti, "Ikon_On.png"))
print("tamam")
