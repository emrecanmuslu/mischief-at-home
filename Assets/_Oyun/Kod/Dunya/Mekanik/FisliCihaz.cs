using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Prize takılı, çalışan cihaz (gece denetimi 2, 2026-12-28; ortak: S56 zımpara makinesi, S60 ütü masasındaki ütü). Yerleşim durumu
    /// "calisiyor=1" ise bölüm başında çalışır: zımpara titrer, motor döngü sesi (3B) ve talaş tozu; ütü aralıkla tıslayıp buhar üfler,
    /// ışığı yanar. Fiş çekilince ("Dokunuldu priz kabloCekildi"; "fis=" ile başka eşya) cihaz durur: ses iner, titreşim ve buhar
    /// kesilir, son bir duman. Çalışırken dokunulursa "sıcak/çalışıyor" tepkisi (sarsılır, tıslar; "Dokunuldu kimlik calisiyor"):
    /// oyuncu önce fişi çekmesi gerektiğini görür. Update yok: döngüler tween ve tek dizi.
    /// </summary>
    public class FisliCihaz : MonoBehaviour, IBaslangicDurumu, IDokunulur
    {
        public enum Tur { Zimpara, Utu }
        public Tur tur;
        [Tooltip("Titreyen / buhar çıkan parça (boş: bu nesne)")] public Transform govde;
        [Tooltip("Çalışırken yanan ışık (ütünün kırmızı lambası; isteğe bağlı)")] public Renderer isik;
        public string fisEsya = "priz", fisYer = "kabloCekildi";
        bool calisiyor; Vector3 govdeYer; Tween titre; Sequence dongu; DonguSesi motor; Color isikRenk;

        string Kimlik => GetComponentInParent<Etkilesimli>() is Etkilesimli e ? e.kimlik : name;
        // buhar/talaş çıkış noktası: parçanın görünen üst yüzü (model parçasının pivotu kökte olabilir)
        Vector3 Uc
        {
            get
            {
                if (govde != null && govde.TryGetComponent<Renderer>(out var r)) return r.bounds.center + Vector3.up * (r.bounds.extents.y + 0.02f);
                return (govde != null ? govde.position : transform.position) + Vector3.up * 0.06f;
            }
        }

        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("fis", out var f)) fisEsya = f;
            if (d.TryGetValue("calisiyor", out var c) && DurumMetni.Evet(c)) Tween.Delay(this, 0.6f, x => x.Calis());
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; titre.Stop(); dongu.Stop(); motor?.Durdur(); }

        void Calis()
        {
            if (calisiyor) return;
            calisiyor = true;
            if (govde == null) govde = transform;
            govdeYer = govde.localPosition;
            if (isik != null) { isikRenk = isik.sharedMaterial != null && isik.sharedMaterial.HasProperty("_BaseColor") ? isik.sharedMaterial.GetColor("_BaseColor") : Color.white; Parca.CanliBoya(isik, new Color(1f, 0.35f, 0.25f)); }
            if (tur == Tur.Zimpara)
            {
                motor ??= new DonguSesi(transform, "Sesler/SacKurutma", 0.38f, 0.6f, 8f);
                motor.Ac(0.5f); motor.Perde(1.35f);
                titre = Tween.Custom(this, 0f, 1f, 0.06f, (a, t) => a.govde.localPosition = a.govdeYer + new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 0.5f), Random.Range(-1f, 1f)) * 0.0022f, Ease.Linear, -1);
                dongu = Sequence.Create(-1).ChainDelay(0.45f).ChainCallback(this, a => Parcacik.Sac(a.Uc - Vector3.up * 0.05f, new Color(0.86f, 0.76f, 0.58f), 2, 0.07f));
            }
            else
            {
                dongu = Sequence.Create(-1).ChainDelay(2.6f).ChainCallback(this, a => a.Buhar(0.35f));
                Buhar(0.3f);
            }
        }

        void Buhar(float ses)
        {
            var p = Uc;
            for (int i = 0; i < 4; i++)
                Tween.Delay(this, i * 0.07f, a => Parcacik.Ucur(p + Random.insideUnitSphere * 0.03f, p + Vector3.up * (0.25f + Random.value * 0.12f) + Random.insideUnitSphere * 0.06f, new Color(0.96f, 0.97f, 1f, 0.75f), 0.05f, 0.8f));
            Ses.Cal3B(Ses.Tur.Buhar, p, ses, 1.25f, 7f);
        }

        void OlayGeldi(Olay o)
        {
            if (!calisiyor || o.tur != OlayTuru.Dokunuldu) return;
            if (!(o.esya == fisEsya && o.yer == fisYer) && !(o.esya == "salter" && o.yer == "kapali")) return; // fiş ya da evin şalteri
            Dur();
        }

        void Dur()
        {
            calisiyor = false;
            titre.Stop(); dongu.Stop();
            if (govde != null) Tween.LocalPosition(govde, govdeYer, 0.15f);
            motor?.Kapa(0.6f);
            if (isik != null) Parca.CanliBoya(isik, isikRenk);
            // son nefes: zımpara talaşı yere iner, ütü son bir buhar verip susar
            if (tur == Tur.Utu) Buhar(0.2f);
            else Parcacik.Sac(Uc, new Color(0.86f, 0.76f, 0.58f), 4, 0.1f);
            Titresim.Cal(Titresim.Tur.Hafif);
        }

        public void Dokun()
        {
            if (!calisiyor) { Tween.PunchScale(transform, Vector3.one * 0.04f, 0.25f, 6); return; }
            Tween.ShakeLocalRotation(govde != null ? govde : transform, new Vector3(0, 0, 8f), 0.35f, 12);
            if (tur == Tur.Utu) Buhar(0.5f); else Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.6f);
            Titresim.Cal(Titresim.Tur.Uyari);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, Kimlik, "calisiyor");
        }
    }
}
