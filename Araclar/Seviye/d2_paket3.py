# -*- coding: utf-8 -*-
"""Dünya 2 · Paket 3 · Seviye 61–70 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d2_uret.py 3"""
from d2_ortak import Seviye, Y, G, GIZLI


def s61():
    s = Seviye(61, 'D2_61_SimSupurge', 'EbeveynOdasi', 'B', 'T13',
               'Yere dökülen parlak simlere atlayıp sim meleği yapacak!',
               'Simler süpürüldü, lavanta kokusu yayıldı: çocuk ayıcığına sarılıp uyukluyor!', 'parilti')
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('KucukDolap', 0.1, 0, 2.2),
          Y('D2_LavantaKesesi', 0.1, 0.46, 2.2, 20, 'lavanta'),
          Y('D2_MasaVantilator', 1.0, 0, 1.4, 38, 'vantilator'),
          Y('Ayi', -1.0, 0.58, 1.0, 200, 'ayi'),
          Y('D2_UykuMaskesi', -1.7, 0.58, 0.8, 20, 'uykuMaskesi'),
          Y('YnKirinti', 0.35, 0, 0.55, 0, 'sim1'), Y('YnKirinti', -0.35, 0, 0.0, 50, 'sim2'),
          Y('YnKirinti', 0.9, 0, -0.15, 100, 'sim3'), Y('YnKirinti', 0.15, 0, -0.75, 150, 'sim4'),
          Y('YnRobotSupurge', 1.6, 0, -1.6, 315, 'supurge'),
          Y('Kedi', 1.5, 0.01, 0.7, 250, 'kedi'))
    s.cocuk(-0.9, -1.3, 40)
    giz = GIZLI('uykuMaskesi', 'Uyku maskesini taktı: sim meleği yerine uyku meleği oldu!')
    s.durum('sim', 'parilti', hedef='sim2', varinca=2, sureDolunca='simFirtina', agir=22, istek=('uyku',),
            gecis=[G('Dokunuldu', 'supurge', 'temizledi', 'Sonraki', 'uyku'),
                   G('Dokunuldu', 'supurge', 'carpti', 'Kaza', 'carpti', hemen=True), giz],
            ipucu=[('supurge', '', 'Robot süpürgeye dokun, dört sim yığınını süpür!')])
    s.durum('uyku', 'ay', hedef='ayi', varinca=2, sureDolunca='yastik', agir=18,
            plan='Simler gitti! Şimdi simli ayaklarla yatağa zıplayacak!',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'uyu'),
                   G('Dokunuldu', 'koku', 'kotuKoku', 'Kaza', 'yastik', hemen=True), giz],
            ipucu=[('lavanta', 'vantilatorOnu', 'Komodindeki lavanta kesesini vantilatörün önüne koy.')])
    s.durum('uyu', 'ay', hedef='ayi', varinca=1, yaklasma=0.6, varisHareketi='Dusun',
            plan='Mis gibi lavanta… Göz kapakları ağırlaşıyor.')
    s.kaza('simFirtina', 'Simlere daldı: yatak odası pırıltılı bir kar fırtınası!', nereye='sim2', iz='Toz')
    s.kaza('carpti', 'Bam! Süpürge çocuğa çarptı: simler havaya uçtu!', nereye='supurge', iz='Toz')
    s.kaza('yastik', 'Simli ayaklarla yatağa zıpladı: yastıklar pırıl pırıl!', nereye='ayi', iz='Toz')
    return s


def s62():
    s = Seviye(62, 'D2_62_BalkonBonus', 'Balkon', 'A', 'T10',
               'Bonus! Saksıdaki laleleri koparıp buket yapacak: üç yoldan biriyle oyala!',
               'Çocuk oyalandı: laleler saksısında güvende!', 'yildiz', ozel=2)
    s.yer(Y('BahceSaksi1', 1.85, 0, 1.25, 0, 'saksi'),
          Y('YnKapiHedefi', 1.85, 0.1, 1.25, 0, '', 'olayEsya=lale;olayYer=sulandi;su=1;hava=0;tuzak=1'),
          Y('Masa', 0.3, 0, 0.75), Y('D2_RuzgarCani', 0.3, 0.72, 0.75, 0, 'ruzgarCani'),
          Y('YnSacKurutma', -1.0, 0, 0.9, 150, 'sacKurutma'),
          Y('D2_SismeHavuz', 1.3, 0, 0.15, 0, 'havuz', 'sisik=1;olayEsya=havuz;olayYer=doldu'),
          Y('YnHortum', 1.85, 0, -1.0, 250, 'hortum'),
          Y('D2_SismeMinder', 0.6, 0, -1.0, 10, 'minder'),
          Y('D2_ElPompasi', -0.2, 0, -1.2, 20, 'pompa', 'olayEsya=minder;etkiKimlik=minder'))
    s.cocuk(-1.5, -0.9, 50)
    s.durum('lale', 'b4Cicek', hedef='saksi', varinca=2, sureDolunca='buket', agir=22, istek=('muzik', 'su', 'yumusak'),
            gecis=[G('Dokunuldu', 'ruzgarCani', 'caldi', 'Basari', hareket='Git:ruzgarCani+Heyecan', bitis='Rüzgâr çanı şıngırdadı: çocuk lalelere değil çana koştu!', bitisAnahtar='can'),
                   G('Dokunuldu', 'havuz', 'doldu', 'Basari', hareket='Git:havuz+Sevinc', bitis='Havuz doldu: çocuk lalelerin yerine havuza daldı!', bitisAnahtar='havuz'),
                   G('Dokunuldu', 'minder', 'sisirildi', 'Basari', bitis='Minder şişti: lale buketi yerine zıplama partisi!', bitisAnahtar='minder'),
                   G('Dokunuldu', 'lale', 'sulandi', 'Kaza', 'sulandi', hemen=True),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True)],
            ipucu=[('pompa', '', 'Saç kurutma, hortum ya da pompa: üç yoldan biriyle çocuğu oyala!')])
    s.kaza('buket', 'Laleleri kökünden kopardı: balkona toprak yağdı!', nereye='saksi', iz='Su')
    s.kaza('sulandi', 'Hortumu lalelere tuttun: saksı taştı, balkon çamur!', nereye='saksi', iz='Su')
    s.kaza('patladi', 'GÜM! Minder patladı: çocuk korkup saksıya sarıldı!', nereye='minder', iz='PatlakSimit')
    return s


def s63():
    s = Seviye(63, 'D2_63_DusAlarm', 'Banyo', 'A', 'T13',
               'Şampuanları küvete boşaltıp köpük dağı yapacak!',
               'Radyoda neşeli şarkı: çocuk şampuanı bırakıp dans ediyor!', 'kopuk')
    s.kamera2((4.7, 2.4, -1.3), (6.0, 0.6, 0.4), 'kam.ebeveyn2', 'EBEVEYN ODASI · KAM 2')
    s.yer(Y('Lavabo', -0.5, 0, 1.24), Y('Klozet', -1.47, 0, 0.3, 270),
          Y('D2_BuharliCam', -0.5, 1.05, 1.47, 0, 'buharliAyna', 'ipucu=kadran;ipucuAci=180'),
          Y('Kuvet', 1.05, 0, 0.55),
          Y('B2_Sampuan', 0.45, 0, 1.0, 0, 'sampuan'),
          Y('LastikOrdek', -0.7, 0, -0.6, 30, 'ordek'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('KucukDolap', 6.3, 0, 1.3), Y('D3_EskiRadyo', 6.3, 0.45, 1.25, 0, 'radyo',
                                         'mod=Kadran;olayEsya=radyo;olayYer=caldi;hedefAci=180;onKosulEsya=buharliAyna;onKosulYer=buharSilindi'),
          Y('YatakYastigi', 5.3, 0, 0.2, 20, 'yastik'))
    s.cocuk(-0.6, -0.9, 30)
    s.durum('ayna', 'kopuk', hedef='sampuan', varinca=2, sureDolunca='kopukDagi', agir=22, istek=('muzik',),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'radyo'),
                   G('Dokunuldu', 'buharliAyna', 'buharTamSilindi', 'Sonraki', 'radyo'),
                   G('Dokunuldu', 'radyo', 'tasti', 'Kaza', 'alarm', hemen=True)],
            ipucu=[('buharliAyna', '', 'Buharlı aynayı sil: altındaki müzik ayarını gör.')])
    s.durum('radyo', 'muzik', hedef='sampuan', varinca=2, sureDolunca='kopukDagi', agir=18,
            plan='Ayar göründü! Ama çocuk şampuan şişesini açıyor!',
            gecis=[G('Dokunuldu', 'radyo', 'caldi', 'Sonraki', 'dans'),
                   G('Dokunuldu', 'radyo', 'tasti', 'Kaza', 'alarm', hemen=True)],
            ipucu=[('radyo', '', 'KAM 2 ile yatak odasına geç, radyonun kadranını aynadaki ayara çevir.')])
    s.durum('dans', 'muzik', hedef='ordek', varinca=1, yaklasma=0.6, varisHareketi='Dans',
            plan='Müzik başladı! Dans zamanı!')
    s.kaza('kopukDagi', 'Bütün şampuanı küvete boşalttı: banyo köpük dağı!', nereye='sampuan', iz='Buhar')
    s.kaza('alarm', 'Yanlış ayar: babanın iş alarmı öttü, çocuk şampuanı sıktı!', nereye='sampuan', iz='Kopuk')
    return s


def s64():
    s = Seviye(64, 'D2_64_FirtinaFinal', 'Balkon', 'B', 'T15',
               'Final! Fırtına öncesi balkon: çarşaf yelken, saksı kulesi ve kamp çadırı!',
               'Çarşaf indi, minder şişti, çadır kapandı: fırtınaya hazırız!', 'd2Cadir', tur=2)
    # Revize 6 (2026-12-20): çarşaf balkondaki çamaşır ipinde asılı (ip x boyunca, arka duvar önünde)
    s.yer(Y('BahceCamasirIpi', -1.1, 0, 1.15, 90), Y('B4_Carsaf', -1.35, 1.38, 1.01, 90, 'carsaf'),
          Y('Masa', 0.3, 0, 0.6), Y('YnMakas', 0.2, 0.72, 0.5, 30, 'makas', 'mod=Kes;olayEsya=ip;olayYer=kesildi'),
          Y('YnSebil', 0.81, 0.72, 0.80, 90, '', 'icecek=limonata'), Y('YnBardak', 0.0, 0.72, 0.75, 0, 'bardak'),
          Y('BahceSaksi1', 1.6, 0, 0.9, 0, 'saksi1'), Y('BahceSaksi2', 1.9, 0, 0.3, 0, 'saksi2'),
          Y('D2_SismeMinder', 0.9, 0, -0.5, 10, 'minder'),
          Y('D2_ElPompasi', 0.0, 0, -0.85, 20, 'pompa', 'olayEsya=minder;etkiKimlik=minder'),
          Y('D2_KampCadir', -1.2, 0, -0.3, 30, 'kampCadir', 'ac=0;olayEsya=kampCadir'))
    s.cocuk(-0.3, -1.1, 30)
    giz = G('Dokunuldu', 'bardak', 'doldu', 'Basari', hareket='Ic', alir=True, gizli=True, bitis='Limonatayı doldurdun: çocuk fırtınayı limonatayla karşılıyor!', bitisAnahtar='limonata')
    s.durum('carsaf', 'b5Yatak', hedef='carsaf', varinca=2, sureDolunca='yelken', agir=18, istek=('icecek',),
            gecis=[G('Dokunuldu', 'ip', 'kesildi', 'Sonraki', 'saksi'), giz],
            ipucu=[('makas', '', 'Masadaki makasla çarşaf ipini kes.')])
    s.durum('saksi', 'saksi', hedef='saksi1', varinca=2, sureDolunca='kule', agir=18,
            plan='Çarşaf indi! Şimdi saksılardan kule yapıp tırmanacak!',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'cadir'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True), giz],
            ipucu=[('pompa', '', 'Pompayla şişme minderi şişir: saksı yolunu kessin.')])
    s.durum('cadir', 'd2Cadir', hedef='kampCadir', varinca=2, sureDolunca='cadirSu', agir=16,
            plan='Minderde zıpladı, şimdi açık çadıra hortum tutacak!',
            gecis=[G('Dokunuldu', 'kampCadir', 'fermuarKapali', 'Sonraki', 'son'), giz],
            ipucu=[('kampCadir', '', 'Kamp çadırının fermuarını kapat.')])
    s.durum('son', 'd2Cadir', hedef='minder', varinca=1, kosar=True, yaklasma=0.5, varisHareketi='Heyecan',
            plan='Her şey yerli yerinde: minderde fırtınayı bekliyor!')
    s.kaza('yelken', 'Çarşafı yelken yaptı: rüzgâr çarşafı kedinin başına geçirdi!', nereye='carsaf', iz='Bant')
    s.kaza('kule', 'Saksı kulesi yıkıldı: toprak, çiçek, çocuk iç içe!', nereye='saksi1', iz='Su')
    s.kaza('patladi', 'GÜM! Minder fırtınadan önce patladı!', nereye='minder', iz='PatlakSimit')
    s.kaza('cadirSu', 'Açık çadırın içi suyla doldu: kamp havuzu!', nereye='kampCadir', iz='Su')
    return s


def s65():
    s = Seviye(65, 'D2_65_LavantaParfum', 'EbeveynOdasi', 'A', 'T13',
               'Baloncuk mu arıyor? Hayır: makyaj çantasındaki parfüme gidiyor!',
               'Lavanta kokusu yayıldı, çanta kapandı: parfüm güvende!', 'd2Parfum')
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('KucukDolap', 0.1, 0, 2.2),
          Y('D2_LavantaKesesi', 0.1, 0.46, 2.2, 20, 'lavanta'),
          Y('D2_MakyajMasasi', 2.2, 0, 1.55, 90), Y('D2_MakyajCantasi', 2.05, 0.79, 1.55, 90, 'makyajCantasi', 'ac=0'),
          Y('D2_MasaVantilator', 1.0, 0, -0.2, 58, 'vantilator'),
          Y('BaloncukSisesi', 0.5, 0, -0.9, 0, 'sise'),
          Y('Gardirop', 2.2, 0, -1.9, 90))
    s.cocuk(-0.8, -1.2, 40)
    s.durum('koku', 'd2Parfum', hedef='makyajCantasi', varinca=2, sureDolunca='parfum', agir=22, istek=('baloncuk',),
            sanilan='baloncuk',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'canta'),
                   G('Dokunuldu', 'makyajCantasi', 'fermuarKapali', 'Sonraki', 'koku2'),
                   GIZLI('sise', 'Gerçek baloncuk şişesini verdin: oda baloncuk dolu!')],
            ipucu=[('lavanta', 'vantilatorOnu', 'Komodindeki lavanta kesesini vantilatörün önüne koy.')])
    s.durum('canta', 'd2Parfum', hedef='makyajCantasi', varinca=2, sureDolunca='parfum', agir=18,
            plan='Lavanta güzel ama parfüm daha güzel kokuyor!',
            gecis=[G('Dokunuldu', 'makyajCantasi', 'fermuarKapali', 'Sonraki', 'son'),
                   GIZLI('sise', 'Gerçek baloncuk şişesini verdin: oda baloncuk dolu!')],
            ipucu=[('makyajCantasi', '', 'Makyaj çantasının fermuarını kapat.')])
    s.durum('koku2', 'd2Parfum', hedef='makyajCantasi', varinca=2, sureDolunca='parfum', agir=18,
            plan='Çanta kapandı ama fermuarı yeniden açmaya uğraşıyor!',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'son'),
                   GIZLI('sise', 'Gerçek baloncuk şişesini verdin: oda baloncuk dolu!')],
            ipucu=[('lavanta', 'vantilatorOnu', 'Lavanta kesesini vantilatörün önüne koy.')])
    s.durum('son', 'kalp', hedef='vantilator', varinca=1, yaklasma=0.6, varisHareketi='Dusun',
            plan='Mis gibi lavanta! Vantilatörün önüne oturdu.')
    s.kaza('parfum', 'Parfümü kaptı, fıs fıs: kedi hapşırarak kaçtı, oda pembe bulut!', nereye='makyajCantasi', iz='Pudra')
    return s


def s66():
    s = Seviye(66, 'D2_66_CatiGramofon', 'CatiGaraj', 'A', 'T12',
               'Babanın antika müzik kutusu tezgâhta: çocuk kolunu çevirip kıracak!',
               'Sandık açıldı: çocuk kendi oyuncaklarına daldı, antika güvende!', 'muzik')
    s.yer(Y('D2_CalismaTezgahi', 0.6, 0, 1.8),
          Y('D2_BuharliCam', 0.3, 0.94, 2.02, 0, 'buharliAyna', 'ipucu=pati;ipucuAci=180'),
          Y('MuzikKutusu', 1.05, 0.94, 1.75, 200, 'gramofon'),
          Y('OyuncakKutusu', -0.9, 0, 0.9, 20),
          Y('YnSariCizme', 1.5, 0, -0.35, 200),
          Y('Anahtar', 0.6, 0.01, 1.75, 30, 'anahtar', kilitli=True),  # 2026-12-31: tezgâhın altında (kedi patisiyle itti)
          Y('KrdAyakkabiKutusu', -0.2, 0, -0.8, 170), Y('KrdSirtCantasi', 1.9, 0, 0.7, 250),
          Y('Kedi', -1.2, 0.01, -0.6, 60, 'kedi'),
          Y('Yumak', 0.3, 0.08, -0.2, 0, 'yumak'),
          Y('YnKayit18', 0, 0, 0, 0, '', 'kedi=kedi;esya=anahtar;sakli=tezgahAlti;mobilya=D2_CalismaTezgahi;eylem=it;sahte=cizme,ayakkabiKutusu,sirtCantasi;eski=0.05,0.01,0.1;geldi=-1.2,0.01,-0.6;gitti=-2.0,0.01,1.5'))
    s.cocuk(-0.6, -1.4, 30)
    giz = GIZLI('yumak', 'Yumağı verdin: çocuk ip cambazı oldu, müzik kutusu unutuldu!')
    s.durum('pencere', 'muzik', hedef='gramofon', varinca=2, sureDolunca='plak', agir=22, istek=('oyuncak',),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'anahtar'),
                   G('Dokunuldu', 'buharliAyna', 'buharTamSilindi', 'Sonraki', 'anahtar'), giz],
            ipucu=[('buharliAyna', '', 'Tozlu camı sil: kedinin pati izleri nereye gitmiş?')])
    s.durum('anahtar', 'kilit', hedef='gramofon', varinca=2, sureDolunca='plak', agir=18,
            plan='Pati izleri tezgâhın altına gidiyor! Sandığın anahtarı orada mı?',
            gecis=[G('Dokunuldu', 'sandikKilit', 'acildi', 'Sonraki', 'sandik'), giz],
            ipucu=[('tezgahAlti', '', 'Kayıtta kedi anahtarı patisiyle tezgâhın altına itti: tezgâha dokun.'),
                   ('anahtar', 'sandikKilit', 'Anahtarı oyuncak sandığının kilidine tak.')])
    s.durum('sandik', 'sandik', hedef='oyuncakKutusu', varinca=1, kosar=True, yaklasma=0.55, varisHareketi='Sevinc',
            plan='Sandık açıldı! Oyuncaklarına koşuyor!')
    s.kaza('plak', 'Kolu son hızla çevirdi: müzik kutusunun yayı fırladı, toz bulutu!', nereye='gramofon', iz='Toz')
    return s


def s67():
    s = Seviye(67, 'D2_67_GarajYikama', 'Bahce', 'C', 'T10',
               'Çamurlu oyuncak kamyonla bahçe duvarına resim yapacak!',
               'Kamyon pırıl pırıl: çocuk temiz kamyonuyla yarışa başladı!', 'b4Hortum')
    s.yer(Y('KurmaliAraba', 0.6, 0, 0.6, 30, 'kamyon'),
          Y('YnKapiHedefi', 0.6, 0.1, 0.6, 0, '', 'olayEsya=kamyon;olayYer=yikandi;su=1;hava=0;tuzak=0'),
          Y('YnHortum', 1.6, 0, 1.4, 200, 'hortum'),
          Y('YnKoliBandi', -0.4, 0, 0.25, 30, 'koliBandi', 'olayEsya=hortumEki;olayYer=bantlandi'),
          Y('BahceKova', 1.2, 0, -0.4, 0), Y('BahceTopu', -1.0, 0, 1.0, 0, 'top'))
    s.cocuk(-0.8, -1.0, 40)
    giz = GIZLI('top', 'Topu verdin: çamur resmi yerine top maçı!')
    s.durum('bant', 'b4Hortum', hedef='kamyon', varinca=2, sureDolunca='camur', agir=22, istek=('top',),
            gecis=[G('Dokunuldu', 'hortumEki', 'bantlandi', 'Sonraki', 'yika'),
                   G('Dokunuldu', 'kamyon', 'yikandi', 'Kaza', 'delik', hemen=True), giz],
            ipucu=[('koliBandi', '', 'Önce koli bandıyla hortumdaki deliği bantla.')])
    s.durum('yika', 'b4Hortum', hedef='kamyon', varinca=2, sureDolunca='camur', agir=18,
            plan='Hortum onarıldı! Ama çocuk çamurlu kamyonu kapmak üzere!',
            gecis=[G('Dokunuldu', 'kamyon', 'yikandi', 'Sonraki', 'temiz'), giz],
            ipucu=[('hortum', '', 'Hortumla çamurlu oyuncak kamyonu yıka.')])
    s.durum('temiz', 'b5Kup', hedef='kamyon', varinca=1, kosar=True, yaklasma=0.45, varisHareketi='Sevinc', varincaAl='kamyon',  # gece denetimi: 'Koşup alıyor' gerçekten alır
            plan='Kamyon tertemiz! Koşup alıyor.')
    s.kaza('camur', 'Çamurlu kamyonla duvara resim yaptı: duvar da çocuk da çamur!', nereye='kamyon', iz='Camur')
    s.kaza('delik', 'Delik hortum fışkırdı: çocuk tepeden tırnağa çamur oldu!', nereye='kamyon', iz='Camur')
    return s


def s68():
    s = Seviye(68, 'D2_68_VantilatorFis', 'Salon', 'B', 'T14',
               'Masada annenin çizimleri var: çocuk vantilatörü son hıza açacak!',
               'Vantilatörün fişi çekildi: çizimler yerinde, çocuk kendi resmini çiziyor!', 'd2Vantilator')
    s.yer(Y('Kanepe', -0.55, 0, 1.9), Y('Lamba', -2.1, 0, 2.1),
          Y('Masa', -0.2, 0, -0.5), Y('KrdResimDefteri', -0.2, 0.73, -0.5, 20, 'defter'),
          Y('D2_MasaVantilator', 0.8, 0, 0.8, 45, 'vantilator'),
          Y('D2_UcluPriz', 0.6, 0, 1.95, 0, 'priz', 'dogru=0;simge=cark,ampul,muzik;tohum=68;onKosulEsya=prizKapak;onKosulYer=vidaAcildi'),
          Y('D2_Tornavida', -0.4, 0, 0.9, 70, 'tornavida', 'olayEsya=prizKapak'),
          Y('KrdBoyaKalemi', -1.2, 0, -0.2, 40, 'boyaKalemi'))
    s.cocuk(-0.9, -1.3, 40)
    giz = GIZLI('boyaKalemi', 'Boya kalemlerini verdin: kendi çizimine daldı!')
    s.durum('vida', 'd2Vantilator', hedef='vantilator', varinca=2, sureDolunca='kagit', agir=22, istek=('cizim',),
            gecis=[G('Dokunuldu', 'prizKapak', 'vidaAcildi', 'Sonraki', 'fis'), giz],
            ipucu=[('tornavida', '', 'Tornavidaya dokun: priz kutusunun kapak vidasını sök.')])
    s.durum('fis', 'd2UcluPriz', hedef='vantilator', varinca=2, sureDolunca='kagit', agir=18,
            plan='Kapak açıldı! Çocuk vantilatörün düğmesine uzanıyor!',
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'ciz'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'karanlik', hemen=True), giz],
            ipucu=[('priz', '', 'Vantilatöre giden kabloyu takip edip fişini çek.')])
    s.durum('ciz', 'cizgifilm', hedef='defter', varinca=1, yaklasma=0.6, varisHareketi='Ciz',
            plan='Vantilatör durdu: annesi gibi çizim yapacak!')
    s.kaza('kagit', 'Vantilatör son hızda: annenin çizimleri salonda kâğıt fırtınası!', nereye='vantilator', iz='Kitap')
    s.kaza('karanlik', 'Yanlış fiş: salon lambası söndü, çocuk çizimlere bastı!', nereye='priz', iz='Kablo')
    return s


def s69():
    s = Seviye(69, 'D2_69_FindikEzmesi', 'Mutfak', 'D', 'T11',
               'Fındık ezmesi kavanozuna göz dikti; önce musluğu açıp şelale yapacak!',
               'Aradı, taradı, bulamadı: kavanoz sepette güvende!', 'kurabiye', tur=2)
    s.kamera(adi=('kam.kiler', 'KİLER · KAM 3'))
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('B2_SuVanasi', -0.85, 0.22, 2.22, 0, 'vana'),
          Y('Masa', -0.7, 0, -0.4), Y('MtfKavanoz', -0.6, 0.73, -0.35, 0, 'ezme'),
          Y('YnKoliBandi', 0.6, 0, -0.9, 30, 'koliBandi', 'olayEsya=ezme;olayYer=bantlandi'),
          Y('CamasirSepeti', 1.3, 0, -0.5),
          Y('MtfElma', 0.9, 0, 0.6, 0, 'elma'))
    s.cocuk(0.2, 0.9, 200)
    giz = GIZLI('elma', 'Elmayı verdin: fındık ezmesini unuttu, kıtır kıtır!')
    s.durum('vana', 'sulama', hedef='tezgah', varinca=2, sureDolunca='selale', agir=20, istek=('yiyecek',),
            gecis=[G('Dokunuldu', 'vana', 'kapali', 'Sonraki', 'bant'), giz],
            ipucu=[('vana', '', 'Duvardaki vanayı çevirip kiler suyunu kapat.')])
    s.durum('bant', 'kurabiye', hedef='ezme', varinca=2, sureDolunca='cikolata', agir=18,
            plan='Su kesildi! Şimdi fındık ezmesine dalacak!',
            gecis=[G('Dokunuldu', 'ezme', 'bantlandi', 'Sonraki', 'sakla'), giz],
            ipucu=[('koliBandi', '', 'Koli bandıyla kavanozun kapağını bantla.')])
    s.durum('sakla', 'kurabiye', hedef='ezme', varinca=2, sureDolunca='cikolata', agir=16,
            plan='Kapak bantlı ama kavanoz hâlâ ortada!',
            gecis=[G('Konuldu', 'ezme', 'sepet', 'Sonraki', 'ara'), giz],
            ipucu=[('ezme', 'sepet', 'Kavanozu çamaşır sepetine sakla.')])
    s.durum('ara', 'kurabiye', istek=('yiyecek',), plan='Kavanoz kayboldu! Her yere bakıyor…',
            arama=[('dolap', 'sandik'), ('masa', 'kurabiye'), ('tezgah', 'kek')], aranan='ezme', saklanma=('sepet',),
            bulunca='buldu', bitis='Aradı, taradı, bulamadı: kavanoz sepette güvende!',
            ipucu=[('ezme', 'sepet', 'Kavanoz sepette: çocuk aramayı bitirene kadar bekle.')])
    s.kaza('selale', 'Musluğu sonuna kadar açtı: kiler şelaleye döndü!', nereye='tezgah', iz='Su')
    s.kaza('cikolata', 'Kavanozu açtı: her yer fındık ezmesi, çocuk da!', nereye='ezme', iz='Krema')
    s.kaza('buldu', 'Buldu! Kavanozu sepetten çıkarıp kaşıkladı!', nereye='ezme', iz='Krema')
    return s


def s70():
    s = Seviye(70, 'D2_70_TamirHediye', 'CatiGaraj', 'A', 'T12',
               'Ters gün! Babanın eski robotunu tamir edip hediye çantasına koymak istiyor.',
               'Robot tamir edildi, hediye çantası kapandı: baba çok sevinecek!', 'd2Robot', ozel=1)
    s.yer(Y('D2_CalismaTezgahi', 0.6, 0, 1.8),
          Y('D2_MekanikRobot', 0.35, 0.94, 1.75, 180, 'robot', 'olayEsya=robotKapak;yon=1'),
          Y('YnKoliBandi', 1.1, 0.94, 1.8, 60, 'koliBandi', 'olayEsya=robot;olayYer=bantlandi'),
          Y('D2_MakyajCantasi', -0.5, 0, 0.5, 20, 'canta', 'ac=0;olayEsya=canta'),
          Y('D2_GunesGozlugu', 1.2, 0, -0.3, 30, 'gozluk'),
          Y('KucukHali', -0.2, 0, 0.3))
    s.cocuk(0.4, -1.0, 350)
    giz = GIZLI('gozluk', 'Pilot gözlüğünü taktı: "Hediye uçuşu başlıyor!"')
    s.durum('vida', 'd2Tornavida', hedef='robot', varinca=2, sureDolunca='dagildi', agir=20, istek=('robot',),
            gecis=[G('Dokunuldu', 'robotKapak', 'vidaSikildi', 'Sonraki', 'ver'),
                   G('Dokunuldu', 'robot', 'bantlandi', 'Kaza', 'yamuk', hemen=True), giz],
            ipucu=[('robot', '', 'Robotun gevşek vidasını tornavidayla sağa çevirip sık.')])
    s.durum('ver', 'd2Robot', istek=('robot',), plan='Robot sapasağlam! Çocuk onu çantaya koymak için bekliyor.',
            gecis=[G('Konuldu', 'robot', 'cocuk', 'Sonraki', 'canta', alir=True), giz],
            ipucu=[('robot', 'cocuk', 'Tamir edilen robotu çocuğa ver.')])
    s.durum('canta', 'fiyonk', hedef='canta', varinca=2, sureDolunca='ter', agir=18,
            plan='Robotu çantaya koydu ama fermuarı kapatamıyor!',
            gecis=[G('Dokunuldu', 'canta', 'fermuarKapali', 'Sonraki', 'son'), giz],
            ipucu=[('canta', '', 'Hediye çantasının fermuarını kapat.')])
    s.durum('son', 'kalp', hedef='canta', varinca=1, yaklasma=0.6, varisHareketi='Alkis',
            plan='Hediye hazır! Babasını bekliyor.')
    s.kaza('dagildi', 'Çekiçle tamir etmeye kalktı: robotun parçaları dağıldı, ter içinde kaldı!', nereye='robot', iz='Ter')
    s.kaza('yamuk', 'Robotu bantladın: kolu yamuldu, çocuk ağlamaklı!', nereye='robot', iz='Ter')
    s.kaza('ter', 'Fermuarla boğuştu: ter içinde kaldı, robot çantadan düştü!', nereye='canta', iz='Ter')
    return s


SEVIYELER = [s61, s62, s63, s64, s65, s66, s67, s68, s69, s70]
