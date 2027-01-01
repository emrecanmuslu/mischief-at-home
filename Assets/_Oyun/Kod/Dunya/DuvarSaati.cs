using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Pilli duvar saati (Seviye 10, 2026-12-13; ters köşe "zamanı kullan"): pili bitmiş, durmuş. Pil, saatin pil yerine
    /// (duvar yuvası) bırakılınca içine girer, saniye kolu döner. Pilliyken saate dokununca keçe saat penceresi açılır
    /// (Seviye 34, 2026-12-27 kullanıcı isteği: saat kendiliğinden dönmesin): oyuncu yelkovanı daire çizerek çevirir, akrep
    /// orantılı döner; çalma saatine gelince kollar oturur, pencere kapanır, dünyadaki saat o saate döner ve
    /// "Dokunuldu saat → &lt;saat&gt;" yayınlanır (ör. "9"). Pilsizken dokunuş boş tıklar ("pilsiz").
    /// Kollar yerel z ekseninde döner; saatin önü yerel -z. Update yok.
    /// </summary>
    public class DuvarSaati : Etkilesimli, IDokunulur, IBaslangicDurumu, ITestCozum, IVarisTepkisi
    {
        public Transform akrep, yelkovan, saniye;
        [Tooltip("Pilin bırakıldığı yer (saatin çocuğu, duvar yuvası; yalnız pili kabul eder)")]
        public Yuva pilYuva;
        public string pil = "pil";
        public bool pilli;
        [Range(1, 12)] public int saat = 7;
        [Tooltip("Bu saate gelince küçük bir çan (tık tık) çalar")]
        public int calma = 9;

        Tween saniyeTw; Sequence ayar; Vector3 olcek;
        DonguSesi tikTak; // pilliyken tik-tak döngüsü (ses entegrasyonu 2026-12-22)
        Tween tikTakTw;
        /// D6 (2026-12-22): başlangıçta pilli saat yükleme örtüsü altında kurulur; tik-tak örtü kapanınca başlar.
        void TikTakAc()
        {
            tikTakTw.Stop();
            if (YuklemeEkrani.Acik) { tikTakTw = Tween.Delay(this, 0.25f, s => s.TikTakAc()); return; }
            tikTak ??= new DonguSesi(transform, "Sesler/Saat", 0.85f, 1.2f, 6f); tikTak.Ac(0.2f, false);
        }

        void Awake()
        {
            olcek = transform.localScale;
            if (akrep != null) akrep.localRotation = Quaternion.Euler(0, 0, -saat * 30f);
            if (yelkovan != null) yelkovan.localRotation = Quaternion.identity;
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += OlayGeldi; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= OlayGeldi; saniyeTw.Stop(); ayar.Stop(); tikTakTw.Stop(); tikTak?.Durdur(); }

        void OlayGeldi(Olay o)
        {
            if (pilli || o.tur != OlayTuru.Konuldu || pilYuva == null || o.yer != pilYuva.kimlik || o.esya != pil) return;
            pilli = true;
            if (Etkilesimli.Bul(pil) is SurukleEsya p)
            {
                // pil saatin arkasına kayar ve kaybolur
                p.kilitli = true;
                var t = p.transform;
                Sequence.Create()
                    .Chain(Tween.Position(t, pilYuva.transform.position + transform.forward * 0.02f, 0.15f, Ease.InQuad))
                    .Group(Tween.Scale(t, Vector3.zero, 0.18f, Ease.InBack))
                    .ChainCallback(t, x => x.gameObject.SetActive(false));
            }
            Tween.PunchScale(transform, olcek * 0.08f, 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.7f, 1.5f, 8f);
            Parcacik.Sac(transform.position, new Color(1f, 0.86f, 0.45f), 4, 0.15f);
            if (saniye != null) saniyeTw = Tween.LocalEulerAngles(saniye, Vector3.zero, new Vector3(0, 0, -360f), 60f, Ease.Linear, -1);
            TikTakAc();
        }

        bool dustu;
        /// Kaza varışı (Kaza.tetik; S97/S106 "saat yere düştü, zemberekler fırladı", 2027-01-01): saat duvardan kayıp düşer,
        /// sırtüstü yere çarpar, zıplar; tik-tak susar, sarı zemberek/dişli kırıntıları saçılır. Yerde kalır.
        public void CocukVardi()
        {
            if (dustu) return; dustu = true;
            saniyeTw.Stop(); ayar.Stop(); tikTakTw.Stop(); tikTak?.Durdur();
            var bas = transform.position;
            // saatin önü yerel -z: duvardan odaya doğru; altında eşya (kanepe, komodin) varsa üstünden aşıp önündeki boş zemine düşer
            var odaYon = -transform.forward; odaYon.y = 0f; odaYon = odaYon.sqrMagnitude > 1e-4f ? odaYon.normalized : Vector3.back;
            var rler = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            var son = bas + odaYon * 0.35f;
            for (float d = 0.35f; d <= 1.4f; d += 0.1f)
            {
                son = bas + odaYon * d; var kutu = new Bounds(new Vector3(son.x, 0.15f, son.z), new Vector3(0.3f, 0.3f, 0.3f)); bool dolu = false;
                foreach (var r in rler)
                {
                    if (!r.enabled || r.transform.IsChildOf(transform) || r is ParticleSystemRenderer) continue;
                    var b = r.bounds; if (b.size.x > 2.5f || b.size.z > 2.5f || b.size.y > 2.2f) continue; // oda duvarı/zemini
                    if (b.Intersects(kutu)) { dolu = true; break; }
                }
                if (!dolu) break;
            }
            float zem = 0f;
            foreach (var h in Physics.RaycastAll(new Vector3(son.x, bas.y, son.z), Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore))
                if (h.collider.transform != transform && !h.collider.transform.IsChildOf(transform) && h.point.y > zem && h.point.y < 0.3f) zem = h.point.y;
            son.y = zem + 0.03f; float kavis = Mathf.Clamp((son - bas).magnitude * 0.15f, 0.05f, 0.3f);
            var r0 = transform.rotation; var r1 = Quaternion.LookRotation(Vector3.down, -transform.up); // yerel -z (ön) yukarı bakar: sırtüstü
            var r1b = Quaternion.LookRotation(Vector3.down, transform.up);
            var hedefR = Quaternion.Angle(r0, r1) < Quaternion.Angle(r0, r1b) ? r1 : r1b;
            Sequence.Create()
                .Chain(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 12f), 0.3f, 6))
                .Chain(Tween.Custom(this, 0f, 1f, 0.45f, (s, v) => { s.transform.position = Vector3.Lerp(bas, son, v) + Vector3.up * (Mathf.Sin(v * Mathf.PI) * kavis); s.transform.rotation = Quaternion.Slerp(r0, hedefR, v); }, Ease.InQuad))
                .ChainCallback(this, s =>
                {
                    Ses.Cal3B(Ses.Tur.Kaza, son, 0.9f, 1.2f, 18f);
                    Ses.Cal3B(Ses.Tur.Tik, son, 0.8f, 0.7f, 10f);
                    Parcacik.Sac(son + Vector3.up * 0.05f, new Color(0.95f, 0.78f, 0.30f), 12, 0.7f);
                    Titresim.Cal(Titresim.Tur.Sert);
                })
                .Chain(Tween.PositionY(transform, son.y + 0.06f, 0.12f, Ease.OutQuad))
                .Chain(Tween.PositionY(transform, son.y, 0.12f, Ease.InQuad));
        }

        /// Başlangıç durumu "pilli" (Seviye 34, 2026-12-14: pil adımı kalktı): saat pilli başlar, saniye kolu döner.
        public void BaslangicDurumu(string durum)
        {
            if (durum != "pilli" || pilli) return;
            pilli = true;
            if (pilYuva != null) pilYuva.gameObject.SetActive(false);
            if (saniye != null) saniyeTw = Tween.LocalEulerAngles(saniye, Vector3.zero, new Vector3(0, 0, -360f), 60f, Ease.Linear, -1);
            TikTakAc();
        }

        public void Dokun()
        {
            if (!pilli)
            {
                Tween.StopAll(transform); transform.localScale = olcek;
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 6f), 0.3f, 12);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.7f, 0.7f, 8f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "pilsiz");
                return;
            }
            if (KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            if (saat == calma) { Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 4f), 0.25f, 10); Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.6f, 1.1f, 8f); return; }
            KecePopUp.Ac(PopUpModu.Kadran, r => { if (r == 1 && this != null) SaatAyarla(calma); }, ayar: new PopUpAyar { kadran = "saat", saatBas = saat, saatHedef = calma });
        }

        /// Otomatik çözücü (SeviyeTest): pencere açmadan saati çalma saatine getirir.
        public void TestCoz() { if (pilli && saat != calma) SaatAyarla(calma); }

        /// Dünyadaki saat yeni saate döner (yelkovan aradaki turları atar), çalma saatinde çan çalar, olay yayınlanır.
        void SaatAyarla(int yeni)
        {
            int tur = Mathf.Abs(yeni - saat); if (tur > 6) tur = 12 - tur;
            saat = yeni;
            ayar.Stop();
            var hedef = Quaternion.Euler(0, 0, -saat * 30f);
            ayar = Sequence.Create();
            if (akrep != null) ayar.Group(Tween.LocalRotation(akrep, hedef, 0.35f, Ease.OutBack));
            if (yelkovan != null) ayar.Group(Tween.Custom(this, 0f, 1f, 0.35f, (s, t) => s.yelkovan.localRotation = Quaternion.Euler(0, 0, -360f * Mathf.Max(1, tur) * t)));
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 1.1f, 8f);
            if (saat == calma)
            {
                // çan: iki tık, saat hafifçe sallanır
                Tween.Delay(this, 0.4f, s => Ses.Cal3B(Ses.Tur.Tik, s.transform.position, 0.9f, 1.6f, 10f));
                Tween.Delay(this, 0.65f, s => Ses.Cal3B(Ses.Tur.Tik, s.transform.position, 0.9f, 1.6f, 10f));
                Tween.PunchScale(transform, olcek * 0.1f, 0.5f, 5);
            }
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, saat.ToString());
        }
    }
}
