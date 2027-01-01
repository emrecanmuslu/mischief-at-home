using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): ipucu.
    public partial class BolumYoneticisi
    {
        // ---------------- ipucu ----------------
        /// Bir kademe ipucu verir; verilemezse (son kademe ya da oyun yok) false.
        /// Son verilen ipucunun başlangıcı (eşya) ve bitişi (gideceği yer): OyunAkisi ipucu turu kamerası.
        public Vector3? IpucuBas, IpucuSon;

        public bool IpucuVer()
        {
            // durum geçişinin boşluğunda (adım yapıldı, çocuk tepki veriyor / verilen eşyayı almaya yürüyor; sıradaki durum sonra
            // kurulur) ipucu SIRADAKİ durumun adımını gösterir (S60 bulgusu, 2026-12-29: fiş çekilince ipucu "olayları bekle" diyordu,
            // oysa sıradaki adım arabayı çocuğa vermekti). Sıradaki durum bilinmiyorsa "bekle" yazısı, hak düşmez.
            var d0 = IpucuDurumu;
            if (!aktif || d0 == null) { IpucuYazisi = aktif ? BeklemeYazisi() : null; return false; }
            // adım listesi (2026-12-13): tamamlanmamış ilk adım; adım değişince kademe baştan
            var adimlar = Adimlar(d0);
            int n = SiradakiAdim(adimlar);
            // bütün adımlar yapıldı (2026-12-26 kullanıcı bildirimi: pasta dolaptayken ipucu yine "pastayı dolaba sakla" diyordu):
            // yapılmış adım yeniden gösterilmez; çocuğun gelmesi/araması/tetik beklenir → "bekle" yazısı, parlama yok, hak düşmez
            if (n < 0) { IpucuKapat(); ipucuKademe = 0; ipucuAdim = -1; IpucuYazisi = BeklemeYazisi(); return false; }
            if (n != ipucuAdim) { IpucuKapat(); ipucuKademe = 0; ipucuAdim = n; }
            var yz = adimlar[n].yazi;
            IpucuYazisi = yz != null && !string.IsNullOrEmpty(yz.turkce) ? yz.ToString() : null;
            // aynı adımın parlaması sürüyorsa yeniden verilmez; söndüyse (adım yapılıp geri alındı, erken eşya) yeniden tam gösterilir
            if (ipucuKademe >= 3 && vurgulu.Count > 0) return false;
            var esya = IpucuEsyasi(adimlar[n].esya);
            // eşya kapalı bir çekmecede / dolapta / kutudaysa önce onun kapağı parlar
            if (esya is SurukleEsya se && Kabi(se) is Etkilesimli kap) esya = kap;
            var yer = Etkilesimli.Bul(adimlar[n].yer);
            // adımın eşyası da yeri de yoksa (S85 bulgusu, 2027-01-01: kule dengelenince çocuk kanepeye yürüyor, oyuncunun yapacağı
            // bir şey yok; ipucu genel "parlayan eşyayı götür" yazısına düşüyordu) → "bekle" yazısı, parlama yok, hak düşmez
            if (esya == null && yer == null) { IpucuKapat(); if (IpucuYazisi == null) IpucuYazisi = BeklemeYazisi(); return false; }
            // tek basışta tam ipucu (2026-12-13 telefon testi: kademeli ipucu anlaşılmıyordu, her basış hak yiyor sanılıyordu):
            // eşya + gideceği yer parlar, aralarında noktalı yol akar. Adım değişince sıradaki adım yine tek basışta, ücretsiz.
            ipucuKademe = 3; ipucuKullanildi = true;
            cocuk.BalonSalla();
            if (esya != null) Parlat(esya);
            // genel yer (yer/alçak yüzey) bütün odayı kaplar: ipucu yolu odanın ortasına değil, çocuğun önüne (gideceği yöne) akar
            // ve çocuk koştukça onu izler (Revize 6, "çocuğun önüne/yoluna koy" adımları)
            yolCocukOnu = yer is Yuva gy && gy.serbest && (adimlar[n].yer == "yer" || adimlar[n].yer == "alcak") && cocuk != null && durum != null && !string.IsNullOrEmpty(durum.hedef);
            if (yer != null && !yolCocukOnu) Parlat(yer);
            // aynı kimlikli yüzeyler (odanın tezgâhı + bölümün çekmeceli tezgâhı, Revize 6): ipucu hepsini gösterir, biri seçilmez
            if (yer is Yuva yy && !yolCocukOnu) foreach (var o in Yuva.Hepsi) if (o != yy && o != null && o.isActiveAndEnabled && o.kimlik == yy.kimlik) Parlat(o);
            if (esya != null && yer != null) YolGoster(esya.transform.position + Vector3.up * 0.4f, yolCocukOnu ? CocukOnu() : yer.transform.position + Vector3.up * 0.15f);
            // ipucu turu (2026-12-31): kamera önce başlangıcı (eşya), sonra bitişi (gideceği yer) gösterir
            IpucuBas = esya != null ? esya.transform.position : (Vector3?)null;
            IpucuSon = yer != null ? (yolCocukOnu ? CocukOnu() : yer.transform.position) : (Vector3?)null;
            return true;
        }

        /// Gösterilecek adım, her basışta dünya durumuna bakılarak (erken adım, karar 1, 2026-12-20): yapılmış en ileri adımdan sonraki
        /// ilk yapılmamış adım; ilerisi yapılmışsa geri alınan önceki adım (ör. kapanan kapak) önce atlanır, ilerisi bitince o gösterilir
        /// (geri alınan yerleştirme yeniden ipucu olur). Hepsi yapılmışsa -1 (2026-12-26: yapılmış adım asla yeniden gösterilmez → bekle).
        int SiradakiAdim(IpucuAdim[] adimlar)
        {
            int son = -1;
            var tamam = new bool[adimlar.Length];
            for (int i = 0; i < adimlar.Length; i++) if (tamam[i] = AdimTamam(adimlar[i])) son = i;
            for (int i = son + 1; i < adimlar.Length; i++) if (!tamam[i]) return i;
            for (int i = 0; i < adimlar.Length; i++) if (!tamam[i]) return i;
            return -1;
        }

        /// Bütün adımlar yapılmışken ipucu yazısı: durumun kendi bekleme yazısı (adım listesinin yanında ipucuYazisi), arama
        /// durumunda "sakladın, bekle", öbürlerinde genel "bekle".
        string BeklemeYazisi()
        {
            var d = IpucuDurumu;
            if (d != null && d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 && d.ipucuYazisi != null && !string.IsNullOrEmpty(d.ipucuYazisi.turkce))
                return d.ipucuYazisi.ToString();
            if (d != null && d.arama != null && d.arama.Length > 0)
                return Dil.T("ipucu.bekleAra", "Güzel sakladın! Şimdi bekle: bakalım bulabilecek mi?");
            return Dil.T("ipucu.bekle", "Gereken her şeyi yaptın! Şimdi bekle ve olanları izle.");
        }

        /// Test/denetim için: ipucunun şu an göstereceği adımın sırası (-1: hepsi yapılmış, bekle; -2: oyun yok ya da adım yok).
        public int IpucuSiradakiIndeks()
        {
            var d0 = IpucuDurumu;
            if (!aktif || d0 == null) return -2;
            var a = Adimlar(d0);
            return a.Length == 0 ? -2 : SiradakiAdim(a);
        }

        /// Bu eşya şu anki durumun beklenen eşyası mı (ipucu adımlarında ya da kaza dışı bir geçişte adı geçiyor). Küçük hedefe
        /// dokunma önceliği için (Revize 6); yalnız basış anında çağrılır.
        public bool BeklenenEsya(string kimlik)
        {
            var d0 = IpucuDurumu;
            if (!aktif || d0 == null || string.IsNullOrEmpty(kimlik)) return false;
            foreach (var a in Adimlar(d0)) if (Iceriyor(a.esya, kimlik)) return true;
            foreach (var g in d0.gecisler) if (g.sonuc != Sonuc.Kaza && Iceriyor(g.esya, kimlik)) return true;
            return false;
        }
        static bool Iceriyor(string liste, string k)
        {
            if (string.IsNullOrEmpty(liste)) return false;
            return ListedeVar(liste, k);
        }

        /// Bu durumda nesneye dokunmanın beklenen sonucu (kaza dışı geçişin durumu); yoksa null.
        /// İpucunun baktığı durum: şimdiki durum; geçiş boşluğunda (tepki, verilen eşyayı alma yürüyüşü) sıradaki durum.
        Durum IpucuDurumu => durum ?? (aktif ? gecisDurumu : null);
        /// Geçiş boşluğunda kurulacak durum (Uygula koyar, DurumaGir siler).
        Durum gecisDurumu;

        string BeklenenDurum(string esya)
        {
            var d0 = IpucuDurumu;
            if (d0 == null) return null;
            foreach (var g in d0.gecisler)
                // gizli geçiş (ör. S55/S76 süpürge → kaptanKedi) ipucunun beklediği sonuç değildir (D2-6, A3b)
                if (g.olay == OlayTuru.Dokunuldu && g.sonuc != Sonuc.Kaza && !g.gizli && g.esya == esya && !string.IsNullOrEmpty(g.yer)) return g.yer;
            return null;
        }

        static IpucuAdim[] Adimlar(Durum d)
        {
            if (d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0) return d.ipucuAdimlari;
            // tek adımlı ipucu: dizi bir kez kurulur (sürüklerken her kare soruluyordu; paket 2)
            var t = d.tekAdim;
            if (t == null || t[0].esya != d.ipucuEsya || t[0].yer != d.ipucuYer || t[0].yazi != d.ipucuYazisi)
                d.tekAdim = t = new[] { new IpucuAdim(d.ipucuEsya, d.ipucuYer, d.ipucuYazisi) };
            return t;
        }

        /// Son verilen ipucunun yazısı (seviyeye özel; yoksa null → genel yazı).
        public string IpucuYazisi { get; private set; }

        /// Adım yapıldı mı: eşya (ya da seçeneklerinden biri) o yerde, yuva dolu ya da yer bir kilitse açık.
        public bool AdimTamam(IpucuAdim a)
        {
            // dokunma adımı (2026-12-15): kapak/kutu açıldıysa ya da alet çalıştıysa yapılmış sayılır; sonraki adım parlar
            // (Seviye 39: kutu açılınca şalter; Seviye 17: yemlikten sonra bölme)
            if (string.IsNullOrEmpty(a.yer))
            {
                if (string.IsNullOrEmpty(a.esya)) return false;
                foreach (var alt in a.esya.Split('|'))
                {
                    if (!sonDurum.TryGetValue(alt, out var ds)) continue;
                    // bu durumun geçişi bu nesnenin belli bir durumunu bekliyorsa ona bakılır (TV açıldıysa tamam, kapatıldıysa değil)
                    var bek = BeklenenDurum(alt);
                    if (bek != null) { if (ds == bek) return true; continue; }
                    // nişan aleti (hortum, saç kurutma; TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 27): aleti bir kez çalıştırmak
                    // ("calisti") adımı bitirmez; adım, aletin bu durumda sonucu beklenen hedeflerinin hepsi vurulunca biter. Eskiden hortuma
                    // basınca adım bitmiş sayılıyor, top daldan düşünce ipucu "bekle" diyordu; çamurdaki topa su tutmak kalmıştı.
                    if (Etkilesimli.Bul(alt) is AkisKonisi ak && AletHedefleri(ak, out bool kalan)) { if (!kalan) return true; continue; }
                    // kapanınca saklayan kap (sandık, dolap: kapaliYer dolu) için adım "kapat"tır; öbürleri için "aç/çalıştır"
                    if (Etkilesimli.Bul(alt) is Acilir ac && !string.IsNullOrEmpty(ac.kapaliYer)) { if (ds == "kapali") return true; continue; }
                    if (ds == "acik" || ds == "calisti" || ds == "acildi" || ds == "izlendi" || ds == "temizledi") return true;
                    if (ds != "kapali" && KaliciDurum(ds)) return true; // Dünya 2/3: sisirildi, yuzdu, frekansTuttu...
                }
                return false;
            }
            if (sonDurum.TryGetValue(a.yer, out var st) && st == "acildi") return true;
            var yuva = Etkilesimli.Bul(a.yer) as Yuva;
            if (string.IsNullOrEmpty(a.esya)) return yuva != null && yuva.dolu != null;
            foreach (var alt in a.esya.Split('|'))
            {
                if (sonYer.TryGetValue(alt, out var y) && y == a.yer) return true;
                if (yuva != null && yuva.dolu != null && yuva.dolu.kimlik == alt) return true;
            }
            return false;
        }

        /// Nişan aletinin bu durumda sonucu beklenen hedefleri (olay eşyası kaza dışı bir geçişte geçen, tuzak olmayan, aletin türüne
        /// uyan AkisHedefi). Varsa true; kalan: aralarında henüz vurulmamış (zincirde sırası gelmemiş dahil) hedef var mı.
        bool AletHedefleri(AkisKonisi ak, out bool kalan)
        {
            kalan = false; bool var_ = false;
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (h == null || h.tuzak || !(ak.suModu ? h.su : h.hava)) continue;
                var k = string.IsNullOrEmpty(h.olayEsya) ? h.name : h.olayEsya;
                bool ilgili = false;
                var d0 = IpucuDurumu; if (d0 == null) continue;
                foreach (var g in d0.gecisler) if (g.sonuc != Sonuc.Kaza && !string.IsNullOrEmpty(g.esya) && ListedeVar(g.esya, k)) { ilgili = true; break; }
                if (!ilgili) continue;
                var_ = true; if (!h.bitti) kalan = true;
            }
            return var_;
        }

        /// Sıradaki (tamamlanmamış ilk) ipucu adımının dünyadaki yeri: önce eşya, yoksa gideceği yer (Dünya 2 KAM 1↔KAM 2 dürtüsü,
        /// 2026-12-19). Seyrek çağrılır (saniyede bir).
        public Vector3? SiradakiAdimHedefi()
        {
            var d0 = IpucuDurumu;
            if (!aktif || d0 == null) return null;
            var adimlar = Adimlar(d0);
            if (adimlar.Length == 0) return null;
            int i = SiradakiAdim(adimlar);
            if (i < 0) return null;
            var e = IpucuEsyasi(adimlar[i].esya);
            if (e is SurukleEsya se && se.Tutuluyor) e = null; // eşya zaten elde: gideceği yer önemli
            if (e == null) e = Etkilesimli.Bul(adimlar[i].yer);
            return e != null ? e.transform.position : (Vector3?)null;
        }

        /// İpucu eşyası: seçeneklerden henüz bir yere konmamış ilki; açılmış kutuysa içinden yerine konmamış ilki.
        Etkilesimli IpucuEsyasi(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            Etkilesimli esya = null;
            foreach (var alt in ad.Split('|'))
            {
                var e = Etkilesimli.Bul(alt); if (e == null) continue;
                if (esya == null) esya = e;
                if (!sonYer.ContainsKey(alt)) { esya = e; break; }
            }
            if (esya is DokunEsya dk && dk.Bitti && dk.icindekiler != null)
                foreach (var k in dk.icindekiler)
                    if (Etkilesimli.Bul(k) is SurukleEsya ic && ic.Suruklenebilir) { esya = ic; break; }
            return esya;
        }

        /// Eşyayı saklayan kapalı kap (çekmece, dolap kapağı, kapaklı kutu); yoksa null. Yalnız ipucu anında (seyrek).
        Etkilesimli Kabi(SurukleEsya e)
        {
            if (!e.kilitli) return null;
            foreach (var a in bolumKok.GetComponentsInChildren<Acilir>()) if (a.Iceriyor(e)) return a;
            foreach (var d in bolumKok.GetComponentsInChildren<DokunEsya>())
                if (!d.acik && d.icindekiler != null && System.Array.IndexOf(d.icindekiler, e.kimlik) >= 0) return d;
            return null;
        }

        /// Gösterilen ipucu adımı yapıldıysa parlamalar söner (bir sonraki basışta sıradaki adım gelir).
        void IpucuAdimiBittiMi()
        {
            var d0 = IpucuDurumu;
            if (vurgulu.Count == 0 || d0 == null || ipucuAdim < 0) return;
            var a = Adimlar(d0);
            if (ipucuAdim < a.Length && AdimTamam(a[ipucuAdim])) IpucuKapat();
        }

        public int IpucuKademesi => ipucuKademe;
        /// Bu seviyenin önceki denemelerinde (Baştan / Tekrar) ipucu kullanıldı mı: OyunAkisi ayarlar, Kur() silmez (denetim 2026-12-14).
        [System.NonSerialized] public bool oncekiIpucu;
        public bool IpucuKullanildi => ipucuKullanildi || oncekiIpucu;
        public bool Aktif => aktif;
        /// Şu anki durumun kimliği (yoksa null); mekanikler doğru anda açılmak için bakar (YuzSilme).
        public string DurumKimlik => durum != null ? durum.kimlik : null;

        /// Şu anki durumda bu nesnenin bu tepkisi (ör. tepecik "bulundu") gizli olmayan bir geçişi tetikler mi (asıl yol).
        public bool AsilGecis(string esya, string yer)
        {
            if (durum == null) return false;
            foreach (var g in durum.gecisler) if (g.olay == OlayTuru.Dokunuldu && !g.gizli && g.esya == esya && g.yer == yer) return true;
            return false;
        }

        void Parlat(Etkilesimli e) { if (vurgulu.Contains(e)) return; e.Vurgu(true); vurgulu.Add(e); }

        void IpucuKapat()
        {
            foreach (var e in vurgulu) if (e != null) e.Vurgu(false);
            vurgulu.Clear();
            yolTw.Stop(); yolCocukOnu = false;
            foreach (var n in yolNoktalari) if (n != null) n.gameObject.SetActive(false);
        }

        void YolGoster(Vector3 a, Vector3 b)
        {
            yolA = a; yolB = b;
            for (int i = 0; i < yolNoktalari.Length; i++)
            {
                if (yolNoktalari[i] == null)
                {
                    var g = new GameObject("IpucuNoktasi", typeof(MeshFilter), typeof(MeshRenderer));
                    g.transform.SetParent(transform, false);
                    var k = g.AddComponent<Kutu3B>(); k.boyut = Vector3.one * 0.13f; k.kose = 0.5f; k.malzeme = Kutu3B.Malzeme.Plastik;
                    k.renk = new Color(1f, 0.84f, 0.42f); k.Kur();
                    UstteCizim.Ekle(g.transform, new Color(1f, 0.84f, 0.42f, 0.6f)); // çocuğun/mobilyanın arkasında da görünür (Revize 6)
                    yolNoktalari[i] = g.transform;
                }
                yolNoktalari[i].gameObject.SetActive(true);
            }
            yolTw.Stop();
            yolTw = Tween.Custom(this, 0f, 1f, 1.3f, (t, v) => t.YolGuncelle(v), Ease.Linear, -1, useUnscaledTime: true); // ipucu turunda zaman dururken de akar
        }

        bool yolCocukOnu;
        /// Çocuğun ~0,8 m önü, hedefine giden yönde (yerde): "önüne koy" ipucunun bittiği yer.
        Vector3 CocukOnu()
        {
            var c = cocuk.transform.position; var h = Etkilesimli.Bul(durum != null ? durum.hedef : null);
            var yon = h != null ? h.transform.position - c : cocuk.transform.forward; yon.y = 0f;
            if (yon.sqrMagnitude < 0.01f) yon = cocuk.transform.forward;
            float uz = h != null ? Mathf.Min(0.8f, new Vector2(h.transform.position.x - c.x, h.transform.position.z - c.z).magnitude * 0.6f) : 0.8f;
            return c + yon.normalized * Mathf.Max(0.35f, uz) + Vector3.up * 0.05f;
        }

        void YolGuncelle(float faz)
        {
            if (yolCocukOnu && cocuk != null && durum != null) yolB = CocukOnu();
            var tepe = (yolA + yolB) * 0.5f + Vector3.up * (0.8f + Vector3.Distance(yolA, yolB) * 0.25f);
            int n = yolNoktalari.Length;
            for (int i = 0; i < n; i++)
            {
                float s = Mathf.Repeat((float)i / n + faz, 1f); // noktalar yol boyunca kayar
                var p = Vector3.Lerp(Vector3.Lerp(yolA, tepe, s), Vector3.Lerp(tepe, yolB, s), s);
                var t = yolNoktalari[i]; t.position = p;
                t.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.2f, s);
            }
        }
    }
}
