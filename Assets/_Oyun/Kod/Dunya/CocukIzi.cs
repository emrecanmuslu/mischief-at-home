using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kaza sonrası çocuğun üstündeki iz (2026-12-16, kullanıcı kararı): yaptığı yaramazlığa göre gerçekçi ve komik —
    /// unla bembeyaz, çamurlu, sırılsıklam, pudralı yanak, ruj çizgisi, köpük öbeği, saçta tüy, elde kırık parça, diken diken saç...
    /// Leke/renk: çocuk ağının bölge maskeli kopyası (CocukIzMesh + CocukIzi.shader) üstten saydam kat olarak, aynı kemiklerle.
    /// Nesneler (köpük, tüy, parça, ruj) baş/el kemiğine takılır. Kural: oyuna yeni kaza türü eklenince buraya da izi eklenir.
    /// Seviye temizlenince (Kaldir) her şey gider; Update yok (damla/duman yalnız kaza sonu boyunca Tween ile).
    /// </summary>
    public static class CocukIzi
    {
        static Mesh izMesh; static Shader izShader;
        static GameObject kat; static Material katMat;
        static readonly List<GameObject> nesneler = new();
        static readonly List<(Transform t, Quaternion r)> eskiSac = new();
        static Sequence dongu;

        public static void Uygula(Cocuk c, KazaHissi.Tur tur, Color esyaRengi)
        {
            Kaldir();
            if (c == null) return;
            var smr = c.GetComponentInChildren<SkinnedMeshRenderer>();
            var an = c.GetComponentInChildren<Animator>();
            izKok = an != null ? an.transform : c.transform; // modelin önü Animator nesnesinin önü (kök 180° ters dönük)
            Transform Kemik(HumanBodyBones b) => an != null && an.isHuman ? an.GetBoneTransform(b) : null;
            var bas = Kemik(HumanBodyBones.Head) ?? c.bas;
            var sagEl = Kemik(HumanBodyBones.RightHand) ?? c.el;
            var gogus = Kemik(HumanBodyBones.UpperChest) ?? Kemik(HumanBodyBones.Chest) ?? bas;
            if (bas == null) bas = c.transform;

            // dünya yönleri: başın tepesi (deri ağı sınırının en üstü), çocuğun önü
            var ileri = c.transform.forward; var yan = c.transform.right;
            var tepe = bas.position + Vector3.up * 0.16f; // ölçüldü: baş kemiği → saç tepesi ~0,2 m
            var omuzL = Kemik(HumanBodyBones.LeftShoulder); var omuzR = Kemik(HumanBodyBones.RightShoulder);

            switch (tur)
            {
                case KazaHissi.Tur.Un: // unla bembeyaz; göz çevresi temiz ("rakun"), üstünden un tozu dökülür
                    Kat(smr, new Color(0.98f, 0.97f, 0.94f), new Vector4(1f, 1f, 0.7f, 0.25f), new Vector2(0.3f, 0.8f), 0.55f, 0.1f, 1f, 0f, 0.4f);
                    Dongu(0.45f, () => Parcacik.Tutam(tepe, new Color(0.97f, 0.96f, 0.93f), 3, 0.12f, 0.18f, 0.05f, 0.9f));
                    break;
                case KazaHissi.Tur.Pudra: // yanaklar ve burun pudralı, ellerde pembe toz
                    Kat(smr, new Color(1f, 0.84f, 0.82f), new Vector4(1f, 0f, 0.35f, 0f), Vector2.zero, 0.55f, 0.12f, 0.9f, 0f, 0.5f);
                    Dongu(0.7f, () => Parcacik.Tutam(bas.position + ileri * 0.08f + Vector3.up * 0.06f, new Color(0.98f, 0.82f, 0.80f), 2, 0.08f, 0.12f, 0.035f, 0.8f));
                    break;
                case KazaHissi.Tur.Cizim: // yüzde ve ellerde ruj lekeleri, elinde ruj
                    Kat(smr, new Color(0.78f, 0.08f, 0.16f), new Vector4(0.9f, 0f, 1f, 0.1f), new Vector2(0.12f, 0f), 0.8f, 0.05f, 0.95f, 0.35f, 0.15f);
                    if (!ModelTak("Kaza_Ruj_El", sagEl) && sagEl != null) TakD(Ruj(), sagEl, sagEl.position + ileri * 0.03f, Quaternion.LookRotation(ileri, Vector3.up) * Quaternion.Euler(-60f, 0f, 0f));
                    break;
                case KazaHissi.Tur.Kopuk: // başında köpük öbeği, omuzlarda köpük; saç ıslak parlak
                    Kat(smr, new Color(0.95f, 0.97f, 1f), new Vector4(0f, 0.6f, 0.25f, 0f), new Vector2(0.15f, 0.6f), 0.62f, 0.08f, 0.85f, 0.6f, 0.5f);
                    if (!ModelTak("Kaza_Kopuk_BasTaci", bas) | !ModelTak("Kaza_Kopuk_Omuz", Kemik(HumanBodyBones.UpperChest)))
                    {
                    for (int i = 0; i < 9; i++) { var a = i * 0.7f; float r = i == 0 ? 0f : Random.Range(0.03f, 0.075f); TakD(Kopuk(Random.Range(0.045f, 0.075f)), bas, tepe + (ileri * Mathf.Cos(a) + yan * Mathf.Sin(a)) * r + Vector3.up * Random.Range(0f, 0.04f) * (1f - r * 8f), Quaternion.identity); }
                    foreach (var om in new[] { omuzL, omuzR }) if (om != null) for (int i = 0; i < 3; i++) TakD(Kopuk(Random.Range(0.03f, 0.045f)), om, om.position + Vector3.up * 0.04f + ileri * Random.Range(-0.03f, 0.03f) + yan * Random.Range(-0.03f, 0.03f), Quaternion.identity);
                    }
                    Dongu(0.4f, () => Parcacik.Tutam(tepe + Vector3.up * 0.04f, new Color(0.92f, 0.96f, 1f), 2, 0.35f, 0.15f, 0.045f, 1.3f));
                    break;
                case KazaHissi.Tur.Su: // sırılsıklam: saç ve giysi koyulaşır, parlar; damlalar düşer
                    Kat(smr, new Color(0.12f, 0.16f, 0.22f, 0.45f), new Vector4(0.5f, 1f, 1f, 1f), new Vector2(1f, 0.4f), 0.15f, 0.25f, 1f, 1f, 0.5f);
                    Dongu(0.16f, () => { var p = bas.position + ileri * Random.Range(-0.08f, 0.08f) + yan * Random.Range(-0.08f, 0.08f); Parcacik.Ucur(p, p + Vector3.down * 1f, new Color(0.65f, 0.82f, 0.95f), 0.025f, 0.45f); });
                    break;
                case KazaHissi.Tur.Camur: // pijamada, bacaklarda, ellerde çamur lekesi; saçta sıçrama, yüzde ve elde kabarık çamur topakları
                    Kat(smr, new Color(0.30f, 0.20f, 0.11f), new Vector4(0.4f, 0.15f, 0.9f, 1f), new Vector2(0.6f, 0.05f), 0.66f, 0.06f, 1f, 0.4f, 0.75f);
                    BindTak("Kaza_Camur_Yuz", bas, c); BindTak("Kaza_Camur_El", sagEl, c);
                    break;
                case KazaHissi.Tur.Minder: // saçına tüyler takılmış, havada tüy uçuşur
                    if (!ModelTak("Kaza_Tuy_Kumesi", bas))
                        for (int i = 0; i < 8; i++) { var a = i * 0.8f; float r = Random.Range(0.02f, 0.07f); TakD(Tuy(null, 1.7f), bas, tepe + (ileri * Mathf.Cos(a) + yan * Mathf.Sin(a)) * r - Vector3.up * 0.01f, Quaternion.Euler(Random.Range(-50f, 50f), Random.Range(0f, 360f), Random.Range(-50f, 50f))); }
                    Dongu(0.45f, () => { var b0 = tepe + Vector3.up * 0.15f; Parcacik.Ucur(b0, b0 + ileri * Random.Range(-0.4f, 0.4f) + yan * Random.Range(-0.4f, 0.4f) + Vector3.down * 0.9f, new Color(0.97f, 0.95f, 0.9f), 0.03f, 1.4f, 0.1f); });
                    break;
                case KazaHissi.Tur.Kirilma: // üstü tozlu, elinde kırık parça
                    Kat(smr, new Color(0.66f, 0.64f, 0.60f), new Vector4(0.25f, 0.35f, 0.4f, 0.25f), new Vector2(0.25f, 0.5f), 0.68f, 0.12f, 0.7f, 0f, 0.5f);
                    if (!ModelTak("Kaza_Kirik_Parca_El", sagEl) && sagEl != null) TakD(Parca(esyaRengi), sagEl, sagEl.position + ileri * 0.015f, Quaternion.LookRotation(-ileri, Vector3.up) * Quaternion.Euler(10f, 20f, 0f));
                    break;
                case KazaHissi.Tur.Buhar: // yüzü hafif isli, tepesinden buhar
                    Kat(smr, new Color(0.20f, 0.17f, 0.15f), new Vector4(0.7f, 0.4f, 0.2f, 0f), new Vector2(0f, 0.1f), 0.7f, 0.1f, 0.7f, 0f, 0.5f);
                    if (BindTak("Kaza_Buhar_Bulut", bas, c)) // başın üstünde kıvrılan yarı saydam buhar bulutu, yavaşça kendi çevresinde döner
                    {
                        var h = nesneler[nesneler.Count - 1].transform;
                        foreach (var r in h.GetComponentsInChildren<Renderer>()) foreach (var m in r.sharedMaterials) Saydam(m, 0.72f);
                        var r0 = h.localRotation;
                        Tween.Custom(h, 0f, 360f, 6f, (t, a) => t.localRotation = r0 * Quaternion.Euler(0f, a, 0f), Ease.Linear, cycles: -1, useUnscaledTime: true);
                    }
                    Dongu(0.35f, () => Parcacik.Tutam(tepe, new Color(0.9f, 0.9f, 0.92f), 2, 0.5f, 0.1f, 0.08f, 1.4f));
                    break;
                case KazaHissi.Tur.Sigorta: // saçlar diken diken, yüz isli, tepesinden duman
                    Kat(smr, new Color(0.12f, 0.11f, 0.11f), new Vector4(0.8f, 0.6f, 0.4f, 0f), new Vector2(0.2f, 0.2f), 0.58f, 0.1f, 0.8f, 0f, 0.5f);
                    SacDik(c);
                    BindTak("Kaza_Sigorta_Sac", bas, c); // kavrulmuş diken saç tutamları, yanakta is topakları, başın çevresinde kıvılcım
                    Dongu(0.3f, () => Parcacik.Tutam(tepe + Vector3.up * 0.05f, new Color(0.35f, 0.35f, 0.37f), 2, 0.55f, 0.08f, 0.07f, 1.3f));
                    break;
                case KazaHissi.Tur.Kedi: // giysisinde ve saçında kedi tüyü
                    Kat(smr, new Color(0.92f, 0.62f, 0.36f), new Vector4(0f, 0.2f, 0.45f, 0.55f), new Vector2(0.6f, 0f), 0.86f, 0.04f, 0.85f, 0f, 0f);
                    if (!ModelTak("Kaza_Kedi_Tuyu", Kemik(HumanBodyBones.UpperChest) ?? gogus))
                        if (gogus != null) for (int i = 0; i < 6; i++) TakD(Tuy(new Color(0.9f, 0.58f, 0.32f), 1.3f), gogus, gogus.position + ileri * 0.075f + yan * Random.Range(-0.08f, 0.08f) + Vector3.up * Random.Range(-0.12f, 0.06f), Quaternion.LookRotation(ileri) * Quaternion.Euler(0f, 0f, Random.Range(0f, 180f)));
                    break;
                case KazaHissi.Tur.Abajur: // başında abajur şapka, üstü hafif tozlu
                    Kat(smr, new Color(0.58f, 0.56f, 0.53f), new Vector4(0.3f, 0.45f, 0.4f, 0.4f), new Vector2(0.4f, 0.4f), 0.7f, 0.12f, 0.5f, 0f, 0.5f);
                    ModelTak("Kaza_Abajur_Sapka", bas, new Vector3(0f, -0.045f, 0f)); // abajur başa geçer: alt kenarı alında
                    break;
                case KazaHissi.Tur.Rulo: // gövdesine tuvalet kâğıdı sarılı, elinde boş karton rulo
                    ModelTak("Kaza_TK_Sargi", Kemik(HumanBodyBones.Chest) ?? gogus); ModelTak("Kaza_TK_Rulo", sagEl);
                    break;
                case KazaHissi.Tur.Yem: // elinde ters dönmüş yem kutusu, üstü tozlu
                    Kat(smr, new Color(0.62f, 0.52f, 0.40f), new Vector4(0.3f, 0.45f, 0.4f, 0.4f), new Vector2(0.4f, 0.4f), 0.7f, 0.12f, 0.55f, 0f, 0.5f);
                    ModelTak("Kaza_Yem_Kutu_El", sagEl);
                    break;
                case KazaHissi.Tur.Krema: // yüzde ve saçta krema, elinde ısırılmış kurabiye
                    ModelTak("Kaza_Krema_Yuz", bas); ModelTak("Kaza_Kurabiye_El", sagEl);
                    break;
                case KazaHissi.Tur.Hediye: // başında kırmızı fiyonk ve kurdele
                    ModelTak("Kaza_Hediye_Fiyonk", bas);
                    break;
                case KazaHissi.Tur.Kitap: // başında ters açık kitap, tepesinde dönen yıldızlar; üstü tozlu
                    Kat(smr, new Color(0.58f, 0.56f, 0.53f), new Vector4(0.3f, 0.45f, 0.4f, 0.4f), new Vector2(0.4f, 0.4f), 0.7f, 0.12f, 0.45f, 0f, 0.5f);
                    ModelTak("Kaza_Kitap_Sapka", bas);
                    if (ModelTak("Kaza_Yildiz_Halka", bas))
                    {
                        // halka kendi dik ekseninde döner (modelin ekseni çocuğun dik ekseni; kemik eksenleri rastgele olduğundan yerel Y değil)
                        var h = nesneler[nesneler.Count - 1].transform; var r0 = h.localRotation;
                        Tween.Custom(h, 0f, 360f, 2.4f, (t, a) => t.localRotation = r0 * Quaternion.Euler(0f, a, 0f), Ease.Linear, cycles: -1, useUnscaledTime: true);
                    }
                    break;
                case KazaHissi.Tur.Corap: // başında tek kırmızı çorap
                    ModelTak("Kaza_Kirmizi_Corap", bas);
                    break;
                case KazaHissi.Tur.Ter: // leke yok: şakakta ter damlası
                    ModelTak("Kaza_Ter_Damlasi", bas, new Vector3(0.075f, -0.09f, 0.02f)); // model başın tepesinde kalıyordu: şakağa iner
                    break;
                // ---- Dünya 2/3 (Aşama 6, 2026-12-19): kaza_izi/uret_d23.py modelleri
                case KazaHissi.Tur.BoyaKovasi: // başında boya kovası, saçtan yüze kırmızı damlalar
                    Kat(smr, new Color(0.80f, 0.14f, 0.12f), new Vector4(0.6f, 1f, 0.5f, 0.1f), new Vector2(0.35f, 0.2f), 0.62f, 0.08f, 0.9f, 0.45f, 0.45f);
                    ModelTak("Kaza_D2_BoyaKovasi_Bas", bas);
                    Dongu(0.5f, () => { var p = bas.position + ileri * 0.06f + yan * Random.Range(-0.07f, 0.07f); Parcacik.Ucur(p, p + Vector3.down * 0.9f, new Color(0.80f, 0.16f, 0.14f), 0.022f, 0.5f); });
                    break;
                case KazaHissi.Tur.PatlakSimit: // belinde sönmüş şişme simit
                    ModelTak("Kaza_D2_PatlakSimit_Bel", Kemik(HumanBodyBones.Spine) ?? gogus); // bel
                    break;
                case KazaHissi.Tur.Kablo: // gövdesine dolanmış üç renkli kablo ve fiş, saçları hafif dik
                    ModelTak("Kaza_D2_KabloDolasmis", Kemik(HumanBodyBones.Chest) ?? gogus);
                    Dongu(0.6f, () => Parcacik.Tutam(tepe + Vector3.up * 0.03f, new Color(1f, 0.86f, 0.35f), 1, 0.2f, 0.1f, 0.025f, 0.5f));
                    break;
                case KazaHissi.Tur.Bant: // eline dolanmış koli bandı
                    ModelTak("Kaza_D2_BantSarmis_El", sagEl);
                    break;
                case KazaHissi.Tur.Dondurma: // başında ters dondurma külahı, saçta erimiş dondurma
                    Kat(smr, new Color(0.98f, 0.80f, 0.86f), new Vector4(0.25f, 1f, 0f, 0f), new Vector2(0f, 0f), 0.6f, 0.08f, 0.85f, 0.6f, 0.4f);
                    ModelTak("Kaza_D3_Dondurma_Bas", bas);
                    break;
                case KazaHissi.Tur.YosunYengec: // saçta yosun, tepede oyuncak yengeç; üstü kumlu
                    Kat(smr, new Color(0.86f, 0.76f, 0.54f), new Vector4(0.2f, 0.3f, 0.6f, 0.9f), new Vector2(0.4f, 0.2f), 0.7f, 0.12f, 0.6f, 0f, 0.8f);
                    ModelTak("Kaza_D3_YosunYengec_Bas", bas);
                    break;
                case KazaHissi.Tur.KumKovasi: // başında ters kum kovası, kum dökülür
                    Kat(smr, new Color(0.88f, 0.78f, 0.56f), new Vector4(0.3f, 0.6f, 0.5f, 0.9f), new Vector2(0.5f, 0.3f), 0.66f, 0.12f, 0.75f, 0f, 0.85f);
                    ModelTak("Kaza_D3_KumKovasi_Bas", bas);
                    Dongu(0.4f, () => Parcacik.Tutam(tepe, new Color(0.93f, 0.83f, 0.60f), 2, 0.05f, 0.18f, 0.03f, 0.9f));
                    break;
                case KazaHissi.Tur.Fincan: // elinde yamuk porselen fincan, üstü hafif tozlu
                    Kat(smr, new Color(0.62f, 0.60f, 0.56f), new Vector4(0.3f, 0.45f, 0.4f, 0.4f), new Vector2(0.4f, 0.4f), 0.72f, 0.12f, 0.45f, 0f, 0.5f);
                    ModelTak("Kaza_D3_FincanYigin_El", sagEl);
                    break;
                default: // toz
                    Kat(smr, new Color(0.58f, 0.56f, 0.53f), new Vector4(0.3f, 0.45f, 0.4f, 0.4f), new Vector2(0.4f, 0.4f), 0.62f, 0.12f, 0.75f, 0f, 0.5f);
                    break;
            }
        }

        /// Nesneyi dünya konumunda/yönünde kurup kemiğe bağlar (kemiğin yerel eksenlerinden bağımsız).
        static void TakD(GameObject g, Transform kemik, Vector3 konum, Quaternion yon)
        {
            g.transform.SetPositionAndRotation(konum, yon);
            var hedef = g.transform.localScale;
            g.transform.SetParent(kemik, true);
            var yerel = g.transform.localScale; g.transform.localScale = Vector3.zero;
            Tween.Scale(g.transform, yerel, 0.25f, Ease.OutBack, useUnscaledTime: true);
            nesneler.Add(g);
        }

        public static void Kaldir()
        {
            dongu.Stop();
            if (kat != null) Object.Destroy(kat);
            kat = null;
            foreach (var g in nesneler) if (g != null) { foreach (var r in g.GetComponentsInChildren<Renderer>()) Object.Destroy(r.sharedMaterial); Object.Destroy(g); }
            nesneler.Clear();
            foreach (var (t, r) in eskiSac) if (t != null) t.localRotation = r;
            eskiSac.Clear();
        }

        // ---------- leke katmanı ----------
        static void Kat(SkinnedMeshRenderer smr, Color renk, Vector4 bolge, Vector2 govdeUst, float esik, float yumusak, float yogunluk, float parlak, float kaba)
        {
            if (smr == null) return;
            if (izMesh == null) izMesh = Resources.Load<Mesh>("Karakter/CocukIzMesh");
            if (izShader == null) izShader = Shader.Find("Yaramaz/CocukIzi");
            if (izMesh == null || izShader == null) return;
            kat = new GameObject("KazaIzi");
            kat.transform.SetParent(smr.transform.parent, false);
            kat.transform.localPosition = smr.transform.localPosition; kat.transform.localRotation = smr.transform.localRotation; kat.transform.localScale = smr.transform.localScale;
            var r = kat.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh = izMesh; r.bones = smr.bones; r.rootBone = smr.rootBone; r.localBounds = smr.localBounds;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            if (katMat == null) katMat = new Material(izShader) { name = "KazaIziMat" };
            katMat.SetColor("_Renk", renk); katMat.SetVector("_Bolge1", bolge); katMat.SetVector("_Bolge2", new Vector4(govdeUst.x, govdeUst.y, 0, 0));
            katMat.SetFloat("_Esik", esik); katMat.SetFloat("_Yumusak", yumusak); katMat.SetFloat("_Yogunluk", yogunluk); katMat.SetFloat("_Parlak", parlak); katMat.SetFloat("_Kaba", kaba);
            katMat.SetFloat("_Ilerleme", 0f);
            r.sharedMaterial = katMat;
            Tween.Custom(katMat, 0f, 1f, 0.35f, (m, a) => m.SetFloat("_Ilerleme", a), Ease.OutQuad, useUnscaledTime: true);
        }

        // ---------- takılan nesneler ----------
        static Material Duz(Color c, float parlak = 0.3f)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.color = c; m.SetFloat("_Smoothness", parlak); return m;
        }

        /// Blender'da üretilmiş iz aksesuarı: pivotu hedef kemiğin başı; yerel sıfırla kemiğe bağlanır. Dosya yoksa false (kodla üretilen yedek kullanılır).
        static Transform izKok;
        static bool ModelTak(string ad, Transform kemik, Vector3 ek = default(Vector3))
        {
            if (kemik == null) return false;
            var pf = Resources.Load<GameObject>("Karakter/KazaIzi/" + ad);
            if (pf == null) return false;
            // kemiğin yerel eksenleri rastgele dönük olabilir: konum kemikte, yön çocuğun kendisi gibi (dik, önü ileri); sonra kemiğe bağlanır
            var yon = izKok != null ? izKok.rotation : Quaternion.identity;
            // kök düğümün kendi kayması korunur; yalnız mesh + kayma toplamı kemikten >0,4 m uzağa düşüyorsa (Abajur, Fiyonk, Kitap dosyalarında kayma yanlış) kayma yerine başın tepesine konur
            var kay = pf.transform.localPosition; var mf = pf.GetComponentInChildren<MeshFilter>();
            // Dünya 2-3 izleri (Kaza_D2_*/Kaza_D3_*): parçaların kendi kayması mesh'i köke ortalar; kök doğrudan kemiğe konur
            // (aşağıdaki 0,4 m denetimi yalnız mesh sınırına baktığından bu dosyaları yanlışlıkla başın tepesine taşırdı)
            if (ad.StartsWith("Kaza_D2_") || ad.StartsWith("Kaza_D3_"))
                return Bagla(Object.Instantiate(pf, kemik.position + yon * ek, yon * pf.transform.localRotation), kemik, true);
            if (mf != null && (kay + mf.sharedMesh.bounds.center).magnitude > 0.4f) { var mb = mf.sharedMesh.bounds; kay = Vector3.up * (0.07f - mb.min.y); } // alt kenarı saç içinde, başın tepesine oturur
            var g = Object.Instantiate(pf, kemik.position + yon * (kay + ek), yon * pf.transform.localRotation);
            return Bagla(g, kemik, true);
        }

        /// Aşama 3 izleri (2026-12-20, kaza_izi/uret_asama3.py): mesh koordinatları çocuğun bind (T) pozundaki Blender koordinatları.
        /// Kök, kemiğin şu anki dönüşü × bindpose ile kurulur: model animasyon pozu ne olursa olsun yüze/ele tam oturur
        /// (ModelTak yalnız çocuğun yönünü kullandığı için eğilmiş/dönmüş başta kayardı). Euler(90,0,0): FBX (Y yukarı) → mesh (Z yukarı).
        static bool BindTak(string ad, Transform kemik, Cocuk c)
        {
            if (kemik == null || c == null) return false;
            var pf = Resources.Load<GameObject>("Karakter/KazaIzi/" + ad);
            if (pf == null) return false;
            foreach (var smr in c.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                int i = System.Array.IndexOf(smr.bones, kemik);
                if (i < 0 || smr.sharedMesh == null) continue;
                var m = kemik.localToWorldMatrix * smr.sharedMesh.bindposes[i];
                return Bagla(Object.Instantiate(pf, m.GetPosition(), m.rotation * Quaternion.Euler(90f, 0f, 0f)), kemik, true);
            }
            return ModelTak(ad, kemik);
        }

        static bool Bagla(GameObject g, Transform kemik, bool buyut)
        {
            g.transform.SetParent(kemik, true);
            foreach (var c in g.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++)
                {
                    ms[i] = new Material(ms[i]); // Kaldir() malzemeyi yok eder; dosya malzemesine dokunulmasın
                    // ortak aile (OrtakMalzeme): mat, metal yok; ıslak köpük/krema parlak kalır (su gibi)
                    string an = ms[i].name; if (!an.Contains("Kopuk") && !an.Contains("Krema") && !an.Contains("Islak")) ms[i].SetFloat("_Smoothness", Mathf.Min(ms[i].GetFloat("_Smoothness"), 0.12f));
                    ms[i].SetFloat("_Metallic", 0f);
                }
                r.sharedMaterials = ms;
            }
            if (buyut)
            {
                var hedef = g.transform.localScale; g.transform.localScale = Vector3.zero;
                Tween.Scale(g.transform, hedef, 0.25f, Ease.OutBack, useUnscaledTime: true);
            }
            nesneler.Add(g);
            return true;
        }

        /// URP Lit kopyasını yarı saydam yapar (buhar).
        static void Saydam(Material m, float alfa)
        {
            if (m == null) return;
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", 1f); m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            var c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white; c.a = alfa; m.SetColor("_BaseColor", c);
        }

        static GameObject Ilkel(PrimitiveType t, Color c, Vector3 olcek, float parlak = 0.3f)
        {
            var g = GameObject.CreatePrimitive(t);
            Object.Destroy(g.GetComponent<Collider>());
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = Duz(c, parlak); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            g.transform.localScale = olcek;
            return g;
        }

        static GameObject Kopuk(float boy)
        {
            var g = Ilkel(PrimitiveType.Sphere, new Color(1f, 1f, 1f), Vector3.one * boy, 0.35f);
            g.name = "Kopuk"; return g;
        }

        static GameObject Tuy(Color? renk = null, float olcek = 1f)
        {
            var g = Ilkel(PrimitiveType.Capsule, renk ?? new Color(0.97f, 0.96f, 0.93f), new Vector3(0.012f, 0.028f, 0.004f) * olcek, 0.1f);
            g.name = "Tuy"; return g;
        }

        static GameObject Ruj()
        {
            var g = new GameObject("Ruj");
            var govde = Ilkel(PrimitiveType.Cylinder, new Color(0.85f, 0.70f, 0.30f), new Vector3(0.022f, 0.025f, 0.022f), 0.8f); govde.transform.SetParent(g.transform, false);
            var uc = Ilkel(PrimitiveType.Capsule, new Color(0.78f, 0.08f, 0.15f), new Vector3(0.016f, 0.018f, 0.016f), 0.5f); uc.transform.SetParent(g.transform, false); uc.transform.localPosition = new Vector3(0f, 0.032f, 0f);
            return g;
        }

        static GameObject Parca(Color renk)
        {
            // düzensiz çanak parçası: kavisli, kalın kenarlı üçgenimsi kabuk
            var g = new GameObject("KirikParca", typeof(MeshFilter), typeof(MeshRenderer));
            var m = new Mesh();
            var v = new List<Vector3>(); var t = new List<int>();
            Vector2[] kose = { new(0f, 0.06f), new(0.035f, 0.01f), new(0.025f, -0.035f), new(-0.01f, -0.045f), new(-0.04f, -0.005f) };
            float kal = 0.006f;
            for (int y = 0; y < 2; y++)
                foreach (var k in kose) { float kav = (k.x * k.x + k.y * k.y) * 6f; v.Add(new Vector3(k.x, k.y, kav + (y == 0 ? kal : -kal) * 0.5f)); }
            int n = kose.Length;
            for (int i = 1; i < n - 1; i++) { t.AddRange(new[] { 0, i, i + 1 }); t.AddRange(new[] { n, n + i + 1, n + i }); }
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; t.AddRange(new[] { i, n + i, j, j, n + i, n + j }); }
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals();
            g.GetComponent<MeshFilter>().sharedMesh = m;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = Duz(renk.a > 0f ? renk : new Color(0.85f, 0.55f, 0.40f), 0.6f);
            return g;
        }

        // ---------- saç dikleşir (sigorta) ----------
        static void SacDik(Cocuk c)
        {
            foreach (var t in c.GetComponentsInChildren<Transform>())
            {
                if (!t.name.StartsWith("hair") || !t.name.EndsWith("_01_BND")) continue;
                eskiSac.Add((t, t.localRotation));
                var bas = t.parent; if (bas == null) continue;
                // saç tutamını başın tepesinden dışarı ve yukarı kaldır
                var disari = (t.position - bas.position); disari.y = 0f; disari = disari.sqrMagnitude > 1e-6f ? disari.normalized : Vector3.forward;
                var hedefYon = (Vector3.up * 0.55f + disari * 1.2f).normalized;
                var simdi = t.rotation;
                var cocukYon = t.childCount > 0 ? (t.GetChild(0).position - t.position).normalized : t.up;
                var don = Quaternion.FromToRotation(cocukYon, hedefYon) * simdi;
                Tween.Rotation(t, don, 0.15f, Ease.OutBack);
            }
        }

        static void Dongu(float aralik, System.Action is_)
        {
            dongu = Sequence.Create(cycles: 12).ChainDelay(aralik).ChainCallback(is_);
        }
    }
}
