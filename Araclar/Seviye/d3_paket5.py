# -*- coding: utf-8 -*-
"""Dünya 3 · Paket 5 · Seviye 81–90 (Aşama 6, 2026-12-19). Çalıştır: python -I Araclar/Seviye/d3_uret.py 5
Veranda güvertesi (x -2,5..1,3; z -0,9..2,48) 4 cm yüksek: üstündeki eşyalar y=0,04."""
from d3_ortak import Seviye, Y, G, GIZLI

D = 0.04  # veranda güvertesi


def s81():
    s = Seviye(81, 'D3_81_TipaAnahtar', 'YazlikBanyo', 'A', 'T17',
               'Banyo kapısının anahtarı derin kovanın dibinde: çocuk kovaya kafa üstü dalacak!',
               'Anahtar suyla yüzdü, kapı kilitlendi: çocuk kovada kaptancılık oynuyor!', 'd3Kova')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Lavabo', -1.0, 0, 1.24),
          Y('D3_SuKovasiDerin', -0.15, 0, 1.2, 0, 'suKovasi'),
          Y('D3_DuvarMuslugu', -0.15, 0.8, 1.47, 0, 'musluk', 'acik=0'),
          Y('Anahtar', -0.15, 0.06, 1.2, 30, 'anahtar', kilitli=True),
          Y('B3_KapiKilidi', 1.47, 0.95, -0.22, 90),  # A3b D3-27: banyo kapısının yanında
          Y('D3_LastikTipa', 0.75, 0, -0.55, 30, 'tipa'),
          Y('D3_PlastikTekne', -0.95, 0, -0.35, 60, 'tekne'),
          Y('BanyoPaspasi', 0.3, 0, 0.2, 0))
    s.cocuk(-0.7, -1.0, 40)
    giz = GIZLI('tekne', 'Tekneyi verdin: kova okyanus, çocuk kaptan!')
    s.durum('kova', 'd3Kova', hedef='suKovasi', varinca=2, sureDolunca='dalis', agir=24, istek=('su', 'oyuncak'),
            gecis=[G('Dokunuldu', 'suKovasi', 'yuzdu', 'Sonraki', 'kilit'), giz],
            ipucu=[('tipa', 'gider', 'Lastik tıpayı derin kovanın dibindeki gidere tak.'),
                   ('musluk', '', 'Musluğa dokunup suyu aç: anahtar suyla yüzeye çıkacak!')])
    s.durum('kilit', 'kapi', hedef='anahtar', varinca=2, sureDolunca='kacti', agir=20, istek=('su', 'oyuncak'),
            plan='Anahtar yüzdü! Kapıp kumsala kaçacak!',
            gecis=[G('Dokunuldu', 'kapiKilidi', 'kapali', 'Sonraki', 'oyna'), giz],
            ipucu=[('anahtar', 'kapiKilidi', 'Yüzen anahtarı al, kapının kilidine tak.')])
    s.durum('oyna', 'd3Tekne', hedef='suKovasi', varinca=1, yaklasma=0.55, varisHareketi='Heyecan',
            plan='Kapı kilitli! Kovadaki suyla oynamaya dönüyor.')
    s.kaza('dalis', 'Kovaya kafa üstü daldı: banyo göle döndü, anahtar hâlâ dipte!', nereye='suKovasi', iz='Su')
    s.kaza('kacti', 'Anahtarı kaptı, kapıyı açtı: ıslak mayoyla kumsala koşuyor!', nereye='anahtar', iz='Su')
    return s


def s82():
    s = Seviye(82, 'D3_82_LimonataTezgah', 'Veranda', 'A', 'T22',
               'Büyükannenin limonata sebili verandada: çocuk onu kucaklayıp limonata dükkânı açacak!',
               'Kurdele kesildi, bardak doldu: çocuk limonatasını yudumluyor!', 'kupa')
    s.yer(Y('Masa', 0.35, D, 0.75), Y('YnSebil', 0.45, D + 0.72, 0.85, 0),
          Y('Sandalye', 0.35, D, 1.45, 180),
          Y('YnMakas', -0.05, D + 0.72, 0.55, 30, 'makas', 'mod=Kes;olayEsya=kurdele;olayYer=kesildi'),
          Y('YnBardak', -1.5, D, 1.2, 0, 'bardak'),
          Y('D3_Hamak', 2.0, 0, 1.27, 90),
          Y('D3_GunesSapkasi', 1.6, 0, -1.4, 20, 'gunesSapkasi'),
          Y('BahceSaksi1', -2.0, D, 2.1, 0, 'saksi'))
    s.cocuk(-1.1, -1.4, 40)
    giz = GIZLI('gunesSapkasi', 'Hasır şapkayı taktı: limonatacı amca gibi müşteri bekliyor!')
    tasti = G('Dokunuldu', 'bardak', 'tasti', 'Kaza', 'yapis', hemen=True)
    s.durum('kurdele', 'fiyonk', hedef='sebil', varinca=2, sureDolunca='devirdi', agir=22, istek=('icecek', 'sapka'),
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Sonraki', 'doldur'),
                   G('Dokunuldu', 'bardak', 'doldu', 'Sonraki', 'kes'), tasti, giz],
            ipucu=[('makas', '', 'Masadaki makasla sebilin kapağını bağlayan kurdeleyi kes.')])
    s.durum('doldur', 'kupa', hedef='sebil', varinca=2, sureDolunca='devirdi', agir=18,
            plan='Kurdele kesildi! Şimdi sebili kucaklamaya gidiyor.',
            gecis=[G('Dokunuldu', 'bardak', 'doldu', 'Sonraki', 'ic'), tasti, giz],
            ipucu=[('bardak', 'muslukYuvasi', 'Boş bardağı sebilin musluğunun altına koy.'),
                   ('sebil', '', 'Sebile dokun, limonatayı taşırmadan yeşil çizgiye kadar doldur.')])
    s.durum('kes', 'fiyonk', hedef='sebil', varinca=2, sureDolunca='devirdi', agir=18,
            plan='Bardak dolu ama kurdeleli kapağı açmak istiyor!',
            gecis=[G('Dokunuldu', 'kurdele', 'kesildi', 'Sonraki', 'ic'), giz],
            ipucu=[('makas', '', 'Masadaki makasla sebilin kapağını bağlayan kurdeleyi kes.')])
    s.durum('ic', 'kupa', hedef='bardak', varinca=1, kosar=True, yaklasma=0.4, varincaAl='bardak', varisHareketi='Ic',
            plan='Limonata hazır! Bardağına koşuyor.')
    s.kaza('devirdi', 'Sebili kucakladı: limonata verandaya döküldü, arılar vızır vızır!', nereye='sebil', iz='Dondurma')
    s.kaza('yapis', 'Bardak taştı: veranda yapış yapış limonata gölü!', nereye='bardak', iz='Dondurma')
    return s


def s83():
    s = Seviye(83, 'D3_83_KumdakiDuduk', 'PlajAvlu', 'A', 'T23',
               'Hazine bulacağım diye büyükannenin çiçek saksısını kazmaya gidiyor!',
               'Dedektör bip bip etti, hazine anahtarı bulundu: çocuk korsan oldu!', 'd3Dedektor')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('D3_KumTepecigi', -1.5, 0, -0.6, 0, 'tepe1'),
          Y('D3_KumTepecigi', -0.55, 0, -1.7, 40, 'tepe2'),
          Y('D3_KumTepecigi', 1.25, 0, 0.9, 80, 'tepe3', 'hedef=1;icindeki=anahtar'),
          Y('D3_KumTepecigi', 0.35, 0, 1.95, 120, 'tepe4'),
          Y('Anahtar', 1.25, 0.05, 0.9, 30, 'anahtar'),
          Y('D3_Dedektor', 0.45, 0, -1.55, 20, 'dedektor'),
          Y('BahceSaksi1', 2.0, 0, 1.4, 0, 'saksi'), Y('BahceSaksi2', 2.15, 0, 1.0, 0, 'saksi2'),
          Y('BahceKurek', 1.75, 0, 1.75, 60, 'kurek'),
          Y('D3_OyuncakYengec', 1.6, 0, -1.9, 200, 'oyuncakYengec'))
    s.cocuk(-0.2, -0.6, 60)
    giz = GIZLI('oyuncakYengec', 'Kurmalı yengeci verdin: yan yan yürüme yarışı!')
    s.durum('kaz', 'saksi', hedef='saksi', varinca=2, sureDolunca='kazdi', agir=24, istek=('oyuncakHayvan', 'oyuncak'),
            gecis=[G('Dokunuldu', 'tepe3', 'bulundu', 'Sonraki', 'ver'), giz],
            ipucu=[('dedektor', '', 'Oyuncak dedektörü kum tepeciklerinin üstünde gezdir; bip sesi en hızlı olan tepeciğe dokun!')])
    s.durum('ver', 'd3KumTepesi', hedef='saksi', varinca=2, sureDolunca='kazdi', agir=18,
            plan='Kumdan bir şey çıktı ama çocuk hâlâ saksıya gidiyor!',
            gecis=[G('Konuldu', 'anahtar', 'cocuk', 'Basari', alir=True), giz],
            ipucu=[('anahtar', 'cocuk', 'Kumdan çıkan hazine anahtarını çocuğa ver.')])
    s.kaza('kazdi', 'Saksıyı kazdı: begonviller kumda, büyükanne şapkasını tuttu!', nereye='saksi', iz='YosunYengec')
    return s


def s84():
    s = Seviye(84, 'D3_84_BuyukanneRadyo', 'BuyukMutfak', 'A', 'T19',
               'Hamur masasındaki un paketini kapıp tavana savuracak!',
               'Dondurmacı şarkısı radyoda: çocuk mutfakta dans ediyor!', 'd3Radyo')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('MtfBuzdolabi', -1.85, 0, 1.9), Y('MtfOcak', -1.1, 0, 1.93),
          Y('KapakliDolap', -0.1, 0, 2.03),
          Y('D3_EskiRadyo', -0.1, 0.95, 2.0, 0, 'radyo', 'hedef=0.76;gizli=0.22;tuzak=0.48'),
          Y('MtfTezgahCekmeceli', 1.95, 0, 0.75, 90),
          Y('Masa', 0.5, 0, -0.3), Y('MtfUnPaketi', 0.45, 0.73, -0.25, 20, 'un'),
          Y('MtfTahtaKasik', 0.7, 0.73, -0.45, 70, 'tahtaKasik'),
          Y('Kedi', 1.4, 0.01, -1.3, 300, 'kedi'))
    s.cocuk(-1.2, -1.2, 40)
    s.durum('un', 'un', hedef='un', varinca=2, sureDolunca='unBulutu', agir=24, istek=('muzik',),
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Sonraki', 'dans'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True),
                   G('Dokunuldu', 'radyo', 'gizliFrekans', 'Basari', hareket='Git:pencere+EtrafaBak+Sevinc', gizli=True,
                     bitis='Kuş sesleri! Çocukla kedi pencereye koşup cıvıltıyı dinliyor!', bitisAnahtar='kus')],
            ipucu=[('radyo', '', 'Eski radyoya dokun, ibreyi kaydırıp iki ses dalgasını üst üste oturt!')])
    s.durum('dans', 'muzik', hedef='radyo', varinca=1, yaklasma=0.7, varisHareketi='Dans',
            plan='Dondurmacı şarkısı! Unu bırakıp radyoya koşuyor.')
    s.kaza('unBulutu', 'Un paketini tavana savurdu: mutfak kar yağmış gibi bembeyaz!', nereye='un', iz='Un')
    s.kaza('cizirti', 'CIZZT! Radyo cızırdadı: kedi zıpladı, un paketi devrildi!', nereye='un', iz='Un')
    return s


def s85():
    s = Seviye(85, 'D3_85_FincanKulesi', 'YazlikSalon', 'A', 'T18',
               'Çocuk sehpaya çarptı: büyükannenin porselen fincan kulesi sallanıyor!',
               'Kule dengelendi: çocuk kanepede alkışlıyor, tek fincan kırılmadı!', 'd3FincanKulesi')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.3),
          Y('D3_PorselenVitrin', 1.35, 0, 2.18),
          Y('Masa', 0.45, 0, 0.35), Y('D3_FincanKulesi', 0.45, 0.72, 0.35, 0, 'fincanKulesi', 'sure=3.5;salinim=0.8'),
          Y('Koltuk', 1.85, 0, -0.4, 270), Y('KoltukMinderi', 1.85, 0.36, -0.4, 80, 'yastik'))
    s.cocuk(-0.5, -0.8, 50)
    s.durum('kule', 'd3FincanKulesi', hedef='fincanKulesi', varinca=2, sureDolunca='devrildi', agir=24, istek=('yumusak',),
            gecis=[G('Dokunuldu', 'fincanKulesi', 'dengelendi', 'Sonraki', 'otur'),
                   G('Dokunuldu', 'fincanKulesi', 'devrildi', 'Kaza', 'devrildi', hemen=True),
                   GIZLI('yastik', 'Dantel minderi verdin: minderine kurulup kuleyi hayranlıkla seyrediyor!')],
            ipucu=[('fincanKulesi', '', 'Sallanan fincan kulesine dokun; telefonu hafifçe eğerek ya da parmağını kaydırarak yeşil ortada tut!')])
    s.durum('otur', 'kalp', hedef='kanepe', varinca=1, yaklasma=0.6, varisHareketi='Alkis',
            plan='Kule sapasağlam! Kanepeye zıplayıp alkışlıyor.')
    s.kaza('devrildi', 'Şangır şungur! Fincanlar halıya, pasta kreması burnuna!', nereye='fincanKulesi', iz='Fincan')
    return s


def s86():
    s = Seviye(86, 'D3_86_RanzaYelkenli', 'MisafirOda', 'A', 'T20',
               'Üst ranzadaki maket yelkenliye tırmanacak: sandalyeyi çoktan dayadı!',
               'Leğendeki tekne rüzgârla yüzdü: çocuk maketi unutup kaptanlığa başladı!', 'd3Tekne')
    s.yer(Y('D3_Ranza', -1.35, 0, 0.9, 0),
          Y('D2_MaketGemi', -1.35, 1.48, 1.2, 90, 'maket', kilitli=True),
          Y('YnKapiHedefi', -1.35, 1.6, 1.2, 0, '', 'olayEsya=maket;olayYer=devrildi;hava=1;su=0;tuzak=1'),
          Y('Sandalye', -0.6, 0, 1.35, 250),
          Y('D3_PlajCantasi', 1.3, 0, 1.6, 0, 'plajCantasi', 'cikar=sacKurutma'),
          Y('YnSacKurutma', 1.3, 0.3, 1.6, 150, 'sacKurutma'),
          Y('D2_SismeHavuz', 0.5, 0, -0.6, 0, 'legen', 'sisik=1;dolu=1;etkin=0'),
          Y('D3_PlastikTekne', 0.5, 0.115, -0.6, 30, 'tekne', 'yuzer=1;tetik=tekne;tetikYer=yuzdu;yaricap=0.28', kilitli=True),
          Y('YnKapiHedefi', 0.55, 0.15, -0.55, 0, '', 'olayEsya=tekne;olayYer=yuzdu;hava=1;su=0;tuzak=0'),
          Y('D3_GunesSapkasi', 1.5, 0, -1.3, 20, 'gunesSapkasi'))
    s.cocuk(0.3, -1.3, 330)
    giz = GIZLI('gunesSapkasi', 'Hasır şapkayı taktı: ranzada kaptan köşkü kurdu!')
    s.durum('canta', 'd2Gemi', hedef='maket', varinca=2, sureDolunca='tirmandi', agir=22, istek=('sapka', 'su'),
            gecis=[G('Dokunuldu', 'plajCantasi', 'fermuarAcik', 'Sonraki', 'ufle'),
                   G('Dokunuldu', 'maket', 'devrildi', 'Kaza', 'ucti', hemen=True), giz],
            ipucu=[('plajCantasi', '', 'Plaj çantasına dokun, fermuarı boydan boya çekip aç.')])
    s.durum('ufle', 'd2Firilak', hedef='maket', varinca=2, sureDolunca='tirmandi', agir=18,
            plan='Çantadan saç kurutma çıktı! Çocuk hâlâ ranzaya tırmanıyor.',
            gecis=[G('Dokunuldu', 'tekne', 'yuzdu', 'Sonraki', 'kaptan'),
                   G('Dokunuldu', 'maket', 'devrildi', 'Kaza', 'ucti', hemen=True), giz],
            ipucu=[('sacKurutma', '', 'Saç kurutmayı leğendeki teknenin yelkenine tut: rüzgârla yüzsün!')])
    s.durum('kaptan', 'd3Tekne', hedef='legen', varinca=1, kosar=True, yaklasma=0.5, varisHareketi='Heyecan',
            plan='Tekne yüzüyor! Ranzayı bırakıp leğene koşuyor.')
    s.kaza('tirmandi', 'Sandalyeden üst ranzaya tırmandı: maket yelkenli direğiyle yere çakıldı!', nereye='maket', iz='Bant')
    s.kaza('ucti', 'Rüzgârı ranzaya tuttun: maket yelkenli yere uçtu, direği çatladı!', nereye='maket', iz='Bant')
    return s


def s87():
    s = Seviye(87, 'D3_87_GunesAynasi', 'YazlikSalon', 'B', 'T18',
               'Büyükannenin yün sepeti açık: çocuk yünleri söküp salonu örümcek ağına çevirecek!',
               'Işık halıya düştü, kedi zıpladı: çocuk yünü unutup kediyle ışık kovalıyor!', 'd3Ayna')
    s.ozellik(yeniMekanik=True)
    s.yer(Y('Kanepe', -0.6, 0, 1.9), Y('Lamba', -2.1, 0, 2.1), Y('OvalHali', -0.2, 0, 0.0),
          Y('D3_ElAynasi', 0.35, 0, 1.2, 0, 'ayna', 'dogru=2;tuzak=1;bas=3;hedefNokta=-0.2,0'),
          Y('CamasirSepeti', 1.9, 0, -0.6), Y('Yumak', 1.85, 0.3, -0.6, 0, 'yumak', kilitli=True),
          Y('Kedi', -1.3, 0.01, -0.4, 60, 'kedi'),
          Y('KucukTop', -1.5, 0.06, 0.9, 0, 'top'))
    s.cocuk(-0.4, -1.3, 60)
    s.durum('yun', 'yumak', hedef='yumak', varinca=2, sureDolunca='yun', agir=24, istek=('kedi',),
            gecis=[G('Dokunuldu', 'ayna', 'yansidi', 'Sonraki', 'kovala'),
                   GIZLI('top', 'Topu verdin: kediyle top kovalamaca, yünler sepette kaldı!')],
            ipucu=[('ayna', '', 'Güneşin önündeki aynaya dokunup çevir: ışık lekesi halının ortasına düşsün!')])
    s.durum('kovala', 'kedi', hedef='kedi', varinca=1, kosar=True, yaklasma=0.6, varisHareketi='Sev',
            plan='Halıda ışık! Kedi zıpladı, çocuk da peşinde.')
    s.kaza('yun', 'Yünleri söktü: koltuklar, lamba, kedi… her yer rengârenk örümcek ağı!', nereye='yumak', iz='Kedi')
    return s


def s88():
    s = Seviye(88, 'D3_88_IlkGunFinal', 'Veranda', 'B', 'T22',
               'Final! İlk gün şenliği: çocuk dondurmacıya kaçacak, saksıları kazacak, hamağa tırmanacak!',
               'Kapı kilitli, kürek bulundu, radyoda dondurmacı şarkısı: yazlığın ilk günü kutlandı!', 'yildiz', tur=2)
    s.yer(Y('D3_SuKovasiDerin', 0.0, D, 2.2, 0, 'suKovasi'),
          Y('D3_DuvarMuslugu', 0.0, 0.84, 2.47, 0, 'musluk', 'acik=0'),
          Y('Anahtar', 0.0, D + 0.06, 2.2, 30, 'anahtar', kilitli=True),
          Y('B3_KapiKilidi', -0.82, 0.95, 2.47),
          Y('D3_LastikTipa', 0.9, D, -0.5, 40, 'tipa'),
          Y('D3_KumTepecigi', -1.6, D, 0.1, 0, 'tepe1'),
          Y('D3_KumTepecigi', -0.4, D, -0.55, 60, 'tepe2', 'hedef=1;icindeki=kurek'),
          Y('D3_KumTepecigi', 1.75, 0, 0.0, 100, 'tepe3'),
          Y('BahceKurek', -0.4, D + 0.05, -0.55, 60, 'kurek'),
          Y('D3_Dedektor', -1.8, D, -0.6, 30, 'dedektor'),
          Y('Masa', 0.75, D, 0.9), Y('D3_EskiRadyo', 0.75, D + 0.72, 0.95, 0, 'radyo', 'hedef=0.7;tuzak=0.3'),
          Y('D3_Hamak', 2.0, 0, 1.27, 90, 'hamak'),
          Y('D3_GunesSapkasi', 1.8, 0, -1.9, 20, 'gunesSapkasi'))
    s.cocuk(-0.7, 0.6, 200)
    giz = GIZLI('gunesSapkasi', 'Hasır şapkayı verdin: şenliğin kralı oldu, verandada geçit töreni!')
    s.durum('kapi', 'kapi', hedef='anahtar', varinca=2, sureDolunca='kacti', agir=20, istek=('sapka',),
            gecis=[G('Dokunuldu', 'kapiKilidi', 'kapali', 'Sonraki', 'kazi'), giz],
            ipucu=[('tipa', 'gider', 'Tıpayı kovanın giderine tak.'),
                   ('musluk', '', 'Musluğu aç: anahtar yüzsün.'),
                   ('anahtar', 'kapiKilidi', 'Yüzen anahtarla veranda kapısını kilitle.')])
    s.durum('kazi', 'saksi', hedef='tepe3', varinca=2, sureDolunca='kazdi', agir=18,
            plan='Kapı kilitli! Şimdi kürek arıyor: yoksa saksıları elleriyle kazacak!',
            gecis=[G('Konuldu', 'kurek', 'cocuk', 'Sonraki', 'muzik', alir=True), giz],
            ipucu=[('dedektor', '', 'Dedektörü tepeciklerde gezdir, kumdaki küreği bul.'),
                   ('kurek', 'cocuk', 'Küreği çocuğa ver.')])
    s.durum('muzik', 'muzik', hedef='hamak', varinca=2, sureDolunca='hamak', agir=16,
            plan='Kürek tamam! Son plan: hamağın iplerine tırmanmak!',
            gecis=[G('Dokunuldu', 'radyo', 'frekansTuttu', 'Sonraki', 'dans'),
                   G('Dokunuldu', 'radyo', 'yanlisFrekans', 'Kaza', 'cizirti', hemen=True), giz],
            ipucu=[('radyo', '', 'Radyoda dondurmacı şarkısını yakala: iki dalgayı üst üste oturt.')])
    s.durum('dans', 'yildiz', hedef='radyo', varinca=1, yaklasma=0.7, varisHareketi='Dans',
            plan='Dondurmacı şarkısı! Verandada şenlik dansı.')
    s.kaza('kacti', 'Anahtarı kaptı: pijamayla dondurmacının peşinden sokağa!', nereye='anahtar', iz='KumKovasi')
    s.kaza('kazdi', 'Kumu elleriyle kazdı: veranda kum tepesine döndü!', nereye='tepe3', iz='KumKovasi')
    s.kaza('hamak', 'Hamağın ipine tırmandı: hamak döndü, çocuk kum kovasına gömüldü!', nereye='hamak', iz='KumKovasi')
    s.kaza('cizirti', 'Radyo cızırdadı: çocuk korkup hamaktan kum havuzuna yuvarlandı!', nereye='radyo', iz='KumKovasi')
    return s


def s89():
    s = Seviye(89, 'D3_89_DarBoruYildiz', 'PlajAvlu', 'A', 'T23',
               'Deniz yıldızı dar borunun dibine düştü: çocuk almak için çite tırmanacak!',
               'Su doldu, deniz yıldızı fışkırdı: çocuk onu kumda yürütüyor!', 'yildiz')
    s.yer(Y('D3_DarBoru', 1.0, 0, 1.6, 0, 'darBoru', 'yuzen=yildiz'),
          Y('D3_DenizYildizi', 1.0, 0.08, 1.6, 0, 'yildiz', kilitli=True),  # sapma tamamlandı (2026-12-20): gerçek deniz yıldızı
          Y('D3_LastikTipa', -1.4, 0, -0.5, 30, 'tipa'),
          Y('YnHortum', -1.6, 0, 1.0, 110, 'hortum'),
          Y('YnKapiHedefi', 0.2, 0.4, 2.2, 0, '', 'olayEsya=cit;olayYer=islandi;hava=0;su=1;tuzak=1'),
          Y('D3_Sezlong', 1.9, 0, -0.6, 0),
          Y('BahceKova', 1.55, 0, -1.7, 0, 'kova'))
    s.cocuk(0.0, -0.9, 20)
    s.durum('boru', 'yildiz', hedef='darBoru', varinca=2, sureDolunca='cit', agir=22, istek=('su', 'kap'),
            gecis=[G('Dokunuldu', 'darBoru', 'yuzdu', 'Sonraki', 'yildiz'),
                   G('Dokunuldu', 'cit', 'islandi', 'Kaza', 'islak', hemen=True),
                   GIZLI('kova', 'Kovayı verdin: deniz yıldızına kumdan ev yapıyor!')],
            ipucu=[('tipa', 'gider', 'Lastik tıpayı borunun dibindeki tahliye ağzına tak.'),
                   ('hortum', '', 'Hortumu dar boruya tut: su dolsun, deniz yıldızı yüzsün!')])
    s.durum('yildiz', 'yildiz', hedef='yildiz', varinca=1, kosar=True, yaklasma=0.45, varincaAl='yildiz', varisHareketi='Sevinc',
            plan='Deniz yıldızı fışkırdı! Kapmaya koşuyor.')
    s.kaza('cit', 'Çite tırmandı: çizgili tahtalar devrildi, kova kafasına geçti!', nereye='darBoru', iz='Su')
    s.kaza('islak', 'Hortumu çite tuttun: su çocuğun ayakkabılarına, kum çamur oldu!', nereye='darBoru', iz='Su')
    return s


def s90():
    s = Seviye(90, 'D3_90_MeyveBonus', 'Veranda', 'A', 'T22',
               'Bonus! Çocuk hamaktan yazlık meyvelerini fırlatıyor: hepsini sepetle yakala!',
               'Beşi de sepette: veranda tertemiz, büyükanne meyve salatası yapıyor!', 'yildiz', ozel=2)
    # A3b (D3-11, D3-13): hamak kapı önünden 0,6 m sağa; meyveler kumaşın üstüne oturur (y mutlak)
    s.yer(Y('D3_Hamak', 0.0, D, 1.85, 0),
          Y('MtfElma', -0.3, 0.497, 1.85, 0, 'elma', kilitli=True),
          Y('MtfKavanoz', 0.05, 0.445, 1.9, 0, 'recel', kilitli=True),
          Y('D3_DenizKabugu', 0.35, 0.527, 1.8, 0, 'denizKabugu', kilitli=True),
          Y('PlastikBardak', -0.55, 0.636, 1.8, 0, 'bardak', kilitli=True),
          Y('MtfKurabiye', 0.65, 0.699, 1.85, 0, 'kurabiye', kilitli=True),
          Y('YnHasirSepet', 0.0, D, -0.2, 0, 'sepet', 'atilacaklar=elma,recel,denizKabugu,bardak,kurabiye;x=-1.6,1.0;z=-0.8,1.3'),
          Y('BahceSaksi1', 2.0, 0, -1.6, 0, 'saksi'))
    s.cocuk(0.0, 1.8, 200, y=0.44, sabit=True)
    s.durum('yagmur', 'yildiz', varinca=0,
            gecis=[G('Dokunuldu', 'sepet', 'hepsiTutuldu', 'Basari'),
                   G('Dokunuldu', '', 'dustu', 'Kaza', 'dustu', hemen=True)],
            ipucu=[('sepet', '', 'Hasır sepeti parmağınla kaydır, fırlatılan meyveleri ve kavanozu havada yakala!')])
    s.kaza('dustu', 'Çat! Yakalayamadın, güverteye düştü: veranda darmadağın!', iz='Kitap')
    return s


SEVIYELER = [s81, s82, s83, s84, s85, s86, s87, s88, s89, s90]
