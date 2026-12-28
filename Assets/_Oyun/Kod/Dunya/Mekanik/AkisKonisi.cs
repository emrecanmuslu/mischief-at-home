using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{

    /// <summary>
    /// Basılı tut ve nişan al (Dünya 1 yeni plan, mekanik 3 ve 8; Seviye 10, 26, 27): saç kurutma makinesi (hava) ya da bahçe hortumu
    /// (kavisli su). Nesneye basılı tutulunca parmak bırakılana dek akış açılır. Parmağın ekrandaki ışını etkin bir hedefin üstünden
    /// geçiyorsa (yüksekteki daldaki top dahil) nişan o hedefe kilitlenir; değilse nişan, parmağın "nisanY" yüksekliğindeki düzlemdeki
    /// izdüşümüdür (2026-12-26: yalnız düzlem izdüşümüyle yüksekteki hedef vurulamıyordu, Seviye 27 geçilemiyordu).
    /// Alet nişana döner; hava keçe nefes topçuklarıyla, su kavisli bir çizgi ve sıçrayan damlalarla görünür.
    /// Hedefin üstünde yeterince tutulunca hedef tetiklenir. Su çocuğun üstüne tutulursa "Dokunuldu kimlik cocukIslandi" (kaza).
    /// Update yalnız akış açıkken iş yapar.
    /// </summary>
    public class AkisKonisi : Etkilesimli, IGirisYakalayici, ITestCozum, IBaslangicDurumu
    {
        [Tooltip("Çeşit (2026-12-28, yerleşim durumu \"tur=tetik\"): basınçlı tetik. Basılı tuttukça basınç yükselir (~1,6 sn), menzil\n" +
                 "basınçla uzar; çok basınçta (%85+) jet saçılır, nişan titrer. Bırakınca basınç düşer. Boş: eski akış")]
        public string tur;
        float basinc; RectTransform bGosterge, bDolu; UnityEngine.UI.Image bDoluIm; float bSonSes;
        bool Tetik => tur == "tetik";
        /// Tetikli hortumda etkin menzil basınçla uzar; düz akışta sabit.
        float EtkinMenzil => Tetik ? Mathf.Lerp(0.8f, menzil * 1.15f, basinc) : menzil;
        public float Basinc => Tetik ? basinc : 1f;
        public void BaslangicDurumu(string durum) { if (DurumMetni.Ayir(durum).TryGetValue("tur", out var v)) tur = v; }
        public bool suModu;
        [Tooltip("Akışın çıktığı uç (boş: nesnenin kendisi)")]
        public Transform uc;
        [Tooltip("Dönen gövde (nişana bakar; boş: dönmez)")]
        public Transform donen;
        public float nisanY = 0.5f, menzil = 4.5f;
        [Tooltip("Gövde nesnenin ön yönünden en çok bu kadar döner (duvara asılı alet duvara dönüp içine girmesin; 180: serbest)")]
        public float enCokAci = 180f;
        public string cocukOlay = "cocukIslandi";
        [Tooltip("Görseli başka bileşen çiziyor (Hortum: fizikli hortum + su jeti); buradaki keçe damlalar çizilmez")]
        public bool disGorsel;
        bool akiyor; Vector3 nisan; float cocukSure, sonPuf, sonSes; bool cocukOldu;
        Vector2 sonEkran; Ray isin; bool isinVar;
        AkisHedefi kilit; // parmağın ışınının üstünden geçtiği hedef (nişan ona kilitli)
        public bool Akiyor => akiyor;
        public Vector3 Nisan => nisan;

        bool Uygun(AkisHedefi h) => h != null && h.etkin && !h.bitti && (suModu ? h.su : h.hava);

        /// Suyun gerçekten gittiği nokta: nişan etkin bir hedefin üstündeyse hedefin kendisi (daldaki top yüksekte), değilse nişan.
        public Vector3 GorselHedef
        {
            get
            {
                if (Uygun(kilit)) return kilit.Merkez;
                foreach (var h in AkisHedefi.Hepsi)
                {
                    if (!Uygun(h)) continue;
                    var d = h.Merkez - nisan; d.y = 0;
                    if (d.magnitude <= h.yaricap) return h.Merkez;
                }
                return nisan;
            }
        }
        Vector3 Uc => uc != null ? uc.position : transform.position + Vector3.up * 0.2f;

        /// Açılış kadrajı için: aletin ilk (etkin, tuzak olmayan) hedefinin merkezi; yoksa null.
        public Vector3? IlkHedef()
        {
            foreach (var h in AkisHedefi.Hepsi) if (Uygun(h) && !h.tuzak) return h.Merkez;
            return null;
        }

        /// Işının "yaricap" kadar yakınından geçtiği, aletin menzilindeki uygun hedeflerden kameraya en yakını (su ilk ona çarpar).
        AkisHedefi IsinHedefi(Ray r)
        {
            AkisHedefi en = null; float enT = float.MaxValue;
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (!Uygun(h)) continue;
                var v = h.Merkez - r.origin; float t = Vector3.Dot(v, r.direction);
                if (t <= 0f || t >= enT || (v - r.direction * t).magnitude > h.yaricap) continue;
                var m = h.Merkez - Uc; m.y = 0;
                if (m.magnitude > EtkinMenzil + h.yaricap) continue;
                en = h; enT = t;
            }
            return en;
        }

        /// Parmak (ışın) çocuğun bedeninin üstünde mi: ayaktan başa uzanan çizgiye ışının en yakın uzaklığı (yüzüne tutmak dahil).
        bool CocugaTutuyor(Cocuk cocuk)
        {
            var c = cocuk.transform.position - nisan; c.y = 0;
            if (c.magnitude < 0.4f) return true; // eski düzlem sınaması (alçak nişan)
            if (!isinVar) return false;
            Vector3 a = cocuk.transform.position + Vector3.up * 0.2f, b = cocuk.SesKonumu;
            if (b.y < a.y + 0.2f) b = a + Vector3.up * 0.8f;
            // ışın ile doğru parçası arasındaki en yakın uzaklık (parça üzerinde birkaç örnek yeter: beden kısa)
            for (int i = 0; i <= 4; i++)
            {
                var p = Vector3.Lerp(a, b, i / 4f);
                var v = p - isin.origin; float t = Vector3.Dot(v, isin.direction);
                if (t > 0f && (v - isin.direction * t).magnitude < 0.3f) return true;
            }
            return false;
        }

        /// Nişanı son parmak konumuna göre yeniden bulur (kamera kaydıysa ya da kilitli hedef bittiyse kilit çözülür).
        void Hedefle(Vector2 ekran)
        {
            var kam = Mekanik.Kamera;
            isinVar = kam != null;
            if (isinVar) isin = kam.ScreenPointToRay(ekran);
            kilit = isinVar ? IsinHedefi(isin) : null;
            if (kilit != null && !(Tetik && basinc > 0.85f)) { nisan = kilit.Merkez; return; }
            if (kilit != null) { nisan = kilit.Merkez; kilit = null; } // çok basınç: jet saçılır, kilit tutmaz (aşağıda titrer)
            else
            {
                if (!Mekanik.Duzlem(ekran, nisanY, out var n)) return;
                var d = n - Uc; d.y = 0;
                if (d.magnitude > EtkinMenzil) n = Uc + d.normalized * EtkinMenzil + Vector3.up * (nisanY - Uc.y);
                nisan = n;
            }
            if (Tetik && basinc > 0.85f)
            {
                var r = Random.insideUnitCircle * Mathf.Lerp(0.25f, 0.6f, (basinc - 0.85f) / 0.15f);
                nisan += new Vector3(r.x, 0f, r.y);
            }
        }

        public bool Bas(Vector2 ekran)
        {
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return false;
            akiyor = true; if (Tetik) { basinc = 0f; BasincGoster(ekran); } Surukle(ekran);
            Ses.Cal3B(suModu ? Ses.Tur.Sur : Ses.Tur.Tik, transform.position, 0.9f, suModu ? 0.6f : 1.2f);
            Titresim.Cal(Titresim.Tur.Hafif);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "calisti");
            return true;
        }

        public void Surukle(Vector2 ekran)
        {
            sonEkran = ekran;
            Hedefle(ekran);
            if (donen != null)
            {
                var y = nisan - donen.position; y.y = 0;
                if (enCokAci < 180f && y.sqrMagnitude > 0.001f)
                {
                    var on = transform.forward; on.y = 0f;
                    float a = Mathf.Clamp(Vector3.SignedAngle(on, y, Vector3.up), -enCokAci, enCokAci);
                    y = Quaternion.AngleAxis(a, Vector3.up) * on;
                }
                if (y.sqrMagnitude > 0.001f) donen.rotation = Quaternion.Slerp(donen.rotation, Quaternion.LookRotation(y.normalized), 0.5f);
            }
        }

        public void Birak(Vector2 ekran) { akiyor = false; cocukSure = 0f; kilit = null; if (bGosterge != null && bGosterge.gameObject.activeInHierarchy) BasincGizle(); }

        // ------------------------------------------------------------------ basınç göstergesi (tetikli hortum)
        // Parmağın yanında keçe hap: dolan çubuk (sarı → yeşil → kırmızı), %85 çizgisi. Yalnız basılıyken görünür.
        void BasincGoster(Vector2 ekran)
        {
            if (bGosterge == null)
            {
                bGosterge = Mekanik.Kece("HortumBasinc", Mekanik.Katman, new Vector2(64, 250), Mekanik.KeceKrem, 32);
                var oluk = Mekanik.Duz("Oluk", bGosterge, new Vector2(30, 210), new Color(0.33f, 0.22f, 0.16f, 0.3f)); oluk.anchoredPosition = Vector2.zero;
                var sinir = Mekanik.Duz("Sinir", bGosterge, new Vector2(46, 5), Mekanik.KeceKirmizi); sinir.anchoredPosition = new Vector2(0, -105 + 210f * 0.85f);
                bDolu = Mekanik.Duz("Dolu", oluk, new Vector2(30, 0), Mekanik.KeceSari);
                bDolu.anchorMin = bDolu.anchorMax = new Vector2(0.5f, 0f); bDolu.pivot = new Vector2(0.5f, 0f); bDolu.anchoredPosition = Vector2.zero;
                bDoluIm = bDolu.GetComponent<UnityEngine.UI.Image>();
            }
            bGosterge.gameObject.SetActive(true);
            Tween.StopAll(bGosterge); bGosterge.localScale = Vector3.zero;
            Tween.Scale(bGosterge, Vector3.one, 0.2f, Ease.OutBack);
            BasincYer(ekran);
        }

        void BasincYer(Vector2 ekran)
        {
            var y = Mekanik.Yerel(ekran) + new Vector2(-150f, 60f);
            var kr = Mekanik.Katman.rect;
            y.x = Mathf.Clamp(y.x, kr.xMin + 60f, kr.xMax - 60f); y.y = Mathf.Clamp(y.y, kr.yMin + 160f, kr.yMax - 160f);
            bGosterge.anchoredPosition = y;
        }

        void BasincGizle()
        {
            Tween.StopAll(bGosterge);
            var g = bGosterge;
            Tween.Scale(g, Vector3.zero, 0.15f, Ease.InBack).OnComplete(g, x => x.gameObject.SetActive(false));
        }

        public void TestCoz()
        {
            for (int tur = 0; tur < 4; tur++)
            {
                AkisHedefi h = null;
                foreach (var a in AkisHedefi.Hepsi) if (a.etkin && !a.bitti && !a.tuzak && (suModu ? a.su : a.hava)) { h = a; break; }
                if (h == null) return;
                h.bitti = true;
                foreach (var m in h.GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(h.olayYer);
                if (!string.IsNullOrEmpty(h.sonraki))
                    foreach (var s in AkisHedefi.Hepsi) if (s.name == h.sonraki || (s.GetComponent<Etkilesimli>() is Etkilesimli e && e.kimlik == h.sonraki)) s.etkin = true;
                Olaylar.Yayinla(OlayTuru.Dokunuldu, string.IsNullOrEmpty(h.olayEsya) ? h.name : h.olayEsya, h.olayYer);
            }
        }

        void Update()
        {
            if (!akiyor) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) { Birak(default); return; }
            if (Tetik)
            {
                float once = basinc;
                basinc = Mathf.MoveTowards(basinc, 1f, Time.deltaTime / 1.6f);
                if (bGosterge != null)
                {
                    BasincYer(sonEkran);
                    bDolu.sizeDelta = new Vector2(30f, 210f * basinc);
                    bDoluIm.color = basinc > 0.85f ? Mekanik.KeceKirmizi : basinc > 0.45f ? Mekanik.KeceYesil : Mekanik.KeceSari;
                    if (basinc > 0.85f) bGosterge.localEulerAngles = new Vector3(0, 0, Mathf.Sin(Time.time * 40f) * 3f);
                    else bGosterge.localEulerAngles = Vector3.zero;
                }
                if (once <= 0.85f && basinc > 0.85f) { Ses.Cal3B(Ses.Tur.Buhar, Uc, 0.7f, 1.4f, 8f); Titresim.Cal(Titresim.Tur.Uyari); }
                if (basinc > 0.85f && Time.time - bSonSes > 0.3f) { bSonSes = Time.time; Ses.Cal3B(Ses.Tur.Sur, Uc, 0.5f, 1.5f, 8f); }
            }
            Hedefle(sonEkran); // parmak durgunken de: biten hedefin kilidi çözülür (çamura düşen topa ayrıca nişan alınır)
            if (!disGorsel) Gorsel();
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (!Uygun(h)) continue;
                bool ustunde;
                if (kilit != null) ustunde = h == kilit; // kilitliyken yalnız ışının üstünden geçtiği hedef dolar
                else { var d = h.Merkez - nisan; d.y = 0; ustunde = d.magnitude <= h.yaricap; }
                if (!ustunde) { h.Sogut(Time.deltaTime); continue; }
                if (Time.time - sonSes > 0.25f) { sonSes = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
                if (!h.Biriktir(Time.deltaTime)) continue;
                break;
            }
            if (suModu && !cocukOldu && !string.IsNullOrEmpty(cocukOlay) && BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.cocuk != null)
            {
                cocukSure = kilit == null && CocugaTutuyor(BolumYoneticisi.Etkin.cocuk) ? cocukSure + Time.deltaTime : 0f;
                if (cocukSure > 0.6f) { cocukOldu = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, cocukOlay); }
            }
        }

        void Gorsel()
        {
            var a = Uc;
            if (suModu)
            {
                if (Time.time - sonPuf < 0.035f) return;
                sonPuf = Time.time;
                float kavis = 0.3f + Vector3.Distance(a, nisan) * 0.1f;
                Parcacik.Ucur(a, nisan + Random.insideUnitSphere * 0.05f, new Color(0.55f, 0.80f, 0.98f), 0.035f, 0.42f, kavis);
                if (Random.value < 0.3f) Parcacik.Tutam(nisan, new Color(0.65f, 0.85f, 1f), 2, 0.35f, 0.15f, 0.035f, 0.45f);
            }
            else if (Time.time - sonPuf > 0.06f)
            {
                sonPuf = Time.time;
                Parcacik.Ucur(a, nisan + Random.insideUnitSphere * 0.12f, new Color(0.95f, 0.97f, 1f), 0.05f, 0.4f);
            }
        }

        protected override void OnDisable() { base.OnDisable(); akiyor = false; kilit = null; if (bGosterge != null) bGosterge.gameObject.SetActive(false); }
        void OnDestroy() { if (bGosterge != null) Destroy(bGosterge.gameObject); }
    }
}
