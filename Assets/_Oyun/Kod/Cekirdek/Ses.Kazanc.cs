using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Yaramaz
{
    /// <summary>
    /// Ses dengesi (mobil test 3, 2026-12-22). Ölçüm: dinleyicinin (tavan kamerası) duyduğu karışım, çocuk 4,5 m uzakta, her tür
    /// kodun ortalama `ses` değeriyle; etkin RMS (tepenin −40 dB üstündeki 50 ms pencereler) ve tepe, dBFS (editörde SesOlcer).
    /// Önceki durum: dünya sesleri (kaza, kırılma, kedi, televizyon) −33…−44 dB'de arayüz seslerinin (−14…−25) çok altında
    /// kalıyordu, ayak sesi ise kazadan gürdü; ağır çekim −14 ile en gür sesti. Hedefler: arayüz geri bildirimi ≈ −24, ödül −21,
    /// büyük dünya olayı (kaza, sigorta) ≈ −22, orta (fırlatma, çarpma, çocuk sesi, kedi) −25…−28, küçük (sürükleme, bırakma)
    /// ≈ −30, çocuğun ayak sesi ≈ −36 (sürekli çaldığı için en altta), müzik oyunda ≈ −31.
    /// Çarpanlar türün ortalama düzeyini hedefe getirir (1'den büyük olabilir: PlayOneShot'ta ölçüm doğrulandı); taşma
    /// AnaKarisim'in Master sıkıştırıcısı ve dinleyicideki tepe sınırlayıcısıyla (SesSiniri) korunur. 3B sesler 2 m'ye kadar tam duyulur (eskiden 1,2: kamera 3–5 m uzakta,
    /// dünya sesleri ~4,5 dB daha kısıktı). Karıştırıcı grupları: Muzik, Arayuz, Dunya, Adim (ileride Ayarlar'da ayrı sürgü).
    /// </summary>
    public static partial class Ses
    {
        /// Logaritmik sönümde tam duyulan mesafe (m).
        public const float YakinMesafe = 2f;

        /// Arayüz (2B) sesinin tür çarpanı.
        public static float Kazanc2B(Tur tur) => tur switch
        {
            Tur.Bas => 0.8f, Tur.Tik => 1.5f, Tur.Yildiz => 1.25f, Tur.Odul => 0.83f, Tur.Basari => 0.85f,
            Tur.AgirCekim => 0.5f, Tur.GeriSayim => 2f, Tur.Ret => 0.78f, Tur.Isilti => 1.6f, Tur.Kapak => 1.1f,
            Tur.Zipla => 1.25f, Tur.Sur => 1.25f, Tur.Tepki => 0.6f, Tur.BantCirt => 1.2f, Tur.BantYapis => 0.85f,
            // ses entegrasyonu (2026-12-22): kaza panosu yerine geçtiği eski pano sesinin 1–3 dB altında (eski Kaza panosuyla kırılma eşit),
            // dinleyicide ölçülüp düzeltildi (S1, 4,5 m): pano sesleri −21…−26, geri sarma ≈ −24
            Tur.Kirilma => 1.3f, Tur.UnPof => 1.2f, Tur.Kopuk => 0.75f, Tur.Buhar => 0.9f, Tur.Cizim => 1.1f, Tur.IslakPat => 1.05f,
            Tur.Kagit => 1.5f, Tur.KitapDusme => 0.85f, Tur.KumDokulme => 1.15f, Tur.BantCekme => 1.4f, Tur.GeriSarma => 0.85f,
            _ => 1f,
        };

        /// Dünya (3B) sesinin tür çarpanı.
        public static float Kazanc3B(Tur tur) => tur switch
        {
            Tur.Kaza => 2f, Tur.Sur => 1.9f, Tur.Birak => 1.9f, Tur.CarpmaSeramik => 2.5f, Tur.CarpmaPlastik => 1.8f,
            Tur.Kikir => 1.7f, Tur.CocukRet => 1.55f, Tur.Sasir => 1.2f, Tur.Kedi => 3f, Tur.KediTisla => 1.7f,
            Tur.SuSicrama => 2.2f, Tur.Camur => 2.2f, Tur.TvAcilis => 4f, Tur.Isilti => 1.9f, Tur.Kapak => 1.15f,
            Tur.Tik => 2f, Tur.Ret => 0.85f, Tur.Zipla => 1.6f,
            // ayak sesleri zemine göre eşitlenir (dosyalar arasında 10 dB fark vardı) ve kazanın 12–14 dB altına iner
            Tur.Adim => 0.56f, Tur.AdimAhsap => 0.4f, Tur.AdimFayans => 0.62f, Tur.AdimCim => 0.85f, Tur.AdimKum => 0.38f,
            // ses entegrasyonu (2026-12-22): gerçek kayıtlar, dinleyicide ölçülüp düzeltildi: kırılma ≈ −23, kaza efektleri −23…−25,
            // kapı/dolap/anahtar/TV −25…−27, horlama ≈ −27, dalga ≈ −28; anne sesleri konuşma çapası (≈ −22)
            Tur.Kirilma => 3.1f, Tur.UnPof => 1.8f, Tur.Kopuk => 1.8f, Tur.Buhar => 1.8f, Tur.Cizim => 2.35f, Tur.IslakPat => 2.1f,
            Tur.Kagit => 2.4f, Tur.KitapDusme => 1.5f, Tur.KumDokulme => 2f, Tur.BantCekme => 2.2f,
            Tur.TvKapanma => 1.4f, Tur.IsikAnahtari => 3.3f, Tur.KapiAcilis => 2.5f, Tur.KapiKapanma => 2.4f, Tur.DolapKapanma => 2.4f,
            Tur.Kurma => 3.3f, Tur.Horlama => 1.65f, Tur.Dalga => 2.5f,
            Tur.AnneMirilti => 1.8f, Tur.AnneKizgin => 2.6f, Tur.AnneMutlu => 1.8f,
            _ => 1f,
        };

        static AudioMixer karisim; static bool karisimArandi;
        static readonly Dictionary<string, AudioMixerGroup> gruplar = new();

        /// AnaKarisim'in grubu (Muzik, Arayuz, Dunya, Adim); karıştırıcı yoksa null (ses doğrudan çıkışa gider).
        public static AudioMixerGroup Grup(string ad)
        {
            if (!karisimArandi) { karisimArandi = true; karisim = Resources.Load<AudioMixer>("Karisim/AnaKarisim"); }
            if (karisim == null) return null;
            if (!gruplar.TryGetValue(ad, out var g)) { var b = karisim.FindMatchingGroups(ad); g = b.Length > 0 ? b[0] : null; gruplar[ad] = g; }
            return g;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void KarisimSifirla() { karisim = null; karisimArandi = false; gruplar.Clear(); }
    }
}
