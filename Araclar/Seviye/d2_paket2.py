# -*- coding: utf-8 -*-
"""Dünya 2 · Paket 2 · Seviye 51–60 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d2_uret.py 2"""
from d2_ortak import Seviye, Y, G, GIZLI


def s51():
    s = Seviye(51, 'D2_51_BuharliAyna', 'Banyo', 'A', 'T13',
               'Çamaşır makinesine tırmanıp raftaki köpük bombasına uzanacak!',
               'Makine kilitlendi: çocuk köpük bombasını unutup ördeğiyle oynuyor!', 'kopuk')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Lavabo', -0.5, 0, 1.24), Y('Klozet', -1.47, 0, 0.3, 270),
          Y('D2_BuharliCam', -0.5, 1.05, 1.47, 0, 'buharliAyna', 'ipucu=kadran;ipucuAci=270'),
          Y('YnCamasirMakinesi', 0.65, 0, 1.15, 0, '',
            'mod=Kadran;olayEsya=makineKilit;olayYer=kilitlendi;hedefAci=270;onKosulEsya=buharliAyna;onKosulYer=buharSilindi'),
          Y('BanyoPaspasi', 0.2, 0.01, 0.15),
          Y('CamasirSepeti', 1.15, 0, -0.75),
          Y('LastikOrdek', -0.9, 0, -0.55, 30, 'ordek'))
    s.cocuk(-0.4, -1.0, 20)
    s.durum('ayna', 'kopuk', hedef='camasirMakinesi', varinca=2, sureDolunca='yanardag', agir=22, istek=('kopuk', 'oyuncak'),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'kadran'),
                   G('Dokunuldu', 'buharliAyna', 'buharTamSilindi', 'Basari', gizli=True,
                     bitis='Aynayı pırıl pırıl sildin: çocuk gülen surata kahkahayla güldü!'),
                   G('Dokunuldu', 'makineKilit', 'tasti', 'Kaza', 'yanlis', hemen=True)],
            ipucu=[('buharliAyna', '', 'Buharlı aynayı parmağınla sil, altındaki kilit ayarını gör.')])
    s.durum('kadran', 'kilit', hedef='camasirMakinesi', varinca=2, sureDolunca='yanardag', agir=18,
            plan='Ayna silindi ama çocuk makinenin kapağına tırmanıyor!',
            gecis=[G('Dokunuldu', 'makineKilit', 'kilitlendi', 'Sonraki', 'ordek'),
                   G('Dokunuldu', 'makineKilit', 'tasti', 'Kaza', 'yanlis', hemen=True)],
            ipucu=[('camasirMakinesi', '', 'Makinenin çocuk kilidi kadranını aynada gördüğün ayara çevir.')])
    s.durum('ordek', 'b2Ordek', hedef='ordek', varinca=1, kosar=True, yaklasma=0.5, varisHareketi='Sevinc',
            plan='Makine kilitli! Ördeğine koşuyor.')
    s.kaza('yanardag', 'Köpük bombası makineye düştü: pembe köpük yanardağı!', nereye='camasirMakinesi', iz='Buhar')
    s.kaza('yanlis', 'Yanlış ayar! Makine çalıştı, banyo köpüğe boğuldu!', nereye='camasirMakinesi', iz='Kopuk')
    return s


def s52():
    s = Seviye(52, 'D2_52_DolasikKablo', 'Salon', 'A', 'T15',
               'Maç yayını açık: çocuk radyonun sesini sonuna kadar açacak!',
               'Radyonun fişi çekildi: çocuk kanepeye kurulup maçı izliyor!', 'muzik')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Kanepe', -1.93, 0, 0.35, -90), Y('Televizyon', -0.45, 0, 2.27), Y('Lamba', -1.55, 0, 2.12),
          Y('Tablo', -0.45, 1.62, 2.45),
          Y('KucukDolap', 1.6, 0, 0.75, 90), Y('B2_Radyo', 1.62, 0.45, 0.75, 270, 'radyo'),
          Y('D2_UcluPriz', 0.55, 0, 2.2, 0, 'priz', 'dogru=0;simge=muzik,tv,ampul;tohum=52'),
          Y('Masa', 0.1, 0, -0.9), Y('Kumanda', -0.1, 0.73, -0.82, 70, 'kumanda'),
          Y('KucukTop', 0.75, 0.06, 0.1, 20, 'top'),
          Y('SigortaKutusu', 2.453, 1.45, -0.4, 90))  # sapma tamamlandı (2026-12-20): bedelli ana şalter
    s.cocuk(-0.8, -1.6, 30)
    s.durum('radyo', 'muzik', hedef='radyo', varinca=2, sureDolunca='sagir', agir=22, istek=('cizgifilm',),
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'mac'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'mac', hemen=True),
                   G('Dokunuldu', 'salter', 'kapali', 'Basari', hareket='EtrafaBak', karartir=True, bedelSimge='ampul',
                     bitis='Şalteri indirdin: radyo sustu ama maç da ışıklar da gitti!', bitisAnahtar='salter'),
                   GIZLI('kumanda', 'Kumandayı verdin: maç yerine çizgi film açtı, sus pus izliyor!')],
            ipucu=[('priz', '', 'Üçlü prize dokun, radyoya giden kabloyu takip edip fişini çek!')])
    s.durum('mac', 'cizgifilm', hedef='kanepe', varinca=1, yaklasma=0.8, varisHareketi='Alkis',
            plan='Radyo sustu: maçı izlemeye gidiyor!')
    s.kaza('sagir', 'Radyo sonuna kadar açıldı: babanın kulağı çınladı, maç duyulmuyor!', nereye='radyo', iz='Kablo')
    s.kaza('mac', 'GOOOL... EYVAH! Yanlış fiş: maç yayını tam gol anında kesildi!', nereye='priz', iz='Kablo')
    return s


def s53():
    s = Seviye(53, 'D2_53_BalkonCicek', 'Balkon', 'B', 'T10',
               'Ters gün! Anneye çiçek hediye edecek: kurdeleyi kesip çiçeği sulamak istiyor.',
               'Kurdele kesildi, çiçek sulandı: anne çocuğa sımsıkı sarıldı!', 'b4Cicek', ozel=1)
    s.yer(Y('Masa', 0.3, 0, 0.5), Y('YnSebil', 0.40, 0.72, 0.58, 45, '', 'icecek=su'),
          Y('YnBardak', -1.4, 0, 1.15, 0, 'bardak'),
          Y('BahceSaksi1', 1.25, 0, -0.1, 0, 'saksi'),
          Y('YnMakas', -0.05, 0.73, 0.35, 30, 'makas', 'mod=Kes;olayEsya=kurdele;olayYer=kesildi'),
          Y('D2_Firilak', -1.6, 0, -1.0, 30, 'firilak'),
          Y('BahceSaksi2', -1.9, 0, 1.3, 0, 'saksi2'))
    s.cocuk(-0.6, -1.0, 30)
    s.durum('kurdele', 'fiyonk', hedef='saksi', varinca=2, sureDolunca='disle', agir=20, istek=('cicek',),
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Sonraki', 'su'),
                   GIZLI('firilak', 'Fırıldağı çiçeğin yanına dikti: anneye çifte hediye!')],
            ipucu=[('makas', '', 'Masadaki makasla hediye kurdelesini kes.')])
    s.durum('su', 'sulama', hedef='saksi', varinca=2, sureDolunca='kurudu', agir=18,
            plan='Kurdele tamam! Şimdi çiçeği sulamak istiyor.',
            gecis=[G('Dokunuldu', 'bardak', 'doldu', 'Sonraki', 'sula'),
                   G('Dokunuldu', 'bardak', 'tasti', 'Kaza', 'tasti', hemen=True),
                   GIZLI('firilak', 'Fırıldağı çiçeğin yanına dikti: anneye çifte hediye!')],
            ipucu=[('bardak', 'muslukYuvasi', 'Boş bardağı su sebilinin musluğunun altına koy.'),
                   ('sebil', '', 'Sebile dokun, bardağı taşırmadan yeşil çizgiye kadar doldur.')])
    s.durum('sula', 'b4Cicek', hedef='bardak', varinca=1, kosar=True, yaklasma=0.4, varincaAl='bardak', varisHareketi='Sula:saksi',
            plan='Bardak doldu! Koşup alıyor.')
    s.kaza('disle', 'Kurdeleyi dişiyle koparmaya çalıştı: saksı devrildi, toprak balkona saçıldı!', nereye='saksi', iz='Su')
    s.kaza('kurudu', 'Çiçeği hortumla sulamaya kalktı: balkon göle döndü!', nereye='saksi', iz='Su')
    s.kaza('tasti', 'Bardak taştı: su sebilden balkona şırıl şırıl aktı!', nereye='bardak', iz='Su')
    return s


def s54():
    s = Seviye(54, 'D2_54_KilerRecel', 'Mutfak', 'A', 'T11',
               'Taburesini rafa dayadı: koca çilek reçeli kavanozuna tırmanacak!',
               'Poğaça kokusu mutfağı sardı: çocuk reçeli unutup sofraya oturdu!', 'kurabiye')
    s.kamera2((4.7, 2.4, -1.3), (6.0, 0.6, 0.4), 'kam.kiler2', 'KİLER · KAM 2')
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9),
          Y('D2_KilerRafi', -0.35, 0, 1.95), Y('MtfKavanoz', -0.35, 1.27, 1.92, 0, 'recel', kilitli=True),
          Y('MtfTabure', 0.1, 0, 1.3, 20, 'tabure'),
          Y('YnKoliBandi', 1.6, 0, -1.2, 30, 'koliBandi', 'olayEsya=recel;olayYer=bantlandi'),
          Y('Masa', -0.7, 0, -0.4), Y('Sandalye', -0.7, 0, -0.98, 180),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('D2_MasaVantilator', 6.5, 0, 0.9, 39, 'vantilator'),
          Y('D2_KurabiyeTepsi', 5.4, 0, -0.2, 0, 'kurabiyeTepsi'),
          Y('D2_SoganSepeti', 6.9, 0, -0.5, 0, 'sogan'))
    s.cocuk(-0.9, -1.5, 30)
    s.durum('recel', 'kurabiye', hedef='tabure', varinca=2, sureDolunca='recelGolu', agir=22, istek=('yiyecek', 'koku'),
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'sofra'),
                   G('Dokunuldu', 'koku', 'kotuKoku', 'Kaza', 'hapsu', hemen=True),
                   G('Dokunuldu', 'recel', 'bantlandi', 'Basari', hareket='Kikir', alir=True, gizli=True,
                     bitis='Kavanozun kapağını bantladın: çocuk açamadı, kavanoza sarılıp güldü!')],
            ipucu=[('kurabiyeTepsi', 'vantilatorOnu', 'KAM 2 ile kilere geç, poğaça tepsisini vantilatörün önüne koy.')])
    s.durum('sofra', 'kurabiye', hedef='masa', varinca=1, kosar=True, yaklasma=0.7, varisHareketi='Sevinc',
            plan='Mmm, sıcak poğaça kokusu! Sofraya koşuyor!')
    s.kaza('recelGolu', 'Kavanoz raftan kaydı: mutfakta çilek reçeli gölü!', nereye='tabure', iz='Krema')
    s.kaza('hapsu', 'Soğan kokusu! HAPŞUUU: kavanoz raftan uçtu, her yer reçel!', nereye='tabure', iz='Krema')
    return s


def s55():
    s = Seviye(55, 'D2_55_RecelPanik', 'Mutfak', 'A', 'T14',
               'Delilleri karart! Reçelli kırıntılar, camda el izi, ağzı reçel: anne 35 saniyede burada!',
               'Yerler süpürüldü, yüz silindi, cam parlıyor: anne hiçbir şey anlamadı!', 'kurabiye')
    s.anne(35, 2.15, -1.72)  # A4 zorluk 2026-12-22: 30 → 35
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('MtfTezgahCekmeceli', 1.95, 0, 0.75, 90),
          Y('D2_BuharliCam', -0.1, 1.12, 2.22, 0, 'firinCami', 'olayEsya=firinCami'),
          Y('Masa', -0.7, 0, -0.4), Y('YnPecete', -0.6, 0.73, -0.35, 20, 'pecete'),
          Y('YnKirinti', 0.4, 0, 0.9, 0, 'kirinti1'), Y('YnKirinti', -0.2, 0, 0.6, 50, 'kirinti2'),
          Y('YnKirinti', 0.7, 0, -0.3, 100, 'kirinti3'), Y('YnKirinti', 0.1, 0, -1.2, 150, 'kirinti4'),
          Y('YnRobotSupurge', 1.75, 0, -1.6, 315, 'supurge'),
          Y('YnYuzSilme', 0, 0, 0),
          Y('D2_Kosul', 0, 0, 0, 0, 'kosul', 'kosullar=Dokunuldu supurge temizledi|Dokunuldu yuz silindi|Dokunuldu firinCami buharSilindi'),
          Y('Kedi', -1.6, 0.01, -0.6, 60, 'kedi'))
    s.cocuk(-1.2, 0.6, 120)
    kz = [G('Dokunuldu', 'kosul', 'tamam', 'Basari'), G('Dokunuldu', 'supurge', 'carpti', 'Kaza', 'carpti', hemen=True),
          G('Dokunuldu', 'supurge', 'kaptanKedi', 'Basari', hareket='Kikir+Alkis', gizli=True,
            bitis='Kedi süpürgenin kaptanı oldu: çocuk kahkahalarla izliyor, delil kalmadı!')]
    s.durum('panik', 'kurabiye', istek=('pecete',), anneKaza='anneGordu',
            gecis=[G('Konuldu', 'pecete', 'cocuk', 'Sonraki', 'silYuz', alir=True)] + kz,
            ipucu=[('supurge', '', 'Robot süpürgeye dokun, yerdeki kırıntıları süpür.'),
                   ('firinCami', '', 'Dolabın üstündeki camda kalan reçelli el izini parmağınla sil.'),
                   ('pecete', 'cocuk', 'Masadaki peçeteyi çocuğa ver, reçelli ağzını sil.')])
    s.durum('silYuz', 'kurabiye', anneKaza='anneGordu', plan='Peçeteyi aldı: reçelli yüzünü sil!',
            gecis=[G('Dokunuldu', 'yuz', 'silindi', 'Sonraki', 'son')] + kz,
            ipucu=[('yuz', '', 'Açılan pencerede çocuğun reçelli yüzünü parmağınla sil.')])
    s.durum('son', 'kurabiye', anneKaza='anneGordu', plan='Yüz tertemiz! Kalan delilleri kaldır.',
            gecis=kz,
            ipucu=[('supurge', '', 'Robot süpürgeye dokun, yerdeki kırıntıları süpür.'),
                   ('firinCami', '', 'Dolabın üstündeki camda kalan reçelli el izini parmağınla sil.')])
    s.kaza('anneGordu', 'Anne kapıda: kırıntılar, el izi, reçelli bir surat… yakalandık!', iz='Krema')
    s.kaza('carpti', 'Bam! Süpürge çocuğa çarptı: reçelli kırıntılar her yere saçıldı!', nereye='supurge', iz='Krema')
    return s


def s56():
    s = Seviye(56, 'D2_56_AtolyeFinal', 'CatiGaraj', 'B', 'T12',
               'Final! Atölyede üç plan: fişe takılı zımpara, kırmızı boya ve merdivenden atlayış!',
               'Fiş çekildi, cam silindi, minder şişti: çocuk güvenle zıplıyor!', 'd2Boya', tur=2)
    s.yer(Y('D2_CalismaTezgahi', 0.6, 0, 1.8),
          Y('D2_BuharliCam', 0.35, 0.94, 2.02, 0, 'buharliAyna'),
          Y('D2_UcluPriz', -0.45, 0, 2.05, 0, 'priz', 'dogru=1;simge=muzik,ampul,priz;tohum=56'),
          Y('D2_BoyaKutusu', 1.55, 0, 0.1, 0, 'boyaKutusu'),
          Y('D2_SismeMinder', -0.85, 0, -0.35, 15, 'minder'),
          Y('D2_ElPompasi', 0.3, 0, -1.15, 160, 'pompa', 'olayEsya=minder;etkiKimlik=minder;bant=0.68,0.86'),
          Y('KurmaliAraba', 0.9, 0, -0.8, 40, 'araba'),
          Y('KucukHali', -0.2, 0, 0.3))
    s.cocuk(0.5, -1.3, 340)
    giz = GIZLI('araba', 'Kurmalı arabasını verdin: atölye yarışı başladı, tehlike unutuldu!')
    s.durum('priz', 'priz', hedef='priz', varinca=2, sureDolunca='talas', agir=18, istek=('araba',),
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'boya'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'karanlik', hemen=True), giz],
            ipucu=[('priz', '', 'Üçlü prizden zımpara makinesinin fişini çek.')])
    s.durum('boya', 'd2Boya', hedef='boyaKutusu', varinca=2, sureDolunca='boyaFirtina', agir=18,
            plan='Fiş çekildi: şimdi kırmızı boyaya gidiyor!',
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'merdiven'),
                   G('Dokunuldu', 'buharliAyna', 'buharTamSilindi', 'Sonraki', 'merdiven'), giz],
            ipucu=[('buharliAyna', '', 'Tezgâhtaki tozlu camı sil: çocuk kendi yansımasına dalsın.')])
    s.durum('merdiven', 'd2Minder', hedef='minder', varinca=2, sureDolunca='atladi', agir=12,  # A4: final tepesi 16 → 12
            plan='Yansımasına güldü, şimdi çatı merdiveninden atlayacak!',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'zipla'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True), giz],
            ipucu=[('pompa', '', 'Şişme minderi pompayla şişir: yumuşak iniş olsun.')])
    s.durum('zipla', 'd2Minder', hedef='minder', varinca=1, kosar=True, yaklasma=0.45, varisHareketi='Heyecan',
            plan='Minder kocaman! Güvenli zıplama zamanı!')
    s.kaza('talas', 'Zımpara çalıştı: çatı katı talaş fırtınasına döndü!', nereye='priz', iz='Toz')
    s.kaza('karanlik', 'Yanlış fiş: çatı katının ışıkları söndü, çocuk boya kutusuna bastı!', nereye='boyaKutusu', iz='BoyaKovasi')
    s.kaza('boyaFirtina', 'Fırçayı kaptı: atölye kırmızı puantiyeli oldu!', nereye='boyaKutusu', iz='BoyaKovasi')
    s.kaza('atladi', 'Sönük mindere atladı: POF! Toz bulutu yükseldi!', nereye='minder', iz='Toz')
    s.kaza('patladi', 'GÜM! Minder fazla şişti, patladı!', nereye='minder', iz='PatlakSimit')
    return s


def s57():
    s = Seviye(57, 'D2_57_KapiBalon', 'Koridor', 'A', 'T15',
               'Balon demetine tutunup dış kapıdan uçacak!',
               'Balonlar tavanda, annenin çantası kapalı: çocuk balonlara el sallıyor!', 'fiyonk')
    s.yer(Y('KrdKonsol', 0.94, 0, 1.75, 90), Y('YnMakas', 0.95, 0.81, 1.55, 90, 'makas',
                                                'mod=Kes;olayEsya=ip;olayYer=kesildi;etkiKimlik=balon'),
          Y('YnSekerSepeti', -0.6, 0, 2.3, 0, 'balon'),
          Y('KrdPortmanto', 1.2, 0, -0.55, 90),
          Y('D2_MakyajCantasi', -0.75, 0, 0.2, 30, 'canta', 'ac=0;olayEsya=canta'),
          Y('B3_SihirSapkasi', 0.85, 0, -1.6, 20, 'sapka'),
          Y('KrdTerlik', -0.3, 0, 1.15, 15, 'terlik1'))
    s.cocuk(0.0, -1.9, 0)
    giz = GIZLI('sapka', 'Sihirbaz şapkasını taktı: "Balonlar, gelin!" diye büyü yapıyor!')
    s.durum('kapi', 'fiyonk', hedef='balon', varinca=2, sureDolunca='uctu', agir=20, istek=('sapka',),
            gecis=[G('Dokunuldu', 'ip', 'kesildi', 'Sonraki', 'canta'), giz],
            ipucu=[('makas', '', 'Konsoldaki makasla balonları tutan ipi kes.')])
    s.durum('canta', 'ruj', hedef='canta', varinca=2, sureDolunca='pudra', agir=18,
            plan='Balonlar uçtu! Şimdi annenin açık çantasına dalacak.',
            gecis=[G('Dokunuldu', 'canta', 'fermuarKapali', 'Sonraki', 'bak'), giz],
            ipucu=[('canta', '', 'Annenin çantasının fermuarını kapat.')])
    s.durum('bak', 'fiyonk', hedef='balon', varinca=1, yaklasma=0.8, varisHareketi='EtrafaBak',
            plan='Çanta kapandı: balonları seyre daldı.')
    s.kaza('uctu', 'Balonlara tutundu, kapıyı açtı: komşular uçan çocuğu alkışlıyor!', nereye='disKapi', iz='Bant')
    s.kaza('pudra', 'Çantadan pudra kutusunu kaptı: koridor pembe bulut!', nereye='canta', iz='Pudra')
    return s


def s58():
    s = Seviye(58, 'D2_58_BisikletPompa', 'Balkon', 'A', 'T10',
               'Korkuluğun dibindeki kuş yemliğine uzanmak için saksılara tırmanacak!',
               'Minder tam kıvamında şişti: çocuk zıplaya zıplaya kuşlara el sallıyor!', 'd2KusYemligi')
    s.yer(Y('D2_KusYemligi', 1.85, 0, 1.15, 0, 'kusYemligi'),
          Y('BahceSaksi1', 1.3, 0, 1.3, 0, 'saksi1'), Y('BahceSaksi2', 2.0, 0, 0.5, 0, 'saksi2'),
          Y('D2_SismeMinder', -0.6, 0, 0.4, 10, 'minder'),
          Y('D2_ElPompasi', 0.35, 0, -0.75, 30, 'pompa', 'olayEsya=minder;etkiKimlik=minder;bant=0.64,0.78'),
          Y('Masa', -1.4, 0, 1.0), Y('BahceTopu', 1.25, 0, -0.25, 0, 'top'))
    s.cocuk(-0.3, -1.1, 40)
    s.durum('yemlik', 'd2KusYemligi', hedef='kusYemligi', varinca=2, sureDolunca='saksi', agir=22, istek=('top',),
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'zipla'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True),
                   GIZLI('top', 'Topu verdin: kuşlarla top oyunu başladı!')],
            ipucu=[('pompa', '', 'Pompayla şişme minderi şişir: yeşil bant bu kez daha dar!')])
    s.durum('zipla', 'd2Minder', hedef='minder', varinca=1, kosar=True, yaklasma=0.45, varisHareketi='Heyecan',
            plan='Şişme minder! Kuşları bırakıp zıplamaya koşuyor!')
    s.kaza('saksi', 'Saksılara tırmandı: saksılar devrildi, kuşlar havalandı!', nereye='kusYemligi', iz='Su')
    s.kaza('patladi', 'GÜM! Minder patladı: kuşlar korkup kaçtı!', nereye='minder', iz='PatlakSimit')
    return s


def s59():
    s = Seviye(59, 'D2_59_HazineOku', 'CocukOdasi', 'B', 'T14',
               'Kara tahtadaki hazine oku dolabı gösteriyor: çocuk üst raftaki şekerlere tırmanacak!',
               'Ok sandığı gösterdi: çocuk hazine sandığına koşup oyuncakları buldu!', 'd2KaraTahta')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Yatak', 1.38, 0, 0.88),
          Y('D2_KaraTahta', 0.3, 1.0, 1.97, 0, 'tahta', 'hedefler=sandik,pencere,dolap;okEski=2;olayYer=okSandik'),
          Y('KapakliDolap', -1.6, 0, 1.0, 270), Y('Sv8KurabiyeKutusu', -1.6, 0.95, 1.0, 15, 'kurabiye'),
          Y('OyuncakKutusu', 0.75, 0, -0.95, 35, 'oyuncakKutusu'),
          Y('MtfTabure', -0.9, 0, 0.4, 20, 'tabure'),
          Y('B3_SihirSapkasi', 1.4, 0.58, 0.4, 20, 'sapka'),
          Y('OvalHali', 0.0, 0, 0.3))
    s.cocuk(0.6, 0.6, 250)
    s.durum('dolap', 'kurabiye', hedef='kurabiye', varinca=2, sureDolunca='seker', agir=22, istek=('sapka',),
            gecis=[G('Dokunuldu', 'tahta', 'okSandik', 'Sonraki', 'sandik'),
                   G('Dokunuldu', 'tahta', 'okPencere', 'Kaza', 'pencere', hemen=True),
                   GIZLI('sapka', 'Şapkayı taktı: "Kaptan" hazine haritasını yeniden çiziyor!')],
            ipucu=[('tahta', '', 'Kara tahtaya dokun, eski oku sil, oyuncak sandığına yeni ok çiz!')])
    s.durum('sandik', 'sandik', hedef='oyuncakKutusu', varinca=1, kosar=True, yaklasma=0.55, varisHareketi='Sevinc',
            plan='Hazine sandıkta! Ok yönünde koşuyor!')
    s.kaza('seker', 'Tabureyle dolaba tırmandı: şeker yağmuru, yüzü tebeşir tozu!', nereye='kurabiye', iz='Cizim')
    s.kaza('pencere', 'Ok pencereyi gösterdi: çocuk pencere pervazına tırmandı!', nereye='kurabiye', iz='Cizim')
    return s


def s60():
    s = Seviye(60, 'D2_60_UtuFisi', 'Mutfak', 'C', 'T11',
               'Kilerde fişli ütü: çocuk ütünün buhar düğmesine basmaya koşuyor!',
               'Fiş çekildi, arabası bulundu: çocuk ütüyü unutup araba yarışında!', 'priz')
    s.kamera(adi=('kam.kiler', 'KİLER · KAM 3'))
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('YnCamasirMakinesi', -1.05, 0, 1.9),
          Y('KapakliDolap', -0.1, 0, 2.03),
          Y('D2_UtuMasasi', 0.15, 0, 0.45),
          Y('D2_UcluPriz', 1.0, 0, 0.3, 0, 'priz', 'dogru=2;simge=muzik,cark,isin;tohum=60'),
          Y('YnSariCizme', 1.3, 0, -0.8, 200),
          Y('CamasirSepeti', 1.9, 0, 0.6, -30),  # 2026-12-31 açılış kaydı: kedi arabayı çamaşırların arasına gömer
          Y('KurmaliAraba', 1.9, 0.22, 0.6, 30, 'araba', kilitli=True),
          Y('KrdAyakkabiKutusu', -1.6, 0, 0.2, 170), Y('KrdSirtCantasi', 0.2, 0, -1.6, 160),
          Y('Kedi', -1.5, 0.01, -1.2, 60, 'kedi'),
          Y('YnKayit18', 0, 0, 0, 0, '', 'kedi=kedi;esya=araba;sakli=camasirSepeti;mobilya=CamasirSepeti;eylem=gom;sahte=cizme,ayakkabiKutusu,sirtCantasi;eski=-0.55,0.05,1.25;geldi=-1.5,0.01,-1.2;gitti=1.95,0.01,-0.3'))
    s.cocuk(-0.8, -0.5, 60)
    s.durum('utu', 'priz', hedef='priz', varinca=2, sureDolunca='buhar', agir=20, istek=('araba',),
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'araba'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'makine', hemen=True)],
            ipucu=[('priz', '', 'Üçlü prizde ütüye giden sarı kablonun fişini çek.')])
    s.durum('araba', 'cark', hedef='priz', varinca=0, istek=('araba',),
            plan='Ütü sustu ama kurmalı arabasını arıyor: kedi nereye sakladı?',
            gecis=[G('Konuldu', 'araba', 'cocuk', 'Basari', alir=True)],
            ipucu=[('camasirSepeti', '', 'Kayıtta kedi arabayı çamaşır sepetine gömdü: sepete dokun.'),
                   ('araba', 'cocuk', 'Kurmalı arabayı çocuğa ver.')])
    s.kaza('buhar', 'Ütünün buhar düğmesine bastı: kiler sauna oldu!', nereye='priz', iz='Buhar')
    s.kaza('makine', 'Yanlış fiş: çamaşır makinesi durdu, köpük taştı!', nereye='priz', iz='Kablo')
    return s


SEVIYELER = [s51, s52, s53, s54, s55, s56, s57, s58, s59, s60]
