using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Masa örtüsü (Dünya 1 · Sv18 "Örtü Sihirbazı", 2026-12-14). Çocuk sihirbazlık yapacak: örtüyü bir hamlede çekecek.
    /// İki an var, ikisi de bu bileşende:
    ///  - Kaza (bu nesne kazanın "nereye"sidir): bölüm yöneticisi çocuğu buraya koştururken Yaklasma'yı bir kez çağırır; çocuk
    ///    varınca örtü çocuğa doğru sökülür, masada ne kaldıysa (tepsi, vazo) yere hoplar. Kırılan eşyayı yönetici fırlatır.
    ///  - Başarı: masa boşken çocuk masanın dibinde başarı alırsa örtü "tak!" diye çekilir, havada dalgalanıp yere iner, konfeti.
    /// Update yok: yalnız olay ve tween.
    /// </summary>
    public class B3_Ortu : Etkilesimli
    {
        [Tooltip("Örtünün görünen parçaları (üst, etekler, püsküller); kökü masanın üst yüzünün ortasında")]
        public Transform ortu;
        [Tooltip("Masanın üstünde eşya aranan kutu (yerel merkez ve yarı boyut)")]
        public Vector3 alanMerkez = new(0f, 0.86f, 0f), alanYari = new(0.56f, 0.13f, 0.36f);
        [Tooltip("Bölüm yöneticisinin kaza koşu hızıyla aynı (metre/sn): örtü çocuk varınca çekilir")]
        public float kazaHizi = 2.4f;
        [Tooltip("Başarıda çocuk masaya bu kadar yakınsa gösteri yapılır (metre)")]
        public float gosteriMesafesi = 1.6f;
        public Color konfeti1 = new(0.86f, 0.66f, 0.30f), konfeti2 = new(0.66f, 0.30f, 0.28f);

        bool cekildi;
        static readonly Collider[] Bulunan = new Collider[16];

        protected override void OnEnable()
        {
            base.OnEnable();
            cekildi = false;
            var by = BolumYoneticisi.Etkin;
            if (by != null) { by.Basarildi -= Basarili; by.Basarildi += Basarili; }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            var by = BolumYoneticisi.Etkin;
            if (by != null) by.Basarildi -= Basarili;
            Tween.StopAll(this);
            if (ortu != null) Tween.StopAll(ortu);
        }

        /// Kaza başlıyor: çocuğun duracağı yer döner; varınca örtü sökülür (bir kez).
        public override Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            var nokta = base.Yaklasma(kimden, mesafe);
            if (!cekildi)
            {
                cekildi = true;
                var cc = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null; // varış: çocuğun gerçek yolu ve hız tavanı (mobil test 3)
                float varis = cc != null ? cc.VarisTahmini(nokta) : Vector3.Distance(kimden, nokta) / Mathf.Max(0.1f, kazaHizi);
                Tween.Delay(this, varis + 0.05f, o => o.Sok(nokta));
            }
            return nokta;
        }

        /// Kaza: örtü çocuğa doğru kayar ve yere yığılır; üstündekiler masadan aşağı hoplar.
        void Sok(Vector3 durak)
        {
            var p = transform.position;
            var yon = durak - p; yon.y = 0f; yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.back;
            int n = Ustundekiler();
            for (int i = 0; i < n; i++)
            {
                if (Bulunan[i] == null || Bulunan[i].attachedRigidbody == null) continue;
                if (!Bulunan[i].attachedRigidbody.TryGetComponent<SurukleEsya>(out var e) || e.Tutuluyor || e.kirikMi || e.kilitli) continue;
                var yan = Vector3.Cross(Vector3.up, yon) * ((i % 2 == 0 ? 1f : -1f) * 0.25f);
                var h = new Vector3(durak.x, 0.02f, durak.z) + yon * 0.15f + yan;
                e.Hopla(h, 0.45f + i * 0.06f);
            }
            Ses.Cal3B(Ses.Tur.Sur, p + Vector3.up * 0.75f, 1f, 0.8f, 14f);
            Titresim.Cal(Titresim.Tur.Orta, 0.8f);
            // kumaş (2026-12-16, kullanıcı: örtüyü kütük gibi alıyordu): çocuğun eli kenarı kavrar, kendine çeker; örtü masanın
            // üstünden kayar, kenardan sarkar, geriye savrulur ve çocuğun önüne yığılır
            var k = KumasKur(); if (k == null) return;
            var el = Elin();
            k.KoddanTut(new Vector3(durak.x, p.y + 0.72f, durak.z));
            var ilk = new Vector3(durak.x, 0.62f, durak.z);
            Sequence.Create()
                .ChainCallback(k, o => o.Cek(ilk + Vector3.up * 0.12f))
                .ChainDelay(0.14f)
                .ChainCallback(k, o => { if (el != null) o.takip = el; else o.Cek(durak + yon * 0.35f + Vector3.up * 0.7f); })
                .ChainDelay(0.55f)
                .ChainCallback(k, o => o.Cek(durak + yon * 0.55f + Vector3.up * 0.55f))
                .ChainDelay(0.3f)
                .ChainCallback(this, o =>
                {
                    k.KoddanBirak(new Vector3(durak.x, 0f, durak.z) - yon * 0.05f, 0.5f);
                    Tween.Delay(o, 0.45f, b => Parcacik.Sac(new Vector3(durak.x, 0.05f, durak.z), b.konfeti1 * 0.8f, 6, 0.3f));
                });
        }

        Transform Elin()
        {
            var by = BolumYoneticisi.Etkin;
            return by != null && by.cocuk != null ? by.cocuk.el : null;
        }

        /// Katı örtüyü gizler, yerine aynı renkte kumaş örtü (Ortu) kurar; oyuncu tutamaz, yalnız çekilir.
        Ortu KumasKur()
        {
            if (ortu == null) return null;
            Color r1 = new(0.95f, 0.92f, 0.84f);
            var ustR = ortu.Find("OrtuUst") is Transform u ? u.GetComponent<Renderer>() : null;
            if (ustR != null && ustR.sharedMaterial != null && ustR.sharedMaterial.HasProperty("_BaseColor")) r1 = ustR.sharedMaterial.GetColor("_BaseColor");
            ortu.gameObject.SetActive(false); // kumaş masanın kendi üst yüzüne serilsin
            var g = new GameObject("OrtuKumas", typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(transform.parent, false);
            g.transform.SetPositionAndRotation(transform.position + Vector3.up * 0.74f, transform.rotation);
            var k = g.AddComponent<Ortu>();
            k.kimlik = "ortuKumas"; k.hedef = null; k.oyuncuTutamaz = true; k.katli = 1f; k.boy = 1.3f; k.n = 13;
            k.renk1 = r1; k.renk2 = r1 * 0.9f; k.renk2.a = 1f;
            k.baslangicYeri = g.transform.position;
            k.Hazirla();
            return k;
        }

        /// Başarı: masa boşsa ve çocuk dibindeyse örtü bir hamlede çekilir (gösteri).
        void Basarili(int yildiz)
        {
            if (cekildi || ortu == null) return;
            var by = BolumYoneticisi.Etkin;
            var c = by != null ? by.cocuk : null;
            if (c == null) return;
            var d = c.transform.position - transform.position; d.y = 0f;
            if (d.magnitude > gosteriMesafesi) return;
            int n = Ustundekiler();
            for (int i = 0; i < n; i++) if (Bulunan[i] != null && Bulunan[i].attachedRigidbody != null && Bulunan[i].attachedRigidbody.GetComponent<SurukleEsya>() != null) return;
            cekildi = true;
            var yon = d.sqrMagnitude > 0.0001f ? d.normalized : Vector3.back;
            var p = transform.position;
            // tak! çocuk kenarı kavrar, bir hamlede kendine doğru yukarı çeker; örtü havada dalgalanır, yanına süzülür
            var yan = Vector3.Cross(Vector3.up, yon) * 0.45f;
            var son = new Vector3(c.transform.position.x, 0f, c.transform.position.z) + yan;
            Ses.Cal3B(Ses.Tur.Sur, p + Vector3.up * 0.75f, 1f, 1.5f, 14f);
            var k = KumasKur(); if (k == null) return;
            var kenar = p + yon * 0.45f; // masanın çocuğa bakan kenarı
            k.KoddanTut(new Vector3(kenar.x, p.y + 0.72f, kenar.z));
            Sequence.Create()
                .ChainCallback(k, o => o.Cek(c.transform.position + yon * 0.1f + Vector3.up * 1.25f))
                .ChainDelay(0.4f)
                .ChainCallback(k, o => o.Cek(c.transform.position + yan * 0.6f + Vector3.up * 1.0f))
                .ChainDelay(0.35f)
                .ChainCallback(this, o => { k.KoddanBirak(son, 0.6f); o.Alkis(p); });
        }

        void Alkis(Vector3 p)
        {
            var ust = p + Vector3.up * 0.9f;
            Parcacik.Sac(ust, konfeti1, 10, 0.9f);
            Parcacik.Sac(ust, konfeti2, 8, 0.8f);
            Ses.Cal3B(Ses.Tur.Konfeti, ust, 0.9f, 1f, 16f);
            Tween.Delay(this, 0.25f, o => Ses.Cal3B(Ses.Tur.Isilti, ust, 0.7f, 1.1f, 12f));
            Titresim.Cal(Titresim.Tur.Hafif, 1f);
        }

        int Ustundekiler()
        {
            var t = transform;
            return Physics.OverlapBoxNonAlloc(t.TransformPoint(alanMerkez), alanYari, Bulunan, t.rotation, ~0, QueryTriggerInteraction.Ignore);
        }
    }
}
