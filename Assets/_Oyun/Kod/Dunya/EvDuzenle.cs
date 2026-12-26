using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev Düzenle mekaniği (Tasarim/Meta_Ev_Plani.md, tur 9 · A "önce dene, sonra al"). Bir seferde tek eşya "oturumda":
    /// - Katalogdan seçilen eşya odada ilk uygun yere yarı saydam önizlenir (alınmamışsa); odadaki eşyaya dokunmak onu seçer.
    ///   İlk yer: dolap/raf/yatak gibi yer eşyası en yakın boş duvara arkasını verir; duvar eşyası (tablo, ayna, raf…) odanın
    ///   ortasına en yakın duvara göz hizasında asılır; orta eşyaları ve halılar ortaya.
    /// - Oturumdayken parmak (arayüze değmeyen) ekranda sürüklenince eşya parmağın altında görünmez ızgaraya oturur. Yüzey parmağın
    ///   altına göre: üstüne konabilen eşyanın tepesi (Ust) → duvar (Duvar, odanın tam yükseklikteki her duvarı) → zemin.
    /// - Zeminde noktalı keçe ızgara ve eşyanın altında yeşil/kırmızı iz plakası yalnız oturumda görünür.
    /// - Onayla: geçerliyse (iç içe geçme yok) yerine pıt diye oturur (yaylanma, ses, titreşim); alınmamışsa önce SatinAl sorulur.
    ///   Vazgeç: eski yerine döner (önizleme kalkar). Döndür: 90° (duvarda sıradaki duvar). Envantere: eşya odadan kalkar (bedava).
    /// - Üstüne konabilen eşya taşınınca üstündekiler de onunla gider (yeni yerde sığmayan envantere döner).
    /// Arayüz bu sınıfın dışında (OyunAkisi.Ev); olaylarla haber verir. Update yalnız Düzenle açıkken (bileşen o zaman eklenir).
    /// </summary>
    public class EvDuzenle : MonoBehaviour
    {
        public EvOda oda; public Camera kam;
        /// Alınmamış eşya onaylanınca: yıldız harcanır mı (OyunAkisi bakiyeyi denetler, Ev.Al çağırır).
        public Func<EvEsyasi, bool> SatinAl;

        /// Oturum başladı (kimlik) ya da bitti (null).
        public event Action<string> Secildi;
        /// Eşya kondu/kalktı: katalog ve ilerleme yenilenir.
        public event Action Degisti;
        /// Eşya yerine oturdu (dünya konumu): çocuk koşup bakar.
        public event Action<Vector3> Konuldu;
        /// Taşınan/döndürülen ev sahibinin üstündekilerden yeni yerde sığmayıp envantere dönenler (adet): oyuncuya bildirilir.
        public event Action<int> EnvantereDondu;
        /// Dokunuş dünyaya gitmesin (şekil/kâğıt denemesi, kartpostal, kutu açılışı, dükkân, dokunma kilidi): OyunAkisi verir.
        public Func<bool> Engel;

        public bool Oturum => secili != null;
        public string Secili => secili;
        /// Seçili eşya henüz alınmadı (önizleme).
        public bool Yeni { get; private set; }
        public bool Gecerli => gecerli;
        public bool Mesgul => suruk;
        public EvEsyasi SeciliEsya => secili != null ? oda.Esya(secili) : null;

        string secili; Transform selT; Ev.Yer eski; bool eskiKonuldu;
        int cx, cy, cyon; EvYuzey cyuz; float ch; bool gecerli;
        bool basili, suruk; Vector2 basYer; string basEsya;
        Transform plaka, izgara, ok; Kutu3B plakaK; readonly Kutu3B[] okK = new Kutu3B[2];
        /// Ev sahibinin üstündekiler: ev sahibinin kendi eksenindeki konum ve yaw farkı (döndürünce/duvarda doğru taşınır).
        readonly List<(string e, Vector3 yerel, float yaw)> ustundekiler = new();
        const float KipirEsik = 18f;
        static readonly Color Yesil = new(0.45f, 0.80f, 0.45f, 1f), Kirmizi = new(0.90f, 0.35f, 0.30f, 1f);

        void Update()
        {
            var p = Pointer.current; if (p == null || oda == null || kam == null) return;
            if (Engel != null && Engel()) { basili = false; if (suruk) { suruk = false; Indir(); } return; }
            var yer = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && !ArayuzUstunde(yer))
            {
                basili = true; suruk = false; basYer = yer;
                basEsya = EsyaAltinda(yer);
            }
            if (!basili) return;
            if (p.press.isPressed)
            {
                if (!suruk && (yer - basYer).sqrMagnitude > KipirEsik * KipirEsik)
                {
                    // oturum yoksa: eşyanın üstünden başlayan sürükleme onu seçip taşır; boşlukta sürükleme oda kaydırmasına kalır
                    if (!Oturum && basEsya != null) Sec(basEsya);
                    if (Oturum) { suruk = true; Ses.Cal(Ses.Tur.Tik, 0.4f, 1.2f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
                    else basili = false;
                }
                if (suruk) Surukle(yer);
                return;
            }
            basili = false;
            if (suruk) { suruk = false; Indir(); return; }
            // dokunuş (kıpırdamadan): oturum yokken eşya seçer
            if (!Oturum && basEsya != null) Sec(basEsya);
        }

        static readonly List<UnityEngine.EventSystems.RaycastResult> arayuzSonuc = new();
        /// Ekran noktası bir arayüz öğesinin üstünde mi (dokunuş arayüze gidiyorsa dünyaya gitmez).
        public static bool ArayuzUstunde(Vector2 ekran)
        {
            var es = UnityEngine.EventSystems.EventSystem.current; if (es == null) return false;
            arayuzSonuc.Clear(); es.RaycastAll(new UnityEngine.EventSystems.PointerEventData(es) { position = ekran }, arayuzSonuc);
            return arayuzSonuc.Count > 0;
        }

        // ================= oturum =================
        /// Katalogdan: eşyayı odada dener. Odadaysa seçer; envanterde ya da alınmamışsa ilk uygun yere (önizleme) koyar.
        /// Odada yer yoksa false.
        public bool Dene(EvEsyasi e)
        {
            if (e == null) return false;
            if (Oturum) Vazgec();
            var k = Ev.Bul(oda.Oda, e.kimlik);
            if (k != null && k.konuldu && oda.nesneler.TryGetValue(e.kimlik, out var g0) && g0 != null) { Sec(e.kimlik); return true; }
            var g = oda.Gorsel(e); oda.nesneler[e.kimlik] = g; g.SetActive(false); // sınırı bilinmeden yer aranamaz
            if (!IlkUygunYer(e, out cx, out cy, out cyon, out cyuz, out ch)) { oda.EsyaSil(e.kimlik); return false; }
            secili = e.kimlik; selT = g.transform; eski = null; eskiKonuldu = false; Yeni = k == null;
            g.SetActive(true); if (Yeni) Saydam(g);
            ustundekiler.Clear();
            OturumGorsel(e);
            Tween.StopAll(selT); Tween.Scale(selT, Vector3.one * 0.6f, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Zipla, 0.4f, 1.3f); Titresim.Cal(Titresim.Tur.Secim);
            Secildi?.Invoke(secili);
            return true;
        }

        /// Odadaki eşyayı seçer (taşıma/döndürme/envanter oturumu).
        public void Sec(string kimlik)
        {
            var k = Ev.Bul(oda.Oda, kimlik); var e = oda.Esya(kimlik);
            if (k == null || e == null || !k.konuldu || !oda.nesneler.TryGetValue(kimlik, out var g) || g == null) return;
            if (Oturum) Vazgec();
            secili = kimlik; selT = g.transform; Yeni = false; eskiKonuldu = true;
            eski = new Ev.Yer { e = k.e, konuldu = true, x = k.x, y = k.y, yon = k.yon, yuzey = k.yuzey, h = k.h };
            cx = k.x; cy = k.y; cyon = k.yon; cyuz = (EvYuzey)k.yuzey; ch = k.h;
            // üstündekiler (taşınınca onunla gider)
            ustundekiler.Clear();
            if (e.ustuneKonur)
            {
                var ht = g.transform; var ters = Quaternion.Inverse(ht.localRotation); var alan = oda.UstAlan(e); float uy = oda.UstY(e);
                foreach (var y in Ev.Esyalar(oda.Oda))
                {
                    if (!y.konuldu || y.e == kimlik || y.yuzey != (int)EvYuzey.Ust || !oda.nesneler.TryGetValue(y.e, out var ug) || ug == null || !ug.activeSelf) continue;
                    var lp = ters * (ug.transform.localPosition - ht.localPosition);
                    if (Mathf.Abs(lp.y - uy) > 0.05f || lp.x < alan.xMin - 0.05f || lp.x > alan.xMax + 0.05f || lp.z < alan.yMin - 0.05f || lp.z > alan.yMax + 0.05f) continue;
                    ustundekiler.Add((y.e, lp, Mathf.DeltaAngle(ht.localEulerAngles.y, ug.transform.localEulerAngles.y)));
                }
            }
            OturumGorsel(e);
            Mekanik.Durt(selT, 0.08f, 0.25f, 6);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f); Titresim.Cal(Titresim.Tur.Secim);
            Secildi?.Invoke(secili);
        }

        void OturumGorsel(EvEsyasi e)
        {
            PlakaKur(); IzgaraKur();
            gecerli = oda.Uygun(e, cx, cy, cyon, cyuz, out ch, secili);
            oda.Yerlestir(selT, e, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
            UstundekileriTasi();
            PlakaGuncelle(e);
        }

        /// Onayla (✓ Al / ✓ Tamam). Geçersiz yerde ya da yıldız yetmezse false (eşya sallanır).
        public bool Onayla()
        {
            var e = SeciliEsya; if (e == null) return false;
            if (!gecerli) { Salla(); return false; }
            if (Yeni)
            {
                if (SatinAl == null || !SatinAl(e)) { Salla(); return false; }
                Yeni = false;
            }
            string kim = secili;
            Ev.Koy(oda.Oda, kim, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
            // görüntü baştan (saydam önizleme malzemesi kalmasın)
            oda.EsyaSil(kim); var g = oda.EsyaKur(Ev.Bul(oda.Oda, kim));
            // üstündekiler yeni yere: ev sahibiyle aynı göreli konum ve dönüşe en yakın uygun hücre; hiç sığmayan envantere (bildirilir)
            int donen = 0;
            if (g != null)
                foreach (var (u, yerel, yaw) in ustundekiler)
                {
                    var ue = oda.Esya(u); var uk = Ev.Bul(oda.Oda, u); if (ue == null || uk == null) continue;
                    var hp = g.transform.localPosition + g.transform.localRotation * yerel;
                    int uyon = ((Mathf.RoundToInt((g.transform.localEulerAngles.y + yaw) / 90f) % 4) + 4) % 4;
                    if (UstYakin(ue, u, hp, uyon, out int nx, out int ny, out int nyon, out float uh))
                    { Ev.Koy(oda.Oda, u, nx, ny, nyon, EvYuzey.Ust, uh); oda.EsyaKur(Ev.Bul(oda.Oda, u)); }
                    else { Ev.Kaldir(oda.Oda, u); oda.EsyaSil(u); donen++; }
                }
            OturumBitir();
            if (donen > 0) EnvantereDondu?.Invoke(donen);
            if (g != null) { Oturt(g.transform); Konuldu?.Invoke(g.transform.position); }
            Degisti?.Invoke();
            return true;
        }

        /// Vazgeç (✕): önizleme kalkar ya da eşya eski yerine döner.
        public void Vazgec()
        {
            if (!Oturum) return;
            string kim = secili;
            if (eskiKonuldu && eski != null)
            {
                oda.EsyaKur(eski);
                foreach (var (u, _, _) in ustundekiler) { var uk = Ev.Bul(oda.Oda, u); if (uk != null && uk.konuldu) oda.EsyaKur(uk); }
                if (selT != null) { Tween.StopAll(selT); selT.localScale = Vector3.one; }
            }
            else oda.EsyaSil(kim);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            OturumBitir();
        }

        /// Envantere al (📦): eşya ve üstündekiler odadan kalkar (bedava, sonra yeniden konabilir).
        public void EnvantereAl()
        {
            if (!Oturum || Yeni) return;
            string kim = secili;
            foreach (var (u, _, _) in ustundekiler) { Ev.Kaldir(oda.Oda, u); oda.EsyaSil(u); }
            if (selT != null)
            {   // nesne sözlükten hemen çıkar: küçülme sürerken aynı eşya yeniden konarsa yenisi silinmez
                var go = selT.gameObject; oda.nesneler.Remove(kim);
                Tween.StopAll(selT); Tween.Scale(selT, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(go, x => Destroy(x));
            }
            else oda.EsyaSil(kim);
            Ev.Kaldir(oda.Oda, kim);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 0.8f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            ustundekiler.Clear(); selT = null;
            OturumBitir();
            Degisti?.Invoke();
        }

        public void Dondur()
        {
            var e = SeciliEsya; if (e == null) return;
            int yon = cyuz == EvYuzey.Duvar ? (cyon + 1) % Mathf.Max(1, oda.Duvarlar.Count) : (cyon + 1) % 4;
            int x = cx, y = cy;
            if (cyuz == EvYuzey.Duvar)
            {   // sıradaki duvar: aynı yükseklikte o duvarın ortasına en yakın uygun yer; yoksa ondan sonraki duvarlar; hiçbiri olmazsa sıkıştırılmış yer (kırmızı)
                int n = Mathf.Max(1, oda.Duvarlar.Count); bool bulundu = false;
                for (int d = 0; d < n && !bulundu; d++)
                {
                    int w = (cyon + 1 + d) % n; if (DuvardaYakin(e, w, cy, out int bx, out int by)) { yon = w; x = bx; y = by; bulundu = true; }
                }
                if (!bulundu) x = Mathf.Clamp(x, 0, Mathf.Max(0, oda.Duvarlar[yon].hucre - e.iz.x));
            }
            else if (cyuz == EvYuzey.Zemin && !oda.Uygun(e, x, y, yon, cyuz, out _, secili)) YakinUygun(e, yon, ref x, ref y);
            else if (cyuz == EvYuzey.Ust && !oda.Uygun(e, x, y, yon, cyuz, out _, secili)) UstYakin(e, secili, selT.localPosition, yon, out x, out y, out _, out _, true);
            cx = x; cy = y; cyon = yon;
            gecerli = oda.Uygun(e, cx, cy, cyon, cyuz, out ch, secili);
            if (!gecerli && cyuz == EvYuzey.Ust) ch = selT.localPosition.y;
            oda.Yerlestir(selT, e, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
            UstundekileriTasi();
            PlakaGuncelle(e);
            Mekanik.Durt(selT, 0.08f, 0.25f, 6);
            Ses.Cal(Ses.Tur.Tik, 0.45f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
        }

        void OturumBitir()
        {
            if (plaka != null) { Destroy(plaka.gameObject); plaka = null; }
            if (ok != null) { Destroy(ok.gameObject); ok = null; }
            IzgaraSil();
            secili = null; selT = null; eski = null; Yeni = false; suruk = false; basili = false; ustundekiler.Clear();
            Secildi?.Invoke(null);
        }

        /// Sürükleme bitti: taşırken kaldırılan eşya yüzeyine iner (pıt), üstündekiler onunla.
        void Indir()
        {
            if (selT == null) return;
            if (cyuz != EvYuzey.Duvar) { var lp = selT.localPosition; lp.y = cyuz == EvYuzey.Ust ? ch : SeciliEsya != null ? oda.ZeminY(SeciliEsya, cx, cy, cyon) : 0f; selT.localPosition = lp; UstundekileriTasi(); if (SeciliEsya != null) PlakaGuncelle(SeciliEsya); } // halı plakanın üstünde kalsın
            Tween.StopAll(selT); selT.localScale = Vector3.one;
            Tween.PunchScale(selT, new Vector3(0.06f, -0.06f, 0.06f), 0.2f, 5, useUnscaledTime: true);
        }

        void Salla()
        {
            Ses.Cal(Ses.Tur.Ret, 0.4f); Titresim.Cal(Titresim.Tur.Uyari);
            if (selT != null) Tween.ShakeLocalPosition(selT, Vector3.right * 0.05f, 0.3f, useUnscaledTime: true);
        }

        /// Seçili eşyanın dünya merkezi.
        public Vector3 SeciliMerkez => selT != null ? selT.position : oda.Merkez;

        // ================= sürükleme =================
        void Surukle(Vector2 ekran)
        {
            var e = SeciliEsya; if (e == null || selT == null) return;
            var isin = kam.ScreenPointToRay(ekran);
            var yerel = new Ray(oda.transform.InverseTransformPoint(isin.origin), oda.transform.InverseTransformDirection(isin.direction));
            bool bulundu = false;
            // 1) üstüne konabilen eşyanın tepesi
            if ((e.yuzey & EvYuzey.Ust) != 0)
            {
                float enT = float.MaxValue;
                foreach (var y in Ev.Esyalar(oda.Oda))
                {
                    if (!y.konuldu || y.e == secili || Ustundeki(y.e)) continue; var ev = oda.Esya(y.e); if (ev == null || !ev.ustuneKonur) continue;
                    if (!oda.nesneler.TryGetValue(y.e, out var hg) || hg == null || !hg.activeSelf) continue;
                    var ht = hg.transform; float yh = ht.localPosition.y + oda.UstY(ev);
                    if (!new Plane(Vector3.up, new Vector3(0f, yh, 0f)).Raycast(yerel, out float t) || t > enT) continue;
                    var n = yerel.GetPoint(t); var a = oda.UstAlan(ev); var lp = Quaternion.Inverse(ht.localRotation) * (n - ht.localPosition);
                    if (lp.x < a.xMin - 0.04f || lp.x > a.xMax + 0.04f || lp.z < a.yMin - 0.04f || lp.z > a.yMax + 0.04f) continue;
                    if (cyuz != EvYuzey.Zemin && cyuz != EvYuzey.Ust) cyon = 0;
                    var iz = EvOda.Iz(e, cyon, EvYuzey.Zemin);
                    cx = Mathf.RoundToInt(n.x / EvOda.H - iz.x * 0.5f); cy = Mathf.RoundToInt(n.z / EvOda.H - iz.y * 0.5f);
                    cyuz = EvYuzey.Ust; bulundu = true; enT = t; ustH = yh;
                }
            }
            // 2) duvar (tam yükseklikteki duvarlar; en yakın)
            if (!bulundu && (e.yuzey & EvYuzey.Duvar) != 0)
            {
                float enT = float.MaxValue;
                for (int i = 0; i < oda.Duvarlar.Count; i++)
                {
                    var w = oda.Duvarlar[i]; var n3 = new Vector3(w.n.x, 0f, w.n.y);
                    if (!new Plane(n3, new Vector3(w.a.x, 0f, w.a.y)).Raycast(yerel, out float t) || t > enT) continue;
                    var nk = yerel.GetPoint(t); var dir = (w.b - w.a) / w.uzun;
                    float boy = Vector2.Dot(new Vector2(nk.x, nk.z) - w.a, dir);
                    if (boy < 0f || boy > w.uzun || nk.y < 0.15f || nk.y > oda.Yuksek) continue;
                    cyuz = EvYuzey.Duvar; cyon = i; enT = t; bulundu = true;
                    cx = Mathf.Clamp(Mathf.RoundToInt(boy / EvOda.H - e.iz.x * 0.5f), 0, Mathf.Max(0, w.hucre - e.iz.x));
                    cy = Mathf.Clamp(Mathf.RoundToInt(nk.y / EvOda.H - e.iz.y * 0.5f), 1, Mathf.Max(1, oda.Oda.duvarYukseklik - e.iz.y));
                }
            }
            // 3) zemin (önce spa platformunun döşemesi: parmak platformdaysa eşya onun üstüne)
            Vector3 zn = Vector3.zero; bool zeminde = false;
            if (!bulundu && (e.yuzey & EvYuzey.Zemin) != 0)
            {
                if (oda.YukseltiVar && new Plane(Vector3.up, new Vector3(0f, EvOda.PlatformY, 0f)).Raycast(yerel, out float tp))
                { zn = yerel.GetPoint(tp); zeminde = oda.Yukseltide(Mathf.FloorToInt(zn.x / EvOda.H), Mathf.FloorToInt(zn.z / EvOda.H)); }
                if (!zeminde && new Plane(Vector3.up, Vector3.zero).Raycast(yerel, out float tz)) { zn = yerel.GetPoint(tz); zeminde = true; }
            }
            if (zeminde)
            {
                if (cyuz == EvYuzey.Duvar) cyon = 0;
                var iz = EvOda.Iz(e, cyon, EvYuzey.Zemin);
                cx = Mathf.RoundToInt(zn.x / EvOda.H - iz.x * 0.5f); cy = Mathf.RoundToInt(zn.z / EvOda.H - iz.y * 0.5f);
                cyuz = EvYuzey.Zemin; bulundu = true;
            }
            if (!bulundu) return;
            bool once = gecerli;
            gecerli = oda.Uygun(e, cx, cy, cyon, cyuz, out ch, secili);
            if (!gecerli && cyuz == EvYuzey.Ust) ch = ustH; // yüzeyin kenarından taşınca masa hizasında kırmızı kalır (yere ışınlanmaz)
            oda.Yerlestir(selT, e, cx, cy, cyon, cyuz, cyuz == EvYuzey.Ust ? ch : 0f);
            if (cyuz != EvYuzey.Duvar) selT.localPosition += Vector3.up * 0.06f; // taşınırken hafif havada
            UstundekileriTasi();
            PlakaGuncelle(e);
            if (once != gecerli && !gecerli) Titresim.Cal(Titresim.Tur.Hafif, 0.25f);
        }

        float ustH;
        bool Ustundeki(string kim) { foreach (var (u, _, _) in ustundekiler) if (u == kim) return true; return false; }

        /// Taşınan/döndürülen ev sahibinin üstündekiler görüntüde onunla gider: ev sahibinin ekseninde aynı göreli konum ve dönüş
        /// (duvar rafında da; kayıt onayda hücreye çevrilir).
        void UstundekileriTasi()
        {
            if (ustundekiler.Count == 0 || selT == null) return;
            foreach (var (u, yerel, yaw) in ustundekiler)
            {
                if (!oda.nesneler.TryGetValue(u, out var g) || g == null) continue;
                g.transform.localPosition = selT.localPosition + selT.localRotation * yerel;
                g.transform.localRotation = selT.localRotation * Quaternion.Euler(0f, yaw, 0f);
            }
        }

        /// Üst yüzeyde istenen noktaya (oda yerelinde, eşyanın taban-orta noktası) en yakın uygun hücre; önce istenen yön, sonra 90° dönmüşü.
        /// yalnizYer: yalnız istenen yön (Döndür).
        bool UstYakin(EvEsyasi e, string kim, Vector3 hedef, int yon, out int x, out int y, out int nyon, out float h, bool yalnizYer = false)
        {
            x = y = 0; nyon = yon; h = 0f; float en = float.MaxValue; bool oldu = false; var o = oda.Oda;
            for (int r = 0; r < (yalnizYer ? 1 : 2); r++)
            {
                int ry = (yon + r) % 4; var iz = EvOda.Iz(e, ry, EvYuzey.Zemin);
                int ox = Mathf.RoundToInt(hedef.x / EvOda.H - iz.x * 0.5f), oy = Mathf.RoundToInt(hedef.z / EvOda.H - iz.y * 0.5f);
                for (int i = ox - 3; i <= ox + 3; i++)
                    for (int j = oy - 3; j <= oy + 3; j++)
                    {
                        if (i < 0 || j < 0 || i >= o.boyut.x || j >= o.boyut.y) continue;
                        float u = r * 0.5f + (i - ox) * (i - ox) + (j - oy) * (j - oy); if (u >= en) continue;
                        if (!oda.Uygun(e, i, j, ry, EvYuzey.Ust, out float hh, kim)) continue;
                        en = u; x = i; y = j; nyon = ry; h = hh; oldu = true;
                    }
            }
            return oldu;
        }

        /// Duvarın (w) ortasına en yakın uygun yer; yükseklik y korunmaya çalışılır.
        bool DuvardaYakin(EvEsyasi e, int w, int y0, out int x, out int y)
        {
            x = y = 0; float en = float.MaxValue; bool oldu = false; var d = oda.Duvarlar[w];
            for (int yy = 1; yy + e.iz.y <= oda.Oda.duvarYukseklik; yy++)
                for (int xx = 0; xx + e.iz.x <= d.hucre; xx++)
                {
                    float u = Mathf.Abs(yy - y0) * 100f + Mathf.Abs(xx + e.iz.x * 0.5f - d.hucre * 0.5f); if (u >= en) continue;
                    if (!oda.Uygun(e, xx, yy, w, EvYuzey.Duvar, out _, secili)) continue;
                    en = u; x = xx; y = yy; oldu = true;
                }
            return oldu;
        }

        /// Pıt diye oturma: yaylanma + ses + titreşim.
        void Oturt(Transform t)
        {
            Tween.StopAll(t); t.localScale = Vector3.one;
            Tween.PunchScale(t, new Vector3(0.12f, -0.12f, 0.12f), 0.3f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Birak, 0.5f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
        }

        // ================= yer arama =================
        bool IlkUygunYer(EvEsyasi e, out int x, out int y, out int yon, out EvYuzey yz, out float h)
        {
            var o = oda.Oda; x = y = yon = 0; h = 0f; yz = EvYuzey.Zemin;
            var s = o.SekilSiniri;
            // duvara yaslama (kullanıcı kararı 2026-12-20): dolap/raf/yatak/koltuk gibi zemin eşyası en yakın boş duvara arkası
            // dönük oturur; halı, masa, sandalye, puf gibi orta eşyalar ve küçük süsler eskisi gibi odanın ortasına. Yer yoksa eski yol.
            if ((e.yuzey & EvYuzey.Zemin) != 0 && Yaslanir(e) && DuvaraYasla(e, s.center, out x, out y, out yon)) { yz = EvYuzey.Zemin; return true; }
            if ((e.yuzey & EvYuzey.Zemin) != 0)
                for (int r = 0; r < 2; r++) // dik sığmazsa 90° dönmüşü
                {
                    var iz = EvOda.Iz(e, r, EvYuzey.Zemin);
                    x = Mathf.RoundToInt(s.center.x - iz.x * 0.5f); y = Mathf.RoundToInt(s.center.y - iz.y * 0.5f);
                    if (YakinUygun(e, r, ref x, ref y)) { yon = r; yz = EvYuzey.Zemin; return true; }
                }
            if ((e.yuzey & EvYuzey.Duvar) != 0 && DuvaraAs(e, s.center, out x, out y, out yon)) { yz = EvYuzey.Duvar; h = 0f; return true; }
            if ((e.yuzey & EvYuzey.Ust) != 0)
                for (int r = 0; r < 2; r++)
                    for (int xx = 0; xx < o.boyut.x; xx++)
                        for (int yy = 0; yy < o.boyut.y; yy++)
                            if (oda.Uygun(e, xx, yy, r, EvYuzey.Ust, out h, e.kimlik)) { x = xx; y = yy; yon = r; yz = EvYuzey.Ust; return true; }
            x = y = yon = 0; return false;
        }

        /// Orta eşyası (masa, sandalye, tabure, puf) ya da halı/paspas: duvara yaslanmaz. Küçük süs (2x2'den küçük) de yaslanmaz.
        static bool Yaslanir(EvEsyasi e)
        {
            if (e.kategori == EvKategori.Zemin || e.kategori == EvKategori.Duvar) return false;
            if (e.kategori == EvKategori.Sus && e.iz.x * e.iz.y < 6) return false;
            var k = e.kimlik ?? "";
            foreach (var son in OrtaEsyalar) if (k.EndsWith(son)) return false;
            return true;
        }
        static readonly string[] OrtaEsyalar = { ".masa", ".sandalye", ".tabure", ".puf", ".sehpa" };

        /// En yakın boş duvar: her duvar için eşyanın önü odaya (duvarın iç normaline) bakan yön seçilir; izin arka kenarı duvara
        /// değen (yarım hücre pay) ve iç içe geçmeyen hücreler arasından oda ortasına en yakını. merkez: hücre biriminde.
        bool DuvaraYasla(EvEsyasi e, Vector2 merkez, out int x, out int y, out int yon)
        {
            x = y = yon = 0; float en = float.MaxValue; bool oldu = false;
            var o = oda.Oda; var m = merkez * EvOda.H;
            foreach (var w in oda.Duvarlar)
            {
                var dir = (w.b - w.a) / w.uzun;
                // önü duvarın iç normaline en çok bakan yön (yön standardı: model ön yüzü -Z; Yerlestir yon r → Euler(r·90)·(-Z) = Euler(180+r·90)·(+Z))
                int sy = -1; float iyi = 0.9f;
                for (int r = 0; r < 4; r++)
                {
                    var on3 = Quaternion.Euler(0f, 180f + r * 90f, 0f) * Vector3.forward; float d = on3.x * w.n.x + on3.z * w.n.y;
                    if (d > iyi) { iyi = d; sy = r; }
                }
                if (sy < 0) continue;
                var on3s = Quaternion.Euler(0f, 180f + sy * 90f, 0f) * Vector3.forward; var on = new Vector2(on3s.x, on3s.z);
                var iz = EvOda.Iz(e, sy, EvYuzey.Zemin);
                float derin = (Mathf.Abs(on.y) > 0.5f ? iz.y : iz.x) * EvOda.H, gen = (Mathf.Abs(on.y) > 0.5f ? iz.x : iz.y) * EvOda.H;
                for (int i = 0; i <= o.boyut.x - iz.x; i++)
                    for (int j = 0; j <= o.boyut.y - iz.y; j++)
                    {
                        var c = new Vector2((i + iz.x * 0.5f) * EvOda.H, (j + iz.y * 0.5f) * EvOda.H);
                        var arka = c - on * (derin * 0.5f);
                        float uzak = Vector2.Dot(arka - w.a, w.n); if (uzak < -0.02f || uzak > EvOda.H * 0.6f) continue;
                        float t = Vector2.Dot(arka - w.a, dir); if (t - gen * 0.5f < -0.02f || t + gen * 0.5f > w.uzun + 0.02f) continue;
                        float puan = (c - m).sqrMagnitude + uzak * 4f; if (puan >= en) continue;
                        if (!oda.Uygun(e, i, j, sy, EvYuzey.Zemin, out _, e.kimlik)) continue;
                        en = puan; x = i; y = j; yon = sy; oldu = true;
                    }
            }
            return oldu;
        }

        /// Duvar eşyası (tablo, raf, ayna, saat, bayrak…; kullanıcı kararı 2026-12-21): yer eşyasıyla aynı kural, odanın ortasına
        /// en yakın duvar noktasına asılır (eskiden ilk duvara gidiyordu). Asılma yüksekliği korunur: göz hizası (hücre 5) tercih,
        /// sığmazsa en yakın yükseklik; yükseklik değişimi duvar değiştirmekten pahalı. Modelin gerçek genişliği duvarın içinde kalır
        /// (oda şekli kesiklerinde köşeden taşmaz); öbür asılı eşyalar, yüksek mobilya ve şekil yapılarıyla (kemer, duşakabin…)
        /// çakışmaz (EvOda.Uygun). merkez: hücre biriminde.
        bool DuvaraAs(EvEsyasi e, Vector2 merkez, out int x, out int y, out int yon)
        {
            x = y = yon = 0; float en = float.MaxValue; bool oldu = false;
            var o = oda.Oda; var m = merkez * EvOda.H; var b = oda.Sinir(e.kimlik);
            const int Goz = 5; const float YukseklikCezasi = 100f;
            for (int w = 0; w < oda.Duvarlar.Count; w++)
            {
                var d = oda.Duvarlar[w]; var dir = (d.b - d.a) / d.uzun;
                for (int yy = 1; yy + e.iz.y <= o.duvarYukseklik; yy++)
                {
                    float hp = Mathf.Abs(yy - Goz) * YukseklikCezasi; if (hp >= en) continue;
                    for (int xx = 0; xx + e.iz.x <= d.hucre; xx++)
                    {
                        float t = (xx + e.iz.x * 0.5f) * EvOda.H;
                        if (t - b.size.x * 0.5f < -0.02f || t + b.size.x * 0.5f > d.uzun + 0.02f) continue;
                        float puan = hp + (d.a + dir * t - m).sqrMagnitude; if (puan >= en) continue;
                        if (!oda.Uygun(e, xx, yy, w, EvYuzey.Duvar, out _, e.kimlik)) continue;
                        en = puan; x = xx; y = yy; yon = w; oldu = true;
                    }
                }
            }
            return oldu;
        }

        /// Zeminde (x, y)'ye en yakın uygun hücre.
        bool YakinUygun(EvEsyasi e, int yon, ref int x, ref int y)
        {
            var o = oda.Oda; int enX = -1, enY = -1; float enU = float.MaxValue;
            for (int i = 0; i < o.boyut.x; i++)
                for (int j = 0; j < o.boyut.y; j++)
                {
                    float u = (i - x) * (i - x) + (j - y) * (j - y); if (u >= enU) continue;
                    if (oda.Uygun(e, i, j, yon, EvYuzey.Zemin, out _, e.kimlik)) { enU = u; enX = i; enY = j; }
                }
            if (enX < 0) return false;
            x = enX; y = enY; return true;
        }

        /// Parmağın altındaki (en yakın) konulmuş eşya.
        string EsyaAltinda(Vector2 ekran)
        {
            var isin = kam.ScreenPointToRay(ekran);
            var yerel = new Ray(oda.transform.InverseTransformPoint(isin.origin), oda.transform.InverseTransformDirection(isin.direction));
            // önce gerçek kutuya isabet (en yakın); yoksa genişletilmiş kutular arasında en küçük eşya: masa/halı üstündeki küçük eşyaya
            // dokunmak alttakini seçmez, küçük eşyaya dokunmak yine kolay
            string en = null; float enT = float.MaxValue, enHacim = float.MaxValue; string genis = null;
            foreach (var y in Ev.Esyalar(oda.Oda))
            {
                if (!y.konuldu) continue; var b = oda.KutuYerel(y.e); if (b.size == Vector3.zero) continue;
                if (b.IntersectRay(yerel, out float t) && t < enT) { enT = t; en = y.e; }
                var bg = b; bg.Expand(new Vector3(0.12f, 0.06f, 0.12f));
                float hacim = b.size.x * b.size.y * b.size.z;
                if (bg.IntersectRay(yerel) && hacim < enHacim) { enHacim = hacim; genis = y.e; }
            }
            if (en != null && genis != null && genis != en && oda.Sinir(genis).size.sqrMagnitude < oda.Sinir(en).size.sqrMagnitude * 0.25f) return genis; // küçük eşya büyüğün üstünde
            return en ?? genis;
        }

        // ================= görsel yardımcılar =================
        /// Önizleme: malzemeler yarı saydam eşlerine geçer (yalnız bu kopya; onayda görüntü baştan kurulur).
        /// Ortak keçe malzemeleri hazır saydam eşine, dokulu modeller (KayKit, tablo, halı…) önbellekli saydam eşine geçer
        /// (Saydamlastirici.SaydamEsi); çok malzemeli çizicide her malzeme kendi rengini korur.
        static MaterialPropertyBlock saydamMpb;
        static void Saydam(GameObject g)
        {
            saydamMpb ??= new MaterialPropertyBlock();
            foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is SpriteRenderer) continue;
                var ms = r.sharedMaterials; if (ms == null || ms.Length == 0) continue;
                var renkler = new Color[ms.Length]; bool degisti = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    var m = ms[i]; if (m == null) continue;
                    var s = Saydamlastirici.SaydamEsi(Parca.Esas(m)); if (s == null) continue;
                    renkler[i] = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white; renkler[i].a = 0.55f;
                    ms[i] = s; degisti = true;
                }
                if (!degisti) continue;
                r.sharedMaterials = ms;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (renkler[i].a <= 0f) continue;
                    r.GetPropertyBlock(saydamMpb, i); saydamMpb.SetColor("_BaseColor", renkler[i]); r.SetPropertyBlock(saydamMpb, i);
                }
            }
        }

        void PlakaKur()
        {
            if (plaka != null) return;
            var g = new GameObject("IzPlakasi", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(oda.transform, false);
            plakaK = g.AddComponent<Kutu3B>(); plakaK.boyut = new Vector3(EvOda.H, 0.02f, EvOda.H); plakaK.kose = 0.01f; plakaK.malzeme = Kutu3B.Malzeme.Duz; plakaK.renk = Yesil;
            g.SetActive(true); plaka = g.transform;
            // yön oku (kullanıcı kararı 2026-12-26): plakanın ön kenarında, aynı renk ve malzemeyle sade keçe "^" (iki çubuk)
            ok = new GameObject("YonOku").transform; ok.SetParent(oda.transform, false);
            for (int i = 0; i < 2; i++)
            {
                var c = new GameObject(i == 0 ? "Sol" : "Sag", typeof(MeshFilter), typeof(MeshRenderer)); c.SetActive(false);
                c.transform.SetParent(ok, false);
                c.transform.localPosition = new Vector3(i == 0 ? -0.057f : 0.057f, 0f, 0.018f); c.transform.localRotation = Quaternion.Euler(0f, i == 0 ? -55f : 55f, 0f); // 70° sivri uç
                var k = c.AddComponent<Kutu3B>(); k.boyut = new Vector3(0.2f, 0.02f, 0.05f); k.kose = 0.4f; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = Yesil;
                c.SetActive(true); okK[i] = k;
            }
        }

        void PlakaGuncelle(EvEsyasi e)
        {
            if (plaka == null) return;
            var b = oda.AdayKutu(e, cx, cy, cyon, cyuz, ch);
            var renk = gecerli ? Yesil : Kirmizi;
            if (cyuz == EvYuzey.Duvar && cyon < oda.Duvarlar.Count)
            {
                var w = oda.Duvarlar[cyon]; var n3 = new Vector3(w.n.x, 0f, w.n.y);
                plaka.localRotation = Quaternion.LookRotation(-n3);
                var arka = b.center - n3 * (Vector3.Dot(b.extents, new Vector3(Mathf.Abs(n3.x), 0f, Mathf.Abs(n3.z))) - 0.01f);
                plaka.localPosition = arka;
                var boyW = new Vector3((e.iz.x) * EvOda.H + 0.06f, e.iz.y * EvOda.H + 0.06f, 0.02f);
                if (plakaK.boyut != boyW || plakaK.renk != renk) { plakaK.boyut = boyW; plakaK.renk = renk; plakaK.Kur(); }
                if (izgara != null) izgara.gameObject.SetActive(false);
                if (ok != null) ok.gameObject.SetActive(false); // duvar eşyası hep odaya bakar: yön oku yok
                return;
            }
            plaka.localRotation = Quaternion.identity;
            // ince eşya (halı, paspas): plaka halıyı örtmesin; halı taşınırken plakanın üstünde hafifçe yükselir
            bool ince = b.size.y < 0.06f;
            if (ince && selT != null) { var sp = selT.localPosition; sp.y = Mathf.Max(sp.y, b.min.y + 0.024f); selT.localPosition = sp; }
            plaka.localPosition = new Vector3(b.center.x, b.min.y + 0.012f, b.center.z);
            var boy = new Vector3(b.size.x + 0.06f, 0.02f, b.size.z + 0.06f);
            if (plakaK.boyut != boy || plakaK.renk != renk) { plakaK.boyut = boy; plakaK.renk = renk; plakaK.Kur(); }
            if (izgara != null) izgara.gameObject.SetActive(cyuz == EvYuzey.Zemin);
            if (ok != null)
            {   // ön yüz -Z (yön standardı); ok plakanın ön kenarının ortasında, dışa bakar
                var on = Quaternion.Euler(0f, cyon * 90f, 0f) * Vector3.back;
                float uz = Mathf.Abs(on.x) * b.extents.x + Mathf.Abs(on.z) * b.extents.z + 0.03f + 0.05f;
                ok.gameObject.SetActive(true);
                ok.localPosition = new Vector3(b.center.x, b.min.y + 0.012f, b.center.z) + on * (uz + 0.04f);
                ok.localRotation = Quaternion.LookRotation(on);
                foreach (var k in okK) if (k != null && k.renk != renk) { k.renk = renk; k.Kur(); }
            }
        }

        /// Zeminde noktalı keçe ızgara (yalnız oturumda): oda şeklinin her zemin hücresinin ortasında küçük nokta.
        void IzgaraKur()
        {
            if (izgara != null) return;
            var o = oda.Oda; const int P = 8;
            var t = new Texture2D(o.boyut.x * P, o.boyut.y * P, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "EvIzgara" };
            var bos = new Color32(0, 0, 0, 0); var px = new Color32[t.width * t.height];
            for (int i = 0; i < px.Length; i++) px[i] = bos;
            var nokta = new Color32(255, 250, 236, 150);
            for (int x = 0; x < o.boyut.x; x++)
                for (int y = 0; y < o.boyut.y; y++)
                {
                    if (!o.Hucre(x, y)) continue;
                    for (int i = 3; i <= 4; i++) for (int j = 3; j <= 4; j++) px[(y * P + j) * t.width + x * P + i] = nokta;
                }
            t.SetPixels32(px); t.Apply(false, true);
            var g = new GameObject("Izgara"); g.transform.SetParent(oda.transform, false);
            g.transform.localPosition = new Vector3(o.boyut.x * EvOda.H * 0.5f, 0.006f, o.boyut.y * EvOda.H * 0.5f);
            g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), P / EvOda.H);
            izgara = g.transform;
        }

        void OnDestroy()
        {
            if (Oturum) Vazgec();
            if (plaka != null) Destroy(plaka.gameObject);
            if (ok != null) Destroy(ok.gameObject);
            IzgaraSil();
        }

        void IzgaraSil()
        {
            if (izgara == null) return;
            var sr = izgara.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null) { Destroy(sr.sprite.texture); Destroy(sr.sprite); }
            Destroy(izgara.gameObject); izgara = null;
        }
    }
}
