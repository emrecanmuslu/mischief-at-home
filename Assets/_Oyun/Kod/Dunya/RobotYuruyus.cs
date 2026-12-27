using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Hareket eden hedefin varacağı yer (2026-12-27): çocuk yürüyen bir nesneye (pil takılınca yürüyen robot) giderken onun eski yerine
    /// değil duracağı yere yönelir (Etkilesimli.Yaklasma bunu kullanır).
    /// </summary>
    public interface IVarisYeri { Vector3 VarisYeri { get; } }

    /// <summary>
    /// Kurmalı robotun uyanışı (Seviye 46/48, kullanıcı bildirimi 2026-12-27: "pil takılınca robot olduğu yerde duruyor"). Pil yuvaya
    /// girince robot uyanır: gözleri ve göğüs paneli yanıp söner, "bip bip" der (3B), kurma anahtarı döner; çocuğa doğru dönüp
    /// paytak paytak yürür (sallanma + sekme, adım tıkırtısı, motor vızıltısı 3B). Yüksekteyse (tezgâh, masa) kenara kadar yürüyüp
    /// yere hoplar (iniş tozu, sekme). Çocuğa ~1 m kala durur, sevinçle döner ve bir süre bip bip dans eder: çocuk onun peşine
    /// takılsın diye. Yol pil takılınca hesaplanır (IVarisYeri): çocuk robotun duracağı yere koşar. Update yok: her şey tween/dizi.
    /// </summary>
    [RequireComponent(typeof(Kumanda))]
    public class RobotYuruyus : MonoBehaviour, IVarisYeri
    {
        [Tooltip("Yanıp sönen ışıklar (gözler, göğüs paneli, anten topu)")] public Renderer[] isiklar;
        [Tooltip("Yürürken dönen kurma anahtarı (pivot; yerel z ekseninde döner)")] public Transform kurma;
        [Tooltip("Yerde yürüme hızı (m/sn)")] public float hiz = 0.55f;
        [Tooltip("Çocuğa en çok bu kadar yaklaşır (m)")] public float cocugaKalan = 1.0f;
        [Tooltip("Yerde en çok yürüyeceği yol (m)")] public float enCokYol = 1.5f;

        Kumanda kumanda; SurukleEsya esya; Collider[] carpistiricilar;
        bool uyandi, varisVar; Vector3 varis; Color[] isikRenk; DonguSesi motor; Sequence akis, isikDongu; Tween kurmaTw;

        public Vector3 VarisYeri => varisVar ? varis : transform.position;

        void Awake()
        {
            kumanda = GetComponent<Kumanda>(); esya = GetComponent<SurukleEsya>();
            if (isiklar != null)
            {
                isikRenk = new Color[isiklar.Length];
                for (int i = 0; i < isiklar.Length; i++)
                    isikRenk[i] = isiklar[i] != null && isiklar[i].TryGetComponent<ModelRengi>(out var mr) ? mr.renk
                        : isiklar[i] != null && isiklar[i].sharedMaterial != null && isiklar[i].sharedMaterial.HasProperty("_BaseColor") ? isiklar[i].sharedMaterial.GetColor("_BaseColor") : Color.white;
            }
        }
        void OnEnable() => Olaylar.Oldu += Geldi;
        void OnDisable() { Olaylar.Oldu -= Geldi; akis.Stop(); isikDongu.Stop(); kurmaTw.Stop(); motor?.Durdur(); }

        void Geldi(Olay o)
        {
            if (uyandi || kumanda == null || kumanda.pilYuva == null || o.tur != OlayTuru.Konuldu || o.yer != kumanda.pilYuva.kimlik || o.esya != kumanda.pil) return;
            uyandi = true;
            Hazirla();
            Tween.Delay(this, 0.45f, r => r.Uyan()); // pil kapağın içine kaysın (Kumanda), sonra uyanış
        }

        // ---------------- yol: pil takıldığı an hesaplanır (çocuk duracağı yere koşsun) ----------------
        Vector3 yuksekBas, kenar, inis; bool yuksekte;

        void Hazirla()
        {
            if (esya != null)
            {
                esya.kilitli = true;
                var rb = esya.Govde;
                if (rb != null) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            }
            // kendi çarpıştırıcıları yol ararken ışını kesmesin; yürürken çocuğa/eşyaya takılmasın (iniş sonunda geri açılır)
            carpistiricilar = GetComponentsInChildren<Collider>();
            foreach (var c in carpistiricilar) c.enabled = false;

            var p = transform.position;
            var yn = BolumYoneticisi.Etkin; var cocuk = yn != null && yn.cocuk != null ? yn.cocuk.transform.position : p + Vector3.back * 2f;
            var yon = cocuk - p; yon.y = 0f; yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.back;
            var yer = p; yuksekte = p.y > 0.2f;
            if (yuksekte)
            {
                // yüzeyin kenarını bul: robotun altı boşalana dek ileri yokla (en çok 0,9 m)
                float s = 0.05f; bool bulundu = false;
                for (; s <= 0.9f; s += 0.04f)
                    if (!Physics.Raycast(p + yon * s + Vector3.up * 0.08f, Vector3.down, 0.2f, ~0, QueryTriggerInteraction.Ignore)) { bulundu = true; break; }
                if (!bulundu) yuksekte = false; // kenar yok: yüksekte kalır, yalnız yerinde dans eder
                else
                {
                    yuksekBas = p; kenar = p + yon * Mathf.Max(0f, s - 0.07f);
                    inis = kenar + yon * 0.32f; inis.y = 0f;
                    if (Physics.Raycast(inis + Vector3.up * 0.5f, Vector3.down, out var z, 1f, ~0, QueryTriggerInteraction.Ignore) && z.point.y < 0.15f) inis.y = z.point.y;
                    yer = inis;
                }
            }
            // yerde çocuğa doğru yürür, ~1 m kala durur; oda sınırının içinde kalır
            var d = cocuk - yer; d.y = 0f; float yol = yuksekte || yer.y < 0.2f ? Mathf.Clamp(d.magnitude - cocugaKalan, 0f, enCokYol) : 0f;
            varis = yer + (d.sqrMagnitude > 0.0001f ? d.normalized : yon) * yol;
            if (esya != null && esya.odaSiniri != Vector4.zero)
            {
                var s4 = esya.odaSiniri;
                varis.x = Mathf.Clamp(varis.x, s4.x + 0.3f, s4.y - 0.3f); varis.z = Mathf.Clamp(varis.z, s4.z + 0.3f, s4.w - 0.3f);
            }
            varisVar = true;
        }

        // ---------------- uyanış → yürüyüş → (hoplama) → yürüyüş → dans ----------------
        void Uyan()
        {
            IsiklariYak(true);
            Bip(1.35f); Tween.Delay(this, 0.28f, r => r.Bip(1.6f));
            Parcacik.Sac(transform.position + Vector3.up * 0.3f, new Color(1f, 0.9f, 0.45f), 6, 0.35f);
            Tween.PunchLocalPosition(transform, Vector3.up * 0.05f, 0.35f, 4);
            if (kurma != null) { var k0 = kurma.localRotation; kurmaTw = Tween.Custom(this, 0f, 360f, 0.6f, (r, a) => r.kurma.localRotation = k0 * Quaternion.Euler(0f, 0f, a), Ease.Linear, -1); }
            motor ??= new DonguSesi(transform, "Sesler/RobotSupurge", 0.22f, 0.6f, 6f);
            motor.Perde(1.7f);

            var s = Sequence.Create().ChainDelay(0.55f);
            var p0 = transform.position;
            if (yuksekte)
            {
                s.Chain(Don(kenar - p0, 0.3f));
                s.ChainCallback(this, r => r.motor.Ac(0.3f));
                s.Chain(Yuru(p0, kenar));
                s.Chain(Hopla(kenar, inis));
                s.Chain(Don(varis - inis, 0.25f));
                s.Chain(Yuru(inis, varis));
            }
            else
            {
                s.Chain(Don(varis - p0, 0.3f));
                s.ChainCallback(this, r => r.motor.Ac(0.3f));
                s.Chain(Yuru(p0, varis));
            }
            s.ChainCallback(this, r => r.Vardi());
            akis = s;
        }

        /// Yüzünü yöne çevirir (modelin önü yerel -z).
        Tween Don(Vector3 yon, float sure)
        {
            yon.y = 0f; if (yon.sqrMagnitude < 0.0001f) return Tween.Delay(0.01f);
            return Tween.Rotation(transform, Quaternion.LookRotation(-yon.normalized, Vector3.up), sure, Ease.InOutSine);
        }

        /// Paytak yürüyüş: iki yana sallanır, her adımda hafifçe sekip tıkırdar.
        Sequence Yuru(Vector3 a, Vector3 b)
        {
            var yatay = b - a; yatay.y = 0f; float yol = yatay.magnitude;
            if (yol < 0.02f) return Sequence.Create().ChainDelay(0.01f);
            float sure = Mathf.Max(0.3f, yol / hiz);
            var dik = Quaternion.LookRotation(-yatay.normalized, Vector3.up);
            int adimSay = Mathf.Max(2, Mathf.RoundToInt(sure * 5f)); int sonAdim = -1;
            return Sequence.Create().Chain(Tween.Custom(this, 0f, 1f, sure, (r, u) =>
            {
                float faz = u * adimSay * Mathf.PI;
                r.transform.position = Vector3.Lerp(a, b, u) + Vector3.up * (Mathf.Abs(Mathf.Sin(faz)) * 0.012f);
                r.transform.rotation = dik * Quaternion.Euler(0f, 0f, Mathf.Sin(faz) * 8f);
                int adim = (int)(u * adimSay);
                if (adim != sonAdim) { sonAdim = adim; Ses.Cal3B(Ses.Tur.Tik, r.transform.position, 0.35f, Random.Range(1.5f, 1.8f), 5f); }
            }, Ease.Linear)).ChainCallback(this, r => r.transform.rotation = dik);
        }

        /// Kenardan yere hoplar: kısa kavis, inişte ezilip sekme, toz.
        Sequence Hopla(Vector3 a, Vector3 b)
        {
            float tepe = 0.12f;
            return Sequence.Create()
                .ChainCallback(this, r => { r.Bip(1.9f); Ses.Cal3B(Ses.Tur.Zipla, r.transform.position, 0.6f, 1.4f, 7f); })
                .Chain(Tween.Custom(this, 0f, 1f, 0.5f, (r, u) =>
                {
                    var p = Vector3.Lerp(a, b, u); p.y = Mathf.Lerp(a.y, b.y, u * u) + tepe * Mathf.Sin(u * Mathf.PI) * (1f - u * 0.5f);
                    r.transform.position = p;
                }, Ease.Linear))
                .ChainCallback(this, r =>
                {
                    Ses.Cal3B(Ses.Tur.CarpmaPlastik, r.transform.position, 0.7f, 1.3f, 8f);
                    Parcacik.Tutam(r.transform.position + Vector3.up * 0.02f, new Color(0.85f, 0.8f, 0.72f), 6, 0.15f, 0.25f, 0.04f, 0.6f);
                    Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                    Tween.PunchScale(r.transform, new Vector3(0.12f, -0.15f, 0.12f), 0.3f, 5);
                })
                .ChainDelay(0.3f);
        }

        void Vardi()
        {
            varis = transform.position;
            motor?.Kapa(0.4f);
            if (carpistiricilar != null) foreach (var c in carpistiricilar) if (c != null) c.enabled = true;
            // sevinç dansı: yerinde bir tur döner, zıplar, bip bip; sonra seyrek tekrarlar (sınırlı sayıda)
            var dik = transform.rotation;
            isikDongu.Stop();
            isikDongu = Sequence.Create(cycles: 8)
                .ChainCallback(this, r => { r.Bip(Random.Range(1.4f, 1.8f)); r.IsiklariYak(true); })
                .Chain(Tween.Custom(this, 0f, 1f, 0.7f, (r, u) => r.transform.rotation = dik * Quaternion.Euler(0f, u * 360f, 0f), Ease.InOutSine))
                .Group(Tween.PunchLocalPosition(transform, Vector3.up * 0.04f, 0.4f, 3))
                .ChainDelay(1.4f);
        }

        void Bip(float perde) => Dunya23Ses.Cal3B("dedektor_bip", Ses.Tur.Tik, transform.position + Vector3.up * 0.25f, 0.45f, perde, 7f);

        /// Işıklar üç kez parlak sarı-beyaz yanıp söner, sonra hafif parlak kalır.
        void IsiklariYak(bool yanSon)
        {
            if (isiklar == null || isiklar.Length == 0) return;
            var parlak = new Color(1f, 0.97f, 0.72f);
            Tween.Custom(this, 0f, 1f, 0.18f, (r, x) =>
            {
                for (int i = 0; i < r.isiklar.Length; i++) if (r.isiklar[i] != null) Parca.CanliBoya(r.isiklar[i], Color.Lerp(r.isikRenk[i], parlak, x));
            }, Ease.InOutSine, 6, CycleMode.Yoyo).OnComplete(this, r =>
            {
                for (int i = 0; i < r.isiklar.Length; i++) if (r.isiklar[i] != null) Parca.CanliBoya(r.isiklar[i], yanSon ? Color.Lerp(r.isikRenk[i], parlak, 0.45f) : r.isikRenk[i]);
            });
        }
    }
}
