using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Yaramaz
{
    /// <summary>
    /// Bölüm varlıkları (Revize 4, kullanıcı kararı 2026-12-20): her bölüm yalnız kendi odasını ve eşyalarını Addressables'tan
    /// yükler (gruplar "Bolum_Odalar", "Bolum_Esyalar"; kurucu: Yaramaz/Entegrasyon/Bölüm varlık paketini kur). Bir bölümün
    /// paketi = odası + çocuğun elindeki + yerleşimlerin farklı prefabları (aynı prefab bir kez). Bölüm kurulunca (Kur) öbür
    /// paketler bir an sonra bırakılır (eski bölümün nesneleri o kare yok edilir); ortak eşyalar Addressables'ın kendi sayımıyla
    /// yeni pakette tutulduğu için bellekte kalır, yeniden yüklenmez. Update yok.
    /// Akış: Hazirla(v, sonra) eşzamansız yükler, hazır olunca sonra() çağrılır (zaten hazırsa hemen). Hazır olmadan Kur çağrılırsa
    /// Prefab() eşzamanlı tamamlar (yedek; normal akış hep Hazirla'dan geçer).
    /// </summary>
    public static class BolumVarliklari
    {
        sealed class Paket
        {
            public BolumVerisi v;
            public readonly Dictionary<string, AsyncOperationHandle<GameObject>> h = new();
            public AsyncOperationHandle<Material> desen; // duvar deseni malzemesi (2026-12-21; boş kimlikte geçersiz)
            public int bekleyen, istek; public bool hazir, birak;
            public readonly List<Action> bitince = new();
        }

        static readonly Dictionary<BolumVerisi, Paket> paketler = new();
        static readonly List<BolumVerisi> silinecek = new();

        public static bool Hazir(BolumVerisi v) => v != null && paketler.TryGetValue(v, out var p) && p.hazir;
        /// Bellekte tutulan bölüm paketi sayısı (test/ölçüm).
        public static int PaketSayisi => paketler.Count;

        static IEnumerable<PrefabRef> Baglantilar(BolumVerisi v)
        {
            if (!PrefabRef.Bos(v.oda)) yield return v.oda;
            if (!PrefabRef.Bos(v.cocukElinde)) yield return v.cocukElinde;
            if (v.yerlesimler != null) foreach (var y in v.yerlesimler) if (y != null && !PrefabRef.Bos(y.prefab)) yield return y.prefab;
        }

        /// Bölümün varlıklarını eşzamansız yükler; bitince sonra() (zaten yüklüyse hemen, yükleniyorsa sıraya).
        public static void Hazirla(BolumVerisi v, Action sonra = null)
        {
            if (v == null) { sonra?.Invoke(); return; }
            if (paketler.TryGetValue(v, out var p))
            {
                p.birak = false; p.istek++; // yeniden istendi: bekleyen bırakma iptal
                if (p.hazir) sonra?.Invoke(); else if (sonra != null) p.bitince.Add(sonra);
                return;
            }
            p = new Paket { v = v, bekleyen = 1 }; // kurulum payı: tamamlanma olayları hemen gelse de liste bitmeden hazır sayılmaz
            paketler[v] = p;
            if (sonra != null) p.bitince.Add(sonra);
            foreach (var r in Baglantilar(v))
            {
                var k = r.AssetGUID;
                if (p.h.ContainsKey(k)) continue;
                AsyncOperationHandle<GameObject> t;
                try { t = Addressables.LoadAssetAsync<GameObject>(r.RuntimeKey); }
                catch (Exception e) { Debug.LogError($"[BolumVarliklari] {v.name}: {k} yüklenemedi ({e.Message})"); continue; }
                p.h[k] = t; p.bekleyen++;
                t.Completed += o =>
                {
                    if (o.Status != AsyncOperationStatus.Succeeded) Debug.LogError($"[BolumVarliklari] {v.name}: {k} yüklenemedi");
                    p.bekleyen--; Bitti(p);
                };
            }
            if (!string.IsNullOrEmpty(v.duvarDesen))
            {
                try
                {
                    p.desen = Addressables.LoadAssetAsync<Material>("Duvar/" + v.duvarDesen); p.bekleyen++;
                    p.desen.Completed += o =>
                    {
                        if (o.Status != AsyncOperationStatus.Succeeded) Debug.LogError($"[BolumVarliklari] {v.name}: duvar deseni {v.duvarDesen} yüklenemedi");
                        p.bekleyen--; Bitti(p);
                    };
                }
                catch (Exception e) { Debug.LogError($"[BolumVarliklari] {v.name}: duvar deseni {v.duvarDesen} yüklenemedi ({e.Message})"); }
            }
            p.bekleyen--; Bitti(p);
        }

        /// Bölümün duvar deseni malzemesi (yoksa null). Paket hazır değilse eşzamanlı tamamlanır (yedek yol).
        public static Material Desen(BolumVerisi v)
        {
            if (v == null || string.IsNullOrEmpty(v.duvarDesen)) return null;
            if (!paketler.TryGetValue(v, out var p)) { Hazirla(v); p = paketler[v]; }
            if (!p.desen.IsValid()) return null;
            if (!p.desen.IsDone) p.desen.WaitForCompletion();
            return p.desen.Status == AsyncOperationStatus.Succeeded ? p.desen.Result : null;
        }

        static void Bitti(Paket p)
        {
            if (p.hazir || p.bekleyen > 0) return;
            p.hazir = true;
            // paketteki gölgelendirici kopyaları yükleme örtüsü altında ısıtılsın (A3 9, 2026-12-22; tarama da örtü altında)
            foreach (var t in p.h.Values) if (t.IsValid() && t.Status == AsyncOperationStatus.Succeeded) ShaderIsitma.PaketEkle(t.Result);
            if (p.desen.IsValid() && p.desen.Status == AsyncOperationStatus.Succeeded) ShaderIsitma.PaketEkle(p.desen.Result);
            var l = p.bitince.ToArray(); p.bitince.Clear();
            foreach (var a in l)
                try { a(); } catch (Exception e) { Debug.LogException(e); }
            if (p.birak && Kurulu != p.v) Birak(p.v); // yüklenirken vazgeçilmişti
        }

        /// Eşzamanlı hazırlık (yalnız test aracı ve yedek yol): yüklemeyi başlatır ve bitmesini bekler.
        public static void HazirlaBekle(BolumVerisi v)
        {
            if (v == null) return;
            Hazirla(v);
            if (paketler.TryGetValue(v, out var p))
            {
                foreach (var t in p.h.Values) if (t.IsValid() && !t.IsDone) t.WaitForCompletion();
                if (p.desen.IsValid() && !p.desen.IsDone) p.desen.WaitForCompletion();
            }
        }

        /// Bölümün yüklü prefabı (kurulumda). Paket hazır değilse eşzamanlı tamamlanır (yedek yol).
        public static GameObject Prefab(BolumVerisi v, PrefabRef r)
        {
            if (v == null || PrefabRef.Bos(r)) return null;
            if (!paketler.TryGetValue(v, out var p)) { Hazirla(v); p = paketler[v]; }
            if (!p.h.TryGetValue(r.AssetGUID, out var t) || !t.IsValid()) return null;
            if (!t.IsDone) t.WaitForCompletion();
            return t.Status == AsyncOperationStatus.Succeeded ? t.Result : null;
        }

        /// Yalnız bu bölümün paketi kalır; öbürleri (önceki bölüm, kullanılmayan ön yükleme) bir an sonra bırakılır:
        /// eski bölümün nesneleri bu kare sonunda yok edilir, varlıkları onlardan önce gitmesin.
        public static void YalnizBunuTut(BolumVerisi v)
        {
            silinecek.Clear();
            foreach (var kv in paketler) if (kv.Key != v) silinecek.Add(kv.Key);
            if (silinecek.Count == 0) return;
            var liste = silinecek.ToArray(); var istekler = new int[liste.Length];
            for (int i = 0; i < liste.Length; i++) istekler[i] = paketler[liste[i]].istek;
            Tween.Delay(0.25f, () =>
            {
                for (int i = 0; i < liste.Length; i++)
                    if (liste[i] != Kurulu && paketler.TryGetValue(liste[i], out var p) && p.istek == istekler[i]) Birak(liste[i]);
            }, useUnscaledTime: true);
        }

        /// Şu an sahnede kurulu bölüm (bırakılmaz).
        public static BolumVerisi Kurulu { get; set; }

        static void Birak(BolumVerisi v)
        {
            if (!paketler.TryGetValue(v, out var p)) return;
            if (!p.hazir) { p.birak = true; return; } // yüklenirken bırakılmaz: bitince bırakılır
            paketler.Remove(v);
            foreach (var t in p.h.Values) if (t.IsValid()) Addressables.Release(t);
            p.h.Clear();
            if (p.desen.IsValid()) Addressables.Release(p.desen);
        }

        /// Menüde (2026-12-21): kurulu bölüm dahil hepsi bırakılır; yüklenmekte olan paket bitince bırakılır (yeniden istenmezse).
        public static void MenudeBirak()
        {
            Kurulu = null;
            silinecek.Clear(); silinecek.AddRange(paketler.Keys);
            foreach (var v in silinecek) Birak(v);
            silinecek.Clear();
        }

        /// Hepsini bırakır (oyundan çıkış / test).
        public static void HepsiniBirak()
        {
            foreach (var p in paketler.Values)
            {
                foreach (var t in p.h.Values) if (t.IsValid()) Addressables.Release(t);
                if (p.desen.IsValid()) Addressables.Release(p.desen);
            }
            paketler.Clear();
        }
    }
}
