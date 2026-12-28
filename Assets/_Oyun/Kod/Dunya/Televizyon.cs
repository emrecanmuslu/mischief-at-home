using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Televizyon: kumandayla açılır; ekranda çizgi film renkleri döner (renk tween'i, Update yok).
    /// Çocuk çizgi filme koşar (bölüm verisi: hedef "tv"). Bölüm yeniden kurulunca kapalı başlar.
    /// Maç yayını (2026-12-28, Seviye 52): yerleşim durumu "kanal=mac" ise televizyon, çocuk ona bakan bir yere varınca
    /// (Durum.varincaTetik = "tv", IVarisTepkisi) açılır: tüp gibi önce yatay ışık çizgisi açılır, ekranda futbol maçı görünür
    /// (yeşil çimen bantları, beyaz çizgiler, iki takımın minik oyuncuları, top, köşede skor; 4 kare sırayla, Update yok) ve
    /// televizyonun yerinden 3B, hafif kısık bir kalabalık uğultusu döngüde çalar (OrtamBahce döngüsü perdesi düşük); açılışta
    /// tribün düdüğü. Doku bir kez çizilir (statik, bölümler arası paylaşılır).
    /// </summary>
    public class Televizyon : Etkilesimli, IBaslangicDurumu, IVarisTepkisi
    {
        public Kutu3B ekran;
        [Tooltip("Hazır modelin ekran/cam parçası (Kutu3B yerine; ör. fener camı)")]
        public Renderer ekranR;
        public Color kapaliRenk = new(0.08f, 0.09f, 0.10f);
        static readonly Color[] Renkler = { new(0.95f, 0.62f, 0.30f), new(0.42f, 0.72f, 0.88f), new(0.98f, 0.85f, 0.42f), new(0.55f, 0.80f, 0.48f), new(0.90f, 0.48f, 0.55f) };
        public bool acik;
        Sequence dongu;
        string kanal; // "mac": varınca maç yayını (yerleşim durumu)
        Transform macEkran; Material macMalz; DonguSesi kalabalik; Tween macTw; // dongu: çizgi film renkleri ya da maç kareleri

        void Awake() => Boya(kapaliRenk);
        protected override void OnDisable() { base.OnDisable(); dongu.Stop(); macTw.Stop(); kalabalik?.Durdur(); }
        void OnDestroy() { if (macMalz != null) Destroy(macMalz); }

        void Boya(Color r) { if (ekran != null) ekran.RenkCanli(r); else if (ekranR != null) Parca.CanliBoya(ekranR, r); }

        /// Başlangıç durumu "tvAcik" (Seviye 76, 2026-12-20): gece çizgi film açık başlar; kumandayla kapatılır.
        public void BaslangicDurumu(string durum)
        {
            if (durum == "tvAcik") { Ac(); return; } // çekmeceler "acik" ile açılmasın diye ayrı ad
            if (DurumMetni.Ayir(durum).TryGetValue("kanal", out var k)) kanal = k;
        }

        /// Çocuk televizyonun karşısına vardı (Durum.varincaTetik): kanal "mac" ise maç yayını, değilse çizgi film açılır.
        public void CocukVardi() { if (kanal == "mac") MacAc(); else Ac(); }

        /// Kumandayla kapatma (2026-12-20): renk döngüsü durur, ekran kısa bir beyaz çizgiyle söner (eski tüp gibi).
        public void Kapat()
        {
            if (!acik) return;
            acik = false;
            dongu.Stop(); macTw.Stop(); kalabalik?.Kapa(0.3f);
            if (macEkran != null) macEkran.gameObject.SetActive(false);
            var yer = ekran != null ? ekran.transform.position : ekranR != null ? ekranR.transform.position : transform.position + Vector3.up * 0.5f;
            Ses.Cal3B(Ses.Tur.TvKapanma, transform.position, 0.9f, 1f, 10f); // tüplü televizyon kapanma tıkı
            Boya(Color.white);
            Tween.Custom(this, 0f, 1f, 0.35f, (t, x) => t.Boya(Color.Lerp(Color.white, t.kapaliRenk, x)), Ease.OutQuad);
            Parcacik.Sac(yer, new Color(0.85f, 0.9f, 1f), 3, 0.15f);
        }

        /// Ekranın dünya merkezi (kamera televizyona dönerken bakılan yer).
        public Vector3 EkranMerkezi => ekran != null ? ekran.transform.position : ekranR != null ? ekranR.bounds.center : transform.position + Vector3.up * 0.5f;

        public void Ac()
        {
            if (acik) return;
            acik = true;
            Parcacik.Sac(ekran != null ? ekran.transform.position : ekranR != null ? ekranR.transform.position : transform.position + Vector3.up * 0.5f, Color.white, 6, 0.3f);
            Ses.Cal3B(Ses.Tur.TvAcilis, transform.position, 0.8f, 1f, 12f); // tık + parazit + tüp vınlaması
            // açılış parlaması, sonra renkler sırayla akar (çizgi film)
            dongu = Sequence.Create(-1);
            for (int k = 0; k < Renkler.Length; k++)
            {
                var a = Renkler[k]; var b = Renkler[(k + 1) % Renkler.Length];
                dongu.Chain(Tween.Custom(this, 0f, 1f, 0.45f, (t, x) => { var c = Color.Lerp(a, b, x); t.Boya(c); }));
            }
        }
            // ---------------- maç yayını (Seviye 52) ----------------
        static Texture2D[] macKareler; // 4 kare (oyuncular ve top kayar); bir kez çizilir
        const int MW = 96, MH = 64;

        /// Maç yayınını açar: ekranın önüne ince bir yayın yüzü kurulur (ilk kez), tüp açılışı gibi yatay çizgiden büyür, kareler döner.
        public void MacAc()
        {
            if (acik && macEkran != null && macEkran.gameObject.activeSelf) return;
            if (ekran == null) { Ac(); return; }
            dongu.Stop(); acik = true;
            macKareler ??= MacKareleri();
            if (macEkran == null)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = "MacYayini";
                Destroy(g.GetComponent<Collider>());
                var t = g.transform; t.SetParent(ekran.transform, false);
                var b = ekran.boyut; // ekran kutusunun önü -z (çekmeceler gibi odaya bakar)
                t.localPosition = new Vector3(0f, 0f, -b.z * 0.5f - 0.002f); t.localRotation = Quaternion.identity;
                macEkran = t;
                var r = g.GetComponent<MeshRenderer>();
                var kaynak = ekran.GetComponent<MeshRenderer>();
                macMalz = new Material(kaynak != null ? kaynak.sharedMaterial : r.sharedMaterial);
                macMalz.SetColor("_BaseColor", Color.white);
                macMalz.SetTextureScale("_BaseMap", Vector2.one); macMalz.SetTextureOffset("_BaseMap", Vector2.zero); // plastik malzemenin döşeme ölçeği taşınmasın
                macMalz.SetFloat("_Smoothness", 0.75f);
                macMalz.EnableKeyword("_EMISSION"); macMalz.SetColor("_EmissionColor", new Color(0.55f, 0.55f, 0.55f));
                r.sharedMaterial = macMalz; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            }
            var bo = ekran.boyut; var tam = new Vector3(bo.x * 0.9f, bo.y * 0.86f, 1f);
            macEkran.gameObject.SetActive(true);
            Kare(0);
            // tüp açılışı: önce ince yatay ışık çizgisi, sonra görüntü dikine açılır; ekran kutusu bir an beyaz parlar
            Boya(Color.white);
            Tween.Custom(this, 0f, 1f, 0.4f, (t, x) => t.Boya(Color.Lerp(Color.white, t.kapaliRenk, x)), Ease.OutQuad);
            macEkran.localScale = new Vector3(tam.x, tam.y * 0.04f, 1f);
            macMalz.SetColor("_EmissionColor", new Color(2.2f, 2.2f, 2.2f));
            Tween.Scale(macEkran, tam, 0.32f, Ease.OutBack, startDelay: 0.08f);
            Tween.Custom(this, 2.2f, 0.55f, 0.6f, (t, x) => { if (t.macMalz != null) t.macMalz.SetColor("_EmissionColor", new Color(x, x, x)); }, Ease.OutQuad, startDelay: 0.1f);
            Parcacik.Sac(EkranMerkezi, Color.white, 8, 0.3f);
            Ses.Cal3B(Ses.Tur.TvAcilis, transform.position, 0.8f, 1f, 12f); // tık + parazit + tüp vınlaması
            // kalabalık uğultusu (uzaktan çocuk sesleri döngüsü, perdesi düşük: tribün gibi) ve maç düdüğü; ikisi de televizyondan 3B
            kalabalik ??= new DonguSesi(transform, "Sesler/OrtamBahce", 0.55f, 0.9f, 11f);
            kalabalik.Ac(1.2f, false); kalabalik.Perde(0.82f); kalabalik.Konum(EkranMerkezi);
            Tween.Delay(this, 0.7f, t => Ses.Cal3B(Ses.Tur.Konfeti, t.EkranMerkezi, 0.35f, 0.8f, 11f));
            macTw = Tween.Delay(this, 0.32f, t => t.MacDongu()); // ilk büyüme bitince kareler döner
        }

        void MacDongu()
        {
            dongu = Sequence.Create(-1);
            for (int k = 1; k <= 4; k++) { int n = k % 4; dongu.ChainDelay(0.28f).ChainCallback(this, t => t.Kare(n)); }
        }

        void Kare(int i) { if (macMalz == null || macKareler == null) return; var tx = macKareler[((i % 4) + 4) % 4]; macMalz.SetTexture("_BaseMap", tx); macMalz.SetTexture("_EmissionMap", tx); }

        /// Maç görüntüsünün 4 karesi (96x64): çimen bantları, çizgiler, iki takım (kırmızı, mavi), top, sol üstte "2-1" skor kutusu.
        static Texture2D[] MacKareleri()
        {
            var kareler = new Texture2D[4];
            var cim1 = new Color32(74, 140, 62, 255); var cim2 = new Color32(86, 156, 70, 255); var cizgi = new Color32(232, 240, 228, 255);
            var kirmizi = new Color32(214, 70, 58, 255); var mavi = new Color32(58, 104, 204, 255); var ten = new Color32(240, 200, 160, 255);
            var siyah = new Color32(24, 26, 30, 255); var beyaz = new Color32(250, 250, 250, 255);
            // oyuncu yerleri (x, y) ve her karede küçük kayma yönleri
            int[,] kir = { { 30, 22 }, { 38, 40 }, { 52, 30 }, { 22, 44 }, { 60, 48 } }, mav = { { 44, 18 }, { 58, 24 }, { 66, 38 }, { 48, 46 }, { 74, 30 } };
            int[] dx = { 0, 1, 2, 1 }, dy = { 0, 1, 0, -1 };
            for (int f = 0; f < 4; f++)
            {
                var px = new Color32[MW * MH];
                for (int y = 0; y < MH; y++) for (int x = 0; x < MW; x++) px[y * MW + x] = (x / 8) % 2 == 0 ? cim1 : cim2;
                void P(int x, int y, Color32 c) { if (x >= 0 && x < MW && y >= 0 && y < MH) px[y * MW + x] = c; }
                void Yatay(int x0, int x1, int y) { for (int x = x0; x <= x1; x++) P(x, y, cizgi); }
                void Dikey(int x, int y0, int y1) { for (int y = y0; y <= y1; y++) P(x, y, cizgi); }
                Yatay(3, MW - 4, 3); Yatay(3, MW - 4, MH - 4); Dikey(3, 3, MH - 4); Dikey(MW - 4, 3, MH - 4); Dikey(MW / 2, 3, MH - 4);
                for (int a = 0; a < 48; a++) { float r = a / 48f * Mathf.PI * 2f; P(MW / 2 + Mathf.RoundToInt(Mathf.Cos(r) * 9f), MH / 2 + Mathf.RoundToInt(Mathf.Sin(r) * 9f), cizgi); }
                Yatay(3, 15, 18); Yatay(3, 15, MH - 19); Dikey(15, 18, MH - 19); Yatay(MW - 16, MW - 4, 18); Yatay(MW - 16, MW - 4, MH - 19); Dikey(MW - 16, 18, MH - 19);
                void Oyuncu(int x, int y, Color32 c) { for (int j = 0; j < 4; j++) { P(x, y + j, c); P(x + 1, y + j, c); } P(x, y + 4, ten); P(x + 1, y + 4, ten); P(x, y - 1, siyah); P(x + 1, y - 1, siyah); }
                for (int k = 0; k < 5; k++)
                {
                    int s = k % 2 == 0 ? 1 : -1;
                    Oyuncu(kir[k, 0] + dx[f] * s, kir[k, 1] + dy[f], kirmizi);
                    Oyuncu(mav[k, 0] - dx[f] * s, mav[k, 1] - dy[f], mavi);
                }
                int tx = 46 + f * 3, ty = 33 + (f % 2) * 2; P(tx, ty, beyaz); P(tx + 1, ty, beyaz); P(tx, ty + 1, beyaz); P(tx + 1, ty + 1, beyaz);
                // skor kutusu (sol üst; doku altı y=0): "2-1"
                for (int y = MH - 14; y < MH - 5; y++) for (int x = 6; x < 26; x++) P(x, y, siyah);
                Rakam(px, 8, MH - 13, 2, beyaz); for (int x = 14; x < 17; x++) P(x, MH - 10, beyaz); Rakam(px, 19, MH - 13, 1, beyaz);
                var tex = new Texture2D(MW, MH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "MacKare" + f };
                tex.SetPixels32(px); tex.Apply(false, true);
                kareler[f] = tex;
            }
            return kareler;
        }

        /// 3x7 piksel rakam (yalnız 1 ve 2; skor kutusu).
        static void Rakam(Color32[] px, int x0, int y0, int n, Color32 c)
        {
            string[] d = n == 1 ? new[] { "010", "110", "010", "010", "010", "010", "111" } : new[] { "111", "001", "001", "111", "100", "100", "111" };
            for (int r = 0; r < 7; r++) for (int k = 0; k < 3; k++) if (d[r][k] == '1') { int x = x0 + k, y = y0 + 6 - r; if (x >= 0 && x < MW && y >= 0 && y < MH) px[y * MW + x] = c; }
        }
    }
}
