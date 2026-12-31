using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Açılıp kapanan parça (kullanıcı kuralı 2026-12-13, keşif katmanı): çekmece kayar, dolap kapağı menteşeden döner.
    /// Dokununca açılır/kapanır (kilit varsa ve kapalıysa takırdar). İçindekiler kapalıyken alınamaz ve çekmeceyle birlikte
    /// hareket eder; açılınca alınabilir. İçine eşya konabilir (iç yuva); kapanınca içindeki eşyalar için
    /// "Konuldu eşya → kapaliYer" yayınlanır (ör. vazo kapalı dolapta = güvende). Update yok.
    /// </summary>
    public class Acilir : Etkilesimli, IDokunulur
    {
        public enum Tur { Cekmece, Kapak }
        public Tur tur;
        [Tooltip("Hareket eden parça (çekmece gövdesi ya da kapak; kapakta pivot menteşede)")]
        public Transform parca;
        [Tooltip("Çekmece: açıkken yerel kayma (metre)")]
        public Vector3 acikKayma = new(0, 0, 0.22f);
        [Tooltip("Kapak: açıkken yerel dönüş (derece)")]
        public Vector3 acikDonus = new(0, -105f, 0);
        public bool acik;
        [Tooltip("İç hacim (çekmecede parçanın, kapakta bu nesnenin yerel uzayında): içindeki eşyalar kapalıyken kilitli")]
        public Vector3 icMerkez, icBoyut = new(0.3f, 0.15f, 0.3f);
        [Tooltip("İçine konan eşyaların yuvası (serbest)")]
        public Yuva icYuva;
        [Tooltip("Boş değilse: kapanınca içindeki her eşya için 'Konuldu eşya → bu' yayınlanır")]
        public string kapaliYer;
        public float sure = 0.35f;

        Vector3 kapaliKonum; Quaternion kapaliAci; Kilit kilit; Sequence hareket;
        readonly List<SurukleEsya> icerik = new();
        Vector3 olcek; Tween vurguTw;

        void Awake()
        {
            if (parca == null) parca = transform;
            kapaliKonum = parca.localPosition; kapaliAci = parca.localRotation;
            kilit = GetComponent<Kilit>();
            if (kilit != null) kilit.Acildi += () => Tween.Delay(this, 0.25f, a => { if (!a.acik) a.Dokun(); });
            olcek = parca.localScale;
            if (tur == Tur.Kapak) KapakOlc();
        }

        void Start() { if (!acik) IceriAl(); else Yerlestir(true, true); }

        Transform IcUzay => tur == Tur.Cekmece ? parca : transform;

        bool Icinde(Vector3 dunya)
        {
            var y = IcUzay.InverseTransformPoint(dunya) - icMerkez;
            // üst sınır 1 cm içeride (D1-02, A3b): dolabın tablası üstünde duran eşya (y = üst sınır) içeride sayılıp kilitlenmesin
            return Mathf.Abs(y.x) <= icBoyut.x * 0.5f && y.y >= -icBoyut.y * 0.5f && y.y <= icBoyut.y * 0.5f - 0.01f && Mathf.Abs(y.z) <= icBoyut.z * 0.5f;
        }

        /// Kapanırken: iç hacimdeki eşyalar kilitlenir, kinematik olur; çekmecedeyse çekmeceye bağlanır (birlikte kayar).
        void IceriAl()
        {
            icerik.Clear();
            // seyrek (kapanış anı): bölümdeki eşyalar taranır
            foreach (var e in FindObjectsByType<SurukleEsya>(FindObjectsSortMode.None))
            {
                if (e.kirikMi || !Icinde(e.transform.position)) continue;
                icerik.Add(e);
                e.Sakla(tur == Tur.Cekmece ? parca : null);
            }
        }

        public void Dokun()
        {
            if (kilit != null && kilit.kapali && !acik)
            {
                kilit.Takirda(parca);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "kilitli");
                return;
            }
            acik = !acik;
            // açıldı: kapalı yerde sayılan eşyalar artık orada değil (bölüm hafızası için)
            if (acik && !string.IsNullOrEmpty(kapaliYer)) foreach (var e in icerik) if (e != null) Olaylar.Yayinla(OlayTuru.Alindi, e.kimlik, kapaliYer);
            if (!acik) IceriAl();
            else if (tur == Tur.Kapak) MenteseSec();
            Yerlestir(acik, false);
            // açılış: eski menteşe/kayma sesi; kapanış: tok dolap kapanması (çekmecede biraz ince)
            if (acik) Ses.Cal3B(Ses.Tur.Kapak, parca.position, 0.75f, tur == Tur.Cekmece ? 0.85f : 1f, 10f);
            else Ses.Cal3B(Ses.Tur.DolapKapanma, parca.position, 0.75f, tur == Tur.Cekmece ? 1.1f : 1f, 10f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, acik ? "acik" : "kapali");
        }

        void Yerlestir(bool ac, bool hemen)
        {
            hareket.Stop();
            Vector3 hk = tur == Tur.Cekmece && ac ? kapaliKonum + acikKayma : kapaliKonum;
            Quaternion ha = tur == Tur.Kapak && ac ? kapaliAci * Quaternion.Euler(acikDonus) : kapaliAci;
            if (hemen) { parca.localPosition = hk; parca.localRotation = ha; Bitti(ac); return; }
            var s = Sequence.Create();
            if (tur == Tur.Cekmece) s.Group(Tween.LocalPosition(parca, hk, sure, ac ? Ease.OutBack : Ease.InOutQuad));
            else s.Group(Tween.LocalRotation(parca, ha, sure * 1.2f, ac ? Ease.OutBack : Ease.InOutQuad));
            s.ChainCallback(this, a => a.Bitti(ac));
            hareket = s; // hızlı aç-kapa (2026-12-15): yarım kalan açılış, kapanırken içeri konan eşyayı geri fırlatmasın
        }

        void Bitti(bool ac)
        {
            if (ac)
            {
                // açıldı: içindekiler alınabilir. Çekmecede (kullanıcı kuralı 2026-12-13) içindekiler havaya kalkar ve çekmecenin
                // üstünde, kameraya doğru süzülerek bekler: ekranda hep görünür, oyuncu oradan tutar. Birden çoksa yan yana dizilir.
                if (tur == Tur.Cekmece) Firlat();
                else foreach (var e in icerik) if (e != null) e.Cikar();
                icerik.Clear();
                return;
            }
            // kapandı: içeride kalan eşyalar "kapalı yerde"
            if (string.IsNullOrEmpty(kapaliYer)) return;
            Tween.PunchScale(parca, olcek * 0.03f, 0.2f, 6);
            foreach (var e in icerik) if (e != null) Olaylar.Yayinla(OlayTuru.Konuldu, e.kimlik, kapaliYer);
        }

        /// Eşya bu kapalı kabın içinde mi (ipucu kapağı parlatsın)?
        public bool Kilitli => kilit != null && kilit.kapali;
        public bool Iceriyor(SurukleEsya e) => !acik && icerik.Contains(e);

        EvKamerasi evKam;

        void Firlat()
        {
            var kam = Camera.main;
            var ic = parca.TransformPoint(icMerkez);
            var kamYon = kam != null ? kam.transform.position - ic : -parca.forward; kamYon.y = 0; kamYon = kamYon.sqrMagnitude > 0.0001f ? kamYon.normalized : Vector3.back;
            var yan = kam != null ? kam.transform.right : parca.right; yan.y = 0; yan.Normalize();
            int n = 0; foreach (var e in icerik) if (e != null) n++;
            // mobilyanın tepesi (seyrek: açılış anı): eşya onun üstüne çıkar, gövdenin önüne yapışık görünmez
            float tepe = ic.y;
            var mobilya = transform.parent != null ? transform.parent : transform;
            foreach (var rd in mobilya.GetComponentsInChildren<Renderer>()) if (rd.enabled) tepe = Mathf.Max(tepe, rd.bounds.max.y);
            int i = 0; Vector3 toplam = Vector3.zero;
            foreach (var e in icerik)
            {
                if (e == null) continue;
                e.Cikar();
                float bosluk = Mathf.Max(0.12f, e.yaricap * 2.2f);
                // mobilyanın önünde (kameraya doğru) ve yukarıda: gövdeye ya da üst çekmeceye gömülmez, ekranda açıkça görünür
                var nokta = ic + kamYon * 0.3f + yan * ((i - (n - 1) * 0.5f) * bosluk);
                nokta.y = Mathf.Clamp(tepe + 0.26f, ic.y + 0.35f, ic.y + 0.75f) + e.boy * 0.5f; // TV sehpası gibi uzun mobilyada çok yükselmesin
                // tutma noktası (eşyanın ortası) bu noktada dursun: taban yarım boy aşağıda
                nokta -= Vector3.up * e.boy * 0.5f;
                var eh = e; var nk = nokta; float gecik = 0.06f * i;
                Tween.Delay(this, gecik, a => eh.Havada(nk, 0.5f));
                toplam += nk + Vector3.up * e.boy * 0.5f;
                i++;
            }
            // kamera çekmeceye ortalanır (kullanıcı 2026-12-13): içindekiler çıkarken çocuk takibi kadrajı kaydırmasın
            if (i > 0)
            {
                if (evKam == null) evKam = FindAnyObjectByType<EvKamerasi>(); // seyrek: yalnız çekmece açılışında
                if (evKam != null) evKam.YakinBak((toplam / i + ic) * 0.5f, evKam.Zoom, 3f);
            }
        }

        /// Kapak kameraya göre açılır (kullanıcı kuralı 2026-12-13): menteşe kameranın tarafındaysa kapak açılınca içerisiyle
        /// kamera arasına girer. Kapalıyken menteşe karşı kenara alınır, kapak kameradan uzağa döner.
        /// Mobil test 2 (2026-12-21, Bölüm 3 kapaklı dolap): eski hâl yalnız menteşenin x'ini ve çocukların konumunu aynalıyordu;
        /// Blender modelli kapaklarda (0ae924a) kapak ağı menteşe nesnesinin kendisinde ve dönüş yerel z'de olduğu için kapak
        /// dolabın dışına taşıyor, içe doğru açılıp dışarıda kapanıyordu. Şimdi kapak geometrisi kapak ortasından aynalanır
        /// (genişlik ekseninde ters ölçek + menteşe karşı kenara), dönüş tümden ters çevrilir. Yatay menteşe (fırın, sandık)
        /// ve çift kanat (gardırop, tezgâh) değişmez.
        Vector3 kapakMerkez, kapakBoyut; bool kapakOlcu, ciftBakildi, ciftKanat;

        void KapakOlc()
        {
            if (parca == transform || parca.parent == null) return;
            var rs = parca.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            kapakMerkez = parca.parent.InverseTransformPoint(b.center); kapakBoyut = b.size; kapakOlcu = true;
        }

        void MenteseSec()
        {
            var kam = Camera.main; if (kam == null || !kapakOlcu) return;
            var ust = parca.parent;
            var eksen = kapaliAci * acikDonus.normalized; // dönüş ekseni (ebeveyn uzayı)
            if (eksen.sqrMagnitude < 0.5f || Mathf.Abs(Vector3.Dot(ust.TransformDirection(eksen).normalized, Vector3.up)) < 0.8f) return;
            // genişlik ekseni: kapağın menteşeden ortasına uzandığı yerel eksen
            var d = kapakMerkez - kapaliKonum; d -= Vector3.Project(d, eksen);
            if (d.sqrMagnitude < 1e-4f) return;
            int gi = 0; float en = -1f;
            for (int i = 0; i < 3; i++)
            {
                var ax = Vector3.zero; ax[i] = 1f; float k = Mathf.Abs(Vector3.Dot(kapaliAci * ax, d));
                if (k > en) { en = k; gi = i; }
            }
            var genis = kapaliAci * (gi == 0 ? Vector3.right : gi == 1 ? Vector3.up : Vector3.forward);
            var dw = Vector3.Project(d, genis);
            var kamYerel = ust.InverseTransformPoint(kam.transform.position) - kapakMerkez;
            if (Vector3.Dot(kamYerel, dw) >= 0f) return; // kamera kapağın serbest kenarı tarafında (menteşe karşıda): doğru
            if (CiftKanat()) return;
            hareket.Stop(); parca.localRotation = kapaliAci;
            kapaliKonum += 2f * dw; parca.localPosition = kapaliKonum;
            var s = parca.localScale; s[gi] = -s[gi]; parca.localScale = s; olcek = s;
            acikDonus = -acikDonus;
        }

        /// Yanında yan yana ikinci kanat varsa (gardırop, tezgâh altı) menteşeler tasarım gereği sabittir (seyrek: ilk açılışta bir kez).
        bool CiftKanat()
        {
            if (ciftBakildi) return ciftKanat;
            ciftBakildi = true;
            var c = parca.parent.TransformPoint(kapakMerkez);
            float gen = Mathf.Max(kapakBoyut.x, kapakBoyut.z);
            foreach (var a in FindObjectsByType<Acilir>(FindObjectsSortMode.None))
            {
                if (a == this || a.tur != Tur.Kapak || !a.kapakOlcu) continue;
                var f = a.parca.parent.TransformPoint(a.kapakMerkez) - c;
                if (Mathf.Abs(f.y) < kapakBoyut.y * 0.3f && new Vector2(f.x, f.z).magnitude < gen * 1.3f) { ciftKanat = true; break; }
            }
            return ciftKanat;
        }

        public override void Vurgu(bool a)
        {
            vurguTw.Stop(); parca.localScale = olcek;
            if (a) vurguTw = Tween.Scale(parca, olcek * 1.05f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true); // ipucu turunda zaman dururken de nabız atar
        }
    }
}
