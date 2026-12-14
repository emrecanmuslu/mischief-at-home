# -*- coding: utf-8 -*-
"""Mağaza ekran görüntüsü çerçeveleyici (Tasarim/Magaza/ekran_goruntusu_plani.md).

Ham Unity yakalamalarını (1290x2796, oyun içi Play modu) keçe dokulu arka plana, dikişli bir pencereye koyar,
üstüne Baloo yazılı başlık ekler. Çıktı: ios_tr, ios_en (1290x2796), play_tr, play_en (1080x1920),
feature_1024x500.png ve onizleme_tr.png.

Kullanım:  python -I Araclar/Magaza/cerceve.py <Magaza_Gorselleri klasörü>
Ham görüntüler <klasör>/raw/ altında beklenir. Ham görüntü asla esnetilmez: yalnız eşit ölçeklenir ve kırpılır.
"""
import math
import os
import random
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops

KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
FONT = os.path.join(KOK, "Assets", "_Oyun", "Fontlar", "Baloo2-ExtraBold.ttf")
KECE = os.path.join(KOK, "Assets", "_Oyun", "Arayuz", "Doku", "Kece.png")

KREM = (251, 243, 228)
KAHVE = (74, 52, 38)
HARDAL = (226, 164, 65)
KIREMIT = (200, 96, 74)
CAMGOBEGI = (47, 127, 122)
IPUCU = (255, 214, 107)  # oyundaki ipucu noktalarının rengi
HAM = "raw"  # ham görüntü klasörü; İngilizce set raw_en/ (oyun İngilizce yakalandı) kullanır


def hx(s):
    s = s.lstrip("#")
    return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))


# ---------------------------------------------------------------- düzen (plan bölüm "Yerleşim")
DUZEN = {
    "ios": dict(W=1290, H=2796, bant=520, kutu=(90, 1200), punto=128, punto2=112, kontur=10, golge=8,
                pen=(60, 560, 1230, 2736), yaricap=56, dikis=18, dikisK=6, tire=(22, 14),
                bol=((60, 560, 1230, 1620), (60, 1676, 1230, 2736)), damga=220),
    "play": dict(W=1080, H=1920, bant=384, kutu=(70, 1010), punto=104, punto2=90, kontur=8, golge=7,
                 pen=(50, 414, 1030, 1880), yaricap=46, dikis=15, dikisK=5, tire=(18, 12),
                 bol=((50, 414, 1030, 1124), (50, 1170, 1030, 1880)), damga=180),
}

# ---------------------------------------------------------------- çekimler
# ust: ham görüntüde pencereye giren bölgenin üst kenarı (ham piksel). Varsayılan 0: üst HUD kalır, alttaki
# ipucu düğmesi/sayacı pencere dışında kalır. ust_play: Play (1080x1920) için ayrı kırpma üstü.
CEKIM = [
    dict(no=1, renk="#e2a441", en="Outsmart the toddler!", tr="Minik yaramazı atlat!", bolunmus=True,
         ust=("01a_yanlis.png", 640), alt=("01b_dogru.png", 640)),
    dict(no=2, dosya="02_un.png", renk="#c8604a", en="Wrong move? POOF!", tr="Yanlış hamle? PUF!",
         vurgu=("POOF!", "PUF!"), ust=0, ust_play=300),
    dict(no=3, dosya="03_priz.png", renk="#7d6aa8", en="Slow-mo. Think fast!", tr="Ağır çekim: çabuk düşün!", ust=0, ust_play=330),
    dict(no=4, dosya="04_kedi.png", renk="#5f9488", en="The cat's on your team", tr="Kedi de senin takımda", ust=0, ust_play=300),
    dict(no=5, dosya="05_ruj.png", renk="#d9704e", en="Trade trouble for toys", tr="Ruju al, kalemi ver", ust=0, ust_play=300),
    dict(no=6, dosya="06_kurabiye.png", renk="#e2a441", en="Every fix, a new plan!", tr="Her çözüme yeni plan!", ust=0, ust_play=300),
    dict(no=7, dosya="07_harita.png", renk="#8a6a55", en="40 levels of mischief", tr="40 seviye yaramazlık",
         vurgu=("40",), ust=0),
    dict(no=8, renk="#5f9488", en="Daily gifts, weekly race", tr="Hediye + haftalık yarış", ikili=True),
]


# ---------------------------------------------------------------- yardımcılar
def yuvarlak_maske(w, h, r, ss=3):
    m = Image.new("L", (w * ss, h * ss), 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, w * ss - 1, h * ss - 1), r * ss, fill=255)
    return m.resize((w, h), Image.LANCZOS)


def yuvarlak_cevre(x0, y0, x1, y1, r, adim=2.0):
    """Yuvarlak köşeli dikdörtgenin çevresi boyunca sık nokta listesi (saat yönünde)."""
    pts = []

    def yay(cx, cy, a0, a1):
        n = max(4, int(abs(a1 - a0) * r / adim))
        for i in range(n + 1):
            a = a0 + (a1 - a0) * i / n
            pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))

    def cizgi(ax, ay, bx, by):
        L = math.hypot(bx - ax, by - ay)
        n = max(1, int(L / adim))
        for i in range(n + 1):
            pts.append((ax + (bx - ax) * i / n, ay + (by - ay) * i / n))

    cizgi(x0 + r, y0, x1 - r, y0)
    yay(x1 - r, y0 + r, -math.pi / 2, 0)
    cizgi(x1, y0 + r, x1, y1 - r)
    yay(x1 - r, y1 - r, 0, math.pi / 2)
    cizgi(x1 - r, y1, x0 + r, y1)
    yay(x0 + r, y1 - r, math.pi / 2, math.pi)
    cizgi(x0, y1 - r, x0, y0 + r)
    yay(x0 + r, y0 + r, math.pi, 1.5 * math.pi)
    return pts


def tireli(dr, pts, tire, bos, renk, kalinlik, kapali=True):
    """Nokta dizisi boyunca kesikli dikiş çizer (uçları yuvarlak)."""
    if kapali:
        pts = pts + [pts[0]]
    # toplam uzunluk, deseni eşit dağıt
    seg = [math.hypot(pts[i + 1][0] - pts[i][0], pts[i + 1][1] - pts[i][1]) for i in range(len(pts) - 1)]
    L = sum(seg)
    per = tire + bos
    n = max(1, round(L / per))
    olcek = L / (n * per)
    tire, bos = tire * olcek, bos * olcek
    d = 0.0
    ciz = True
    kalan = tire
    cur = []
    for i, s in enumerate(seg):
        ax, ay = pts[i]
        bx, by = pts[i + 1]
        t = 0.0
        while s > 0 and t < s:
            adim = min(kalan, s - t)
            px, py = ax + (bx - ax) * t / s, ay + (by - ay) * t / s
            qx, qy = ax + (bx - ax) * (t + adim) / s, ay + (by - ay) * (t + adim) / s
            if ciz:
                if not cur:
                    cur.append((px, py))
                cur.append((qx, qy))
            t += adim
            kalan -= adim
            if kalan <= 1e-6:
                if ciz and len(cur) > 1:
                    dr.line(cur, fill=renk, width=int(kalinlik), joint="curve")
                    for p in (cur[0], cur[-1]):
                        rr = kalinlik / 2
                        dr.ellipse((p[0] - rr, p[1] - rr, p[0] + rr, p[1] + rr), fill=renk)
                cur = []
                ciz = not ciz
                kalan = tire if ciz else bos
    if ciz and len(cur) > 1:
        dr.line(cur, fill=renk, width=int(kalinlik), joint="curve")


_kece_cache = {}


def kece_doku(w, h):
    key = (w, h)
    if key not in _kece_cache:
        k = Image.open(KECE).convert("LA")
        l = np.asarray(k.getchannel(0)).astype(np.float32) / 255.0
        a = np.asarray(k.getchannel(1)).astype(np.float32) / 255.0
        v = l * a + (1 - a)  # beyaz üstüne
        v = (v - v.mean()) / max(v.std(), 1e-4)
        tile = Image.fromarray(np.uint8(np.clip(128 + v * 40, 0, 255)))
        tile = tile.resize((384, 384), Image.LANCZOS)
        big = Image.new("L", (w, h))
        for y in range(0, h, 384):
            for x in range(0, w, 384):
                big.paste(tile, (x, y))
        _kece_cache[key] = (np.asarray(big).astype(np.float32) - 128) / 40.0
    return _kece_cache[key]


def arka_plan(w, h, renk, tohum=1):
    """Düz renk + keçe dokusu + ince gren + seyrek açık puantiye."""
    rng = np.random.default_rng(tohum)
    c = np.array(renk, np.float32)
    img = np.ones((h, w, 3), np.float32) * c
    k = kece_doku(w, h)
    img *= (1 + 0.018 * k)[..., None]
    g = rng.normal(0, 1, (h // 2 + 1, w // 2 + 1)).astype(np.float32)
    g = np.asarray(Image.fromarray(np.uint8(np.clip(128 + g * 50, 0, 255))).resize((w, h), Image.BICUBIC)
                   .filter(ImageFilter.GaussianBlur(1.2))).astype(np.float32)
    img *= (1 + 0.035 * (g - 128) / 50)[..., None]
    out = Image.fromarray(np.uint8(np.clip(img, 0, 255)))
    # puantiye (şaşırtmalı ızgara)
    nokta = Image.new("L", (w, h), 0)
    nd = ImageDraw.Draw(nokta)
    ar = round(w / 9.5)
    rr = ar * 0.11
    for j, y in enumerate(range(-ar, h + ar, ar)):
        for x in range(-ar, w + ar, ar):
            xx = x + (ar / 2 if j % 2 else 0)
            nd.ellipse((xx - rr, y - rr, xx + rr, y + rr), fill=255)
    nokta = nokta.filter(ImageFilter.GaussianBlur(1.5))
    acik = Image.new("RGB", (w, h), tuple(min(255, int(v * 0.6 + 255 * 0.4)) for v in renk))
    out = Image.composite(acik, out, nokta.point(lambda v: v * 0.30))
    return out


def golge_bas(taban, maske, x, y, ofset, bulanik, opak):
    w, h = maske.size
    pad = bulanik * 3
    m = Image.new("L", (w + pad * 2, h + pad * 2), 0)
    m.paste(maske, (pad, pad))
    m = m.filter(ImageFilter.GaussianBlur(bulanik)).point(lambda v: int(v * opak))
    koyu = Image.new("RGB", m.size, (40, 26, 18))
    taban.paste(koyu, (x - pad, y - pad + ofset), m)


def pencere_koy(taban, icerik, kutu, D, ciz_dikis=True):
    """İçeriği yuvarlak, dikişli pencere olarak tabana basar (gölgeli)."""
    x0, y0, x1, y1 = kutu
    w, h = x1 - x0, y1 - y0
    assert icerik.size == (w, h), (icerik.size, (w, h))
    m = yuvarlak_maske(w, h, D["yaricap"])
    golge_bas(taban, m, x0, y0, 12 * w // 1170 or 10, 24 * w // 1170 or 20, 0.25)
    ic = icerik.convert("RGB").copy()
    if ciz_dikis:
        ss = 2
        kat = Image.new("RGBA", (w * ss, h * ss), (0, 0, 0, 0))
        kd = ImageDraw.Draw(kat)
        d = D["dikis"] * ss
        pts = yuvarlak_cevre(d, d, w * ss - 1 - d, h * ss - 1 - d, max(4, D["yaricap"] * ss - d))
        t, b = D["tire"]
        # dikişin hafif gölgesi, sonra krem iplik
        gol = Image.new("RGBA", kat.size, (0, 0, 0, 0))
        tireli(ImageDraw.Draw(gol), [(p[0], p[1] + 2 * ss) for p in pts], t * ss, b * ss, (60, 40, 30, 110),
               D["dikisK"] * ss)
        gol = gol.filter(ImageFilter.GaussianBlur(2 * ss))
        kat = Image.alpha_composite(gol, kat)
        tireli(ImageDraw.Draw(kat), pts, t * ss, b * ss, KREM + (255,), D["dikisK"] * ss)
        kat = kat.resize((w, h), Image.LANCZOS)
        ic = Image.alpha_composite(ic.convert("RGBA"), kat).convert("RGB")
    taban.paste(ic, (x0, y0), m)


def ham_kirp(ham, w, h, ust, cizimler=None):
    """Ham görüntüyü pencere genişliğine eşit ölçekler (esnetmeden), ust'ten itibaren h kadar kırpar."""
    s = w / ham.width
    im = ham.resize((w, round(ham.height * s)), Image.LANCZOS)
    if cizimler:
        im = cizimler(im, s)
    y = round(ust * s)
    y = max(0, min(y, im.height - h))
    return im.crop((0, y, w, y + h))


# ---------------------------------------------------------------- başlık
def satirlara_bol(metin, font, genislik):
    kel = metin.split()
    if font.getlength(metin) <= genislik:
        return [metin]
    en_iyi = None
    for i in range(1, len(kel)):
        a, b = " ".join(kel[:i]), " ".join(kel[i:])
        m = max(font.getlength(a), font.getlength(b))
        if en_iyi is None or m < en_iyi[0]:
            en_iyi = (m, [a, b])
    return en_iyi[1]


def baslik(taban, metin, D, vurgu=(), vurgu_renk=HARDAL):
    x0, x1 = D["kutu"]
    gen = x1 - x0
    punto = D["punto"]
    font = ImageFont.truetype(FONT, punto)
    satir = [metin] if font.getlength(metin) <= gen else None
    if satir is None:
        punto = D["punto2"]
        while True:
            font = ImageFont.truetype(FONT, punto)
            satir = satirlara_bol(metin, font, gen)
            if len(satir) <= 2 and max(font.getlength(s) for s in satir) <= gen:
                break
            punto -= 2
    asc, desc = font.getmetrics()
    ara = round(punto * 1.05)
    # Baloo'nun dikey metrikleri bol: görünür yükseklik büyük harf ve aşağı uzantıya göre ortalanır
    kutu_h = (len(satir) - 1) * ara + punto * 0.92
    y_ust = (D["bant"] - kutu_h) / 2 + punto * 0.02 + D["bant"] * 0.03
    kat = Image.new("RGBA", taban.size, (0, 0, 0, 0))
    kd = ImageDraw.Draw(kat)
    golge = Image.new("L", taban.size, 0)
    gd = ImageDraw.Draw(golge)
    for i, s in enumerate(satir):
        w = font.getlength(s)
        x = (taban.width - w) / 2
        y = y_ust + i * ara
        # harflerin görünür tepesine hizala
        bb = font.getbbox("ÇĞİŞÖÜ")
        yy = y - bb[1] * 0.0 - (asc - punto * 0.92) * 0.55
        gd.text((x, yy + D["golge"]), s, font=font, fill=255, stroke_width=D["kontur"], stroke_fill=255)
        cx = x
        for j, k in enumerate(s.split(" ")):
            renk = vurgu_renk if k in vurgu else KREM
            kd.text((cx, yy), k, font=font, fill=renk, stroke_width=D["kontur"], stroke_fill=KAHVE)
            cx += font.getlength(k + " ")
    golge = golge.filter(ImageFilter.GaussianBlur(D["golge"] * 0.8)).point(lambda v: int(v * 0.38))
    taban.paste(Image.new("RGB", taban.size, (50, 32, 22)), (0, 0), golge)
    taban.paste(kat, (0, 0), kat)


# ---------------------------------------------------------------- çizim katmanları: yardımcı el, ipucu yolu, damga
def _kapsul_cevre(a, b, r, adim=2.0):
    ax, ay = a
    bx, by = b
    ang = math.atan2(by - ay, bx - ax)
    pts = []
    n = max(8, int(math.pi * r / adim))
    for i in range(n + 1):  # b ucu yarım daire
        t = ang - math.pi / 2 + math.pi * i / n
        pts.append((bx + r * math.cos(t), by + r * math.sin(t)))
    for i in range(n + 1):  # a ucu yarım daire
        t = ang + math.pi / 2 + math.pi * i / n
        pts.append((ax + r * math.cos(t), ay + r * math.sin(t)))
    return pts


def _elips_cevre(cx, cy, rx, ry, rot=0.0, adim=2.0):
    n = max(24, int(math.pi * (rx + ry) / adim))
    c, s = math.cos(rot), math.sin(rot)
    return [(cx + rx * math.cos(2 * math.pi * i / n) * c - ry * math.sin(2 * math.pi * i / n) * s,
             cy + rx * math.cos(2 * math.pi * i / n) * s + ry * math.sin(2 * math.pi * i / n) * c) for i in range(n)]


def _icerle(pts, cx, cy, d):
    out = []
    for x, y in pts:
        L = math.hypot(x - cx, y - cy) or 1
        out.append((x - (x - cx) / L * d, y - (y - cy) / L * d))
    return out


def yardimci_el(boy=1.0):
    """Simgedeki 'parlayan yardımcı el'in keçe çizimi: sağdan uzanan, avuç aşağı el. RGBA, uç noktası döner."""
    ss = 3
    W, H = 1150, 620
    kat = Image.new("RGBA", (W * ss, H * ss), (0, 0, 0, 0))
    maske = Image.new("L", kat.size, 0)
    md = ImageDraw.Draw(maske)
    S = lambda p: (p[0] * ss, p[1] * ss)
    parcalar = [
        ("k", (1250, 205), (640, 262), 102),        # kol
        ("e", (520, 292, 175, 118, -0.08)),         # avuç
        ("k", (455, 370), (268, 418), 34),          # serçe
        ("k", (445, 330), (205, 362), 38),          # yüzük
        ("k", (440, 285), (170, 296), 40),          # orta
        ("k", (450, 238), (205, 236), 39),          # işaret
        ("k", (560, 360), (395, 440), 44),          # baş parmak
    ]
    renk_govde = (250, 237, 212)
    renk_kenar = (226, 196, 150)
    for p in parcalar:
        if p[0] == "k":
            cev = _kapsul_cevre(p[1], p[2], p[3])
            mx, my = (p[1][0] + p[2][0]) / 2, (p[1][1] + p[2][1]) / 2
            ic = []
            # kapsülü kendi ekseni boyunca içerle
            ax, ay = p[1]; bx, by = p[2]
            for x, y in cev:
                # en yakın eksen noktası
                vx, vy = bx - ax, by - ay
                t = max(0, min(1, ((x - ax) * vx + (y - ay) * vy) / (vx * vx + vy * vy)))
                qx, qy = ax + vx * t, ay + vy * t
                L = math.hypot(x - qx, y - qy) or 1
                ic.append((x - (x - qx) / L * 13, y - (y - qy) / L * 13))
        else:
            cx, cy, rx, ry, rot = p[1]
            cev = _elips_cevre(cx, cy, rx, ry, rot)
            ic = _elips_cevre(cx, cy, rx - 14, ry - 14, rot)
        parca = Image.new("L", kat.size, 0)
        ImageDraw.Draw(parca).polygon([S(q) for q in cev], fill=255)
        md.polygon([S(q) for q in cev], fill=255)
        # parça: kenar rengi + içte gövde rengi + dikiş
        pk = Image.new("RGBA", kat.size, renk_kenar + (255,))
        ici = parca.filter(ImageFilter.MinFilter(9))
        govde = Image.new("RGBA", kat.size, renk_govde + (255,))
        pk.paste(govde, (0, 0), ici.filter(ImageFilter.GaussianBlur(4)))
        pd = ImageDraw.Draw(pk)
        tireli(pd, [S(q) for q in ic], 13 * ss, 9 * ss, (236, 206, 160, 255), 4 * ss, kapali=True)
        pk.putalpha(parca)
        # alttaki parçaya hafif gölge
        gol = parca.filter(ImageFilter.GaussianBlur(5 * ss)).point(lambda v: int(v * 0.35))
        gk = Image.new("RGBA", kat.size, (150, 100, 50, 0))
        gk.putalpha(ImageChops.offset(gol, 0, 4 * ss))
        kat = Image.alpha_composite(kat, gk)
        kat = Image.alpha_composite(kat, pk)
    # dış kenarda dışarı taşmayan gölgeleri kırp
    a = ImageChops.multiply(kat.getchannel("A"), maske.filter(ImageFilter.MaxFilter(3)))
    kat.putalpha(a)
    # sıcak ışıltı
    pad = 60 * ss
    son = Image.new("RGBA", (kat.width + pad * 2, kat.height + pad * 2), (0, 0, 0, 0))
    big = Image.new("L", son.size, 0)
    big.paste(maske, (pad, pad))
    for r, op in ((48, 0.55), (18, 0.6)):
        gl = big.filter(ImageFilter.GaussianBlur(r * ss)).point(lambda v, op=op: int(min(255, v * op * 1.6)))
        gk = Image.new("RGBA", son.size, IPUCU + (0,))
        gk.putalpha(gl)
        son = Image.alpha_composite(son, gk)
    k2 = Image.new("RGBA", son.size, (0, 0, 0, 0))
    k2.paste(kat, (pad, pad))
    son = Image.alpha_composite(son, k2)
    son = son.resize((round(son.width / ss * boy), round(son.height / ss * boy)), Image.LANCZOS)
    uc = ((205 + 60) * boy, (236 + 60) * boy)  # işaret parmağı ucu (son görüntüde)
    return son, uc


def el_koy(im, uc_hedef, boy, aci=0.0):
    el, uc = yardimci_el(boy)
    if aci:
        cx, cy = el.width / 2, el.height / 2
        el2 = el.rotate(aci, resample=Image.BICUBIC, expand=True)
        r = math.radians(aci)
        dx, dy = uc[0] - cx, uc[1] - cy
        ux = dx * math.cos(r) + dy * math.sin(r)
        uy = -dx * math.sin(r) + dy * math.cos(r)
        uc = (el2.width / 2 + ux, el2.height / 2 + uy)
        el = el2
    x, y = round(uc_hedef[0] - uc[0]), round(uc_hedef[1] - uc[1])
    base = im.convert("RGBA")
    kat = Image.new("RGBA", base.size, (0, 0, 0, 0))
    kat.paste(el, (x, y), el)
    return Image.alpha_composite(base, kat).convert("RGB")


def ipucu_yolu(im, a, b, kontrol, olcek=1.0):
    """Oyundaki ipucu gibi sarı nokta yolu (ikinci dereceden eğri) + hedefte halka."""
    base = im.convert("RGBA")
    kat = Image.new("RGBA", base.size, (0, 0, 0, 0))
    kd = ImageDraw.Draw(kat)
    # eğri uzunluğu boyunca eşit aralık
    ornek = [((1 - t) ** 2 * a[0] + 2 * (1 - t) * t * kontrol[0] + t * t * b[0],
              (1 - t) ** 2 * a[1] + 2 * (1 - t) * t * kontrol[1] + t * t * b[1]) for t in np.linspace(0, 1, 400)]
    uz = [0.0]
    for i in range(1, len(ornek)):
        uz.append(uz[-1] + math.hypot(ornek[i][0] - ornek[i - 1][0], ornek[i][1] - ornek[i - 1][1]))
    ara = 44 * olcek
    n = int(uz[-1] / ara)
    r = 11 * olcek
    noktalar = []
    for i in range(1, n):
        hedef = i * uz[-1] / n
        k = next(j for j in range(len(uz)) if uz[j] >= hedef)
        noktalar.append(ornek[k])
    for x, y in noktalar:
        kd.ellipse((x - r, y - r, x + r, y + r), fill=IPUCU + (255,))
    gl = kat.getchannel("A").filter(ImageFilter.GaussianBlur(9 * olcek)).point(lambda v: int(v * 0.9))
    parilti = Image.new("RGBA", base.size, (255, 236, 170, 0))
    parilti.putalpha(gl)
    base = Image.alpha_composite(base, parilti)
    base = Image.alpha_composite(base, kat)
    return base.convert("RGB")


def damga(boyut, iyi):
    ss = 3
    S = boyut * ss
    pad = 30 * ss
    im = Image.new("RGBA", (S + pad * 2, S + pad * 2), (0, 0, 0, 0))
    m = Image.new("L", im.size, 0)
    ImageDraw.Draw(m).ellipse((pad, pad, pad + S, pad + S), fill=255)
    gol = m.filter(ImageFilter.GaussianBlur(10 * ss)).point(lambda v: int(v * 0.35))
    gk = Image.new("RGBA", im.size, (40, 26, 18, 0))
    gk.putalpha(ImageChops.offset(gol, 0, 8 * ss))
    im = Image.alpha_composite(im, gk)
    renk = CAMGOBEGI if iyi else KIREMIT
    d = ImageDraw.Draw(im)
    d.ellipse((pad, pad, pad + S, pad + S), fill=renk + (255,))
    ic = 0.085 * S
    pts = _elips_cevre(pad + S / 2, pad + S / 2, S / 2 - ic, S / 2 - ic, adim=2 * ss)
    tireli(d, pts, 0.07 * S, 0.045 * S, KREM + (255,), 0.024 * S)
    c = pad + S / 2
    k = 0.09 * S
    if iyi:
        yol = [(c - 0.22 * S, c + 0.01 * S), (c - 0.06 * S, c + 0.17 * S), (c + 0.23 * S, c - 0.16 * S)]
        d.line(yol, fill=KREM + (255,), width=int(k), joint="curve")
        for p in (yol[0], yol[-1], yol[1]):
            d.ellipse((p[0] - k / 2, p[1] - k / 2, p[0] + k / 2, p[1] + k / 2), fill=KREM + (255,))
    else:
        u = 0.19 * S
        for a_, b_ in (((c - u, c - u), (c + u, c + u)), ((c - u, c + u), (c + u, c - u))):
            d.line((a_, b_), fill=KREM + (255,), width=int(k))
            for p in (a_, b_):
                d.ellipse((p[0] - k / 2, p[1] - k / 2, p[0] + k / 2, p[1] + k / 2), fill=KREM + (255,))
    im = im.rotate(-12 if iyi else 12, resample=Image.BICUBIC)
    return im.resize((im.width // ss, im.height // ss), Image.LANCZOS)


# ---------------------------------------------------------------- çekim çizimleri (ham koordinatlarda)
def cizim_dogru(im, s):
    """Çekim 1 doğru: vazo masadan duvar rafına (oyunun gerçek ipucu rengiyle yol) + yardımcı el."""
    im = ipucu_yolu(im, (990 * s, 1560 * s), (1030 * s, 1000 * s), (760 * s, 1280 * s), olcek=s / 0.907)
    im = el_koy(im, (1128 * s, 905 * s), boy=0.36 * s / 0.907, aci=-30)
    return im


# ---------------------------------------------------------------- çekim 8: iki pano yan yana
# Pano geometrisi ham yakalamalarda ölçüldü (1290x2796): kart gövdesi, başlık şeridi, kapat düğmesi.
PANO = {
    "08a_takvim.png": dict(kart=(133, 652, 1156, 1838),  # alt: "AL" düğmesinin altından kesilir (reklam düğmesi görünmez)
                           serit=(260, 555, 1025, 738), kapat=(1092, 692, 71)),
    "08b_siralama.png": dict(kart=(169, 689, 1120, 2112), serit=(260, 592, 1025, 772), kapat=(1062, 728, 72)),
}


def pano_kes(kok, dosya):
    ham = Image.open(os.path.join(kok, HAM, dosya)).convert("RGB")
    g = PANO[dosya]
    ss = 2
    m = Image.new("L", (ham.width * ss, ham.height * ss), 0)
    md = ImageDraw.Draw(m)
    S = lambda t: tuple(v * ss for v in t)
    md.rounded_rectangle(S(g["kart"]), 62 * ss, fill=255)
    sx0, sy0, sx1, sy1 = g["serit"]
    md.rounded_rectangle(S((sx0, sy0, sx1, sy1)), (sy1 - sy0) // 2 * ss, fill=255)
    cx, cy, r = g["kapat"]
    md.ellipse(S((cx - r, cy - r, cx + r, cy + r)), fill=255)
    m = m.resize(ham.size, Image.LANCZOS)
    kx0, ky0, kx1, ky1 = g["kart"]
    kut = (min(kx0, sx0) - 4, sy0 - 4, max(kx1, cx + r) + 4, ky1 + 4)
    pano = ham.crop(kut).convert("RGBA")
    pano.putalpha(m.crop(kut))
    return pano


def ikili_icerik(w, h, kok, olcek_k):
    takvim = pano_kes(kok, "08a_takvim.png")
    sira = pano_kes(kok, "08b_siralama.png")
    # zemin: oyunun ana menüsündeki gibi bej keçe (arkadaki panolar karışmasın diye ham menü kullanılmaz)
    z = arka_plan(w, h, (214, 196, 168), tohum=8).convert("RGBA")
    def koy(z, p, cx, cy, olc, aci):
        p = p.resize((round(p.width * olc), round(p.height * olc)), Image.LANCZOS)
        a = p.getchannel("A")
        gol = Image.new("RGBA", (p.width + 120, p.height + 120), (40, 26, 18, 0))
        ga = Image.new("L", gol.size, 0)
        ga.paste(a, (60, 60))
        gol.putalpha(ga.filter(ImageFilter.GaussianBlur(22 * olcek_k)).point(lambda v: int(v * 0.45)))
        gol = gol.rotate(aci, resample=Image.BICUBIC, expand=True)
        p = p.rotate(aci, resample=Image.BICUBIC, expand=True)
        z.alpha_composite(gol, (round(cx - gol.width / 2), round(cy - gol.height / 2 + 14 * olcek_k)))
        z.alpha_composite(p, (round(cx - p.width / 2), round(cy - p.height / 2)))
        return z
    olc = 0.62 * min(w / 1170, h / 2176)  # Play penceresi daha basık: yüksekliğe göre sığdır
    z = koy(z, takvim, w * 0.31, h * 0.262, olc, 4)
    z = koy(z, sira, w * 0.69, h * 0.735, olc * 1.04, -4)
    return z.convert("RGB")


# ---------------------------------------------------------------- bir sayfa
def sayfa(c, dil, bicim, kok):
    D = DUZEN[bicim]
    W, H = D["W"], D["H"]
    renk = hx(c["renk"])
    taban = arka_plan(W, H, renk, tohum=c["no"])
    metin = c[dil]
    vurgu = c.get("vurgu", ())
    vr = HARDAL if renk != HARDAL else KIREMIT
    baslik(taban, metin, D, vurgu, vr)
    if c.get("bolunmus"):
        for (dosya, ust), kutu, iyi in ((c["ust"], D["bol"][0], False), (c["alt"], D["bol"][1], True)):
            x0, y0, x1, y1 = kutu
            ham = Image.open(os.path.join(kok, HAM, dosya)).convert("RGB")
            ic = ham_kirp(ham, x1 - x0, y1 - y0, ust, cizim_dogru if iyi else None)
            pencere_koy(taban, ic, kutu, D)
            dm = damga(D["damga"], iyi)
            cx, cy = x1 - D["damga"] * 0.5, y0 + D["damga"] * 0.2  # köşeye yapışık etiket
            taban.paste(dm, (round(cx - dm.width / 2), round(cy - dm.height / 2)), dm)
    elif c.get("ikili"):
        x0, y0, x1, y1 = D["pen"]
        ic = ikili_icerik(x1 - x0, y1 - y0, kok, (x1 - x0) / 1170)
        pencere_koy(taban, ic, D["pen"], D)
    else:
        x0, y0, x1, y1 = D["pen"]
        ham = Image.open(os.path.join(kok, HAM, c["dosya"])).convert("RGB")
        assert ham.size == (1290, 2796), (c["dosya"], ham.size)
        # Play penceresi daha basık: kırpma üstü çekime göre ayrı (HUD şeridi yarım kalmasın, çocuk tam görünsün)
        ic = ham_kirp(ham, x1 - x0, y1 - y0, c.get("ust_" + bicim, c["ust"]))
        pencere_koy(taban, ic, D["pen"], D)
    return taban


# ---------------------------------------------------------------- tanıtım görseli 1024x500
def tanitim(kok):
    ss = 2
    W, H = 1024 * ss, 500 * ss
    taban = arka_plan(W, H, HARDAL, tohum=99)
    # sağ: oyun içi salon (Seviye 1, çocuk vazoya koşuyor) + yardımcı el + ipucu yolu
    ham = Image.open(os.path.join(kok, "raw", "00_feature_kaynak.png")).convert("RGB")
    px0, py0, px1, py1 = 478 * ss, 42 * ss, 972 * ss, 458 * ss
    w, h = px1 - px0, py1 - py0
    kaynak = (40, 760, 1290, 760 + round(1250 * h / w))
    s = w / (kaynak[2] - kaynak[0])
    im = ham.crop(kaynak).resize((w, round((kaynak[3] - kaynak[1]) * s)), Image.LANCZOS)
    T = lambda x, y: ((x - kaynak[0]) * s, (y - kaynak[1]) * s)
    im = ipucu_yolu(im, T(1150, 1235), T(1080, 860), T(930, 1020), olcek=s * 1.15)
    im = el_koy(im, T(1214, 1305), boy=0.52 * s * 1.1, aci=-18)
    im = im.crop((0, 0, w, h))
    Dt = dict(yaricap=30 * ss, dikis=10 * ss, dikisK=3.2 * ss, tire=(12 * ss, 8 * ss))
    pencere_koy(taban, im, (px0, py0, px1, py1), Dt)
    # sol: keçe logo panosu (oyun içi logonun düzeni: "Mischief" kahve, "at Home" kiremit)
    bx0, by0, bx1, by1 = 60 * ss, 132 * ss, 432 * ss, 368 * ss
    bw, bh = bx1 - bx0, by1 - by0
    pano = arka_plan(bw, bh, (238, 226, 204), tohum=7)
    p1 = 96 * ss
    while ImageFont.truetype(FONT, p1).getlength("Mischief") > bw - 2 * 44 * ss:  # dikişin içinde kalsın
        p1 -= 2
    f1 = ImageFont.truetype(FONT, p1)
    f2 = ImageFont.truetype(FONT, round(p1 * 0.54))
    pd = ImageDraw.Draw(pano)
    for f, t, y, rr in ((f1, "Mischief", 0.40, KAHVE), (f2, "at Home", 0.74, KIREMIT)):
        tw = f.getlength(t)
        bb = f.getbbox(t)
        th = bb[3] - bb[1]
        pd.text(((bw - tw) / 2, bh * y - th / 2 - bb[1]), t, font=f, fill=rr)
    pencere_koy(taban, pano, (bx0, by0, bx1, by1), dict(yaricap=34 * ss, dikis=12 * ss, dikisK=3.5 * ss,
                                                       tire=(13 * ss, 9 * ss)))
    taban = taban.resize((1024, 500), Image.LANCZOS)
    return taban


def onizleme(dosyalar, cikti, gen=280, ara=24):
    ims = [Image.open(d).convert("RGB") for d in dosyalar]
    h = round(ims[0].height * gen / ims[0].width)
    sh = Image.new("RGB", (ara + len(ims) * (gen + ara), h + 2 * ara), (236, 228, 214))
    for i, im in enumerate(ims):
        sh.paste(im.resize((gen, h), Image.LANCZOS), (ara + i * (gen + ara), ara))
    sh.save(cikti)


def main():
    kok = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(KOK), "MischiefAtHome_Derleme",
                                                              "Magaza_Gorselleri")
    secim = sys.argv[2:]  # isteğe bağlı: yalnız bu çekim numaraları
    for bicim in ("ios", "play"):
        for dil in ("tr", "en"):
            global HAM
            HAM = "raw_en" if dil == "en" and os.path.isdir(os.path.join(kok, "raw_en")) else "raw"
            klasor = os.path.join(kok, f"{bicim}_{dil}")
            os.makedirs(klasor, exist_ok=True)
            for c in CEKIM:
                if secim and str(c["no"]) not in secim and "hepsi" not in secim:
                    continue
                im = sayfa(c, dil, bicim, kok)
                yol = os.path.join(klasor, f"{c['no']:02d}.png")
                im.save(yol, optimize=True)
                print(yol, im.size)
    if not secim or "hepsi" in secim or "f" in secim:
        f = tanitim(kok)
        f.convert("RGB").save(os.path.join(kok, "feature_1024x500.png"), optimize=True)
        print("feature", f.size, f.mode)
    if not secim or "hepsi" in secim:
        for dil in ("tr", "en"):
            onizleme([os.path.join(kok, f"ios_{dil}", f"{i:02d}.png") for i in range(1, 9)],
                     os.path.join(kok, f"onizleme_{dil}.png"))


if __name__ == "__main__":
    main()
