# Dunya 2 ve Dunya 3 — Pastel Pencere & Dis Manzara Arka Planlari (sus_ciz.py / bahce_ciz.py ile birebir ayni tarz)
# Kullanim: python -I dunya23_manzara_ciz.py <cikti_klasoru>
import sys, os, math

BURASI = os.path.dirname(os.path.abspath(__file__))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(BURASI, "dunya23_manzara")
os.makedirs(OUT, exist_ok=True)

kaynak = open(os.path.join(BURASI, "sus_ciz.py"), encoding="utf-8").read()
kaynak = kaynak.split("\nif len(sys.argv) > 2")[0]
sys.argv = [sys.argv[0], OUT]
ns = {"__name__": "sus_ciz"}
exec(compile(kaynak, "sus_ciz.py", "exec"), ns)

Sahne, tepe, bulut, agac, ev, ciz, renk = ns["Sahne"], ns["tepe"], ns["bulut"], ns["agac"], ns["ev"], ns["ciz"], ns["renk"]
S = ns["S"]
GUNES, BULUT, UZAK = ns["GUNES"], ns["BULUT"], ns["UZAK"]
TEPE_ARKA, TEPE_ON = ns["TEPE_ARKA"], ns["TEPE_ON"]
KOMSU_CATI, KOMSU_DUVAR, GOVDE, YAPRAK, YAPRAK2 = ns["KOMSU_CATI"], ns["KOMSU_DUVAR"], ns["GOVDE"], ns["YAPRAK"], ns["YAPRAK2"]

# Ek pastel renkler
DENIZ_UZAK = renk(0.32, 0.70, 0.80)
DENIZ_YAKIN = renk(0.24, 0.62, 0.76)
KOPUK = renk(0.96, 0.98, 0.98)
KUM_SAHIL = renk(0.93, 0.83, 0.60)
ZEYTIN = renk(0.46, 0.62, 0.44)
ZEYTIN_ACIK = renk(0.56, 0.70, 0.50)
GUNBAT_UST = renk(0.94, 0.74, 0.64)
CATI_SICAK = renk(0.80, 0.44, 0.34)
CATI_HARDAL = renk(0.84, 0.66, 0.36)
KUS_RENK = renk(0.34, 0.38, 0.44)
FENER_KIRM = renk(0.84, 0.30, 0.26)
YELKEN_BEYAZ = renk(0.98, 0.97, 0.94)
ADA_TAS = renk(0.76, 0.72, 0.62)

def kus(s, x, y, r=0.015):
    def f(d, W, H):
        cx, cy, rr = x*W, y*H, r*W
        pts = [(cx-rr, cy), (cx-rr*0.4, cy-rr*0.35), (cx, cy+rr*0.1), (cx+rr*0.4, cy-rr*0.35), (cx+rr, cy),
               (cx+rr*0.4, cy-rr*0.12), (cx, cy+rr*0.28), (cx-rr*0.4, cy-rr*0.12)]
        d.polygon(pts, fill=255)
    s.ekle(f, KUS_RENK)

def zeytin(s, x, y, boy):
    s.ekle(lambda d, W, H: d.rectangle([(x - boy*0.045)*W, (y - boy*0.32)*H, (x + boy*0.045)*W, y*H], fill=255), GOVDE)
    def tac(d, W, H):
        for dx, dy, k in [(0, -0.62, 0.34), (-0.26, -0.50, 0.25), (0.26, -0.52, 0.25), (0.08, -0.76, 0.22)]:
            cx, cy, r = (x + dx*boy*0.55)*W, (y + dy*boy)*H, k*boy*H
            d.ellipse([cx-r, cy-r*0.78, cx+r, cy+r*0.78], fill=255)
    s.ekle(tac, ZEYTIN)

def yelkenli(s, x, y, boy):
    s.ekle(lambda d, W, H: d.polygon([((x-boy*0.5)*W, y*H), ((x+boy*0.5)*W, y*H), ((x+boy*0.34)*W, (y+boy*0.22)*H), ((x-boy*0.34)*W, (y+boy*0.22)*H)], fill=255), CATI_SICAK)
    s.ekle(lambda d, W, H: d.polygon([(x*W, (y-boy*0.04)*H), (x*W, (y-boy*0.95)*H), ((x+boy*0.45)*W, (y-boy*0.08)*H)], fill=255), YELKEN_BEYAZ)
    s.ekle(lambda d, W, H: d.polygon([((x-boy*0.03)*W, (y-boy*0.06)*H), ((x-boy*0.03)*W, (y-boy*0.75)*H), ((x-boy*0.36)*W, (y-boy*0.08)*H)], fill=255), BULUT)

# 1. Pencere_Ebeveyn.png (700 x 600 — sicak sabah/gun batimi pastel sehir catilari, uzak tepeler, kuslar)
def pencere_ebeveyn():
    s = Sahne(700, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.78*W-0.08*W, 0.24*H-0.08*W, 0.78*W+0.08*W, 0.24*H+0.08*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.24, 0.16, 0.085), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.62, 0.28, 0.065), BULUT)
    for kx, ky in [(0.42,0.18), (0.48,0.14), (0.54,0.20)]: kus(s, kx, ky, 0.022)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.56, 0.09, 0.25, 1.2), UZAK)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.66, 0.07, 0.75, 0.9), TEPE_ARKA)
    # Komsu sehir catilari silueti
    ev(s, 0.16, 0.88, 0.24, KOMSU_DUVAR, CATI_SICAK, kapi=False)
    ev(s, 0.44, 0.84, 0.20, KOMSU_DUVAR, CATI_HARDAL, kapi=False)
    ev(s, 0.74, 0.89, 0.26, KOMSU_DUVAR, KOMSU_CATI, kapi=False)
    agac(s, 0.31, 0.92, 0.34)
    agac(s, 0.92, 0.92, 0.38)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.88*H, W, H], fill=255), TEPE_ON)
    return s

# 2. Balkon_Arka.png (1080 x 600 — 3 yonde pastel gokyuzu, kabarik bulutlar, komsu kiremit catilar, uzak yesil tepeler)
def balkon_arka():
    s = Sahne(1080, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.84*W-0.045*W, 0.17*H-0.045*W, 0.84*W+0.045*W, 0.17*H+0.045*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.16, 0.16, 0.055), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.46, 0.12, 0.045), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.72, 0.24, 0.038), BULUT)
    for kx, ky in [(0.32,0.22), (0.36,0.19), (0.64,0.15)]: kus(s, kx, ky, 0.014)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.60, 0.10, 0.12, 1.5), UZAK)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.70, 0.07, 0.65, 1.1), TEPE_ARKA)
    for ex, ey, eg, ec in [(0.12,0.82,0.09,CATI_SICAK), (0.28,0.80,0.08,KOMSU_CATI), (0.54,0.81,0.095,CATI_HARDAL), (0.80,0.82,0.085,CATI_SICAK)]:
        ev(s, ex, ey, eg, KOMSU_DUVAR, ec, kapi=False)
    for ax, ay, ab in [(0.04,0.86,0.26), (0.41,0.85,0.28), (0.68,0.86,0.25), (0.93,0.86,0.30)]:
        agac(s, ax, ay, ab)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.84, 0.03, 0.4, 0.8), TEPE_ON)
    return s

# 3. Pencere_Cati.png (700 x 600 — agac tepeleri, ucan kuslar, pastel bulutlu gokyuzu)
def pencere_cati():
    s = Sahne(700, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.20*W-0.07*W, 0.20*H-0.07*W, 0.20*W+0.07*W, 0.20*H+0.07*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.52, 0.18, 0.095), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.82, 0.34, 0.070), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.24, 0.42, 0.060), BULUT)
    for kx, ky in [(0.36,0.28), (0.44,0.24), (0.62,0.34), (0.70,0.29)]: kus(s, kx, ky, 0.024)
    # Alt kenarda sadece yuksek agac tepeleri
    for ax, ay, ab in [(0.12,1.15,0.52), (0.36,1.18,0.48), (0.64,1.16,0.54), (0.88,1.14,0.50)]:
        agac(s, ax, ay, ab)
    return s

# 4. Veranda_Arka.png (1080 x 600 — gumusi yesil zeytin agaclari, uzak turkuaz deniz seridi, 2 minik beyaz yelkenli, sicak yaz gunesi)
def veranda_arka():
    s = Sahne(1080, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.82*W-0.05*W, 0.18*H-0.05*W, 0.82*W+0.05*W, 0.18*H+0.05*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.18, 0.15, 0.050), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.56, 0.12, 0.042), BULUT)
    for kx, ky in [(0.36,0.20), (0.41,0.17)]: kus(s, kx, ky, 0.014)
    # Uzak turkuaz Ege denizi seridi
    s.ekle(lambda d, W, H: d.rectangle([0, 0.54*H, W, 0.85*H], fill=255), DENIZ_UZAK)
    yelkenli(s, 0.36, 0.61, 0.042)
    yelkenli(s, 0.68, 0.59, 0.032)
    # Zeytinlik tepeleri
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.70, 0.07, 0.20, 1.3), ZEYTIN_ACIK)
    for zx, zy, zb in [(0.10,0.84,0.30), (0.24,0.82,0.26), (0.50,0.85,0.28), (0.78,0.83,0.32), (0.92,0.85,0.26)]:
        zeytin(s, zx, zy, zb)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.84, 0.03, 0.55, 0.8), TEPE_ON)
    return s

# 5. Plaj_Arka.png (1080 x 600 — parlak turkuaz deniz, beyaz dalga kopukleri, minik deniz fenerli ada, martilar, kumsal)
def plaj_arka():
    s = Sahne(1080, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.18*W-0.052*W, 0.18*H-0.052*W, 0.18*W+0.052*W, 0.18*H+0.052*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.44, 0.14, 0.052), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.78, 0.20, 0.042), BULUT)
    for kx, ky in [(0.28,0.24), (0.34,0.20), (0.60,0.22), (0.65,0.26)]: kus(s, kx, ky, 0.016)
    # Parlak turkuaz deniz
    s.ekle(lambda d, W, H: d.rectangle([0, 0.50*H, W, 0.90*H], fill=255), DENIZ_UZAK)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.64*H, W, 0.90*H], fill=255), DENIZ_YAKIN)
    # Uzakta minik deniz fenerli ada
    s.ekle(lambda d, W, H: d.ellipse([0.66*W, 0.46*H, 0.88*W, 0.58*H], fill=255), ADA_TAS)
    s.ekle(lambda d, W, H: d.rectangle([0.755*W, 0.35*H, 0.785*W, 0.50*H], fill=255), YELKEN_BEYAZ)
    s.ekle(lambda d, W, H: d.rectangle([0.755*W, 0.39*H, 0.785*W, 0.42*H], fill=255), FENER_KIRM)
    s.ekle(lambda d, W, H: d.polygon([(0.748*W, 0.35*H), (0.792*W, 0.35*H), (0.770*W, 0.31*H)], fill=255), FENER_KIRM)
    yelkenli(s, 0.30, 0.56, 0.044)
    # Beyaz dalga kopuk seritleri
    for wy, wa in [(0.66, 0.012), (0.74, 0.014), (0.81, 0.012)]:
        def kopuk(d, W, H, wy=wy, wa=wa):
            for k in range(16):
                x0 = (k/16.0)*W; x1 = ((k+0.7)/16.0)*W
                y0 = (wy + wa*math.sin(k*1.3))*H
                d.ellipse([x0, y0, x1, y0 + 0.016*H], fill=255)
        s.ekle(kopuk, KOPUK)
    # Sicak altin kumsal seridi
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.84, 0.03, 0.25, 0.9), KUM_SAHIL)
    return s

ciz(pencere_ebeveyn(), "pastel", "Pencere_Ebeveyn.png")
ciz(balkon_arka(), "pastel", "Balkon_Arka.png")
ciz(pencere_cati(), "pastel", "Pencere_Cati.png")
ciz(veranda_arka(), "pastel", "Veranda_Arka.png")
ciz(plaj_arka(), "pastel", "Plaj_Arka.png")
print("DUNYA 2 & 3 PASTEL MANZARALARI (5 PNG) TAMAM!")
