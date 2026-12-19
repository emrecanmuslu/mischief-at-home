using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dedektörün taradığı şüpheli nokta (kum tepeciği, yastık, kapalı kutu; Dünya 3, M3-2). Dokununca açılır: hedefse gizli eşya
    /// havaya süzülür ("bulundu"); tuzaksa yaylı palyaço / kurmalı yengeç BOİNG diye fırlar ("tuzakAcildi").
    /// </summary>
    public class DedektorNokta : Etkilesimli, IDokunulur, IBaslangicDurumu
    {
        public static readonly List<DedektorNokta> Hepsi = new();
        [Tooltip("Gerçek metal hedef burada")] public bool hedef;
        [Tooltip("Hedefse içinden çıkan eşya (başta gizli/kilitli)")] public string icindeki;
        [Tooltip("Tuzaksa fırlayan oyuncak (boş: kendi alt nesnesindeki TuzakFirlatici)")] public TuzakFirlatici tuzak;
        [Tooltip("Açılınca kaybolan örtü (kum yığını üstü, yastık); boş: nesne basılır")] public Transform ortu;
        [System.NonSerialized] public bool acildi;
        SurukleEsya gizli; // gizlenince kayıttan çıkar (Bul bulamaz): başta tutulur
        GameObject gizliSabit; // taşınamayan içindeki (ör. şeffaf kumbara): açılınca yerinde belirir

        protected override void OnEnable() { base.OnEnable(); Hepsi.Add(this); }
        protected override void OnDisable() { base.OnDisable(); Hepsi.Remove(this); }

        void Start()
        {
            if (tuzak == null) tuzak = GetComponentInChildren<TuzakFirlatici>(true);
            if (hedef && !acildi && Bul(icindeki) is Etkilesimli e)
            {
                if (e is SurukleEsya s) { gizli = s; s.Sakla(null); s.gameObject.SetActive(false); }
                else if (e != this) { gizliSabit = e.gameObject; StartCoroutine(SonraGizle()); } // önce kendi Start'ı çalışsın (ör. kumbara içindekini saklar)
            }
        }

        System.Collections.IEnumerator SonraGizle() { yield return null; if (!acildi && gizliSabit != null) gizliSabit.SetActive(false); }

        public void Dokun()
        {
            if (acildi) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; }
            Ac();
        }

        public void Ac()
        {
            acildi = true;
            var p = transform.position;
            // kazı: kum/örtü savrulur, yığın basılır
            Parcacik.Tutam(p + Vector3.up * 0.1f, new Color(0.93f, 0.83f, 0.60f), 10, 0.5f, 0.3f, 0.06f, 0.9f);
            Ses.Cal3B(Ses.Tur.Firlat, p, 0.7f, 0.8f, 10f);
            if (ortu != null) Tween.Scale(ortu, new Vector3(ortu.localScale.x * 1.2f, ortu.localScale.y * 0.25f, ortu.localScale.z * 1.2f), 0.3f, Ease.OutQuad);
            else Tween.PunchScale(transform, Vector3.one * 0.12f, 0.3f, 6);
            if (hedef)
            {
                if ((gizli != null ? gizli : Bul(icindeki)) is SurukleEsya s)
                {
                    s.gameObject.SetActive(true); s.transform.position = p;
                    s.Havada(p + Vector3.up * 0.35f, 0.5f);
                }
                else if (gizliSabit != null)
                {
                    var t = gizliSabit.transform; var ol = t.localScale;
                    gizliSabit.SetActive(true); t.localScale = ol * 0.2f; Tween.Scale(t, ol, 0.4f, Ease.OutBack);
                }
                Ses.Cal3B(Ses.Tur.Isilti, p, 0.8f, 1.1f, 12f); Titresim.Cal(Titresim.Tur.Orta);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "bulundu");
            }
            else
            {
                if (tuzak != null) tuzak.Firla();
                Titresim.Cal(Titresim.Tur.Uyari);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "tuzakAcildi");
            }
        }

        /// Yerleşim durumu: "hedef=1;icindeki=anahtar" (hedef nokta ve içinden çıkan eşya), "acik=1" açılmış başlar.
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            if (durum.Contains("hedef=1")) hedef = true;
            if (durum.Contains("hedef=0")) hedef = false;
            if (DurumMetni.Ayir(durum).TryGetValue("icindeki", out var ic)) icindeki = ic;
            if (durum.Contains("acik=1") || durum.Contains("bulundu")) { acildi = true; if (ortu != null) ortu.gameObject.SetActive(false); }
        }
    }
}
