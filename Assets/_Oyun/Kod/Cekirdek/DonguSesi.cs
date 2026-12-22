using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çalışan eşyanın döngü sesi (2026-12-15, ortak sistem: saç kurutma motoru, robot süpürge, fıskiye suyu). Klasörde
    /// "Dongu" (zorunlu), "Ac" ve "Kapa" (isteğe bağlı) klipleri durur. Ses eşyanın üstündeki 3B kaynaktan çalar; açılışta
    /// perde ve gürlük yumuşakça yükselir, kapanışta iner. Klipler ilk açılışta yüklenir. Update yok.
    /// Ses kapalıyken de açılır (D3, 2026-12-22): AudioListener.volume zaten susturur; ses sonradan açılınca döngü duyulur.
    /// Zaman durunca (mola, yakın bakış, kaza donması, dükkân; Time.timeScale = 0) duraklar, zaman akınca sürer (ZamanDenetle).
    /// </summary>
    public sealed class DonguSesi
    {
        readonly Transform sahip; readonly string klasor; readonly float gurluk, yakin, erisim;
        AudioSource kaynak; AudioClip dongu, ac, kapa; Tween tw; float perdeCarpan = 1f;

        public DonguSesi(Transform sahip, string klasor, float gurluk = 0.55f, float yakin = 0.9f, float erisim = 9f)
        { this.sahip = sahip; this.klasor = klasor; this.gurluk = gurluk; this.yakin = yakin; this.erisim = erisim; }

        public bool Caliyor => kaynak != null && kaynak.isPlaying;

        /// perdeKalkis: motor gibi perde 0,7→1 kalkışı (ortam/akvaryum/saat döngülerinde kapalı: yalnız gürlük yükselir).
        public void Ac(float surec = 0.35f, bool perdeKalkis = true)
        {
            if (sahip == null) return; // D3: ses kapalıyken de başlar (sessizlik AudioListener.volume'dan); sonradan açılınca gelir
            if (kaynak == null)
            {
                dongu = Resources.Load<AudioClip>(klasor + "/Dongu"); ac = Resources.Load<AudioClip>(klasor + "/Ac"); kapa = Resources.Load<AudioClip>(klasor + "/Kapa");
                if (dongu == null) return;
                var g = new GameObject("DonguSesi"); g.transform.SetParent(sahip, false);
                kaynak = g.AddComponent<AudioSource>(); kaynak.clip = dongu; kaynak.loop = true; kaynak.playOnAwake = false;
                kaynak.spatialBlend = 1f; kaynak.rolloffMode = AudioRolloffMode.Logarithmic; kaynak.minDistance = yakin; kaynak.maxDistance = erisim; kaynak.dopplerLevel = 0f;
                kaynak.outputAudioMixerGroup = Ses.Grup("Dunya");
            }
            tw.Stop();
            // önce döngü başlar (Play'den sonra rastgele noktaya atlar), sonra açılış sesi üstüne çalınır: PlayOneShot önce çalınırsa
            // isPlaying doğru döner ve döngü hiç başlamaz (2026-12-15 hata: ses 2 sn'de kesiliyordu)
            float p0 = perdeKalkis ? 0.7f : 1f;
            kaynak.volume = 0f; kaynak.pitch = p0 * perdeCarpan;
            if (!kaynak.isPlaying || kaynak.clip != dongu) { kaynak.clip = dongu; kaynak.loop = true; kaynak.Play(); kaynak.time = Random.Range(0f, dongu.length * 0.9f); }
            if (ac != null) kaynak.PlayOneShot(ac, 0.8f);
            if (ZamanDurdu) Duraklat(kaynak); // zaman durmuşken açıldı: zaman akınca başlar
            var k = kaynak; float g0 = gurluk;
            tw = Tween.Custom(0f, 1f, surec, x => { if (k == null) return; k.volume = g0 * x; k.pitch = Mathf.Lerp(p0, 1f, x) * perdeCarpan; }, Ease.OutQuad);
        }

        public void Kapa(float surec = 0.4f)
        {
            if (kaynak == null) return;
            if (!kaynak.isPlaying) { if (ZamanDurdu) { tw.Stop(); kaynak.Stop(); } return; } // duraklatılmışsa (zaman durgun) hemen kapanır
            tw.Stop();
            if (kapa != null) kaynak.PlayOneShot(kapa, 0.7f);
            var k = kaynak; float v0 = k.volume, p0 = k.pitch;
            tw = Tween.Custom(1f, 0f, surec, x => { if (k == null) return; k.volume = v0 * x; k.pitch = Mathf.Lerp(0.6f, p0, x); }, Ease.InQuad)
                .OnComplete(() => { if (k != null) k.Stop(); });
        }

        /// Çalışırken perde (ör. süpürge hızlanınca motor biraz incelir). Açılış geçişi bitince uygulanır.
        public void Perde(float carpan)
        {
            perdeCarpan = carpan;
            if (kaynak != null && kaynak.isPlaying && !tw.isAlive) kaynak.pitch = carpan;
        }

        /// Kaynağı eşyanın üstünde başka bir noktaya taşır (ör. saç kurutmanın ağzı).
        public void Konum(Vector3 p) { if (kaynak != null) kaynak.transform.position = p; }

        public void Durdur() { tw.Stop(); if (kaynak != null) kaynak.Stop(); }

        // ---------------- zaman durunca 3B döngüler susar (D2, 2026-12-22) ----------------
        // Mola, yakın bakış, kaza donması, ipucu dükkânı, kayıt geri sarma ve pop-up pencereler oyunu Time.timeScale = 0 ile durdurur.
        // O an çalan bütün 3B döngü kaynakları (DonguSesi'ler: ortam, akvaryum, saat, robot, fıskiye…; müzik kutusu ezgisi; ölçüt:
        // loop + spatialBlend ≥ 0,5) duraklar, zaman akınca kaldıkları yerden sürer. Müzik (2B) ve arayüz sesleri etkilenmez.
        // Karar: AudioListener.pause kullanılmadı: reklamın kendi AudioListener.pause'u (Reklam.SesKis) ile iki neden çakışmaz,
        // kaza donmasında (0,4 sn) çalmakta olan tek seferlik kaza sesi kesilmez. Ek Update yok: Performans izleyicisinin karesinde
        // tek karşılaştırma; kaynaklar yalnız geçiş anında aranır (seyrek).
        public static bool ZamanDurdu { get; private set; }
        static readonly List<AudioSource> duraklatilan = new();

        /// Her kare bir kez çağrılır (Performans izleyicisi): zaman durdu/aktı geçişinde 3B döngüleri duraklatır ya da sürdürür.
        public static void ZamanDenetle()
        {
            bool dur = Time.timeScale <= 0f;
            if (dur == ZamanDurdu) return;
            ZamanDurdu = dur;
            if (dur)
            {
                foreach (var s in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) Duraklat(s);
                return;
            }
            foreach (var s in duraklatilan) if (s != null) s.UnPause(); // bu arada durdurulan (Stop) kaynak yeniden başlamaz
            duraklatilan.Clear();
        }

        static void Duraklat(AudioSource s)
        {
            if (s == null || !s.isPlaying || !s.loop || s.spatialBlend < 0.5f || s.ignoreListenerPause) return;
            s.Pause(); duraklatilan.Add(s);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { ZamanDurdu = false; duraklatilan.Clear(); } // editörde alan yenilemesi kapalıyken oturumlar arası taşınmasın
    }
}
