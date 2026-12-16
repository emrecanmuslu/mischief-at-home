using System;
using UnityEngine;

namespace Yaramaz
{
    /// Meta ev eşyasının oturabileceği yüzeyler (birden çok olabilir).
    [Flags] public enum EvYuzey { Zemin = 1, Duvar = 2, Ust = 4 }

    /// Meta ev (Tasarim/Meta_Ev_Plani.md): satın alınıp odaya yerleştirilen bir eşya. Model Resources yolundan yalnız
    /// Düzenle ekranında ya da menüdeki etkin odada yüklenir (menü hafif kalır).
    [CreateAssetMenu(menuName = "Yaramaz/Ev Eşyası")]
    public class EvEsyasi : ScriptableObject
    {
        [Tooltip("Kalıcı kimlik (kayıt anahtarı); değişmez.")] public string kimlik;
        [Tooltip("Dil anahtarı (ev.esya.*) ve Türkçe adı.")] public string adAnahtar, adTr;
        [Min(0)] public int fiyat = 2;
        public EvYuzey yuzey = EvYuzey.Zemin;
        [Tooltip("Izgara izi (hücre; x en, y derinlik). Duvar eşyasında y = yükseklik.")] public Vector2Int iz = new(1, 1);
        [Tooltip("Üstüne başka eşya konabilir (masa, raf, dolap).")] public bool ustuneKonur;
        [Tooltip("Üst yüzeyin yerden yüksekliği (m), ustuneKonur için.")] public float ustYukseklik = 0.8f;
        [Tooltip("Odanın çapa eşyası: önce bu alınır, öbürleri ondan sonra açılır.")] public bool capa;
        [Tooltip("Model: Resources altındaki prefab/model yolu (ör. Ev/Modeller/Ocak).")] public string model;
        [Tooltip("Katalog kartındaki küçük resim (Resources yolu).")] public string resim;

        public string Ad => Dil.T(adAnahtar, adTr);
    }
}
