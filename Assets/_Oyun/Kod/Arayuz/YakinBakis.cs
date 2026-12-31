using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// "Yakından bak" (kullanıcı kararı 2026-12-14): etkileşimli bir nesneye kısa dokununca ekran kararır, arkada kutu açılışının
    /// parlayan keçe zemini (dönen ışınlar, parıltı) belirir, ortada nesnenin 3B kopyası küçükten yaylanarak büyür, yavaşça döner;
    /// parmakla çevrilebilir. Altında adı ve ne yapılabildiği (taşınabilir, çevrilebilir, açılabilir, çocuğa verilebilir, takılabilir).
    /// Çözüm söylenmez. Dokunulan nesne çalışabiliyorsa (dolap, vana, düğme) büyük eylem düğmesi: basınca kapanır ve nesne çalışır.
    /// Boş yere dokunmak ya da çarpı kapatır (ters animasyon). Açıkken oyun durur (OyunAkisi zamanı durdurur); hareketler gerçek zamanlı.
    /// 3B kopya: nesnenin çizilen parçaları (ağ + malzeme) ayrı katmanda, dünyadan uzakta küçük bir sahnede; yalnız açıkken çizen
    /// kendi kamerası bir dokuya çizer. Kopya her açılışta kurulur, kapanınca bırakılır (nesneler havuzda).
    /// </summary>
    public class YakinBakis : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        public static YakinBakis Ornek { get; private set; }
        /// Açık mı (dünyaya dokunma bu sürece kapalı).
        public static bool Acik { get; private set; }

        public Image karartma, isin, parilti;
        public RawImage onizleme;
        public TMP_Text adYazi, yardimYazi;
        [Tooltip("Yetenek etiketleri (keçe): simge + yazı")]
        public RectTransform[] etiketler;
        public Image[] etiketSimge;
        public TMP_Text[] etiketYazi;
        public KeceDugme eylem, kapat;
        public TMP_Text eylemYazi;
        public Sprite sTasi, sCevir, sAc, sVer, sTak, sBas, sKilit;
        [Tooltip("Güneş: önizleme ona göre yönlenir (ön yüzü aydınlık)")]
        public Light gunes;

        const int Katman = 9; // "Yakindan" (TagManager); dünya kamerası bu katmanı çizmez
        const float Boy = 1f;  // kopyanın en büyük kenarı (önizleme sahnesi birimi)

        Transform sahne, doner, klonKok; Camera kam; RenderTexture rt;
        readonly List<GameObject> havuz = new();
        readonly List<Mesh> pisirilen = new();
        readonly List<Renderer> parcalar = new();
        // dönen parça (2026-12-15): kurmalı arabanın kurma anahtarı yakından bakışta döner (kurulabildiği görülsün)
        readonly List<Transform> donenParca = new(); Vector3 donenMerkez, donenEksen;
        int kullanilan;
        Quaternion taban; float yaw, pitch, bekle; bool suruklen;
        Action<bool> kapaninca; bool eylemIstendi, kapaniyor;
        Vector2 onizBoy;
        Tween isinTw;
        static MaterialPropertyBlock mpb;

        void Awake()
        {
            Ornek = this; gameObject.SetActive(false);
            if (eylem != null) eylem.tiklandi.AddListener(() => { eylemIstendi = true; Kapat(); });
            if (kapat != null) kapat.tiklandi.AddListener(() => Kapat());
            onizBoy = onizleme.rectTransform.sizeDelta;
        }
        void OnDestroy() { if (Ornek == this) { Ornek = null; Acik = false; } RtBirak(); }

        // ---------------- açılış ----------------
        /// Nesneyi yakından gösterir. dokunulur: aynı nesnenin çalışan parçası (dolap, vana) varsa; eylem düğmesi onu çalıştırır.
        /// bitince(eylemIstendi) kapanış animasyonu bitince çağrılır.
        public void Ac(Component hedef, IDokunulur dokunulur, Action<bool> bitince)
        {
            if (Acik || hedef == null) return;
            Acik = true; kapaniyor = false; eylemIstendi = false; kapaninca = bitince;
            gameObject.SetActive(true); transform.SetAsLastSibling();
            SahneKur();
            RtHazirla();
            KopyaKur(Kok(hedef, dokunulur));
            Bilgi(hedef, dokunulur);
            kam.enabled = true;

            // giriş: karartma, ışınlar, parıltı; nesne küçükten yaylanarak büyür (ease-out-back), hafif dönerek gelir
            Durdur();
            Alfa(karartma, 0f); Tween.Alpha(karartma, 0.9f, 0.25f, useUnscaledTime: true);
            Alfa(isin, 0f); Tween.Alpha(isin, 0.55f, 0.4f, useUnscaledTime: true);
            var ir = isin.rectTransform; ir.localScale = Vector3.one * 0.6f;
            Tween.Scale(ir, Vector3.one, 0.6f, Ease.OutBack, useUnscaledTime: true);
            isinTw = Tween.LocalEulerAngles(ir, Vector3.zero, new Vector3(0, 0, -360), 16f, Ease.Linear, -1, useUnscaledTime: true);
            var pr = parilti.rectTransform; pr.localScale = Vector3.one * 0.3f; Alfa(parilti, 0f);
            Tween.Alpha(parilti, 0.75f, 0.3f, useUnscaledTime: true);
            Tween.Scale(pr, Vector3.one, 0.5f, Ease.OutBack, useUnscaledTime: true);
            var o = onizleme.rectTransform; o.localScale = Vector3.one * 0.15f; Alfa(onizleme, 1f);
            Tween.Scale(o, Vector3.one, 0.5f, Ease.OutBack, useUnscaledTime: true);
            yaw = -50f; pitch = 0f; bekle = 0f; suruklen = false;
            Tween.Custom(this, -50f, 0f, 0.6f, (y, v) => y.yaw = v, Ease.OutCubic, useUnscaledTime: true);
            int i = 0;
            foreach (var t in Ogeler())
            {
                t.localScale = Vector3.zero;
                Tween.Scale(t, Vector3.one, 0.38f, Ease.OutBack, startDelay: 0.15f + i * 0.05f, useUnscaledTime: true);
                i++;
            }
            Ses.Cal(Ses.Tur.Sur, 0.7f, 1.15f); // yumuşak keçe "puf"
            Titresim.Cal(Titresim.Tur.Hafif, 0.7f);
            Dondur();
        }

        IEnumerable<RectTransform> Ogeler()
        {
            yield return adYazi.rectTransform;
            foreach (var e in etiketler) if (e.gameObject.activeSelf) yield return e;
            if (eylem.gameObject.activeSelf) yield return (RectTransform)eylem.transform;
            yield return (RectTransform)kapat.transform;
            yield return yardimYazi.rectTransform;
        }

        /// Kapanır (ters animasyon); hemen: animasyonsuz (mola, uygulama arka plana gitti).
        public void Kapat(bool hemen = false)
        {
            if (!Acik || (kapaniyor && !hemen)) return;
            kapaniyor = true;
            Durdur();
            if (hemen) { Bitir(); return; }
            Ses.Cal(Ses.Tur.Sur, 0.5f, 0.85f);
            Tween.Alpha(karartma, 0f, 0.22f, useUnscaledTime: true);
            Tween.Alpha(isin, 0f, 0.18f, useUnscaledTime: true);
            Tween.Alpha(parilti, 0f, 0.18f, useUnscaledTime: true);
            foreach (var t in Ogeler()) Tween.Scale(t, Vector3.zero, 0.18f, Ease.InBack, useUnscaledTime: true);
            Tween.Scale(onizleme.rectTransform, Vector3.one * 0.15f, 0.24f, Ease.InBack, useUnscaledTime: true)
                .OnComplete(this, y => y.Bitir());
        }

        void Bitir()
        {
            Durdur();
            kam.enabled = false;
            KopyaBirak();
            RtBirak(); // pano kapalıyken MSAA'lı doku bellekte kalmasın (eski cihaz, A3 10)
            gameObject.SetActive(false);
            Acik = false; kapaniyor = false;
            var b = kapaninca; kapaninca = null;
            b?.Invoke(eylemIstendi);
        }

        void Durdur()
        {
            isinTw.Stop(); Tween.StopAll(this);
            Tween.StopAll(karartma); Tween.StopAll(isin); Tween.StopAll(parilti); Tween.StopAll(isin.rectTransform); Tween.StopAll(parilti.rectTransform);
            Tween.StopAll(onizleme.rectTransform);
            foreach (var t in Ogeler()) Tween.StopAll(t);
        }

        // ---------------- bilgi: ad ve yetenekler ----------------
        void Bilgi(Component hedef, IDokunulur d)
        {
            var et = hedef.GetComponentInParent<Etkilesimli>();
            var se = hedef.GetComponentInParent<SurukleEsya>();
            if (se != null) et = se;
            if (d is Etkilesimli de && !string.IsNullOrEmpty(de.kimlik)) et = de; // çekmece, vana: kendi kimliği (taşınır vantilatörün düğmesi kimliksiz: eşyanınki)
            string kimlik = et != null ? et.kimlik : null;
            string model = (se != null ? se.gameObject : hedef.gameObject).name;
            adYazi.text = EsyaBilgisi.Ad(kimlik, model);

            var isi = EsyaBilgisi.Isi(kimlik, d);
            bool acik = d is Acilir a ? a.acik : d is DokunEsya dk && dk.acik;
            bool bitti = d is DokunEsya dk2 && dk2.Bitti;
            var kilit = d is Component dc ? dc.GetComponent<Kilit>() : null;
            int n = 0;
            if (se != null) Etiket(ref n, sTasi, Dil.T("yakin.tasinabilir", "Taşınabilir"));
            switch (isi)
            {
                case EsyaBilgisi.Is.Ac: Etiket(ref n, sAc, Dil.T("yakin.acilabilir", "Açılabilir")); break;
                case EsyaBilgisi.Is.Cevir: Etiket(ref n, sCevir, Dil.T("yakin.cevrilebilir", "Çevrilebilir")); break;
                case EsyaBilgisi.Is.Bas: Etiket(ref n, sBas, Dil.T("yakin.basilabilir", "Basılabilir")); break;
                case EsyaBilgisi.Is.Kullan: Etiket(ref n, sBas, Dil.T("yakin.kullanilabilir", "Kullanılabilir")); break;
                case EsyaBilgisi.Is.Bak: Etiket(ref n, sAc, Dil.T("yakin.bakilabilir", "Bakılabilir")); break;
            }
            if (se != null && !se.kirilgan) Etiket(ref n, sVer, Dil.T("yakin.verilebilir", "Çocuğa verilebilir"));
            if (se != null && Takilir(se.kimlik)) Etiket(ref n, sTak, Dil.T("yakin.takilabilir", "Takılabilir"));
            if (kilit != null && kilit.kapali && !acik) Etiket(ref n, sKilit, Dil.T("yakin.kilitli", "Kilitli"));
            for (int i = n; i < etiketler.Length; i++) etiketler[i].gameObject.SetActive(false);
            EtiketleriDiz(n);

            bool eylemVar = d != null && !bitti;
            eylem.gameObject.SetActive(eylemVar);
            if (eylemVar) eylemYazi.text = EsyaBilgisi.EylemYazisi(isi, acik);
            yardimYazi.text = Dil.T("yakin.yardim", "Çevirmek için kaydır, kapatmak için dokun");
        }

        /// Bu seviyede eşyayı "takan" bir yer var mı (pil yuvası, kilit deliği, musluk mili): kabulü yalnız belirli eşyalar olan kalıcı/duvar yuvası.
        static bool Takilir(string kimlik)
        {
            if (string.IsNullOrEmpty(kimlik)) return false;
            foreach (var y in Yuva.Hepsi)
                if (y != null && !y.serbest && (y.duvar || y.kalici || y.verBalonu) && y.kabul != null && y.kabul.Length > 0
                    && Array.IndexOf(y.kabul, kimlik) >= 0) return true;
            return false;
        }

        void Etiket(ref int n, Sprite s, string yazi)
        {
            if (n >= etiketler.Length) return;
            etiketler[n].gameObject.SetActive(true);
            etiketSimge[n].sprite = s;
            etiketYazi[n].text = yazi;
            n++;
        }

        /// Etiketler satır satır, ortalı dizilir; her etiket yazısına göre genişler (taşmaz), satır en çok 960 birim.
        void EtiketleriDiz(int n)
        {
            const float SatirGenis = 960f, Bosluk = 22f, Yuk = 84f, SatirAra = 18f, Ic = 92f, Sag = 34f, EnGenis = 900f;
            var gen = new float[n];
            for (int i = 0; i < n; i++)
            {
                var y = etiketYazi[i];
                y.enableAutoSizing = false; y.fontSize = 40;
                float w = y.GetPreferredValues(y.text, 2000f, 60f).x;
                gen[i] = Mathf.Min(EnGenis, Ic + w + Sag);
                y.enableAutoSizing = true; y.fontSizeMax = 40; y.fontSizeMin = 26;
                y.rectTransform.sizeDelta = new Vector2(gen[i] - Ic - Sag + 4f, 64f);
                y.rectTransform.anchoredPosition = new Vector2((Ic - Sag) * 0.5f, 2f);
                etiketSimge[i].rectTransform.anchoredPosition = new Vector2(-gen[i] * 0.5f + 52f, 0f);
                etiketler[i].sizeDelta = new Vector2(gen[i], Yuk);
            }
            // satırlara böl
            float ustY = etiketler.Length > 0 ? etiketlerUst : 0f;
            int bas = 0, satir = 0;
            while (bas < n)
            {
                float top = gen[bas]; int son = bas + 1;
                while (son < n && top + Bosluk + gen[son] <= SatirGenis) { top += Bosluk + gen[son]; son++; }
                float x = -top * 0.5f;
                for (int i = bas; i < son; i++)
                {
                    etiketler[i].anchoredPosition = new Vector2(x + gen[i] * 0.5f, ustY - satir * (Yuk + SatirAra));
                    x += gen[i] + Bosluk;
                }
                bas = son; satir++;
            }
            // eylem düğmesi etiketlerin altında
            if (eylem != null)
            {
                var er = (RectTransform)eylem.transform;
                er.anchoredPosition = new Vector2(0f, ustY - Mathf.Max(1, satir) * (Yuk + SatirAra) - 70f);
            }
        }
        [Tooltip("İlk etiket satırının yeri (y)")]
        public float etiketlerUst = -420f;

        // ---------------- 3B kopya ----------------
        void SahneKur()
        {
            if (sahne != null) return;
            sahne = new GameObject("YakinBakisSahnesi").transform;
            sahne.position = new Vector3(0f, -400f, 0f);
            doner = new GameObject("Doner").transform; doner.SetParent(sahne, false);
            klonKok = new GameObject("Kopya").transform; klonKok.SetParent(doner, false);
            kam = new GameObject("YakinKamera").AddComponent<Camera>(); kam.transform.SetParent(sahne, false);
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0, 0, 0, 0);
            kam.cullingMask = 1 << Katman; kam.fieldOfView = 24f; kam.nearClipPlane = 0.05f; kam.farClipPlane = 30f;
            kam.allowHDR = false; kam.allowMSAA = true; kam.enabled = false;
            var ek = kam.GetUniversalAdditionalCameraData();
            ek.renderPostProcessing = false; ek.renderShadows = false; ek.antialiasing = AntialiasingMode.None;
            ek.requiresColorOption = CameraOverrideOption.Off; ek.requiresDepthOption = CameraOverrideOption.Off;
            var ana = Camera.main; if (ana != null) ana.cullingMask &= ~(1 << Katman);
        }

        /// Önizleme dokusu yalnız pano açıkken yaşar (eski cihaz analizi 2026-12-22: 1024² 4x MSAA + derinlik ~36 MB oturum boyu kalıyordu).
        /// Boy: Düşük 640, öbürleri 1024; MSAA: Yüksek 4x, Orta ve Düşük 2x.
        void RtHazirla()
        {
            if (rt != null) return;
            int boy = Performans.Dusuk ? 640 : 1024;
            rt = new RenderTexture(boy, boy, 24, RenderTextureFormat.ARGB32) { name = "YakinBakis", antiAliasing = Performans.Seviye == Performans.Kademe.Yuksek ? 4 : 2 };
            rt.Create();
            kam.targetTexture = rt; onizleme.texture = rt;
        }

        void RtBirak()
        {
            if (rt == null) return;
            if (kam != null) kam.targetTexture = null;
            if (onizleme != null && onizleme.texture == rt) onizleme.texture = null;
            rt.Release(); Destroy(rt); rt = null;
        }

        /// Çekmece/kapak tek başına yassı bir tahta görünür: bağlı olduğu mobilya (dolap, sehpa) gösterilir; oda gibi büyük bir ata değil.
        static Transform Kok(Component hedef, IDokunulur d)
        {
            var t = hedef.transform;
            if (!(d is Acilir) || t.parent == null) return t;
            var u = t.parent;
            if (u.GetComponentInParent<SurukleEsya>() != null) return t;
            bool ilk = true; var b = new Bounds();
            foreach (var r in u.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r.GetComponentInParent<SurukleEsya>() != null) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            return !ilk && Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) < 2.4f ? u : t;
        }

        /// Nesnenin görünen parçalarını (çekmecedeki başka eşyalar hariç) kopyalar; ortalar, ölçekler, kameraya göre yönler.
        void KopyaKur(Transform kok)
        {
            KopyaBirak();
            mpb ??= new MaterialPropertyBlock();
            klonKok.localPosition = Vector3.zero; klonKok.localRotation = Quaternion.identity; klonKok.localScale = Vector3.one;
            var tersM = kok.worldToLocalMatrix;
            bool ilk = true; var sinir = new Bounds();
            donenParca.Clear();
            var donenKok = kok.TryGetComponent<KurmaliAraba>(out var ka) ? ka.anahtar : null;
            if (donenKok != null) { donenMerkez = tersM.MultiplyPoint3x4(donenKok.position); donenEksen = tersM.MultiplyVector(donenKok.forward).normalized; }
            // mobil test 2 (2026-12-21, Seviye 9): takılı parça (kalıcı yuvaya oturmuş eşya: musluğa takılan vana) nesnenin parçasıdır,
            // kopyada görünür; eskiden "çekmecedeki eşya" sayılıp atlanıyor, yakın görünüm vanasız musluk gösteriyordu.
            parcalar.Clear(); parcalar.AddRange(kok.GetComponentsInChildren<Renderer>());
            foreach (var y in kok.GetComponentsInChildren<Yuva>())
                if (y.kalici && y.dolu != null && !y.dolu.transform.IsChildOf(kok)) parcalar.AddRange(y.dolu.GetComponentsInChildren<Renderer>());
            foreach (var r in parcalar)
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy || r.isPartOfStaticBatch) continue;
                if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;
                var ic = r.GetComponentInParent<SurukleEsya>();
                bool takili = ic != null && ic.Bulundugu != null && ic.Bulundugu.kalici && ic.Bulundugu.transform.IsChildOf(kok);
                if (ic != null && ic.transform != kok && ic.transform.IsChildOf(kok) && !takili) continue; // çekmecedeki eşya: o ayrı bir nesne
                Mesh m;
                if (r is SkinnedMeshRenderer smr) { m = new Mesh(); smr.BakeMesh(m, true); pisirilen.Add(m); }
                else { var mf = r.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null) continue; m = mf.sharedMesh; }
                var g = Parca_();
                var mfk = g.GetComponent<MeshFilter>(); var mrk = g.GetComponent<MeshRenderer>();
                mfk.sharedMesh = m;
                var asil = Saydamlastirici.AsilMalzeme(r);
                if (asil != null) { mrk.sharedMaterial = asil; mrk.SetPropertyBlock(null); }
                else
                {
                    mrk.sharedMaterials = r.sharedMaterials;
                    if (r.HasPropertyBlock()) { r.GetPropertyBlock(mpb); mrk.SetPropertyBlock(mpb); } else mrk.SetPropertyBlock(null);
                }
                var yerel = tersM * r.transform.localToWorldMatrix;
                if (r is SkinnedMeshRenderer) yerel = tersM * Matrix4x4.TRS(r.transform.position, r.transform.rotation, Vector3.one);
                var t = g.transform;
                t.localPosition = yerel.GetColumn(3); t.localRotation = yerel.rotation; t.localScale = yerel.lossyScale;
                if (donenKok != null && r.transform.IsChildOf(donenKok)) donenParca.Add(t);
                // sınır (kökün yerel uzayında)
                var lb = m.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var p = yerel.MultiplyPoint3x4(lb.center + Vector3.Scale(lb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                    if (ilk) { sinir = new Bounds(p, Vector3.zero); ilk = false; } else sinir.Encapsulate(p);
                }
            }
            if (ilk) sinir = new Bounds(Vector3.zero, Vector3.one * 0.1f);
            // kök ölçeği kopyaya; sınır dünya ölçüsüne
            var olcek = kok.lossyScale;
            klonKok.localScale = olcek;
            var boyut = Vector3.Scale(sinir.size, olcek);
            float enBuyuk = Mathf.Max(0.02f, Mathf.Max(boyut.x, Mathf.Max(boyut.y, boyut.z)));
            float s = Boy / enBuyuk;
            klonKok.localRotation = kok.rotation;
            klonKok.localPosition = -(kok.rotation * Vector3.Scale(sinir.center, olcek));
            doner.localScale = Vector3.one * s;
            doner.localPosition = Vector3.zero;

            // önizleme kamerası güneşle aynı yöne bakar (ön yüz aydınlık), biraz yandan ve yukarıdan
            float gunesYaw = gunes != null ? gunes.transform.eulerAngles.y : 0f;
            var kamYon = Quaternion.Euler(22f, gunesYaw + 24f, 0f);
            float yaricap = 0.5f * s * Mathf.Sqrt(boyut.x * boyut.x + boyut.y * boyut.y + boyut.z * boyut.z);
            float uzak = yaricap / Mathf.Sin(kam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.02f;
            kam.transform.SetPositionAndRotation(doner.position - kamYon * Vector3.forward * uzak, kamYon);
            kam.nearClipPlane = Mathf.Max(0.02f, uzak - yaricap * 1.5f); kam.farClipPlane = uzak + yaricap * 2f + 1f;
            // nesne, oyuncunun dünyada gördüğü yanıyla gelir: dünya kamerasının yatay bakışı önizleme kamerasınınkine çevrilir
            var ana = Camera.main;
            var dunyaYon = ana != null ? ana.transform.forward : Vector3.forward; dunyaYon.y = 0f;
            var onYon = kamYon * Vector3.forward; onYon.y = 0f;
            taban = dunyaYon.sqrMagnitude > 0.0001f && onYon.sqrMagnitude > 0.0001f ? Quaternion.FromToRotation(dunyaYon.normalized, onYon.normalized) : Quaternion.identity;
            // FromToRotation yatay iki yönde saf yaw verir; ters yönde (180°) eksen bozulabilir: yaw'a çevrilir
            taban = Quaternion.Euler(0f, taban.eulerAngles.y, 0f);
        }

        GameObject Parca_()
        {
            GameObject g;
            if (kullanilan < havuz.Count) g = havuz[kullanilan];
            else
            {
                g = new GameObject("KopyaParca", typeof(MeshFilter), typeof(MeshRenderer)) { layer = Katman };
                var mr = g.GetComponent<MeshRenderer>();
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
                havuz.Add(g);
            }
            kullanilan++;
            g.transform.SetParent(klonKok, false);
            g.SetActive(true);
            return g;
        }

        void KopyaBirak()
        {
            for (int i = 0; i < kullanilan; i++) { havuz[i].SetActive(false); havuz[i].GetComponent<MeshFilter>().sharedMesh = null; }
            kullanilan = 0; donenParca.Clear();
            foreach (var m in pisirilen) if (m != null) Destroy(m);
            pisirilen.Clear();
        }

        // ---------------- döndürme ----------------
        void Update()
        {
            if (!Acik || kapaniyor) return;
            float dt = Time.unscaledDeltaTime;
            if (donenParca.Count > 0)
            {
                var q = Quaternion.AngleAxis(150f * dt, donenEksen);
                foreach (var t in donenParca) { t.localPosition = donenMerkez + q * (t.localPosition - donenMerkez); t.localRotation = q * t.localRotation; }
            }
            if (!suruklen)
            {
                if (bekle > 0f) bekle -= dt;
                else yaw += 20f * dt;                                   // kendiliğinden yavaşça döner
                pitch = Mathf.MoveTowards(pitch, 0f, (bekle > 0f ? 0f : 25f) * dt); // bırakınca yavaşça düzelir
            }
            Dondur();
        }

        void Dondur()
        {
            if (doner == null || kam == null) return;
            doner.rotation = Quaternion.AngleAxis(pitch, kam.transform.right) * Quaternion.AngleAxis(yaw, Vector3.up) * taban;
        }

        public void OnBeginDrag(PointerEventData e) { if (Acik && !kapaniyor) { suruklen = true; Tween.StopAll(this); } }

        public void OnDrag(PointerEventData e)
        {
            if (!suruklen) return;
            var tuval = transform as RectTransform; float olcek = tuval != null && tuval.rect.width > 1f ? 1080f / Screen.width : 1f;
            yaw -= e.delta.x * olcek * 0.35f;
            pitch = Mathf.Clamp(pitch + e.delta.y * olcek * 0.25f, -60f, 60f);
        }

        public void OnEndDrag(PointerEventData e) { suruklen = false; bekle = 1.5f; }

        public void OnPointerClick(PointerEventData e)
        {
            if (!Acik || kapaniyor || suruklen || e.dragging) return;
            Kapat();
        }

        static void Alfa(Graphic g, float a) { var c = g.color; c.a = a; g.color = c; }
    }
}
