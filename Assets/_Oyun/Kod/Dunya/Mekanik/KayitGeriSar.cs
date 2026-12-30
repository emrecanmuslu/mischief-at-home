using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Kamera kaydı (Seviye 18 ve 40; yeniden tasarım 2026-12-15, kullanıcı kararı "açılış kaydı + gerçek seçim"):
    /// bölüm başlayınca 4 saniyelik geçmiş KENDİLİĞİNDEN bant gibi oynar: üstte "● KAYIT · 4 sn önce", altta işaretli bant ve
    /// ilerleyen okuma çizgisi, solda Oynat/Durdur, sağda CANLI (2026-12-16: kendiliğinden kapanmaz, bant sürüklenerek sarılır). Kedi animasyonla yürüyüp gelir, pati atar, anahtar yay çizerek saklandığı yere
    /// (çizme) düşer, kedi kadrajdan çıkar. Sonra "CANLI" yanar ve oyun başlar. Odada başka saklanma yerleri de vardır
    /// (sahteYerler: ayakkabı kutusu, sırt çantası); boş çıkan yer yalnız zaman kaybettirir. Kayıt sol alttaki "▶ KAYIT"
    /// düğmesiyle yeniden izlenebilir. Arayüz yalnız bölüm etkinken kurulur (ana ekrandaki canlı pencerede görünmez). Update yok.
    /// </summary>
    public class KayitGeriSar : MonoBehaviour, IDokunulur, ITestCozum, IBaslangicDurumu
    {
        public string kediKimlik = "kedi", esyaKimlik = "anahtar", sakliKimlik = "cizme";
        [Tooltip("Boş saklanma yerleri (DokunEsya kimlikleri): açılınca içleri boş çıkar")]
        public string[] sahteYerler = new string[0];
        [Tooltip("Eşyanın 4 sn önce durduğu yer (dünya)")]
        public Vector3 esyaEskiYer;
        [Tooltip("Kedinin geçmişte geldiği ve çıktığı yerler (dünya)")]
        public Vector3 kediGeldi, kediGitti;
        const float Sure = 4f;
        RectTransform dugme, ekran; bool oynuyor, ilkKez = true; Coroutine bekle;
        RectTransform okuma; TMPro.TMP_Text sayac; float bantGen;
        readonly System.Collections.Generic.List<Renderer> gizli = new(); GameObject gizliBalon; System.Action geriYukle;

        /// Yerleşim durumu (Dünya 2, 2026-12-19): "kedi=kedi;esya=anahtar;sakli=cizme2;sahte=cizme1,cizme3;eski=x,y,z;geldi=x,y,z;gitti=x,y,z".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("kedi", out var v)) kediKimlik = v;
            if (d.TryGetValue("esya", out v)) esyaKimlik = v;
            if (d.TryGetValue("sakli", out v)) sakliKimlik = v;
            if (d.TryGetValue("sahte", out v)) sahteYerler = DurumMetni.Liste(v);
            if (d.TryGetValue("eski", out v)) esyaEskiYer = DurumMetni.Vektor(v, esyaEskiYer);
            if (d.TryGetValue("geldi", out v)) kediGeldi = DurumMetni.Vektor(v, kediGeldi);
            if (d.TryGetValue("gitti", out v)) kediGitti = DurumMetni.Vektor(v, kediGitti);
        }

        void Start()
        {
            foreach (var id in sahteYerler)
                if (Etkilesimli.Bul(id) is DokunEsya d) { d.icindekiler = new string[0]; d.degisti.AddListener(a => { if (a) Bos(d.transform); }); }
            if (Etkilesimli.Bul(esyaKimlik) is Etkilesimli an0) { et = an0.transform; AnahtarGorunsun(false); }
            if (Etkilesimli.Bul(sakliKimlik) is DokunEsya sd)
            {
                // saklı yer kayıttaki eşyayı bırakır (A3b regresyon: S60'ta eşya araba, çizmenin hazır içeriği "anahtar" kalıyordu;
                // çizme açılınca araba kilitli kalıp alınamıyordu)
                if (sd.icindekiler == null || System.Array.IndexOf(sd.icindekiler, esyaKimlik) < 0)
                    sd.icindekiler = sd.icindekiler == null ? new[] { esyaKimlik } : System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Append(sd.icindekiler, esyaKimlik));
                sd.degisti.AddListener(a => { if (a) { sakliAcildi = true; AnahtarGorunsun(true); } });
            }
            bekle = StartCoroutine(Basinca());
        }

        bool oyuncuDokundu;
        void OyuncuOlayi(Olay o) { if (o.tur == OlayTuru.Alindi || o.tur == OlayTuru.Dokunuldu) oyuncuDokundu = true; }

        /// Bölüm gerçekten başlayınca (görev kartı kapandı, zaman akıyor) kayıt kendiliğinden oynar.
        IEnumerator Basinca()
        {
            var w = new WaitForSecondsRealtime(0.2f);
            while (BolumYoneticisi.Etkin == null || !BolumYoneticisi.Etkin.Aktif || Time.timeScale <= 0f || KecePopUp.Acik) yield return w;
            // oyuncu bu arada bir eşyaya dokunur/alırsa kayıt kendiliğinden açılıp işini bölmez (2026-12-16 mobil test);
            // kayıt sol alttaki düğmeyle yine izlenir
            oyuncuDokundu = false; Olaylar.Oldu += OyuncuOlayi;
            yield return new WaitForSecondsRealtime(0.4f); // bölüm başı hedef vurgusu kayıt bölümünde yok: kayıt açılışın kendisi
            Olaylar.Oldu -= OyuncuOlayi;
            if (BenimBolumum && !oyuncuDokundu) Oynat();
            bekle = null;
        }

        void OnDestroy()
        {
            Olaylar.Oldu -= OyuncuOlayi;
            if (bekle != null) StopCoroutine(bekle);
            if (surucu.isAlive) surucu.Stop();
            if (dugme != null) Destroy(dugme.gameObject);
            if (ekran != null) Destroy(ekran.gameObject);
            if (oynuyor) { Time.timeScale = 1f; Dokunma.Kilitli = false; geriYukle?.Invoke(); Goster(); }
        }

        /// Kayıt için gizlenen çocuk ve balon geri gelir (kayıt yarıda kesilse de: bölüm kapanırken).
        void Goster()
        {
            foreach (var r in gizli) if (r != null) r.enabled = true;
            gizli.Clear();
            if (gizliBalon != null) gizliBalon.SetActive(true);
            gizliBalon = null;
        }

        public bool Oynuyor => oynuyor;
        /// Yalnız etkin bölümün kaydı oynar (ana ekrandaki canlı penceredeki başka bölümün kaydı oynayıp çocuğu gizliyordu).
        bool BenimBolumum { get { var y = BolumYoneticisi.Etkin; return y != null && y.Aktif && (y.bolumKok == null || transform.IsChildOf(y.bolumKok)); } }
        static KayitGeriSar acikOlan;
        /// Kayıt izlenirken mola verilebilir (2026-12-16). Kod incelemesi Y3 (2026-12-22): mola (düğme ya da arka plana geçiş) kaydı
        /// kapatır, canlıya döner: zaman ve dokunma kilidi kayıttan önceki hâline gelir, mola düğmeleri tepki verir (eskiden kilit
        /// altında kalıyordu, iOS'ta çıkış yoktu). Kayıt sol alttaki "KAYDI İZLE" ile yeniden izlenir.
        public static bool Acik => acikOlan != null && acikOlan.oynuyor;
        public static void MolaVerildi() { if (Acik) acikOlan.CanliyaDon(); }
        public void Dokun() => Oynat();

        /// Otomatik test: kayıt açıksa canlıya döner (kayıt artık kendiliğinden kapanmıyor).
        public void TestCoz() { if (oynuyor) CanliyaDon(); else Oynat(); }

        /// Boş çıkan saklanma yeri: toz, boş tık, "yok" titreşimi (zaman kaybı; ceza yok).
        void Bos(Transform t)
        {
            Ses.Cal3B(Ses.Tur.Ret, t.position, 0.6f, 1f, 8f);
            Parcacik.Tutam(t.position + Vector3.up * 0.25f, new Color(0.85f, 0.80f, 0.72f), 5, 0.3f, 0.15f, 0.05f, 0.8f);
            Titresim.Cal(Titresim.Tur.Uyari);
            Mekanik.Durt(dugme, 0.2f, 0.4f, 6); // "kayda bir daha bak"
        }

        // ------------------------------------------------------------------ tekrar düğmesi (sol alt)
        void DugmeKur()
        {
            if (dugme != null) { dugme.gameObject.SetActive(true); return; }
            dugme = Mekanik.Kece("KayitDugmesi", Mekanik.Katman, new Vector2(280, Mekanik.AltDugmeBoy), new Color(0.20f, 0.16f, 0.14f, 0.85f), 46); // 2026-12-30: küçük görünüş, dokunma payı 120 px
            dugme.anchoredPosition = KameraDegistirici.KamSaginaYer(dugme.sizeDelta); // sol alt (KAM varsa onun sağı), köşe çizgisinin altında
            StartCoroutine(DugmeYeri());
            var k = dugme.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            Mekanik.DokunmaPayi(dugme);
            var nokta = Mekanik.Kece("Nokta", dugme, new Vector2(22, 22), new Color(0.95f, 0.30f, 0.25f), 11, false, false);
            nokta.anchoredPosition = new Vector2(-105, 0);
            var y = Mekanik.Yazi("Yazi", dugme, new Vector2(200, 70), new Vector2(18, 0), Mekanik.AltDugmeYazi, Color.white, Dil.T("kayit.tekrar2", "KAYDI İZLE"));
            y.enableAutoSizing = true; y.fontSizeMin = 22; y.fontSizeMax = Mekanik.AltDugmeYazi;
            dugme.gameObject.AddComponent<Button>().onClick.AddListener(Oynat);
            dugme.localScale = Vector3.zero; Tween.Scale(dugme, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        /// KAM düğmesi sonradan çıkabilir, kadraj kayarak gelir: yer 0,25 sn'de bir izlenir (yalnız düğme varken; bellek ayırmaz).
        IEnumerator DugmeYeri()
        {
            var w = new WaitForSecondsRealtime(0.25f);
            while (dugme != null)
            {
                if (dugme.gameObject.activeSelf) dugme.anchoredPosition = KameraDegistirici.KamSaginaYer(dugme.sizeDelta);
                yield return w;
            }
        }

        // ------------------------------------------------------------------ oynatma
        // Telefon testi 2026-12-16: kayıt kendiliğinden kapanmaz; bant sürüklenerek ileri/geri sarılır, Oynat/Durdur ve CANLI
        // düğmeleri var. Her şey oynatma zamanından hesaplanır (Kare): kedinin yeri ve yürüyüş adımı gidilen yola kilitli
        // (kayma yok), anahtar çizmenin İÇİNE düşer ve canlıda görünmez; oyuncu çizmeye dokununca çıkar.
        const float YuruHiz = 1.1f; // kayıttaki kedinin yürüme hızı (m/sn)
        static readonly int YuruH = Animator.StringToHash("Yuru"), PatiH = Animator.StringToHash("Pati"), BostaH = Animator.StringToHash("Bosta");
        Transform kt, et; Animator an; Rigidbody kediRb; AnimatorCullingMode anKul; Vector3 varis, sakliYer, kediYerC; Quaternion kediDonC;
        float tA, tP, tK, tB, toplam, adimBoy = 0.45f, zaman, oncekiZaman; bool caliyor;
        float onceZaman = 1f; bool onceKilit; Tween surucu; TMPro.TMP_Text oynatYazi;

        public void Oynat()
        {
            if (oynuyor || KecePopUp.Acik || !BenimBolumum) return;
            var kedi = Etkilesimli.Bul(kediKimlik); var esya = Etkilesimli.Bul(esyaKimlik); var sakli = Etkilesimli.Bul(sakliKimlik);
            if (sakli == null) return;
            oynuyor = true; acikOlan = this;
            onceZaman = Time.timeScale; onceKilit = Dokunma.Kilitli;
            Time.timeScale = 0f; Dokunma.Kilitli = true;
            Ses.Cal(Ses.Tur.GeriSarma, 0.9f); // kaset geri sarma "vızzt"
            ArayuzKur();
            // geçmişte çocuk orada değildi: kayıt boyunca çocuk ve düşünce balonu görünmez (kaydı örtmesin)
            var cocuk = BolumYoneticisi.Etkin.cocuk != null ? BolumYoneticisi.Etkin.cocuk : FindFirstObjectByType<Cocuk>();
            gizli.Clear();
            if (cocuk != null) foreach (var r in cocuk.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; gizli.Add(r); }
            var balon = FindFirstObjectByType<KamerayaBak>();
            gizliBalon = balon != null && balon.gameObject.activeSelf ? balon.gameObject : null;
            if (gizliBalon != null) gizliBalon.SetActive(false);

            kt = kedi != null ? kedi.transform : null; kediYerC = kt != null ? kt.position : Vector3.zero; kediDonC = kt != null ? kt.rotation : Quaternion.identity;
            var hv = kedi != null ? kedi.GetComponent<Hayvan>() : null; bool hvAcik = hv != null && hv.enabled; if (hv != null) hv.enabled = false;
            an = hv != null && hv.animator != null ? hv.animator : kt != null ? kt.GetComponentInChildren<Animator>() : null;
            var anKip = an != null ? an.updateMode : AnimatorUpdateMode.Normal; float anHiz = an != null ? an.speed : 1f;
            float pati = 0.6f;
            if (an != null)
            {
                // kayıt boyunca hayvan animasyonu elle sürülür (hız 0, kare kare); adım boyu oyundaki yürüyüşten: hız 2,6 m/sn, animasyon 1,2 kat
                // klip uzunluğu hız 1'de ölçülür (hız 0'da uzunluk sonsuz çıkıyor, yürüyüş ilk karede donuyordu)
                an.updateMode = AnimatorUpdateMode.UnscaledTime; an.speed = 1f;
                an.Play(YuruH, 0, 0f); an.Update(0f); float lY = an.GetCurrentAnimatorStateInfo(0).length;
                // adım boyu (bir yürüyüş döngüsünde gidilen yol) kedinin gövde uzunluğundan: dört ayaklı yürüyüşte ~1,4 gövde
                var gb = new Bounds(kt.position, Vector3.zero); foreach (var r in kt.GetComponentsInChildren<Renderer>()) gb.Encapsulate(r.bounds);
                float govde = Mathf.Max(gb.size.x, gb.size.z);
                adimBoy = Mathf.Clamp(govde * 1.4f, 0.3f, 1.2f);
                an.Play(PatiH, 0, 0f); an.Update(0f); float lP = an.GetCurrentAnimatorStateInfo(0).length;
                if (lP > 0.05f && lP < 10f) pati = Mathf.Clamp(lP, 0.4f, 1.2f);
                an.speed = 0f; anKul = an.cullingMode; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            // fizik gövdesinin yumuşatması kayıtta kapanır: açıkken oyun dururken kediyi her kare başlangıç yerine geri yazıyordu
            kediRb = kt != null ? kt.GetComponent<Rigidbody>() : null;
            var rbKip = kediRb != null ? kediRb.interpolation : RigidbodyInterpolation.None;
            if (kediRb != null) kediRb.interpolation = RigidbodyInterpolation.None;
            et = esya != null ? esya.transform : null;
            Vector3 etYer = et != null ? et.position : Vector3.zero;
            sakliYer = sakli.transform.position + Vector3.up * 0.15f;
            if (et != null) { et.gameObject.SetActive(true); AnahtarGorunsun(true); }
            geriYukle = () =>
            {
                if (kt != null) { kt.position = kediYerC; kt.rotation = kediDonC; }
                if (kediRb != null) { kediRb.position = kediYerC; kediRb.rotation = kediDonC; kediRb.interpolation = rbKip; }
                if (an != null) { an.updateMode = anKip; an.speed = anHiz; an.cullingMode = anKul; an.Play(BostaH, 0, 0f); }
                if (hv != null) hv.enabled = hvAcik;
                if (et != null) { et.position = etYer; AnahtarGorunsun(sakliAcildi); } // çizme açılmadıysa anahtar içinde, görünmez
            };
            // zaman çizelgesi: kedi gelir (yürü) → pati → anahtar çizmeye uçar → kedi gider
            varis = Varis();
            tA = kt != null ? Vector3.Distance(kediGeldi, varis) / YuruHiz : 0f;
            tP = kt != null ? pati : 0f;
            tK = tA + tP * 0.45f;                    // patinin vuruş anında anahtar kalkar
            tB = Mathf.Max(tA + tP, tK + 0.8f) + 0.1f; // anahtar düşünce kedi gider
            toplam = tB + (kt != null ? Vector3.Distance(varis, kediGitti) / YuruHiz : 0f) + 0.3f;
            oncekiZaman = -1f; Kare(0f);
            Oynat(0f);
            // kamera kayıt sahnesine döner (mobil test 3, S18): eskiden kameraya hiç dokunulmuyordu; bölüm başı takibi görünmeyen
            // çocuğa kilitli kalıp kamerayı aşağıda tutuyordu, kedi kadraj dışında yürüyordu. Yalnız döner (otomatik zoom yok).
            var ek = BolumYoneticisi.Etkin.evKamerasi;
            if (ek != null)
            {
                ek.BaslangicTakipKapat();
                kayitOnceBakis = ek.BakisAl(); kayitKamera = true;
                ek.Don(ek.OdakBakisi(esyaEskiYer, sakliYer, kediGeldi, varis), 0.6f);
            }
        }
        EvKamerasi.Bakis kayitOnceBakis; bool kayitKamera;
        static readonly Collider[] engelTampon = new Collider[16];

        /// Kedinin pati atmak için durduğu yer (mobil test 3, D1-28 Seviye 18: kedi konsolun içine ~10 cm giriyordu; D1-11 Seviye 40:
        /// kulenin içine yürüyordu). Uzaklık yatay düzlemde ölçülür (eskiden yükseklik de sayılıyor, yüksekteki eşyada kedi mobilyanın
        /// içine kadar yürüyordu). Kedinin gövde kutusu (eşyaya dönük) bir mobilyaya ya da eşyaya giriyorsa eşyanın çevresinde, geliş
        /// yönüne yakın (±60°) ve eşyaya en yakın boş yer aranır (0,35-1,3 m; oda sınırı içinde). Kayıt başında bir kez, fizik sorgusu
        /// en çok ~170 kutu.
        Vector3 Varis()
        {
            var hedef = new Vector3(esyaEskiYer.x, kediGeldi.y, esyaEskiYer.z);
            float uz = Vector3.Distance(kediGeldi, hedef);
            var duz = Vector3.MoveTowards(kediGeldi, hedef, Mathf.Max(0f, uz - 0.35f));
            var bc = kt != null ? kt.GetComponent<BoxCollider>() : null;
            if (bc == null || uz < 0.4f) return duz;
            var olcek = kt.lossyScale; var yari = Vector3.Scale(bc.size, olcek) * 0.5f; var orta = Vector3.Scale(bc.center, olcek);
            yari.y -= 0.01f; orta.y += 0.01f; // kutunun altı 2 cm yukarıda: zemine ve halıya değmez, 5 cm'lik kule tabanı sayılır
            var v = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.Veri : null;
            var sinir = v != null ? v.odaSiniri : Vector4.zero;
            var gelis = (kediGeldi - hedef) / uz;
            for (float r = 0.35f; r <= Mathf.Min(1.3f, uz) + 0.001f; r += 0.05f)
                for (int i = 0; i < 9; i++)
                {
                    float aci = ((i + 1) / 2) * 15f * (i % 2 == 0 ? 1f : -1f); // 0, -15, 15, -30, 30 … ±60
                    var yon = Quaternion.Euler(0f, aci, 0f) * gelis; var p = hedef + yon * r;
                    if (sinir != Vector4.zero && (p.x < sinir.x + 0.2f || p.x > sinir.y - 0.2f || p.z < sinir.z + 0.2f || p.z > sinir.w - 0.2f)) continue;
                    if (Bos(p, Quaternion.LookRotation(-yon), orta, yari)) return p;
                }
            return duz;
        }

        bool Bos(Vector3 p, Quaternion don, Vector3 orta, Vector3 yari)
        {
            int n = Physics.OverlapBoxNonAlloc(p + don * orta, yari, engelTampon, don, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = engelTampon[i].transform;
                if (c.IsChildOf(kt) || (et != null && c.IsChildOf(et))) continue;
                return false;
            }
            return true;
        }

        /// Bant zamanı (sn) → sahne. Oynatırken ileri geçilen anlarda sesler çalar; sararken çalmaz.
        void Kare(float t)
        {
            zaman = t;
            bool ileri = caliyor && t > oncekiZaman;
            if (kt != null)
            {
                Vector3 yon; float yol; int durum;
                if (t < tA) { float u = tA > 0f ? t / tA : 1f; kt.position = Vector3.Lerp(kediGeldi, varis, u); yon = varis - kediGeldi; yol = Vector3.Distance(kediGeldi, varis) * u; durum = 0; }
                else if (t < tB) { kt.position = varis; yon = esyaEskiYer - varis; yol = 0f; durum = t < tA + tP ? 1 : 2; }
                else { float d = Vector3.Distance(varis, kediGitti); float u = d > 0.001f ? Mathf.Clamp01((t - tB) * YuruHiz / d) : 1f; kt.position = Vector3.Lerp(varis, kediGitti, u); yon = kediGitti - varis; yol = d * u; durum = 0; }
                kt.rotation = Quaternion.LookRotation(Duz(yon));
                if (kediRb != null) { kediRb.position = kt.position; kediRb.rotation = kt.rotation; }
                if (an != null && an.isActiveAndEnabled)
                {
                    if (durum == 0) an.Play(YuruH, 0, Mathf.Repeat(yol / adimBoy, 1f));
                    else if (durum == 1) an.Play(PatiH, 0, Mathf.Clamp01((t - tA) / tP));
                    else an.Play(BostaH, 0, 0f);
                    an.Update(0f);
                }
                if (ileri && oncekiZaman < tA && t >= tA) Ses.Cal3B(Ses.Tur.Kedi, kt.position, 0.6f);
            }
            if (et != null)
            {
                float u = Mathf.Clamp01((t - tK) / 0.8f);
                var tepe = (esyaEskiYer + sakliYer) * 0.5f + Vector3.up * 0.45f;
                et.position = u <= 0f ? esyaEskiYer : u < 0.5f ? Vector3.Lerp(esyaEskiYer, tepe, Ease01(u * 2f, true)) : Vector3.Lerp(tepe, sakliYer, Ease01((u - 0.5f) * 2f, false));
                AnahtarGorunsun(u < 1f); // çizmenin içine düştü: görünmez
                if (ileri && oncekiZaman < tK && t >= tK) Ses.Cal3B(Ses.Tur.Zipla, esyaEskiYer, 0.7f, 1.4f);
                if (ileri && oncekiZaman < tK + 0.8f && t >= tK + 0.8f) { Ses.Cal3B(Ses.Tur.CarpmaPlastik, sakliYer, 0.8f, 1.3f); var st = Etkilesimli.Bul(sakliKimlik); if (st != null) Tween.PunchScale(st.transform, st.transform.localScale * 0.12f, 0.3f, 6, useUnscaledTime: true); }
            }
            oncekiZaman = t;
            Bant(toplam > 0f ? t / toplam : 1f);
        }

        static float Ease01(float x, bool cikis) => cikis ? 1f - (1f - x) * (1f - x) : x * x;

        void Oynat(float bas)
        {
            if (surucu.isAlive) surucu.Stop();
            if (bas >= toplam - 0.01f) bas = 0f; // sondaysa baştan
            caliyor = true; oncekiZaman = bas; OynatYaz();
            surucu = Tween.Custom(this, bas, toplam, toplam - bas, (g, x) => g.Kare(x), Ease.Linear, useUnscaledTime: true)
                .OnComplete(this, g => { g.caliyor = false; g.OynatYaz(); }); // sonda durur, kendiliğinden kapanmaz
        }

        void Durdur() { if (surucu.isAlive) surucu.Stop(); caliyor = false; OynatYaz(); }

        void OynatDurdur() { if (!oynuyor) return; Ses.Cal(Ses.Tur.Bas); if (caliyor) Durdur(); else Oynat(zaman); }

        void OynatYaz() { if (oynatYazi != null) oynatYazi.text = caliyor ? Dil.T("kayit.durdur", "Durdur") : Dil.T("kayit.oynat", "Oynat"); }

        /// Bant sürüklenince: oynatma durur, o ana sarılır.
        void Sar(float x)
        {
            if (!oynuyor) return;
            if (caliyor) Durdur();
            Kare(Mathf.Clamp01(x) * toplam);
        }

        /// CANLI: kayıttan çıkılır, her şey canlı yerine döner.
        void CanliyaDon()
        {
            if (!oynuyor) return;
            Ses.Cal(Ses.Tur.Bas);
            if (surucu.isAlive) surucu.Stop();
            caliyor = false;
            geriYukle?.Invoke(); geriYukle = null;
            Goster();
            Canli(onceZaman, onceKilit);
        }

        bool sakliAcildi;
        readonly System.Collections.Generic.List<Renderer> anahtarR = new();
        void AnahtarGorunsun(bool a)
        {
            if (et == null) return;
            if (anahtarR.Count == 0) et.GetComponentsInChildren(true, anahtarR);
            foreach (var r in anahtarR) if (r != null && r.enabled != a) r.enabled = a;
        }

        void Canli(float onceZaman, bool onceKilit)
        {
            Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit;
            oynuyor = false;
            Tween.StopAll(this);
            var e = ekran; ekran = null; okuma = null; sayac = null; oynatYazi = null;
            if (e != null)
            {
                // "● CANLI" yanar, perde yumuşakça kalkar
                var rozet = e.Find("Rozet");
                if (rozet != null)
                {
                    var y = rozet.GetComponentInChildren<TMPro.TMP_Text>(); if (y != null) y.text = Dil.T("kayit.canli", "CANLI");
                    var n = rozet.Find("Nokta");
                    if (n != null && n.TryGetComponent<Kece>(out var nk)) { Tween.StopAll(nk.Govde); if (nk.Govde != null) nk.Govde.color = new Color(0.45f, 0.80f, 0.40f); }
                }
                var b = e.Find("Bant"); if (b != null) b.gameObject.SetActive(false);
                var cg = e.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false;
                Tween.Alpha(cg, 0f, 0.5f, startDelay: 0.6f, useUnscaledTime: true).OnComplete(e, x => { if (x != null) Destroy(x.gameObject); });
            }
            Ses.Cal(Ses.Tur.Tik, 0.8f);
            // kamera kayıttan önceki bakışa (ilk kayıtta bölüm başı kadrajı: çocuk + hedef) yumuşakça döner; ilk kayıttan sonra
            // bölüm başı takibi yeniden başlar (çocuk ilk hedefine giderken kadrajda kalsın)
            var ek = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.evKamerasi : null;
            if (ek != null && kayitKamera)
            {
                kayitKamera = false; bool ilk = ilkKez;
                ek.Don(kayitOnceBakis, 0.8f, () => { if (ilk && ek != null) ek.BaslangicTakip(); });
            }
            if (ilkKez) { ilkKez = false; Olaylar.Yayinla(OlayTuru.Dokunuldu, "kayit", "izlendi"); }
            DugmeKur();
        }

        // ------------------------------------------------------------------ bant arayüzü
        void ArayuzKur()
        {
            if (dugme != null) dugme.gameObject.SetActive(false);
            ekran = Mekanik.Duz("KayitPerde", Mekanik.Katman, Vector2.zero, new Color(0.55f, 0.42f, 0.25f, 0.28f));
            ekran.anchorMin = Vector2.zero; ekran.anchorMax = Vector2.one; ekran.offsetMin = ekran.offsetMax = Vector2.zero;
            ekran.SetSiblingIndex(0);
            var eg = ekran.GetComponent<UnityEngine.UI.Graphic>(); if (eg != null) eg.raycastTarget = false; // mola düğmesi basılabilsin
            for (int i = 0; i < 24; i++)
            {
                var c = Mekanik.Duz("Tarama", ekran, new Vector2(0, 3), new Color(0, 0, 0, 0.12f));
                c.anchorMin = new Vector2(0, i / 24f); c.anchorMax = new Vector2(1, i / 24f); c.sizeDelta = new Vector2(0, 3);
                var cg0 = c.GetComponent<UnityEngine.UI.Graphic>(); if (cg0 != null) cg0.raycastTarget = false;
            }
            // üst rozet: ● KAYIT · 4 sn önce (nokta yanıp söner)
            var rozet = Mekanik.Kece("Rozet", ekran, new Vector2(560, 100), new Color(0.2f, 0.16f, 0.14f, 0.88f), 50);
            rozet.anchorMin = rozet.anchorMax = new Vector2(0.5f, 1f); rozet.anchoredPosition = new Vector2(0, -470); // görev kartının altında
            var nokta = Mekanik.Kece("Nokta", rozet, new Vector2(28, 28), new Color(0.95f, 0.30f, 0.25f), 14, false, false);
            nokta.anchoredPosition = new Vector2(-220, 0);
            var ng = nokta.GetComponent<Kece>().Govde;
            if (ng != null) Tween.Alpha(ng, 0.15f, 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            var ry = Mekanik.Yazi("Yazi", rozet, new Vector2(440, 80), new Vector2(22, 0), 40, Color.white, Dil.T("kayit.oynuyor", "KAYIT · 4 sn önce"));
            ry.enableAutoSizing = true; ry.fontSizeMin = 22; ry.fontSizeMax = 40;
            rozet.localScale = Vector3.one * 0.6f; Tween.Scale(rozet, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            // görev kartı iki-üç satıra açılınca rozete biniyordu (S40, A2 notu): rozet kartın altında kalır, kart küçülünce geri çıkar
            var kac = rozet.gameObject.AddComponent<UstKartaBinme>(); kac.kart = OyunAkisi.GorevKartiRT; kac.tabanY = -470f;

            // alt bant: Oynat/Durdur, sürüklenebilir işaretli şerit ve sayaç, CANLI
            var bant = Mekanik.Kece("Bant", ekran, new Vector2(960, 150), new Color(0.2f, 0.16f, 0.14f, 0.88f), 40);
            bant.anchorMin = bant.anchorMax = new Vector2(0.5f, 0f); bant.anchoredPosition = new Vector2(0, 420); // ipucu düğmesinin üstünde
            var ku = KameraDegistirici.AltKoseUst(); // kadrajın alt köşe çizgilerine binmesin: onların üstünde
            if (ku.HasValue) bant.anchoredPosition = new Vector2(0, ku.Value + Mekanik.Katman.rect.height * 0.5f + 24f + 75f);
            var serit = Mekanik.Duz("Serit", bant, new Vector2(500, 10), new Color(1f, 1f, 1f, 0.35f));
            serit.anchoredPosition = new Vector2(-10, -14); bantGen = 500f;
            for (int i = 0; i <= 8; i++)
            {
                bool buyuk = i % 2 == 0;
                var t = Mekanik.Duz("Isaret", serit, new Vector2(4, buyuk ? 34 : 20), new Color(1f, 1f, 1f, buyuk ? 0.75f : 0.45f));
                t.anchorMin = t.anchorMax = new Vector2(i / 8f, 0.5f); t.anchoredPosition = Vector2.zero;
            }
            okuma = Mekanik.Duz("Okuma", serit, new Vector2(8, 56), new Color(0.95f, 0.30f, 0.25f));
            okuma.anchorMin = okuma.anchorMax = new Vector2(0f, 0.5f); okuma.anchoredPosition = Vector2.zero;
            // sürükleme alanı: şeridin üstünde geniş, görünmez dokunma bölgesi
            var tut = Mekanik.Duz("Tutamak", bant, new Vector2(540, 130), new Color(1f, 1f, 1f, 0.001f));
            tut.anchoredPosition = new Vector2(-10, 0);
            var g0 = tut.GetComponent<UnityEngine.UI.Graphic>(); if (g0 != null) g0.raycastTarget = true;
            var sr = tut.gameObject.AddComponent<BantSurukle>(); sr.serit = serit; sr.sarildi = Sar;
            sayac = Mekanik.Yazi("Sayac", bant, new Vector2(500, 44), new Vector2(-10, 36), 30, new Color(1f, 1f, 1f, 0.85f), "");
            var oy = Mekanik.Kece("Oynat", bant, new Vector2(170, 96), new Color(0.45f, 0.62f, 0.52f), 48, false, false);
            oy.anchoredPosition = new Vector2(-375, 0);
            var ok = oy.GetComponent<Kece>(); if (ok.Govde != null) ok.Govde.raycastTarget = true;
            oynatYazi = Mekanik.Yazi("Yazi", oy, new Vector2(150, 80), Vector2.zero, 34, Color.white, "");
            oynatYazi.enableAutoSizing = true; oynatYazi.fontSizeMin = 18; oynatYazi.fontSizeMax = 34;
            oy.gameObject.AddComponent<Button>().onClick.AddListener(OynatDurdur);
            var atla = Mekanik.Kece("Canli", bant, new Vector2(180, 96), new Color(0.93f, 0.72f, 0.28f), 48, false, false);
            atla.anchoredPosition = new Vector2(375, 0);
            var ak = atla.GetComponent<Kece>(); if (ak.Govde != null) ak.Govde.raycastTarget = true;
            var ay = Mekanik.Yazi("Yazi", atla, new Vector2(160, 80), Vector2.zero, 34, Color.white, Dil.T("kayit.canli", "CANLI"));
            ay.enableAutoSizing = true; ay.fontSizeMin = 18; ay.fontSizeMax = 34;
            atla.gameObject.AddComponent<Button>().onClick.AddListener(CanliyaDon);
            OynatYaz();
            Bant(0f);
        }

        void Bant(float x)
        {
            if (okuma != null) okuma.anchoredPosition = new Vector2(bantGen * x, 0f);
            if (sayac != null) sayac.text = Dil.F("kayit.sayac", "{0} sn önce", Mathf.CeilToInt(Sure * (1f - x)));
        }

        static Vector3 Duz(Vector3 v) { v.y = 0; return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward; }
    }

    /// Kayıt bandı: basılıp sürüklenince okuma çizgisi parmağı izler (0..1).
    public class BantSurukle : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IDragHandler
    {
        public RectTransform serit; public System.Action<float> sarildi;
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) => Bildir(e);
        public void OnDrag(UnityEngine.EventSystems.PointerEventData e) => Bildir(e);
        void Bildir(UnityEngine.EventSystems.PointerEventData e)
        {
            if (serit == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(serit, e.position, e.pressEventCamera, out var p)) return;
            sarildi?.Invoke((p.x - serit.rect.xMin) / Mathf.Max(1f, serit.rect.width));
        }

    }

    /// Üst rozet (ör. "KAYIT · 4 sn önce") üstteki görev kartının altında durur: kart açılıp uzayınca yumuşakça aşağı iner,
    /// kart küçülünce yerine (tabanY) döner. Yalnız rozet var olduğu sürece (kayıt bölümü) çalışır; bellek ayırmaz.
    public class UstKartaBinme : MonoBehaviour
    {
        public RectTransform kart; public float tabanY, bosluk = 18f;
        readonly Vector3[] kose = new Vector3[4];

        void LateUpdate()
        {
            var r = (RectTransform)transform; var ust = r.parent as RectTransform;
            float hedef = tabanY;
            if (kart != null && ust != null && kart.gameObject.activeInHierarchy)
            {
                kart.GetWorldCorners(kose);
                float kartAlt = ust.InverseTransformPoint(kose[0]).y; // kartın alt kenarı, üst katmanın yerelinde
                float yarim = r.rect.height * 0.5f;
                hedef = Mathf.Min(tabanY, kartAlt - ust.rect.yMax - bosluk - yarim);
            }
            var p = r.anchoredPosition;
            p.y = Mathf.Abs(p.y - hedef) < 0.5f ? hedef : Mathf.Lerp(p.y, hedef, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            r.anchoredPosition = p;
        }
    }
}
