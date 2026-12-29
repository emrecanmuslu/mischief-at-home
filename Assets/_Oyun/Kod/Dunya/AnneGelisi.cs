using System.Collections;
using UnityEngine;

namespace Yaramaz
{
    /// Anne geliyor (sistem 8) bitişi, 2026-12-15: annenin kapıdan girişi.
    /// Odanın "Kapi" levhası mentesesinden içeri açılır, ardındaki karanlık koridordan anne (Humanoid, çocuğun klipleriyle) yürüyerek girer,
    /// çocuğa döner ve tepki verir: kızgınsa başını sallar, değilse alkışlar. Her şey bölüm köküne bağlı; bölümle birlikte yok olur.
    /// Oyun zamanıyla oynar (Esc duraklatınca durur). Kapı ve kolu odada birleştirilmez (BolumYoneticisi.OdaBirlestir).
    public class AnneGelisi : MonoBehaviour
    {
        static readonly int H_Bosta = Animator.StringToHash("Bosta"), H_Yuru = Animator.StringToHash("Yuru");

        // yürüyüş: yetişkin Mixamo yürüyüşü (Ebeveyn@Yuru, yerinde). Ayak kayması denetimi (2026-12-21): klipte basan ayağın gövdeye göre
        // hızı 1,71 m/sn (ölçüldü); animasyon hızı her karede gerçek yürüme hızına eşlenir (sondaki yavaşlamada da), basan ayak kaymaz.
        // Dönüş ve küçük farklar için ayak kilidi (AyakKilidiIK; Ebeveyn denetleyicisinde IK Pass açık).
        const float BasGeri = 1.25f; // anne koridorun içinden (kapıdan bu kadar geriden) yürüyerek gelir
        const float YuruHiz = 0.9f, YuruDogalHiz = 1.71f, AdimAra = 0.69f;

        Animator anim; Transform mentese; Vector3 icYon; bool kizgin; Vector3 cocukYeri;

        /// Kapıyı açar, anneyi içeri yürütür. Dönen değer: annenin çocuğa dönüp tepkiye başladığı ana dek geçen süre (sn).
        /// karakter: Karakterler/ altındaki ebeveyn (Anne, Baba; aynı Ebeveyn denetleyicisi). 2026-12-29: S70'te baba gelir.
        public static float Baslat(Transform bolum, Vector3 kapiYeri, Vector3 cocuk, bool kizgin, string karakter = "Anne")
        {
            var on = Resources.Load<GameObject>("Karakterler/" + (string.IsNullOrEmpty(karakter) ? "Anne" : karakter));
            if (on == null) on = Resources.Load<GameObject>("Karakterler/Anne");
            if (on == null || bolum == null) return 0f;
            // gerçek kapı modeli (mobil test 3, SahneKurucu.KapiTak): "KapiKanat" menteşe pivotu; kanadın ortası renderer sınırından
            Transform kanat = null; float enK = 2.5f; Bounds kb = default;
            foreach (var t in bolum.GetComponentsInChildren<Transform>())
                if (t.name == "KapiKanat")
                {
                    bool ilk = true; Bounds b = default;
                    foreach (var rr in t.GetComponentsInChildren<Renderer>()) { if (ilk) { b = rr.bounds; ilk = false; } else b.Encapsulate(rr.bounds); }
                    if (ilk) continue;
                    float d = Duz(b.center - kapiYeri).magnitude; if (d < enK) { enK = d; kanat = t; kb = b; }
                }
            // eski kapı levhası: anne yerine en yakın "Kapi"
            Transform kapi = null, kol = null; float en = 2.5f;
            if (kanat == null)
                foreach (var t in bolum.GetComponentsInChildren<Transform>())
                {
                    if (t.name == "Kapi" && t.GetComponent<Renderer>() != null) { float d = Duz(t.position - kapiYeri).magnitude; if (d < en) { en = d; kapi = t; } }
                }
            if (kapi != null)
            {
                float ek = 0.6f;
                foreach (var t in bolum.GetComponentsInChildren<Transform>())
                    if (t.name == "KapiKolu") { float d = Duz(t.position - kapi.position).magnitude; if (d < ek) { ek = d; kol = t; } }
            }
            var g = new GameObject("AnneGelisi"); g.transform.SetParent(bolum, false);
            var ag = g.AddComponent<AnneGelisi>(); ag.kizgin = kizgin; ag.cocukYeri = cocuk;
            Vector3 kapiOrta = kanat != null ? kb.center : kapi != null ? kapi.position : kapiYeri;
            float zemin = cocuk.y;
            // duvar normali: kapının ince ekseni, içeri (çocuğa) doğru
            Vector3 en_ = Vector3.forward, normal = Vector3.right; float genislik = 0.82f, yukseklik = 2f, kalinlik = 0.06f;
            if (kanat != null)
            {
                // kanadın en ince ekseni duvar normali (kol çıkıntısı dahil); duvarda gerçek boşluk var: koridor duvarın dış yüzünden başlar
                var b = kb.size; yukseklik = b.y;
                if (b.x < b.z) { normal = Vector3.right; en_ = Vector3.forward; genislik = b.z; } else { normal = Vector3.forward; en_ = Vector3.right; genislik = b.x; }
                kalinlik = 0.6f;
            }
            else if (kapi != null && kapi.TryGetComponent<Renderer>(out var r))
            {
                var b = r.bounds.size; yukseklik = b.y;
                if (b.x < b.z) { normal = Vector3.right; en_ = Vector3.forward; genislik = b.z; kalinlik = b.x; }
                else { normal = Vector3.forward; en_ = Vector3.right; genislik = b.x; kalinlik = b.z; }
            }
            if (Vector3.Dot(cocuk - kapiOrta, normal) < 0f) normal = -normal;
            ag.icYon = normal;
            if (kanat != null) ag.KapiHazirla(null, null, kapiOrta, en_, normal, genislik, yukseklik, kalinlik, zemin, kanat);
            else if (kapi != null) ag.KapiHazirla(kapi, kol, kapiOrta, en_, normal, genislik, yukseklik, kalinlik, zemin);

            // anne duvarın ardında (görünmez) başlar, kapıdan içeri yürür; varış noktası doluysa daha yakında durur
            var anne = Instantiate(on, g.transform);
            Vector3 bas = new Vector3(kapiOrta.x, zemin, kapiOrta.z) - normal * BasGeri;
            float mesafe = 0.85f;
            for (; mesafe > 0.35f; mesafe -= 0.1f)
            {
                var p = new Vector3(kapiOrta.x, zemin, kapiOrta.z) + normal * mesafe;
                if (!Physics.CheckCapsule(p + Vector3.up * 0.35f, p + Vector3.up * 1.5f, 0.22f, ~0, QueryTriggerInteraction.Ignore)) break;
            }
            anne.transform.SetPositionAndRotation(bas, Quaternion.LookRotation(normal));
            ag.anim = anne.GetComponent<Animator>();
            if (ag.anim != null && ag.anim.GetComponent<AyakKilidiIK>() == null) ag.anim.gameObject.AddComponent<AyakKilidiIK>();
            // koridordan (2003) sonra çizilsin ki açıklıkta koridorun önünde görünsün; saydam cam kendi sırasında kalır
            foreach (var ar in anne.GetComponentsInChildren<Renderer>())
            {
                var ms = ar.materials;
                foreach (var m in ms) { if (m.renderQueue < 2450) m.renderQueue = 2004; ag.uretilen.Add(m); }
            }
            var varis = new Vector3(kapiOrta.x, zemin, kapiOrta.z) + normal * mesafe;
            // kamera anneye döner; arada duvar/mobilya varsa saydamlaşır, iki kameralı bölümde duvar ardındaysa öbür köşeye geçer (2026-12-27)
            var kam = EvKamerasi.Etkin; if (kam != null) { kam.SonucOdak(true); kam.IkinciOdak(anne.transform, varis); }
            ag.StartCoroutine(ag.Akis(anne.transform, bas, varis));
            return 0.5f + (BasGeri + mesafe) / YuruHiz + 0.35f;
        }

        static Vector3 Duz(Vector3 v) { v.y = 0f; return v; }

        float acikAci;

        void KapiHazirla(Transform kapi, Transform kol, Vector3 orta, Vector3 en_, Vector3 normal, float genislik, float yukseklik, float kalinlik, float zemin, Transform kanat = null)
        {
            // mentese: gerçek kapıda kanadın kendi pivotu; eski levhada kolun karşı kenarı
            float kolYan = kol != null ? Mathf.Sign(Vector3.Dot(kol.position - orta, en_)) : 1f;
            Vector3 mp = kanat != null ? kanat.position : orta - en_ * kolYan * genislik * 0.5f; mp.y = zemin;
            mentese = new GameObject("KapiMentese").transform; mentese.SetParent(transform, false); mentese.position = mp;
            if (kanat != null) kanat.SetParent(mentese, true);
            else { kapi.SetParent(mentese, true); if (kol != null) kol.SetParent(mentese, true); }
            // kapı içeri açılır: iki yönden kapı ortasını içeri götüreni seç; yol doluysa daha az açılır
            Vector3 ortaY = orta - mp; ortaY.y = 0f;
            float isaret = Vector3.Dot(Quaternion.Euler(0, 90f, 0) * ortaY, normal) > 0f ? 1f : -1f;
            acikAci = 95f * isaret;
            for (float a = 95f; a >= 50f; a -= 15f)
            {
                var yeni = mp + Quaternion.Euler(0, a * isaret, 0) * ortaY;
                var boyut = new Vector3(genislik * 0.45f, yukseklik * 0.42f, 0.04f);
                if (!Physics.CheckBox(new Vector3(yeni.x, zemin + yukseklik * 0.52f, yeni.z), boyut, Quaternion.LookRotation(Quaternion.Euler(0, a * isaret, 0) * normal), ~0, QueryTriggerInteraction.Ignore))
                { acikAci = a * isaret; break; }
                acikAci = a * isaret;
            }
            // kapının ardı — sahne hilesi (kullanıcı 2026-12-15, siyah boşluk yerine): duvarın kapı açıklığında derinliği silen
            // maske + duvarın ardında küçük bir koridor (zemin, duvarlar, tavan, tablo). Koridor yalnız açıklıktan görünür.
            var mat = Resources.Load<Material>("Karakterler/KapiMaske");
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "KapiMaske";
            Destroy(q.GetComponent<Collider>());
            q.transform.SetParent(transform, false);
            q.transform.position = new Vector3(orta.x, zemin + yukseklik * 0.5f, orta.z) - normal * (kalinlik * 0.5f - 0.004f); // duvar yüzeyinin 4 mm önünde, kapalı kapının ardında
            q.transform.rotation = Quaternion.LookRotation(-normal);
            q.transform.localScale = new Vector3(genislik * 0.98f, yukseklik * 0.995f, 1f);
            var qr = q.GetComponent<MeshRenderer>(); if (mat != null) qr.sharedMaterial = mat;
            qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; qr.receiveShadows = false;
            KoridorKur(new Vector3(orta.x, zemin, orta.z) - normal * (kalinlik * 0.5f), normal, genislik, yukseklik);
            // 2. adım: aynı yerde derinliği silen ikiz (yalnız işaretli piksellerde)
            var q2 = Instantiate(q, transform); q2.name = "KapiDerinlik";
            var dmat = Resources.Load<Material>("Karakterler/KapiDerinlik"); if (dmat != null) q2.GetComponent<MeshRenderer>().sharedMaterial = dmat;
            q2.transform.SetParent(q.transform, true);
            q.SetActive(false); koridor.SetActive(false);
            karanlik = q;
        }

        GameObject koridor;
        const float Pervaz = 0.32f, KoridorDerin = 1.6f, KoridorYari = 2.4f, KoridorBoy = 2.5f;

        /// Duvarın ardındaki küçük koridor: odanın kendi zemin/duvar malzemesinden (biraz loş), gölge almaz, maskeden sonra çizilir.
        void KoridorKur(Vector3 yuz, Vector3 normal, float w, float h)
        {
            koridor = new GameObject("Koridor"); koridor.transform.SetParent(transform, false);
            koridor.transform.SetPositionAndRotation(yuz, Quaternion.LookRotation(-normal)); // yerel +z: odadan dışarı
            Material zeminM = null, duvarM = null;
            var oda = transform.parent;
            if (oda != null)
                foreach (var r in oda.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (zeminM == null && r.name == "Zemin") zeminM = r.sharedMaterial;
                    if (duvarM == null && r.name.StartsWith("Duvar")) duvarM = r.sharedMaterial;
                }
            // koridor odadan ayrışsın: zemin odanınkinden loş, duvarlar koyu sıcak toprak tonu (derinlik hissi), pervaz oda duvarı
            var zm = Kopya(zeminM, new Color(0.62f, 0.45f, 0.30f), 0.7f);
            var pm = Kopya(duvarM, new Color(0.86f, 0.80f, 0.70f), 0.92f);
            var dm = Kopya(null, new Color(0.47f, 0.38f, 0.30f), 1f);
            var um = Kopya(null, new Color(0.30f, 0.24f, 0.19f), 1f);
            var sm = Kopya(null, new Color(0.36f, 0.24f, 0.16f), 1f);
            var tm = Kopya(null, new Color(0.50f, 0.62f, 0.50f), 1f);
            var ym = Kopya(null, new Color(0.56f, 0.26f, 0.19f), 1f);
            var lm = Kopya(Resources.Load<Material>("Karakterler/KoridorLamba"), new Color(1f, 0.86f, 0.62f), 1f); // ışımalı varyant derlemede kalsın diye hazır malzeme
            float d0 = Pervaz, dz = Pervaz + KoridorDerin * 0.5f;
            // kapı pervazı (duvar kalınlığı); duvar yüzünün 1 cm ardından başlar (yüz yüze çakışıp titremesin)
            float pz = 0.01f + (d0 - 0.01f) * 0.5f, pd = d0 - 0.01f;
            Parca("PervazSol", new Vector3(-(w * 0.5f + 0.05f), h * 0.5f, pz), new Vector3(0.1f, h, pd), pm);
            Parca("PervazSag", new Vector3(w * 0.5f + 0.05f, h * 0.5f, pz), new Vector3(0.1f, h, pd), pm);
            Parca("PervazUst", new Vector3(0f, h + 0.2f, pz), new Vector3(w + 0.2f, 0.4f, pd), pm);
            Parca("PervazZemin", new Vector3(0f, -0.01f, pz), new Vector3(w, 0.02f, pd), zm);
            // koridor
            Parca("KZemin", new Vector3(0f, -0.01f, dz), new Vector3(KoridorYari * 2f, 0.02f, KoridorDerin), zm);
            Parca("KArka", new Vector3(0f, KoridorBoy * 0.5f, Pervaz + KoridorDerin), new Vector3(KoridorYari * 2f, KoridorBoy, 0.05f), dm);
            Parca("KOn", new Vector3(0f, KoridorBoy * 0.5f, Pervaz - 0.02f), new Vector3(KoridorYari * 2f, KoridorBoy, 0.04f), dm, delik: w);
            Parca("KTavan", new Vector3(0f, KoridorBoy, dz), new Vector3(KoridorYari * 2f, 0.05f, KoridorDerin), um);
            Parca("KSol", new Vector3(-KoridorYari, KoridorBoy * 0.5f, dz), new Vector3(0.05f, KoridorBoy, KoridorDerin), dm);
            Parca("KSag", new Vector3(KoridorYari, KoridorBoy * 0.5f, dz), new Vector3(0.05f, KoridorBoy, KoridorDerin), dm);
            Parca("Supurgelik", new Vector3(0f, 0.05f, Pervaz + KoridorDerin - 0.035f), new Vector3(KoridorYari * 2f, 0.1f, 0.02f), sm);
            Parca("Yolluk", new Vector3(0f, 0.004f, dz + 0.1f), new Vector3(KoridorYari * 2f - 0.3f, 0.008f, 0.75f), ym);
            // duvar lambası (sıcak ışıma, ek ışık yok)
            Parca("LambaTaban", new Vector3(-0.75f, 1.75f, Pervaz + KoridorDerin - 0.04f), new Vector3(0.1f, 0.16f, 0.04f), sm);
            Parca("Lamba", new Vector3(-0.75f, 1.86f, Pervaz + KoridorDerin - 0.1f), new Vector3(0.2f, 0.16f, 0.12f), lm);
            // arka duvarda tablo (kapıdan bakınca hafif yanda)
            Parca("TabloCerceve", new Vector3(0.35f, 1.45f, Pervaz + KoridorDerin - 0.04f), new Vector3(0.62f, 0.46f, 0.03f), sm);
            Parca("Tablo", new Vector3(0.35f, 1.45f, Pervaz + KoridorDerin - 0.057f), new Vector3(0.52f, 0.36f, 0.01f), tm);
        }

        Material Kopya(Material kaynak, Color yedek, float los)
        {
            var m = kaynak != null ? new Material(kaynak) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (kaynak == null) m.SetColor("_BaseColor", yedek);
            else if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", m.GetColor("_BaseColor") * new Color(los, los, los, 1f));
            m.renderQueue = 2003; // maske (2001) ve derinlik silmeden (2002) sonra
            uretilen.Add(m);
            return m;
        }

        readonly System.Collections.Generic.List<Material> uretilen = new();
        void OnDestroy() { foreach (var m in uretilen) if (m != null) Destroy(m); }

        void Parca(string ad, Vector3 yer, Vector3 boy, Material m, float delik = 0f)
        {
            if (delik > 0f)
            {
                // ön duvar (odanın duvarının arka yüzü): kapı açıklığı kadar boşluklu iki parça + üst
                float yan = (boy.x - delik) * 0.5f;
                Parca(ad + "Sol", yer + new Vector3(-(delik * 0.5f + yan * 0.5f), 0f, 0f), new Vector3(yan, boy.y, boy.z), m);
                Parca(ad + "Sag", yer + new Vector3(delik * 0.5f + yan * 0.5f, 0f, 0f), new Vector3(yan, boy.y, boy.z), m);
                return;
            }
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = ad;
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(koridor.transform, false); g.transform.localPosition = yer; g.transform.localScale = boy;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        }

        GameObject karanlik;

        IEnumerator Akis(Transform anne, Vector3 bas, Vector3 son)
        {
            if (anim != null) anim.Play(H_Bosta);
            // 1) kapı açılır
            if (mentese != null)
            {
                karanlik.SetActive(true); if (koridor != null) koridor.SetActive(true);
                Ses.Cal3B(Ses.Tur.KapiAcilis, mentese.position + Vector3.up, 1f, 0.95f, 18f);
                for (float t = 0f; t < 1f; t += Time.deltaTime / 0.55f)
                {
                    float e = 1f - (1f - t) * (1f - t) * (1f - t);
                    mentese.localRotation = Quaternion.Euler(0, acikAci * e, 0); yield return null;
                }
                mentese.localRotation = Quaternion.Euler(0, acikAci, 0);
                // açılışın sonunda ufak sekme
                for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f) { mentese.localRotation = Quaternion.Euler(0, acikAci * (1f - Mathf.Sin(t * Mathf.PI) * 0.06f), 0); yield return null; }
            }
            else yield return new WaitForSeconds(0.5f);
            // 2) anne yürüyerek girer (ayak sesleri her adımda, onun yerinden)
            if (anim != null) { anim.speed = 0f; anim.CrossFadeInFixedTime(H_Yuru, 0.2f, 0); }
            float sure = Vector3.Distance(bas, son) / YuruHiz, adim = 0.3f; bool mirildandi = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / sure)
            {
                // kapıdan girerken kendi kendine mırıldanır (odaya bakınır), sesi onun başından gelir
                if (!mirildandi && t > 0.35f) { mirildandi = true; Ses.Cal3B(Ses.Tur.AnneMirilti, anne.position + Vector3.up * 1.55f, 0.8f, 1f, 12f); }
                float e = t < 0.8f ? t : 0.8f + (t - 0.8f) * (1f - (t - 0.8f) * 1.25f); // sonda yavaşlar
                var yeni = Vector3.Lerp(bas, son, Mathf.Min(1f, e / 0.95f));
                // adım hızı gerçek hıza eşlenir (kalkışta hızlanır, sonda yavaşlar)
                if (anim != null && Time.deltaTime > 0f) anim.speed = Vector3.Distance(yeni, anne.position) / Time.deltaTime / YuruDogalHiz;
                anne.position = yeni;
                adim -= Time.deltaTime; if (adim <= 0f) { adim = AdimAra; Ses.Cal3B(Ses.Tur.AdimAhsap, anne.position + Vector3.up * 0.1f, 1.2f, 0.85f, 12f); }
                yield return null;
            }
            anne.position = son;
            // 3) çocuğa döner ve tepki verir
            if (anim != null) { anim.speed = 1f; anim.CrossFadeInFixedTime(H_Bosta, 0.25f, 0); }
            var hedef = Duz(cocukYeri - son);
            var ilk = anne.rotation; var son_ = hedef.sqrMagnitude > 0.01f ? Quaternion.LookRotation(hedef) : ilk;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.35f) { anne.rotation = Quaternion.Slerp(ilk, son_, t); yield return null; }
            anne.rotation = son_;
            // tepki duruşunda baş hareketiyle (çocuğun zıplak klipleri yetişkine yakışmıyor): memnunsa onaylar, kızgınsa iki yana sallar
            tepki = kizgin ? 2 : 1; tepkiT = 0f;
            // tepki: kızgınsa bıkkın iç çekiş, bitince kısık kalın "hımm" (ikisi de kayıt; kullanıcı kararı 2026-12-22, azar mırıltısı yok);
            // memnunsa "ohhh / hahaha". Tepki süresi iki dalda da 2,2 sn.
            Ses.Cal3B(kizgin ? Ses.Tur.AnneKizgin : Ses.Tur.AnneMutlu, anne.position + Vector3.up * 1.55f, 0.95f, 1f, 12f);
            if (kizgin)
            {
                var ic = Ses.SonKlip; // az önce çalan iç çekiş (0,77 / 1,68 sn); "hımm" onun bitişine denk gelir, üst üste binmez
                float bekle = Mathf.Clamp(ic != null ? ic.length + 0.1f : 1.3f, 1f, 1.6f);
                yield return new WaitForSeconds(bekle);
                Ses.Cal3B(Ses.Tur.AnneMirilti, anne.position + Vector3.up * 1.55f, 0.75f, 0.9f, 12f); // kayıtlı "hımm", biraz kalın: hoşnutsuz
                yield return new WaitForSeconds(2.2f - bekle);
            }
            else yield return new WaitForSeconds(2.2f);
            tepki = 0;
        }

        int tepki; float tepkiT;

        // Animator pozunun üstüne baş/boyun hareketi (yalnız tepki süresince; sonra hiç iş yapmaz)
        void LateUpdate()
        {
            if (tepki == 0 || anim == null) return;
            tepkiT += Time.deltaTime;
            float zarf = Mathf.Clamp01(tepkiT / 0.2f) * Mathf.Clamp01((2.1f - tepkiT) / 0.3f);
            if (zarf <= 0f) return;
            var bas = anim.GetBoneTransform(HumanBodyBones.Head); var boyun = anim.GetBoneTransform(HumanBodyBones.Neck);
            if (bas == null) return;
            var govde = anim.transform;
            Quaternion d;
            if (tepki == 1) d = Quaternion.AngleAxis(Mathf.Max(0f, Mathf.Sin(tepkiT * 9f)) * 16f * zarf + 6f * zarf, govde.right);           // aşağı onay, iki kez
            else d = Quaternion.AngleAxis(Mathf.Sin(tepkiT * 12f) * 17f * zarf, govde.up) * Quaternion.AngleAxis(7f * zarf, govde.right);   // iki yana "olmaz", hafif eğik
            if (boyun != null) boyun.rotation = Quaternion.Slerp(Quaternion.identity, d, 0.4f) * boyun.rotation;
            bas.rotation = Quaternion.Slerp(Quaternion.identity, d, 0.6f) * bas.rotation;
        }
    }
}
