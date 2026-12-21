# Yaramaz (Mischief at Home; Muhtar'dan uyarlandı 2026-12-14) — boş dil sütunlarını Google Çeviri ile İngilizceden doldurur (kullanıcı kararı 2026-11-26: İngilizce dışındaki 9 dil makine
# çevirisi, Erken Erişimde gönüllüler düzeltir). Var olan çevirilere dokunmaz.
# Korunanlar (çeviriye "⟦n⟧" işaretiyle gider, dönüşte geri konur): {0} {1:0.#} {ad} {{ad}} gibi yer tutucular, [E] [F] tuş köşelileri,
# \n satır sonları, ☎ ★ † ✂ → gibi simgeler, tuş/özel adlar (Enter, Esc, Tab, Shift, Space, WASD, Muhtar, Steam…); baştaki/sondaki boşluklar
# aynen kalır. Yer tutucu sayısı tutmayan metin boş bırakılır ve raporlanır.
# Hız: metinler satır satır birleştirilip tek istekte gönderilir (~1.800 karakter); satır sayısı tutmazsa o grup tek tek çevrilir.
# Çıktı: <çıktı klasörü>/<dil>.json (anahtar → çeviri); yarıda kesilirse kaldığı yerden sürer.
# Tabloya aktarma: python -I Araclar/Dil/dil_cikar.py --aktar <dil> <çıktı>/<dil>.json
# Kullanım: python -I Araclar/Dil/dil_google.py <dil|hepsi> <çıktı_klasörü> [--dene N]      (dil: de fr es ru pt-BR ja ko zh-Hans zh-Hant)
import csv, json, os, re, sys, time, urllib.error, urllib.parse, urllib.request
try: sys.stdout.reconfigure(encoding="utf-8")
except Exception: pass

KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CSV = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Dil", "Arayuz.csv")
GOOGLE = {"de": "de", "fr": "fr", "es": "es", "ru": "ru", "pt-BR": "pt", "id": "id", "ja": "ja", "ko": "ko", "zh-Hans": "zh-CN"}
KORU = re.compile(r"\{\{\w+\}\}|\{\w+(?::[^}]*)?\}|\[[A-Za-z0-9 +\-↑↓←→]{1,12}\]|\\n|[☎★†✂→←↑↓▢✓≈]|\b(?:Enter|Esc|Tab|Shift|Space|Backspace|WASD|W A S D|Muhtar|Steam|Hamachi|Radmin)\b")
ISARET = re.compile(r"⟦\s*(\d+)\s*⟧")
GRUP = 1800   # bir istekteki en çok karakter

def cevir_ham(metin, hedef):
    veri = urllib.parse.urlencode({"client": "gtx", "sl": "en", "tl": hedef, "dt": "t", "q": metin}).encode("utf-8")
    istek = urllib.request.Request("https://translate.googleapis.com/translate_a/single", data=veri, headers={"User-Agent": "Mozilla/5.0"})
    deneme = 0
    while deneme < 5:
        try:
            with urllib.request.urlopen(istek, timeout=40) as y:
                v = json.loads(y.read().decode("utf-8"))
            time.sleep(1.5)   # hız sınırına takılmamak için (dakikada ~35 istek)
            return "".join(p[0] for p in v[0] if p[0])
        except urllib.error.HTTPError as e:
            if e.code == 429:   # hız sınırı: 5 dk bekle, aynı isteği yeniden dene (deneme hakkı harcanmaz; en çok ~4 saat)
                cevir_ham.sinir = getattr(cevir_ham, "sinir", 0) + 1
                if cevir_ham.sinir > 48: return None
                print("  (hız sınırı — 5 dk bekleniyor)", flush=True); time.sleep(300); continue
            deneme += 1; time.sleep(2 + deneme * 4)
        except Exception:
            deneme += 1; time.sleep(2 + deneme * 4)
    return None

def hazirla(en):
    """(çevrilecek işaretli metin ya da None, parçalar, baş boşluk, son boşluk)"""
    bas = len(en) - len(en.lstrip(" ")); son = len(en) - len(en.rstrip(" "))
    govde = en.strip(" ")
    if not govde or not re.search(r"[A-Za-z]{2}", KORU.sub("", govde)): return None, [], bas, son   # çevrilecek sözcük yok (biçim/simge)
    parcalar = []
    def isle(m): parcalar.append(m.group(0)); return f"⟦{len(parcalar) - 1}⟧"
    return KORU.sub(isle, govde).replace("\n", " "), parcalar, bas, son

def geri_koy(en, c, parcalar, bas, son):
    if c is None: return None
    if sorted(ISARET.findall(c)) != sorted(str(i) for i in range(len(parcalar))): return None   # yer tutucu kayboldu / çoğaldı
    c = ISARET.sub(lambda m: parcalar[int(m.group(1))], c).strip()
    return en[:bas] + c + (en[len(en) - son:] if son else "")

def cevir(en, hedef):
    """Tek metin."""
    isaretli, parcalar, bas, son = hazirla(en)
    if isaretli is None: return en
    return geri_koy(en, cevir_ham(isaretli, hedef), parcalar, bas, son)

def cevir_toplu(metinler, hedef):
    """Metin listesi → çeviri listesi (çevrilemeyen None)."""
    sonuc = [None] * len(metinler); bekleyen = []
    for i, en in enumerate(metinler):
        h = hazirla(en)
        if h[0] is None: sonuc[i] = en
        else: bekleyen.append((i, en, h))
    k = 0
    while k < len(bekleyen):
        grup, uz = [], 0
        while k < len(bekleyen) and (not grup or uz + len(bekleyen[k][2][0]) < GRUP) and len(grup) < 40:
            grup.append(bekleyen[k]); uz += len(bekleyen[k][2][0]) + 1; k += 1
        c = cevir_ham("\n".join(g[2][0] for g in grup), hedef)
        satirlar = c.split("\n") if c is not None else []
        if len(satirlar) == len(grup):
            for (i, en, (isaretli, parcalar, bas, son)), s in zip(grup, satirlar):
                sonuc[i] = geri_koy(en, s, parcalar, bas, son)
        # satır sayısı tutmadı ya da tek tek bozulanlar: ayrı ayrı dene
        for i, en, _ in grup:
            if sonuc[i] is None: sonuc[i] = cevir(en, hedef); time.sleep(0.1)
        time.sleep(0.2)
    return sonuc

def oku(yol):
    with open(yol, encoding="utf-8-sig", newline="") as f: return list(csv.DictReader(f))

def main():
    """Arayuz.csv'deki boş dil hücrelerini İngilizceden doldurur ve tabloya yazar (her dil bitince kaydeder)."""
    hedefler = list(GOOGLE) if len(sys.argv) < 2 or sys.argv[1] == "hepsi" else [sys.argv[1]]
    with open(CSV, encoding="utf-8-sig", newline="") as f:
        okuyucu = csv.DictReader(f); alanlar = okuyucu.fieldnames; satirlar = list(okuyucu)
    for dil in hedefler:
        bos = [s for s in satirlar if s.get("en") and not s.get(dil)]
        print(f"{dil}: {len(bos)} metin", flush=True)
        essiz = list(dict.fromkeys(s["en"] for s in bos))
        cev = dict(zip(essiz, cevir_toplu(essiz, GOOGLE[dil])))
        kalan = 0
        for s in bos:
            c = cev.get(s["en"])
            if c is None: kalan += 1
            else: s[dil] = c
        with open(CSV, "w", encoding="utf-8-sig", newline="") as f:
            w = csv.DictWriter(f, fieldnames=alanlar, lineterminator="\n"); w.writeheader(); w.writerows(satirlar)
        print(f"{dil} bitti, çevrilemeyen {kalan}", flush=True)

if __name__ == "__main__":
    main()
