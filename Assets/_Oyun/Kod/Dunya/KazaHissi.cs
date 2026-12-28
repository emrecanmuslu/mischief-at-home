using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kazanın ve başarının dünyadaki hissi (grup C, 2026-12-15, kullanıcı onaylı):
    /// • Kaza yazısında ne oluyorsa ekranda o görünür: kanepe trambolininde minderler uçar, kedi gerçekten sıçrar, pudra/un bulutu,
    ///   köpük, ocakta buhar ve kapak hoplaması, çamur/su lekeleri. Sesi de türüne göre seçilir (rastgele kırılma sesi değil).
    /// • Kaza fotoğrafı: yakın plandan sonra dünya kamerası bir kez küçük bir dokuya çizilir (donmuş kare); kaza panosunda gösterilir.
    /// • Başarı: çözüm yerinde ışıltı + oradan 3B ses; çocuğun başında kalp; ilk 10 seviyede çocuk 2–3 sn çözüm eşyasıyla oynar.
    /// Tür kimliklerden çıkarılır (ekrandaki yazıdan değil). Hepsi Parcacik havuzunu kullanır; Update yok.
    /// </summary>
    public static class KazaHissi
    {
        public enum Tur { Toz, Kirilma, Minder, Kedi, Un, Pudra, Kopuk, Buhar, Camur, Su, Cizim, Sigorta, Abajur, Rulo, Yem, Krema, Hediye, Kitap, Corap, Ter,
            // Dünya 2/3 (Aşama 6, 2026-12-19)
            BoyaKovasi, PatlakSimit, Kablo, Bant, Dondurma, YosunYengec, KumKovasi, Fincan,
            // Seviye 48 şapka kulesi (2026-12-27): başına düşen hasır şapka (eskiden koli bandı izi yanlış görünüyordu)
            Sapka }

        public static Tur TurBul(Kaza k)
        {
            if (k == null) return Tur.Toz;
            if (!string.IsNullOrEmpty(k.iz) && System.Enum.TryParse<Tur>(k.iz, out var acik)) return acik; // bölüm verisinde açıkça
            var d23 = Dunya23Tur(k); if (d23.HasValue) return d23.Value;
            switch (k.efekt)
            {
                case KazaEfekti.Sigorta: return Tur.Sigorta;
                case KazaEfekti.Cizim: return Tur.Cizim;
                case KazaEfekti.KediKabarir: return Tur.Kedi;
            }
            if (k.nereye == "kanepe") return Tur.Minder;
            if (k.nereye == "hediye") return Tur.Hediye;
            if (k.nereye == "kitaplik" && string.IsNullOrEmpty(k.kirilan)) return Tur.Kitap;
            if (k.nereye == "camasirMakinesi") return Tur.Corap;
            if (string.IsNullOrEmpty(k.kirilan) && (k.nereye == "tv" || k.nereye == "disKapi" || k.nereye == "baba")) return Tur.Ter; // lekesiz yakalanma: şakakta ter damlası
            if (k.kirilan == "lamba") return Tur.Abajur;
            if (k.kirilan == "rulo" || k.kirilan == "rulo2") return Tur.Rulo;
            if (k.kirilan == "yem" || k.kirilan == "yemlik" || k.kirilan == "mama") return Tur.Yem;
            if (k.kirilan == "kek" || k.kirilan == "kekKasesi" || k.kirilan == "kurabiye") return Tur.Krema;
            if (k.kirilan == "un") return Tur.Un;
            if (k.kirilan == "kopuk" || k.kirilan == "sise" || k.nereye == "sabun") return Tur.Kopuk;
            if (k.nereye == "elCantasi") return Tur.Pudra;
            if (k.nereye == "ocakDugmesi") return Tur.Buhar;
            if (k.nereye == "evHalisi") return k.kimlik != null && k.kimlik.ToLowerInvariant().Contains("islak") ? Tur.Su : Tur.Camur;
            return string.IsNullOrEmpty(k.kirilan) ? Tur.Toz : Tur.Kirilma;
        }

        /// Son kazada kırılan eşya (pano sesi için; BolumYoneticisi.KazaAni atar).
        public static SurukleEsya SonKirilan;

        /// Kırılan eşyanın sesi (ses entegrasyonu 2026-12-22): cam/seramik → cam kırılması; un → pof; hamur/yumurta/boya → ıslak şapırtı;
        /// rulo → kâğıt; kırılgan olmayan (şampuan, deterjan, yastık…) → eski tok "pat" (Kaza). Eşya yoksa (bölüm verisinde açık "Kirilma") cam.
        public static Ses.Tur KirilmaSesi(SurukleEsya e)
        {
            if (e == null) return Ses.Tur.Kirilma;
            var k = e.kimlik ?? "";
            if (k == "un") return Ses.Tur.UnPof;
            if (k.StartsWith("kek") || k == "kurabiye" || k == "yumurta" || k == "boyaKutusu" || k == "dondurma" || k == "pasta" || k == "recel") return Ses.Tur.IslakPat;
            if (k.StartsWith("rulo")) return Ses.Tur.Kagit;
            return e.kirilgan ? Ses.Tur.Kirilma : Ses.Tur.Kaza;
        }

        /// Dünya 2/3 eşyalarından tür (yalnız yeni dünyaların kimlikleri; Dünya 1 kazalarını etkilemez).
        static Tur? Dunya23Tur(Kaza k)
        {
            string e = k.kirilan ?? "", n = k.nereye ?? "";
            bool Var(string a) => e == a || n == a;
            if (Var("boyaKutusu")) return Tur.BoyaKovasi;
            if (Var("sismeMinder") || Var("sismeHavuz") || Var("elPompasi") || Var("bisikletPompasi") || Var("simit")) return Tur.PatlakSimit;
            if (Var("ucluPriz")) return Tur.Kablo;
            if (Var("tatilValizi") || Var("makyajCantasi") || Var("kampCadir") || Var("plajCantasi") || Var("koliBandiD2")) return Tur.Bant;
            if (Var("dondurma") || Var("recel") || Var("pasta")) return Tur.Dondurma;
            if (Var("oyuncakYengec") || Var("yayliPalyaco")) return Tur.YosunYengec;
            if (n.StartsWith("kumTepe") || Var("kumKalesi") || Var("kumKovasi")) return Tur.KumKovasi;
            if (Var("fincanKulesi") || Var("camFanus") || Var("kumbara")) return Tur.Fincan;
            return null;
        }

        /// Kaza panosu açılırken çalan arayüz sesi: kazanın türüne uyan gerçek kayıt (cam kırılması, pof, köpük, tıslama, karalama,
        /// ıslak şapırtı, kâğıt, kitap, kum, koli bandı; ses entegrasyonu 2026-12-22).
        public static void PanoSesi(Tur t)
        {
            switch (t)
            {
                case Tur.Kirilma: Ses.Cal(KirilmaSesi(SonKirilan), 0.8f); break;
                case Tur.Abajur: Ses.Cal(Ses.Tur.Kirilma, 0.6f, 1.1f); break; // abajurun camı
                case Tur.Kedi: Ses.Cal(Ses.Tur.KediTisla, 0.7f); break;
                case Tur.Sigorta: Ses.Cal(Ses.Tur.Sigorta, 0.7f); break;
                case Tur.Kopuk: Ses.Cal(Ses.Tur.Kopuk, 0.8f); break;
                case Tur.Su: Ses.Cal(Ses.Tur.Tepki, 0.7f, 1.3f); break;
                case Tur.Un: Ses.Cal(Ses.Tur.UnPof, 0.9f, 0.92f); break;
                case Tur.Pudra: Ses.Cal(Ses.Tur.UnPof, 0.8f, 1.15f); break;
                case Tur.Toz: Ses.Cal(Ses.Tur.UnPof, 0.8f, 0.85f); break;
                case Tur.Buhar: Ses.Cal(Ses.Tur.Buhar, 0.7f); break;
                case Tur.Cizim: Ses.Cal(Ses.Tur.Cizim, 0.7f); break;
                case Tur.Camur: case Tur.Krema: Ses.Cal(Ses.Tur.IslakPat, 0.9f); break;
                case Tur.BoyaKovasi: Ses.Cal(Ses.Tur.IslakPat, 0.9f, 0.9f); break;
                case Tur.Dondurma: Ses.Cal(Ses.Tur.IslakPat, 0.8f, 1.12f); break;
                case Tur.Rulo: case Tur.Hediye: Ses.Cal(Ses.Tur.Kagit, 0.8f); break;
                case Tur.Kitap: case Tur.Sapka: Ses.Cal(Ses.Tur.KitapDusme, 0.9f, 1.15f); break;
                case Tur.KumKovasi: Ses.Cal(Ses.Tur.KumDokulme, 0.8f); break;
                case Tur.Bant: Ses.Cal(Ses.Tur.BantCekme, 0.8f); break;
                case Tur.PatlakSimit: Dunya23Ses.Cal("pompa_patla", Ses.Tur.Kaza, 0.7f); break;
                case Tur.Kablo: Dunya23Ses.Cal("kablo_kivilcim", Ses.Tur.Sigorta, 0.7f); break;
                case Tur.Fincan: Ses.Cal(Ses.Tur.CarpmaSeramik, 0.8f); break;
                case Tur.YosunYengec: Dunya23Ses.Cal("palyaco_boing", Ses.Tur.Zipla, 0.8f); break;
                default: Ses.Cal(Ses.Tur.Firlat, 0.9f, 0.85f); break;
            }
        }

        /// Kazanın görünür efekti (kaza anında, çocuk yerine varınca). true: genel toz bulutu gerekmez.
        public static bool Oynat(Tur t, Transform kok, Vector3 cocuk, Vector3 hedef, MonoBehaviour sahip)
        {
            switch (t)
            {
                case Tur.Minder:
                    {
                        // kanepe trambolini: kanepedeki minderler havaya uçar, döner, yerine düşer (kırılmaz)
                        int n = 0;
                        foreach (var e in kok.GetComponentsInChildren<SurukleEsya>())
                        {
                            if (e.kimlik == null || !e.kimlik.StartsWith("yastik") || e.Tutuluyor || e.kirikMi) continue;
                            var p = e.transform.position;
                            if (new Vector2(p.x - hedef.x, p.z - hedef.z).sqrMagnitude > 2.6f) continue;
                            var tr = e.transform; float gec = 0.06f * n; var p0 = p;
                            Sequence.Create()
                                .Chain(Tween.PositionY(tr, p0.y + 0.55f + 0.1f * n, 0.3f, Ease.OutQuad, startDelay: gec))
                                .Group(Tween.Rotation(tr, tr.rotation * Quaternion.Euler(Random.Range(-40f, 40f), Random.Range(-60f, 60f), Random.Range(-30f, 30f)), 0.3f, startDelay: gec))
                                .Chain(Tween.PositionY(tr, p0.y, 0.3f, Ease.OutBounce));
                            Ses.Cal3B(Ses.Tur.Firlat, p, 0.8f, 1.1f - 0.08f * n, 12f);
                            n++;
                        }
                        Parcacik.Tutam(hedef + Vector3.up * 0.4f, new Color(0.86f, 0.80f, 0.70f), 6, 0.4f, 0.5f, 0.05f, 0.9f);
                        return true;
                    }
                case Tur.Kedi:
                    foreach (var hv in kok.GetComponentsInChildren<Hayvan>()) hv.Firla(0.9f);
                    return true;
                case Tur.Un:
                    Parcacik.Tutam(cocuk + Vector3.up * 0.9f, new Color(0.96f, 0.95f, 0.92f), 22, 0.7f, 0.8f, 0.12f, 1.6f);
                    Ses.Cal3B(Ses.Tur.UnPof, cocuk + Vector3.up, 0.9f, 0.92f, 12f); // pof!
                    return true;
                case Tur.Pudra:
                    Parcacik.Tutam(hedef + Vector3.up * 0.3f, new Color(0.93f, 0.74f, 0.74f), 20, 0.8f, 0.7f, 0.11f, 1.7f);
                    Ses.Cal3B(Ses.Tur.UnPof, hedef + Vector3.up * 0.3f, 0.8f, 1.15f, 12f);
                    return true;
                case Tur.Kopuk:
                    {
                        Parcacik.Tutam(cocuk + Vector3.up * 0.7f, new Color(0.93f, 0.96f, 0.98f), 18, 0.5f, 0.6f, 0.09f, 1.5f);
                        // köpük: baloncuk patırtısı (gerçek kayıt)
                        var p = cocuk + Vector3.up * 0.8f;
                        Ses.Cal3B(Ses.Tur.Kopuk, p, 0.8f, 1f, 10f);
                        return true;
                    }
                case Tur.Buhar:
                    {
                        // tık tık tık: çakmak, sonra tencereden buhar ve kapak hoplaması
                        for (int i = 0; i < 3; i++) Tween.Delay(sahip, i * 0.22f, _ => Ses.Cal3B(Ses.Tur.Tik, hedef, 0.9f, 0.8f, 10f));
                        Transform tencere = null;
                        foreach (var e in kok.GetComponentsInChildren<SurukleEsya>())
                            if (e.name.StartsWith("MtfTencere") || e.kimlik == "tencere") { tencere = e.transform; break; }
                        var bp = tencere != null ? tencere.position : hedef + Vector3.up * 0.2f;
                        Tween.Delay(sahip, 0.6f, _ =>
                        {
                            Parcacik.Tutam(bp + Vector3.up * 0.2f, new Color(0.90f, 0.91f, 0.92f), 14, 0.9f, 0.25f, 0.08f, 1.8f);
                            Ses.Cal3B(Ses.Tur.Kapak, bp, 0.8f, 1.5f, 12f);
                            Ses.Cal3B(Ses.Tur.Buhar, bp + Vector3.up * 0.2f, 0.8f, 1f, 12f); // buhar tıslaması
                            if (tencere != null) Tween.PunchLocalPosition(tencere, Vector3.up * 0.06f, 0.5f, 6);
                        });
                        return true;
                    }
                case Tur.Camur:
                    Parcacik.Sac(cocuk + Vector3.up * 0.1f, new Color(0.42f, 0.31f, 0.21f), 10, 0.45f);
                    Ses.Cal3B(Ses.Tur.IslakPat, cocuk, 0.9f, 0.85f, 12f);
                    return true;
                case Tur.Su:
                    Parcacik.Sac(cocuk + Vector3.up * 0.2f, new Color(0.60f, 0.74f, 0.86f), 10, 0.4f);
                    for (int i = 0; i < 3; i++) { var p = cocuk; Tween.Delay(sahip, i * 0.18f, _ => Ses.Cal3B(Ses.Tur.Tepki, p, 0.45f, 1.6f, 9f)); }
                    return true;
                case Tur.BoyaKovasi: // kırmızı boya sıçraması
                    Parcacik.Sac(cocuk + Vector3.up * 0.9f, new Color(0.80f, 0.16f, 0.14f), 14, 0.6f);
                    Ses.Cal3B(Ses.Tur.IslakPat, cocuk + Vector3.up, 0.9f, 0.9f, 12f);
                    return true;
                case Tur.PatlakSimit: // GÜM: şişme parçaları ve hava
                    Parcacik.Tutam(hedef + Vector3.up * 0.3f, new Color(0.40f, 0.66f, 0.80f), 12, 0.6f, 0.6f, 0.06f, 1.0f);
                    Dunya23Ses.Cal3B("pompa_patla", Ses.Tur.Kaza, hedef, 1f);
                    return true;
                case Tur.Kablo: // kıvılcım
                    Parcacik.Sac(hedef + Vector3.up * 0.2f, new Color(1f, 0.86f, 0.30f), 10, 0.5f);
                    Dunya23Ses.Cal3B("kablo_kivilcim", Ses.Tur.Sigorta, hedef, 0.9f);
                    return true;
                case Tur.Dondurma: // yapışkan tatlı sıçraması
                    Parcacik.Sac(cocuk + Vector3.up * 1.0f, new Color(0.98f, 0.80f, 0.86f), 10, 0.5f);
                    Ses.Cal3B(Ses.Tur.IslakPat, cocuk + Vector3.up, 0.8f, 1.12f, 12f);
                    return true;
                case Tur.KumKovasi: case Tur.YosunYengec: // kum savrulur
                    Parcacik.Tutam(cocuk + Vector3.up * 0.8f, new Color(0.93f, 0.83f, 0.60f), 16, 0.6f, 0.6f, 0.08f, 1.3f);
                    Ses.Cal3B(Ses.Tur.KumDokulme, cocuk, 0.8f, 1f, 12f);
                    return true;
                case Tur.Kitap: // kitaplar yere döküldü: tok kitap sesi, hafif toz
                    Parcacik.Sac(hedef + Vector3.up * 0.3f, new Color(0.86f, 0.80f, 0.70f), 8, 0.4f);
                    Ses.Cal3B(Ses.Tur.KitapDusme, hedef + Vector3.up * 0.3f, 0.9f, 1f, 12f);
                    return true;
                case Tur.Hediye: // paket kâğıdı yırtıldı
                    Parcacik.Sac(hedef + Vector3.up * 0.3f, new Color(0.90f, 0.80f, 0.52f), 8, 0.4f);
                    Ses.Cal3B(Ses.Tur.Kagit, hedef + Vector3.up * 0.3f, 0.8f, 1f, 12f);
                    return true;
                case Tur.Sapka: // şapka kulesi devrildi: hasır şapkalar hışırdayarak döküldü, hafif toz
                    Parcacik.Sac(hedef + Vector3.up * 1.1f, new Color(0.90f, 0.80f, 0.55f), 10, 0.45f);
                    Ses.Cal3B(Ses.Tur.KitapDusme, hedef + Vector3.up * 1f, 0.7f, 1.2f, 12f);
                    Ses.Cal3B(Ses.Tur.Kagit, hedef + Vector3.up * 1f, 0.5f, 0.8f, 10f);
                    return true;
                case Tur.Bant: // koli bandı cırrt diye söküldü
                    Ses.Cal3B(Ses.Tur.BantCekme, hedef + Vector3.up * 0.3f, 0.8f, 1f, 12f);
                    return true;
                case Tur.Fincan:
                    Parcacik.Sac(hedef + Vector3.up * 0.3f, new Color(0.96f, 0.94f, 0.88f), 10, 0.5f);
                    return false; // kırılma tozu da çıksın
            }
            return t == Tur.Cizim || t == Tur.Sigorta || t == Tur.Kirilma;
        }

        // ---------------- kaza fotoğrafı ----------------
        static RenderTexture foto, fotoBuyuk;
        public static Texture Foto => foto;
        /// Paylaşım kartı için aynı karenin büyük hâli (1080 geniş; yalnız sinematik çekimde).
        public static Texture FotoBuyuk => fotoBuyuk != null && fotoBuyukVar ? fotoBuyuk : foto;
        static bool fotoBuyukVar;

        /// Dünya kamerasını bir kez küçük dokuya çizer (donmuş kare). Doku bir kez kurulur, her kazada yeniden kullanılır.
        public static Texture FotoCek(Camera kaynak = null)
        {
            var kam = kaynak != null ? kaynak : Camera.main; if (kam == null) return null;
            if (foto == null) { foto = new RenderTexture(512, 350, 16, RenderTextureFormat.ARGB32) { name = "KazaFotografi" }; foto.Create(); }
            var eski = kam.targetTexture;
            kam.targetTexture = foto;
            // sinematik kamera: kadraj fotoğrafın (yatay) oranına göre yeniden sığdırılır — ikisi de tam, başlar kesilmez
            float eskiFov = kam.fieldOfView; var eskiYon = kam.transform.rotation;
            if (kaynak != null) AnneYakalar.FotoKadraji(kam, (float)foto.width / foto.height);
            kam.Render();
            fotoBuyukVar = false;
            if (kaynak != null)
            {
                if (fotoBuyuk == null) fotoBuyuk = new RenderTexture(1080, 738, 24, RenderTextureFormat.ARGB32) { name = "KazaFotografiBuyuk", antiAliasing = 2 };
                if (!fotoBuyuk.IsCreated()) fotoBuyuk.Create(); // FotoBuyukBirak'tan sonra yeniden kurulur
                kam.targetTexture = fotoBuyuk; kam.Render(); fotoBuyukVar = true;
            }
            kam.fieldOfView = eskiFov; kam.transform.rotation = eskiYon;
            kam.targetTexture = eski;
            return foto;
        }

        /// Büyük paylaşım fotoğrafının GPU belleğini bırakır (kaza panosu kapanınca; 1080x738, 2x MSAA + derinlik ≈ 16 MB oturum boyu
        /// kalıyordu, eski cihaz analizi 2026-12-22). Nesne durur; sonraki sinematik çekimde yeniden kurulur. Küçük fotoğraf (albüm) kalır.
        public static void FotoBuyukBirak()
        {
            fotoBuyukVar = false;
            if (fotoBuyuk != null && fotoBuyuk.IsCreated()) fotoBuyuk.Release();
        }

        // ---------------- başarı ----------------
        /// Çözüm yerinde ışıltı ve oradan 3B ses.
        public static void Isilti(Vector3 p)
        {
            Parcacik.Tutam(p + Vector3.up * 0.1f, new Color(1f, 0.86f, 0.50f), 10, 0.55f, 0.35f, 0.035f, 1.1f);
            Parcacik.Sac(p + Vector3.up * 0.15f, new Color(1f, 0.90f, 0.62f), 6, 0.35f);
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.8f, 1.05f, 12f);
        }

        /// Başarıdan sonra çocuk çözüm eşyasıyla kısa oynar (ilk 10 seviye, seviyeye özel); süresini döndürür (0: yok).
        public static float Oyna(string seviye, Cocuk c, Transform esya, Vector3 nokta, MonoBehaviour sahip)
        {
            if (c == null) return 0f;
            var ep = esya != null ? esya.position : nokta;
            c.BakDon(ep);
            switch (seviye)
            {
                case "Bolum01": // papatyaları bardağa/vazoya diziyor gibi: eğilir, çiçek yaprakları uçuşur
                    c.Hareket("Incele", 0.2f);
                    Tekrar(sahip, 3, 0.6f, i => { Parcacik.Tutam(ep + Vector3.up * 0.3f, i % 2 == 0 ? new Color(0.97f, 0.96f, 0.90f) : new Color(0.95f, 0.80f, 0.35f), 3, 0.25f, 0.15f, 0.025f, 0.9f); if (esya != null) Tween.PunchLocalRotation(esya, new Vector3(0, 0, 6f), 0.4f, 5); Ses.Cal3B(Ses.Tur.Isilti, ep, 0.35f, 1.2f + i * 0.1f, 8f); });
                    Tween.Delay(sahip, 1.6f, _ => c.Hareket("Sevinc", 0.2f));
                    return 2.6f;
                case "Bolum03": // kedi: yanına çömelip sever, kedi mırlar
                    c.Eylem("Sev", ep);
                    return 2.8f;
                case "Bolum05": // kar küresini sallar: kar taneleri
                    c.Hareket("Heyecan", 0.2f);
                    Tekrar(sahip, 4, 0.5f, i => { if (esya != null) Tween.ShakeLocalRotation(esya, new Vector3(0, 0, 18f), 0.4f, 10); Parcacik.Tutam(ep + Vector3.up * 0.2f, new Color(0.97f, 0.98f, 1f), 4, 0.3f, 0.2f, 0.02f, 1.0f); Ses.Cal3B(Ses.Tur.Isilti, ep, 0.3f, 1.4f, 8f); });
                    return 2.6f;
                case "Sv02": // çizgi film: televizyonun önünde dans
                    return c.Eylem("Dans", ep);
                case "Bolum04": // resim: alkışlar, renkli kırıntılar
                    c.Hareket("Alkis", 0.2f);
                    Tekrar(sahip, 3, 0.55f, i => Parcacik.Sac(ep + Vector3.up * 0.2f, i == 0 ? new Color(0.80f, 0.36f, 0.30f) : i == 1 ? new Color(0.89f, 0.70f, 0.30f) : new Color(0.38f, 0.58f, 0.52f), 4, 0.3f));
                    return 2.4f;
                case "Bolum06": // baloncuklar yükselir, patlar
                    c.Hareket("Heyecan", 0.2f);
                    Tekrar(sahip, 5, 0.45f, i => { Parcacik.Tutam(c.transform.position + Vector3.up * 1.0f, new Color(0.80f, 0.90f, 0.95f), 3, 0.7f, 0.4f, 0.05f, 1.3f); Ses.Cal3B(Ses.Tur.Tepki, c.transform.position + Vector3.up, 0.35f, 1.5f + i * 0.05f, 8f); });
                    return 2.6f;
                case "Sv04": // müzik kutusuyla kediyle birlikte sallanır
                    c.Hareket("Sevinc", 0.25f);
                    Tekrar(sahip, 4, 0.55f, i => { Ses.Cal3B(Ses.Tur.Isilti, ep, 0.3f, 0.9f + (i % 2) * 0.25f, 8f); Tween.PunchLocalRotation(c.transform, new Vector3(0, 0, i % 2 == 0 ? 6f : -6f), 0.5f, 2); });
                    return 2.6f;
                case "Bolum02": // prizler güvende: alkış, sonra kıkırdar
                    c.Hareket("Alkis", 0.2f);
                    Tween.Delay(sahip, 1.3f, _ => c.Kikir());
                    return 2.4f;
                case "Bolum07": // bahçe: yerinde hoplar, su damlaları
                    c.Zipla(0.4f);
                    Tekrar(sahip, 3, 0.6f, i => { Parcacik.Sac(c.transform.position + Vector3.up * 0.1f, new Color(0.60f, 0.74f, 0.86f), 4, 0.3f); if (i > 0) c.Zipla(0.3f); });
                    return 2.4f;
                case "Yn10_Araba": // kurmalı arabayı kucağında çevirir, heyecanla
                    c.Hareket("Heyecan", 0.2f);
                    Tekrar(sahip, 3, 0.6f, i => Ses.Cal3B(Ses.Tur.Kurma, ep, 0.35f, 1.1f, 8f)); // yay kurma
                    return 2.4f;
            }
            return 0f;
        }

        static void Tekrar(MonoBehaviour sahip, int n, float aralik, System.Action<int> is_)
        {
            for (int i = 0; i < n; i++) { int k = i; Tween.Delay(sahip, i * aralik, _ => is_(k)); }
        }
    }
}
