using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Tutuş kanıtı (A4, 2026-12-22; kullanıcı: "çocuğa verilen ya da eğilip aldığı her eşyayı elinde düzgün tutsun").
    /// grup "tutus": bütün bölümlerde çocuğun eline geçebilen eşyalar (Gecis.alir, Kaza.alip, Kaza.tasi, cocukElinde) prefab başına bir kez
    /// sahneye konur; çocuk alır (Cocuk.Al; cocukElinde ise Cocuk.Tut), doğrulur, yürür. Üç an (kavrama, ayakta, yürürken) iki açıdan
    /// (oyun kamerası yönünden yakın + yan/ön çapraz) tek bir karta çekilir: Captures/&lt;tarih&gt;_CocukHareket/&lt;etiket&gt;/tutus/&lt;ad&gt;.png
    /// (üst satır oyun, alt satır yan; sütunlar kavrama | ayakta | yürürken). Yalnız editörde.
    /// </summary>
    public static partial class HareketKanit
    {
        const int TkBoy = 360;
        static Camera tkKam; static RenderTexture tkRt; static Texture2D tkTx;

        struct TutusEsya { public string ad, yol, bolumler; public bool elinde; }

        /// Bütün bölümlerden çocuğun eline geçebilen eşyalar (prefab başına tek kayıt; hangi bölümlerde geçtiği yazılır).
        static List<TutusEsya> TutusListesi()
        {
            var sonuc = new Dictionary<string, TutusEsya>();
            var bl = BolumListesi.Ornek; if (bl == null) return new List<TutusEsya>();
            for (int i = 0; i < bl.bolumler.Length; i++)
            {
                var v = bl.bolumler[i]; if (v == null) continue;
                var kimlikler = new HashSet<string>();
                if (v.durumlar != null) foreach (var d in v.durumlar) if (d.gecisler != null) foreach (var g in d.gecisler) if (g.alir && !string.IsNullOrEmpty(g.esya)) kimlikler.Add(g.esya);
                if (v.kazalar != null) foreach (var k in v.kazalar) { if (!string.IsNullOrEmpty(k.alip)) kimlikler.Add(k.alip); if (!string.IsNullOrEmpty(k.tasi)) kimlikler.Add(k.tasi); }
                void Ekle(string kimlik, string yol, bool elinde)
                {
                    if (string.IsNullOrEmpty(yol)) return;
                    string ad = (elinde ? "elinde_" : kimlik + "_") + System.IO.Path.GetFileNameWithoutExtension(yol);
                    if (sonuc.TryGetValue(ad, out var var)) { var.bolumler += "," + (i + 1); sonuc[ad] = var; return; }
                    sonuc[ad] = new TutusEsya { ad = ad, yol = yol, bolumler = (i + 1).ToString(), elinde = elinde };
                }
                if (v.yerlesimler != null)
                    foreach (var y in v.yerlesimler)
                    {
                        if (y == null || PrefabRef.Bos(y.prefab)) continue;
                        var yol = AssetDatabase.GUIDToAssetPath(y.prefab.AssetGUID);
                        string kim = y.kimlik;
                        if (string.IsNullOrEmpty(kim)) { var pf = AssetDatabase.LoadAssetAtPath<GameObject>(yol); var et = pf != null ? pf.GetComponent<Etkilesimli>() : null; kim = et != null ? et.kimlik : null; }
                        if (!string.IsNullOrEmpty(kim) && kimlikler.Contains(kim)) Ekle(kim, yol, false);
                    }
                if (!PrefabRef.Bos(v.cocukElinde)) Ekle("", AssetDatabase.GUIDToAssetPath(v.cocukElinde.AssetGUID), true);
            }
            return sonuc.Values.OrderBy(x => x.ad).ToList();
        }

        static List<Kosul> KosullarTutus(BolumYoneticisi y)
        {
            var l = new List<Kosul>();
            MerkezBul(y);
            var liste = TutusListesi();
            var not = new System.Text.StringBuilder();
            foreach (var t in liste) not.AppendLine($"{t.ad}\t{t.yol}\tbolum={t.bolumler}");
            System.IO.Directory.CreateDirectory(Klasor + "/tutus");
            System.IO.File.WriteAllText(Klasor + "/tutus/liste.txt", not.ToString());
            foreach (var te in liste)
            {
                var x = te;
                SurukleEsya e = null; GameObject elde = null; Texture2D tuval = null;
                int an = 0; float tAn = 0f; bool alBitti = false, yuruyor = false, bitti = false; float tAl = 0f, tYuru = 0f;
                l.Add(new Kosul
                {
                    ad = "tutus_" + x.ad, kurBekle = 0.6f, enCok = 16f, sonBekle = 0.05f,
                    kur = () =>
                    {
                        an = 0; tAn = 0f; alBitti = yuruyor = bitti = false; elde = null; e = null;
                        tuval = new Texture2D(TkBoy * 3, TkBoy * 2, TextureFormat.RGB24, false);
                        var gri = Enumerable.Repeat(new Color(0.25f, 0.25f, 0.25f), TkBoy * 3 * TkBoy * 2).ToArray(); tuval.SetPixels(gri);
                        c.Yerles(C - yan * 0.7f, A(yan));
                        if (!x.elinde) e = Uret(x.yol, C + yan * 0.6f + Vector3.up * 0.05f);
                    },
                    basla = () =>
                    {
                        if (x.elinde) { c.Tut(AssetDatabase.LoadAssetAtPath<GameObject>(x.yol)); alBitti = true; tAl = Time.time; an = 1; return; }
                        if (e == null) { bitti = true; return; }
                        var n = e.Yaklasma(c.transform.position, e.yaricap + 0.2f);
                        c.Yuru(n, 0f, true).ChainCallback(c, u => u.Al(e, () => { alBitti = true; tAl = Time.time; }, false));
                    },
                    zaman = _ =>
                    {
                        if (bitti) return;
                        var kok = Y != null ? Y.bolumKok : null;
                        // 0: kavrama (eşya ele/köke bağlandıktan 0,3 sn sonra)
                        if (an == 0 && tAn == 0f && e != null && e.transform.parent != kok) tAn = Time.time + 0.3f;
                        if (an == 0 && tAn > 0f && Time.time >= tAn) { TkCek(tuval, 0, e != null ? e.transform : null); an = 1; tAn = 0f; }
                        // 1: ayakta (alma bitti + 0,5 sn)
                        if (an == 1 && alBitti && Time.time >= tAl + 0.5f) { TkCek(tuval, 1, e != null ? e.transform : null); an = 2; c.Yuru(solUc, 0f); yuruyor = true; tYuru = Time.time; }
                        // 2: yürürken (0,9 sn)
                        if (an == 2 && yuruyor && Time.time >= tYuru + 0.9f)
                        {
                            TkCek(tuval, 2, e != null ? e.transform : null);
                            System.IO.File.WriteAllBytes($"{Klasor}/tutus/{x.ad}.png", tuval.EncodeToPNG());
                            Object.Destroy(tuval);
                            c.ElindekiniAt(hemen: true);
                            bitti = true;
                        }
                    },
                    bitti = () => bitti
                });
            }
            return l;
        }

        /// Kartın 'sutun' sütununa iki kare: üstte oyun kamerası yönünden yakın, altta çocuğun sağ-önünden çapraz (eşyanın tutulduğu el).
        static void TkCek(Texture2D tuval, int sutun, Transform esya)
        {
            if (tkKam == null)
            {
                tkKam = new GameObject("tmpKanitTutus").AddComponent<Camera>(); tkKam.CopyFrom(Camera.main); tkKam.enabled = false; tkKam.nearClipPlane = 0.03f;
                tkRt = new RenderTexture(TkBoy, TkBoy, 24) { antiAliasing = 4 }; tkTx = new Texture2D(TkBoy, TkBoy, TextureFormat.RGB24, false);
            }
            var odak = esya != null ? Vector3.Lerp(esya.position, c.transform.position + Vector3.up * 0.55f, 0.35f) : (c.el != null ? c.el.position : c.transform.position + Vector3.up * 0.55f);
            var ana = Camera.main;
            // üst: oyun kamerasının bulunduğu yönden, 1,6 m uzaktan
            var yon = (ana != null ? ana.transform.position - odak : -ileri + Vector3.up).normalized;
            TkKare(tuval, sutun, 1, odak + yon * 1.6f, odak, 34f);
            // alt: çocuğun önü ile sağı arasından (yüz = kökün -z'si: model kökte 180 derece dönük), göğüs hizası
            var on = -c.transform.forward; var sag = -c.transform.right;
            var yanYer = odak + (on * 0.75f + sag * 0.65f).normalized * 1.2f + Vector3.up * 0.15f;
            TkKare(tuval, sutun, 0, yanYer, odak, 38f);
        }

        static void TkKare(Texture2D tuval, int sutun, int satir, Vector3 yer, Vector3 bak, float fov)
        {
            tkKam.transform.position = yer; tkKam.transform.LookAt(bak); tkKam.fieldOfView = fov; tkKam.aspect = 1f;
            tkKam.targetTexture = tkRt; tkKam.Render(); tkKam.targetTexture = null;
            var a = RenderTexture.active; RenderTexture.active = tkRt;
            tkTx.ReadPixels(new Rect(0, 0, TkBoy, TkBoy), 0, 0); tkTx.Apply(); RenderTexture.active = a;
            tuval.SetPixels(sutun * TkBoy, satir * TkBoy, TkBoy, TkBoy, tkTx.GetPixels()); tuval.Apply();
        }
    }
}
