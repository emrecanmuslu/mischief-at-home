using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Musluğa bağlı kurdele (gece denetimi 2, 2026-12-28, Seviye 82 limonata sebili): kurdele musluğu bağlı tutar; makasla kesilince
    /// ("Dokunuldu kurdele kesildi") iki ucu çözülüp tablaya düşer ve kaybolur, musluk açılır (sebilin dolum penceresi ikinci ön koşulu
    /// bu olayı bekler). Kesilmeden sebile dokunulursa kurdele kısa sallanır: neyin engel olduğu görünür. Update yok.
    /// </summary>
    public class MuslukKurdelesi : MonoBehaviour, IKesimHedefi, IBaslangicDurumu
    {
        /// Yerleşim durumu "kurdele=0" (S82 çeşitlendirme, 2026-12-28: makas yerine limon sıkacağı): kurdele hiç bağlı değil.
        public void BaslangicDurumu(string durum)
        {
            if (!DurumMetni.Ayir(durum).TryGetValue("kurdele", out var v) || v != "0") return;
            kesildi = true; if (kurdele != null) kurdele.gameObject.SetActive(false);
        }

        public Transform kurdele;
        public string olayEsya = "kurdele", olayYer = "kesildi";
        public Color renk = new(0.80f, 0.24f, 0.22f);
        bool kesildi;

        /// Kes yeniden (2026-12-28): makas musluktaki kurdeleye sürüklenir; yaklaşınca kurdele parlar.
        public Vector3 KesimNoktasi => kurdele != null ? kurdele.position : transform.position;
        public void KesimParcalari(List<Renderer> liste) { liste.Clear(); if (kurdele != null && !kesildi) kurdele.GetComponentsInChildren(liste); }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (kesildi || kurdele == null || o.tur != OlayTuru.Dokunuldu) return;
            if (o.esya == olayEsya && o.yer == olayYer) { Kes(); return; }
            // kesilmeden dolum denendi: sebil "kosulsuz" der, kurdele sallanır
            if (o.yer == "kosulsuz" && GetComponent<Etkilesimli>() is Etkilesimli e && o.esya == e.kimlik)
                Tween.PunchScale(kurdele, Vector3.one * 0.25f, 0.4f, 8);
        }

        void Kes()
        {
            kesildi = true;
            var merkez = kurdele.position;
            Parcacik.Sac(merkez, renk, 5, 0.12f);
            Titresim.Cal(Titresim.Tur.Hafif);
            float zemin = transform.position.y + 0.035f;
            int i = 0;
            foreach (Transform p in kurdele)
            {
                float yon = (i++ % 2 == 0) ? -1f : 1f;
                var hedef = new Vector3(p.position.x + yon * 0.06f, zemin, p.position.z - 0.05f);
                Sequence.Create()
                    .Group(Tween.Position(p, hedef, 0.45f, Ease.InQuad))
                    .Group(Tween.Rotation(p, p.rotation * Quaternion.Euler(70f * yon, 30f * yon, 50f * yon), 0.45f, Ease.OutQuad))
                    .ChainDelay(0.5f)
                    .Chain(Tween.Scale(p, Vector3.zero, 0.3f, Ease.InBack))
                    .ChainCallback(p, x => x.gameObject.SetActive(false));
            }
            Ses.Cal3B(Ses.Tur.Kapak, merkez, 0.6f, 1.4f, 6f); // musluğun mandalı serbest: küçük tık
        }
    }
}
