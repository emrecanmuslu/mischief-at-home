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
