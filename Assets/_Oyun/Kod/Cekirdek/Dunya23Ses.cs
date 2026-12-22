using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Yaramaz
{
    /// <summary>
    /// Dünya 2/3 ses efektleri (Aşama 6, 2026-12-19): 14 mono ogg `Assets/_Oyun/Dunya23/Sesler/` içinde (pompa_bas ve fermuar_cek
    /// 2026-12-22'den beri gerçek kayıt: Freesound CC0, Tasarim/Ses_Kaynaklari.md), Resources dışında; Addressables
    /// grubu "Dunya23" (etiket "dunya23", adres = dosya adı, ör. "sfx_pompa_bas"). Dünya 1 oynanırken hiç yüklenmez: yeni mekanik
    /// bileşenleri ve pencereleri açılırken Hazirla() bir kez çağrılır (eşzamansız). Klip henüz gelmediyse yedek ortak ses çalar.
    /// Update yok; tek yükleme tutamağı, Birak() ile bellekten çıkar.
    /// </summary>
    public static class Dunya23Ses
    {
        public const string Etiket = "dunya23";
        static readonly Dictionary<string, AudioClip> klipler = new();
        static AsyncOperationHandle<IList<AudioClip>> tutamak;
        static bool yukleniyor;

        /// Sesleri (bir kez) yüklemeye başlar.
        public static void Hazirla()
        {
            if (yukleniyor || klipler.Count > 0 || !Application.isPlaying) return;
            yukleniyor = true;
            try
            {
                tutamak = Addressables.LoadAssetsAsync<AudioClip>(Etiket, k => { if (k != null) klipler[k.name] = k; });
                tutamak.Completed += o => { yukleniyor = false; if (o.Status != AsyncOperationStatus.Succeeded) Debug.LogWarning("[Dunya23Ses] yüklenemedi"); };
            }
            catch (System.Exception e) { yukleniyor = false; Debug.LogWarning("[Dunya23Ses] " + e.Message); }
        }

        /// Dünya 2/3'ten çıkınca (menü / Dünya 1) bellekten bırakır.
        public static void Birak()
        {
            klipler.Clear();
            if (tutamak.IsValid()) Addressables.Release(tutamak);
            tutamak = default; yukleniyor = false;
        }

        static AudioClip Bul(string ad)
        {
            if (klipler.Count == 0) Hazirla();
            return klipler.TryGetValue("sfx_" + ad, out var k) ? k : null;
        }

        /// Arayüz (pencere) sesi; klip yoksa yedek ortak ses.
        public static void Cal(string ad, Ses.Tur yedek, float ses = 1f, float perde = 1f)
        {
            var k = Bul(ad);
            // pencere sesleri dünya sesi gibi gür hazırlanmış (etkin RMS −12…−19): arayüz düzeyine ×0,6 (mobil test 3 ses dengesi)
            if (k != null) Ses.Klip(k, ses * 0.6f, perde); else Ses.Cal(yedek, ses, perde);
        }

        /// Dünya sesi (3B, kaynağın yerinden); klip yoksa yedek ortak ses.
        public static void Cal3B(string ad, Ses.Tur yedek, Vector3 konum, float ses = 1f, float perde = 1f, float erisim = 12f)
        {
            var k = Bul(ad);
            if (k != null) Ses.Klip3B(k, konum, ses, perde, erisim); else Ses.Cal3B(yedek, konum, ses, perde, erisim);
        }
    }
}
