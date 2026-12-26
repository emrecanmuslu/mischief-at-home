using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ekranların üst çubuğu için ortak ölçüler (2026-12-26, Evim hizalama): ana menü, Bölümler haritası ve Evim aynı geri düğmesi,
    /// başlık hapı, sayaç ve "+" rozetini aynı boy, aynı yer ve aynı kenar boşluğuyla kullanır. Değerler 1080 genişlikli tuval
    /// birimindedir (CanvasScaler 1080×1920, match 0: ana menü ve harita tuvali). Başka eşleme kullanan bir tuvalde (Mekanik.Katman,
    /// match 0.5) üst çubuk <see cref="GenislikOlcegi"/> ile bu birime getirilir; böylece her ekranda piksel olarak birebir görünür.
    /// Yerler güvenli alanın tepesinden ölçülür (çubuklar GuvenliAlan altındadır).
    /// </summary>
    public static class ArayuzOlcu
    {
        /// Ortak ölçülerin tuval genişliği.
        public const float TuvalEn = 1080f;
        /// Ekran kenarı ile çubuk ögeleri arasındaki boşluk (sol ve sağ).
        public const float Kenar = 36f;
        /// Üst çubuğun orta çizgisi: güvenli alan tepesinden aşağı uzaklık. Geri, başlık ve sayaç bu çizgide ortalanır.
        public const float UstMerkez = 90f;
        /// Ana menünün kalp/yıldız/ipucu sırasının orta çizgisi (ana menü başlıksız olduğundan biraz daha yukarıda).
        public const float AnaMenuMerkez = 80f;

        /// Sol üst yuvarlak geri/ev düğmesi çapı ve simge boyu (çapın %48'i).
        public const float GeriCap = 120f, GeriSimge = GeriCap * 0.48f;

        /// Orta başlık hapı.
        public static readonly Vector2 Baslik = new(520f, 112f), BaslikYaziBoy = new(460f, 90f);
        public const float BaslikYaricap = 56f, BaslikYazi = 60f;

        /// Sağ üst sayaç (yıldız / ipucu) ve iki sayaç arası boşluk.
        public static readonly Vector2 Sayac = new(210f, 100f), SayacSimgeYer = new(-48f, 2f), SayacYaziYer = new(30f, 0f), SayacYaziBoy = new(100f, 80f);
        public const float SayacYaricap = 50f, SayacSimge = 64f, SayacYazi = 58f, SayacAra = 24f;

        /// Sayacın sol alt köşesindeki turuncu "+" rozeti (dokunuşu sayaç alır).
        public static readonly Vector2 ArtiYer = new(6f, 8f), ArtiYaziBoy = new(44f, 44f);
        public const float Arti = 48f, ArtiYaricap = 24f, ArtiYazi = 38f;

        /// Başlığın altındaki ilerleme rozeti (harita: albüm, Evim: eşya sayısı); orta çizgisi tepeden RozetMerkez aşağıda.
        public static readonly Vector2 Rozet = new(230f, 90f);
        public const float RozetMerkez = 205f, RozetYaricap = 45f, RozetSimge = 58f, RozetYazi = 46f;

        /// En küçük dokunma alanı (mobil test denetimi 2026-12-22).
        public const float DokunmaMin = 120f;

        /// Üst çubuğun alt kenarı (rozet dahil), tepeden.
        public static float UstAlt => RozetMerkez + Rozet.y * 0.5f;

        /// Verilen tuvalde 1 ortak birimin kaç tuval birimi ettiği (tuval genişliği / 1080). match 0 tuvalde 1.
        public static float Carpan(RectTransform tuval)
        {
            float w = tuval != null ? tuval.rect.width : TuvalEn;
            return w > 100f ? w / TuvalEn : 1f;
        }
    }
}
