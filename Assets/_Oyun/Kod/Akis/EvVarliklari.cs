using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Yaramaz
{
    /// <summary>
    /// Meta Ev varlıkları (2026-12-21, Revize 4'ün devamı; kullanıcı onaylı): Evim'in modelleri Resources yerine Addressables'tan
    /// yüklenir. Evim açılırken yalnız gerekenler eşzamansız gelir (ada dekoru, kilitli oda çatısı/kilidi, açık odalarda konulmuş
    /// eşyalar, şekil yapılarının modelleri); Düzenle açılınca odaktaki odanın bütün eşyaları önden yüklenir. Evim kapanınca hepsi
    /// bırakılır. Bölüm eşyalarıyla ortak prefablar aynı Addressables girdisidir (Bolum_Esyalar), sayımla tek kopya kalır.
    /// Gruplar: "Ev_Modeller" (ada dekoru, Ev_/Dekor_ prefabları, adres "Ev/<ad>"), "Ev_Esyalar" (bölümde kullanılmayan eşya
    /// modelleri); kurucu: Yaramaz/Entegrasyon/Bölüm varlık paketini kur. Update yok.
    /// </summary>
    public static class EvVarliklari
    {
        static readonly Dictionary<string, AsyncOperationHandle<GameObject>> h = new();
        static readonly Dictionary<string, AsyncOperationHandle<Material>> hm = new(); // duvar desenleri (2026-12-21, "Duvar/<kimlik>")
        static readonly List<Action> bitince = new();
        static int bekleyen, nesil;

        /// Ada dekoru ve kilitli oda modelleri (adres = "Ev/" + ad).
        public static readonly string[] Dekor = { "Ev_Agac_Yuvarlak", "Ev_Cali_Cicekli", "Ev_Tas_Patika" }; // tur 9 · C adacıklarının süsü
        public static readonly string[] Kilitli = { "Ev_Kilitli_Cati", "Ev_Asma_Kilit" };

        /// Bellekte tutulan Meta Ev varlık sayısı (test/ölçüm).
        public static int YukluSayi => h.Count + hm.Count;
        public static bool Hazir => bekleyen == 0;

        static void Baslat(string anahtar, object key)
        {
            if (string.IsNullOrEmpty(anahtar) || h.ContainsKey(anahtar)) return;
            AsyncOperationHandle<GameObject> t;
            try { t = Addressables.LoadAssetAsync<GameObject>(key); }
            catch (Exception e) { Debug.LogError($"[EvVarliklari] {anahtar} yüklenemedi ({e.Message})"); return; }
            h[anahtar] = t; bekleyen++;
            int n = nesil;
            t.Completed += o =>
            {
                if (n != nesil) return; // bu arada bırakıldı
                if (o.Status != AsyncOperationStatus.Succeeded) Debug.LogError($"[EvVarliklari] {anahtar} yüklenemedi");
                bekleyen--; Bitti();
            };
        }

        public static void Yukle(PrefabRef r) { if (!PrefabRef.Bos(r)) Baslat(r.AssetGUID, r.RuntimeKey); }
        public static void Yukle(string ad) { if (!string.IsNullOrEmpty(ad)) Baslat("Ev/" + ad, "Ev/" + ad); }

        static void Bitti()
        {
            if (bekleyen > 0) return;
            var l = bitince.ToArray(); bitince.Clear();
            foreach (var a in l)
                try { a(); } catch (Exception e) { Debug.LogException(e); }
        }

        /// Yükleme bitince sonra() (zaten bittiyse hemen).
        public static void Bekle(Action sonra)
        {
            if (sonra == null) return;
            if (bekleyen == 0) sonra(); else bitince.Add(sonra);
        }

        /// Evim açılışı: ada dekoru, kilitli odaların çatı/kilidi, açık odaların konulmuş eşyaları ve odaların şekil yapıları.
        public static void EvimHazirla(Action sonra)
        {
            nesilBirak = -1; // bekleyen bırakma iptal
            var l = EvListesi.Ornek;
            foreach (var d in Dekor) Yukle(d);
            bool kilitli = false;
            if (l != null)
                for (int i = 0; i < l.Sayi; i++)
                {
                    var o = EvListesi.Oda(l.odalar[i]); if (o == null) continue;
                    bool acik = Ev.OdaAcik(o) || i == 0;
                    if (!acik) kilitli = true;
                    var s = o.Sekil;
                    if (s?.yapilar != null) foreach (var y in s.yapilar) if (y != null) Yukle(y.model);
                    if (acik) DesenYukle(o.Desen);
                    if (!acik || o.esyalar == null) continue;
                    foreach (var y in Ev.Esyalar(o))
                    {
                        if (!y.konuldu) continue;
                        foreach (var e in o.esyalar) if (e != null && e.kimlik == y.e) { Yukle(e.model); break; }
                    }
                }
            if (kilitli) foreach (var k in Kilitli) Yukle(k);
            Bekle(sonra);
        }

        /// Düzenle: odanın bütün eşyaları (katalogdan alınıp konulabilir) ve bütün şekillerinin yapıları önden yüklenir.
        public static void OdaHazirla(EvOdasi o)
        {
            if (o == null) return;
            if (o.esyalar != null) foreach (var e in o.esyalar) if (e != null) Yukle(e.model);
            if (o.sekiller != null) foreach (var s in o.sekiller) if (s?.yapilar != null) foreach (var y in s.yapilar) if (y != null) Yukle(y.model);
        }

        static GameObject Sonuc(string anahtar, object key)
        {
            if (!h.TryGetValue(anahtar, out var t)) { Baslat(anahtar, key); if (!h.TryGetValue(anahtar, out t)) return null; }
            if (!t.IsValid()) return null;
            if (!t.IsDone) t.WaitForCompletion(); // yedek yol: önden yüklenmemişse (yerel paket, kısa)
            return t.Status == AsyncOperationStatus.Succeeded ? t.Result : null;
        }

        /// Eşya / yapı modeli (yüklü değilse eşzamanlı tamamlanır).
        public static GameObject Model(PrefabRef r) => PrefabRef.Bos(r) ? null : Sonuc(r.AssetGUID, r.RuntimeKey);
        /// Ada dekoru / kilit modeli (ad: "Ev_Bulut" …).
        public static GameObject Model(string ad) => string.IsNullOrEmpty(ad) ? null : Sonuc("Ev/" + ad, "Ev/" + ad);

        /// Duvar deseni malzemesini eşzamansız yüklemeye başlar (Evim açılışı / Kâğıt sekmesi).
        public static void DesenYukle(string kimlik)
        {
            if (string.IsNullOrEmpty(kimlik) || hm.ContainsKey(kimlik)) return;
            try { hm[kimlik] = Addressables.LoadAssetAsync<Material>("Duvar/" + kimlik); }
            catch (Exception e) { Debug.LogError($"[EvVarliklari] desen {kimlik} yüklenemedi ({e.Message})"); }
        }

        /// Duvar deseni malzemesi (yüklü değilse eşzamanlı tamamlanır; yerel paket, küçük doku).
        public static Material Desen(string kimlik)
        {
            if (string.IsNullOrEmpty(kimlik)) return null;
            DesenYukle(kimlik);
            if (!hm.TryGetValue(kimlik, out var t) || !t.IsValid()) return null;
            if (!t.IsDone) t.WaitForCompletion();
            return t.Status == AsyncOperationStatus.Succeeded ? t.Result : null;
        }

        static int nesilBirak = -1;
        /// Evim kapandı: nesneler bu kare yok edilir, varlıklar bir an sonra bırakılır (bu arada Evim yeniden açılırsa iptal).
        public static void Birak(Action sonra = null)
        {
            if (h.Count == 0 && hm.Count == 0) { sonra?.Invoke(); return; }
            int n = nesil; nesilBirak = n;
            Tween.Delay(0.25f, () =>
            {
                if (nesilBirak != n || nesil != n) return;
                HepsiniBirak();
                sonra?.Invoke();
            }, useUnscaledTime: true);
        }

        /// Hemen hepsini bırakır (yüklenmekte olanlar bitince bırakılır).
        public static void HepsiniBirak()
        {
            nesil++; nesilBirak = -1;
            foreach (var t in h.Values)
            {
                if (!t.IsValid()) continue;
                if (t.IsDone) Addressables.Release(t);
                else { var k = t; k.Completed += o => Addressables.Release(o); }
            }
            h.Clear(); bekleyen = 0; bitince.Clear();
            foreach (var t in hm.Values)
            {
                if (!t.IsValid()) continue;
                if (t.IsDone) Addressables.Release(t);
                else { var k = t; k.Completed += o => Addressables.Release(o); }
            }
            hm.Clear();
        }
    }
}
