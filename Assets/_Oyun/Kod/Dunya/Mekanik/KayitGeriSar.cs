using System.Collections;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Açılış kaydı (Seviye 18 ve 40, Dünya 2-3 kayıt bölümleri; yeniden tasarım 2026-12-15 "açılış kaydı + gerçek seçim",
    /// 2026-12-31 "gerçek saklama"): bölüm başlayınca kısa bir geçmiş KENDİLİĞİNDEN bant gibi oynar: üstte "● KAYIT · N sn önce",
    /// altta işaretli bant ve ilerleyen okuma çizgisi, solda Oynat/Durdur, sağda CANLI (kendiliğinden kapanmaz, bant sürüklenerek
    /// sarılır). Kedi çocuğun yol haritasında (NavMesh) eşyaların arasından yürüyüp gelir; eşya yüksekteyse patiyle aşağı düşürür,
    /// eşyayı AĞZINA alır, saklama yerine taşır ve bölüme göre değişen eylemi yapar (kullanıcı kararı 2026-12-31: yer de eylem de
    /// bölümden bölüme değişir):
    ///   Birak: kabın (çizme, ayakkabı kutusu, sırt çantası) içine bırakır;
    ///   It:    yere bırakıp patiyle mobilyanın (yatak, tezgâh) altına iter;
    ///   Gom:   çamaşır sepetine bırakıp patiyle çamaşırların altına gömer.
    /// Sonra saklama yerinden çıkıp gider. Kamera kayıt boyunca kediyi yumuşakça döner, saklama anında biraz yaklaşır, kedi gidince
    /// geri çekilir (güvenlik kamerası hissi). Odada boş saklanma yerleri de vardır (sahteYerler); boş çıkan yer yalnız zaman
    /// kaybettirir. Saklama yeri DokunEsya değilse (yatak, tezgâh, çamaşır sepeti) kayıt o mobilyaya dokunulur bir saklama yeri
    /// (DokunEsya, tek sefer) ekler: oyuncu dokununca eşya altından/çamaşırların arasından çıkıp süzülür. Kayıt sol alttaki
    /// "KAYDI İZLE" düğmesiyle yeniden izlenir. Arayüz yalnız bölüm etkinken kurulur. Update yok: oynatmayı Tween sürücüsü yapar,
    /// yol bir kez hesaplanır, her şey bant zamanından (t) hesaplanır (ileri/geri sarılabilir).
    /// </summary>
    public class KayitGeriSar : MonoBehaviour, IDokunulur, ITestCozum, IBaslangicDurumu
    {
        public enum Eylem { Birak, It, Gom }
        public string kediKimlik = "kedi", esyaKimlik = "anahtar", sakliKimlik = "cizme";
        [Tooltip("Kedinin saklama eylemi: Birak (kabın içine), It (mobilyanın altına), Gom (çamaşırın altına)")]
        public Eylem eylem = Eylem.Birak;
        [Tooltip("Saklama yeri DokunEsya değilse: bölümdeki mobilyanın prefab adı (Yatak, D2_CalismaTezgahi, CamasirSepeti); " +
                 "kayıt ona sakliKimlik adında dokunulur saklama yeri ekler")]
        public string sakliAd = "";
        [Tooltip("Boş saklanma yerleri (DokunEsya kimlikleri): açılınca içleri boş çıkar")]
        public string[] sahteYerler = new string[0];
        [Tooltip("Eşyanın kayıttan önce durduğu yer (dünya)")]
        public Vector3 esyaEskiYer;
        [Tooltip("Kedinin geçmişte geldiği ve çıktığı yerler (dünya)")]
        public Vector3 kediGeldi, kediGitti;
        RectTransform dugme, ekran; bool oynuyor, ilkKez = true; Coroutine bekle;
        RectTransform okuma; TMPro.TMP_Text sayac; float bantGen;
        readonly List<Renderer> gizli = new(); GameObject gizliBalon; System.Action geriYukle;

        /// Yerleşim durumu (Dünya 2, 2026-12-19; eylem/mobilya 2026-12-31):
        /// "kedi=kedi;esya=anahtar;sakli=yatakAlti;mobilya=Yatak;eylem=it;sahte=cizme;eski=x,y,z;geldi=x,y,z;gitti=x,y,z".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("kedi", out var v)) kediKimlik = v;
            if (d.TryGetValue("esya", out v)) esyaKimlik = v;
            if (d.TryGetValue("sakli", out v)) sakliKimlik = v;
            if (d.TryGetValue("mobilya", out v)) sakliAd = v;
            if (d.TryGetValue("eylem", out v)) eylem = v == "it" ? Eylem.It : v == "gom" ? Eylem.Gom : Eylem.Birak;
            if (d.TryGetValue("sahte", out v)) sahteYerler = DurumMetni.Liste(v);
            if (d.TryGetValue("eski", out v)) esyaEskiYer = DurumMetni.Vektor(v, esyaEskiYer);
            if (d.TryGetValue("geldi", out v)) kediGeldi = DurumMetni.Vektor(v, kediGeldi);
            if (d.TryGetValue("gitti", out v)) kediGitti = DurumMetni.Vektor(v, kediGitti);
        }

        void Start()
        {
            foreach (var id in sahteYerler)
                if (Etkilesimli.Bul(id) is DokunEsya d) { d.icindekiler = new string[0]; d.degisti.AddListener(a => { if (a) Bos(d.transform); }); }
            if (Etkilesimli.Bul(esyaKimlik) is Etkilesimli an0) { et = an0.transform; EsyaOlc(); AnahtarGorunsun(false); }
            sakliD = SakliYerBul();
            if (sakliD != null)
            {
                // saklı yer kayıttaki eşyayı bırakır (A3b regresyon: S60'ta eşya araba, çizmenin hazır içeriği "anahtar" kalıyordu;
                // çizme açılınca araba kilitli kalıp alınamıyordu)
                // kabın prefabdaki hazır içeriğinden (ayakkabı kutusunda "topuklu") bölümde olmayanlar düşer: çıkan eşya yana kaymasın
                var ic = new List<string>();
                if (sakliD.icindekiler != null) foreach (var k in sakliD.icindekiler) if (k != esyaKimlik && Etkilesimli.Bul(k) != null) ic.Add(k);
                ic.Add(esyaKimlik); sakliD.icindekiler = ic.ToArray();
                sakliD.degisti.AddListener(a =>
                {
                    if (!a) return;
                    sakliAcildi = true; AnahtarGorunsun(true);
                    if (eylem != Eylem.Birak) Parcacik.Tutam(sakliNokta + Vector3.up * 0.08f, new Color(0.85f, 0.80f, 0.72f), 7, 0.35f, 0.25f, 0.05f, 0.9f); // altından/çamaşırdan toz
                });
            }
            // canlıda eşya saklama yerinde durur: görünmez, fizik uyur (yatağın/sepetin çarpıştırıcısı onu dışarı itmesin)
            Planla();
            if (et != null && planVar)
            {
                et.position = sakliNokta;
                if (et.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.position = sakliNokta; }
            }
            bekle = StartCoroutine(Basinca());
        }

        /// Saklama yeri: bölümde DokunEsya olarak varsa o; yoksa (yatak, tezgâh, çamaşır sepeti) yerleşimdeki mobilyaya dokunulur
        /// saklama yeri eklenir (tek sefer; açılınca eşya mobilyanın kameraya bakan kenarının önünde süzülür). Bölüm başında bir kez.
        DokunEsya SakliYerBul()
        {
            if (Etkilesimli.Bul(sakliKimlik) is DokunEsya d) return d;
            if (string.IsNullOrEmpty(sakliAd) || transform.parent == null) return null;
            Transform m = null;
            // önceki bölümün nesneleri aynı kökte kapalı bekler (kare sonunda silinir): yalnız açık olan bu bölümündür
            foreach (Transform c in transform.parent) if (c.gameObject.activeSelf && (c.name == sakliAd || c.name == sakliAd + "(Clone)")) { m = c; break; }
            if (m == null) return null;
            var dk = m.gameObject.AddComponent<DokunEsya>();
            dk.tekSefer = true; dk.icindekiler = new string[0];
            dk.KimlikAyarla(sakliKimlik);
            if (eylem == Eylem.It)
            {
                // çıkış mesafesi: mobilyanın merkezinden kameraya bakan kenarına + 15 cm (eşya yatağın üstünde değil önünde süzülür)
                var b = Sinir(m); var ek = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.evKamerasi : null;
                var yon = ek != null ? ek.transform.position - m.position : -m.forward; yon.y = 0f; yon = yon.sqrMagnitude > 1e-4f ? yon.normalized : Vector3.back;
                float kenar = Mathf.Abs(yon.x) * b.extents.x + Mathf.Abs(yon.z) * b.extents.z + Vector3.Dot(b.center - m.position, yon);
                dk.cikisMesafe = Mathf.Max(0.16f, kenar + 0.15f);
            }
            return dk;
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

        // ------------------------------------------------------------------ plan (bölüm başında bir kez)
        // Kedinin üç yürüyüşü (gelir → eşyaya, eşyayla → saklama yerine, saklama yerinden → çıkar) çocuğun yol haritasında hesaplanır:
        // mobilyalar ve eşyalar arasından dolanır, içlerinden geçmez (ajan yarıçapı 0,28 m, kedinin yarı genişliği ~0,13 m).
        // Yol haritası noktayı bulamazsa (kedinin geldiği yer kapı ardında vb.) o uçta düz yürünür.
        sealed class Yol
        {
            public readonly List<Vector3> p = new(); readonly List<float> s = new(); public float L;
            public void Bitir() { s.Clear(); L = 0f; for (int i = 0; i < p.Count; i++) { if (i > 0) L += Vector3.Distance(p[i - 1], p[i]); s.Add(L); } }
            public Vector3 Nokta(float d)
            {
                if (p.Count == 0) return Vector3.zero;
                if (d <= 0f || p.Count == 1) return p[0];
                if (d >= L) return p[p.Count - 1];
                for (int i = 1; i < p.Count; i++)
                    if (d <= s[i]) { float seg = s[i] - s[i - 1]; return seg > 1e-5f ? Vector3.Lerp(p[i - 1], p[i], (d - s[i - 1]) / seg) : p[i]; }
                return p[p.Count - 1];
            }
            /// Yolun o noktadaki yönü: ±18 cm'lik kirişten (dönemeçte yön yumuşak döner, köşede kırılmaz).
            public Vector3 Yon(float d) { var v = Nokta(d + 0.18f) - Nokta(d - 0.18f); v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.zero; }
            /// Yolun sonunu m metre kısaltır (kedinin ağzı eşyanın üstüne gelsin).
            public void Kirp(float m)
            {
                float yeni = Mathf.Max(0f, L - m); var son = Nokta(yeni);
                for (int i = p.Count - 1; i > 0 && s[i] > yeni; i--) p.RemoveAt(i);
                if (Vector3.Distance(p[p.Count - 1], son) > 0.01f) p.Add(son);
                Bitir();
            }
        }

        const float YuruHiz = 1.15f; // kayıttaki kedinin yürüme hızı (m/sn)
        readonly Yol yolA = new(), yolB = new(), yolC = new();
        bool planVar, yuksek; float zemin, agiz = 0.24f, esyaTaban; Transform cene; DokunEsya sakliD;
        float kabUst, kalkAci;
        Vector3 durEski, durSakla, dusus, birakYer, gomUst, sakliNokta, yonEski, yonSakla, esyaMerkez; Quaternion esyaDon0 = Quaternion.identity;
        readonly List<Transform> camasir = new(); readonly List<Vector3> camasirYer = new(); readonly List<Quaternion> camasirDon = new();
        static NavMeshPath navYol;
        static NavMeshQueryFilter Filtre => new() { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };

        /// Eşyanın ölçüleri (görünmez olmadan önce): pivotun tabandan yüksekliği, görsel merkezi, canlıdaki duruşu.
        void EsyaOlc()
        {
            var b = Sinir(et);
            esyaTaban = Mathf.Clamp(et.position.y - b.min.y, 0f, 0.1f);
            esyaMerkez = et.InverseTransformPoint(b.center);
            esyaDon0 = et.rotation;
        }

        void Planla()
        {
            if (planVar) return;
            var kedi = Etkilesimli.Bul(kediKimlik); kt = kedi != null ? kedi.transform : null;
            if (sakliD == null && Etkilesimli.Bul(sakliKimlik) == null) return;
            planVar = true;
            zemin = kediGeldi.y;
            if (kt != null)
            {
                cene = Kemik(kt, "cu_cat_jaw") ?? Kemik(kt, "cu_cat_head");
                if (cene != null) agiz = Mathf.Clamp(kt.InverseTransformPoint(cene.position).z + 0.04f, 0.14f, 0.36f);
            }
            var ek = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.evKamerasi : null;
            var kam = ek != null ? ek.transform.position : esyaEskiYer + new Vector3(-2f, 2.5f, -2f);
            // 1) eşyaya: yerdeyse ağzı eşyanın üstüne gelecek kadar yaklaşır; yüksekteyse (konsol, komodin) mobilyanın dibine
            yuksek = esyaEskiYer.y - zemin > 0.15f;
            var eskiYer = new Vector3(esyaEskiYer.x, zemin, esyaEskiYer.z);
            if (!yuksek && NavMesh.SamplePosition(eskiYer, out _, 0.1f, Filtre)) { YolKur(yolA, kediGeldi, eskiYer); yolA.Kirp(agiz); durEski = yolA.Nokta(yolA.L); }
            else { durEski = Yanas(eskiYer, kediGeldi, kam, 0.2f); YolKur(yolA, kediGeldi, durEski); }
            yonEski = Duz(eskiYer - durEski, yolA.Yon(yolA.L));
            dusus = yuksek ? new Vector3(durEski.x, zemin + esyaTaban, durEski.z) + yonEski * agiz : esyaEskiYer;
            // 2) saklama yerine
            var st = sakliD != null ? sakliD.transform : Etkilesimli.Bul(sakliKimlik).transform;
            var sb = Sinir(st);
            var merkez = new Vector3(sb.center.x, zemin, sb.center.z);
            durSakla = Yanas(merkez, durEski, kam, Mathf.Max(0.2f, Mathf.Min(sb.extents.x, sb.extents.z)));
            YolKur(yolB, durEski, durSakla);
            yonSakla = Duz(merkez - durSakla, yolB.Yon(yolB.L));
            birakYer = durSakla + yonSakla * agiz; birakYer.y = zemin + esyaTaban;
            switch (eylem)
            {
                case Eylem.Birak:
                {
                    // çift parçalı kapta (bir çift çizme) kediye en yakın parçanın içi; kapak parçaları sayılmaz
                    var hb = sb; float enU = float.MaxValue; Renderer hr = null;
                    foreach (var r in st.GetComponentsInChildren<Renderer>(true))
                    {
                        // yalnız kabın boyu kadar uzun gövde parçaları (çizmenin konçu); kutunun duvar/taban parçaları sayılmaz
                        var rs = r.bounds.size;
                        if (r is ParticleSystemRenderer || rs.y < sb.size.y * 0.7f || Mathf.Min(rs.x, rs.z) < 0.05f) continue;
                        if (sakliD != null && ((sakliD.acikGorunum != null && r.transform.IsChildOf(sakliD.acikGorunum.transform)) || (sakliD.kapaliGorunum != null && r.transform.IsChildOf(sakliD.kapaliGorunum.transform)))) continue;
                        var f = r.bounds.center - durSakla; f.y = 0f;
                        if (f.sqrMagnitude < enU) { enU = f.sqrMagnitude; hb = r.bounds; hr = r; }
                    }
                    var hm = hb.center;
                    if (hr != null)
                    {
                        // iki tek tek gövde tek mesh ise (yan yana çizme: yerel en, derinliğin iki katı) kediye yakın olanın ortası
                        var lb = hr.localBounds; var ls = Vector3.Scale(lb.size, hr.transform.lossyScale);
                        if (ls.x > ls.z * 1.7f)
                        {
                            var sag = hr.transform.right; sag.y = 0f; sag.Normalize();
                            var mrk = hr.transform.TransformPoint(lb.center);
                            float isr = Vector3.Dot(durSakla - mrk, sag) >= 0f ? 1f : -1f;
                            hm = mrk + sag * (isr * ls.x * 0.25f);
                        }
                    }
                    sakliNokta = new Vector3(hm.x, sb.min.y + Mathf.Min(0.05f, sb.size.y * 0.25f) + esyaTaban, hm.z);
                    kabUst = sb.max.y;
                    break;
                }
                case Eylem.Gom:
                    gomUst = new Vector3(sb.center.x, sb.max.y - 0.03f, sb.center.z);
                    kabUst = sb.max.y;
                    sakliNokta = new Vector3(sb.center.x, sb.min.y + sb.size.y * 0.45f, sb.center.z);
                    camasir.Clear(); camasirYer.Clear(); camasirDon.Clear();
                    foreach (Transform c in st.GetComponentsInChildren<Transform>(true))
                        if (c.name.StartsWith("Camasir") || c.name.StartsWith("Corap")) { camasir.Add(c); camasirYer.Add(c.localPosition); camasirDon.Add(c.localRotation); }
                    break;
                default:
                    // mobilyanın altına: ön yüzünden 30 cm içeri, yerde
                    float giris = sb.IntersectRay(new Ray(new Vector3(durSakla.x, zemin + 0.05f, durSakla.z), yonSakla), out var g) ? Mathf.Max(0f, g) : agiz;
                    sakliNokta = durSakla + yonSakla * (giris + 0.3f); sakliNokta.y = zemin + esyaTaban;
                    break;
            }
            // kabın ağzı ağız hizasından yüksekse ne kadar doğrulacağı (çizme ~10°, çamaşır sepeti ~30°)
            float ceneY = cene != null ? kt.InverseTransformPoint(cene.position).y : 0.18f;
            kalkAci = eylem == Eylem.It ? 0f : Mathf.Clamp((kabUst - zemin - ceneY) * 90f, 0f, 30f);
            // 3) saklama yerinden çıkar
            YolKur(yolC, durSakla, kediGitti);
        }

        /// Hedefin (mobilya/kap/eşya) çevresinde kedinin durabileceği en yakın boş yer: yol haritasında halka halka aranır; aynı
        /// yakınlıktaki yerlerden kameraya bakan (kedi ve eylem görünsün) ve önceki yere yakın olan seçilir. Bir kez, ≤ ~300 sorgu.
        Vector3 Yanas(Vector3 hedef, Vector3 onceki, Vector3 kam, float rBas)
        {
            var f = Filtre; var kamYon = kam - hedef; kamYon.y = 0f; kamYon = kamYon.sqrMagnitude > 1e-4f ? kamYon.normalized : Vector3.back;
            Vector3 en = hedef; float enS = float.MaxValue, ilkR = -1f;
            for (float r = rBas; r <= rBas + 1.6f; r += 0.07f)
            {
                if (ilkR > 0f && r > ilkR + 0.15f) break; // en yakın halka + iki halka pay (kamera tarafı seçilebilsin)
                for (int i = 0; i < 16; i++)
                {
                    var yon = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;
                    if (!NavMesh.SamplePosition(hedef + yon * r, out var h, 0.05f, f)) continue;
                    // aynı halkada kameraya yan-önden görünen yer yeğlenir (kedi de kap da kadrajda, arkasında mobilya kalmaz)
                    float d = Vector3.Dot(yon, kamYon);
                    float s = (r - rBas) + Vector3.Distance(h.position, onceki) * 0.05f + Mathf.Abs(d - 0.5f) * 0.12f + (d < -0.2f ? 0.45f : 0f);
                    // kameradan kediye bakış bir mobilyaya takılıyorsa (ütü masasının altı gibi) o yer istenmez; yalnız planda, bir kez
                    if (s < enS && Physics.Linecast(kam, h.position + Vector3.up * 0.15f, out var engel, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                        && (engel.point - h.position).sqrMagnitude > 0.06f) s += 0.35f;
                    if (s < enS) { enS = s; en = h.position; }
                    if (ilkR < 0f) ilkR = r;
                }
            }
            if (ilkR < 0f && NavMesh.SamplePosition(hedef, out var h2, 2f, f)) en = h2.position;
            en.y = zemin; return en;
        }

        void YolKur(Yol y, Vector3 a, Vector3 b)
        {
            y.p.Clear(); a.y = b.y = zemin; y.p.Add(a);
            var f = Filtre;
            if (NavMesh.SamplePosition(a, out var ha, 1.2f, f) && NavMesh.SamplePosition(b, out var hb, 1.2f, f))
            {
                navYol ??= new NavMeshPath();
                if (NavMesh.CalculatePath(ha.position, hb.position, f, navYol) && navYol.status != NavMeshPathStatus.PathInvalid)
                    foreach (var c in navYol.corners) Ekle(y, new Vector3(c.x, zemin, c.z));
            }
            Ekle(y, b); y.Bitir();
        }

        static void Ekle(Yol y, Vector3 p) { if (y.p.Count == 0 || Vector3.Distance(y.p[y.p.Count - 1], p) > 0.03f) y.p.Add(p); }

        static Transform Kemik(Transform kok, string ad)
        {
            foreach (var t in kok.GetComponentsInChildren<Transform>(true)) if (t.name == ad) return t;
            return null;
        }

        static Bounds Sinir(Transform t)
        {
            var b = new Bounds(t.position, Vector3.zero); bool ilk = true;
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            return b;
        }

        // ------------------------------------------------------------------ oynatma
        // Telefon testi 2026-12-16: kayıt kendiliğinden kapanmaz; bant sürüklenerek ileri/geri sarılır, Oynat/Durdur ve CANLI
        // düğmeleri var. Her şey oynatma zamanından hesaplanır (Kare): kedinin yeri ve yürüyüş adımı gidilen yola kilitli
        // (kayma yok), eşya saklama yerinde görünmez olur ve canlıda görünmez kalır; oyuncu saklama yerine dokununca çıkar.
        static readonly int YuruH = Animator.StringToHash("Yuru"), PatiH = Animator.StringToHash("Pati"), BostaH = Animator.StringToHash("Bosta");
        Transform kt, et; Animator an; Rigidbody kediRb, etRb; AnimatorCullingMode anKul; Vector3 kediYerC; Quaternion kediDonC;
        float adimBoy = 0.45f, zaman, oncekiZaman, toplam, tP = 0.6f; bool caliyor;
        // zaman çizelgesi (sn): gel → al → taşı → eylem → git
        float tA1, tVur, tDus1, tKap0, tKap1, tAl1, tB1, tBir0, tYer, tPati0, tVur2, tSakli, tE1;
        float onceZaman = 1f; bool onceKilit; Tween surucu; TMPro.TMP_Text oynatYazi;

        public void Oynat()
        {
            if (oynuyor || KecePopUp.Acik || !BenimBolumum) return;
            Planla();
            if (!planVar) return;
            var kedi = Etkilesimli.Bul(kediKimlik);
            oynuyor = true; acikOlan = this;
            onceZaman = Time.timeScale; onceKilit = Dokunma.Kilitli;
            Time.timeScale = 0f; Dokunma.Kilitli = true;
            Ses.Cal(Ses.Tur.GeriSarma, 0.9f); // kaset geri sarma "vızzt"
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
            tP = 0.6f;
            if (an != null)
            {
                // kayıt boyunca hayvan animasyonu elle sürülür (hız 0, kare kare); klip uzunluğu hız 1'de ölçülür (hız 0'da uzunluk
                // sonsuz çıkıyor, yürüyüş ilk karede donuyordu)
                an.updateMode = AnimatorUpdateMode.UnscaledTime; an.speed = 1f;
                // adım boyu (bir yürüyüş döngüsünde gidilen yol) kedinin gövde uzunluğundan: dört ayaklı yürüyüşte ~1,4 gövde
                var gb = new Bounds(kt.position, Vector3.zero); foreach (var r in kt.GetComponentsInChildren<Renderer>()) gb.Encapsulate(r.bounds);
                float govde = Mathf.Max(gb.size.x, gb.size.z);
                adimBoy = Mathf.Clamp(govde * 1.4f, 0.3f, 1.2f);
                an.Play(PatiH, 0, 0f); an.Update(0f); float lP = an.GetCurrentAnimatorStateInfo(0).length;
                if (lP > 0.05f && lP < 10f) tP = Mathf.Clamp(lP, 0.4f, 1.2f);
                an.speed = 0f; anKul = an.cullingMode; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            }
            // fizik gövdesinin yumuşatması kayıtta kapanır: açıkken oyun dururken kediyi her kare başlangıç yerine geri yazıyordu
            kediRb = kt != null ? kt.GetComponent<Rigidbody>() : null;
            var rbKip = kediRb != null ? kediRb.interpolation : RigidbodyInterpolation.None;
            if (kediRb != null) kediRb.interpolation = RigidbodyInterpolation.None;
            Vector3 etYer = et != null ? et.position : Vector3.zero; Quaternion etDon = et != null ? et.rotation : Quaternion.identity;
            // eşyanın fizik yumuşatması da kayıtta kapanır (açıkken eski pozu her kare geri yazıyordu, eşya ağızda durmuyordu)
            etRb = et != null ? et.GetComponent<Rigidbody>() : null;
            var etRbKip = etRb != null ? etRb.interpolation : RigidbodyInterpolation.None;
            if (etRb != null) etRb.interpolation = RigidbodyInterpolation.None;
            if (et != null) { et.gameObject.SetActive(true); AnahtarGorunsun(true); }
            geriYukle = () =>
            {
                if (kt != null) { kt.position = kediYerC; kt.rotation = kediDonC; }
                if (kediRb != null) { kediRb.position = kediYerC; kediRb.rotation = kediDonC; kediRb.interpolation = rbKip; }
                if (an != null) { an.updateMode = anKip; an.speed = anHiz; an.cullingMode = anKul; an.Play(BostaH, 0, 0f); }
                if (hv != null) hv.enabled = hvAcik;
                if (et != null) { et.position = etYer; et.rotation = etDon; AnahtarGorunsun(sakliAcildi); } // açılmadıysa eşya saklama yerinde, görünmez
                if (etRb != null) { etRb.position = etYer; etRb.rotation = etDon; etRb.interpolation = etRbKip; }
                SakliGorunum(sakliD != null && sakliD.acik);
                for (int i = 0; i < camasir.Count; i++) if (camasir[i] != null) { camasir[i].localPosition = camasirYer[i]; camasir[i].localRotation = camasirDon[i]; }
            };
            ZamanKur();
            ArayuzKur();
            oncekiZaman = -1f;
            // kamera kayıt sahnesine döner (mobil test 3, S18) ve kayıt boyunca kediyi izler (2026-12-31): kadraj merkezi bütün
            // sahneyi (geliş, eşya, saklama yeri) kapsar; açı ve yakınlık Kare'de bant zamanından
            var ek = BolumYoneticisi.Etkin.evKamerasi;
            if (ek != null)
            {
                ek.BaslangicTakipKapat();
                kayitOnceBakis = ek.BakisAl(); kayitKamera = true;
                kayitMerkez = ek.OdakBakisi(esyaEskiYer, sakliNokta, durEski, durSakla);
            }
            Kare(0f);
            Oynat(0f);
        }
        EvKamerasi.Bakis kayitOnceBakis, kayitMerkez; bool kayitKamera;

        /// Zaman çizelgesi: yürüyüş süreleri yol uzunluğundan, pati süresi kedinin klibinden.
        void ZamanKur()
        {
            tA1 = yolA.L / YuruHiz;
            if (yuksek) { tVur = tA1 + tP * 0.45f; tDus1 = tVur + 0.4f; tKap0 = Mathf.Max(tA1 + tP, tDus1) + 0.15f; }
            else { tVur = tDus1 = tA1; tKap0 = tA1 + 0.2f; }
            tKap1 = tKap0 + 0.35f;            // eşya yerden ağza
            tAl1 = tKap1 + 0.1f;
            tB1 = tAl1 + yolB.L / YuruHiz;
            tBir0 = tB1 + 0.2f;
            switch (eylem)
            {
                case Eylem.Birak: tYer = tPati0 = tVur2 = tSakli = tBir0 + 0.3f; tE1 = tSakli + 0.4f; break;
                case Eylem.It:
                    tYer = tBir0 + 0.2f; tPati0 = tYer + 0.1f; tVur2 = tPati0 + tP * 0.45f; tSakli = tVur2 + 0.45f;
                    tE1 = Mathf.Max(tPati0 + tP, tSakli) + 0.2f; break;
                default: // gömme: iki pati, çamaşırlar eşyanın üstüne kapanır
                    tYer = tBir0 + 0.3f; tPati0 = tYer + 0.1f; tVur2 = tPati0 + tP * 0.45f; tSakli = tVur2 + 0.1f;
                    tE1 = tPati0 + 2f * tP + 0.15f; break;
            }
            toplam = tE1 + yolC.L / YuruHiz + 0.3f;
        }

        /// Bant zamanı (sn) → sahne. Oynatırken ileri geçilen anlarda sesler çalar; sararken çalmaz.
        // bırakma çevresinde 0→1→0 doğrulma ağırlığı (itmede yok)
        float Kalkis(float t)
        {
            if (kalkAci <= 0f) return 0f;
            float b = tBir0 - 0.15f, s = (eylem == Eylem.Gom ? tYer : tSakli) + 0.12f;
            if (t <= b || t >= s) return 0f;
            return Mathf.Sin((t - b) / (s - b) * Mathf.PI);
        }

        void Kare(float t)
        {
            zaman = t;
            ileriF = caliyor && t > oncekiZaman; tF = t;
            if (kt != null)
            {
                KediDurum(t, out var p, out var r, out int durum, out float a01);
                float kalk = Kalkis(t) * kalkAci;
                if (kalk > 0.01f)
                {
                    // kab ağzı yüksekse arka ayakları üstünde doğrulup başını kaldırır (bırakma anı)
                    var arka = p - r * Vector3.forward * 0.2f;
                    var q = Quaternion.AngleAxis(-kalk, r * Vector3.right);
                    p = arka + q * (p - arka); r = q * r;
                }
                kt.SetPositionAndRotation(p, r);
                if (kediRb != null) { kediRb.position = p; kediRb.rotation = r; }
                if (an != null && an.isActiveAndEnabled)
                {
                    an.Play(durum == 0 ? YuruH : durum == 1 ? PatiH : BostaH, 0, a01);
                    an.Update(0f);
                }
                if (Gecti(tA1)) Ses.Cal3B(Ses.Tur.Kedi, kt.position, 0.6f);
            }
            EsyaKare(t);
            SakliKare(t);
            if (yuksek && Gecti(tVur)) Ses.Cal3B(Ses.Tur.Zipla, esyaEskiYer, 0.6f, 1.4f);
            if (yuksek && Gecti(tDus1)) Ses.Cal3B(Ses.Tur.CarpmaPlastik, dusus, 0.6f, 1.4f);
            if (Gecti(tKap1)) Ses.Cal3B(Ses.Tur.Tik, dusus, 0.5f, 1.2f);
            KameraKare(t);
            oncekiZaman = t;
            Bant(toplam > 0f ? t / toplam : 1f);
        }

        bool ileriF; float tF;
        /// Bu karede (oynatırken, ileri) x anı geçildi mi: ses ve vuruşlar bir kez.
        bool Gecti(float x) => ileriF && oncekiZaman < x && tF >= x;

        /// Kedinin t anındaki yeri, yönü ve animasyonu (durum 0 yürü: a01 adım evresi; 1 pati: klip evresi; 2 boşta).
        void KediDurum(float t, out Vector3 p, out Quaternion r, out int durum, out float a01)
        {
            if (t < tA1) { Yuru(yolA, t * YuruHiz, Vector3.zero, yonEski, out p, out r); durum = 0; a01 = Mathf.Repeat(t * YuruHiz / adimBoy, 1f); return; }
            if (t < tAl1) { p = durEski; r = Quaternion.LookRotation(yonEski); Dur(t, yuksek ? tA1 : -99f, -99f, out durum, out a01); return; }
            if (t < tB1) { float d = (t - tAl1) * YuruHiz; Yuru(yolB, d, yonEski, yonSakla, out p, out r); durum = 0; a01 = Mathf.Repeat(d / adimBoy, 1f); return; }
            if (t < tE1)
            {
                p = durSakla; r = Quaternion.LookRotation(yonSakla);
                Dur(t, eylem == Eylem.Birak ? -99f : tPati0, eylem == Eylem.Gom ? tPati0 + tP : -99f, out durum, out a01);
                return;
            }
            float dc = (t - tE1) * YuruHiz; Yuru(yolC, dc, yonSakla, Vector3.zero, out p, out r); durum = 0; a01 = Mathf.Repeat(dc / adimBoy, 1f);
        }

        /// Duruşta pati (verilen başlangıçlardan biri sürüyorsa) ya da boşta.
        void Dur(float t, float p1, float p2, out int durum, out float a01)
        {
            if (t >= p1 && t < p1 + tP) { durum = 1; a01 = (t - p1) / tP; return; }
            if (t >= p2 && t < p2 + tP) { durum = 1; a01 = (t - p2) / tP; return; }
            durum = 2; a01 = 0f;
        }

        /// Yol üstünde d metredeki yer ve yön. Yürüyüşün ilk ve son 35 cm'sinde yön önceki/sonraki duruşa yumuşakça döner
        /// (yürürken döner: yerinde kayarak dönme yok).
        static void Yuru(Yol y, float d, Vector3 basYon, Vector3 sonYon, out Vector3 p, out Quaternion r)
        {
            d = Mathf.Clamp(d, 0f, y.L); p = y.Nokta(d);
            var yon = y.Yon(d);
            if (yon == Vector3.zero) yon = basYon != Vector3.zero ? basYon : sonYon != Vector3.zero ? sonYon : Vector3.forward;
            float aci = Yaw(yon);
            const float B = 0.35f;
            if (basYon != Vector3.zero && d < B) aci = Mathf.LerpAngle(Yaw(basYon), aci, Mathf.SmoothStep(0f, 1f, d / B));
            if (sonYon != Vector3.zero && y.L - d < B) aci = Mathf.LerpAngle(aci, Yaw(sonYon), Mathf.SmoothStep(0f, 1f, 1f - (y.L - d) / B));
            r = Quaternion.Euler(0f, aci, 0f);
        }

        static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

        /// Kedinin ağzındaki tutuş noktası (çene kemiği; yoksa başın önü) ve duruşu (ağızda enine).
        Vector3 Agiz(Quaternion don)
        {
            var p = cene != null ? cene.position + kt.forward * 0.03f + Vector3.down * 0.015f : kt.position + kt.rotation * new Vector3(0f, 0.2f, agiz);
            return et != null ? p - don * Vector3.Scale(esyaMerkez, et.lossyScale) : p;
        }
        Quaternion AgizDon => kt != null ? kt.rotation * Quaternion.Euler(0f, 90f, 0f) : esyaDon0;

        void EsyaKare(float t)
        {
            if (et == null) return;
            Vector3 p; Quaternion r = esyaDon0;
            var yerDon = yuksek ? Quaternion.Euler(0f, 140f, 0f) * esyaDon0 : esyaDon0;
            float al0 = yuksek ? tVur : tKap0;
            if (t < al0 || kt == null) p = kt == null && t >= tSakli ? sakliNokta : esyaEskiYer;
            else if (yuksek && t < tDus1)
            {
                // patiyle kenardan itilir: yatayda hızla çıkar, dikeyde yerçekimiyle düşer, dönerek
                float u = (t - tVur) / Mathf.Max(0.01f, tDus1 - tVur);
                p = Vector3.Lerp(esyaEskiYer, dusus, Mathf.Sqrt(u));
                p.y = Mathf.Lerp(esyaEskiYer.y, dusus.y, u * u) + 0.05f * Mathf.Sin(u * Mathf.PI) * (1f - u);
                r = Quaternion.Slerp(esyaDon0, yerDon, u);
            }
            else if (t < tKap0) { p = dusus; r = yerDon; }
            else if (t < tKap1)
            {
                float u = Mathf.SmoothStep(0f, 1f, (t - tKap0) / (tKap1 - tKap0));
                r = Quaternion.Slerp(yerDon, AgizDon, u);
                p = Vector3.Lerp(dusus, Agiz(r), u);
            }
            else if (t < tBir0) { r = AgizDon; p = Agiz(r); }
            else
            {
                r = AgizDon;
                switch (eylem)
                {
                    case Eylem.Birak: // ağızdan kabın içine bırakır
                        if (t < tSakli)
                        {
                            // başını savurup ağzındakini kabın ağzının üstüne kaldırır, sonra içine düşer (duvarın içinden geçmez)
                            float u = (t - tBir0) / (tSakli - tBir0);
                            var ust = new Vector3(sakliNokta.x, Mathf.Max(kabUst + 0.05f, Agiz(r).y), sakliNokta.z);
                            if (u < 0.55f) { float a = u / 0.55f; p = Vector3.Lerp(Agiz(r), ust, 1f - (1f - a) * (1f - a)); }
                            else { float a = (u - 0.55f) / 0.45f; p = Vector3.Lerp(ust, sakliNokta, a * a); }
                        }
                        else p = sakliNokta;
                        break;
                    case Eylem.It: // önce önüne bırakır, sonra patiyle mobilyanın altına iter (yerde kayarak, dönerek)
                        if (t < tYer) { float u = (t - tBir0) / (tYer - tBir0); p = Vector3.Lerp(Agiz(r), birakYer, u * u); }
                        else if (t < tVur2) p = birakYer;
                        else
                        {
                            float u = Mathf.Clamp01((t - tVur2) / (tSakli - tVur2));
                            p = Vector3.Lerp(birakYer, sakliNokta, 1f - (1f - u) * (1f - u));
                            r = AgizDon * Quaternion.Euler(0f, 220f * u, 0f);
                        }
                        break;
                    default: // sepete bırakır, patiyle çamaşırların arasına iner
                        if (t < tYer)
                        {
                            // ağızdan sepetin kenarının üstüne kaldırıp çamaşırların üstüne bırakır (duvarın içinden geçmez)
                            float u = (t - tBir0) / (tYer - tBir0);
                            var ust = new Vector3(gomUst.x, Mathf.Max(kabUst + 0.06f, Agiz(r).y), gomUst.z);
                            if (u < 0.6f) { float a = u / 0.6f; p = Vector3.Lerp(Agiz(r), ust, 1f - (1f - a) * (1f - a)); }
                            else { float a = (u - 0.6f) / 0.4f; p = Vector3.Lerp(ust, gomUst, a * a); }
                        }
                        else p = Vector3.Lerp(gomUst, sakliNokta, Mathf.SmoothStep(0f, 1f, (t - tYer) / Mathf.Max(0.01f, tSakli - tYer)));
                        break;
                }
            }
            et.SetPositionAndRotation(p, r);
            if (etRb != null) { etRb.position = p; etRb.rotation = r; }
            AnahtarGorunsun(t < tSakli); // saklandı: görünmez (canlıda da)
        }

        /// Saklama yerinin kayıttaki hâli: kabın kapağı bırakma anında açık; çamaşırlar pati vuruşlarında kabarıp eşyanın üstüne
        /// kapanır; mobilyanın altına itilince toz çıkar; bırakılan kap sarsılır.
        void SakliKare(float t)
        {
            if (eylem == Eylem.Birak) SakliGorunum((sakliD != null && sakliD.acik) || (t >= tB1 - 0.35f && t < tSakli + 0.35f));
            if (Gecti(tSakli) && sakliD != null)
            {
                if (eylem == Eylem.Birak)
                {
                    Ses.Cal3B(Ses.Tur.CarpmaPlastik, sakliNokta, 0.8f, 1.3f);
                    var st = sakliD.transform; Tween.PunchScale(st, st.localScale * 0.12f, 0.3f, 6, useUnscaledTime: true);
                }
                else if (eylem == Eylem.It) Parcacik.Tutam(Vector3.Lerp(birakYer, sakliNokta, 0.5f) + Vector3.up * 0.05f, new Color(0.85f, 0.80f, 0.72f), 6, 0.25f, 0.2f, 0.045f, 0.8f);
            }
            if (eylem != Eylem.Birak && Gecti(tYer)) Ses.Cal3B(Ses.Tur.Birak, eylem == Eylem.It ? birakYer : gomUst, 0.5f, 1.2f);
            if (eylem == Eylem.It && Gecti(tVur2)) Ses.Cal3B(Ses.Tur.Sur, birakYer, 0.8f, 1.1f);
            if (eylem == Eylem.Gom)
            {
                if (Gecti(tVur2) || Gecti(tVur2 + tP)) Ses.Cal3B(Ses.Tur.Kagit, gomUst, 0.7f, 0.9f);
                float k = Kabar(t, tVur2) + Kabar(t, tVur2 + tP);
                for (int i = 0; i < camasir.Count; i++)
                {
                    if (camasir[i] == null) continue;
                    float s = i % 2 == 0 ? 1f : 0.7f;
                    camasir[i].localPosition = camasirYer[i] + Vector3.up * (0.035f * k * s);
                    camasir[i].localRotation = camasirDon[i] * Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 9f : -9f) * k);
                }
            }
        }

        static float Kabar(float t, float vurus) { float u = (t - vurus) / 0.45f; return u > 0f && u < 1f ? Mathf.Sin(u * Mathf.PI) : 0f; }

        void SakliGorunum(bool acik)
        {
            if (sakliD == null) return;
            if (sakliD.acikGorunum != null && sakliD.acikGorunum.activeSelf != acik) sakliD.acikGorunum.SetActive(acik);
            if (sakliD.kapaliGorunum != null && sakliD.kapaliGorunum.activeSelf == acik) sakliD.kapaliGorunum.SetActive(!acik);
        }

        /// Kayıt kamerası: kedinin ±0,45 sn ortalama yerine yumuşakça döner (bant sarılınca da t'ye göre doğru yerde); eşyayı alırken
        /// biraz, saklarken daha çok yaklaşır ve saklama yerine kayar; kedi gidince geri çekilir.
        void KameraKare(float t)
        {
            var ek = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.evKamerasi : null;
            if (ek == null || !kayitKamera) return;
            Vector3 o;
            if (kt != null)
            {
                o = Vector3.zero;
                for (int i = -2; i <= 2; i++) { KediDurum(Mathf.Clamp(t + i * 0.22f, 0f, toplam), out var p, out _, out _, out _); o += p; }
                o /= 5f; o.y += 0.2f;
            }
            else o = sakliNokta;
            float al = Tumsek(t, tA1 - 0.2f, tAl1, 0.6f, 0.7f), sa = Tumsek(t, tB1 - 0.2f, tE1, 0.8f, 0.9f);
            o = Vector3.Lerp(o, esyaEskiYer, al * 0.35f);
            o = Vector3.Lerp(o, sakliNokta + Vector3.up * 0.1f, sa * 0.45f);
            ek.KayitBak(kayitMerkez.merkezYaw, kayitMerkez.merkezPitch, o, 1f + 0.12f * al + 0.38f * sa);
        }

        static float Tumsek(float t, float a, float b, float gir, float cik)
        {
            if (t < a - gir || t > b + cik) return 0f;
            if (t < a) return Mathf.SmoothStep(0f, 1f, (t - (a - gir)) / gir);
            if (t <= b) return 1f;
            return 1f - Mathf.SmoothStep(0f, 1f, (t - b) / cik);
        }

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
        readonly List<Renderer> anahtarR = new();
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
            // kamera kayıttan önceki bakışa (ilk kayıtta bölüm başı kadrajı: çocuk + hedef) ve oyuncunun yakınlığına yumuşakça döner;
            // ilk kayıttan sonra bölüm başı takibi yeniden başlar (çocuk ilk hedefine giderken kadrajda kalsın)
            var ek = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.evKamerasi : null;
            if (ek != null && kayitKamera)
            {
                kayitKamera = false; bool ilk = ilkKez;
                ek.ZoomAyarla(kayitOnceBakis.zoom);
                ek.Don(kayitOnceBakis, 0.8f, () => { if (ilk && ek != null) ek.BaslangicTakip(); });
            }
            if (ilkKez) { ilkKez = false; Olaylar.Yayinla(OlayTuru.Dokunuldu, "kayit", "izlendi"); }
            DugmeKur();
        }

        // ------------------------------------------------------------------ bant arayüzü
        // 2026-12-31 (kullanıcı: "kayıt oynatma ekranındaki arayüz biraz büyük"): üst şerit ve alt bant ~%25 küçüldü; Oynat/CANLI
        // düğmelerinin parmak alanı görünmez payla yine en az 120 px (Mekanik.DokunmaPayi).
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
            // üst rozet: ● KAYIT · N sn önce (nokta yanıp söner)
            var rozet = Mekanik.Kece("Rozet", ekran, new Vector2(420, 76), new Color(0.2f, 0.16f, 0.14f, 0.88f), 38);
            rozet.anchorMin = rozet.anchorMax = new Vector2(0.5f, 1f); rozet.anchoredPosition = new Vector2(0, -470); // görev kartının altında
            var nokta = Mekanik.Kece("Nokta", rozet, new Vector2(21, 21), new Color(0.95f, 0.30f, 0.25f), 10.5f, false, false);
            nokta.anchoredPosition = new Vector2(-166, 0);
            var ng = nokta.GetComponent<Kece>().Govde;
            if (ng != null) Tween.Alpha(ng, 0.15f, 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            var ry = Mekanik.Yazi("Yazi", rozet, new Vector2(330, 60), new Vector2(16, 0), 30, Color.white,
                Dil.F("kayit.oynuyor2", "KAYIT · {0} sn önce", Mathf.CeilToInt(toplam)));
            ry.enableAutoSizing = true; ry.fontSizeMin = 16; ry.fontSizeMax = 30;
            rozet.localScale = Vector3.one * 0.6f; Tween.Scale(rozet, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            // görev kartı iki-üç satıra açılınca rozete biniyordu (S40, A2 notu): rozet kartın altında kalır, kart küçülünce geri çıkar
            var kac = rozet.gameObject.AddComponent<UstKartaBinme>(); kac.kart = OyunAkisi.GorevKartiRT; kac.tabanY = -470f;

            // alt bant: Oynat/Durdur, sürüklenebilir işaretli şerit ve sayaç, CANLI
            const float BantBoy = 112f;
            var bant = Mekanik.Kece("Bant", ekran, new Vector2(720, BantBoy), new Color(0.2f, 0.16f, 0.14f, 0.88f), 30);
            bant.anchorMin = bant.anchorMax = new Vector2(0.5f, 0f); bant.anchoredPosition = new Vector2(0, 400); // ipucu düğmesinin üstünde
            var ku = KameraDegistirici.AltKoseUst(); // kadrajın alt köşe çizgilerine binmesin: onların üstünde
            if (ku.HasValue) bant.anchoredPosition = new Vector2(0, ku.Value + Mekanik.Katman.rect.height * 0.5f + 24f + BantBoy * 0.5f);
            var serit = Mekanik.Duz("Serit", bant, new Vector2(375, 8), new Color(1f, 1f, 1f, 0.35f));
            serit.anchoredPosition = new Vector2(-8, -11); bantGen = 375f;
            for (int i = 0; i <= 8; i++)
            {
                bool buyuk = i % 2 == 0;
                var t = Mekanik.Duz("Isaret", serit, new Vector2(3, buyuk ? 26 : 15), new Color(1f, 1f, 1f, buyuk ? 0.75f : 0.45f));
                t.anchorMin = t.anchorMax = new Vector2(i / 8f, 0.5f); t.anchoredPosition = Vector2.zero;
            }
            okuma = Mekanik.Duz("Okuma", serit, new Vector2(6, 42), new Color(0.95f, 0.30f, 0.25f));
            okuma.anchorMin = okuma.anchorMax = new Vector2(0f, 0.5f); okuma.anchoredPosition = Vector2.zero;
            // sürükleme alanı: şeridin üstünde geniş, görünmez dokunma bölgesi (parmak alanı ≥ 120 px)
            var tut = Mekanik.Duz("Tutamak", bant, new Vector2(410, 120), new Color(1f, 1f, 1f, 0.001f));
            tut.anchoredPosition = new Vector2(-8, 0);
            var g0 = tut.GetComponent<UnityEngine.UI.Graphic>(); if (g0 != null) g0.raycastTarget = true;
            var sr = tut.gameObject.AddComponent<BantSurukle>(); sr.serit = serit; sr.sarildi = Sar;
            sayac = Mekanik.Yazi("Sayac", bant, new Vector2(375, 34), new Vector2(-8, 27), 23, new Color(1f, 1f, 1f, 0.85f), "");
            sayac.enableAutoSizing = true; sayac.fontSizeMin = 14; sayac.fontSizeMax = 23;
            var oy = Mekanik.Kece("Oynat", bant, new Vector2(128, 72), new Color(0.45f, 0.62f, 0.52f), 36, false, false);
            oy.anchoredPosition = new Vector2(-282, 0);
            var ok = oy.GetComponent<Kece>(); if (ok.Govde != null) ok.Govde.raycastTarget = true;
            Mekanik.DokunmaPayi(oy);
            oynatYazi = Mekanik.Yazi("Yazi", oy, new Vector2(112, 60), Vector2.zero, 26, Color.white, "");
            oynatYazi.enableAutoSizing = true; oynatYazi.fontSizeMin = 14; oynatYazi.fontSizeMax = 26;
            oy.gameObject.AddComponent<Button>().onClick.AddListener(OynatDurdur);
            var atla = Mekanik.Kece("Canli", bant, new Vector2(135, 72), new Color(0.93f, 0.72f, 0.28f), 36, false, false);
            atla.anchoredPosition = new Vector2(282, 0);
            var ak = atla.GetComponent<Kece>(); if (ak.Govde != null) ak.Govde.raycastTarget = true;
            Mekanik.DokunmaPayi(atla);
            var ay = Mekanik.Yazi("Yazi", atla, new Vector2(119, 60), Vector2.zero, 26, Color.white, Dil.T("kayit.canli", "CANLI"));
            ay.enableAutoSizing = true; ay.fontSizeMin = 14; ay.fontSizeMax = 26;
            atla.gameObject.AddComponent<Button>().onClick.AddListener(CanliyaDon);
            OynatYaz();
            Bant(0f);
        }

        void Bant(float x)
        {
            if (okuma != null) okuma.anchoredPosition = new Vector2(bantGen * x, 0f);
            if (sayac != null) sayac.text = Dil.F("kayit.sayac", "{0} sn önce", Mathf.CeilToInt(toplam * (1f - x)));
        }

        static Vector3 Duz(Vector3 v, Vector3 yedek) { v.y = 0; return v.sqrMagnitude > 0.0001f ? v.normalized : yedek != Vector3.zero ? yedek : Vector3.forward; }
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
