"""Duvar renk ve desenleri (duvar kâğıdı) — 12 desen (2026-12-21; kullanıcı onaylı, oyunda).
Keçe/kumaş hissi: döşenebilir (tileable) keçe lifi gürültüsü + yumuşak kenarlı motifler + yer yer dikiş.
Kontrast bilerek düşük (duvar eşyaları — raf, saat, pencere, düğme, interkom — desende kaybolmasın).
Her doku dikişsiz döşenir; dünya ölçüsü desenler.json'daki 'karo_m' (U, V metre) ile verilir.
Çıktı: Araclar/Doku/duvar_desen/DD##_<kimlik>.png (256–512 px) + desenler.json + ornekler.png (yan yana önizleme);
oyun kopyaları: Assets/_Oyun/Malzemeler/DuvarDesen/DD##_<kimlik>.png (AÇIKLAŞTIRILMIŞ: oyun ışığı duvarı ~%12 koyulttuğu için
PARLAK kadar beyaza çekilir, kart rengiyle oyun içi renk eşleşsin), Kart/DK##_<kimlik>.png (Evim Kâğıt kartı, açıklaştırılmamış
asıl tasarım rengi) ve sekme simgesi Assets/_Oyun/Arayuz/Doku/Simgeler/ev_kagit.png (beyaz çizgi, boyanır).
Kullanım: python -I Araclar/Doku/duvar_desen.py <proje_kok>"""
import sys, os, json, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

kok = sys.argv[1] if len(sys.argv) > 1 else "."
CIKTI = os.path.join(kok, "Araclar", "Doku", "duvar_desen")
os.makedirs(CIKTI, exist_ok=True)
SS = 2  # çizim üst örneklemesi (yumuşak kenar)


def hex2(h):
    h = h.lstrip("#"); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


# ---------------------------------------------------------------- keçe lifi (dikişsiz)
def periyodik_gurultu(w, h, sigma, tohum):
    """FFT ile gauss süzgeçli beyaz gürültü: doğası gereği periyodik (dikişsiz)."""
    rng = np.random.default_rng(tohum)
    n = rng.normal(0, 1, (h, w))
    fy = np.fft.fftfreq(h)[:, None]; fx = np.fft.fftfreq(w)[None, :]
    g = np.exp(-2 * (math.pi ** 2) * (sigma ** 2) * (fx ** 2 + fy ** 2))
    r = np.real(np.fft.ifft2(np.fft.fft2(n) * g))
    return (r - r.mean()) / (r.std() + 1e-6)


def lif(w, h, tohum, yon_sigma=(0.8, 3.5)):
    """Kısa yatık lifler: yönlü süzgeç (x'te uzun) iki açıda toplanır."""
    rng = np.random.default_rng(tohum)
    n = rng.normal(0, 1, (h, w))
    fy = np.fft.fftfreq(h)[:, None]; fx = np.fft.fftfreq(w)[None, :]
    top = np.zeros((h, w))
    for a in (0.5, 2.1):
        u = fx * math.cos(a) + fy * math.sin(a); v = -fx * math.sin(a) + fy * math.cos(a)
        g = np.exp(-2 * math.pi ** 2 * ((yon_sigma[1] * u) ** 2 + (yon_sigma[0] * v) ** 2))
        top += np.real(np.fft.ifft2(np.fft.fft2(n) * g))
    return (top - top.mean()) / (top.std() + 1e-6)


def kece_uygula(im, tohum, guc=1.0):
    w, h = im.size
    a = np.asarray(im.convert("RGB"), np.float32)
    k = 1.0 + guc * (0.018 * periyodik_gurultu(w, h, 22, tohum) + 0.035 * lif(w, h, tohum + 1) + 0.022 * periyodik_gurultu(w, h, 1.0, tohum + 2))
    a = a * k[..., None]
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


# ---------------------------------------------------------------- çizim yardımcıları (sarmalı)
class Tuval:
    def __init__(self, w, h, zemin):
        self.w, self.h = w, h
        self.im = Image.new("RGB", (w * SS, h * SS), zemin)
        self.d = ImageDraw.Draw(self.im)

    def _kopya(self, x, y):
        for ox in (-self.w, 0, self.w):
            for oy in (-self.h, 0, self.h):
                yield (x + ox) * SS, (y + oy) * SS

    def daire(self, x, y, r, renk):
        for X, Y in self._kopya(x, y):
            self.d.ellipse([X - r * SS, Y - r * SS, X + r * SS, Y + r * SS], fill=renk)

    def poligon(self, pts, renk):
        for ox in (-self.w, 0, self.w):
            for oy in (-self.h, 0, self.h):
                self.d.polygon([((px + ox) * SS, (py + oy) * SS) for px, py in pts], fill=renk)

    def cizgi(self, pts, renk, kal):
        for ox in (-self.w, 0, self.w):
            for oy in (-self.h, 0, self.h):
                self.d.line([((px + ox) * SS, (py + oy) * SS) for px, py in pts], fill=renk, width=max(1, int(kal * SS)), joint="curve")

    def dikdortgen(self, x0, y0, x1, y1, renk):
        self.d.rectangle([x0 * SS, y0 * SS, x1 * SS - 1, y1 * SS - 1], fill=renk)

    def dikis(self, pts, renk, kal=2, boy=7, bosluk=6):
        """Kesik çizgi (keçe dikişi) bir çoklu çizgi boyunca."""
        for i in range(len(pts) - 1):
            (x0, y0), (x1, y1) = pts[i], pts[i + 1]
            L = math.hypot(x1 - x0, y1 - y0); t = 0.0
            while t < L:
                t2 = min(L, t + boy)
                a = (x0 + (x1 - x0) * t / L, y0 + (y1 - y0) * t / L); b = (x0 + (x1 - x0) * t2 / L, y0 + (y1 - y0) * t2 / L)
                self.cizgi([a, b], renk, kal)
                t += boy + bosluk

    def bitir(self, blur=0.6):
        im = self.im.resize((self.w, self.h), Image.LANCZOS)
        return im.filter(ImageFilter.GaussianBlur(blur)) if blur > 0 else im


def yildiz_pts(cx, cy, R, r, aci=0.0, n=5):
    p = []
    for i in range(n * 2):
        a = aci - math.pi / 2 + i * math.pi / n; rr = R if i % 2 == 0 else r
        p.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
    return p


def karis(a, b, t):
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(3))


# ---------------------------------------------------------------- desenler
def duz(renk, tohum):
    def f():
        t = Tuval(256, 256, hex2(renk))
        return kece_uygula(t.bitir(0), tohum, 1.15)
    return f


def cizgili():
    Z, C = hex2("#EFE3CC"), hex2("#DCCBA6")  # krem, soluk hardal
    t = Tuval(512, 512, Z)
    for i in range(4):  # 12,5 cm aralık (0,5 m karo)
        x = i * 128 + 40
        t.dikdortgen(x, 0, x + 22, 512, C)
        t.dikdortgen(x + 34, 0, x + 40, 512, karis(Z, C, 0.7))  # eşlik eden ince çizgi
    return kece_uygula(t.bitir(0.7), 11)


def puantiye():
    Z, N = hex2("#F0E4CE"), hex2("#DFB9A0")  # krem, soluk kiremit
    t = Tuval(512, 512, Z)
    for j in range(2):
        for i in range(2):
            x = i * 256 + (128 if j % 2 else 0) + 64; y = j * 256 + 64
            t.daire(x, y, 30, N)
    return kece_uygula(t.bitir(0.8), 12)


def cicekli():
    Z = hex2("#CFDDE0")  # soluk göl mavisi
    Y, O, S = hex2("#EAEBE2"), hex2("#E3C98E"), hex2("#B4C8B5")
    t = Tuval(512, 512, Z)
    rng = np.random.default_rng(5)
    yer = [(100, 110), (360, 70), (230, 320), (470, 360)]
    for k, (x, y) in enumerate(yer):
        a0 = rng.uniform(0, math.pi)
        # yaprak çifti
        for s in (-1, 1):
            a = a0 + s * 0.9; lx, ly = x + math.cos(a) * 54, y + math.sin(a) * 54
            t.poligon([(x + math.cos(a + 1.57) * 10, y + math.sin(a + 1.57) * 10), (lx, ly), (x + math.cos(a - 1.57) * 10, y + math.sin(a - 1.57) * 10)], S)
        for p in range(5):
            a = a0 + p * 2 * math.pi / 5
            t.daire(x + math.cos(a) * 20, y + math.sin(a) * 20, 17, Y)
        t.daire(x, y, 11, O)
    for (x, y) in [(230, 130), (60, 300), (380, 230), (130, 470), (330, 470)]:
        t.daire(x, y, 7, karis(Z, Y, 0.6))  # serpme tomurcuk
    return kece_uygula(t.bitir(0.7), 13)


def ekose():
    Z = hex2("#E9DCC4")
    K, Y = hex2("#C98F7C"), hex2("#9FAF95")  # kırık kiremit, adaçayı
    w = 512
    a = np.zeros((w, w, 3), np.float32) + np.array(Z, np.float32)
    def bant(eksen, x0, gen, renk, op):
        nonlocal a
        sl = (slice(None), slice(x0, x0 + gen)) if eksen == 0 else (slice(x0, x0 + gen), slice(None))
        a[sl] = a[sl] * (1 - op) + np.array(renk, np.float32) * op
    for e in (0, 1):
        bant(e, 40, 90, K, 0.33); bant(e, 300, 90, K, 0.33)
        bant(e, 190, 22, Y, 0.40); bant(e, 450, 22, Y, 0.40)
        bant(e, 80, 6, hex2("#F6EEDD"), 0.6); bant(e, 340, 6, hex2("#F6EEDD"), 0.6)
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.0))
    return kece_uygula(im, 14)


def zikzak():
    A, B = hex2("#E6D5B8"), hex2("#D8C3A0")  # kum tonları
    t = Tuval(512, 512, A)
    s = 64  # şerit eni
    for col in range(8):
        x0 = col * s
        yon = 1 if col % 2 == 0 else -1
        for k in range(-2, 12):
            y0 = k * 64
            if (k % 2) == 0:
                pts = [(x0, y0 + (0 if yon > 0 else s)), (x0 + s, y0 + (s if yon > 0 else 0)), (x0 + s, y0 + 32 + (s if yon > 0 else 0)), (x0, y0 + 32 + (0 if yon > 0 else s))]
                t.poligon(pts, B)
        t.dikdortgen(x0, 0, x0 + 2, 512, karis(A, B, 1.25))
    return kece_uygula(t.bitir(0.8), 15)


def kareli():
    Z, M = hex2("#EEE6D4"), hex2("#B9C8CC")  # krem + soluk mavi pötikare
    w = 512; c = 64  # 6,25 cm kare (0,5 m karo)
    a = np.zeros((w, w, 3), np.float32) + np.array(Z, np.float32)
    idx = (np.arange(w) // c) % 2
    vx = idx[None, :].astype(np.float32); vy = idx[:, None].astype(np.float32)
    op = 0.42 * vx + 0.42 * vy  # kesişimde koyulaşır (gingham)
    a = a * (1 - op[..., None]) + np.array(M, np.float32) * op[..., None]
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2))
    return kece_uygula(im, 16)


def lambri():
    """Alt 0,9 m dikişli ahşap-yeşil lambri + pervaz, üst krem kâğıt üstüne ince çiçek dalı. Dikey tek karo = 2,7 m."""
    W, H = 256, 512  # U 0,6 m, V 2,7 m (taban altta)
    UST, ALT, PER = hex2("#EFE3CB"), hex2("#9DB09A"), hex2("#7F957E")
    t = Tuval(W, H, UST)
    alt_y = H - int(H * 0.9 / 2.7)
    t.dikdortgen(0, alt_y, W, H, ALT)
    t.dikdortgen(0, alt_y - 8, W, alt_y + 4, PER)  # pervaz
    t.dikdortgen(0, H - 14, W, H, PER)              # süpürgelik payı
    # panel: iki çerçeveli göz + dikiş
    for x0 in (14, 142):
        t.dikdortgen(x0, alt_y + 22, x0 + 100, H - 32, karis(ALT, PER, 0.35))
        t.dikdortgen(x0 + 6, alt_y + 28, x0 + 94, H - 38, ALT)
        t.dikis([(x0 + 12, alt_y + 34), (x0 + 88, alt_y + 34), (x0 + 88, H - 44), (x0 + 12, H - 44), (x0 + 12, alt_y + 34)], karis(ALT, UST, 0.45), 1.5, 5, 4)
    # üst: ince dikey dal (soluk)
    D = karis(UST, hex2("#B9A47C"), 0.8)
    for xi in (64, 192):
        t.cizgi([(xi, 0), (xi, alt_y - 12)], D, 3)
        for k in range(6):
            y = 20 + k * (alt_y - 40) / 6
            s = 1 if k % 2 else -1
            t.poligon([(xi, y), (xi + s * 24, y - 14), (xi + s * 6, y + 5)], D)
    return kece_uygula(t.bitir(0.6), 17)


def yildizli():
    Z = hex2("#C9CCDD")  # soluk lavanta-mavi (gece göğü değil, gündüz okunur)
    Y, K = hex2("#E9DDB4"), hex2("#E2E3EC")
    t = Tuval(512, 512, Z)
    yer = [(100, 110, 44, 0.2), (360, 90, 34, 0.6), (240, 320, 46, 0.1), (470, 400, 36, 0.9), (60, 420, 28, 0.4)]
    for x, y, R, a in yer:
        t.poligon(yildiz_pts(x, y, R, R * 0.48, a), Y)
    for x, y in [(230, 160), (400, 250), (150, 230), (340, 470), (40, 260), (160, 480)]:
        t.daire(x, y, 7, K)
    return kece_uygula(t.bitir(0.7), 18)


def dalga():
    Z, D1, D2 = hex2("#CFE2DA"), hex2("#E8F0EA"), hex2("#B7D2C8")  # su yeşili
    t = Tuval(512, 512, Z)
    for j in range(2):
        y0 = j * 256 + 80
        pts = [(x, y0 + 30 * math.sin(2 * math.pi * x / 256 + j * 1.6)) for x in range(-8, 521, 4)]
        t.cizgi(pts, D1, 16)
        pts2 = [(x, y0 + 60 + 20 * math.sin(2 * math.pi * x / 256 + j * 1.6 + 0.7)) for x in range(-8, 521, 4)]
        t.cizgi(pts2, D2, 9)
    return kece_uygula(t.bitir(0.8), 19)


DESENLER = [
    # no, kimlik, ad (tr), en ad, oda, fiyat, karo_m (U,V), üretici
    (1, "duzKrem", "Düz krem", "Plain cream", "Her oda (varsayılan)", 0, (0.5, 0.5), duz("#EFE4CF", 21)),
    (2, "duzAdacayi", "Düz adaçayı", "Plain sage", "Mutfak, salon", 3, (0.5, 0.5), duz("#C9D3BE", 22)),
    (3, "duzGulKurusu", "Düz gül kurusu", "Plain dusty rose", "Yatak, çocuk odası", 3, (0.5, 0.5), duz("#E2C7BC", 23)),
    (4, "cizgili", "İnce çizgili", "Pinstripe", "Salon, koridor", 6, (0.5, 0.5), cizgili),
    (5, "puantiye", "Puantiye", "Polka dot", "Çocuk odası, mutfak", 6, (0.5, 0.5), puantiye),
    (6, "kareli", "Pötikare", "Gingham", "Mutfak", 6, (0.5, 0.5), kareli),
    (7, "cicekli", "Küçük çiçekli", "Little flowers", "Yatak odası, salon", 8, (0.5, 0.5), cicekli),
    (8, "ekose", "Ekose", "Tartan", "Salon, mutfak", 8, (0.5, 0.5), ekose),
    (9, "zikzak", "Zikzak", "Zigzag", "Koridor, salon", 8, (0.5, 0.5), zikzak),
    (10, "dalga", "Dalga", "Waves", "Banyo", 8, (0.5, 0.5), dalga),
    (11, "yildizli", "Yıldızlı", "Little stars", "Çocuk odası", 10, (0.5, 0.5), yildizli),
    (12, "lambri", "Lambri + kâğıt", "Wainscot + paper", "Salon, koridor, yatak odası", 12, (0.6, 2.7), lambri),
]


PARLAK = 0.13  # oyun ışığında grileşmeyi karşılar (2026-12-21 kart/oyun karşılaştırması)


def acik(im):
    a = np.asarray(im.convert("RGB"), np.float32)
    a = a * 1.03 + (255.0 - a * 1.03) * PARLAK
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def kart(im, karo, boy=192):
    u, v = karo
    if v > 1.4: kh = boy; kw = max(1, int(round(boy * u / v)))
    else: kw = kh = boy // 2
    k = im.resize((kw, kh), Image.LANCZOS); s = Image.new("RGB", (boy, boy))
    for x in range(0, boy, kw):
        for y in range(0, boy, kh): s.paste(k, (x, y))
    return s


def simge():
    """Kâğıt sekmesi: rulo duvar kâğıdı (üstte rulo, aşağı sarkan dalgalı uçlu tabaka, üstünde iki nokta). Beyaz çizgi."""
    S = 4; N = 256 * S; w = 22 * S
    im = Image.new("L", (N, N), 0); d = ImageDraw.Draw(im)
    d.rounded_rectangle([40 * S, 40 * S, 216 * S, 100 * S], radius=30 * S, outline=255, width=w)
    d.ellipse([170 * S, 52 * S, 206 * S, 88 * S], outline=255, width=w // 2)
    pts = [(64 * S, 100 * S), (64 * S, 200 * S)]
    for i in range(0, 9):
        x = 64 + i * 12; y = 200 + (10 if i % 2 else 0)
        pts.append((x * S, y * S))
    pts += [(160 * S, 100 * S)]
    d.line(pts, fill=255, width=w, joint="curve")
    for (x, y) in [(94, 140), (130, 165)]: d.ellipse([(x - 11) * S, (y - 11) * S, (x + 11) * S, (y + 11) * S], fill=255)
    a = im.resize((256, 256), Image.LANCZOS)
    out = Image.new("RGBA", (256, 256), (255, 255, 255, 0)); out.putalpha(a)
    return out


def main():
    meta = []
    oyun = os.path.join(kok, "Assets", "_Oyun", "Malzemeler", "DuvarDesen"); os.makedirs(os.path.join(oyun, "Kart"), exist_ok=True)
    for no, kim, ad, en, oda, fiyat, karo, f in DESENLER:
        im = f()
        dosya = f"DD{no:02d}_{kim}.png"
        im.save(os.path.join(CIKTI, dosya), optimize=True)
        acik(im).save(os.path.join(oyun, dosya), optimize=True)
        kart(im, karo).save(os.path.join(oyun, "Kart", f"DK{no:02d}_{kim}.png"), optimize=True)
        a = np.asarray(im.convert("RGB"), np.float32); lum = a @ np.array([0.299, 0.587, 0.114])
        ort = (a.reshape(-1, 3).mean(0) / 255.0).round(4).tolist()
        kontrast = float(np.percentile(lum, 95) - np.percentile(lum, 5)) / 255.0
        meta.append({"no": no, "kimlik": kim, "adTr": ad, "adEn": en, "oda": oda, "fiyat": fiyat, "karo_m": list(karo), "dosya": dosya, "px": list(im.size),
                     "ortalama": ort, "kontrast": round(kontrast, 4)})
        print(dosya, im.size, ort, round(kontrast, 3))
    simge().save(os.path.join(kok, "Assets", "_Oyun", "Arayuz", "Doku", "Simgeler", "ev_kagit.png"))
    with open(os.path.join(CIKTI, "desenler.json"), "w", encoding="utf-8") as fp:
        json.dump(meta, fp, ensure_ascii=False, indent=1)
    # yan yana önizleme: her desen 1 m x 1,35 m'lik duvar parçası (dünya ölçüsünde döşenmiş)
    pxm = 200; W, H = int(1.0 * pxm), int(1.35 * pxm)
    font = None
    for fyol in ("C:/Windows/Fonts/segoeuib.ttf", "C:/Windows/Fonts/arialbd.ttf"):
        if os.path.exists(fyol): font = ImageFont.truetype(fyol, 20); break
    sayfa = Image.new("RGB", (6 * (W + 16) + 16, 2 * (H + 50) + 16), (250, 246, 238))
    d = ImageDraw.Draw(sayfa)
    for i, m in enumerate(meta):
        im = Image.open(os.path.join(CIKTI, m["dosya"]))
        u, v = m["karo_m"]; kw, kh = max(1, int(u * pxm)), max(1, int(v * pxm))
        k = im.resize((kw, kh), Image.LANCZOS)
        par = Image.new("RGB", (W, H))
        y_bas = H - kh if v > 1.4 else 0  # lambri: taban altta
        for x in range(0, W, kw):
            for y in range(y_bas - kh * 4, H, kh): par.paste(k, (x, y))
        cx, cy = 16 + (i % 6) * (W + 16), 16 + (i // 6) * (H + 50)
        d.text((cx, cy), f"{m['no']}. {m['adTr']}", fill=(90, 60, 45), font=font)
        sayfa.paste(par, (cx, cy + 30))
    sayfa.save(os.path.join(CIKTI, "ornekler.png"))


if __name__ == "__main__":
    main()
