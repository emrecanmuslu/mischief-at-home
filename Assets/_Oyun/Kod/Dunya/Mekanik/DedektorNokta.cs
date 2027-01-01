using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dedektörün taradığı şüpheli nokta (kum tepeciği, yastık, kapalı kutu; Dünya 3, M3-2). Dokununca açılır: hedefse gizli eşya
    /// havaya süzülür ("bulundu"); tuzaksa yaylı palyaço / kurmalı yengeç BOİNG diye fırlar ("tuzakAcildi").
    /// </summary>
    public class DedektorNokta : Etkilesimli, IDokunulur, IBaslangicDurumu, IVarisTepkisi
    {
        public static readonly List<DedektorNokta> Hepsi = new();
        [Tooltip("Gerçek metal hedef burada")] public bool hedef;
        [Tooltip("Hedefse içinden çıkan eşya (başta gizli/kilitli)")] public string icindeki;
        [Tooltip("Tuzaksa fırlayan oyuncak (boş: kendi alt nesnesindeki TuzakFirlatici)")] public TuzakFirlatici tuzak;
        [Tooltip("Açılınca kaybolan örtü (kum yığını üstü, yastık); boş: nesne basılır")] public Transform ortu;
        [Tooltip("Açmak için kaç dokunuş (kum tepeciği 3: her dokunuşta kum savrulur, yığın alçalır; gece denetimi 2026-12-28). 1: tek dokunuş")]
        public int kazmaSayisi = 1;
        [System.NonSerialized] public bool acildi;
        int kazilan;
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

        /// Yanlış (tuzaklı) tepeciği açmanın bedeli: çocuğun sayacından düşen süre (sn). Kullanıcı kararı 2026-12-22 (D3-7):
        /// açmak serbest kalır ama her tepeciğe sırayla dokunup dedektörü atlamak pahalıya patlar.
        public const float CezaSaniye = 3f;
        /// Bu bölümdeki ceza (A4 zorluk kararı 2026-12-22): bölüm verisi verirse o (finallerde 1,5 sn), yoksa CezaSaniye.
        public static float BolumCezasi { get { var y = BolumYoneticisi.Etkin; return y != null && y.Veri != null && y.Veri.dedektorCeza > 0f ? y.Veri.dedektorCeza : CezaSaniye; } }

        [Tooltip("Kazı mini oyunu (çeşitlendirme 81–100, 2026-12-28; durum \"tur=firca|olta\"): firca kumu katman katman fırçala (D2),\n" +
                 "olta mıknatısla içinden çek (D3). Boş: dokunuşla kazılır. kod: olta künyesindeki şifre (S92)")]
        public string tur = "", kod = "";

        public void Dokun()
        {
            if (acildi) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; } // açılmış tepecik: ceza yok
            if (!string.IsNullOrEmpty(tur))
            {
                if (KecePopUp.Acik) return;
                var p = transform.position;
                var ayar = new PopUpAyar { tur = tur, kaziHedef = hedef, kaziEsya = icindeki ?? "", kod = hedef ? kod : "", tohum = Mathf.Abs(Mathf.RoundToInt(p.x * 37f + p.z * 11f)) };
                ayar.gurultu = m => { var gb = FindFirstObjectByType<GurultuBari>(); if (gb != null) gb.Ekle(m, p); };
                Tween.PunchScale(transform, Vector3.one * 0.06f, 0.2f, 6);
                KecePopUp.Ac(PopUpModu.Kazi, ayar, r =>
                {
                    if (r != 1 || this == null || acildi) return;
                    bool tz = !hedef; Ac(); if (tz) Ceza();
                });
                return;
            }
            if (++kazilan < kazmaSayisi) { Kaz(); return; }
            bool tuzakli = !hedef;
            Ac();
            if (tuzakli) Ceza();
        }

        /// Ara kazı dokunuşu: bir avuç kum savrulur, yığın biraz alçalır (kürek sesi, hafif titreşim). Son dokunuşta Ac().
        void Kaz()
        {
            var p = transform.position;
            Parcacik.Tutam(p + Vector3.up * 0.08f, new Color(0.93f, 0.83f, 0.60f), 6, 0.35f, 0.2f, 0.05f, 0.7f);
            Ses.Cal3B(Ses.Tur.Firlat, p, 0.45f, 0.95f + 0.1f * kazilan, 8f);
            Titresim.Cal(Titresim.Tur.Hafif);
            var t = ortu != null ? ortu : transform;
            Tween.StopAll(t);
            var o = t.localScale; Tween.Scale(t, new Vector3(o.x * 1.06f, o.y * 0.78f, o.z * 1.06f), 0.18f, Ease.OutQuad);
        }

        /// Oyuncu tuzaklı tepeciği açtı: süreden CezaSaniye düşer (oyuncu öbür odadayken de), sayacın yanında kısa kırmızı
        /// "-3 sn" (finallerde "-1,5 sn") belirir, kamera kısaca sarsılır (Ayarlar → efekt azalt açıksa sarsıntı yok; EvKamerasi.Sars uyar).
        /// Yalnız oyuncunun dokunuşunda: Ac()'ı doğrudan çağıran test/kurulum yolları ceza almaz.
        void Ceza()
        {
            var y = BolumYoneticisi.Etkin;
            if (y == null || !y.Oynaniyor) return;
            float sn = BolumCezasi;
            if (y.SureCezasi(sn, this)) SureCezaYazisi.Goster(sn);
            if (EvKamerasi.Etkin != null) EvKamerasi.Etkin.Sars(0.6f);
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

        /// Kaza varışı (Kaza.tetik; S92 "kutuları yırttı, palyaçolar fırladı", 2027-01-01): bu ve yakındaki tuzaklı kutulardan
        /// palyaçolar sırayla BOİNG diye fırlar, renkli hediye kâğıdı parçaları saçılır.
        public void CocukVardi()
        {
            int i = 0;
            foreach (var d in FindObjectsByType<DedektorNokta>(FindObjectsSortMode.None))
            {
                if (d.tuzak == null || (d.transform.position - transform.position).sqrMagnitude > 2.6f) continue;
                var tz = d.tuzak; var p = d.transform.position + Vector3.up * 0.15f;
                Tween.Delay(d, 0.18f * i++, x => { tz.Firla(false); Parcacik.Sac(p, new Color(0.90f, 0.35f, 0.40f), 8, 0.7f); Parcacik.Sac(p, new Color(0.35f, 0.65f, 0.85f), 8, 0.7f); });
            }
        }

        /// Yerleşim durumu: "hedef=1;icindeki=anahtar" (hedef nokta ve içinden çıkan eşya), "acik=1" açılmış başlar.
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            if (durum.Contains("hedef=1")) hedef = true;
            if (durum.Contains("hedef=0")) hedef = false;
            var dm = DurumMetni.Ayir(durum);
            if (dm.TryGetValue("icindeki", out var ic)) icindeki = ic;
            if (dm.TryGetValue("tur", out var tr)) tur = tr;
            if (dm.TryGetValue("kod", out var kd)) kod = kd;
            if (durum.Contains("acik=1") || durum.Contains("bulundu")) { acildi = true; if (ortu != null) ortu.gameObject.SetActive(false); }
        }
    }
}
