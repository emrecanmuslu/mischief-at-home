# -*- coding: utf-8 -*-
"""Level design rapor paketi (Revize 5, 2026-12-20).

Başka yapay zekaların bölümleri yorumlayabilmesi için kendi başına anlaşılır paket üretir:
  Tasarim/LevelDesign_Rapor/00_OKU_BENI.md, D1/Sv01.md … D3/Sv120.md, gorsel/Sv###.jpg,
  tum_bolumler.json, tum_bolumler_tek_dosya.md, d1_tek.md, d2_tek.md, d3_tek.md
Girdi: Unity kuşbakışı aracının çıktısı (kb_###.json) + sayfa.py'nin bolum/kb_###.jpg görselleri + (varsa) regresyon raporu.
Kullanım (proje kökünden):
  python -I Araclar/KusBakisi/rapor.py <kb_klasoru> <sayfa_cikis_klasoru> [regresyon.txt ...]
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
    "Akvaryum": ("Akvaryum", "Aquarium"),
    "GurultuBari": ("Gürültü barı: uyuyan kişi uyanmasın diye ses sınırı", "Noise bar: keep noise below the limit so the sleeper doesn't wake"),
}
ROL = {"hedef": ("çocuğun hedefi", "child target"), "adim": ("oyuncu adımı", "player step"), "yer": ("adımın yeri", "step destination"),
       "gizli": ("gizli çözüm", "secret solution"), "bedel": ("bedelli çözüm", "costly solution"), "diger": ("dikkat dağıtıcı / serbest", "distractor / free")}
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
    ac = sek.get(oda, "dikdörtgen temel oda" if harf == "A" else "")
    return tip, harf, ac


def gorunurluk(e):
    if e["icinde"]:
        return "dolap/çekmece içinde"
    if not e["cevrilir"]:
        return "kamera çeviremez"
    g = e["gorunur"]
    if g < 0:
        return "-"
    if g == 0:
        return "örtülü"
    if g < 0.34:
        return f"çoğu örtülü (%{round(g * 100)})"
    return f"görünür (%{round(g * 100)})"


def pusula(dx, dz):
    import math
    a = (math.degrees(math.atan2(dx, dz)) + 360) % 360
    adlar = ["arka (+z)", "arka-sağ", "sağ (+x)", "ön-sağ", "ön (−z)", "ön-sol", "sol (−x)", "arka-sol"]
    return f"{adlar[int((a + 22.5) // 45) % 8]} ({a:.0f}°)"


def temiz(j, en, sek, reg):
    """JSON için sade, piksel dışı kayıt."""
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
        "ikinciKamera": "k2px" in j["kamera"],
        "kisilerHayvanlar": [{"ad": p["ad"], "x": round(p["x"], 2), "z": round(p["z"], 2)} for p in j["kisiler"]],
        "anaYol": j["anaYol"], "durumlar": j["durumlar"], "kazalar": j["kazalar"],
        "esyalar": [{"no": ",".join(e["etiket"]), "kimlik": e["k"], "tur": e["tur"], "rol": e["rol"], "x": round(e["x"], 2), "y": round(e["y"], 2),
                     "z": round(e["z"], 2), "gorunurluk": gorunurluk(e), "ilkKarede": e["ilkKare"], "ekranPx": round(e["ekranPx"])} for e in j["esyalar"]],
        "rotaMetre": round(j["rotaUzun"], 1), "kusUcusuMetre": round(j["kusUzun"], 1),
        "regresyon": {"sonuc": reg[no][0], "sureSn": reg[no][1]} if no in reg else None,
        "gorsel": f"gorsel/Sv{no:02d}.jpg",
    }
    for d in k["kazalar"]:
        d["en"] = en.get(d.get("anahtar") or "", "")
    return k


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
    o.append(f"![Seviye {no} kuşbakışı ve oyun kamerası]({gorsel_yolu}gorsel/Sv{no:02d}.jpg)")
    o.append("")
    # adımlar
    o.append("### Adımlar (ana yol) / Steps")
    o.append("")
    o.append("| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |")
    o.append("|---|---|---|---|---|")
    dmap = {d["kimlik"]: d for d in k["durumlar"]}
    for i, dk in enumerate(k["anaYol"], 1):
        d = dmap[dk]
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
        adim = []
        for q, a in enumerate(d["adimlar"]):
            y = f"{i}{chr(97 + q)}: `{a['esya']}`" + (f" → `{a['yer']}`" if a["yer"] else " (dokun/al)")
            if a.get("yazi"):
                y += f" «{a['yazi']}»"
            adim.append(y)
        if not adim and d.get("ipucu"):
            adim.append(f"«{d['ipucu']}»")
        dogru, alt = [], []
        for g in d["gecisler"]:
            if g["sonuc"] == "Kaza":
                continue
            t = f"{OLAY.get(g['olay'], g['olay'])} `{g['esya'] or '*'}`" + (f"→`{g['yer']}`" if g["yer"] else "")
            hedef = "BAŞARI" if g["sonuc"] == "Basari" else f"durum `{g['sonraki']}`"
            bay = [b for b, v in (("GİZLİ", g["gizli"]), ("BEDEL", g["bedel"]), ("erken", g["erken"])) if v]
            t2 = f"{t} ⇒ {hedef}" + (f" [{', '.join(bay)}]" if bay else "")
            if not bay and len(dogru) < 3 and (g["sonuc"] == "Basari" or (i < len(k["anaYol"]) and g["sonraki"] == k["anaYol"][i])):
                dogru.append(t2)
            else:
                alt.append(t2)
        if len(alt) > 6:
            alt = alt[:6] + [f"… +{len(alt) - 6}"]
        o.append(f"| {i} | {cocuk} | {'<br>'.join(adim) or '-'} | {'<br>'.join(dogru) or '-'} | {'<br>'.join(alt) or '-'} |")
    yan = [d for d in k["durumlar"] if d["kimlik"] not in k["anaYol"]]
    if yan:
        o.append("")
        o.append("**Ana yol dışındaki durumlar:** " + "; ".join(f"`{d['kimlik']}` (hedef `{d['hedef'] or '-'}`, {VARIS.get(d['varinca'], d['varinca'])})" for d in yan))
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
            o.append(f"| `{z['kimlik']}` | {z['yazi'] or ''} | {z.get('en') or ''} | {z['kirilan'] or ''} |")
        o.append("")
    # eşyalar
    o.append("### Etkileşimli eşyalar / Interactive items")
    o.append("")
    o.append("No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; G gizli; B bedel; boş = dikkat dağıtıcı). "
             "Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre.")
    o.append("")
    o.append("| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |")
    o.append("|---|---|---|---|---|---|---|---|---|---|")
    for e in sorted(k["esyalar"], key=lambda e: (e["rol"] == "diger", e["no"] or "zz", e["kimlik"])):
        o.append(f"| {e['no'] or ''} | `{e['kimlik']}` | {e['tur']} | {ROL[e['rol']][0]} | {e['x']:.2f} | {e['z']:.2f} | {e['y']:.2f} | {e['gorunurluk']} | {'evet' if e['ilkKarede'] else 'hayır'} | {e['ekranPx']} |")
    o.append("")
    c = k["cocuk"]
    o.append(f"- **Çocuk başlangıcı:** x {c['x']:.2f}, z {c['z']:.2f}; bakış {pusula(*c['bakis'])}; ilk hedefe açı {c['ilkHedefeAci']}°" + (f"; elinde `{c['elinde']}`" if c["elinde"] else ""))
    km = k["kamera"]
    o.append(f"- **Kamera:** x {km['x']:.2f}, y {km['y']:.2f}, z {km['z']:.2f}; bakış {km['yaw']:.0f}° yatay / {km['pitch']:.0f}° aşağı; görüş {km['hfov']:.0f}°×{km['vfov']:.0f}° (dikey telefon); oyuncu ±{km['yawAralik']:.0f}° çevirebilir, 2× yakınlaştırabilir"
             + ("; **ikinci kamera (KAM 2) var**" if k["ikinciKamera"] else ""))
    if k["kisilerHayvanlar"]:
        o.append("- **Kişiler / hayvanlar:** " + ", ".join(f"{p['ad']} (x {p['x']:.1f}, z {p['z']:.1f})" for p in k["kisilerHayvanlar"]))
    o.append(f"- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** {k['rotaMetre']} m (kuş uçuşu {k['kusUcusuMetre']} m)")
    o.append("")
    return "\n".join(o)


OKU_TR = """# Mischief at Home — Level Design Rapor Paketi

Bu klasör, oyunu hiç görmemiş bir değerlendiricinin (insan ya da yapay zekâ) 120 bölümün **level design**'ını yorumlayabilmesi için hazırlandı. Puan veya tasarımcı yorumu içermez; yalnız oyunun kuralları ve her bölümün ölçülmüş verisi vardır.

**Yeniden üretme** (bölümler değişince, proje kökünden):
1. Unity'de menü **Yaramaz → Denetim → Kuşbakışı sayfaları** (Play'e girer, 120 bölümü kurar, `MischiefAtHome_Derleme/Kontrol/kusbakisi/` altına `kb_###.json/png`, `kam_###.png` yazar; denetim: `Loglar/KusBakisi.txt`).
2. `python -I Araclar/KusBakisi/sayfa.py <kusbakisi_klasoru> <cikis_klasoru>` (çizimli görseller ve dünya sayfaları).
3. `python -I Araclar/KusBakisi/rapor.py <kusbakisi_klasoru> <cikis_klasoru> [regresyon.txt…]` (bu klasör).

## Oyun nedir
- **Mobil (dikey ekran), fizik tabanlı bulmaca.** 2–3 yaşında afacan bir çocuk her bölümde bir **yaramazlık planı** kurar (vazoyu devirmek, unu dökmek, prize çatal sokmak…). Başının üstündeki düşünce balonu ve üstteki plan kartı planı gösterir.
- **Oyuncu çocuğa dokunmaz.** Evdeki eşyaları kullanarak çocuğu yönlendirir, dikkatini dağıtır ya da tehlikeyi kaldırır; amaç **kazayı önleyip yaramazlık planını zararsız bitirmek**.
- **Kamera:** odanın üst köşesindeki **sabit ev güvenlik kamerası**. Oyuncu kamerayı yatayda ±55° (bölüme göre) ve dikeyde 8–62° arasında çevirebilir, 2×'e kadar yakınlaştırabilir; konumu değişmez. Bazı bölümlerde **KAM 2** düğmesiyle ikinci kameraya (yan oda) geçilir. Gece bölümlerinde görüntü gri **kızılötesi gece görüşüdür**; karanlık bölümlerde yalnız ışıklı yer görünür/dokunulur.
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

## Oda şekilleri
Her oda tipinin (Salon, Mutfak, Çocuk odası, Koridor, Banyo, Bahçe, Ebeveyn odası; Dünya 2/3'te kiler, balkon, veranda, plaj vb. de) dört şekli vardır: **A** dikdörtgen temel; **B/C/D** varyantlar — L tipi (köşe içeri girer), köşesi kesik (pah), cumba/niş/kiler (dışa cep), ada tezgâh, kahvaltı barı, merdiven, cam duşakabin, spa platformu, pergola gibi. L ve kesik şekiller içe açılır (oda köşesi içeri girer). Her bölüm dosyasında şeklin açıklaması yazar. Koordinatlar metre: **x sağ, z arka duvara doğru (+z arka), y yukarı.**

## Görsel lejantı (her bölümde tek görsel: solda kuşbakışı, sağda oyun kamerası)
- Sol: odanın tepeden ortografik görüntüsü (tavan 2,3 m'de kesilir). Gece bölümlerinde bu görüntü için ışık gündüze çekilir.
- **Kırmızı rozet 1, 2, 3…** = ana yoldaki **durum hedefi** (çocuğun sırayla gittiği yer).
- **Mavi rozet 1a, 1b…** = oyuncunun o durumda yapacağı **adımlar** (eşya); **yeşil-turkuaz →1a** = o adımın **yeri** (eşyanın bırakılacağı/kullanılacağı yer).
- **Mor G** = gizli çözüm eşyası; **turuncu B** = bedelli çözüm eşyası; **gri** = dikkat dağıtıcı / serbest eşya.
- **Pembe Ç + ok** = çocuğun başlangıcı ve bakış yönü. **Kahve kare** = hayvan, **mor kare** = kişi (ok = bakış).
- **Mavi çizgi** = çocuğun yürüme rotası (başlangıç → sırayla durum hedefleri, yürünür zeminde).
- **Sarı yelpaze** = oyun kamerasının ilk görüş alanının zemine izdüşümü; **K** kamera, **K2** ikinci kamera. **Soluk yeşil** = çocuğun yürüyebildiği zemin. **Kırmızı X** = kameradan görünmüyor (ölçüm). **Turuncu kesik çizgi** = yan oda. **ANNE** = annenin gireceği kapı. Sol altta 1 m ölçek çubuğu.
- Sağ: oyun kamerasının bölüm başındaki görüntüsü (dikey telefon, 9:19,5).

## Dünyalar ve zorluk eğrisi
- **Dünya 1 "Ev Macerası" (Seviye 1–40):** tek ev, 5 bölüm × 8 seviye; 1–10 öğretim bölgesi (tek adımdan 2–3 adıma), gece bölümleri sonda (33–40), her 8'lik grubun sonu final.
- **Dünya 2 "Büyük Kaçış" (41–80):** yeni odalar (balkon, kiler, ebeveyn odası, çatı…), iki odalı bölümler (KAM 2), yeni mekanikler (koku bulutu, kablo, priz, vana…), 3–4 adımlı zincirler.
- **Dünya 3 "Kumsal Firarı" (81–120):** yazlık ev, veranda, plaj; su kaldırma, dedektör, ışık yansıması; en uzun zincirler ve gece finalleri.
- Her 10'luk paketin sonu genelde "Final" (birden çok durum), aralarda Bonus ve Ters Gün bölümleri.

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
- `D1/Sv01.md … D3/Sv120.md` — bölüm başına tam veri; `gorsel/Sv##.jpg` — bölüm görseli.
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
- **Camera:** a **fixed home security camera** in the room's upper corner. The player can pan about ±55° horizontally and 8–62° vertically, zoom up to 2×; the camera never moves. Some levels have a **CAM 2** button (second camera, side room). Night levels use grey **infrared night vision**; in dark levels only lit areas are visible/touchable.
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

## Legend (one image per level: top view left, game camera right)
- **Red 1, 2, 3…** = state targets on the main path (where the child goes, in order). **Blue 1a, 1b…** = player steps (items) in that state; **teal →1a** = the step's destination. **Purple G** = secret-solution item; **orange B** = costly-solution item; **grey** = distractor/free item.
- **Pink Ç + arrow** = child start and facing. **Brown square** = animal, **purple square** = person. **Blue line** = child's walking route through the targets. **Yellow fan** = camera's initial view projected on the floor; **K** camera, **K2** second camera. **Faint green** = walkable floor. **Red X** = not visible from the camera (measured). **Orange dashed** = side room. **ANNE** = the door mom enters. Bottom-left: 1 m scale bar.
- Coordinates in metres: **x right, z towards the back wall (+z back), y up.**

## Per-level file fields
Header (world, room + shape A–D, day/night, mom timer, speed target, new mechanic, automated solve time) · goal text TR/EN · **Steps table** (state #, what the child does, player steps with hint text, correct result, alternative/secret/cost/early transitions) · **Accidents** · **Interactive items** (label = image label, id, type, role, x/z/y, visibility from the camera measured with 9 rays against visual meshes, in first frame, on-screen size in px at 1080×1920) · child start and facing · camera · people/animals · child's route length.

## World structure and difficulty curve
World 1 "House Adventure" (1–40, onboarding 1–10, night levels 33–40), World 2 "Great Escape" (41–80, new rooms, two-room levels, 3–4 step chains), World 3 "Beach Getaway" (81–120, summer house/beach, buoyancy, detector, light reflection; longest chains). Each 10-level pack usually ends with a "Final"; Bonus and Reverse Day levels are mixed in.

## Questions for the reviewer
For each level: (1) **Readability** — are the child's target and the player's step clear at a glance, visible and big enough? (2) **Flow** — is walking/dragging between steps sensible, any needless long paths or backtracking; is the child's start sensible? (3) **Room use** — items piled in one corner, empty space, meaningful use of the room shape? (4) **Curiosity** — are secret solutions and distractors interesting and fair? (5) **Difficulty** — right for its place in the world? (6) **Suggestion** — at most 2 concrete fixes.

**Expected answer format** (one row per level, scores 1–5):

| level | readability | flow | room use | curiosity | difficulty | suggestion |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | move the ladle to the left of the counter; add a hint object for the secret |
"""


def main():
    kb, sayfa = sys.argv[1], sys.argv[2]
    reg = regresyon(sys.argv[3:])
    en, sek = ceviri(), sekiller()
    os.makedirs(CIKIS, exist_ok=True)
    for alt in ("D1", "D2", "D3", "gorsel"):
        os.makedirs(os.path.join(CIKIS, alt), exist_ok=True)
    kayitlar = []
    for yol in sorted(glob.glob(os.path.join(kb, "kb_*.json"))):
        j = json.load(open(yol, encoding="utf-8"))
        k = temiz(j, en, sek, reg)
        kayitlar.append(k)
        src = os.path.join(sayfa, "bolum", f"kb_{k['no']:03d}.jpg")
        if os.path.exists(src):
            shutil.copyfile(src, os.path.join(CIKIS, "gorsel", f"Sv{k['no']:02d}.jpg"))
    kayitlar.sort(key=lambda k: k["no"])
    turler = sorted({e["tur"] for k in kayitlar for e in k["esyalar"]})
    sozluk = "\n".join(f"- **{t}** — {TUR.get(t, ('-', '-'))[0]} / *{TUR.get(t, ('-', '-'))[1]}*" for t in turler)
    oku = OKU_TR.replace("{SOZLUK}", sozluk) + "\n" + OKU_EN
    open(os.path.join(CIKIS, "00_OKU_BENI.md"), "w", encoding="utf-8").write(oku)
    dunya = {1: [], 2: [], 3: []}
    for k in kayitlar:
        govde = md_bolum(k)
        open(os.path.join(CIKIS, f"D{k['dunya']}", f"Sv{k['no']:02d}.md"), "w", encoding="utf-8").write(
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
    print(len(kayitlar), "bölüm yazıldı →", CIKIS)


if __name__ == "__main__":
    main()
