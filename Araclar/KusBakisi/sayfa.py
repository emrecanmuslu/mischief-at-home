# -*- coding: utf-8 -*-
"""Kuşbakışı sayfaları (Revize 5, 2026-12-20).

Unity aracı (Yaramaz/Denetim/Kuşbakışı sayfaları, KusBakisi.cs) her bölüm için kb_###.png (tepe), kam_###.png (oyun
kamerası) ve kb_###.json üretir. Bu betik üstlerine çizer:
  * karo:  <cikis>/karo/kb_###.png  (768 px, çizimli tepe görüntüsü)
  * bölüm: <cikis>/bolum/kb_###.jpg (tepe + oyun kamerası yan yana, ~1024 px; rapor paketi için; hata/uyarı bandı yok,
           KAM 2'li bölümde kam2_###.png 3. sütun; 2026-12-21 rapor kontrolü)
  * sayfa: <cikis>/kusbakisi_d1a.png ... (dünya başına 20'lik iki sayfa)
Kullanım: python -I sayfa.py <kaynak_klasor> <cikis_klasor> [no ...]
"""
import json, os, sys, math
from PIL import Image, ImageDraw, ImageFont

FONT = "C:/Windows/Fonts/arialbd.ttf"
FONT_N = "C:/Windows/Fonts/arial.ttf"
RENK = {  # rol → (dolgu, yazı)
    "hedef": ((214, 48, 49), (255, 255, 255)),
    "adim": ((9, 132, 227), (255, 255, 255)),
    "yer": ((0, 160, 140), (255, 255, 255)),
    "gizli": ((142, 68, 173), (255, 255, 255)),
    "bedel": ((230, 126, 34), (255, 255, 255)),
    "alternatif": ((196, 160, 24), (25, 25, 25)),
    "diger": ((90, 90, 90), (235, 235, 235)),
}
K2_RENK = (255, 140, 0)


def rol_renk(rol):
    return RENK.get(rol, RENK["diger"])


GENEL = {"yer", "yuksek", "alcak", "cocuk"}


def rol_tamamla(j):
    """Eski kb JSON'u için (rapor.py'deki ile aynı): karartır/bedel geçiş eşyası 'bedel' (B), kaza dışı geçişte geçen rolsüz
    eşya/yer 'alternatif' (A). Yeni JSON'da (KusBakisi.cs) bu roller zaten gelir."""
    bedel, alt = set(), set()
    for d in j.get("durumlar") or []:
        for g in d["gecisler"]:
            if g["sonuc"] == "Kaza":
                continue
            adlar = (g.get("esya") or "").split("|") + [g.get("yer") or ""]
            if g.get("bedel") or g.get("karartir"):
                bedel.add(adlar[0])
            alt.update(adlar)
    for e in j["esyalar"]:
        if e["rol"] != "diger" or e["k"] in GENEL:
            continue
        if e["k"] in bedel:
            e["rol"], e["etiket"] = "bedel", e["etiket"] + ["B"]
        elif e["k"] in alt:
            e["rol"], e["etiket"] = "alternatif", e["etiket"] + ["A"]


def gizli_kapak(e):
    """Görevle ilgisiz dolap kapağı/çekmece (Acilir, rol yok): haritada etiketsiz küçük nokta (rapor kontrolü 3.8)."""
    return e.get("tur") == "Acilir" and e["rol"] == "diger"


def carpi_gerekir(e):
    """Kırmızı X yalnız ölçülmüş, saklı/içinde olmayan ve gerçekten görünmeyen önemli eşyaya."""
    if e["rol"] in ("diger",) or e.get("baslangictaAktif") is False:
        return False
    if e["icinde"] or e.get("sakli") or e["gorunur"] < 0:
        return False
    return e["gorunur"] == 0 or not e["cevrilir"]


def sakli_simgesi(d, x, y):
    """Saklı / içinde / başlangıçta inaktif eşya: kesikli çerçeve + 'saklı' yazısı (kırmızı X yerine)."""
    r = 15
    for i in range(0, 360, 30):
        a0, a1 = math.radians(i), math.radians(i + 15)
        d.line([(x + r * math.cos(a0), y + r * math.sin(a0)), (x + r * math.cos(a1), y + r * math.sin(a1))], fill=(255, 255, 255), width=3)
    ft = f(11)
    w = d.textlength("saklı", font=ft)
    d.rectangle([x - w / 2 - 3, y + r + 1, x + w / 2 + 3, y + r + 15], fill=(40, 40, 46))
    d.text((x - w / 2, y + r + 2), "saklı", font=ft, fill=(255, 255, 255))


def f(boy, kalin=True):
    return ImageFont.truetype(FONT if kalin else FONT_N, boy)


def kisalt(k, n=7):
    return k if len(k) <= n else k[:n - 1] + "…"


def ok(d, x, y, dx, dz, uz, renk, kal=4):
    ex, ey = x + dx * uz, y - dz * uz
    d.line([(x, y), (ex, ey)], fill=renk, width=kal)
    a = math.atan2(ey - y, ex - x)
    for s in (2.5, -2.5):
        d.line([(ex, ey), (ex - 12 * math.cos(a + s * 0.25 * math.pi / 2.5 * 1.6), ey - 12 * math.sin(a + s * 0.25 * math.pi / 2.5 * 1.6))], fill=renk, width=kal)


def rozet(d, x, y, yazi, dolgu, yrenk, boy=17):
    ft = f(boy)
    w = d.textlength(yazi, font=ft)
    h = boy + 6
    d.rounded_rectangle([x - w / 2 - 5, y - h / 2, x + w / 2 + 5, y + h / 2], radius=6, fill=dolgu, outline=(255, 255, 255), width=2)
    d.text((x - w / 2, y - h / 2 + 2), yazi, font=ft, fill=yrenk)
    return (x - w / 2 - 5, y - h / 2, x + w / 2 + 5, y + h / 2)


def ciz(kaynak, no, dis=False):
    """dis=True: dış rapor paketi görseli (hata/uyarı bandı yok; yalnız rota, KAM 2, gece, anne)."""
    j = json.load(open(os.path.join(kaynak, f"kb_{no:03d}.json"), encoding="utf-8"))
    rol_tamamla(j)
    taban = Image.open(os.path.join(kaynak, f"kb_{no:03d}.png")).convert("RGBA")
    # tepe görüntüsü biraz soluklaşır, çizimler öne çıksın
    taban = Image.blend(taban, Image.new("RGBA", taban.size, (255, 255, 255, 255)), 0.18)
    kat = Image.new("RGBA", taban.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(kat)
    # NavMesh (soluk yeşil)
    for t in j["navPx"]:
        d.polygon([(t[0], t[1]), (t[2], t[3]), (t[4], t[5])], fill=(60, 200, 90, 45))
    # kamera görüş alanı
    k = j["kamera"]
    fr = [tuple(p) for p in k["frustumPx"]]
    d.polygon(fr[1:], fill=(255, 230, 0, 38), outline=(255, 200, 0, 200))
    for p in fr[1:]:
        d.line([fr[0], p], fill=(255, 200, 0, 150), width=2)
    # ikinci kamera (KAM 2) görüş alanı: turuncu yelpaze (eski çıktıda yok)
    k2 = j.get("kamera2")
    if k2 and k2.get("frustumPx"):
        fr2 = [tuple(p) for p in k2["frustumPx"]]
        d.polygon(fr2[1:], fill=(255, 140, 0, 34), outline=(255, 140, 0, 210))
        for p in fr2[1:]:
            d.line([fr2[0], p], fill=(255, 140, 0, 150), width=2)
    taban = Image.alpha_composite(taban, kat)
    d = ImageDraw.Draw(taban)
    # oda sınırı ve yan oda
    o = j["odaPx"]
    d.rectangle(o, outline=(255, 255, 255), width=2)
    for y in j.get("yanOdaPx") or []:
        for i in range(int(y[0]), int(y[2]), 14):
            d.line([(i, y[1]), (min(i + 7, y[2]), y[1])], fill=(255, 140, 0), width=3)
            d.line([(i, y[3]), (min(i + 7, y[2]), y[3])], fill=(255, 140, 0), width=3)
        for i in range(int(y[1]), int(y[3]), 14):
            d.line([(y[0], i), (y[0], min(i + 7, y[3]))], fill=(255, 140, 0), width=3)
            d.line([(y[2], i), (y[2], min(i + 7, y[3]))], fill=(255, 140, 0), width=3)
        d.text((y[0] + 6, y[1] + 4), "YAN ODA", font=f(15), fill=(255, 140, 0))
    # rota
    r = [tuple(p) for p in j["rotaPx"]]
    if len(r) > 1:
        d.line(r, fill=(0, 0, 0), width=7, joint="curve")
        d.line(r, fill=(0, 230, 255), width=4, joint="curve")
        for p in r[1:]:
            d.ellipse([p[0] - 4, p[1] - 4, p[0] + 4, p[1] + 4], fill=(0, 230, 255))
    # eşya kutuları
    for e in j["esyalar"]:
        dolgu = rol_renk(e["rol"])[0]
        kb = e["kutuPx"]
        if e["rol"] != "diger" and e.get("baslangictaAktif", True):
            d.rectangle([min(kb[0], kb[2]), min(kb[1], kb[3]), max(kb[0], kb[2]), max(kb[1], kb[3])], outline=dolgu, width=3)
    # kamera simgesi
    cx, cy = k["px"]
    d.rectangle([cx - 11, cy - 11, cx + 11, cy + 11], fill=(30, 30, 30), outline=(255, 200, 0), width=3)
    d.text((cx - 6, cy - 9), "K", font=f(15), fill=(255, 200, 0))
    k2px = (k2 or {}).get("px") or k.get("k2px")
    if k2px:
        x2, y2 = k2px
        d.rectangle([x2 - 13, y2 - 11, x2 + 13, y2 + 11], fill=(30, 30, 30), outline=(255, 140, 0), width=3)
        d.text((x2 - 10, y2 - 9), "K2", font=f(15), fill=(255, 140, 0))
    if j.get("anneYeriPx"):
        ax, ay = j["anneYeriPx"]
        rozet(d, ax, ay, "ANNE", (120, 40, 40), (255, 255, 255), 15)
    # kişiler / hayvanlar
    for p in j["kisiler"]:
        x, y = p["px"]
        hay = p["ad"].startswith("hayvan")
        renk = (139, 90, 43) if hay else (110, 40, 90)
        d.rectangle([x - 10, y - 10, x + 10, y + 10], fill=renk, outline=(255, 255, 255), width=2)
        ok(d, x, y, p["yon"][0], p["yon"][1], 28, renk, 3)
        rozet(d, x, y + 22, kisalt(p["ad"].split(":")[1], 10), renk, (255, 255, 255), 13)
    # çocuk
    c = j["cocuk"]
    x, y = c["px"]
    ok(d, x, y, c["yon"][0], c["yon"][1], 42, (0, 0, 0), 8)
    ok(d, x, y, c["yon"][0], c["yon"][1], 42, (255, 60, 200), 5)
    d.ellipse([x - 13, y - 13, x + 13, y + 13], fill=(255, 60, 200), outline=(255, 255, 255), width=3)
    d.text((x - 5, y - 9), "Ç", font=f(15), fill=(255, 255, 255))
    # etiketler (önemli olanlar en son, üstte)
    dolu = []
    sirali = sorted(j["esyalar"], key=lambda e: 0 if e["rol"] == "diger" else 1)
    for e in sirali:
        x, y = e["px"]
        if gizli_kapak(e):
            d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=(150, 150, 150), outline=(40, 40, 40))
            continue
        dolgu, yr = rol_renk(e["rol"])
        et = ",".join(e["etiket"])
        yazi = (et + " " if et else "") + kisalt(e["k"], 8 if e["rol"] != "diger" else 6)
        boy = 16 if e["rol"] != "diger" else 12
        # çakışan etiketi aşağı kaydır
        for _ in range(8):
            w = d.textlength(yazi, font=f(boy)) / 2 + 6
            kut = (x - w, y - boy / 2 - 3, x + w, y + boy / 2 + 3)
            if not any(kut[0] < b[2] and kut[2] > b[0] and kut[1] < b[3] and kut[3] > b[1] for b in dolu):
                break
            y += boy + 6
        if e["rol"] != "diger" and (e["icinde"] or e.get("sakli") or e.get("baslangictaAktif") is False):
            sakli_simgesi(d, x, y)
        dolu.append(rozet(d, x, y, yazi, dolgu, yr, boy))
        if carpi_gerekir(e):
            d.line([(x - 14, y - 14), (x + 14, y + 14)], fill=(255, 0, 0), width=4)
            d.line([(x - 14, y + 14), (x + 14, y - 14)], fill=(255, 0, 0), width=4)
    # başlık
    gece = " · GECE" if j["gece"] else ""
    anne = f" · anne {j['anneSure']:.0f} sn" if j["anneSure"] > 0 else ""
    bas = f"#{no} {j['ad']} · {j['oda']}{gece}{anne}"
    d.rectangle([0, 0, taban.width, 30], fill=(20, 20, 24))
    if dis:
        ikinci = bool(k2) or "k2px" in k
        durum = ("KAM 2 · " if ikinci else "") + f"rota {j['rotaUzun']:.1f} m"
        durum_renk = (220, 220, 220)
    else:
        hs, us = len(j["hatalar"]), len(j["uyarilar"])
        durum = f"{hs} hata · {us} uyarı · rota {j['rotaUzun']:.1f} m"
        durum_renk = (255, 90, 90) if hs else ((255, 210, 90) if us else (140, 255, 140))
    w = d.textlength(durum, font=f(16))
    # başlık sığmazsa kısaltılır (taşma yok)
    while d.textlength(bas, font=f(18)) > taban.width - w - 24 and len(bas) > 10:
        bas = bas[:-2] + "…"
    d.text((8, 5), bas, font=f(18), fill=(255, 255, 255))
    d.text((taban.width - w - 8, 6), durum, font=f(16), fill=durum_renk)
    # ölçek çubuğu (1 m)
    m = taban.width / (2 * j["olcek"])
    d.rectangle([10, taban.height - 22, 10 + m, taban.height - 14], fill=(255, 255, 255), outline=(0, 0, 0))
    d.text((16 + m, taban.height - 28), "1 m", font=f(14), fill=(255, 255, 255))
    return taban.convert("RGB"), j


def lejant(gen):
    im = Image.new("RGB", (gen, 64), (24, 24, 28))
    d = ImageDraw.Draw(im)
    x = 12
    for ad, rol in [("durum hedefi (çocuk gider) = 1,2…", "hedef"), ("oyuncu adımı 1a,1b…", "adim"), ("adımın yeri →1a / hayvan h1", "yer"),
                    ("gizli G", "gizli"), ("bedelli B", "bedel"), ("alternatif A", "alternatif"), ("diğer eşya", "diger")]:
        b = rozet(d, x + d.textlength(ad, font=f(16)) / 2 + 6, 20, ad, RENK[rol][0], RENK[rol][1], 16)
        x = b[2] + 12
    t = ("Ç pembe = çocuk + bakış oku · mavi çizgi = çocuğun rotası · sarı = KAM 1 ilk görüş alanı, turuncu = KAM 2 · yeşil = yürünür zemin · "
         "kahve = hayvan, mor = kişi · kırmızı X = kameradan görünmüyor · kesikli halka = saklı · gri nokta = ilgisiz kapak · turuncu kesik = yan oda")
    ft = f(14, False)
    while d.textlength(t, font=ft) > gen - 24 and len(t) > 20:  # taşma yok
        t = t[:-2] + "…"
    d.text((12, 40), t, font=ft, fill=(220, 220, 220))
    return im


def main():
    kaynak, cikis = sys.argv[1], sys.argv[2]
    nolar = [int(a) for a in sys.argv[3:]] or list(range(1, 121))
    for alt in ("karo", "bolum"):
        os.makedirs(os.path.join(cikis, alt), exist_ok=True)
    karolar = {}
    for no in nolar:
        if not os.path.exists(os.path.join(kaynak, f"kb_{no:03d}.json")):
            continue
        im, j = ciz(kaynak, no)
        im.save(os.path.join(cikis, "karo", f"kb_{no:03d}.png"))
        karolar[no] = im
        # bölüm görseli (dış rapor paketi): tepe (hata/uyarı bandı yok) + oyun kamerası (+ varsa KAM 2 karesi, 3. sütun)
        kp = os.path.join(kaynak, f"kam_{no:03d}.png")
        if os.path.exists(kp):
            dis_im, _ = ciz(kaynak, no, dis=True)
            kareler = [("oyun kamerası · KAM 1" if j.get("kamera2") or "k2px" in j["kamera"] else "oyun kamerası", kp, (255, 200, 0))]
            kp2 = os.path.join(kaynak, f"kam2_{no:03d}.png")
            if os.path.exists(kp2):
                kareler.append(("KAM 2", kp2, K2_RENK))
            resimler = []
            for ad, yol, rk in kareler:
                r = Image.open(yol).convert("RGB")
                resimler.append((ad, r.resize((int(r.width * dis_im.height / r.height), dis_im.height)), rk))
            gen = dis_im.width + sum(r.width + 6 for _, r, _ in resimler)
            bir = Image.new("RGB", (gen, dis_im.height), (20, 20, 24))
            bir.paste(dis_im, (0, 0))
            dd = ImageDraw.Draw(bir)
            x = dis_im.width + 6
            for ad, r, rk in resimler:
                bir.paste(r, (x, 0))
                # başlık açık duvar/gökyüzü üstünde de okunsun: soldaki gibi koyu üst bar (rapor kontrolü 3.8)
                dd.rectangle([x, 0, x + r.width, 30], fill=(20, 20, 24))
                dd.rectangle([x, 0, x + 4, 30], fill=rk)
                yazi = ad
                while dd.textlength(yazi, font=f(15)) > r.width - 18 and len(yazi) > 4:
                    yazi = yazi[:-2] + "…"
                dd.text((x + 10, 7), yazi, font=f(15), fill=(255, 255, 255))
                x += r.width + 6
            # ölçek: iki sütunlu görsel 1024 px genişlik; üç sütunluda aynı ölçek korunur (görsel genişler)
            o = 1024 / (dis_im.width + resimler[0][1].width + 6)
            bir = bir.resize((int(bir.width * o), int(bir.height * o)), Image.LANCZOS)
            bir.save(os.path.join(cikis, "bolum", f"kb_{no:03d}.jpg"), quality=78, optimize=True)
    if len(sys.argv) > 3:
        return
    # dünya sayfaları: 20 karo, 4 sütun × 5 satır, karo 512 px
    K, S = 512, 4
    for dn, (a, b) in enumerate([(1, 40), (41, 80), (81, 120)], 1):
        for pi, (p0, p1) in enumerate([(a, a + 19), (a + 20, b)]):
            nos = [n for n in range(p0, p1 + 1) if n in karolar]
            if not nos:
                continue
            satir = math.ceil(len(nos) / S)
            sayfa = Image.new("RGB", (K * S, 64 + K * satir), (24, 24, 28))
            sayfa.paste(lejant(K * S), (0, 0))
            for i, n in enumerate(nos):
                sayfa.paste(karolar[n].resize((K, K), Image.LANCZOS), ((i % S) * K, 64 + (i // S) * K))
            sayfa.save(os.path.join(cikis, f"kusbakisi_d{dn}{'ab'[pi]}.png"), optimize=True)


if __name__ == "__main__":
    main()
