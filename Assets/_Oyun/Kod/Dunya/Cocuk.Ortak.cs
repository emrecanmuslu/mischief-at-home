using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ortak çocuk eylemleri (2026-12-28, kullanıcı onaylı: "yazıda söylenip yapılmayan sahneler"): uyuma (esneyip kıvrılır, nefes
    /// alır, "z" harfleri ve hafif horlama), minderde zıplama, giyme (gözlük/maske yüze, şapka başa, terlik ayağa), elden yeme,
    /// kumandayla televizyonu açıp izleme, oyuncağı suda yüzdürme, elindekini fırlatma. Her eylem Cocuk.Eylem'den ve hediye
    /// bitişinden (BolumYoneticisi.GidipAl) çağrılır; seviyeye özel kod yok. Update eklenmez: yalnız uyurken nefes ve esnerken
    /// baş eğimi LateUpdate'te iş yapar.
    /// </summary>
    public partial class Cocuk
    {
        GameObject yuzundeki, ayagindaki;

        // ---------------- destek bulma ----------------
        /// Eylemin desteği: önce kimlik (Etkilesimli), yoksa sahnedeki nesne adı (yerleşimin prefab adı: "D3_Ranza", "OvalHali").
        /// Bölüm sonunda bir kez aranır (her kare değil).
        static Transform DestekBul(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            var e = Etkilesimli.Bul(ad); if (e != null) return e.transform;
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
                for (var t = c.transform; t != null; t = t.parent)
                    if (t.name == ad || t.name.StartsWith(ad + "(")) return t;
            return null;
        }

        /// Desteğin katı çarpıştırıcılarının sınırı (yoksa görsel sınır).
        static bool DestekSiniri(Transform t, out Bounds b)
        {
            b = new Bounds(); bool var_ = false;
            // kimlik çoğu zaman modelin bir yuvası (yatağın "Yatak" yüzeyi): çarpıştırıcı onda yoksa üst nesnelere bakılır
            for (var a = t; a != null && !var_; a = a.parent)
            {
                foreach (var c in a.GetComponentsInChildren<Collider>())
                    if (c.enabled && !c.isTrigger) { if (!var_) { b = c.bounds; var_ = true; } else b.Encapsulate(c.bounds); }
                if (a.name.EndsWith("(Clone)")) break; // yerleşimin kökünden yukarı çıkılmaz
            }
            if (var_) return true;
            foreach (var r in t.GetComponentsInChildren<Renderer>()) { if (!var_) { b = r.bounds; var_ = true; } else b.Encapsulate(r.bounds); }
            return var_;
        }

        float Boy { get { float boy = 1.1f; var smr = GetComponentInChildren<SkinnedMeshRenderer>(); if (smr != null) boy = Mathf.Max(0.6f, smr.bounds.size.y); return boy; } }

        Vector3 KameraYonu(Vector3 p)
        {
            var k = Camera.main; if (k == null) return -transform.forward;
            var d = Vector3.ProjectOnPlane(k.transform.position - p, Vector3.up);
            return d.sqrMagnitude < 1e-4f ? -transform.forward : d.normalized;
        }

        // ---------------- esneme ----------------
        float esneSure, esneUzun;

        /// Esner (uyumadan önce): baş geriye kalkar, eli ağzına gider, uzun bir soluk; ~1,3 sn. Yatıyorsa bir şey yapmaz.
        float Esne()
        {
            if (yatiyor) return 0f;
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            esneUzun = esneSure = 1.35f;
            Tween.Delay(this, 0.12f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                k.eller.Uzan(k.AgizNoktasi(0.09f)); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 0.85f, 0.35f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
            });
            Tween.Delay(this, 0.3f, k => { if (k.eylemNo == no) Ses.Cal3B(Ses.Tur.Sur, k.SesKonumu, 0.32f, 0.45f, 5f); });
            Tween.Delay(this, 0.75f, k => { if (k.eylemNo == no) Ses.Cal3B(Ses.Tur.Sur, k.SesKonumu, 0.22f, 0.38f, 5f); });
            Tween.Delay(this, 1.05f, k => { if (k.eylemNo == no) k.UzanmaBirak(); });
            return 1.35f;
        }

        // Cocuk modelinin baş kemiği ekseninde (ölçüldü 2026-12-28, ön/yan ortografik görüntüyle): yerel -X başın yukarısı, +Y yüzün
        // önü; göz hizası (gözlük camı düzlemi) ve ağız noktaları. Baş eğilse de bunlar başla birlikte döner.
        static readonly Vector3 BasYukari = Vector3.left, BasOnu = Vector3.up;
        static readonly Vector3 GozYerel = new(-0.0664f, 0.0915f, 0f), AgizYerel = new(-0.013f, 0.087f, 0f);
        Vector3 YuzYonu => bas != null ? bas.TransformDirection(BasOnu).normalized : Vector3.ProjectOnPlane(-transform.forward, Vector3.up).normalized;
        Vector3 BasUstYonu => bas != null ? bas.TransformDirection(BasYukari).normalized : Vector3.up;

        /// Ağzın önü ('ileri' m önünde): eşya/el oraya götürülür.
        Vector3 AgizNoktasi(float ileri)
        {
            if (bas == null) return transform.position + Vector3.up * 0.85f - transform.forward * ileri;
            return bas.TransformPoint(AgizYerel) + YuzYonu * ileri;
        }

        /// Esneme başı: burun yukarı (koklama başıyla aynı eksen), yavaş açılıp kapanır.
        void EsneBasi()
        {
            esneSure -= Time.deltaTime;
            float u = Mathf.Clamp01(1f - esneSure / esneUzun);
            float aci = Mathf.Sin(u * Mathf.PI) * 20f;
            var ek = Vector3.Cross(-transform.forward, transform.up);
            if (boyun != null && boyun != bas) { boyun.rotation = Quaternion.AngleAxis(aci * 0.4f, ek) * boyun.rotation; aci *= 0.6f; }
            bas.rotation = Quaternion.AngleAxis(aci, ek) * bas.rotation;
        }

        // ---------------- uyuma ----------------
        /// "Uyu" (yerinde, yere kıvrılır), "Uyu:yatak" (desteğin üstüne: yatak, ranza, şişme minder), "Uyu:~yastik" (yere, başı o
        /// nesnenin üstünde ya da dibinde: minder, yastık, büyükannenin koltuğu). Önce esner; destek uzaksa yürür; kıvrılıp yatar
        /// (Yat pozu, dizler daha bükük), sonra nefes alıp verir, başının üstünden "z" harfleri süzülür, ara ara hafif horlar.
        /// Başarıya kadarki süreyi döndürür.
        float Uyu(Vector3 bak, string arg)
        {
            bool dibinde = !string.IsNullOrEmpty(arg) && arg[0] == '~';
            var S = DestekBul(dibinde ? arg.Substring(1) : arg);
            float esne = Esne();
            int no = eylemNo;
            float boy = Boy;
            Bounds b = default; bool sinir = S != null && DestekSiniri(S, out b);
            // büyük destek (yatak, ranza, şişme minder): üstüne yatar (Yat: tırmanır, uzun kenar boyunca, yüzü odaya)
            bool serili = sinir && b.size.y < 0.08f; // halı, kilim: üstüne tırmanmaz, ortasına kıvrılır
            if (S != null && !dibinde && sinir && !serili && b.size.x * b.size.z >= 0.3f)
            {
                var ben = transform.position; var yak = b.ClosestPoint(new Vector3(ben.x, b.center.y, ben.z)); yak.y = ben.y;
                var dis = Vector3.ProjectOnPlane(ben - b.center, Vector3.up); dis = dis.sqrMagnitude < 1e-4f ? KameraYonu(b.center) : dis.normalized;
                var dur = yak + dis * 0.28f;
                float yol = (new Vector2(dur.x - ben.x, dur.z - ben.z)).magnitude;
                float yurume = 0f;
                if (yol > 0.35f)
                {
                    yurume = yol / 1.0f + 0.4f;
                    Tween.Delay(this, esne, k => { if (k.eylemNo != no) return; k.Yuru(dur, 0f, false).ChainCallback(k, c => c.UyuYat(S, true)); });
                }
                else Tween.Delay(this, esne, k => { if (k.eylemNo == no) k.UyuYat(S, true); });
                return esne + yurume + 3.4f;
            }
            // yere kıvrılır: başı küçük desteğin üstünde/dibinde ya da yerinde (baş kameranın sağına/soluna, yüzü kameraya)
            var p = transform.position;
            Vector3 basYon, ayak;
            if (S != null && serili && !dibinde)
            {
                basYon = Vector3.Cross(Vector3.up, KameraYonu(b.center)); var bm = b.center; bm.y = p.y; ayak = bm - basYon * boy * 0.45f;
            }
            else if (S != null)
            {
                var sm = sinir ? b.center : S.position; sm.y = p.y;
                basYon = Vector3.ProjectOnPlane(sm - p, Vector3.up); basYon = basYon.sqrMagnitude < 1e-4f ? Vector3.Cross(Vector3.up, KameraYonu(p)) : basYon.normalized;
                // baş desteğin ortasına (dibindeyse kenarına) gelir: kök ayak ucunda
                // alçak destekte (minder, yastık) baş ortasına konur (YatPozu başı üstüne kaldırır); yüksekte (koltuk) dibine
                bool basUstunde = !sinir || b.size.y < 0.35f;
                float pay = basUstunde ? 0f : Mathf.Max(0.12f, Vector3.Dot(b.extents, new Vector3(Mathf.Abs(basYon.x), 0f, Mathf.Abs(basYon.z)))) + 0.1f;
                ayak = sm - basYon * (pay + boy * 0.86f);
            }
            else
            {
                basYon = Vector3.Cross(Vector3.up, KameraYonu(p)); ayak = p - basYon * boy * 0.45f;
            }
            var orta = ayak + basYon * boy * 0.45f; orta.y = p.y;
            float uz = (new Vector2(orta.x - p.x, orta.z - p.z)).magnitude, yur = 0f;
            if (uz > 0.3f)
            {
                yur = uz / 1.0f + 0.4f;
                Tween.Delay(this, esne, k => { if (k.eylemNo != no) return; k.Yuru(orta, 0f, false).ChainCallback(k, c => c.YereKivril(ayak, basYon)); });
            }
            else Tween.Delay(this, esne, k => { if (k.eylemNo == no) k.YereKivril(ayak, basYon); });
            return esne + yur + 2.2f;
        }

        void UyuYat(Transform S, bool _)
        {
            Yat(S.position, null, S, 1.5f);
            int no = eylemNo;
            Tween.Delay(this, 2.4f, k => { if (k.eylemNo == no) k.UykuBasla(); });
        }

        /// Yere kıvrılır: önce çömelir, sonra yan yatar (ayak ucu 'ayak', baş 'basYon' yönünde, yüzü kameraya).
        void YereKivril(Vector3 ayak, Vector3 basYon)
        {
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            var p = transform.position;
            var on = Vector3.Cross(Vector3.up, basYon); if (Vector3.Dot(on, KameraYonu(p)) < 0f) on = -on;
            // yatış pozu boştaki duruştan kurulur (çömelme karesinden kurulunca gövde açısı da onu taşıyordu)
            if (animator != null) Oynat("Bosta", 0.2f);
            Ses.Cal3B(Ses.Tur.Birak, p, 0.35f, 0.6f, 6f);
            float yuzey = p.y;
            Tween.Delay(this, 0.3f, k =>
            {
                if (k.eylemNo != no) return;
                k.tirmaniyor = true; k.yatiyor = true;
                var yatR = Quaternion.LookRotation(on, basYon);
                var yatP = new Vector3(ayak.x, yuzey, ayak.z);
                k.YatPozu(yatP, yatR, yuzey, no, basYon, 1.5f);
            });
            Tween.Delay(this, 0.3f + YatSure + 0.1f, k => { if (k.eylemNo == no) k.UykuBasla(); });
        }

        // uyku: nefes (göğüs ve baş hafifçe iner kalkar), z harfleri, hafif horlama
        bool uyuyor; float nefesT; Transform nefesGogus; Quaternion nefesGogus0, nefesBas0; Vector3 nefesEks;
        static readonly System.Collections.Generic.List<TextMeshPro> zHavuzu = new();
        static Transform zKok;

        void UykuBasla()
        {
            if (!yatiyor || uyuyor) return;
            uyuyor = true; nefesT = 0f;
            var gk = GetComponentInChildren<GozKirpma>(); if (gk != null) gk.Uyu(true); // gözler kapanır
            nefesGogus = animator != null ? (animator.GetBoneTransform(HumanBodyBones.Chest) ?? animator.GetBoneTransform(HumanBodyBones.Spine)) : null;
            if (nefesGogus != null) nefesGogus0 = nefesGogus.rotation;
            if (bas != null) nefesBas0 = bas.localRotation;
            nefesEks = transform.right;
            int no = eylemNo;
            ZPlanla(no, 0.3f, 0);
        }

        void ZPlanla(int no, float sn, int n)
        {
            Tween.Delay(this, sn, k =>
            {
                if (k.eylemNo != no || !k.uyuyor) return;
                k.ZUcur(n);
                if (n % 2 == 1) Ses.Cal3B(Ses.Tur.Horlama, k.SesKonumu, 0.14f, 1.6f, 5f); // küçük çocuk horlaması: ince, kısık
                k.ZPlanla(no, 1.6f, n + 1);
            });
        }

        void ZUcur(int n)
        {
            if (!gorunur) return;
            var k = Camera.main; if (k == null) return;
            if (zKok == null) { zKok = new GameObject("UykuZ").transform; zHavuzu.Clear(); }
            TextMeshPro z = null;
            foreach (var h in zHavuzu) if (h != null && !h.gameObject.activeSelf) { z = h; break; }
            if (z == null)
            {
                var g = new GameObject("z"); g.transform.SetParent(zKok, false);
                z = g.AddComponent<TextMeshPro>();
                if (soru != null && soru.font != null) z.font = soru.font;
                z.alignment = TextAlignmentOptions.Center; z.textWrappingMode = TextWrappingModes.NoWrap;
                z.rectTransform.sizeDelta = new Vector2(1f, 1f);
                zHavuzu.Add(z);
            }
            z.text = n % 3 == 2 ? "Z" : "z";
            z.fontSize = n % 3 == 2 ? 2.2f : 1.6f;
            z.color = new Color(0.34f, 0.40f, 0.62f, 1f);
            var t = z.transform;
            var sag = k.transform.right;
            var bas0 = (bas != null ? bas.position : transform.position + Vector3.up * 0.3f) + Vector3.up * 0.1f + sag * 0.04f;
            t.position = bas0; t.rotation = k.transform.rotation; t.localScale = Vector3.one * 0.5f;
            z.gameObject.SetActive(true);
            var son = bas0 + Vector3.up * 0.38f + sag * (0.1f + (n % 2) * 0.06f);
            Sequence.Create()
                .Chain(Tween.Position(t, son, 2.2f, Ease.OutSine))
                .Group(Tween.Scale(t, Vector3.one * 1.15f, 2.2f, Ease.OutQuad))
                .Group(Tween.Custom(z, 1f, 0f, 1.0f, (zz, a) => zz.alpha = a, Ease.InQuad, startDelay: 1.2f))
                .ChainCallback(() => { if (z != null) z.gameObject.SetActive(false); });
        }

        /// Uyku bitti (yeni hareket): gözler açılır.
        void Uyandir() { var gk = GetComponentInChildren<GozKirpma>(); if (gk != null) gk.Uyu(false); }

        /// Uyurken nefes: göğüs (ve onunla baş, kollar) yavaşça iner kalkar; baş hafifçe sallanır. Yalnız uyurken.
        void Nefes()
        {
            nefesT += Time.deltaTime;
            float s = Mathf.Sin(nefesT * Mathf.PI * 2f / 3.2f);
            if (nefesGogus != null) nefesGogus.rotation = Quaternion.AngleAxis(s * 2.2f, nefesEks) * nefesGogus0;
            if (bas != null) bas.localRotation = nefesBas0 * Quaternion.Euler(0f, 0f, s * 1.2f);
        }

        // ---------------- minderde zıplama ----------------
        /// "MinderdeZipla:minder": minderin üstüne tırmanır, dört kez zıplar (minder her inişte basılıp yaylanır, puf sesi, toz),
        /// sonra üstünde sevinir. Minder elindeyse (hediye) önce önüne yere koyar. Süresini döndürür.
        float MinderdeZipla(string arg)
        {
            Transform M = string.IsNullOrEmpty(arg) ? null : DestekBul(arg);
            float koy = 0f;
            if ((M == null || (elindeki != null && M.gameObject == elindeki)) && elindeki != null && elindeki.GetComponent<SurukleEsya>() != null)
            {
                M = elindeki.transform; koy = MinderiKoy(M);
            }
            if (M == null) { Hareket("Heyecan", 0.15f); return 1.6f; }
            int no = eylemNo;
            float yurume = 0f;
            if (koy <= 0f && DestekSiniri(M, out var mb))
            {
                var ben = transform.position; var yak = mb.ClosestPoint(new Vector3(ben.x, mb.center.y, ben.z)); yak.y = ben.y;
                float yol = (new Vector2(yak.x - ben.x, yak.z - ben.z)).magnitude;
                if (yol > 0.45f)
                {
                    var dis = Vector3.ProjectOnPlane(ben - mb.center, Vector3.up).normalized;
                    var dur = yak + dis * 0.25f; yurume = yol / 1.0f + 0.3f;
                    Yuru(dur, 0f, false).ChainCallback(this, c => c.MindereCik(M));
                    return yurume + 0.95f + 4 * 0.62f + 0.6f;
                }
            }
            Tween.Delay(this, koy, k => { if (k.eylemNo == no || koy <= 0f) k.MindereCik(M); });
            return koy + 0.95f + 4 * 0.62f + 0.6f;
        }

        /// Kucaktaki minderi önüne, yere koyar (çömelip bırakır); süresini döndürür.
        float MinderiKoy(Transform M)
        {
            var g = M.gameObject;
            ElindekiniSal();
            var p = transform.position + KameraYonu(transform.position) * 0.15f - transform.forward * 0.45f; p.y = transform.position.y;
            M.SetParent(null, true);
            if (M.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            foreach (var c in M.GetComponentsInChildren<Collider>()) c.enabled = true;
            Tween.StopAll(M);
            Tween.Position(M, p, 0.4f, Ease.OutQuad);
            Tween.Rotation(M, Quaternion.Euler(0f, M.eulerAngles.y, 0f), 0.4f);
            Tween.Delay(this, 0.4f, c => Ses.Cal3B(Ses.Tur.Birak, p, 0.5f, 0.6f, 7f));
            if (g.TryGetComponent<SurukleEsya>(out var se)) se.kilitli = true;
            return 0.75f;
        }

        void MindereCik(Transform M)
        {
            if (!DestekSiniri(M, out var b)) return;
            var c = b.center; float ust = b.max.y;
            var r = new Ray(new Vector3(c.x, b.max.y + 1f, c.z), Vector3.down);
            foreach (var col in M.GetComponentsInChildren<Collider>()) if (col.enabled && !col.isTrigger && col.Raycast(r, out var h, 3f)) ust = Mathf.Max(ust - 0.5f, h.point.y);
            var ustP = new Vector3(c.x, ust, c.z);
            var kam = Camera.main; var bak = kam != null ? kam.transform.position : ustP - transform.forward;
            var s = Tirman(ustP, bak);
            int no = eylemNo;
            var olcek0 = M.localScale;
            float cikis = s.isAlive ? s.durationTotal : 0.9f;
            for (int i = 0; i < 4; i++)
            {
                float t0 = cikis + 0.1f + i * 0.62f;
                Tween.Delay(this, t0, k =>
                {
                    if (k.eylemNo != no) return;
                    if (k.animator != null) { k.KollariUzat(false, 0.1f); k.Oynat("Zipla", 0.08f); }
                    Ses.Cal3B(Ses.Tur.Zipla, ustP, 0.5f, 1.0f + Random.Range(-0.05f, 0.08f), 12f);
                    Tween.Custom(k, 0f, 1f, 0.5f, (cc, v) => { if (cc.eylemNo != no) return; var p = cc.transform.position; p.y = ustP.y + Mathf.Sin(v * Mathf.PI) * 0.14f; cc.transform.position = p; });
                });
                Tween.Delay(this, t0 + 0.5f, k =>
                {
                    if (k.eylemNo != no || M == null) return;
                    // iniş: minder basılır, yaylanır; puf ve hafif toz
                    Tween.StopAll(M);
                    M.localScale = olcek0;
                    Sequence.Create()
                        .Chain(Tween.Scale(M, Vector3.Scale(olcek0, new Vector3(1.06f, 0.78f, 1.06f)), 0.07f, Ease.OutQuad))
                        .Chain(Tween.Scale(M, olcek0, 0.45f, Ease.OutElastic));
                    Ses.Cal3B(Ses.Tur.Birak, ustP, 0.55f, 0.55f, 8f);
                    Parcacik.Tutam(ustP + Vector3.up * 0.02f, new Color(0.93f, 0.90f, 0.84f), 3, 0.12f, 0.25f, 0.05f, 0.5f);
                });
            }
            Tween.Delay(this, cikis + 0.1f + 4 * 0.62f, k =>
            {
                if (k.eylemNo != no) return;
                if (k.animator != null) k.Oynat("Sevinc", 0.2f);
                Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.8f, 1.05f, 12f);
            });
        }

        // ---------------- giyme ----------------
        /// Elindeki giyilecek eşyayı takar (2026-12-28): eli eşyayla başına/yüzüne gider, gözlük ve uyku maskesi gözlerine, şapka
        /// başına, terlik ayağına oturur; sonra sevinçle poz verir. Süresini döndürür.
        public float Giy(GameObject g = null)
        {
            if (g == null) g = elindeki;
            if (g == null || bas == null) return 0f;
            string n = g.name;
            if (n.Contains("Terlik")) return AyagaGiy(g);
            bool yuz = n.Contains("Gozlu") || n.Contains("Maske");
            bool maske = n.Contains("Maske");
            BakDon(Camera.main != null ? Camera.main.transform.position : transform.position - transform.forward, adimli: false);
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            if (eller != null)
            {
                eller.Uzan(yuz ? GozNoktasi() + Vector3.up * 0.02f : BasTepesi + Vector3.up * 0.06f); uzanTw.Stop();
                uzanTw = Tween.Custom(this, 0f, 1f, 0.32f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
            }
            Tween.Delay(this, 0.34f, k =>
            {
                if (k.eylemNo != no) return;
                if (yuz) k.YuzeTak(g, maske);
                else k.BasinaGiy(g, n.Contains("Gunes") ? 0.72f : 0.8f, n.Contains("Gunes") ? 0.03f : 0f);
            });
            Tween.Delay(this, 0.95f, k =>
            {
                if (k.eylemNo != no) return;
                if (k.animator != null) k.Oynat("Sevinc", 0.2f);
                Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.75f, 1.08f, 11f);
            });
            return 1.9f;
        }

        /// Gözlük camlarının düzlemi, iki gözün ortası (gözlerin 1,7 cm önü; burun kemerinde).
        Vector3 GozNoktasi() => bas != null ? bas.TransformPoint(GozYerel) : transform.position + Vector3.up * 0.88f - transform.forward * 0.1f;

        /// Elden çözüp başa bağlar (fizik uyur, çarpıştırıcı kapanır, aynı yuvadaki eskisi silinir).
        void Bagla(GameObject g, Transform kemik, ref GameObject yuva)
        {
            if (elindeki == g)
            {
                alma.Stop();
                if (eller != null) eller.Birak();
                kucakta = false; TutmaPozu(false); elindeki = null;
            }
            if (yuva != null && yuva != g) Destroy(yuva);
            yuva = g;
            if (g.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            Tween.StopAll(g.transform);
            g.transform.SetParent(kemik, true);
            if (!gorunur) Gizle(g);
        }

        /// Hedef dünya pozunu (konum/dönüş/ölçek) yerel değerlere çevirip yumuşakça oraya taşır.
        void Oturt(Transform t, Vector3 dp, Quaternion dr, Vector3 yerelOlcek, float sure)
        {
            var hp = t.parent.InverseTransformPoint(dp); var hr = Quaternion.Inverse(t.parent.rotation) * dr;
            Tween.LocalPosition(t, hp, sure, Ease.OutQuad);
            Tween.LocalRotation(t, hr, sure, Ease.OutQuad);
            Tween.Scale(t, yerelOlcek, sure + 0.07f, Ease.OutBack);
        }

        /// Gözlük/uyku maskesi gözlerin önüne oturur: gözlüğün camları (maskenin gövdesi) göz hizasında, sapları kulak arkasına.
        /// Maske kayışı görünmez olur (başın arkasında kalır).
        void YuzeTak(GameObject g, bool maske)
        {
            var goz = GozNoktasi();
            float s = transform.lossyScale.y;
            var up = BasUstYonu; var yuz = YuzYonu;
            var t = g.transform;
            Bagla(g, bas, ref yuzundeki);
            Renderer ana = null;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (r.name == (maske ? "Govde" : "Cam")) ana = r; if (maske && r.name == "Lastik") r.enabled = false; }
            var p0 = t.position; var r0 = t.rotation; var s0 = t.localScale;
            var hedefR = maske ? Quaternion.LookRotation(up, yuz) : Quaternion.LookRotation(-yuz, up);
            // dünya ölçeği: gözlük camları gözlerin üstüne (model 1 = camlar ±4,6 cm; 1,15 biraz iri, çizgi film), maske iki gözü örter
            var hedefS = s0 * ((maske ? 1.0f : 1.15f) * s / Mathf.Max(1e-4f, t.lossyScale.x));
            t.rotation = hedefR; t.localScale = hedefS;
            var capa = ana != null ? ana.bounds.center : t.position;
            var hedefP = t.position + goz + (maske ? yuz * 0.01f + up * 0.012f : Vector3.zero) * s - capa;
            t.SetPositionAndRotation(p0, r0); t.localScale = s0;
            Oturt(t, hedefP, hedefR, hedefS, 0.32f);
            Tween.Delay(this, 0.32f, c => { Ses.Cal3B(Ses.Tur.Tik, c.SesKonumu, 0.6f, 1.25f, 8f); Parcacik.Sac(goz + yuz * 0.05f, new Color(0.95f, 0.82f, 0.40f), 5, 0.18f); });
        }

        /// Terliği ayağına geçirir (sağ ayak, tabanı yerde, burnu ayak parmaklarına): eğilip giyer.
        float AyagaGiy(GameObject g)
        {
            if (animator == null) return 0f;
            var ayak = animator.GetBoneTransform(HumanBodyBones.RightFoot); var parmak = animator.GetBoneTransform(HumanBodyBones.RightToes);
            if (ayak == null) return 0f;
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            const float klip = 9.57f, ilk = 0.08f, dip = 0.25f, hizK = 2.4f;
            animator.speed = hizK; Oynat(Durum("Egil"), 0.12f, ilk * klip);
            float in_ = (dip - ilk) * klip / hizK;
            Tween.Delay(this, in_, k =>
            {
                if (k.eylemNo != no) return;
                if (k.animator != null) k.animator.speed = 0.05f;
                var t = g.transform;
                k.Bagla(g, ayak, ref k.ayagindaki);
                var a = ayak.position; var u = parmak != null ? parmak.position : a - k.transform.forward * 0.1f;
                var ileri = Vector3.ProjectOnPlane(u - a, Vector3.up); ileri = ileri.sqrMagnitude < 1e-5f ? -k.transform.forward : ileri.normalized;
                var taban = (a + u) * 0.5f; taban.y = k.transform.position.y;
                var hr = Quaternion.LookRotation(ileri, Vector3.up);
                var hs = t.localScale * 0.8f;
                k.Oturt(t, taban - ileri * 0.02f, hr, hs, 0.3f);
                Ses.Cal3B(Ses.Tur.Birak, taban, 0.45f, 0.9f, 7f);
            });
            Tween.Delay(this, in_ + 0.45f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 2.6f; });
            Tween.Delay(this, in_ + 1.2f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 1f; k.Oynat("Sevinc", 0.25f); Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.7f, 1.05f, 10f); });
            return in_ + 2f;
        }

        // ---------------- elden yeme ----------------
        /// Elindeki yiyeceği (elma, kurabiye) ağzına götürür, üç ısırık: her ısırıkta çıtır ses, eşyanın renginde kırıntı, eşya biraz
        /// küçülür; sonra kıkırdar. Süresini döndürür.
        public float YeElden()
        {
            var g = elindeki;
            if (g == null || animator == null || eller == null) { Hareket("Sevinc", 0.15f); return 1.2f; }
            BakDon(Camera.main != null ? Camera.main.transform.position : transform.position - transform.forward, adimli: false);
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            var renk = KurabiyeRengi;
            var mr = g.GetComponentInChildren<Renderer>();
            if (mr != null && mr.sharedMaterial != null) renk = mr.sharedMaterial.HasProperty("_BaseColor") ? mr.sharedMaterial.GetColor("_BaseColor") : mr.sharedMaterial.color;
            var t = g.transform; var s0 = t.localScale;
            Tween.Delay(this, 0.12f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                k.yemeHedef = k.AgizNoktasi(0.13f);
                k.eller.Uzan(k.yemeHedef); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 1f, 0.38f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
            });
            // el ağzın önüne gelince yiyeceğin kendisi ağza değsin: eşyanın ortası ağzın (yarıçapı kadar) önüne kaydırılır
            Tween.Delay(this, 0.48f, k => { if (k.eylemNo == no) k.YemeHizala(g); });
            for (int i = 0; i < 3; i++)
            {
                int j = i;
                Tween.Delay(this, 0.6f + j * 0.42f, k =>
                {
                    if (k.eylemNo != no) return;
                    k.YemeHizala(g);
                    var agiz = k.AgizNoktasi(0.03f);
                    Ses.Cal3B(Ses.Tur.Tik, agiz, 0.6f - j * 0.08f, 0.62f + j * 0.05f, 6f); // çıtır ısırık
                    Parcacik.Tutam(agiz - Vector3.up * 0.03f, renk, 5, 0.12f, 0.12f, 0.02f, 0.55f);
                    if (t != null) { var hs = s0 * (1f - 0.12f * (j + 1)); Tween.StopAll(t); t.localScale = hs * 1.08f; Tween.Scale(t, hs, 0.18f, Ease.OutQuad); }
                });
            }
            Tween.Delay(this, 1.95f, k => { if (k.eylemNo != no) return; k.UzanmaBirak(); Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.65f, 1.1f, 10f); });
            return 2.1f;
        }

        Vector3 yemeHedef;
        void YemeHizala(GameObject g)
        {
            if (g == null || eller == null) return;
            var rs = g.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float yaricap = Mathf.Min(b.extents.x, Mathf.Min(b.extents.y, b.extents.z));
            var istenen = AgizNoktasi(yaricap * 0.85f + 0.01f) - BasUstYonu * (yaricap * 0.35f); // iri yiyecek gözü kapatmasın: biraz aşağıda
            yemeHedef += istenen - b.center;
            eller.Uzan(yemeHedef);
        }

        // ---------------- kumandayla televizyon ----------------
        /// Elindeki kumandayı televizyona doğrultur, düğmeye basar (tık), televizyon açılır (çizgi film); sonra kanepeye kurulup
        /// izler (Izle). Televizyon yoksa 0 döner (çağıran kucaklama tepkisine düşer). Başarıya kadarki süreyi döndürür.
        public float KumandaAc()
        {
            var tv = Etkilesimli.Bul("tv") as Televizyon;
            if (tv == null) tv = Object.FindFirstObjectByType<Televizyon>();
            if (tv == null) return 0f;
            var ekran = tv.EkranMerkezi;
            BakDon(ekran, adimli: false);
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            Tween.Delay(this, 0.3f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                var d = (ekran - k.SesKonumu).normalized;
                k.eller.Uzan(k.SesKonumu + d * 0.42f - Vector3.up * 0.12f); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 1f, 0.3f, (c, x) => c.eller.uzanAgirlik = x, Ease.OutSine);
            });
            Tween.Delay(this, 0.8f, k =>
            {
                if (k.eylemNo != no) return;
                Ses.Cal3B(Ses.Tur.Tik, k.elindeki != null ? k.elindeki.transform.position : k.SesKonumu, 0.7f, 1.4f, 6f);
                if (!tv.acik) tv.Ac();
            });
            Tween.Delay(this, 1.25f, k => { if (k.eylemNo == no) k.UzanmaBirak(); });
            var kn = Etkilesimli.Bul("kanepe");
            if (kn == null) { Tween.Delay(this, 1.4f, k => { if (k.eylemNo == no) k.Oynat("Alkis", 0.2f); }); return 2.6f; }
            var on = kn.Yaklasma(transform.position, 0.5f);
            float yol = (new Vector2(on.x - transform.position.x, on.z - transform.position.z)).magnitude;
            if (yol > 0.35f) Tween.Delay(this, 1.45f, k => { if (k.eylemNo == no) k.Yuru(on, 0f, false).ChainCallback(k, c => c.Izle("tv")); });
            else Tween.Delay(this, 1.45f, k => { if (k.eylemNo == no) k.Izle("tv"); });
            return 1.45f + (yol > 0.35f ? yol / 1.0f + 0.4f : 0f) + 3.0f;
        }

        // ---------------- suda yüzdürme ----------------
        /// "Yuzdur:havuz": elindeki oyuncağı (ördek) suyun üstüne koyar: kabın kenarına uzanıp bırakır, oyuncak suya iner, şıpırtı ve
        /// damlacıklar, sonra iner-kalkar yüzer (YuzenOyuncak); çocuk alkışlar. Su görünmüyorsa (şişme havuz) su doldurulur.
        float Yuzdur(string arg)
        {
            var g = elindeki; var T = DestekBul(arg);
            if (g == null || T == null) { Hareket("Heyecan", 0.15f); return 1.6f; }
            if (T.TryGetComponent<SismeEsya>(out var sis)) sis.SuDoldur();
            float suY = SuYuzeyi(T);
            DestekSiniri(T, out var b);
            var ben = transform.position;
            var yon = Vector3.ProjectOnPlane(ben - b.center, Vector3.up); yon = yon.sqrMagnitude < 1e-4f ? KameraYonu(b.center) : yon.normalized;
            float ic = Mathf.Max(0.05f, Mathf.Min(b.extents.x, b.extents.z) - 0.2f);
            var nokta = b.center + yon * Mathf.Min(ic, 0.25f); nokta.y = suY;
            var kenar = b.ClosestPoint(new Vector3(ben.x, b.center.y, ben.z)); kenar.y = ben.y;
            var dur = kenar + yon * 0.22f;
            float yol = (new Vector2(dur.x - ben.x, dur.z - ben.z)).magnitude;
            if (yol > 0.4f)
            {
                Yuru(dur, 0f, false).ChainCallback(this, c => c.YuzdurYap(g, nokta, suY));
                return yol / 1.0f + 0.3f + 2.6f;
            }
            YuzdurYap(g, nokta, suY);
            return 2.6f;
        }

        void YuzdurYap(GameObject g, Vector3 nokta, float suY)
        {
            if (g == null) return;
            Uzan(nokta + Vector3.up * 0.12f);
            int no = eylemNo;
            Tween.Delay(this, 0.6f, k =>
            {
                if (k.eylemNo != no || g == null) return;
                k.ElindekiniSal();
                var t = g.transform; t.SetParent(null, true);
                Tween.StopAll(t);
                float alt = 0f; var gr = g.GetComponentsInChildren<Renderer>();
                if (gr.Length > 0) { var gb = gr[0].bounds; foreach (var r in gr) gb.Encapsulate(r.bounds); alt = t.position.y - gb.min.y; }
                var hedef = new Vector3(nokta.x, suY + alt - 0.03f, nokta.z);
                Sequence.Create()
                    .Chain(Tween.Position(t, hedef, 0.3f, Ease.InQuad))
                    .Group(Tween.Rotation(t, Quaternion.Euler(0f, t.eulerAngles.y, 0f), 0.3f))
                    .ChainCallback(() =>
                    {
                        if (g == null) return;
                        Dunya23Ses.Cal3B("su_yuzdu", Ses.Tur.IslakPat, hedef, 0.7f, 1.1f, 10f);
                        Parcacik.Sac(new Vector3(hedef.x, suY + 0.02f, hedef.z), new Color(0.62f, 0.82f, 0.95f), 6, 0.3f);
                        var yo = g.GetComponent<YuzenOyuncak>() ?? g.AddComponent<YuzenOyuncak>();
                        yo.SuyaBirak();
                    });
            });
            Tween.Delay(this, 1.1f, k => { if (k.eylemNo != no) return; k.UzanmaBirak(); k.Oynat("Bosta", 0.25f); });
            Tween.Delay(this, 1.35f, k => { if (k.eylemNo != no) return; k.Hareket("Alkis", 0.15f); k.eylemNo = no; Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.8f, 1.05f, 11f); });
        }

        /// Kabın su yüzeyi yüksekliği: "Su"/"HavuzSuyu" görselinin üstü; yoksa kabın üst kenarından biraz aşağı.
        static float SuYuzeyi(Transform T)
        {
            foreach (var r in T.GetComponentsInChildren<Renderer>())
                if (r.enabled && r.gameObject.activeInHierarchy && (r.name == "Su" || r.name == "HavuzSuyu")) return r.bounds.max.y;
            return DestekSiniri(T, out var b) ? b.max.y - 0.08f : T.position.y + 0.15f;
        }

        // ---------------- fırlatma ----------------
        /// "Firlat:OvalHali": elindekini (kâğıt uçak) kolunu geriye alıp hedefe doğru fırlatır; eşya yay çizerek süzülür, burnu
        /// gidiş yönünde, hedefin üstüne iner, kayıp durur. Hedef yoksa önüne 1,3 m. Sonra alkışlar. Süresini döndürür.
        float Firlat(string arg)
        {
            var g = elindeki;
            if (g == null) { Hareket("Heyecan", 0.15f); return 1.6f; }
            var T = DestekBul(arg);
            Vector3 hedef;
            if (T != null && DestekSiniri(T, out var b)) hedef = new Vector3(b.center.x, b.max.y + 0.01f, b.center.z);
            else hedef = transform.position - transform.forward * 1.3f;
            BakDon(hedef, adimli: false);
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            Tween.Delay(this, 0.15f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                var d = Vector3.ProjectOnPlane(hedef - k.transform.position, Vector3.up).normalized;
                k.eller.Uzan(k.SesKonumu + Vector3.up * 0.15f - d * 0.08f); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 1f, 0.25f, (c, x) => c.eller.uzanAgirlik = x, Ease.OutSine);
            });
            Tween.Delay(this, 0.45f, k =>
            {
                if (k.eylemNo != no || g == null) return;
                var d = Vector3.ProjectOnPlane(hedef - k.transform.position, Vector3.up).normalized;
                k.eller.Uzan(k.SesKonumu + d * 0.45f);
                k.ElindekiniSal();
                var t = g.transform; t.SetParent(null, true); Tween.StopAll(t);
                var a = t.position; var son = hedef; var kay = son + d * 0.12f;
                Ses.Cal3B(Ses.Tur.Firlat, a, 0.55f, 1.3f, 9f);
                Sequence.Create()
                    .Chain(Tween.Custom(t, 0f, 1f, 1.1f, (tt, v) =>
                    {
                        var p = Vector3.Lerp(a, son, v) + Vector3.up * (Mathf.Sin(v * Mathf.PI) * 0.35f);
                        var hiz = (son - a) + Vector3.up * (Mathf.Cos(v * Mathf.PI) * Mathf.PI * 0.35f);
                        tt.position = p;
                        if (hiz.sqrMagnitude > 1e-4f) tt.rotation = Quaternion.LookRotation(-hiz.normalized, Vector3.up) * Quaternion.Euler(0f, 0f, Mathf.Sin(v * Mathf.PI * 2f) * 12f);
                    }, Ease.Linear))
                    .ChainCallback(() => { Ses.Cal3B(Ses.Tur.Kagit, son, 0.5f, 1.1f, 8f); Parcacik.Tutam(son, new Color(0.93f, 0.90f, 0.84f), 3, 0.08f, 0.15f, 0.04f, 0.5f); })
                    .Chain(Tween.Position(t, kay, 0.3f, Ease.OutQuad))
                    .Group(Tween.Rotation(t, Quaternion.LookRotation(-d, Vector3.up), 0.3f));
            });
            Tween.Delay(this, 0.75f, k => { if (k.eylemNo == no) k.UzanmaBirak(); });
            Tween.Delay(this, 1.7f, k => { if (k.eylemNo != no) return; k.Hareket("Alkis", 0.15f); k.eylemNo = no; Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.8f, 1.05f, 11f); });
            return 2.8f;
        }

        // ---------------- hediye bitişi ----------------
        /// Çocuk hediyeyi aldı (GidipAl): eşyanın türüne göre ne yapacağı: giyer, yer, televizyonu açar; oyuncakta 0 (kucaklar,
        /// kameraya döner). Süresini döndürür.
        public float HediyeEylemi(SurukleEsya e)
        {
            if (e == null) return 0f;
            switch (e.HediyeTur)
            {
                case SurukleEsya.HediyeTuru.Giyilir: return Giy(e.gameObject);
                case SurukleEsya.HediyeTuru.Yiyecek: return YeElden();
                case SurukleEsya.HediyeTuru.Kumanda: return KumandaAc();
                default: return 0f;
            }
        }
    }
}
