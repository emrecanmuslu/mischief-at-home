# Dunya 2 & Dunya 3 — Yeni Odalar Icin Pastel Duvar Tablolari (4 PNG · 916x500 · sus_ciz.py tarzi)
import sys, os, math

BURASI = os.path.dirname(os.path.abspath(__file__))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(BURASI, "dunya23_tablolar")
os.makedirs(OUT, exist_ok=True)

kaynak = open(os.path.join(BURASI, "sus_ciz.py"), encoding="utf-8").read()
kaynak = kaynak.split("\nif len(sys.argv) > 2")[0]
sys.argv = [sys.argv[0], OUT]
ns = {"__name__": "sus_ciz"}
exec(compile(kaynak, "sus_ciz.py", "exec"), ns)

Sahne, tepe, bulut, agac, ev, ciz, renk = ns["Sahne"], ns["tepe"], ns["bulut"], ns["agac"], ns["ev"], ns["ciz"], ns["renk"]
S = ns["S"]
GUNES, BULUT, UZAK, TEPE_ARKA, TEPE_ON = ns["GUNES"], ns["BULUT"], ns["UZAK"], ns["TEPE_ARKA"], ns["TEPE_ON"]
GOVDE, YAPRAK, CICEK = ns["GOVDE"], ns["YAPRAK"], ns["CICEK"]

PARSOMEN = renk(0.94, 0.89, 0.78)
DENIZ_M = renk(0.42, 0.72, 0.82)
ADA_YESIL = renk(0.56, 0.72, 0.46)
ROTA_KIRM = renk(0.84, 0.34, 0.28)
EGE_BEYAZ = renk(0.97, 0.96, 0.93)
EGE_MAVI = renk(0.24, 0.56, 0.78)
BEGONVIL = renk(0.86, 0.36, 0.56)
VAZO_TURK = renk(0.32, 0.68, 0.72)
MASA_AHSAP = renk(0.74, 0.56, 0.38)
PLAN_MAVI = renk(0.26, 0.46, 0.66)
PLAN_CIZGI = renk(0.94, 0.96, 0.98)

# 1. Tablo_DenizHaritasi.png (Misafir Odasi — korsan/yazlik hazine haritasi)
def tablo_deniz_haritasi():
    s = Sahne(916, 500)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), DENIZ_M)
    # 3 ada
    s.ekle(lambda d, W, H: d.ellipse([0.08*W, 0.24*H, 0.36*W, 0.72*H], fill=255), PARSOMEN)
    s.ekle(lambda d, W, H: d.ellipse([0.12*W, 0.30*H, 0.31*W, 0.64*H], fill=255), ADA_YESIL)
    s.ekle(lambda d, W, H: d.ellipse([0.56*W, 0.16*H, 0.88*W, 0.68*H], fill=255), PARSOMEN)
    s.ekle(lambda d, W, H: d.ellipse([0.62*W, 0.24*H, 0.82*W, 0.58*H], fill=255), ADA_YESIL)
    s.ekle(lambda d, W, H: d.ellipse([0.38*W, 0.68*H, 0.58*W, 0.90*H], fill=255), PARSOMEN)
    # Kesikli hazine rotasi + X isareti
    def rota(d, W, H):
        pts = [(0.24,0.52), (0.34,0.44), (0.44,0.52), (0.50,0.68), (0.60,0.56), (0.70,0.40)]
        for i in range(len(pts)-1):
            x0,y0 = pts[i]; x1,y1 = pts[i+1]
            d.ellipse([((x0+x1)*0.5-0.012)*W, ((y0+y1)*0.5-0.018)*H, ((x0+x1)*0.5+0.012)*W, ((y0+y1)*0.5+0.018)*H], fill=255)
        cx, cy = 0.72*W, 0.38*H
        d.line([(cx-26*S, cy-26*S), (cx+26*S, cy+26*S)], fill=255, width=10*S)
        d.line([(cx+26*S, cy-26*S), (cx-26*S, cy+26*S)], fill=255, width=10*S)
    s.ekle(rota, ROTA_KIRM)
    # Pusula gulu (sag alt)
    def pusula(d, W, H):
        cx, cy, r = 0.86*W, 0.80*H, 42*S
        d.polygon([(cx, cy-r), (cx+r*0.24, cy), (cx, cy+r), (cx-r*0.24, cy)], fill=255)
        d.polygon([(cx-r, cy), (cx, cy-r*0.24), (cx+r, cy), (cx, cy+r*0.24)], fill=255)
    s.ekle(pusula, GUNES)
    return s

# 2. Tablo_EgeEvleri.png (Yazlik Salon — beyaz badana, mavi kubbeli Ege evleri & begonvil)
def tablo_ege_evleri():
    s = Sahne(916, 500)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.84*W-0.055*W, 0.20*H-0.055*W, 0.84*W+0.055*W, 0.20*H+0.055*W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.24, 0.18, 0.055), BULUT)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.56*H, W, H], fill=255), DENIZ_M)
    # 3 beyaz Ege evi + mavi kubbe & panjurlar
    for ex, ey, ew, eh in [(0.18,0.88,0.22,0.36), (0.44,0.84,0.24,0.42), (0.72,0.90,0.22,0.34)]:
        s.ekle(lambda d, W, H, ex=ex, ey=ey, ew=ew, eh=eh: d.rectangle([(ex-ew/2)*W, (ey-eh)*H, (ex+ew/2)*W, ey*H], fill=255), EGE_BEYAZ)
        s.ekle(lambda d, W, H, ex=ex, ey=ey, ew=ew, eh=eh: d.pieslice([(ex-ew*0.42)*W, (ey-eh-ew*0.42)*H, (ex+ew*0.42)*W, (ey-eh+ew*0.42)*H], 180, 360, fill=255), EGE_MAVI)
        s.ekle(lambda d, W, H, ex=ex, ey=ey, ew=ew, eh=eh: d.rectangle([(ex-ew*0.18)*W, (ey-eh*0.62)*H, (ex+ew*0.18)*W, (ey-eh*0.30)*H], fill=255), EGE_MAVI)
    # Begonvil cicekleri
    for bx, by in [(0.30,0.74), (0.33,0.78), (0.58,0.70), (0.61,0.76), (0.84,0.78)]:
        s.ekle(lambda d, W, H, bx=bx, by=by: d.ellipse([bx*W-24*S, by*H-22*S, bx*W+24*S, by*H+22*S], fill=255), BEGONVIL)
    return s

# 3. Tablo_CicekVazo.png (Ebeveyn Odasi — pastel cicek buketi natürmort)
def tablo_cicek_vazo():
    s = Sahne(916, 500)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), PARSOMEN)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.74*H, W, H], fill=255), MASA_AHSAP)
    # Yapraklar & saplar
    def sap(d, W, H):
        for dx, dy in [(-0.12,-0.32), (0,-0.38), (0.12,-0.30), (-0.06,-0.22), (0.07,-0.24)]:
            d.line([(0.5*W, 0.56*H), ((0.5+dx)*W, (0.56+dy)*H)], fill=255, width=10*S)
            d.ellipse([((0.5+dx*0.6)-0.03)*W, ((0.56+dy*0.55)-0.025)*H, ((0.5+dx*0.6)+0.03)*W, ((0.56+dy*0.55)+0.025)*H], fill=255)
    s.ekle(sap, YAPRAK)
    # Vazo
    s.ekle(lambda d, W, H: d.ellipse([0.39*W, 0.48*H, 0.61*W, 0.84*H], fill=255), VAZO_TURK)
    s.ekle(lambda d, W, H: d.rectangle([0.45*W, 0.42*H, 0.55*W, 0.54*H], fill=255), VAZO_TURK)
    # Cicek baslari
    for i, (fx, fy) in enumerate([(0.38,0.24), (0.50,0.18), (0.62,0.26), (0.44,0.34), (0.57,0.32)]):
        c = [BEGONVIL, GUNES, CICEK[0], CICEK[2], BEGONVIL][i]
        s.ekle(lambda d, W, H, fx=fx, fy=fy: d.ellipse([fx*W-34*S, fy*H-34*S, fx*W+34*S, fy*H+34*S], fill=255), c)
        s.ekle(lambda d, W, H, fx=fx, fy=fy: d.ellipse([fx*W-12*S, fy*H-12*S, fx*W+12*S, fy*H+12*S], fill=255), GUNES if i!=1 else ROTA_KIRM)
    return s

# 4. Tablo_MaketPlan.png (Cati Kati / Baba Atolyesi — mavi blueprint uzerinde maket gemi & ucak plani)
def tablo_maket_plan():
    s = Sahne(916, 500)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), PLAN_MAVI)
    def izgara(d, W, H):
        for x in range(1, 12): d.line([(x/12.0*W, 0), (x/12.0*W, H)], fill=255, width=2*S)
        for y in range(1, 7): d.line([(0, y/7.0*H), (W, y/7.0*H)], fill=255, width=2*S)
        # Dis cerceve
        d.rectangle([28*S, 28*S, W-28*S, H-28*S], outline=255, width=5*S)
        # Ortada maket yelkenli cizimi
        d.polygon([(0.24*W, 0.68*H), (0.74*W, 0.68*H), (0.66*W, 0.82*H), (0.32*W, 0.82*H)], outline=255, width=7*S)
        d.line([(0.49*W, 0.16*H), (0.49*W, 0.68*H)], fill=255, width=7*S)
        d.polygon([(0.50*W, 0.20*H), (0.72*W, 0.62*H), (0.50*W, 0.62*H)], outline=255, width=7*S)
        d.polygon([(0.48*W, 0.28*H), (0.28*W, 0.62*H), (0.48*W, 0.62*H)], outline=255, width=7*S)
        # Kucuk olcu dairesi (sol ust)
        d.ellipse([0.08*W, 0.14*H, 0.18*W, 0.32*H], outline=255, width=5*S)
    s.ekle(izgara, PLAN_CIZGI)
    return s

ciz(tablo_deniz_haritasi(), "pastel", "Tablo_DenizHaritasi.png")
ciz(tablo_ege_evleri(), "pastel", "Tablo_EgeEvleri.png")
ciz(tablo_cicek_vazo(), "pastel", "Tablo_CicekVazo.png")
ciz(tablo_maket_plan(), "pastel", "Tablo_MaketPlan.png")
print("DUNYA 2 & 3 PASTEL TABLOLAR (4 PNG) TAMAM!")
