using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): ağır çekim, izleme, adımlar.
    public partial class BolumYoneticisi
    {
        // ---------------- ağır çekim (kullanıcı kararı 2026-12-13: ani donma yerine 20 sn ağır çekim) ----------------
        // Çocuk hedefe yaklaşınca ~0,8 sn'de ağır çekime girer ve kalan yolu 20 sn'de alır; son 5 sn ekrandaki sayaç rozetinde geri sayım.
        // Dünya (fizik, hayvanlar, oyuncunun eli) normal akar; yalnız çocuk yavaşlar. Sonuç doğuran hamle (doğru ya da yanlış yer)
        // gelince çözülür; çocuk yetişirse durumun kazası olur. Sonucu olmayan eşyaları oynatmak ağır çekimi bozmaz.
        bool izle, agirAktif, duraklat; Durum izlenen; Vector3 izNokta; float izMesafe;
        float bekleSure, kalanSaniye; int sonSayi; Tween efektTw; SurukleEsya bekleyen;

        void AgirIzle(Durum d, Vector3 nokta)
        {
            izle = true; agirAktif = false; duraklat = false;
            izlenen = d; izNokta = nokta;
            // 2026-12-15 (kullanıcı): çocuk hedefin dibinde başlasa da hemen ağır çekime girmez; yolun en az yarısını normal yürür
            var f0 = cocuk.transform.position - nokta; f0.y = 0f;
            izMesafe = Mathf.Min(d.agirCekimMesafe, Mathf.Max(0.8f, f0.magnitude * 0.5f));
        }

        void Update()
        {
            if (gecitVar) GecitGuncelle(); // iki oda geçidi (A3b)
            if (ekSureBekliyor) return; // "+10 sn" teklifi açık
            if (anneAktif) AnneGuncelle();
            if (dusenHedef != null) DusenYokla();
            if (!izle) return;
            if (!aktif || durum != izlenen) { AgirBitir(); return; }
            if (!agirAktif)
            {
                var f = cocuk.transform.position - izNokta; f.y = 0;
                if (f.magnitude > izMesafe) return;
                // iki oda: çocuk hedefin odasına girmeden (geçitte ya da öbür odadayken) ağır çekim başlamaz; düz çizgi uzaklığı duvarın
                // ardından da kısa çıkar, oyuncu yavaşlayan çocuğu görmeden süre akardı
                if (gecitVar && (cocukGizli || OdaNo(cocuk.transform.position) != OdaNo(izNokta))) return;
                AgirBasla();
                // öğretim (Seviye 1): oyuncu ilk sürüklemesini yapana dek ağır çekim neredeyse donar, sayaç akmaz. Mobil test 2
                // (2026-12-21): eskiden çocuk yarı yolda durup boşta bekliyor, sürükleyince yeniden koşup sonra ağır çekime giriyordu
                // ("yarıda neden bekliyor?"). Şimdi bekleme ağır çekimin içinde: koşu pozunda donar, el öğreticisi gösterir.
                if (OgretimBekliyor && agirAktif) { ogretimDurdu = true; cocuk.Yavasla(OgretimOlcek, 0.8f); }
                return;
            }
            if (ogretimDurdu) { KadrajDisi(); return; } // öğretim beklerken sayaç akmaz
            // ağır çekim sayacı (oyun zamanıyla: duraklatınca durur); son 5 sn balonda geri sayım
            kalanSaniye -= Time.deltaTime;
            int n = Mathf.CeilToInt(kalanSaniye);
            if (n != sonSayi && n > 0 && n <= 5) { sonSayi = n; cocuk.GeriSayim(n); Ses.Cal(Ses.Tur.GeriSayim, 0.8f, n <= 1 ? 1.2f : 1f); }
            if (kalanSaniye <= 0f) { SureDoldu(); return; }
            KadrajDisi();
            HayvanIzle();
            if (!duraklat) return;
            bekleSure -= Time.unscaledDeltaTime;
            if (bekleSure <= 0f || bekleyen == null || !bekleyen.Yerlesiyor) Duruldu();
        }

        /// Ağır çekimde hedef bir hayvansa ve hayvan yer değiştirdiyse (2026-12-15, Seviye 2: kedi yumağa koşar) çocuk ona döner ve
        /// yeni yerine yürür; kalan yolu yine kalan sürede alır (sayaç değişmez).
        float hayvanYoklama;
        void HayvanIzle()
        {
            if ((hayvanYoklama -= Time.unscaledDeltaTime) > 0f) return;
            hayvanYoklama = 0.4f;
            var d = izlenen; var h = Etkilesimli.Bul(d.hedef);
            if (h == null || !h.TryGetComponent<Hayvan>(out _)) return;
            var yeni = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            var f = yeni - izNokta; f.y = 0f;
            if (f.sqrMagnitude < 0.45f * 0.45f) return;
            izNokta = yeni;
            cocuk.Yuru(yeni, d.sure, d.kosar, d.hizCarpani).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                cocuk.Uzan(h.transform.position);
                Vardi(d);
            });
            // kedi yer değiştirdi: kedi ağır çekimden çıkar, çocuk onu normale yakın hızda, yürüyerek izler (kayma yok)
            Hayvan.HepsiYavasla(1f, 0.3f);
            cocuk.Yavasla(Mathf.Clamp(cocuk.KalanSure / Mathf.Max(0.5f, kalanSaniye), 0.6f, 1f), 0f);
        }

        /// Ağır çekim bitti, çocuk yetişti: bekleyen yanlış yerin ya da durumun kendi kazası oynar.
        void SureDoldu()
        {
            // "+10 sn" (2026-12-16): çocuk hedefin dibinde, kolları uzanmış donakalır; kabul edilirse 10 sn daha ağır çekim
            if (string.IsNullOrEmpty(bekleyenKaza) && EkSureSor(() =>
                {
                    kalanSaniye = EkSure; sonSayi = -1;
                    cocuk.Yavasla(Mathf.Clamp(cocuk.KalanSure / EkSure, 0.0005f, 1f), 0f); // kalan yol tam 10 sn sürsün (alt sınır 0,02 yolu 5 sn'de bitiriyordu)
                }, SureDolduDevam)) return;
            SureDolduDevam();
        }

        void SureDolduDevam()
        {
            var d = izlenen;
            var k = !string.IsNullOrEmpty(bekleyenKaza) ? bekleyenKaza : d.sureDolunca;
            AgirBitir(hemen: true);
            if (aktif && durum == d && !string.IsNullOrEmpty(k)) KazaYap(k);
        }

        void AgirBasla()
        {
            // yanlış yere konan eşyanın kazası bekliyorsa donma olmaz: çocuk eşyaya ulaştı, kaza olur
            if (!string.IsNullOrEmpty(bekleyenKaza) && !bekleyenBekler) { var k = bekleyenKaza; izle = false; HemenKaza(k); return; }
            agirAktif = true;
            // ağır çekim (kullanıcı kararı 2026-12-13): çocuk ~0,8 sn'de yavaşlar, kalan yolu 'agirCekim' saniyede alır; yetişirse kaza
            // Dünya 1 (+%20, 2026-12-22): durumun başından ağır çekimin sonuna kadarki toplamın payı kadar uzun ağır çekim
            kalanSaniye = izlenen.agirCekim + sureUzatma * (Mathf.Max(0f, Time.time - durumBas) + izlenen.agirCekim); sonSayi = -1;
            // yanıltıcı balon (sistem 14): yaklaşınca sandığı şey asıl şeye döner
            if (izlenen.sanilan != null)
            {
                cocuk.SimgeDegis(izlenen.niyetSimge, izlenen.niyetRenk);
                // balon yok (2026-12-21): asıl hedef üstteki görev kartında belirir
                if (izlenen.planYazisi != null && !string.IsNullOrEmpty(izlenen.planYazisi.turkce)) PlanDegisti?.Invoke(izlenen.planYazisi.ToString(), izlenen.niyetSimge);
            }
            float olcek = Mathf.Clamp((cocuk.KalanSure - 0.3f) / Mathf.Max(1f, kalanSaniye - 0.8f), 0.02f, 1f);
            cocuk.Yavasla(olcek, 0.8f);
            Hayvan.HepsiYavasla(Hayvan.AgirOlcek, 0.8f); // kedi de ağır çekimde (2026-12-15)
            // kollar yalnız kırılacak bir şeye uzanırken öne açılır (priz, kedi: eller serbest)
            if (Etkilesimli.Bul(izlenen.hedef) is SurukleEsya hs && hs.kirilgan) cocuk.KollariUzat(true);
            Efekt(1f);
            Ses.Cal(Ses.Tur.AgirCekim, 0.9f);
        }

        /// Bırakılan eşya bu durumun bir sonucunu doğurabilir mi (hedefin kendisi ya da bir geçişin eşyası)?
        bool Ilgili(SurukleEsya e)
        {
            if (izlenen == null || e == null) return false;
            if (e.kimlik == izlenen.hedef) return true;
            foreach (var g in izlenen.gecisler)
                if (string.IsNullOrEmpty(g.esya) || g.esya == e.kimlik) return true;
            return false;
        }

        /// Donmadayken ilgili eşya bırakıldı: duruluncaya dek beklenir (sonuç doğarsa geçiş zaten uygulanır).
        void EsyaBirakildi(SurukleEsya e)
        {
            if (!agirAktif || !Ilgili(e)) return;
            bekleyen = e; bekleSure = 1.2f; duraklat = true;
        }

        /// Bırakılan eşya durdu ve bir sonuç doğurmadı: donma sürer.
        void Duruldu() { duraklat = false; bekleyen = null; }

        /// Yanlış hamlenin kazası hemen: çocuk çözülür, balonu sallanır; hayvan oyuncağa koşacak kadar beklenir, sonra kaza.
        /// Bu arada yeni hamle sayılmaz (durum boşalır, eşyalar kilitlenir).
        void HemenKaza(string k)
        {
            AgirBitir(); IpucuKapat(); Kilitle();
            durum = null;
            cocuk.Dur(); cocuk.BalonSalla();
            Tween.Delay(this, 0.9f, t => { if (t.aktif) t.KazaYap(k); });
        }

        /// Çocuk ekranda değilse ekranın üstünde kalan süre ve yön oku (kamera kendiliğinden dönmez, 2026-12-15).
        void KadrajDisi()
        {
            var k = Mekanik.Kamera; if (k == null) return;
            var v = k.WorldToViewportPoint(cocuk.transform.position + Vector3.up * 0.6f);
            bool gorunur = v.z > 0f && v.x > 0.04f && v.x < 0.96f && v.y > 0.04f && v.y < 0.96f;
            float yon = v.z > 0f ? v.x - 0.5f : 0.5f - v.x;
            // balon yok (2026-12-21): çocuk ekrandayken de son 5 sn sayaç rozette görünür (oksuz)
            KadrajDisiSayac.Guncelle(gorunur, kalanSaniye, yon, gorunur && kalanSaniye <= 5f);
        }

        /// Süre cezası (D3-7 dedektör, kullanıcı kararı 2026-12-22: yanlış tepecik açmak süreden düşer). Anne sayacı varsa ondan;
        /// ağır çekimdeyse ağır çekim sayacından (çocuk kalan yolu yeni sürede alır); çocuk henüz ağır çekime girmediyse ceza
        /// bekletilir, sıradaki ağır çekim başlayınca düşülür (bölüm biterse düşer). Sayaçta en az 1 sn kalır: ceza tek başına
        /// kaza doğurmaz. sahip: bekleyen cezanın eş yordamını taşıyan bölüm nesnesi (bölüm yeniden kurulunca onunla silinir, ceza
        /// sonraki denemeye taşınmaz). Dönüş: ceza sayıldı mı (bölüm oynanmıyorsa false).
        public bool SureCezasi(float sn, MonoBehaviour sahip)
        {
            if (!aktif || sn <= 0f) return false;
            if (anneAktif) { anneKalan = Kalan(anneKalan); anneSon = -1; return true; }
            if (agirAktif) { AgirDus(0.3f, 0.3f); return true; }
            if (sahip == null || !sahip.isActiveAndEnabled) return false;
            sahip.StartCoroutine(Bekle());
            return true;

            float Kalan(float k) => Mathf.Max(Mathf.Min(k, 1f), k - sn);
            void AgirDus(float pay, float rampa)
            {
                kalanSaniye = Kalan(kalanSaniye);
                if (!ogretimDurdu) cocuk.Yavasla(Mathf.Clamp((cocuk.KalanSure - 0.3f) / Mathf.Max(pay + 0.2f, kalanSaniye - pay), 0.0005f, 1f), rampa);
            }
            System.Collections.IEnumerator Bekle()
            {
                while (aktif && !agirAktif) yield return null;
                if (aktif && agirAktif) AgirDus(0.8f, 0.8f); // AgirBasla'nın oranıyla aynı (0,8 sn'de yavaşlar)
            }
        }

        void AgirBitir(bool hemen = false)
        {
            KadrajDisiSayac.Gizle();
            if (!izle && !agirAktif) return;
            if (agirAktif) { cocuk.Yavasla(1f, hemen ? 0f : 0.25f); cocuk.GeriSayim(0); Hayvan.HepsiYavasla(1f, hemen ? 0f : 0.25f); }
            izle = agirAktif = duraklat = false; izlenen = null; bekleyen = null;
            Efekt(0f, hemen);
        }

        void Efekt(float agirlik, bool hemen = false)
        {
            if (agirCekimEfekti == null) return;
            efektTw.Stop();
            if (hemen) { agirCekimEfekti.weight = agirlik; return; }
            efektTw = Tween.Custom(this, agirCekimEfekti.weight, agirlik, 0.3f, (t, w) => t.agirCekimEfekti.weight = w, useUnscaledTime: true);
        }

        void OlayGeldi(Olay o)
        {
            if (!aktif) return;
            Hatirla(o);
            DusenKonuldu(o);
            if (OgretimBekliyor && o.tur == OlayTuru.Alindi) OgretimBit();
            IpucuAdimiBittiMi();
            if (durum != null)
            {
                foreach (var g in durum.gecisler)
                {
                    if (g.olay != o.tur || !Uyar(g.esya, o.esya) || !Uyar(g.yer, o.yer)) continue;
                    if (g.erken) { Erken(durum); return; }
                    if (g.sonuc == Sonuc.Kaza && (g.olay == OlayTuru.Konuldu || g.olay == OlayTuru.Dokunuldu))
                    {
                        // yanlış yer / yanlış dokunuş: kaza hemen değil; oyuncu düzeltebilir, düzeltmezse çocuk varınca / sayaç bitince olur
                        // öğretim seviyelerinde (g.bekler, 2026-12-15) ağır çekimde de beklenir: balon sallanır, eşya geri alınabilir
                        if (g.hemen || (agirAktif && !g.bekler)) { HemenKaza(g.kaza); return; } // donmadaysa ya da 'hemen' ise sonuç hemen oynar
                        bekleyenKaza = g.kaza; bekleyenEsya = o.esya; bekleyenBekler = g.bekler;
                        cocuk.BalonSalla();
                        if (o.tur == OlayTuru.Konuldu) HedefYerDegisti(o);
                        return;
                    }
                    Uygula(g); return;
                }
                // düzeltti: eşyayı geri aldı ya da aynı nesneye yeniden dokunup eski haline getirdi
                if (o.esya == bekleyenEsya && (o.tur == OlayTuru.Alindi || o.tur == OlayTuru.Dokunuldu)) bekleyenKaza = bekleyenEsya = null;
                if (o.tur == OlayTuru.Konuldu) HedefYerDegisti(o);
            }
            if (o.tur == OlayTuru.Kirildi) Kirildi(o.esya);
        }

        /// Çocuğun hedefi başka yere kondu: ağır çekim öncesiyse çocuk yeni yerine yönelir (donmadayken bekler).
        void HedefYerDegisti(Olay o)
        {
            if (durum == null || o.esya != durum.hedef || agirAktif) return;
            var h = Etkilesimli.Bul(durum.hedef);
            if (h != null && cocuk.Yuruyor) Yola(durum, h);
        }

        /// Kırılma: çözümle ilgili eşya (hedef ya da bir geçişin eşyası) kırılırsa kaza; ilgisizse yalnız hasar (Temiz ev yıldızı gider).
        void Kirildi(string esya)
        {
            bool ilgili = durum != null && (esya == durum.hedef || System.Array.Exists(durum.gecisler, g => g.esya == esya));
            if (ilgili && Veri.KazaBul("kirildi") != null) { KazaYap("kirildi"); return; }
            HasarSayisi++;
            HasarOldu?.Invoke(HasarSayisi);
        }

        /// Çözümle ilgisiz bir eşya kırıldı (toplam hasar sayısı).
        public event Action<int> HasarOldu;

        /// Çocuğa verilmek üzere bırakılan eşyaya tepkisi (telefon testi 3, 2026-12-14: almadığı eşyada da "Aldı!" yazıyordu):
        /// 1 = alır (bu durumda çocuğa verilmesinin bir sonucu var: başarı, sonraki plan, kaza, erken), -1 = istemez (fırlatır),
        /// 0 = tepkisiz (bölüm oynanmıyor ya da plan değişirken).
        public int CocukTepkisi(string esya)
        {
            if (!aktif || durum == null) return 0;
            foreach (var g in durum.gecisler)
                if (g.olay == OlayTuru.Konuldu && g.yer == "cocuk" && Uyar(g.esya, esya)) return 1;
            // ilgi etiketi (2026-12-14): isteğine uyan ama işe yaramayan eşyaya merakla bakar, reddetmez
            return IlgiEtiketleri.Uyar(esya, durum.istek) ? 2 : -1;
        }

        /// Bırakma önceliği (Revize 6, kullanıcı bulgusu 2026-12-20): bu durumda eşyanın bir YERE (yer, alçak yüzey, belli bir yuva)
        /// konması bekleniyor ve çocuğa verilmesi beklenmiyorsa true. Böyle eşya çocuğun gövdesinin üstünden/arkasından
        /// geçerken "Ver!" olmaz; parmağın gösterdiği yere iner (çocuk kameraya sırtı dönük koşarken "önüne koy").
        public bool YereKonmaliVerilmemeli(string esya)
        {
            if (!aktif || durum == null || string.IsNullOrEmpty(esya)) return false;
            bool yer = false;
            foreach (var g in durum.gecisler)
            {
                if (g.olay != OlayTuru.Konuldu || g.sonuc == Sonuc.Kaza || string.IsNullOrEmpty(g.yer) || !EsyaUyar(g.esya, esya)) continue;
                if (g.yer == "cocuk") return false; // vermek de anlamlı: eski davranış
                yer = true;
            }
            // ipucu adımı da sayılır (gölge lambasının önüne konan tavşan: geçiş lambanın kendisinde, eşya adımda geçer)
            foreach (var a in Adimlar(durum))
            {
                if (string.IsNullOrEmpty(a.yer) || !EsyaUyar(a.esya, esya)) continue;
                if (a.yer == "cocuk") return false;
                yer = true;
            }
            return yer;
        }

        /// Vermek de geçerliyken (Revize 6): parmak bu eşyanın beklenen belli bir yuvasının (kapı önü, lamba önü) üstündeyse
        /// true; o zaman "Ver!" açılmaz, eşya yuvaya iner. Çocuk yuvanın önünden geçse de hedef kazanır.
        public bool BeklenenYuvaIsinda(string esya, Ray r, float pay)
        {
            if (!aktif || durum == null || string.IsNullOrEmpty(esya)) return false;
            bool Isinda(string yer)
            {
                if (string.IsNullOrEmpty(yer) || yer == "cocuk" || yer == "yer" || yer == "alcak" || yer == "yuksek") return false;
                var y = Etkilesimli.Bul(yer); if (y == null || !y.isActiveAndEnabled) return false;
                var q = y.transform.position - r.origin; if (Vector3.Dot(q, r.direction) <= 0f) return false;
                return Vector3.Cross(r.direction, q).magnitude < pay;
            }
            foreach (var g in durum.gecisler)
                if (g.olay == OlayTuru.Konuldu && g.sonuc != Sonuc.Kaza && EsyaUyar(g.esya, esya) && Isinda(g.yer)) return true;
            foreach (var a in Adimlar(durum)) if (EsyaUyar(a.esya, esya) && Isinda(a.yer)) return true;
            return false;
        }

        static bool EsyaUyar(string beklenen, string gelen)
        {
            if (string.IsNullOrEmpty(beklenen)) return false; // "herhangi eşya" geçişi bırakma önceliğini değiştirmez
            return ListedeVar(beklenen, gelen);
        }

        /// "a|b|c" listesinde k var mı (Split'in sonucuyla aynı; dizi/metin tahsisi yok — sürüklerken her kare çağrılır, paket 2).
        static bool ListedeVar(string liste, string k)
        {
            if (liste == null || k == null) return false;
            int bas = 0, n = liste.Length, kl = k.Length;
            while (bas <= n)
            {
                int son = liste.IndexOf('|', bas); if (son < 0) son = n;
                if (son - bas == kl && string.CompareOrdinal(liste, bas, k, 0, kl) == 0) return true;
                bas = son + 1;
            }
            return false;
        }

        static bool Uyar(string beklenen, string gelen) => string.IsNullOrEmpty(beklenen) || beklenen == gelen;

        void Uygula(Gecis g)
        {
            if (g.gizli) gizli = true;
            if (g.sonuc == Sonuc.Basari) BasariYeriniKaydet(g);
            if (g.bitis != null && !string.IsNullOrEmpty(g.bitis.turkce)) BasariYazisi = g.bitis; // zincirde önceki adımın yolu da taşınır
            if (g.karartir) { Bedel = Karanlik = true; Karart(); }
            if (g.bedel) Bedel = true;
            if (g.karartir || g.bedel) { if (!string.IsNullOrEmpty(g.bedelEsya)) BedelEsya = g.bedelEsya; if (g.bedelSimge != null) BedelSimge = g.bedelSimge; }
            IpucuKapat();
            AgirBitir();
            switch (g.sonuc)
            {
                case Sonuc.SonrakiDurum:
                    {
                        // tepki (2026-12-14): hedefi elinden alındıysa somurtur (bazen kısacık ağlar), eline bir şey verildiyse heyecanlanır,
                        // başka engelde başını sallar; sonra yeni planına geçer
                        bool uzgun = durum != null && g.esya == durum.hedef && g.yer != "cocuk";
                        bool verildi = g.olay == OlayTuru.Konuldu && g.yer == "cocuk";
                        durum = null; // tepki süresince yeni hamle beklenmez
                        // yeni durumun kendi geçiş tepkisi varsa (2026-12-28, Seviye 54: kokuyu duyar duymaz koşar) "bozuldu" beklemesi yok
                        var yeni = Veri.DurumBul(g.sonraki);
                        gecisDurumu = yeni; // ipucu bu boşlukta sıradaki durumun adımını gösterir (S60, 2026-12-29)
                        if (yeni != null && !string.IsNullOrEmpty(yeni.gecisTepkisi) && !g.alir)
                        {
                            if (KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.CocuguKisaGoster();
                            DurumaGir(g.sonraki);
                            break;
                        }
                        cocuk.Bozuldu(uzgun, verildi);
                        // uzaktan etki (A3b, D3-20: 93, 100, 118, 120): oyuncu öbür odadaysa çocuğun tepkisi kısa süre gösterilir
                        if (KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.CocuguKisaGoster();
                        // takas (2026-12-14): verilen eşyayı gidip alır (elindekini bırakır), sonra yeni planına geçer
                        if (g.alir && verildi && Etkilesimli.Bul(g.esya) is SurukleEsya ver) { AlipDevam(ver, g.sonraki); break; }
                        Tween.Delay(this, 1.4f, t => { if (t.aktif) t.DurumaGir(g.sonraki); });
                        break;
                    }
                case Sonuc.Basari when g.alir && Etkilesimli.Bul(g.esya) is SurukleEsya al:
                    GidipAl(al, g.hareket);
                    break;
                case Sonuc.Basari when !string.IsNullOrEmpty(g.hareket):
                    // başarıda çocuğun eylemi (2026-12-28: ninni çalınca kıvrılıp uyur, minder şişince üstünde zıplar)
                    aktif = false; durum = null; Kilitle(); sonucSuruyor = true;
                    if (evKamerasi != null) evKamerasi.SonucOdak(true);
                    cocuk.BalonGizle();
                    EylemZinciri(g.hareket, cocuk.transform.position - cocuk.transform.forward, () => { cocuk.Sevin(); Tween.Delay(this, 1.4f, z => z.Kutlayip()); });
                    break;
                case Sonuc.Basari:
                    aktif = false; durum = null; Kilitle(); sonucSuruyor = true;
                    if (evKamerasi != null) evKamerasi.SonucOdak(true); // çocuk kadrajda: tepkisi görülsün
                    cocuk.Saskin();
                    cocuk.ElindekiniAt();
                    Tween.Delay(this, 0.9f, t => { t.cocuk.Sevin(); t.Kutlayip(); });
                    break;
                case Sonuc.Kaza:
                    KazaYap(g.kaza);
                    break;
            }
        }

        /// Takas: çocuk verilen eşyayı alır (eşya kilitlenir, oyuncu geri alamaz), elindekini bırakır; sonra yeni durum.
        void AlipDevam(SurukleEsya e, string sonraki)
        {
            e.kilitli = true;
            Tween.Delay(this, 0.9f, t =>
            {
                if (!t.aktif) return;
                t.cocuk.ElindekiniAt();
                var nokta = e.Yaklasma(t.cocuk.transform.position, e.yaricap + 0.2f);
                Sequence s = (new Vector2(nokta.x - t.cocuk.transform.position.x, nokta.z - t.cocuk.transform.position.z)).sqrMagnitude > 0.04f
                    ? t.cocuk.Yuru(nokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                s.ChainCallback(() => t.cocuk.Al(e, () =>
                {
                    if (e != null && e.kimlik == "sapka") t.cocuk.BasinaGiy(e.gameObject); // şapka elde kalmaz, başa giyilir (2026-12-16)
                    if (t.aktif) t.DurumaGir(sonraki);
                }, saril: false));
            });
        }

        /// Çocuk verilen eşyayı görür ("?"), çatalı bırakır, eşyaya koşar ve alır (büyükse kucaklar); başarı alınca gelir.
        /// Oyuncu artık eşyayı geri alamaz (verdi, vazgeçemez).
        void GidipAl(SurukleEsya e, string hareket = null)
        {
            aktif = false; durum = null; Kilitle(); sonucSuruyor = true;
            e.kilitli = true;
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            cocuk.Heyecanlan(); // sevdiği şey geldi
            cocuk.ilgiHedef = e.transform;
            Tween.Delay(this, 0.9f, t =>
            {
                t.cocuk.ElindekiniAt();
                t.cocuk.BalonGizle();
                var hedef = e.transform.position;
                // eşyanın önüne, kollarının yetişeceği yere durur (eşyanın yarıçapı + gövde payı)
                var nokta = e.Yaklasma(t.cocuk.transform.position, e.yaricap + 0.2f);
                Sequence s = (new Vector2(nokta.x - t.cocuk.transform.position.x, nokta.z - t.cocuk.transform.position.z)).sqrMagnitude > 0.04f
                    ? t.cocuk.Yuru(nokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                s.ChainCallback(() =>
                {
                    // alır (çömelir, uzanır, kavrar, kalkar); sonra kameraya döner (sarılma görülsün), kıkırdar; bitiş paneli biraz sonra
                    t.cocuk.Al(e, () =>
                    {
                        if (e.TryGetComponent<IVarisTepkisi>(out var at)) at.CocukVardi(); // alınca açılan eşya (hediye paketi, kargo kutusu)
                        var k = Camera.main;
                        // ortak eylem (2026-12-28): verilen hareket ya da eşyanın türü (gözlüğü takar, elmayı yer, kumandayla TV açar)
                        if (!string.IsNullOrEmpty(hareket))
                        {
                            t.EylemZinciri(hareket, k != null ? k.transform.position : t.cocuk.transform.position, () => { t.cocuk.Sevin(); Tween.Delay(t, 1.4f, z => z.Kutlayip()); });
                            return;
                        }
                        float hs = t.cocuk.HediyeEylemi(e);
                        if (hs > 0f) { Tween.Delay(t, hs, u => { u.cocuk.Sevin(); Tween.Delay(u, 1.4f, z => z.Kutlayip()); }); return; }
                        if (k != null) t.cocuk.BakDon(k.transform.position);
                        Tween.Delay(t, 0.35f, u => u.cocuk.Sevin()); // küçük eşyada sevinç, kucakta sarılıp kıkırdar
                        Tween.Delay(t, 1.6f, u => u.Kutlayip());
                    });
                });
            });
        }

        /// Öğretim bu girişte gösterilmez (seviye önceden bitirilmiş): çocuk beklemez.
        public void OgretimAtla() { if (OgretimBekliyor) OgretimBit(); }

        /// Öğretim bitti (oyuncu ilk kez bir eşyayı tuttu): el animasyonu kapanır; çocuk bekliyorsa yoluna döner, ağır çekim başlar.
        void OgretimBit()
        {
            OgretimBekliyor = false;
            OgretimBitti?.Invoke();
            if (!ogretimDurdu) return;
            ogretimDurdu = false;
            // donmuş ağır çekim çözülür: kalan yol yine kalan sürede alınır (AgirBasla'daki oran)
            if (agirAktif && izlenen != null)
                cocuk.Yavasla(Mathf.Clamp((cocuk.KalanSure - 0.3f) / Mathf.Max(1f, kalanSaniye - 0.8f), 0.02f, 1f), 0.5f);
        }

        /// Öğretimde ağır çekimin donma oranı: çocuk koşu pozunda neredeyse durur (dakikalarca beklese de hedefe varmaz).
        const float OgretimOlcek = 0.003f;

        /// Şu anki adımın yazılı ipucu (ipucu kullanılmış sayılmaz; takılınca kendiliğinden gösterilir, 2026-12-15). Yoksa null.
        public string IpucuMetni()
        {
            if (!aktif || durum == null) return null;
            var adimlar = Adimlar(durum);
            if (adimlar.Length == 0) return null;
            int n = SiradakiAdim(adimlar);
            if (n < 0) return BeklemeYazisi(); // hepsi yapılmış: bekle (yapılmış adım yeniden söylenmez)
            var yz = adimlar[n].yazi;
            return yz != null && !string.IsNullOrEmpty(yz.turkce) ? yz.ToString() : null;
        }
    }
}
