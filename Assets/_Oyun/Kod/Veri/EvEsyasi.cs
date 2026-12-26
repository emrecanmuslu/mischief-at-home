using System;
using UnityEngine;

namespace Yaramaz
{
    /// Meta ev eşyasının oturabileceği yüzeyler (birden çok olabilir).
    [Flags] public enum EvYuzey { Zemin = 1, Duvar = 2, Ust = 4 }

    /// Düzenle çekmecesinin sekmeleri (tur 9 · A): Mobilya, Süs, Duvar, Zemin (halı/kilim).
    public enum EvKategori { Mobilya, Sus, Duvar, Zemin }

    /// Meta ev (Tasarim/Meta_Ev_Plani.md): satın alınıp odaya yerleştirilen bir eşya. Eşyalar odalarının içinde durur; oda
    /// varlığı Resources/Ev/Odalar'dan yalnız gerektiğinde yüklenir; model Addressables'ta (EvVarliklari), oda varlığı modeli belleğe çekmez.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Eşyası")]
    public class EvEsyasi : ScriptableObject
    {
        [Tooltip("Kalıcı kimlik (kayıt anahtarı); değişmez.")] public string kimlik;
        [Tooltip("Dil anahtarı (ev.esya.*) ve Türkçe adı.")] public string adAnahtar, adTr;
        [Min(0)] public int fiyat = 2;
        public EvYuzey yuzey = EvYuzey.Zemin;
        [Tooltip("Izgara izi (hücre; x en, y derinlik). Duvar eşyasında y = yükseklik.")] public Vector2Int iz = new(1, 1);
        [Tooltip("Üstüne başka eşya konabilir (masa, raf, dolap).")] public bool ustuneKonur;
        [Tooltip("Üst yüzeyin tabandan yüksekliği (m), ustuneKonur için. Editör aracı modelin gerçek yüzeyinden ölçer (yatakta yorgan, rafta raf tahtası).")] public float ustYukseklik = 0.8f;
        [Tooltip("Üst yüzeyin kullanılabilir dikdörtgeni (m; eşyanın kendi ekseninde, taban-orta noktasına göre x/z). Boşsa sınır kutusunun tepesi.")] public Rect ustAlan;
        [Tooltip("Odanın çapa eşyası: önce bu alınır, öbürleri ondan sonra açılır.")] public bool capa;
        [Tooltip("Model (seviyelerdeki prefab olabilir; oyun bileşenleri menüde sökülür). Addressables bağlantısı: Evim açılınca EvVarliklari yükler.")] public PrefabRef model;
        [Tooltip("Modelin dönüş/ölçek düzeltmesi.")] public Vector3 donus; public float olcek = 1f;
        [Tooltip("Katalog kartındaki küçük resim (editör aracı üretir).")] public Sprite resim;
        [Tooltip("Çekmece sekmesi.")] public EvKategori kategori;
        [Tooltip("Akşam/gece sıcak ışık yayar (lamba, TV, gece lambası); gerçek ışık değil, keçe parıltı.")] public bool isik;
        [Tooltip("Işığın tabandan yüksekliği (m).")] public float isikYukseklik = 1f;

        public string Ad => Dil.T(adAnahtar, adTr);
    }
}
