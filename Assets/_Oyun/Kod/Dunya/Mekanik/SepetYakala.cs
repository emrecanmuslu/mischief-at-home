using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sepetle havada yakalama (Dünya 1 yeni plan, mekanik 4; Altın Bonus Seviye 12). Çocuk sıradaki eşyayı her "aralik" saniyede
    /// kıkırdayarak havaya fırlatır; eşya yay çizip "hatZ" hattında farklı bir x'e iner. Oyuncu ekranın herhangi bir yerinde
    /// parmağını sağa-sola kaydırarak hasır sepeti taşır (genel yakalayıcı). Eşya inerken sepetin ağzındaysa içine oturur;
    /// değilse yere düşer: kırılgansa kırılır ("Dokunuldu esya dustu" → kaza), kırılmazsa çocuk onu yeniden atar.
    /// Hepsi tutulunca "Dokunuldu kimlik hepsiTutuldu". Update yalnız sepeti parmağa doğru yumuşakça kaydırır.
    /// </summary>
    public class SepetYakala : Etkilesimli, IGirisYakalayici, ITestCozum
    {
        public string[] atilacaklar;
        public float aralik = 1.4f, ucusSure = 1.5f, tepe = 2.1f, hatZ = -0.65f, tutmaYaricap = 0.4f, baslamaGecikme = 2.2f;
        public Vector2 xAraligi = new(-1.4f, 1.4f);
        float hedefX; int tutulan, atilan; bool basladi, bitti;
        readonly Queue<SurukleEsya> sira = new();

        void Start()
        {
            hedefX = transform.position.x;
            Dokunma.Yakalayici = this;
            Tween.Delay(this, baslamaGecikme, s => s.Basla());
        }

        protected override void OnDisable() { base.OnDisable(); if (Dokunma.Yakalayici == (IGirisYakalayici)this) Dokunma.Yakalayici = null; }

        void Basla()
        {
            if (basladi) return; basladi = true;
            foreach (var k in atilacaklar) if (Etkilesimli.Bul(k) is SurukleEsya e) { e.kilitli = true; sira.Enqueue(e); }
            Siradaki();
        }

        bool Oynuyor => BolumYoneticisi.Etkin == null || BolumYoneticisi.Etkin.Aktif;

        void Siradaki()
        {
            if (bitti || !Oynuyor || sira.Count == 0) return;
            var e = sira.Dequeue(); atilan++;
            var c = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null;
            float x;
            int deneme = 0;
            do x = Random.Range(xAraligi.x, xAraligi.y); while (Mathf.Abs(x - transform.position.x) < 0.6f && ++deneme < 8);
            var inis = new Vector3(x, 0.12f, hatZ);
            if (c != null) { c.BakDon(inis); c.Kikir(); c.Zipla(0.25f); }
            var rb = e.Govde; if (rb != null) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            var bas = e.transform.position;
            var orta = new Vector3((bas.x + x) * 0.5f, tepe, (bas.z + hatZ) * 0.5f);
            Ses.Cal3B(Ses.Tur.Firlat, bas, 0.9f);
            Sequence.Create()
                .Chain(Tween.Position(e.transform, orta, ucusSure * 0.5f, Ease.OutQuad))
                .Group(Tween.Rotation(e.transform, Random.rotation, ucusSure))
                .Chain(Tween.Position(e.transform, inis + Vector3.up * 0.25f, ucusSure * 0.5f, Ease.InQuad))
                .ChainCallback(this, s => s.Indi(e, inis));
            Tween.Delay(this, aralik, s => s.Siradaki());
        }

        void Indi(SurukleEsya e, Vector3 inis)
        {
            if (bitti || !Oynuyor) return;
            if (Mathf.Abs(transform.position.x - inis.x) <= tutmaYaricap)
            {
                tutulan++;
                e.transform.SetParent(transform, true);
                Tween.LocalPosition(e.transform, new Vector3(Random.Range(-0.12f, 0.12f), 0.12f + tutulan * 0.03f, Random.Range(-0.06f, 0.06f)), 0.2f, Ease.OutQuad);
                Tween.PunchScale(transform, transform.localScale * 0.12f, 0.3f, 6);
                Ses.Cal3B(Ses.Tur.Yildiz, transform.position, 0.7f, 1f + tutulan * 0.08f);
                Titresim.Cal(Titresim.Tur.Orta);
                Parcacik.Sac(transform.position + Vector3.up * 0.35f, new Color(1f, 0.86f, 0.45f), 6, 0.4f);
                if (tutulan >= atilacaklar.Length) { bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }
                return;
            }
            if (e.kirilgan)
            {
                Olaylar.Yayinla(OlayTuru.Dokunuldu, e.kimlik, "dustu");
                e.transform.position = new Vector3(inis.x, 0.1f, inis.z);
                e.Kir();
                bitti = true;
                return;
            }
            // kırılmaz eşya: yere hoplar, çocuk birazdan yeniden atar
            Ses.Cal3B(Ses.Tur.CarpmaPlastik, inis, 0.8f);
            Tween.Position(e.transform, inis, 0.2f, Ease.OutBounce);
            sira.Enqueue(e);
            if (sira.Count == 1) Tween.Delay(this, aralik, s => s.Siradaki());
        }

        public void TestCoz() { if (bitti) return; bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }

        void Update()
        {
            var p = transform.position;
            if (Mathf.Abs(p.x - hedefX) < 0.001f) return;
            p.x = Mathf.MoveTowards(p.x, hedefX, Time.deltaTime * 6f);
            transform.position = p;
        }

        public bool Bas(Vector2 ekran) { if (!Oynuyor || bitti) return false; Surukle(ekran); return true; }
        public void Surukle(Vector2 ekran) { if (Mekanik.Duzlem(ekran, 0.2f, out var n)) hedefX = Mathf.Clamp(n.x, xAraligi.x - 0.1f, xAraligi.y + 0.1f); }
        public void Birak(Vector2 ekran) { }
    }
}
