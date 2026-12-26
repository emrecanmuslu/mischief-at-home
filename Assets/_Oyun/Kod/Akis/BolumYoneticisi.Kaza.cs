using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): başarı hissi ve komik kaza.
    public partial class BolumYoneticisi
    {
        /// Başarı: seviyede kutlama (sistem 17, Seviye 40 finali) varsa önce o oynar, sonra bitiş panosu. Yalnız başarı anında arar.
        // ---------------- başarı hissi (grup C, 2026-12-15) ----------------
        Vector3 basariYeri; Transform basariEsya; bool basariVar;

        void BasariYeriniKaydet(Gecis g)
        {
            var be = Etkilesimli.Bul(g.esya);
            var by = string.IsNullOrEmpty(g.yer) || g.yer == "cocuk" ? null : Etkilesimli.Bul(g.yer);
            var bh = durum != null ? Etkilesimli.Bul(durum.hedef) : null;
            basariEsya = be != null ? be.transform : bh != null ? bh.transform : null;
            basariYeri = by != null ? by.transform.position : be != null ? be.transform.position : bh != null ? bh.transform.position : cocuk.transform.position;
            basariVar = true;
        }

        /// Başarı dünyada kutlanır: çözüm yerinde ışıltı ve 3B ses, çocuğun başında kalp; ilk 10 seviyede çocuk eşyayla kısa oynar.
        float BasariHissi()
        {
            if (!basariVar) { basariYeri = cocuk.transform.position; basariEsya = null; }
            basariVar = false;
            KazaHissi.Isilti(basariYeri);
            var ay = ArayuzAyarlari.Ornek;
            if (ay != null && ay.kalp != null)
            {
                cocuk.Niyet(ay.kalp, new Color(0.80f, 0.36f, 0.32f));
                Tween.Delay(this, 1.6f, t => t.cocuk.BalonGizle());
            }
            if (evKamerasi != null) evKamerasi.Ittir(1.12f, 0.6f, 1.6f, 0.8f); // yumuşak itme (sarsıntı kaza hissi veriyordu)
            return KazaHissi.Oyna(Veri != null ? Veri.name : null, cocuk, basariEsya, basariYeri, this);
        }

        // Sonuç dizisi (2026-12-26, "Başarısız penceresi kalıyor" düzeltmesi): bölüm bitti (kaza ya da başarı), sonuç panosu
        // henüz açılmadı. Bu arada mola açılmaz (OyunAkisi.Duraklat); bölüm durdurulduysa (Baştan, harita) gecikmiş pano açılmaz.
        bool sonucSuruyor;
        public bool SonucSuruyor => sonucSuruyor;
        bool SonucBitti() { if (!sonucSuruyor) return false; sonucSuruyor = false; return true; }

        void Kutlayip()
        {
            sonucSuruyor = true;
            float ek = BasariHissi();
            foreach (var k in bolumKok.GetComponentsInChildren<IBasariKutlamasi>()) ek = Mathf.Max(ek, k.Kutla(cocuk));
            if (ek <= 0f) { if (SonucBitti()) Basarildi?.Invoke(Yildiz()); return; }
            Tween.Delay(this, ek, t => { if (t.SonucBitti()) t.Basarildi?.Invoke(t.Yildiz()); });
        }

        int Yildiz()
        {
            int y = 1;
            if (!IpucuKullanildi) y++; // önceki denemelerdeki ipucu da sayılır
            if (kazaSayisi == 0 && HasarSayisi == 0 && !Bedel) y++; // Temiz ev: kaza yok, kırık yok, ev karanlıkta değil
            if (gizli) y++;
            return Mathf.Clamp(y, 1, 3);
        }

        // ---------------- komik kaza ----------------
        /// 'yerdeki' (düşen hedef, mobil test 3): kazanın eşyası çocuğun önüne düştü; tabure/tırmanma olmadan ona koşar.
        void KazaYap(string id, SurukleEsya yerdeki = null)
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null; Kilitle(); IpucuKapat();
            if (evKamerasi != null) evKamerasi.SonucOdak(true); // kaza kadrajda olsun
            var k = Veri.KazaBul(id);
            if (k == null) { Debug.LogError($"[Bölüm] kaza yok: {id}"); return; }
            sonucSuruyor = true;
            k = YerdeKaza(k, yerdeki); // hedef yerdeyse tırmanmaz (eskiden yerdeki kavanoza da tabure taşıyıp tırmanıyordu)
            kazaSayisi++;
            var kirilan = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
            var hedef = Etkilesimli.Bul(string.IsNullOrEmpty(k.nereye) ? k.kirilan : k.nereye);
            var c = cocuk.transform;
            // taşı (2026-12-14): çocuk tabureyi/kutuyu alır, hedefin önüne taşıyıp koyar, üstüne tırmanır; sonra kaza
            var tasinan = !string.IsNullOrEmpty(k.tasi) ? Etkilesimli.Bul(k.tasi) as SurukleEsya : null;
            if (tasinan != null && (!tasinan.gameObject.activeInHierarchy || tasinan.kirikMi || tasinan.Tutuluyor || tasinan.kilitli
                                    || tasinan.transform.position.y > 0.35f)) tasinan = null; // yüksekte/kapalıda: zaten oradan tırmanır
            if (tasinan != null) { TasiyipKaza(k, tasinan, kirilan, hedef); return; }
            KazaOnAdim(k, kirilan, hedef);
        }

        /// Kazanın ön adımları (2026-12-14): önce bir eşyayı alır (Kaza.alip: bagetler), önce bir yere uğrar (Kaza.once: çamura zıplar).
        void KazaOnAdim(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var alinan = !string.IsNullOrEmpty(k.alip) ? Etkilesimli.Bul(k.alip) as SurukleEsya : null;
            if (alinan != null && (!alinan.gameObject.activeInHierarchy || alinan.kirikMi || alinan.Tutuluyor || alinan.kilitli
                                   || alinan.transform.position.y > 0.6f)) alinan = null; // ulaşılmaz: eli boş gider
            if (alinan != null)
            {
                alinan.kilitli = true; alinan.Suruklenebilir = false;
                var an = alinan.Yaklasma(c.position, alinan.yaricap + 0.2f);
                var yol = new Vector2(an.x - c.position.x, an.z - c.position.z).sqrMagnitude > 0.04f ? cocuk.Yuru(an, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                yol.ChainCallback(this, t => t.cocuk.Al(alinan, () => t.KazaOnce(k, kirilan, hedef), saril: false));
                return;
            }
            KazaOnce(k, kirilan, hedef);
        }

        void KazaOnce(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var once = !string.IsNullOrEmpty(k.once) ? Etkilesimli.Bul(k.once) : null;
            if (once != null)
            {
                var p = once.transform.position; p.y = 0f;
                // süre yürüyüşün kendisinden (yol uzunluğu + tepe hız tavanı): kuş uçuşu / 2,4 dolanan yolda çocuğu 5 kat hızlı koşturuyordu (mobil test 3, S14)
                cocuk.Yuru(p, 0f, true).ChainCallback(this, t =>
                {
                    t.cocuk.Zipla(0.5f);
                    Parcacik.Sac(p + Vector3.up * 0.1f, t.tozRengi * 0.6f, 10, 0.6f);
                    Ses.Cal3B(Ses.Tur.Zipla, p, 0.8f, 0.8f, 12f);
                    if (once is IVarisTepkisi vt) vt.CocukVardi();
                    Tween.Delay(t, 0.9f, u => u.KazaKos(k, kirilan, hedef));
                });
                return;
            }
            KazaKos(k, kirilan, hedef);
        }

        void KazaKos(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var nokta = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : c.position;
            float sure = 0f; // Yuru süreyi yoldan kurar (kosarak: koşu tepe hızı, tavan hizEnCok) — S14 "x5 hız" kök nedeni
            if (!string.IsNullOrEmpty(k.kirilan)) cocuk.KollariUzat(true, 0.15f);
            if (k.tirmanYeri != Vector3.zero)
            {
                // tırmanış (2026-12-14): basamağın (kitaplığın alt dolabı, yatak) üstüne çıkar, hedefe uzanır; sonra kaza
                var hp = hedef != null ? hedef.transform.position : k.tirmanYeri + c.forward;
                cocuk.Yuru(nokta, sure, true).ChainCallback(this, t => t.cocuk.Tirman(k.tirmanYeri, hp).ChainCallback(t, u =>
                {
                    u.cocuk.Uzan(hp);
                    Tween.Delay(u, 0.7f, v => v.KazaAni(k, kirilan, hedef));
                }));
                return;
            }
            cocuk.Yuru(nokta, sure, true).ChainCallback(() => KazaAni(k, kirilan, hedef));
        }

        /// Taşıyan kaza: eşyaya koşar, kucaklar (sarılmadan), hedefin önüne yürür, eşyayı önüne koyar, üstüne tırmanır, kaza oynar.
        void TasiyipKaza(Kaza k, SurukleEsya tas, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            cocuk.KollariUzat(false, 0.1f);
            cocuk.ElindekiniAt(); // elindeki (ör. ördek) yere düşer; iki eliyle taşıyacak
            var alNokta = tas.Yaklasma(c.position, tas.yaricap + 0.2f);
            var yol = new Vector2(alNokta.x - c.position.x, alNokta.z - c.position.z).sqrMagnitude > 0.04f
                ? cocuk.Yuru(alNokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
            yol.ChainCallback(this, t => t.cocuk.Al(tas, () => t.TasiVeTirman(k, tas, kirilan, hedef), saril: false));
        }

        void TasiVeTirman(Kaza k, SurukleEsya tas, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var hp = hedef != null ? hedef.transform.position : c.position - c.forward;
            var koy = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : new Vector3(c.position.x, 0f, c.position.z) - c.forward * 0.4f;
            var geri = koy - new Vector3(hp.x, 0f, hp.z); geri.y = 0f;
            geri = geri.sqrMagnitude > 0.0001f ? geri.normalized : c.forward;
            koy = BosaIt(koy, geri, tas); // tabure mobilyanın içine girmesin (2026-12-14: iç içe geçme yok; ör. klozetin gövdesi)
            var dur = koy + geri * (tas.yaricap + 0.32f); // taburenin arkasında durur, önüne koyar
            cocuk.Yuru(dur, 0f).ChainCallback(this, t =>
            {
                t.cocuk.BakDon(koy);
                t.cocuk.ElindekiniSal();
                tas.YereKoy(koy, 0.4f);
                Tween.Delay(t, 0.5f, u =>
                {
                    var ust = new Vector3(koy.x, tas.UstYukseklik(), koy.z);
                    u.cocuk.Tirman(ust, hp).ChainCallback(u, v => v.KazaAni(k, kirilan, hedef));
                });
            });
        }

        static readonly Collider[] bosTampon = new Collider[16];

        /// Taşınan eşyanın (tabure) konacağı yer doluysa (mobilya gövdesi) 'geri' yönünde 5 cm'lik adımlarla boş yere iter (en çok 0,6 m).
        static Vector3 BosaIt(Vector3 koy, Vector3 geri, SurukleEsya tas)
        {
            var c = tas.GetComponent<Collider>(); if (c == null) return koy;
            var yari = c.bounds.extents * 0.95f;
            for (int i = 0; i <= 12; i++)
            {
                var p = koy + geri * (i * 0.05f);
                int n = Physics.OverlapBoxNonAlloc(p + Vector3.up * (yari.y + 0.02f), yari, bosTampon, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                bool dolu = false;
                for (int k = 0; k < n && !dolu; k++)
                {
                    var o = bosTampon[k];
                    if (o.bounds.max.y < 0.08f || o.transform.IsChildOf(tas.transform)) continue;
                    if (o.GetComponentInParent<SurukleEsya>() != null || o.GetComponentInParent<Cocuk>() != null || o.GetComponentInParent<Hayvan>() != null) continue;
                    dolu = true;
                }
                if (!dolu) return p;
            }
            return koy;
        }

        /// Kazanın kendisi (çocuk yerine vardı): zıplar, efekt, eşya fırlar ya da toz kalkar; sonra kaza panosu.
        void KazaAni(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            // iki oda (B2, 2026-12-22): doruk anı çocuğun odasında görünsün (0,25 sn'lik yoklamayı beklemeden; kapının hemen dibindeki kaza)
            if (KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.CocugaGec();
            {
                cocuk.BalonGizle();
                cocuk.Zipla(0.5f);
                KazaEfektiYap(k, hedef);
                SonKazaTuru = KazaHissi.TurBul(k);
                KazaHissi.SonKirilan = kirilan; // pano sesi kırılan eşyaya göre (cam, un, ıslak, kâğıt)
                // yazıda ne oluyorsa görünür (2026-12-15): minder uçar, kedi sıçrar, pudra/un bulutu, buhar, köpük...
                bool ozelEfekt = KazaHissi.Oynat(SonKazaTuru, bolumKok, c.position, hedef != null ? hedef.transform.position : c.position, this);
                Tepki(k.tetik)?.CocukVardi();
                // abajur şapka (2026-12-14): kırılacak eşya önce çocuğun başına çıkar, bir an orada sallanır, sonra düşer
                bool bas = k.basina && kirilan != null && kirilan.gameObject.activeInHierarchy && cocuk.bas != null;
                if (bas)
                {
                    kirilan.YereKoy(kirilan.transform.position, 0.01f);
                    var ust = cocuk.BasTepesi; // eskiden baş kemiği + 12 cm: abajur kafanın içine gömülüyordu (2026-12-21)
                    Tween.Position(kirilan.transform, ust, 0.35f, Ease.OutBack);
                    Tween.Delay(this, 0.4f, t => { if (t.cocuk.bas != null) Tween.ShakeLocalRotation(kirilan.transform, new Vector3(0, 0, 14f), 0.6f, 8); Ses.Cal3B(Ses.Tur.Kikir, t.cocuk.SesKonumu, 0.9f, 1f, 12f); });
                }
                Tween.Delay(this, bas ? 1.1f : 0.3f, t =>
                {
                    if (kirilan != null && kirilan.gameObject.activeInHierarchy)
                    {
                        var it = kirilan.transform.position - c.position; it.y = 0;
                        kirilan.Firlat(it.normalized * 2.2f + Vector3.up * 4.2f, () => t.KazaSonu(k));
                    }
                    else
                    {
                        // kırılacak eşya yoksa toz kalkar; eşya zaten kırıldıysa yalnız kıkırdar
                        if (string.IsNullOrEmpty(k.kirilan) && k.efekt == KazaEfekti.Yok && !ozelEfekt) { Parcacik.Sac(c.position + Vector3.up * 0.3f, t.tozRengi, 12, 0.8f); Ses.Cal3B(Ses.Tur.Kaza, c.position, 1f, 1f, 22f); Ses.Cal3B(Ses.Tur.UnPof, c.position + Vector3.up * 0.3f, 0.7f, 0.85f, 22f); }
                        t.KazaSonu(k);
                    }
                });
            }
        }

        void KazaEfektiYap(Kaza k, Etkilesimli hedef)
        {
            switch (k.efekt)
            {
                case KazaEfekti.Sigorta:
                    {
                        // pıt! kıvılcım, sigorta atar, ev kararır (kimse incinmez)
                        var p = hedef != null ? hedef.transform.position : cocuk.transform.position + Vector3.up * 0.4f;
                        Parcacik.Sac(p, new Color(1f, 0.86f, 0.35f), 10, 0.5f);
                        Ses.Cal3B(Ses.Tur.Sigorta, p, 1f, 1f, 18f);
                        Tween.Delay(this, 0.25f, t => t.Karart());
                        break;
                    }
                case KazaEfekti.KediKabarir:
                    // kırılma yok: kedi tıslar, tüyleri kabarır, birkaç tüy uçuşur (çatırtı/keçe parçası değil)
                    foreach (var hv in bolumKok.GetComponentsInChildren<Hayvan>())
                    {
                        hv.Kabar();
                        Parcacik.Sac(hv.transform.position + Vector3.up * 0.25f, new Color(0.93f, 0.55f, 0.30f), 5, 0.35f);
                    }
                    break;
            }
        }

        /// Son kazanın türü (kaza panosu sesi).
        public KazaHissi.Tur SonKazaTuru { get; private set; }
        bool dondu; float donmaOnce = 1f;
        void ZamaniCoz() { if (!dondu) return; dondu = false; if (Time.timeScale == 0f) Time.timeScale = donmaOnce > 0f ? donmaOnce : 1f; }
        void OnDisable() { ZamaniCoz(); }

        void KazaSonu(Kaza k)
        {
            if (k.efekt != KazaEfekti.Cizim && Ayarlar.Sarsinti > 0f) Tween.ShakeLocalPosition(bolumKok, new Vector3(0.08f, 0.06f, 0.08f), 0.4f, 16); // çizimde kırılma hissi yok
            cocuk.Kutla(); // yaramazlık oldu: alkış, heyecan ya da kıkırdama
            // yaptığı yaramazlığın izi üstünde (un, çamur, köpük...); yalnız kazaya uyan iz, uymayanda iz yok (2026-12-21)
            CocukIzi.Uygula(cocuk, CocukIzi.IzTuru(Veri != null ? Veri.name : null, k, SonKazaTuru), Color.clear);
            // anne yakalar (2026-12-16): kazadan sonra anne kadraja girer, sinematik kameraya kesilir; fotoğraf o kareden çekilir
            if (AnneYakalar.Hazirla(bolumKok, cocuk))
            {
                if (evKamerasi != null) { evKamerasi.SonucOdak(true); evKamerasi.Ittir(1.15f, 0.3f, 0.5f, 0.4f); }
                var tur = SonKazaTuru;
                Tween.Delay(this, 0.65f, t => AnneYakalar.Gir(t.cocuk, tur));
                Tween.Delay(this, 1.75f, t =>
                {
                    KazaHissi.FotoCek(AnneYakalar.Kamera);
                    Ses.Cal(Ses.Tur.Tik, 0.9f, 0.55f); // deklanşör
                    if (!t.dondu) { t.dondu = true; t.donmaOnce = Time.timeScale; Time.timeScale = 0f; }
                    Tween.Delay(t, 0.4f, u => { u.ZamaniCoz(); if (u.SonucBitti()) u.KazaOldu?.Invoke(k); }, useUnscaledTime: true);
                });
                return;
            }
            // yakın plan ve "fotoğraf" (2026-12-15): kamera çocuğa 0,6 sn yaklaşır, kare donar (fotoğraf çekilir), sonra pano
            if (evKamerasi != null) { evKamerasi.SonucOdak(true); evKamerasi.Ittir(1.3f, 0.35f, 0.9f, 0.6f); }
            Tween.Delay(this, 0.75f, t =>
            {
                KazaHissi.FotoCek();
                Ses.Cal(Ses.Tur.Tik, 0.9f, 0.55f); // deklanşör
                if (!t.dondu) { t.dondu = true; t.donmaOnce = Time.timeScale; Time.timeScale = 0f; }
                Tween.Delay(t, 0.4f, u => { u.ZamaniCoz(); if (u.SonucBitti()) u.KazaOldu?.Invoke(k); }, useUnscaledTime: true);
            });
        }

        /// Kimliği verilen nesnenin varış tepkisi (nesnenin kendisi ya da üstündeki bileşen); yoksa null.
        static IVarisTepkisi Tepki(string kimlik)
        {
            var e = Etkilesimli.Bul(kimlik);
            if (e == null) return null;
            return e is IVarisTepkisi v ? v : e.GetComponent<IVarisTepkisi>();
        }
    }
}
