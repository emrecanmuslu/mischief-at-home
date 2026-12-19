using System;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oynanma sırasıyla seviyeler (Resources/BolumListesi) ve dünya haritasındaki bölümleri (kullanıcı kararı 2026-12-13:
    /// dünya → bölümler → her bölümde seviyeler). Kod içinde "bolum" adı tarihsel olarak seviyeyi anlatır; harita gruplarına
    /// BolumGrubu denir.
    /// </summary>
    [CreateAssetMenu(menuName = "Yaramaz/Bölüm Listesi", fileName = "BolumListesi")]
    public class BolumListesi : ScriptableObject
    {
        public BolumVerisi[] bolumler;
        [Tooltip("Haritadaki bölümler: sırayla kaç seviye içerdikleri. Seviye sayısından fazlası 'Yakında' görünür.")]
        public BolumGrubu[] gruplar;
        [Tooltip("Dünyalar (Aşama 6, 2026-12-19): her dünya ardışık bölüm gruplarından oluşur (Dünya 1 = gruplar 0-4, Dünya 2 = 5-9, Dünya 3 = 10-14). " +
                 "Seviyeler bolumler dizisinde aynı sırayla ardışıktır; ilerleme tek sayaçtır (açık en son seviye), dünya bir öncekinin son seviyesi bitince açılır.")]
        public Dunya[] dunyalar;
        static BolumListesi ornek;
        public static BolumListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<BolumListesi>("BolumListesi");
    }

    [Serializable]
    public class Dunya
    {
        public Metin ad;
        [Tooltip("İlk bölüm grubunun sırası (gruplar dizisinde)")] public int ilkGrup;
        [Tooltip("Kaç bölüm grubu")] public int grupSayisi = 5;
        public Color renk = new(0.851f, 0.439f, 0.306f);
    }

    [Serializable]
    public class BolumGrubu
    {
        public Metin ad;
        [Tooltip("Bu bölümdeki seviye sayısı")]
        public int adet = 5;
        public Color renk = new(0.851f, 0.439f, 0.306f);
    }
}
