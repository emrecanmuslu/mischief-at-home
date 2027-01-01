# -*- coding: utf-8 -*-
"""Dünya 3 · Paket 8 · Seviye 111–120 (Aşama 6, 2026-12-20; 113–120 gece). Çalıştır: python -I Araclar/Seviye/d3_uret.py 8"""
from d3_ortak import Seviye, Y, G, GIZLI, KAM2

D = 0.04  # veranda güvertesi


def s111():
    s = Seviye(111, 'D3_111_KuvetKablo', 'YazlikBanyo', 'D', 'T17',
               'Işıklı gemisini dolu küvete atacak: saç kurutmanın kablosu hâlâ prizde, suyun dibinde de oyuncak tekne var!',
               'Fiş çekildi, tekne yüzdü: çocuk güvenli teknesiyle kaptan!', 'd3Tekne')
    # sapma tamamlandı (2026-12-20): derin kova yerine küvet (D3_Kuvet), bedelli sigorta (ana şalter: banyo kararır, Temiz ev yıldızı gider)
    s.yer(Y('Lavabo', -0.6, 0, 1.24),
          Y('D2_UcluPriz', 0.3, 0, 1.25, 0, 'priz', 'dogru=1;simge=ampul,isin,muzik;tohum=111'),
          Y('SigortaKutusu', 0.3, 1.2, 1.44, 0),
          Y('YnSacKurutma', 0.35, 0, 0.75, 150, 'sacKurutma'),
          Y('D3_Kuvet', 1.1, 0, 0.68, 0, 'kuvet', 'yuzen=tekne'),
          Y('B2_SuVanasi', 1.1, 0.72, 1.47, 0, 'musluk', 'acik=0'),
          Y('D3_PlastikTekne', 1.1, 0.12, 0.45, 0, 'tekne', kilitli=True),
          Y('D3_LastikTipa', -0.9, 0, -0.4, 30, 'tipa'),
          Y('LastikOrdek', 0.4, 0, -0.7, 40, 'ordek'))
    s.cocuk(-0.4, -1.0, 20)
    giz = GIZLI('ordek', 'Ördeği verdin: ışıklı gemi unutuldu, ördek yarışı!')
    bedel = G('Dokunuldu', 'salter', 'kapali', 'Basari', hareket='EtrafaBak', karartir=True, bedelSimge='ampul',
              bitis='Sigortayı indirdin: kurutma sustu ama banyo zifiri karanlık!', bitisAnahtar='salter')
    s.durum('fis', 'priz', hedef='kuvet', varinca=2, sureDolunca='sigorta', agir=22, istek=('oyuncak',),
            gecis=[G('Dokunuldu', 'priz', 'kabloCekildi', 'Sonraki', 'kova'),
                   G('Dokunuldu', 'priz', 'yanlisFis', 'Kaza', 'karanlik', hemen=True), bedel, giz],
            ipucu=[('priz', '', 'Üçlü prizde saç kurutmanın (sıcak dalga simgeli) fişini çek.')])
    s.durum('kova', 'd3Kova', hedef='kuvet', varinca=2, sureDolunca='gemi', agir=18,
            plan='Fiş çekildi! Ama çocuk ışıklı gemiyle küvete yürüyor.',
            gecis=[G('Dokunuldu', 'kuvet', 'yuzdu', 'Sonraki', 'ver'), giz],
            ipucu=[('tipa', 'gider', 'Tıpayı küvetin dibindeki gidere tak.'),
                   ('musluk', '', 'Musluğu aç: oyuncak tekne yüzeye çıksın.')])
    s.durum('ver', 'd3Tekne', hedef='kuvet', varinca=2, sureDolunca='gemi', agir=14,
            plan='Tekne yüzdü! Çocuğa ver.',
            gecis=[G('Konuldu', 'tekne', 'cocuk', 'Basari', hareket='Yuzdur:kuvet', alir=True), giz],
            ipucu=[('tekne', 'cocuk', 'Plastik tekneyi çocuğa ver.')])
    s.kaza('sigorta', 'Saç kurutma kablosu suya yaklaştı: sigorta PIT! diye attı, banyo karanlık!', nereye='kuvet', iz='Kablo')
    s.kaza('gemi', 'Işıklı gemiyi küvete attı: ışıklar söndü, su taştı!', nereye='kuvet', iz='Kablo')
    s.kaza('karanlik', 'Yanlış fiş: banyo lambası söndü, çocuk karanlıkta küvete bastı!', nereye='priz', iz='Kablo')
    return s


def s112():
    s = Seviye(112, 'D3_112_PanayirFinal', 'Veranda', 'B', 'T22',
               'Final! Yazlık panayırı: süs fenerine asılacak, limonata kulesine çarpacak, sonra kumanda için çite tırmanacak!',
               'Fener havada, kule dengede, tekne telsizle yüzüyor: panayır akşamı kusursuz!', 'd3Telsiz', tur=2)
    s.yer(Y('YnSekerSepeti', -1.4, D, 1.8, 0, 'fener'),
          Y('Masa', 0.75, D, 0.9), Y('D3_FincanKulesi', 0.9, D + 0.72, 0.95, 0, 'kule', 'sure=3.3;salinim=1.2'),
          Y('YnMakas', 0.45, D + 0.72, 0.7, 30, 'makas', 'mod=Kes;olayEsya=kurdele;olayYer=kesildi;etkiKimlik=fener'),
          Y('D3_KumTepecigi', -1.6, D, 0.1, 0, 'tepe1'),
          Y('D3_KumTepecigi', -0.4, D, -0.55, 60, 'tepe2', 'hedef=1;icindeki=telsiz'),
          Y('D3_KumTepecigi', 1.75, 0, 0.0, 100, 'tepe3'),
          Y('D3_Telsiz', -0.4, D + 0.05, -0.55, 0, 'telsiz', 'hedef=0.55;tuzak=0.2'),
          Y('D3_Dedektor', -1.8, D, -0.6, 30, 'dedektor'),
          Y('D3_PlastikTekne', 1.5, 0, -1.2, 40, 'tekne'),
          Y('MuzikKutusu', 1.8, 0, -1.9, 20, 'muzikKutusu'))
    s.cocuk(-0.7, 0.6, 200)
    giz = GIZLI('muzikKutusu', 'Müzik kutusunu verdin: büyükannenin yazlık valsi çalıyor, panayır dans pisti!')
    s.durum('fener', 'fiyonk', hedef='fener', varinca=2, sureDolunca='fener', agir=18, istek=('muzik',),
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Sonraki', 'kule'), giz],
            ipucu=[('makas', '', 'Masadaki makasla süs fenerinin kurdelesini kes: fener yükselsin.')])
    s.durum('kule', 'd3FincanKulesi', hedef='kule', varinca=2, sureDolunca='kule', agir=16,
            plan='Fener havalandı! Şimdi limonata kulesine koşuyor.',
            gecis=[G('Dokunuldu', 'kule', 'dengelendi', 'Sonraki', 'kumanda'),
                   G('Dokunuldu', 'kule', 'devrildi', 'Kaza', 'kule', hemen=True), giz],
            ipucu=[('kule', '', 'Limonata kulesine dokun, yeşil ortada dengede tut.')])
    s.durum('kumanda', 'd3Dedektor', hedef='tepe3', varinca=2, sureDolunca='cit', agir=14,
            plan='Kule dimdik! Son plan: kayıp kumanda için çite tırmanmak!',
            gecis=[G('Dokunuldu', 'tepe2', 'bulundu', 'Sonraki', 'frekans'), giz],
            ipucu=[('dedektor', '', 'Dedektörü kum tepeciklerinde gezdir, kayıp telsiz kumandayı bul.')])
    s.durum('frekans', 'd3Telsiz', hedef='tepe3', varinca=2, sureDolunca='cit', agir=12,
            plan='Kumanda bulundu! Tekneyi çalıştırmak için kanal lazım.',
            gecis=[G('Dokunuldu', 'telsiz', 'frekansTuttu', 'Basari', hareket='Git:havuz+Alkis'),
                   G('Dokunuldu', 'telsiz', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True), giz],
            ipucu=[('telsiz', '', 'Telsiz kumandaya dokun, teknenin kanalını yakala: dalgaları üst üste oturt.')])
    s.kaza('fener', 'Fener kurdelesine asıldı: fener yere, kâğıt ışıklar fincanların içine!', nereye='fener', iz='Fincan')
    s.kaza('kule', 'Limonata kulesi devrildi: fincanlar güvertede, limonata her yerde!', nereye='kule', iz='Fincan', tetik='kule')
    s.kaza('cit', 'Çite tırmandı: süs fincanları sallandı, biri kafasına!', nereye='tepe3', iz='Fincan')
    s.kaza('cizirti', 'Yanlış kanal: telsiz cızırdadı, tekne fincan tepsisine daldı!', nereye='telsiz', iz='Fincan')
    return s


def s113():
    s = Seviye(113, 'D3_113_GeceLabirent', 'MisafirOda', 'A', 'T24',
               'Gece! Ranzadan inip balkona çıkacak: yıldızlı gece lambasının pili şeffaf kumbaranın içinde!',
               'Gece lambası yandı, tavan yıldız dolu: çocuk yıldız sayarken uyudu!', 'yildiz', gece=True)
    s.yer(Y('D3_Ranza', -1.35, 0, 0.9, 0),
          Y('KucukDolap', 1.4, 0, 1.75), Y('D3_Kumbara', 1.4, 0.46, 1.72, 0, 'kumbara', 'tohum=13;cikar=pil;bilye=1'),
          Y('Pil', 1.4, 0.5, 1.72, 0, 'pil'),
          Y('B5_Fener', 0.3, 0, 1.5, 200, 'fener'),
          Y('Sv8PencereKolu', -0.4, 1.05, 1.96, 0, 'pencereKolu'),
          Y('OvalHali', 0.2, 0, -0.2),
          Y('D3_DenizKabugu', 1.2, 0, -1.2, 30, 'kabuk'))
    s.cocuk(-0.6, -0.4, 60)
    giz = GIZLI('kabuk', 'Deniz kabuğunu kulağına verdin: dalga sesini dinleyerek uyudu!')
    s.durum('labirent', 'd3Kumbara', hedef='pencereKilidi', varinca=2, sureDolunca='balkon', agir=22,  # A4: D3 orta 24 → 22
            istek=('uyku',),
            gecis=[G('Dokunuldu', 'kumbara', 'labirentBitti', 'Sonraki', 'pil'), giz],
            ipucu=[('kumbara', '', 'Dolabın üstündeki şeffaf kumbaraya dokun, eğerek pili labirentten çıkar. Gürültülü bilyeye dikkat!')])
    s.durum('pil', 'b5Fener', hedef='pencereKilidi', varinca=2, sureDolunca='balkon', agir=18,
            plan='Pil çıktı! Çocuk balkon kapısının koluna uzanıyor.',
            gecis=[G('Dokunuldu', 'fener', 'calisti', 'Sonraki', 'uyku'), giz],
            ipucu=[('pil', 'fenerPil', 'Pili yıldızlı gece lambasına tak.'),
                   ('fener', '', 'Gece lambasına dokun: tavan yıldızlarla dolsun.')])
    s.durum('uyku', 'ay', hedef='fener', varinca=1, yaklasma=0.7, varisHareketi='Dusun',
            plan='Tavanda yıldızlar! Halıya uzanıp seyrediyor.')
    s.kaza('balkon', 'Balkon kapısını açtı: gece kuşlarını kovalarken saksılar devrildi!', nereye='pencereKilidi', iz='Kirilma')
    return s


def s114():
    s = Seviye(114, 'D3_114_UyuyanBuyukanne', 'YazlikSalon', 'A', 'T24',
               'Gece! Büyükanne koltukta uyukluyor: çocuk gıcırtılı ördeği sıkıp radyoyu son ses açacak!',
               'Ördek sandıkta, radyoda ninni: büyükanne de çocuk da mışıl mışıl!', 'ay', gece=True)
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('D3_UyuyanBuyukanne', 1.5, 0, 1.4, 225, 'buyukanne', 'gurultululer=ordek;minder=havlu'),
          Y('KucukDolap', 1.9, 0, -0.4), Y('D3_EskiRadyo', 1.9, 0.46, -0.4, 90, 'radyo', 'hedef=0.3;tuzak=0.75'),
          Y('B5_OyuncakSandigi', -1.7, 0, 0.2, 90),
          Y('B5_GicirtiliOrdek', 0.3, 0.01, -0.3, 200, 'ordek'),
          Y('BahceHavlu', -0.6, 0, -1.0, 20, 'havlu'),
          Y('B5_AyYastigi', 0.9, 0, -1.4, 30, 'ayYastigi'))
    s.cocuk(-0.3, -1.6, 20)
    uyan = [G('Dokunuldu', 'buyukanne', 'uyandi', 'Kaza', 'uyandi', hemen=True),
            G('Dokunuldu', '', 'gicirdadi', 'Kaza', 'gicirti', hemen=True),
            G('Konuldu', 'ayYastigi', 'cocuk', 'Basari', gizli=True, alir=True, bitis='Ay yastığını verdin: büyükannenin koltuğunun dibinde kıvrıldı!', bitisAnahtar='ayYastigi')]
    s.durum('ordek', 'b5Ordek', hedef='ordek', varinca=2, sureDolunca='gicirti', agir=20,
            gecis=[G('Konuldu', 'ordek', 'sandikKapali', 'Sonraki', 'radyo')] + uyan,
            ipucu=[('ordek', 'sandikIci', 'Gıcırtılı ördeği yavaşça açık oyuncak sandığına bırak.'),
                   ('sandik', '', 'Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.')])
    s.durum('radyo', 'muzik', hedef='radyo', varinca=2, sureDolunca='rock', agir=16,
            plan='Ördek sustu! Şimdi radyoyu açmaya gidiyor.',
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Basari'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'rock', hemen=True)] + uyan,
            ipucu=[('radyo', '', 'Radyoda ninni kanalını yakala: dalgaları üst üste oturt. Rock kanalına dikkat!')])
    s.kaza('uyandi', 'Büyükanne sıçradı: "Bu saatte ne yapıyorsun?" Gece bitti!', nereye='buyukanne', iz='Corap')
    s.kaza('gicirti', 'VIIIK! Ördeği sıktı: büyükannenin örgüsü havaya uçtu!', nereye='ordek', iz='Corap')
    s.kaza('rock', 'Rock kanalı son ses: büyükanne koltuktan fırladı, örgü şişleri havada!', nereye='radyo', iz='Corap')
    return s


def s115():
    s = Seviye(115, 'D3_115_GeceBalina', 'Veranda', 'A', 'T24',
               'Elektrik kesik! Karanlıktan korkup çit kapısından bahçeye kaçacak!',
               'Çardak perdesinde dev dost balina: çocuk balinaya el sallıyor!', 'd3Balina', gece=True)
    s.yer(Y('KaranlikOda', 0, 0, 0),
          Y('B5_Fener', -1.2, D, 0.2, 250, 'fener', 'pilli'),  # gece denetimi 2026-12-27: ışık alanında (KaranlikOda 1,35 m)
          Y('Masa', 0.35, D, 0.75), Y('D3_GolgeLambasi', 0.35, D + 0.72, 0.75, 180, 'golgeLambasi'),
          Y('D3_PelusBalina', 1.0, D, -0.5, 30, 'balina'),
          Y('D3_Tirmik', -0.9, D, 1.7, 60, 'tirmik'),  # sapma tamamlandı (2026-12-20): kürek yerine gerçek tırmık
          Y('D3_Hamak', 2.0, 0, 1.27, 90),
          Y('BahceSaksi1', 1.9, 0, -1.6, 0, 'saksi'),
          Y('B5_AyYastigi', -2.0, D, -0.5, 30, 'ayYastigi'))
    s.cocuk(-0.8, -0.3, 60)
    giz = GIZLI('ayYastigi', 'Fosforlu ay yastığını verdin: karanlıkta parlıyor, korku bitti!')
    s.durum('fener', 'b5Fener', hedef='saksi', varinca=2, sureDolunca='kacti', agir=22, istek=('ay',),
            gecis=[G('Dokunuldu', 'fener', 'calisti', 'Sonraki', 'golge'), giz],
            ipucu=[('fener', '', 'Fenere dokun: karanlık veranda aydınlansın.')])
    s.durum('golge', 'd3Balina', hedef='saksi', varinca=2, sureDolunca='kacti', agir=18,
            plan='Işık geldi ama çocuk hâlâ çit kapısına gidiyor!',
            gecis=[G('Dokunuldu', 'golgeLambasi', 'golgeAcik', 'Basari', hareket='Heyecan+Alkis'),
                   G('Dokunuldu', 'golgeLambasi', 'kotuGolge', 'Kaza', 'tirmik', hemen=True), giz],
            ipucu=[('balina', 'lambaOnu', 'Peluş balinayı masadaki gölge lambasının önüne koy: dev dost balina!')])
    s.kaza('kacti', 'Karanlıktan korkup çit kapısından bahçeye kaçtı: komşunun köpeği havladı!', nereye='saksi', iz='Ter')
    s.kaza('tirmik', 'Tırmığın gölgesi dev pençe oldu: çocuk çığlık atıp hamağa saklandı!', iz='Ter')
    return s


def s116():
    s = Seviye(116, 'D3_116_KaranlikKum', 'PlajAvlu', 'A', 'T24',
               'Karanlık! Kumda unuttuğu ışıklı robotu ararken büyükannenin cam fenerlerini devirecek!',
               'Robot bulundu: çocuk ışıklı robotuyla kumda yürüyüş yapıyor!', 'd3Dedektor', gece=True)
    s.yer(Y('KaranlikOda', 0, 0, 0),
          Y('B5_Fener', 0.5, 0, -1.1, 250, 'fener', 'pilli'),  # gece denetimi 2026-12-27: ışık alanında (KaranlikOda 1,35 m)
          Y('D3_KumTepecigi', -1.5, 0, -0.6, 0, 'tepe1'),
          Y('D3_KumTepecigi', -0.55, 0, -1.7, 40, 'tepe2', 'hedef=1;icindeki=pusula'),
          Y('D3_KumTepecigi', 1.25, 0, 0.9, 80, 'tepe3', 'hedef=1;icindeki=robot'),
          Y('D3_KumTepecigi', 0.35, 0, 1.95, 120, 'tepe4'),
          Y('D2_MekanikRobot', 1.25, 0.05, 0.9, 30, 'robot'),
          Y('D3_Pusula', -0.55, 0.05, -1.7, 30, 'pusula'),  # sapma tamamlandı (2026-12-20): kurmalı yengeç yerine pusula
          Y('D3_Dedektor', -1.6, 0, 0.6, 30, 'dedektor'),
          Y('BahceSaksi1', 1.5, 0, 2.1, 0, 'saksi'))
    s.cocuk(-0.2, -0.6, 30)
    giz = GIZLI('pusula', 'Korsan pusulasını buldun: çocuk yıldızlara bakıp yolu gösteriyor!')
    s.durum('fener', 'b5Fener', hedef='saksi', varinca=2, sureDolunca='fener', agir=22, istek=('oyuncak',),
            gecis=[G('Dokunuldu', 'fener', 'calisti', 'Sonraki', 'kaz'), giz],
            ipucu=[('fener', '', 'Fenere dokun: karanlık kumsal aydınlansın.')])
    s.durum('kaz', 'd3Dedektor', hedef='saksi', varinca=2, sureDolunca='fener', agir=18,
            plan='Işık geldi! Çocuk el yordamıyla büyükannenin fenerlerine gidiyor.',
            gecis=[G('Dokunuldu', 'tepe3', 'bulundu', 'Sonraki', 'ver'), giz],
            ipucu=[('dedektor', '', 'Dedektörü tepeciklerde gezdir; en hızlı bip eden tepeciğe dokun.')])
    s.durum('ver', 'kalp', hedef='saksi', varinca=2, sureDolunca='fener', agir=14,
            plan='Işıklı robot kumdan çıktı! Çocuğa ver.',
            gecis=[G('Konuldu', 'robot', 'cocuk', 'Basari', alir=True), giz],
            ipucu=[('robot', 'cocuk', 'Işıklı robotu çocuğa ver.')])
    s.kaza('fener', 'Cam fenerler devrildi: kumda yosun, yengeç ve cam kırıkları!', nereye='saksi', iz='YosunYengec', kirilan='saksi')
    return s


def s117():
    s = Seviye(117, 'D3_117_GeceDondurma', 'YazlikSalon', 'A', 'T24',
               'Delilleri karart! Gece dondurma kaşıklanmış: kırıntılar halıda, tepsi sallanıyor, yüz çikolata; büyükanne 34 saniyede merdivende!',
               'Tepsi dengede, halı temiz, yüz pırıl pırıl: büyükanne "Uslu torunum!" dedi!', 'd3FincanKulesi', gece=True)
    s.anne(34, 2.15, -1.72)  # A4 zorluk 2026-12-22: 26 → 34
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('Masa', -0.6, 0, -0.4), Y('D3_FincanKulesi', -0.6, 0.72, -0.4, 0, 'tepsi', 'sure=3.4;salinim=1.0'),
          Y('YnPecete', -0.85, 0.73, -0.55, 20, 'pecete'),
          Y('YnKirinti', 0.4, 0, 0.9, 0, 'kirinti1'), Y('YnKirinti', 0.1, 0, 0.3, 50, 'kirinti2'),
          Y('YnKirinti', 0.8, 0, -0.3, 100, 'kirinti3'), Y('YnKirinti', 0.3, 0, -1.2, 150, 'kirinti4'),
          Y('YnRobotSupurge', 1.6, 0, -1.6, 315, 'supurge'),
          Y('YnYuzSilme', 0, 0, 0),
          Y('D2_Kosul', 0, 0, 0, 0, 'kosul', 'kosullar=Dokunuldu tepsi dengelendi|Dokunuldu supurge temizledi|Dokunuldu yuz silindi'),
          Y('Kedi', -1.6, 0.01, 0.8, 60, 'kedi'))
    s.cocuk(-1.3, 0.4, 120)
    kz = [G('Dokunuldu', 'kosul', 'tamam', 'Basari'), G('Dokunuldu', 'supurge', 'carpti', 'Kaza', 'carpti', hemen=True),
          G('Dokunuldu', 'tepsi', 'devrildi', 'Kaza', 'devrildi', hemen=True),
          G('Dokunuldu', 'supurge', 'kaptanKedi', 'Basari', hareket='Kikir+Alkis', gizli=True,
            bitis='Kedi süpürgenin kaptanı: büyükanne gülmekten delilleri görmedi!')]
    s.durum('panik', 'd3FincanKulesi', istek=('pecete',), anneKaza='anneGordu',
            gecis=[G('Konuldu', 'pecete', 'cocuk', 'Sonraki', 'silYuz', alir=True)] + kz,
            ipucu=[('tepsi', '', 'Sallanan dondurma tepsisine dokun, yeşil ortada dengede tut.'),
                   ('supurge', '', 'Robot süpürgeye dokun, halıdaki kırıntıları süpür.'),
                   ('pecete', 'cocuk', 'Masadaki peçeteyi çocuğa ver, çikolatalı yüzünü sil.')])
    s.durum('silYuz', 'd3FincanKulesi', anneKaza='anneGordu', plan='Peçeteyi aldı: çikolatalı yüzünü sil!',
            gecis=[G('Dokunuldu', 'yuz', 'silindi', 'Sonraki', 'son')] + kz,
            ipucu=[('yuz', '', 'Açılan pencerede çocuğun çikolatalı yüzünü parmağınla sil.')])
    s.durum('son', 'd3FincanKulesi', anneKaza='anneGordu', plan='Yüz tertemiz! Kalan delilleri kaldır.',
            gecis=kz,
            ipucu=[('tepsi', '', 'Sallanan dondurma tepsisine dokun, yeşil ortada dengede tut.'),
                   ('supurge', '', 'Robot süpürgeye dokun, halıdaki kırıntıları süpür.')])
    s.kaza('anneGordu', 'Büyükanne merdivende: dondurma lekesi, kırıntı, çikolatalı surat… yakalandık!', iz='Dondurma')
    s.kaza('carpti', 'Bam! Süpürge çocuğa çarptı: dondurma kâsesi halıya!', nereye='supurge', iz='Dondurma')
    s.kaza('devrildi', 'Tepsi devrildi: eriyen dondurma halıda göl oldu!', nereye='tepsi', iz='Dondurma', tetik='tepsi')
    return s


def s118():
    s = Seviye(118, 'D3_118_GeceSuKilit', 'BuyukMutfak', 'A', 'T24',
               'Gece! Kurabiye dolabına tırmanıyor; veranda kapısı aralık, anahtar verandadaki su kovasının dibinde!',
               'Kapı kilitli, sıcak süt kokusu: çocuk kupasını alıp esneye esneye yatağa!', 'd3Kova', gece=True)
    s.kamera2(*KAM2, 'kam.veranda2', 'VERANDA · KAM 2')
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93), Y('KapakliDolap', -0.1, 0, 2.03),
          Y('D3_EskiRadyo', -0.1, 0.95, 2.0, 0, 'radyo', 'hedef=0.3;tuzak=0.8'),
          Y('B3_KapiKilidi', 1.0, 0.9, 2.22),
          Y('Masa', -0.4, 0, -0.3), Y('YnKupa', -0.3, 0.73, -0.2, 0, 'kupa'),
          Y('D2_MasaVantilator', 1.3, 0, -1.0, 73, 'vantilator', 'iyi=kupa'))
    s.yanOda('veranda')
    s.yer(Y('D3_SuKovasiDerin', 6.3, 0, 1.3, 0, 'suKovasi'),
          Y('D3_DuvarMuslugu', 6.3, 0.8, 1.57, 0, 'musluk', 'acik=0'),
          Y('Anahtar', 6.3, 0.06, 1.3, 30, 'anahtar', kilitli=True),
          Y('D3_LastikTipa', 5.6, 0, -0.3, 30, 'tipa'))
    s.cocuk(-0.9, -1.2, 40)
    giz = G('Dokunuldu', 'radyo', 'frekansTuttu', 'Basari', hareket='Uyu', gizli=True, bitis='Radyoda ninni: çocuk kurabiyeyi unutup tezgâhın dibinde uyuyakaldı!', bitisAnahtar='ninni')
    s.durum('kova', 'd3Kova', hedef='dolap', varinca=2, sureDolunca='kurabiye', agir=22,  # A4: D3 orta 24 → 22
            istek=('icecek',),
            gecis=[G('Dokunuldu', 'suKovasi', 'yuzdu', 'Sonraki', 'kilit'), giz],
            ipucu=[('tipa', 'gider', 'KAM 2 ile verandaya geç, tıpayı derin kovanın giderine tak.'),
                   ('musluk', '', 'Musluğu aç: anahtar suyla yüzsün.')])
    s.durum('kilit', 'kilit', hedef='dolap', varinca=2, sureDolunca='kurabiye', agir=18,
            plan='Anahtar yüzdü! Çocuk şimdi dolabın kapağını açmaya gidiyor.',
            gecis=[G('Konuldu', 'anahtar', 'kapiKilidi', 'Sonraki', 'koku'), giz],
            ipucu=[('anahtar', 'kapiKilidi', 'Anahtarı mutfaktaki veranda kapısının kilidine tak.')])
    s.durum('koku', 'kek', hedef='dolap', varinca=2, sureDolunca='kurabiye', agir=14,
            plan='Kapı kilitli! Ama kurabiye kavanozu hâlâ dolapta.',
            gecis=[G('Dokunuldu', 'koku', 'kokuCekti', 'Sonraki', 'uyku'), giz],
            ipucu=[('kupa', 'vantilatorOnu', 'Sıcak süt kupasını vantilatörün önüne koy: koku yayılsın.')])
    s.durum('uyku', 'ay', hedef='kupa', varinca=1, yaklasma=0.5, varincaAl='kupa', varisHareketi='Ic',
            plan='Sıcak süt kokusu! Kupasını alıp esniyor.')
    s.kaza('kurabiye', 'Dolaba tırmandı: kurabiye kavanozu devrildi, mutfak su ve kırıntı!', nereye='dolap', iz='Su', kirilan='kavanoz')
    return s


def s119():
    s = Seviye(119, 'D3_119_GeceDenizalti', 'YazlikBanyo', 'D', 'T24',
               'Gece! Kovada köpük fırtınası başlatıp dolaptaki makasla kâğıt gemi kesecek!',
               'Ayna silindi, dolap kilitli, denizaltı yüzdü: çocuk denizaltısıyla uykuya!', 'd3Tekne', gece=True)
    s.yer(Y('Lavabo', -0.5, 0, 1.24),
          Y('D2_BuharliCam', -0.5, 1.05, 1.47, 0, 'buharliAyna', 'ipucu=kadran;ipucuAci=90'),
          Y('YnCamasirMakinesi', 0.65, 0, 1.15, 0, '',
            'mod=Kadran;olayEsya=makineKilit;olayYer=kilitlendi;hedefAci=90;onKosulEsya=buharliAyna;onKosulYer=buharSilindi'),
          Y('D3_SuKovasiDerin', -1.2, 0, 1.2, 0, 'suKovasi', 'yuzen=tekne'),
          Y('D3_DuvarMuslugu', -1.2, 0.8, 1.47, 0, 'musluk', 'acik=0'),
          Y('D3_PlastikTekne', -1.2, 0.06, 1.2, 0, 'tekne', kilitli=True),
          Y('D3_LastikTipa', 0.7, 0, -0.5, 30, 'tipa'),
          Y('BahceHavlu', 0.1, 0.06, -0.9, 20, 'havlu'))  # A4: zeminin 6 cm altındaydı
    s.cocuk(-0.2, -0.6, 20)
    giz = GIZLI('havlu', 'Havluyu verdin: bornoz gibi sarındı, kâğıt gemiyi unuttu!')
    s.durum('ayna', 'kopuk', hedef='camasirMakinesi', varinca=2, sureDolunca='makas', agir=22, istek=('yumusak',),
            gecis=[G('Dokunuldu', 'buharliAyna', 'buharSilindi', 'Sonraki', 'kadran'),
                   G('Dokunuldu', 'makineKilit', 'tasti', 'Kaza', 'kopuk', hemen=True), giz],
            ipucu=[('buharliAyna', '', 'Buğulu aynayı parmağınla sil, altındaki kilit ayarını gör.')])
    s.durum('kadran', 'kilit', hedef='camasirMakinesi', varinca=2, sureDolunca='makas', agir=18,
            plan='Ayna silindi! Çocuk makas dolabına uzanıyor.',
            gecis=[G('Dokunuldu', 'makineKilit', 'kilitlendi', 'Sonraki', 'kova'),
                   G('Dokunuldu', 'makineKilit', 'tasti', 'Kaza', 'kopuk', hemen=True), giz],
            ipucu=[('camasirMakinesi', '', 'Dolabın kilit kadranını aynada gördüğün ayara çevir.')])
    s.durum('kova', 'd3Kova', hedef='suKovasi', varinca=2, sureDolunca='kopukKova', agir=16,
            plan='Dolap kilitli! Şimdi kovada köpük fırtınası çıkaracak.',
            gecis=[G('Dokunuldu', 'suKovasi', 'yuzdu', 'Sonraki', 'ver'), giz],
            ipucu=[('tipa', 'gider', 'Tıpayı kovanın dibindeki gidere tak.'),
                   ('musluk', '', 'Musluğu aç: oyuncak denizaltı yüzeye çıksın.')])
    s.durum('ver', 'd3Tekne', hedef='suKovasi', varinca=2, sureDolunca='kopukKova', agir=14,
            plan='Denizaltı yüzdü! Çocuğa ver.',
            gecis=[G('Konuldu', 'tekne', 'cocuk', 'Basari', hareket='Uyu', alir=True), giz],
            ipucu=[('tekne', 'cocuk', 'Oyuncak denizaltıyı çocuğa ver.')])
    s.kaza('makas', 'Dolaptaki makası kaptı: havlular kâğıt gemi oldu, banyo su içinde!', nereye='camasirMakinesi', iz='Su')
    s.kaza('kopuk', 'Yanlış ayar: dolap kapağı fırladı, şampuanlar kovaya!', nereye='camasirMakinesi', iz='Su')
    s.kaza('kopukKova', 'Kovaya şampuan döktü: banyo köpük denizi, ayna yine buğulu!', nereye='suKovasi', iz='Su')
    return s


def s120():
    s = Seviye(120, 'D3_120_TatilFinal', 'Veranda', 'A', 'T24',
               'DÜNYA 3 FİNALİ! Tatilin son gecesi: hatıra kavanozları sallanıyor, kumsal kapısı açık, büyükanne salonda uyukluyor!',
               'Kavanozlar dengede, kapı kilitli, duvarda dev balina, radyoda ninni: tatilin en güzel gecesi!', 'yildiz', tur=2, gece=True)
    s.kamera2(*KAM2, 'kam.salon2', 'YAZLIK SALON · KAM 2')
    s.yer(Y('FinalKutlama', 0, 0, 0),
          Y('Masa', 0.35, D, 0.75), Y('D3_FincanKulesi', 0.35, D + 0.72, 0.75, 0, 'kavanoz', 'sure=3.2;salinim=1.2'),
          Y('D3_SuKovasiDerin', -0.2, D, 2.2, 0, 'suKovasi'),
          Y('D3_DuvarMuslugu', -0.2, 0.84, 2.47, 0, 'musluk', 'acik=0'),
          Y('Anahtar', -0.2, D + 0.06, 2.2, 30, 'anahtar', kilitli=True),
          Y('B3_KapiKilidi', -0.82, 0.95, 2.47),
          Y('D3_KumTepecigi', -1.6, D, 0.1, 0, 'tepe1'),
          Y('D3_KumTepecigi', -0.6, D, -0.5, 60, 'tepe2', 'hedef=1;icindeki=tipa'),
          Y('D3_KumTepecigi', 1.75, 0, -0.2, 100, 'tepe3'),
          Y('D3_LastikTipa', -0.6, D + 0.05, -0.5, 30, 'tipa'),
          Y('D3_Dedektor', -1.8, D, -0.6, 30, 'dedektor'),
          Y('D3_Hamak', 2.0, 0, 1.27, 90))
    s.yanOda('salon')
    s.yer(Y('D3_UyuyanBuyukanne', 6.9, 0, 0.7, 240, 'buyukanne', 'gurultululer=anahtar'),
          Y('D3_GolgeLambasi', 5.6, 0, 0.9, 180, 'golgeLambasi'),
          Y('D3_PelusBalina', 5.5, 0, -0.6, 30, 'balina'),
          Y('KucukDolap', 6.2, 0, 1.3), Y('D3_EskiRadyo', 6.2, 0.46, 1.3, 0, 'radyo', 'hedef=0.45;tuzak=0.85'),
          Y('D3_AileAlbumu', 6.15, 0, -1.0, 25, 'album'))  # sapma tamamlandı (2026-12-20): aile albümü gizlisi; Revize 6: koltuğun içinden çıktı (zemine 9 cm gömülüyordu)
    s.cocuk(-0.7, 0.6, 200)
    uyan = [G('Dokunuldu', 'buyukanne', 'uyandi', 'Kaza', 'uyandi', hemen=True)]
    album = GIZLI('album', 'Aile albümünü verdin: çocuk albüme sarılıp büyükanneye gülümsedi, ikisi de mışıl mışıl!')
    s.durum('kavanoz', 'd3FincanKulesi', hedef='kavanoz', varinca=2, sureDolunca='kavanoz', agir=18, istek=('oyuncakHayvan',),
            gecis=[G('Dokunuldu', 'kavanoz', 'dengelendi', 'Sonraki', 'kapi'),
                   G('Dokunuldu', 'kavanoz', 'devrildi', 'Kaza', 'kavanoz', hemen=True)] + uyan,
            ipucu=[('kavanoz', '', 'Hatıra kavanozlarına dokun, yeşil ortada dengede tut.')])
    s.durum('kapi', 'd3Kova', hedef='tepe3', varinca=2, sureDolunca='kumsal', agir=24,  # A4: dar süre 16 → 24
           
            plan='Kavanozlar dengede! Şimdi kumsal kapısına yürüyor.',
            gecis=[G('Dokunuldu', 'suKovasi', 'yuzdu', 'Sonraki', 'kilit')] + uyan,
            ipucu=[('dedektor', '', 'Dedektörü tepeciklerde gezdir, kumdaki tıpayı bul.'),
                   ('tipa', 'gider', 'Tıpayı kovanın dibindeki gidere tak.'),
                   ('musluk', '', 'Musluğu aç: anahtar yüzsün.')])
    s.durum('kilit', 'kilit', hedef='tepe3', varinca=2, sureDolunca='kumsal', agir=14,
            plan='Anahtar yüzdü! Kapıyı açmak üzere!',
            gecis=[G('Konuldu', 'anahtar', 'kapiKilidi', 'Sonraki', 'golge')] + uyan,
            ipucu=[('anahtar', 'kapiKilidi', 'Anahtarı veranda kapısının kilidine tak.')])
    s.durum('golge', 'd3Balina', hedef='buyukanne', varinca=2, sureDolunca='firar', agir=14,
            plan='Kapı kilitli! Çocuk salona süzülüyor: büyükanneyi uyandıracak!',
            gecis=[G('Dokunuldu', 'golgeLambasi', 'golgeAcik', 'Sonraki', 'ninni'), album] + uyan,
            ipucu=[('balina', 'lambaOnu', 'KAM 2 ile salona geç, peluş balinayı gölge lambasının önüne koy.')])
    s.durum('ninni', 'muzik', hedef='buyukanne', varinca=2, sureDolunca='firar', agir=12,
            plan='Duvarda dev balina! Son adım: ninni.',
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Basari', hareket='Uyu'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True), album] + uyan,
            ipucu=[('radyo', '', 'Radyoda ninni kanalını yakala: dalgaları üst üste oturt.')])
    s.kaza('kavanoz', 'Hatıra kavanozları devrildi: deniz kabukları ve kum güvertede!', nereye='kavanoz', iz='KumKovasi', tetik='kavanoz')
    s.kaza('kumsal', 'Kumsal kapısından kaçtı: gece denizinde kum kovasıyla dalga kovalıyor!', nereye='tepe3', iz='KumKovasi')
    s.kaza('firar', 'Büyükannenin dizine tırmandı: büyükanne uyandı, tatilin son gecesi bitti!', nereye='buyukanne', iz='KumKovasi')
    s.kaza('uyandi', 'Büyükanne uyandı: "Bu saatte ne arıyorsunuz?" Final bitti!', nereye='buyukanne', iz='KumKovasi')
    s.kaza('cizirti', 'Cızırtılı kanal: büyükanne yerinden sıçradı!', nereye='radyo', iz='KumKovasi')
    s.j['dedektorCeza'] = 1.5  # A4 zorluk 2026-12-22: finalde yanlış tepecik cezası 1,5 sn (öbür bölümlerde 3)
    return s


SEVIYELER = [s111, s112, s113, s114, s115, s116, s117, s118, s119, s120]
