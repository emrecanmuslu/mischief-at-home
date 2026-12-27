using UnityEngine;

namespace Yaramaz.Editor
{
    /// Seviye 45 bitişi (kullanıcı kararı 2026-12-27): balkon korkuluğuna kelepçeyle takılı açık kuş yemliği, ona konan iki serçe ve yem kabının
    /// durduğu küçük yuvarlak bistro balkon masası (Blender: Araclar/Blender/dunya2/uret_d2_s45.py).
    public static partial class SahneKurucu
    {
        /// Açık kuş yemliği (36 × 22 cm, iki demir kelepçe): kök kelepçe tabanında (korkuluğun küpeşte üstü); uzun kenarı yerel x, önü (tünek,
        /// tabela) -z. Tepsinin üstünde yem yuvası ("yemlik", yem kabı kabul); yem dökülünce yığın
        /// ve tohumlar belirir, iki serçe (başta gizli) dışarıdan uçup gelir ve yem yığınının iki ucuna konar (KusYemligiAkisi).
        static void D2AcikYemlik()
        {
            var k = YpKok("D2_AcikYemlik"); int kat = k.gameObject.layer;
            var m = D23Model(k, "D2_AcikYemlik");
            var yemP = D23Parca(m, "Yem", "D2_AcikYemlik"); var tohumP = D23Parca(m, "Tohum", "D2_AcikYemlik");
            // çarpışma tepsi gövdesi (yem/tohum başta gizli)
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0f, 0.035f, -0.03f); c.size = new Vector3(0.37f, 0.06f, 0.23f);
            var yuva = D23Yuva(k, "YemYeri", "yemlik", new Vector3(0f, 0.065f, -0.03f), 0.22f, "kusYemi", "yem");
            var akis = k.gameObject.AddComponent<KusYemligiAkisi>(); // kendisi Etkilesimli (çocuğun hedefi; yaklaşma yanı geçitten)
            akis.kimlik = "acikYemlik"; akis.yuva = yuva; akis.yem = yemP; akis.tohum = tohumP;
            var konma = new[] { (new Vector3(-0.115f, 0.048f, -0.045f), 205f), (new Vector3(0.115f, 0.048f, -0.03f), 125f) }; // yem yığınının iki ucunda, birbirinden uzağa bakar (iç içe girmez); KAM 2'den bakınca (kamera yerel ~132°) yarı dönük
            akis.kuslar = new Transform[konma.Length]; akis.konmaYeri = new Transform[konma.Length]; akis.kanatlar = new Transform[konma.Length * 2];
            for (int i = 0; i < konma.Length; i++)
            {
                var (p, a) = konma[i];
                var ky = Bos("KonmaYeri" + i, k, p, kat); ky.localRotation = Quaternion.Euler(0f, a, 0f);
                var kus = Bos("Serce" + i, k, p, kat); kus.localRotation = ky.localRotation; kus.localScale = Vector3.one * 1.35f;
                var sm = D23Model(kus, "D2_Serce", Vector3.zero, 180f); // model önü -z: kökün +z'si gaga yönü olsun
                foreach (var col in sm.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col);
                for (int s = 0; s < 2; s++)
                {
                    var kanat = D23Parca(sm, s == 0 ? "KanatSol" : "KanatSag", "D2_Serce"); if (kanat == null) continue;
                    var mr = kanat.GetComponent<MeshRenderer>();
                    float x = mr != null ? sm.InverseTransformPoint(mr.bounds.center).x : (s == 0 ? -1f : 1f);
                    var mentese = Bos(x < 0f ? "MenteseEksi" : "MenteseArti", sm, Vector3.zero, kat);
                    mentese.localPosition = new Vector3(Mathf.Sign(x) * 0.03f, 0.076f, 0f);
                    kanat.SetParent(mentese, true);
                    akis.kanatlar[i * 2 + (x < 0f ? 0 : 1)] = mentese; // [eksi x, artı x]: Kanat() eksi tarafı -a, artı tarafı +a çevirir
                }
                akis.kuslar[i] = kus; akis.konmaYeri[i] = ky;
            }
            D23Kaydet(k, "Esya/D2_AcikYemlik");
        }

        /// Balkon masası: Ø 68 cm, 72 cm yüksek yuvarlak bistro masası; dövme demir üç kıvrık ayak, oluklu ahşap tabla (Seviye 45'te yem kabı üstünde durur).
        static void D2BalkonMasasi() => D23Dekor("D2_BalkonMasasi");
    }
}
