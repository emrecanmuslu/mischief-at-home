# -*- coding: utf-8 -*-
"""Dünya 3 · Paket 6 · Seviye 91–100 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d3_uret.py 6"""
from d3_ortak import Seviye, Y, G, GIZLI, KAM2

D = 0.04  # veranda güvertesi


def s91():
    s = Seviye(91, 'D3_91_KumbaraLabirent', 'MisafirOda', 'B', 'T20',
               'Bahçe kapısının anahtarı şeffaf kumbaranın içinde: çocuk kumbarayı yere çalıp kıracak!',
               'Anahtar labirentten çıktı, kapı kilitlendi: kumbara sapasağlam, çocuk küplerle oynuyor!', 'd3Kumbara')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D3_Ranza', -1.45, 0, 0.55, 0),
          Y('KucukDolap', 0.75, 0, 1.75), Y('D3_Kumbara', 0.75, 0.46, 1.72, 0, 'kumbara', 'tohum=2;cikar=anahtar'),
          Y('Anahtar', 0.75, 0.5, 1.72, 30, 'anahtar'),
          Y('B3_KapiKilidi', -0.2, 0.9, 1.97),
          Y('Kup', 1.4, 0.1, -0.6, 25, 'kup'), Y('OvalHali', 0.3, 0, -0.2))
    s.cocuk(-0.2, -1.3, 40)
    giz = GIZLI('kup', 'Küpü verdin: kumbarayı unutup küplerden kule dikiyor!')
    s.durum('kumbara', 'd3Kumbara', hedef='kumbara', varinca=2, sureDolunca='kirdi', agir=24, istek=('kutu', 'oyuncak'),
            gecis=[G('Dokunuldu', 'kumbara', 'labirentBitti', 'Sonraki', 'kilit'), giz],
            ipucu=[('kumbara', '', 'Kumbaraya dokun; telefonu eğerek ya da parmağını kaydırarak anahtarı labirentten deliğe düşür!')])
    s.durum('kilit', 'kapi', hedef='anahtar', varinca=2, sureDolunca='kacti', agir=18,
            plan='Anahtar çıktı! Kapıp bahçeye kaçacak!',
            gecis=[G('Dokunuldu', 'kapiKilidi', 'kapali', 'Sonraki', 'oyna'), giz],
            ipucu=[('anahtar', 'kapiKilidi', 'Anahtarı kapının kilidine tak.')])
    s.durum('oyna', 'kalp', hedef='kup', varinca=1, yaklasma=0.5, varisHareketi='Heyecan',
            plan='Kapı kilitli! Küplerine dönüyor.')
    s.kaza('kirdi', 'Kumbarayı yere çaldı: şangır! Bozuk para yağmuru, anahtar halının altına!', nereye='kumbara', iz='Kirilma', tetik='kumbara')
    s.kaza('kacti', 'Anahtarı kaptı: pijamayla bahçeye, oradan kumsala!', nereye='anahtar', iz='Kirilma')
    return s


def s92():
    s = Seviye(92, 'D3_92_DortHediye', 'YazlikSalon', 'A', 'T18',
               'Büyükannenin dört hediye kutusu: çocuk hepsini yırtıp açacak! Sandığın anahtarı birinin içinde.',
               'Dedektör bip etti, anahtar bulundu, sandık açıldı: hediyeler güvende!', 'd3Palyaco')
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('D3_PorselenVitrin', 1.35, 0, 2.18),
          Y('D3_YayliPalyaco', -1.2, 0, 0.6, 20, 'kutu1'),
          Y('D3_YayliPalyaco', 0.1, 0, 1.0, 340, 'kutu2'),
          Y('D3_YayliPalyaco', 1.3, 0, 0.4, 30, 'kutu3', 'hedef=1;icindeki=anahtar'),
          Y('D3_YayliPalyaco', 0.6, 0, -0.9, 10, 'kutu4'),
          Y('Anahtar', 1.3, 0.1, 0.4, 30, 'anahtar'),
          Y('OyuncakKutusu', -1.7, 0, 1.0, 90, 'oyuncakKutusu'),
          Y('D3_Dedektor', -1.3, 0, -0.7, 30, 'dedektor'),
          Y('MuzikKutusu', -0.6, 0.35, 1.75, 200, 'muzikKutusu'))
    s.cocuk(-0.4, -1.5, 40)
    giz = GIZLI('muzikKutusu', 'Müzik kutusunu verdin: hediyeleri unutup valse başladı!')
    s.durum('kutular', 'kutu_hediyeGovde', hedef='kutu2', varinca=2, sureDolunca='yirtti', agir=22, istek=('muzik',),
            gecis=[G('Dokunuldu', 'kutu3', 'bulundu', 'Sonraki', 'sandik'), giz],
            ipucu=[('dedektor', '', 'Dedektörü dört kutunun üstünde gezdir; en hızlı bip sesi gelen kutuya dokun!')])
    s.durum('sandik', 'sandik', hedef='kutu2', varinca=2, sureDolunca='yirtti', agir=18,
            plan='Anahtar bulundu ama çocuk hâlâ kutuları yırtmak istiyor!',
            gecis=[G('Dokunuldu', 'oyuncakKutusu', 'acik', 'Sonraki', 'hediye'), giz],
            ipucu=[('anahtar', 'sandikKilit', 'Anahtarı oyuncak sandığının kilidine tak: hediyeler sandıktan çıksın.')])
    s.durum('hediye', 'kalp', hedef='oyuncakKutusu', varinca=1, kosar=True, yaklasma=0.6, varisHareketi='Heyecan',
            plan='Sandık açıldı! Hediyesine koşuyor.')
    s.kaza('yirtti', 'Kutuları yırttı: BOİNG BOİNG! Palyaçolar fırladı, hediye kâğıtları her yerde!', nereye='kutu2', iz='YosunYengec', tetik='kutu2')
    return s


def s93():
    s = Seviye(93, 'D3_93_BorekVeranda', 'BuyukMutfak', 'B', 'T19',
               'Sıcak börek tepsisi masanın kenarında sallanıyor: çocuk tepsiyi çekip devirecek!',
               'Tepsi dengede, verandadan kurabiye kokusu: çocuk burnunu havaya dikip bekliyor!', 'd2Kurabiye')
    s.kamera2(*KAM2, 'kam.veranda2', 'VERANDA · KAM 2')
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('Masa', 0.5, 0, 0.2), Y('D3_FincanKulesi', 0.5, 0.72, 0.2, 0, 'tepsi', 'sure=3.5;salinim=1.1'),
          Y('MtfKurabiye', -0.1, 0.95, 2.0, 0, 'kurabiye'),
          Y('Kedi', 1.5, 0.01, -1.2, 300, 'kedi'))
    s.yanOda('veranda')
    s.yer(Y('D2_MasaVantilator', 6.4, 0, 0.9, 38, 'vantilator', 'iyi=kurabiyeTepsi'),
          Y('D2_KurabiyeTepsi', 5.5, 0, -0.3, 0, 'kurabiyeTepsi'))
    s.cocuk(-1.0, -1.2, 40)
    giz = GIZLI('kurabiye', 'Kurabiyeyi verdin: börek tepsisini unutup kıtır kıtır!')
    s.durum('tepsi', 'd3FincanKulesi', hedef='tepsi', varinca=2, sureDolunca='devrildi', agir=22, istek=('yiyecek',),
            gecis=[G('Dokunuldu', 'tepsi', 'dengelendi', 'Sonraki', 'koku'),
                   G('Dokunuldu', 'tepsi', 'devrildi', 'Kaza', 'devrildi', hemen=True), giz],
            ipucu=[('tepsi', '', 'Sallanan börek tepsisine dokun, eğerek ya da kaydırarak yeşil ortada tut!')])
    s.durum('koku', 'kek', hedef='tepsi', varinca=2, sureDolunca='devrildi', agir=18,
            plan='Tepsi dengede ama çocuk hâlâ böreğe uzanıyor!',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'bekle'), giz],
            ipucu=[('kurabiyeTepsi', 'vantilatorOnu', 'KAM 2 ile verandaya geç, kurabiye tepsisini vantilatörün önüne koy: koku mutfağa gelsin.')])
    s.durum('bekle', 'kalp', hedef='masa', varinca=1, yaklasma=0.7, varisHareketi='Dusun',
            plan='Mmm, kurabiye kokusu! Böreği bırakıp kokunun peşinde.')
    s.kaza('devrildi', 'Tepsi devrildi: sıcak börekler kedinin kucağına!', nereye='tepsi', iz='Fincan', tetik='tepsi')
    return s


def s94():
    s = Seviye(94, 'D3_94_KumKalesi', 'PlajAvlu', 'B', 'T23',
               'Ters gün! Büyükanneye kum kalesi yapıyor: kalenin deniz kabuğu kumda kayıp, kovası kupkuru!',
               'Kabuk kalenin tepesinde, kova su dolu: büyükanne kaleye bayıldı!', 'd3Kova', ozel=1)
    s.yer(Y('BahceKumHavuzu', -0.5, 0, 0.4, 0),
          Y('D3_KumTepecigi', -1.6, 0, -1.0, 0, 'tepe1'),
          Y('D3_KumTepecigi', 0.2, 0, -1.6, 50, 'tepe2', 'hedef=1;icindeki=kabuk'),
          Y('D3_KumTepecigi', 0.4, 0, 1.6, 100, 'tepe3'),
          Y('D3_DenizKabugu', 0.2, 0.05, -1.6, 0, 'kabuk'),
          Y('D3_Dedektor', -1.6, 0, 0.6, 30, 'dedektor'),
          Y('YnHortum', -1.2, 0, 1.8, 110, 'hortum'),
          Y('BahceKova', 0.75, 0, 0.2, 0, 'kova'),
          Y('YnKapiHedefi', 0.75, 0.15, 0.2, 0, '', 'olayEsya=kova;olayYer=doldu;hava=0;su=1;tuzak=0'),
          Y('YnKapiHedefi', -0.5, 0.2, 0.4, 0, '', 'olayEsya=kale;olayYer=sulandi;hava=0;su=1;tuzak=1'),
          Y('D2_SismeMinder', -1.1, 0, -0.2, 30, 'minder'),
          Y('D2_ElPompasi', -0.9, 0, -0.95, 160, 'pompa', 'olayEsya=minder;etkiKimlik=minder'))
    s.cocuk(0.1, -0.5, 300)
    giz = G('Dokunuldu', 'minder', 'sisirildi', 'Basari', hareket='Git:minder+Alkis', gizli=True, bitis='Simidi şişirdin: kalenin hendeği oldu, büyükanne alkışlıyor!', bitisAnahtar='simit')
    s.durum('kabuk', 'd3DenizKabugu', hedef='tepe3', varinca=2, sureDolunca='yikildi', agir=22, istek=('su',),
            gecis=[G('Konuldu', 'kabuk', 'kum', 'Sonraki', 'su'), giz],
            ipucu=[('dedektor', '', 'Dedektörü kum tepeciklerinde gezdir, kayıp deniz kabuğunu bul.'),
                   ('kabuk', 'kum', 'Deniz kabuğunu kum kalesinin tepesine koy.')])
    s.durum('su', 'd3Kova', hedef='kova', varinca=2, sureDolunca='kuru', agir=18,
            plan='Kale süslendi! Şimdi kovaya su lazım.',
            gecis=[G('Dokunuldu', 'kova', 'doldu', 'Sonraki', 'ver'),
                   G('Dokunuldu', 'kale', 'sulandi', 'Kaza', 'corba', hemen=True), giz],
            ipucu=[('hortum', '', 'Hortumu kovaya tut, kovayı suyla doldur. Kaleye tutma!')])
    s.durum('ver', 'd3Kova', hedef='kova', varinca=2, sureDolunca='kuru', agir=16,
            plan='Kova dolu! Çocuğa ver, kaleyi ıslatsın.',
            gecis=[G('Konuldu', 'kova', 'cocuk', 'Sonraki', 'islat', alir=True), giz],
            ipucu=[('kova', 'cocuk', 'Dolu kovayı çocuğa ver.')])
    # gece denetimi 2026-12-27: kovayı alıp kaleye gider, kaleyi gerçekten ıslatır (eskiden kovayı alınca hemen bitiyordu)
    s.durum('islat', 'd3Kova', hedef='kum', varinca=1, yaklasma=0.55, varisHareketi='Sula',
            plan='Kova elinde! Kaleyi ıslatmaya gidiyor.', gecis=[giz])
    s.kaza('yikildi', 'Kabuğu bulamadı, kaleyi yeniden kazdı: kale yıkıldı, ağlıyor!', nereye='tepe3', iz='KumKovasi')
    s.kaza('kuru', 'Kuru kumla kule dikti: kale un ufak oldu!', nereye='kova', iz='KumKovasi')
    s.kaza('corba', 'Hortumu kaleye tuttun: kum kalesi kum çorbasına döndü!', iz='KumKovasi')
    return s


def s95():
    s = Seviye(95, 'D3_95_HamurPanik', 'BuyukMutfak', 'A', 'T19',
               'Delilleri karart! Her yer hamur kırıntısı, camda reçelli el izi, yüzü reçel: büyükanne 34 saniyede burada!',
               'Yerler süpürüldü, yüz silindi, cam parlıyor: büyükanne "Ne uslu torun!" dedi!', 'un')
    s.anne(34, 2.15, -1.72)  # A4 zorluk 2026-12-22: 26 → 34
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('MtfTezgahCekmeceli', 1.95, 0, 0.75, 90),
          Y('D2_BuharliCam', -0.1, 1.12, 2.22, 0, 'pencereCami', 'olayEsya=pencereCami'),
          Y('Masa', -0.5, 0, -0.4), Y('YnPecete', -0.4, 0.73, -0.35, 20, 'pecete'),
          Y('MtfUnPaketi', -0.7, 0.73, -0.25, 0),
          Y('YnKirinti', 0.5, 0, 0.9, 0, 'kirinti1'), Y('YnKirinti', -0.1, 0, 0.6, 50, 'kirinti2'),
          Y('YnKirinti', 0.8, 0, -0.3, 100, 'kirinti3'), Y('YnKirinti', 0.2, 0, -1.2, 150, 'kirinti4'),
          Y('YnRobotSupurge', 1.6, 0, -1.6, 315, 'supurge'),
          Y('YnYuzSilme', 0, 0, 0),
          Y('D2_Kosul', 0, 0, 0, 0, 'kosul', 'kosullar=Dokunuldu supurge temizledi|Dokunuldu yuz silindi|Dokunuldu pencereCami buharSilindi'),
          Y('Kedi', -1.6, 0.01, -0.6, 60, 'kedi'))
    s.cocuk(-1.1, 0.6, 120)
    kz = [G('Dokunuldu', 'kosul', 'tamam', 'Basari'), G('Dokunuldu', 'supurge', 'carpti', 'Kaza', 'carpti', hemen=True),
          G('Dokunuldu', 'supurge', 'kaptanKedi', 'Basari', gizli=True,
            bitis='Kedi süpürgenin kaptanı oldu: büyükanne kahkahadan delilleri görmedi!')]
    s.durum('panik', 'un', istek=('pecete',), anneKaza='anneGordu',
            gecis=[G('Konuldu', 'pecete', 'cocuk', 'Sonraki', 'silYuz', alir=True)] + kz,
            ipucu=[('supurge', '', 'Robot süpürgeye dokun, yerdeki hamur kırıntılarını süpür.'),
                   ('pencereCami', '', 'Dolabın üstündeki camdaki reçelli el izini parmağınla sil.'),
                   ('pecete', 'cocuk', 'Masadaki peçeteyi çocuğa ver, reçelli yüzünü sil.')])
    s.durum('silYuz', 'un', anneKaza='anneGordu', plan='Peçeteyi aldı: reçelli yüzünü sil!',
            gecis=[G('Dokunuldu', 'yuz', 'silindi', 'Sonraki', 'son')] + kz,
            ipucu=[('yuz', '', 'Açılan pencerede çocuğun reçelli yüzünü parmağınla sil.')])
    s.durum('son', 'un', anneKaza='anneGordu', plan='Yüz tertemiz! Kalan delilleri kaldır.',
            gecis=kz,
            ipucu=[('supurge', '', 'Robot süpürgeye dokun, yerdeki hamur kırıntılarını süpür.'),
                   ('pencereCami', '', 'Dolabın üstündeki camdaki reçelli el izini parmağınla sil.')])
    s.kaza('anneGordu', 'Büyükanne kapıda: hamur her yerde, camda el izi… "Bu ne hâl?"', iz='Un')
    s.kaza('carpti', 'Bam! Süpürge çocuğa çarptı: un bulutu tavana!', nereye='supurge', iz='Un')
    return s


def s96():
    s = Seviye(96, 'D3_96_CaySaatiFinal', 'YazlikSalon', 'B', 'T18',
               'Final! Çay saati: kurabiye kulesi sallanıyor, yün sepeti açık, çocuk gramofona tırmanacak!',
               'Kule dengede, kedi ışıkta, gramofonda ninni: büyükannenin çay saati kusursuz!', 'd3FincanKulesi', tur=2)
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.0),
          Y('Masa', -0.5, 0, -0.3), Y('D3_FincanKulesi', -0.5, 0.72, -0.3, 0, 'fincanKulesi', 'sure=3.5;salinim=1.2'),
          Y('D3_ElAynasi', 0.35, 0, 1.25, 0, 'ayna', 'dogru=2;tuzak=-1'),
          Y('CamasirSepeti', 1.9, 0, -0.6), Y('Yumak', 1.85, 0.3, -0.6, 0, 'yumak', kilitli=True),
          Y('KucukDolap', 1.9, 0, 1.0), Y('D3_Gramofon', 1.9, 0.46, 1.0, 90, 'radyo', 'hedef=0.3;gizli=0.85;tuzak=0.6'),
          Y('Kedi', -1.4, 0.01, 0.8, 60, 'kedi'),
          Y('KucukTop', -1.6, 0.06, -1.2, 0, 'top'))
    s.cocuk(0.2, -1.5, 20)
    giz = GIZLI('top', 'Topu verdin: çay saati top oyununa döndü, büyükanne de katıldı!')
    s.durum('kule', 'd3FincanKulesi', hedef='fincanKulesi', varinca=2, sureDolunca='devrildi', agir=18, istek=('kedi',),
            gecis=[G('Dokunuldu', 'fincanKulesi', 'dengelendi', 'Sonraki', 'yun'),
                   G('Dokunuldu', 'fincanKulesi', 'devrildi', 'Kaza', 'devrildi', hemen=True), giz],
            ipucu=[('fincanKulesi', '', 'Kurabiye kulesine dokun, yeşil ortada dengede tut.')])
    s.durum('yun', 'yumak', hedef='yumak', varinca=2, sureDolunca='yun', agir=14,  # A4: final tepesi 16 → 14
            plan='Kule dengede! Şimdi yün sepetine gidiyor.',
            gecis=[G('Dokunuldu', 'ayna', 'yansidi', 'Sonraki', 'radyo'),
                   G('Dokunuldu', 'ayna', 'yanlisAci', 'Kaza', 'kamasti', hemen=True), giz],
            ipucu=[('ayna', '', 'Aynayı çevir: ışık halıya düşsün, kedi peşine takılsın.')])
    s.durum('radyo', 'muzik', gecisTepkisi='Git:IsikLekesi', hedef='radyo', varinca=2, sureDolunca='gramofon', agir=10,  # A4: final tepesi 14 → 10
            plan='Kediyle ışık kovaladı, şimdi gramofona tırmanacak!',
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Sonraki', 'son'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True),
                   G('Dokunuldu', 'radyo', 'gizliFrekans', 'Basari', hareket='Dans', gizli=True, bitis='Vals plağı! Büyükanneyle çocuk salonda vals yapıyor!', bitisAnahtar='vals')],
            ipucu=[('radyo', '', 'Gramofonda ninni plağını yakala: dalgaları üst üste oturt.')])
    s.durum('son', 'ay', hedef='kanepe', varinca=1, yaklasma=0.6, varisHareketi='Yat',
            plan='Ninni çalıyor… Kanepede esniyor.')
    s.kaza('devrildi', 'Kurabiye kulesi devrildi: fincanlar halıda, kurabiyeler kedide!', nereye='fincanKulesi', iz='Fincan', tetik='fincanKulesi')
    s.kaza('yun', 'Yün sepetini boşalttı: salon rengârenk yumak denizi!', nereye='yumak', iz='Fincan')
    s.kaza('kamasti', 'Işık gözüne geldi: çocuk sendeledi, çay tepsisi devrildi!', nereye='ayna', iz='Fincan')
    s.kaza('gramofon', 'Gramofonun üstüne tırmandı: dolap sallandı, fincanlar tangır tungur!', nereye='radyo', iz='Fincan')
    s.kaza('cizirti', 'Rock plağı son ses: fincanlar tıngırdadı, biri yere!', nereye='radyo', iz='Fincan')
    return s


def s97():
    s = Seviye(97, 'D3_97_TavsanGolge', 'MisafirOda', 'A', 'T20',
               'Öğle uykusu yerine duvar saatini sökmek için dolaba tırmanacak!',
               'Duvarda dev tavşan gölgesi: çocuk tavşanla konuşa konuşa uyuyakaldı!', 'd3Tavsan')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D3_Ranza', -1.45, 0, 0.3, 0),
          Y('D3_GolgeLambasi', 0.55, 0, 0.68, 180, 'golgeLambasi'),
          Y('Sv8DuvarSaati', 1.4, 1.5, 1.97, 0),
          Y('KucukDolap', 1.4, 0, 1.75),
          Y('D3_PelusTavsan', -0.3, 0, -1.1, 30, 'tavsan'),
          Y('BahceSaksi2', 1.5, 0, -1.2, 0, 'kaktus'),
          Y('D3_PelusBalina', -1.4, 0.55, 0.6, 60, 'balina'),
          Y('D3_OyuncakDinozor', 1.0, 0, -0.3, 210, 'dinozor'))  # sapma tamamlandı (2026-12-20): şapkalı dinozor gizlisi
    s.cocuk(0.2, -1.4, 20)
    s.durum('saat', 'b5Saat', hedef='saat', varinca=2, sureDolunca='saat', agir=24, istek=('oyuncakHayvan',),
            gecis=[G('Konuldu', 'dinozor', 'lambaOnu', 'Basari', gizli=True, bitisAnahtar='dinozor',
                     bitis='Şapkalı dev dinozor duvarda selam verdi: çocuk kahkahalarla ranzaya kıvrıldı!'),
                   G('Dokunuldu', 'golgeLambasi', 'golgeAcik', 'Sonraki', 'uyku'),
                   G('Dokunuldu', 'golgeLambasi', 'kotuGolge', 'Kaza', 'diken', hemen=True)],
            ipucu=[('tavsan', 'lambaOnu', 'Peluş tavşanı lambanın önüne koy: duvarda dev tavşan gölgesi açılsın!')])
    s.durum('uyku', 'ay', hedef='tavsan', varinca=1, yaklasma=0.6, varisHareketi='Dusun',
            plan='Dev tavşan! Gölgeye bakarak ranzaya kıvrılıyor.')
    s.kaza('saat', 'Dolaba tırmanıp saati söktü: zemberekler, dişliler her yerde!', nereye='saat', iz='Ter', tetik='saat')
    s.kaza('diken', 'Kaktüsün gölgesi dev bir canavar oldu: çocuk korkup yastık savaşı başlattı!', iz='Ter')
    return s


def s98():
    s = Seviye(98, 'D3_98_PlajCantasi', 'YazlikAntre', 'A', 'T21',
               'Tek başına plaja kaçacak: kedi kapının anahtarını az önce bir yere sakladı!',
               'Kapı kilitli, çanta kapalı: çocuk halıda yüzme dersi veriyor!', 'd3Sapka')
    s.yer(Y('KrdKonsol', 0.94, 0, 1.75, 90), Y('KrdPortmanto', 1.2, 0, -0.55, 90),
          Y('YnSariCizme', 0.85, 0, -1.5, 200, 'cizme'),
          Y('KrdSirtCantasi', -0.75, 0, 1.1, 160, 'sirtCantasi'),
          Y('KrdAyakkabiKutusu', -0.75, 0, -0.6, 170, 'ayakkabiKutusu'),
          Y('Anahtar', -0.75, 0.05, -0.6, 30, 'anahtar', kilitli=True),  # 2026-12-31: kedi ağzıyla ayakkabı kutusuna bıraktı
          Y('Kedi', -0.4, 0.01, -1.9, 60, 'kedi'),
          Y('YnKayit18', 0, 0, 0, 0, '', 'kedi=kedi;esya=anahtar;sakli=ayakkabiKutusu;eylem=birak;sahte=cizme,sirtCantasi;eski=0.65,0.01,0.35;geldi=-0.4,0.01,-1.9;gitti=-1.0,0.01,-2.6'),
          Y('B3_KapiKilidi', 0.4, 0.7, 2.793),
          Y('D3_PlajCantasi', -0.3, 0, 2.2, 0, 'plajCantasi', 'ac=0'),
          Y('LastikOrdek', -0.8, 0, 0.3, 40, 'ordek'))
    s.cocuk(0.2, -0.9, 0)
    giz = GIZLI('ordek', 'Ördeği verdin: halıda yüzme dersi, kumsal unutuldu!')
    s.durum('anahtar', 'kapi', hedef='plajCantasi', varinca=2, sureDolunca='kacti', agir=22, istek=('su', 'oyuncakHayvan'),
            gecis=[G('Dokunuldu', 'kapiKilidi', 'kapali', 'Sonraki', 'canta'), giz],
            ipucu=[('ayakkabiKutusu', '', 'Kayıtta kedi anahtarı ağzında taşıyıp ayakkabı kutusuna bıraktı: kutuya dokun.'),
                   ('anahtar', 'kapiKilidi', 'Anahtarı kapının kilidine tak.')])
    s.durum('canta', 'd3Sapka', hedef='plajCantasi', varinca=2, sureDolunca='firlatti', agir=16,
            plan='Kapı kilitli! Plaj çantasından şnorkeli çıkaracak!',
            gecis=[G('Dokunuldu', 'plajCantasi', 'fermuarKapali', 'Sonraki', 'son'), giz],
            ipucu=[('plajCantasi', '', 'Plaj çantasının fermuarını kapat.')])
    s.durum('son', 'kalp', hedef='ordek', varinca=1, yaklasma=0.5, varisHareketi='Heyecan',
            plan='Çanta kapandı! Ördeğiyle oyuna dönüyor.')
    s.kaza('kacti', 'Plaj çantasını kaptı: kapı açıktı, pijamayla kumsala!', nereye='plajCantasi', iz='Bant')
    s.kaza('firlatti', 'Çantayı boşalttı: şnorkel, palet, havlu antreye yayıldı!', nereye='plajCantasi', iz='Bant')
    return s


def s99():
    s = Seviye(99, 'D3_99_SallananFanus', 'YazlikSalon', 'A', 'T18',
               'Kedi fanuslu masanın dibinde, çocuk koşuyor: fanus tehlikeli biçimde sallanıyor!',
               'Kedi yumakta, fanus dengede: çocuk balıklara el sallıyor!', 'd3Fanus')
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('D3_PorselenVitrin', 1.35, 0, 2.18),
          Y('Masa', 0.45, 0, 0.35), Y('D3_CamFanus', 0.45, 0.72, 0.35, 0, 'camFanus', 'sure=3.2;salinim=1.2;onKosulEsya=yumak;onKosulYer=kanepe'),
          Y('Kedi', 0.95, 0.01, 0.55, 220, 'kedi'),
          Y('Yumak', -1.4, 0.08, -0.6, 0, 'yumak'),
          Y('LastikOrdek', 1.6, 0, -1.3, 30, 'ordek'))
    s.cocuk(-0.6, -1.5, 30)
    giz = GIZLI('ordek', 'Ördeği verdin: balıklara arkadaş getirdi, fanus rahat!')
    s.durum('kedi', 'kedi', hedef='camFanus', varinca=2, sureDolunca='sicradi', agir=22, istek=('kedi', 'su'),
            gecis=[G('Konuldu', 'yumak', 'kanepe', 'Sonraki', 'denge'), giz],
            ipucu=[('yumak', 'kanepe', 'Önce yumağı kanepeye at: kedi fanustan uzaklaşsın.')])
    s.durum('denge', 'd3Fanus', hedef='camFanus', varinca=2, sureDolunca='sicradi', agir=18, hayvan='kedi', hayvanHedef='yumak',
            plan='Kedi yumağa koştu! Fanus hâlâ sallanıyor, çocuk da geliyor!',
            gecis=[G('Dokunuldu', 'camFanus', 'dengelendi', 'Sonraki', 'izle'),
                   G('Dokunuldu', 'camFanus', 'devrildi', 'Kaza', 'sicradi', hemen=True), giz],
            ipucu=[('camFanus', '', 'Fanusa dokun, suyu dökmeden yeşil ortada dengede tut.')])
    s.durum('izle', 'balik', hedef='camFanus', varinca=1, yaklasma=0.7, varisHareketi='EtrafaBak',
            plan='Fanus sapasağlam! Balıkları izliyor.')
    s.kaza('sicradi', 'Fanus sallandı: su halıya, balık yan kaba zıpladı!', nereye='camFanus', iz='Su', tetik='camFanus')
    return s


def s100():
    s = Seviye(100, 'D3_100_TelsizYuz', 'Veranda', 'A', 'T22',
               '100. seviye! Çocuk bahçe hortumuyla misafir masasını sulayacak; büyükanne mutfakta telsiz başında!',
               'Telsizden "Kurabiyeler çıktı!", çiçekler sulandı: 100. seviye kutlaması!', 'd3Telsiz', tur=2)
    s.yer(Y('FinalKutlama', 0, 0, 0),
          Y('Masa', 0.35, D, 0.75), Y('MtfKurabiye', 0.35, D + 0.72, 0.75, 0, 'kurabiye'),
          Y('Sandalye', 0.35, D, 1.45, 180),
          Y('YnKapiHedefi', 0.35, 0.5, 0.75, 0, '', 'olayEsya=masa;olayYer=sulandi;hava=0;su=1;tuzak=1'),
          Y('YnHortum', 1.9, 0, -0.2, 250, 'hortum'),
          Y('BahceSaksi1', -2.0, D, 2.1, 0, 'cicek1'), Y('BahceSaksi2', -1.7, D, 2.15, 0, 'cicek2'),
          Y('YnKapiHedefi', -1.85, 0.25, 2.0, 0, '', 'olayEsya=cicek;olayYer=sulandi;hava=0;su=1;tuzak=0'),
          Y('D3_Hamak', 2.0, 0, 1.27, 90))
    s.kamera2(*KAM2, 'kam.mutfak2', 'MUTFAK · KAM 2')
    s.yanOda('mutfak')
    s.yer(Y('KucukDolap', 6.3, 0, 1.3), Y('D3_Telsiz', 6.3, 0.46, 1.25, 0, 'telsiz', 'hedef=0.62;tuzak=0.25'))
    s.cocuk(-0.9, -0.2, 60)
    giz = GIZLI('kurabiye', 'Kurabiyeyi verdin: 100. seviye kurabiyesiyle kutlama!')
    s.durum('telsiz', 'd3Telsiz', hedef='masa', varinca=2, sureDolunca='sel', agir=20, istek=('yiyecek',),
            gecis=[G('Dokunuldu', 'telsiz', 'frekansTuttu', 'Sonraki', 'cicek'),
                   G('Dokunuldu', 'telsiz', 'yanlisFrekans', 'Kaza', 'horoz', hemen=True),
                   G('Dokunuldu', 'masa', 'sulandi', 'Kaza', 'sel', hemen=True), giz],
            ipucu=[('telsiz', '', 'KAM 2 ile mutfağa geç, telsizin frekansını büyükannenin kanalına oturt.')])
    s.durum('cicek', 'b4Cicek', hedef='masa', varinca=2, sureDolunca='sel', agir=16,
            plan='"Kurabiyeler çıktı!" Ama çocuk şimdi hortumu masaya çevirmeye gidiyor!',
            gecis=[G('Dokunuldu', 'cicek', 'sulandi', 'Sonraki', 'son'),
                   G('Dokunuldu', 'masa', 'sulandi', 'Kaza', 'sel', hemen=True), giz],
            ipucu=[('hortum', '', 'Hortumu kapı önündeki çiçek saksılarına tut: masaya değil!')])
    s.durum('son', 'yildiz', hedef='cicek1', varinca=1, yaklasma=0.7, varisHareketi='Alkis',
            plan='Çiçekler ışıl ışıl! 100. seviye alkışı.')
    s.kaza('sel', 'Misafir masası sırılsıklam: kurabiyeler hamur, peçeteler uçuyor!', nereye='masa', iz='Kablo')
    s.kaza('horoz', 'Horoz kanalı: telsiz ÜÜRÜÜÜ! diye öttü, çocuk hortumu ters çevirdi!', nereye='masa', iz='Kablo')
    return s


SEVIYELER = [s91, s92, s93, s94, s95, s96, s97, s98, s99, s100]
