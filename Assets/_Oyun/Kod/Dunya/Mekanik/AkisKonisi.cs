using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{

    /// <summary>
    /// Basılı tut ve nişan al (Dünya 1 yeni plan, mekanik 3 ve 8; Seviye 10, 26, 27): saç kurutma makinesi (hava) ya da bahçe hortumu
    /// (kavisli su). Nesneye basılı tutulunca parmak bırakılana dek akış açılır; nişan, parmağın "nisanY" yüksekliğindeki düzlemdeki
    /// izdüşümüdür. Alet nişana döner; hava keçe nefes topçuklarıyla, su kavisli bir çizgi ve sıçrayan damlalarla görünür.
    /// Hedefin üstünde yeterince tutulunca hedef tetiklenir. Su çocuğun üstüne tutulursa "Dokunuldu kimlik cocukIslandi" (kaza).
    /// Update yalnız akış açıkken iş yapar.
    /// </summary>
    public class AkisKonisi : Etkilesimli, IGirisYakalayici, ITestCozum
    {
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
        public bool Akiyor => akiyor;
        public Vector3 Nisan => nisan;

        /// Suyun gerçekten gittiği nokta: nişan etkin bir hedefin üstündeyse hedefin kendisi (daldaki top yüksekte), değilse nişan.
        public Vector3 GorselHedef
        {
            get
            {
                foreach (var h in AkisHedefi.Hepsi)
                {
                    if (!h.etkin || h.bitti || (suModu ? !h.su : !h.hava)) continue;
                    var d = h.Merkez - nisan; d.y = 0;
                    if (d.magnitude <= h.yaricap) return h.Merkez;
                }
                return nisan;
            }
        }
        Vector3 Uc => uc != null ? uc.position : transform.position + Vector3.up * 0.2f;

        public bool Bas(Vector2 ekran)
        {
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return false;
            akiyor = true; Surukle(ekran);
            Ses.Cal3B(suModu ? Ses.Tur.Sur : Ses.Tur.Tik, transform.position, 0.9f, suModu ? 0.6f : 1.2f);
            Titresim.Cal(Titresim.Tur.Hafif);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "calisti");
            return true;
        }

        public void Surukle(Vector2 ekran)
        {
            if (!Mekanik.Duzlem(ekran, nisanY, out var n)) return;
            var d = n - Uc; d.y = 0;
            if (d.magnitude > menzil) n = Uc + d.normalized * menzil + Vector3.up * (nisanY - Uc.y);
            nisan = n;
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

        public void Birak(Vector2 ekran) { akiyor = false; cocukSure = 0f; }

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
            if (!disGorsel) Gorsel();
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (!h.etkin || h.bitti || (suModu ? !h.su : !h.hava)) continue;
                var d = h.Merkez - nisan; d.y = 0;
                if (d.magnitude > h.yaricap) { h.Sogut(Time.deltaTime); continue; }
                if (Time.time - sonSes > 0.25f) { sonSes = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
                if (!h.Biriktir(Time.deltaTime)) continue;
                break;
            }
            if (suModu && !cocukOldu && !string.IsNullOrEmpty(cocukOlay) && BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.cocuk != null)
            {
                var c = BolumYoneticisi.Etkin.cocuk.transform.position - nisan; c.y = 0;
                cocukSure = c.magnitude < 0.4f ? cocukSure + Time.deltaTime : 0f;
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

        protected override void OnDisable() { base.OnDisable(); akiyor = false; }
    }
}
