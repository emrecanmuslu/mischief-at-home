using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

namespace Yaramaz
{
    /// <summary>Dokunulan eşya: aç/kapa, yak/söndür, çal. Her dokunuşta "Dokunuldu" yayınlanır (yer: "acik"/"kapali").</summary>
    public class DokunEsya : Etkilesimli, IDokunulur, IBaslangicDurumu
    {
        public bool acik;
        [Tooltip("Açıkken görünen / kapalıyken görünen parçalar (isteğe bağlı)")]
        public GameObject acikGorunum, kapaliGorunum;
        public UnityEvent<bool> degisti = new();
        [Tooltip("Bir kez değişir, sonra geri dönmez (kutu kapağı açılır kalır; vana kapanır kalır)")]
        public bool tekSefer;
        [Tooltip("Açılınca alınabilir olan eşyaların kimlikleri (içindekiler)")]
        public string[] icindekiler;
        [Tooltip("Açılınca içindekiler kutunun önüne (kameraya doğru) bu kadar uzağa düşer (metre)")]
        public float cikisMesafe = 0.16f;
        [Tooltip("Düşen eşyalar arası yan aralık (metre)")]
        public float cikisAraligi = 0.12f;
        [Tooltip("Açmak için keçe pencerede çark çevrilir (musluk/vana, 2026-12-15); kilit açılınca kendiliğinden açılmaz")]
        public bool cevirerekAc;
        [Tooltip("Çevirerek açılınca dünyada dönen parça (boş: kilidin anahtarı, ör. takılan musluk kolu)")]
        public Transform donenParca;
        [Tooltip("Kollu vana (2026-12-27, kullanıcı kuralı: fiziksel iş tek dokunuşla bitmez): açmak da kapamak da keçe pencerede kol elle çevrilerek olur (KecePopUp Vana, vanaKolu)")]
        public bool kolluVana;
        Vector3 olcek; Tween vurguTw; Kilit kilit; bool ilkAcik;
        /// Elle yapılan iş (2026-12-27, kullanıcı kuralı): şalter kolu aşağı çekilir / yukarı itilir (KecePopUp Salter), mutfak
        /// zamanlayıcısının kadranı çevrilir (Kadran "zamanlayici"). Kimlikten: dünyadaki her şalter ve zamanlayıcı aynı pencereyi açar.
        enum ElIs { Yok, Salter, Zamanlayici, CatiKapagi }
        ElIs ElIsTuru => kimlik == "salter" ? ElIs.Salter : kimlik == "zamanlayici" ? ElIs.Zamanlayici : kimlik == "catiKapagi" ? ElIs.CatiKapagi : ElIs.Yok;
        /// Bölüm verisi (D3-8, A3b): "kilit=kimlik" başka bir eşyanın kilidine bağlı (ör. vana dolabının kilidi açılmadan vana dönmez;
        /// kilit açılınca kendiliğinden dönmez, oyuncu dokunur). "fiskiye=x,z" açıkken o noktada fıskiye su saçar.
        string bagliKilit; Vector2? fiskiyeYeri; FiskiyeSuyu fiskiye;
        /// T2 seviye tut (çeşitlendirme 81–100, 2026-12-28): "seviye=kovaKimlik" — kollu musluk tıpalı kovaya açılınca su seviyesi
        /// penceresi açılır (musluğu aç-kıs, suyu bantta tut). Tıpa yoksa eski vana kolu penceresi (su gidere akar).
        string seviyeKap;
        /// Bölüm kurulumunda yerleşim ölçeği verildi: vurgu sonrası dönülen ölçek budur.
        public void OlcekYenile() => olcek = transform.localScale;

        void Awake()
        {
            olcek = transform.localScale; ilkAcik = acik; Gorunum();
            kilit = GetComponent<Kilit>();
            if (kilit != null && !cevirerekAc && !kolluVana && ElIsTuru == ElIs.Yok) kilit.Acildi += () => Tween.Delay(this, 0.3f, d => { if (!d.acik) d.Dokun(); });
        }

        /// Yerleşim durumu (Dünya 2, 2026-12-19): "acik=1" açık başlar (ör. açık duran çatı kapağı/pencere; dokununca kapanır).
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("acik", out var v)) { acik = v == "1"; ilkAcik = acik; Gorunum(); }
            if (d.TryGetValue("kilit", out var k)) bagliKilit = k;
            if (d.TryGetValue("seviye", out var sv)) seviyeKap = sv;
            if (d.TryGetValue("fiskiye", out var f))
            {
                var p = f.Split(',');
                if (p.Length == 2 && float.TryParse(p[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var fx)
                    && float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var fz)) fiskiyeYeri = new Vector2(fx, fz);
            }
        }

        void Start()
        {
            if (kilit == null && !string.IsNullOrEmpty(bagliKilit) && Bul(bagliKilit) is Etkilesimli ke) kilit = ke.GetComponentInChildren<Kilit>();
            if (fiskiyeYeri.HasValue)
            {
                var r = GetComponentInChildren<Renderer>();
                fiskiye = FiskiyeSuyu.Kur(transform.parent, new Vector3(fiskiyeYeri.Value.x, 0f, fiskiyeYeri.Value.y), r != null ? r.sharedMaterial : null);
                fiskiye.Ayarla(acik);
                degisti.AddListener(fiskiye.Ayarla);
            }
        }

        public void Dokun()
        {
            if (kilit != null && kilit.kapali && !acik && kilit.SifreMi) { kilit.SifreAc(); return; }
            if (kilit != null && kilit.kapali && !acik)
            {
                kilit.Takirda(kapaliGorunum != null ? kapaliGorunum.transform : transform);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "kilitli");
                return;
            }
            if (Bitti) { Tween.PunchScale(transform, olcek * 0.06f, 0.25f, 6); return; }
            if ((kolluVana || cevirerekAc) && !acik && !string.IsNullOrEmpty(seviyeKap) && Bul(seviyeKap) is Etkilesimli sk && sk.GetComponent<SuKaldirma>() is SuKaldirma su && su.SeviyeAcilir)
            {
                if (KecePopUp.Acik) return;
                KecePopUp.Ac(PopUpModu.Seviye, new PopUpAyar { bant = new Vector2(0.58f, 0.72f) }, s =>
                {
                    if (this == null || su == null) return;
                    if (s > 0 && !acik) Degistir(); else if (s < 0) su.Tasti();
                });
                return;
            }
            if (kolluVana)
            {
                if (KecePopUp.Acik) return;
                bool kapat = acik;
                KecePopUp.Ac(PopUpModu.Vana, s => { if (s > 0 && this != null && acik == kapat) Degistir(); }, ayar: new PopUpAyar { vanaKolu = true, vanaKapat = kapat });
                return;
            }
            // çark musluk açıkken (Sv28 bahçe musluğu): kapatmak da elle; kolu sağa çevirip suyu kes (vana kolu penceresi)
            if (cevirerekAc && acik)
            {
                if (KecePopUp.Acik) return;
                KecePopUp.Ac(PopUpModu.Vana, s => { if (s > 0 && this != null && acik) Degistir(); }, ayar: new PopUpAyar { vanaKolu = true, vanaKapat = true });
                return;
            }
            switch (ElIsTuru)
            {
                case ElIs.Salter:
                {
                    if (KecePopUp.Acik) return;
                    bool indir = acik;
                    KecePopUp.Ac(PopUpModu.Salter, new PopUpAyar { salterIndir = indir }, s => { if (s > 0 && this != null && acik == indir) Degistir(); });
                    return;
                }
                case ElIs.CatiKapagi when acik: // çatı kapağı (2026-12-28, S71): aşağı çekilir, sürgülenir
                    if (KecePopUp.Acik) return;
                    KecePopUp.Ac(PopUpModu.CatiKapagi, new PopUpAyar(), s => { if (s > 0 && this != null && acik) Degistir(); });
                    return;
                case ElIs.Zamanlayici when !acik:
                    if (KecePopUp.Acik) return;
                    KecePopUp.Ac(PopUpModu.Kadran, s => { if (s > 0 && this != null && !acik) Degistir(); }, ayar: new PopUpAyar { kadran = "zamanlayici" });
                    return;
            }
            if (cevirerekAc && !acik)
            {
                if (KecePopUp.Acik) return;
                KecePopUp.Ac(PopUpModu.Vana, s => { if (s > 0) Degistir(); });
                return;
            }
            Degistir();
        }

        void Degistir()
        {
            if (cevirerekAc && !acik)
            {
                // çark dünyada da döner (takılan kol): pencerede çevrilen bir buçuk tur
                var d = donenParca;
                if (d == null && kilit != null && Bul(kilit.anahtar) is Etkilesimli k) d = k.transform;
                if (d != null) { var bas = d.localRotation; Tween.Custom(d, 0f, -540f, 0.7f, (t, v) => t.localRotation = bas * Quaternion.AngleAxis(v, Vector3.up), Ease.OutCubic); }
            }
            acik = !acik; Gorunum();
            if (acik && icindekiler != null) Bosalt();
            Tween.StopAll(transform); transform.localScale = olcek;
            Tween.PunchScale(transform, olcek * 0.15f, 0.3f, 6);
            Ses.Cal3B(DokunSesi(), transform.position, 0.8f); // düğme/anahtar/kapak/kapı: dünyadaki yerinden
            Titresim.Cal(Titresim.Tur.Hafif, 0.8f);
            degisti?.Invoke(acik);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, acik ? "acik" : "kapali");
        }

        /// Seviye penceresine bağlı musluk (T2, "seviye=…"): su ancak pencereyle açılır.
        public bool Seviyeli => !string.IsNullOrEmpty(seviyeKap);
        /// Açık musluğu pencere açmadan kapatır (2026-12-31, SuKaldirma: tıpasız açılıp boşa akan seviyeli musluk geri kapanır, yeniden denenir).
        public void Kapat() { if (acik) Degistir(); }

        /// Bir kez açıldı, artık dokunmanın işi yok (parmak mıknatısı yanındaki eşyaları seçebilir).
        public bool Bitti => tekSefer && acik != ilkAcik;

        /// Açılınca içindekiler kutudan havaya fırlar ve kutunun üstünde, kameraya doğru yan yana süzülüp parlar
        /// (kullanıcı kararı 2026-12-13): geri düşmez, kutuya girmez; oyuncu havadayken tutar.
        /// Dokunuşun sesi (ses entegrasyonu 2026-12-22): ışık anahtarı/şalter "tık-klak", kapı gıcırtısı/kapanışı, içi dolu kutu kapağı, öbürleri tık.
        Ses.Tur DokunSesi() => kimlik switch
        {
            "salter" or "isik" or "akvaryumIsigi" => Ses.Tur.IsikAnahtari,
            "kapi" => acik ? Ses.Tur.KapiAcilis : Ses.Tur.KapiKapanma,
            _ => icindekiler != null && icindekiler.Length > 0 ? Ses.Tur.Kapak : Ses.Tur.Tik,
        };

        void Bosalt()
        {
            var kam = Camera.main;
            var p = transform.position;
            var yon = kam != null ? kam.transform.position - p : -transform.forward; yon.y = 0;
            yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.back;
            var yan = Vector3.Cross(Vector3.up, yon);
            // kutunun üst yüksekliği (açık kapak hariç değil; üstünde süzülür)
            float ust = p.y;
            foreach (var r in GetComponentsInChildren<Renderer>()) if (acikGorunum == null || !r.transform.IsChildOf(acikGorunum.transform)) ust = Mathf.Max(ust, r.bounds.max.y);
            int n = icindekiler.Length;
            for (int i = 0; i < n; i++)
            {
                if (!(Bul(icindekiler[i]) is SurukleEsya e)) continue;
                e.kilitli = false;
                var hedef = p + yon * cikisMesafe + yan * ((i - (n - 1) * 0.5f) * Mathf.Max(cikisAraligi, e.yaricap * 2.6f));
                hedef.y = ust + 0.22f + e.boy * 0.5f;
                var es = e; float gecikme = 0.08f + i * 0.12f;
                Tween.Delay(es, gecikme, x => x.Havada(hedef));
            }
        }

        void Gorunum()
        {
            if (acikGorunum != null) acikGorunum.SetActive(acik);
            if (kapaliGorunum != null) kapaliGorunum.SetActive(!acik);
        }

        public override void Vurgu(bool a)
        {
            vurguTw.Stop(); transform.localScale = olcek;
            if (a) vurguTw = Tween.Scale(transform, olcek * 1.08f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }
    }
}
