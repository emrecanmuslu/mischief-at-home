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

        Vector3 kapaliKonum; Quaternion kapaliAci; Kilit kilit; Tween hareket;
        readonly List<SurukleEsya> icerik = new();
        Vector3 olcek; Tween vurguTw;

        void Awake()
        {
            if (parca == null) parca = transform;
            kapaliKonum = parca.localPosition; kapaliAci = parca.localRotation;
            kilit = GetComponent<Kilit>();
            if (kilit != null) kilit.Acildi += () => Tween.Delay(this, 0.25f, a => { if (!a.acik) a.Dokun(); });
            olcek = parca.localScale;
        }

        void Start() { if (!acik) IceriAl(); else Yerlestir(true, true); }

        Transform IcUzay => tur == Tur.Cekmece ? parca : transform;

        bool Icinde(Vector3 dunya)
        {
            var y = IcUzay.InverseTransformPoint(dunya) - icMerkez;
            return Mathf.Abs(y.x) <= icBoyut.x * 0.5f && Mathf.Abs(y.y) <= icBoyut.y * 0.5f && Mathf.Abs(y.z) <= icBoyut.z * 0.5f;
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
            if (!acik) IceriAl();
            Yerlestir(acik, false);
            Ses.Cal3B(Ses.Tur.Kapak, parca.position, 0.75f, tur == Tur.Cekmece ? 0.85f : 1f, 10f);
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
        }

        void Bitti(bool ac)
        {
            if (ac)
            {
                // açıldı: içindekiler alınabilir (çekmecede yerinde durur; tutulunca çekmeceden çıkar)
                foreach (var e in icerik) if (e != null) e.Cikar();
                icerik.Clear();
                return;
            }
            // kapandı: içeride kalan eşyalar "kapalı yerde"
            if (string.IsNullOrEmpty(kapaliYer)) return;
            Tween.PunchScale(parca, olcek * 0.03f, 0.2f, 6);
            foreach (var e in icerik) if (e != null) Olaylar.Yayinla(OlayTuru.Konuldu, e.kimlik, kapaliYer);
        }

        public override void Vurgu(bool a)
        {
            vurguTw.Stop(); parca.localScale = olcek;
            if (a) vurguTw = Tween.Scale(parca, olcek * 1.05f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }
    }
}
