# -*- coding: utf-8 -*-
"""Level design rapor paketi (Revize 5, 2026-12-20).

Başka yapay zekaların bölümleri yorumlayabilmesi için kendi başına anlaşılır paket üretir:
  Tasarim/LevelDesign_Rapor/00_OKU_BENI.md, D1/Sv001.md … D3/Sv120.md, gorsel/Sv###.jpg (3 haneli),
  tum_bolumler.json, tum_bolumler_tek_dosya.md, d1_tek.md, d2_tek.md, d3_tek.md
Girdi: Unity kuşbakışı aracının çıktısı (kb_###.json) + sayfa.py'nin bolum/kb_###.jpg görselleri + (varsa) regresyon raporu.
Kullanım (proje kökünden):
  python -I Araclar/KusBakisi/rapor.py <kb_klasoru> <sayfa_cikis_klasoru> [regresyon.txt ...] [--cikis <deneme_klasoru>]
Puan/yorum içermez (dış yorumcular etkilenmesin); değerlendirme Tasarim/KusBakisi_Degerlendirme.md'de.
"""
import csv, glob, json, os, re, shutil, sys

KOK = os.getcwd()
CIKIS = os.path.join(KOK, "Tasarim", "LevelDesign_Rapor")

TUR = {  # Etkilesimli türü → (tr, en)
    "SurukleEsya": ("Sürüklenir eşya: tutup taşınır, yuvaya/çocuğa/yere bırakılır", "Draggable item: pick up, carry, drop into a slot / onto the child / the floor"),
    "Acilir": ("Açılır: kapak/kapı/çekmece; dokununca açılır-kapanır, içine eşya konabilir", "Openable: lid/door/drawer; tap to open-close, items can be stored inside"),
    "Yuva": ("Yuva: eşyanın bırakılacağı yer (raf, sepet, masa üstü)", "Slot: a place where an item can be dropped (shelf, basket, table top)"),
    "Etkilesimli": ("Etkileşimli nokta: çocuğun hedefi ya da adı geçen sabit eşya", "Interactive spot: the child's target or a named fixed object"),
    "DokunEsya": ("Dokunulur eşya: dokununca çalışır (radyo, lamba, priz, vana…)", "Tap item: tap to operate (radio, lamp, socket, valve…)"),
    "DedektorNokta": ("Dedektör noktası: metal dedektörüyle taranır, dokununca açılır", "Detector spot: scanned with the metal detector, tap to dig/open"),
    "Hayvan": ("Hayvan (kedi/köpek): oyuncağa ya da mamaya yönlendirilir", "Animal (cat/dog): can be lured with a toy or food"),
    "KokuBulutu": ("Koku bulutu: koku kaynağı vantilatör önüne konunca oluşur", "Smell cloud: appears when a smell source is put in front of a fan"),
    "AkisKonisi": ("Basılı tut ve nişan al (saç kurutma makinesi, hortum)", "Hold and aim (hair dryer, hose)"),
    "IsikYansima": ("Işık yansıması / gölge tiyatrosu", "Light reflection / shadow theatre"),
    "RobotSupurge": ("Robot süpürge: dokununca joystick ile sürülür", "Robot vacuum: tap, then drive with a joystick"),
    "SuKaldirma": ("Su kaldırma: tıpa tak, su doldur; dipteki eşya yüzer", "Buoyancy: plug the drain, fill with water; the item at the bottom floats up"),
    "DuvarSaati": ("Duvar saati: kolları çevrilir", "Wall clock: hands can be turned"),
    "SepetYakala": ("Sepetle yakala (bonus): düşen eşyalar sepetle tutulur", "Catch with a basket (bonus): catch falling items"),
    "Ortu": ("Örtü: çekilir/serilir", "Cloth/cover: can be pulled/spread"),
    "Televizyon": ("Televizyon: açılır, kanal değişir", "TV: switch on, change channel"),
    "CamurBirikintisi": ("Çamur birikintisi (çocuğun hedefi)", "Mud puddle (child's target)"),
    "Akvaryum": ("Akvaryum: balıklar yüzer; haftalık yemlik kapaktaki yerindeyken doğru renkli bölmesi açılınca balıklar beslenir (yanlış bölme = fazla yem, su bulanır); akvaryum ışığı kapanınca balıklar uyur; çocuğun hedefi olabilir",
                 "Aquarium: fish swim; with the weekly feeder seated on the lid, opening today's colour compartment feeds them (wrong one = overfeeding, cloudy water); switching the tank light off puts the fish to sleep; can be the child's target"),
    "GurultuBari": ("Gürültü barı: uyuyan kişi uyanmasın diye ses sınırı", "Noise bar: keep noise below the limit so the sleeper doesn't wake"),
}
ROL = {"hedef": ("çocuğun hedefi", "child target"), "adim": ("oyuncu adımı", "player step"), "yer": ("adımın yeri", "step destination"),
       "gizli": ("gizli çözüm", "secret solution"), "bedel": ("bedelli çözüm", "costly solution"),
       "alternatif": ("alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer)", "alternative / progress item (not in the main-path hint, used by a non-accident transition)"),
       "diger": ("dikkat dağıtıcı / serbest", "distractor / free")}
# OdaSekilleri.txt'nin tanımadığı Dünya 2/3 B şekilleri (SahneKurucu.Dunya23Oda.cs açıklamalarından)
SEKIL_YEDEK = {
    "Balkon_B": "sağ kenarda demir korkuluk yerine sıvalı dolu parapet (saksılık ve raf aynı)",
    "CatiGaraj_B": "sağ duvarın arka parçasında çatı cumbası (dışa açılan niş, küçük pencere + kaktüs)",
    "Veranda_B": "sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü",
    "PlajAvlu_B": "iskele tahtaları sağda düz (arkadan öne), arka sınır çit yerine alçak beyaz taş set",
}


def esc(s):
    """Markdown tablo hücresi: '|' kaçışlanır (kapak1|kapak2 tabloyu bölmesin)."""
    return str(s).replace("|", "\\|")
VARIS = {"Kaza": "varınca kaza (ağır çekim sayacı)", "Bekle": "varınca bekler", "Basari": "varınca başarı"}
OLAY = {"Konuldu": "koy", "Alindi": "al", "Dokunuldu": "dokun", "Kirildi": "kır"}


def ceviri():
    t = {}
    yol = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Dil", "Arayuz.csv")
    with open(yol, encoding="utf-8-sig", newline="") as f:
        for r in csv.DictReader(f):
            t[r["anahtar"]] = r.get("en", "")
    return t


def sekiller():
    d = {}
    yol = os.path.join(KOK, "Loglar", "OdaSekilleri.txt")
    if os.path.exists(yol):
        for sat in open(yol, encoding="utf-8"):
            m = re.match(r"^(\w+_[BCD]): (.+?) · aralık", sat)
            if m:
                d[m.group(1)] = m.group(2)
    return d


def regresyon(yollar):
    s = {}
    for y in yollar:
        if not os.path.exists(y):
            continue
        for sat in open(y, encoding="utf-8", errors="replace"):
            m = re.match(r"^(\d+) (\S+) (GEÇTİ|KAZA|SÜRE AŞIMI).*?sure=(\d+)s", sat)
            if m:
                s[int(m.group(1))] = (m.group(3), int(m.group(4)))
    return s


def oda_bilgi(oda, sek):
    tip = oda.split("_")[0]
    harf = oda.split("_")[1] if "_" in oda and oda.split("_")[1] in "BCD" else "A"
    ac = sek.get(oda) or SEKIL_YEDEK.get(oda) or ("dikdörtgen temel oda" if harf == "A" else "")
    return tip, harf, ac


def olculdu(e):
    return e.get("baslangictaAktif", True) and e["gorunur"] >= 0


def gorunurluk(e):
    # sıra önemli: ölçülmemiş eşya (gorunur < 0) "kamera çeviremez" görünmesin (rapor kontrolü 2.1)
    if e.get("baslangictaAktif") is False:
        return "başlangıçta saklı/inaktif (etkileşimle ortaya çıkar)"
    if e.get("sakli"):
        return f"saklı ({e.get('ortu') or 'kap'} içinde/altında; açılınca/kaldırılınca görünür)"
    if e["icinde"]:
        return "dolap/çekmece içinde"
    g = e["gorunur"]
    if g < 0:
        return "ölçülmedi"
    k2 = " (KAM 2)" if e.get("kam") == 2 else ""
    if not e["cevrilir"]:
        return "kamera çeviremez"
    if g == 0:
        return "örtülü" + k2
    if g < 0.34:
        return f"çoğu örtülü (%{round(g * 100)}){k2}"
    return f"görünür (%{round(g * 100)}){k2}"


def pusula(dx, dz):
    import math
    a = (math.degrees(math.atan2(dx, dz)) + 360) % 360
    adlar = ["arka (+z)", "arka-sağ", "sağ (+x)", "ön-sağ", "ön (−z)", "ön-sol", "sol (−x)", "arka-sol"]
    return f"{adlar[int((a + 22.5) // 45) % 8]} ({a:.0f}°)"


GENEL = {"yer", "yuksek", "alcak", "cocuk"}


def rol_tamamla(j):
    """Eski kb JSON'u için (KusBakisi.cs düzeltmesinden önce): karartır/bedel geçiş eşyası rol almamışsa 'bedel' (B),
    kaza dışı geçişte geçen rolsüz eşya/yer 'alternatif' (A). Yeni JSON'da bu roller zaten gelir."""
    bedel, alt = set(), set()
    for d in j["durumlar"]:
        for g in d["gecisler"]:
            if g["sonuc"] == "Kaza":
                continue
            adlar = [a for a in (g.get("esya") or "").split("|")] + [g.get("yer") or ""]
            if g.get("bedel") or g.get("karartir"):
                bedel.add(adlar[0])
            alt.update(adlar)
    for e in j["esyalar"]:
        if e["rol"] != "diger" or e["k"] in GENEL:
            continue
        if e["k"] in bedel:
            e["rol"] = "bedel"
            e["etiket"] = e["etiket"] + ["B"]
        elif e["k"] in alt:
            e["rol"] = "alternatif"
            e["etiket"] = e["etiket"] + ["A"]


def temiz(j, en, sek, reg):
    """JSON için sade, piksel dışı kayıt."""
    rol_tamamla(j)
    tip, harf, ac = oda_bilgi(j["oda"], sek)
    no = j["no"]
    k = {
        "no": no, "kimlik": j["ad"], "dunya": j["dunya"],
        "gorev": {"tr": j["gorev"], "en": en.get(j["gorevAnahtar"] or "", "")},
        "bitis": {"tr": j["bitis"], "en": en.get(j["bitisAnahtar"] or "", "")},
        "oda": {"prefab": j["oda"], "tip": tip, "sekil": harf, "sekilAciklama": ac, "sinir": j["odaSiniri"]},
        "gece": j["gece"], "tur": j["tur"], "ozel": j["ozel"], "anneSayaci": j["anneSure"], "hizHedefi": j["hizHedef"],
        "yeniMekanik": j["yeniMekanik"], "ogretim": {"esya": j["ogretEsya"], "yer": j["ogretYer"]},
        "cocuk": {"x": round(j["cocuk"]["x"], 2), "z": round(j["cocuk"]["z"], 2), "bakis": j["cocuk"]["yon"], "elinde": j["cocuk"]["elinde"],
                  "ilkHedefeAci": round(j["cocuk"]["hedefAci"])},
        "kamera": {k_: j["kamera"][k_] for k_ in ("x", "y", "z", "yaw", "pitch", "hfov", "vfov", "yawAralik")},
        "ikinciKamera": "k2px" in j["kamera"] or bool(j.get("kamera2")),
        "kamera2": ({k_: j["kamera2"].get(k_) for k_ in ("x", "y", "z", "yaw", "pitch", "hfov", "vfov", "yawAralik", "odak", "ad")}
                    if j.get("kamera2") else None),
        "kayitAtlandi": bool(j.get("kayitAtlandi", False)),
        "kisilerHayvanlar": [{"ad": p["ad"], "x": round(p["x"], 2), "z": round(p["z"], 2)} for p in j["kisiler"]],
        "anaYol": j["anaYol"], "durumlar": j["durumlar"], "kazalar": j["kazalar"],
        "esyalar": [{"no": ",".join(e["etiket"]), "kimlik": e["k"], "tur": e["tur"], "rol": e["rol"], "x": round(e["x"], 2), "y": round(e["y"], 2),
                     "z": round(e["z"], 2), "gorunurluk": gorunurluk(e),
                     "ilkKarede": e["ilkKare"] if olculdu(e) else None, "ekranPx": round(e["ekranPx"]) if olculdu(e) else None,
                     "kamera": e.get("kam", 1), "baslangictaAktif": e.get("baslangictaAktif", True)} for e in j["esyalar"]],
        "rotaMetre": round(j["rotaUzun"], 1), "kusUcusuMetre": round(j["kusUzun"], 1),
        "regresyon": {"sonuc": reg[no][0], "sureSn": reg[no][1]} if no in reg else None,
        "gorsel": f"gorsel/Sv{no:03d}.jpg",
    }
    for d in k["kazalar"]:
        d["en"] = en.get(d.get("anahtar") or "", "")
    return k


def cocuk_metni(d):
    cocuk = f"`{d['hedef'] or '-'}` hedefine {'koşar' if d['kosar'] else 'gider'}; {VARIS.get(d['varinca'], d['varinca'])}"
    if d["agirCekim"] > 0:
        cocuk += f" ({d['agirCekim']:.0f} sn)"
    if d["sure"] > 0:
        cocuk += f"; bekleme {d['sure']:.0f} sn"
    if d["hayvan"]:
        cocuk += f"; hayvan `{d['hayvan']}` → `{d['hayvanHedef']}`"
    if d["arama"]:
        cocuk += "; saklambaç/arama durumu"
    if d["plan"]:
        cocuk += f" — plan: «{d['plan']}»"
    return cocuk


def adim_metinleri(d, on):
    adim = []
    for q, a in enumerate(d["adimlar"]):
        y = f"{on}{chr(97 + q)}: `{a['esya']}`" + (f" → `{a['yer']}`" if a["yer"] else " (dokun/al)")
        if a.get("yazi"):
            y += f" «{a['yazi']}»"
        adim.append(y)
    if not adim and d.get("ipucu"):
        adim.append(f"«{d['ipucu']}»")
    return adim


def gecis_metinleri(d, sonraki_ana):
    """(doğru, alternatif) listeleri. [GİZLİ]/[BEDEL] geçişler alt listede en başta ve asla kesilmez; aynı eşya + olay + sonuçlu
    normal alternatifler tek satırda yerleriyle gruplanır (koy `kavanoz`→`rafA1`/`rafA2`); yalnız normal kısım 6'da kesilir."""
    dogru, ozel, grup = [], [], {}
    for g in d["gecisler"]:
        if g["sonuc"] == "Kaza":
            continue
        hedef = "BAŞARI" if g["sonuc"] == "Basari" else f"durum `{g['sonraki']}`"
        bay = [b for b, v in (("GİZLİ", g.get("gizli")), ("BEDEL", g.get("bedel") or g.get("karartir")), ("erken", g.get("erken"))) if v]
        t = f"{OLAY.get(g['olay'], g['olay'])} `{g['esya'] or '*'}`" + (f"→`{g['yer']}`" if g["yer"] else "")
        t2 = f"{t} ⇒ {hedef}" + (f" [{', '.join(bay)}]" if bay else "")
        if not bay and len(dogru) < 3 and (g["sonuc"] == "Basari" or (sonraki_ana is not None and g["sonraki"] == sonraki_ana)):
            dogru.append(t2)
        elif "GİZLİ" in bay or "BEDEL" in bay:
            ozel.append(t2)
        else:
            grup.setdefault((g["olay"], g["esya"] or "*", hedef, tuple(bay)), []).append(g["yer"] or "")
    normal = []
    for (olay, esya, hedef, bay), yerler in grup.items():
        ys = "/".join(f"`{y}`" for y in dict.fromkeys(yerler) if y)
        t = f"{OLAY.get(olay, olay)} `{esya}`" + (f"→{ys}" if ys else "")
        normal.append(f"{t} ⇒ {hedef}" + (f" [{', '.join(bay)}]" if bay else ""))
    if len(normal) > 6:
        normal = normal[:6] + [f"… +{len(normal) - 6}"]
    return dogru, ozel + normal


def md_bolum(k, en_tr_rol=True, gorsel_yolu="../"):
    no = k["no"]
    o = []
    o.append(f"## Seviye {no} — {k['gorev']['tr']}")
    o.append("")
    o.append(f"*EN:* {k['gorev']['en'] or '-'}")
    o.append("")
    oda = k["oda"]
    o.append(f"- **Dünya / World:** {k['dunya']} · **Kimlik:** `{k['kimlik']}` · **Tür:** {k['tur']}{' · ' + k['ozel'] if k['ozel'] != 'Normal' else ''}")
    o.append(f"- **Oda / Room:** {oda['tip']} · şekil {oda['sekil']} ({oda['sekilAciklama'] or '-'}) · `{oda['prefab']}` · sınır x[{oda['sinir'][0]:.2f}, {oda['sinir'][1]:.2f}] z[{oda['sinir'][2]:.2f}, {oda['sinir'][3]:.2f}] m")
    o.append(f"- **Zaman:** {'GECE (kızılötesi gece görüşü)' if k['gece'] else 'gündüz'} · **Anne sayacı:** {str(round(k['anneSayaci'])) + ' sn (süre bitene kadar kaza olmazsa başarı)' if k['anneSayaci'] > 0 else 'yok'} · **Hız hedefi (sıralama puanı):** {k['hizHedefi']:.0f} sn")
    o.append(f"- **Yeni mekanik:** {'evet (bölüm yeni bir mekaniği tanıtır)' if k['yeniMekanik'] else 'hayır'}{' · **Öğretim:** ' + k['ogretim']['esya'] + ' → ' + (k['ogretim']['yer'] or '') if k['ogretim']['esya'] else ''}")
    if k["regresyon"]:
        o.append(f"- **Otomatik çözüm testi:** {k['regresyon']['sonuc']} · ~{k['regresyon']['sureSn']} sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)")
    if k["bitis"]["tr"]:
        o.append(f"- **Bitiş yazısı:** {k['bitis']['tr']}" + (f" / *{k['bitis']['en']}*" if k["bitis"]["en"] else ""))
    o.append("")
    o.append(f"![Seviye {no} kuşbakışı ve oyun kamerası]({gorsel_yolu}gorsel/Sv{no:03d}.jpg)")
    o.append("")
    if k.get("kayitAtlandi"):
        o.append("*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*")
        o.append("")
    # adımlar
    o.append("### Adımlar (ana yol) / Steps")
    o.append("")
    o.append("| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |")
    o.append("|---|---|---|---|---|")
    dmap = {d["kimlik"]: d for d in k["durumlar"]}
    for i, dk in enumerate(k["anaYol"], 1):
        d = dmap[dk]
        sonraki = k["anaYol"][i] if i < len(k["anaYol"]) else None
        dogru, alt = gecis_metinleri(d, sonraki)
        o.append(f"| {i} | {esc(cocuk_metni(d))} | {esc('<br>'.join(adim_metinleri(d, str(i))) or '-')} | {esc('<br>'.join(dogru) or '-')} | {esc('<br>'.join(alt) or '-')} |")
    yan = [d for d in k["durumlar"] if d["kimlik"] not in k["anaYol"]]
    if yan:
        # yan durumlar (rapor kontrolü 3.6): adımları ve geçişleri de yazılır
        o.append("")
        o.append("**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)")
        o.append("")
        o.append("| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |")
        o.append("|---|---|---|---|")
        for d in yan:
            dogru, alt = gecis_metinleri(d, None)
            o.append(f"| `{esc(d['kimlik'])}` | {esc(cocuk_metni(d))} | {esc('<br>'.join(adim_metinleri(d, '')) or '-')} | {esc('<br>'.join(dogru + alt) or '-')} |")
    kazali = sum(1 for d in k["durumlar"] for g in d["gecisler"] if g["sonuc"] == "Kaza")
    o.append("")
    o.append(f"*Yanlış hamleyle kaza veren geçiş sayısı:* {kazali}")
    o.append("")
    # kazalar
    if k["kazalar"]:
        o.append("### Kazalar / Accidents")
        o.append("")
        o.append("| kimlik | ne olur (tr) | en | kırılan |")
        o.append("|---|---|---|---|")
        for z in k["kazalar"]:
            o.append(f"| `{esc(z['kimlik'])}` | {esc(z['yazi'] or '')} | {esc(z.get('en') or '')} | {esc(z['kirilan'] or '')} |")
        o.append("")
    # eşyalar
    o.append("### Etkileşimli eşyalar / Interactive items")
    o.append("")
    o.append("No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; "
             "G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). "
             "Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. "
             "«ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.")
    o.append("")
    o.append("| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |")
    o.append("|---|---|---|---|---|---|---|---|---|---|")
    for e in sorted(k["esyalar"], key=lambda e: (e["rol"] == "diger", e["no"] or "zz", e["kimlik"])):
        ik = e["ilkKarede"]
        ilk = "-" if ik is None else ("evet" if ik else "hayır") + (" (KAM 2)" if e.get("kamera") == 2 else "")
        px = "-" if e["ekranPx"] is None else e["ekranPx"]
        rol = ROL.get(e["rol"], (e["rol"], e["rol"]))[0]
        o.append(f"| {esc(e['no'] or '')} | `{esc(e['kimlik'])}` | {e['tur']} | {rol} | {e['x']:.2f} | {e['z']:.2f} | {e['y']:.2f} | {esc(e['gorunurluk'])} | {ilk} | {px} |")
    o.append("")
    c = k["cocuk"]
    o.append(f"- **Çocuk başlangıcı:** x {c['x']:.2f}, z {c['z']:.2f}; bakış {pusula(*c['bakis'])}; ilk hedefe açı {c['ilkHedefeAci']}°" + (f"; elinde `{c['elinde']}`" if c["elinde"] else ""))
    km = k["kamera"]
    o.append(f"- **Kamera:** x {km['x']:.2f}, y {km['y']:.2f}, z {km['z']:.2f}; bakış {km['yaw']:.0f}° yatay / {km['pitch']:.0f}° aşağı; görüş {km['hfov']:.0f}°×{km['vfov']:.0f}° (dikey telefon); oyuncu ±{km['yawAralik']:.0f}° çevirebilir, 2× yakınlaştırabilir"
             + ("; **ikinci kamera (KAM 2) var**" if k["ikinciKamera"] else ""))
    k2 = k.get("kamera2")
    if k2:
        o.append(f"- **KAM 2{(' (' + k2['ad'] + ')') if k2.get('ad') else ''}:** x {k2['x']:.2f}, y {k2['y']:.2f}, z {k2['z']:.2f}; "
                 f"ilk bakış {k2['yaw']:.0f}° yatay / {k2['pitch']:.0f}° aşağı (odağa); görüş {k2['hfov']:.0f}°×{k2['vfov']:.0f}°; görselde 3. sütun")
    if k["kisilerHayvanlar"]:
        o.append("- **Kişiler / hayvanlar:** " + ", ".join(f"{p['ad']} (x {p['x']:.1f}, z {p['z']:.1f})" for p in k["kisilerHayvanlar"]))
    o.append(f"- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** {k['rotaMetre']} m (kuş uçuşu {k['kusUcusuMetre']} m)")
    o.append("")
    return "\n".join(o)


MINI_TR = """### Yakın-plan pencereler (mini oyunlar) ve özel mekanikler
- **Yakın-plan (keçe) pencere:** bazı eşyalara dokununca oyun durur, ekranın ortasında yakın-plan pencere açılır ve parmak hareketiyle küçük bir iş yapılır. Başarınca bölüm verisindeki **«dokun `eşya`→`olay`»** geçişi tetiklenir (ör. adım `1a: pompa (dokun/al)` → pompa penceresi başarıyla bitince `dokun sisme→sisirildi` geçişi). Ön koşulu sağlanmamışsa (ör. bardak musluğun altında değil) eşya sallanır, bir şey olmaz. Taşırma/devirme gibi başarısızlık ayrı olay verir (ör. `tasti`, `devrildi`). Adım tablosunda yeri yazmayan adım **(dokun/al)** = o eşyaya dokun (pencere açılır) ya da eşyayı al.
- Pencere türleri: **makas** (kesikli çizgi boyunca parmakla kes), **koli bandı** (bandı soldan sağa çek), **kadran** (ibreyi kilit dilimine çevir), **dolum** (basılı tut, sıvı yeşil banda gelince bırak; taşarsa başarısız), **vana / silme**, **pompa** (basıncı yeşil bantta tutarak şişir), **fermuar** (gece bölümlerinde yavaş çekilmezse gürültü yapar), **tornavida / vida** (sola çevirerek sök, sağa çevirerek sık), **kablo / fiş** (karışık kablolardan parlayan cihazın fişini çek), **buğu silme** (camdaki buğuyu sil, altındaki ipucu görünür), **tahtaya çizme** (ok çizerek yön göster), **frekans ayarlama** (radyo/telsiz kadranını hedef kanala getir; gizli kanal ve tuzak kanal olabilir), **denge kulesi** (telefonu eğerek ya da parmakla kuleyi süre dolana kadar devirmeden tut), **denge labirenti / kumbara labirenti** (2B labirent kutuyu eğerek eşyayı çıkışa götür; tuzak bilye gürültü yapar).
- **Kamera kaydı / geri sarma (6 bölüm):** bölüm başında 4 sn önceki kayıt kendiliğinden oynar (ör. kedi anahtarı bir yere saklar); bant sürüklenerek ileri-geri sarılır, **CANLI** ile oyuna dönülür, sol alttaki «KAYDI İZLE» ile yeniden izlenir. Kayıt sırasında çocuk görünmez (geçmişte orada değildi). Doğru saklanma yerine dokununca eşya çıkar; boş yerler yalnız zaman kaybettirir.
- **Gürültü barı:** uyuyan kişinin yanında ses sınırı; hızlı/gürültülü hamle barı doldurur, dolarsa kişi uyanır."""

MINI_EN = """### Close-up windows (mini-games) and special mechanics
- **Close-up (felt) window:** tapping some items pauses the game and opens a close-up window with a small finger task. Success fires the level's **"tap `item`→`event`"** transition (e.g. step `1a: pompa (dokun/al)` = tap the pump; finishing the pump window fires `dokun sisme→sisirildi`). If a precondition is missing the item just wobbles. Failures emit their own events (e.g. `tasti` overflowed, `devrildi` toppled). A step with no destination, **(dokun/al)**, means tap the item (opens the window) or pick it up.
- Window types: **scissors** (cut along the dashed line), **packing tape** (pull left to right), **dial** (turn to the lock slice), **fill** (hold, release in the green band; overflow fails), **valve / wipe**, **pump** (keep pressure in the green band), **zipper** (noisy at night unless pulled slowly), **screwdriver / screw** (left to loosen, right to tighten), **cable / plug** (unplug the glowing device from a tangle), **steam wipe** (wipe fog, a clue appears), **board drawing** (draw an arrow), **frequency tuning** (tune the radio/walkie-talkie to the target channel; secret and trap channels may exist), **balance tower** (tilt the phone or drag to keep the tower up until time runs out), **balance / piggy-bank maze** (tilt a 2D maze box to bring the item out; a trap marble makes noise).
- **Camera recording / rewind (6 levels):** at start a 4-second recording plays (e.g. the cat hides the key); scrub the tape, tap **LIVE** to return, replay via "WATCH RECORDING". The child is hidden during playback. Tapping the right hiding place reveals the item; empty places only cost time.
- **Noise bar:** next to a sleeping person; fast/noisy moves fill it; if full, the person wakes up."""

OKU_TR = """# Mischief at Home — Level Design Rapor Paketi

Bu klasör, oyunu hiç görmemiş bir değerlendiricinin (insan ya da yapay zekâ) 120 bölümün **level design**'ını yorumlayabilmesi için hazırlandı. Puan veya tasarımcı yorumu içermez; yalnız oyunun kuralları ve her bölümün ölçülmüş verisi vardır.

**Yeniden üretme** (bölümler değişince, proje kökünden):
1. Unity'de menü **Yaramaz → Denetim → Kuşbakışı sayfaları** (Play'e girer, 120 bölümü kurar, `MischiefAtHome_Derleme/Kontrol/kusbakisi/` altına `kb_###.json/png`, `kam_###.png` (KAM 2'li bölümlerde `kam2_###.png`) yazar; denetim: `Loglar/KusBakisi.txt`).
2. `python -I Araclar/KusBakisi/sayfa.py <kusbakisi_klasoru> <cikis_klasoru>` (çizimli görseller ve dünya sayfaları).
3. `python -I Araclar/KusBakisi/rapor.py <kusbakisi_klasoru> <cikis_klasoru> [regresyon.txt…]` (bu klasör).

## Oyun nedir
- **Mobil (dikey ekran), fizik tabanlı bulmaca.** 2–3 yaşında afacan bir çocuk her bölümde bir **yaramazlık planı** kurar (vazoyu devirmek, unu dökmek, prize çatal sokmak…). Başının üstündeki düşünce balonu ve üstteki plan kartı planı gösterir.
- **Oyuncu çocuğa dokunmaz.** Evdeki eşyaları kullanarak çocuğu yönlendirir, dikkatini dağıtır ya da tehlikeyi kaldırır; amaç **kazayı önleyip yaramazlık planını zararsız bitirmek**.
- **Kamera:** odanın üst köşesindeki **sabit ev güvenlik kamerası**. Oyuncu kamerayı yatayda ±55° (bölüme göre) ve dikeyde 8–62° arasında çevirebilir, 2×'e kadar yakınlaştırabilir; konumu değişmez. Bazı bölümlerde **KAM 2** düğmesiyle ikinci kameraya geçilir: yan odaya bakan kamera ya da aynı odada ikinci bir açı (ör. Seviye 5, 19, 23, 78). Gece bölümlerinde görüntü gri **kızılötesi gece görüşüdür**; karanlık bölümlerde yalnız ışıklı yer görünür/dokunulur.
- **Kontroller:** dokun (çalıştır, aç/kapat, bas), basılı tutup **sürükle-bırak** (eşyayı taşı; yuvaya, çocuğa ya da yere bırak), iki parmakla **yakınlaştır**, sürükleyerek kamerayı çevir. Uzun dokunuş "Yakından bak": eşyanın adı ve yetenekleri gösterilir, oyun durur.

## Bölüm akışı ve kurallar
- **Akış:** yükleme ekranı → **plan anı** (çocuk kameraya bakıp hedefi gösterir; dokununca geçilir) → çocuk hedefine yürür/koşar/sinsice gider → hedefe yaklaşınca **ağır çekim sayacı** (genelde ~20 sn) başlar → oyuncu doğru hamleyi yaparsa çocuk planını değiştirir (sonraki **durum**) ya da sevinip bölüm biter; yapamazsa **komik kaza** (kaza panosu, "Yeniden dene").
- **Durum / adım sistemi:** bölüm, sıralı **durumlardan** oluşur. Her durumda çocuğun bir **hedefi** vardır; durumun **geçişleri** hangi oyuncu hamlesinin (eşya + yer + olay: koy/al/dokun/kır) neye yol açtığını söyler: sonraki durum, başarı ya da kaza. Yanlış yere koymak, kırmak ya da çocuğa uygunsuz eşya vermek kaza olabilir.
- **Erken adım kuralı:** sırası gelmemiş bir adım önceden yapılmışsa, sırası gelince yapılmış sayılır (oyuncu sırayı bozmakla cezalandırılmaz).
- **İpucu:** ipucu düğmesi sıradaki eksik adımı adım adım gösterir (eşya parlar, yeri gösterilir). İpucu kullanmak bir yıldız götürür; ilk kazadan sonra bir kez bedava ipucu.
- **Kaza:** çocuk hedefine varıp sayaç biterse ya da yanlış hamle yapılırsa olur. Çözümle ilgisiz bir eşya kırılırsa bölüm sürer ama "Temiz ev" yıldızı gider.
- **Anne sayacı (bazı bölümlerde):** anne/büyükanne gelene kadar süre vardır; süre kaza olmadan biterse başarı. Kapıdan girer.
- **Gizli bitiş:** çocuğun **asıl isteğini** bulmak (ör. ona uygun bir oyuncak vermek) bölümü ayrı, daha iyi bir yoldan bitirir ve bonus yıldız verir.
- **Bedelli çözüm (ör. şalteri indirmek):** bölümü bitirir ama "Temiz ev" yıldızını götürür (ev karanlıkta kalır, eşya harcanır).
- **Yıldızlar (en çok 3):** bitirmek 1 + ipucusuz +1 + **Temiz ev** (kaza yok, kırık yok, bedel yok) +1 + gizli çözüm +1; toplam 3'te sınırlanır. Sıralama puanı ayrıca **hız hedefine** (bölüm başına sn) göre hız payı verir.
- **Bölüm türleri:** Sıralı (adımlar sırayla), Zamanlı (bekleme süreleri), Zincirleme. Özel: **Ters Gün** (çocuğa yardım edilir), **Bonus** (kısa, farklı mekanik: ör. sepetle yakala).
- **Öğretim:** ilk bölümlerde bir eşya→yer adımı elle gösterilir.

## Mekanik sözlüğü (etkileşimli eşya türleri)
{SOZLUK}

{MINI}

## Oda şekilleri
Her oda tipinin (Salon, Mutfak, Çocuk odası, Koridor, Banyo, Bahçe, Ebeveyn odası; Dünya 2/3'te kiler, balkon, veranda, plaj vb. de) dört şekli vardır: **A** dikdörtgen temel; **B/C/D** varyantlar — L tipi (köşe içeri girer), köşesi kesik (pah), cumba/niş/kiler (dışa cep), ada tezgâh, kahvaltı barı, merdiven, cam duşakabin, spa platformu, pergola gibi. L ve kesik şekiller içe açılır (oda köşesi içeri girer). Her bölüm dosyasında şeklin açıklaması yazar. Koordinatlar metre: **x sağ, z arka duvara doğru (+z arka), y yukarı.**

## Görsel lejantı (her bölümde tek görsel: solda kuşbakışı, sağda oyun kamerası)
- Sol: odanın tepeden ortografik görüntüsü (tavan 2,3 m'de kesilir). Gece bölümlerinde yalnız bu sol görüntü için ışık gündüze çekilir; sağdaki oyun kamerası karesi gece ışığında ve gece görüşü efektiyle çekilir. Üst bantta bölüm, oda, rota uzunluğu (ve varsa KAM 2, GECE, anne süresi).
- **Kırmızı rozet 1, 2, 3…** = ana yoldaki **durum hedefi** (çocuğun sırayla gittiği yer).
- **Mavi rozet 1a, 1b…** = oyuncunun o durumda yapacağı **adımlar** (eşya); **yeşil-turkuaz →1a** = o adımın **yeri** (eşyanın bırakılacağı/kullanılacağı yer); **yeşil-turkuaz h1, h2…** = o durumda **hayvanın yönlendirileceği yer** (ör. `1a,h2 yumak`: yumak 1. durumun adımı, 2. durumda da hayvanın hedefi).
- **Mor G** = gizli çözüm eşyası; **turuncu B** = bedelli çözüm eşyası (bedel ya da ışığı kesen çözüm, ör. şalter); **sarı A** = alternatif / ilerleme eşyası (ana yol ipucunda yok ama kaza dışı bir geçişte geçer); **gri** = dikkat dağıtıcı / serbest eşya; **küçük gri nokta** = görevle ilgisiz dolap kapağı/çekmece (etiketsiz).
- **Pembe Ç + ok** = çocuğun başlangıcı ve bakış yönü. **Kahve kare** = hayvan, **mor kare** = kişi (ok = bakış).
- **Mavi çizgi** = çocuğun yürüme rotası (başlangıç → sırayla durum hedefleri, yürünür zeminde).
- **Sarı yelpaze** = KAM 1'in ilk görüş alanının zemine izdüşümü, **turuncu yelpaze** = KAM 2'ninki; **K** kamera, **K2** ikinci kamera. **Soluk yeşil** = çocuğun yürüyebildiği zemin. **Kırmızı X** = kameradan görünmüyor (ölçüm). **Beyaz kesikli halka + "saklı"** = kap/örtü/dolap içinde bilerek saklı ya da başlangıçta görünmez (etkileşimle ortaya çıkar). **Turuncu kesik çizgi** = yan oda. **ANNE** = annenin gireceği kapı. Sol altta 1 m ölçek çubuğu.
- Sağ: oyun kamerasının bölüm başındaki görüntüsü (dikey telefon, 9:19,5); KAM 2'li bölümlerde üçüncü sütunda KAM 2'nin ilk görüntüsü.

## Dünyalar ve zorluk eğrisi
- **Dünya 1 "Ev Macerası" (Seviye 1–40):** tek ev, 5 bölüm × 8 seviye; 1–10 öğretim bölgesi (tek adımdan 2–3 adıma), gece bölümleri sonda (33–40), her 8'lik grubun sonu final.
- **Dünya 2 "Büyük Kaçış" (41–80):** yeni odalar (balkon, kiler, ebeveyn odası, çatı…), iki odalı bölümler (KAM 2), yeni mekanikler (koku bulutu, kablo, priz, vana…), 3–4 adımlı zincirler.
- **Dünya 3 "Kumsal Firarı" (81–120):** yazlık ev, veranda, plaj; su kaldırma, dedektör, ışık yansıması; en uzun zincirler ve gece finalleri.
- Her dünya 5 bölüm × 8 seviyedir; **her 8'lik grubun sonu genelde "Final"** (birden çok durum): Dünya 2'de 48, 56, 64, 72, 80; Dünya 3'te 88, 96, 104, 112, 120 (Dünya 1'de kimlik/başlıkta yalnız 40 "Final" adını taşır). Aralarda Bonus ve Ters Gün bölümleri.

## Değerlendirene sorular
Her bölüm için görsele ve tabloya bakarak:
1. **Okunabilirlik:** Çocuğun hedefi ve oyuncunun yapacağı adım ilk bakışta anlaşılır mı? Hedef ve adım eşyaları kameradan görünür, yeterince büyük mü?
2. **Akış:** Adımlar arası yürüme/sürükleme mantıklı mı? Gereksiz uzun yol, geri dönüş, ters yön var mı? Çocuğun başlangıcı mantıklı mı (hedefe dönük, kadrajda, ne çok yakın ne çok uzak)?
3. **Oda kullanımı:** Eşyalar tek köşeye mi yığılmış? Boş alan, oda şeklinin anlamlı kullanımı?
4. **Merak / keşif:** Gizli çözüm ve dikkat dağıtıcı eşyalar ilgi çekici mi, adil mi?
5. **Zorluk:** Dünya içindeki yerine uygun mu (önceki/sonraki bölümlere göre)?
6. **Öneri:** En fazla 2 somut düzeltme (eşyayı nereye taşı, başlangıcı nereye al, hangi adımı kısalt).

**Beklenen cevap biçimi** (bölüm başına bir satır; puanlar 1–5):

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | kepçeyi tezgâhın soluna al; gizli çözüme bir ipucu nesnesi ekle |

## Dosyalar
- `D1/Sv001.md … D3/Sv120.md` — bölüm başına tam veri; `gorsel/Sv###.jpg` — bölüm görseli (adlar 3 haneli: alfabetik sıra = bölüm sırası).
- `tum_bolumler.json` — aynı veri makine okunur.
- `tum_bolumler_tek_dosya.md` — bu dosya + 120 bölüm tek dosyada; `d1_tek.md`, `d2_tek.md`, `d3_tek.md` — dünya başına.
"""

OKU_EN = """---

# Mischief at Home — Level Design Report Pack (English copy)

This folder lets a reviewer who has never seen the game (human or AI) assess the **level design** of all 120 levels. It contains no scores or designer opinions — only the game rules and measured data per level. Per-level files are written in Turkish; field names are explained here.

**Regenerate** (from the project root): Unity menu **Yaramaz → Denetim → Kuşbakışı sayfaları**, then `python -I Araclar/KusBakisi/sayfa.py <kb_dir> <out_dir>` and `python -I Araclar/KusBakisi/rapor.py <kb_dir> <out_dir> [regression.txt…]`.

## The game
- **Mobile (portrait) physics puzzle.** A 2–3 year-old toddler hatches a **mischief plan** each level (knock over a vase, spill flour, poke a fork into a socket…), shown by a thought bubble and a plan card.
- **The player never touches the child.** They use household items to redirect, distract or remove the danger; the goal is to **prevent the accident and end the plan harmlessly**.
- **Camera:** a **fixed home security camera** in the room's upper corner. The player can pan about ±55° horizontally and 8–62° vertically, zoom up to 2×; the camera never moves. Some levels have a **CAM 2** button: a second camera looking into a side room, or a second angle of the same room (e.g. levels 5, 19, 23, 78). Night levels use grey **infrared night vision**; in dark levels only lit areas are visible/touchable.
- **Controls:** tap (operate, open/close, press), press-and-**drag & drop** (carry an item into a slot, onto the child or onto the floor), pinch to **zoom**, drag to pan. Long press = "Look closer" (name and abilities, game pauses).

## Level flow and rules
- **Flow:** loading screen → **plan moment** (child shows the target; tap to skip) → child walks/runs/sneaks to the target → near the target a **slow-motion timer** (~20 s) starts → the right move changes the child's plan (next **state**) or ends the level happily; otherwise a **comic accident** happens ("Try again").
- **State / step system:** a level is a chain of **states**. In each state the child has a **target**; the state's **transitions** say which player move (item + place + event: put/take/tap/break) leads to the next state, success, or an accident.
- **Early-step rule:** a step done before its turn counts when its turn comes.
- **Hint:** shows the next missing step (item glows, place is shown). Using a hint costs a star; one free hint after the first accident.
- **Accident:** the timer runs out at the target, or a wrong move. Breaking an unrelated item doesn't end the level but loses the "Clean house" star.
- **Mom timer (some levels):** survive until mom/grandma arrives through the door; no accident until then = success.
- **Secret ending:** finding the child's **real wish** (e.g. a suitable toy) ends the level via a better path and gives a bonus star.
- **Costly solution (e.g. flipping the breaker):** ends the level but loses the "Clean house" star.
- **Stars (max 3):** finish 1 + no hint +1 + **Clean house** (no accident, nothing broken, no cost) +1 + secret +1, capped at 3. Leaderboard score adds a speed bonus against a per-level **speed target** (s).
- **Level types:** Sequential, Timed, Chained. Special: **Reverse Day** (help the child), **Bonus** (short, different mechanic).

{MINI}

## Legend (one image per level: top view left, game camera right; CAM 2 levels add a third column)
- Top view: on night levels the light is raised to daylight for this left view only; the game-camera frame on the right is rendered with the night lighting and night-vision effect.
- **Red 1, 2, 3…** = state targets on the main path (where the child goes, in order). **Blue 1a, 1b…** = player steps (items) in that state; **teal →1a** = the step's destination; **teal h1, h2…** = where the animal is to be lured in that state (e.g. `1a,h2 yumak`). **Purple G** = secret-solution item; **orange B** = costly-solution item (cost or cuts the lights, e.g. the breaker); **yellow A** = alternative/progress item (not in the main-path hint but used by a non-accident transition); **grey** = distractor/free item; **small grey dot** = unrelated cabinet door/drawer (unlabelled).
- **Pink Ç + arrow** = child start and facing. **Brown square** = animal, **purple square** = person. **Blue line** = child's walking route through the targets. **Yellow fan** = CAM 1 initial view projected on the floor, **orange fan** = CAM 2's; **K** camera, **K2** second camera. **Faint green** = walkable floor. **Red X** = not visible from the camera (measured). **White dashed ring + "saklı"** = deliberately hidden inside a container/cover/cabinet or inactive at start (revealed by interaction). **Orange dashed** = side room. **ANNE** = the door mom enters. Bottom-left: 1 m scale bar.
- Coordinates in metres: **x right, z towards the back wall (+z back), y up.**

## Per-level file fields
Header (world, room + shape A–D, day/night, mom timer, speed target, new mechanic, automated solve time) · goal text TR/EN · **Steps table** (state #, what the child does, player steps with hint text, correct result, alternative/secret/cost/early transitions; [GİZLİ]/[BEDEL] first, alternatives grouped) · **Side states** (states off the main path with their steps and transitions) · **Accidents** · **Interactive items** (label = image label, id, type, role, x/z/y, visibility from the camera measured with 9 rays against visual meshes, in first frame, on-screen size in px at 1080×1920; "(KAM 2)" = measured from the second camera; "ölçülmedi" / "-" = not measured, e.g. cabinet doors; "saklı" = deliberately hidden; "başlangıçta saklı/inaktif" = appears through interaction) · child start and facing · camera (+ CAM 2 position/view) · people/animals · child's route length.

## World structure and difficulty curve
World 1 "House Adventure" (1–40, onboarding 1–10, night levels 33–40), World 2 "Great Escape" (41–80, new rooms, two-room levels, 3–4 step chains), World 3 "Beach Getaway" (81–120, summer house/beach, buoyancy, detector, light reflection; longest chains). Each world is 5 chapters × 8 levels; **each 8-level group usually ends with a "Final"** (World 2: 48, 56, 64, 72, 80; World 3: 88, 96, 104, 112, 120; in World 1 only level 40 carries "Final" in its id/title). Bonus and Reverse Day levels are mixed in. Files: `D1/Sv001.md … D3/Sv120.md`, images `gorsel/Sv###.jpg` (3-digit names).

## Questions for the reviewer
For each level: (1) **Readability** — are the child's target and the player's step clear at a glance, visible and big enough? (2) **Flow** — is walking/dragging between steps sensible, any needless long paths or backtracking; is the child's start sensible? (3) **Room use** — items piled in one corner, empty space, meaningful use of the room shape? (4) **Curiosity** — are secret solutions and distractors interesting and fair? (5) **Difficulty** — right for its place in the world? (6) **Suggestion** — at most 2 concrete fixes.

**Expected answer format** (one row per level, scores 1–5):

| level | readability | flow | room use | curiosity | difficulty | suggestion |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | move the ladle to the left of the counter; add a hint object for the secret |
"""


def main():
    global CIKIS
    arg = sys.argv[1:]
    if "--cikis" in arg:  # deneme çıktısı için başka klasör (varsayılan Tasarim/LevelDesign_Rapor)
        i = arg.index("--cikis")
        CIKIS = os.path.abspath(arg[i + 1])
        del arg[i:i + 2]
    kb, sayfa = arg[0], arg[1]
    reg = regresyon(arg[2:])
    en, sek = ceviri(), sekiller()
    os.makedirs(CIKIS, exist_ok=True)
    for alt in ("D1", "D2", "D3", "gorsel"):
        os.makedirs(os.path.join(CIKIS, alt), exist_ok=True)
        # 2 haneli eski adlar (Sv01…Sv99) kalmasın: adlar artık 3 haneli (Sv001…Sv120), alfabetik sıra = bölüm sırası
        for eski in glob.glob(os.path.join(CIKIS, alt, "Sv[0-9][0-9].md")) + glob.glob(os.path.join(CIKIS, alt, "Sv[0-9][0-9].jpg")):
            os.remove(eski)
    kayitlar = []
    for yol in sorted(glob.glob(os.path.join(kb, "kb_*.json"))):
        j = json.load(open(yol, encoding="utf-8"))
        k = temiz(j, en, sek, reg)
        kayitlar.append(k)
        src = os.path.join(sayfa, "bolum", f"kb_{k['no']:03d}.jpg")
        if os.path.exists(src):
            shutil.copyfile(src, os.path.join(CIKIS, "gorsel", f"Sv{k['no']:03d}.jpg"))
    kayitlar.sort(key=lambda k: k["no"])
    turler = sorted({e["tur"] for k in kayitlar for e in k["esyalar"]})
    sozluk = "\n".join(f"- **{t}** — {TUR.get(t, ('-', '-'))[0]} / *{TUR.get(t, ('-', '-'))[1]}*" for t in turler)
    oku = OKU_TR.replace("{SOZLUK}", sozluk).replace("{MINI}", MINI_TR) + "\n" + OKU_EN.replace("{MINI}", MINI_EN)
    open(os.path.join(CIKIS, "00_OKU_BENI.md"), "w", encoding="utf-8").write(oku)
    dunya = {1: [], 2: [], 3: []}
    for k in kayitlar:
        govde = md_bolum(k)
        open(os.path.join(CIKIS, f"D{k['dunya']}", f"Sv{k['no']:03d}.md"), "w", encoding="utf-8").write(
            f"[← Oku beni](../00_OKU_BENI.md)\n\n{govde}\n")
        dunya[k["dunya"]].append(md_bolum(k, gorsel_yolu=""))
    json.dump(kayitlar, open(os.path.join(CIKIS, "tum_bolumler.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    ad = {1: "Dünya 1 — Ev Macerası (1–40)", 2: "Dünya 2 — Büyük Kaçış (41–80)", 3: "Dünya 3 — Kumsal Firarı (81–120)"}
    hepsi = [oku]
    for d in (1, 2, 3):
        metin = f"# {ad[d]}\n\n" + "\n\n---\n\n".join(dunya[d])
        open(os.path.join(CIKIS, f"d{d}_tek.md"), "w", encoding="utf-8").write(oku + "\n\n---\n\n" + metin + "\n")
        hepsi.append(metin)
    open(os.path.join(CIKIS, "tum_bolumler_tek_dosya.md"), "w", encoding="utf-8").write("\n\n---\n\n".join(hepsi) + "\n")
    print(len(kayitlar), "bolum yazildi ->", CIKIS.encode("ascii", "replace").decode("ascii"))


if __name__ == "__main__":
    main()
