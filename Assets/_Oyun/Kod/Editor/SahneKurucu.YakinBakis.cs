using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// "Yakından bak" ekranı (kullanıcı kararı 2026-12-14): kutu açılışının parlayan keçe zemini (karartma, dönen ışınlar, parıltı),
    /// ortada 3B önizleme (YakinBakis kendi kamerasıyla dokuya çizer), altında ad, yetenek etiketleri, eylem düğmesi, sağ üstte çarpı.
    /// Önizleme katmanı 9 "Yakindan" (dünya kamerası çizmez).
    /// </summary>
    public static partial class SahneKurucu
    {
        static void YakinBakisKur(Transform tuval, OyunAkisi akis, Light gunes, Camera anaKam)
        {
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            foreach (var ad in new[] { "isin", "parilti", "el", "tekrar", "kapi", "kalp", "priz", "oynat", "kilit", "kapat" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }
            KatmanAdi(9, "Yakindan");
            anaKam.cullingMask &= ~(1 << 9);

            var yk = Bos2("YakinBakis", tuval); Doldur(yk);
            var kar = Resim(yk, "Karartma", null, new Color(0.13f, 0.08f, 0.05f, 0f), Vector2.zero, Vector2.zero);
            Doldur(kar.rectTransform); kar.raycastTarget = true; // dokunuşlar ekranı geçmez; boş yere dokunmak kapatır, kaydırmak çevirir
            var isin = Resim(yk, "Isin", Sprite_("Simgeler/isin"), new Color(1f, 0.86f, 0.55f, 0f), new Vector2(0, 200), new Vector2(1500, 1500));
            var par = Resim(yk, "Parilti", Sprite_("Simgeler/parilti"), new Color(1f, 0.93f, 0.7f, 0f), new Vector2(0, 200), new Vector2(900, 900));
            // keçe zemin halkası: nesne krem bir keçe yuvarlağın önünde durur (parıltının içinde)
            var oniz = Bos2("Onizleme", yk); Yerlestir(oniz, Orta, new Vector2(0, 200), new Vector2(820, 820));
            var ri = oniz.gameObject.AddComponent<RawImage>(); ri.raycastTarget = false;
            var adY = Yazi(yk, "Ad", null, "Vazo", 84, beyaz, true, new Vector2(0, -300), new Vector2(940, 130));
            adY.fontSizeMin = 44;
            // yetenek etiketleri (en çok 5): keçe hap, solda simge, yanında yazı (YakinBakis yazıya göre genişletip ortalar)
            var etiket = new RectTransform[5]; var etSim = new Image[5]; var etYazi = new TMP_Text[5];
            Color[] renk = { ay.camgobegi, ay.mor, ay.hardal, ay.kiremit, ay.turuncu };
            for (int i = 0; i < etiket.Length; i++)
            {
                var k = Kece(yk, "Etiket" + i, renk[i % renk.Length], new Vector2(360, 84), Orta, new Vector2(0, -420 - i * 100), 42);
                var kk = k.GetComponent<Kece>(); kk.dikis = false; kk.golgeKayma = 5; kk.Kur();
                etSim[i] = Simge(k, "Simge", "el", 56, new Vector2(-128, 0), beyaz);
                etYazi[i] = Yazi(k, "Yazi", null, "Taşınabilir", 40, beyaz, true, new Vector2(30, 2), new Vector2(240, 64));
                etiket[i] = k;
            }
            var ey = Kece(yk, "EylemDugmesi", ay.turuncu, new Vector2(520, 150), Orta, new Vector2(0, -660), 75);
            var eyY = Yazi(ey, "Yazi", null, "Aç", 72, beyaz, true, new Vector2(0, 4), new Vector2(460, 120));
            var eyD = DugmeYap(ey, false);
            var kp = YuvarlakDugme(yk, "KapatDugmesi", ay.kiremit, "kapat", 120, UstSag, new Vector2(-40 - 60, -190));
            var yard = Yazi(yk, "Yardim", null, "Çevirmek için kaydır, kapatmak için dokun", 36, new Color(1f, 1f, 1f, 0.75f), false, new Vector2(0, -880), new Vector2(960, 60));
            yard.textWrappingMode = TextWrappingModes.Normal; yard.fontSizeMin = 24;
            foreach (var g in new Graphic[] { isin, par, adY, yard }) g.raycastTarget = false;

            var yb = yk.gameObject.AddComponent<YakinBakis>();
            yb.karartma = kar; yb.isin = isin; yb.parilti = par; yb.onizleme = ri; yb.adYazi = adY; yb.yardimYazi = yard;
            yb.etiketler = etiket; yb.etiketSimge = etSim; yb.etiketYazi = etYazi;
            yb.eylem = eyD; yb.eylemYazi = eyY; yb.kapat = kp; yb.gunes = gunes;
            yb.sTasi = Sprite_("Simgeler/el"); yb.sCevir = Sprite_("Simgeler/tekrar"); yb.sAc = Sprite_("Simgeler/kapi");
            yb.sVer = Sprite_("Simgeler/kalp"); yb.sTak = Sprite_("Simgeler/priz"); yb.sBas = Sprite_("Simgeler/oynat"); yb.sKilit = Sprite_("Simgeler/kilit");
            yb.etiketlerUst = -420f;
            akis.yakinBakis = yb;
        }

        /// TagManager'da katmana ad verir (yoksa).
        static void KatmanAdi(int no, string ad)
        {
            var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var katmanlar = tm.FindProperty("layers");
            var k = katmanlar.GetArrayElementAtIndex(no);
            if (k.stringValue == ad) return;
            k.stringValue = ad; tm.ApplyModifiedProperties();
        }
    }
}
