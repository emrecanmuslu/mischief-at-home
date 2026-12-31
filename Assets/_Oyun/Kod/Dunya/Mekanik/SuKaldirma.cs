using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Su kaldırma kuvveti (Dünya 3, M3-1, 2026-12-19): kova/lavabo/boru dibinde elin yetişmediği eşya. Önce tıpa giderin yuvasına
    /// takılır, sonra su açılır (musluk "acik" ya da hortum olayı) → su yüzeyi 1,6 sn'de yükselir, dipteki eşya salınarak yüzeye çıkar,
    /// kilidi açılır: "yuzdu". Tıpasız su açılırsa giderden fokurdar, baloncuk çıkar: "bosAkar". Update yok.
    /// </summary>
    public class SuKaldirma : Etkilesimli, ITestCozum, IBaslangicDurumu
    {
        public string tipaKimlik = "tipa", tipaYuva = "gider", suTetikEsya = "musluk", suTetikYer = "acik";
        [Tooltip("Dipteki eşya (başta kilitli)")] public string yuzenEsya = "anahtar";
        [Tooltip("Yarı saydam su yüzeyi (yerel y altY → ustY)")] public Transform suYuzeyi;
        public float altY = 0.05f, ustY = 0.42f;
        [Tooltip("Yüzen eşya yüzeye varınca kabın dışına (önüne) fırlar (dar boru)")] public bool firlat;
        bool tipali, doldu, suAcik;
        /// Tıpa giderde ve kova henüz dolmadı (T2 seviye penceresi bunu sorar: tıpasız su doğrudan gidere akar).
        public bool SeviyeAcilir => tipali && !doldu;

        /// T2 seviye penceresi taştı (2026-12-28): kovanın kenarından su taşar (sıçrama, şapırtı), "taşti" yayınlanır; kova dolmaz,
        /// oyuncu musluğu yeniden açıp dener.
        public void Tasti()
        {
            var p = transform.position + Vector3.up * (ustY + 0.05f);
            for (int i = 0; i < 8; i++) Tween.Delay(this, i * 0.06f, k => Parcacik.Ucur(p + Random.insideUnitSphere * 0.12f, p + Random.insideUnitSphere * 0.3f + Vector3.down * 0.4f, new Color(0.62f, 0.84f, 0.98f, 0.9f), 0.035f, 0.5f));
            Ses.Cal3B(Ses.Tur.SuSicrama, p, 0.8f, 1f, 10f);
            Titresim.Cal(Titresim.Tur.Orta);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "tasti");
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Dinle; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Dinle; }

        void Start()
        {
            if (suYuzeyi != null && !doldu) { var p = suYuzeyi.localPosition; p.y = altY; suYuzeyi.localPosition = p; }
            if (!doldu && Bul(yuzenEsya) is SurukleEsya s) s.kilitli = true;
        }

        void Dinle(Olay o)
        {
            if (doldu) return;
            if (o.tur == OlayTuru.Konuldu && o.esya == tipaKimlik && o.yer == tipaYuva)
            {
                tipali = true;
                // musluk tıpasız açılıp açık kaldıysa (2026-12-31, S81 test: "vana zaten açık, bölüm devam etmiyor"): tıpa takılınca kova dolar;
                // seviye penceresine bağlı musluk ise geri kapanır, oyuncu pencereyle yeniden açar
                if (suAcik)
                {
                    if (Bul(suTetikEsya) is DokunEsya d && d.Seviyeli) { suAcik = false; Tween.Delay(this, 0.4f, k => d.Kapat()); }
                    else Tween.Delay(this, 0.3f, k => { if (!k.doldu) k.Doldur(false); });
                }
                return;
            }
            if (o.tur == OlayTuru.Dokunuldu && o.esya == suTetikEsya && o.yer == "kapali") { suAcik = false; return; }
            if (o.tur == OlayTuru.Alindi && o.esya == tipaKimlik) { tipali = false; return; }
            bool su = (o.tur == OlayTuru.Dokunuldu && o.esya == suTetikEsya && o.yer == suTetikYer)
                   || (o.tur == OlayTuru.Dokunuldu && o.esya == kimlik && o.yer == "su"); // hortum (AkisHedefi)
            if (!su) return;
            if (o.esya == suTetikEsya) suAcik = true;
            if (tipali) Doldur(false); else BosAkar();
        }

        /// Suyun aktığı ağız: kabın kendi musluğu (küvet) ya da su açan eşyanın "MuslukAgzi" (duvar musluğu).
        Transform Agiz()
        {
            var a = transform.Find("MuslukAgzi");
            if (a == null && Bul(suTetikEsya) is Etkilesimli m) a = m.transform.Find("MuslukAgzi");
            return a;
        }

        /// Ağızdan su yüzeyine düşen damla sırası (adet x 0,11 sn).
        void Akit(int adet)
        {
            var agiz = Agiz();
            if (agiz == null) return;
            for (int i = 0; i < adet; i++)
                Tween.Delay(this, i * 0.11f, k => { if (agiz == null) return; var a = agiz.position; var h = new Vector3(a.x, k.transform.position.y + (k.suYuzeyi != null ? k.suYuzeyi.localPosition.y : k.altY), a.z - 0.03f);
                    Parcacik.Ucur(a, h, new Color(0.62f, 0.82f, 0.98f, 0.9f), 0.03f, 0.25f); });
        }

        void BosAkar()
        {
            Akit(10);
            var p = transform.position + Vector3.up * (altY + 0.04f);
            for (int i = 0; i < 6; i++) Tween.Delay(this, i * 0.12f, k => Parcacik.Ucur(p + Random.insideUnitSphere * 0.05f, p + Vector3.up * 0.25f, new Color(0.80f, 0.92f, 1f, 0.8f), 0.03f, 0.5f));
            Ses.Cal3B(Ses.Tur.Sur, p, 0.7f, 0.55f, 10f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "bosAkar");
        }

        void Doldur(bool hemen)
        {
            doldu = true;
            var esya = Bul(yuzenEsya) as SurukleEsya;
            if (hemen)
            {
                if (suYuzeyi != null) { var p = suYuzeyi.localPosition; p.y = ustY; suYuzeyi.localPosition = p; }
                if (esya != null) esya.kilitli = false;
                return;
            }
            if (suYuzeyi != null) Tween.LocalPositionY(suYuzeyi, ustY, 1.6f, Ease.InOutSine);
            // musluk ağzı varsa (küvet bataryası 2026-12-28, duvar musluğu 2026-12-31): su ağızdan yüzeye damla damla akar (1,6 sn)
            Akit(14);
            Dunya23Ses.Cal3B("su_dolum", Ses.Tur.Sur, transform.position, 0.8f, 1f, 10f);
            if (esya != null)
            {
                var t = esya.transform;
                float yuzey = suYuzeyi != null ? suYuzeyi.parent.TransformPoint(new Vector3(0, ustY, 0)).y : transform.position.y + ustY;
                var hedef = new Vector3(t.position.x, yuzey + 0.02f, t.position.z);
                Tween.Delay(this, 0.5f, k =>
                {
                    // suyla birlikte salınarak yükselir
                    Sequence.Create()
                        .Chain(Tween.Position(t, hedef, 1.1f, Ease.OutSine))
                        .Group(Tween.Rotation(t, t.rotation * Quaternion.Euler(0, 40f, 8f), 1.1f, Ease.InOutSine))
                        .ChainCallback(() =>
                        {
                            Dunya23Ses.Cal3B("su_yuzdu", Ses.Tur.Tepki, hedef, 0.9f, 1f, 12f);
                            Titresim.Cal(Titresim.Tur.Orta);
                            Parcacik.Sac(hedef, new Color(0.62f, 0.84f, 0.98f), 8, 0.5f);
                            if (k.firlat) esya.Hopla(k.transform.position + k.transform.forward * 0.6f + Vector3.down * k.transform.position.y);
                            else esya.Havada(hedef + Vector3.up * 0.08f, 0.3f);
                            Olaylar.Yayinla(OlayTuru.Dokunuldu, k.kimlik, "yuzdu");
                        });
                });
            }
            else Tween.Delay(this, 1.6f, k => Olaylar.Yayinla(OlayTuru.Dokunuldu, k.kimlik, "yuzdu"));
        }

        /// Yerleşim durumu: "yuzen=yildiz" (dipteki eşya), "tipa=…", "musluk=…" (su açan eşya), "dolu=1" (bölüm devamı) su dolu, eşya alınabilir başlar.
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("yuzen", out var y)) yuzenEsya = y;
            if (d.TryGetValue("tipa", out var t)) tipaKimlik = t;
            if (d.TryGetValue("musluk", out var m)) suTetikEsya = m;
            if (durum.Contains("dolu=1") || durum.Contains("yuzdu")) Doldur(true);
        }

        public void TestCoz() { tipali = true; Doldur(false); }
    }
}
