"""Keçe pencere (KecePopUp) eşya çizimleri: makas, bant, kadran, sürahi, vana — her biri 3 seçenek.
Kullanım: python -I popup_simge.py <cikis_klasoru> [secim.json]
- Seçenekler <cikis>/Secenek/<esya>_<A|B|C>.png ve karşılaştırma tablosu <cikis>/Secenek/tablo.png
- secim.json verilirse ({"makas":"A",...}) yalnız seçilenler parça parça <cikis>/Popup/<esya>_<parca>.png yazılır
Biçim: renkli keçe parça (lif gürültüsü, kenar koyulaşması, içte beyaz kesik dikiş, altta yumuşak gölge), 512 px, 4x örnekleme.
Renkler oyunun keçe paletinden (Mekanik.Kece*): kırık, doğal tonlar.
"""
import sys, os, json
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

cikis = sys.argv[1]
N, SS = 512, 4
rng = np.random.default_rng(11)

KREM = (245, 232, 204); KAHVE = (115, 77, 51); YESIL = (115, 179, 107); KIRMIZI = (219, 97, 82); SARI = (250, 204, 89)
TURUNCU = (242, 115, 64); CELIK = (199, 204, 214); CELIK2 = (170, 176, 188); AHSAP = (176, 120, 74); MAVI = (96, 150, 196)
CAM = (205, 232, 242); PIRINC = (214, 170, 82); BEYAZ = (250, 248, 242); KOYU = (72, 58, 50); TEAL = (88, 160, 150)


def gurultu(n=N):
    t = np.zeros((n, n))
    for hucre, w in ((16, .45), (64, .35), (256, .2)):
        g = rng.random((hucre, hucre))
        t += w * np.asarray(Image.fromarray((g * 255).astype(np.uint8)).resize((n, n), Image.BICUBIC)) / 255.0
    return (t - t.min()) / (t.max() - t.min())


LIF = gurultu()


def maske(ciz):
    im = Image.new("L", (N * SS, N * SS), 0); d = ImageDraw.Draw(im); ciz(d, SS)
    return np.asarray(im.resize((N, N), Image.LANCZOS)) / 255.0


def asin(im, k):
    """Yuvarlak aşındırma (~k/2 px içeri). MinFilter kare çekirdeği daireyi baklavaya çeviriyordu (2026-12-16: bant_Rulo kenar kırıkları)."""
    b = np.asarray(im.filter(ImageFilter.GaussianBlur(k / 4.1))) / 255.0
    return Image.fromarray((np.clip((b - 0.95) / 0.05, 0, 1) * 255).astype(np.uint8))


def parca(ciz, renk, dikis=True, saydam=1.0):
    """Tek keçe parça RGBA (float)."""
    a = maske(ciz)
    im = Image.fromarray((a * 255).astype(np.uint8))
    ic = np.asarray(asin(im, 15)) / 255.0      # kenardan ~7 px içeri
    ic2 = np.asarray(asin(im, 31)) / 255.0
    kenar = np.clip(a - ic2, 0, 1)                                      # kenar koyulaşması bandı
    c = np.array(renk, float)[None, None, :] / 255.0
    rgb = c * (0.9 + 0.16 * LIF[..., None]) * (1 - 0.16 * kenar[..., None])
    if dikis:
        hat = np.clip(ic - np.asarray(asin(Image.fromarray((ic * 255).astype(np.uint8)), 5)) / 255.0, 0, 1)
        yy, xx = np.mgrid[0:N, 0:N]
        kesik = (((xx + yy) // 9) % 2 == 0) | (((xx - yy) // 9) % 2 == 0) & False
        kesik = ((np.floor(xx / 9) + np.floor(yy / 9)) % 2 == 0)
        h = hat * kesik
        rgb = rgb * (1 - 0.85 * h[..., None]) + 0.85 * h[..., None]
    return np.dstack([np.clip(rgb, 0, 1), a * saydam])


def ust(alt, ustk):
    a1 = ustk[..., 3:4]; a0 = alt[..., 3:4]
    ao = a1 + a0 * (1 - a1)
    rgb = (ustk[..., :3] * a1 + alt[..., :3] * a0 * (1 - a1)) / np.maximum(ao, 1e-6)
    return np.dstack([rgb, ao])


def golgeli(katman):
    a = katman[..., 3]
    g = Image.fromarray((a * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(9))
    g = np.roll(np.asarray(g) / 255.0, (10, 6), axis=(0, 1)) * 0.35
    taban = np.dstack([np.zeros((N, N, 3)) + np.array([0.2, 0.13, 0.08]), g])
    return ust(taban, katman)


def bos():
    return np.zeros((N, N, 4))


def birlestir(parcalar):
    k = bos()
    for p in parcalar: k = ust(k, p)
    return k


def P(pts, s): return [(x * s, y * s) for x, y in pts]


def kaydet(arr, yol):
    os.makedirs(os.path.dirname(yol), exist_ok=True)
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(yol)


# ---------------- MAKAS (iki yarım: A üst bıçak+sap, B alt bıçak+sap; vida ayrı) -----------------
def makas(tur):
    sap = {"A": TURUNCU, "B": KIRMIZI, "C": YESIL}[tur]
    def yarim(ust_mu):
        sg = -1 if ust_mu else 1
        def bicak(d, s):
            if tur == "C":   # çocuk makası: kısa, ucu yuvarlak
                d.polygon(P([(250, 256), (420, 256 + sg * 10), (430, 256 + sg * 30), (250, 256 + sg * 36)], s), fill=255)
                d.ellipse(P([(404, 256 + sg * 4 - 16), (444, 256 + sg * 4 + 24)], s) if sg > 0 else P([(404, 256 - 36), (444, 256 + 4)], s), fill=255)
            else:
                d.polygon(P([(240, 256), (470, 256 + sg * 4), (240, 256 + sg * 40)], s), fill=255)
        def sapc(d, s):
            cy = 256 + sg * 74
            if tur == "B":
                d.ellipse(P([(40, cy - 50), (190, cy + 50)], s), fill=255); d.ellipse(P([(72, cy - 26), (158, cy + 26)], s), fill=0)
            else:
                d.ellipse(P([(70, cy - 62), (194, cy + 62)], s), fill=255); d.ellipse(P([(102, cy - 30), (162, cy + 30)], s), fill=0)
            d.polygon(P([(180, cy - sg * 30), (260, 256), (260, 256 + sg * 36), (176, cy + sg * 26)], s), fill=255)
        return [parca(bicak, CELIK if ust_mu else CELIK2, dikis=False), parca(sapc, sap)]
    vida = parca(lambda d, s: d.ellipse(P([(236, 238), (272, 274)], s), fill=255), KAHVE, dikis=False)
    a = birlestir(yarim(True)); b = birlestir(yarim(False))
    return {"A": a, "B": b, "Vida": vida}, birlestir([b, a, vida])


# ---------------- BANT -----------------
def bant(tur):
    renk = {"A": TURUNCU, "B": AHSAP, "C": SARI}[tur]
    p = []
    if tur == "C":   # kırmızı bant makinesi + rulo
        p.append(parca(lambda d, s: d.rounded_rectangle(P([(70, 300), (460, 430)], s), radius=50 * s, fill=255), KIRMIZI))
        p.append(parca(lambda d, s: d.polygon(P([(420, 300), (480, 270), (480, 300)], s), fill=255), CELIK, dikis=False))
    p.append(parca(lambda d, s: d.ellipse(P([(130, 110), (350, 330)], s), fill=255), renk))
    p.append(parca(lambda d, s: (d.ellipse(P([(190, 170), (290, 270)], s), fill=255)), KREM, dikis=False))
    p.append(parca(lambda d, s: d.ellipse(P([(212, 192), (268, 248)], s), fill=255), (90, 70, 55), dikis=False, saydam=0.9))
    if tur == "B":   # sarkan bant ucu
        p.append(parca(lambda d, s: d.polygon(P([(300, 300), (420, 360), (400, 420), (282, 330)], s), fill=255), renk, dikis=False, saydam=0.85))
    rulo = birlestir(p)
    return {"Rulo": rulo}, rulo


# ---------------- KADRAN (tabla + düğme) -----------------
def kadran(tur):
    if tur == "A":
        tabla = parca(lambda d, s: d.ellipse(P([(36, 36), (476, 476)], s), fill=255), BEYAZ)
        dugme = birlestir([parca(lambda d, s: d.ellipse(P([(176, 176), (336, 336)], s), fill=255), KIRMIZI),
                           parca(lambda d, s: d.rounded_rectangle(P([(244, 150), (268, 256)], s), radius=10 * s, fill=255), KREM, dikis=False)])
    elif tur == "B":
        tabla = parca(lambda d, s: d.ellipse(P([(36, 36), (476, 476)], s), fill=255), KREM)
        def tirtikli(d, s):
            for i in range(16):
                a = i * np.pi / 8; d.ellipse(P([(256 + 92 * np.cos(a) - 22, 256 + 92 * np.sin(a) - 22), (256 + 92 * np.cos(a) + 22, 256 + 92 * np.sin(a) + 22)], s), fill=255)
            d.ellipse(P([(166, 166), (346, 346)], s), fill=255)
        dugme = birlestir([parca(tirtikli, AHSAP), parca(lambda d, s: d.polygon(P([(256, 150), (240, 196), (272, 196)], s), fill=255), KOYU, dikis=False)])
    else:
        tabla = parca(lambda d, s: d.ellipse(P([(36, 36), (476, 476)], s), fill=255), (220, 222, 218))
        dugme = birlestir([parca(lambda d, s: d.ellipse(P([(170, 170), (342, 342)], s), fill=255), CELIK2),
                           parca(lambda d, s: d.rounded_rectangle(P([(232, 140), (280, 372)], s), radius=22 * s, fill=255), CELIK),
                           parca(lambda d, s: d.ellipse(P([(246, 152), (266, 172)], s), fill=255), KIRMIZI, dikis=False)])
    return {"Tabla": tabla, "Dugme": dugme}, birlestir([tabla, dugme])


# ---------------- SÜRAHİ -----------------
def surahi(tur):
    p = []
    if tur == "A":   # cam sürahi, içi su
        govde = lambda d, s: d.polygon(P([(150, 120), (330, 120), (370, 440), (110, 440)], s), fill=255)
        p.append(parca(govde, CAM, saydam=0.85))
        p.append(parca(lambda d, s: d.polygon(P([(128, 260), (350, 260), (366, 430), (114, 430)], s), fill=255), MAVI, dikis=False, saydam=0.7))
        p.append(parca(lambda d, s: d.polygon(P([(150, 120), (110, 80), (170, 96)], s), fill=255), CAM, dikis=False))
        p.append(parca(lambda d, s: (d.ellipse(P([(330, 170), (440, 360)], s), fill=255), d.ellipse(P([(350, 200), (410, 330)], s), fill=0)), CAM))
    elif tur == "B":  # seramik, çiçek desenli
        p.append(parca(lambda d, s: (d.ellipse(P([(110, 170), (370, 450)], s), fill=255), d.rectangle(P([(170, 100), (310, 220)], s), fill=255)), KREM))
        p.append(parca(lambda d, s: d.polygon(P([(170, 100), (120, 70), (190, 110)], s), fill=255), KREM, dikis=False))
        p.append(parca(lambda d, s: (d.ellipse(P([(350, 170), (450, 370)], s), fill=255), d.ellipse(P([(372, 204), (420, 334)], s), fill=0)), KREM))
        for cx, cy in ((240, 310), (300, 370), (180, 380)):
            p.append(parca(lambda d, s, cx=cx, cy=cy: [d.ellipse(P([(cx + 18 * np.cos(a) - 14, cy + 18 * np.sin(a) - 14), (cx + 18 * np.cos(a) + 14, cy + 18 * np.sin(a) + 14)], s), fill=255) for a in np.arange(5) * 2 * np.pi / 5], MAVI, dikis=False))
            p.append(parca(lambda d, s, cx=cx, cy=cy: d.ellipse(P([(cx - 9, cy - 9), (cx + 9, cy + 9)], s), fill=255), SARI, dikis=False))
    else:             # plastik meyve suyu sürahisi, kapaklı
        p.append(parca(lambda d, s: d.rounded_rectangle(P([(130, 130), (350, 450)], s), radius=40 * s, fill=255), CAM, saydam=0.85))
        p.append(parca(lambda d, s: d.rounded_rectangle(P([(140, 240), (340, 440)], s), radius=34 * s, fill=255), TURUNCU, dikis=False, saydam=0.8))
        p.append(parca(lambda d, s: d.rounded_rectangle(P([(118, 92), (330, 140)], s), radius=18 * s, fill=255), TEAL))
        p.append(parca(lambda d, s: d.polygon(P([(118, 100), (80, 86), (118, 132)], s), fill=255), TEAL, dikis=False))
        p.append(parca(lambda d, s: (d.rounded_rectangle(P([(330, 160), (430, 380)], s), radius=40 * s, fill=255), d.rounded_rectangle(P([(354, 196), (400, 344)], s), radius=20 * s, fill=0)), TEAL))
    k = birlestir(p)
    return {"Surahi": k}, k


# ---------------- VANA (çark) -----------------
def vana(tur):
    renk = {"A": KIRMIZI, "B": MAVI, "C": PIRINC}[tur]
    kol = {"A": 4, "B": 5, "C": 3}[tur]
    def cark(d, s):
        if tur == "C":   # yıldız kollu musluk başı
            for i in range(kol):
                a = -np.pi / 2 + i * 2 * np.pi / kol
                ux, uy = np.cos(a), np.sin(a); vx, vy = -uy, ux
                d.polygon(P([(256 + vx * 40, 256 + vy * 40), (256 + ux * 210 + vx * 46, 256 + uy * 210 + vy * 46),
                             (256 + ux * 210 - vx * 46, 256 + uy * 210 - vy * 46), (256 - vx * 40, 256 - vy * 40)], s), fill=255)
                d.ellipse(P([(256 + ux * 210 - 50, 256 + uy * 210 - 50), (256 + ux * 210 + 50, 256 + uy * 210 + 50)], s), fill=255)
            d.ellipse(P([(176, 176), (336, 336)], s), fill=255)
            return
        d.ellipse(P([(26, 26), (486, 486)], s), fill=255); d.ellipse(P([(86, 86), (426, 426)], s), fill=0)
        for i in range(12):
            a = i * np.pi / 6; d.ellipse(P([(256 + 222 * np.cos(a) - 26, 256 + 222 * np.sin(a) - 26), (256 + 222 * np.cos(a) + 26, 256 + 222 * np.sin(a) + 26)], s), fill=255)
        for i in range(kol):
            a = -np.pi / 2 + i * 2 * np.pi / kol
            ux, uy = np.cos(a), np.sin(a); vx, vy = -uy, ux
            d.polygon(P([(256 + vx * 26, 256 + vy * 26), (256 + ux * 196 + vx * 26, 256 + uy * 196 + vy * 26),
                         (256 + ux * 196 - vx * 26, 256 + uy * 196 - vy * 26), (256 - vx * 26, 256 - vy * 26)], s), fill=255)
        d.ellipse(P([(196, 196), (316, 316)], s), fill=255)
    gobek = parca(lambda d, s: d.ellipse(P([(222, 222), (290, 290)], s), fill=255), CELIK, dikis=False)
    k = birlestir([parca(cark, renk), gobek])
    return {"Cark": k}, k


ESYA = {"makas": makas, "bant": bant, "kadran": kadran, "surahi": surahi, "vana": vana}

if len(sys.argv) > 2:
    secim = json.load(open(sys.argv[2], encoding="utf-8"))
    for e, t in secim.items():
        parcalar, _ = ESYA[e](t)
        for ad, arr in parcalar.items(): kaydet(golgeli(arr), os.path.join(cikis, "Popup", f"{e}_{ad}.png"))
else:
    hucre = 300; tablo = Image.new("RGB", (hucre * 3 + 120, hucre * 5), (238, 226, 200))
    dt = ImageDraw.Draw(tablo)
    for r, (e, f) in enumerate(ESYA.items()):
        dt.text((10, r * hucre + hucre // 2), e, fill=(90, 60, 40))
        for c, t in enumerate("ABC"):
            _, gor = f(t); im = Image.fromarray((np.clip(golgeli(gor), 0, 1) * 255).astype(np.uint8), "RGBA")
            kaydet(golgeli(gor), os.path.join(cikis, "Secenek", f"{e}_{t}.png"))
            tablo.paste(im.resize((hucre - 20, hucre - 20), Image.LANCZOS), (120 + c * hucre + 10, r * hucre + 10), im.resize((hucre - 20, hucre - 20), Image.LANCZOS))
            dt.text((120 + c * hucre + 14, r * hucre + 12), t, fill=(90, 60, 40))
    tablo.save(os.path.join(cikis, "Secenek", "tablo.png"))
    print("ok")
