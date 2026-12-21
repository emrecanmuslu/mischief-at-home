using System;
using UnityEngine;

namespace Yaramaz
{
    /// Duvar kâğıdı / desen (2026-12-21, kullanıcı onaylı; GDD "Duvar renk ve desenleri"). Doku ve malzeme Addressables'ta
    /// ("Duvar_Desen" grubu, adres "Duvar/<kimlik>", gölgelendirici Yaramaz/DuvarDesen: dünya uzayında döşenir). Bölümde
    /// BolumVerisi.duvarDesen ile (editör bağlar), Evim'de Kâğıt sekmesinden yıldızla alınıp seçilir (bir kez alınan her odada).
    [Serializable] public class DuvarDesen
    {
        public string kimlik;
        [Min(0)] public int fiyat;
        [Tooltip("Karo ölçüsü (U, V metre); lambri gibi tek boy desenlerde V = 2,7")] public Vector2 karo = new(0.5f, 0.5f);
        [Tooltip("Yakıştığı oda tipleri (bölüm bağlama havuzu)")] public string[] odalar;
        [Tooltip("Ortalama renk (okunurluk denetimi)")] public Color ortalama;
        [Tooltip("Motif kontrastı (parlaklık %5–%95 aralığı)")] public float kontrast;
        [Tooltip("Evim Kâğıt kartı resmi")] public Sprite kart;
        public string Adres => "Duvar/" + kimlik;
        public string Ad => DuvarDesenListesi.Ad(kimlik);
    }
}
