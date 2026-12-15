using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Yaramazlık albümü sayfası (kullanıcı kararı 2026-12-15): Bölümler ekranında başlığın altında ortada kamera rozeti
    /// ("7/40"); dokununca kaydırmalı pano: bütün seviyelerin kazaları seviye sırasıyla iki sütun polaroid. Görülen kazanın
    /// donmuş karesi (ilk görüldüğü an telefona kaydedilir) ve yazısı, görülmeyenin yerinde soru işaretli kart.
    /// Fotoğraflar yalnız pano açıkken belleğe yüklenir, kapanınca bırakılır.
    /// </summary>
    public partial class OyunAkisi
    {
        public RectTransform albumRozeti;
        public TMP_Text albumRozetYazi;
        public KeceDugme albumRozetDugme;
        public PanoRef albumPano;
        public KeceDugme albumKapat;
        public RectTransform albumIcerik;
        public TMP_Text albumBilgi;
        public ScrollRect albumKaydir;

        readonly System.Collections.Generic.List<Texture2D> albumDokular = new();

        static string AlbumKlasor => Path.Combine(Application.persistentDataPath, "Album");
        static string AlbumAnahtar(BolumVerisi v, Kaza k) => KAlbum + v.name + "_" + k.kimlik;
        static string AlbumDosya(BolumVerisi v, Kaza k) => Path.Combine(AlbumKlasor, v.name + "_" + k.kimlik + ".jpg");

        void AlbumBaslat()
        {
            if (albumRozetDugme != null) albumRozetDugme.tiklandi.AddListener(AlbumAc);
            if (albumKapat != null) albumKapat.tiklandi.AddListener(AlbumKapat);
            AlbumRozetYenile();
        }

        /// Görülen ve toplam kaza (anahtarlardan sayılır: sayaç her zaman listeyle tutarlı).
        void AlbumSay(out int gorulen, out int toplam)
        {
            gorulen = toplam = 0; var l = BolumListesi.Ornek; if (l == null) return;
            foreach (var b in l.bolumler)
            {
                if (b == null || b.kazalar == null) continue;
                foreach (var k in b.kazalar) { if (k == null) continue; toplam++; if (PlayerPrefs.GetInt(AlbumAnahtar(b, k), 0) != 0) gorulen++; }
            }
        }

        void AlbumRozetYenile()
        {
            if (albumRozeti == null) return;
            AlbumSay(out int g, out int t);
            bool goster = t > 0;
            if (albumRozeti.gameObject.activeSelf != goster) albumRozeti.gameObject.SetActive(goster);
            if (!goster) return;
            albumRozetYazi.text = g + "/" + t;
        }

        /// Kaza fotoğrafı ilk kez görüldüğünde (ya da dosyası yoksa) albüme kaydedilir: 512x350 JPG.
        void AlbumFotoKaydet(BolumVerisi v, Kaza k)
        {
            if (v == null || k == null || !(KazaHissi.Foto is RenderTexture rt) || !rt.IsCreated()) return;
            string yol = AlbumDosya(v, k);
            try
            {
                Directory.CreateDirectory(AlbumKlasor);
                var once = RenderTexture.active; RenderTexture.active = rt;
                var d = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                d.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); d.Apply(false);
                RenderTexture.active = once;
                File.WriteAllBytes(yol, d.EncodeToJPG(82));
                Destroy(d);
            }
            catch (System.Exception e) { Debug.LogWarning("Albüm fotoğrafı kaydedilemedi: " + e.Message); }
        }

        void AlbumAc()
        {
            if (albumPano?.ekran == null) return;
            PanoAc(albumPano);
            AlbumDoldur();
            if (albumKaydir != null)
            {
                // içerik üste çapalı: 0 = en üst. verticalNormalizedPosition kullanılmaz; pano açılırken görünüm boyu
                // henüz güncel değil, liste yarım ekran aşağıdan açılıyordu
                albumKaydir.StopMovement(); albumKaydir.content.anchoredPosition = new Vector2(albumKaydir.content.anchoredPosition.x, 0f);
            }
        }

        void AlbumKapat()
        {
            if (albumPano?.ekran == null) return;
            PanoKapat(albumPano);
            Tween.Delay(this, 0.35f, a => a.AlbumBosalt(), useUnscaledTime: true); // kapanış canlandırması bitince
        }

        void AlbumBosalt()
        {
            if (albumPano != null && albumPano.Acik) return;
            if (albumIcerik != null) for (int i = albumIcerik.childCount - 1; i >= 0; i--) Destroy(albumIcerik.GetChild(i).gameObject);
            foreach (var d in albumDokular) if (d != null) Destroy(d);
            albumDokular.Clear();
        }

        void AlbumDoldur()
        {
            AlbumBosalt();
            if (albumIcerik == null) return;
            var ay = ArayuzAyarlari.Ornek; var l = BolumListesi.Ornek; if (l == null) return;
            var font = kazaYazisi != null ? kazaYazisi.font : null;
            Color krem = ay != null ? ay.krem : new Color(0.98f, 0.95f, 0.88f), kahve = ay != null ? ay.yaziKahve : new Color(0.36f, 0.25f, 0.2f);
            Color bos = new(0.54f, 0.42f, 0.33f, 0.22f);
            const float KartG = 380f, KartY = 420f, Adim = 440f, FotoG = 340f, FotoY = 232f; // foto 512x350 oranında
            int n = 0;
            for (int bi = 0; bi < l.bolumler.Length; bi++)
            {
                var b = l.bolumler[bi]; if (b == null || b.kazalar == null) continue;
                foreach (var k in b.kazalar)
                {
                    if (k == null) continue;
                    bool goruldu = PlayerPrefs.GetInt(AlbumAnahtar(b, k), 0) != 0;
                    int sut = n % 2, sat = n / 2;
                    var kart = YeniKece("Kart" + n, albumIcerik, new Vector2(KartG, KartY), goruldu ? Color.white : krem * 0.97f, 16f);
                    kart.anchorMin = kart.anchorMax = new Vector2(0.5f, 1f);
                    kart.anchoredPosition = new Vector2(sut == 0 ? -200f : 200f, -20f - KartY / 2f - sat * Adim);
                    kart.localEulerAngles = new Vector3(0, 0, ((n * 37) % 5 - 2) * 0.9f); // polaroid gibi hafif eğik (sabit)
                    var fotoKok = YeniKece("Foto", kart, new Vector2(FotoG + 8f, FotoY + 8f), goruldu ? new Color(0.25f, 0.2f, 0.18f) : bos, 8f);
                    fotoKok.anchoredPosition = new Vector2(0f, 72f);
                    var fk = fotoKok.GetComponent<Kece>(); fk.dikis = false; fk.golge = false; fk.Kur();
                    Texture2D d = null;
                    if (goruldu)
                    {
                        string yol = AlbumDosya(b, k);
                        if (File.Exists(yol))
                        {
                            try { d = new Texture2D(2, 2, TextureFormat.RGB24, false); if (!d.LoadImage(File.ReadAllBytes(yol), true)) { Destroy(d); d = null; } }
                            catch { d = null; }
                        }
                    }
                    if (d != null)
                    {
                        albumDokular.Add(d);
                        var ri = new GameObject("Resim", typeof(RectTransform), typeof(RawImage));
                        var rr = (RectTransform)ri.transform; rr.SetParent(fotoKok, false); rr.sizeDelta = new Vector2(FotoG, FotoY);
                        var r = ri.GetComponent<RawImage>(); r.texture = d; r.raycastTarget = false;
                    }
                    else
                    {
                        // görülmedi: soru işareti; görüldü ama fotoğrafı yok (albüm sayfasından önceki kayıt): kamera simgesi
                        var y = YeniYazi("Isaret", fotoKok, new Vector2(FotoG, FotoY), Vector2.zero, goruldu ? 36f : 140f, goruldu ? new Color(1, 1, 1, 0.55f) : new Color(kahve.r, kahve.g, kahve.b, 0.45f));
                        if (font != null) y.font = font;
                        y.text = goruldu ? Dil.T("album.fotoYok", "Fotoğraf yok") : "?";
                    }
                    var sv = YeniYazi("Seviye", kart, new Vector2(KartG - 40f, 40f), new Vector2(0f, -78f), 30f, new Color(kahve.r, kahve.g, kahve.b, 0.75f));
                    if (font != null) sv.font = font;
                    sv.text = Dil.F("album.seviye", "Seviye {0}", bi + 1);
                    var yz = YeniYazi("Yazi", kart, new Vector2(KartG - 40f, 90f), new Vector2(0f, -150f), 30f, kahve);
                    if (font != null) yz.font = font;
                    yz.textWrappingMode = TextWrappingModes.Normal; yz.fontSizeMin = 20f;
                    yz.text = goruldu && k.yazi != null ? k.yazi.ToString() : Dil.T("album.gorulmedi", "Henüz yakalanmadı");
                    n++;
                }
            }
            int satirSay = (n + 1) / 2;
            albumIcerik.sizeDelta = new Vector2(albumIcerik.sizeDelta.x, 40f + satirSay * Adim);
            AlbumSay(out int g, out int t);
            if (albumBilgi != null) albumBilgi.text = Dil.F("album.bilgi", "{0}/{1} yaramazlık yakalandı", g, t);
        }
    }
}
