using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Gölgelendirici ısıtma (performans paketi 2, 2026-12-21): oyunun kullandığı gölgelendirici çeşitlemeleri
    /// (Resources/Performans/ShaderIsitma.shadervariants; editörde Yaramaz/Performans menüsüyle 120 seviye oynatılarak kaydedilir)
    /// ilk bölüm yükleme örtüsü açıkken her karede birkaç tane derlenir; ilk kez görünen eşya / efekt oyunda takılmaz.
    /// Örtü erken kalkarsa kalan bir sonraki yüklemede sürer. Liste yoksa hiçbir şey yapmaz.
    /// </summary>
    public static class ShaderIsitma
    {
        public const string Yol = "Performans/ShaderIsitma";
        static ShaderVariantCollection liste; static bool yuklendi;
        public static bool Bitti { get; private set; }

        /// Bir kare kadar ısıtır (yükleme örtüsü altında çağrılır).
        public static void Adim(int adet = 12)
        {
            if (Bitti) return;
            if (!yuklendi)
            {
                yuklendi = true;
                liste = Resources.Load<ShaderVariantCollection>(Yol);
                if (liste == null) { Bitti = true; return; }
            }
            if (liste.WarmUpProgressively(adet)) { Bitti = true; liste = null; }
        }
    }
}
