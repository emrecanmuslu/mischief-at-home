# Bahçe (Seviye 7) arka plan manzarası: çitin ve evin ardında, pastel boya (sus_ciz.py ile aynı tarz ve yardımcılar).
# Kullanım: python -I bahce_ciz.py <cikti_klasoru>
# sus_ciz.py değiştirilmez: yardımcıları (Sahne, tepe, bulut, agac, ev, ciz) dosyanın çizim bölümü çalışmadan alınır.
import sys, os, math

BURASI = os.path.dirname(os.path.abspath(__file__))
OUT = sys.argv[1]
kaynak = open(os.path.join(BURASI, "sus_ciz.py"), encoding="utf-8").read()
kaynak = kaynak.split("\nif len(sys.argv) > 2")[0]  # yalnız tanımlar; mevcut çizimler yeniden üretilmez
sys.argv = [sys.argv[0], OUT]
ns = {"__name__": "sus_ciz"}
exec(compile(kaynak, "sus_ciz.py", "exec"), ns)

Sahne, tepe, bulut, agac, ev, ciz, renk = ns["Sahne"], ns["tepe"], ns["bulut"], ns["agac"], ns["ev"], ns["ciz"], ns["renk"]
S = ns["S"]
GUNES, BULUT, UZAK = ns["GUNES"], ns["BULUT"], ns["UZAK"]
TEPE_ARKA, TEPE_ON = ns["TEPE_ARKA"], ns["TEPE_ON"]
KOMSU_CATI, KOMSU_DUVAR, YAPRAK2, GOVDE = ns["KOMSU_CATI"], ns["KOMSU_DUVAR"], ns["YAPRAK2"], ns["GOVDE"]
KAVAK = renk(0.36, 0.56, 0.34)
CIM_KOYU = renk(0.53, 0.70, 0.40)


def kavak(s, x, y, boy):  # Anadolu kavağı: ince uzun taç
    s.ekle(lambda d, W, H: d.rectangle([(x - 0.004) * W, (y - boy * 0.18) * H, (x + 0.004) * W, y * H], fill=255), GOVDE)
    s.ekle(lambda d, W, H: d.ellipse([x * W - boy * 0.11 * H, (y - boy) * H, x * W + boy * 0.11 * H, (y - boy * 0.12) * H], fill=255), KAVAK)


def bahce_arka():
    # 1,8:1 dörtgen (18 x 10 m); alttaki çim şeridi çitin ardında kalır, üstü gök
    s = Sahne(1080, 600)
    s.ekle(lambda d, W, H: d.rectangle([0, 0, W, H], fill=255), None, "gok")
    s.ekle(lambda d, W, H: d.ellipse([0.82 * W - 0.04 * W, 0.16 * H - 0.04 * W, 0.82 * W + 0.04 * W, 0.16 * H + 0.04 * W], fill=255), GUNES, "gunes")
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.16, 0.14, 0.045), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.48, 0.1, 0.035), BULUT)
    s.ekle(lambda d, W, H: bulut(d, W, H, 0.66, 0.22, 0.03), BULUT)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.6, 0.1, 0.15, 1.6), UZAK)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.68, 0.08, 0.6, 1.1), TEPE_ARKA)
    ev(s, 0.28, 0.76, 0.06, KOMSU_DUVAR, KOMSU_CATI, kapi=False)
    ev(s, 0.74, 0.77, 0.05, KOMSU_DUVAR, KOMSU_CATI, kapi=True)
    for kx in (0.08, 0.11, 0.42, 0.45, 0.9):
        kavak(s, kx, 0.79, 0.24)
    agac(s, 0.58, 0.82, 0.3)
    agac(s, 0.2, 0.83, 0.26)
    s.ekle(lambda d, W, H: tepe(d, W, H, 0.8, 0.03, 0.3, 0.7), TEPE_ON)
    s.ekle(lambda d, W, H: d.rectangle([0, 0.88 * H, W, H], fill=255), CIM_KOYU)
    return s


ciz(bahce_arka(), "pastel", "Bahce_Arka.png")
print("tamam")
