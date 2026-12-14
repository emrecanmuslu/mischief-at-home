"""Koddaki ekran metinlerini dil tablosuna toplar: Assets/_Oyun/Resources/Dil/Arayuz.csv (anahtar, tr, en).
Taranan kalıplar: Dil.T("k","tr"), Dil.F("k","tr",...), Metin("k","tr"), BitisIle("k","tr"), Yazi(x, "Ad", "k", "tr", ...), SatirDugme(..., "tr", y, "k").
Var olan çeviriler korunur; Türkçesi değişen anahtarın çevirisi silinir (yeniden çevrilsin). Kullanım: python -I Araclar/Dil/dil_cikar.py"""
import csv, os, re, sys
KOK = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
KOD = os.path.join(KOK, "Assets", "_Oyun", "Kod")
CSV = os.path.join(KOK, "Assets", "_Oyun", "Resources", "Dil", "Arayuz.csv")
DILLER = ["tr", "en", "de", "fr", "es", "pt-BR", "id", "ru", "ja", "ko", "zh-Hans"]  # 2026-12-14: 11 dil (öbür 9 dil: dil_google.py)
S = r'"((?:[^"\\]|\\.)*)"'
KALIPLAR = [
    (re.compile(r'Dil\.[TF]\(\s*' + S + r'\s*,\s*' + S), 1, 2),
    (re.compile(r'\bMetin\(\s*' + S + r'\s*,\s*' + S), 1, 2),
    (re.compile(r'\bBitisIle\(\s*' + S + r'\s*,\s*' + S), 1, 2),  # yolun kendi bitiş yazısı (2026-12-14)
    (re.compile(r'\bMetin\([^,()"]+,\s*' + S + r'\s*,\s*' + S + r'\s*,\s*' + S), 2, 3),  # SahneKurucu.Gunluk: Metin(ust, "Ad", "k", "tr", ...)
    (re.compile(r'\bYazi\([^,()]+,\s*' + S + r'\s*,\s*' + S + r'\s*,\s*' + S), 2, 3),
    (re.compile(r'\bPano\(\s*' + S + r'\s*,\s*new Vector2\([^)]*\)\s*,[^,]+,\s*' + S + r'\s*,\s*' + S), 2, 3),  # SahneKurucu.Gunluk pano başlıkları
    (re.compile(r'\bAd\([^,()"]+,\s*' + S + r'\s*,\s*' + S), 1, 2),  # alt menü sekme adları
    (re.compile(r'\bDugme\([^,()]+,\s*' + S + r'\s*,[^,]+,\s*new Vector2\([^)]*\)\s*,\s*[-\d.]+f?\s*,\s*' + S + r'\s*,\s*' + S), 2, 3),
    (re.compile(r'\bKart\(\s*' + S + r'\s*,\s*' + S + r'\s*,\s*(?:new Color\([^)]*\)|[^,]+)\s*,\s*' + S + r'\s*,\s*' + S), 3, 4),
    (re.compile(r'\bSatirDugme\([^,()]+,\s*' + S + r'\s*,[^,]+,\s*' + S + r'\s*,\s*' + S + r'\s*,\s*[-\d.]+f?\s*,\s*' + S), 4, 3),
]
def coz(t): return t.encode('utf-8').decode('unicode_escape').encode('latin-1').decode('utf-8') if '\\' in t else t
bulunan = {}
for d, _, dosyalar in os.walk(KOD):
    for f in dosyalar:
        if not f.endswith(".cs"): continue
        metin = open(os.path.join(d, f), encoding="utf-8").read()
        for rx, ka, kt in KALIPLAR:
            for m in rx.finditer(metin):
                a, t = m.group(ka), coz(m.group(kt))
                if not a: continue
                if a in bulunan and bulunan[a] != t: print(f"UYARI: {a} iki farklı Türkçe ({f})")
                bulunan.setdefault(a, t)
# Dizide duran anahtarlar (kalıpla yakalanmaz): SahneKurucu.Gunluk etiketA/etiketM
for a, tr in {"dukkan.populer": "Popüler", "dukkan.avantaj": "En avantajlı"}.items(): bulunan.setdefault(a, tr)
eski = {}
if os.path.exists(CSV):
    with open(CSV, encoding="utf-8-sig", newline="") as fh:
        for r in csv.DictReader(fh): eski[r["anahtar"]] = r
satir, yeni, silinen = [], 0, 0
for a in sorted(bulunan):
    r = {"anahtar": a, "tr": bulunan[a]}
    e = eski.get(a)
    for dl in DILLER[1:]:
        r[dl] = e.get(dl, "") if e and e.get("tr") == bulunan[a] else ""
    if not e: yeni += 1
    satir.append(r)
silinen = len([a for a in eski if a not in bulunan])
os.makedirs(os.path.dirname(CSV), exist_ok=True)
with open(CSV, "w", encoding="utf-8-sig", newline="") as fh:
    w = csv.DictWriter(fh, fieldnames=["anahtar"] + DILLER); w.writeheader(); w.writerows(satir)
eksik = sum(1 for r in satir if not r["en"])
print(f"{len(satir)} anahtar ({yeni} yeni, {silinen} artık kullanılmıyor, {eksik} İngilizcesi eksik) -> {CSV}")
