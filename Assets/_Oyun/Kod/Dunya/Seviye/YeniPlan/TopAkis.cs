using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 27 (Hortum Nişancısı): dalda sıkışmış plaj topu. Su tutulunca ("dustu") daldan düşüp alttaki çamura oturur, çamurlanır;
    /// çamurdaki topa yeniden su tutulunca ("temizlendi") rengi döner, tazyikle çocuğun önündeki "yuvarlanYer"e yuvarlanır.
    /// Hedefler (AkisHedefi) bu nesnenin çocuklarıdır: biri dalda, öbürü çamurda.
    /// </summary>
    public class TopAkis : MonoBehaviour, IMekanikSonucu
    {
        public Transform top, camurYer;
        public Vector3 yuvarlanYer;
        public Renderer[] boyalar;
        public Color camurRengi = new(0.45f, 0.33f, 0.22f);
        Color[] asil;

        public void MekanikBitti(string olay)
        {
            if (top == null) return;
            if (olay == "dustu")
            {
                Ses.Cal3B(Ses.Tur.Zipla, top.position, 0.9f);
                var hedef = camurYer != null ? camurYer.position + Vector3.up * 0.16f : top.position - Vector3.up * 1.4f;
                Sequence.Create().Chain(Tween.Position(top, hedef, 0.55f, Ease.InQuad)).Chain(Tween.PunchScale(top, Vector3.one * 0.15f, 0.3f, 6))
                    .ChainCallback(this, t => t.Boya(true));
                Parcacik.Sac(hedef, camurRengi, 8, 0.5f);
            }
            else if (olay == "temizlendi")
            {
                Boya(false);
                Parcacik.Tutam(top.position, new Color(0.65f, 0.85f, 1f), 8, 0.4f, 0.3f, 0.06f, 0.8f);
                var y = new Vector3(yuvarlanYer.x, top.position.y, yuvarlanYer.z);
                Tween.Position(top, y, 1.1f, Ease.OutQuad);
                Tween.Rotation(top, top.rotation * Quaternion.Euler(720f, 0, 0), 1.1f, Ease.OutQuad);
            }
        }

        void Boya(bool camur)
        {
            if (boyalar == null) return;
            if (asil == null)
            {
                asil = new Color[boyalar.Length];
                for (int i = 0; i < boyalar.Length; i++)
                    asil[i] = boyalar[i].GetComponent<Kutu3B>() is Kutu3B k ? k.renk : boyalar[i].GetComponent<ModelRengi>() is ModelRengi m ? m.renk : Color.white;
            }
            for (int i = 0; i < boyalar.Length; i++)
            {
                var c = camur ? Color.Lerp(asil[i], camurRengi, 0.75f) : asil[i];
                if (boyalar[i].GetComponent<Kutu3B>() is Kutu3B k) k.RenkCanli(c);
                else Parca.CanliBoya(boyalar[i], c); // hazır model (plaj topu dilimleri)
            }
        }
    }
}
