using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (A3b, 2026-12-22, kullanıcı kararı "çocuk kapıdan yan odaya yürüyebilsin"): ana oda ile yan oda
    /// arasında görünmez bir geçit. Yol haritasına iki kapının iç önleri arasında bir bağlantı (NavMesh link) eklenir; çocuğun yolu
    /// öbür odaya giderken bu bağlantıdan geçer. Çocuk kapıya yaklaşınca kapı dışarı açılır, çocuk eşikten geçip odalar arasındaki
    /// boşlukta görünmez olur (iki oda yan yana değil, ayrı kameralarla görülür), öbür kapı açılır ve çocuk oradan girer; geçtikten
    /// sonra kapılar kapanır. Yalnız yan odalı bölümde kurulur; her karede yalnız iki uzaklık ve bir kutu denetimi (Update yok sayılır).
    public partial class BolumYoneticisi
    {
        NavMeshLinkInstance gecitBag; bool gecitVar;
        readonly GecitKapi[] gecitKapi = new GecitKapi[2];
        bool cocukGizli;
        readonly List<GameObject> yanOdaNesneleri = new();

        class GecitKapi
        {
            public Transform kanat; public Quaternion kapali, acik; public Vector3 orta, ic, dis, disYon; public float pay = 0.12f; public bool acikMi; public Tween tw;
        }

        /// Geçidin iki ucu (ana oda kapısının iç önü, yan oda kapısının iç önü); yoksa false.
        public bool GecitUclari(out Vector3 a, out Vector3 b)
        {
            a = gecitKapi[0] != null ? gecitKapi[0].ic : default; b = gecitKapi[1] != null ? gecitKapi[1].ic : default;
            return gecitVar;
        }

        static bool KanatBul(Transform kok, Vector3 yakin, float enCok, out Transform kanat, out Bounds b)
        {
            kanat = null; b = default; float en = enCok;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "KapiKanat" || t.GetComponentInParent<KapiKanadi>() != null) continue;
                bool ilk = true; Bounds bb = default;
                foreach (var r in t.GetComponentsInChildren<Renderer>()) { if (ilk) { bb = r.bounds; ilk = false; } else bb.Encapsulate(r.bounds); }
                if (ilk) continue;
                var f = bb.center - yakin; f.y = 0f;
                if (f.magnitude < en) { en = f.magnitude; kanat = t; b = bb; }
            }
            return kanat != null;
        }

        /// Kapı kanadı için dışarı açılan dönüş ve iç ön noktası. merkez: odanın ortası (içerisi).
        static GecitKapi KapiHazirla(Transform kanat, Bounds b, Vector3 merkez)
        {
            var k = new GecitKapi { kanat = kanat, kapali = kanat.localRotation };
            var orta = b.center; orta.y = 0f;
            var normal = b.size.x < b.size.z ? Vector3.right : Vector3.forward; // kanadın ince ekseni duvar normalidir
            var ici = merkez - orta; ici.y = 0f;
            if (Vector3.Dot(ici, normal) < 0f) normal = -normal;
            k.orta = orta; k.ic = orta + normal * 0.6f; k.dis = orta - normal * 0.55f; k.disYon = -normal;
            // KapiTak düzeni: kanat yerel +y (pozitif açı) odanın içine açılır (aynalı kökte de); geçitte dışarı açılır (-80°),
            // çocuğun içerideki yolunu ve eşyaları süpürmez
            k.acik = k.kapali * Quaternion.Euler(0f, -80f, 0f);
            return k;
        }

        void GecitKur(BolumVerisi v, GameObject odaG)
        {
            GecitKaldir();
            // statikler koşulsuz sıfırlanır (B7, 2026-12-22): yok edilmiş eski bir yöneticinin (alan yenilemesiz Play) temsilcisi/geçidi kalmasın
            Saydamlastirici.Atla = null;
            YolBulucu.GecitVar = false; YolBulucu.Gecitte = null; YolBulucu.GecitIc0 = YolBulucu.GecitIc1 = Vector3.zero; YolBulucu.GecitAra.Clear();
            if (odaKutulari.Count < 2 || yanOdaNesneleri.Count == 0 || yanOdaNesneleri[0] == null) return;
            var yan = yanOdaNesneleri[0].transform; var yk = odaKutulari[1];
            var yanMerkez = new Vector3((yk.x + yk.y) * 0.5f, 0f, (yk.z + yk.w) * 0.5f);
            var s = odaKutulari[0]; var anaMerkez = new Vector3((s.x + s.y) * 0.5f, 0f, (s.z + s.w) * 0.5f);
            GecitKapi B = null, A = null;
            if (KanatBul(yan, yanMerkez, 3f, out var kb, out var bb)) B = KapiHazirla(kb, bb, yanMerkez);
            var bYer = B != null ? B.orta : new Vector3(yk.x, 0f, yanMerkez.z);
            if (odaG != null && KanatBul(odaG.transform, bYer, 12f, out var ka, out var ba)) A = KapiHazirla(ka, ba, anaMerkez);
            if (A == null) { float z = Mathf.Clamp(bYer.z, s.z + 0.5f, s.w - 0.5f); A = new GecitKapi { ic = new Vector3(s.y - 0.5f, 0f, z), orta = new Vector3(s.y + 0.1f, 0f, z), dis = new Vector3(s.y + 0.65f, 0f, z), disYon = Vector3.right }; }
            if (B == null) B = new GecitKapi { ic = new Vector3(yk.x + 0.5f, 0f, yanMerkez.z), orta = new Vector3(yk.x - 0.1f, 0f, yanMerkez.z), dis = new Vector3(yk.x - 0.65f, 0f, yanMerkez.z), disYon = Vector3.left };
            // görünmezlik payı: kapı düzleminin oda kutusundan taşması + 0,3 m (çocuğun gövdesi duvarın ardına geçince kaybolur)
            A.pay = Mathf.Clamp(Tasma(s, A) + 0.3f, 0.12f, 0.8f); B.pay = Mathf.Clamp(Tasma(yk, B) + 0.3f, 0.12f, 0.8f);
            // ara yol odaların dışından dolanır (odanın içinden kestirmez): ana kapı yan odaya bakmıyorsa köşeden
            YolBulucu.GecitAra.Clear(); YolBulucu.GecitAra.Add(A.dis);
            float kx = s.y + 0.85f;
            if (A.disYon.z > 0.5f || A.disYon.z < -0.5f) YolBulucu.GecitAra.Add(new Vector3(kx, 0f, A.dis.z));
            else if (A.disYon.x < -0.5f)
            {
                float kz = B.dis.z >= (s.z + s.w) * 0.5f ? s.w + 0.85f : s.z - 0.85f;
                YolBulucu.GecitAra.Add(new Vector3(A.dis.x, 0f, kz)); YolBulucu.GecitAra.Add(new Vector3(kx, 0f, kz));
            }
            YolBulucu.GecitAra.Add(B.dis);
            var f = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            if (!NavMesh.SamplePosition(A.ic, out var ah, 0.6f, f) || !NavMesh.SamplePosition(B.ic, out var bh, 0.6f, f)) { Debug.LogWarning("[Geçit] kapı önleri yol haritasında değil"); return; }
            A.ic = ah.position; B.ic = bh.position;
            gecitBag = NavMesh.AddLink(new NavMeshLinkData
            {
                startPosition = A.ic, endPosition = B.ic, width = 0f, costModifier = -1f, bidirectional = true, area = YolBulucu.GecitAlani, agentTypeID = Cocuk.AjanTuru
            });
            gecitKapi[0] = A; gecitKapi[1] = B; gecitVar = true;
            YolBulucu.GecitVar = true; YolBulucu.GecitIc0 = A.ic; YolBulucu.GecitIc1 = B.ic;
            Saydamlastirici.Atla = SaydamAtla;
            YolBulucu.Gecitte = GecitteMi;
            cocukGizli = false;
        }

        /// Kapının orta noktası oda kutusunun kenarından dışarı ne kadar taşıyor (dış yönde).
        static float Tasma(Vector4 b, GecitKapi k)
        {
            var n = k.disYon;
            if (n.x > 0.5f) return k.orta.x - b.y; if (n.x < -0.5f) return b.x - k.orta.x;
            if (n.z > 0.5f) return k.orta.z - b.w; return b.z - k.orta.z;
        }

        void GecitKaldir()
        {
            if (gecitVar) { NavMesh.RemoveLink(gecitBag); gecitVar = false; }
            YolBulucu.GecitVar = false; YolBulucu.Gecitte = null;
            if (Saydamlastirici.Atla == (System.Func<Vector3, bool>)SaydamAtla) Saydamlastirici.Atla = null;
            if (cocukGizli) CocukGoster(true);
            for (int i = 0; i < 2; i++) { if (gecitKapi[i] != null) gecitKapi[i].tw.Stop(); gecitKapi[i] = null; }
        }

        /// Yönetici yok edilirken (OnDestroy, B7): geçit bağlantısı her durumda kalkar; statikler yalnız başka (yeni) bir yönetici
        /// etkin değilse sıfırlanır (yeni örneğin kurduğu geçit silinmesin).
        void GecitYokEt()
        {
            if (Etkin == null || Etkin == this) { GecitKaldir(); return; }
            if (gecitVar) { NavMesh.RemoveLink(gecitBag); gecitVar = false; }
            for (int i = 0; i < 2; i++) { if (gecitKapi[i] != null) gecitKapi[i].tw.Stop(); gecitKapi[i] = null; }
        }

        /// Geçitteki (odaların dışındaki) ya da etkin kameranın göstermediği odadaki hedef duvarları saydamlaştırmaz.
        bool SaydamAtla(Vector3 p)
        {
            if (!gecitVar) return false;
            if (!KutuIcinde(odaKutulari[0], p, gecitKapi[0].pay) && !KutuIcinde(odaKutulari[1], p, gecitKapi[1].pay)) return true;
            var kd = KameraDegistirici.Etkin;
            return kd != null && kd.OdalarFarkli && OdaNo(p) != kd.EtkinOda;
        }

        /// Nokta iki odanın da dışında (görünmez geçitte): görünürlük ve yol bulma aynı ölçüyü kullanır.
        bool GecitteMi(Vector3 p) => gecitVar && !KutuIcinde(odaKutulari[0], p, gecitKapi[0].pay) && !KutuIcinde(odaKutulari[1], p, gecitKapi[1].pay);

        /// Çocuk şu an görünmez geçitte mi (iki odanın da dışında). Kamera geçitteki çocuğa kesmez, görünür odaya çıkınca geçer.
        public bool CocukGecitte => cocuk != null && GecitteMi(cocuk.transform.position);

        /// Çocuk elindeki/kucağındaki/başındaki eşyayla birlikte gizlenir ve görünür (Cocuk.Gorunur; eşya havada süzülmez).
        void CocukGoster(bool g)
        {
            cocukGizli = !g;
            if (cocuk != null) cocuk.Gorunur = g;
        }

        /// Her kare (yalnız geçitli bölümde): çocuk iki oda arasındaysa görünmez, kapılar yaklaşınca açılır, uzaklaşınca kapanır.
        void GecitGuncelle()
        {
            if (!gecitVar || cocuk == null) return;
            var c = cocuk.transform.position;
            bool disarida = GecitteMi(c);
            if (disarida != cocukGizli) CocukGoster(!disarida);
            for (int i = 0; i < 2; i++)
            {
                var k = gecitKapi[i]; if (k == null || k.kanat == null) continue;
                var f = c - k.orta; f.y = 0f; float d = f.magnitude;
                bool ac = d < 1.15f && (cocuk.Yuruyor || disarida);
                if (k.acikMi ? d > 1.6f : ac) KapiCevir(k, !k.acikMi);
            }
        }

        void KapiCevir(GecitKapi k, bool ac)
        {
            k.acikMi = ac; k.tw.Stop();
            k.tw = Tween.LocalRotation(k.kanat, ac ? k.acik : k.kapali, ac ? 0.45f : 0.6f, ac ? Ease.OutCubic : Ease.InOutSine);
            Ses.Cal3B(Ses.Tur.Kapak, k.orta + Vector3.up, ac ? 0.55f : 0.45f, ac ? 0.85f : 0.75f, 9f);
        }
    }
}
