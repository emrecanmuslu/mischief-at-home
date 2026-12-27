using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Eski usul ahşap radyo (Dünya 1 · Bölüm 2: Sv10 Dans Pisti, Sv15 Tuvalet Kâğıdı Şenliği; fiil F8 "sesle çek").
    /// Kısa dokunuş: radyo açılır, "Dokunuldu radyo → calisti" yayınlanır; çocuk müziğe koşup dans eder (bölüm verisi).
    /// Açıkken yeniden dokunmak yalnız hafif sarsar (istasyon cızırtısı), yayın yapmaz.
    /// Müzik: bölüm müziğiyle aynı klip (Resources/Muzik/Oyun), radyonun yerinden 3B çalar ve mesafeyle söner;
    /// bölüm müziğiyle aynı yerden başlar (iki ses üst üste binmez, müzik radyodan geliyormuş gibi duyulur).
    /// Ayarlar'da müzik kapalıysa ses yüklenmez, radyo yalnız görüntüyle çalar; bölüm müziği sustuğunda (harita/menü) radyo da susar.
    /// Bölüm sökülünce (nesne yok olunca) ses kendiliğinden biter. Update yok: ritim tek bir döngü dizisiyle (0,45 sn) işler.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class B2_Radyo : MonoBehaviour, IDokunulur, IBaslangicDurumu
    {
        /// Gece denetimi 2 (2026-12-28, Seviye 52): yerleşim durumu "calar=1" radyo bölüm başında açık çalar (cızırtılı yayın, 3B);
        /// fişi çekilince ("Dokunuldu priz kabloCekildi"; "fis=" ile başka eşya) ses kısılıp kesilir, kadran ışığı söner, notalar durur.
        string fisEsya = "priz"; bool cizirti; Color kadranIlk;
        [Tooltip("Frekans kadranı (açılınca sıcak ışık yanar)")]
        public Kutu3B kadran;
        public Color kadranAcik = new(1f, 0.86f, 0.52f);
        [Tooltip("Hoparlör kumaşı (ritimle hafifçe kabarır)")]
        public Transform hoparlor;
        [Tooltip("Radyodan süzülen notalar (başta gizli; sırayla uçar)")]
        public Transform[] notalar;
        [Tooltip("Radyonun ses düzeyi ve duyulduğu en uzak mesafe (metre)")]
        public float duzey = 0.6f, erisim = 9f;
        [Tooltip("Ritim aralığı (saniye)")]
        public float ritim = 0.45f;
        public bool acik;

        SurukleEsya esya; AudioSource kaynak; Sequence nabiz; Tween hopTw, sesTw;
        Vector3 hopOlcek; int vurus, zipla;
        static AudioSource arka; // bölüm müziğinin kaynağı (Muzik.cs "Muzik_<klip>"): eşzamanlama için, bir kez aranır

        void Awake()
        {
            esya = GetComponent<SurukleEsya>();
            if (hoparlor != null) hopOlcek = hoparlor.localScale;
            if (notalar != null) foreach (var n in notalar) if (n != null) n.gameObject.SetActive(false);
        }

        void OnEnable() { Ayarlar.Degisti += AyarDegisti; Olaylar.Oldu += OlayGeldi; }

        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("fis", out var f)) fisEsya = f;
            if (d.TryGetValue("calar", out var c) && DurumMetni.Evet(c)) { cizirti = true; Tween.Delay(this, 0.5f, r => r.Ac(false)); }
        }

        void OlayGeldi(Olay o)
        {
            if (!acik || !cizirti || o.tur != OlayTuru.Dokunuldu) return;
            if (!(o.esya == fisEsya && o.yer == "kabloCekildi") && !(o.esya == "salter" && o.yer == "kapali")) return; // fiş ya da şalter
            // fiş çekildi: yayın son bir cızırtıyla kesilir
            acik = false;
            nabiz.Stop(); hopTw.Stop();
            if (hoparlor != null) Tween.Scale(hoparlor, hopOlcek, 0.2f);
            if (kadran != null) kadran.RenkCanli(kadranIlk);
            Dunya23Ses.Cal3B("radyo_parazit", Ses.Tur.Sur, transform.position, 0.35f, 0.7f, erisim);
            Sustur();
            Tween.PunchScale(transform, transform.localScale * 0.05f, 0.25f, 6);
        }

        void OnDisable()
        {
            Ayarlar.Degisti -= AyarDegisti; Olaylar.Oldu -= OlayGeldi;
            nabiz.Stop(); hopTw.Stop(); sesTw.Stop();
            if (notalar != null) foreach (var n in notalar) if (n != null) { Tween.StopAll(n); n.gameObject.SetActive(false); }
            if (kaynak != null) kaynak.Stop();
        }

        public void Dokun()
        {
            if (esya == null || esya.kirikMi) return;
            if (acik)
            {
                // istasyon cızırtısı: hafif sarsıntı, yayın yok (çözüm bir kez sayılır)
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 6f), 0.3f, 10);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.7f, 1.3f, 8f);
                return;
            }
            // 2026-12-27 (kullanıcı kuralı: fiziksel iş mini oyunla): açma düğmesi keçe pencerede sağa çevrilir (ilk çentik "tık", sonra cızırtı)
            if (KecePopUp.Acik) return;
            KecePopUp.Ac(PopUpModu.Kurma, new PopUpAyar { kurma = "radyo" }, s => { if (s > 0 && this != null && !acik) Ac(); });
        }

        void Ac() => Ac(true);

        void Ac(bool yayinla)
        {
            if (esya == null || esya.kirikMi || acik) return;
            acik = true;
            if (kadran != null) kadranIlk = kadran.renk;
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.9f, 0.8f, 8f);
            if (kadran != null) kadran.RenkCanli(kadranAcik);
            if (hoparlor != null) hopTw = Tween.Scale(hoparlor, hopOlcek * 1.06f, ritim * 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo);
            Tween.PunchScale(transform, transform.localScale * 0.08f, 0.3f, 6);
            Parcacik.Sac(transform.position + Vector3.up * 0.25f, new Color(0.95f, 0.80f, 0.45f), 4, 0.3f);
            Calistir();
            nabiz = Sequence.Create(-1).ChainDelay(ritim).ChainCallback(this, r => r.Vurus());
            if (yayinla) Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "calisti");
        }

        void AyarDegisti() { if (acik) Calistir(); }

        /// Ses açılır (müzik ayarı açıksa): bölüm müziğinin çaldığı yerden başlar, yumuşakça yükselir.
        void Calistir()
        {
            if (!acik) return;
            if (!Ayarlar.Muzik) { Sustur(); return; }
            if (kaynak == null)
            {
                var k = Resources.Load<AudioClip>("Muzik/Oyun"); if (k == null) return;
                kaynak = gameObject.AddComponent<AudioSource>();
                kaynak.clip = k; kaynak.loop = true; kaynak.playOnAwake = false;
                kaynak.spatialBlend = 1f; kaynak.rolloffMode = AudioRolloffMode.Logarithmic;
                kaynak.outputAudioMixerGroup = Ses.Grup("Dunya");
                kaynak.minDistance = 0.8f; kaynak.maxDistance = erisim; kaynak.dopplerLevel = 0f; kaynak.volume = 0f;
            }
            if (!kaynak.isPlaying)
            {
                var a = ArkaMuzik(kaynak.clip);
                if (a != null && a.isPlaying) kaynak.timeSamples = a.timeSamples;
                kaynak.volume = 0f;
                kaynak.Play();
            }
            sesTw.Stop();
            sesTw = Tween.AudioVolume(kaynak, duzey, 0.6f);
        }

        void Sustur()
        {
            if (kaynak == null || !kaynak.isPlaying) return;
            sesTw.Stop();
            sesTw = Tween.AudioVolume(kaynak, 0f, 0.4f).OnComplete(this, r => { if (r.kaynak != null) r.kaynak.Stop(); });
        }

        static AudioSource ArkaMuzik(AudioClip k)
        {
            if (arka == null && k != null)
            {
                var g = GameObject.Find("Muzik_" + k.name); // seyrek: radyo açılırken / müzik geri gelirken
                if (g != null) arka = g.GetComponent<AudioSource>();
            }
            return arka;
        }

        /// Ritim: notalar uçar; bölüm müziği sustuysa (harita, menü) radyo da susar, dönünce yine çalar;
        /// çocuk radyonun dibindeyse ritme zıplar (dans, en çok üç kez).
        void Vurus()
        {
            vurus++;
            if (Ayarlar.Muzik && kaynak != null)
            {
                var a = ArkaMuzik(kaynak.clip);
                bool sustu = a != null && !a.isPlaying;
                if (sustu && kaynak.isPlaying) Sustur();
                else if (!sustu && !kaynak.isPlaying) Calistir();
            }
            if (notalar != null && notalar.Length > 0 && vurus % 2 == 0) NotaUcur(notalar[(vurus / 2) % notalar.Length]);
            // eski yayın (calar=1): ara sıra istasyon cızırtısı radyonun yerinden
            if (cizirti && vurus % 9 == 4) Dunya23Ses.Cal3B("radyo_parazit", Ses.Tur.Sur, transform.position, 0.16f, 0.85f + Random.value * 0.3f, erisim);
            var y = BolumYoneticisi.Etkin;
            if (zipla < 3 && vurus % 2 == 1 && y != null && y.Oynaniyor && y.cocuk != null)
            {
                var f = y.cocuk.transform.position - transform.position; f.y = 0;
                if (f.sqrMagnitude < 1.15f * 1.15f) { zipla++; y.cocuk.Zipla(0.3f); }
            }
        }

        void NotaUcur(Transform n)
        {
            if (n == null) return;
            Tween.StopAll(n);
            n.gameObject.SetActive(true);
            var bas = new Vector3(Random.Range(-0.08f, 0.08f), 0.2f, -0.03f);
            var son = bas + new Vector3(Random.Range(-0.12f, 0.12f), 0.32f, -0.06f);
            n.localPosition = bas; n.localScale = Vector3.zero;
            n.localRotation = Quaternion.Euler(0, 0, Random.Range(-18f, 18f));
            Tween.Custom(n, 0f, 1f, 1.4f, (t, x) =>
            {
                t.localPosition = Vector3.Lerp(bas, son, 1f - (1f - x) * (1f - x)) + Vector3.right * (Mathf.Sin(x * 9f) * 0.015f);
                float o = x < 0.18f ? x / 0.18f : (x > 0.75f ? (1f - x) / 0.25f : 1f);
                t.localScale = Vector3.one * o;
            }).OnComplete(n, t => t.gameObject.SetActive(false));
        }
    }
}
