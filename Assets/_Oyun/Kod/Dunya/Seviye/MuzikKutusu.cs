using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tahta müzik kutusu (Seviye 7 gizli çözümü, yeniden tasarım 2026-12-14). Kısa dokunuşla (Yakından bak → Çevir) kurma kolu
    /// yarım tur döner; iki kurmada kapak açılır, içindeki ay döner ve kısık bir ninni çalar (12 sn), sonra kapak kapanır.
    /// Kurulunca "Dokunuldu muzikKutusu → kuruldu" yayınlanır (bölüm verisi çocuğu ninniye yöneltir).
    /// Ses: müzik kutusu ezgisi (Resources/Sesler/MuzikKutusu/Ezgi, 2026-12-22) kutunun yerinden 3B çalar, mesafeyle söner (kısa erişim); müzik ayarı kapalıysa
    /// yalnız görüntü. Update yok: tween ve gecikmeler.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class MuzikKutusu : MonoBehaviour, IDokunulur
    {
        [Tooltip("Yan yüzdeki kurma kolu (yerel x ekseninde döner)")] public Transform kol;
        [Tooltip("Arka kenarından menteşeli kapak (yerel x ekseninde açılır)")] public Transform kapak;
        [Tooltip("Kutunun içinde dönen ay")] public Transform ay;
        [Tooltip("Kaç kurmada çalar")] public int gerekenKurma = 2;
        public float ninniSuresi = 12f, duzey = 0.35f, erisim = 6f;
        [Tooltip("Ezginin perdesi (1 = kaydın kendi perdesi). Eski 'perde' alanı (0,82, bölüm müziğini kalınlaştırıyordu) 2026-12-22'de\nbu yeni alana geçti; prefabdaki eski değer okunmaz.")]
        public float ezgiPerde = 1f;

        SurukleEsya esya; AudioSource kaynak; int kurma; bool caliyor;
        Tween ayTw, sesTw; Quaternion kapakKapali;

        void Awake()
        {
            esya = GetComponent<SurukleEsya>();
            if (kapak != null) kapakKapali = kapak.localRotation;
        }

        void OnDisable()
        {
            ayTw.Stop(); sesTw.Stop(); Tween.StopAll(onTarget: this); // bölüm kapanırken bekleyen gecikmeler sessizce düşer
            if (kaynak != null) kaynak.Stop();
        }

        public void Dokun()
        {
            if (esya == null || esya.kirikMi) return;
            if (caliyor) { Tween.PunchScale(transform, transform.localScale * 0.05f, 0.25f, 6); return; }
            // 2026-12-27 (kullanıcı kuralı: fiziksel iş mini oyunla): kurma kolu keçe pencerede daire çizerek çevrilir, yay göstergesi dolar
            if (KecePopUp.Acik) return;
            KecePopUp.Ac(PopUpModu.Kurma, new PopUpAyar { kurma = "kutu" }, s => { if (s > 0 && this != null && !caliyor) Kuruldu(); });
        }

        /// Pencerede kurma bitti: kol dünyada da tam tur döner, yay tıkırtısı, kapak açılıp ninni çalar.
        void Kuruldu()
        {
            if (esya == null || esya.kirikMi) return;
            kurma = gerekenKurma;
            if (kol != null) { var bas = kol.localRotation; Tween.Custom(kol, 0f, 360f, 0.5f, (k, v) => k.localRotation = bas * Quaternion.Euler(v, 0f, 0f), Ease.OutCubic); }
            Ses.Cal3B(Ses.Tur.Kurma, transform.position, 0.8f, 0.95f + kurma * 0.06f, 6f); // yay kurma tıkırtısı
            Tween.PunchScale(transform, transform.localScale * 0.06f, 0.25f, 6);
            if (kurma >= gerekenKurma) Tween.Delay(this, 0.4f, m => m.Cal());
        }

        void Cal()
        {
            caliyor = true; kurma = 0;
            if (kapak != null) Tween.LocalRotation(kapak, kapakKapali * Quaternion.Euler(-100f, 0f, 0f), 0.6f, Ease.OutCubic);
            if (ay != null) ayTw = Tween.LocalEulerAngles(ay, Vector3.zero, new Vector3(0f, 360f, 0f), 3f, Ease.Linear, -1);
            Parcacik.Sac(transform.position + Vector3.up * 0.2f, new Color(0.95f, 0.85f, 0.55f), 4, 0.25f);
            if (Ayarlar.Muzik)
            {
                if (kaynak == null)
                {
                    var k = Resources.Load<AudioClip>("Sesler/MuzikKutusu/Ezgi");
                    if (k != null)
                    {
                        kaynak = gameObject.AddComponent<AudioSource>();
                        kaynak.clip = k; kaynak.loop = true; kaynak.playOnAwake = false; kaynak.pitch = ezgiPerde;
                        kaynak.spatialBlend = 1f; kaynak.rolloffMode = AudioRolloffMode.Logarithmic;
                        kaynak.outputAudioMixerGroup = Ses.Grup("Dunya");
                        kaynak.minDistance = 0.5f; kaynak.maxDistance = erisim; kaynak.dopplerLevel = 0f;
                    }
                }
                if (kaynak != null) { kaynak.volume = 0f; kaynak.Play(); sesTw.Stop(); sesTw = Tween.AudioVolume(kaynak, duzey, 0.8f); }
            }
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "kuruldu");
            Tween.Delay(this, ninniSuresi, m => m.Bitir());
        }

        void Bitir()
        {
            caliyor = false; ayTw.Stop();
            if (kapak != null) Tween.LocalRotation(kapak, kapakKapali, 0.5f, Ease.InOutSine);
            if (kaynak != null && kaynak.isPlaying) { sesTw.Stop(); sesTw = Tween.AudioVolume(kaynak, 0f, 1f).OnComplete(this, m => { if (m.kaynak != null) m.kaynak.Stop(); }); }
        }
    }
}
