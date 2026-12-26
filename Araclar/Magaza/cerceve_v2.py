# -*- coding: utf-8 -*-
"""Mağaza ekran görüntüleri, 2026-12-26 seti (iOS 1290x2796, tr + en): cerceve.py'nin tasarım dili (keçe arka plan,
dikişli pencere, Baloo başlık) yeni ham görüntülerle. Eski set (cerceve.py, 12-14) olduğu gibi kalır.

Kullanım:  python -I Araclar/Magaza/cerceve_v2.py <çıktı klasörü>
Ham görüntüler <çıktı>/raw_tr/ ve <çıktı>/raw_en/ altında (oyun o dilde yakalandı; 1290x2796, test aracı/FPS yok).
Çıktı: <çıktı>/ios_tr/01..08.png, ios_en/01..08.png, onizleme_tr.png, onizleme_en.png.
"""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cerceve as c  # noqa: E402

# ust: ham görüntüde pencereye giren bölgenin üst kenarı (ham piksel; pencere ham görüntünün 1290x2399'unu gösterir).
# yol: ipucu noktaları (ham koordinat: başlangıç, bitiş, kontrol) + yardımcı el (uç, boy, açı).
CEKIM = [
    dict(no=1, dosya="01_vazo.png", renk="#e2a441", en="Outsmart the toddler!", tr="Minik yaramazı atlat!", ust=0,
         yol=((1114, 1440), (1060, 985), (820, 1180)), el=((1090, 1430), 0.36, 60),
         yol_en=((660, 1375), (530, 955), (400, 1210)), el_en=None),  # en karesinde el yok: kol ucu pencere içinde kalıyor
    dict(no=2, dosya="02_kaza.png", renk="#c8604a", en="Wrong move? POOF!", tr="Yanlış hamle? PUF!",
         vurgu=("POOF!", "PUF!"), ust=150),
    dict(no=3, dosya="03_yazlik.png", renk="#5f9488", en="Grandma's beach house!", tr="Büyükannenin yazlığı!", ust=0),
    dict(no=4, dosya="04_kacis.png", renk="#7d6aa8", en="The great escape!", tr="Büyük kaçış başlıyor!", ust=0),
    dict(no=5, dosya="05_deliller.png", renk="#d9704e", en="Hide the evidence!", tr="Delilleri karart!", ust=0),
    dict(no=6, dosya="06_alet.png", renk="#2f7f7a", en="Tricky tools, real physics", tr="Akıllı aletler, gerçek fizik", ust=0),
    dict(no=7, dosya="07_evim.png", renk="#8a6a55", en="Decorate your home!", tr="Evini döşe!", ust=0),
    dict(no=8, dosya="08_menu.png", renk="#e2a441", en="120 levels of mischief", tr="120 seviye yaramazlık",
         vurgu=("120",), ust=0),
]


def cizimler_uret(cek, dil):
    if "yol" not in cek:
        return None
    a, b, k = cek.get("yol_" + dil, cek["yol"])
    el = cek.get("el_" + dil, cek["el"])
    uc, boy, aci = el if el else (None, 0, 0)

    def ciz(im, s):
        im = c.ipucu_yolu(im, (a[0] * s, a[1] * s), (b[0] * s, b[1] * s), (k[0] * s, k[1] * s), olcek=s / 0.907)
        return im if el is None else c.el_koy(im, (uc[0] * s, uc[1] * s), boy=boy * s / 0.907, aci=aci)
    return ciz


def sayfa(cek, dil, ham_klasor):
    D = c.DUZEN["ios"]
    renk = c.hx(cek["renk"])
    taban = c.arka_plan(D["W"], D["H"], renk, tohum=cek["no"] + 20)
    vr = c.HARDAL if renk != c.HARDAL else c.KIREMIT
    c.baslik(taban, cek[dil], D, cek.get("vurgu", ()), vr)
    x0, y0, x1, y1 = D["pen"]
    ham = c.Image.open(os.path.join(ham_klasor, cek["dosya"])).convert("RGB")
    assert ham.size == (1290, 2796), (cek["dosya"], ham.size)
    ic = c.ham_kirp(ham, x1 - x0, y1 - y0, cek["ust"], cizimler_uret(cek, dil))
    c.pencere_koy(taban, ic, D["pen"], D)
    return taban


def main():
    kok = sys.argv[1]
    for dil in ("tr", "en"):
        ham = os.path.join(kok, "raw_" + dil)
        cikti = os.path.join(kok, "ios_" + dil)
        os.makedirs(cikti, exist_ok=True)
        yollar = []
        for cek in CEKIM:
            if not os.path.exists(os.path.join(ham, cek["dosya"])):
                print("eksik", dil, cek["dosya"])
                continue
            im = sayfa(cek, dil, ham)
            yol = os.path.join(cikti, f"{cek['no']:02d}.png")
            im.save(yol, optimize=True)
            yollar.append(yol)
            print(yol, im.size)
        if yollar:
            c.onizleme(yollar, os.path.join(kok, f"onizleme_{dil}.png"))


if __name__ == "__main__":
    main()
