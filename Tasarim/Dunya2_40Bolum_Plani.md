# Mischief at Home — Dünya 2 (Seviye 41–80) Uygulamaya Hazır Master Tasarım ve Teknik Şartname

> **Tema:** **"Evin Gizli Köşeleri"** — 5 Bölüm × 8 Seviye = **40 Seviye** (Seviye 41–80).  
> **Hedef Okur:** Bu belge, projeyi devralacak yapay zekâ veya Unity geliştiricisinin tahmin yürütmeden **8'er seviyelik paketler** hâlinde doğrudan üretim, içe aktarma, 11 dil yerelleştirme ve otomatik test yapabilmesi için eksiksiz teknik başvuru kaynağıdır.  
> **Bağlı Kurallar:** Üretimden önce [CLAUDE.md](../CLAUDE.md), [GDD.md](../GDD.md), [Mekanik_Havuzu.md](../Mekanik_Havuzu.md), [Yaramazlik_Kutuphanesi.md](Yaramazlik_Kutuphanesi.md) ve [Meta_Ev_Plani.md](Meta_Ev_Plani.md) ilkelerine sadık kalınır.

---

## 0. Uygulayıcı Yapay Zekâ İçin Başlangıç Sözleşmesi ve Ortak Motor Ön-Gereksinimleri

### 0.1 Değişmez Proje Kuralları
1. **Tek Oyun Sahnesi:** Tüm seviyeler `Oyun_EvKamerasi.unity` içinde `BolumVerisi` (`ScriptableObject`) ile kurulur; bölüm veya oda başına yeni `.unity` sahnesi kurulmaz.
2. **JSON Tabanlı Üretim (`SeviyeMetni.cs`):** Her seviye `Assets/_Oyun/SeviyeMetinleri/<Ad>.json` olarak yazılır; varlık referansları `"@Assets/_Oyun/..."` ve alt sprite'lar `"@Assets/_Oyun/Arayuz/Doku/Simgeler/<ad>.png#<ad>:Sprite"` biçimindedir. Unity menüsünden **`Yaramaz/Seviye metni/Hepsini içe aktar`** (veya `SeviyeMetni.Iceri(dosya)`) ile `Resources/Bolumler/<Ad>.asset` oluşturulur ve `BolumListesi.asset` sırasına eklenir.
3. **JSON Enum Karşılıkları (`BolumVerisi.cs` & `Olaylar.cs`):**
   - `tur` (`BolumTuru`): `0 = Sirali`, `1 = Zamanli`, `2 = Zincirleme`
   - `ozel` (`BolumOzel`): `0 = Normal`, `1 = TersGun`, `2 = Bonus`
   - `olay` (`OlayTuru`): `0 = Konuldu`, `1 = Alindi`, `2 = Dokunuldu`, `3 = Kirildi`
   - `sonuc` (`Sonuc`): `0 = SonrakiDurum`, `1 = Basari`, `2 = Kaza`
   - `varinca` (`Varis`): `0 = Bekle`, `1 = Basari`, `2 = Kaza`
   - `efekt` (`KazaEfekti`): `0 = Yok`, `1 = Sigorta`, `2 = KediKabarir`, `3 = Cizim`
4. **Erişim ve Ölçek Kuralı:** `1 birim = 1 m`, çocuk boyu `1,05 m`, uzanma sınırı `1,20 m` (`yuksek` ≥ 1,2 m, `alcak` < 1,2 m). Taşınabilir bulmaca eşyasının görünen yüzü en az `~11 cm`, tutma küresi en az `13 cm` olur (`KucukEsya` + `Buyut`). Duvar etkileşimleri yalnızca kameranın gördüğü iki duvara (`+x` sağ, `+z` arka) konur.
5. **Etkileşimli Eşya Modeli & Ses Kuralı:** Oyuncunun dokunduğu/sürüklediği hiçbir yeni eşya basit kutu/silindir yer tutucusu olarak bırakılmaz. `Araclar/Blender/esya/esya_modelle.py` düzeniyle Blender'da üretilir, **`Secim_Onizleme/` içine önizleme alınıp kullanıcı onayına sunulur**, ardından prefaba bağlanır. Her etkileşimin (alma, bırakma, açma, pompalama, fermuar, vida, kablo, koku, buhar silme, çarpma) 3B/2B sesi ve `Titresim` tepkisi aynı pakette eklenir.
6. **Şiddetsiz Sevimli Mizah:** Çocuk ve hayvanlar asla gerçekten incinmez; tüm kazalar çizgi film fizik komedisidir ve ilk 2 saniyede (kısa dikey videoda) sessiz bile anlaşılır.
7. **Kırılganlık ve Denetim:** Her kırılgan hedef eşya için mutlaka `"kirildi"` kimlikli `Kaza` tanımlanır. Her pakette `SeviyeDenetimi.Denetle()` 0 hata vermelidir.

### 0.2 Faz 2 Öncesi Tek Seferlik Ortak Altyapı Güncellemeleri (**YENİ KOD GEREKİR**)
Paket 1 (Seviye 41–48) başlamadan önce aşağıdaki 6 küçük altyapı iyileştirmesi yapılır:

1. **`BolumYoneticisi.cs` (`KaliciDurum` satır 210):** Yeni mekaniklerin kalıcı durum adları eklenir (önceden tamamlanan adım sonraki durumda kaybolmasın):
   ```csharp
   // Mevcutlara ekle:
   || s == "sisirildi" || s == "fermuarKapali" || s == "fermuarAcik" || s == "vidaAcildi" || s == "vidaSikildi"
   || s == "kabloCekildi" || s == "buharSilindi" || s == "okDegisti" || s == "kokuCekti"
   // (Dünya 3 hazırlığı için tek seferde eklenebilir: "yuzdu", "bulundu", "dengelendi", "yansidi", "frekansTuttu")
   ```
2. **`IBaslangicDurumu` Parametre Esnekliği:** `Yerlesim.durum` alanı üzerinden `anahtar=deger;...` okunabilmesi için şu mevcut bileşenlere `IBaslangicDurumu` uygulanır (böylece her seviye için yeni prefab kopyalamak gerekmez):
   - `PopUpTetik`: `olayEsya=...;olayYer=...;onKosulEsya=...;onKosulYer=...;etkiKimlik=...;hedefAci=...;bant=0.70,0.88;kablo=0`
   - `SepetYakala`: `atilacaklar=plak,kure,kupa,tren,yastik;balonIndeks=2;hizliIndeks=3`
   - `GurultuBari`: `gurultululer=ordek,anahtarlik;sandik=cantaIci;minder=hali;muzik=ninniLamba`
   - `KayitGeriSar`: `sakli=sapkaKutusu;sahte=kutu1,kutu2;esya=anahtar`
   - `AkisHedefi`: `olayEsya=...;olayYer=...;sonraki=...;tuzak=1`
3. **`SeviyeTest.cs` (satır 24):** Sabit `acik = 39` kaldırılıp `Mathf.Max(39, BolumListesi.Ornek.bolumler.Length - 1)` yapılır; ayrıca yeni `ITestCozum` bileşenlerinin otomatik çözümü desteklenir.
4. **`SahneKurucu.Harita.cs` & `BolumListesi.cs`:** `VarsayilanGruplar()` içine Dünya 2 bölümleri eklenir (haritada Dünya 1 / Dünya 2 ayracı veya sekmesiyle):
   - Grup 6 (`harita.b6`): *"Ebeveynlerin Dünyası"* (8 seviye, sıcak gül/terakota `#D4726A`)
   - Grup 7 (`harita.b7`): *"Kiler ve Tamirat"* (8 seviye, adaçayı `#6E9B7F`)
   - Grup 8 (`harita.b8`): *"Balkon Esintisi"* (8 seviye, gök mavisi `#5B95B8`)
   - Grup 9 (`harita.b9`): *"Çatı Katı Hazinesi"* (8 seviye, kehribar `#C98A3E`)
   - Grup 10 (`harita.b10`): *"Büyük Gece Operasyonu"* (8 seviye, gece laciverti `#343C66`)
5. **`Zemin.cs` (satır 24–26):** Oda → ayak sesi eşlemesi güncellenir:
   - `Balkon` → `Tur.Fayans`
   - `EbeveynOdasi`, `CatiGaraj` → `Tur.Ahsap` (varsayılan)
   - `VerandaTahta` / `Iskele` çocuk adları → `parkeler` (`Tur.Ahsap`)
6. **`Araclar/Dil/dil_cikar.py`:** Mevcut betik yalnız `Assets/_Oyun/Kod/**/*.cs` tarar! Saf JSON ile üretilen seviyelerin `anahtar` / `turkce` alanlarını (`gorev`, `bitisYazisi`, `ipucuYazisi`, `ipucuAdimlari[].yazi`, `planYazisi`, `gecisler[].bitis`, `durumlar[].bitis`, `kazalar[].yazi`, `kameraAdi`, `kamera2Adi`) otomatik yakalaması için `Assets/_Oyun/SeviyeMetinleri/*.json` taraması eklenir.

---

## 1. Dünya 2 Mekanik Stratejisi

### 1.1 Seçilen 5 Yeni Ortak Mekanik (`Mekanik_Havuzu.md`)

| Kod | Yeni Ortak Mekanik | Havuz # | İlk Çıkış | Kullanım (40 seviye içinde) | Ortak Bileşen |
|---|---|---|---|---|---|
| **M2-1** | **Pompa ile Şişirme (Basınç Dengesi)** | #17 | **S41** | 41, 48F, 49, 56F, 58, 62, 64F, 72F, 80F *(9 seviye)* | `KecePopUp` (`PopUpModu.Pompa`) + `SismeEsya` |
| **M2-2** | **Fermuar, Vida & Dolaşık Kablolar** | #18 | **S43 / S46 / S52** | 43, 46, 48F, 52, 56F, 57, 60, 64F, 65, 68, 70, 72F, 73, 77, 79, 80F *(16 seviye)* | `KecePopUp` (`Fermuar`, `Vida`, `Kablo`) |
| **M2-3** | **KAM 1 ↔ KAM 2 İki Oda Senkronu** | #2 | **S45** | 45, 54, 63, 71, 77, 80F *(6 seviye)* | `KameraDegistirici` (mevcut + yan oda nabzı) |
| **M2-4** | **Görünür Koku Bulutu** | #10 | **S47** | 47, 54, 61, 65, 75, 80F *(6 seviye)* | `KokuBulutu` (`AkisKonisi`/`Ufleyici` kuzeni) |
| **M2-5** | **Buhar Silme & Tahta Ok Değiştirme** | #21 | **S51 / S59** | 51, 55, 56F, 59, 63, 66, 70, 72F, 78, 80F *(10 seviye)* | `KecePopUp` (`BuharSil`, `TahtaCiz`) |

### 1.2 Mevcut 9 Dünya 1 Mekaniğinin Remiks ve Çapraz Kombinasyonları
- **Makas (`PopUpModu.Kes`) + `BalonluSepet`:** S42 *(ilk canlı oynanış!)*, S53, S57, S64F, S74
- **Koli Bandı (`PopUpModu.Bant`):** S54, S67, S69, S75
- **Robot Süpürge (`RobotSupurge`):** S55 *(Delilleri Karart)*, S61 *(dar geçiş + lavanta gizli)*, S76 *(Gece Delilleri Karart)*
- **Hava Akımı (`Ufleyici`):** S44 *(kiler rüzgâr çanı)*, S62 *(Balkon Bonus)*
- **Bahçe Hortumu (`Hortum`):** S49 *(şişme havuz doldurma)*, S62 *(Bonus)*, S67 *(bantlı onarım + kamyon yıkama)*
- **Kayıt Geri Sarma (`KayitGeriSar`):** S60 *(kablo rengi ipucu)*, S66 *(buhar + şapka kutusu)*, S80F *(balkon anahtarı)*. **Uygulanan (2026-12-31):** S60 araba çamaşır sepetine gömülür, S66 anahtar patiyle tezgâhın altına itilir, S80 balkon anahtarı çamaşır sepetine gömülür (ayrıntı GDD "Geri sarma").
- **Sepetle Yakalama (`SepetYakala`):** S50 *(Altın Bonus #1 — balonlu yavaş + hızlı düşüş ritmi)*
- **Kadran / Vana / Dolum (`KecePopUp`):** S44, S51, S53, S63, S64F, S69, S75, S77
- **Gürültü Barı & Fener (`GurultuBari`, `KaranlikOda`):** S73 *(Gürültü + Fermuar)*, S74 *(Fener + Makas)*, S78 *(Buhar + Gürültü)*, S79 *(Fener + Vida + Kablo)*, S80F *(Gece Final)*
- **Delilleri Karart (`AnneSure`):** S55 *(20 sn)*, S76 *(Gece 22 sn)*

---

## 2. Yeni Ortak C# Mekanik Bileşenleri — Tam Teknik Şartname

> **Altın Kural:** Tüm yeni mekanikler sonuçlarını `Olaylar.Yayinla(OlayTuru.Dokunuldu, olayEsya, olayYer)` üzerinden yayınlar ve `ITestCozum` arayüzünü uygular (`SeviyeTest` ile tek çağrıda çözülebilir).

### 2.1 `KecePopUp.cs` Uzantıları (`Assets/_Oyun/Kod/Dunya/Mekanik/KecePopUp.cs`)
`PopUpModu` enum'ına eklenir: `Pompa, Fermuar, Vida, Kablo, BuharSil, TahtaCiz`.

#### A. `PopUpModu.Pompa` (M2-1 · Basınç Dengesi)
- **Amaç ve Oyuncu Kararı:** Kolu aşağı-yukarı pompalayarak şişme minderi/havuzu/lastiği yeşil basınç bandına (`bant = (0.72, 0.90)`) kadar şişir; az bırakırsan işe yaramaz, `>= 1.0` olursa *GÜM!* patlar.
- **Kontrol:** Ekranda yukarı-aşağı sürükleme (her tam aşağı itiş `basinc += 0.18f`, küçük geri kaçak `0.02f/sn`). Sağda keçe basınç göstergesi + ortada büyüyen şişme nesne çizimi. Yeşil banttayken parmağı 0,5 sn bırakınca (veya "TAMAM" keçe mührüne dokununca) başarı; `>= 1.0` olursa kırmızı titreme + patlama (`Sonuc(-1)`).
- **His, Ses, Titreşim:** Her basışta `Ses.Tur.Sur` (perde `0.7 + basinc * 0.6`), `Titresim.Tur.Hafif` (basınç arttıkça güçlenir). Patlayınca `Ses.Tur.Kaza` + `Titresim.Tur.Sert` + keçe konfeti parçası.
- **Yayınlanan Olaylar:** Başarı → `Dokunuldu <olayEsya> sisirildi`; Patlama → `Dokunuldu <olayEsya> patladi`.
- **Dünya Tarafı (`SismeEsya.cs`, `IMekanikSonucu`):** `"sisirildi"` gelince 3B şişme nesne `Tween.Scale` ile `(0.35 → 1.0)` yaylanarak büyür, gerekirse tanımlı hedef yuvaya kayar; `"patladi"` gelince sönme efekti ve kaza tetiklenir.
- **Kenar Durumlar:** Oyuncu `X` ile yarıda kapatırsa ilerleme sıfırlanır, ceza yok.

#### B. `PopUpModu.Fermuar` (M2-2a · Çizgi Takip)
- **Amaç ve Oyuncu Kararı:** Valiz, makyaj çantası, kamp çadırı veya bez oyuncak çantasının fermuarını uçtan uca çekerek aç veya kapat.
- **Kontrol:** Mevcut `Bant` spline takip mantığının dikey/yatay fermuar versiyonu: fermuar başlığı parmağı izler, geçtiği dişler birbirine kilitlenir (veya açılır). Gece gürültü seviyelerinde (`sessizMod = true`, S73/S80F) hız eşiği eklenir: çok hızlı sürüklerse `GurultuBari.Ekle(+18)` çağrılır, yavaş sürüklerse sessiz kalır!
- **His, Ses, Titreşim:** Her 25 px ilerlemede sık pürüzlü `Titresim.Tur.Hafif` + fermuar diş tıkı (`Ses.Tur.Tik`, perde `1.4..1.9` yükselir).
- **Yayınlanan Olaylar:** `Dokunuldu <olayEsya> fermuarKapali` veya `fermuarAcik` (`PopUpTetik.olayYer` ile belirlenir).
- **Kenar Durumlar:** Sıkışmış fermuarda orta noktada 1 hafif takılma (geri hafif çekip tekrar itince açılır — isteğe bağlı `sikisik=1` bayrağıyla).

#### C. `PopUpModu.Vida` (M2-2b · Dairesel Döndürme)
- **Amaç ve Oyuncu Kararı:** Tornavida başlığını daire çizerek çevirip pil kapağını/priz kutusunu aç (sola 2 tur = `720°`) ya da gevşek kanat vidasını sık (sağa 2 tur = `720°`).
- **Kontrol:** Mevcut `VanaCevir` açısal delta kodu doğrudan yeniden kullanılır (`yon = -1` sök, `+1` sık). Vida döndükçe yukarı doğru çıkar (veya içeri gömülür).
- **His, Ses, Titreşim:** Her `45°`'de metalik tık (`Ses.Tur.Tik`, perde `1.2..1.6`) + `Titresim.Tur.Hafif`.
- **Yayınlanan Olaylar:** `Dokunuldu <olayEsya> vidaAcildi` veya `vidaSikildi`.

#### D. `PopUpModu.Kablo` (M2-2c · Görsel Takip & Seçim)
- **Amaç ve Oyuncu Kararı:** Üstte 3 cihaz simgesi (ör. Müzik Kulesi, Babanın TV'si, Akvaryum), altta 3 priz fişi, arada birbirini çaprazlayan 3 kıvrımlı renkli keçe kablo. Oyuncu kabloyu gözle/parmakla takip edip **doğru cihazın fişine** dokunup aşağı çeker!
- **Kontrol:** Her fiş aşağı doğru `90 px` sürüklenince prizden *"çıt!"* diye çıkar. Doğru fiş (`dogruIndeks`, `0..2`) → Başarı (`Sonuc(1)`). Yanlış fiş → kıvılcım + `Sonuc(-1)` (kaza: ör. babanın maç yayını gider!).
- **Veri Esnekliği:** `Yerlesim.durum` üstünden `dogru=0;renk=kirmizi,mavi,sari;simge=muzik,tv,balik;tohum=52` parametreleriyle her seviyede farklı kablo düğümü ve cihaz simgeleri üretilir (dil bağımsız!).
- **His, Ses, Titreşim:** Fiş tutunca hafif direnç, çıkınca tok `Ses.Tur.Kapak` + `Titresim.Tur.Orta`.
- **Yayınlanan Olaylar:** Doğru → `Dokunuldu <olayEsya> kabloCekildi`; Yanlış → `Dokunuldu <olayEsya> yanlisFis` (veya `tasti`).

#### E. `PopUpModu.BuharSil` & `PopUpModu.TahtaCiz` (M2-5 · Silme & Ok Çizme)
- **`BuharSil`:** Mevcut `PopUpModu.Sil` kodunun 2B cam/ayna sürümü. Arka katmanda dil bağımsız ipucu (renkli kadran simgesi, kedi pati yönü, gülen surat) durur; üstünü %85 opak beyaz buhar/toz/el izi daireleri örter. Parmakla sürtüldükçe buhar silinir (`%80` temizlenince başarı + ışıltı, `Dokunuldu <olayEsya> buharSilindi`). Gizli bonus (S51): `%98` silinirse `buharTamSilindi` yayınlanır!
- **`TahtaCiz`:** Kara tahta panelinde önce tebeşir oku silgiyle silinir (aynı silme mekaniği), sonra 3 sembol hedefinden birine (ör. *Oyuncak Sandığı*, *Pencere*, *Üst Dolap*) parmakla çizgi çekilir. Hedefe varınca `Dokunuldu <olayEsya> okSandik` / `okPencere` / `okDolap` (veya genel `okDegisti` / `okYanlis`) yayınlanır!

### 2.2 `KokuBulutu.cs` (`Assets/_Oyun/Kod/Dunya/Mekanik/KokuBulutu.cs`) — **YENİ KOD GEREKİR**
- **Amaç ve Oyuncu Kararı:** Sıcak kurabiye/poğaça/lavanta/sıcak süt gibi bir koku kaynağını açmak veya vantilatör/saç kurutma önüne koymak → odada süzülen çizgi film dalgalı koku şeritleri belirir, çocuk (veya kedi) kokuyu takip edip yaramazlıktan vazgeçer! Yanlış koku kaynağı (soğan, sarımsak, sirke) konulursa yeşil koku şeridi çıkar ve komik hapşırık kazası olur.
- **Alanlar:**
  - `public string kaynakYuva;` (ör. `"vantilatorOnu"` — boşsa nesneye dokunulunca açılır)
  - `public string[] iyiKaynaklar;` (ör. `{"kurabiyeTepsi", "lavanta", "tarcinSut"}`)
  - `public string[] kotuKaynaklar;` (ör. `{"sogan", "sirke"}`)
  - `public Color iyiRenk = new(0.98f, 0.86f, 0.60f, 0.8f)`, `kotuRenk = new(0.58f, 0.80f, 0.36f, 0.85f);`
  - `public string olayEsya = "koku";`
- **Görsel & Performans:** `Ufleyici.cs`'deki hafif dinamik şerit mesh havuzunu (`4–6` dalgalı kurdele) yeniden kullanır — 0 ağır particle sistemi, 60 FPS! Koku şeritleri kaynaktan çocuğun burnuna doğru kavisle süzülür.
- **Ses & Titreşim:** İyi kokuda yumuşak rüzgâr + *"hmmm"* ışıltı (`Ses.Tur.Isilti`); kötü kokuda çocuk `Saskin` + hapşırık/ret sesi (`Ses.Tur.Ret` + `Titresim.Tur.Uyari`).
- **Yayınlanan Olaylar:** `Dokunuldu <olayEsya> kokuCekti` (iyi) veya `Dokunuldu <olayEsya> kotuKoku` (kaza).
- **Test:** `ITestCozum.TestCoz()` → doğrudan `kokuCekti` yayınlar.

### 2.3 `KameraDegistirici.cs` Küçük Geliştirme (M2-3 · `KAM 1 ↔ KAM 2`)
- Mevcut [KameraDegistirici.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Kamera/KameraDegistirici.cs) zaten iki kamera arasında parazit geçişiyle çalışıyor.
- **Küçük Ek:** Aktif `Durum`'un sıradaki `IpucuAdim.esya` nesnesi şu an görünmeyen kameranın bölgesindeyse `KAM 2` (veya `KAM 1`) keçe düğmesi sarı ışık halkasıyla hafifçe nabız atar ve üzerinde küçük bir ok belirir (oyuncu yan odaya geçmesi gerektiğini sezer).

---

## 3. Özgün Oda Prefabları, Mimari Geliştirme ve Renk Temaları

> **Kullanıcı İlkesi:** Yeni odalar mevcut oda yapısından (`Kutu3B` + `OdaBirlestir` + `TemaUygula`) türetilir, ancak **birbirinin kopyası olmaz** — her biri kendine özgü mimari siluet, pencere/tavan detayı, pastel manzara ve mobilya seti taşır.

### 3.1 Dünya 2 Yeni Oda Prefabları (`Assets/_Oyun/Prefablar/Oda/`)

#### 1) `EbeveynOdasi.prefab` — Sıcak Ebeveyn Yatak Odası
- **Ölçü & Sınır:** `5,0 × 5,0 m`, tavan `2,7 m` · `odaSiniri = (-2.5, 2.5, -2.5, 2.5)`.
- **Kamera:** `(-2.3, 2.5, -2.3)` · `kam.ebeveyn` → `"EBEVEYN ODASI · KAM 4"`.
- **Özgün Mimari (Salon'dan farkı):**
  - Arka duvarda (`+z`) **geniş çift kanatlı pencere** (`1,9 × 1,35 m`, orta ahşap kayıt + çift uzun pileli perde) ve yatak başı için **dekoratif ahşap lambrili panel duvar** (`x: -2,4..-0,2`, `y: 0..1,25 m`).
  - Sağ duvarda (`+x`) çerçeveli iç kapı (`Kapi`, `AnneGelisi` uyumlu), kapı yanında tam boy **duvar aynası çerçevesi** (süs).
  - Tavana yakın çevresel ince **kartonpiyer şeridi** (`y = 2,66 m`).
  - `TemaUygula` uyumu: `DuvarArka`, `DuvarOn`, `DuvarSag`, `DuvarSol`, `Zemin`, `Supurgelik*`, `Kapi`, `Hali`.
- **Pastel Manzara (`sus_ciz.py`):** `Pencere_Ebeveyn.png` — sıcak gün batımı/sabah pastel şehir çatıları, uzak tepeler ve kuşlar.
- **Yuvalar:** `yer` (serbest, `2.4 × 2.4`).
- **Ayak Sesi:** `Zemin.Tur.Ahsap` + halı.

#### 2) `Balkon.prefab` — Yarı Açık Güneşli Teras / Balkon
- **Ölçü & Sınır:** `4,5 × 3,2 m` · `odaSiniri = (-2.25, 2.25, -1.6, 1.6)`.
- **Kamera:** `(-2.05, 2.45, -1.45)` · `kam.balkon` → `"BALKON · KAM 5"`.
- **Özgün Mimari (Yepyeni Yarı Açık Siluet!):**
  - **Arka duvar (`+z`, z=1,6):** Evin dış cephe sıvası (`DuvarArka`), geniş **sürgülü cam balkon kapısı** (`1,5 × 2,05 m` — cam arkasında evin salonunun sıcak silueti görünür!), yanında dış aplik feneri ve **dış duvar musluğu** (`x = 1,45, y = 0,55, z = 1,56`).
  - **Sağ (`+x`, x=2,25), Sol (`-x`) ve Ön (`-z`) sınır:** `1,05 m` yüksekliğinde beyaz/koyu demir dikey çubuklu **Balkon Korkuluğu** (`carpisma = true`, çocuk asla geçemez/düşemez!), korkuluk tepesinde ahşap küpeşte ve dışa bakan 3 uzun **çiçek saksılığı**.
  - **Üst Gölgelik:** Arka duvardan öne `1,1 m` uzanan kiremit-krem **çizgili keçe tente** (`y = 2,58 m`, hafif eğimli — kamera görüşünü kesinlikle kesmez!).
  - **Zemin:** Terakota/seramik kare karolar (`Zemin` + hafif derz çizgileri).
- **Pastel Manzara (`bahce_ciz.py` tarzı):** `Balkon_Arka.png` — 3 yönde (`+x`, `-x`, `-z` dışı, `5 m` uzakta) pastel gökyüzü, kabarık bulutlar, komşu kiremit çatılar ve uzak yeşil tepeler.
- **Yuvalar:** `yer` (serbest, `2.1 × 1.5`), `korkulukSaksi` (yüksek, güvenli raf eşdeğeri `y = 1,18` — dikkat: erişim `1,25` için saksı rafı `y = 1,30` yapılır).
- **Ayak Sesi:** `Zemin.Tur.Fayans`.

#### 3) `CatiGaraj.prefab` — Çatı Katı & Baba Atölyesi
- **Ölçü & Sınır:** `5,0 × 4,5 m`, tavan `2,8 m` · `odaSiniri = (-2.5, 2.5, -2.25, 2.25)`.
- **Kamera:** `(-2.3, 2.55, -2.05)` · `kam.cati` → `"ÇATI KATI · KAM 6"`.
- **Özgün Mimari:**
  - Arka duvarda (`+z`) **üçgen çatı eğimini veren iki kalın ahşap tavan kirişi** ve sol-ortada eğimli **çatı penceresi** (`1,3 × 1,1 m`, güneş huzmesi hissi; gece seviyelerinde yıldızlı gökyüzü).
  - Sağ duvarda (`+x`) delikli ahşap **alet askı panosu (pegboard)** (`1,5 × 0,9 m`, üstünde süs anahtar/çekiç siluetleri) ve sol ön köşede çerçeveli **çatı merdiven kapağı** (zemin üstünde gömme çerçeve).
  - Geniş tahta döşeme (`Zemin`) + koyu ahşap süpürgelik.
- **Pastel Manzara (`sus_ciz.py`):** `Pencere_Cati.png` — ağaç tepeleri, uçan kuşlar ve pastel bulutlu gökyüzü.
- **Yuvalar:** `yer` (serbest, `2.4 × 2.15`).
- **Ayak Sesi:** `Zemin.Tur.Ahsap`.

#### 4) Türetilmiş & Geliştirilmiş Oda: Çamaşır & Kiler
- Ayrı oda prefabı gerektirmez; `Mutfak.prefab` veya `Banyo.prefab` tabanına **Kiler temaları (T11, T14)** + `Bolme.prefab` + `D2_KilerRafi`, `D2_UtuMasasi`, `YnCamasirMakinesi` ve `D2_KurutmaAski` yerleşimleriyle kendine özgü bir oda kimliği kazanır.

#### 5) İki Odalı (`KAM 1 ↔ KAM 2`) Kurulum Deseni
- **Desen A (Bölmeli Çift Alan — S54, S63, S77):** Ana oda ortadan kapılı/camlı `Bolme.prefab` ile ayrılır. `kameraYeri` 1. bölmeye, `kamera2Yeri` 2. bölmeye bakar.
- **Desen B (Yan Oda Kutusu — S45, S71, S80F):** `D2_YanOda_Balkon.prefab` veya `D2_YanOda_Cati.prefab` (`3,2 × 3,2 m` kompakt mini-oda kabuğu) `Yerlesim[]` içine duvar arkasına `konum = (6.0, 0, 0)` olarak yerleştirilir! `kamera2Yeri = (4.7, 2.4, -1.3)`, `kamera2Odak = (6.0, 0.6, 0.4)`. Oyuncu `KAM 2`'ye basınca parazit efektiyle gerçek yan odaya geçer; orada tetiklenen ses/zil/koku/kilit olayı `Olaylar` üstünden anında `KAM 1`'deki çocuğa etki eder! *(Not: `SeviyeDenetimi.cs` uyarısı vermemesi için `kamera2Yeri != Vector3.zero` olan seviyelerde `odaSiniri` dışındaki `YanOda` yerleşimleri denetimde hariç tutulur veya `YanOda` etiketli nesnelere sınır uyarısı kapatılır.)*

### 3.2 Dünya 2 Renk Temaları (`T9–T16`)

| Tema | Ad / Kullanım | `duvarA` | `duvarB` | `zemin` | `hali` | `fayans` |
|---|---|---|---|---|---|---|
| **T9** | Sabah Gül & Krem (Ebeveyn) | `(0.94, 0.85, 0.82)` | `(0.88, 0.77, 0.75)` | `(0.74, 0.56, 0.40)` | `(0.48, 0.62, 0.66)` | — |
| **T10** | Akdeniz Terakota (Balkon) | `(0.96, 0.91, 0.81)` | `(0.92, 0.84, 0.72)` | `(0.78, 0.52, 0.38)` | `(0.36, 0.60, 0.58)` | — |
| **T11** | Adaçayı Kiler (Çamaşır/Kiler) | `(0.82, 0.88, 0.80)` | `(0.92, 0.93, 0.88)` | `(0.86, 0.84, 0.78)` | `(0.84, 0.56, 0.40)` | `(0.76, 0.85, 0.78)` |
| **T12** | Sıcak Sedir (Çatı/Garaj) | `(0.86, 0.76, 0.62)` | `(0.76, 0.65, 0.52)` | `(0.62, 0.45, 0.30)` | `(0.74, 0.40, 0.32)` | — |
| **T13** | Lavanta Akşamı (Ebeveyn/Banyo) | `(0.84, 0.80, 0.90)` | `(0.92, 0.90, 0.95)` | `(0.70, 0.54, 0.42)` | `(0.90, 0.74, 0.42)` | `(0.80, 0.78, 0.88)` |
| **T14** | Hardal Atölye (Çatı/Mutfak) | `(0.90, 0.79, 0.54)` | `(0.94, 0.89, 0.77)` | `(0.66, 0.48, 0.34)` | `(0.34, 0.50, 0.62)` | — |
| **T15** | Bulutlu Esinti (Balkon/Koridor) | `(0.78, 0.85, 0.90)` | `(0.89, 0.92, 0.94)` | `(0.72, 0.66, 0.60)` | `(0.84, 0.46, 0.38)` | — |
| **T16** | Gece Lacivert (Bölüm 10 Gece) | `(0.62, 0.66, 0.78)` | `(0.72, 0.74, 0.82)` | `(0.52, 0.42, 0.35)` | `(0.58, 0.46, 0.68)` | `(0.64, 0.72, 0.78)` |

---

## 4. Dünya 2 Yeni Blender Modelleri (`esya_modelle.py`) ve Prefab Envanteri

> **Kural:** Yeni etkileşimli modeller `Araclar/Blender/esya/esya_modelle.py` içine fonksiyon eklenerek FBX üretilir, önizleme onayı sonrası `Assets/_Oyun/Prefablar/<Tür>/D2_<Ad>.prefab` kaydedilir.

| Prefab (`D2_*`) | Tür / Bileşen | Gerçek Ölçü (m) | Kütle / Fizik | Kır. | `IlgiEtiketleri` | Kullanıldığı Seviyeler |
|---|---|---|---|---|---|---|
| `Esya/D2_ElPompasi` | D + `PopUpTetik(Pompa)` | `0,14 × 0,34 × 0,14` | Statik/Sürükle | Hayır | — | 41, 48F, 49, 56F, 58, 62, 64F, 72F, 80F |
| `Esya/D2_SismeMinder` | S + `SismeEsya` | Şişik `0,72 × 0,24 × 0,72` | 0,4 / Kumas | Hayır | `yumusak` | 41, 48F, 56F, 64F, 72F, 80F |
| `Esya/D2_SismeHavuz` | `Etkilesimli` + `SismeEsya` + `AkisHedefi(su)` | `1,05 × 0,30 × 1,05` | Sabit | Hayır | `su` | 49, 62 |
| `Esya/D2_ParfumSisesi` | S (Cam + fısfıs) | `0,11 × 0,20 × 0,08` (Büyüt 1,3) | 0,35 / Seramik | **Evet** | `kopuk` | 41, 65 |
| `Esya/D2_UykuMaskesi` | S (Keçe göz maskesi) | `0,20 × 0,04 × 0,10` (Büyüt 1,3) | 0,06 / Kumas | Hayır | `uyku`, `sapka` | 41 |
| `Esya/D2_Firilak` | S (Renkli rüzgârgülü) | `0,14 × 0,28 × 0,10` | 0,08 / Plastik | Hayır | `ruzgar`, `oyuncak` | 42, 62 |
| `Esya/D2_TatilValizi` | `Etkilesimli` + `PopUpTetik(Fermuar)` + `Kilit` | `0,58 × 0,38 × 0,26` | Sabit | Hayır | `kutu` | 43, 48F, 80F |
| `Esya/D2_GunesGozlugu` | S (Büyük boy gözlük) | `0,18 × 0,06 × 0,16` (Büyüt 1,3) | 0,08 / Plastik | Hayır | `sapka` | 43 |
| `Esya/D2_RuzgarCani` | `Etkilesimli` + `AkisHedefi(hava)` | `0,22 × 0,46 × 0,22` | Sabit (asılı) | Hayır | `muzik` | 44, 62 |
| `Esya/D2_MandalKutu` | S (Renkli mandal demeti) | `0,16 × 0,10 × 0,16` | 0,12 / Plastik | Hayır | `oyuncak` | 44 |
| `Esya/D2_MaketGemi` | S (Ahşap yelkenli) | `0,38 × 0,36 × 0,14` | 0,45 / Seramik | **Evet** | `oyuncak` | 45 |
| `Esya/D2_KusYemligi` | D + `Yuva` (yem/zil) | `0,24 × 0,32 × 0,24` | Sabit | Hayır | `kus` | 45, 58 |
| `Esya/D2_Tornavida` | S + `PopUpTetik(Vida)` | `0,05 × 0,22 × 0,05` (Büyüt 1,4) | 0,14 / Metal | Hayır | — | 46, 48F, 68, 70, 79 |
| `Esya/D2_MekanikRobot` | S + `PopUpTetik(Vida)` + `Kumanda` | `0,18 × 0,28 × 0,14` | 0,35 / Metal | Hayır | `oyuncak`, `araba` | 46 |
| `Esya/D2_BoyaKutusu` | S (Kırmızı boya + fırça) | `0,20 × 0,24 × 0,20` | 0,90 / Metal | **Evet** | `cizim` | 46, 56F, 71 |
| `Esya/D2_MasaVantilator` | D + `KokuBulutu` | `0,26 × 0,36 × 0,20` | Sabit | Hayır | `ruzgar` | 47, 54, 65, 75, 80F |
| `Esya/D2_KurabiyeTepsi` | S (Sıcak kurabiye / poğaça) | `0,34 × 0,06 × 0,26` | 0,40 / Metal | Hayır | `yiyecek`, `koku` | 47, 54 |
| `Esya/D2_SoganSepeti` | S (Tuzak kötü koku!) | `0,22 × 0,14 × 0,22` | 0,30 / Kumas | Hayır | `yiyecek` | 47, 54 |
| `Esya/D2_MakyajCantasi` | `Etkilesimli` + `PopUpTetik(Fermuar)` | `0,28 × 0,18 × 0,18` | Sabit | Hayır | `cizim` | 48F, 65 |
| `Esya/D2_UcluPriz` | `Etkilesimli` + `PopUpTetik(Kablo)` | `0,30 × 0,08 × 0,12` | Sabit | Hayır | — | 52, 56F, 60, 68, 72F, 77, 79 |
| `Esya/D2_BuharliCam` | `Etkilesimli` + `PopUpTetik(BuharSil)` | `0,65 × 0,55 × 0,04` | Sabit (duvar) | Hayır | — | 51, 55, 56F, 63, 66, 78, 80F |
| `Esya/D2_KaraTahta` | `Etkilesimli` + `PopUpTetik(TahtaCiz)` | `0,70 × 0,55 × 0,04` | Sabit (duvar) | Hayır | `cizim` | 59, 70, 72F |
| `Esya/D2_LavantaKesesi` | S (Mor keçe kese) | `0,14 × 0,18 × 0,08` | 0,08 / Kumas | Hayır | `koku`, `uyku` | 61, 65, 80F |
| `Esya/D2_KampCadir` | `Etkilesimli` + `PopUpTetik(Fermuar)` | `1,10 × 1,00 × 1,10` | Sabit | Hayır | `kutu` | 64F |
| `Mobilya/D2_CiftYatak` | Mobilya + `Yuva(yatak)` | `1,80 × 0,95 × 2,10` | Sabit | Hayır | — | 41, 43, 48F, 61, 65, 73, 80F |
| `Mobilya/D2_MakyajMasasi` | Mobilya + `Acilir` çekmece | `1,05 × 1,35 × 0,48` | Sabit | Hayır | — | 41, 43, 48F, 61, 65, 73, 80F |
| `Mobilya/D2_CalismaTezgahi` | Mobilya + `Acilir` çekmece + `Yuva` | `1,40 × 0,90 × 0,62` | Sabit | Hayır | — | 46, 50, 56F, 66, 70, 72F, 79 |
| `Mobilya/D2_KilerRafi` | Mobilya (3 katlı, üstü `yuksek`) | `1,10 × 1,65 × 0,42` | Sabit | Hayır | — | 44, 54, 60, 69, 77 |
| `Mobilya/D2_YanOda` | `KAM 2` için 3,2×3,2 m yan oda kabuğu | `3,20 × 2,70 × 3,20` | Sabit | Hayır | — | 45, 71, 80F |

---

## 5. Dünya 2 Özet Master Tablosu (Akış & Oda Doğrulamalı)

> **Doğrulama:** S40 (`CocukOdasi`) → S41 (`Ebeveyn`). Ardışık aynı oda **0**. Bir bölümde aynı oda maks. **3**. Altın Bonus: **S50, S62**. Ters Gün: **S53, S70**. Özel Mod: **S55** *(Delilleri Karart 20 sn)*, **S73–80** *(IR Gece + S76 Gece Delilleri Karart 22 sn)*.

| # | Dosya Adı (`SeviyeMetinleri/`) | Oda · Şekil · Tema | Z | Özel | Ana Mekanik |
|---|---|---|---|---|---|
| 41 | `D2_41_SismeYatak` | Ebeveyn A · T9 | 3 | — | **YENİ:** Pompa Pop-up (`Pompa`) |
| 42 | `D2_42_BalkonSepeti` | Balkon A · T10 | 3 | — | **REMİKS:** Makas Pop-up (`Kes`) + Balon |
| 43 | `D2_43_TatilValizi` | Ebeveyn B (L) · T13 | 4 | — | **YENİ:** Fermuar Pop-up (`Fermuar`) + Kilit |
| 44 | `D2_44_KilerRuzgar` | Kiler (Banyo) A · T11 | 4 | — | **REMİKS:** Vana + Saç Kurutma (`Ufleyici`) |
| 45 | `D2_45_BalkonZili` | Salon ↔ Balkon (`KAM 1↔2`) · T15 | 5 | — | **YENİ:** İki Oda Senkronu (`KAM 1↔2`) |
| 46 | `D2_46_VidaliRobot` | Çatı/Garaj A · T12 | 5 | — | **YENİ:** Vida Pop-up (`Vida`) + Pil |
| 47 | `D2_47_KurabiyeKoku` | Mutfak B (Ada) · T14 | 5 | — | **YENİ:** Görünür Koku Bulutu (`KokuBulutu`) |
| 48F | `D2_48_MakyajFinal` | Ebeveyn A · T9 | 6 | F | **FİNAL:** Fermuar + Pompa + Vida |
| 49 | `D2_49_SismeHavuz` | Balkon A · T10 | 4 | — | Pompa + Hortum (`Hortum`) |
| 50 | `D2_50_CatiBonus` | Çatı/Garaj A · T14 | 4 | **BONUS #1** | **REMİKS:** Sepetle Yakalama (Balonlu/Hızlı) |
| 51 | `D2_51_BuharliAyna` | Banyo A · T13 | 5 | — | **YENİ:** Buhar Silme (`BuharSil`) + Kadran |
| 52 | `D2_52_DolasikKablo` | Salon A · T15 | 5 | — | **YENİ:** Dolaşık Kablo (`Kablo`) |
| 53 | `D2_53_BalkonCicek` | Balkon B · T10 | 4 | **TERS GÜN #1** | Yardım: Makas (`Kes`) + Dolum (`Dolum`) |
| 54 | `D2_54_KilerRecel` | Kiler ↔ Mutfak (`KAM 1↔2`) · T11 | 6 | — | `KAM 1↔2` + Koku Bulutu |
| 55 | `D2_55_RecelPanik` | Mutfak A · T14 | 6 | **DELİLLERİ KARART 20s** | Robot Süpürge + Yüz Sil + Buhar/İz Sil |
| 56F | `D2_56_AtolyeFinal` | Çatı/Garaj B · T12 | 7 | F | **FİNAL:** Kablo + BuharSil + Pompa |
| 57 | `D2_57_KapiBalon` | Koridor A · T15 | 5 | — | Fermuar + Makas (`Kes`) |
| 58 | `D2_58_BisikletPompa` | Balkon A · T10 | 5 | — | Pompa Remiksi |
| 59 | `D2_59_HazineOku` | Çocuk Odası B · T14 | 5 | — | **YENİ:** Tahta Ok Değiştirme (`TahtaCiz`) |
| 60 | `D2_60_UtuFisi` | Kiler (Mutfak C) · T11 | 6 | — | Kayıt Geri Sar + Kablo |
| 61 | `D2_61_SimSupurge` | Ebeveyn B · T13 | 6 | — | Robot Süpürge + Koku Bulutu |
| 62 | `D2_62_BalkonBonus` | Balkon A · T10 | 4 | **BONUS #2** | Çoklu Doğru: Saç Kurutma / Hortum / Pompa |
| 63 | `D2_63_DusAlarm` | Banyo ↔ Ebeveyn (`KAM 1↔2`) · T13 | 7 | — | BuharSil + `KAM 1↔2` + Kadran |
| 64F | `D2_64_FirtinaFinal` | Balkon B · T15 | 8 | F | **FİNAL:** Makas + Pompa + Fermuar |
| 65 | `D2_65_LavantaParfum` | Ebeveyn A · T13 | 6 | — | Yanıltıcı Balon + Koku + Fermuar |
| 66 | `D2_66_CatiGramofon` | Çatı/Garaj A · T12 | 6 | — | BuharSil + Kayıt Geri Sar |
| 67 | `D2_67_GarajYikama` | Bahçe C · T10 | 6 | — | Koli Bandı + Bahçe Hortumu |
| 68 | `D2_68_VantilatorFis` | Salon B · T14 | 7 | — | Vida + Dolaşık Kablo |
| 69 | `D2_69_FindikEzmesi` | Kiler (Mutfak D) · T11 | 7 | — | Sakla-Ara + Bant + Vana |
| 70 | `D2_70_TamirHediye` | Çatı/Garaj A · T12 | 5 | **TERS GÜN #2** | Yardım: Vida + Fermuar + TahtaCiz |
| 71 | `D2_71_CatiMerdiven` | Koridor ↔ Çatı (`KAM 1↔2`) · T15 | 7 | — | `KAM 1↔2` + Sürgü / Oyuncak Tren |
| 72F | `D2_72_HazineFinal` | Çatı/Garaj B · T12 | 8 | F | **FİNAL:** TahtaCiz + Kablo + Pompa |
| 73 | `D2_73_GeceEbeveyn` | Ebeveyn A · T16 (GECE) | 6 | IR GECE | Gürültü Barı + Sessiz Fermuar |
| 74 | `D2_74_YildizBalkon` | Balkon A · T16 (GECE) | 7 | IR KARANLIK | Gezdirilen Fener + Makas |
| 75 | `D2_75_TarcinSutu` | Mutfak B · T16 (GECE) | 7 | IR GECE | Sıvı Dolum + Koku Bulutu |
| 76 | `D2_76_GeceMisir` | Salon A · T16 (GECE) | 7 | **DELİLLERİ KARART 22s** | TV + Robot Süpürge + Battaniye |
| 77 | `D2_77_GeceCamasir` | Kiler ↔ Banyo (`KAM 1↔2`) · T16 | 8 | IR GECE | `KAM 1↔2` + Kadran + Kablo |
| 78 | `D2_78_GeceBuhar` | Banyo D · T16 (GECE) | 8 | IR GECE | BuharSil + Gürültü Barı |
| 79 | `D2_79_KaranlikCati` | Çatı/Garaj B · T16 (GECE) | 8 | IR KARANLIK | Fener + Vida + Kablo |
| 80F | `D2_80_BuyukFinal` | Ebeveyn ↔ Balkon (`KAM 1↔2`) · T16 | 9 | **DÜNYA 2 FİNALİ** | Fermuar + Gürültü + Geri Sar + BuharSil + Pompa + Koku |

---

## 6. Sahne-Sahne Ayrıntılı Kurulum Şartnamesi (Seviye 41–80)

> **Ortak Varsayılanlar:** Aksi belirtilmedikçe `agirCekim = 20f`, `agirCekimMesafe = 2.5f`, `ozel = Normal`, `gece = false`. Her odada çözümden bağımsız 2–3 serbest fizik oyuncağı (`Kup`, `KucukTop`, `Yastik`) bulunur.

### Paket 1 · Bölüm 6 — Ebeveynlerin Dünyası (Seviye 41–48)

#### Seviye 41 — Şişme Yatak İnişi (`D2_41_SismeYatak.json`)
- **Oda / Kamera / Tema:** `EbeveynOdasi.prefab`, Şekil A, `T9`, Kamera `(-2.3, 2.5, -2.3)`.
- **Güdü & Plan:** Hareket/Zıplama. Çocuk çift kişilik yatağın kenarından önündeki pufun üstünde duran seramik/cam `D2_ParfumSisesi` (`parfum`, kırılgan) üstüne atlamaya hazırlanıyor!
- **Yerleşim:** `D2_CiftYatak` (arka sol), `D2_MakyajMasasi` (sağ duvar), puf üstünde `D2_ParfumSisesi`, sağ önde sönük `D2_SismeMinder` (`minder`) ve yanında `D2_ElPompasi` (`pompa`, `PopUpModu.Pompa`, `olayEsya=minder`, `olayYer=sisirildi`, `etkiKimlik=minder`), komodinde `D2_UykuMaskesi` (`uykuMaskesi`), 2 serbest `YatakYastigi`.
- **Durumlar & Geçişler (`ilkDurum = "atla"`, `istek = ["uyku", "yumusak"]`):**
  - **Ana Çözüm:** `Dokunuldu minder sisirildi` → `SonrakiDurum "zipla"` (şişen minder pufun önüne kayar, çocuk parfümü es geçip minderde *boing!* zıplayıp kıkırdar, `varisHareketi = "Heyecan"`, `Varis.Basari`).
  - **Komik Kazalar:** `Dokunuldu minder patladi` (`hemen=true`, kaza `"patladi"`: *"GÜM! Şişme minder uçtu, yastık tüyleri her yerde!"*); süre dolunca (`"parfum"`: *"Zıpladı, puf kaydı: oda pembe parfüm bulutu!"*); `Kirildi parfum` (`"kirildi"`).
  - **Gizli (3★):** `Konuldu uykuMaskesi cocuk` (`alir=true`, `gizli=true`: *"Uyku maskesini taktı, büyükler gibi şekerleme yapıyor!"*).
- **İpucu:** `pompa → ""`: *"Köşedeki el pompasına dokun ve şişme minderi yeşil çizgiye kadar şişir!"*

#### Seviye 42 — Uçan Balkon Sepeti (`D2_42_BalkonSepeti.json`)
- **Oda / Kamera / Tema:** `Balkon.prefab`, Şekil A, `T10`, Kamera `(-2.05, 2.45, -1.45)`.
- **Güdü & Plan:** Tatlı/Merak. Balkon masasında 3 helyum balonuna bağlı, kurdeleyle masa ayağına tutturulmuş `YnSekerSepeti` (`sepet`) duruyor; çocuk ona koşuyor!
- **Yerleşim:** Balkon masası üstünde `YnSekerSepeti` (`tavan = 2.45f`), korkuluk rafında `YnMakas` (`makas`, `PopUpModu.Kes`, `olayEsya=kurdele`, `olayYer=kesildi`, `etkiKimlik=sepet`), saksı dibinde `D2_Firilak` (`firilak`), 2 `BahceSaksi1` (dolu raf), serbest `KucukTop`.
- **Durumlar & Geçişler (`ilkDurum = "sepet"`, `istek = ["ruzgar", "oyuncak"]`):**
  - **Ana Çözüm:** `Dokunuldu kurdele kesildi` → `Basari` (balonlar sepeti tentenin altına uçurur, çocuk aşağıda zıplayıp alkışlar!).
  - **Komik Kazalar:** Süre dolunca (`"devirdi"`: *"Sepeti kaptı: çilekler ve şekerler balkona yağdı!"*); `makas → cocuk` (otomatik reddedilir, güvenlik).
  - **Gizli (3★):** `Konuldu firilak cocuk` (`alir=true`, `gizli=true`: *"Fırıldağa üflüyor, şeker sepeti unutuldu!"*).
- **İpucu:** `makas → ""`: *"Raftaki keçe makasa dokun ve sepeti tutan kırmızı kurdeleyi kes!"*

#### Seviye 43 — Tatil Valizi Kaçağı (`D2_43_TatilValizi.json`)
- **Oda / Kamera / Tema:** `EbeveynOdasi.prefab`, Şekil B (L bölme), `T13`.
- **Güdü & Plan:** Merak/Dağıtma. Annenin yatağın önündeki yarı açık `D2_TatilValizi` (`valiz`) içine dalıp kıyafet fırlatacak!
- **Yerleşim:** `D2_TatilValizi` (`PopUpModu.Fermuar`, `olayEsya=valiz`, `olayYer=fermuarKapali`, üstünde `Kilit` yuvası `valizKilidi`), makyaj masası üst çekmecesinde `Anahtar` (`valizAnahtari`, kilit sembollü asma kilit), gardırop yanında `D2_GunesGozlugu` (`gozluk`), `YatakYastigi`.
- **Durumlar & Geçişler (`tur = Zincirleme`, `ilkDurum = "fermuar"`, `istek = ["sapka"]`):**
  - **Adım 1 (`"fermuar"`):** `Dokunuldu valiz fermuarKapali` → `SonrakiDurum "kilitle"` (`planYazisi`: *"Fermuar kapandı ama geri açmaya çalışıyor!"*).
  - **Adım 2 (`"kilitle"`):** `Konuldu valizAnahtari valizKilidi` → `Basari`.
  - **Komik Kazalar:** Fermuar açık kalırsa (`"corapYagmuru"`: *"Çorap ve şapka yağmuru: yatak odası gardırop patlaması!"*); kilit takılmazsa (`"geriActi"`).
  - **Gizli (3★):** `Konuldu gozluk cocuk` (`alir=true`, `gizli=true`, her iki adımda geçerli: *"Babanın güneş gözlüğünü taktı, tatil pozu veriyor!"*).
- **İpucu:** 1) `valiz`: *"Valize dokun ve fermuarını boydan boya çekip kapat."* 2) `valizAnahtari → valizKilidi`: *"Çekmecedeki küçük kilidi/anahtarı valize tak."*

#### Seviye 44 — Kilerdeki Rüzgâr Çanı (`D2_44_KilerRuzgar.json`)
- **Oda / Kamera / Tema:** `Banyo.prefab` (Kiler türetimi), `T11`, `kameraAdi = "KİLER · KAM 3"`.
- **Güdü & Plan:** Duyusal köpük keyfi. Açık kiler musluğu altında yumuşatıcı şişesiyle köpük havuzu kurmaya gidiyor!
- **Yerleşim:** `D2_KilerRafi` (yumuşatıcı şişesi), duvarda `B2_SuVanasi` (`vana`, `PopUpModu.Vana`, `olayEsya=vana`, `olayYer=kapali`), pencerede asılı `D2_RuzgarCani` (`ruzgarCani`, `AkisHedefi(hava=true, olayEsya=ruzgarCani, olayYer=caldi)`), tezgâhta `YnSacKurutma` (`sacKurutma`), sepette `D2_MandalKutu` (`mandal`), yerde tuzak köpük leğeni (`AkisHedefi(hava=true, tuzak=true, olayEsya=legen, olayYer=kopurdu)`).
- **Durumlar & Geçişler (`ilkDurum = "kopuk"`, `istek = ["muzik", "oyuncak"]`):**
  - **Ana Çözüm (2 adım, sıra serbest `KosulBirlestir` veya zincir):** `Dokunuldu vana kapali` → `SonrakiDurum "can"` → `Dokunuldu ruzgarCani caldi` → `Basari` (çocuk şıngırtılı çana koşup alkışlar).
  - **Komik Kazalar:** `Dokunuldu legen kopurdu` (`hemen=true`: *"Fışşş! Saç kurutma leğene değdi, kiler köpük dağına gömüldü!"*); süre dolarsa yumuşatıcı seli.
  - **Gizli (3★):** `Konuldu mandal cocuk` (`alir=true`, `gizli=true`: *"Kova kenarına renkli mandallar diziyor!"*).
- **İpucu:** 1) `vana`: *"Vana çarkını çevirip kiler suyunu kapat."* 2) `sacKurutma → ruzgarCani`: *"Saç kurutma makinesini penceredeki rüzgâr çanına tut."*

#### Seviye 45 — Balkon Zili Senkronu (`D2_45_BalkonZili.json`)
- **Oda / Kamera / Tema:** `Salon.prefab` + `D2_YanOda` (Balkon köşesi `x = 6.0`), `T15`, `kameraYeri = (-2.3, 2.5, -2.3)`, `kamera2Yeri = (4.7, 2.4, -1.3)`, `kamera2Odak = (6.0, 0.7, 0.4)`, `kamera2Adi = "BALKON · KAM 2"`.
- **Güdü & Plan:** Merak. Salonda (`KAM 1`) babanın kırılgan `D2_MaketGemi` (`gemi`) maketine yürür; salonda çocuğun ilgisini çekecek hiçbir oyuncak yoktur!
- **Yerleşim:** `KAM 1` (Salon): sehpa üstünde `D2_MaketGemi`, arka pencerede perde (`perde`, `DokunEsya`), `Kanepe`. `KAM 2` (Yan Oda Balkon): `D2_KusYemligi` (`yemlik`, `Yuva` kabul `kusYemi`), tabakta `kusYemi` (`SurukleEsya`), cam kenarında `zil` (`DokunEsya`), tuzak sürgülü kapı kilidi (`surgu`, `DokunEsya`).
- **Durumlar & Geçişler (`ilkDurum = "gemi"`, `istek = ["kus"]`):**
  - **Ana Çözüm:** `KAM 2`'ye geç → `Konuldu kusYemi yemlik` → `Dokunuldu zil acik` → `SonrakiDurum "kuslar"` (`KAM 1`'de pencere önünde kuş sesleri/gölgesi, çocuk gemiyi bırakıp cama koşar, `Varis.Basari`).
  - **Komik Kazalar:** `Dokunuldu surgu acik` (`hemen=true`: *"Balkon kapısı açıldı, rüzgâr maket gemiyi devirdi!"*); `Kirildi gemi`; süre dolarsa gemi kırılır.
  - **Bedelli Alternatif:** `Dokunuldu perde kapali` (`karartir=true`, `bedel=true`: *"Perde kapandı, oda karardı ama çocuk vazgeçti!"*).
- **İpucu:** 1) *"Sol alttan KAM 2'ye geçip balkona bak."* 2) `kusYemi → yemlik`: *"Kuş yemini yemliğe dök."* 3) `zil`: *"Pencere kenarındaki kuş ziline dokun!"*

#### Seviye 46 — Vidalı Robot (`D2_46_VidaliRobot.json`)
- **Oda / Kamera / Tema:** `CatiGaraj.prefab`, Şekil A, `T12`, Kamera `(-2.3, 2.55, -2.05)`.
- **Güdü & Plan:** Sanat/Boya. Yerdeki kırmızı `D2_BoyaKutusu` (`boya`, kırılgan/dökülen) ve fırçaya koşuyor!
- **Yerleşim:** `D2_CalismaTezgahi` (çekmecede `Pil`, üstünde `D2_Tornavida` ve pil kapağı vidalı `D2_MekanikRobot` `robot` [`PopUpModu.Vida`, `olayEsya=robot`, `olayYer=vidaAcildi`], açılınca `robotPil` yuvası etkinleşir), köşede katlanmış `musamba` (`SurukleEsya`, `boyayer` yuvasına konabilir), yerde `D2_BoyaKutusu`.
- **Durumlar & Geçişler (`ilkDurum = "boya"`, `istek = ["oyuncak", "araba"]`):**
  - **Ana Çözüm:** 1) `Dokunuldu robot vidaAcildi` (`Vida` pop-up) → 2) `Konuldu pil robotPil` → `Dokunuldu robot calisti` → `SonrakiDurum "robotIzle"` (robot ışıklarını yakıp yürür, çocuk peşine düşer = `Basari`).
  - **Komik Kazalar:** `boya → alcak/yer/cocuk` (`"boyaFirtina"`: *"Fırçayı salladı: çatı katı kırmızı puanlı oldu!"*); süre dolunca boya dökülür.
  - **Gizli (3★):** `Konuldu musamba boyaAlt` (`gizli=true`: *"Muşambayı serdin: zemin korundu, küçük ressam rahatça boyuyor!"*).
- **İpucu:** 1) `robot`: *"Robotun pil kapağına dokun ve vidayı tornavidayla sök."* 2) `pil → robotPil`: *"Çekmecedeki pili robota tak ve dokunup çalıştır."*

#### Seviye 47 — Sıcak Kurabiye Kokusu! (`D2_47_KurabiyeKoku.json`)
- **Oda / Kamera / Tema:** `Mutfak.prefab`, Şekil B (Orta Ada), `T14`.
- **Güdü & Plan:** Taklit/Yemek. Adadaki gerçek yumurta sepetine (`yumurta`, kırılgan) koşup "omlet" yapacak!
- **Yerleşim:** Arka fırında (`Acilir` kapak) sıcak `D2_KurabiyeTepsi` (`kurabiyeTepsi`), sağ tezgâhta `D2_MasaVantilator` (`vantilator`, `KokuBulutu`, `iyiKaynaklar={"kurabiyeTepsi"}`, `kotuKaynaklar={"sogan"}`, önünde `vantilatorOnu` yuvası), masada tuzak `D2_SoganSepeti` (`sogan`), alt çekmecede plastik `oyuncakYumurta`, ada üstünde gerçek `yumurta`.
- **Durumlar & Geçişler (`ilkDurum = "yumurta"`, `istek = ["yiyecek", "koku"]`):**
  - **Ana Çözüm:** Fırını aç → `kurabiyeTepsi → ventilatorOnu` → `Dokunuldu ventilator acik` → `Dokunuldu koku kokuCekti` → `SonrakiDurum "kokuyaGit"` (çocuk burnunu kaldırıp koku dalgasını izleyerek masaya oturur = `Basari`).
  - **Komik Kazalar:** `Dokunuldu koku kotuKoku` (`hemen=true`: *"Yeşil soğan bulutu! Çocuk HAPŞUUU diye hapşırdı, yumurtalar zıpladı!"*); `Kirildi yumurta`.
  - **Gizli (3★):** `Konuldu oyuncakYumurta cocuk` (`alir=true`, `gizli=true`: *"Plastik yumurtayı vurup duruyor, kırılmayınca kıkırdıyor!"*).
- **İpucu:** 1) `kurabiyeTepsi → ventilatorOnu`: *"Fırındaki sıcak kurabiye tepsisini vantilatörün önüne koy."* 2) `ventilator`: *"Vantilatöre dokun: mis gibi koku odaya yayılsın!"*

#### Seviye 48F — Bölüm 6 Finali · Makyaj & Valiz Operasyonu (`D2_48_MakyajFinal.json`)
- **Oda / Kamera / Tema:** `EbeveynOdasi.prefab`, Şekil A, `T9` (`tur = Zincirleme`).
- **Güdü & Plan (3 Plan):** 1) Annenin açık `D2_MakyajCantasi`'na koşar → 2) `D2_TatilValizi` üstüne tırmanır → 3) Gardırop üstündeki şapkaya uzanır!
- **Yerleşim:** `D2_MakyajCantasi` (`Fermuar`), `D2_TatilValizi`, sönük `D2_SismeMinder` + `D2_ElPompasi` (`Pompa`), pil kapağı vidalı `MuzikKutusu` (`Vida` + `Pil`), şifonyer çekmecesinde oyuncak `tarakSeti`.
- **Durumlar & Geçişler (`ilkDurum = "makyaj"`, `istek = ["cizim", "sapka"]`):**
  - **1 (`"makyaj"`):** `Dokunuldu makyajCantasi fermuarKapali` → `"valiz"` (*"Çanta kapandı: şimdi valize tırmanacak!"*).
  - **2 (`"valiz"`):** `Dokunuldu minder sisirildi` → `"gardrop"` (*"Minderi gördü, şimdi müzik arıyor!"*).
  - **3 (`"gardrop"`):** `Dokunuldu muzikKutusu vidaAcildi` + `Konuldu pil muzikPil` → `Dokunuldu muzikKutusu calisti` → `Basari`.
  - **Komik Kazalar:** 1'de pembe pudra patlaması; 2'de minder patlaması / valiz devrilmesi; 3'te şapka kulesi yıkılması.
  - **Gizli (3★ — Her Adımda):** `Konuldu tarakSeti cocuk` (`alir=true`, `gizli=true`: *"Oyuncak tarakla aynada kendi kuaförünü açtı!"*).
- **İpucu:** Adım 1: Makyaj çantasının fermuarını kapat · Adım 2: Pompayla minderi şişir · Adım 3: Müzik kutusunun vidasını söküp pili tak.

---

### Paket 2 · Bölüm 7 — Kiler ve Tamirat Günü (Seviye 49–56)

#### Seviye 49 — Şişme Havuz Kaptanı (`D2_49_SismeHavuz.json`)
- **Oda / Tema:** `Balkon.prefab`, Şekil A, `T10`.
- **Plan:** Balkon musluğunu açıp saksıları ve salon eşiğini su basacak.
- **Yerleşim:** Sönük `D2_SismeHavuz` (`havuz`), `D2_ElPompasi` (`Pompa`, `olayEsya=havuz`, `olayYer=sisirildi`), `YnHortum` (`hortum`), `havuzSu` (`AkisHedefi(su=true, etkin=false)` — havuz şişince açılır!), `YnKapiHedefi` (tuzak), sepette `gunesSapkasi`.
- **Akış:** 1) `Dokunuldu havuz sisirildi` → 2) `Dokunuldu havuz doldu` (`Hortum` ile su tut) → `Basari` (çocuk havuzda ördek yüzdürür). **Kaza:** Şişirmeden su açılırsa kapıdan salona taşar (`kapi sulandi`); fazla pompa → `patladi`. **Gizli (3★):** `gunesSapkasi → cocuk`.
- **İpucu:** 1) `pompa`: *"Önce pompayla balkondaki mini havuzu şişir."* 2) `hortum`: *"Şişen havuzu bahçe hortumuyla doldur!"*

#### Seviye 50 — Bonus! Çatıdan Oyuncak Yağmuru (`D2_50_CatiBonus.json`) · **ALTIN BONUS #1**
- **Oda / Tema / Özel:** `CatiGaraj.prefab`, Şekil A, `T14`, `ozel = Bonus` (+1 Bedava İpucu + Çift Konfeti!).
- **Plan:** Çocuk çatı sandığının/merdiven basamağının üstünde (`sabitBaslangic=true`); 5 nostaljik eşyayı (`plak` [kırılgan], `kure`, `kupa` [kırılgan, balonlu yavaş düşüş], `tren` [hızlı düşüş], `yastik`) sırayla fırlatıyor!
- **Yerleşim:** `YnHasirSepet` (`SepetYakala`, `durum="atilacaklar=plak,kure,kupa,tren,yastik;balonIndeks=2;hizliIndeks=3"`).
- **Akış:** `Dokunuldu sepet hepsiTutuldu` → `Basari`. **Kaza:** `Dokunuldu * dustu` (`hemen=true`: *"Çat! Babanın eski plağı yere düştü!"*).
- **İpucu:** `sepet`: *"Hasır sepeti parmağınla kaydırıp çatıdan atılan 5 eşyayı havada tut!"*

#### Seviye 51 — Buharlı Ayna Şifresi (`D2_51_BuharliAyna.json`)
- **2026-12-28 yeni akış (geçerli; aşağısı eski plan):** çocuk makineye deterjan boşaltmaya gider → oyuncu buğulu aynaya komik surat çizer → çocuk aynada surat yapar (7,5 sn oyalanır) → bu arada makinenin çocuk kilidi kadranı görünür kilit simgesine çevrilir → çocuk dönüp kapağı açamaz, ördeğiyle oynar. Gizli tam silme çözümü kaldırıldı. Ayrıntı GDD.
- **Oda / Tema:** `Banyo.prefab`, Şekil A, `T13`.
- **Plan:** Kilitli banyo dolabındaki köpüklü banyo bombasına tırmanmaya çalışıyor; çocuk kilidi kadranı (`Kadran`) hangi ayarda kilitliyor görünmüyor!
- **Yerleşim:** `D2_BuharliCam` (`buharliAyna`, `PopUpModu.BuharSil`, altında `hedefAci=270` simgesi ve gizli gülen surat), kilitli dolapta `PopUpTetik(Kadran, hedefAci=270, onKosulEsya=buharliAyna, onKosulYer=buharSilindi)` (ön koşul isteğe bağlı — oyuncu rastgele de deneyebilir ama yanlış açı köpük patlatır).
- **Akış:** 1) `buharliAyna` → `BuharSil` ile silip simgeyi gör → 2) `dolapKadran` → `Kadran` ile doğru kilide çevir = `Basari`. **Kaza:** Süre dolarsa/yanlış kadran → pembe köpük yanardağı! **Gizli (3★):** `Dokunuldu buharliAyna buharTamSilindi` (gülen suratı tamamen çıkar → çocuk aynaya kahkaha atar!).
- **İpucu:** 1) `buharliAyna`: *"Buharlı aynayı parmağınla sil, kilit simgesini gör."* 2) `dolapKadran`: *"Dolap kadranını aynada gördüğün kilit simgesine çevir."*

#### Seviye 52 — Dolaşık Kablolar & Maç Yayını! (`D2_52_DolasikKablo.json`)
- **Oda / Tema:** `Salon.prefab`, Şekil A, `T15`.
- **Plan:** Baba kanepede maç izliyor (`Televizyon` açık!); çocuk dev müzik kulesinin son ses düğmesine koşuyor!
- **Yerleşim:** `D2_UcluPriz` (`priz`, `PopUpModu.Kablo`, `durum="dogru=0;simge=muzik,tv,balik;tohum=52"`), `SigortaKutusu`, `Televizyon`, kanepede oturan baba dekoru.
- **Akış:** `Dokunuldu priz kabloCekildi` (Kırmızı müzik kulesi fişi) → `Basari`. **Komik Kaza:** `Dokunuldu priz yanlisFis` (`hemen=true`: *"GOOOL... EYVAH! Babanın maç yayını tam gol anında kesildi!"*). **Bedelli Alternatif:** `Dokunuldu salter kapali` (`karartir=true`, `bedel=true`: hem maç hem ışık gider!).
- **İpucu:** `priz`: *"Üçlü prize dokun, müzik kulesine giden kırmızı kabloyu takip edip fişini çek!"*
- **Güncel (2026-12-28):** radyo `calar=1` (önü odaya, `aci=90`); fiş çekilince çocuk kanepeye oturur (`varisHareketi = "Izle:tv"`, `varincaTetik = "tv"`), başını TV'ye çevirir; TV (`kanal=mac`) maç yayınıyla açılır. Yerleşim değişmedi.

#### Seviye 53 — Ters Gün: Anneye Balkon Çiçeği! (`D2_53_BalkonCicek.json`) · **TERS GÜN #1**
- **Oda / Tema / Özel:** `Balkon.prefab`, Şekil B, `T10`, `ozel = TersGun` (Yeşil kalpli balon!).
- **Plan (İyilik):** Anneye balkon çiçeği hediye hazırlıyor ama kurdeleyi kesemiyor ve sulama kabını dolduramıyor!
- **Yerleşim:** Çiçek saksısı (`saksi`), `YnMakas` (`Kes`, `olayEsya=kurdele`, `olayYer=kesildi`), `B3_SulamaKabi` (`sulamaKabi`) + dış musluk (`PopUpModu.Dolum`, `onKosulEsya=sulamaKabi`, `onKosulYer=muslukYuvasi`), kaktüs (tuzak), renkli kelebek süsü (`kelebek`).
- **Akış:** 1) `Dokunuldu kurdele kesildi` → 2) `sulamaKabi → muslukYuvasi` → `Dolum` ile yeşil çizgiye doldur → `sulamaKabi → cocuk` = `Basari` (çocuk çiçeği sular, anne sarılır!). **Kaza:** Taşarsa balkon göl; kaktüs verilirse ret. **Gizli (3★):** `Konuldu kelebek saksi` (çift kalp konfeti!).
- **İpucu:** 1) `makas`: *"Makasla hediye kurdelesini kes."* 2) `sulamaKabi → muslukYuvasi`: *"Sulama kabını musluktan taşırmadan doldurup çocuğa ver."*

#### Seviye 54 — Kilerdeki Reçel Nöbeti (`D2_54_KilerRecel.json`)
- **Oda / Tema:** `Mutfak.prefab` (Bölmeli Kiler ↔ Mutfak `KAM 1↔2`), `T11`, `kamera2Adi = "MUTFAK · KAM 2"`.
- **Plan:** Kilerde (`KAM 1`) dev çilek reçeli kavanozuna tabureyle tırmanıyor!
- **Yerleşim:** `KAM 1` (Kiler): `D2_KilerRafi` üstünde `MtfKavanoz` (`recel`), `MtfTabure`, `YnKoliBandi` (`Bant`). `KAM 2` (Mutfak): fırında sıcak `D2_KurabiyeTepsi` (`pogaca`), `D2_MasaVantilator` (`KokuBulutu`), tuzak sirke şişesi (`sirke`).
- **Akış:** `KAM 2`'ye geç → `pogaca → ventilatorOnu` → `vantilator` aç → `Dokunuldu koku kokuCekti` → `Basari` (çocuk kokuyla mutfağa koşar!). **Kaza:** `kotuKoku` (sirke hapşırığı) veya reçel düşer (çilek gölü). **Gizli (3★):** `KAM 1`'de `recel` kapağını `Bant` ile bantlayıp kilitli sepete koy.
- **İpucu:** *"KAM 2'ye geç, sıcak poğaça tepsisini vantilatörün önüne koyup koku yolla!"*

#### Seviye 55 — Delilleri Karart! Reçel ve Un Faciası (`D2_55_RecelPanik.json`) · **ÖZEL MOD**
- **Oda / Tema / Özel:** `Mutfak.prefab`, Şekil A, `T14`, **`anneSure = 20f`**, `anneYeri = (2.15, 0, -1.72)`.
- **Plan:** Kaza çoktan olmuş! Yerde 4 `YnKirinti`, fırın camında reçelli el izi (`D2_BuharliCam`), çocuğun ağzı reçel (`YnYuzSilme`); **Anne 20 sn'de kapıda!**
- **Yerleşim:** `YnRobotSupurge`, 4 `YnKirinti`, `YnPecete`, `YnYuzSilme`, `D2_BuharliCam` (`BuharSil`, `olayEsya=cam`, `olayYer=buharSilindi`), `Kedi`, `KosulBirlestir` (`kosullar = {"Dokunuldu supurge temizledi", "Dokunuldu yuz silindi", "Dokunuldu cam buharSilindi"}`).
- **Akış:** 3 iş herhangi bir sırada bitince `Dokunuldu kosul tamam` → `Basari`! **Kaza:** 20 sn dolarsa (`anneKaza = "anneGordu"`) veya `supurge carpti`. **Gizli (3★):** `Dokunuldu supurge kaptanKedi` (+5 sn ek süre veya 3★ bonusu!).
- **İpucu:** *"Robot süpürgeyle yerleri süpür, peçeteyle çocuğun yüzünü sil ve camdaki el izini temizle!"*

#### Seviye 56F — Bölüm 7 Finali · Atölye Karmaşası (`D2_56_AtolyeFinal.json`)
- **Oda / Tema:** `CatiGaraj.prefab`, Şekil B, `T12` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Fişteki zımpara/matkabı çalıştıracak → 2) Tozlu camlı boya dolabına gidecek → 3) Merdiven basamağından atlayacak!
- **Yerleşim:** `D2_UcluPriz` (`Kablo`, `dogru=1`), `D2_BuharliCam` (`BuharSil` → kilit simgesi), kilitli dolap (`Kadran`), `D2_ElPompasi` + `D2_SismeMinder` (`Pompa`), oyuncak ahşap çekiç seti (`oyuncakCekic`).
- **Akış:** 1) `Kablo` matkap fişini çek → 2) `BuharSil` + `Kadran` dolabı kilitle → 3) `Pompa` şişme minderi inişe şişir = `Basari`. **Kaza:** Talaş fırtınası / yanlış fiş çatı kararması / minder patlaması. **Gizli (3★):** `oyuncakCekic → cocuk`.
- **İpucu:** 1) Prizden matkap fişini çek · 2) Tozlu camı silip dolabı kilitle · 3) Şişme minderi pompayla şişir.

---

### Paket 3 · Bölüm 8 — Balkon Esintisi (Seviye 57–64)

#### Seviye 57 — Kapı Kolundaki Balonlar (`D2_57_KapiBalon.json`)
- **Oda / Tema:** `Koridor.prefab`, Şekil A, `T15`.
- **Plan:** Kapı koluna bağlı balon demetiyle dış kapıyı açıp uçmaya çalışıyor!
- **Yerleşim:** Kapıda balon demeti (`BalonluSepet`), fermuarı sıkışmış spor çantası (`Fermuar`, içinde kilitli `YnMakas`), portmantoda `semsiye` (`SurukleEsya`).
- **Akış:** 1) Spor çantasını `Fermuar` ile aç → `YnMakas` süzülerek çıkar → 2) `Kes` ile balon ipini kes → balonlar tavan avizesine çıkar = `Basari`. **Kaza:** Önce kapı açılırsa balonlar uçar. **Gizli (3★):** `semsiye → cocuk` ("Mary Poppins" zıplaması!).
- **İpucu:** 1) Çantanın fermuarını aç · 2) İçinden çıkan makasla balon ipini kes.

#### Seviye 58 — Bisiklet Pompası & Kuş Yuvası (`D2_58_BisikletPompa.json`)
- **Oda / Tema:** `Balkon.prefab`, Şekil A, `T10`.
- **Plan:** Babanın büyük bisikletine tırmanıp korkuluk üstündeki kuş yuvasına uzanacak!
- **Yerleşim:** Sabit büyük bisiklet (`bisiklet`, yanlış dokunuşta saksılara devrilir!), sönük çocuk üç-teker bisikleti (`ucTeker`, `SismeEsya`), `D2_ElPompasi` (`Pompa`), `D2_KusYemligi` (alçak askı yuvası `alcakAsk`).
- **Akış:** `Pompa` ile üç-teker lastiğini şişir → çocuk kendi bisikletine binip ziline basar = `Basari`. **Kaza:** Büyük bisiklete dokunmak / lastik patlatmak. **Gizli (3★):** `kusYemligi → alcakAsk` (kuşlar aşağı iner!).
- **İpucu:** `pompa`: *"Pompayla küçük üç-teker bisikletin sönük lastiğini şişir!"*

#### Seviye 59 — Hazine Haritası Ters Köşe! (`D2_59_HazineOku.json`)
- **Oda / Tema:** `CocukOdasi.prefab`, Şekil B, `T14`.
- **Plan:** Kara tahtaya *"HAZİNE → Üst Dolap Şekerleri"* oku çizmiş, tabureyle dolaba yürüyor!
- **Yerleşim:** Duvarda `D2_KaraTahta` (`tahta`, `PopUpModu.TahtaCiz`, 3 hedef: `okSandik`, `okPencere`, `okDolap`), `OyuncakKutusu` (oyuncak sandığı), `MtfTabure`, rafta korsan şapkası (`korsanSapka`).
- **Akış:** `Dokunuldu tahta okSandik` → `SonrakiDurum "sandigaKos"` (çocuk tahtaya bakıp şaşırır, oyuncak sandığına koşar = `Basari`). **Kaza:** `okPencere` (pencereye tırmanır!) veya süre dolması. **Gizli (3★):** `korsanSapka`yı önce sandığa koyup oku sandığa çevir → "Kaptan!" alkışı!
- **İpucu:** `tahta`: *"Kara tahtaya dokun, eski oku sil ve oyuncak sandığına doğru yeni ok çiz!"*

#### Seviye 60 — Kayıp Ütü Fişi (Geri Sarma!) (`D2_60_UtuFisi.json`)
- **Oda / Tema:** `Mutfak.prefab` (Dar Galeri Kiler C), `T11`, `kameraAdi = "KİLER · KAM 3"`.
- **Plan:** Ütü masasında fişli ütünün buhar düğmesine koşuyor; kablo dolap ardında gizli!
- **Yerleşim:** `KayitGeriSar` (4 sn önce kedi ütü kablosunun sarı etiketini düşürür!), `D2_UcluPriz` (`Kablo`, `dogru=2` sarı fiş), `YnCamasirMakinesi` (yanlış fiş köpük taşırır!), `oyuncakUtu` + küçük `havlu`.
- **Akış:** 1) `KayitGeriSar` ile sarı kablonun ütü olduğunu gör → 2) `Kablo` ile sarı fişi çek = `Basari`. **Kaza:** Yanlış fiş çamaşır makinesini taşırır. **Gizli (3★):** `oyuncakUtu → cocuk`.
- **İpucu:** 1) *"Kayıt bandını geri sarıp kedinin hangi renk etiketi düşürdüğünü izle."* 2) *"Üçlü prizde o renk fişi çek."*

#### Seviye 61 — Sim Sisinde Robot Süpürge (`D2_61_SimSupurge.json`)
- **Oda / Tema:** `EbeveynOdasi.prefab`, Şekil B (dar geçişli), `T13`.
- **Plan:** Makyaj masasından dökülen 4 parlak sim/pudra yığınına atlayıp "kar meleği" yapacak!
- **Yerleşim:** `YnRobotSupurge` (`supurge`), 4 renkli `YnKirinti` (pembe/altın sim), `Kedi`, `D2_LavantaKesesi` (süpürge üstünden geçince `KokuBulutu` yayar!), ayakkabı rafı (sert çarpınca gürültü).
- **Akış:** `RobotSupurge` sürüp 4 sim yığınını temizle → `Basari`. **Kaza:** Çocuğa çarpma veya süre dolması (sim fırtınası). **Gizli (3★):** Süpürgeyi `lavantaKesesi` yanından geçir → lavanta `KokuBulutu` çıkar, çocuk yastığa uzanır!
- **İpucu:** `supurge`: *"Robot süpürgeye dokun, dar geçitten sürüp 4 sim yığınını süpür!"*

#### Seviye 62 — Bonus! Balkon Baloncuk Partisi (`D2_62_BalkonBonus.json`) · **ALTIN BONUS #2**
- **Oda / Tema / Özel:** `Balkon.prefab`, Şekil A, `T10`, `ozel = Bonus` (+1 Bedava İpucu + Çift Konfeti!).
- **Plan:** Saksıdaki laleleri koparıp buket yapacak — 3 neşeli yoldan biri yeter!
- **Yerleşim:** `YnSacKurutma` + `D2_RuzgarCani` (`hava`), `YnHortum` + `D2_SismeHavuz` (`su`), `D2_ElPompasi` + sönük `BahceTopu` (`Pompa`), tuzak lale hedefi (`AkisHedefi(su=true, tuzak=true)`).
- **Akış (Herhangi biri = `Basari`):** `ruzgarCani caldi` **VEYA** `havuz doldu` **VEYA** `top sisirildi`. **Kaza:** Hortumu lalelere tutmak / topu patlatmak.
- **İpucu:** *"Saç kurutma, hortum ya da pompa: üç yoldan biriyle çocuğu oyala!"*

#### Seviye 63 — Duş Buharı & Yan Oda Alarmı (`D2_63_DusAlarm.json`)
- **Oda / Tema:** `Banyo.prefab` + `D2_YanOda` (Ebeveyn komodin köşesi `KAM 2`), `T13`, `kamera2Adi = "EBEVEYN · KAM 2"`.
- **Plan:** Banyoda şampuanları küvete boşaltıp köpük dağı yapacak!
- **Yerleşim:** `KAM 1` (Banyo): `D2_BuharliCam` (`BuharSil` → müzik saat açısı `180°` görünür), `B2_SuVanasi` (bedelli). `KAM 2` (Ebeveyn): akıllı saat hoparlör (`PopUpTetik(Kadran, hedefAci=180)` — yanlış açı babanın iş alarmını çalar!).
- **Akış:** 1) `KAM 1`'de buharı silip müzik simgesi açısını gör → 2) `KAM 2`'de `Kadran` ile müzik alarmını kur → neşeli şarkı çalar, çocuk yan odaya dansa koşar = `Basari`. **Kaza:** Yanlış kadran iş alarmı çalar → şampuan fışkırır. **Bedelli:** `suVanasi kapali`.
- **İpucu:** 1) *"Buharlı aynayı silip müzik simgesini gör."* 2) *"KAM 2'ye geçip akıllı saati o simgeye çevir."*

#### Seviye 64F — Bölüm 8 Finali · Fırtına Öncesi Balkon (`D2_64_FirtinaFinal.json`)
- **Oda / Tema:** `Balkon.prefab`, Şekil B, `T15` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) İpteki çarşafı yelken yapacak → 2) Saksı kulesine tırmanacak → 3) Açık kamp çadırına hortum tutacak!
- **Yerleşim:** Asılı çarşaf + düğüm (`YnMakas`, `Kes`), `D2_ElPompasi` + `D2_SismeMinder`, `D2_KampCadir` (`Fermuar`), `YnSebil` + `YnBardak` (`Dolum` gizli).
- **Akış:** 1) `Kes` ile çarşafı sepete indir → 2) `Pompa` ile şişme minderi şişirip saksı yolunu kes → 3) `Fermuar` ile çadır kapısını kapat = `Basari`. **Kaza:** Çarşaf kediye dolanır / çadır su dolar. **Gizli (3★):** `Dolum` ile limonata doldurup çocuğa ver!
- **İpucu:** 1) Makasla çarşaf ipini kes · 2) Pompayla şişme minderi şişir · 3) Kamp çadırının fermuarını kapat.

---

### Paket 4 · Bölüm 9 — Çatı Katı Hazinesi (Seviye 65–72)

#### Seviye 65 — Lavanta mı, Parfüm mü? (`D2_65_LavantaParfum.json`)
- **Oda / Tema:** `EbeveynOdasi.prefab`, Şekil A, `T13`.
- **Plan:** `Durum.sanilan = baloncuk` — balonda baloncuk görünür ama yaklaşınca `D2_ParfumSisesi`ne döner!
- **Yerleşim:** `D2_ParfumSisesi`, `D2_MakyajCantasi` (`Fermuar`, `icYuva` kabul `parfum`), gardırop çekmecesinde `D2_LavantaKesesi`, `D2_MasaVantilator` (`KokuBulutu`), komodinde gerçek `BaloncukSisesi` (gizli).
- **Akış:** 1) `lavantaKesesi → ventilatorOnu` + vantilatörü aç (`kokuCekti`) → 2) `parfum`ü çantaya koyup `Fermuar` ile kapat = `Basari`. **Kaza:** Parfüm açık kalırsa sıkar, kedi hapşırarak kaçar. **Gizli (3★):** Gerçek `BaloncukSisesi → cocuk`.
- **İpucu:** *"Lavanta kesesini vantilatörün önüne koy, parfümü de çantaya koyup fermuarla!"*

#### Seviye 66 — Çatı Penceresindeki İpucu (`D2_66_CatiGramofon.json`)
- **Oda / Tema:** `CatiGaraj.prefab`, Şekil A, `T12`.
- **Plan:** Antika gramofonun kolunu kıracak; kilit anahtarı kayıp!
- **Yerleşim:** `D2_BuharliCam` (çatı penceresinde kedi izi), `KayitGeriSar` (kedi anahtarı 3 eski şapka kutusundan ortadakine düşürür!), gramofon (`Kilit`), pilli oyuncak piyano + `Pil` (gizli).
- **Akış:** 1) Pencereyi `BuharSil` ile sil → 2) `KayitGeriSar` ile doğru şapka kutusunu açıp anahtarı al → 3) Gramofonu kilitle = `Basari`. **Kaza:** Gramofon çalışırsa plak fırıldak gibi uçar. **Gizli (3★):** Piyanoya pil takıp ver.
- **İpucu:** *"Çatı penceresini sil, kaydı geri sarıp şapka kutusundan anahtarı al ve gramofonu kilitle."*

#### Seviye 67 — Garaj Önü Yıkama (`D2_67_GarajYikama.json`)
- **Oda / Tema:** `Bahce.prefab`, Şekil C (ön bahçe), `T10`.
- **Plan:** Yeni yıkanmış bisiklete çamurlu süngerle resim yapacak; bahçe hortumu delik!
- **Yerleşim:** Delik hortum eki (`YnKoliBandi`, `PopUpModu.Bant`, `olayEsya=hortumEki`, `olayYer=bantlandi`), `YnHortum` (`onKosul` bantlandıysa su tam hedefe gider, değilse oyuncak kutusunu ıslatır!), çamurlu oyuncak kamyon (`AkisHedefi(su)`), temiz su kovası + sünger (gizli).
- **Akış:** 1) `Bant` ile hortum deliğini onar → 2) `Hortum` ile çamurlu kamyonu yıka → çocuk temiz kamyona koşar = `Basari`. **Kaza:** Bantlamadan su açmak / çocuğa su tutmak. **Gizli (3★):** Süngeri temiz kovada yıkayıp çocuğa ver.
- **İpucu:** 1) *"Önce koli bandıyla hortumdaki deliği bantla."* 2) *"Sonra hortumla çamurlu oyuncak kamyonu yıka."*

#### Seviye 68 — Ayaklı Vantilatör & Çizimler (`D2_68_VantilatorFis.json`)
- **Oda / Tema:** `Salon.prefab`, Şekil B, `T14`.
- **Plan:** Masada annenin önemli çizimleri var; çocuk ayaklı vantilatörü son hıza çevirmeye gidiyor!
- **Yerleşim:** Kontrol kutusu vidalı `D2_UcluPriz` (önce `Vida` ile kapağı sökülür → ardından `Kablo` açılır, `dogru=0` vantilatör, yanlış: salon lambası!), `SigortaKutusu` (bedelli).
- **Akış:** 1) `Vida` ile priz kutusu kapağını aç → 2) `Kablo` ile vantilatör kablosunu çek = `Basari`. **Kaza:** Kâğıt fırtınası / yanlış fişte ışık kesilir. **Bedelli:** `salter kapali` (`karartir`).
- **İpucu:** 1) *"Vantilatör priz kutusunun vidasını sök."* 2) *"Vantilatöre giden kabloyu takip edip fişini çek."*

#### Seviye 69 — Fındık Ezmesi Saklambacı (`D2_69_FindikEzmesi.json`)
- **Oda / Tema:** `Mutfak.prefab` (Kiler D), `T11` (`tur = Zincirleme`).
- **Plan:** Fındık ezmesi kavanozunu 3 rafta arıyor (`SaklaAra`); bulamazsa kiler musluğunu açıp şelale yapacak!
- **Yerleşim:** `MtfKavanoz` (`ezme`), `YnKoliBandi` (`Bant`), `CamasirSepeti` (`saklanma`), `B2_SuVanasi` (`Vana`), kuru üzüm kasesi (`kuruUzum`, gizli).
- **Akış:** 1) `ezme`yi `Bant` ile bantla ve `CamasirSepeti`ne sakla (çocuk 3 yeri arar, bulamaz) → 2) Musluğa dönünce `Vana` ile kapat = `Basari`. **Kaza:** Bantlamadan açıkta bırakmak (her yer çikolata!). **Gizli (3★):** `kuruUzum → cocuk`.
- **İpucu:** 1) *"Kavanozu bantlayıp çamaşır sepetine sakla."* 2) *"Kiler su vanasını çevirip kapat."*

#### Seviye 70 — Ters Gün: Babaya Tamir Hediyesi (`D2_70_TamirHediye.json`) · **TERS GÜN #2**
- **Oda / Tema / Özel:** `CatiGaraj.prefab`, Şekil A, `T12`, `ozel = TersGun`.
- **Plan (İyilik):** Babanın eski ahşap uçağını tamir edip hediye çantasına koymak istiyor ama kanat vidası gevşek!
- **Yerleşim:** Gevşek kanatlı ahşap uçak (`Vida` sıkma modu `vidaSikildi`), hediye çantası (`Fermuar`), tebrik kartı (`TahtaCiz` gülen surat), tuzak `YnKoliBandi` (kanada bant yapıştırırsa yamulur), eski pilot şapkası (gizli).
- **Akış:** 1) `Vida` ile uçak kanadını sık → 2) Çocuğa ver → 3) Hediye çantasını `Fermuar` ile kapatıp karta gülen surat çiz (`TahtaCiz`) = `Basari`. **Gizli (3★):** Pilot şapkasını ver.
- **İpucu:** 1) *"Tornavidayla uçağın gevşek vidasını sık."* 2) *"Uçağı çocuğa ver, çantanın fermuarını kapat ve karta gülen surat çiz."*

#### Seviye 71 — Çatı Merdiveni Çıngırağı (`D2_71_CatiMerdiven.json`)
- **Oda / Tema:** `Koridor.prefab` + `D2_YanOda` (Çatı kapağı `KAM 2`), `T15`, `kamera2Adi = "ÇATI · KAM 2"`.
- **Plan:** Koridorda (`KAM 1`) açık çatı merdivenine tırmanacak; sürgü kilidi yukarıda (`KAM 2`)!
- **Yerleşim:** `KAM 1`: merdiven dibi, `Kedi`, portmantoda zilli kapı süsü (`zilSus`, gizli). `KAM 2`: çatı kapağı sürgüsü (`surgu`, `DokunEsya`), kurmalı oyuncak tren + peluş top (alternatif yol), tuzak boya kovası (`boyaKovasi`, dokununca devrilir!).
- **Akış:** `KAM 2`'ye geç → `surgu`yu kapat (merdiven kapanır) **VEYA** treni çalıştırıp aşağı peluş topu yuvarla = `Basari`. **Kaza:** Boya kovasını devirmek. **Gizli (3★):** `KAM 1`'de zilli süsü sallayıp kediyi merdiven dibine çek.
- **İpucu:** *"KAM 2 ile çatıya geç ve çatı kapağının sürgüsünü kapat!"*

#### Seviye 72F — Bölüm 9 Finali · Hazine Sandığı Firarı (`D2_72_HazineFinal.json`)
- **Oda / Tema:** `CatiGaraj.prefab`, Şekil B, `T12` (`tur = Zincirleme`).
- **Plan (3 Plan):** 1) Hazine oku antika vitrine gidiyor → 2) Pikap kablosu → 3) Sandıktan mindersiz atlayış!
- **Yerleşim:** `D2_KaraTahta` (`TahtaCiz`), `D2_UcluPriz` (`Kablo`), `D2_ElPompasi` + `D2_SismeMinder` (`Pompa`), eski teleskop (gizli — pencereye çevrilir).
- **Akış:** 1) `TahtaCiz` oku oyuncak sandığına çevir → 2) `Kablo` pikap fişini çek → 3) `Pompa` şişme minderi şişir = `Basari`. **Gizli (3★):** Teleskobu pencereye çevirip çocuğa göster.
- **İpucu:** 1) Tahtadaki oku sandığa çevir · 2) Pikabın fişini çek · 3) Şişme minderi şişir.

---

### Paket 5 · Bölüm 10 — Büyük Gece Operasyonu (Seviye 73–80 · `gece = true`)

#### Seviye 73 — Anne-Baba Uyuyor! (`D2_73_GeceEbeveyn.json`)
- **Oda / Tema:** `EbeveynOdasi.prefab`, Şekil A, `T16`, `gece = true`.
- **Plan:** Yatakta `YnUyuyanBaba` (`GurultuBari`, `gurultululer={"ordek","anahtarlik"}`); çocuk yerdeki gıcırtılı ördek ve metal anahtarlığa basacak!
- **Yerleşim:** Bez oyuncak çantası (`Fermuar`, `sessizMod=true`), yumuşak `KoltukMinderi`, `B5_GicirtiliOrdek`, `Anahtar` (anahtarlık), komodinde ninni lambası (gizli).
- **Akış:** Minderle yalıtarak oyuncakları bez çantaya koy + `Fermuar`ı **yavaşça** çekip kapat = `Basari`. **Kaza:** Gürültü barı 100 (`baba uyandi`). **Gizli (3★):** Ninni lambasını yak.
- **İpucu:** *"Minderi çantanın yanına çek, oyuncakları içine koyup fermuarı yavaşça kapat!"*

#### Seviye 74 — Yıldızlı Balkon Feneri (`D2_74_YildizBalkon.json`)
- **Oda / Tema:** `Balkon.prefab`, Şekil A, `T16`, `gece = true` + `KaranlikOda`.
- **Plan:** Elektrik kesik; karanlıkta ışıklı süs balonuna uzanmak için tabureye tırmanıyor!
- **Yerleşim:** `Sv8Fener` + `Pil`, karanlıkta gizli `YnMakas` (`Kes`), ışıklı `BalonluSepet`, fosforlu yıldızlı yastık (gizli).
- **Akış:** Feneri yakıp karanlık balkonda makası bul → `Kes` ile ışıklı balon kurdelesini kes → balon yükselip balkonu aydınlatır = `Basari`. **Kaza:** Tabureye varırsa saksı devrilir. **Gizli (3★):** Fosforlu yastığı bulup ver.
- **İpucu:** *"Feneri yakıp karanlıkta makası bul, ışıklı balonun kurdelesini kes."*

#### Seviye 75 — Gece Tarçın Kokusu (`D2_75_TarcinSutu.json`)
- **Oda / Tema:** `Mutfak.prefab`, Şekil B, `T16`, `gece = true`.
- **Plan:** Gece yarısı buzdolabındaki çikolatalı pastaya sinsi sinsi sokuluyor!
- **Yerleşim:** `YnTermos` (`Dolum`, tarçınlı sıcak süt), `YnKupa`, `D2_MasaVantilator` (`KokuBulutu`, `iyiKaynaklar={"kupa"}`), `YnKoliBandi` + `MtfElma` (gizli).
- **Akış:** 1) `Dolum` ile kupaya sıcak tarçınlı süt doldur → 2) `kupa → ventilatorOnu` + vantilatörü aç (`kokuCekti`) → çocuk kupayı alıp esner = `Basari`. **Kaza:** Süt taşması / pasta yakalanması. **Gizli (3★):** Buzdolabını `Bant` ile bantla + `elma → cocuk`.
- **İpucu:** *"Kupaya taşırmadan sıcak süt doldur, vantilatörün önüne koyup koku yay."*

#### Seviye 76 — Gece Patlamış Mısır Paniği! (`D2_76_GeceMisir.json`) · **ÖZEL MOD**
- **Oda / Tema / Özel:** `Salon.prefab`, Şekil A, `T16`, `gece = true`, **`anneSure = 22f`**.
- **Plan:** Gece yarısı çizgi film açıp patlamış mısır dökmüş; **Anne 22 sn'de salonda!**
- **Yerleşim:** Açık `Televizyon` + `Kumanda`, 4 mısır kırıntısı (`YnKirinti`), `YnRobotSupurge`, `Kedi`, battaniye (`Ortu`, `hedef = "cocuk"`), `KosulBirlestir` (TV kapalı + süpürge temizledi + battaniye örtüldü).
- **Akış:** 3 iş bitince çocuk kanepede melek gibi uyur = `Basari`. **Kaza:** Anne görür / süpürge çarpar. **Gizli (3★):** Kaptan Kedi!
- **İpucu:** *"Kumandayla TV'yi kapat, robot süpürgeyle mısırları çek ve battaniyeyi çocuğa ört!"*

#### Seviye 77 — Gece Çamaşır & Kablo (`D2_77_GeceCamasir.json`)
- **Oda / Tema:** `Banyo.prefab` (Bölmeli Kiler ↔ Banyo `KAM 1↔2`), `T16`, `gece = true`.
- **Plan:** Gece kilerde (`KAM 1`) çamaşır ve kurutma makinesini çalıştırıp evi uyandıracak; priz yan banyoda (`KAM 2`)!
- **Yerleşim:** `KAM 1`: `YnCamasirMakinesi` (`Kadran`), kurutucu. `KAM 2`: `D2_UcluPriz` (`Kablo`, kurutucu vs gece lambası!), `SigortaKutusu` (bedelli).
- **Akış:** 1) `KAM 1`'de kapak kapat + `Kadran` kilitle → 2) `KAM 2`'de `Kablo` ile kurutucu fişini çek = `Basari`. **Kaza:** Spor ayakkabılar *GÜM-GÜM!* / gece lambası çekilirse karanlık korkusu. **Bedelli:** Ana şalter (`karartir`).
- **İpucu:** 1) *"Makineyi kapatıp kadranı kilitle."* 2) *"KAM 2'ye geçip kurutma makinesinin fişini çek."*

#### Seviye 78 — Gece Buharı & Sessiz Fırça (`D2_78_GeceBuhar.json`)
- **Oda / Tema:** `Banyo.prefab`, Şekil D, `T16`, `gece = true`.
- **Plan:** Duvar ardında baba uyuyor (`GurultuBari`); çocuk diş macunuyla aynaya canavar çizecek!
- **Yerleşim:** `D2_BuharliCam` (`BuharSil`), `YnUyuyanBaba` (`GurultuBari`), yumuşak `BahceHavlu`, diş macunu, yıldızlı yumuşak diş fırçası (`yildizFirca`), yıldız projektörü (gizli).
- **Akış:** 1) Aynayı `BuharSil` ile sessizce silip dolap kilidini gör → 2) Macunu yumuşak havlu üstüne sessizce indir + `yildizFirca → cocuk` = `Basari`. **Kaza:** Metal bardak düşerse baba uyanır; macun sıkılırsa köpük canavar. **Gizli (3★):** Yıldız projektörünü aç.
- **İpucu:** *"Buharlı aynayı sil, macunu gürültü yapmadan havlu üstüne indir ve yıldızlı fırçayı ver."*

#### Seviye 79 — Karanlık Çatıdaki Fişler (`D2_79_KaranlikCati.json`)
- **Oda / Tema:** `CatiGaraj.prefab`, Şekil B, `T16`, `gece = true` + `KaranlikOda`.
- **Plan:** Elektrik kesik; karanlıkta disko/parti ışıklarının düğmesine tırmanıyor!
- **Yerleşim:** `Sv8Fener` + `Pil`, karanlıkta `D2_Tornavida` (`Vida`), vidalı `D2_UcluPriz` (`Kablo`: parti ışığı vs gece lambası), fosforlu yıldız küresi (gizli).
- **Akış:** 1) Fenerle tornavidayı bul → 2) `Vida` ile priz kutusunu aç → 3) `Kablo` ile parti fişini çıkar = `Basari`. **Kaza:** Disko ışığı tüm evi uyandırır. **Gizli (3★):** Fosforlu yıldız küresini bulup ver.
- **İpucu:** *"Fenerle tornavidayı bul, priz kutusunun vidasını aç ve parti ışığının fişini çek."*

#### Seviye 80F — DÜNYA 2 BÜYÜK FİNALİ · Gece Yarısı Büyük Kaçış! (`D2_80_BuyukFinal.json`)
- **Oda / Tema:** `EbeveynOdasi.prefab` + `D2_YanOda` (Balkon `KAM 2`), `T16`, `gece = true`, `tur = Zincirleme`.
- **Plan (3 Aşamalı Destansı Final):** Baba koltukta uyukluyor (`GurultuBari`!). 1) Açık valizden pelerin alacak → 2) Balkona (`KAM 2`) kaçacak ama kapı anahtarı kayıp → 3) Yatağa dönüp zıplayacak!
- **Yerleşim:** `KAM 1` (Ebeveyn): `YnUyuyanBaba` (`GurultuBari`), `D2_TatilValizi` (`Fermuar`, `sessizMod=true`), `KayitGeriSar` (kedi balkon anahtarını terliğe düşürür), `D2_ElPompasi` + `D2_SismeMinder`, `D2_LavantaKesesi` + `D2_MasaVantilator` (`KokuBulutu`), tek `Pil` + projeksiyon duvar saati (gizli!), `FinalKutlama`. `KAM 2` (Balkon): `D2_BuharliCam` (`BuharSil`) + balkon kilit mandalı.
- **Akış:**
  1. **`"valiz"`:** Valizi `Fermuar` ile sessizce kapat (`GurultuBari` dolmadan!) → `"balkon"`.
  2. **`"balkon"`:** `KayitGeriSar` ile anahtarı bul → `KAM 2`'de camı `BuharSil` ile sil ve kapıyı kilitle → `"yatak"`.
  3. **`"yatak"`:** `Pompa` ile şişme minderi şişir + `KokuBulutu` lavanta aç → çocuk yumuşacık mindere esneyip gömülür → **`FinalKutlama`** = **Başarı!**
- **Gizli (3★):** 3. adımda tek pili projeksiyon saatine takıp `9`'a getir → tavanda galaksi açılır, baba da çocuk da gülümseyerek uyur!
- **İpucu:** 1) Valizi sessizce fermuarla · 2) Kaydı geri sarıp anahtarı bul, KAM 2'de balkonu kilitle · 3) Şişme yastığı şişir ve lavanta kokusunu aç.

---

## 7. Dünya 2 Meta Ev Odaları — `EvIcerik.cs` Spesifikasyonu

[EvIcerik.cs](file:///c:/Users/User/Desktop/development/MischiefAtHome/Assets/_Oyun/Kod/Editor/EvIcerik.cs) içindeki mevcut boş `CocukOdasi.asset` ve `YatakOdasi.asset` kabukları doldurulur (her 20 seviyeye 1 oda, ~50★ bütçe):

### Oda 3 (Seviye 41–60): Çocuk Odası (`CocukOdasi.asset` — 14×14 kesik köşe, Toplam 49★)
| kimlik | adTr | Prefab Yolu (`Assets/_Oyun/Prefablar/`) | Fiyat | `EvYuzey` | Çapa / Üstüne |
|---|---|---|---|---|---|
| `yatak` | Tek kişilik yatak | `Mobilya/Yatak` | 8★ | Zemin | **Çapa**, Üst: Evet |
| `kule` | Kedi kulesi | `Mobilya/KediKulesi` | 6★ | Zemin | Üst: Evet |
| `sandik` | Oyuncak sandığı | `Mobilya/B5_OyuncakSandigi` | 6★ | Zemin | Üst: Evet |
| `kitaplik` | Kitaplık | `Mobilya/Kitaplik` | 6★ | Zemin | — |
| `hali` | Oval halı | `Mobilya/OvalHali` | 4★ | Zemin | Üst: Evet |
| `komodin` | Komodin | `Mobilya/KucukDolap` | 4★ | Zemin | Üst: Evet |
| `lamba` | Masa lambası | `Esya/MasaLambasi` | 4★ | Üst | — |
| `tablo` | Küçük tablo | `Mobilya/KucukTablo` | 3★ | Duvar | — |
| `ayi` | Oyuncak ayı | `Oyuncak/Ayi` | 2★ | Zemin \| Üst | — |
| `araba` | Kurmalı araba | `Oyuncak/KurmaliAraba` | 2★ | Zemin \| Üst | — |
| `muzik` | Müzik kutusu | `Oyuncak/MuzikKutusu` | 2★ | Üst | — |
| `karkuresi` | Kar küresi | `Oyuncak/MtfKarKuresi` | 2★ | Üst | — |

### Oda 4 (Seviye 61–80): Ebeveyn Odası (`YatakOdasi.asset` — 18×12 girintili, Toplam 51★)
| kimlik | adTr | Prefab Yolu (`Assets/_Oyun/Prefablar/`) | Fiyat | `EvYuzey` | Çapa / Üstüne |
|---|---|---|---|---|---|
| `ciftyatak` | Çift kişilik yatak | `Mobilya/D2_CiftYatak` | 8★ | Zemin | **Çapa**, Üst: Evet |
| `gardirop` | Gardırop | `Mobilya/Gardirop` | 8★ | Zemin | — |
| `makyaj` | Makyaj masası | `Mobilya/D2_MakyajMasasi` | 6★ | Zemin | Üst: Evet |
| `sifonyer` | Çekmeceli dolap | `Mobilya/CekmeceliDolap` | 6★ | Zemin | Üst: Evet |
| `hali` | Halı | `Mobilya/OvalHali` | 4★ | Zemin | Üst: Evet |
| `lamba` | Ayaklı lamba | `Mobilya/Lamba` | 4★ | Zemin | — |
| `puf` | Şişme puf | `Esya/D2_SismeMinder` | 4★ | Zemin | — |
| `tablo` | Tablo | `Mobilya/Tablo` | 3★ | Duvar | — |
| `valiz` | Tatil valizi | `Esya/D2_TatilValizi` | 2★ | Zemin | — |
| `lavanta` | Lavanta saksısı | `Mobilya/Sv8Saksi` | 2★ | Zemin \| Üst | — |
| `projektor` | Gece lambası | `Esya/MasaLambasi` | 2★ | Üst | — |
| `vazo` | Vazo | `Esya/Vazo` | 2★ | Üst | — |

---

## 8. Paket Bazlı Üretim ve Doğrulama Runbook'u (Uygulayıcı Yapay Zekâ İçin)

Her 8'lik paket (`41–48`, `49–56`, `57–64`, `65–72`, `73–80`) aşağıdaki sırayla tamamlanır ve **her paket sonunda 1 temiz yerel Git commit** atılır:

1. **Blender Modelleri & Onay:** O pakette ilk kez gereken etkileşimli eşyalar `Araclar/Blender/esya/esya_modelle.py` ile üretilir (`blender -b -P Araclar/Blender/esya/esya_modelle.py -- Assets/_Oyun/Modeller/Esya <Adlar>`), `Secim_Onizleme/` görseli kullanıcıya gösterilip onaylanır.
2. **Mekanik & Oda Prefabları:** Gereken C# bileşenleri (`Assets/_Oyun/Kod/Dunya/Mekanik/`), pastel manzaralar (`sus_ciz.py` / `bahce_ciz.py`), yeni oda/eşya prefabları (`SahneKurucu.Dunya2.cs`), `IlgiEtiketleri.cs` ve 3B sesler eklenir.
3. **JSON Üretimi & İçe Aktarma:** 8 seviyenin JSON dosyası `Assets/_Oyun/SeviyeMetinleri/D2_<No>_<Ad>.json` olarak yazılır → Unity'de `SeviyeMetni.Iceri(...)` ile `.asset` üretilir ve `BolumListesi.asset` dizisine sırayla bağlanır.
4. **11 Dil Güncellemesi:**
   - `python -I Araclar/Dil/dil_cikar.py`
   - `python -I Araclar/Dil/ceviri_paket.py cikar <dil> <klasor>` → çeviriler hazırlanır → `ceviri_paket.py aktar <dil> <json>` (11 dil: `tr, en, de, fr, es, pt-BR, id, ru, ja, ko, zh-Hans`; İngilizcede çocuk *"the kid"*).
   - Rusça/Japonca/Korece/Çince yeni karakter eklendiyse Unity'de **`Yaramaz/Dil yazı tiplerini üret`**.
5. **Otomatik Doğrulama:**
   - Editör veri denetimi: **`Yaramaz/Seviye denetimi`** (`Loglar/SeviyeDenetimi.txt` → **0 HATA**).
   - Play modunda `SeviyeTest.Ac(no)` + çözüm simülasyonu (`Koy`, `Dokun`, `ITestCozum`) ile her 8 seviyede hem ana çözüm hem en az 1 kaza hem gizli/bedelli yol doğrulanır; `Kontrol/` ekran görüntüleri kontrol edilir.
6. **GDD & Kütüphane Güncellemesi + Git Commit:** Yeni eklenen ölçekler `GDD.md` ölçek tablosuna, öğrenilen test dersleri `Tasarim/Yaramazlik_Kutuphanesi.md`'ye eklenir ve yerel `git commit` atılır.
