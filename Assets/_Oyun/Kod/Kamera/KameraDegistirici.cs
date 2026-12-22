using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// İkinci ev kamerası (2026-12-15, kullanıcı kararı: Seviye 19 ve 23): bölümde iki kamera varsa sağ üstte, kamera adının altında
    /// "KAM 2" düğmesi çıkar. Dokununca görüntü parazitle kesilir, kamera öbür tavan köşesine geçer ve adı değişir; tekrar dokununca
    /// ilk kameraya döner. Çocuk görünmeyen kameradaysa kadraj dışı oku (EvKamerasi) yönü gösterir. Düğme yalnız bölüm etkinken
    /// görünür (ana ekrandaki canlı pencerede, sonuç ekranında yok). Bölüm kökünün çocuğudur, bölümle birlikte silinir.
    /// </summary>
    public class KameraDegistirici : MonoBehaviour
    {
        BolumYoneticisi yon; BolumVerisi veri;
        readonly Vector3[] yer = new Vector3[2]; readonly string[] ad = new string[2];
        int etkin; RectTransform dugme; TMPro.TMP_Text yazi;
        readonly EvKamerasi.Bakis[] bakis = new EvKamerasi.Bakis[2]; readonly bool[] bakisVar = new bool[2];
        // dürtü (Dünya 2, M2-3, 2026-12-19): sıradaki ipucu adımı öbür kameranın bölgesindeyse düğme sarı halka ve okla nabız atar
        RectTransform halka; Sequence durtu; float sonDurtuBakis; bool durtuyor;
        GameObject arayaGiren;

        public void Kur(BolumYoneticisi y, BolumVerisi v, Transform kok)
        {
            transform.SetParent(kok, false);
            yon = y; veri = v;
            Etkin = this;
            yer[0] = v.kameraYeri; yer[1] = v.kamera2Yeri;
            ad[0] = y.evKamerasi.kameraAdi;
            ad[1] = v.kamera2Adi != null && !string.IsNullOrEmpty(v.kamera2Adi.turkce) ? v.kamera2Adi.ToString() : ad[0];
            // açık hava odasının (veranda, plaj avlu) yan manzara resmi iki kameranın arasındaysa yan odanın kamerasını kapatır:
            // KAM 2'deyken gizlenir, KAM 1'e dönünce geri gelir (2026-12-19)
            arayaGiren = ManzaraArada(kok, v)?.gameObject;
        }

        /// Açık hava odasının yan manzara resmi KAM 2'yi kapatıyor mu: iki kameranın arasında ya da KAM 2 ile odağının arasında
        /// (veranda KAM 2'si x 4,7'de, manzara x 5'te, yan oda x 6'da: 2026-12-21 dış inceleme, 100/120 KAM 2 duvar görüyordu).
        public static Transform ManzaraArada(Transform kok, BolumVerisi v)
        {
            if (v == null || v.kamera2Yeri == Vector3.zero) return null;
            var k1 = v.kameraYeri; var k2 = v.kamera2Yeri; var od = v.kamera2Odak;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Manzara_Sag") continue;
                float x = t.position.x;
                if ((x - k1.x) * (x - k2.x) < 0f || (od != Vector3.zero && (x - k2.x) * (x - od.x) < 0f)) return t;
            }
            return null;
        }

        IEnumerator Start()
        {
            var w = new WaitForSecondsRealtime(0.25f);
            while (true)
            {
                bool goster = yon != null && yon.Aktif && Time.timeScale > 0f;
                if (goster && dugme == null) DugmeKur();
                if (dugme != null && dugme.gameObject.activeSelf != goster) dugme.gameObject.SetActive(goster);
                if (dugme != null && goster) dugme.anchoredPosition = SolAltYer(dugme.sizeDelta); // kadraj girişte kayarak gelir: yer izlenir
                if (dugme != null && goster && Time.unscaledTime - sonDurtuBakis > 1f) { sonDurtuBakis = Time.unscaledTime; DurtuBak(); }
                yield return w;
            }
        }

        void OnDestroy() { durtu.Stop(); if (dugme != null) Destroy(dugme.gameObject); if (Etkin == this) Etkin = null; }

        /// Bölümdeki kamera değiştirici (yoksa null).
        public static KameraDegistirici Etkin { get; private set; }
        public bool OdayaTasiyabilir(int oda) => false; // A3b öncesi: odalar arası taşıma yok
        public void TestTasi(SurukleEsya e, int oda) { }

        /// Sıradaki adımın eşyası öbür kameraya daha yakınsa (o kameranın bölgesinde) düğme dürter; bu kameradaysa durur.
        void DurtuBak()
        {
            var h = yon.SiradakiAdimHedefi();
            bool ob = h.HasValue && (h.Value - yer[1 - etkin]).sqrMagnitude < (h.Value - yer[etkin]).sqrMagnitude;
            if (ob == durtuyor) return;
            durtuyor = ob;
            if (halka == null)
            {
                halka = Mekanik.Kece("Durtu", dugme, dugme.sizeDelta + new Vector2(32, 32), new Color(1f, 0.82f, 0.25f, 0.9f), 58, false, false);
                halka.SetAsFirstSibling(); halka.anchoredPosition = Vector2.zero;
                var ok = Mekanik.Yazi("Ok", halka, new Vector2(60, 60), new Vector2(dugme.sizeDelta.x * 0.5f + 40f, 0), 48, new Color(1f, 0.82f, 0.25f), "<");
                ok.raycastTarget = false;
                foreach (var g in halka.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            }
            durtu.Stop();
            halka.gameObject.SetActive(ob);
            if (ob)
            {
                durtu = Sequence.Create(cycles: -1, useUnscaledTime: true)
                    .Chain(Tween.Scale(halka, Vector3.one * 0.95f, Vector3.one * 1.1f, 0.45f, Ease.OutQuad, useUnscaledTime: true))
                    .Chain(Tween.Scale(halka, Vector3.one * 0.95f, 0.45f, Ease.InQuad, useUnscaledTime: true))
                    .ChainDelay(0.6f);
                Mekanik.Durt(dugme, 0.12f, 0.4f, 5);
                Ses.Cal(Ses.Tur.Tik, 0.4f, 1.4f);
            }
        }

        void DugmeKur()
        {
            // mobil test 3 (S19): 230x84 telefonda küçüktü; parmak için en az 120 px, yazı en az 28
            dugme = Mekanik.Kece("KameraDugmesi", Mekanik.Katman, new Vector2(300, Mekanik.AltDugmeBoy), new Color(0.20f, 0.16f, 0.14f, 0.85f), 60);
            // sol alt, ipucu düğmesiyle aynı sırada, kadrajın köşe çizgilerinin altında (telefon testi 2026-12-16: hiçbir şeyin üstüne binmez)
            dugme.anchoredPosition = SolAltYer(dugme.sizeDelta);
            var k = dugme.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            var nokta = Mekanik.Kece("Nokta", dugme, new Vector2(28, 28), new Color(0.95f, 0.30f, 0.25f), 14, false, false);
            nokta.anchoredPosition = new Vector2(-112, 0);
            yazi = Mekanik.Yazi("Yazi", dugme, new Vector2(210, 90), new Vector2(22, 0), 46, Color.white, "");
            yazi.enableAutoSizing = true; yazi.fontSizeMin = 28; yazi.fontSizeMax = 46;
            dugme.gameObject.AddComponent<Button>().onClick.AddListener(Gec);
            Yaz();
            dugme.localScale = Vector3.zero; Tween.Scale(dugme, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            // ilk kez: "öbür kamerayı da dene" diye iki kez hafifçe nabız atar
            // (vuruş beliriş bittikten sonra; dürtü yoklaması da ilk 1,5 sn bekler: büyürken vuruş düğmeyi 0 ölçekte bırakıyordu)
            Tween.Delay(dugme, 1.2f, d => Mekanik.Durt(d, 0.15f, 0.5f, 4), useUnscaledTime: true);
            sonDurtuBakis = Time.unscaledTime + 0.5f;
        }

        /// Sol alttaki düğmenin yeri (Katman yerel, orta çapa): sol kenarı kadrajın sol alt köşe çizgisiyle hizalı, hemen o çizginin
        /// ALTINDA (çizgiye binmez; ipucu düğmesiyle aynı sıra). Köşe çizgileri döndürülmüş olduğundan dört köşenin en küçüğü alınır.
        static RectTransform solAltKose; static float sonTarama = -10f;
        /// Kadrajın alt köşe çizgilerinin üst ucu (Katman yerel y); kadraj yoksa null. Alttaki bantlar bunun üstüne konur.
        public static float? AltKoseUst()
        {
            SolAltBul(); if (solAltKose == null) return null;
            var k = new Vector3[4]; solAltKose.GetWorldCorners(k);
            var M = Vector3.Max(Vector3.Max(k[0], k[1]), Vector3.Max(k[2], k[3]));
            return Mekanik.Yerel(new Vector2(M.x, M.y)).y;
        }

        static void SolAltBul()
        {
            if (solAltKose != null && solAltKose.gameObject.activeInHierarchy) return;
            // bulunamadıysa tüm RectTransform taraması en çok 0,25 sn de bir (2026-12-16 optimizasyon: kadrajsız ekranlarda her çağrıda tarıyordu)
            if (Time.unscaledTime < sonTarama + 0.25f) return;
            sonTarama = Time.unscaledTime;
            solAltKose = null; var k = new Vector3[4];
            foreach (var t in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None))
            {
                if (t.name != "Kose" || !t.gameObject.activeInHierarchy) continue;
                t.GetWorldCorners(k); var m = Vector3.Min(Vector3.Min(k[0], k[1]), Vector3.Min(k[2], k[3]));
                if (m.x < Screen.width * 0.5f && m.y < Screen.height * 0.5f) { solAltKose = t; break; }
            }
        }

        public static Vector2 SolAltYer(Vector2 boy)
        {
            var kr = Mekanik.Katman.rect; float o = Mekanik.Katman.localScale.x;
            var yer = new Vector2(-kr.width * 0.5f + 36f + boy.x * 0.5f, -kr.height * 0.5f + 150f + boy.y * 0.5f);
            var k = new Vector3[4];
            SolAltBul();
            if (solAltKose == null) return yer;
            solAltKose.GetWorldCorners(k); // ekran üstü tuval: ekran pikseli
            var en = Vector3.Min(Vector3.Min(k[0], k[1]), Vector3.Min(k[2], k[3]));
            var sol = Mekanik.Yerel(new Vector2(en.x, en.y));
            yer.x = sol.x + boy.x * 0.5f;
            yer.y = Mathf.Max(sol.y - 14f - boy.y * 0.5f, -kr.height * 0.5f + 12f + boy.y * 0.5f);
            return yer;
        }

        /// Düğmede gidilecek kameranın numarası yazar.
        void Yaz() { if (yazi != null) yazi.text = Dil.F("kam.gec", "KAM {0}", etkin == 0 ? 2 : 1); }

        public void Gec()
        {
            if (yon == null || !yon.Aktif || yon.evKamerasi == null) return;
            var ek = yon.evKamerasi;
            ek.BaslangicTakipKapat(); // oyuncu kamera seçti: bölüm başı takibi yeni kamerayı çocuğa çevirmesin (mobil test 3, S23)
            bakis[etkin] = ek.BakisAl(); bakisVar[etkin] = true; // ayrılınan kameranın son bakışı
            etkin = 1 - etkin;
            if (yon.kameraFiltresi != null) { yon.kameraFiltresi.Parazit(0.3f); yon.kameraFiltresi.AdAyarla(ad[etkin]); }
            ek.kameraAdi = ad[etkin];
            ek.transform.position = yer[etkin];
            if (arayaGiren != null) arayaGiren.SetActive(etkin == 0);
            var c = yon.cocuk != null ? yon.cocuk.transform.position + Vector3.up * 0.6f : yer[etkin] + Vector3.forward;
            if (bakisVar[etkin]) ek.BakisYukle(bakis[etkin]); // daha önce bakıldıysa kaldığı yerden
            else if (etkin == 1) ek.Odakla(veri.kamera2Odak != Vector3.zero ? veri.kamera2Odak : c);
            else if (veri.kameraOdak != Vector3.zero) ek.Odakla(c, veri.kameraOdak);
            else ek.Odakla(c);
            Ses.Cal(Ses.Tur.Tik, 0.8f); Titresim.Cal(Titresim.Tur.Secim);
            Mekanik.Durt(dugme, 0.12f, 0.25f, 6);
            Yaz();
            durtuyor = false; sonDurtuBakis = 0f; durtu.Stop(); if (halka != null) halka.gameObject.SetActive(false);
        }
    }
}
