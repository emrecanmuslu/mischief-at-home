#!/usr/bin/env python3
"""App Store Connect — iOS mağaza hazırlığı (ilk sürüm 1.0.0).

Kimlik bilgileri ortamdan (asc_certs.py ile aynı kalıp):
  ASC_KEY_ID, ASC_ISSUER_ID ve ASC_KEY_B64 (.p8'in base64'ü, CI secret) ya da ASC_KEY_PATH (yerel .p8 yolu).

Alt komutlar:
  yetenek  [--tur DEGER] [--kuru]
      Bundle ID'nin yeteneklerini listeler; Declared Age Range yoksa ekler.
      NOT (2026-12-26): Apple'ın App Store Connect OpenAPI spesifikasyonunda (v4.6.1) CapabilityType enum'unda
      Declared Age Range değeri YOK. Bu yüzden betik tahminle değer denemez; yalnız --tur ile açıkça verilen
      değeri dener. Aksi halde yeteneği Xcode'un -allowProvisioningUpdates otomatik imzalaması (entitlement'i
      görünce) ya da geliştirici portalı (tarayıcı) ekler.
  metin    [--surum 1.0.0] [--klasor Tasarim/Magaza/Metinler] [--kuru]
      1.0.0 App Store sürümünü bulur/oluşturur; appstore_<dil>.md dosyalarından sürüm ve uygulama bilgisi
      yerelleştirmelerini yazar (whatsNew ilk sürümde gönderilmez).
  gorsel   KLASOR [--surum 1.0.0] [--kuru]
      KLASOR/ios_tr/*.png → tr, KLASOR/ios_en/*.png → en-US ve en-GB; APP_IPHONE_67 setini yeniler.
  derleme  [--surum 1.0.0] [--derleme-no N] [--bekle-dk 30] [--kuru]
      Geçerli (VALID) derlemeyi 1.0.0 sürümüne bağlar; --kuru yalnız derlemeleri listeler.

Hiçbir komut incelemeye GÖNDERMEZ; yaş derecelendirmesi, App Privacy, fiyat ve IAP'lere dokunmaz.
Gizli değerler (anahtar, JWT, issuer) asla yazdırılmaz.
"""
import argparse
import base64
import hashlib
import os
import re
import struct
import sys
import time

import jwt
import requests

API = "https://api.appstoreconnect.apple.com"
BUNDLE_ID = "com.mekansuzgames.mischiefathome"
MARKETING_URL = "https://emrecanmuslu.github.io"
# Ayrı bir destek sayfası yok (Tasarim/Konsol/README.md: "Support URL = gizlilik sayfasıyla aynı site olabilir").
# Destek e-postası support@adenababy.com gizlilik sayfasında yazılı.
GIZLILIK_URL = "https://emrecanmuslu.github.io/mischief-at-home-gizlilik/"
DESTEK_URL = GIZLILIK_URL

# Dosya dil kodu → ASC yerel ayar kodu
YERELLER = {
    "tr": "tr", "en": "en-US", "en-GB": "en-GB", "de": "de-DE", "fr": "fr-FR", "es": "es-ES",
    "ja": "ja", "ko": "ko", "ru": "ru", "id": "id", "pt-BR": "pt-BR", "zh-Hans": "zh-Hans",
}
DUZENLENEBILIR_SURUM = {"PREPARE_FOR_SUBMISSION", "DEVELOPER_REJECTED", "REJECTED", "METADATA_REJECTED",
                        "INVALID_BINARY"}
DUZENLENEBILIR_BILGI = {"PREPARE_FOR_SUBMISSION", "DEVELOPER_REJECTED", "REJECTED"}
EKRAN_TURU = "APP_IPHONE_67"
EKRAN_BOYUTLARI = {(1290, 2796)}  # istenen boyut; başka boyut yüklenmez
YAS_ARALIGI_ANAHTAR = ("DECLARED_AGE", "AGE_RANGE")  # mevcut listede bu parçaları içeren tür varsa "zaten var"

HATALAR = []  # (bağlam, ileti)


# ---------------------------------------------------------------- kimlik ve HTTP
def _private_key() -> str:
    path = os.environ.get("ASC_KEY_PATH")
    if path and os.path.exists(path):
        with open(path, "r") as f:
            return f.read()
    b64 = os.environ.get("ASC_KEY_B64")
    if b64:
        return base64.b64decode(b64).decode("utf-8")
    sys.exit("ASC_KEY_PATH veya ASC_KEY_B64 gerekli")


_TOKEN = {"deger": None, "bitis": 0}


def _token() -> str:
    now = int(time.time())
    if _TOKEN["deger"] and now < _TOKEN["bitis"] - 60:
        return _TOKEN["deger"]
    key_id = os.environ["ASC_KEY_ID"].strip()
    issuer = os.environ["ASC_ISSUER_ID"].strip()
    payload = {"iss": issuer, "iat": now, "exp": now + 1000, "aud": "appstoreconnect-v1"}
    _TOKEN["deger"] = jwt.encode(payload, _private_key(), algorithm="ES256", headers={"kid": key_id})
    _TOKEN["bitis"] = now + 1000
    return _TOKEN["deger"]


class AscHata(Exception):
    def __init__(self, durum, ileti):
        super().__init__(f"HTTP {durum}: {ileti}")
        self.durum = durum
        self.ileti = ileti


def _hata_metni(r) -> str:
    try:
        errs = r.json().get("errors", [])
        parcalar = []
        for e in errs:
            p = f"{e.get('code', '')} — {e.get('title', '')}: {e.get('detail', '')}"
            ptr = (e.get("source") or {}).get("pointer")
            if ptr:
                p += f" [{ptr}]"
            parcalar.append(p)
        return " | ".join(parcalar) or r.text[:500]
    except Exception:  # noqa: BLE001
        return r.text[:500]


def istek(yontem, yol, govde=None, params=None):
    """ASC isteği. 5xx/429/ağ hatasında 4 deneme. Başarısızsa AscHata. Dönüş: JSON gövde (204'te {})."""
    url = yol if yol.startswith("http") else API + yol
    son = None
    for deneme in range(4):
        try:
            r = requests.request(yontem, url, json=govde, params=params, timeout=90,
                                 headers={"Authorization": f"Bearer {_token()}",
                                          "Content-Type": "application/json"})
        except requests.RequestException as e:
            son = AscHata(0, f"ağ hatası: {type(e).__name__}")
            time.sleep(3 * (deneme + 1))
            continue
        if r.status_code in (429, 500, 502, 503, 504):
            son = AscHata(r.status_code, _hata_metni(r))
            time.sleep(5 * (deneme + 1))
            continue
        if r.status_code >= 400:
            raise AscHata(r.status_code, _hata_metni(r))
        if r.status_code == 204 or not r.content:
            return {}
        return r.json()
    raise son


def hepsi(yol, params=None, limit=200):
    """Sayfalı GET: bütün data öğeleri + included. limit=None: 'limit' kabul etmeyen uçlar için."""
    veri, dahil = [], []
    url, p = yol, dict(params or {})
    if limit:
        p.setdefault("limit", limit)
    while url:
        g = istek("GET", url, params=p)
        veri.extend(g.get("data", []))
        dahil.extend(g.get("included", []))
        url = (g.get("links") or {}).get("next")
        p = None  # next bağlantısı parametreleri içerir
    return veri, dahil


def hata(baglam, ileti):
    HATALAR.append((baglam, str(ileti)))
    print(f"  ✗ [{baglam}] {ileti}")


# ---------------------------------------------------------------- ortak bulucular
def uygulama():
    veri, _ = hepsi("/v1/apps", {"filter[bundleId]": BUNDLE_ID})
    for a in veri:
        if a["attributes"].get("bundleId") == BUNDLE_ID:
            at = a["attributes"]
            print(f"Uygulama: {at.get('name')} (id {a['id']}), birincil dil {at.get('primaryLocale')}")
            return a
    sys.exit(f"ASC'de {BUNDLE_ID} uygulaması bulunamadı")


def surum_bul_olustur(app, surum, kuru):
    """IOS platformunda `surum` sürümünü döndürür; yoksa düzenlenebilir sürümü yeniden adlandırır ya da oluşturur."""
    surumler, _ = hepsi(f"/v1/apps/{app['id']}/appStoreVersions", {"filter[platform]": "IOS"})
    print(f"iOS App Store sürümleri: {len(surumler)}")
    for v in surumler:
        a = v["attributes"]
        print(f"  - {a.get('versionString')} | appStoreState={a.get('appStoreState')} | "
              f"appVersionState={a.get('appVersionState')} | id {v['id']}")
    for v in surumler:
        if v["attributes"].get("versionString") == surum:
            print(f"→ {surum} sürümü bulundu (appStoreState={v['attributes'].get('appStoreState')})")
            return v
    duz = [v for v in surumler if (v["attributes"].get("appVersionState") or v["attributes"].get("appStoreState"))
           in DUZENLENEBILIR_SURUM]
    if duz:
        v = duz[0]
        eski = v["attributes"].get("versionString")
        if kuru:
            print(f"→ (kuru) düzenlenebilir sürüm {eski} → {surum} olarak yeniden adlandırılacaktı")
            return v
        g = istek("PATCH", f"/v1/appStoreVersions/{v['id']}",
                  {"data": {"type": "appStoreVersions", "id": v["id"], "attributes": {"versionString": surum}}})
        print(f"→ düzenlenebilir sürüm {eski} → {surum} yapıldı")
        return g["data"]
    if kuru:
        print(f"→ (kuru) {surum} sürümü oluşturulacaktı")
        return None
    g = istek("POST", "/v1/appStoreVersions",
              {"data": {"type": "appStoreVersions",
                        "attributes": {"platform": "IOS", "versionString": surum},
                        "relationships": {"app": {"data": {"type": "apps", "id": app["id"]}}}}})
    print(f"→ {surum} sürümü oluşturuldu (appStoreState={g['data']['attributes'].get('appStoreState')})")
    return g["data"]


# ---------------------------------------------------------------- yetenek
def komut_yetenek(args):
    veri, _ = hepsi("/v1/bundleIds", {"filter[identifier]": BUNDLE_ID})
    bid = next((b for b in veri if b["attributes"].get("identifier") == BUNDLE_ID), None)
    if not bid:
        sys.exit(f"Bundle ID kaynağı bulunamadı: {BUNDLE_ID}")
    print(f"Bundle ID: {BUNDLE_ID} (platform {bid['attributes'].get('platform')}, id {bid['id']})")
    yet, _ = hepsi(f"/v1/bundleIds/{bid['id']}/bundleIdCapabilities", limit=None)
    turler = sorted({y["attributes"].get("capabilityType") or "?" for y in yet})
    print(f"Mevcut yetenekler ({len(turler)}):")
    for t in turler:
        print(f"  - {t}")
    var = [t for t in turler if any(p in t.upper() for p in YAS_ARALIGI_ANAHTAR)]
    if args.tur and args.tur in turler:
        var = [args.tur]
    if var:
        print(f"→ Declared Age Range yeteneği zaten var: {', '.join(var)}")
        return
    if not args.tur:
        print("::warning::Declared Age Range yeteneği yok. App Store Connect OpenAPI (v4.6.1) CapabilityType enum'unda "
              "bu yetenek için belgelenmiş bir değer bulunmadığından API ile eklenmedi. Xcode otomatik imzalaması "
              "(-allowProvisioningUpdates) entitlement'i görünce ekleyebilir ya da geliştirici portalından eklenir. "
              "Gerçek değer bilinirse: asc_magaza.py yetenek --tur DEGER")
        return
    if args.kuru:
        print(f"→ (kuru) {args.tur} eklenecekti")
        return
    try:
        istek("POST", "/v1/bundleIdCapabilities",
              {"data": {"type": "bundleIdCapabilities", "attributes": {"capabilityType": args.tur},
                        "relationships": {"bundleId": {"data": {"type": "bundleIds", "id": bid["id"]}}}}})
        print(f"→ {args.tur} yeteneği eklendi")
    except AscHata as e:
        hata(f"yetenek {args.tur}", e)


# ---------------------------------------------------------------- metin
ALANLAR = [  # (başlıktaki parantez anahtarı, alan adı)
    ("(Name", "name"), ("(Subtitle", "subtitle"), ("(Promotional Text", "promotionalText"),
    ("(Keywords", "keywords"), ("(Description", "description"), ("(What's New", "whatsNew"),
]


def md_oku(yol):
    """appstore_<dil>.md: '### ' başlıkları; her bölümün İLK kod bloğu o alanın (karar) değeridir."""
    with open(yol, encoding="utf-8") as f:
        metin = f.read()
    sonuc = {}
    for bolum in re.split(r"^### ", metin, flags=re.M)[1:]:
        baslik = bolum.split("\n", 1)[0]
        alan = next((a for k, a in ALANLAR if k in baslik), None)
        if not alan:
            continue
        m = re.search(r"^```[^\n]*\n(.*?)\n```", bolum, flags=re.S | re.M)
        if m:
            sonuc[alan] = m.group(1).strip()
    return sonuc


def _yaz(baglam, mevcut, tur, iliski_ad, iliski_tur, iliski_id, yerel, attrs, kuru):
    """Yerelleştirmeyi günceller (PATCH) ya da oluşturur (POST)."""
    if kuru:
        print(f"  (kuru) {baglam}: {'güncellenecek' if mevcut else 'oluşturulacak'} → {', '.join(attrs)}")
        return True
    if mevcut:
        istek("PATCH", f"/v1/{tur}/{mevcut['id']}", {"data": {"type": tur, "id": mevcut["id"], "attributes": attrs}})
        print(f"  ✓ {baglam}: güncellendi → {', '.join(attrs)}")
    else:
        istek("POST", f"/v1/{tur}", {"data": {"type": tur, "attributes": dict(attrs, locale=yerel),
                                              "relationships": {iliski_ad: {"data": {"type": iliski_tur,
                                                                                     "id": iliski_id}}}}})
        print(f"  ✓ {baglam}: oluşturuldu → {', '.join(attrs)}")
    return True


def uygulama_bilgisi(app):
    bilgiler, _ = hepsi(f"/v1/apps/{app['id']}/appInfos")
    for b in bilgiler:
        print(f"  appInfo {b['id']}: state={b['attributes'].get('state')} "
              f"appStoreState={b['attributes'].get('appStoreState')}")
    for b in bilgiler:
        if (b["attributes"].get("state") or b["attributes"].get("appStoreState")) in DUZENLENEBILIR_BILGI:
            return b
    return bilgiler[0] if bilgiler else None


def komut_metin(args):
    app = uygulama()
    birincil = app["attributes"].get("primaryLocale")
    surum = surum_bul_olustur(app, args.surum, args.kuru)

    metinler = {}
    for kod, yerel in YERELLER.items():
        yol = os.path.join(args.klasor, f"appstore_{kod}.md")
        if not os.path.exists(yol):
            hata(yerel, f"dosya yok: {yol}")
            continue
        m = md_oku(yol)
        eksik = [a for a in ("name", "subtitle", "promotionalText", "keywords", "description") if not m.get(a)]
        if eksik:
            hata(yerel, f"{yol} içinde eksik alan: {', '.join(eksik)}")
        metinler[yerel] = m
    print(f"Okunan dil dosyası: {len(metinler)} (birincil dil {birincil})")

    # --- sürüm yerelleştirmeleri
    print(f"\n[Sürüm {args.surum} yerelleştirmeleri]")
    if surum is None:
        print("  (kuru) sürüm henüz yok; yerelleştirmeler oluşturulacaktı")
    else:
        mevcut, _ = hepsi(f"/v1/appStoreVersions/{surum['id']}/appStoreVersionLocalizations")
        mevcut = {x["attributes"]["locale"]: x for x in mevcut}
        print(f"  Mevcut: {', '.join(sorted(mevcut)) or '-'}")
        for yerel, m in metinler.items():
            attrs = {k: m[k] for k in ("description", "keywords", "promotionalText") if m.get(k)}
            attrs.update(supportUrl=DESTEK_URL, marketingUrl=MARKETING_URL)  # whatsNew ilk sürümde gönderilmez
            try:
                _yaz(f"sürüm {yerel}", mevcut.get(yerel), "appStoreVersionLocalizations", "appStoreVersion",
                     "appStoreVersions", surum["id"], yerel, attrs, args.kuru)
            except AscHata as e:
                hata(f"sürüm {yerel}", e)

    # --- uygulama bilgisi yerelleştirmeleri (ad, alt başlık, gizlilik)
    print("\n[Uygulama bilgisi yerelleştirmeleri]")
    bilgi = uygulama_bilgisi(app)
    if not bilgi:
        hata("appInfo", "uygulama bilgisi (appInfo) bulunamadı")
        return
    mevcut, _ = hepsi(f"/v1/appInfos/{bilgi['id']}/appInfoLocalizations")
    mevcut = {x["attributes"]["locale"]: x for x in mevcut}
    print(f"  Düzenlenen appInfo {bilgi['id']}; mevcut: {', '.join(sorted(mevcut)) or '-'}")
    for yerel, m in metinler.items():
        attrs = {"privacyPolicyUrl": GIZLILIK_URL}
        if m.get("name"):
            attrs["name"] = m["name"]
        if m.get("subtitle"):
            attrs["subtitle"] = m["subtitle"]
        try:
            _yaz(f"bilgi {yerel}", mevcut.get(yerel), "appInfoLocalizations", "appInfo", "appInfos", bilgi["id"],
                 yerel, attrs, args.kuru)
        except AscHata as e:
            hata(f"bilgi {yerel}", e)
            # Ad (isim alınmış vb.) yüzünden düştüyse: güncellemede adsız tekrar dene; oluşturmada ad zorunlu → atla
            if mevcut.get(yerel) and "name" in attrs:
                attrs.pop("name")
                try:
                    _yaz(f"bilgi {yerel} (adsız)", mevcut[yerel], "appInfoLocalizations", "appInfo", "appInfos",
                         bilgi["id"], yerel, attrs, args.kuru)
                except AscHata as e2:
                    hata(f"bilgi {yerel} (adsız)", e2)
    if birincil and birincil not in metinler:
        print(f"  Not: birincil dil {birincil} için dosya yok; dokunulmadı (silinmez).")


# ---------------------------------------------------------------- gorsel
def png_boyut(yol):
    with open(yol, "rb") as f:
        bas = f.read(24)
    if bas[:8] != b"\x89PNG\r\n\x1a\n" or bas[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", bas[16:24])


def _ekran_yukle(set_id, yol):
    with open(yol, "rb") as f:
        veri = f.read()
    ad = os.path.basename(yol)
    g = istek("POST", "/v1/appScreenshots",
              {"data": {"type": "appScreenshots", "attributes": {"fileName": ad, "fileSize": len(veri)},
                        "relationships": {"appScreenshotSet": {"data": {"type": "appScreenshotSets",
                                                                        "id": set_id}}}}})
    sid = g["data"]["id"]
    for op in g["data"]["attributes"].get("uploadOperations") or []:
        bas = {h["name"]: h["value"] for h in op.get("requestHeaders") or []}
        parca = veri[op["offset"]: op["offset"] + op["length"]]
        for deneme in range(4):
            try:
                r = requests.request(op.get("method", "PUT"), op["url"], data=parca, headers=bas, timeout=180)
                if r.status_code < 300:
                    break
                if deneme == 3:
                    raise AscHata(r.status_code, f"yükleme parçası reddedildi ({ad})")
            except requests.RequestException as e:
                if deneme == 3:
                    raise AscHata(0, f"yükleme ağ hatası ({ad}): {type(e).__name__}")
            time.sleep(3 * (deneme + 1))
    istek("PATCH", f"/v1/appScreenshots/{sid}",
          {"data": {"type": "appScreenshots", "id": sid,
                    "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(veri).hexdigest()}}})
    return sid


def _ekran_bekle(kimlikler, baglam, sure=600):
    bitis = time.time() + sure
    kalan = set(kimlikler)
    while kalan and time.time() < bitis:
        for sid in list(kalan):
            a = istek("GET", f"/v1/appScreenshots/{sid}")["data"]["attributes"]
            d = a.get("assetDeliveryState") or {}
            durum = d.get("state")
            if durum == "COMPLETE":
                kalan.discard(sid)
            elif durum == "FAILED":
                kalan.discard(sid)
                hata(baglam, f"{a.get('fileName')} işlenemedi: {d.get('errors')}")
        if kalan:
            time.sleep(10)
    if kalan:
        print(f"  ! [{baglam}] {len(kalan)} görüntü {sure} sn içinde işlenmedi (ASC'de işlenmeye devam eder)")
    else:
        print(f"  ✓ [{baglam}] bütün görüntüler işlendi")


def komut_gorsel(args):
    gruplar = {"ios_tr": ["tr"], "ios_en": ["en-US", "en-GB"]}
    dosyalar = {}
    for alt in gruplar:
        k = os.path.join(args.klasor, alt)
        if not os.path.isdir(k):
            hata(alt, f"klasör yok: {k}")
            continue
        liste = []
        for ad in sorted(os.listdir(k)):
            if not ad.lower().endswith(".png"):
                continue
            yol = os.path.join(k, ad)
            b = png_boyut(yol)
            if b not in EKRAN_BOYUTLARI:
                hata(alt, f"{ad}: boyut {b} (beklenen 1290×2796) — atlandı")
                continue
            liste.append(yol)
        if len(liste) > 10:
            print(f"  ! {alt}: {len(liste)} görüntü var; ASC en çok 10 kabul eder, ilk 10 alınır")
            liste = liste[:10]
        print(f"{alt}: {len(liste)} geçerli görüntü: {', '.join(os.path.basename(x) for x in liste)}")
        if liste:
            dosyalar[alt] = liste
    if not dosyalar:
        sys.exit("yüklenecek geçerli görüntü yok")

    app = uygulama()
    surum = surum_bul_olustur(app, args.surum, kuru=True)  # görsel adımı sürüm oluşturmaz
    if surum is None or surum["attributes"].get("versionString") != args.surum:
        sys.exit(f"{args.surum} sürümü yok; önce 'metin' adımını çalıştır")
    yerellestirmeler, _ = hepsi(f"/v1/appStoreVersions/{surum['id']}/appStoreVersionLocalizations")
    yerellestirmeler = {x["attributes"]["locale"]: x for x in yerellestirmeler}

    for alt, liste in dosyalar.items():
        for yerel in gruplar[alt]:
            baglam = f"görsel {yerel}"
            print(f"\n[{baglam}]")
            loc = yerellestirmeler.get(yerel)
            if not loc:
                hata(baglam, f"{yerel} sürüm yerelleştirmesi yok; önce 'metin' adımını çalıştır")
                continue
            try:
                setler, _ = hepsi(f"/v1/appStoreVersionLocalizations/{loc['id']}/appScreenshotSets",
                                  {"filter[screenshotDisplayType]": EKRAN_TURU})
                eset = next((s for s in setler if s["attributes"].get("screenshotDisplayType") == EKRAN_TURU), None)
                eskiler = []
                if eset:
                    eskiler, _ = hepsi(f"/v1/appScreenshotSets/{eset['id']}/appScreenshots")
                print(f"  {EKRAN_TURU} seti {'var' if eset else 'yok'}; eski görüntü: {len(eskiler)}; "
                      f"yüklenecek: {len(liste)}")
                if args.kuru:
                    continue
                if not eset:
                    eset = istek("POST", "/v1/appScreenshotSets",
                                 {"data": {"type": "appScreenshotSets",
                                           "attributes": {"screenshotDisplayType": EKRAN_TURU},
                                           "relationships": {"appStoreVersionLocalization": {
                                               "data": {"type": "appStoreVersionLocalizations",
                                                        "id": loc["id"]}}}}})["data"]
                for e in eskiler:
                    istek("DELETE", f"/v1/appScreenshots/{e['id']}")
                if eskiler:
                    print(f"  eski {len(eskiler)} görüntü silindi")
                yeni = []
                for yol in liste:
                    yeni.append(_ekran_yukle(eset["id"], yol))
                    print(f"  ↑ {os.path.basename(yol)}")
                istek("PATCH", f"/v1/appScreenshotSets/{eset['id']}/relationships/appScreenshots",
                      {"data": [{"type": "appScreenshots", "id": i} for i in yeni]})
                print("  sıra ayarlandı")
                _ekran_bekle(yeni, baglam)
            except AscHata as e:
                hata(baglam, e)


# ---------------------------------------------------------------- derleme
def _derlemeler(app, surum=None):
    p = {"filter[app]": app["id"], "sort": "-uploadedDate", "include": "preReleaseVersion", "limit": 50}
    if surum:
        p["filter[preReleaseVersion.version]"] = surum
    g = istek("GET", "/v1/builds", params=p)
    on = {x["id"]: x["attributes"].get("version") for x in g.get("included", []) if x["type"] == "preReleaseVersions"}
    sonuc = []
    for b in g.get("data", []):
        rel = ((b.get("relationships") or {}).get("preReleaseVersion") or {}).get("data") or {}
        sonuc.append((b, on.get(rel.get("id"))))
    return sonuc


def _derleme_yaz(liste):
    for b, sv in liste:
        a = b["attributes"]
        print(f"  - derleme {a.get('version')} | sürüm {sv} | {a.get('processingState')} | "
              f"süresi doldu={a.get('expired')} | yüklendi {a.get('uploadedDate')} | "
              f"usesNonExemptEncryption={a.get('usesNonExemptEncryption')}")


def komut_derleme(args):
    app = uygulama()
    print("Son derlemeler (bütün sürümler):")
    _derleme_yaz(_derlemeler(app))
    surum = surum_bul_olustur(app, args.surum, kuru=True)
    if surum is None or surum["attributes"].get("versionString") != args.surum:
        msg = f"{args.surum} App Store sürümü yok; önce 'metin' adımını çalıştır"
        if args.kuru:
            print(f"(kuru) {msg}")
            return
        sys.exit(msg)
    try:
        bagli = istek("GET", f"/v1/appStoreVersions/{surum['id']}/build").get("data")
    except AscHata:
        bagli = None
    print(f"Şu an bağlı derleme: {bagli['attributes'].get('version') if bagli else '-'}")

    bitis = time.time() + args.bekle_dk * 60
    secilen = None
    while True:
        aday = [(b, sv) for b, sv in _derlemeler(app, args.surum) if not b["attributes"].get("expired")]
        if args.derleme_no:
            aday = [(b, sv) for b, sv in aday if b["attributes"].get("version") == str(args.derleme_no)]
        if aday:
            secilen = aday[0][0]
            durum = secilen["attributes"].get("processingState")
            print(f"Aday: derleme {secilen['attributes'].get('version')} ({durum})")
            if durum == "VALID":
                break
            if durum in ("FAILED", "INVALID"):
                sys.exit(f"derleme {secilen['attributes'].get('version')} durumu {durum}; bağlanamaz")
        else:
            print(f"{args.surum} sürümü için uygun derleme yok"
                  + (f" (no {args.derleme_no})" if args.derleme_no else ""))
        if args.kuru:
            print("(kuru) bağlanmadı")
            return
        if time.time() >= bitis:
            sys.exit(f"{args.bekle_dk} dk içinde geçerli derleme bulunamadı")
        time.sleep(60)

    if secilen["attributes"].get("usesNonExemptEncryption") is None:
        print("  Not: derlemenin şifreleme beyanı boş görünüyor (Info.plist'te false olmalı); dokunulmadı.")
    if bagli and bagli["id"] == secilen["id"]:
        print("→ bu derleme zaten bağlı")
        return
    if args.kuru:
        print(f"→ (kuru) derleme {secilen['attributes'].get('version')} bağlanacaktı")
        return
    try:
        istek("PATCH", f"/v1/appStoreVersions/{surum['id']}/relationships/build",
              {"data": {"type": "builds", "id": secilen["id"]}})
        print(f"→ derleme {secilen['attributes'].get('version')} → {args.surum} sürümüne bağlandı")
    except AscHata as e:
        hata("derleme bağlama", e)


# ---------------------------------------------------------------- giriş
def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    alt = ap.add_subparsers(dest="komut", required=True)

    y = alt.add_parser("yetenek")
    y.add_argument("--tur", help="denenecek capabilityType (yalnız açıkça verilirse)")
    y.add_argument("--kuru", action="store_true")

    m = alt.add_parser("metin")
    m.add_argument("--surum", default="1.0.0")
    m.add_argument("--klasor", default=os.path.join("Tasarim", "Magaza", "Metinler"))
    m.add_argument("--kuru", action="store_true")

    g = alt.add_parser("gorsel")
    g.add_argument("klasor")
    g.add_argument("--surum", default="1.0.0")
    g.add_argument("--kuru", action="store_true")

    d = alt.add_parser("derleme")
    d.add_argument("--surum", default="1.0.0")
    d.add_argument("--derleme-no", dest="derleme_no")
    d.add_argument("--bekle-dk", dest="bekle_dk", type=int, default=30)
    d.add_argument("--kuru", action="store_true")

    args = ap.parse_args()
    {"yetenek": komut_yetenek, "metin": komut_metin, "gorsel": komut_gorsel, "derleme": komut_derleme}[args.komut](args)

    if HATALAR:
        print(f"\n=== {len(HATALAR)} hata ===")
        for b, i in HATALAR:
            print(f"  - [{b}] {i}")
            print(f"::warning::[{b}] {i[:300]}")
        sys.exit(1)
    print("\nTamam.")


if __name__ == "__main__":
    main()
