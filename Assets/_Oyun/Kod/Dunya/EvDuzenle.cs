using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev Düzenle mekaniği (Tasarim/Meta_Ev_Plani.md faz 3; görünüm sonra yeniden tasarlanacak, bu sınıf yalnız mekanik):
    /// - Odadaki eşyaya bas-sürükle: eşya parmağın altında görünmez ızgaraya oturur. Yüzey parmağın altına göre seçilir:
    ///   üstüne konabilen eşyanın tepesi (Ust) → duvar (Duvar; arka ya da sol) → zemin (Zemin), eşyanın izin verdiği sırayla.
    /// - Geçerlilik: zemin izi oda şeklinin içinde ve boş; duvar izi duvarın içinde; hiçbir eşyanın kutusu bir başkasına girmez
    ///   (iç içe geçme yok). Altındaki iz plakası yeşil/kırmızı; geçersiz yerde bırakılırsa eşya eski yerine döner.
    /// - Döndür: seçili eşya 90° döner (duvarda arka ↔ sol duvar).
    /// - Uzun bas (kıpırdamadan 0,6 sn): eşya envantere geri gider (bedava).
    /// - Bırakınca pıt diye oturur: yaylanma, ses, titreşim. Kayıt Ev.Koy ile.
    /// Kamera ve arayüz bu sınıfın dışında; olaylarla haber verir.
    /// </summary>
    public class EvDuzenle : MonoBehaviour
    {
        public EvOda oda; public Camera kam;
        public bool Mesgul => tasinan != null || basili;

        /// Seçim değişti (null: seçim yok). Arayüz döndür düğmesini buna göre gösterir.
        public event Action<string> Secildi;
        /// Eşya envantere döndü ya da konuldu: katalog yenilenir.
        public event Action Degisti;

        string secili; // son dokunulan/konulan eşya (döndür düğmesi buna uygulanır)
        public string Secili => secili;

        // sürükleme durumu
        string tasinan; Transform tasT; Ev.Yer eski; bool eskiKonuldu;
        int cx, cy, cyon; EvYuzey cyuz; float ch; bool gecerli;
        bool basili; float basZaman; Vector2 basYer; bool kipirdadi;
        Transform plaka; Kutu3B plakaK;
        const float UzunBas = 0.6f, KipirEsik = 18f;
        static readonly Color Yesil = new(0.45f, 0.80f, 0.45f, 1f), Kirmizi = new(0.90f, 0.35f, 0.30f, 1f);

        void Update()
        {
            var p = Pointer.current; if (p == null || oda == null || kam == null) return;
            var yer = p.position.ReadValue();
            if (p.press.wasPressedThisFrame)
            {
                var k = ArayuzUstunde(yer) ? null : EsyaAltinda(yer);
                if (k != null) { basili = true; basZaman = Time.unscaledTime; basYer = yer; kipirdadi = false; Sec(k); }
            }
            if (!basili) return;
            if (p.press.isPressed)
            {
                if (!kipirdadi && (yer - basYer).sqrMagnitude > KipirEsik * KipirEsik) { kipirdadi = true; TasimaBasla(secili); }
                if (tasinan != null) Surukle(yer);
                else if (!kipirdadi && Time.unscaledTime - basZaman > UzunBas) { basili = false; EnvantereAl(secili); }
                return;
            }
            basili = false;
            if (tasinan != null) Birak();
        }

        static readonly System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> arayuzSonuc = new();
        /// Ekran noktası bir arayüz öğesinin üstünde mi (dokunuş arayüze gidiyorsa dünyaya gitmez).
        public static bool ArayuzUstunde(Vector2 ekran)
        {
            var es = UnityEngine.EventSystems.EventSystem.current; if (es == null) return false;
            arayuzSonuc.Clear(); es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = ekran }, arayuzSonuc);
            return arayuzSonuc.Count > 0;
        }

        // ---------------- dışarıdan ----------------
        public void Sec(string kimlik)
        {
            secili = kimlik; Secildi?.Invoke(kimlik);
            if (kimlik != null && oda.nesneler.TryGetValue(kimlik, out var g) && g != null)
                Tween.PunchScale(g.transform, Vector3.one * 0.08f, 0.25f, 6, useUnscaledTime: true);
        }

        /// Katalogdan: alınmış (envanterdeki) eşyayı odadaki ilk uygun yere koyar ve seçer. Yer yoksa false.
        public bool Yerlestir(string kimlik)
        {
            var e = oda.Esya(kimlik); var k = Ev.Bul(oda.Oda, kimlik); if (e == null || k == null) return false;
            if (k.konuldu) { Sec(kimlik); return true; }
            // görüntü önce (gizli) kurulur: gerçek sınırı bilinmeden yer aranamaz
            if (!oda.nesneler.TryGetValue(kimlik, out var g0) || g0 == null) { g0 = oda.Gorsel(e); oda.nesneler[kimlik] = g0; }
            g0.SetActive(false);
            if (!IlkUygunYer(e, out int x, out int y, out int yon, out EvYuzey yz, out float h)) { oda.EsyaSil(kimlik); return false; }
            Ev.Koy(oda.Oda, kimlik, x, y, yon, yz, h);
            var g = oda.EsyaKur(Ev.Bul(oda.Oda, kimlik));
            if (g != null) { g.SetActive(true); Oturt(g.transform); }
            Sec(kimlik); Degisti?.Invoke();
            return true;
        }

        public void Dondur()
        {
            var k = secili != null ? Ev.Bul(oda.Oda, secili) : null; var e = secili != null ? oda.Esya(secili) : null;
            if (k == null || e == null || !k.konuldu) return;
            var yz = (EvYuzey)k.yuzey;
            int yon = yz == EvYuzey.Duvar ? (k.yon + 1) % 2 : (k.yon + 1) % 4;
            // aynı köşe noktasında dene; olmazsa en yakın uygun hücre
            if (!Uygun(e, k.x, k.y, yon, yz, out float h, secili) && !(yz == EvYuzey.Zemin && YakinUygun(e, yon, ref k.x, ref k.y, out h)))
            { Ses.Cal(Ses.Tur.Tik, 0.4f, 0.6f); if (oda.nesneler.TryGetValue(secili, out var g0)) Tween.ShakeLocalPosition(g0.transform, Vector3.right * 0.04f, 0.25f, useUnscaledTime: true); return; }
            Ev.Koy(oda.Oda, secili, k.x, k.y, yon, yz, yz == EvYuzey.Ust ? h : 0f);
            var g = oda.EsyaKur(Ev.Bul(oda.Oda, secili)); if (g != null) Oturt(g.transform);
        }

        public void EnvantereAl(string kimlik)
        {
            if (kimlik == null) return;
            // üstündeki eşyalar da envantere döner (havada kalmasın)
            if (oda.nesneler.TryGetValue(kimlik, out var g) && g != null)
            {
                var b = KutuYerel(kimlik);
                foreach (var y in Ev.Esyalar(oda.Oda))
                    if (y.konuldu && y.e != kimlik && y.yuzey == (int)EvYuzey.Ust && Ustunde(KutuYerel(y.e), b)) { Ev.Kaldir(oda.Oda, y.e); oda.EsyaSil(y.e); }
            }
            Ev.Kaldir(oda.Oda, kimlik); oda.EsyaSil(kimlik);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 0.8f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            if (secili == kimlik) { secili = null; Secildi?.Invoke(null); }
            Degisti?.Invoke();
        }

        // ---------------- sürükleme ----------------
        void TasimaBasla(string kimlik)
        {
            if (kimlik == null || !oda.nesneler.TryGetValue(kimlik, out var g) || g == null) return;
            var k = Ev.Bul(oda.Oda, kimlik); if (k == null) return;
            tasinan = kimlik; tasT = g.transform; eskiKonuldu = k.konuldu;
            eski = new Ev.Yer { e = k.e, konuldu = k.konuldu, x = k.x, y = k.y, yon = k.yon, yuzey = k.yuzey, h = k.h };
            cx = k.x; cy = k.y; cyon = k.yon; cyuz = (EvYuzey)k.yuzey; ch = k.h; gecerli = true;
            PlakaKur();
            Ses.Cal(Ses.Tur.Tik, 0.4f, 1.2f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
        }

        void Surukle(Vector2 ekran)
        {
            var e = oda.Esya(tasinan); if (e == null) return;
            var isin = kam.ScreenPointToRay(ekran);
            var yerel = new Ray(oda.transform.InverseTransformPoint(isin.origin), oda.transform.InverseTransformDirection(isin.direction));
            bool bulundu = false;
            // 1) üstüne konabilen eşyanın tepesi
            if ((e.yuzey & EvYuzey.Ust) != 0)
                foreach (var y in Ev.Esyalar(oda.Oda))
                {
                    if (!y.konuldu || y.e == tasinan) continue; var ev = oda.Esya(y.e); if (ev == null || !ev.ustuneKonur) continue;
                    var b = KutuYerel(y.e);
                    if (!new Plane(Vector3.up, new Vector3(0f, b.max.y, 0f)).Raycast(yerel, out float t)) continue;
                    var n = yerel.GetPoint(t);
                    if (n.x < b.min.x || n.x > b.max.x || n.z < b.min.z || n.z > b.max.z) continue;
                    var iz = EvOda.Iz(e, cyon, EvYuzey.Zemin);
                    cx = Mathf.RoundToInt(n.x / EvOda.H - iz.x * 0.5f); cy = Mathf.RoundToInt(n.z / EvOda.H - iz.y * 0.5f);
                    cyuz = EvYuzey.Ust; if (cyon > 3) cyon = 0; bulundu = true; break;
                }
            // 2) duvar (arka: z = Derin, sol: x = 0); parmak yerden yüksekte duvara değiyorsa
            if (!bulundu && (e.yuzey & EvYuzey.Duvar) != 0)
            {
                if (new Plane(Vector3.back, new Vector3(0f, 0f, oda.Derin)).Raycast(yerel, out float ta))
                {
                    var n = yerel.GetPoint(ta);
                    if (n.x >= 0f && n.x <= oda.En && n.y > 0.15f && n.y < oda.Yuksek)
                    { cyuz = EvYuzey.Duvar; cyon = 0; cx = Mathf.RoundToInt(n.x / EvOda.H - e.iz.x * 0.5f); cy = Mathf.RoundToInt(n.y / EvOda.H - e.iz.y * 0.5f); bulundu = true; }
                }
                if (!bulundu && new Plane(Vector3.right, Vector3.zero).Raycast(yerel, out float tl))
                {
                    var n = yerel.GetPoint(tl);
                    if (n.z >= 0f && n.z <= oda.Derin && n.y > 0.15f && n.y < oda.Yuksek)
                    { cyuz = EvYuzey.Duvar; cyon = 1; cx = Mathf.RoundToInt((oda.Derin - n.z) / EvOda.H - e.iz.x * 0.5f); cy = Mathf.RoundToInt(n.y / EvOda.H - e.iz.y * 0.5f); bulundu = true; }
                }
            }
            // 3) zemin
            if (!bulundu && (e.yuzey & EvYuzey.Zemin) != 0 && new Plane(Vector3.up, Vector3.zero).Raycast(yerel, out float tz))
            {
                var n = yerel.GetPoint(tz); if (cyuz == EvYuzey.Duvar) cyon = 0;
                var iz = EvOda.Iz(e, cyon, EvYuzey.Zemin);
                cx = Mathf.RoundToInt(n.x / EvOda.H - iz.x * 0.5f); cy = Mathf.RoundToInt(n.z / EvOda.H - iz.y * 0.5f);
                cyuz = EvYuzey.Zemin; bulundu = true;
            }
            if (!bulundu) return;
            gecerli = Uygun(e, cx, cy, cyon, cyuz, out ch, tasinan);
            oda.Yerlestir(tasT, e, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
            tasT.localPosition += Vector3.up * 0.12f; // taşınırken hafif havada
            PlakaGuncelle(e);
        }

        void Birak()
        {
            var e = oda.Esya(tasinan); var kim = tasinan;
            if (plaka != null) { Destroy(plaka.gameObject); plaka = null; }
            if (gecerli && e != null)
            {
                Ev.Koy(oda.Oda, kim, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
                var g = oda.EsyaKur(Ev.Bul(oda.Oda, kim)); if (g != null) Oturt(g.transform);
            }
            else
            {
                if (eskiKonuldu) { oda.EsyaKur(eski); }
                else oda.EsyaSil(kim);
                Ses.Cal(Ses.Tur.Tik, 0.4f, 0.6f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
            }
            tasinan = null; tasT = null; Degisti?.Invoke();
        }

        /// Pıt diye oturma: yaylanma + ses + titreşim.
        void Oturt(Transform t)
        {
            Tween.PunchScale(t, new Vector3(0.12f, -0.12f, 0.12f), 0.3f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Zipla, 0.45f, 1.15f); Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
        }

        // ---------------- geçerlilik ----------------
        /// Aday yer uygun mu (h: Ust yüzeyinde ev sahibinin tepe yüksekliği).
        public bool Uygun(EvEsyasi e, int x, int y, int yon, EvYuzey yz, out float h, string haric)
        {
            h = 0f;
            var o = oda.Oda;
            if (yz == EvYuzey.Zemin)
            {
                var iz = EvOda.Iz(e, yon, yz); var d = oda.ZeminDolu(haric);
                for (int i = x; i < x + iz.x; i++) for (int j = y; j < y + iz.y; j++)
                    if (i < 0 || j < 0 || i >= o.boyut.x || j >= o.boyut.y || d[i, j]) return false;
            }
            else if (yz == EvYuzey.Duvar)
            {
                int uz = yon == 0 ? o.boyut.x : o.boyut.y;
                if (x < 0 || y < 1 || x + e.iz.x > uz || y + e.iz.y > o.duvarYukseklik) return false;
                for (int i = x; i < x + e.iz.x; i++) // duvarın arkasında oda zemini olmalı (oda şekli)
                    if (yon == 0 ? !o.Hucre(i, o.boyut.y - 1) : !o.Hucre(0, o.boyut.y - 1 - i)) return false;
            }
            else // Ust: iz tamamen bir ev sahibi eşyanın tepesinde
            {
                var iz = EvOda.Iz(e, yon, EvYuzey.Zemin);
                var aday = new Rect(x * EvOda.H, y * EvOda.H, iz.x * EvOda.H, iz.y * EvOda.H);
                bool oldu = false;
                foreach (var k in Ev.Esyalar(o))
                {
                    if (!k.konuldu || k.e == haric) continue; var ev = oda.Esya(k.e); if (ev == null || !ev.ustuneKonur) continue;
                    var b = KutuYerel(k.e);
                    if (aday.xMin >= b.min.x - 0.02f && aday.xMax <= b.max.x + 0.02f && aday.yMin >= b.min.z - 0.02f && aday.yMax <= b.max.z + 0.02f)
                    { h = b.max.y; oldu = true; break; }
                }
                if (!oldu) return false;
            }
            // kutu çakışması: adayın kutusu başka hiçbir eşyanınkine girmez
            var ak = AdayKutu(e, x, y, yon, yz, h);
            foreach (var k in Ev.Esyalar(o))
            {
                if (!k.konuldu || k.e == haric || k.e == e.kimlik) continue;
                var b = KutuYerel(k.e); if (b.size == Vector3.zero) continue;
                b.Expand(-0.03f);
                if (b.Intersects(ak)) return false;
            }
            return true;
        }

        bool IlkUygunYer(EvEsyasi e, out int x, out int y, out int yon, out EvYuzey yz, out float h)
        {
            var o = oda.Oda; x = y = yon = 0; h = 0f; yz = EvYuzey.Zemin;
            if ((e.yuzey & EvYuzey.Zemin) != 0)
            {
                x = o.boyut.x / 2; y = o.boyut.y / 2;
                if (YakinUygun(e, 0, ref x, ref y, out h)) { yz = EvYuzey.Zemin; return true; }
            }
            if ((e.yuzey & EvYuzey.Duvar) != 0)
                for (int w = 0; w < 2; w++)
                    for (int yy = 4; yy < o.duvarYukseklik; yy++)
                        for (int xx = 0; xx < (w == 0 ? o.boyut.x : o.boyut.y); xx++)
                            if (Uygun(e, xx, yy, w, EvYuzey.Duvar, out h, null)) { x = xx; y = yy; yon = w; yz = EvYuzey.Duvar; return true; }
            if ((e.yuzey & EvYuzey.Ust) != 0)
                for (int xx = 0; xx < o.boyut.x; xx++)
                    for (int yy = 0; yy < o.boyut.y; yy++)
                        if (Uygun(e, xx, yy, 0, EvYuzey.Ust, out h, null)) { x = xx; y = yy; yz = EvYuzey.Ust; return true; }
            return false;
        }

        /// Zeminde (x, y)'ye en yakın uygun hücre.
        bool YakinUygun(EvEsyasi e, int yon, ref int x, ref int y, out float h)
        {
            h = 0f; var o = oda.Oda; int enX = -1, enY = -1; float enU = float.MaxValue;
            for (int i = 0; i < o.boyut.x; i++)
                for (int j = 0; j < o.boyut.y; j++)
                {
                    float u = (i - x) * (i - x) + (j - y) * (j - y); if (u >= enU) continue;
                    if (Uygun(e, i, j, yon, EvYuzey.Zemin, out _, e.kimlik)) { enU = u; enX = i; enY = j; }
                }
            if (enX < 0) return false;
            x = enX; y = enY; return true;
        }

        // ---------------- kutular (oda yerelinde) ----------------
        Bounds KutuYerel(string kimlik)
        {
            if (!oda.nesneler.TryGetValue(kimlik, out var g) || g == null) return new Bounds();
            var b = oda.Sinir(kimlik); var t = g.transform;
            // sınır sarmalayıcıya göre (dönmemiş); 90° katlarında dönünce en/derin yer değiştirir
            var boy = t.localRotation * b.size; boy = new Vector3(Mathf.Abs(boy.x), Mathf.Abs(boy.y), Mathf.Abs(boy.z));
            return new Bounds(t.localPosition + t.localRotation * b.center, boy);
        }

        Bounds AdayKutu(EvEsyasi e, int x, int y, int yon, EvYuzey yz, float h)
        {
            var b = oda.Sinir(e.kimlik);
            var gecici = new GameObject().transform; gecici.SetParent(oda.transform, false);
            oda.Yerlestir(gecici, e, x, y, yon, yz, yz == EvYuzey.Ust ? h : 0f);
            var boy = gecici.localRotation * b.size; boy = new Vector3(Mathf.Abs(boy.x), Mathf.Abs(boy.y), Mathf.Abs(boy.z));
            var sonuc = new Bounds(gecici.localPosition + gecici.localRotation * b.center, boy);
            DestroyImmediate(gecici.gameObject);
            sonuc.Expand(-0.03f); return sonuc;
        }

        static bool Ustunde(Bounds ust, Bounds alt) =>
            Mathf.Abs(ust.min.y - alt.max.y) < 0.05f && ust.center.x > alt.min.x && ust.center.x < alt.max.x && ust.center.z > alt.min.z && ust.center.z < alt.max.z;

        /// Parmağın altındaki (en yakın) konulmuş eşya.
        string EsyaAltinda(Vector2 ekran)
        {
            var isin = kam.ScreenPointToRay(ekran);
            var yerel = new Ray(oda.transform.InverseTransformPoint(isin.origin), oda.transform.InverseTransformDirection(isin.direction));
            string en = null; float enT = float.MaxValue;
            foreach (var y in Ev.Esyalar(oda.Oda))
            {
                if (!y.konuldu) continue; var b = KutuYerel(y.e); if (b.size == Vector3.zero) continue;
                if (b.IntersectRay(yerel, out float t) && t < enT) { enT = t; en = y.e; }
            }
            return en;
        }

        // ---------------- iz plakası ----------------
        void PlakaKur()
        {
            var g = new GameObject("IzPlakasi", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(oda.transform, false);
            plakaK = g.AddComponent<Kutu3B>(); plakaK.boyut = new Vector3(EvOda.H, 0.02f, EvOda.H); plakaK.kose = 0.01f; plakaK.malzeme = Kutu3B.Malzeme.Duz; plakaK.renk = Yesil;
            g.SetActive(true); plaka = g.transform;
        }

        void PlakaGuncelle(EvEsyasi e)
        {
            if (plaka == null) return;
            var b = AdayKutu(e, cx, cy, cyon, cyuz, ch);
            bool duvar = cyuz == EvYuzey.Duvar;
            plaka.localPosition = duvar ? b.center + (cyon == 0 ? new Vector3(0f, 0f, b.extents.z) : new Vector3(-b.extents.x, 0f, 0f))
                                        : new Vector3(b.center.x, b.min.y + 0.015f, b.center.z);
            var boy = duvar ? (cyon == 0 ? new Vector3(b.size.x + 0.06f, b.size.y + 0.06f, 0.02f) : new Vector3(0.02f, b.size.y + 0.06f, b.size.z + 0.06f))
                            : new Vector3(b.size.x + 0.06f, 0.02f, b.size.z + 0.06f);
            var renk = gecerli ? Yesil : Kirmizi;
            if (plakaK.boyut != boy || plakaK.renk != renk) { plakaK.boyut = boy; plakaK.renk = renk; plakaK.enabled = false; plakaK.enabled = true; }
        }

        void OnDestroy() { if (plaka != null) Destroy(plaka.gameObject); }
    }
}
