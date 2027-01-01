# -*- coding: utf-8 -*-
"""Dünya 2 · Paket 1 · Seviye 41–50 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d2_uret.py 1"""
from d2_ortak import Seviye, Y, G, GIZLI


def s41():
    s = Seviye(41, 'D2_41_SismeYatak', 'EbeveynOdasi', 'A', 'T9',
               'Annenin parfümüne koşuyor: makyaj masasından fıs fıs sıkacak!',
               'Minder şişti: çocuk parfümü unutup mindere zıpladı!', 'd2Parfum')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('KucukDolap', 0.1, 0, 2.2),
          Y('D2_MakyajMasasi', 2.2, 0, 1.55, 90), Y('D2_ParfumSisesi', 2.06, 0.79, 1.55, 0, 'parfum'),
          Y('D2_UykuMaskesi', 0.1, 0.46, 2.15, 20, 'uykuMaskesi'),
          Y('D2_SismeMinder', 0.55, 0, -0.35, 15, 'minder'),
          Y('D2_ElPompasi', 1.15, 0, -0.75, 200, 'pompa', 'olayEsya=minder;etkiKimlik=minder'),
          Y('Kup', -0.3, 0.1, -0.9, 25, 'kup1'), Y('KucukTop', 1.4, 0.06, 0.2, 0, 'top'))
    s.cocuk(-0.9, -1.2, 40)
    s.durum('parfum', 'd2Parfum', hedef='parfum', varinca=2, sureDolunca='parfum', agir=22, istek=('uyku', 'yumusak'),
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'zipla'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True),
                   G('Kirildi', 'parfum', '', 'Kaza', 'kirildi', hemen=True),
                   GIZLI('uykuMaskesi', 'Uyku maskesini taktı: büyükler gibi şekerleme yapıyor!')],
            ipucu=[('pompa', '', 'El pompasına dokun, minderi yeşil çizgiye kadar şişir!')])
    s.durum('zipla', 'd2Minder', hedef='minder', varinca=1, kosar=True, yaklasma=0.45, varisHareketi='Heyecan',
            plan='Kocaman minder! Parfümü bırakıp ona koşuyor!')
    s.kaza('parfum', 'Fıs fıs fıs: oda pembe parfüm bulutuna döndü!', nereye='parfum', iz='Pudra')
    s.kaza('patladi', 'GÜM! Fazla pompaladın: şişme minder patladı!', nereye='minder', iz='PatlakSimit')
    s.kaza('kirildi', 'Parfüm şişesi yere düştü, tuzla buz!', kirilan='parfum', iz='Kirilma')
    return s


def s42():
    s = Seviye(42, 'D2_42_BalkonSepeti', 'Balkon', 'A', 'T10',
               'Balonlu şeker sepeti balkon masasında: çocuk hepsini kapacak!',
               'Kurdele kesildi: sepet balonlarla tentenin altına uçtu!', 'fiyonk')
    s.yer(Y('Masa', 0.35, 0, 0.55), Y('YnSekerSepeti', 0.35, 0.72, 0.55, 0, 'sepet'),
          Y('Sandalye', 0.35, 0, 1.25, 180),
          Y('YnMakas', 2.08, 1.31, 0.1, 90, 'makas', 'mod=Kes;olayEsya=kurdele;olayYer=kesildi;etkiKimlik=sepet'),
          Y('D2_Firilak', -1.5, 0, 1.15, 30, 'firilak'),
          Y('BahceSaksi1', 1.85, 0, 1.3, 0, 'saksi1'), Y('BahceSaksi2', -1.9, 0, -1.2, 0, 'saksi2'),
          Y('KucukTop', -0.6, 0.06, -0.9, 0, 'top'))
    s.cocuk(-1.4, -1.0, 30)
    s.durum('sepet', 'kurabiye', hedef='sepet', varinca=2, sureDolunca='devirdi', agir=20, istek=('ruzgar', 'oyuncak'),
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Basari'),
                   GIZLI('firilak', 'Fırıldağa üflüyor: şeker sepeti unutuldu!')],
            ipucu=[('makas', '', 'Saksı rafındaki makasa dokun, sepeti tutan kurdeleyi kes!')])
    s.kaza('devirdi', 'Sepeti kaptı: çilekler ve şekerler balkona yağdı!', nereye='sepet', iz='Hediye')
    return s


def s43():
    s = Seviye(43, 'D2_43_TatilValizi', 'EbeveynOdasi', 'B', 'T13',
               'Annenin tatil valizi açık: çocuk içine dalıp kıyafet fırlatacak!',
               'Valiz kapandı ve kilitlendi: tatil kıyafetleri yerli yerinde!', 'd2Valiz', tur=2)
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('KucukDolap', 0.1, 0, 2.2),
          Y('Anahtar', 0.1, 0.46, 2.15, 30, 'anahtar'),
          Y('D2_TatilValizi', 0.55, 0, 0.35, -15, 'valiz', 'ac=0;olayEsya=valiz'),
          Y('Gardirop', 2.2, 0, -1.9, 90),
          Y('D2_GunesGozlugu', 1.3, 0, -1.35, 40, 'gozluk'),
          Y('YatakYastigi', -1.2, 0, -0.5, 20, 'yastik'))
    s.cocuk(-1.0, -1.4, 30)
    s.durum('fermuar', 'd2Valiz', hedef='valiz', varinca=2, sureDolunca='corapYagmuru', agir=22, istek=('sapka',),
            gecis=[G('Dokunuldu', 'valiz', 'fermuarKapali', 'Sonraki', 'kilitle'),
                   GIZLI('gozluk', 'Babanın güneş gözlüğünü taktı: tatil pozu veriyor!', )],
            ipucu=[('valiz', '', 'Valize dokun, fermuarı boydan boya çekip kapat.')])
    s.durum('kilitle', 'kilit', hedef='valiz', varinca=2, sureDolunca='geriActi', agir=20,
            plan='Fermuar kapandı ama geri açmaya çalışıyor!', istek=('sapka',),
            gecis=[G('Konuldu', 'anahtar', 'valizKilit', 'Basari'),
                   GIZLI('gozluk', 'Babanın güneş gözlüğünü taktı: tatil pozu veriyor!')],
            ipucu=[('anahtar', 'valizKilit', 'Komodindeki küçük anahtarı valizin kilidine tak.')])
    s.kaza('corapYagmuru', 'Çorap ve şapka yağmuru: yatak odası gardırop patlamasına döndü!', nereye='valiz', iz='Corap')
    s.kaza('geriActi', 'Fermuarı geri açtı: kıyafetler yine her yerde!', nereye='valiz', iz='Bant')
    return s


def s44():
    s = Seviye(44, 'D2_44_KilerRuzgar', 'Banyo', 'A', 'T11',
               'Kilerde musluk açık: çocuk leğende köpük havuzu kuracak!',
               'Su kesildi, rüzgâr çanı çaldı: çocuk çanın sesine bayıldı!', 'kopuk')
    s.kamera(adi=('kam.kiler', 'KİLER · KAM 3'))
    s.yer(Y('D2_KilerRafi', -0.55, 0, 1.25), Y('B2_Sampuan', -0.75, 0.84, 1.22, 0, ''),
          Y('D2_UtuMasasi', 0.75, 0, 1.25),
          Y('D2_RuzgarCani', 0.6, 0.98, 1.25, 0, 'ruzgarCani'),
          Y('B2_SuVanasi', 0.0, 0.22, 1.47, 0, 'vana'),
          Y('B4_Kova', 0.9, 0, 0.35, 0, 'legen'),
          Y('YnKapiHedefi', 0.9, 0.1, 0.35, 0, '', 'olayEsya=legen;olayYer=kopurdu;hava=1;su=0;tuzak=1'),
          Y('YnSacKurutma', -0.9, 0, -0.75, 150, 'sacKurutma'),
          Y('D2_MandalKutu', 0.2, 0, -1.1, 20, 'mandal'))
    s.cocuk(-1.0, -1.1, 45)
    s.durum('kopuk', 'kopuk', hedef='legen', varinca=2, sureDolunca='sel', agir=20, istek=('muzik', 'oyuncak'),
            gecis=[G('Dokunuldu', 'vana', 'kapali', 'Sonraki', 'can'),
                   G('Dokunuldu', 'legen', 'kopurdu', 'Kaza', 'kopurdu', hemen=True),
                   GIZLI('mandal', 'Leğenin kenarına renkli mandallar diziyor!')],
            ipucu=[('vana', '', 'Duvardaki vana çarkına dokunup kiler suyunu kapat.')])
    s.durum('can', 'zil', hedef='legen', varinca=2, sureDolunca='sel', agir=18,
            plan='Su kesildi ama köpük için hâlâ leğende!',
            gecis=[G('Dokunuldu', 'ruzgarCani', 'caldi', 'Sonraki', 'dinle'),
                   G('Dokunuldu', 'legen', 'kopurdu', 'Kaza', 'kopurdu', hemen=True),
                   GIZLI('mandal', 'Leğenin kenarına renkli mandallar diziyor!')],
            ipucu=[('sacKurutma', '', 'Saç kurutma makinesini ütü masasındaki rüzgâr çanına tut.')])
    s.durum('dinle', 'zil', hedef='ruzgarCani', varinca=1, kosar=True, yaklasma=0.6, varisHareketi='Alkis',
            plan='Şıngır şıngır! Çanın sesine koşuyor!')
    s.kaza('sel', 'Yumuşatıcı ve su: kiler köpük seline döndü!', nereye='legen', iz='Kopuk')
    s.kaza('kopurdu', 'Fışşş! Sıcak hava leğene değdi: kiler köpük dağına gömüldü!', nereye='legen', iz='Kopuk')
    return s


def s45():
    s = Seviye(45, 'D2_45_BalkonZili', 'Salon', 'A', 'T15',
               'Babanın maket gemisi sehpada: çocuk onunla deniz savaşı oynayacak!',
               'Kuşlar balkona geldi: çocuk gemiyi bırakıp pencereye koştu!', 'd2Gemi')
    s.ozellik(yeniMekanik=True)
    s.kamera2((4.7, 2.4, -1.3), (6.0, 0.6, 0.4), 'kam.balkon2', 'BALKON · KAM 2')
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('Masa', 0.55, 0, 0.35), Y('D2_MaketGemi', 0.55, 0.72, 0.35, 20, 'gemi'),
          Y('Koltuk', 1.85, 0, 1.0, 90), Y('Ayi', 1.85, 0.36, 0.85, 250, 'ayi'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('D2_KusYemligi', 6.7, 0, 1.0, 0, 'kusYemligi'),
          Y('Sv8BalikYemi', 5.6, 0, 0.1, 30, 'yem'),
          Y('BahceSaksi1', 7.1, 0, -0.6, 0, 'saksi1'))
    s.cocuk(-1.4, -1.2, 40)
    s.durum('gemi', 'd2Gemi', hedef='gemi', varinca=2, sureDolunca='gemi', agir=22, istek=('kus',),
            gecis=[G('Konuldu', 'yem', 'yemlik', 'Sonraki', 'kuslar'),
                   G('Kirildi', 'gemi', '', 'Kaza', 'kirildi', hemen=True),
                   GIZLI('ayi', 'Ayıcıkla kaptan oyunu: gemi rafta kaldı!')],
            ipucu=[('yem', 'yemlik', 'KAM 2 düğmesiyle balkona geç, yemi kuş yemliğine dök.')])
    s.durum('kuslar', 'kalp', hedef='kanepe', varinca=1, kosar=True, yaklasma=0.7, varisHareketi='EtrafaBak',
            plan='Cik cik! Balkondan kuş sesleri geliyor!')
    s.kaza('gemi', 'Fırtınaaa! Maket gemi sehpadan denize, yani halıya düştü!', kirilan='gemi', iz='Kirilma')
    s.kaza('kirildi', 'Maket gemi kırıldı: direkler her yerde!', kirilan='gemi', iz='Kirilma')
    return s


def s46():
    s = Seviye(46, 'D2_46_VidaliRobot', 'CatiGaraj', 'A', 'T12',
               'Çatıda kırmızı boya kutusu açık: çocuk fırçayı kapıp boyayacak!',
               'Robot pilini aldı, yürümeye başladı: çocuk peşine takıldı!', 'd2Boya')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D2_CalismaTezgahi', 0.6, 0, 1.8), Y('D2_MekanikRobot', 0.35, 0.94, 1.75, 180, 'robot', 'olayEsya=robotKapak'),
          Y('Pil', 1.0, 0.94, 1.8, 70, 'pil'),
          Y('D2_BoyaKutusu', -0.9, 0, 0.7, 0, 'boyaKutusu'),
          Y('KucukHali', -0.3, 0, -0.2, 0),
          Y('MuzikKutusu', 1.9, 0, -0.3, 250, 'muzikKutusu'),
          Y('Kup', 1.4, 0.1, 0.6, 15, 'kup1'))
    s.cocuk(1.2, -1.2, 320)
    s.durum('boya', 'd2Boya', hedef='boyaKutusu', varinca=2, sureDolunca='boyaFirtina', agir=22, istek=('oyuncak', 'araba'),
            gecis=[G('Dokunuldu', 'robotKapak', 'vidaAcildi', 'Sonraki', 'pil'),
                   G('Kirildi', 'boyaKutusu', '', 'Kaza', 'kirildi', hemen=True),
                   GIZLI('muzikKutusu', 'Müzik kutusunu kurdu: boyayı unuttu, dans ediyor!')],
            ipucu=[('robot', '', 'Robotun sırtındaki pil kapağına dokun, vidayı sola çevirip sök.')])
    s.durum('pil', 'd2Robot', hedef='boyaKutusu', varinca=2, sureDolunca='boyaFirtina', agir=18,
            plan='Kapak açıldı ama robotun pili yok!',
            gecis=[G('Konuldu', 'pil', 'robotPil', 'Sonraki', 'robotIzle'),
                   G('Kirildi', 'boyaKutusu', '', 'Kaza', 'kirildi', hemen=True),
                   GIZLI('muzikKutusu', 'Müzik kutusunu kurdu: boyayı unuttu, dans ediyor!')],
            ipucu=[('pil', 'robotPil', 'Tezgâhtaki pili robotun pil yerine tak.')])
    s.durum('robotIzle', 'd2Robot', hedef='robot', varinca=1, kosar=True, yaklasma=0.6, varisHareketi='Heyecan',
            plan='Bip bip! Robot uyandı!')
    s.kaza('boyaFirtina', 'Fırçayı salladı: çatı katı kırmızı puantiyeli oldu!', nereye='boyaKutusu', iz='BoyaKovasi')
    s.kaza('kirildi', 'Boya kutusu devrildi: yerde kırmızı göl!', kirilan='boyaKutusu', iz='BoyaKovasi')
    return s


def s47():
    s = Seviye(47, 'D2_47_KurabiyeKoku', 'Mutfak', 'B', 'T14',
               'Masadaki yumurtaya koşuyor: una kırıp pasta yapacak!',
               'Kurabiye kokusu yayıldı: çocuk burnunu kaldırıp masaya oturdu!', 'kurabiye')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('MtfTezgahCekmeceli', 1.95, 0, 0.75, 90),
          Y('D2_KurabiyeTepsi', -1.1, 0.98, 1.85, 0, 'kurabiyeTepsi'),
          Y('D2_MasaVantilator', 1.6, 0, -0.9, 73, 'vantilator'),
          Y('Masa', -0.5, 0, -0.2), Y('Sandalye', -0.5, 0, -0.8, 180),
          Y('D2_Yumurta', -0.5, 0.72, -0.1, 0, 'yumurta'),  # sapma tamamlandı (2026-12-20): vazo yerine yumurtalıkta yumurta
          Y('D2_SoganSepeti', 1.85, 0.9, 1.15, 0, 'sogan'),
          Y('MtfElma', 1.85, 0.93, 0.25, 0, 'elma'))
    s.cocuk(0.8, -1.5, 330)
    s.durum('yumurta', 'kek', hedef='yumurta', varinca=2, sureDolunca='pasta', agir=22, istek=('yiyecek', 'koku'),
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'kokuyaGit'),
                   G('Dokunuldu', 'koku', 'kotuKoku', 'Kaza', 'hapsu', hemen=True),
                   G('Kirildi', 'yumurta', '', 'Kaza', 'kirildi', hemen=True),
                   GIZLI('elma', 'Kıpkırmızı elmayı kemiriyor: pasta unutuldu!')],
            ipucu=[('kurabiyeTepsi', 'vantilatorOnu', 'Ocaktaki sıcak kurabiye tepsisini vantilatörün önüne koy.')])
    s.durum('kokuyaGit', 'kurabiye', hedef='vantilator', varinca=1, kosar=True, yaklasma=0.7, varisHareketi='Sevinc',
            plan='Mmm, kurabiye kokusu! Burnunu izleyip geliyor!')
    s.kaza('pasta', 'Pasta zamanı! Yumurtayı una kırdı, mutfak bembeyaz!', nereye='yumurta', iz='Un')
    s.kaza('hapsu', 'Soğan bulutu! HAPŞUUU: yumurta masadan zıpladı!', nereye='yumurta', iz='Un')
    s.kaza('kirildi', 'Yumurta masadan düştü: şap!', kirilan='yumurta', iz='Kirilma')
    return s


def s48():
    s = Seviye(48, 'D2_48_MakyajFinal', 'EbeveynOdasi', 'A', 'T9',
               'Final! Makyaj çantası, valiz ve gardırop: çocuğun üç planı var!',
               'Üç plan da suya düştü: çocuk robotla oynuyor, oda tertemiz!', 'ruj', tur=2)
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('KucukDolap', 0.1, 0, 2.2),
          Y('D2_MakyajMasasi', 2.2, 0, 1.55, 90), Y('D2_MakyajCantasi', 2.06, 0.79, 1.55, 90, 'makyajCantasi', 'ac=0'),
          Y('D2_TatilValizi', 0.55, 0, 0.45, -15, 'tatilValizi', 'olayEsya=valizDekor'),
          Y('Gardirop', 2.2, 0, -1.9, 90),
          Y('D2_SismeMinder', -0.6, 0, -0.5, 10, 'minder'),
          Y('D2_ElPompasi', -1.3, 0, -0.9, 160, 'pompa', 'olayEsya=minder;etkiKimlik=minder'),
          Y('D2_MekanikRobot', 0.1, 0.46, 2.15, 180, 'robot', 'olayEsya=robotKapak'),
          Y('Pil', 1.5, 0, -1.1, 60, 'pil'),
          Y('D2_GunesGozlugu', -1.9, 0, -0.1, 30, 'gozluk'))
    s.cocuk(0.6, -1.5, 330)
    giz = GIZLI('gozluk', 'Güneş gözlüğünü taktı: aynada kendine poz veriyor!')
    s.durum('makyaj', 'ruj', hedef='makyajCantasi', varinca=2, sureDolunca='pudra', agir=18, istek=('cizim', 'sapka'),
            gecis=[G('Dokunuldu', 'makyajCantasi', 'fermuarKapali', 'Sonraki', 'valiz'), giz],
            ipucu=[('makyajCantasi', '', 'Makyaj çantasının fermuarını kapat.')])
    s.durum('valiz', 'd2Valiz', hedef='tatilValizi', varinca=2, sureDolunca='valizDevrildi', agir=18,
            plan='Çanta kapandı: şimdi valize tırmanacak!',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'gardrop'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True), giz],
            ipucu=[('pompa', '', 'Pompayla şişme minderi şişir: valiz yerine ona zıplasın.')])
    s.durum('gardrop', 'sapka', hedef='kapak_Gardirop_0', varinca=2, sureDolunca='sapkaKulesi', agir=18,
            plan='Minderde zıpladı, şimdi gardıroptaki şapkalara uzanıyor!',
            gecis=[G('Dokunuldu', 'robotKapak', 'vidaAcildi', 'Sonraki', 'robotPil'), giz],
            ipucu=[('robot', '', 'Komodindeki robotun pil kapağının vidasını sök.')])
    s.durum('robotPil', 'd2Robot', hedef='kapak_Gardirop_0', varinca=2, sureDolunca='sapkaKulesi', agir=16,
            plan='Kapak açık: robota pil lazım!',
            gecis=[G('Konuldu', 'pil', 'robotPil', 'Sonraki', 'robotIzle'), giz],
            ipucu=[('pil', 'robotPil', 'Yerdeki pili robota tak.')])
    s.durum('robotIzle', 'd2Robot', hedef='robot', varinca=1, kosar=True, yaklasma=0.7, varisHareketi='Heyecan',
            plan='Robot yürüyor: şapkalar unutuldu!')
    s.kaza('pudra', 'Pof! Pembe pudra patlaması: çocuk pudra şekerine döndü!', nereye='makyajCantasi', iz='Pudra')
    s.kaza('valizDevrildi', 'Valizin üstüne tırmandı: valiz devrildi, kıyafetler saçıldı!', nereye='tatilValizi', iz='Corap')
    s.kaza('patladi', 'GÜM! Şişme minder patladı!', nereye='minder', iz='PatlakSimit')
    s.kaza('sapkaKulesi', 'Şapka kulesi yıkıldı: çocuk şapkaların altında kaldı!', nereye='kapak_Gardirop_0', iz='Bant')
    return s


def s49():
    s = Seviye(49, 'D2_49_SismeHavuz', 'Balkon', 'A', 'T10',
               'Bahçe hortumu çocuğun gözünde: balkonu su basacak!',
               'Havuz şişti, doldu: küçük kaptan ördeğini yüzdürüyor!', 'd2Havuz')
    s.yer(Y('D2_SismeHavuz', -0.4, 0, 0.35, 0, 'havuz', 'olayEsya=havuz;olayYer=doldu'),
          Y('D2_ElPompasi', 0.95, 0, -0.35, 30, 'pompa', 'olayEsya=havuz;etkiKimlik=havuz'),
          Y('YnHortum', 1.35, 0, 1.2, 200, 'hortum'),
          Y('YnKapiHedefi', -0.6, 0.1, 1.5, 0, '', 'olayEsya=kapi;olayYer=sulandi;hava=0;su=1;tuzak=1'),
          Y('BahceSaksi1', 1.9, 0, -1.25, 0, 'saksi1'), Y('BahceSaksi2', -1.9, 0, 1.3, 0, 'saksi2'),
          Y('LastikOrdek', 0.7, 0.08, -0.9, 30, 'ordek'),
          Y('D2_GunesGozlugu', 1.6, 0, -0.4, 10, 'gozluk'))
    s.cocuk(-1.6, -0.3, 60)
    s.durum('hortum', 'b4Hortum', hedef='hortum', varinca=2, sureDolunca='sel', agir=20, istek=('su', 'oyuncak'),
            gecis=[G('Dokunuldu', 'havuz', 'sisirildi', 'Sonraki', 'doldur'),
                   G('Dokunuldu', 'havuz', 'doldu', 'Kaza', 'tasti', hemen=True),
                   G('Dokunuldu', 'kapi', 'sulandi', 'Kaza', 'kapi', hemen=True),
                   G('Dokunuldu', 'havuz', 'patladi', 'Kaza', 'patladi', hemen=True),
                   GIZLI('gozluk', 'Güneş gözlüğüyle şezlong pozu: hortum unutuldu!')],
            ipucu=[('pompa', '', 'Önce pompayla balkondaki mini havuzu şişir.')])
    s.durum('doldur', 'd2Havuz', hedef='hortum', varinca=2, sureDolunca='sel', agir=18,
            plan='Havuz şişti ama bomboş: hortuma koşuyor!',
            gecis=[G('Dokunuldu', 'havuz', 'doldu', 'Sonraki', 'yuz'),
                   G('Dokunuldu', 'kapi', 'sulandi', 'Kaza', 'kapi', hemen=True),
                   GIZLI('gozluk', 'Güneş gözlüğüyle şezlong pozu: hortum unutuldu!')],
            ipucu=[('hortum', '', 'Hortumu tutup suyu şişen havuza doldur.')])
    s.durum('yuz', 'b2Ordek', hedef='havuz', varinca=1, kosar=True, yaklasma=0.65, varisHareketi='Heyecan',
            plan='Havuz doldu! Kaptan iş başında!')
    s.kaza('sel', 'Hortumu kaptı: saksılar, kapı, her yer sırılsıklam!', nereye='hortum', iz='Su')
    s.kaza('tasti', 'Sönük havuza su doldu: balkon göle döndü!', nereye='havuz', iz='Su')
    s.kaza('kapi', 'Su balkon kapısından salona aktı!', nereye='havuz', iz='Su')
    s.kaza('patladi', 'GÜM! Fazla şişen havuz patladı!', nereye='havuz', iz='PatlakSimit')
    return s


def s50():
    s = Seviye(50, 'D2_50_CatiBonus', 'CatiGaraj', 'A', 'T14',
               'Bonus! Çocuk eski divanın üstünden oyuncakları fırlatıyor: hepsini sepetle yakala!',
               'Beşi de sepette: çatı katı tertemiz, çocuk alkışlıyor!', 'yildiz', ozel=2)
    s.yer(Y('Yatak', 1.38, 0, 1.3),
          Y('KucukTop', 1.3, 0.43, 1.42, 0, 'top', kilitli=True), Y('LastikOrdek', 1.4, 0.41, 1.02, 30, 'ordek', kilitli=True),
          Y('Vazo', 1.05, 0.37, 1.57, 0, 'vazo', kilitli=True), Y('MuzikKutusu', 1.35, 0.37, 1.77, 200, 'muzikKutusu', kilitli=True),
          Y('Ayi', 1.0, 0.37, 1.92, 200, 'ayi', kilitli=True),
          Y('YnHasirSepet', -0.4, 0, 0.3, 0, 'sepet', 'atilacaklar=top,ordek,vazo,muzikKutusu,ayi;x=-1.4,0.6;z=-0.6,1.5'),
          Y('D2_CalismaTezgahi', -1.2, 0, 1.85))
    s.cocuk(1.05, 1.17, 200, y=0.37, sabit=True)
    s.durum('yagmur', 'yildiz', varinca=0,
            gecis=[G('Dokunuldu', 'sepet', 'hepsiTutuldu', 'Basari', hareket='Alkis'),
                   G('Dokunuldu', '', 'dustu', 'Kaza', 'dustu', hemen=True)],
            ipucu=[('sepet', '', 'Hasır sepeti parmağınla kaydır, fırlatılan beş oyuncağı havada yakala!')])
    s.kaza('dustu', 'Çat! Oyuncak yere düştü, babanın eski vazosu kırıldı!', iz='Kitap')
    return s


SEVIYELER = [s41, s42, s43, s44, s45, s46, s47, s48, s49, s50]
