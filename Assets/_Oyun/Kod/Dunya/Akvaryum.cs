using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Akvaryum (Seviye 8, 2026-12-13): balıklar suda tween döngüsüyle yüzer (Update yok).
    /// Haftalık yemlik akvaryumun kapağındaki yerine (nokta yuva) oturmuşken yemliğin bir bölmesi açılınca:
    /// doğru bölme (bugünün rengi) → bir tutam yem suya serpilir, balıklar yüzeye çıkıp yer, "Dokunuldu akvaryum → doydu";
    /// yanlış bölme → fazla yem, su bulanır, "Dokunuldu akvaryum → fazlaYem". Yemlik yerinde değilse bölme açmak bir şey yapmaz.
    /// Akvaryum ışığı (DokunEsya) kapanınca su kararır, balıklar dibe inip uyur; açılınca uyanır.
    /// Kimliği ("akvaryum") çocuğun hedefi olabilir (balıkları izlemeye koşar).
    /// </summary>
    public class Akvaryum : Etkilesimli
    {
        [Tooltip("Su kütlesi (saydam kutu): ışık ve bulanıklıkta rengi değişir")]
        public Kutu3B su;
        public Color suRengi = new(0.45f, 0.75f, 0.82f, 0.38f), karanlikRenk = new(0.10f, 0.16f, 0.26f, 0.62f), bulanikRenk = new(0.62f, 0.58f, 0.34f, 0.78f);
        [Tooltip("Balıklar (suyun yerel uzayında; başları yerel +z). Yüzme ekseni suyun yerel x'i")]
        public Transform[] baliklar;
        [Tooltip("Her balığın yüzme menzili (metre, yerel x boyunca) ve bir yöne gidiş süresi")]
        public float[] menzil, sure;
        [Tooltip("Yem taneleri (başta gizli; besleyince yüzeyden süzülerek iner)")]
        public Transform[] yemTaneleri;
        [Tooltip("Suyun üst ve alt yüksekliği (balıkların yerel uzayında)")]
        public float suUstY = 0.36f, dipY = 0.07f;
        [Tooltip("Haftalık yemliğin kapaktaki yeri")]
        public Yuva yemlikYuvasi;
        public string bolmeOnEki = "bolme", dogruBolme = "bolmeYesil", isik = "akvaryumIsigi";

        Sequence[] yuzme; Vector3[] basYer; Vector3[] taneYer; bool uyudu; Tween renkTw;
        DonguSesi fokurtu; Tween fokurtuTw; // pompa fokurtusu (ses entegrasyonu 2026-12-22; ışık kapanınca da sürer; örtü kalkınca başlar, D6)

        void Start()
        {
            int n = baliklar != null ? baliklar.Length : 0;
            yuzme = new Sequence[n]; basYer = new Vector3[n];
            for (int i = 0; i < n; i++) basYer[i] = baliklar[i].localPosition;
            if (yemTaneleri != null)
            {
                taneYer = new Vector3[yemTaneleri.Length];
                for (int i = 0; i < yemTaneleri.Length; i++) { taneYer[i] = yemTaneleri[i].localPosition; yemTaneleri[i].gameObject.SetActive(false); }
            }
            if (su != null) su.RenkAyarla(suRengi);
            for (int i = 0; i < n; i++) Yuz(i, true);
            fokurtu = new DonguSesi(transform, "Sesler/Akvaryum", 0.5f, 1.5f, 6f); FokurtuAc(); // TestFlight 2026-12-27: çok yüksekti, gürlük yarıya (mesafe aynı)
        }

        /// D6 (2026-12-22): fokurtu yükleme örtüsü kapanınca yumuşakça başlar (örtü altında kurulan odadan ses gelmesin).
        void FokurtuAc()
        {
            fokurtuTw.Stop();
            if (YuklemeEkrani.Acik) { fokurtuTw = Tween.Delay(this, 0.25f, a => a.FokurtuAc()); return; }
            fokurtu?.Ac(1.2f, false);
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += OlayGeldi; }
        protected override void OnDisable()
        {
            base.OnDisable(); Olaylar.Oldu -= OlayGeldi;
            if (yuzme != null) foreach (var s in yuzme) s.Stop();
            renkTw.Stop(); fokurtuTw.Stop(); fokurtu?.Durdur();
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || string.IsNullOrEmpty(o.esya)) return;
            if (o.esya == isik)
            {
                if (o.yer == "kapali") Uyu(); else if (o.yer == "acik") Uyan();
                return;
            }
            if (o.yer != "acik" || !o.esya.StartsWith(bolmeOnEki)) return;
            if (yemlikYuvasi == null || yemlikYuvasi.dolu == null) return; // yemlik akvaryumda değil: yem serpilmez
            if (o.esya == dogruBolme)
            {
                Besle(1, false);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "doydu");
            }
            else
            {
                Besle(3, true);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "fazlaYem");
            }
        }

        /// Balık bir uçtan öbürüne yüzer, döner, geri gelir (sonsuz döngü; her balık kendi hızında).
        void Yuz(int i, bool ilk, bool durdur = true)
        {
            if (durdur) yuzme[i].Stop(); // kendi dizisinin son adımından çağrılınca durdurulmaz
            if (ilk) { Dongu(i); return; }
            // uyanınca / yedikten sonra: önce başlangıç yerine süzülür, sonra döngü
            var f = baliklar[i];
            yuzme[i] = Sequence.Create()
                .Chain(Tween.LocalPosition(f, basYer[i], 0.8f, Ease.InOutSine))
                .Group(Tween.LocalRotation(f, Quaternion.LookRotation(Vector3.left), 0.3f))
                .ChainCallback(this, x => x.Dongu(i));
        }

        void Dongu(int i)
        {
            var f = baliklar[i]; var a = basYer[i];
            float m = menzil != null && i < menzil.Length ? menzil[i] : 0.25f;
            float d = sure != null && i < sure.Length ? sure[i] : 3f;
            var b = a + Vector3.right * m;
            var ileri = Quaternion.LookRotation(Vector3.left); var geri = Quaternion.LookRotation(Vector3.right); // balık modelinin burnu -Z: yüzdüğü yönün tersine bakar (2026-12-16 ters yüzme düzeltmesi)
            f.localRotation = ileri;
            yuzme[i] = Sequence.Create(-1)
                .Chain(Tween.LocalPosition(f, a, b + Vector3.up * 0.015f, d, Ease.InOutSine))
                .Chain(Tween.LocalRotation(f, geri, 0.35f, Ease.OutQuad))
                .Chain(Tween.LocalPosition(f, b + Vector3.up * 0.015f, a, d, Ease.InOutSine))
                .Chain(Tween.LocalRotation(f, ileri, 0.35f, Ease.OutQuad));
        }

        void Durdur() { if (yuzme != null) for (int i = 0; i < yuzme.Length; i++) yuzme[i].Stop(); }

        void Renk(Color hedef, float sure)
        {
            if (su == null) return;
            renkTw.Stop();
            var bas = su.renk;
            renkTw = Tween.Custom(this, 0f, 1f, sure, (a, t) => a.su.RenkCanli(Color.Lerp(bas, hedef, t)));
        }

        /// Yem serpilir: taneler yüzeyden süzülerek iner, balıklar yüzeye çıkıp yer, sonra yüzmeye döner.
        /// fazla: bütün taneler + su bulanır (yanlış gün: çift öğün).
        void Besle(int tutam, bool fazla)
        {
            if (uyudu) { uyudu = false; Renk(suRengi, 0.4f); }
            Durdur();
            if (yemTaneleri != null)
            {
                int adet = fazla ? yemTaneleri.Length : Mathf.Min(yemTaneleri.Length, 4 * tutam);
                for (int i = 0; i < adet; i++)
                {
                    var t = yemTaneleri[i]; var p = taneYer[i];
                    t.localPosition = p; t.localScale = Vector3.one; t.gameObject.SetActive(true);
                    float gecik = i * 0.06f;
                    Sequence.Create()
                        .ChainDelay(gecik)
                        .Chain(Tween.LocalPosition(t, p, new Vector3(p.x, dipY + 0.08f, p.z), 2.4f, Ease.OutSine))
                        .Group(Tween.LocalRotation(t, Quaternion.Euler(0, 0, 0), Quaternion.Euler(40, 200, 25), 2.4f))
                        .Chain(Tween.Scale(t, Vector3.zero, 0.4f, Ease.InBack))
                        .ChainCallback(t, x => x.gameObject.SetActive(false));
                }
            }
            for (int i = 0; i < baliklar.Length; i++)
            {
                var f = baliklar[i]; int k = i;
                var ust = new Vector3(f.localPosition.x, suUstY - 0.05f, f.localPosition.z);
                yuzme[i] = Sequence.Create()
                    .ChainDelay(0.25f + i * 0.12f)
                    .Chain(Tween.LocalPosition(f, ust, 0.6f, Ease.OutQuad))
                    .Chain(Tween.PunchLocalPosition(f, Vector3.up * 0.015f, 0.4f, 6))
                    .Chain(Tween.PunchLocalPosition(f, Vector3.up * 0.015f, 0.4f, 6))
                    .ChainDelay(fazla ? 0.6f : 1.2f)
                    .ChainCallback(this, a => a.Yuz(k, false, false));
            }
            Ses.Cal3B(Ses.Tur.SuSicrama, transform.position + Vector3.up * 1.1f, 0.6f, 1.15f, 8f); // yem/su şıpırtısı
            if (fazla) Renk(bulanikRenk, 1.4f);
        }

        /// Işık kapandı: su kararır, balıklar dibe süzülür, yüzmeyi bırakır (uyurlar).
        void Uyu()
        {
            if (uyudu) return;
            uyudu = true;
            Durdur();
            Renk(karanlikRenk, 0.6f);
            for (int i = 0; i < baliklar.Length; i++)
            {
                var f = baliklar[i];
                var dip = new Vector3(f.localPosition.x, dipY + 0.02f * i, f.localPosition.z);
                yuzme[i] = Sequence.Create().Chain(Tween.LocalPosition(f, dip, 1.6f + i * 0.3f, Ease.InOutSine));
            }
        }

        void Uyan()
        {
            if (!uyudu) return;
            uyudu = false;
            Renk(suRengi, 0.5f);
            for (int i = 0; i < baliklar.Length; i++) Yuz(i, false);
        }
    }
}
