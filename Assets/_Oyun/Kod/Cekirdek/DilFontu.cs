using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Yaramaz
{
    /// <summary>
    /// Baloo yalnız Latin harfli: Rusça, Japonca, Korece ve Çince için seçili dilin yedek yazı tipi (Noto Sans, OFL) ana yazı
    /// tiplerinin yedek listesine eklenir (2026-12-14). Yedekler durağan atlastır (Assets/_Oyun/DilFontlari/Dil_&lt;kod&gt;).
    /// 2026-12-16 (boyut): fontlar oyunun içinde değil, mağazanın isteğe bağlı paketinde (≈35 MB): Android'de Play Asset
    /// Delivery (Addressables grubu "Dil_&lt;kod&gt;", isteğe bağlı), iOS'ta On-Demand Resources (etiket "dil_&lt;kod&gt;").
    /// Dil seçilince indirilir/yüklenir; inene dek yazılar ana yazı tipiyle görünür, inince bütün yazılar yeniden çizilir.
    /// </summary>
    public static class DilFontu
    {
        static TMP_FontAsset ekli; static string istenen, yukleniyor;
        static AsyncOperationHandle<TMP_FontAsset> tutamak;
#if UNITY_IOS && !UNITY_EDITOR
        static AssetBundle paket; static UnityEngine.iOS.OnDemandResourcesRequest odr;
#endif

        public static bool Gerekli(string kod) => kod == "ru" || kod == "ja" || kod == "ko" || kod == "zh-Hans";

        public static void Uygula(string kod)
        {
            istenen = Gerekli(kod) ? kod : null;
            if (istenen == null) { Tak(null); Birak(); return; }
            if (ekli != null && ekli.name == "Dil_" + istenen) return;
            if (yukleniyor == istenen) return;
            Yukle(istenen);
        }

        static void Yukle(string kod)
        {
            yukleniyor = kod;
#if UNITY_IOS && !UNITY_EDITOR
            string etiket = "dil_" + kod.ToLowerInvariant();
            var yeniOdr = UnityEngine.iOS.OnDemandResources.PreloadAsync(new[] { etiket });
            yeniOdr.completed += _ =>
            {
                if (!string.IsNullOrEmpty(yeniOdr.error)) { Debug.LogWarning("[DilFontu] ODR: " + yeniOdr.error); yukleniyor = null; yeniOdr.Dispose(); return; }
                var ai = AssetBundle.LoadFromFileAsync("res://" + etiket);
                ai.completed += __ =>
                {
                    if (ai.assetBundle == null) { yukleniyor = null; return; }
                    var ri = ai.assetBundle.LoadAssetAsync<TMP_FontAsset>("Dil_" + kod);
                    ri.completed += ___ =>
                    {
                        if (istenen != kod && ai.assetBundle != paket) { if (yukleniyor == kod) yukleniyor = null; ai.assetBundle.Unload(true); yeniOdr.Dispose(); return; } // O4: dil değişti
                        var eskiPaket = paket; var eskiOdr = odr;
                        paket = ai.assetBundle; odr = yeniOdr;
                        Geldi(kod, ri.asset as TMP_FontAsset);
                        if (eskiPaket != null && eskiPaket != paket) eskiPaket.Unload(true);
                        if (eskiOdr != null && eskiOdr != odr) eskiOdr.Dispose();
                    };
                };
            };
#else
            var h = Addressables.LoadAssetAsync<TMP_FontAsset>("Dil_" + kod);
            // O4 (kod incelemesi 2026-12-22): sıra dışı biten yükleme takılı fontun tutamağını bırakmaz; başarısızlıkta tutamak
            // bırakılır ve dil hâlâ isteniyorsa 5 sn sonra yeniden denenir (ağsız ilk deneme oturum boyu eksik glif bırakmasın).
            h.Completed += o =>
            {
                if (yukleniyor == kod) yukleniyor = null;
                if (o.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogWarning("[DilFontu] yüklenemedi: " + kod);
                    if (o.IsValid()) Addressables.Release(o);
                    if (istenen == kod) PrimeTween.Tween.Delay(5f, () => { if (istenen == kod && (ekli == null || ekli.name != "Dil_" + kod)) Uygula(kod); }, useUnscaledTime: true);
                    return;
                }
                if (istenen != kod) { Addressables.Release(o); return; } // bu arada dil değişti: takılı fonta dokunma
                var eski = tutamak; tutamak = o;
                Geldi(kod, o.Result);
                if (eski.IsValid()) Addressables.Release(eski);
            };
#endif
        }

        static void Geldi(string kod, TMP_FontAsset f)
        {
            yukleniyor = null;
            if (istenen != kod) return; // bu arada dil değişti
            Tak(f);
        }

        static void Tak(TMP_FontAsset yeni)
        {
            var ay = ArayuzAyarlari.Ornek;
            if (ay == null || yeni == ekli) return;
            var ana = new List<TMP_FontAsset>(2);
            if (ay.baslikYazi != null) ana.Add(ay.baslikYazi);
            if (ay.govdeYazi != null && ay.govdeYazi != ay.baslikYazi) ana.Add(ay.govdeYazi);
            foreach (var f in ana)
            {
                if (f.fallbackFontAssetTable == null) f.fallbackFontAssetTable = new List<TMP_FontAsset>();
                // önceki dilin yedeği (editörde asset'e yazılı kalmış olanı da) çıkar
                f.fallbackFontAssetTable.RemoveAll(x => x == null || x.name.StartsWith("Dil_"));
                if (yeni != null) f.fallbackFontAssetTable.Insert(0, yeni);
            }
            ekli = yeni;
            // açık yazılar yeni yedekle yeniden çizilsin
            foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) t.SetAllDirty();
        }

        /// Latin dile dönüldü: önceki dilin atlası bellekten çıkar (2048'lik atlaslar birikmesin).
        static void Birak()
        {
            if (tutamak.IsValid()) { Addressables.Release(tutamak); tutamak = default; }
#if UNITY_IOS && !UNITY_EDITOR
            if (paket != null) { paket.Unload(true); paket = null; }
            odr?.Dispose(); odr = null;
#endif
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { ekli = null; istenen = yukleniyor = null; tutamak = default; }
    }
}
