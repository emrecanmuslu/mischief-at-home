# -*- coding: utf-8 -*-
"""Dünya 2 · Paket 4 · Seviye 71–80 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d2_uret.py 4"""
from d2_ortak import Seviye, Y, G, GIZLI

KAM2 = ((4.7, 2.4, -1.3), (6.0, 0.6, 0.4))


def s71():
    s = Seviye(71, 'D2_71_CatiMerdiven', 'Koridor', 'A', 'T15',
               'Çatı kapağı açık: çocuk tabureyle çatı merdivenine tırmanacak!',
               'Çatı kapağı sürgülendi: çocuk merdiveni bırakıp kediyle oynuyor!', 'tabure')
    s.kamera2(*KAM2, 'kam.cati2', 'ÇATI · KAM 2')
    s.yer(Y('KrdKonsol', 0.94, 0, 1.75, 90), Y('KrdPortmanto', 1.2, 0, -0.55, 90),
          Y('MtfTabure', -0.6, 0, 1.6, 20, 'tabure'),
          Y('Kedi', 0.5, 0.01, -1.2, 300, 'kedi'),
          Y('Yumak', -0.6, 0.08, -0.3, 0, 'yumak'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('B4_Pencere', 6.0, 1.0, 1.47, 0, 'catiKapagi', 'acik=1'),
          Y('BahceKova', 6.9, 0, 0.9, 0))
    s.cocuk(0.0, -2.0, 0)
    giz = GIZLI('yumak', 'Yumağı verdin: kedinin peşinde koridor turu!')
    s.durum('merdiven', 'tabure', hedef='tabure', varinca=2, sureDolunca='boya', agir=22, istek=('kedi',),
            gecis=[G('Dokunuldu', 'catiKapagi', 'kapali', 'Sonraki', 'kedi'), giz],
            ipucu=[('catiKapagi', '', 'KAM 2 ile çatıya geç, açık çatı kapağına dokunup kapat.')])
    s.durum('kedi', 'kedi', hedef='kedi', varinca=1, yaklasma=0.6, varisHareketi='Sev',
            plan='Kapak kapandı! Kediyi sevmeye gidiyor.')
    s.kaza('boya', 'Tabureyle merdivene tırmandı: çatıdaki boya kovası koridora devrildi!', nereye='tabure', iz='BoyaKovasi')
    return s


def s72():
    s = Seviye(72, 'D2_72_HazineFinal', 'CatiGaraj', 'B', 'T12',
               'Final! Hazine oku boya dolabını gösteriyor, pikap fişte, sandıktan atlayış sırada!',
               'Ok sandıkta, fiş çekili, minder şişik: hazine avı güvenle bitti!', 'harita', tur=2)
    s.yer(Y('D2_CalismaTezgahi', 0.6, 0, 1.8),
          Y('D2_KaraTahta', 0.55, 1.35, 2.15, 0, 'tahta', 'hedefler=sandik,pencere,dolap;okEski=2;olayYer=okSandik'),
          Y('D2_BoyaKutusu', 0.95, 0.94, 1.8, 0, 'boyaKutusu'),  # gece denetimi 2026-12-27: tezgahın kenarındaydı (x 1,3), düşüp kayboluyordu; çocuk ilk hedefe hiç yürümüyordu
          Y('D2_UcluPriz', -0.2, 0, 1.95, 0, 'priz', 'dogru=2;simge=ampul,cark,muzik;tohum=72'),
          Y('B5_OyuncakSandigi', 1.6, 0, 0.0, 270),
          Y('D2_SismeMinder', 0.6, 0, -0.6, 15, 'minder'),
          Y('D2_ElPompasi', 0.2, 0, -0.1, 160, 'pompa', 'olayEsya=minder;etkiKimlik=minder;bant=0.66,0.82'),
          Y('BahceTopu', -1.2, 0, 0.4, 0, 'top'))
    s.cocuk(-0.6, -1.4, 30)
    giz = GIZLI('top', 'Topu verdin: hazine avı top avına döndü!')
    s.durum('ok', 'harita', hedef='boyaKutusu', varinca=2, sureDolunca='boya', agir=18, istek=('top',),
            gecis=[G('Dokunuldu', 'tahta', 'okSandik', 'Sonraki', 'pikap'),
                   G('Dokunuldu', 'tahta', 'okPencere', 'Kaza', 'pencere', hemen=True), giz],
            ipucu=[('tahta', '', 'Tahtadaki oku sil, oyuncak sandığına yeni ok çiz.')])
    s.durum('pikap', 'muzik', hedef='priz', varinca=2, sureDolunca='disko', agir=18,
            plan='Ok sandığı gösterdi ama yolda pikabın fişi var!',
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'atla'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'disko', hemen=True), giz],
            ipucu=[('priz', '', 'Pikaba giden kabloyu takip edip fişini çek.')])
    s.durum('atla', 'd2Minder', hedef='minder', varinca=2, sureDolunca='atladi', agir=16,
            plan='Fiş çekildi! Şimdi sandığın üstünden atlayacak!',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'zipla'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True), giz],
            ipucu=[('pompa', '', 'Şişme minderi pompayla şişir: yumuşak iniş.')])
    s.durum('zipla', 'sandik', hedef='minder', varinca=1, kosar=True, yaklasma=0.45, varisHareketi='Heyecan',
            plan='Minder hazır: hazine avcısı güvenle zıplıyor!')
    s.kaza('boya', 'Boya dolabını hazine sandı: çatı katı kıpkırmızı!', nereye='boyaKutusu', iz='BoyaKovasi')
    s.kaza('pencere', 'Ok pencereyi gösterdi: çocuk çatı penceresine tırmandı!', nereye='boyaKutusu', iz='Toz')
    s.kaza('disko', 'Pikap son ses: çatı katı diskoya döndü, kablolar dolandı!', nereye='priz', iz='Kablo')
    s.kaza('atladi', 'Sönük mindere atladı: POF! Toz bulutu!', nereye='minder', iz='Toz')
    s.kaza('patladi', 'GÜM! Minder patladı!', nereye='minder', iz='PatlakSimit')
    return s


def s73():
    s = Seviye(73, 'D2_73_GeceEbeveyn', 'EbeveynOdasi', 'A', 'T16',
               'Gece! Baba uyuyor: çocuk gıcırtılı ördeği sıkıp valizi karıştıracak!',
               'Ördek sandıkta, valiz kapalı: baba mışıl mışıl, çocuk da esniyor!', 'ay', tur=2, gece=True)
    s.yer(Y('D2_CiftYatak', -1.2, 0, 1.35), Y('YnUyuyanBaba', -1.2, 0.58, 1.25, 90, 'baba', 'gurultululer=ordek,anahtar;minder=yastik'),
          Y('KucukDolap', 0.1, 0, 2.2), Y('MuzikKutusu', 0.1, 0.46, 2.2, 200, 'muzikKutusu'),
          Y('B5_OyuncakSandigi', 1.9, 0, 0.9, 270),
          Y('B5_GicirtiliOrdek', 0.4, 0.01, 0.1, 200, 'ordek'),
          Y('KoltukMinderi', 0.9, 0, -0.6, 20, 'yastik'),
          Y('D2_TatilValizi', 1.4, 0, -1.3, 20, 'valiz', 'ac=0;sessiz=1;olayEsya=valiz'))
    s.cocuk(-0.6, -1.3, 40)
    uyan = [G('Dokunuldu', 'baba', 'uyandi', 'Kaza', 'babaUyandi', hemen=True),
            G('Dokunuldu', '', 'gicirdadi', 'Kaza', 'gicirti', hemen=True),
            G('Dokunuldu', 'muzikKutusu', 'kuruldu', 'Basari', gizli=True, bitis='Ninni çaldı: baba da çocuk da mışıl mışıl!', bitisAnahtar='ninni')]
    s.durum('ordek', 'b5Ordek', hedef='ordek', varinca=2, sureDolunca='gicirti', agir=20,
            gecis=[G('Konuldu', 'ordek', 'sandikKapali', 'Sonraki', 'valiz')] + uyan,
            ipucu=[('ordek', 'sandikIci', 'Ördeği sürükle, yavaşça açık sandığa bırak.'),
                   ('sandik', '', 'Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.')])
    s.durum('valiz', 'd2Valiz', hedef='valiz', varinca=2, sureDolunca='corap', agir=18,
            plan='Ördek sustu! Şimdi babanın valizini karıştıracak!',
            gecis=[G('Dokunuldu', 'valiz', 'fermuarKapali', 'Sonraki', 'uyku')] + uyan,
            ipucu=[('valiz', '', 'Valizin fermuarını yavaşça kapat: hızlı çekersen gıcırdar!')])
    s.durum('uyku', 'ay', hedef='yastik', varinca=1, yaklasma=0.6, varisHareketi='Dusun',
            plan='Her şey sessiz… Minderde esniyor.',
            gecis=uyan,
            ipucu=[('muzikKutusu', '', 'Çocuk mindere gidiyor; istersen komodindeki müzik kutusunu kurup ninni çal.')])
    s.kaza('babaUyandi', 'Baba sıçradı: "Bu saatte kim o?" Gece bitti!', nereye='baba', iz='Corap')
    s.kaza('gicirti', 'VIIIK! Ördeği sıktı: baba yataktan zıpladı!', nereye='ordek', iz='Corap')
    s.kaza('corap', 'Valizdeki çorapları fırlattı: babanın yüzüne çorap yağmuru!', nereye='valiz', iz='Corap')
    return s


def s74():
    s = Seviye(74, 'D2_74_YildizBalkon', 'Balkon', 'A', 'T16',
               'Elektrik kesik! Karanlık balkonda ışıklı balona uzanmak için tabureye tırmanacak!',
               'Balon yükseldi, balkon ışıl ışıl: çocuk yıldızları sayıyor!', 'b5Fener', gece=True)
    s.yer(Y('KaranlikOda', 0, 0, 0),
          Y('B5_Fener', -1.0, 0, 0.7, 250, 'fener', 'pilli'),  # gece denetimi 2026-12-27: ışık alanında (KaranlikOda 1,35 m), yoksa fenere dokunulamıyordu
          Y('YnSekerSepeti', 1.6, 0, 0.9, 0, 'sepet'),
          Y('MtfTabure', 1.2, 0, 0.2, 20, 'tabure'),
          Y('YnMakas', 0.4, 0, -0.6, 60, 'makas', 'mod=Kes;olayEsya=kurdele;olayYer=kesildi;etkiKimlik=sepet'),
          Y('BahceSaksi1', 1.9, 0, -0.6, 0, 'saksi1'),
          Y('B5_AyYastigi', -0.6, 0, 0.5, 30, 'ayYastigi'))
    s.cocuk(-1.5, -0.9, 60)
    giz = GIZLI('ayYastigi', 'Fosforlu ay yastığını verdin: yıldızlara sarılıp uyudu!')
    s.durum('karanlik', 'b5Fener', hedef='tabure', varinca=2, sureDolunca='saksi', agir=20, istek=('ay',),
            gecis=[G('Dokunuldu', 'fener', 'calisti', 'Sonraki', 'kes'), giz],
            ipucu=[('fener', '', 'Fenere dokun: karanlık balkon aydınlansın.')])
    s.durum('kes', 'fiyonk', hedef='tabure', varinca=2, sureDolunca='saksi', agir=18,
            plan='Işık geldi! Çocuk hâlâ tabureye gidiyor!',
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Sonraki', 'yildiz'), giz],
            ipucu=[('makas', '', 'Yerdeki makasla ışıklı balonun kurdelesini kes.')])
    s.durum('yildiz', 'yildiz', hedef='sepet', varinca=1, yaklasma=0.7, varisHareketi='EtrafaBak',
            plan='Balon yükseldi! Yıldızları izliyor.')
    s.kaza('saksi', 'Tabureden uzandı: saksı devrildi, karanlıkta çat!', nereye='tabure', iz='Kirilma')
    return s


def s75():
    s = Seviye(75, 'D2_75_TarcinSutu', 'Mutfak', 'B', 'T16',
               'Gece yarısı! Buzdolabındaki çikolatalı pastaya sinsi sinsi sokuluyor!',
               'Tarçınlı süt kokusu: çocuk kupasını alıp esneye esneye yatağa!', 'kek', gece=True)
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93),
          Y('Masa', -0.4, 0, -0.3), Y('YnTermos', -0.55, 0.73, -0.25, 180),
          Y('YnKupa', 0.9, 0, -0.2, 0, 'kupa'),
          Y('D2_MasaVantilator', 1.3, 0, -1.0, 73, 'vantilator', 'iyi=kupa,lavanta'),
          Y('MtfElma', -0.2, 0.73, -0.5, 0, 'elma'))
    s.cocuk(0.6, -1.5, 330)
    giz = GIZLI('elma', 'Elmayı verdin: pastayı unuttu, kıtır kıtır!')
    s.durum('pasta', 'kek', hedef='buzdolabi', varinca=2, sureDolunca='pasta', agir=22, istek=('icecek', 'koku'),
            gecis=[G('Dokunuldu', 'kupa', 'doldu', 'Sonraki', 'koku'),
                   G('Dokunuldu', 'kupa', 'tasti', 'Kaza', 'tasti', hemen=True), giz],
            ipucu=[('kupa', 'termosYeri', 'Kupayı termosun ağzının altına koy.'),
                   ('termos', '', 'Termosa dokun: tarçınlı sütü taşırmadan yeşil çizgiye kadar doldur.')])
    s.durum('koku', 'kupa', hedef='buzdolabi', varinca=2, sureDolunca='pasta', agir=18,
            plan='Süt hazır ama çocuk hâlâ buzdolabında!',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'esne'), giz],
            ipucu=[('kupa', 'vantilatorOnu', 'Sıcak kupayı vantilatörün önüne koy: tarçın kokusu yayılsın.')])
    s.durum('esne', 'ay', hedef='kupa', varinca=1, kosar=True, yaklasma=0.45, varincaAl='kupa', varisHareketi='Ic',
            plan='Mmm, tarçın! Kupasını almaya geliyor.')
    s.kaza('pasta', 'Buzdolabını açtı: çikolatalı pasta yüzüne, dondurma yere!', nereye='buzdolabi', iz='Dondurma')
    s.kaza('tasti', 'Süt taştı: masa tarçınlı göl!', nereye='kupa', iz='Dondurma')
    return s


def s76():
    s = Seviye(76, 'D2_76_GeceMisir', 'Salon', 'A', 'T16',
               'Delilleri karart! Gece yarısı çizgi film açık, mısır dökülmüş, çocuk uyanık: anne 28 saniyede salonda!',
               'TV kapandı, mısırlar süpürüldü, minder battaniyeli: çocuk kıvrılıp uyudu, anne melek gibi bir çocuk buldu!', 'kurabiye', gece=True)
    s.anne(28, 2.15, -1.72)  # A4 zorluk 2026-12-22: 22 → 28
    # sapma tamamlandı (2026-12-20): açık TV + pilli kumanda ve Koşul Birleştir (üç iş, sıra serbest)
    s.yer(Y('Kanepe', -0.55, 0, 1.9), Y('Televizyon', 1.6, 0, 2.2, 0, '', 'tvAcik'), Y('Lamba', -2.1, 0, 2.1),
          Y('OvalHali', -0.2, 0, 0.3),
          Y('Kumanda', -1.4, 0, 0.85, 40, 'kumanda', 'pilli'),
          Y('YnKirinti', 0.3, 0, 0.6, 0, 'misir1'), Y('YnKirinti', -0.5, 0, 0.1, 60, 'misir2'),
          Y('YnKirinti', 0.8, 0, -0.3, 120, 'misir3'), Y('YnKirinti', -0.1, 0, -0.8, 170, 'misir4'),
          Y('YnRobotSupurge', 1.3, 0, -0.55, 315, 'supurge'),
          Y('YnOrtu', 1.2, 0, 0.9, 20, 'ortu', 'hedef=yastik'),
          Y('KoltukMinderi', -0.55, 0, 1.15, 0, 'yastik'),
          Y('D2_Kosul', 0, 0, 0, 0, 'kosul', 'kosullar=Dokunuldu kumanda tvKapatti|Dokunuldu supurge temizledi|Konuldu ortu yastik'),
          Y('Kedi', -1.6, 0.01, -0.5, 60, 'kedi'))
    s.cocuk(-1.25, 0.55, 150)
    kz = [G('Dokunuldu', 'kosul', 'tamam', 'Basari'),
          G('Dokunuldu', 'supurge', 'carpti', 'Kaza', 'carpti', hemen=True),
          G('Dokunuldu', 'supurge', 'kaptanKedi', 'Basari', hareket='Kikir+Alkis', gizli=True, bitis='Kaptan Kedi süpürgede: çocuk kıkırdarken mısırlar yok oldu!', bitisAnahtar='kedi')]
    s.durum('panik', 'kurabiye', istek=('uyku',), anneKaza='anneGordu', gecis=kz,
            ipucu=[('kumanda', '', 'Kumandaya dokun: gece yarısı çizgi filmini kapat.'),
                   ('supurge', '', 'Robot süpürgeye dokun, yerdeki mısırları süpür.'),
                   ('ortu', '', 'Battaniyeyi kanepenin önündeki minderin üstüne ser: uyku köşesi hazır olsun.')])
    s.kaza('anneGordu', 'Anne salonda: TV açık, mısırlar yerde, çocuk uyanık… yakalandık!', iz='Toz')
    s.kaza('carpti', 'Bam! Süpürge çocuğa çarptı: mısırlar havaya saçıldı!', nereye='supurge', iz='Toz')
    return s


def s77():
    s = Seviye(77, 'D2_77_GeceCamasir', 'Banyo', 'A', 'T16',
               'Gece kilerde çamaşır makinesini çalıştırıp spor ayakkabıları yıkayacak!',
               'Makine kilitli, kurutucu fişten çekili: ev sessiz, çocuk uykuya!', 'cark', tur=2, gece=True)
    s.kamera(adi=('kam.kiler1', 'KİLER · KAM 1'))
    s.kamera2(*KAM2, 'kam.banyo2', 'BANYO · KAM 2')
    s.yer(Y('YnCamasirMakinesi', 0.6, 0, 1.15, 0, '', 'mod=Kadran;olayEsya=makineKilit;olayYer=kilitlendi;hedefAci=90'),
          Y('D2_KilerRafi', -0.7, 0, 1.25), Y('CamasirSepeti', -1.1, 0, -0.5),
          Y('KrdTerlik', 0.2, 0, -0.6, 30, 'terlik'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('D2_UcluPriz', 6.2, 0, 1.4, 0, 'priz', 'dogru=1;simge=ay,kurutucu,ampul;tohum=77'),
          Y('YnKurutmaMakinesi', 6.85, 0, 1.27),  # D2-34: fişli kurutucu; mavi kablosu prizin mavi fişine (modelde, bu yerleşime göre)
          Y('D2_KurutmaAski', 7.0, 0, -0.35, 90),  # süs, öne alındı
          Y('SigortaKutusu', 5.7, 1.3, 1.54, 0))  # sapma tamamlandı (2026-12-20): bedelli ana şalter (KAM 2)
    s.cocuk(-0.6, -1.0, 30)
    s.durum('makine', 'cark', hedef='camasirMakinesi', varinca=2, sureDolunca='gumgum', agir=20, istek=('uyku',),
            gecis=[G('Dokunuldu', 'makineKilit', 'kilitlendi', 'Sonraki', 'fis'),
                   G('Dokunuldu', 'makineKilit', 'tasti', 'Kaza', 'gumgum', hemen=True),
                   GIZLI('terlik', 'Terliğini giydirdin: makine yerine yatağa paytak paytak!')],
            ipucu=[('makineKapagi', '', 'Makinenin açık kapağına dokunup kapat.'),
                   ('camasirMakinesi', '', 'Makinenin çocuk kilidi kadranını kilit ayarına çevir.')])
    s.durum('fis', 'priz', hedef='camasirMakinesi', varinca=2, sureDolunca='kurutucu', agir=18,
            plan='Makine kilitli! Ama yan banyodaki kurutucuyu çalıştıracak!',
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'uyu'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'karanlik', hemen=True),
                   G('Dokunuldu', 'salter', 'kapali', 'Basari', hareket='EtrafaBak', karartir=True, bedelSimge='ampul',
                     bitis='Şalteri indirdin: kurutucu sustu ama bütün ev karanlıkta kaldı!', bitisAnahtar='salter'),
                   GIZLI('terlik', 'Terliğini giydirdin: makine yerine yatağa paytak paytak!')],
            ipucu=[('priz', '', 'KAM 2 ile banyoya geç, kurutucunun fişini çek.')])
    s.durum('uyu', 'ay', hedef='terlik', varinca=1, yaklasma=0.6, varisHareketi='Dusun',
            plan='Ev sessiz… Terliklerini bulup yatmaya gidiyor.')
    s.kaza('gumgum', 'Makine çalıştı: spor ayakkabılar GÜM GÜM! Bütün ev uyandı!', nereye='camasirMakinesi', iz='Kablo')
    s.kaza('kurutucu', 'Kurutucu gürledi: çocuk sıcak havada saçları dimdik!', nereye='camasirMakinesi', iz='Kablo')
    s.kaza('karanlik', 'Gece lambasının fişini çektin: karanlıkta korkup ağladı!', nereye='camasirMakinesi', iz='Kablo')
    return s


def s78():
    s = Seviye(78, 'D2_78_GeceBuhar', 'Banyo', 'D', 'T16',
               'Gece! Diş macunuyla buharlı aynaya macun canavarı çizecek; baba yan odada uyuyor!',
               'Ayna silindi, fırça elinde: çocuk sessizce dişlerini fırçalayıp yatmaya gitti!', 'kopuk', gece=True)
    s.kamera2(*KAM2, 'kam.ebeveyn2', 'EBEVEYN ODASI · KAM 2')
    s.yer(Y('Lavabo', -0.5, 0, 1.24),
          Y('D2_BuharliCam', -0.5, 1.05, 1.47, 0, 'buharliAyna'),
          Y('D2_DisMacunu', -0.3, 0.83, 1.25, 20, 'macun'),  # sapma tamamlandı (2026-12-20): tıraş köpüğü/sabun yerine diş macunu + yıldızlı fırça
          Y('YnBardak', 0.4, 0, 0.9, 0, 'bardak'),
          Y('BahceHavlu', 0.9, 0, -0.4, 30, 'havlu'),
          Y('D2_DisFircasi', -1.0, 0, -0.4, 40, 'firca'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('Yatak', 6.0, 0, 0.6), Y('YnUyuyanBaba', 6.0, 0.45, 0.6, 90, 'baba', 'gurultululer=bardak,macun;minder=havlu'))
    s.cocuk(0.3, -0.9, 340)
    uyan = [G('Dokunuldu', 'baba', 'uyandi', 'Kaza', 'babaUyandi', hemen=True)]
    s.durum('ayna', 'kopuk', hedef='macun', varinca=2, sureDolunca='canavar', agir=22, istek=('kopuk',),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'sabun'),
                   G('Dokunuldu', 'buharliAyna', 'buharTamSilindi', 'Sonraki', 'sabun')] + uyan,
            ipucu=[('buharliAyna', '', 'Buharlı aynayı sessizce sil: çizecek yer kalmasın.')])
    s.durum('sabun', 'kopuk', hedef='macun', varinca=2, sureDolunca='canavar', agir=18, istek=('kopuk',),
            plan='Ayna temiz ama diş macununa uzanıyor!',
            gecis=[G('Konuldu', 'firca', 'cocuk', 'Basari', alir=True)] + uyan,
            ipucu=[('firca', 'cocuk', 'Yıldızlı diş fırçasını çocuğa ver: dişlerini kendi fırçalasın.')])
    s.kaza('canavar', 'Diş macununu sıktı: aynada macun canavarı, lavabo naneli!', nereye='macun', iz='Buhar')
    s.kaza('babaUyandi', 'Bardak tangır tungur: baba uyandı, "Kim var orada?"', nereye='macun', iz='Buhar')
    return s


def s79():
    s = Seviye(79, 'D2_79_KaranlikCati', 'CatiGaraj', 'A', 'T16',
               'Elektrik kesik! Karanlık çatıda parti ışığının fişine tırmanıyor!',
               'Fener yandı, priz açıldı, fiş çekildi: parti iptal, çocuk yıldız küresine daldı!', 'ampul', tur=2, gece=True)
    s.yer(Y('KaranlikOda', 0, 0, 0),
          Y('B5_Fener', -1.2, 0, 0.6, 36.5, 'fener', 'pilli'),  # gece denetimi 2026-12-27: fener prize bakar; yanınca ışık konisi prizi aydınlatır (yoksa priz karanlıkta, dokunulamıyordu)
          Y('D2_CalismaTezgahi', 0.6, 0, 1.8),
          Y('D2_UcluPriz', -0.2, 0, 1.95, 0, 'priz', 'dogru=0;simge=muzik,ay,ampul;tohum=79;onKosulEsya=prizKapak;onKosulYer=vidaAcildi'),
          Y('D2_Tornavida', 1.2, 0, -0.3, 70, 'tornavida', 'olayEsya=prizKapak'),
          Y('MtfKarKuresi', 0.3, 0, -0.8, 0, 'karKuresi'),
          Y('KucukHali', -0.2, 0, 0.3))
    s.cocuk(-0.6, -1.4, 30)
    giz = GIZLI('karKuresi', 'Kar küresini verdin: karanlıkta yıldızları sallıyor!')
    s.durum('fener', 'b5Fener', hedef='priz', varinca=2, sureDolunca='disko', agir=20, istek=('ay',),
            gecis=[G('Dokunuldu', 'fener', 'calisti', 'Sonraki', 'vida'), giz],
            ipucu=[('fener', '', 'Fenere dokun: karanlık çatı aydınlansın.')])
    s.durum('vida', 'd2Tornavida', hedef='priz', varinca=2, sureDolunca='disko', agir=18,
            plan='Işık var! Ama priz kutusu vidalı, çocuk çoktan yolda!',
            gecis=[G('Dokunuldu', 'prizKapak', 'vidaAcildi', 'Sonraki', 'fis'), giz],
            ipucu=[('tornavida', '', 'Tornavidaya dokun: priz kutusunun vidasını sök.')])
    s.durum('fis', 'd2UcluPriz', hedef='priz', varinca=2, sureDolunca='disko', agir=16,
            plan='Kapak açıldı: parti ışığının fişini çek!',
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'son'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'karanlik', hemen=True), giz],
            ipucu=[('priz', '', 'Parti ışığına giden kabloyu takip edip fişini çek.')])
    s.durum('son', 'yildiz', hedef='karKuresi', varinca=1, yaklasma=0.5, varisHareketi='EtrafaBak',
            plan='Parti bitti! Kar küresine bakıyor.')
    s.kaza('disko', 'Disko ışığı yandı: bütün ev uyandı, çatı katı dans pisti!', nereye='priz', iz='Kablo')
    s.kaza('karanlik', 'Gece lambasını çektin: çatı zifiri karanlık, çocuk kablolara dolandı!', nereye='priz', iz='Kablo')
    return s


def s80():
    s = Seviye(80, 'D2_80_BuyukFinal', 'EbeveynOdasi', 'A', 'T16',
               'DÜNYA 2 FİNALİ! Gece yarısı büyük kaçış: valiz, balkon kapısı ve yatak!',
               'Valiz kapalı, balkon kilitli, minder yumuşacık: çocuk lavanta kokusunda uyudu!', 'yildiz', tur=2, gece=True)
    s.kamera2(*KAM2, 'kam.balkon2', 'BALKON · KAM 2')
    s.yer(Y('FinalKutlama', 0, 0, 0),
          Y('D2_CiftYatak', -1.2, 0, 1.35), Y('YnUyuyanBaba', -1.2, 0.58, 1.25, 90, 'baba', 'gurultululer=anahtar'),
          Y('KucukDolap', 0.1, 0, 2.2), Y('D2_LavantaKesesi', 0.24, 0.46, 2.2, 20, 'lavanta'),
          Y('D2_ProjeksiyonSaati', -0.05, 0.46, 2.22, 0, 'saat'), Y('Pil', -0.5, 0, 0.45, 60, 'pil'),  # sapma tamamlandı (2026-12-20): pil + projeksiyon saati gizlisi
          Y('D2_TatilValizi', 1.5, 0, 0.9, 250, 'valiz', 'ac=0;sessiz=1;olayEsya=valiz'),
          Y('D2_MasaVantilator', 1.0, 0, -0.2, 58, 'vantilator'),
          Y('D2_SismeMinder', -0.2, 0, -0.4, 10, 'minder'),
          Y('D2_ElPompasi', 0.7, 0, -1.2, 20, 'pompa', 'olayEsya=minder;etkiKimlik=minder'),
          Y('YnSariCizme', 1.9, 0, -0.35, 200),
          Y('CamasirSepeti', 1.75, 0, -1.35),  # 2026-12-31 açılış kaydı: kedi anahtarı çamaşırların arasına gömer
          Y('Anahtar', 1.75, 0.22, -1.35, 30, 'anahtar', kilitli=True),
          Y('KrdAyakkabiKutusu', -1.6, 0, -0.6, 170),
          Y('Kedi', -0.8, 0.01, -1.0, 60, 'kedi'),
          Y('YnKayit18', 0, 0, 0, 0, '', 'kedi=kedi;esya=anahtar;sakli=camasirSepeti;mobilya=CamasirSepeti;eylem=gom;sahte=ayakkabiKutusu,cizme;eski=0.1,0.46,2.05;geldi=-0.8,0.01,-1.0;gitti=0.8,0.01,-2.2'),
          Y('D2_YanOda', 6.0, 0, 0),
          Y('D2_BuharliCam', 6.6, 1.0, 1.47, 0, 'buharliAyna'),
          Y('B3_KapiKilidi', 5.8, 0.86, 1.58),
          Y('BahceSaksi1', 7.1, 0, -0.6, 0, 'saksi1'))
    s.cocuk(0.4, -1.5, 330)
    uyan = [G('Dokunuldu', 'baba', 'uyandi', 'Kaza', 'babaUyandi', hemen=True)]
    galaksi = G('Konuldu', 'pil', 'saatPil', 'Basari', gizli=True, bitisAnahtar='galaksi',
                bitis='Pili saate taktın: tavanda galaksi döndü, baba da çocuk da gülümseyerek uyudu!')
    s.durum('valiz', 'd2Valiz', hedef='valiz', varinca=2, sureDolunca='pelerin', agir=18, istek=('uyku',),
            gecis=[G('Dokunuldu', 'valiz', 'fermuarKapali', 'Sonraki', 'balkon')] + uyan,
            ipucu=[('valiz', '', 'Valizi sessizce fermuarla kapat.')])
    s.durum('balkon', 'kapi', hedef='valiz', varinca=2, sureDolunca='balkonKacis', agir=24,  # A4: dar süre 16 → 24
            plan='Valiz kapandı! Şimdi balkona kaçacak: anahtar nerede?',
            gecis=[G('Dokunuldu', 'kapiKilidi', 'kapali', 'Sonraki', 'yatak')] + uyan,
            ipucu=[('camasirSepeti', '', 'Kayıtta kedi balkon anahtarını çamaşır sepetine gömdü: sepete dokun.'),
                   ('buharliAyna', '', 'KAM 2 ile balkona geç, buğulu cam kapıyı sil.'),
                   ('anahtar', 'kapiKilidi', 'Anahtarı balkon kapısının kilidine tak.')])
    s.durum('yatak', 'd2Minder', hedef='minder', varinca=2, sureDolunca='yatakZipla', agir=16,
            plan='Balkon kilitli! Son plan: yatağa zıplayacak!',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'lavanta'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'patladi', hemen=True), galaksi] + uyan,
            ipucu=[('pompa', '', 'Pompayla şişme minderi şişir.')])
    s.durum('lavanta', 'ay', hedef='minder', varinca=2, sureDolunca='yatakZipla', agir=14,
            plan='Minder yumuşacık! Ama çocuk hâlâ zıplamak istiyor.',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'son'), galaksi] + uyan,
            ipucu=[('lavanta', 'vantilatorOnu', 'Lavanta kesesini vantilatörün önüne koy.')])
    s.durum('son', 'yildiz', hedef='minder', varinca=1, yaklasma=0.45, varisHareketi='Yat:minder',
            plan='Lavanta kokusu… Minderde uykuya dalıyor.')
    s.kaza('pelerin', 'Valizden pelerin çıkardı: süper kahraman babanın üstüne atladı!', nereye='valiz', iz='PatlakSimit')
    s.kaza('balkonKacis', 'Balkon kapısını açtı: gece yarısı balkonda pijama partisi!', nereye='valiz', iz='PatlakSimit')
    s.kaza('yatakZipla', 'Yatakta zıpladı: baba havaya uçtu!', nereye='minder', iz='PatlakSimit')
    s.kaza('patladi', 'GÜM! Minder patladı, baba uyandı!', nereye='minder', iz='PatlakSimit')
    s.kaza('babaUyandi', 'Tangır! Baba sıçradı: "Bu saatte ne oluyor?"', nereye='baba', iz='PatlakSimit')
    return s


SEVIYELER = [s71, s72, s73, s74, s75, s76, s77, s78, s79, s80]
