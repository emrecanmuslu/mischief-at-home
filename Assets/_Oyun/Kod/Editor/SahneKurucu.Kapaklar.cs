using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Boş dolap kapakları da açılır (kullanıcı kuralı 2026-12-15: oyundaki bütün dolapların kapak ve çekmeceleri, içi boş olsa da
    /// açılabilir). Prefab kaydedilirken (Kaydet) adı kapak olan, henüz Acilir olmayan parçalar menteşeli Acilir'e çevrilir:
    /// menteşe kulbun karşı kenarında (kulp yoksa sol kenar), kapak dışa (ön yüze) açılır; fırın kapağı alt kenardan öne yatar.
    /// İç hacmi yoktur (içine eşya kilitlemez). Dokununca yakın bakış açılmadan doğrudan açılır/kapanır.
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Regex KapakAdi = new(@"^(DolapKapagi\d*|KapakUst|KapakAlt|FirinKapak|Kapak|Kanat|BuzdolabiKapak\w*)$");

        static void KapaklariAcilirYap(Transform kok)
        {
            if (kok.name == "Bahce") return; // bahçe: panjur kanatları dolap kapağı değil
            var adaylar = new System.Collections.Generic.List<Transform>();
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
                if (t != kok && KapakAdi.IsMatch(t.name) && t.GetComponent<Renderer>() != null && t.GetComponentInParent<Acilir>(true) == null
                    && t.GetComponentInParent<SurukleEsya>(true) == null) adaylar.Add(t); // taşınır eşyanın modelindeki "Kapak/Kanat" parçası dolap kapağı değil (2026-12-15)
            int n = 0;
            foreach (var kapak in adaylar) KapakAcilir(kok, kapak, n++);
        }

        static void KapakAcilir(Transform kok, Transform kapak, int sira)
        {
            var ust = kapak.parent;
            var b = YerelSinir(ust, kapak);
            if (b.size.y < b.size.z * 1.5f) return; // yatay kapak (klozet, akvaryum, sebil kapağı): dolap kapağı değil
            // gövdenin ortası: kapak hangi yüzde (ön -z ya da +z)
            var govde = YerelSinir(ust, ust);
            float on = b.center.z <= govde.center.z ? 1f : -1f;
            // kapakla birlikte dönen parçalar: kapağın önünde ve sınırı içinde duran kardeşler (kulp, cam, mıknatıs, süs);
            // etkileşimli olanlar (eşya, yuva) bağlanmaz. Kulp: bunlardan adı Kulp/Kol olan.
            var ekler = new System.Collections.Generic.List<Transform>(); Transform kulp = null; float enYakin = float.MaxValue;
            foreach (Transform c in ust)
            {
                if (c == kapak || c.GetComponentInChildren<Etkilesimli>(true) != null || c.GetComponentInChildren<Yuva>(true) != null) continue;
                if (c.GetComponentInChildren<Renderer>(true) == null || KapakAdi.IsMatch(c.name)) continue;
                var cb = YerelSinir(ust, c);
                if (Mathf.Abs(cb.center.x - b.center.x) > b.extents.x + 0.06f || Mathf.Abs(cb.center.y - b.center.y) > b.extents.y + 0.06f) continue;
                if ((cb.center.z - b.center.z) * on > 0.015f) continue; // kapağın arkasında (gövdede)
                if (cb.size.x > b.size.x * 1.2f || cb.size.y > b.size.y * 1.2f) continue; // kapaktan büyük: gövde parçası
                ekler.Add(c);
                if (c.name.Contains("Kulp") || c.name.StartsWith("Kol") || c.name.Contains("Kol"))
                {
                    float d = (cb.center - b.center).sqrMagnitude;
                    if (d < enYakin) { enYakin = d; kulp = c; }
                }
            }
            bool firin = kapak.name == "FirinKapak";
            var mentese = new GameObject("Mentese_" + kapak.name).transform;
            mentese.SetParent(ust, false);
            mentese.localRotation = Quaternion.identity;
            Vector3 acik;
            if (firin)
            {
                mentese.localPosition = new Vector3(b.center.x, b.min.y, b.center.z);
                acik = new Vector3(-80f * on, 0, 0);
            }
            else
            {
                bool solMentese = kulp == null || YerelSinir(ust, kulp).center.x > b.center.x;
                mentese.localPosition = new Vector3(solMentese ? b.min.x : b.max.x, b.center.y, b.center.z);
                acik = new Vector3(0, (solMentese ? 105f : -105f) * on, 0);
            }
            IcGorunum(ust, kapak.name, b, on);
            kapak.SetParent(mentese, true);
            foreach (var e in ekler) e.SetParent(mentese, true);
            if (kapak.GetComponent<Collider>() == null) kapak.gameObject.AddComponent<BoxCollider>();
            var a = mentese.gameObject.AddComponent<Acilir>();
            a.kimlik = "kapak_" + kok.name + "_" + sira; a.tur = Acilir.Tur.Kapak; a.parca = mentese; a.acikDonus = acik;
            a.icMerkez = Vector3.zero; a.icBoyut = Vector3.zero; a.sure = firin ? 0.45f : 0.35f;
        }

        /// Dolu gövdeli cihazlarda (fırın, buzdolabı) kapağın arkasına iç görünüm: kapak açılınca düz duvar yerine hazne/raflar.
        /// Kapalıyken kapağın arkasında kalır, görünmez. Dolap gövdeleri zaten içi boş (Govde): onlara eklenmez.
        static void IcGorunum(Transform ust, string ad, Bounds b, float on)
        {
            bool firin = ad == "FirinKapak", buz = ad == "KapakUst" || ad == "KapakAlt", kanat = ad == "Kanat";
            if (!firin && !buz && !kanat) return;
            float z = (on > 0 ? b.max.z : b.min.z) - on * 0.002f; // kapağın kalınlığının arka kısmı: kapalıyken kapağın içinde kalır
            var w = b.size.x * 0.86f; var h = b.size.y * 0.8f;
            if (firin)
            {
                Kutu(ust, "FirinIci", new Vector3(w, h, 0.006f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.16f, 0.13f, 0.12f), new Vector3(b.center.x, b.center.y, z));
                Kutu(ust, "FirinIzgara", new Vector3(w * 0.9f, 0.012f, 0.02f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.55f, 0.55f, 0.56f), new Vector3(b.center.x, b.center.y - h * 0.05f, z - on * 0.01f));
                Kutu(ust, "FirinIsik", new Vector3(0.05f, 0.03f, 0.008f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.85f, 0.55f), new Vector3(b.center.x + w * 0.38f, b.center.y + h * 0.4f, z - on * 0.004f));
                return;
            }
            if (kanat)
            {
                // gardırop: koyu ahşap iç, askı çubuğu, iki askı
                Kutu(ust, "GardiropIci", new Vector3(w, h, 0.006f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.42f, 0.30f, 0.21f), new Vector3(b.center.x, b.center.y, z));
                Kutu(ust, "AskiCubugu", new Vector3(w * 0.95f, 0.02f, 0.02f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.75f, 0.72f, 0.66f), new Vector3(b.center.x, b.min.y + b.size.y * 0.78f, z - on * 0.014f));
                Kutu(ust, "GardiropRaf", new Vector3(w * 0.95f, 0.014f, 0.025f), 0.2f, Kutu3B.Malzeme.Duz, new Color(0.52f, 0.38f, 0.27f), new Vector3(b.center.x, b.min.y + b.size.y * 0.25f, z - on * 0.012f));
                return;
            }
            Kutu(ust, "BuzIci" + ad, new Vector3(w, h, 0.006f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.86f, 0.92f, 0.95f), new Vector3(b.center.x, b.center.y, z));
            int raf = ad == "KapakUst" ? 2 : 3;
            for (int i = 1; i <= raf; i++)
                Kutu(ust, "BuzRaf", new Vector3(w * 0.96f, 0.012f, 0.025f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.97f, 0.98f, 1f), new Vector3(b.center.x, b.min.y + b.size.y * i / (raf + 1f), z - on * 0.012f));
        }

        /// Bir parçanın (çocuklarıyla) çizilen sınırı, 'uzay'ın yerel ekseninde.
        static Bounds YerelSinir(Transform uzay, Transform parca)
        {
            bool ilk = true; var s = new Bounds();
            foreach (var r in parca.GetComponentsInChildren<Renderer>(true))
            {
                var lb = r.localBounds; var m = uzay.worldToLocalMatrix * r.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var p = m.MultiplyPoint3x4(lb.center + Vector3.Scale(lb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                    if (ilk) { s = new Bounds(p, Vector3.zero); ilk = false; } else s.Encapsulate(p);
                }
            }
            return s;
        }

        /// Var olan prefablara uygular (yeniden kurmadan).
        [MenuItem("Yaramaz/Boş kapakları açılır yap")]
        public static string KapaklariUygula()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { $"{Kok}/Prefablar/Mobilya", $"{Kok}/Prefablar/Oda" }))
            {
                var yol = AssetDatabase.GUIDToAssetPath(g);
                var kok = PrefabUtility.LoadPrefabContents(yol);
                int once = kok.GetComponentsInChildren<Acilir>(true).Length;
                KapaklariAcilirYap(kok.transform);
                int sonra = kok.GetComponentsInChildren<Acilir>(true).Length;
                if (sonra != once) { PrefabUtility.SaveAsPrefabAsset(kok, yol); sb.AppendLine(yol + " +" + (sonra - once)); }
                PrefabUtility.UnloadPrefabContents(kok);
            }
            return sb.ToString();
        }
    }
}
