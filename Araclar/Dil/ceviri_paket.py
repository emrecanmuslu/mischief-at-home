"""Çeviri paketleri (2026-12-14; çeviri Haiku ajanlarıyla yapılır).
  python -I Araclar/Dil/ceviri_paket.py cikar <dil> <klasör> [parça_boyu]  -> <klasör>/<dil>_<n>.json : {anahtar: {"tr":..., "en":...}} (yalnız boş hücreler)
  python -I Araclar/Dil/ceviri_paket.py aktar <dil> <dosya.json>...       -> {anahtar: çeviri} tabloya yazılır (yer tutucu {0} sayısı denetlenir)
  python -I Araclar/Dil/ceviri_paket.py durum                             -> dil başına eksik sayısı
Tablo utf-8-sig yazılır (BOM hücreye girmesin)."""
import csv, json, os, re, sys
KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
CSV = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Dil", "Arayuz.csv")
YT = re.compile(r"\{\d+(?::[^}]*)?\}")
try: sys.stdout.reconfigure(encoding="utf-8")
except Exception: pass

def oku():
    with open(CSV, encoding="utf-8-sig", newline="") as f:
        r = csv.DictReader(f); return r.fieldnames, list(r)

def yaz(alanlar, satirlar):
    with open(CSV, "w", encoding="utf-8-sig", newline="") as f:
        w = csv.DictWriter(f, fieldnames=alanlar, lineterminator="\n"); w.writeheader(); w.writerows(satirlar)

def main():
    komut = sys.argv[1]
    alanlar, satirlar = oku()
    if komut == "durum":
        for d in alanlar[2:]: print(d, sum(1 for s in satirlar if not s.get(d)))
        return
    dil = sys.argv[2]
    if komut == "cikar":
        klasor = sys.argv[3]; boy = int(sys.argv[4]) if len(sys.argv) > 4 else 400
        os.makedirs(klasor, exist_ok=True)
        bos = [s for s in satirlar if not s.get(dil)]
        for n in range(0, len(bos), boy):
            paket = {s["anahtar"]: ({"tr": s["tr"]} if dil == "en" else {"tr": s["tr"], "en": s["en"]}) for s in bos[n:n + boy]}
            yol = os.path.join(klasor, f"{dil}_{n // boy + 1}.json")
            json.dump(paket, open(yol, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
            print(yol, len(paket))
    elif komut == "aktar":
        harita = {s["anahtar"]: s for s in satirlar}; tamam = red = 0
        for yol in sys.argv[3:]:
            veri = json.load(open(yol, encoding="utf-8"))
            for a, c in veri.items():
                s = harita.get(a)
                if s is None or not isinstance(c, str) or not c.strip(): red += 1; continue
                if sorted(YT.findall(s["tr"])) != sorted(YT.findall(c)): print("yer tutucu tutmuyor:", a, "|", c); red += 1; continue
                s[dil] = c; tamam += 1
        yaz(alanlar, satirlar); print(f"{dil}: {tamam} aktarıldı, {red} reddedildi")

main()
