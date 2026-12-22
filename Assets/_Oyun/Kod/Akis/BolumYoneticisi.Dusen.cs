using PrimeTween;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (mobil test 3, 2026-12-22): düşen yüksek hedef.
    /// Kullanıcı kararı: yüksekteki hedef çocuğun görüp ulaşabileceği bir yere düşerse ağır çekim biter, çocuk koşup yakalar
    /// (tabureyle tırmanmaz). Bilerek saklanan yerler (kutunun arkası, kapalı çekmece/dolap, oyuncunun elinde) bu kurala girmez;
    /// oyuncunun bilerek koyduğu yer (Konuldu olayı) verinin kendi geçişleriyle (yanlış yer, düzeltme payı) sayılır.
    /// Performans: yalnız yüksek hedefli durumda, gerçek saatle 0,25 sn'de bir yoklanır (her kare değil); Raycast/NavMesh yalnız
    /// eşya düşüp durulunca.
    public partial class BolumYoneticisi
    {
        /// Çocuğun elinin yetişmediği yükseklik (tabure/tırmanma eşiği; sakla-aranın "buluncaYuksek" eşiğiyle aynı).
        static float YuksekEsik => SurukleEsya.YetismeYuksekligi - 0.2f;
        const float DusenAralik = 0.25f, DusenDusus = 0.3f, DusenDurgunSure = 0.5f;

        SurukleEsya dusenHedef; Durum dusenDurum; float dusenY0, dusenYoklama, dusenDurgun;
        static readonly RaycastHit[] dusenVurus = new RaycastHit[12];
        static NavMeshPath dusenYol;

        /// Durumun yüksek hedefi (çocuğun yöneldiği eşya ya da sayaç kazasının tabureyle/tırmanarak uzandığı eşya) yükseğe konmuşsa izlenir.
        void DusenHazirla(Durum d)
        {
            dusenHedef = null; dusenDurum = null;
            var e = YuksekHedef(d);
            if (e == null) return;
            dusenHedef = e; dusenDurum = d; dusenY0 = e.transform.position.y; dusenDurgun = 0f; dusenYoklama = DusenAralik;
        }

        SurukleEsya YuksekHedef(Durum d)
        {
            if (d == null || string.IsNullOrEmpty(d.sureDolunca)) return null;
            var k = Veri.KazaBul(d.sureDolunca); if (k == null) return null;
            if (Etkilesimli.Bul(d.hedef) is SurukleEsya h && h.transform.position.y >= YuksekEsik) return h;
            if (!Tirmanir(k)) return null;
            var e = Etkilesimli.Bul(k.nereye) as SurukleEsya;
            if (e == null) e = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
            return e != null && e.transform.position.y >= YuksekEsik ? e : null;
        }

        static bool Tirmanir(Kaza k) => !string.IsNullOrEmpty(k.tasi) || k.tirmanYeri != Vector3.zero;

        /// Oyuncu hedefi bilerek bir yere koydu: yeni yer taban olur (alçağa konduysa verinin geçişi sayar, düşme sayılmaz).
        void DusenKonuldu(Olay o)
        {
            if (dusenHedef != null && o.tur == OlayTuru.Konuldu && o.esya == dusenHedef.kimlik) { dusenY0 = dusenHedef.transform.position.y; dusenDurgun = 0f; }
        }

        void DusenYokla()
        {
            if ((dusenYoklama -= Time.unscaledDeltaTime) > 0f) return;
            dusenYoklama = DusenAralik;
            var e = dusenHedef;
            if (!aktif || durum != dusenDurum || e == null || !e.gameObject.activeInHierarchy || e.kirikMi) { dusenHedef = null; return; }
            if (Time.timeScale == 0f || e.Yerlesiyor || e.kilitli || dusenY0 < YuksekEsik) { dusenDurgun = 0f; return; } // elde, yerleşiyor, kapalı yerde ya da bilerek alçağa kondu
            var p = e.transform.position;
            if (p.y >= YuksekEsik || p.y > dusenY0 - DusenDusus) { dusenDurgun = 0f; return; }
            // düşüş bitmiş olmalı: gövde durgun (0,5 sn)
            var rb = e.Govde;
            bool durgun = rb == null || rb.isKinematic || rb.IsSleeping() || rb.linearVelocity.sqrMagnitude < 0.01f;
            dusenDurgun = durgun ? dusenDurgun + DusenAralik : 0f;
            if (dusenDurgun < DusenDurgunSure) return;
            if (!Ulasilir(e) || !Gorunur(e)) return; // kutunun arkasına, mobilyanın içine düştü: kural dışı (yine yoklanır)
            DustuYakala(e);
        }

        /// Çocuk yürüyerek eşyanın yanına varabilir mi (yol haritasında tam yol). Yol haritası yoksa serbest sayılır.
        bool Ulasilir(SurukleEsya e)
        {
            var s = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            if (!NavMesh.SamplePosition(cocuk.transform.position, out var b, 1f, s)) return true;
            var p = e.transform.position;
            if (!NavMesh.SamplePosition(new Vector3(p.x, b.position.y, p.z), out var h, e.yaricap + 0.55f, s)) return false;
            dusenYol ??= new NavMeshPath();
            if (!NavMesh.CalculatePath(b.position, h.position, s, dusenYol) || dusenYol.status == NavMeshPathStatus.PathInvalid) return false;
            // yarım yol da sayılır (çocuk YolBulucu ile yarım yolu da yürür): yolun ucu eşyaya kol boyu yakınsa yetişir
            var k = dusenYol.corners; var son = k.Length > 0 ? k[k.Length - 1] : b.position;
            var f = son - p; f.y = 0f;
            return f.magnitude <= e.yaricap + 0.6f;
        }

        /// Çocuğun gözünden eşyanın merkezi ya da tepesi görünüyor mu (eşyanın kendisi, çocuk ve yerdeki ince halı/kilim sayılmaz).
        bool Gorunur(SurukleEsya e)
        {
            var goz = cocuk.SesKonumu;
            var c = e.GetComponentInChildren<Collider>();
            var m = c != null ? c.bounds.center : e.transform.position;
            float ust = c != null ? c.bounds.max.y - 0.02f : m.y;
            return Acik(goz, m, e) || Acik(goz, new Vector3(m.x, ust, m.z), e);
        }

        bool Acik(Vector3 a, Vector3 b, SurukleEsya e)
        {
            var d = b - a; float L = d.magnitude; if (L < 0.01f) return true;
            int n = Physics.RaycastNonAlloc(a, d / L, dusenVurus, L, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var col = dusenVurus[i].collider;
                if (col.transform.IsChildOf(e.transform) || col.transform.IsChildOf(cocuk.transform) || col.bounds.max.y < 0.06f) continue;
                return false;
            }
            return true;
        }

        /// Hedef çocuğun önüne düştü: ağır çekim biter, çocuk heyecanlanır, koşar, kapar (durumun kazası, tırmanmadan).
        /// Verinin "yere/alçağa konunca" kazası varsa o oynar (ör. Seviye 16: "Kavanoz tam boyunda").
        void DustuYakala(SurukleEsya e)
        {
            var d = durum; dusenHedef = null;
            string k = null;
            foreach (var g in d.gecisler)
                if (g.olay == OlayTuru.Konuldu && g.sonuc == Sonuc.Kaza && (g.yer == "yer" || g.yer == "alcak") && Uyar(g.esya, e.kimlik)) { k = g.kaza; break; }
            if (string.IsNullOrEmpty(k)) k = d.sureDolunca;
            if (string.IsNullOrEmpty(k) || Veri.KazaBul(k) == null) return;
            AgirBitir(); IpucuKapat(); Kilitle();
            durum = null; bekleyenKaza = bekleyenEsya = null; // tepki süresince yeni hamle sayılmaz
            cocuk.Heyecanlan();
            cocuk.ilgiHedef = e.transform;
            cocuk.BakDon(e.transform.position, adimli: false);
            Titresim.Cal(Titresim.Tur.Hafif);
            if (evKamerasi != null) evKamerasi.Ittir(1.06f, 0.2f, 0.3f, 0.4f); // küçük itme: "gördü!"
            Tween.Delay(this, 0.7f, t => { if (t.aktif) t.KazaYap(k, e); });
        }

        /// Kazanın hedefi yerdeyse tırmanma/tabure yok: çocuk doğrudan eşyaya koşar. Kaza yazısı tırmanmayı anlatıyorsa genel yazı.
        /// 'yerdeki' verilmezse kazanın kendi eşyası (nereye/kırılan) yoklanır (ör. hedef alçağa konmuşken sayaç bitti).
        Kaza YerdeKaza(Kaza k, SurukleEsya yerdeki)
        {
            bool tirmanir = Tirmanir(k);
            if (yerdeki == null)
            {
                if (!tirmanir) return k;
                yerdeki = Etkilesimli.Bul(k.nereye) as SurukleEsya;
                if (yerdeki == null) yerdeki = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
                if (yerdeki == null || !yerdeki.gameObject.activeInHierarchy || yerdeki.kilitli || yerdeki.transform.position.y >= YuksekEsik) return k;
            }
            var y = k.Kopya();
            y.tasi = null; y.tirmanYeri = Vector3.zero; y.nereye = yerdeki.kimlik;
            if (tirmanir) y.yazi = new Metin("kaza.dustu", "Tepeden düştü, tam önüne! Koştu, kaptı: yaramazlık başladı!");
            return y;
        }
    }
}
