using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): kurulum, odanın durağan parçaları.
    public partial class BolumYoneticisi
    {
        // ---------------- kurulum ----------------
        /// Oda kabuğunun bu bölümde istenmeyen parçaları (mobil test 3, 2026-12-22): odaDurumu "gizle=Ad1,Ad2" ise oda içinde adı bu
        /// ön eklerden biriyle başlayan parçalar kapatılır (ör. Seviye 3 mutfağında baharat rafı: örtü artık duvarda kancada asılı).
        /// Oda şablonu öbür bölümlerde değişmez. Yalnız kurulumda bir kez.
        static void OdaParcaGizle(Transform oda, string durum) // oda ya da yerleşen eşya (adı öneklerden biriyle başlayan alt parçalar)
        {
            if (string.IsNullOrEmpty(durum) || !DurumMetni.Ayir(durum).TryGetValue("gizle", out var liste)) return;
            var onekler = DurumMetni.Liste(liste);
            foreach (var t in oda.GetComponentsInChildren<Transform>(true))
            {
                if (t == oda) continue;
                foreach (var o in onekler) if (o.Length > 0 && t.name.StartsWith(o, System.StringComparison.Ordinal)) { t.gameObject.SetActive(false); break; }
            }
        }

        public void Kur(BolumVerisi v)
        {
            Durdur();
            Temizle();
            // bırakılan bölüm paketlerinden kalan üretilmiş malzeme/ağ önbellekleri (performans paketi 2; örtü altında)
            Parca.OnbellekTemizle(); Saydamlastirici.OnbellekTemizle(); MeshUretici.Temizle();
            IsigiAc();
            // gece görüşü (Revize 4b, madde 1): kurulumun sonunda, yükleme örtüsü altında anında açılır (plan anından önce);
            // gece bölümünden gece bölümüne (kaza sonrası Yeniden dene) kapanıp açılmaz, renkli kare görünmez
            if (!v.gece) GeceGorusu.Kapat(true);
            Veri = v;
            // Dünya 1 (seviye 1-40): hedefe varma süresi +%20 (kullanıcı kararı 2026-12-22, mobil test 3)
            var bl = BolumListesi.Ornek; int sira = bl != null && bl.bolumler != null ? System.Array.IndexOf(bl.bolumler, v) : -1;
            sureUzatma = sira >= 0 && sira < 40 ? Dunya1SureUzatma : 0f;
            if (v.gece) GeceYap();
            if (evKamerasi != null)
            {
                evKamerasi.transform.position = v.kameraYeri;
                evKamerasi.duvarSiniri = v.odaSiniri; // bölüm başı kadrajı köşenin yakın duvarına bakmasın (mobil test 3, S11)
                if (v.kameraAdi != null && !string.IsNullOrEmpty(v.kameraAdi.turkce)) evKamerasi.kameraAdi = v.kameraAdi.ToString();
                if (kameraFiltresi != null) kameraFiltresi.AdAyarla(evKamerasi.kameraAdi);
            }
            // varlıklar Addressables'tan (Revize 4): akış önce BolumVarliklari.Hazirla ile yükler; hazır değilse burada eşzamanlı tamamlanır
            BolumVarliklari.Kurulu = v;
            var odaP = BolumVarliklari.Prefab(v, v.oda);
            GameObject odaG = odaP != null ? Instantiate(odaP, bolumKok) : null;
            if (odaG != null && !string.IsNullOrEmpty(v.odaDurumu)) foreach (var bd in odaG.GetComponentsInChildren<IBaslangicDurumu>()) bd.BaslangicDurumu(v.odaDurumu);
            if (odaG != null) OdaParcaGizle(odaG.transform, v.odaDurumu);
            if (odaG != null && v.caliBoyu < 0.999f) CaliKucult(odaG.transform, v.caliBoyu);
            var bolmeler = new List<Kutu3B>(); var yerlesenler = new List<GameObject>(); var yanOdalar = new List<Vector3>(); yanOdaNesneleri.Clear();
            foreach (var y in v.yerlesimler)
            {
                var pf = BolumVarliklari.Prefab(v, y.prefab);
                if (pf == null) continue;
                var g = Instantiate(pf, y.konum, Quaternion.Euler(0, y.aci, 0), bolumKok);
                if (pf.name.Contains("YanOda")) { yanOdalar.Add(y.konum); yanOdaNesneleri.Add(g); }
                yerlesenler.Add(g);
                // boyutlu yerleşim (Bölme): Kutu3B kökün ağı ve çarpıştırıcısı verilen boyda yeniden kurulur; oda temasının duvar rengini alır
                if (y.olcek != Vector3.zero && g.TryGetComponent<Kutu3B>(out var kb))
                {
                    kb.boyut = y.olcek; kb.Kur();
                    if (g.TryGetComponent<BoxCollider>(out var bc)) { bc.center = Vector3.zero; bc.size = y.olcek; }
                    bolmeler.Add(kb);
                }
                else if (y.olcek != Vector3.zero) Buyut(g, y.olcek); // küçük eşyanın görsel ölçeği (dış inceleme 2026-12-21: pil, elma, interkom…)
                if (!string.IsNullOrEmpty(y.kimlik) && g.TryGetComponent<Etkilesimli>(out var e)) e.KimlikAyarla(y.kimlik);
                if (y.renk.a > 0f && g.TryGetComponent<Kutu3B>(out var k)) k.RenkAyarla(new Color(y.renk.r, y.renk.g, y.renk.b, 1f));
                else if (y.renk.a > 0f) Boya(g, y.renk); // dokulu model (kanepe): ana rengi tonlanır (2026-12-15, Seviye 8 salonu 1'den ayrı)
                if (g.TryGetComponent<SurukleEsya>(out var se)) se.kilitli = y.kilitli;
                // "sabit" (2026-12-27, Seviye 37 buzdolabındaki pasta): hikâyenin parçası olan ama taşınmayan eşya; fizik uyur, yerinden oynamaz
                if (se != null && y.durum == "sabit") { se.sabit = true; if (se.Govde != null) se.Govde.isKinematic = true; }
                if (!string.IsNullOrEmpty(y.durum)) foreach (var bd in g.GetComponentsInChildren<IBaslangicDurumu>()) bd.BaslangicDurumu(y.durum);
                OdaParcaGizle(g.transform, y.durum); // "gizle=Su": suya gerek olmayan bölümde küvet boş (mobil test 3, 2026-12-22)
            }
            Etkilesimli.KayitOnar(bolumKok);
            HaliOturt(odaG, yerlesenler, v.odaSiniri); // birleştirmeden önce (oda halısı statik)
            if (odaG != null) { TemaUygula(odaG.transform, v.tema, bolmeler); DesenUygula(odaG.transform, v, bolmeler); OdaBirlestir(odaG); }
            foreach (var yg in yanOdaNesneleri) OdaBirlestir(yg); // yan oda kabuğu + seçili tema (A3b: temalarla parça sayısı arttı)
            BolmeSupurgeligi(bolmeler, v.tema);
            esyalar.Clear(); bolumKok.GetComponentsInChildren(esyalar);
            foreach (var e in esyalar) e.odaSiniri = v.odaSiniri;
            // KAM 2 yan oda kutusu (Dünya 2/3 iki oda deseni, 2026-12-19): içindeki eşyalar kendi kutusunda sürüklenir
            // (A3b: kutular OdaKutulari'nda; eşya KAM düğmesine sürüklenince öbür odanın kutusuna geçer)
            OdalariKur(v, yanOdalar);
            for (int i = 1; i < odaKutulari.Count; i++)
            {
                var ys = odaKutulari[i]; var k = yanOdalar[i - 1];
                foreach (var e in esyalar)
                {
                    var p = e.transform.position;
                    if (Mathf.Abs(p.x - k.x) <= 1.6f && Mathf.Abs(p.z - k.z) <= 1.6f) e.odaSiniri = ys;
                }
            }
            SermeleriSabitle(v);
            YolHaritasiKur(v, yanOdalar);
            Zemin.Kur(bolumKok, odaG); // ayak sesleri: halı / parke / fayans / çim bölgeleri (seviye başına bir kez)
            OrtamSesi.Kur(bolumKok, odaG, v.gece); // ortam: gündüz bahçe/balkon/veranda kuşları, plaj/veranda dalgaları (bölüm köküyle silinir)
            var basYer = BaslangicSec(v, out float basAci);
            cocuk.Yerles(basYer, basAci);
            GecitKur(v, odaG); // iki oda: çocuk kapıdan yan odaya yürüyebilir (A3b; başlangıç yeri seçildikten sonra)
            cocuk.Tut(BolumVarliklari.Prefab(v, v.cocukElinde));
            if (evKamerasi != null)
            {
                var ilk = v.DurumBul(v.ilkDurum); var h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
                var bas = basYer + Vector3.up * 0.6f;
                // ilk adımın aracı (oyuncunun ilk sürükleyeceği eşya; dış inceleme 2026-12-21): mümkünse o da ilk karede
                var arac = IlkArac(ilk, h);
                if (h != null && arac != null) evKamerasi.OdaklaArac(bas, GorselMerkez(h.transform), GorselMerkez(arac.transform), arac is AkisKonisi ak ? ak.IlkHedef() : null);
                else if (h != null) evKamerasi.Odakla(bas, GorselMerkez(h.transform)); // uzun eşyada (kitaplık) pivot tabanda: görünen gövdenin ortası
                else if (arac != null) evKamerasi.OdaklaArac(bas, v.kameraOdak != Vector3.zero ? v.kameraOdak : bas, GorselMerkez(arac.transform)); // hedefsiz bölüm (Seviye 15 deliller)
                else if (v.kameraOdak != Vector3.zero) evKamerasi.Odakla(bas, v.kameraOdak);
                else evKamerasi.Odakla(bas);
                cocuk.ilgiHedef = h != null ? h.transform : null; // bölüm başında gözü yaramazlığının hedefinde
                evKamerasi.takip = cocuk; evKamerasi.SonucOdak(false); evKamerasi.BaslangicTakipKapat();
                // ikinci kamera (2026-12-15): KAM düğmesiyle iki kamera arasında geçilir
                if (v.kamera2Yeri != Vector3.zero) new GameObject("KameraDegistirici").AddComponent<KameraDegistirici>().Kur(this, v, bolumKok);
            }
            ipucuKullanildi = gizli = false; ipucuKademe = 0; durum = null; gecisDurumu = null;
            HasarSayisi = 0; Bedel = Karanlik = false; BedelEsya = null; BedelSimge = null; bekleyenKaza = bekleyenEsya = null; BasariYazisi = null;
            OgretimBekliyor = !string.IsNullOrEmpty(v.ogretEsya); ogretimDurdu = bekleyenBekler = false;
            sonYer.Clear(); sonDurum.Clear(); sonDurumZaman.Clear(); ipucuAdim = -1;
            BolumVarliklari.YalnizBunuTut(v); // önceki bölümün odası/eşyaları bırakılır (ortaklar yeni pakette kalır)
            if (v.gece) { if (AydinlikBaslar) GeceGorusu.Kapat(true); else GeceGorusu.Ac(hemen: true); } // ışıklı odada başlayan gece bölümü: gece görüşü yok (ortak ışık kuralı)
        }

        /// Yerleşim ölçeği (Kutu3B olmayan eşya): model, çarpıştırıcı ve dokunma alanı birlikte büyür; eşyaların "ilk ölçek"
        /// belleği (vurgu/bırakma sonrası geri dönüş) yeni ölçeğe çekilir.
        static void Buyut(GameObject g, Vector3 c)
        {
            g.transform.localScale = Vector3.Scale(g.transform.localScale, c);
            foreach (var s in g.GetComponentsInChildren<SurukleEsya>(true)) s.OlcekYenile();
            foreach (var d in g.GetComponentsInChildren<DokunEsya>(true)) d.OlcekYenile();
        }


        static bool HaliAdi(string ad) => ad.Contains("Hali") || ad.Contains("Paspas") || ad.StartsWith("Yolluk");

        /// Halılar ve yerdeki eşyalar iç içe girmesin (kullanıcı 2026-12-15; seviye başına bir kez):
        /// 1) seviyenin halısı odanın halısıyla üst üste biniyorsa odanınki gizlenir (iki halı birbirine giriyordu);
        /// 2) tabanının en az yarısı bir halının üstünde olan yer eşyası (küp, sepet, masa, kırıntı...) halının üst yüzüne oturtulur
        ///    (yerleşimler y=0'a konduğu için 2-3 cm halıya gömülüyordu). Fizikli eşyalar zaten halı çarpıştırıcısında durur;
        ///    bu yalnız başlangıç konumunu düzeltir.
        static readonly List<Renderer> haliListe = new();
        static void HaliOturt(GameObject oda, List<GameObject> yerlesenler, Vector4 sinir)
        {
            haliListe.Clear();
            var odaHalilari = new List<Renderer>();
            void Topla(Transform kok, bool odadan)
            {
                foreach (var r in kok.GetComponentsInChildren<Renderer>())
                {
                    if (!HaliAdi(r.name)) continue;
                    var b = r.bounds; if (b.size.y > 0.06f || b.min.y > 0.03f) continue; // ince, yerde duran
                    haliListe.Add(r); if (odadan) odaHalilari.Add(r);
                }
            }
            if (oda != null) Topla(oda.transform, true);
            foreach (var g in yerlesenler) if (g != null) Topla(g.transform, false);
            if (haliListe.Count == 0) return;
            Physics.SyncTransforms(); // yeni kurulan halıların çarpıştırıcıları ışına hazır olsun

            // 0) odanın halısı seviyenin daralttığı odaya sığmıyorsa (bölme, dar galeri) gizlenir: duvarın içine girmesin
            //    (telefon testi 2026-12-15, Seviye 19: halı bölmenin içindeydi)
            foreach (var oh in odaHalilari.ToArray())
            {
                var hb = oh.bounds; const float pay = 0.08f;
                // tümüyle sınırın dışındaki halı başka bir mekânda durur (bahçeden açık kapıdan görünen hol halısı): gizlenmez.
                // Mobil test 2 (2026-12-21, Seviye 9): bu kural (284f500) holdeki halıyı da gizliyordu ("paspasın önündeki halı kalktı").
                if (hb.max.x < sinir.x || hb.min.x > sinir.y || hb.max.z < sinir.z || hb.min.z > sinir.w) continue;
                if (hb.min.x < sinir.x - pay || hb.max.x > sinir.y + pay || hb.min.z < sinir.z - pay || hb.max.z > sinir.w + pay)
                { oh.gameObject.SetActive(false); haliListe.Remove(oh); odaHalilari.Remove(oh); }
            }

            // 1) oda halısı + seviye halısı çakışması
            foreach (var oh in odaHalilari)
                foreach (var h in haliListe)
                {
                    if (odaHalilari.Contains(h)) continue;
                    if (Ortusme(oh.bounds, h.bounds) > 0.05f) { oh.gameObject.SetActive(false); haliListe.Remove(oh); break; }
                }

            // 2) eşyaları halının üstüne oturt: oda çocukları + yerleşimler
            void Oturt(Transform t)
            {
                if (t == null || !t.gameObject.activeInHierarchy || HaliAdi(t.name)) return;
                var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return;
                Bounds bb = default; bool ilk = true;
                foreach (var r in rs) { if (!r.enabled || HaliAdi(r.name)) continue; if (ilk) { bb = r.bounds; ilk = false; } else bb.Encapsulate(r.bounds); }
                if (ilk || bb.min.y < -0.02f || bb.min.y > 0.02f || bb.size.y > 2.2f) return; // yerde duran eşya
                // halı kapsaması: tabanın ortası + 4 köşesinden (küçükte kenardan, mobilyada %30 içeriden) aşağı ışın, halı çarpıştırıcısına (oval halıda sınır kutusu yanıltır)
                float ust = -1f; int isabet = 0;
                bool kucuk = Mathf.Max(bb.size.x, bb.size.z) < 0.5f; // küp, paket, sepet, kedi: halıya değiyorsa üstüne; mobilya: yarısı halıdaysa
                float ic = kucuk ? 0.95f : 0.7f, ix = bb.extents.x * ic, iz = bb.extents.z * ic;
                for (int n = 0; n < 5; n++)
                {
                    var o = new Vector3(bb.center.x + (n == 0 ? 0f : (n % 2 == 0 ? ix : -ix)), 0.5f, bb.center.z + (n == 0 ? 0f : (n < 3 ? iz : -iz)));
                    float bu = -1f;
                    foreach (var h in haliListe)
                    {
                        if (h == null || !h.gameObject.activeInHierarchy || h.transform.IsChildOf(t)) continue;
                        var hb = h.bounds;
                        if (o.x < hb.min.x || o.x > hb.max.x || o.z < hb.min.z || o.z > hb.max.z) continue;
                        if (h.TryGetComponent<Collider>(out var hc))
                        {
                            if (!hc.Raycast(new Ray(o, Vector3.down), out var hit, 1f)) continue;
                            bu = Mathf.Max(bu, hit.point.y);
                        }
                        else bu = Mathf.Max(bu, hb.max.y);
                    }
                    if (bu > -1f) { isabet++; ust = Mathf.Max(ust, bu); }
                }
                if (isabet == 0 || (!kucuk && isabet < 3)) return;
                if (ust > bb.min.y + 0.003f) t.position += Vector3.up * (ust - bb.min.y);
            }
            if (oda != null) foreach (Transform c in oda.transform) if (c.name != "IcZemin" && !c.name.StartsWith("Derz") && !c.name.StartsWith("Kapi") && !c.name.StartsWith("DisKapi")) Oturt(c);
            foreach (var g in yerlesenler) if (g != null) Oturt(g.transform);
            haliListe.Clear();
        }

        static float Ortusme(Bounds a, Bounds b)
        {
            float ox = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x), oz = Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z);
            return ox > 0f && oz > 0f ? ox * oz : 0f;
        }

        /// Bahçe çalıları (2026-12-16, Seviye 9): kamera köşesindeki sol ve ön çalılar (CaliSol, CaliOn ve tepe kümeleri) alçalır ve
        /// bahçe dışına doğru itilir; kamera eve/kapıya dönünce kadrajı örtmesinler. Yol sınırı (çarpıştırıcı) alçak boyla kalır.
        /// Birleştirmeden önce, seviye başına bir kez; ağlar MeshUretici önbelleğinden.
        static void CaliKucult(Transform oda, float s)
        {
            float it = 0.3f * (1f - s); // dışarı itme (m)
            foreach (Transform c in oda)
            {
                var ad = c.name;
                bool sol = ad.StartsWith("CaliSol"), on = ad.StartsWith("CaliOn");
                if ((!sol && !on) || !c.TryGetComponent<Kutu3B>(out var k)) continue;
                var b = k.boyut; b.y *= s;
                if (sol) b.x *= Mathf.Lerp(0.6f, 1f, s); else b.z *= Mathf.Lerp(0.6f, 1f, s);
                k.boyut = b; k.Kur();
                var p = c.localPosition; p.y *= s;
                if (sol) p.x -= it; else p.z -= it;
                c.localPosition = p;
            }
        }

        /// Renk teması (2026-12-14): odanın doğrudan parçaları adlarına göre boyanır (duvarlar, zemin, süpürgelik, kapı, fayans),
        /// halı modelinin ağları renkle çarpılır, bölmeler yan duvar rengini alır. Birleştirmeden önce (birleşik ağ yeni renkle kurulur).
        static void TemaUygula(Transform oda, RenkTemasi t, List<Kutu3B> bolmeler)
        {
            if (t == null || !t.kullan) return;
            static void Boya(Kutu3B k, Color c) { if (k != null && c.a > 0f) k.RenkAyarla(new Color(c.r, c.g, c.b, 1f)); }
            foreach (Transform c in oda)
            {
                var ad = c.name;
                c.TryGetComponent<Kutu3B>(out var k);
                if (ad == "DuvarArka" || ad == "DuvarOn") Boya(k, t.duvarA);
                else if (ad == "DuvarSag" || ad == "DuvarSol") Boya(k, t.duvarB);
                else if (ad == "Zemin") Boya(k, t.zemin);
                else if (ad.StartsWith("Supurgelik")) Boya(k, t.supurgelik);
                else if (ad == "Kapi" || ad == "DisKapi")
                {
                    if (k != null) Boya(k, t.kapi);
                    else if (t.kapi.a > 0f) // gerçek kapı modeli (mobil test 3): kanat ve panoları (kasa krem kalır)
                        foreach (var mr in c.GetComponentsInChildren<MeshRenderer>())
                            if (mr.name == "KapiYuz" || mr.name == "KapiPano")
                            {
                                var rk = new Color(t.kapi.r, t.kapi.g, t.kapi.b, 1f) * (mr.name == "KapiPano" ? 0.9f : 1f); rk.a = 1f;
                                if (mr.TryGetComponent<ModelRengi>(out var mrr)) mrr.renk = rk;
                                Parca.Boya(mr, rk);
                            }
                }
                else if (ad == "DisKapiKanat") { var dk = c.Find("DisKapi"); if (dk != null && dk.TryGetComponent<Kutu3B>(out var kk)) Boya(kk, t.kapi); } // menteşeli kanat (2026-12-14)
                else if (ad.StartsWith("Fayans") || ad.StartsWith("Karo")) Boya(k, t.fayans);
                else if (ad == "Hali" && t.hali.a > 0f)
                {
                    if (k != null) Boya(k, t.hali);
                    else foreach (var r in c.GetComponentsInChildren<MeshRenderer>()) Parca.Boya(r, new Color(t.hali.r, t.hali.g, t.hali.b, 1f));
                }
            }
            foreach (var b in bolmeler) Boya(b, t.duvarB);
        }

        /// Duvar deseni (2026-12-21): bölümün deseni varsa odanın duvarları (DuvarArka/On/Sag/Sol; oda şekli parçaları da bu adla) ve
        /// bölmeler tek paylaşılan desen malzemesine geçer (Yaramaz/DuvarDesen, dünya uzayında döşenir); yan duvarlar %94 tonda
        /// (Parca.Boya renk eşi: bölüm başına en çok iki eş). Fayans, süpürgelik, kapı tema renginde kalır. Birleştirmeden önce.
        void DesenUygula(Transform oda, BolumVerisi v, List<Kutu3B> bolmeler)
        {
            var m = BolumVarliklari.Desen(v); if (m == null) return;
            static void Desenle(Kutu3B k, Material m, bool yan)
            {
                if (k == null) return;
                k.malzeme = Kutu3B.Malzeme.Ozel; k.ozelMalzeme = m; k.renk = yan ? new Color(0.94f, 0.94f, 0.94f, 1f) : Color.white; k.Kur();
            }
            foreach (Transform c in oda)
            {
                var ad = c.name; if (!c.TryGetComponent<Kutu3B>(out var k)) continue;
                if (ad == "DuvarArka" || ad == "DuvarOn") Desenle(k, m, false);
                else if (ad == "DuvarSag" || ad == "DuvarSol") Desenle(k, m, true);
            }
            foreach (var b in bolmeler) Desenle(b, m, true);
        }

        /// Ara duvarın (Bölme) iki yüzüne odanın duvarlarındaki gibi süpürgelik (2026-12-16, Seviye 4): bölme yan duvar renginde, süpürgelik
        /// tema süpürgelik renginde. Bölme kurulurken bir kez; her bölme kendi süpürgeliğini taşır (seviye kalkınca birlikte gider).
        static void BolmeSupurgeligi(List<Kutu3B> bolmeler, RenkTemasi t)
        {
            var renk = t != null && t.kullan && t.supurgelik.a > 0f ? new Color(t.supurgelik.r, t.supurgelik.g, t.supurgelik.b, 1f) : new Color(0.45f, 0.34f, 0.26f);
            const float boy = 0.09f, kalin = 0.03f;
            foreach (var b in bolmeler)
            {
                if (b == null || b.transform.Find("Supurgelik0") != null) continue;
                bool x = b.boyut.x >= b.boyut.z;
                float uzun = Mathf.Max(0.05f, (x ? b.boyut.x : b.boyut.z) - 0.02f), kal = x ? b.boyut.z : b.boyut.x;
                for (int i = 0; i < 2; i++)
                {
                    float yan = (i == 0 ? 1f : -1f) * (kal / 2f + kalin / 2f);
                    var g = new GameObject("Supurgelik" + i, typeof(MeshFilter), typeof(MeshRenderer));
                    g.transform.SetParent(b.transform, false);
                    g.transform.localPosition = new Vector3(x ? 0f : yan, -b.boyut.y / 2f + boy / 2f, x ? yan : 0f);
                    var k = g.AddComponent<Kutu3B>(); k.boyut = x ? new Vector3(uzun, boy, kalin) : new Vector3(kalin, boy, uzun);
                    k.kose = 0.05f; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk; k.Kur();
                }
            }
        }

        static NavMeshBuildSettings? ajanAyari;
        NavMeshDataInstance yolVerisi; NavMeshData eskiYolVerisi; int yolImza;
        readonly List<NavMeshBuildSource> yolKaynaklari = new();
        readonly List<NavMeshBuildMarkup> yolIsaretleri = new();

        /// Çocuk boyunda yol haritası: büyük mobilya engel, serbest eşyalar sayılmaz (çocuk onları iter).
        /// Ayar (yarıçap 0,28 m, boy 1,2 m) doğrudan kurulur: NavMeshSurface kayıtlı ajan ayarını okur, CreateSettings ile verilen değerleri görmez.
        void YolHaritasiKur(BolumVerisi v, List<Vector3> yanOdalar)
        {
            if (yolHaritasi == null) return;
            if (ajanAyari == null)
            {
                var a = NavMesh.CreateSettings();
                a.agentRadius = 0.28f; a.agentHeight = 1.2f; a.agentClimb = 0.12f; a.agentSlope = 30f;
                a.overrideVoxelSize = true; a.voxelSize = 0.05f; a.minRegionArea = 0.3f;
                ajanAyari = a;
            }
            var ayar = ajanAyari.Value;
            Cocuk.AjanTuru = ayar.agentTypeID;
            yolKaynaklari.Clear(); yolIsaretleri.Clear();
            foreach (var m in bolumKok.GetComponentsInChildren<NavMeshModifier>())
                if (m.ignoreFromBuild) yolIsaretleri.Add(new NavMeshBuildMarkup { root = m.transform, ignoreFromBuild = true });
            NavMeshBuilder.CollectSources(bolumKok, yolHaritasi.layerMask, NavMeshCollectGeometry.PhysicsColliders, 0, yolIsaretleri, yolKaynaklari);
            // yalnız döşeme katı (tavanın üstü yol sayılmaz). Sınır (performans paketi 2): odanın iç duvarları (odaSiniri) + yan oda
            // kutuları + çocuğun verilen başlangıç yeri, 0,6 m payla; eski sabit 14x14 m kutunun dışına çıkmaz (voksel ~5x az)
            var s = v.odaSiniri;
            float x0 = s.x, x1 = s.y, z0 = s.z, z1 = s.w;
            foreach (var k in yanOdalar) { x0 = Mathf.Min(x0, k.x - 1.6f); x1 = Mathf.Max(x1, k.x + 1.6f); z0 = Mathf.Min(z0, k.z - 1.6f); z1 = Mathf.Max(z1, k.z + 1.6f); }
            x0 = Mathf.Min(x0, v.cocukYeri.x); x1 = Mathf.Max(x1, v.cocukYeri.x); z0 = Mathf.Min(z0, v.cocukYeri.z); z1 = Mathf.Max(z1, v.cocukYeri.z);
            const float pay = 0.6f;
            x0 = Mathf.Max(-7f, x0 - pay); x1 = Mathf.Min(8.4f, x1 + pay); z0 = Mathf.Max(-7f, z0 - pay); z1 = Mathf.Min(7f, z1 + pay); // yan oda x 7,6'ya kadar (D3-51)
            if (x1 - x0 < 1f || z1 - z0 < 1f) { x0 = z0 = -7f; x1 = z1 = 7f; } // bozuk sınır: eski kutu
            var sinir = new Bounds(new Vector3((x0 + x1) * 0.5f, 0.9f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 2.2f, z1 - z0));
            // aynı geometri (Yeniden dene, Tekrar, menü penceresinden aynı bölüme giriş): yol haritası yeniden fırınlanmaz
            int imza = YolImzasi(sinir);
            if (eskiYolVerisi != null && yolVerisi.valid && imza == yolImza) return;
            yolImza = imza;
            var veri = NavMeshBuilder.BuildNavMeshData(ayar, yolKaynaklari, sinir, Vector3.zero, Quaternion.identity);
            yolVerisi.Remove();
            if (eskiYolVerisi != null) Destroy(eskiYolVerisi); // her seviyede yeni veri: eskisi bellekte birikmesin
            eskiYolVerisi = veri;
            yolVerisi = NavMesh.AddNavMeshData(veri);
        }

        /// Toplanan yol kaynaklarının (biçim, dünya dönüşümü, boyut, alan, ağ) ve sınırın özeti: değişmediyse fırınlama atlanır.
        int YolImzasi(Bounds sinir)
        {
            var h = new HashCode(); h.Add(sinir); h.Add(yolKaynaklari.Count);
            foreach (var k in yolKaynaklari)
            {
                h.Add(k.shape); h.Add(k.transform); h.Add(k.size); h.Add(k.area);
                if (k.sourceObject != null) h.Add(k.sourceObject.GetInstanceID());
            }
            return h.ToHashCode();
        }

        /// Çocuğun başlangıç yeri (2026-12-15, kullanıcı): ilk hedefe yürüme yolu en uzun olan döşeme noktası (en çok ~5 m); kameranın
        /// dibi ve kameradan görünmeyen (mobilya ardı) yerler sayılmaz. Hikâye gereği sabit başlangıçlı seviyede ya da daha iyi yer
        /// yoksa bölüm verisindeki yer kullanılır. Çocuk hedefine dönük başlar.
        NavMeshPath basYol;
        /// "Çocuğun önüne/yoluna koy" durumu mu (Revize 6, kullanıcı bulgusu 2026-12-20): durumun asıl (gizli olmayan, kaza
        /// olmayan) çözümü ya da ipucu adımı bir eşyayı yere/alçak yüzeye ya da çocuğun bas→hedef yolunun üstündeki alçak bir yuvaya
        /// (yolun ortasında, 0,5 m yanında) koymaksa true. Kuşbakışı denetimi de aynı kuralı kullanır.
        public static bool OnuneKoy(Durum d, Vector3 bas, Vector3 hedef)
        {
            if (d == null) return false;
            var ab = hedef - bas; ab.y = 0f; float L2 = ab.sqrMagnitude; if (L2 < 0.25f) return false;
            bool Yer(string esya, string yer)
            {
                if (string.IsNullOrEmpty(esya) || string.IsNullOrEmpty(yer) || yer == "cocuk" || yer == "yuksek") return false;
                if (yer == "yer" || yer == "alcak") return true;
                var y = Etkilesimli.Bul(yer); if (y == null) return false;
                var p = y.transform.position; if (p.y > 0.45f) return false;
                var ap = p - bas; ap.y = 0f; float t = Mathf.Clamp01(Vector3.Dot(ap, ab) / L2);
                return t > 0.3f && t < 0.92f && (ap - ab * t).magnitude < 0.5f;
            }
            foreach (var g in d.gecisler ?? new Gecis[0])
                if (g.olay == OlayTuru.Konuldu && g.sonuc != Sonuc.Kaza && !g.gizli && Yer(g.esya, g.yer)) return true;
            foreach (var a in Adimlar(d)) if (Yer(a.esya, a.yer)) return true;
            return false;
        }

        Vector3 BaslangicSec(BolumVerisi v, out float aci)
        {
            aci = v.cocukAci; var p0 = v.cocukYeri;
            if (v.sabitBaslangic) return p0;
            var d = v.DurumBul(v.ilkDurum); if (d == null || string.IsNullOrEmpty(d.hedef) || d.agirCekim <= 0f) return p0;
            var h = Etkilesimli.Bul(d.hedef); if (h == null) return p0;
            var filtre = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            var hy = h.Yaklasma(p0, d.yaklasma); hy.y = 0f;
            if (!NavMesh.SamplePosition(hy, out var th, 1.2f, filtre)) return p0;
            var tn = th.position;
            // yol, adayın KENDİ yaklaşma noktasına ölçülür (telefon testi 2026-12-15, Seviye 17: sabit noktaya ölçülünce masanın
            // arkasındaki yer "uzak" sanılıyordu; çocuk yürürken yaklaşma noktasını kendi yerine göre seçip hedefin dibinde kalıyordu)
            float Uzunluk(Vector3 a)
            {
                basYol ??= new NavMeshPath();
                var ay_ = h.Yaklasma(a, d.yaklasma); ay_.y = 0f;
                var hedefN = NavMesh.SamplePosition(ay_, out var ah, 1.2f, filtre) ? ah.position : tn;
                if (!NavMesh.CalculatePath(a, hedefN, filtre, basYol) || basYol.status != NavMeshPathStatus.PathComplete) return -1f;
                float l = 0f; var c = basYol.corners; for (int i = 1; i < c.Length; i++) l += Vector3.Distance(c[i - 1], c[i]);
                return l;
            }
            const float EnCok = 5f, KadrajAcisi = 22f;
            float EnAzKus = Mathf.Max(1.4f, d.agirCekimMesafe * 0.8f); // hedefe kuş uçuşu en az bu kadar (ağır çekim başlamadan yürüsün)
            var s = v.odaSiniri; var kam = v.kameraYeri; var kamYer = new Vector3(kam.x, 0f, kam.z);
            var hp = h.transform.position; hp.y = 0f; // kamera hedefin kendisine bakar (Odakla), yaklaşma noktasına değil
            var hedefYon = hp - kamYer; hedefYon.y = 0f;
            // açılışta kamera çocukla hedefin ortasına döner: ikisi arasındaki açı dikey telefonun yatay görüşüne (~33°) payla sığmalı
            // (telefon testi 2026-12-15, Seviye 10: verideki yer kadraj denetimine girmeden kabul ediliyordu, ikisi de ekran dışındaydı)
            // "önüne koy" durumu (Revize 6): çocuk kameradan dümdüz uzağa koşarsa konacak yer gövdesinin arkasında kalır, parmak
            // çocuğa değer. Böyle durumda başlangıç, hedefe yandan ya da kameraya doğru yaklaşacak yerden seçilir (hedefe yaklaşma
            // yönü ile kamera bakışı arası en az 40°); açılış payı 30°'ye genişler (başlangıç takibi çocuğu kadrajda tutar).
            // Uygun yer yoksa eski seçim.
            bool onune = OnuneKoy(d, p0, hp) || OnuneKoy(d, kamYer, hp); // kamera→hedef hattı en kötü durum (kum kalesi, Seviye 94)
            float kadrajAci = onune ? 30f : KadrajAcisi;
            // Ertelenen iş 1 (2026-12-21): kadraj denetimi kameranın gerçek açılış açısıyla (EvKamerasi.AcilistaSigar: Odakla'nın
            // çocukla hedefin görünen gövdesini birlikte ortaladığı açıda ikisi de dikey telefonun kadrajında mı). Yatay düzlemdeki
            // açı farkı dik bakışta ekrandakinden büyük çıkıyordu (aşağıdaki çocuk gereksiz eleniyordu). Kamera yoksa eski açı ölçüsü.
            var hMerkez = GorselMerkez(h.transform);
            bool Kadrajda(Vector3 q)
            {
                if (evKamerasi != null) return evKamerasi.AcilistaSigar(new Vector3(q.x, 0.6f, q.z), hMerkez);
                var y = q - kamYer; y.y = 0f; return Vector3.Angle(y, hedefYon) <= kadrajAci;
            }
            // kedi/köpeğin üstünde başlamasın (Revize 5 kuşbakışı denetimi, Seviye 60 ve 108: çocuk kedinin içinde doğuyordu)
            var hayvanlar = bolumKok.GetComponentsInChildren<Hayvan>();
            bool HayvanYakin(Vector3 q) { foreach (var hv in hayvanlar) { var f = hv.transform.position - q; f.y = 0f; if (f.sqrMagnitude < 0.6f * 0.6f) return true; } return false; }
            bool Yandan(Vector3 q) { var y = hp - q; y.y = 0f; return !onune || Vector3.Angle(y, hedefYon) >= 40f; }
            float enIyi = Kadrajda(p0) && Yandan(p0) && !HayvanYakin(p0) && NavMesh.SamplePosition(p0, out var ph, 0.3f, filtre) ? Mathf.Min(Uzunluk(ph.position), EnCok) : -1f;
            if (enIyi >= d.agirCekimMesafe + 1.2f) return p0; // zaten yeterince uzak ve kadrajda: tasarımcının yeri kalır
            Vector3 sec = p0, yedek = p0; bool bulundu = false; float yedekUz = -1f;
            // 15 cm ızgara (30 cm'de dar banyolarda uygun noktalar düğümlerin arasına düşüyordu); seviye başına bir kez
            void Tara(float enAzKus, bool gevsek = false)
            {
                for (float x = s.x + 0.3f; x <= s.y - 0.3f; x += 0.15f)
                    for (float z = s.z + 0.3f; z <= s.w - 0.3f; z += 0.15f)
                    {
                        var q = new Vector3(x, 0f, z);
                        if ((q - kamYer).magnitude < 1.2f) continue;                                   // kameranın dibinde görünmez
                        var kus = q - hp;
                        if (kus.magnitude < enAzKus) continue; // hedefin dibinde başlamasın (telefon testi 2026-12-15, Seviye 5: dolambaçlı yol "uzun" sayılıyordu)
                        if (!Kadrajda(q)) continue;                                                   // açılışta hedefle aynı kadrajda kalsın
                        if (HayvanYakin(q)) continue;
                        if (!NavMesh.SamplePosition(q, out var qh, 0.12f, filtre) || Mathf.Abs(qh.position.y) > 0.06f) continue; // yalnız döşeme
                        if (Physics.Linecast(kam, qh.position + Vector3.up * 0.7f, out var eng, ~0, QueryTriggerInteraction.Ignore)
                            && !eng.transform.IsChildOf(cocuk.transform)) continue;                    // mobilya ardında
                        { // yüzü mobilyaya dayalı başlamasın (bakacağı yön: hedefin yaklaşma noktası; kuşbakışı "…'e dönük başlıyor")
                            var bak = tn - qh.position; bak.y = 0f;
                            if (bak.sqrMagnitude > 0.01f && Physics.Raycast(qh.position + Vector3.up * 0.6f, bak.normalized, out var onH, 0.45f, ~0, QueryTriggerInteraction.Ignore)
                                && !onH.transform.IsChildOf(cocuk.transform)) continue;
                        }
                        float l = Mathf.Min(Uzunluk(qh.position), EnCok);
                        if (gevsek) // yaklaştırılan başlangıç: çocuk görünür bir yol yürüsün, yaklaşma noktası yürünür zeminde olsun
                        {
                            if (l < 0.9f) continue;
                            var ay = h.Yaklasma(qh.position, d.yaklasma); ay.y = 0f;
                            if (!NavMesh.SamplePosition(ay, out var ayh, 0.5f, filtre)) continue;
                        }
                        if (Yandan(qh.position)) { if (l > enIyi + 0.05f) { enIyi = l; sec = qh.position; bulundu = true; } }
                        else if (!bulundu && l > yedekUz + 0.05f) { yedekUz = l; yedek = qh.position; }
                    }
            }
            Tara(EnAzKus);
            // Ertelenen iş 1 (kullanıcı kararı 2026-12-21): hedef kameraya yakınsa (Seviye 20, 40, 64, 86…) "hedeften en az ağır çekim
            // mesafesi kadar uzak" + "kadrajda" koşulunu sağlayan yer kalmıyor, çocuk verideki yerde başlıyor ve açılışta hedefle aynı
            // kareye sığmıyordu. Verideki yer kadraj dışındaysa çocuk hedefe biraz yaklaştırılır: alt sınır kademe kademe iner (en uzak
            // uygun yer seçilir, yani gereğinden fazla yaklaşmaz). Ağır çekim mesafesi başlangıç uzaklığına göre kendini ayarlar
            // (AgirIzle: yolun en az yarısı normal yürünür); adım ve mekanik değişmez.
            if (!bulundu && yedekUz <= 0f && !Kadrajda(p0))
                for (float kus = EnAzKus - 0.3f; kus >= 0.9f && !bulundu && yedekUz <= 0f; kus -= 0.3f) Tara(kus, true);
            if (!bulundu && yedekUz > 0f) { sec = yedek; bulundu = true; } // önüne koyda yandan yer bulunamadı: eski kural
            if (!bulundu) return p0;
            var yon = tn - sec; yon.y = 0f;
            // çocuğun yüzü kökün -z'si (Cocuk: ileri = -transform.forward): hedefe dönük başlasın (A4 bulgusu, kullanıcı onayı 2026-12-23)
            if (yon.sqrMagnitude > 0.01f) aci = Quaternion.LookRotation(-yon).eulerAngles.y;
            return sec;
        }

        /// İlk durumun ilk ipucu adımının eşyası (oyuncunun ilk eli değecek şey); hedefin kendisi, genel yer adları ve bulunamayan yoksa null.
        public static Etkilesimli IlkArac(Durum d, Etkilesimli hedef)
        {
            if (d == null) return null;
            var ad = Adimlar(d); if (ad.Length == 0) return null;
            var k = (ad[0].esya ?? "").Split('|')[0];
            if (string.IsNullOrEmpty(k) || k == "cocuk" || k == "yer" || k == "yuksek" || k == "alcak") return null;
            var e = Etkilesimli.Bul(k);
            return e == null || e == hedef ? null : e;
        }

        /// Eşyanın görünen gövdesinin ortası (görüntüleyicilerin sınır kutusu); görüntüleyici yoksa konumu.
        static Vector3 GorselMerkez(Transform t)
        {
            bool var_ = false; var b = new Bounds(t.position, Vector3.zero);
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r is ParticleSystemRenderer) continue;
                if (!var_) { b = r.bounds; var_ = true; } else b.Encapsulate(r.bounds);
            }
            return b.center;
        }

        /// Seviye sökülürken true (kapanan eşyalar kırılma efekti çıkarmasın).
        public static bool Temizleniyor { get; private set; }

        static MaterialPropertyBlock boyaBlok;
        static void Boya(GameObject g, Color c)
        {
            boyaBlok ??= new MaterialPropertyBlock();
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                r.GetPropertyBlock(boyaBlok);
                boyaBlok.SetColor("_BaseColor", new Color(c.r, c.g, c.b, 1f));
                r.SetPropertyBlock(boyaBlok);
            }
        }

        /// Menüde (2026-12-21, V2 ana menü): oda kaldırılır, bölüm paketleri bırakılır. Menüde oda ne çizilir ne bellekte durur;
        /// bölüme girişte (Kur) yükleme örtüsü altında yeniden kurulur.
        public void Bosalt()
        {
            Durdur();
            if (bolumKok == null || bolumKok.childCount == 0) { BolumVarliklari.MenudeBirak(); return; }
            Temizle();
            Parca.OnbellekTemizle(); Saydamlastirici.OnbellekTemizle(); MeshUretici.Temizle();
            BolumVarliklari.MenudeBirak();
        }

        void Temizle()
        {
            Temizleniyor = true;
            GecitKaldir();
            CocukIzi.Kaldir(); AnneYakalar.Kaldir(); // kaza sonu izleri ve sahnesi
            for (int i = bolumKok.childCount - 1; i >= 0; i--)
            {
                var c = bolumKok.GetChild(i).gameObject;
                c.SetActive(false); // kayıtlardan hemen çıksın (Destroy kare sonunda)
                Destroy(c);
            }
            Temizleniyor = false;
            esyalar.Clear();
            foreach (var m in birlesikler) if (m != null) Destroy(m); // önceki odanın birleşik ağları birikmesin
            birlesikler.Clear();
        }

        // ---- odanın durağan parçaları (performans denetimi 2026-12-14) ----
        // Yalnız Kutu3B duvar/zemin/süs parçaları birleştirilir: nesnede ve oda köküne kadar üstlerinde Transform, ağ, Kutu3B ve
        // çarpıştırıcıdan başka bileşen yoksa (eşya, yuva, kapı, akvaryum, su vb. hiçbir davranış bileşeni olan dal dahil edilmez).
        // Kök oda nesnesidir: bölüm kökü sarsılınca birleşik parçalar da onunla birlikte sarsılır. Küçük süslerin gölgesi her kademede kapanır.
        readonly List<Mesh> birlesikler = new();
        readonly List<GameObject> birlesecek = new();
        readonly List<Component> bilesenTampon = new();

        bool Duragan(Transform t, Transform kok)
        {
            for (var x = t; x != null; x = x.parent)
            {
                x.GetComponents(bilesenTampon);
                foreach (var c in bilesenTampon)
                    if (!(c is Transform || c is MeshFilter || c is MeshRenderer || c is Kutu3B || c is BoxCollider || c is MeshCollider || c is ModelRengi || c is YanOdaTema)) return false;
                if (x == kok) return true;
            }
            return false;
        }

        // küçük durağan süs (en uzun kenarı 30 cm altı) gölge çizmez (performans paketi 3, 2026-12-21: önce yalnız Düşük kademede;
        // artık her kademede — gölge geçişindeki çizim sayısı düşer, bu boydaki süsün gölgesi ekranda zor seçilir)
        static void KucukGolgeKapat(MeshRenderer mr)
        {
            if (mr.shadowCastingMode == ShadowCastingMode.Off) return;
            var b = mr.bounds.size; if (Mathf.Max(b.x, Mathf.Max(b.y, b.z)) < 0.3f) mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        /// Bölümde kapıdan girecek ebeveyn var mı (Durum.gelen): kapı birleşik ağa katılmaz, açılabilsin.
        bool GelenVar { get { if (Veri == null || Veri.durumlar == null) return false; foreach (var d in Veri.durumlar) if (!string.IsNullOrEmpty(d.gelen)) return true; return false; } }

        void OdaBirlestir(GameObject oda)
        {
            birlesecek.Clear();
            foreach (var k in oda.GetComponentsInChildren<Kutu3B>())
            {
                if (!k.TryGetComponent<MeshFilter>(out var mf) || !k.TryGetComponent<MeshRenderer>(out var mr)) continue;
                if (mf.sharedMesh == null || !mf.sharedMesh.isReadable || !mr.enabled || !Duragan(k.transform, oda.transform)) continue;
                if (Veri != null && (Veri.anneSure > 0f || GelenVar) && (k.name == "Kapi" || k.name == "KapiKolu")) continue; // anne bu kapıyı açıp girecek (AnneGelisi)
                KucukGolgeKapat(mr);
                k.enabled = false; // yeniden etkinleşirse ağı baştan kurup birleşik ağı bozmasın
                birlesecek.Add(k.gameObject);
            }
            // oda şekli dekoru (Aşama 4, 2026-12-19): nişteki çarpışmasız statik modeller de aynı birleşik ağa
            var dekor = oda.transform.Find("SekilDekor");
            if (dekor != null)
                foreach (var mf in dekor.GetComponentsInChildren<MeshFilter>())
                    if (mf.sharedMesh != null && mf.sharedMesh.isReadable && mf.TryGetComponent<MeshRenderer>(out var dr) && dr.enabled
                        && Duragan(mf.transform, oda.transform)) { KucukGolgeKapat(dr); birlesecek.Add(mf.gameObject); }
            if (birlesecek.Count < 2) return;
            StaticBatchingUtility.Combine(birlesecek.ToArray(), oda);
            foreach (var g in birlesecek)
            {
                var m = g.GetComponent<MeshFilter>().sharedMesh;
                if (m != null && m.name.StartsWith("Combined Mesh") && !birlesikler.Contains(m)) birlesikler.Add(m); // yalnız birleşik ağ (MeshUretici önbelleği silinmez)
            }
        }

        /// Plan anı (2026-12-15): seviye başında çocuk kameraya bakar, sinsi sinsi kıkırdar, sonra yaramazlığının hedefini gösterir
        /// (uzanır). Toplam süresini döndürür; uzanma: çocuğun hedefe uzandığı an (plan kartı o an açılır, Revize 4b madde 5).
        /// kisa (Revize 4b, madde 2): daha önce yıldızla bitirilmiş bölümde kameraya dönüş ve kıkırdama yok, hemen hedefe uzanır.
        /// Hedef uzanırken ~1 sn yumuşak parlar (madde 6). Oyuncu dokununca PlanKes ile kesilir.
        public float PlanAni(bool kisa, out float uzanma)
        {
            uzanma = 0f;
            if (Veri == null || cocuk == null) return 0f;
            var ilk = Veri.DurumBul(Veri.ilkDurum); var h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
            if (kisa)
            {
                if (h == null) return 0.3f;
                PlanUzan(h);
                uzanma = 0.15f; return 0.95f;
            }
            var kam = Camera.main;
            // önce kameraya adımlarıyla döner (2026-12-16), dönüş bitince kıkırdar (Oynat erteler), sonra hedefe uzanır
            float don = kam != null ? cocuk.BakDon(new Vector3(kam.transform.position.x, cocuk.transform.position.y, kam.transform.position.z)) : 0f;
            cocuk.Kikir();
            if (h == null) { uzanma = 1.1f + don; return 1.1f + don; }
            uzanma = 1.05f + don;
            Tween.Delay(this, uzanma, t => { if (!t.aktif) t.PlanUzan(h); });
            return uzanma + 0.6f; // eskiden uzanmadan sonra 0,8 sn beklenirdi
        }

        void PlanUzan(Etkilesimli h)
        {
            if (h == null || cocuk == null) return;
            cocuk.Uzan(h.transform.position);
            Ses.Cal3B(Ses.Tur.Tepki, cocuk.transform.position + Vector3.up, 0.5f, 1.25f, 10f);
            PlanParlama(h);
        }

        // ---- bölüm başı kamera akışı (mobil test 3, kullanıcı kararı 2026-12-22): kamera hedefte açılır, hedef vurgulanır,
        // kamera yumuşakça çocuğa (kurulumdaki son kadraja) döner, sonra dokunma açılır. OyunAkisi.PlanBaslat yürütür.

        /// Açılışta gösterilecek yer: ilk adımın hedefi; yoksa aracı; yoksa kameraOdak. Kayıt bölümünde (açılış kaydı) yok: kayıt gösterir.
        public bool AcilisHedefi(out Vector3 nokta, out Etkilesimli h)
        {
            nokta = default; h = null;
            if (Veri == null || bolumKok == null || bolumKok.GetComponentInChildren<KayitGeriSar>() != null) return false;
            var ilk = Veri.DurumBul(Veri.ilkDurum); h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
            if (h != null) { nokta = GorselMerkez(h.transform); return true; }
            var arac = IlkArac(ilk, null);
            if (arac != null) { nokta = GorselMerkez(arac.transform); h = arac; return true; }
            if (Veri.kameraOdak != Vector3.zero) { nokta = Veri.kameraOdak; return true; }
            return false;
        }

        /// Hedef vurgusu: sıcak hale + ışıltı (3B, hedeften). Çocuk kadraj dışında kıkırdar (ses çocuktan gelir); kısa sürümde kıkırdama yok.
        public void AcilisVurgu(Etkilesimli h, Vector3 nokta, bool kisa)
        {
            if (h != null) PlanParlama(h);
            else { Parcacik.Tutam(nokta, new Color(1f, 0.9f, 0.62f), 5, 0.3f, 0.3f, 0.03f, 1.0f); Ses.Cal3B(Ses.Tur.Isilti, nokta, 0.3f, 1.3f, 8f); }
            if (!kisa && cocuk != null) Tween.Delay(this, 0.35f, t => { if (!t.aktif && t.cocuk != null) t.cocuk.Kikir(); });
        }

        /// Kamera çocuğa dönerken çocuk yaramazlığının hedefine uzanır (parlama yok: vurgu az önce yapıldı).
        public void AcilisUzan(Etkilesimli h)
        {
            if (h == null || cocuk == null || aktif) return;
            cocuk.Uzan(h.transform.position);
            Ses.Cal3B(Ses.Tur.Tepki, cocuk.transform.position + Vector3.up, 0.5f, 1.25f, 10f);
        }

        /// Oyuncu plan anını dokunarak geçti: çocuğun dönüşü / kıkırdaması / uzanması kesilir (oyun hemen başlar).
        public void PlanKes() { if (cocuk != null && !aktif) cocuk.Dur(); }

        // ---- hedefin plan parlaması (madde 6): eşyanın önünde kameraya dönük yumuşak sıcak hale + ince halka, ~1 sn'de büyüyüp
        // söner; birkaç ışıltı tanesi ve hafif 3B ışıltı sesi. Doku bir kez kodla üretilir; nesne bölüm kökünde (bölümle gider).
        static Sprite haleSprite;
        static Sprite HaleSprite()
        {
            if (haleSprite != null) return haleSprite;
            const int n = 128; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "PlanHale", wrapMode = TextureWrapMode.Clamp };
            var p = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Exp(-r * r * 5f) * 0.55f + Mathf.Exp(-Mathf.Pow((r - 0.74f) / 0.07f, 2f)) * 0.7f;
                    a *= Mathf.Clamp01((1f - r) * 8f);
                    p[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            t.SetPixels32(p); t.Apply(false, true);
            return haleSprite = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        }

        void PlanParlama(Etkilesimli h)
        {
            Bounds b = default; bool bulundu = false;
            foreach (var r in h.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r is ParticleSystemRenderer) continue;
                if (!bulundu) { b = r.bounds; bulundu = true; } else b.Encapsulate(r.bounds);
            }
            if (!bulundu) b = new Bounds(h.transform.position, Vector3.one * 0.3f);
            var kam = Camera.main;
            float yari = Mathf.Clamp(b.extents.magnitude, 0.12f, 0.8f);
            var g = new GameObject("PlanParlama", typeof(SpriteRenderer));
            g.transform.SetParent(bolumKok, true);
            var yon = kam != null ? (kam.transform.position - b.center).normalized : Vector3.up;
            g.transform.position = b.center + yon * Mathf.Min(yari, 0.45f); // eşyanın önünde: kendi gövdesi örtmesin
            if (kam != null) g.transform.rotation = kam.transform.rotation;
            var sr = g.GetComponent<SpriteRenderer>(); sr.sprite = HaleSprite(); sr.sortingOrder = 5;
            sr.shadowCastingMode = ShadowCastingMode.Off; sr.receiveShadows = false;
            var renk = new Color(1f, 0.87f, 0.55f);
            float boy = yari * 2.6f;
            sr.color = new Color(renk.r, renk.g, renk.b, 0f); g.transform.localScale = Vector3.one * boy * 0.7f;
            Tween.Custom(sr, 0f, 1f, 1.1f, (s, k) =>
            {
                s.color = new Color(renk.r, renk.g, renk.b, Mathf.Sin(k * Mathf.PI) * 0.8f);
                s.transform.localScale = Vector3.one * boy * (0.7f + 0.45f * k);
            }, Ease.OutSine).OnComplete(g, o => Destroy(o));
            Parcacik.Tutam(b.center + Vector3.up * b.extents.y, new Color(1f, 0.9f, 0.62f), 5, 0.3f, Mathf.Clamp(yari, 0.15f, 0.4f), 0.03f, 1.0f);
            Ses.Cal3B(Ses.Tur.Isilti, b.center, 0.3f, 1.3f, 8f);
        }

        /// Halı/kilim/paspas (serme) bölümün durum, ipucu ya da kazalarında adıyla geçmiyorsa taşınamaz (gerekmedikçe yerinde).
        void SermeleriSabitle(BolumVerisi v)
        {
            string json = null;
            foreach (var e in esyalar)
            {
                if (e is not SurukleEsya s || !s.serme) continue;
                json ??= JsonUtility.ToJson(v);
                s.sabit = !json.Contains("\"" + s.kimlik + "\"");
                if (s.sabit && s.Govde != null) s.Govde.isKinematic = true;
            }
        }

        public void Baslat()
        {
            if (Veri == null || aktif) return; // çift başlatma olmasın

            aktif = true;
            Olaylar.Oldu -= OlayGeldi; Olaylar.Oldu += OlayGeldi;
            foreach (var e in esyalar) if (e != null) e.Suruklenebilir = true;
            DiyalogSirasi.SeviyeBasladi(); // pencere arası "en az bir bölüm" (mobil test 3, 2026-12-22)
            DurumaGir(Veri.ilkDurum, giris: true);
            // Revize 6 (kullanıcı bulgusu 2026-12-20): çocuk ilk hedefine koşarken kamera onu birkaç saniye kadrajda tutar
            // kayıt bölümünde (açılış kaydı) çocuğa kilitlenmez: kamera kayda döner, takip ilk kayıt bitince başlar (mobil test 3, S18)
            if (evKamerasi != null && (bolumKok == null || bolumKok.GetComponentInChildren<KayitGeriSar>() == null)) evKamerasi.BaslangicTakip();
            // gece görüşü (2026-12-14): gece seviyesinde ev kamerası IR kipine geçer; Revize 4b'den beri kurulumda açılır (Kur),
            // burada yalnız yedek (çift açılmaz)
            if (Veri.gece && !GeceGorusu.Acik && !AydinlikBaslar) GeceGorusu.Ac();
            GeceGorusu.Yenile(); // karanlık oda / elektrik kesik bileşenleri ışığı kıstıysa telafi güncel
            if (Veri.gece) GeceGorusu.GirisAcilisi(aninda: true); // açılış henüz oynamadıysa (örtüsüz giriş) oyun başlarken
            // anne geliyor sayacı (sistem 8)
            // D1-22 (kullanıcı kararı 2026-12-22): Dünya 1'in +%20'si anne sayacına da uygulanır (S15 23→27,6; S30 20→24).
            // S23 hariç: orada sayaç pastaya varış için beklenen süredir (uzarsa çocuk erken varır, sayaç anlamını yitirir).
            anneToplam = Veri.anneSure * (Veri.name == AnneUzatmasiz ? 1f : 1f + sureUzatma);
            anneAktif = anneToplam > 0f; anneKalan = anneToplam; anneSon = -1;
            ekSureSoruldu = ekSureBekliyor = false;
        }

        /// Çocuğun şu anki hedefinin kimliği (yoksa null): "+10 sn" kartının cümlesi için (2026-12-28).
        public string SimdikiHedef => durum != null && !string.IsNullOrEmpty(durum.hedef) ? durum.hedef : null;

        /// Durum zincirinden adım ilerlemesi (2026-12-28, "+10 sn" kartı "Emeğin boşa gitmesin"): oyuncunun her geçişi (sonraki durum ya da
        /// başarı) bir adım; oyalanma geçişi ve varınca başarı adım sayılmaz. tamam: ilk durumdan şimdikine en kısa yol; toplam: tamam +
        /// şimdikinden başarıya en kısa yol. Zincir bulunamazsa false.
        public bool AdimDurumu(out int tamam, out int toplam)
        {
            tamam = toplam = 0;
            if (Veri == null || durum == null || Veri.durumlar == null) return false;
            var uzak = new System.Collections.Generic.Dictionary<string, int>();
            // ilk durumdan uzaklık (Dijkstra, ağırlık 0/1: küçük zincirler için basit gevşetme)
            uzak[Veri.ilkDurum ?? ""] = 0;
            for (int tur = 0; tur < Veri.durumlar.Length + 1; tur++)
                foreach (var d in Veri.durumlar)
                {
                    if (!uzak.TryGetValue(d.kimlik, out int u)) continue;
                    void Gevset(string k, int w) { if (string.IsNullOrEmpty(k) || Veri.DurumBul(k) == null) return; if (!uzak.TryGetValue(k, out int e) || u + w < e) uzak[k] = u + w; }
                    if (d.gecisler != null) foreach (var g in d.gecisler) if (g.sonuc == Sonuc.SonrakiDurum) Gevset(g.sonraki, 1);
                    if (d.oyalanma > 0f) Gevset(d.oyalaninca, 0);
                }
            if (!uzak.TryGetValue(durum.kimlik, out tamam)) return false;
            // başarıya kalan (geriye doğru gevşetme)
            var kalan = new System.Collections.Generic.Dictionary<string, int>();
            for (int tur = 0; tur < Veri.durumlar.Length + 1; tur++)
                foreach (var d in Veri.durumlar)
                {
                    int en = d.varinca == Varis.Basari ? 0 : int.MaxValue;
                    if (d.gecisler != null) foreach (var g in d.gecisler)
                    {
                        if (g.sonuc == Sonuc.Basari) en = System.Math.Min(en, 1);
                        else if (g.sonuc == Sonuc.SonrakiDurum && !string.IsNullOrEmpty(g.sonraki) && kalan.TryGetValue(g.sonraki, out int k)) en = System.Math.Min(en, k + 1);
                    }
                    if (d.oyalanma > 0f && !string.IsNullOrEmpty(d.oyalaninca) && kalan.TryGetValue(d.oyalaninca, out int ko)) en = System.Math.Min(en, ko);
                    if (en != int.MaxValue && (!kalan.TryGetValue(d.kimlik, out int e) || en < e)) kalan[d.kimlik] = en;
                }
            if (!kalan.TryGetValue(durum.kimlik, out int kal)) return false;
            toplam = tamam + kal;
            return toplam > 0;
        }

        /// "+10 sn" teklifini sorar (deneme başına bir kez). Sorulduysa true: karar gelene dek oyun durur.
        bool EkSureSor(Action uzat, Action reddet)
        {
            if (ekSureSoruldu || EkSureTeklifi == null) return false;
            ekSureSoruldu = true; ekSureBekliyor = true;
            float eski = Time.timeScale; Time.timeScale = 0f;
            EkSureTeklifi(evet =>
            {
                ekSureBekliyor = false;
                if (Time.timeScale == 0f) Time.timeScale = eski > 0f ? eski : 1f;
                if (!aktif) return;
                if (evet) uzat(); else reddet();
            });
            return true;
        }
    }
}
