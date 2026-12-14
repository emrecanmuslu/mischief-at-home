using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Baloo yalnız Latin harfli: Rusça, Japonca, Korece ve Çince için seçili dilin yedek yazı tipi (Noto Sans, OFL) ana yazı
    /// tiplerinin yedek listesine eklenir (2026-12-14). Yedekler durağan atlastır (yalnız tablodaki harfler; editörde
    /// "Yaramaz/Dil yazı tiplerini üret" ile Resources/Fontlar/Dil_&lt;kod&gt;), yalnız o dil seçilince yüklenir.
    /// </summary>
    public static class DilFontu
    {
        static TMP_FontAsset ekli;

        public static void Uygula(string kod)
        {
            var ay = ArayuzAyarlari.Ornek;
            if (ay == null) return;
            var ana = new List<TMP_FontAsset>(2);
            if (ay.baslikYazi != null) ana.Add(ay.baslikYazi);
            if (ay.govdeYazi != null && ay.govdeYazi != ay.baslikYazi) ana.Add(ay.govdeYazi);
            TMP_FontAsset yeni = null;
            if (kod == "ru" || kod == "ja" || kod == "ko" || kod == "zh-Hans") yeni = Resources.Load<TMP_FontAsset>("Fontlar/Dil_" + kod);
            if (yeni == ekli && ekli != null) return;
            foreach (var f in ana)
            {
                if (f.fallbackFontAssetTable == null) f.fallbackFontAssetTable = new List<TMP_FontAsset>();
                // önceki dilin yedeği (editörde asset'e yazılı kalmış olanı da) çıkar
                f.fallbackFontAssetTable.RemoveAll(x => x == null || x.name.StartsWith("Dil_"));
                if (yeni != null && !f.fallbackFontAssetTable.Contains(yeni)) f.fallbackFontAssetTable.Insert(0, yeni);
            }
            var eski = ekli;
            ekli = yeni;
            // önceki dilin atlası bellekten çıkar (2026-12-14 performans: 2048'lik atlaslar birikmesin); gerekirse Resources yeniden yükler
            if (eski != null && eski != yeni && eski.atlasTextures != null)
                foreach (var t in eski.atlasTextures) if (t != null) Resources.UnloadAsset(t);
            // açık yazılar yeni yedekle yeniden çizilsin
            foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) t.SetAllDirty();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { ekli = null; }
    }
}
