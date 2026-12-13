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
                float varis = Vector3.Distance(kimden, nokta) / Mathf.Max(0.1f, kazaHizi);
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
            if (ortu == null) return;
            var son = new Vector3(durak.x, 0.02f, durak.z) - yon * 0.1f;
            var donus = Quaternion.LookRotation(yon) * Quaternion.Euler(0f, 0f, 8f);
            Sequence.Create()
                .Chain(Tween.Position(ortu, ortu.position + yon * 0.5f + Vector3.up * 0.05f, 0.18f, Ease.OutQuad))
                .Chain(Tween.Position(ortu, son, 0.32f, Ease.InQuad))
                .Group(Tween.Rotation(ortu, donus, 0.32f))
                .Group(Tween.Scale(ortu, new Vector3(0.7f, 0.22f, 0.8f), 0.32f, Ease.InQuad))
                .ChainCallback(this, o => Parcacik.Sac(son + Vector3.up * 0.05f, o.konfeti1 * 0.8f, 6, 0.3f));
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
            // tak! örtü çocuğa doğru fırlar, havada bir dalgalanır (yassılaşıp genişler), sonra çocuğun yanına süzülür
            var tepe = ortu.position + yon * 0.9f + Vector3.up * 0.45f;
            var yan = Vector3.Cross(Vector3.up, yon) * 0.45f;
            var son = new Vector3(c.transform.position.x, 0.02f, c.transform.position.z) + yan;
            Ses.Cal3B(Ses.Tur.Sur, p + Vector3.up * 0.75f, 1f, 1.5f, 14f);
            Sequence.Create()
                .Chain(Tween.Position(ortu, tepe, 0.22f, Ease.OutQuad))
                .Group(Tween.Rotation(ortu, Quaternion.LookRotation(yon) * Quaternion.Euler(-25f, 0f, 0f), 0.22f))
                .Chain(Tween.Scale(ortu, new Vector3(1.1f, 0.4f, 1.1f), 0.25f, Ease.OutSine))
                .Group(Tween.Rotation(ortu, Quaternion.LookRotation(yon) * Quaternion.Euler(10f, 15f, 0f), 0.25f))
                .Chain(Tween.Position(ortu, son, 0.45f, Ease.InOutSine))
                .Group(Tween.Scale(ortu, new Vector3(0.8f, 0.2f, 0.8f), 0.45f))
                .ChainCallback(this, o => o.Alkis(p));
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
