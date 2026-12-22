# -*- coding: utf-8 -*-
"""Dünya 3 · Paket 7 · Seviye 101–110 (Aşama 6, 2026-12-20). Çalıştır: python -I Araclar/Seviye/d3_uret.py 7"""
from d3_ortak import Seviye, Y, G, GIZLI, KAM2

D = 0.04  # veranda güvertesi


def s101():
    s = Seviye(101, 'D3_101_YuzenKilit', 'YazlikBanyo', 'A', 'T17',
               'Lavanta banyo tuzlarını dökmek için dolaba tırmanacak: dolabın anahtarı küvetin dibinde, tıpa buğulu aynanın arkasında!',
               'Ayna parladı, anahtar yüzdü, dolap kilitlendi: çocuk ördeklerini küvette yüzdürüyor!', 'd3Tipa')
    # sapma tamamlandı (2026-12-20): derin kova yerine gerçek küvet (D3_Kuvet, sağ duvar boyunca), dolap arka duvarın ortasında
    s.yer(Y('Lavabo', -1.0, 0, 1.24),
          Y('D2_BuharliCam', -1.0, 1.05, 1.47, 0, 'buharliAyna', 'cikar=tipa'),
          Y('D3_LastikTipa', -1.0, 0.9, 1.3, 30, 'tipa'),
          Y('D3_Kuvet', 1.1, 0, 0.68, 0, 'kuvet'),
          Y('B2_SuVanasi', 1.1, 0.72, 1.47, 0, 'musluk', 'acik=0'),
          Y('Anahtar', 1.1, 0.12, 0.45, 30, 'anahtar', kilitli=True),
          Y('CekmeceliDolap', 0.0, 0, 1.22, 0, 'banyoDolabi'),
          Y('LastikOrdek', 0.3, 0, -0.8, 40, 'ordek'),
          Y('BanyoPaspasi', -0.1, 0, 0.1, 0))
    s.cocuk(-0.6, -1.0, 40)
    giz = GIZLI('ordek', 'Ördeği verdin: tuzlar unutuldu, küvette ördek yarışı!')
    s.durum('ayna', 'd2Firilak', hedef='kilit', varinca=2, sureDolunca='tuz', agir=24, istek=('su', 'oyuncak'),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'kova'), giz],
            ipucu=[('buharliAyna', '', 'Lavabonun üstündeki buğulu aynayı parmağınla sil: arkasındaki raftan tıpa düşecek.')])
    s.durum('kova', 'd3Kova', hedef='kilit', varinca=2, sureDolunca='tuz', agir=20,
            plan='Tıpa düştü! Ama çocuk hâlâ dolaba tırmanacak.',
            gecis=[G('Dokunuldu', 'kuvet', 'yuzdu', 'Sonraki', 'kilit'), giz],
            ipucu=[('tipa', 'gider', 'Tıpayı küvetin dibindeki gidere tak.'),
                   ('musluk', '', 'Musluğu aç: anahtar suyla yüzeye çıksın.')])
    s.durum('kilit', 'kilit', hedef='kilit', varinca=2, sureDolunca='tuz', agir=16,
            plan='Anahtar yüzdü! Çocuk dolabın kapağına uzanıyor!',
            gecis=[G('Konuldu', 'anahtar', 'kilit', 'Sonraki', 'oyna'), giz],
            ipucu=[('anahtar', 'kilit', 'Yüzen anahtarı al, banyo dolabının kilidine tak.')])
    s.durum('oyna', 'd3Kova', hedef='kuvet', varinca=1, yaklasma=0.55, varisHareketi='Heyecan',
            plan='Dolap kilitli! Küvetteki suya dönüyor.')
    s.kaza('tuz', 'Dolaba tırmandı: lavanta tuzları küvete, banyo mor köpük denizi!', nereye='kilit', iz='Buhar')
    return s


def s102():
    s = Seviye(102, 'D3_102_SismeKablo', 'PlajAvlu', 'A', 'T23',
               'Elektrikli pompayla dev şişme havuzu patlayana kadar şişirecek!',
               'Pompa sustu, simit şişti: çocuk simidiyle kumda yüzme taklidi yapıyor!', 'd2Pompa')
    s.yer(Y('D2_UcluPriz', 0.9, 0, 2.2, 0, 'priz', 'dogru=0;simge=cark,ampul,muzik;tohum=81'),
          Y('D2_SismeHavuz', -1.4, 0, 0.3, 0, 'sismeHavuz'),
          Y('D2_SismeMinder', 1.75, 0, 0.3, 30, 'minder'),
          Y('D2_ElPompasi', 1.2, 0, 0.8, 160, 'pompa', 'olayEsya=minder;etkiKimlik=minder'),
          Y('D2_GunesGozlugu', -1.5, 0, -1.2, 20, 'gozluk'),
          Y('SigortaKutusu', 1.7, 1.45, 2.44, 0))  # sapma tamamlandı (2026-12-20): bedelli ana şalter
    s.cocuk(0.2, -1.4, 330)
    giz = GIZLI('gozluk', 'Güneş gözlüğünü taktı: pompayı unutup havalı havalı poz veriyor!')
    s.durum('kablo', 'priz', hedef='sismeHavuz', varinca=2, sureDolunca='patladi', agir=22, istek=('sapka',),
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'simit'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'dus', hemen=True),
                   G('Dokunuldu', 'salter', 'kapali', 'Basari', karartir=True, bedelSimge='ampul',
                     bitis='Şalteri indirdin: pompa sustu ama yazlığın ışıkları da söndü!', bitisAnahtar='salter'), giz],
            ipucu=[('priz', '', 'Üçlü prizde elektrikli pompanın (çark simgeli) fişini çek.')])
    s.durum('simit', 'd2Pompa', hedef='sismeHavuz', varinca=2, sureDolunca='patladi', agir=18,
            plan='Elektrikli pompa sustu! Şimdi ağzıyla şişirmeye uğraşıyor.',
            gecis=[G('Dokunuldu', 'minder', 'sisirildi', 'Sonraki', 'ver'),
                   G('Dokunuldu', 'minder', 'patladi', 'Kaza', 'simit', hemen=True), giz],
            ipucu=[('pompa', '', 'El pompasına dokun, küçük simidi yeşil bölgeye kadar şişir: fazlası patlar!')])
    s.durum('ver', 'kalp', hedef='minder', varinca=2, sureDolunca='patladi', agir=14,
            plan='Simit hazır! Çocuğa ver.',
            gecis=[G('Konuldu', 'minder', 'cocuk', 'Basari', alir=True), giz],
            ipucu=[('minder', 'cocuk', 'Şişmiş simidi çocuğa ver.')])
    s.kaza('patladi', 'PAAAT! Dev havuz patladı: şemsiye havalandı, kum yağmuru!', nereye='sismeHavuz', iz='PatlakSimit')
    s.kaza('simit', 'Fazla şişirdin: simit PAT diye patladı, çocuk kumun içine oturdu!', nereye='minder', iz='PatlakSimit')
    s.kaza('dus', 'Yanlış fiş: dış duş fışkırdı, çocuk sırılsıklam!', nereye='priz', iz='PatlakSimit')
    return s


def s103():
    s = Seviye(103, 'D3_103_YastikDedektor', 'MisafirOda', 'B', 'T20',
               'Pencereden büyükannenin serasına oyuncak uçak fırlatacak: pencere anahtarı kutulardan birinde, şeffaf kumbaranın içinde!',
               'Pencere kilitli: uçak halıdaki pistine indi, çocuk kule görevlisi!', 'd3Dedektor')
    s.yer(Y('D3_YayliPalyaco', -1.2, 0, -0.4, 20, 'kutu1'),
          Y('D3_YayliPalyaco', 0.2, 0, 1.2, 340, 'kutu2', 'hedef=1;icindeki=kumbara'),
          Y('D3_YayliPalyaco', 1.3, 0, 0.2, 30, 'kutu3'),
          Y('D3_YayliPalyaco', 0.5, 0, -1.0, 10, 'kutu4'),
          Y('D3_Kumbara', 0.2, 0, 1.2, 0, 'kumbara', 'tohum=7;cikar=anahtar'),
          Y('Anahtar', 0.2, 0.06, 1.2, 30, 'anahtar'),
          Y('D3_Dedektor', -1.3, 0, -1.3, 30, 'dedektor'),
          Y('Sv8PencereKolu', -0.4, 1.05, 1.96, 0, 'pencereKolu'),
          Y('KucukDolap', 1.5, 0, 1.6), Y('D2_MaketGemi', 1.5, 0.46, 1.6, 40, 'gemi'),
          Y('OvalHali', -0.3, 0, 0.1))
    s.cocuk(-0.3, -1.6, 20)
    giz = GIZLI('gemi', 'Maket gemiyi verdin: uçağı unutup halıda deniz savaşı!')
    s.durum('kutu', 'd3Dedektor', hedef='pencereKilidi', varinca=2, sureDolunca='ucak', agir=24, istek=('oyuncak',),
            gecis=[G('Dokunuldu', 'kutu2', 'bulundu', 'Sonraki', 'labirent'), giz],
            ipucu=[('dedektor', '', 'Dedektörü dört kutunun üstünde gezdir; en hızlı bip sesi gelen kutuya dokun!')])
    s.durum('labirent', 'd3Kumbara', hedef='pencereKilidi', varinca=2, sureDolunca='ucak', agir=20,
            plan='Kutudan şeffaf kumbara çıktı! Çocuk pencereye yürüyor.',
            gecis=[G('Dokunuldu', 'kumbara', 'labirentBitti', 'Sonraki', 'kilit'), giz],
            ipucu=[('kumbara', '', 'Kumbaraya dokun, eğerek ya da kaydırarak anahtarı labirentten çıkar.')])
    s.durum('kilit', 'kilit', hedef='pencereKilidi', varinca=2, sureDolunca='ucak', agir=16,
            plan='Anahtar çıktı! Ama uçak çoktan kanatlanmak üzere!',
            gecis=[G('Konuldu', 'anahtar', 'pencereKilidi', 'Sonraki', 'pist'), giz],
            ipucu=[('anahtar', 'pencereKilidi', 'Anahtarı pencere kolunun kilidine tak.')])
    s.durum('pist', 'yildiz', hedef='kutu4', varinca=1, yaklasma=0.6, varisHareketi='Heyecan',
            plan='Pencere kilitli! Uçağı halıya indiriyor.')
    s.kaza('ucak', 'Uçağı pencereden fırlattı: büyükannenin serasında cam şıngırtısı!', nereye='pencereKilidi', iz='Kirilma')
    return s


def s104():
    s = Seviye(104, 'D3_104_AvluFinal', 'PlajAvlu', 'B', 'T23',
               'Final! Büyük avlu şovu: süs küpüne taş atacak, sandığı kırmaya uğraşacak, sonra güneş kremiyle duvara resim yapacak!',
               'Işık kumda, sandık açık, düdük çocuğun elinde: avlu şovu alkışlarla bitti!', 'd3Ayna', tur=2)
    s.yer(Y('BahceSaksi1', -1.0, 0, 1.0, 0, 'sus'),
          Y('D3_ElAynasi', -0.5, 0, 0.3, 0, 'ayna', 'dogru=1;tuzak=3'),
          Y('D3_SuKovasiDerin', 0.75, 0, 0.2, 0, 'suKovasi'),
          Y('Anahtar', 0.75, 0.06, 0.2, 30, 'anahtar', kilitli=True),
          Y('YnKapiHedefi', 0.75, 0.4, 0.2, 0, '', 'olayEsya=suKovasi;olayYer=su;hava=0;su=1;tuzak=0'),
          Y('D3_LastikTipa', -1.0, 0, -0.4, 30, 'tipa'),
          Y('YnHortum', -1.2, 0, 1.8, 110, 'hortum'),
          Y('OyuncakKutusu', 1.0, 0, -1.0, 270, 'oyuncakKutusu'),
          Y('D3_KumTepecigi', -1.6, 0, -1.2, 0, 'tepe1'),
          Y('D3_KumTepecigi', 0.1, 0, -1.7, 50, 'tepe2', 'hedef=1;icindeki=kabuk'),
          Y('D3_KumTepecigi', 0.4, 0, 1.6, 100, 'tepe3'),
          Y('D3_DenizKabugu', 0.1, 0.05, -1.7, 0, 'kabuk'),
          Y('D3_Dedektor', -1.6, 0, 0.6, 30, 'dedektor'),
          Y('D3_GunesSapkasi', 1.1, 0, 1.3, 20, 'gunesSapkasi'))
    s.cocuk(0.1, -0.6, 300)
    giz = GIZLI('gunesSapkasi', 'Hasır şapkayı taktı: korsan gözcü oldu, avluyu dürbünsüz gözlüyor!')
    s.durum('ayna', 'd3Ayna', hedef='sus', varinca=2, sureDolunca='kup', agir=18, istek=('sapka',),
            gecis=[G('Dokunuldu', 'ayna', 'yansidi', 'Sonraki', 'kova'),
                   G('Dokunuldu', 'ayna', 'yanlisAci', 'Kaza', 'kamasti', hemen=True), giz],
            ipucu=[('ayna', '', 'Aynayı çevir: ışık kum köşesine düşsün, çocuk peşinden gitsin. Fazla çevirme!')])
    s.durum('kova', 'd3Kova', hedef='oyuncakKutusu', varinca=2, sureDolunca='sandik', agir=16,
            plan='Işığı kovaladı! Şimdi kilitli oyuncak sandığını kırmaya uğraşacak.',
            gecis=[G('Dokunuldu', 'suKovasi', 'yuzdu', 'Sonraki', 'sandik'), giz],
            ipucu=[('tipa', 'gider', 'Tıpayı derin kovanın dibindeki gidere tak.'),
                   ('hortum', '', 'Hortumu kovaya tut: anahtar suyla yüzsün.')])
    s.durum('sandik', 'sandik', hedef='oyuncakKutusu', varinca=2, sureDolunca='sandik', agir=14,
            plan='Anahtar yüzdü! Sandığı tekmelemeye başladı bile.',
            gecis=[G('Dokunuldu', 'oyuncakKutusu', 'acik', 'Sonraki', 'duduk'), giz],
            ipucu=[('anahtar', 'sandikKilit', 'Anahtarla oyuncak sandığının kilidini aç.')])
    s.durum('duduk', 'd3DenizKabugu', hedef='sus', varinca=2, sureDolunca='krem', agir=14,
            plan='Sandık açık! Son plan: güneş kremiyle duvara resim!',
            gecis=[G('Konuldu', 'kabuk', 'cocuk', 'Basari', alir=True), giz],
            ipucu=[('dedektor', '', 'Dedektörü kum tepeciklerinde gezdir, düdüklü deniz kabuğunu bul.'),
                   ('kabuk', 'cocuk', 'Düdüklü kabuğu çocuğa ver.')])
    s.kaza('kup', 'Süs küpüne taş attı: küp çatladı, içinden kum aktı!', nereye='sus', iz='KumKovasi')
    s.kaza('kamasti', 'Işık gözüne geldi: çocuk kum havuzuna yuvarlandı!', nereye='ayna', iz='KumKovasi')
    s.kaza('sandik', 'Sandığı tekmeledi: kapak fırladı, kum oyuncakları avluya saçıldı!', nereye='oyuncakKutusu', iz='KumKovasi')
    s.kaza('krem', 'Güneş kremini duvara sıktı: beyaz duvarda dev kremli güneş!', nereye='sus', iz='KumKovasi')
    return s


def s105():
    s = Seviye(105, 'D3_105_RecelDenge', 'BuyukMutfak', 'B', 'T19',
               'Üst üste dizili reçel kavanozlarının en alttakini çekmeye gidiyor!',
               'Kavanozlar dengede, mutfakta elmalı turta kokusu: çocuk burnunu havaya dikti!', 'd3FincanKulesi')
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('D2_KurabiyeTepsi', -0.1, 0.95, 2.0, 0, 'turta'),
          Y('Masa', 0.4, 0, 0.1), Y('D3_FincanKulesi', 0.4, 0.72, 0.1, 0, 'kavanoz', 'sure=3.6;salinim=1.2'),
          Y('D2_MasaVantilator', 1.5, 0, -1.2, 230, 'vantilator', 'iyi=turta'),
          Y('MtfElma', -1.4, 0, -1.3, 0, 'elma'))
    s.cocuk(-0.9, -0.9, 40)
    giz = GIZLI('elma', 'Elmayı verdin: reçeli unutup çıtır çıtır!')
    s.durum('kule', 'd3FincanKulesi', hedef='kavanoz', varinca=2, sureDolunca='devrildi', agir=22, istek=('yiyecek',),
            gecis=[G('Dokunuldu', 'kavanoz', 'dengelendi', 'Sonraki', 'koku'),
                   G('Dokunuldu', 'kavanoz', 'devrildi', 'Kaza', 'devrildi', hemen=True), giz],
            ipucu=[('kavanoz', '', 'Sallanan reçel kavanozlarına dokun, yeşil ortada dengede tut!')])
    s.durum('koku', 'kek', hedef='kavanoz', varinca=2, sureDolunca='devrildi', agir=16,
            plan='Kavanozlar dengede ama çocuk hâlâ en alttakine uzanıyor!',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'bekle'), giz],
            ipucu=[('turta', 'vantilatorOnu', 'Dolabın üstündeki sıcak elmalı turtayı vantilatörün önüne koy: koku yayılsın.')])
    s.durum('bekle', 'kalp', hedef='vantilator', varinca=1, yaklasma=0.8, varisHareketi='Dusun',
            plan='Elmalı turta kokusu! Kavanozları bırakıp kokunun peşinde.')
    s.kaza('devrildi', 'Kavanoz kulesi devrildi: mutfakta gökkuşağı renginde reçel gölü!', nereye='kavanoz', iz='Krema')
    return s


def s106():
    s = Seviye(106, 'D3_106_YazlikBonus', 'YazlikSalon', 'A', 'T18',
               'Bonus! Guguklu saate tırmanmaya hazırlanıyor: gölge, radyo ya da fırıldak; üç yoldan biri yeter!',
               'Çocuk oyalandı, guguklu saat sapasağlam: bonus tamam!', 'd3GolgeLamba', ozel=2)
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('Sv8DuvarSaati', 0.6, 1.6, 2.45, 0),
          Y('D3_GolgeLambasi', -1.3, 0, 0.5, 120, 'golgeLambasi'),
          Y('D3_PelusTavsan', -0.5, 0, -0.9, 30, 'tavsan'),
          Y('KucukDolap', 1.9, 0, 1.0), Y('D3_EskiRadyo', 1.9, 0.46, 1.0, 90, 'radyo', 'hedef=0.35;tuzak=0.8'),
          Y('D2_Firilak', 1.3, 0, -0.9, 0, 'firilak'),
          Y('YnKapiHedefi', 1.3, 0.25, -0.9, 0, '', 'olayEsya=firilak;olayYer=dondu;hava=1;su=0;tuzak=0'),
          Y('YnSacKurutma', 0.4, 0, -1.6, 150, 'sacKurutma'))
    s.cocuk(-0.2, -1.5, 20)
    s.durum('saat', 'b5Saat', hedef='saat', varinca=2, sureDolunca='guguk', agir=26, istek=('oyuncakHayvan', 'muzik'),
            gecis=[G('Dokunuldu', 'golgeLambasi', 'golgeAcik', 'Basari'),
                   G('Dokunuldu', 'radyo', 'frekansTuttu', 'Basari', bitis='Radyoda çocuk şarkısı: saati unutup dans ediyor!', bitisAnahtar='sarki'),
                   G('Dokunuldu', 'firilak', 'dondu', 'Basari', bitis='Fırıldak vızır vızır döndü: çocuk alkışlıyor!', bitisAnahtar='firilak'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'guguk', hemen=True)],
            ipucu=[('tavsan', 'lambaOnu', 'Peluş tavşanı gölge lambasının önüne koy: duvarda dev tavşan! (Radyo ya da fırıldak da olur.)')])
    s.kaza('guguk', 'Saate tırmandı: guguk kuşu fırladı, çocuğun kafasına kondu!', nereye='saat', iz='Ter')
    return s


def s107():
    s = Seviye(107, 'D3_107_PlajKutuVana', 'Veranda', 'A', 'T22',
               'Veranda fıskiyesi açık, çocuk kuruyan çarşaflara koşuyor: vana dolabının anahtarı şeffaf kutuda!',
               'Vana kapandı, çarşaflar kupkuru: çocuk verandada güneşleniyor!', 'd3Kumbara')
    s.yer(Y('Masa', 0.35, D, 0.75), Y('D3_Kumbara', 0.35, D + 0.72, 0.75, 0, 'kumbara', 'tohum=11;cikar=anahtar'),
          Y('Anahtar', 0.35, D + 0.76, 0.75, 30, 'anahtar'),
          Y('B2_SuVanasi', -0.6, 0.68, 2.47, 0, 'vana'),
          Y('CekmeceliDolap', 0.15, D, 2.22, 0, 'vanaDolabi'),
          Y('B4_Carsaf', 1.0, D, -0.4, 20, 'carsaf'),
          Y('CamasirSepeti', -1.9, D, 0.3),
          Y('D3_Hamak', 2.0, 0, 1.27, 90),
          Y('BahceSaksi1', -2.0, D, 2.1, 0, 'saksi'))
    s.cocuk(-0.9, -0.3, 60)
    giz = G('Konuldu', 'carsaf', 'sepet', 'Basari', gizli=True, bitis='Çarşaf sepette: çocuk fıskiyede güle oynaya ıslanıyor!', bitisAnahtar='carsaf')
    s.durum('kutu', 'd3Kumbara', hedef='carsaf', varinca=2, sureDolunca='islak', agir=22, istek=('su',),
            gecis=[G('Dokunuldu', 'kumbara', 'labirentBitti', 'Sonraki', 'kilit'), giz],
            ipucu=[('kumbara', '', 'Masadaki şeffaf kutuya dokun, eğerek anahtarı labirentten çıkar.')])
    s.durum('kilit', 'kilit', hedef='carsaf', varinca=2, sureDolunca='islak', agir=18,
            plan='Anahtar çıktı! Çocuk çarşaflara bir adım daha yaklaştı.',
            gecis=[G('Konuldu', 'anahtar', 'kilit', 'Sonraki', 'vana'), giz],
            ipucu=[('anahtar', 'kilit', 'Anahtarı kapının yanındaki vana dolabının kilidine tak.')])
    s.durum('vana', 'd2Pompa', hedef='carsaf', varinca=2, sureDolunca='islak', agir=16,
            plan='Dolap açıldı! Fıskiye hâlâ fışkırıyor, vanayı kapat!',
            gecis=[G('Dokunuldu', 'vana', 'kapali', 'Sonraki', 'son'), giz],
            ipucu=[('vana', '', 'Kapının yanındaki vanaya dokun: suyu kapat.')])
    s.durum('son', 'kalp', hedef='saksi', varinca=1, yaklasma=0.7, varisHareketi='EtrafaBak',
            plan='Su kesildi! Çiçeklere bakıyor.')
    s.kaza('islak', 'Çarşafları fıskiyeye tuttu: veranda çamaşırhaneye döndü!', nereye='carsaf', iz='Kirilma')
    return s


def s108():
    s = Seviye(108, 'D3_108_KumsalKacagi', 'YazlikAntre', 'A', 'T21',
               'Antre kapısı açık, çocuk plaj çantasıyla kumsala kaçacak: kedi kapının anahtarını veranda saksılarına gömmüş!',
               'Kapı kilitli, çanta kapalı: çocuk antrede kumdan kale çiziyor!', 'kapi')
    s.kamera2(*KAM2, 'kam.veranda2', 'VERANDA · KAM 2')
    s.yer(Y('KrdKonsol', 0.94, 0, 1.75, 90), Y('KrdPortmanto', 1.2, 0, -0.55, 90),
          Y('B3_KapiKilidi', 0.4, 0.7, 2.793),
          Y('D3_PlajCantasi', -0.3, 0, 2.2, 0, 'plajCantasi', 'ac=0'),
          Y('D2_GunesGozlugu', 0.9, 0.95, 1.75, 20, 'gozluk'),
          Y('Kedi', -0.6, 0.01, -1.6, 60, 'kedi'))
    s.yanOda('veranda')
    s.yer(Y('D3_KumTepecigi', 5.5, 0, -0.7, 0, 'tepe1'),
          Y('D3_KumTepecigi', 6.4, 0, 0.9, 60, 'tepe2'),
          Y('D3_KumTepecigi', 5.4, 0, 0.7, 120, 'tepe3', 'hedef=1;icindeki=anahtar'),
          Y('D3_KumTepecigi', 6.5, 0, -0.1, 30, 'tepe4'),
          Y('Anahtar', 5.4, 0.06, 0.7, 30, 'anahtar'),
          Y('D3_Dedektor', 5.9, 0, -1.1, 30, 'dedektor'))
    s.cocuk(0.0, -1.2, 0)
    giz = GIZLI('gozluk', 'Güneş gözlüğünü taktı: kumsal yerine antrede defile!')
    s.durum('anahtar', 'kapi', hedef='plajCantasi', varinca=2, sureDolunca='kacti', agir=24, istek=('sapka',),
            gecis=[G('Dokunuldu', 'tepe3', 'bulundu', 'Sonraki', 'kilit'), giz],
            ipucu=[('dedektor', '', 'KAM 2 ile verandaya geç, dedektörü saksı toprağında gezdir; en hızlı bip eden yere dokun.')])
    s.durum('kilit', 'kilit', hedef='plajCantasi', varinca=2, sureDolunca='kacti', agir=18,
            plan='Anahtar bulundu! Çocuk çantayı sırtlandı bile.',
            gecis=[G('Konuldu', 'anahtar', 'kapiKilidi', 'Sonraki', 'canta'), giz],
            ipucu=[('anahtar', 'kapiKilidi', 'Anahtarı antre kapısının kilidine tak.')])
    s.durum('canta', 'd3Sapka', hedef='plajCantasi', varinca=2, sureDolunca='bosalti', agir=14,
            plan='Kapı kilitli! Plaj çantasını boşaltacak!',
            gecis=[G('Dokunuldu', 'plajCantasi', 'fermuarKapali', 'Sonraki', 'son'), giz],
            ipucu=[('plajCantasi', '', 'Plaj çantasının fermuarını kapat.')])
    s.durum('son', 'kalp', hedef='kedi', varinca=1, yaklasma=0.6, varisHareketi='Sev',
            plan='Çanta kapandı! Kediyi sevmeye gidiyor.')
    s.kaza('kacti', 'Kapı açıktı: çanta sırtında kumsala, yosunlu kayalara!', nereye='plajCantasi', iz='YosunYengec')
    s.kaza('bosalti', 'Çantayı boşalttı: kum, yosun ve bir yengeç antrede geziniyor!', nereye='plajCantasi', iz='YosunYengec')
    return s


def s109():
    s = Seviye(109, 'D3_109_KusBanyosu', 'PlajAvlu', 'A', 'T23',
               'Kuş yemliğini devirip süs havuzuna kum dökecek!',
               'Kuş banyosu dolu, çitte gökkuşağı: çocuk kuşlarla birlikte ışığı izliyor!', 'd3Ayna')
    s.yer(Y('D2_KusYemligi', 1.4, 0, 1.0, 0, 'kusYemligi'),
          Y('BahceKova', 0.6, 0, 1.5, 0, 'kusBanyosu'),
          Y('YnKapiHedefi', 0.6, 0.15, 1.5, 0, '', 'olayEsya=kusBanyosu;olayYer=doldu;hava=0;su=1;tuzak=0'),
          Y('YnKapiHedefi', 1.4, 0.25, 1.0, 0, '', 'olayEsya=yemlik;olayYer=sulandi;hava=0;su=1;tuzak=1'),
          Y('YnHortum', -1.4, 0, 0.2, 60, 'hortum'),
          Y('D3_ElAynasi', -1.3, 0, -1.0, 0, 'ayna', 'dogru=2;tuzak=-1'),
          Y('Sv8BalikYemi', 0.3, 0, -1.6, 20, 'yem'))
    s.cocuk(-0.3, -0.6, 30)
    giz = GIZLI('yem', 'Kuş yemini verdin: avucundan kuş besliyor!')
    sel = G('Dokunuldu', 'yemlik', 'sulandi', 'Kaza', 'yemlik', hemen=True)
    s.durum('doldur', 'd3Kova', hedef='kusYemligi', varinca=2, sureDolunca='devirdi', agir=22, istek=('su',),
            gecis=[G('Dokunuldu', 'kusBanyosu', 'doldu', 'Sonraki', 'ayna'),
                   G('Dokunuldu', 'ayna', 'yansidi', 'Sonraki', 'doldur2'), sel, giz],
            ipucu=[('hortum', '', 'Hortumu kuş banyosuna tut, suyla doldur. Yemliğe tutma!')])
    s.durum('ayna', 'd3Ayna', hedef='kusYemligi', varinca=2, sureDolunca='devirdi', agir=16,
            plan='Kuş banyosu doldu! Ama çocuk hâlâ yemliğe gidiyor.',
            gecis=[G('Dokunuldu', 'ayna', 'yansidi', 'Basari'), giz],
            ipucu=[('ayna', '', 'Aynayı çevir: ışık suya düşsün, çitte gökkuşağı belirsin!')])
    s.durum('doldur2', 'd3Kova', hedef='kusYemligi', varinca=2, sureDolunca='devirdi', agir=16,
            plan='Işık hazır ama kuş banyosu boş: gökkuşağı için su lazım!',
            gecis=[G('Dokunuldu', 'kusBanyosu', 'doldu', 'Basari'), sel, giz],
            ipucu=[('hortum', '', 'Hortumu kuş banyosuna tut, suyla doldur.')])
    s.kaza('devirdi', 'Yemliği devirdi: kuş yemi kumda, süs havuzu kum çorbası!', nereye='kusYemligi', iz='Su')
    s.kaza('yemlik', 'Hortumu yemliğe tuttun: yemler hamur oldu, kuşlar küstü!', iz='Su')
    return s


def s110():
    s = Seviye(110, 'D3_110_BuyukannePasta', 'BuyukMutfak', 'A', 'T19',
               'Ters gün! Büyükanneye doğum günü sürprizi: krema taşmak üzere, pasta sallanıyor, radyoda şarkı yok!',
               'Krema dolu, pasta dengede, radyoda "İyi ki doğdun": büyükanne gözyaşları içinde!', 'kek', ozel=1)
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('D3_EskiRadyo', -0.1, 0.95, 2.0, 0, 'radyo', 'hedef=0.4;tuzak=0.75'),
          Y('Masa', -0.5, 0, -0.4), Y('YnSebil', -0.5, 0.72, -0.3, 180, 'sebil'),
          Y('YnBardak', -1.6, 0, -0.9, 0, 'bardak'),
          Y('Masa', 1.0, 0, 0.5), Y('D3_FincanKulesi', 1.0, 0.72, 0.5, 0, 'pasta', 'sure=3.4;salinim=1.1'),
          Y('MtfKurabiye', 1.6, 0, -1.3, 0, 'kurabiye'))
    s.cocuk(0.2, -1.4, 0)
    giz = GIZLI('kurabiye', 'Kurabiyeyi pastanın yanına koydu: büyükanneye iki kat sürpriz!')
    tasti = G('Dokunuldu', 'bardak', 'tasti', 'Kaza', 'tasti', hemen=True)
    s.durum('krema', 'kek', hedef='sebil', varinca=2, sureDolunca='krema', agir=20, istek=('yiyecek',),
            gecis=[G('Dokunuldu', 'bardak', 'doldu', 'Sonraki', 'pasta'), tasti, giz],
            ipucu=[('bardak', 'muslukYuvasi', 'Krema kabını krema makinesinin musluğunun altına koy.'),
                   ('sebil', '', 'Makineye dokun, kremayı taşırmadan çizgiye kadar doldur.')])
    s.durum('pasta', 'd3FincanKulesi', hedef='pasta', varinca=2, sureDolunca='devrildi', agir=16,
            plan='Krema hazır! Pastayı süslemeye koşuyor ama katlar sallanıyor!',
            gecis=[G('Dokunuldu', 'pasta', 'dengelendi', 'Sonraki', 'muzik'),
                   G('Dokunuldu', 'pasta', 'devrildi', 'Kaza', 'devrildi', hemen=True), giz],
            ipucu=[('pasta', '', 'Pastaya dokun, üç katı yeşil ortada dengede tut.')])
    s.durum('muzik', 'muzik', hedef='radyo', varinca=2, sureDolunca='sessiz', agir=14,
            plan='Pasta dimdik! Şimdi doğum günü şarkısı lazım.',
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Basari'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True), giz],
            ipucu=[('radyo', '', 'Radyoda doğum günü şarkısını yakala: dalgaları üst üste oturt.')])
    s.kaza('krema', 'Kremayı kendisi sıktı: tavana kadar dondurma gibi krema!', nereye='sebil', iz='Dondurma')
    s.kaza('tasti', 'Krema taştı: tezgâh, yer, kedi… her yer krema!', nereye='bardak', iz='Dondurma')
    s.kaza('devrildi', 'Pasta devrildi: üç kat çilekli pasta yerde!', nereye='pasta', iz='Dondurma')
    s.kaza('sessiz', 'Şarkıyı yetiştiremedi: büyükanne kapıda, sürpriz kaçtı!', nereye='radyo', iz='Dondurma')
    s.kaza('cizirti', 'Cızırtılı rock kanalı: pasta titredi, krema büyükannenin gözlüğüne!', nereye='radyo', iz='Dondurma')
    return s


SEVIYELER = [s101, s102, s103, s104, s105, s106, s107, s108, s109, s110]
