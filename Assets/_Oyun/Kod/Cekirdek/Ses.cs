using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sesler. Klipler Resources/Sesler/&lt;Tur&gt;/ klasöründe (birden çok çeşit: her çalışta rastgele biri, art arda aynısı değil).
    /// Cal: arayüz sesi (2B, 3 kaynaklı havuz). Cal3B: dünya sesi, kaynağın konumundan (yön ve mesafeyle sönümlenir); 14 kaynaklı
    /// havuz, çalan kaynak başka sese devredilmez; çöp yok.
    /// Kaynaklar: Kenney Impact Sounds + Interface Sounds (CC0) + Freesound/OpenGameArt CC0 (Tasarim/Ses_Kaynaklari.md).
    /// </summary>
    public static partial class Ses
    {
        public enum Tur { Bas, Tik, Yildiz, Odul, Basari, Kaza, Firlat, Sur, Birak, CarpmaSeramik, CarpmaPlastik, Adim, Kikir, Kedi, KediTisla, Sigorta, AgirCekim, GeriSayim, Kapak, Konfeti, Isilti, Zipla, Ret, Tepki,
            // ayak sesleri zemine göre (2026-12-16): Adim = halı; klasörler Sesler/Adim/<Zemin>/ (her zemin ilk basışta yüklenir)
            AdimAhsap, AdimFayans, AdimCim,
            // çocuğun kendi sesi (2026-12-17): Kikir (6 kıkırdama), CocukRet ("ıh-ıh", 4), Sasir (şaşırma, 2) — tek çocuk gibi eşlenmiş;
            // Ret artık yalnız eşya/arayüz "olmaz" sesi (kaydıraklı düdük), Tepki mantar tıpa "pop"
            CocukRet, Sasir,
            // annenin sesi (2026-12-15, anne geliyor): girerken mırıltı, tepkide kızgın ya da memnun mırıltı (Freesound Sadiquecat "Mom" paketi, CC0)
            AnneMirilti, AnneKizgin, AnneMutlu,
            // etkileşim sesleri (2026-12-15, kural: her etkileşimin sesi olur): su sıçraması, çamur şapırtısı, televizyon açılışı
            SuSicrama, Camur, TvAcilis,
            // kum ayak sesi (2026-12-20): sona eklendi (kayıtlı sıra numaraları kaymasın)
            AdimKum,
            // koli bandı (mobil test 3, bantlama A): rulodan açılan "cırrt", kapağa yapışma "tap", kısa kalan bandın geri sarılması "fırrt"
            // (Araclar/Ses/bant_ses_uret.py sentezi; yalnız bantlama penceresinde yüklenir)
            BantCirt, BantYapis, BantGeri,
            // ses entegrasyonu (2026-12-22, kullanıcı seçimi; sona eklendi, kayıtlı sıra numaraları kaymasın):
            // kaza türlerinin kendi sesleri, kapı/dolap/anahtar/kurma/TV, geri sarma (2B), baba horlaması, plaj dalgası
            Kirilma, UnPof, Kopuk, Buhar, Cizim, IslakPat, Kagit, KitapDusme, KumDokulme, BantCekme,
            TvKapanma, IsikAnahtari, KapiAcilis, KapiKapanma, DolapKapanma, Kurma, GeriSarma, Horlama, Dalga }

        // dünya sesi havuzu (O4, 2026-12-22): 10 → 14 kaynak; çalan kaynak başka sese devredilmez (önce boşta kaynak, yoksa en eski).
        // Arayüz sesi (D1): 3 kaynaklı küçük 2B havuz; sonraki çağrının perdesi çalmakta olan uzun pano sesine binmez.
        const int HavuzBoyu = 14, ArayuzBoyu = 3;
        static readonly AudioSource[] arayuz = new AudioSource[ArayuzBoyu];
        static readonly float[] arayuzDolu = new float[ArayuzBoyu], arayuzBas = new float[ArayuzBoyu];
        static int arayuzSira;
        static readonly AudioSource[] havuz = new AudioSource[HavuzBoyu];
        // dolu: kaynağın son klibinin bitiş anı (gerçek zaman; perdeyle uzar), bas: başlama anı (hepsi doluysa en eskisi alınır)
        static readonly float[] havuzDolu = new float[HavuzBoyu], havuzBas = new float[HavuzBoyu];
        static int siradaki;

        /// Havuzdan kaynak seçer: sıradakinden başlayarak ilk boş kaynak (oluşmamış, ya da klibi bitmiş ve çalmıyor); hepsi doluysa
        /// en eski başlayan. Seçilen kaynak doluysa önceki sesi durdurulur (yeni sesin yeri/perdesi ona binmesin). Bellek ayırmaz.
        static int KaynakSec(AudioSource[] h, float[] dolu, float[] bas, ref int sira)
        {
            float simdi = Time.unscaledTime, enEski = float.MaxValue; int sec = -1, eski = sira;
            for (int n = 0; n < h.Length; n++)
            {
                int i = (sira + n) % h.Length;
                var s = h[i];
                if (s == null || (simdi >= dolu[i] && !s.isPlaying)) { sec = i; break; }
                if (bas[i] < enEski) { enEski = bas[i]; eski = i; }
            }
            if (sec < 0) { sec = eski; if (h[sec] != null) h[sec].Stop(); }
            sira = (sec + 1) % h.Length;
            return sec;
        }

        static void Isaretle(float[] dolu, float[] bas, int i, AudioClip k, float perde)
        {
            float simdi = Time.unscaledTime;
            bas[i] = simdi; dolu[i] = simdi + k.length / Mathf.Max(0.05f, Mathf.Abs(perde));
        }
        static readonly Dictionary<Tur, AudioClip[]> klipler = new();
        static readonly Dictionary<Tur, int> sonCalinan = new();

        static string Klasor(Tur tur) => tur switch
        {
            Tur.Adim => "Sesler/Adim/Hali",
            Tur.AdimAhsap => "Sesler/Adim/Ahsap",
            Tur.AdimFayans => "Sesler/Adim/Fayans",
            Tur.AdimCim => "Sesler/Adim/Cim",
            Tur.AdimKum => "Sesler/Adim/Kum", // 2026-12-20: sentez (Araclar/Ses/kum_adim_uret.py), yalnız kuma basınca yüklenir
            _ => "Sesler/" + tur,
        };

        public static bool CocukSesiMi(Tur tur) => tur == Tur.Kikir || tur == Tur.CocukRet || tur == Tur.Sasir;

        public static bool AdimMi(Tur tur) => tur == Tur.Adim || tur == Tur.AdimAhsap || tur == Tur.AdimFayans || tur == Tur.AdimCim || tur == Tur.AdimKum;

        /// Son çalınan dünya sesinin klibi (geliştirici günlüğü için; ayak sesi doğrulaması).
        public static AudioClip SonKlip { get; private set; }
        /// Son çalınan arayüz (2B) sesinin klibi (doğrulama günlüğü).
        public static AudioClip SonArayuzKlip { get; private set; }

        // ayak sesi sönümü (2026-12-16): logaritmik sönüm tavandaki kameraya (3-6 m) varınca sesi kısıyordu; oda ölçeğinde düz başlayıp
        // yumuşakça inen özel eğri (erişime göre ölçeklenir): yakın tam, oda karşısı ~yarım, erişimde sıfır
        static readonly AnimationCurve adimSonum = new(new Keyframe(0f, 1f), new Keyframe(0.12f, 1f), new Keyframe(0.4f, 0.72f), new Keyframe(0.7f, 0.35f), new Keyframe(1f, 0f));

        static AudioClip Sec(Tur tur)
        {
            if (!klipler.TryGetValue(tur, out var k)) { k = Resources.LoadAll<AudioClip>(Klasor(tur)); klipler[tur] = k; }
            if (k == null || k.Length == 0) return null;
            if (k.Length == 1) return k[0];
            sonCalinan.TryGetValue(tur, out int son);
            int i = Random.Range(0, k.Length - 1); if (i >= son) i++; // art arda aynısı çalmasın
            sonCalinan[tur] = i;
            return k[i];
        }

        /// Arayüz sesi (yönsüz).
        /// Bu ana dek ışıltı sesi çalmaz (logo ışıltısından hemen sonra ana menüdeki ikinci ışıltı duyulmasın; 2026-12-16).
        public static float IsiltiSusana;

        public static void Cal(Tur tur, float ses = 1f, float perde = 1f)
        {
            if (!Application.isPlaying) return;
            if (tur == Tur.Isilti && Time.unscaledTime < IsiltiSusana) return;
            Klip(Sec(tur), ses * Kazanc2B(tur), perde);
        }

        /// Verilen klibi arayüz sesi olarak çalar (dünyaya özel paketlerden gelen klipler için; 2026-12-19 Dünya 2/3).
        public static void Klip(AudioClip k, float ses = 1f, float perde = 1f)
        {
            if (!Application.isPlaying || k == null) return;
            SesSiniri.Tak();
            int i = KaynakSec(arayuz, arayuzDolu, arayuzBas, ref arayuzSira);
            var a = arayuz[i];
            if (a == null)
            {
                var g = new GameObject("ArayuzSesi" + i); Object.DontDestroyOnLoad(g);
                a = g.AddComponent<AudioSource>(); a.spatialBlend = 0f; a.playOnAwake = false;
                a.outputAudioMixerGroup = Grup("Arayuz");
                arayuz[i] = a;
            }
            a.pitch = perde * Random.Range(0.96f, 1.04f);
            Isaretle(arayuzDolu, arayuzBas, i, k, a.pitch);
            SonArayuzKlip = k; // doğrulama günlüğü (2B çağrı doğrulaması)
            a.PlayOneShot(k, ses);
        }

        /// Dünya sesi: verilen konumdan, 3B. erisim: sesin duyulduğu en uzak mesafe (metre).
        public static void Cal3B(Tur tur, Vector3 konum, float ses = 1f, float perde = 1f, float erisim = 14f)
        {
            if (!Application.isPlaying) return;
            Klip3B(Sec(tur), konum, ses * Kazanc3B(tur), perde, erisim, tur);
        }

        /// Verilen klibi dünya sesi olarak (3B) çalar; tur yalnız ayak/çocuk sesi kuralları için.
        public static void Klip3B(AudioClip k, Vector3 konum, float ses = 1f, float perde = 1f, float erisim = 14f, Tur tur = Tur.Tepki)
        {
            if (!Application.isPlaying || k == null) return;
            SesSiniri.Tak();
            int i = KaynakSec(havuz, havuzDolu, havuzBas, ref siradaki);
            var s = havuz[i];
            if (s == null)
            {
                var g = new GameObject("DunyaSesi" + i); Object.DontDestroyOnLoad(g);
                s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 1f;
                s.rolloffMode = AudioRolloffMode.Logarithmic; s.minDistance = YakinMesafe; s.dopplerLevel = 0f;
                s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, adimSonum); // yalnız ayak seslerinde kullanılır
                havuz[i] = s;
            }
            s.transform.position = konum; s.maxDistance = erisim;
            bool adim = AdimMi(tur);
            s.rolloffMode = adim ? AudioRolloffMode.Custom : AudioRolloffMode.Logarithmic;
            s.outputAudioMixerGroup = Grup(adim ? "Adim" : "Dunya");
            SonKlip = k;
            // çocuk sesi (2026-12-17): klipler tek çocuk gibi perde/ses eşlendi; çeşitlilik klip sayısından gelir, perde yalnız ±%4
            // (çağıranın perdesi de ±%4'e sıkışır, yoksa başka çocuk gibi duyulur)
            bool cocukSesi = CocukSesiMi(tur);
            if (cocukSesi) perde = Mathf.Clamp(perde, 0.98f, 1.02f);
            s.pitch = perde * (cocukSesi ? Random.Range(0.98f, 1.02f) : adim ? Random.Range(0.92f, 1.08f) : Random.Range(0.93f, 1.07f)) * Mathf.Lerp(0.55f, 1f, Mathf.Max(0.05f, Time.timeScale)); // ağır çekimde ses kalınlaşır
            Isaretle(havuzDolu, havuzBas, i, k, s.pitch);
            s.PlayOneShot(k, ses);
        }
    }
}
