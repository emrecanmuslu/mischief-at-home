# -*- coding: utf-8 -*-
# Magaza dosyalarini uretir ve karakter sinirlarini denetler.
# Calistirma: python -I uret.py   (cikti: ../appstore_*.md, ../play_*.md, ../kontrol_raporu.txt)
import io, os, re, sys
BURA = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, BURA)
import veri_a, veri_b, veri_karar
D = {}
D.update(veri_a.D); D.update(veri_b.D)
D = veri_karar.uygula(D)
SIRA = ['tr', 'en', 'en-GB', 'de', 'fr', 'es', 'pt-BR', 'id', 'ru', 'ja', 'ko', 'zh-Hans']
ADLAR = {'tr': 'Türkçe', 'en': 'İngilizce (en-US)', 'en-GB': 'İngilizce (Birleşik Krallık, en-GB)', 'de': 'Almanca', 'fr': 'Fransızca', 'es': 'İspanyolca', 'pt-BR': 'Portekizce (Brezilya)',
         'id': 'Endonezce', 'ru': 'Rusça', 'ja': 'Japonca', 'ko': 'Korece', 'zh-Hans': 'Basitleştirilmiş Çince'}
CIKTI = os.path.dirname(BURA)
sorun = []
satir = []

YASAK = ['free', 'ücretsiz', 'bedava', 'kostenlos', 'gratis', 'gratuit', 'grátis', 'бесплатн', '無料', '무료', '免费',
         'best', 'en iyi', '#1', 'no.1', 'top ', 'download now', 'hemen indir', 'şimdi indir', 'satın al', 'buy now',
         'for kids', 'for children', 'çocuklar için', 'für kinder', 'pour enfants', 'para niños', 'para crianças',
         'untuk anak', 'для детей', '子供向け', '子ども向け', '어린이용', '儿童游戏', 'sale', 'indirim', 'new!']
IZINLI_BUYUK = {'3D', 'IQ', '3B'}

def emoji_var(s):
    for ch in s:
        o = ord(ch)
        if o > 0xFFFF or 0x2600 <= o <= 0x27BF or 0x2190 <= o <= 0x21FF or 0x2B00 <= o <= 0x2BFF:
            return ch
    return None

def buyuk_harf(s):
    kotu = []
    for w in re.findall(u"[A-Za-z\u00c0-\u024f\u0400-\u04ff]{3,}", s):
        if w.isupper() and w not in IZINLI_BUYUK:
            kotu.append(w)
    return kotu

def denetle(dil, alan, metin, sinir):
    n = len(metin)
    durum = 'TAMAM' if n <= sinir else 'ASIYOR'
    satir.append('%-8s %-28s %5d / %-5d %s' % (dil, alan, n, sinir, durum))
    if n > sinir:
        sorun.append('%s %s: %d > %d' % (dil, alan, n, sinir))
    kucuk = metin.lower()
    for y in YASAK:
        if alan.endswith('+beyan') and y in ('satın al',):
            continue  # beyan satiri yalniz genel kategoride eklenir; tesvik degil, bilgilendirme
        if dil == 'es' and y == 'sale':
            continue  # Ispanyolca "sale" = "cikar/gider" fiili
        if y in kucuk:
            # 'top ' ve 'sale' gibi kisa sozcuklerde tam sozcuk aranir
            if y.strip() in ('top', 'sale', 'best', 'free', 'gratis'):
                if not re.search(r'(?<![^\W\d_])' + re.escape(y.strip()) + r'(?![^\W\d_])', kucuk, re.UNICODE):
                    continue
            sorun.append('%s %s: yasak ifade "%s"' % (dil, alan, y))
    e = emoji_var(metin)
    if e:
        sorun.append('%s %s: emoji/simge U+%04X' % (dil, alan, ord(e)))
    b = buyuk_harf(metin.replace('Mischief at Home', ''))
    if b:
        sorun.append('%s %s: tamami buyuk harf sozcuk %s' % (dil, alan, ','.join(b)))
    if re.search(r'([!?！？])\1', metin):
        sorun.append('%s %s: yinelenen noktalama' % (dil, alan))
    return n

COCUK = ['toddler','baby','kid','kids','child','mom','mum','dad','çocuk','bebek','anne','baba','kind','kinder','mama','papa','enfant','bébé','parent','maman',
         'niño','bebé','mamá','papá','criança','bebê','mãe','pai','anak','bayi','ibu','ayah','ребёнок','малыш','мама','папа','子ども','子供','赤ちゃん','育児','ママ','パパ',
         '아기','아이','육아','엄마','아빠','宝宝','萌娃','亲子','熊娃','带娃','爸妈','熊孩子']

def anahtar_denetle(dil, d):
    k = d['anahtar']
    for c in COCUK:
        if c in [x.strip().lower() for x in k.split(',')]:
            sorun.append('%s anahtar: cocuk/ebeveyn sozcugu "%s"' % (dil, c))
    if ', ' in k or ' ,' in k:
        sorun.append('%s anahtar: virgul yaninda bosluk' % dil)
    parca = [p.strip().lower() for p in k.split(',')]
    if len(parca) != len(set(parca)):
        sorun.append('%s anahtar: yinelenen sozcuk' % dil)
    govde = (d['ad'] + ' ' + d['alt']).lower()
    sozcukler = set(re.findall(r"[^\W_]+", govde, re.UNICODE))
    for p in parca:
        for alt in p.split(' '):
            if alt in sozcukler:
                sorun.append('%s anahtar: "%s" adda/alt baslikta zaten var' % (dil, alt))
            elif dil in ('ja', 'ko', 'zh-Hans') and alt and alt in govde:
                sorun.append('%s anahtar: "%s" adda/alt baslikta geciyor' % (dil, alt))

def blok(baslik, metin, n, sinir, not_=''):
    s = '### %s\n- Karakter: **%d / %d**%s\n\n```\n%s\n```\n\n' % (baslik, n, sinir, (' · ' + not_) if not_ else '', metin)
    return s

ozet_tablo = ['| Dil | Ad (30) | Alt başlık (30) | Promosyon (170) | Anahtar (100) | Açıklama (4000) | Yenilikler | Play başlık (30) | Play kısa (80) | Play tam (4000) |', '|---|---|---|---|---|---|---|---|---|---|']
kare_satir = []

for dil in SIRA:
    d = D[dil]
    n_ad = denetle(dil, 'ad', d['ad'], 30)
    n_alt = denetle(dil, 'alt_baslik', d['alt'], 30)
    sec_ad = [(x, denetle(dil, 'ad_secenek', x, 30)) for x in d['ad_sec']]
    sec_alt = [(x, denetle(dil, 'alt_baslik_secenek', x, 30)) for x in d['alt_sec']]
    n_pr = denetle(dil, 'promosyon', d['promo'], 170)
    n_an = denetle(dil, 'anahtar_kelimeler', d['anahtar'], 100)
    anahtar_denetle(dil, d)
    as_tam = d['aciklama'] + '\n\n' + d['beyan']
    n_ac = denetle(dil, 'appstore_aciklama+beyan', as_tam, 4000)
    n_yeni = denetle(dil, 'yenilikler', d['yeni'], 170)
    n_kisa = denetle(dil, 'play_kisa', d['kisa'], 80)
    play_tam = d['aciklama'] + '\n\n' + d['play_ek'] + '\n\n' + d['beyan']
    n_pt = denetle(dil, 'play_tam+beyan', play_tam, 4000)
    for i, k in enumerate(d['kare']):
        denetle(dil, 'kare_%d_ust_yazi' % (i + 1), k, 32)
    assert len(d['kare']) == 8
    if dil != 'en-GB':
        kare_satir.append('| %s | %s |' % (dil, ' | '.join(d['kare'])))
    ilk3 = d['aciklama'].split('\n')
    ozet_tablo.append('| %s | %d | %d | %d | %d | %d | %d | %d | %d | %d |' % (dil, n_ad, n_alt, n_pr, n_an, n_ac, n_yeni, n_ad, n_kisa, n_pt))

    a = '# App Store — %s (`%s`)\n\n' % (ADLAR[dil], dil)
    a += '> Mischief at Home · Mekansuz Games. Alanlar kopyala-yapıştır için kod bloğunda. Sayılar `_arac/uret.py` ile ölçüldü (bkz. `kontrol_raporu.txt`).\n\n'
    if dil == 'en-GB':
        a += '> **Amaç:** ikinci İngilizce anahtar sözcük alanı (ad_arastirma.md §5.3). Açıklama en-US ile aynı, Birleşik Krallık yazımıyla (Mum, cosy, favourites). Ekran görüntüleri ve video en-US setiyle aynıdır.\n\n'
    a += blok('Uygulama adı (Name, ≤30) — karar', d['ad'], n_ad, 30)
    a += 'Seçilmeyen ad seçenekleri:\n' + ''.join('- `%s` (%d)\n' % (x, n) for x, n in sec_ad) + '\n'
    a += blok('Alt başlık (Subtitle, ≤30) — karar', d['alt'], n_alt, 30)
    a += 'Seçilmeyen alt başlık seçenekleri:\n' + ''.join('- `%s` (%d)\n' % (x, n) for x, n in sec_alt) + '\n'
    a += blok('Promosyon metni (Promotional Text, ≤170)', d['promo'], n_pr, 170)
    a += blok('Anahtar kelimeler (Keywords, ≤100)', d['anahtar'], n_an, 100, 'virgülden sonra boşluk yok; addaki ve alt başlıktaki sözcükler yinelenmedi')
    a += blok('Açıklama (Description, ≤4000)', as_tam, n_ac, 4000, 'ilk paragraf "devamı" çizgisinin üstünde kalan kancadır; son satır reklam ve satın alma bildirimi (genel kategori kararı)')
    a += blok('Yenilikler (What\'s New) — ilk sürüm örneği', d['yeni'], n_yeni, 170, 'mağaza sınırı 4000; kısa tutuldu')
    io.open(os.path.join(CIKTI, 'appstore_%s.md' % dil), 'w', encoding='utf-8', newline='\n').write(a)
    if dil == 'en-GB':
        continue

    p = '# Google Play — %s (`%s`)\n\n' % (ADLAR[dil], dil)
    p += '> Mischief at Home · Mekansuz Games. Emoji yok, tamamı büyük harf sözcük yok, fiyat/sıralama/"indir" çağrısı yok (denetim: `kontrol_raporu.txt`).\n\n'
    p += blok('Başlık (Title, ≤30) — App Store adıyla aynı', d['ad'], n_ad, 30)
    p += blok('Kısa açıklama (Short description, ≤80)', d['kisa'], n_kisa, 80)
    p += blok('Tam açıklama (Full description, ≤4000)', play_tam, n_pt, 4000, 'App Store açıklaması + Play araması için doğal anahtar kelimeli kapanış paragrafı + reklam ve satın alma bildirimi')
    p += blok('Yenilikler (Release notes, ≤500) — ilk sürüm örneği', d['yeni'], n_yeni, 500)
    io.open(os.path.join(CIKTI, 'play_%s.md' % dil), 'w', encoding='utf-8', newline='\n').write(p)

r = 'KARAKTER VE POLITIKA DENETIMI (python -I _arac/uret.py)\n\n'
r += 'SORUN SAYISI: %d\n' % len(sorun)
r += ''.join('  - ' + s + '\n' for s in sorun) + '\n'
r += '\n'.join(satir) + '\n\nOZET TABLO\n' + '\n'.join(ozet_tablo) + '\n'
io.open(os.path.join(CIKTI, 'kontrol_raporu.txt'), 'w', encoding='utf-8', newline='\n').write(r)
io.open(os.path.join(BURA, 'ozet_tablo.md'), 'w', encoding='utf-8', newline='\n').write('\n'.join(ozet_tablo) + '\n')
io.open(os.path.join(BURA, 'kare_tablosu.md'), 'w', encoding='utf-8', newline='\n').write(
    '| Dil | K1 | K2 | K3 | K4 | K5 | K6 | K7 | K8 |\n|---|---|---|---|---|---|---|---|---|\n' + '\n'.join(kare_satir) + '\n')
print('sorun=%d' % len(sorun))
