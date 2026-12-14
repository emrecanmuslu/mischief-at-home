using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kırılma/saçılma efekti: havuzdan alınan küçük yuvarlak parçalar seker, yere düşüp küçülerek kaybolur.
    /// Update yok; her parça tek tween dizisi.
    /// </summary>
    public static class Parcacik
    {
        static readonly List<Kutu3B> havuz = new();
        static Transform kok;
        static readonly Vector3[] Boylar = { new(0.075f, 0.04f, 0.06f), new(0.055f, 0.055f, 0.035f), new(0.045f, 0.025f, 0.055f) }; // 0,35 m vazoya göre

        public static void Sac(Vector3 merkez, Color renk, int adet = 12, float guc = 1f)
        {
            if (kok == null) { kok = new GameObject("Parcaciklar").transform; havuz.Clear(); }
            for (int i = 0; i < adet; i++)
            {
                var k = Al();
                var t = k.transform;
                // sabit üç boy: mesh önbelleği büyümesin
                k.boyut = Boylar[i % Boylar.Length]; k.kose = 0.35f; float b = k.boyut.x;
                var c = Color.Lerp(renk, Color.white, Random.Range(0f, 0.25f)); k.renk = c; k.Kur();
                t.position = merkez; t.rotation = Random.rotation; t.localScale = Vector3.one;
                k.gameObject.SetActive(true);
                var yon = Random.insideUnitCircle.normalized * Random.Range(0.4f, 1.1f) * guc;
                var tepe = merkez + new Vector3(yon.x * 0.5f, Random.Range(0.4f, 0.9f) * guc, yon.y * 0.5f);
                var son = new Vector3(merkez.x + yon.x, b * 0.4f, merkez.z + yon.y);
                Sequence.Create()
                    .Chain(Tween.Position(t, tepe, 0.22f, Ease.OutQuad))
                    .Group(Tween.Rotation(t, Random.rotation, 0.5f))
                    .Chain(Tween.Position(t, son, 0.28f, Ease.InQuad))
                    .Chain(Tween.Scale(t, Vector3.zero, 0.35f, Ease.InBack, startDelay: 0.7f))
                    .ChainCallback(() => k.gameObject.SetActive(false));
            }
        }

        /// Yükselen yumuşak bulut tutamları (2026-12-15: pudra, un, buhar, köpük): aynı havuzdan, yuvarlak köşeli keçe topakları
        /// (yassı disk değil); büyüyerek yükselir, söner. yukari: yükselme (m), yayilma: yana dağılma (m).
        public static void Tutam(Vector3 merkez, Color renk, int adet, float yukari = 0.6f, float yayilma = 0.35f, float boy = 0.09f, float sure = 1.1f)
        {
            if (kok == null) { kok = new GameObject("Parcaciklar").transform; havuz.Clear(); }
            for (int i = 0; i < adet; i++)
            {
                var k = Al(); var t = k.transform;
                float b = boy * Random.Range(0.75f, 1.25f);
                k.boyut = Boylar[1] * (b / 0.055f); k.kose = 0.5f;
                k.renk = Color.Lerp(renk, Color.white, Random.Range(0f, 0.2f)); k.Kur();
                var bas = merkez + new Vector3(Random.Range(-0.08f, 0.08f), Random.Range(0f, 0.06f), Random.Range(-0.08f, 0.08f));
                t.position = bas; t.rotation = Random.rotation; t.localScale = Vector3.one * 0.3f;
                k.gameObject.SetActive(true);
                var yon = Random.insideUnitCircle * yayilma;
                var son = bas + new Vector3(yon.x, yukari * Random.Range(0.6f, 1.2f), yon.y);
                float s = sure * Random.Range(0.8f, 1.2f), gec = i * 0.025f;
                Sequence.Create()
                    .Chain(Tween.Position(t, son, s, Ease.OutQuad, startDelay: gec))
                    .Group(Tween.Scale(t, Vector3.one * Random.Range(1.1f, 1.6f), s * 0.45f, Ease.OutBack, startDelay: gec))
                    .Insert(gec + s * 0.55f, Tween.Scale(t, Vector3.zero, s * 0.45f, Ease.InQuad))
                    .ChainCallback(() => k.gameObject.SetActive(false));
            }
        }

        /// Uçan tek topak (2026-12-15, akış mekaniği): a'dan b'ye "kavis" yüksekliğinde yay çizerek gider, sonunda söner
        /// (hava nefesi, hortum suyu damlası). Aynı havuzdan.
        public static void Ucur(Vector3 a, Vector3 b, Color renk, float boy = 0.05f, float sure = 0.45f, float kavis = 0f)
        {
            if (kok == null) { kok = new GameObject("Parcaciklar").transform; havuz.Clear(); }
            var k = Al(); var t = k.transform;
            k.boyut = Boylar[1] * (boy / 0.055f); k.kose = 0.5f; k.renk = renk; k.Kur();
            t.position = a; t.rotation = Random.rotation; t.localScale = Vector3.one * 0.6f;
            k.gameObject.SetActive(true);
            var orta = (a + b) * 0.5f + Vector3.up * kavis;
            Sequence.Create()
                .Chain(Tween.Position(t, orta, sure * 0.5f, kavis > 0f ? Ease.OutQuad : Ease.Linear))
                .Group(Tween.Scale(t, Vector3.one * 1.3f, sure))
                .Chain(Tween.Position(t, b, sure * 0.5f, kavis > 0f ? Ease.InQuad : Ease.Linear))
                .Chain(Tween.Scale(t, Vector3.zero, 0.12f))
                .ChainCallback(() => k.gameObject.SetActive(false));
        }

        static Kutu3B Al()
        {
            foreach (var k in havuz) if (k != null && !k.gameObject.activeSelf) return k;
            var g = new GameObject("Parca", typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(kok, false); g.SetActive(false);
            var yeni = g.AddComponent<Kutu3B>(); yeni.malzeme = Kutu3B.Malzeme.Plastik; yeni.golgeVer = false;
            havuz.Add(yeni);
            return yeni;
        }
    }
}
