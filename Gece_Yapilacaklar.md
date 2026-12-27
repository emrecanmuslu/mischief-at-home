# Gece Yapılacaklar

> Kullanıcı bilgisayar başında değilken ("gece işlerini yap" dediğinde) toplu yapılacak işler. Burada yalnız **Türkçe** yazılır.
> Yeni bir iş eklenince en alta madde olarak yazılır; yapılınca ✅ konur ve tarihi eklenir.

## Nasıl yapılır (çeviri)
1. `python -I Araclar/Dil/dil_cikar.py` ile CSV'ye düşen yeni anahtarlar kontrol edilir; Türkçe ve İngilizce hazır olmalı.
2. Öbür 9 dil (de, fr, es, pt-BR, id, ru, ja, ko, zh-Hans): `python -I Araclar/Dil/dil_google.py hepsi` boş hücreleri doğrudan CSV'ye yazar (ara JSON / `--aktar` adımı yok). Sonra kısa olması gereken yazılar (rozet, desen adı) elle gözden geçirilir.
3. CSV her zaman `utf-8-sig`, `lineterminator='\n'` ile yazılır. Konsola Türkçe/Unicode yazdırılmaz.
4. Oyun adı çevrilmez (`{1}` yer tutucusu); çeviriler kısa ve ekrana sığar.
5. Bitince tek commit: "Çeviri: <anahtar grubu> 9 dil".

## Bekleyen çeviriler (yalnız Türkçe/İngilizce hazır; 9 dil eksik)
✅ - **Bekleme ipuçları (2026-12-26, test 27–120) — 9 dil çevirisi bekliyor** (çevrildi 2026-12-26, yayın hazırlığı; de/fr/ja/ko/ru "sen" hitabına elle düzeltildi) (tr+en hazır, `Arayuz.csv`): `yn30.ipucu.hazir`, `yp36.ipucu.ninni`, `yp36.ipucu.uyku`, `yp38.ipucu.kuru`, `yp38.ipucu.kuruKlozet` (bekleme durumunda ipucu düğmesinin gösterdiği kısa "bekle" yazıları). `python -I Araclar/Dil/dil_google.py` ile doldurulur. İngilizce elle eklendi. (`en_ceviri.py` 2026-12-26'da düzeltildi: artık 11 dil sütununu korur, geçici dosyaya yazıp yerine koyar.)
✅ - `ayarlar.testSifirla`: "Test: her şeyi sıfırla" (geçici özellik; mağazadan önce kaldırılacağı için düşük öncelik) (çevrildi 2026-12-20)
✅ - `ayarlar.testSifirlaOnay`: "Emin misin? Tekrar dokun" (geçici) (çevrildi 2026-12-20)
✅ - `ayarlar.testSifirlandi`: "Sıfırlandı. Uygulama kapanıyor..." (geçici) (çevrildi 2026-12-20)
✅ - `paylas.abajur`: "Yeni şapkam nasıl olmuş?" (kaza paylaşım başlığı) (çevrildi 2026-12-20)
✅ - `paylas.rulo`: "Tuvalet kâğıdı mumyası iş başında!" (çevrildi 2026-12-20)
✅ - `paylas.yem`: "Yem kutusu başıma devrildi!" (çevrildi 2026-12-20)
✅ - `paylas.krema`: "Krema yüzüme çok yakıştı!" (çevrildi 2026-12-20)
✅ - `paylas.hediye`: "Hediyeyi ben açtım, fiyonk da benim!" (çevrildi 2026-12-20)
✅ - `paylas.kitap`: "Kitap yağmurunda yıldızları saydım" (çevrildi 2026-12-20)
✅ - `paylas.corap`: "Kayıp çorabı buldum: başımda!" (çevrildi 2026-12-20)
✅ - `paylas.ter`: "Az kalsın paçayı kurtarıyordum!" (çevrildi 2026-12-20)
✅ - **Meta Ev (Entegrasyon Aşama 5, 2026-12-19) — 9 dil çevirisi bekliyor** (tr+en hazır): 132 anahtar. (çevrildi 2026-12-20)
  - Arayüz: `ev.*` (Evim kartı, panorama, Düzenle çekmecesi/sekmeler/hap, şekil, kartpostal; ör. `ev.baslik`, `ev.sekme*`, `ev.alFiyat`, `ev.sekilSigmaz`, `ev.kartpostalBaslik`, `ev.yeniOdaBildirim`), `bildirim.evOda1/2/Baslik`, `paylas.oda`, `paylas.odaMuhur`.
  - Oda/şekil/eşya adları: `ev.oda.*` (6), `ev.sekil.*` (14), `ev.esya.<oda>.<esya>` (76) — kaynak `Assets/_Oyun/Kod/Veri/EvMetinleri.cs` (otomatik üretilir).
  - Kaldırılan eski anahtarlar (artık kullanılmıyor): `ev.dondur, ev.fiyat, ev.geri, ev.kaldir, ev.kaydir, ev.kilitli, ev.kilitliNot, ev.oncecapa, ev.oncecapaUyari, ev.reklamYildiz, ev.yildiz`.

✅ - **Dünya 2/3 mekanikleri + dünya altyapısı (Entegrasyon Aşama 6 bölüm 1, 2026-12-19) — 9 dil çevirisi bekliyor** (tr+en hazır): 43 anahtar. (çevrildi 2026-12-20)
  - Keçe pencere başlıkları: `popup.pompa`, `popup.fermuar`, `popup.fermuarAc`, `popup.fermuarSessiz`, `popup.vidaSok`, `popup.vidaSik`, `popup.kablo`, `popup.buhar`, `popup.tahta`, `popup.frekans`, `popup.kule`, `popup.labirent`, `popup.tamam`.
  - Harita: dünya adları `harita.d1..d3`, bölüm adları `harita.b6..b15`, `harita.dunyaKilit` ("Önce Dünya {0} bitmeli!"), `harita.dunyaYakinda`.
  - Dünya 1 seviye metinlerinden tabloya ilk kez giren 7 anahtar (dil_cikar artık SeviyeMetinleri/*.json da tarıyor): `sv19.ipucu.aski`, `sv19.kaza.anahtarVer`, `sv19.kaza.anahtarYerde`, `sv19.kaza.kilitActi`, `sv35.ipucu.ordek`, `sv35.ipucu.tavuk`, `yn15.ipucu`.
  - Kaza paylaşım başlıkları: `paylas.boyaKovasi`, `paylas.patlakSimit`, `paylas.kablo`, `paylas.bant`, `paylas.dondurma`, `paylas.yosunYengec`, `paylas.kumKovasi`, `paylas.fincan`.
  - Aşama 6 Paket 1 (Dünya 2, 41–50, 2026-12-19): 9 dil çevirisi bekliyor — `d2_41.*` … `d2_50.*` (84 anahtar: görev, bitiş, ipucu, plan, kaza) ve kamera adları `kam.ebeveyn`, `kam.balkon`, `kam.balkon2`, `kam.cati`, `kam.kiler`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 2 (Dünya 2, 51–60, 2026-12-19): 9 dil çevirisi bekliyor — `d2_51.*` … `d2_60.*` (92 anahtar) ve `kam.kiler2`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 3 (Dünya 2, 61–70, 2026-12-19): 9 dil çevirisi bekliyor — `d2_61.*` … `d2_70.*` (103 anahtar) ve `kam.ebeveyn2`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 4 (Dünya 2, 71–80, 2026-12-19): 9 dil çevirisi bekliyor — `d2_71.*` … `d2_80.*` (107 anahtar), `kam.banyo2`, `kam.cati2`, `kam.kiler1`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 5 (Dünya 3, 81–90, 2026-12-19): 9 dil çevirisi bekliyor — `d3_81.*` … `d3_90.*` (85 anahtar) ve kamera adları `kam.yazlikBanyo`, `kam.yazlikSalon`, `kam.buyukMutfak`, `kam.misafir`, `kam.veranda`, `kam.plajAvlu`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 6 (Dünya 3, 91–100, 2026-12-19): 9 dil çevirisi bekliyor — `d3_91.*` … `d3_100.*` (98 anahtar), `kam.antre`, `kam.veranda2`, `kam.mutfak2`. Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 7 (Dünya 3, 101–110, 2026-12-20): 9 dil çevirisi bekliyor — `d3_101.*` … `d3_110.*` (107 anahtar). Türkçe + İngilizce yazıldı.
  - Aşama 6 Paket 8 (Dünya 3, 111–120, 2026-12-20): 9 dil çevirisi bekliyor — `d3_111.*` … `d3_120.*` (119 anahtar) ve `kam.salon2`. Türkçe + İngilizce yazıldı.

✅ - **Tur 9 arayüz (Evim C / Düzenle A, 2026-12-21) — 9 dil çevirisi bekliyor** (tr+en hazır): `ev.kilitliIlerleme`, `ev.seviyeAlt`, `ev.yerlestirNot`, `ev.yerlestirNotDuvar`. (çevrildi 2026-12-21)
✅ - **Dünya geçişi C (Bölümler alt raf kartları, 2026-12-21) — 9 dil çevirisi bekliyor** (tr+en hazır): yeni anahtarlar `harita.dunyaNo`, `harita.dunyaYeni`, `harita.hadiGit`, `harita.kartKilit`, `harita.siradakine`, `harita.tabelaAlt`, `harita.tabelaKalan`, `harita.tamam`, `harita.yeniDunya`, `harita.yeniDunyaAlt` (de, fr, es, pt-BR, id, ru, ja, ko, zh-Hans boş). Kart/tabela/pankart yazıları otomatik boyutlu; uzun dillerde kart dışına taşmamalı. (çevrildi 2026-12-21)
✅ - **Duvar renk/desenleri (2026-12-21) — 9 dil çevirisi bekliyor** (tr+en hazır): `Assets/_Oyun/Resources/Dil/Arayuz.csv` içinde 15 yeni anahtarın 9 dili boş: `ev.sekmeKagit` (Kâğıt / Wallpaper), `ev.desenKlasik` (Odanın rengi), `ev.desenZatenSecili` (Duvarlar zaten bu desende), `ev.desen.duzKrem`, `ev.desen.duzAdacayi`, `ev.desen.duzGulKurusu`, `ev.desen.cizgili`, `ev.desen.puantiye`, `ev.desen.kareli`, `ev.desen.cicekli`, `ev.desen.ekose`, `ev.desen.zikzak`, `ev.desen.dalga`, `ev.desen.yildizli`, `ev.desen.lambri`. Desen adları kart altında tek satır (en çok ~260 px, otomatik küçülür); kısa tutulmalı. (çevrildi 2026-12-21)
✅ - **Mobil test düzeltmeleri, 2026-12-21** — yeni dil anahtarı yok (Dünya 4 kartı ve yer tutucu bölümler var olan `harita.yakinda` "Yakında…" ile, tabela `harita.dunyaYakinda` ile yazılıyor; çevirileri zaten var). `yakin.ipucu` ("Bir eşyaya dokun: yakından bak") artık balon yerine alttaki bildirimde: uzun dillerde bildirim kutusu yazıya göre uzar, kontrol edilmeli. Kullanılmayan 4 anahtar tablodan düştü: `ver.ver`, `ver.aldi`, `ver.tak`, `ver.takildi` (Ver/Tak balonu kalktı). Rehberde (Esc) "Ver!" balonu anlatılıyorsa "ayak dibinde halka" diye düzeltilmeli. (çevrildi 2026-12-21; yeni anahtar yok, metin kontrolü yapıldı)
  - Kod notu (düzeltilmedi, Unity'de bakılacak): `Assets/_Oyun/Kod/Editor/SahneKurucu.Paneller.cs` satır 33 hâlâ sabit Türkçe "Ver!" yazısı üretiyor (tabloda yok); `VerRozeti.cs` ise balon kalktığını yazıyor. Rehber (Esc) metni kod ya da tabloda bulunamadı.
✅ - **Yıldız sayaçları → yıldız dükkânı (geri bildirim 3, 2026-12-21) — 9 dil çevirisi bekliyor** (tr+en hazır): `magaza.alimOlmadi` ("Satın alma tamamlanamadı. Biraz sonra yeniden dene." — dükkân panosunun alt bilgi satırında, en çok 2 satır). Ana ekran ve Bölümler yıldız sayacı artık harcanabilir yıldızı gösterir ve dokununca yıldız dükkânını açar: Rehber (Esc) / ipucu metinlerinde "yıldız sayacı toplam kazanılan yıldızdır" deniyorsa düzeltilmeli. (çevrildi 2026-12-21)
✅ - **Ana menü V2 "Bayraklı yay" (2026-12-21) — 9 dil çevirisi bekliyor** (tr+en hazır): `ana.flamaYeni` ("YENİ" / "NEW" — yeni açılan dünyanın şerit köşesindeki eğik rozet; kısa kalmalı, en çok ~6 harf). Kilitli flama dokununca çıkan bildirim var olan `harita.kartKilit` / `harita.dunyaYakinda` ile yazılıyor (çevirileri var). Rehber (Esc) / ipucu metinlerinde ana menüdeki "canlı oda penceresi / kamera" anlatılıyorsa flama ipi + dikiş yayı diye düzeltilmeli. (çevrildi 2026-12-21)
- ~~**A3d yayın uyumluluğu (2026-12-22)**~~ **YAPILDI (A3e, 2026-12-22):** tr+en elle, 9 dil `dil_google.py` (de ve zh bilgi metni elle düzeltildi), ja/ko/ru/zh atlasları yeniden üretildi (× dahil). Anahtarlar: `ebeveyn.baslik` ("Bir yetişkine sor" / "Ask a grown-up"), `ebeveyn.bilgi` ("Satın almak için bir yetişkin bu işlemi çözsün." / "To buy, a grown-up needs to solve this."), `ebeveyn.sil` ("Sil" / "Delete" — 200 px tuş, kısa), `ebeveyn.vazgec` ("Vazgeç" / "Cancel"). Ebeveyn kapısı yalnız 13 yaş altında satın almada görünür (`Arayuz/EbeveynKapisi.cs`). Ayrıca `ayarlar.testSifirla*`, `ayarlar.testFps*` artık yalnız geliştirme derlemesinde (anahtarlar tabloda kalabilir). iOS izleme açıklaması (ATT) 11 dili CSV'de DEĞİL, `Kod/Editor/DerlemeAraci.cs` `IzlemeMetni` içinde (yazıldı).

✅ - **Yayın hazırlığı (2026-12-26)** — yeni anahtarlar 11 dilde: `ayarlar.bizeYaz` ("Bize yaz"), `ayarlar.bizeYazGovde` (e-posta gövdesi selamı), `emek.anne`, `emek.baba`, `emek.evSesi`, `emek.lisanslar`, `emek.uyarlama`. Lisans metinleri (MIT/Apache) hukuki metin olduğu için çevrilmez (`OyunAkisi.LisansMetni`). ja/ko/ru/zh atlasları yeniden üretildi. Tabloda boş hücre: 0.

- **Gürültü kartı başlığı (2026-12-27) — 9 dil çevirisi bekliyor** (tr+en hazır): `gurultu.baslik` ("GÜRÜLTÜ" / "NOISE" — uyuyan ekranda değilken çıkan kenar kartında, çubuğun üstünde küçük başlık; kısa kalmalı, en çok ~10 harf, büyük harf). ja/ko/ru/zh atlasına harfleri girmeli.

- **Vana mini oyunu (2026-12-27) — 9 dil çevirisi bekliyor** (tr+en hazır): yeni `popup.vanaKapat`, `popup.vanaAc` (keçe pencere başlığı: kolu tut, sağa/sola çevir), `popup.vanaKapandi` ("KAPANDI!"), `popup.vanaAcildi` ("AÇILDI!") — damga, kısa ve büyük harf. Metni değişen ipuçları ("dokun" yerine "dokun, kolunu çevirip …"): `sv13.ipucu.klozetVanasi`, `sv13.ipucu.anaVana`, `d2_44.ipucu.kopuk.1`, `d3_107.ipucu.vana.1`, `d3_81.ipucu.kova.2`. ja/ko/ru/zh atlasına harfleri girmeli.

- **El işi mini oyunları (2026-12-27) — 9 dil çevirisi bekliyor** (tr+en hazır): yeni keçe pencere metinleri `popup.salterIndir`, `popup.salterKaldir` (başlık), `popup.salterIndi` ("KESİLDİ!"), `popup.salterKalkti` ("IŞIK GELDİ!"), `popup.kurmaKutu`, `popup.kurmaAraba`, `popup.kurmaRadyo`, `popup.zamanlayici`, `popup.ayna` (başlıklar), `popup.kurmaTur` ("{0} TUR" sayaç), `popup.kurmaTurDamga` ("{0} TUR!"), `popup.kuruldu` ("KURULDU!"), `popup.aynaTamam` ("TAMAM!") — damgalar kısa, büyük harf. Metni değişen ipuçları (dokun → dokun, çevir/sürükle): `d3_87.ipucu.yunAyna`, `d3_104.ipucu.aynaTuzak`, `d3_109.ipucu.aynaTuzak`, `d3_96.ipucu.yunAyna`, `sv10.ipucu.radyo`, `sv31.ipucu.araba`, `yn10.ipucu.araba`, `sv28.ipucu.musluk`. ja/ko/ru/zh atlasına harfleri girmeli.

- **Seviye 37 akışı (2026-12-27) — 9 dil çevirisi yenilenecek** (tr+en hazır; 9 dilde eski çeviri duruyor, anlamı eski akışa göre): `yn36.gorev` ("Gece yarısı acıktı, elinde çatal: önce tezgâhtaki kurabiye, sonra buzdolabındaki pasta!" / "Midnight hunger, fork in hand: first the cookie on the counter, then the cake in the fridge!"), `yn36.plan.pasta` ("Kurabiye ortadan kalktı! Durdu, düşündü: bu kez buzdolabındaki pastaya yöneldi." / "The cookie is gone! He stops, thinks, and turns to the cake in the fridge instead.").

- **Seviye 42 kurdele (2026-12-27) — 9 dil çevirisi yenilenecek** (tr+en hazır; 9 dilde eski çeviri duruyor): `d2_42.gorev` ("Balonlu şeker sepeti masaya kurdeleyle bağlı: çocuk hepsini kapacak!" / "A balloon candy basket is tied to the table with a ribbon: the kid will grab it all!"), `d2_42.ipucu.sepet.1` ("Saksı rafındaki makasa dokun, sepeti masaya bağlayan kurdeleyi kes: balonlar sepeti uçursun!" / "Tap the scissors on the planter shelf and cut the ribbon tying the basket to the table: let the balloons fly it away!"), `d2_42.bitis` ("Kurdele kesildi: balonlar sepeti tentenin altına uçurdu, çocuk yetişemiyor!" / "Ribbon cut: the balloons carried the basket up under the awning, out of the kid's reach!").

- **Sepet kurdelesi 57/74/112 (2026-12-27) — 9 dil çevirisi yenilenecek** (tr+en hazır; 9 dilde eski çeviri duruyor): `d2_57.ipucu.kapi.1` ("Konsoldaki makasla balon demetini yere bağlayan ipi kes: balonlar tavana çıksın." / "Use the scissors on the console to cut the string tying the balloon bunch to the floor: let the balloons rise to the ceiling."), `d2_74.ipucu.kes.1` ("Yerdeki makasla ışıklı balonu yere bağlayan kurdeleyi kes: balon yükselsin." / "Use the scissors on the floor to cut the ribbon tying the light-up balloon down: let it rise."), `d3_112.ipucu.fener.1` ("Masadaki makasla süs fenerini yere bağlayan kurdeleyi kes: fener yükselsin." / "Use the scissors on the table to cut the ribbon tying the paper lantern down: let it rise.").

## Bekleyen diğer gece işleri
- (şimdilik yok)
