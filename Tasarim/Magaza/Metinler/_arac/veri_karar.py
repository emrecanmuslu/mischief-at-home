# -*- coding: utf-8 -*-
# Kullanici kararlari (2026-12-22, ad_arastirma.md B onerisi) veri_a/veri_b uzerine uygulanir.
# - ad, alt baslik, anahtar sozcukler rapordaki gibi
# - anahtar sozcuklerde cocuk/bebek/anne/baba ve karsiliklari yok
# - en-GB: ikinci Ingilizce anahtar sozcuk alani
import copy

K = {
'tr': dict(ad='Mischief at Home: Zeka Oyunu', alt='Komik bulmaca: yaramazı durdur',
    ad_sec=['Mischief at Home: Yaramaz Ev', 'Mischief at Home'], alt_sec=['Komik zeka ve bulmaca oyunu', 'Yaramazlığı durdur, evi kurtar'],
    anahtar='mantık,beyin,akıl,bilmece,fizik,kaçış,odası,yaramaz,şaka,eğlenceli,test,ev,dekorasyon,internetsiz',
    kisa='Komik zeka oyunu ve fizik bulmacaları: yaramazın planını boz, evini döşe!'),
'en': dict(ad='Mischief at Home: Brain Puzzle', alt='Funny & tricky: stop the kid!',
    ad_sec=['Mischief at Home: Cozy Puzzle', 'Mischief at Home'], alt_sec=['Tricky teasers & funny riddles', 'Outsmart the kid, save the day'],
    anahtar='teaser,riddle,logic,physics,cozy,iq,test,mind,escape,room,prank,3d,decor,house,cat,family,offline',
    kisa='Funny brain teasers & tricky physics puzzles: outsmart a tiny troublemaker!',
    play_ek='If you enjoy brain teasers, tricky puzzles, logic riddles and escape room style mysteries, this brain puzzle is for you: a cozy physics puzzle with home decor on the side, and you can play offline.'),
'de': dict(ad='Mischief at Home: Denkspiel', alt='Knifflige Rätsel, Logik & Spaß',
    ad_sec=['Mischief at Home: Rätselspiel', 'Mischief at Home'], alt_sec=['Knobeln, lachen, Chaos stoppen', 'Witzige Denkspiele & Deko'],
    anahtar='knobeln,gehirnjogging,logikrätsel,physik,escape,lustig,offline,knobelspiel,streich,deko,katze,iq'),
'fr': dict(ad='Mischief at Home: Casse-tête', alt='Énigmes et jeu de réflexion',
    ad_sec=['Mischief at Home', 'Mischief at Home: Bêtises'], alt_sec=['Énigmes drôles à la maison', 'Logique, humour et déco cosy'],
    anahtar='logique,cerveau,physique,évasion,drôle,maison,déco,hors,ligne,bêtise,farce,chat,astuce,famille,iq'),
'es': dict(ad='Mischief at Home: Acertijos', alt='Juego de ingenio y lógica',
    ad_sec=['Mischief at Home: Travesuras', 'Mischief at Home'], alt_sec=['Juego de ingenio y acertijos', 'Lógica, humor y decoración'],
    anahtar='mentales,rompecabezas,física,escape,divertido,casa,decoración,sin,internet,broma,gato,puzzle,iq',
    kisa='Adelántate a un pequeño travieso en 120 acertijos 3D llenos de humor en casa.'),
'pt-BR': dict(ad='Mischief at Home: Enigmas', alt='Jogo de lógica e raciocínio',
    ad_sec=['Mischief at Home: Travessuras', 'Mischief at Home'], alt_sec=['Quebra-cabeça e desafio mental', 'Enigmas divertidos em casa'],
    anahtar='quebra,cabeça,desafio,física,fuga,engraçado,casa,decoração,offline,cérebro,pegadinha,gato,mental,iq',
    kisa='Passe a perna em um pequeno levado em 120 enigmas 3D cheios de humor em casa.'),
'id': dict(ad='Mischief at Home: Asah Otak', alt='Teka-teki lucu, game offline',
    ad_sec=['Mischief at Home: Teka-Teki', 'Mischief at Home'], alt_sec=['Game asah otak lucu di rumah', 'Puzzle logika si usil'],
    anahtar='logika,puzzle,fisika,kabur,rumah,dekorasi,kocak,tebak,jahil,usil,kucing,santai,keluarga,nakal,iq,tes',
    kisa='Akali si usil di 120 teka-teki 3D lucu di seluruh rumah. Bisa main offline.'),
'ru': dict(ad='Mischief at Home: Головоломка', alt='Загадки на логику и квесты',
    ad_sec=['Mischief at Home', 'Mischief at Home: Шалости'], alt_sec=['Весёлые загадки на логику', 'Шалости, логика и уютный дом'],
    anahtar='без,интернета,физика,побег,смешные,дом,дизайн,iq,шалость,семья,игра,ум,мозг,пазл,кот,розыгрыш,тест'),
'ja': dict(ad='Mischief at Home: いたずら謎解き', alt='ひらめき脳トレパズル',
    ad_sec=['Mischief at Home いたずらパズル', 'Mischief at Home'], alt_sec=['ひらめき脳トレ脱出パズル', 'ひらめき脳トレと模様替え'],
    anahtar='脱出,物理,暇つぶし,おうち,模様替え,オフライン,頭脳,ロジック,ねこ,インテリア,面白い,クイズ,IQ,箱庭,かわいい,ドッキリ,脳活,3D,癒し,家族,推理,ミニゲーム,ほのぼの'),
'ko': dict(ad='Mischief at Home: 두뇌 퍼즐', alt='방탈출 넌센스 두뇌 게임',
    ad_sec=['Mischief at Home: 장난꾸러기 퍼즐', 'Mischief at Home'], alt_sec=['넌센스 두뇌 게임과 집 꾸미기', '웃긴 방탈출 두뇌 게임'],
    anahtar='킬링타임,집꾸미기,물리,오프라인,추리,논리,브레인,힐링,고양이,인테리어,수수께끼,웃긴,몰래카메라,캐주얼,3D,스토리,트릭,가구,일상,가족,미니게임,코믹,심리'),
'zh-Hans': dict(ad='Mischief at Home: 烧脑解谜', alt='脑洞大开的趣味小游戏',
    ad_sec=['Mischief at Home: 调皮之家', 'Mischief at Home'], alt_sec=['阻止捣蛋的趣味解谜', '趣味解谜与温馨装扮'],
    anahtar='密室,逃脱,物理,装修,智力,逻辑,推理,猫咪,布置,休闲,搞笑,治愈,单机,脑力,机关,恶作剧,整蛊,3D,闯关,小屋,家居,找东西,家庭,动脑,解压,轻松,找茬'),
}

# Aciklama govdesinde ad ekine uyum icin kucuk duzeltmeler (eski, yeni)
DEGIS = {
'tr': [('zekâ', 'zeka'), ('Zekâ', 'Zeka')],
'en': [('is a cozy 3D brain teaser about', 'is a cozy 3D brain puzzle about')],
'de': [('ist ein gemütliches 3D-Rätselspiel über', 'ist ein gemütliches 3D-Denkspiel voller kniffliger Rätsel über')],
'zh-Hans': [('是一款温馨的 3D 益智解谜游戏', '是一款温馨的 3D 烧脑解谜游戏'), ('如果你喜欢益智游戏、逻辑解谜', '如果你喜欢烧脑解谜、逻辑推理')],
}

KARE = {
'tr': {5: '3 dünya, 120 zeka bulmacası'},
'en': {3: 'Tricky one: hide the evidence', 5: '3 worlds, 120 brain puzzles'},
}

def uygula(D):
    for dil, k in K.items():
        D[dil].update(k)
    for dil, liste in DEGIS.items():
        for alan in ('aciklama', 'play_ek', 'promo', 'yeni'):
            for eski, yeni in liste:
                D[dil][alan] = D[dil][alan].replace(eski, yeni)
    for dil, k in KARE.items():
        for i, v in k.items():
            D[dil]['kare'][i] = v
    # en-GB: en-US'tan kopya, Birlesik Krallik yazimi, ayri alt baslik ve anahtar sozcuk alani
    gb = copy.deepcopy(D['en'])
    for alan in ('aciklama', 'promo', 'yeni', 'beyan'):
        for eski, yeni in (("Mom's", "Mum's"), ('Mom ', 'Mum '), ('cozy', 'cosy'), ('favorites', 'favourites')):
            gb[alan] = gb[alan].replace(eski, yeni)
    gb['alt'] = 'Tricky teasers & funny riddles'
    gb['alt_sec'] = ['Funny & tricky: stop the kid!']
    gb['ad_sec'] = ['Mischief at Home']
    gb['anahtar'] = 'logic,physics,cozy,cosy,iq,test,mind,escape,room,prank,3d,decor,house,cat,family,offline,story,quest'
    D['en-GB'] = gb
    return D
