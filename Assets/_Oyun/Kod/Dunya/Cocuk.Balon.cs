using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Çocuğun düşünce balonu (bkz. Cocuk.cs). Mobil test 2026-12-21'den beri balon açılmaz (BalonAcilir).</summary>
    public partial class Cocuk
    {
        // ---------------- balon ----------------
        void BalonIcerik(bool simge, bool unlemVar, bool soruVar, bool sayacVar)
        {
            if (balonSimge != null) balonSimge.gameObject.SetActive(simge);
            if (unlem != null) unlem.gameObject.SetActive(unlemVar);
            if (soru != null) soru.gameObject.SetActive(soruVar);
            if (sayac != null) sayac.gameObject.SetActive(sayacVar);
        }

        public void Niyet(Sprite simge, Color renk)
        {
            if (balonSimge != null)
            {
                balonSimge.sprite = simge; balonSimge.color = renk;
                if (simge != null) balonSimge.transform.localScale = Vector3.one * (simgeBoyu / Mathf.Max(0.01f, simge.bounds.size.y) / balonOlcek.y);
            }
            BalonIcerik(simge: simge != null, unlemVar: true, soruVar: false, sayacVar: false);
            BalonAc();
        }

        /// Yanıltıcı balon (sistem 14, 2026-12-14): sandığı şey asıl şeye döner. Balon yeniden açılır, titrer, şaşkın bir ses.
        public void SimgeDegis(Sprite simge, Color renk)
        {
            Niyet(simge, renk);
            Tween.Delay(this, 0.4f, k =>
            {
                Tween.ShakeLocalRotation(k.balon, new Vector3(0f, 0f, 16f), 0.55f, 10);
                Ses.Cal3B(Ses.Tur.Sasir, k.SesKonumu, 0.6f, 1f, 9f); // sandığı şey başkası çıktı: şaşırır
            });
        }

        /// Mobil test 2026-12-21 (kullanıcı kararı): çocuğun başının üstünde hiç balon olmaz. Balon nesnesi sahnede durur (eski
        /// referanslar kırılmasın) ama açılmaz: niyet üstteki görev kartında, ağır çekim geri sayımı ekrandaki sayaç rozetinde
        /// (KadrajDisiSayac), "?"/"!" tepkileri çocuğun animasyonu ve sesiyle verilir.
        public static readonly bool BalonAcilir = false;

        void BalonAc()
        {
            if (!BalonAcilir) { balon.gameObject.SetActive(false); return; }
            Tween.StopAll(balon);
            balon.gameObject.SetActive(true); balon.localScale = Vector3.zero;
            Tween.Scale(balon, balonOlcek, 0.4f, Ease.OutBack, useUnscaledTime: true);
        }

        public void BalonGizle(bool hemen = false)
        {
            Tween.StopAll(balon);
            if (hemen || !balon.gameObject.activeSelf) { balon.gameObject.SetActive(false); return; }
            Tween.Scale(balon, Vector3.zero, 0.22f, Ease.InBack, useUnscaledTime: true).OnComplete(() => balon.gameObject.SetActive(false));
        }

        /// İpucu: balon dikkat çeksin diye zıplar.
        public void BalonSalla() { if (balon.gameObject.activeSelf) Tween.PunchScale(balon, balonOlcek * 0.3f, 0.5f, 8, useUnscaledTime: true); }

        /// Ağır çekim geri sayımı: balonda büyük rakam (0: gizle, simgeye dön).
        public void GeriSayim(int n)
        {
            if (sayac == null) return;
            if (n <= 0) { BalonIcerik(simge: balonSimge != null && balonSimge.sprite != null, unlemVar: true, soruVar: false, sayacVar: false); return; }
            if (!balon.gameObject.activeSelf) BalonAc();
            BalonIcerik(simge: false, unlemVar: false, soruVar: false, sayacVar: true);
            sayac.text = n.ToString();
            sayac.color = n <= 1 ? new Color(0.88f, 0.27f, 0.20f) : new Color(0.42f, 0.29f, 0.23f);
            Tween.StopAll(sayac.transform); sayac.transform.localScale = Vector3.one;
            Tween.PunchScale(sayac.transform, Vector3.one * 0.45f, 0.35f, 4, useUnscaledTime: true);
            Tween.PunchScale(balon, balonOlcek * 0.12f, 0.3f, 6, useUnscaledTime: true);
        }
    }
}
