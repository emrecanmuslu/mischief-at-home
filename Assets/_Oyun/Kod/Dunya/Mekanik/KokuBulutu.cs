using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Görünür koku bulutu (Dünya 2, M2-4, 2026-12-19): vantilatörün/kurutma makinesinin önündeki yuvaya bir koku kaynağı konunca
    /// (ya da kaynak boşsa nesneye dokununca) kaynaktan çocuğun burnuna doğru kavisli, dalgalı koku topakları süzülür (~3 sn).
    /// İyi koku (kurabiye, lavanta) "kokuCekti", kötü koku (soğan, sirke) yeşil bulut + hapşırık "kotuKoku" yayınlar.
    /// Ağır parçacık sistemi yok: ortak havuzlu topaklar (Parcacik.Ucur).
    /// Masa vantilatörü (pervaneli; Seviye 47 kullanıcı bildirimi 2026-12-27: "açılıyor ama ne pervane dönüyor ne rüzgâr var"): dokununca
    /// açılır/kapanır; açıkken pervane hızlanarak döner, önünden çizgi film rüzgârı akar (ortak RuzgarCizgileri), motor uğultusu
    /// pervaneden 3B gelir. Önündeki yuvaya kaynak konunca kendiliğinden açılır; kaynağın buharı/kokusu rüzgârla savrulup çocuğa gider.
    /// Yerleşim durumu "acik=1": başta çalışır. "fis=priz": fişi o prizde; prizden kablosu çekilince ("Dokunuldu priz kabloCekildi",
    /// Seviye 68) pervane yavaşlayıp durur, rüzgâr ve uğultu kesilir; fişsizken dokununca açılmaz, kısa "fişi takılı değil" tepkisi verir.
    /// Taşınır masa vantilatörü (D2_MasaVantilatorTasinir, Seviye 47 kullanıcı bildirimi 2026-12-27: "tezgâhta değil, taşınamıyor"):
    /// yakinMenzil > 0 iken kaynak yuvası yoktur. Koku kaynağı vantilatörün yanına konunca (ya da vantilatör kaynağın yanına taşınınca;
    /// yakinMenzil içinde, en yakın kaynak) sıra görünür biçimde işler (Seviye 47, 2026-12-27): vantilatör kendiliğinden açılır, pervane
    /// hızlanırken gövde yavaşça çocuğa döner, dönüş bitince kokuyu rüzgârla çocuğa savurur. Kaynaksız bırakılan vantilatör olduğu gibi kalır.
    /// Update yalnız pervane dönerken/çizgi varken iş yapar.
    /// </summary>
    public class KokuBulutu : Etkilesimli, IDokunulur, ITestCozum, IBaslangicDurumu
    {
        [Tooltip("Kaynağın konacağı yuva (ör. vantilatorOnu); boş: nesneye dokununca açılır")] public string kaynakYuva;
        public string[] iyiKaynaklar = { }, kotuKaynaklar = { };
        public Color iyiRenk = new(0.98f, 0.86f, 0.60f, 0.8f), kotuRenk = new(0.58f, 0.80f, 0.36f, 0.85f);
        [Tooltip("Yayınlanan olayın eşya adı")] public string olayEsya = "koku";
        [Tooltip("Dokununca açılan kokunun türü (kaynakYuva boşsa)")] public bool dokununcaIyi = true;
        [Tooltip("Pervane (döner; boş olabilir)")] public Transform pervane;
        [Tooltip("Başta çalışıyor (yerleşim durumu \"acik=1\")")] public bool acikBaslar;
        [Tooltip("Fişinin takılı olduğu priz (kimlik; yerleşim durumu \"fis=priz\"). O prizden kablo çekilince vantilatör durur, sonra açılmaz")]
        public string fisPriz;
        bool fisCekik;
        bool bitti; Sequence akis;
        bool acik, basladi; float pervaneHiz, sonCizgi, sonTutam; DonguSesi motor; RuzgarCizgileri ruzgar;
        Etkilesimli onundeki; bool onundekiIyi;
        [Tooltip("Taşınır vantilatör: bu kadar yakındaki (m, yatay) koku kaynağını savurur; 0 = yalnız kaynak yuvası")]
        public float yakinMenzil;
        SurukleEsya tasinir; Sequence donus;
        [Tooltip("Koku mini oyunu (2026-12-28, çeşitlendirme; yerleşim durumu \"tur=bas|yelpaze|hiz\", liste olursa n. savuruş n. çeşit): boşsa koku doğrudan savrulur")]
        public string tur;
        bool pencereGecti; int savurus; Etkilesimli bekleyenKaynak;
        string SiradakiTur { get { if (string.IsNullOrEmpty(tur)) return ""; var l = DurumMetni.Liste(tur); return l.Length == 0 ? "" : l[Mathf.Min(savurus, l.Length - 1)]; } }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Dinle; }
        protected override void OnDisable()
        {
            base.OnDisable(); Olaylar.Oldu -= Dinle; akis.Stop(); donus.Stop();
            motor?.Durdur(); ruzgar?.Gizle(); acik = false; pervaneHiz = 0f;
        }
        void OnDestroy() => ruzgar?.Yok();

        void Start() { basladi = true; tasinir = GetComponent<SurukleEsya>(); if (acikBaslar) Ac(false); }

        bool Pervaneli => pervane != null;
        /// Rüzgâr yönü: vantilatörün önü (modelin önü yerel -z).
        Vector3 RuzgarYonu { get { var f = -transform.forward; f.y = 0f; return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward; } }
        Vector3 Agiz => (pervane != null ? pervane.position : transform.position + Vector3.up * 0.2f) + RuzgarYonu * 0.06f;

        /// Vantilatör açılır: pervane hızlanır, rüzgâr çizgileri başlar, motor uğultusu yükselir (3B, pervaneden).
        void Ac(bool tik = true)
        {
            if (acik || !Pervaneli || fisCekik) return;
            acik = true;
            motor ??= new DonguSesi(transform, "Sesler/SacKurutma", 0.3f, 0.8f, 7f);
            motor.Perde(0.72f); motor.Ac(0.7f); motor.Konum(Agiz);
            if (tik) { Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 1.1f, 8f); Tween.PunchScale(transform, Vector3.one * 0.04f, 0.22f, 6); }
        }

        void Kapa()
        {
            if (!acik) return;
            acik = false; motor?.Kapa(0.8f);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 0.9f, 8f); Tween.PunchScale(transform, Vector3.one * 0.03f, 0.2f, 6);
        }

        /// Fiş prizden çekildi: motor susar, pervane kendi ataletiyle yavaşlayıp durur (Update), yeni rüzgâr çizgisi doğmaz.
        void FisCekildi()
        {
            fisCekik = true;
            if (!acik) return;
            acik = false; motor?.Kapa(1.4f);
        }

        /// Fişsiz dokunuş: boş tık, düğmeler sarsılır, ret sesi (vantilatörden, 3B); açılmaz.
        void FisYok()
        {
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.7f, 0.8f, 7f);
            Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.5f, 0.85f, 7f);
            Tween.ShakeLocalRotation(transform, new Vector3(0f, 7f, 0f), 0.3f, 12);
        }

        void Update()
        {
            if (!Pervaneli || (!acik && pervaneHiz <= 0f && (ruzgar == null || !ruzgar.Etkin))) return;
            float dt = Time.deltaTime;
            // pervane: açılınca ~1,2 sn'de tam hıza çıkar, kapanınca yavaşlayarak durur
            pervaneHiz = Mathf.MoveTowards(pervaneHiz, acik ? 1100f : 0f, (acik ? 900f : 650f) * dt);
            if (pervaneHiz > 0f) pervane.Rotate(0f, 0f, pervaneHiz * dt, Space.Self);
            if (acik && pervaneHiz > 500f)
            {
                if (Time.time - sonCizgi > 0.17f) { sonCizgi = Time.time; ruzgar ??= new RuzgarCizgileri(transform.parent, 1.5f, 6); ruzgar.Dogur(Agiz, RuzgarYonu); }
                // önündeki kaynağın buharı / kokusu rüzgârla savrulur: ne işe yaradığı görünür
                if (onundeki != null && onundeki.isActiveAndEnabled && Time.time - sonTutam > 0.2f)
                {
                    sonTutam = Time.time;
                    var k = onundeki.transform.position + Vector3.up * 0.06f;
                    var yan = Vector3.Cross(Vector3.up, RuzgarYonu) * Random.Range(-0.12f, 0.12f);
                    var renk = onundekiIyi ? new Color(1f, 0.97f, 0.9f, 0.6f) : kotuRenk;
                    Parcacik.Ucur(k, k + RuzgarYonu * Random.Range(0.7f, 1.0f) + Vector3.up * Random.Range(0.12f, 0.3f) + yan, renk, 0.035f, 0.9f, 0.12f);
                }
            }
            ruzgar?.Oynat(dt);
        }

        /// Yerleşim durumu (Dünya 2 seviyeleri, 2026-12-19): "iyi=kupa,lavanta;kotu=sogan" (verilen liste eskisinin yerine geçer).
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("iyi", out var v)) iyiKaynaklar = DurumMetni.Liste(v);
            if (d.TryGetValue("kotu", out v)) kotuKaynaklar = DurumMetni.Liste(v);
            if (d.TryGetValue("fis", out v)) fisPriz = v;
            if (d.TryGetValue("tur", out v)) tur = v;
            if (d.TryGetValue("acik", out v) && DurumMetni.Evet(v)) { acikBaslar = true; if (basladi) Ac(false); }
            // kaynak yuvası yeni kaynakları da kabul etsin
            foreach (var y in GetComponentsInChildren<Yuva>(true))
            {
                if (y.kimlik != kaynakYuva) continue;
                var l = new List<string>(y.kabul ?? new string[0]);
                foreach (var k in iyiKaynaklar) if (!l.Contains(k)) l.Add(k);
                foreach (var k in kotuKaynaklar) if (!l.Contains(k)) l.Add(k);
                y.kabul = l.ToArray();
            }
        }

        void Dinle(Olay o)
        {
            if (!fisCekik && !string.IsNullOrEmpty(fisPriz) && o.tur == OlayTuru.Dokunuldu && o.esya == fisPriz && o.yer == "kabloCekildi") { FisCekildi(); return; }
            if (fisCekik && Pervaneli) return; // fişsiz vantilatör üflemez
            // kaynak önünden alınınca koku yeniden savrulabilir (2026-12-28, Sv65: lavanta ikinci kez vantilatörün önüne konur;
            // eskiden ilk savuruştan sonra "bitti" kalıyordu, ikinci koku hiç yayılmıyordu)
            if (o.tur == OlayTuru.Alindi && (System.Array.IndexOf(iyiKaynaklar, o.esya) >= 0 || System.Array.IndexOf(kotuKaynaklar, o.esya) >= 0)
                && (string.IsNullOrEmpty(kaynakYuva) || o.yer == kaynakYuva || yakinMenzil > 0f))
            { bitti = false; bekleyenKaynak = null; }
            if (yakinMenzil > 0f && !bitti)
            {
                if (tasinir != null && o.esya == tasinir.kimlik)
                {
                    // eline alındı: dönüş yarıda kalır, eski kaynağın buharı artık savrulmaz; bırakılınca çocuğa döner
                    if (o.tur == OlayTuru.Alindi) { donus.Stop(); onundeki = null; }
                    else if (o.tur == OlayTuru.Konuldu) KaynakAra();
                    return;
                }
                if (o.tur == OlayTuru.Konuldu && (System.Array.IndexOf(iyiKaynaklar, o.esya) >= 0 || System.Array.IndexOf(kotuKaynaklar, o.esya) >= 0)) KaynakAra();
                return;
            }
            if (bitti || o.tur != OlayTuru.Konuldu || string.IsNullOrEmpty(kaynakYuva) || o.yer != kaynakYuva) return;
            if (System.Array.IndexOf(iyiKaynaklar, o.esya) >= 0) Yay(true, Bul(o.esya));
            else if (System.Array.IndexOf(kotuKaynaklar, o.esya) >= 0) Yay(false, Bul(o.esya));
        }

        public void Dokun()
        {
            if (Pervaneli && fisCekik) { FisYok(); return; }
            if (!bitti && bekleyenKaynak != null && SiradakiTur != "") { Yay(true, bekleyenKaynak); return; } // mini oyun yeniden
            if (Pervaneli) { if (acik) Kapa(); else { Ac(); if (yakinMenzil > 0f) KaynakAra(); } return; } // vantilatör: aç / kapa
            if (!string.IsNullOrEmpty(kaynakYuva) || bitti) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; }
            Yay(dokununcaIyi, null);
        }

        void Yay(bool iyi, Etkilesimli kaynak)
        {
            // koku mini oyunu (çeşit): önce pencerede koku çocuğa ulaştırılır; başarınca dünyadaki koku bulutu savrulur.
            // Başarısızsa koku dağılır (puf); vantilatöre dokununca yeniden denenir.
            if (iyi && !pencereGecti && SiradakiTur != "" && !KecePopUp.Acik)
            {
                Ac(); bekleyenKaynak = kaynak;
                var ayar = new PopUpAyar { tur = SiradakiTur, tohum = savurus };
                KecePopUp.Ac(PopUpModu.Koku, ayar, s =>
                {
                    if (this == null) return;
                    if (s == 1) { pencereGecti = true; savurus++; bekleyenKaynak = null; Yay(true, kaynak); pencereGecti = false; return; }
                    var p = (kaynak != null ? kaynak.transform.position : transform.position) + Vector3.up * 0.2f;
                    Parcacik.Tutam(p, iyiRenk, 8, 0.5f, 0.3f, 0.06f, 0.8f);
                    Ses.Cal3B(Ses.Tur.Buhar, p, 0.5f, 1.3f, 8f);
                    if (s < 0) Olaylar.Yayinla(OlayTuru.Dokunuldu, olayEsya, "kokuDagildi");
                });
                return;
            }
            if (iyi) bitti = true;
            Ac(); // kaynak önüne konunca vantilatör kendiliğinden çalışır
            // vantilatör kadrajda değilse kamera kısa süre ona döner: rüzgârın kokuyu savurduğu görülsün (Kumanda → TV kalıbı)
            if (Pervaneli && EvKamerasi.Etkin != null) EvKamerasi.Etkin.UzakEtkiGoster(transform.position + Vector3.up * 0.2f + RuzgarYonu * 0.4f, 2.4f);
            if (kaynak != null) { onundeki = kaynak; onundekiIyi = iyi; }
            var yn = BolumYoneticisi.Etkin; var cocuk = yn != null ? yn.cocuk : null;
            // koku şeridi kaynaktan rüzgâr yönünde çıkar (vantilatör üflüyor), sonra çocuğun burnuna kıvrılır
            var bas = (kaynak != null ? kaynak.transform.position : transform.position) + Vector3.up * 0.15f + (Pervaneli ? RuzgarYonu * 0.3f : Vector3.zero);
            Transform burun = cocuk != null ? (cocuk.bas != null ? cocuk.bas : cocuk.transform) : null;
            var renk = iyi ? iyiRenk : kotuRenk;
            // dalgalı koku şeridi: 3 sn boyunca sık topaklar, her biri kavisle süzülür; yan sapması dalga verir
            int n = 0;
            akis.Stop();
            akis = Sequence.Create(cycles: 18).ChainDelay(0.16f).ChainCallback(() =>
            {
                n++;
                var hedef = burun != null ? burun.position + Vector3.up * 0.02f : bas + Vector3.up * 1.2f;
                var yan = Vector3.Cross(hedef - bas, Vector3.up).normalized * Mathf.Sin(n * 0.9f) * 0.18f;
                Parcacik.Ucur(bas, Vector3.Lerp(bas, hedef, 0.94f) + yan, renk, 0.05f + (n % 3) * 0.012f, 1.1f, 0.35f + Mathf.Sin(n) * 0.1f);
            });
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.5f, iyi ? 0.8f : 0.6f, 10f);
            float gec = 1.3f;
            Tween.Delay(this, gec, k =>
            {
                if (iyi) { Ses.Cal3B(Ses.Tur.Isilti, k.transform.position, 0.7f, 1f, 12f); Titresim.Cal(Titresim.Tur.Orta, 0.6f); }
                else
                {
                    if (cocuk != null) cocuk.Saskin();
                    Ses.Cal3B(Ses.Tur.Ret, burun != null ? burun.position : k.transform.position, 0.8f, 1.3f, 10f);
                    Titresim.Cal(Titresim.Tur.Uyari);
                }
                Olaylar.Yayinla(OlayTuru.Dokunuldu, k.olayEsya, iyi ? "kokuCekti" : "kotuKoku");
            });
        }

        /// Taşınır vantilatörün yakınındaki en yakın koku kaynağı (elde tutulmayan): vantilatör açılır, çocuğa döner, sonra kokuyu savurur.
        void KaynakAra()
        {
            if (bitti || fisCekik || yakinMenzil <= 0f || (tasinir != null && tasinir.Tutuluyor)) return;
            Etkilesimli en = null; bool enIyi = false; float enD = yakinMenzil * yakinMenzil;
            void Bak(string[] liste, bool iyi)
            {
                foreach (var k in liste)
                {
                    var e = Bul(k);
                    if (e == null || !e.isActiveAndEnabled || (e is SurukleEsya se && se.Tutuluyor)) continue;
                    var d = e.transform.position - transform.position;
                    if (Mathf.Abs(d.y) > 0.4f) continue;
                    d.y = 0f;
                    if (d.sqrMagnitude <= enD) { enD = d.sqrMagnitude; en = e; enIyi = iyi; }
                }
            }
            Bak(iyiKaynaklar, true); Bak(kotuKaynaklar, false);
            if (en == null) return;
            var kaynak = en; bool kIyi = enIyi;
            onundeki = kaynak; onundekiIyi = kIyi; // pervane hızlanırken kaynağın buharı savrulmaya başlar
            Ac(); // kendiliğinden açılır (tık + pervane hızlanır)
            CocugaDon(() => Yay(kIyi, kaynak));
        }

        /// Vantilatör çocuğa döner (önü yerel -z): pervane hızlanırken kısa bir bekleme, sonra yavaş, görünür dönüş; bitince sonra().
        /// Dönüş sırasında oyuncu vantilatörü eline alırsa yarıda kalır (koku savrulmaz; bırakınca yeniden denenir).
        void CocugaDon(System.Action sonra)
        {
            var yn = BolumYoneticisi.Etkin; var c = yn != null ? yn.cocuk : null;
            var yon = (c != null ? c.transform.position : Vector3.zero) - transform.position; yon.y = 0f;
            donus.Stop();
            if (yon.sqrMagnitude < 0.01f) { sonra(); return; }
            var hedef = Quaternion.Euler(0f, Quaternion.LookRotation(-yon.normalized, Vector3.up).eulerAngles.y, 0f);
            float aci = Quaternion.Angle(transform.rotation, hedef);
            if (aci < 3f) { if (tasinir != null) tasinir.DikAci = hedef; donus = Sequence.Create().ChainDelay(0.4f).ChainCallback(sonra); return; }
            donus = Sequence.Create()
                .ChainDelay(0.45f)
                .ChainCallback(this, k => Ses.Cal3B(Ses.Tur.Tik, k.transform.position, 0.5f, 0.8f, 6f)) // döner tablanın tıkırtısı
                .Chain(Tween.Rotation(transform, hedef, Mathf.Lerp(0.5f, 1.1f, aci / 180f), Ease.InOutSine))
                .ChainCallback(() =>
                {
                    if (tasinir != null) { if (tasinir.Tutuluyor) return; tasinir.DikAci = hedef; }
                    Tween.PunchLocalRotation(transform, new Vector3(0f, 4f, 0f), 0.2f, 6);
                    sonra();
                });
        }

        public void TestCoz() { bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, olayEsya, "kokuCekti"); }
    }
}
